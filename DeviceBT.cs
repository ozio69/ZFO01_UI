using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
// UI 命令協調層
namespace ZFO01_UI
{
    /// <summary>
    /// 集中管理「單顆按鈕」的控制命令（可 await），並保留與既有 polling 共用的 IO busy gate（避免碰撞）。
    /// </summary>
    public sealed class DeviceBT
    {
        private readonly ConnectManager _connect;
        private readonly DeviceControl _device;
        private readonly UiUpdater _ui;

        private readonly PictureBox _pbPreChg;
        private readonly PictureBox _pbHv;
        private readonly PictureBox _pbDcSw;
        private readonly PictureBox _pbPcs;

        // 與 Form1 既有的 _ipcIoBusy/_pcsIoBusy 共用 gate，避免與 timer polling 撞 IO
        private readonly Func<bool> _tryAcquireIpcIo;
        private readonly Action _releaseIpcIo;
        private readonly Func<bool> _tryAcquirePcsIo;
        private readonly Action _releasePcsIo;

        // Rack read delegate (Form1 提供「輪詢一次」的實作；autoMode=true/false)
        private readonly Func<bool, Task> _pollRackDataOnceAsync;

        // Rack auto poll state（由 cbAskRackPerSec 控制）
        private volatile bool _rackAutoEnabled = false;
        private DateTime _nextRackAutoPoll = DateTime.MinValue;
        private static readonly TimeSpan RackAutoPollInterval = TimeSpan.FromSeconds(1);

        // Rack poll 重入保護（manual/auto 共用）
        private int _rackPolling = 0;

        public DeviceBT(
            ConnectManager connect,
            DeviceControl device,
            UiUpdater ui,
            PictureBox pbPreChgStatus,
            PictureBox pbHVStatus,
            PictureBox pbDCSwStatus,
            PictureBox pbPCSStatus,
            Func<bool> tryAcquireIpcIo,
            Action releaseIpcIo,
            Func<bool> tryAcquirePcsIo,
            Action releasePcsIo,
            Func<bool, Task> pollRackDataOnceAsync)
        {
            _connect = connect ?? throw new ArgumentNullException(nameof(connect));
            _device = device ?? throw new ArgumentNullException(nameof(device));
            _ui = ui ?? throw new ArgumentNullException(nameof(ui));

            _pbPreChg = pbPreChgStatus;
            _pbHv = pbHVStatus;
            _pbDcSw = pbDCSwStatus;
            _pbPcs = pbPCSStatus;

            _tryAcquireIpcIo = tryAcquireIpcIo ?? throw new ArgumentNullException(nameof(tryAcquireIpcIo));
            _releaseIpcIo = releaseIpcIo ?? throw new ArgumentNullException(nameof(releaseIpcIo));
            _tryAcquirePcsIo = tryAcquirePcsIo ?? throw new ArgumentNullException(nameof(tryAcquirePcsIo));
            _releasePcsIo = releasePcsIo ?? throw new ArgumentNullException(nameof(releasePcsIo));

            _pollRackDataOnceAsync = pollRackDataOnceAsync;
        }

        // --------------------------
        // UI event handlers 
        // --------------------------
        public async Task HandleFreqAcceptAsync(Form ownerForm, Button btnAccept, NumericUpDown freqUpDown, Func<ushort, Task> adjustToTargetAsync)
        {
            if (btnAccept == null || freqUpDown == null)
                return;

            var oldText = btnAccept.Text;

            btnAccept.Enabled = false;
            btnAccept.Text = "Sync...";

            if (ownerForm != null)
                ownerForm.Cursor = Cursors.WaitCursor;

            try
            {
                ushort targetRaw = HzToRaw(freqUpDown.Value);
                _ui.AppendLog($"[PCS] Freq target set: {freqUpDown.Value:0.00} Hz (raw={targetRaw})");

                if (adjustToTargetAsync != null)
                    await adjustToTargetAsync(targetRaw).ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                _ui?.AppendLog($"[PCS] Freq adjust error: {ex.Message}");
            }
            finally
            {
                btnAccept.Text = "Done";
                await Task.Delay(0).ConfigureAwait(true);

                if (ownerForm != null)
                    ownerForm.Cursor = Cursors.Default;

                btnAccept.Text = oldText;
                btnAccept.Enabled = true;
            }
        }

        public async Task HandleIpcConnectAsync(Button btnConnect, string host, string portText)
        {
            if (btnConnect != null)
                btnConnect.Enabled = false;

            try
            {
                host = (host ?? string.Empty).Trim();

                if (!TryParsePort(portText, out int port))
                {
                    _ui.SetIpcUiConnected(false);
                    _ui.AppendLog("[IPC] connect failed: Port invalid");
                    return;
                }

                string err = null;
                bool ok = await Task.Run(() => _connect.ConnectIpc(host, port, out err)).ConfigureAwait(true);

                if (ok)
                {
                    _ui.SetIpcUiConnected(true);
                    _ui.AppendLog($"[IPC] connected: {host}:{port}");
                }
                else
                {
                    _ui.SetIpcUiConnected(false);
                    _ui.AppendLog("[IPC] connect failed: " + err);

                    _ui.SetHeartbeatLamp(LampState.Red, LampState.Yellow);
                }
            }
            finally
            {
                if (btnConnect != null)
                    btnConnect.Enabled = true;
            }
        }

        public void HandleIpcDisconnect()
        {
            try
            {
                _connect.DisconnectIpc();
                _ui.SetIpcUiConnected(false);
                _ui.AppendLog("IPC disconnected.");
            }
            catch (Exception ex)
            {
                _ui.AppendLog($"IPC disconnect failed: {ex.Message}");
            }
        }

        // --------------------------
        // Rack (manual)
        // --------------------------

        public async void btnAskRackData_Click(object sender, EventArgs e)
        {
            await HandleAskRackDataOnceAsync().ConfigureAwait(true);
        }

        public async Task HandleAskRackDataOnceAsync()
        {
            if (_pollRackDataOnceAsync == null)
                return;

            if (Interlocked.CompareExchange(ref _rackPolling, 1, 0) != 0)
                return;

            bool acquiredIpcIo = false;

            try
            {
                if (!_connect.IsIpcConnected)
                {
                    _ui.AppendLog("[IPC] Rack read skipped (IPC not connected).");
                    return;
                }

                acquiredIpcIo = _tryAcquireIpcIo();
                if (!acquiredIpcIo)
                {
                    _ui.AppendLog("[IPC] Rack read skipped (IO busy).");
                    return;
                }

                // 避免同步 Modbus 讀取卡 UI
                await Task.Run(() => _pollRackDataOnceAsync(false)).ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                _ui.AppendLog("[IPC] Rack read failed: " + ex.Message);
            }
            finally
            {
                if (acquiredIpcIo)
                    _releaseIpcIo();

                Interlocked.Exchange(ref _rackPolling, 0);
            }
        }

        public void cbAskRackPerSec_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = false;
            if (sender is CheckBox cb)
                enabled = cb.Checked;

            SetRackAutoPollEnabled(enabled, log: true);
        }

        public void SetRackAutoPollEnabled(bool enabled, bool log)
        {
            _rackAutoEnabled = enabled;

            if (enabled)
            {
                _nextRackAutoPoll = DateTime.MinValue;
                if (log) _ui.AppendLog("[IPC] Rack auto poll: ON");
            }
            else
            {
                if (log) _ui.AppendLog("[IPC] Rack auto poll: OFF");
            }
        }

        public void HandleRackAutoPollTick(DateTime now)
        {
            if (!_rackAutoEnabled)
                return;

            if (now < _nextRackAutoPoll)
                return;

            _nextRackAutoPoll = now + RackAutoPollInterval;

            if (Interlocked.CompareExchange(ref _rackPolling, 1, 0) != 0)
                return;

            _ = Task.Run(async () =>
            {
                bool acquiredIpcIo = false;

                try
                {
                    if (!_connect.IsIpcConnected || _connect.IpcClient == null)
                        return;

                    acquiredIpcIo = _tryAcquireIpcIo();
                    if (!acquiredIpcIo)
                        return;

                    await _pollRackDataOnceAsync(true).ConfigureAwait(false);
                }
                catch
                {

                }
                finally
                {
                    if (acquiredIpcIo)
                        _releaseIpcIo();

                    Interlocked.Exchange(ref _rackPolling, 0);
                }
            });
        }
        // --------------------------
        public async Task HandlePcsConnectAsync(Button btnConnect, string host, string portText)
        {
            if (btnConnect != null)
                btnConnect.Enabled = false;

            try
            {
                host = (host ?? string.Empty).Trim();

                if (!TryParsePort(portText, out int port))
                {
                    _ui.SetPcsUiConnected(false);
                    _ui.AppendLog("[PCS] connect failed: Port invalid");
                    return;
                }

                string err = null;
                bool ok = await Task.Run(() => _connect.ConnectPcs(host, port, out err)).ConfigureAwait(true);

                if (ok)
                {
                    _ui.SetPcsUiConnected(true);
                    _ui.AppendLog($"[PCS] connected: {host}:{port}");
                }
                else
                {
                    _ui.SetPcsUiConnected(false);
                    _ui.AppendLog("[PCS] connect failed: " + err);
                }
            }
            catch (Exception ex)
            {
                _ui.SetPcsUiConnected(false);
                _ui.AppendLog("[PCS] connect failed: " + ex.Message);
            }
            finally
            {
                if (btnConnect != null)
                    btnConnect.Enabled = true;
            }
        }

        public void HandlePcsDisconnect()
        {
            try
            {
                _connect.DisconnectPcs();
                _ui.SetPcsUiConnected(false);
                _ui.AppendLog("PCS disconnected.");
            }
            catch (Exception ex)
            {
                _ui.AppendLog($"PCS disconnect failed: {ex.Message}");
            }
        }

        private static ushort HzToRaw(decimal hz)
        {
            // PCS freq unit: Hz * 100 (e.g. 6000 -> 60.0 Hz)
            int raw = (int)Math.Round(hz * 100M, MidpointRounding.AwayFromZero);
            if (raw < 0) raw = 0;
            if (raw > ushort.MaxValue) raw = ushort.MaxValue;
            return (ushort)raw;
        }

        private static bool TryParsePort(string s, out int port)
        {
            port = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;

            return int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out port)
                   && port > 0
                   && port <= 65535;
        }

        // --------------------------
        // IPC commands (awaitable)
        // --------------------------
        public Task PrechargeSwOpenAsync()
            => ExecuteIpcAsync("PreCharge SW Open", _pbPreChg, LampState.Green, () => _device.PrechargeSwitchAsync(close: false));

        public Task PrechargeSwCloseAsync()
            => ExecuteIpcAsync("PreCharge SW Close", _pbPreChg, LampState.Red, () => _device.PrechargeSwitchAsync(close: true));

        public Task HvAlarmResetAsync()
            => ExecuteIpcAsync("HV Alarm Reset", _pbHv, LampState.Yellow, _device.HvAlarmResetAsync);

        public Task HvOpenAsync()
            => ExecuteIpcAsync("HV Open", _pbHv, LampState.Green, _device.HvRelayOpenAsync);

        public Task HvCloseAsync()
            => ExecuteIpcAsync("HV Close", _pbHv, LampState.Red, _device.HvRelayCloseAsync);

        public Task DcSwOpenAsync()
            => ExecuteIpcAsync("DC Switch Open", _pbDcSw, LampState.Green, _device.DcSwitchOpenAsync);

        public Task DcSwCloseAsync()
            => ExecuteIpcAsync("DC Switch Close", _pbDcSw, LampState.Red, _device.DcSwitchCloseAsync);

        // --------------------------
        // PCS commands (awaitable)
        // --------------------------
        public Task PcsAlarmResetAsync()
            => ExecutePcsAsync("PCS Alarm Reset", _pbPcs, LampState.Yellow, _device.PcsAlarmResetAsync);

        public Task PcsRunMicrogridAsync()
            => ExecutePcsAsync("Run Microgrid", _pbPcs, LampState.Red, _device.PcsRunMicrogridAsync);

        public Task PcsStopMicrogridAsync()
            => ExecutePcsAsync("Stop Microgrid", _pbPcs, LampState.Green, _device.PcsStopMicrogridAsync);

        public Task PcsAcbSwOpenAsync()
            => ExecutePcsAsync("PCS ACB SW Open", _pbPcs, LampState.Green, _device.PcsAcbSwOpenAsync);

        public Task PcsAcbSwCloseAsync()
            => ExecutePcsAsync("PCS ACB SW Close", _pbPcs, LampState.Red, _device.PcsAcbSwCloseAsync);

        // --------------------------
        // Core executors
        // --------------------------
        private async Task ExecuteIpcAsync(string actionName, PictureBox lamp, LampState lampState, Func<Task<CommandResult>> action)
        {
            _ui.SetLamp(lamp, lampState);
            _ui.AppendLog("[IPC] " + actionName);

            bool acquired = false;

            try
            {
                if (!_connect.IsIpcConnected)
                {
                    _ui.AppendLog("[IPC] skipped: not connected");
                    return;
                }

                if (action == null)
                {
                    _ui.AppendLog("[IPC] skipped: no handler");
                    return;
                }

                acquired = _tryAcquireIpcIo();
                if (!acquired)
                {
                    _ui.AppendLog("[IPC] skipped: IO busy");
                    return;
                }

                // 這裡仍用 Task.Run，但「有 await」：不再 fire-and-forget，UI 也不會被同步 IO 卡住
                CommandResult r = await Task.Run(async () => await action().ConfigureAwait(false)).ConfigureAwait(false);

                if (r == null)
                {
                    _ui.AppendLog("[IPC] done: no result");
                    return;
                }

                if (!r.Ok)
                    _ui.AppendLog("[IPC] failed: " + r.Error);
            }
            catch (Exception ex)
            {
                _ui.AppendLog("[IPC] exception: " + ex.Message);
            }
            finally
            {
                if (acquired)
                    _releaseIpcIo();
            }
        }

        private async Task ExecutePcsAsync(string actionName, PictureBox lamp, LampState lampState, Func<Task<CommandResult>> action)
        {
            _ui.SetLamp(lamp, lampState);
            _ui.AppendLog("[PCS] " + actionName);

            bool acquired = false;

            try
            {
                if (!_connect.IsPcsConnected)
                {
                    _ui.AppendLog("[PCS] skipped: not connected");
                    return;
                }

                if (action == null)
                {
                    _ui.AppendLog("[PCS] skipped: no handler");
                    return;
                }

                acquired = _tryAcquirePcsIo();
                if (!acquired)
                {
                    _ui.AppendLog("[PCS] skipped: IO busy");
                    return;
                }

                CommandResult r = await Task.Run(async () => await action().ConfigureAwait(false)).ConfigureAwait(false);

                if (r == null)
                {
                    _ui.AppendLog("[PCS] done: no result");
                    return;
                }

                if (!r.Ok)
                    _ui.AppendLog("[PCS] failed: " + r.Error);
            }
            catch (Exception ex)
            {
                _ui.AppendLog("[PCS] exception: " + ex.Message);
            }
            finally
            {
                if (acquired)
                    _releasePcsIo();
            }
        }
    }
}
