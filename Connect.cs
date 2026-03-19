using System;
using System.Net.Sockets;
using System.Reflection;
// 連線管理
namespace ZFO01_UI
{
    public sealed class HeartbeatStatusChangedEventArgs : EventArgs
    {
        public LampState IpcState { get; }
        public LampState SbmsState { get; }
        public bool IpcForcedDisconnected { get; }

        public HeartbeatStatusChangedEventArgs(LampState ipcState, LampState sbmsState, bool ipcForcedDisconnected)
        {
            IpcState = ipcState;
            SbmsState = sbmsState;
            IpcForcedDisconnected = ipcForcedDisconnected;
        }
    }

    internal sealed class HeartbeatTracker
    {
        private ushort? _lastValue;
        private DateTime _lastChange;
        private LampState _lastState = LampState.Yellow;

        public LampState Update(ushort value, DateTime now, TimeSpan staleThreshold)
        {
            if (_lastValue == null)
            {
                _lastValue = value;
                _lastChange = now;
                _lastState = LampState.Green;
                return _lastState;
            }

            if (value != _lastValue.Value)
            {
                _lastValue = value;
                _lastChange = now;
                _lastState = LampState.Green;
                return _lastState;
            }

            if ((now - _lastChange) > staleThreshold)
                _lastState = LampState.Red;
            else
                _lastState = LampState.Green;

            return _lastState;
        }

        public void Reset()
        {
            _lastValue = null;
            _lastState = LampState.Yellow;
            _lastChange = default(DateTime);
        }
    }

    public sealed class ConnectManager : IDisposable
    {
        public ModbusClient IpcClient { get; private set; }
        public ModbusClient PcsClient { get; private set; }

        public bool IsIpcConnected => IpcClient != null && IpcClient.IsConnected;
        public bool IsPcsConnected => PcsClient != null && PcsClient.IsConnected;

        public Action<string> Log { get; set; }

        // Heartbeat
        private readonly HeartbeatTracker _ipcHb = new HeartbeatTracker();
        private readonly HeartbeatTracker _sbmsHb = new HeartbeatTracker();
        private static readonly TimeSpan HbStaleThreshold = TimeSpan.FromSeconds(30);
        public bool EnableHbValueLog { get; set; } = true;


        // IPC HB failure counter (4096)
        private int _ipcHbFailCount = 0;
        private const int IpcHbFailThreshold = 5;

        public event EventHandler<HeartbeatStatusChangedEventArgs> HeartbeatStatusChanged;      


        public bool ConnectIpc(string host, int port, out string error)
        {
            error = null;
            DisconnectIpc();

            var client = new ModbusClient(host, port)
            {
                TimeoutMs = 1000,
                Log = null
            };
                        
            TrySetProperty(client, "ConnectTimeoutMs", 8000);

            IpcClient = client;

            try
            {
                IpcClient.Connect();
                _ipcHb.Reset();
                _sbmsHb.Reset();
                return true;
            }
            catch (TimeoutException)
            {
                error = "Connect timeout";
                DisconnectIpc();
                return false;
            }
            catch (SocketException)
            {
                error = "Connect failed";
                DisconnectIpc();
                return false;
            }
            catch
            {
                error = "Connect failed";
                DisconnectIpc();
                return false;
            }
        }
        public void DisconnectIpc()
        {
            try { IpcClient?.Dispose(); } catch { }
            IpcClient = null;

            _ipcHb.Reset();
            _sbmsHb.Reset();
        }

        public bool ConnectPcs(string host, int port, out string error)
        {
            error = null;
            DisconnectPcs();

            var client = new ModbusClient(host, port)
            {
                TimeoutMs = 1000,
                Log = null
            };

            TrySetProperty(client, "ConnectTimeoutMs", 8000);

            PcsClient = client;

            try
            {
                PcsClient.Connect();
                return true;
            }
            catch (TimeoutException)
            {
                error = "Connect timeout";
                DisconnectPcs();
                return false;
            }
            catch (SocketException)
            {
                error = "Connect failed";
                DisconnectPcs();
                return false;
            }
            catch
            {
                error = "Connect failed";
                DisconnectPcs();
                return false;
            }
        }
        public void DisconnectPcs()
        {
            try { PcsClient?.Dispose(); } catch { }
            PcsClient = null;
        }

        // Heartbeat：讀取 IPC(4096) / SBMS(530)
        public void PollHeartbeat(DateTime now)
        {            
            if (IpcClient == null)
            {
                RaiseHeartbeat(LampState.Yellow, LampState.Yellow, ipcForcedDisconnected: false);
                return;
            }

            LampState ipcState = LampState.Yellow;
            LampState sbmsState = LampState.Yellow;
            bool forced = false;

            int timeoutMs = 2500;

            try
            {
                ushort ipcHb = 0;
                ushort sbmsHb = 0;
                string ipcErr = null;
                string sbmsErr = null;

                bool okIpc = TryReadHbRegister(4096, timeoutMs, out ipcHb, out ipcErr);
                if (!okIpc)
                {
                    _ipcHbFailCount++;

                    ipcState = LampState.Red;     
                    sbmsState = LampState.Yellow;
                    forced = false;                

                    // 連續失敗判定斷線
                    if (_ipcHbFailCount >= IpcHbFailThreshold)
                    {
                        forced = true;
                        Log?.Invoke("[HB] IPC(4096) failed 5 times => disconnect IPC");
                        DisconnectIpc(); // 只斷一次
                    }

                    RaiseHeartbeat(ipcState, sbmsState, forced);
                    return;
                }

                // IPC 成功：清除連續失敗計數
                _ipcHbFailCount = 0;

                ipcState = _ipcHb.Update(ipcHb, now, HbStaleThreshold);

                bool okSbms = TryReadHbRegister(530, timeoutMs, out sbmsHb, out sbmsErr);
                if (!okSbms)
                {
                    sbmsState = LampState.Red;
                }
                else
                {
                    sbmsState = _sbmsHb.Update(sbmsHb, now, HbStaleThreshold);
                }
                                
                if (EnableHbValueLog)
                {
                    Log?.Invoke($"[HB] IPC(4096)={ipcHb}, SBMS(530)={sbmsHb}");
                }
            }
            catch (Exception ex)
            {
                Log?.Invoke($"[HB] exception: {ex.Message}");

                _ipcHbFailCount++;

                ipcState = LampState.Red;
                sbmsState = LampState.Yellow;
                forced = false;

                if (_ipcHbFailCount >= IpcHbFailThreshold)
                {
                    forced = true;
                    Log?.Invoke("[HB] exception hit 5 times => disconnect IPC");
                    DisconnectIpc();
                }
            }

            RaiseHeartbeat(ipcState, sbmsState, forced);
        }


        private bool TryReadHbRegister(int addr, int timeoutMs, out ushort value, out string err)
        {
            value = 0;
            err = null;

            var client = IpcClient;
            if (client == null)
            {
                err = "IpcClient is null";
                return false;
            }

            if (addr < 0 || addr > 65535)
            {
                err = $"addr out of range: {addr}";
                return false;
            }

            try
            {
                client.TimeoutMs = timeoutMs;

                ushort[] regs = client.ReadHoldingRegisters(1, (ushort)addr, 1);
                if (regs == null || regs.Length == 0)
                {
                    err = "empty response";
                    return false;
                }

                value = regs[0];
                return true;
            }
            catch (Exception ex)
            {
                err = ex.Message;
                return false;
            }
        }
        private void RaiseHeartbeat(LampState ipc, LampState sbms, bool ipcForcedDisconnected)
        {
            try
            {
                HeartbeatStatusChanged?.Invoke(this, new HeartbeatStatusChangedEventArgs(ipc, sbms, ipcForcedDisconnected));
            }
            catch { }
        }

        private static void TrySetProperty(object obj, string propertyName, object value)
        {
            try
            {
                var p = obj.GetType().GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
                if (p != null && p.CanWrite) p.SetValue(obj, value, null);
            }
            catch { }
        }

        public void Dispose()
        {
            DisconnectIpc();
            DisconnectPcs();
        }
    }
}
