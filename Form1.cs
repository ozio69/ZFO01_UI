using System;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ZFO01_UI
{
    public partial class Form1 : Form
    {
        private readonly ConnectManager _connect = new ConnectManager();
        private readonly DeviceControl _device;
        private UiUpdater _ui;

        // IPC I/O 串列化（同一時間只允許一個 IPC 讀取任務）
        private int _ipcIoBusy = 0; // 0=idle, 1=running

        // PCS I/O 串列化（同一時間只允許一個 PCS 讀/寫任務）
        private int _pcsIoBusy = 0; // 0=idle, 1=running

        // PCS Frequency adjust / auto-trim
        private int _freqAdjusting = 0; // 0=idle, 1=running (manual)
        private int _freqTrimming = 0;  // 0=idle, 1=running (auto trim)
        private bool _freqAutoTrimEnabled = false;
        private ushort _pcsFreqTarget = 0;
        private ushort _pcsFreqFirstRead = 0;
        private DateTime _nextFreqTrimAllowed = DateTime.MinValue;
        private const ushort PcsFreqAutoTrimTolerance = 0; // 設定值與讀值允許誤差範圍（raw unit）        

        private static string RawToHz2(ushort raw)
        {
            return (raw / 100.0).ToString("0.00");
        }
        private const int PcsFreqAdjustMaxIterations = 200;

        private DeviceBT _cmd;

        // PCS Summary poll 控制
        private int _pcsPolling = 0; // 0=idle, 1=running                

        // UPS poll 控制
        private int _upsPolling = 0; // 0=idle, 1=running
        private DateTime _nextUpsPoll = DateTime.MinValue;
        private static readonly TimeSpan UpsPollInterval = TimeSpan.FromSeconds(1);
        private DateTime _upsErrMuteUntil = DateTime.MinValue;

        // UnitId/SlaveId（若三個設備 UnitId 不同，改這三個常數即可）
        private const byte UpsSlaveId = TelemetryReader.DefaultSlaveId;
        private const byte AcbDcSlaveId = TelemetryReader.DefaultSlaveId;
        private const byte HvSlaveId = TelemetryReader.DefaultSlaveId;

        // ACB(ESS) / DC Switch poll 控制（獨立設備）
        private int _acbDcPolling = 0; // 0=idle, 1=running
        private DateTime _nextAcbDcPoll = DateTime.MinValue;
        private static readonly TimeSpan AcbDcPollInterval = TimeSpan.FromSeconds(1);
        private DateTime _acbDcErrMuteUntil = DateTime.MinValue;

        // HV poll 控制（獨立設備）
        private int _hvPolling = 0; // 0=idle, 1=running
        private DateTime _nextHvPoll = DateTime.MinValue;
        private static readonly TimeSpan HvPollInterval = TimeSpan.FromMilliseconds(250);

        // Heartbeat poll 控制
        private int _hbPolling = 0; // 0=idle, 1=running
        private DateTime _nextHbPoll = DateTime.MinValue;
        private static readonly TimeSpan HbPollInterval = TimeSpan.FromSeconds(1);

        // Rack poll 控制（btnAskRackData / cbAskRackPerSec）
        private int _rackPolling = 0; // 0=idle, 1=running
        private DateTime _nextRackPoll = DateTime.MinValue;
        private static readonly TimeSpan RackPollInterval = TimeSpan.FromSeconds(1);

        // Macro sequence guard (MG Auto Run / System Shutdown)
        private int _macroRunning = 0; // 0=idle, 1=running

        public Form1()
        {
            InitializeComponent();

            // FreqUpDown: show and input in Hz with 1 decimal (0.1 Hz step)
            try
            {
                FreqUpDown.DecimalPlaces = 2;
                FreqUpDown.Increment = 0.01M;
            }
            catch { }

            // 建立 UiUpdater（集中所有 UI 變動）
            _ui = new UiUpdater(
                invoker: this,
                labRealTime: labRealTime,
                log: richtxtLog,
                btnIPCConnect: btnIPCConnect,
                btnIPCDisconnect: btnIPCDisconnect,
                btnPCSConnect: btnPCSConnect,
                btnPCSDisconnect: btnPCSDisconnect,
                pbIpcHeart: pbIPCheart,
                pbSbmsHeart: pbSBMSheart,
                txtIPCIP: txtIPCIP,
                txtIPCPort: txtIPCPort,
                txtPCSIP: txtPCSIP,
                txtPCSPort: txtPCSPort,
                txtFBStatus: txtFBStatus,
                txtActiveI: txtActiveI,
                txtTotalI: txtTotalI,
                txtPCSMode: txtPCSMode,
                txtPCSPower: txtPCSPower,
                txtPCSFreqRef: txtPCSFreqRef,
                txtPCSFreqSupply: txtPCSFreqSupply,
                txtPCSTemp: txtPCSTemp,
                txtPCSDCLineV: txtPCSDCLineV,
                txtPCSFault: txtPCSFault,
                txtPCSLineV: txtPCSLineV,

                txtUPSOutput_V: txtUPSOutput_V,
                txtUPSOutput_I: txtUPSOutput_I,
                txtUPSOutput_P: txtUPSOutput_P,
                txtUPSInput_V: txtUPSInput_V,
                txtUPSBat_V: txtUPSBat_V,
                txtUPSsoc: txtUPSsoc,
                txtUPSOutput_Load: txtUPSOutput_Load,
                txtUPSRemainTime: txtUPSRemainTime
            );
            _connect.HeartbeatStatusChanged += (s, e) =>
            {
                _ui.SetHeartbeatLamp(e.IpcState, e.SbmsState);
            };

            _device = new DeviceControl(_connect);

            _cmd = new DeviceBT(
                connect: _connect,
                device: _device,
                ui: _ui,
                pbPreChgStatus: pbPreChgStatus,
                pbHVStatus: pbHVStatus,
                pbDCSwStatus: pbDCSwStatus,
                pbPCSStatus: pbPCSStatus,
                tryAcquireIpcIo: () => Interlocked.CompareExchange(ref _ipcIoBusy, 1, 0) == 0,
                releaseIpcIo: () => Interlocked.Exchange(ref _ipcIoBusy, 0),
                tryAcquirePcsIo: () => Interlocked.CompareExchange(ref _pcsIoBusy, 1, 0) == 0,
                releasePcsIo: () => Interlocked.Exchange(ref _pcsIoBusy, 0),
                pollRackDataOnceAsync: (autoMode) => PollRackDataOnceAsync(autoMode)
            );

            _connect.Log = msg =>
            {
                _ui.AppendLog(msg);
            };
            _connect.HeartbeatStatusChanged -= Connect_HeartbeatStatusChanged;
            _connect.HeartbeatStatusChanged += Connect_HeartbeatStatusChanged;

            // 初始 UI 狀態
            _ui.SetIpcUiConnected(false);
            _ui.SetPcsUiConnected(false);
            _ui.SetEndpointDefaults(DeviceEndpoint.DefaultIpc, DeviceEndpoint.DefaultPcs);

            // Lamp 初始
            _ui.SetLamp(pbPreChgStatus, LampState.Green);
            _ui.SetLamp(pbHVStatus, LampState.Green);
            _ui.SetLamp(pbDCSwStatus, LampState.Green);
            _ui.SetLamp(pbPCSStatus, LampState.Green);

            // timer1：系統時間 + PCS 每秒輪詢
            timer1.Interval = 1000;
            timer1.Tick -= timer1_Tick;
            timer1.Tick -= timer1_Tick;
            timer1.Tick += timer1_Tick;
            timer1.Start();

            cbHB.CheckedChanged -= cbHB_CheckedChanged;
            cbHB.CheckedChanged += cbHB_CheckedChanged;
            _connect.EnableHbValueLog = cbHB.Checked;

            btnAskRackData.Click -= _cmd.btnAskRackData_Click;
            btnAskRackData.Click += _cmd.btnAskRackData_Click;
            cbAskRackPerSec.CheckedChanged -= cbAskRackPerSec_CheckedChanged;
            cbAskRackPerSec.CheckedChanged -= _cmd.cbAskRackPerSec_CheckedChanged;
            cbAskRackPerSec.CheckedChanged += _cmd.cbAskRackPerSec_CheckedChanged;

            _cmd.SetRackAutoPollEnabled(cbAskRackPerSec.Checked, log: false);

            btnFreqAccept.Click -= btnFreqAccept_Click;
            btnFreqAccept.Click += btnFreqAccept_Click; this.FormClosing += Form1_FormClosing;

            // Macro buttons
            btnMGAutoRun.Click -= btnMGAutoRun_Click;
            btnMGAutoRun.Click += btnMGAutoRun_Click;
            btnSysShutdown.Click -= btnSysShutdown_Click;
            btnSysShutdown.Click += btnSysShutdown_Click;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try { timer1.Stop(); } catch { }
            try { _connect.Dispose(); } catch { }
        }

        private void btnClearLog_Click(object sender, EventArgs e)
        {
            _ui.ClearLog();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _ui.UpdateRealTime(DateTime.Now);

            var now = DateTime.Now;

            // 0) PCS summary poll (PCS 連線後，每秒一次)            
            if (_connect.IsPcsConnected)
            {
                if (Interlocked.CompareExchange(ref _pcsPolling, 1, 0) == 0)
                {
                    _ = Task.Run(async () =>
                    {
                        bool acquiredPcsIo = false;

                        try
                        {
                            // 同一時間只允許一個 PCS 讀/寫
                            acquiredPcsIo = (Interlocked.CompareExchange(ref _pcsIoBusy, 1, 0) == 0);
                            if (!acquiredPcsIo)
                                return;

                            await PollPcsSummaryOnceAsync().ConfigureAwait(false);
                        }
                        finally
                        {
                            if (acquiredPcsIo)
                                Interlocked.Exchange(ref _pcsIoBusy, 0);

                            Interlocked.Exchange(ref _pcsPolling, 0);
                        }
                    });
                }
            }

            // 1) Heartbeat (IPC)
            if (now >= _nextHbPoll)
            {
                _nextHbPoll = now + HbPollInterval;

                // 防止上一輪 HB 還沒結束就重入
                if (Interlocked.CompareExchange(ref _hbPolling, 1, 0) == 0)
                {
                    _ = Task.Run(() =>
                    {
                        bool acquiredIpcIo = false;

                        try
                        {
                            if (_connect.IpcClient == null)
                                return;

                            // 串列化 IPC I/O：搶不到就跳過這秒
                            acquiredIpcIo = (Interlocked.CompareExchange(ref _ipcIoBusy, 1, 0) == 0);
                            if (!acquiredIpcIo)
                                return;

                            _connect.PollHeartbeat(DateTime.Now);
                        }
                        catch (Exception ex)
                        {
                            _ui.AppendLog("[HB] exception: " + ex.Message);
                        }
                        finally
                        {
                            if (acquiredIpcIo)
                                Interlocked.Exchange(ref _ipcIoBusy, 0);

                            Interlocked.Exchange(ref _hbPolling, 0);
                        }
                    });
                }
            }

            // 2) UPS (IPC)
            bool needUps = (_connect.IpcClient != null);
            if (needUps && now >= _nextUpsPoll)
            {
                if (Interlocked.CompareExchange(ref _upsPolling, 1, 0) == 0)
                {
                    _ = Task.Run(async () =>
                    {
                        bool acquiredIpcIo = false;

                        try
                        {
                            // 下次輪詢時間點：放在 task 內，確保只有搶到 upsPolling 才更新
                            _nextUpsPoll = DateTime.Now + UpsPollInterval;

                            if (_connect.IpcClient == null)
                                return;

                            acquiredIpcIo = (Interlocked.CompareExchange(ref _ipcIoBusy, 1, 0) == 0);
                            if (!acquiredIpcIo)
                                return;

                            await PollUpsStatusOnceAsync().ConfigureAwait(false);
                        }
                        finally
                        {
                            if (acquiredIpcIo)
                                Interlocked.Exchange(ref _ipcIoBusy, 0);

                            Interlocked.Exchange(ref _upsPolling, 0);
                        }
                    });
                }
            }

            // 2.1) ACB(ESS) / DC Switch 狀態
            bool needAcbDc = (_connect.IpcClient != null);
            if (needAcbDc && now >= _nextAcbDcPoll)
            {
                if (Interlocked.CompareExchange(ref _acbDcPolling, 1, 0) == 0)
                {
                    _ = Task.Run(async () =>
                    {
                        bool acquiredIpcIo = false;

                        try
                        {
                            _nextAcbDcPoll = DateTime.Now + AcbDcPollInterval;

                            if (_connect.IpcClient == null)
                                return;

                            acquiredIpcIo = (Interlocked.CompareExchange(ref _ipcIoBusy, 1, 0) == 0);
                            if (!acquiredIpcIo)
                                return;

                            await PollAcbDcSwitchOnceAsync().ConfigureAwait(false);
                        }
                        finally
                        {
                            if (acquiredIpcIo)
                                Interlocked.Exchange(ref _ipcIoBusy, 0);

                            Interlocked.Exchange(ref _acbDcPolling, 0);
                        }
                    });
                }
            }

            // 2.2) HV 狀態
            bool needHv = (_connect.IpcClient != null);
            if (needHv && now >= _nextHvPoll)
            {
                if (Interlocked.CompareExchange(ref _hvPolling, 1, 0) == 0)
                {
                    _ = Task.Run(async () =>
                    {
                        bool acquiredIpcIo = false;

                        try
                        {
                            _nextHvPoll = DateTime.Now + HvPollInterval;

                            if (_connect.IpcClient == null)
                                return;

                            acquiredIpcIo = (Interlocked.CompareExchange(ref _ipcIoBusy, 1, 0) == 0);
                            if (!acquiredIpcIo)
                                return;

                            await PollHvStatusOnceAsync().ConfigureAwait(false);
                        }
                        finally
                        {
                            if (acquiredIpcIo)
                                Interlocked.Exchange(ref _ipcIoBusy, 0);

                            Interlocked.Exchange(ref _hvPolling, 0);
                        }
                    });
                }
            }

            // 3) Rack auto poll
            _cmd?.HandleRackAutoPollTick(now);
        }

        private void Connect_HeartbeatStatusChanged(object sender, HeartbeatStatusChangedEventArgs e)
        {
            _ui.SetHeartbeatLamp(e.IpcState, e.SbmsState);

            if (e.IpcForcedDisconnected)
            {
                _ui.SetIpcUiConnected(false);
                _ui.AppendLog("[IPC] heartbeat lost => disconnected");
            }
        }

        private async Task PollUpsStatusOnceAsync()
        {
            await Task.Yield();

            try
            {
                UpsStatus ups = TelemetryReader.ReadUpsStatus(_connect.IpcClient, slaveId: UpsSlaveId);
                _ui.UpdateUpsStatusToUi(ups);

                // Warning / Protection (WNP) : Holding Registers 10~(10+29-1)
                ushort[] wnp = _connect.IpcClient.ReadHoldingRegisters(slaveId: UpsSlaveId, startAddress: 10, numberOfPoints: 29);
                UpdateWarningProtectionToUi(wnp, startAddress: 10);
            }
            catch (Exception ex)
            {
                if (DateTime.Now >= _upsErrMuteUntil)
                {
                    _upsErrMuteUntil = DateTime.Now.AddSeconds(10);
                    _ui.AppendLog("[UPS] read failed: " + ex.Message);
                }
            }
        }

        // ACB(ESS) / DC Switch：設備狀態輪詢(點位表位址減100)
        // 規格：Holding Registers 61~66,61 bit0 = ACB(ESS),66 bit0 = DC switch
        private async Task PollAcbDcSwitchOnceAsync()
        {
            await Task.Yield();

            try
            {
                // 61~66 共 6 筆
                ushort[] sw = _connect.IpcClient.ReadHoldingRegisters(slaveId: AcbDcSlaveId, startAddress: 61, numberOfPoints: 6);
                UpdateAcbDcSwitchStatusToUi(sw, startAddress: 61);
            }
            catch (Exception ex)
            {
                // 讀取失敗：原燈號不變
                if (DateTime.Now >= _acbDcErrMuteUntil)
                {
                    _acbDcErrMuteUntil = DateTime.Now.AddSeconds(10);
                }
            }
        }

        // 輪詢 HV 狀態：分3區塊讀取（107..109, 3107..3109, 6107..6109, 9107..9109）
        private async Task PollHvStatusOnceAsync()
        {
            await Task.Yield();

            if (!_connect.IsIpcConnected || _connect.IpcClient == null)
                return;

            // 基址（每個基址讀 3 個 input registers: base, base+1, base+2；只需要 base 和 base+2）
            int[] bases = new[] { 107, 3107, 6107, 9107 };

            var values = new System.Collections.Generic.Dictionary<int, ushort>();

            try
            {
                foreach (var b in bases)
                {
                    try
                    {
                        ushort start = (ushort)b;
                        // 以單次呼叫讀取三筆，降低 Modbus 連線次數
                        ushort[] reg = _connect.IpcClient.ReadInputRegisters(slaveId: HvSlaveId, startAddress: start, numberOfPoints: 3);

                        if (reg != null && reg.Length > 0)
                        {
                            // base
                            values[b] = reg[0];
                            // base+2 (對應以前的 109, 3109, ...)
                            if (reg.Length >= 3)
                                values[b + 2] = reg[2];
                        }
                    }
                    catch
                    {
                        // 單一區塊讀失敗不影響其它區塊
                    }
                }                

                // 判斷：只有當所有 8 個位址都成功讀取且皆為 1 時，才視為 close/red
                UpdateHvStatusToUi(values);
            }
            catch (Exception ex)
            {                
            }
        }
                
        private void UpdateHvStatusToUi(System.Collections.Generic.IDictionary<int, ushort> values)
        {
            if (values == null || values.Count == 0)
                return; // 無有效資料，保持原燈號不變

            int[] expectedAddrs = new[] { 107, 109, 3107, 3109, 6107, 6109, 9107, 9109 };

            // 當所有位址都為 1，才視為 close/red
            bool allRead = expectedAddrs.All(a => values.ContainsKey(a));
            bool allOne = allRead && expectedAddrs.All(a => values[a] == 1);

            if (allOne)
            {
                _ui.SetLamp(pbHVStatus, LampState.Red); // close
            }
            else
            {
                _ui.SetLamp(pbHVStatus, LampState.Green); // open
            }
        }

        private static bool GetBit(ushort[] regs, int startAddress, int addr, int bit)
        {
            int idx = addr - startAddress;
            if (regs == null || idx < 0 || idx >= regs.Length) return false;
            return ((regs[idx] >> bit) & 0x1) == 1;
        }

        private void UpdateAcbDcSwitchStatusToUi(ushort[] regs, int startAddress)
        {     
            bool acbEssClose = GetBit(regs, startAddress, 61, 0);
            bool dcSwClose = GetBit(regs, startAddress, 66, 0);

            _ui.SetLamp(pbPCSStatus, acbEssClose ? LampState.Red : LampState.Green); // 調整後
            _ui.SetLamp(pbDCSwStatus, dcSwClose ? LampState.Red : LampState.Green); // 1 -> Red, 0 -> Green

        }   

        private void UpdateWarningProtectionToUi(ushort[] regs, int startAddress)
        {
            // bit=1 視為「異常/觸發」→ 紅燈；bit=0 → 綠燈
            void Set(System.Windows.Forms.PictureBox pb, bool on)
                => _ui.SetLamp(pb, on ? LampState.Red : LampState.Green);

            // Warning
            Set(pb1stFireAlarm, GetBit(regs, startAddress, 10, 2));     // plc_10_2
            Set(pbWFlooding, GetBit(regs, startAddress, 10, 4));        // plc_10_4
            Set(pbESSBreakTrip, GetBit(regs, startAddress, 10, 12));    // plc_10_12
            Set(pbGENBreakTrip, GetBit(regs, startAddress, 10, 13));    // plc_10_13
            Set(pbSensorA_OT, GetBit(regs, startAddress, 12, 0));       // plc_12_0
            Set(pbSensorA_UT, GetBit(regs, startAddress, 12, 1));       // plc_12_1
            Set(pbSensorA_RH, GetBit(regs, startAddress, 12, 2));       // plc_12_2
            Set(pbSensorB_OT, GetBit(regs, startAddress, 12, 4));       // plc_12_4
            Set(pbSensorB_UT, GetBit(regs, startAddress, 12, 5));       // plc_12_5
            Set(pbSensorB_RH, GetBit(regs, startAddress, 12, 6));       // plc_12_6
            Set(pbSensorA_commun, GetBit(regs, startAddress, 12, 8));   // plc_12_8
            Set(pbSensorB_commun, GetBit(regs, startAddress, 12, 9));   // plc_12_9
            Set(pbHiH2Level, GetBit(regs, startAddress, 13, 0));        // plc_13_0
            Set(pbAPU, GetBit(regs, startAddress, 14, 1));              // plc_14_1
            Set(pbACMeter_commun, GetBit(regs, startAddress, 14, 2));   // plc_14_2
            Set(pbBcuApuV, GetBit(regs, startAddress, 14, 8));          // plc_14_8
            Set(pbBcuApuStop, GetBit(regs, startAddress, 14, 9));       // plc_14_9
            Set(pbUpsAcPower, GetBit(regs, startAddress, 15, 2));       // plc_15_2
            Set(pbBcuUpsLowCap, GetBit(regs, startAddress, 15, 8));     // plc_15_8
            Set(pbBcuUps_commun, GetBit(regs, startAddress, 15, 9));    // plc_15_9
            Set(pbAir_A, GetBit(regs, startAddress, 16, 0));            // plc_16_0
            Set(pbAir_commun, GetBit(regs, startAddress, 16, 1));       // plc_16_1
            Set(pbGenerator, GetBit(regs, startAddress, 17, 0));        // plc_17_0
            Set(pbGenerator_commun, GetBit(regs, startAddress, 17, 1)); // plc_17_1
            Set(pbIPC_commun, GetBit(regs, startAddress, 18, 0));       // plc_18_0
            Set(pbSBMS_commun, GetBit(regs, startAddress, 18, 1));      // plc_18_1

            // Protection
            Set(pbEmergency, GetBit(regs, startAddress, 30, 0));        // plc_30_0
            Set(pbFireSys, GetBit(regs, startAddress, 30, 1));          // plc_30_1
            Set(pb2stFireAlarm, GetBit(regs, startAddress, 30, 3));     // plc_30_3
            Set(pbPFlooding, GetBit(regs, startAddress, 30, 4));        // plc_30_4
            Set(pbDoor, GetBit(regs, startAddress, 30, 5));             // plc_30_5
            Set(pbHiMethane, GetBit(regs, startAddress, 30, 8));        // plc_30_8
            Set(pbHiH2, GetBit(regs, startAddress, 33, 0));             // plc_33_0
            Set(pbH2Sensor, GetBit(regs, startAddress, 33, 1));         // plc_33_1
            Set(pbUPS, GetBit(regs, startAddress, 35, 0));              // plc_35_0
            Set(pbUPSLowCap, GetBit(regs, startAddress, 35, 1));        // plc_35_1
            Set(pbUPS_commun, GetBit(regs, startAddress, 35, 3));       // plc_35_3
        }

        private async Task PollPcsSummaryOnceAsync()
        {
            await Task.Yield();

            try
            {
                ushort[] data = TelemetryReader.ReadPcsSummary(_connect.PcsClient);
                _ui.UpdatePcsSummaryToUi(data);

                if (data != null && data.Length > 5)
                {
                    TryScheduleAutoTrim(data[5]);
                }
            }
            catch (Exception ex)
            {
                _ui.AppendLog("PCS summary read failed: " + ex.Message);

                try { _connect.DisconnectPcs(); } catch { }
                _ui.SetPcsUiConnected(false);
            }
        }
        private async void btnFreqAccept_Click(object sender, EventArgs e)
        {
            await _cmd.HandleFreqAcceptAsync(this, btnFreqAccept, FreqUpDown, AdjustPcsFreqToTargetAsync);
        }

        private async Task AdjustPcsFreqToTargetAsync(ushort target)
        {
            // Acquire PCS I/O
            bool acquiredPcsIo = (Interlocked.CompareExchange(ref _pcsIoBusy, 1, 0) == 0);
            if (!acquiredPcsIo)
            {
                _ui.AppendLog("[PCS] Freq adjust skipped (PCS I/O busy).");
                return;
            }

            try
            {
                // Read first value (as requested: remember the very first read-back)
                ushort? first = await ReadPcsFreqRefAsync().ConfigureAwait(false);
                if (first == null)
                {
                    _ui.AppendLog("[PCS] Freq adjust aborted (cannot read PCS freq ref).");
                    return;
                }

                _pcsFreqFirstRead = first.Value;
                _pcsFreqTarget = target;
                _freqAutoTrimEnabled = true;
                _nextFreqTrimAllowed = DateTime.MinValue;

                _ui.AppendLog($"[PCS] Freq adjust start. target={target}, firstRead={_pcsFreqFirstRead}");

                ushort last = first.Value;

                for (int i = 0; i < PcsFreqAdjustMaxIterations; i++)
                {
                    ushort? curOpt = await ReadPcsFreqRefAsync().ConfigureAwait(false);
                    if (curOpt == null)
                    {
                        _ui.AppendLog("[PCS] Freq adjust aborted (read failed).");
                        return;
                    }

                    ushort cur = curOpt.Value;
                    int diff = (int)target - (int)cur;

                    if (Math.Abs(diff) <= PcsFreqAutoTrimTolerance)
                    {
                        _ui.AppendLog($"[PCS] Freq adjust done. target={target} ({RawToHz2(target)} Hz), current={cur} ({RawToHz2(cur)} Hz)");
                        return;
                    }

                    bool up = diff > 0;
                    ushort before = cur;

                    CommandResult r = await _device.PcsFreqPulseAsync(up).ConfigureAwait(false);
                    if (!r.Ok)
                    {
                        _ui.AppendLog("[PCS] Freq adjust command failed: " + r.Error);
                        return;
                    }

                    // Give PCS a little time to settle after STOP
                    await Task.Delay(250).ConfigureAwait(false);

                    ushort? afterOpt = await ReadPcsFreqRefAsync().ConfigureAwait(false);
                    if (afterOpt == null)
                    {
                        _ui.AppendLog("[PCS] Freq adjust aborted (read failed after pulse).");
                        return;
                    }

                    ushort after = afterOpt.Value;

                    // Safety checks: ensure movement direction is correct
                    bool movedOk = up ? (after >= before) : (after <= before);
                    if (!movedOk)
                    {
                        _ui.AppendLog($"[PCS] Freq adjust abnormal (before={before}, after={after}). Force STOP & abort.");
                        await _device.PcsFreqStopAsync().ConfigureAwait(false);
                        return;
                    }

                    // Additional safety: prevent runaway jump
                    int jump = Math.Abs((int)after - (int)last);
                    if (jump > 500) // extremely abnormal for one pulse; adjust if needed
                    {
                        _ui.AppendLog($"[PCS] Freq adjust runaway suspected (jump={jump}). Force STOP & abort.");
                        await _device.PcsFreqStopAsync().ConfigureAwait(false);
                        return;
                    }

                    last = after;
                }

                // If still not matched, leave auto-trim to keep nudging slowly.
                _ui.AppendLog($"[PCS] Freq adjust reached max iterations, will keep auto-trim. target={target} ({RawToHz2(target)} Hz), last={last} ({RawToHz2(last)} Hz)");
            }
            finally
            {
                Interlocked.Exchange(ref _pcsIoBusy, 0);
            }
        }

        private Task<ushort?> ReadPcsFreqRefAsync()
        {
            if (!_connect.IsPcsConnected || _connect.PcsClient == null)
                return Task.FromResult<ushort?>(null);

            try
            {
                ushort[] data = TelemetryReader.ReadPcsSummary(_connect.PcsClient);
                if (data == null || data.Length <= 5)
                    return Task.FromResult<ushort?>(null);

                return Task.FromResult<ushort?>(data[5]); // FreqRef
            }
            catch
            {
                return Task.FromResult<ushort?>(null);
            }
        }

        private void TryScheduleAutoTrim(ushort currentFreqRef)
        {
            if (!_freqAutoTrimEnabled)
                return;

            if (DateTime.Now < _nextFreqTrimAllowed)
                return;

            int diff = (int)_pcsFreqTarget - (int)currentFreqRef;
            if (Math.Abs(diff) <= PcsFreqAutoTrimTolerance)
                return;

            // Do not overlap with manual adjust
            if (Volatile.Read(ref _freqAdjusting) != 0)
                return;

            if (Interlocked.CompareExchange(ref _freqTrimming, 1, 0) != 0)
                return;

            _ = Task.Run(async () =>
            {
                bool acquiredPcsIo = false;

                try
                {
                    acquiredPcsIo = (Interlocked.CompareExchange(ref _pcsIoBusy, 1, 0) == 0);
                    if (!acquiredPcsIo)
                        return;

                    ushort? curOpt = await ReadPcsFreqRefAsync().ConfigureAwait(false);
                    if (curOpt == null)
                        return;

                    int d = (int)_pcsFreqTarget - (int)curOpt.Value;
                    if (Math.Abs(d) <= PcsFreqAutoTrimTolerance)
                        return;

                    bool up = d > 0;
                    CommandResult r = await _device.PcsFreqPulseAsync(up).ConfigureAwait(false);
                    if (!r.Ok)
                        _ui.AppendLog("[PCS] Auto-trim command failed: " + r.Error);
                    else
                        _ui.AppendLog($"[PCS] Auto-trim {(up ? "UP" : "DOWN")} done. target={_pcsFreqTarget}, before={curOpt.Value}");
                }
                finally
                {
                    if (acquiredPcsIo)
                        Interlocked.Exchange(ref _pcsIoBusy, 0);

                    _nextFreqTrimAllowed = DateTime.Now.AddSeconds(3);
                    Interlocked.Exchange(ref _freqTrimming, 0);
                }
            });
        }

        private async void btnIPCConnect_Click(object sender, EventArgs e)
        {
            await _cmd.HandleIpcConnectAsync(btnIPCConnect, txtIPCIP.Text, txtIPCPort.Text);
        }

        private void btnIPCDisconnect_Click(object sender, EventArgs e)
        {
            _cmd.HandleIpcDisconnect();
        }

        private async void btnPCSConnect_Click(object sender, EventArgs e)
        {
            await _cmd.HandlePcsConnectAsync(btnPCSConnect, txtPCSIP.Text, txtPCSPort.Text);
        }

        private void btnPCSDisconnect_Click(object sender, EventArgs e)
        {
            _cmd.HandlePcsDisconnect();
        }

        // Device Control handlers
        private async void btnPrechgSWOpen_Click(object sender, EventArgs e)
        {
            await _cmd.PrechargeSwOpenAsync();
        }

        private async void btnPrechgSWClose_Click(object sender, EventArgs e)
        {
            await _cmd.PrechargeSwCloseAsync();
        }

        private async void btnHVAlarmReset_Click(object sender, EventArgs e)
        {
            await _cmd.HvAlarmResetAsync();
        }

        private async void btnHVOpen_Click(object sender, EventArgs e)
        {
            await _cmd.HvOpenAsync();
        }

        private async void btnHVClose_Click(object sender, EventArgs e)
        {
            await _cmd.HvCloseAsync();
        }

        private async void btnDCSWOpen_Click(object sender, EventArgs e)
        {
            await _cmd.DcSwOpenAsync();
        }

        private async void btnDCSWClose_Click(object sender, EventArgs e)
        {
            await _cmd.DcSwCloseAsync();            
            await Task.Delay(1000);
            await _cmd.PrechargeSwOpenAsync();
            _ui.SetLamp(pbPreChgStatus, LampState.Green);
        }

        private async void btnPCSAlarmReset_Click(object sender, EventArgs e)
        {
            await _cmd.PcsAlarmResetAsync();
        }

        private async void btnPCSRunMicGrid_Click(object sender, EventArgs e)
        {
            await _cmd.PcsRunMicrogridAsync();
        }

        private async void btnPCSStopMicGrid_Click(object sender, EventArgs e)
        {
            await _cmd.PcsStopMicrogridAsync();
        }

        private async void btPcsAcbSwOpen_Click(object sender, EventArgs e)
        {
            await _cmd.PcsAcbSwOpenAsync();
        }

        private async void btPcsAcbSwClose_Click(object sender, EventArgs e)
        {
            await _cmd.PcsAcbSwCloseAsync();
        }

        private void cbHB_CheckedChanged(object sender, EventArgs e)
        {
            _connect.EnableHbValueLog = cbHB.Checked;
        }
        private void cbAskRackPerSec_CheckedChanged(object sender, EventArgs e)
        {
            if (cbAskRackPerSec.Checked)
            {
                _ui.AppendLog("[IPC] Rack auto poll: ON");
                _nextRackPoll = DateTime.MinValue;
            }
            else
            {
                _ui.AppendLog("[IPC] Rack auto poll: OFF");
            }
        }

        private async Task PollRackDataOnceAsync(bool autoMode)
        {
            await Task.Yield();

            if (!_connect.IsIpcConnected || _connect.IpcClient == null)
            {
                if (!autoMode)
                    _ui.AppendLog("[IPC] Rack read skipped (IPC not connected).");
                return;
            }

            // 容錯：每個 rack 各自 try/catch，單一 rack 失敗不影響其他 rack
            for (int rackNo = 1; rackNo <= 4; rackNo++)
            {
                try
                {
                    var st = TelemetryReader.ReadRackStatus(
                        client: _connect.IpcClient,
                        rackNo: rackNo,
                        slaveId: TelemetryReader.DefaultSlaveId
                    );

                    string soc = st.Soc.ToString(CultureInfo.InvariantCulture);
                    string soh = st.Soh.ToString(CultureInfo.InvariantCulture);
                    string vMax = st.CellVmax.ToString("0.000", CultureInfo.InvariantCulture);
                    string vMin = st.CellVmin.ToString("0.000", CultureInfo.InvariantCulture);
                    string tMax = st.CellTmax.ToString(CultureInfo.InvariantCulture);
                    string tMin = st.CellTmin.ToString(CultureInfo.InvariantCulture);

                    UpdateRackUi(rackNo, soc, soh, vMax, vMin, tMax, tMin);
                }
                catch (Exception ex)
                {
                    // 容錯：rack 顯示空字串
                    UpdateRackUi(rackNo, "", "", "", "", "", "");

                    if (!autoMode)
                        _ui.AppendLog("[IPC] Rack" + rackNo + " read failed: " + ex.Message);
                }
            }

            if (!autoMode)
                _ui.AppendLog("[IPC] Rack data updated.");
        }
        
        // Macro: MG Auto Run / System Shutdown      
        private async void btnMGAutoRun_Click(object sender, EventArgs e)
        {
            if (Interlocked.CompareExchange(ref _macroRunning, 1, 0) != 0)
            {
                _ui.AppendLog("[MACRO] skipped: macro already running");
                return;
            }

            btnMGAutoRun.Enabled = false;
            btnSysShutdown.Enabled = false;

            try
            {
                await RunMgAutoRunSequenceAsync().ConfigureAwait(true);
            }
            finally
            {
                btnMGAutoRun.Enabled = true;
                btnSysShutdown.Enabled = true;
                Interlocked.Exchange(ref _macroRunning, 0);
            }
        }

        private async void btnSysShutdown_Click(object sender, EventArgs e)
        {
            if (Interlocked.CompareExchange(ref _macroRunning, 1, 0) != 0)
            {
                _ui.AppendLog("[MACRO] skipped: macro already running");
                return;
            }

            btnMGAutoRun.Enabled = false;
            btnSysShutdown.Enabled = false;

            try
            {
                await RunSysShutdownSequenceAsync().ConfigureAwait(true);
            }
            finally
            {
                btnMGAutoRun.Enabled = true;
                btnSysShutdown.Enabled = true;
                Interlocked.Exchange(ref _macroRunning, 0);
            }
        }
        // 實測耗時約 1分半 完成微電網啟動
        private async Task RunMgAutoRunSequenceAsync()
        {
            // 需要 IPC + PCS 都已連線
            if (!_connect.IsIpcConnected)
            {
                StopMacroWithWarning("IPC 未連線，程序停止");
                return;
            }

            if (!_connect.IsPcsConnected)
            {
                StopMacroWithWarning("PCS 未連線，程序停止");
                return;
            }

            _ui.AppendLog("[MACRO] MG Auto Run start");

            // 1) DC SW Open
            if (!await ExecIpcOrStopAsync("DC SW Open", () => _device.DcSwitchOpenAsync()).ConfigureAwait(true))
                return;

            await Task.Delay(TimeSpan.FromSeconds(3)).ConfigureAwait(true);

            // 2) HV Close
            if (!await ExecIpcOrStopAsync("HV Close Step1 - alarm reset", () => _device.HvRelayCloseStep1Async()).ConfigureAwait(true))
                return;

            // 等待硬體到位（不佔用 IPC gate）
            await Task.Delay(TimeSpan.FromMilliseconds(_device.HvCloseDelayMs)).ConfigureAwait(true);

            if (!await ExecIpcOrStopAsync("HV Close Step2 - close command", () => _device.HvRelayCloseStep2Async()).ConfigureAwait(true))
                return;
            
            await Task.Delay(TimeSpan.FromSeconds(20)).ConfigureAwait(true);

            // a) HV stay RED for 3s           
            if (!await HoldLampStateAsync(pbHVStatus, LampState.Red, TimeSpan.FromSeconds(3)).ConfigureAwait(true))
            {
                StopMacroWithWarning("高壓箱未就緒，程序停止");
                _ui.SetLamp(pbHVStatus, LampState.Green);
                return;
            }
            _ui.SetLamp(pbHVStatus, LampState.Red);
            // 3) Precharge SW Close
            if (!await ExecIpcOrStopAsync("PreCharge SW Close", () => _device.PrechargeSwitchAsync(close: true)).ConfigureAwait(true))                
            return;

            // b) DC line V should reach >= 600V within 10s
            if (!await WaitForDcLineVAsync(minV: 600.0, timeout: TimeSpan.FromSeconds(10)).ConfigureAwait(true))
            {
                StopMacroWithWarning("預充迴路異常，程序停止");
                _ui.SetLamp(pbPreChgStatus, LampState.Green);
                return;
            }
            _ui.SetLamp(pbPreChgStatus, LampState.Red);
            await Task.Delay(TimeSpan.FromSeconds(5)).ConfigureAwait(true);

            // 4) DC SW Close
            if (!await ExecIpcOrStopAsync("DC SW Close", () => _device.DcSwitchCloseAsync()).ConfigureAwait(true))
                return;

            _ui.SetLamp(pbDCSwStatus, LampState.Red);
            await _cmd.PrechargeSwOpenAsync().ConfigureAwait(true);  // Precharge SW Open

            await Task.Delay(TimeSpan.FromSeconds(20)).ConfigureAwait(true);

            // c) DC SW stay RED within 3s
            if (!await HoldLampStateAsync(pbDCSwStatus, LampState.Red, TimeSpan.FromSeconds(3)).ConfigureAwait(true))
            {
                StopMacroWithWarning("DC SW 未就緒，程序停止");
                return;
            }

            // 5) PCS Alarm Reset
            if (!await ExecPcsOrStopAsync("PCS Alarm Reset", () => _device.PcsAlarmResetAsync()).ConfigureAwait(true))
                return;

            await Task.Delay(TimeSpan.FromSeconds(5)).ConfigureAwait(true);

            // d) fault check (3 tries, each wait 3s)
            if (!await EnsurePcsFaultClearedAsync(maxTries: 3, waitAfterReset: TimeSpan.FromSeconds(3)).ConfigureAwait(true))
            {
                StopMacroWithWarning("PCS 異常，程序停止");
                return;
            }

            // 6) PCS Run Microgrid
            if (!await ExecPcsOrStopAsync("PCS Run Microgrid", () => _device.PcsRunMicrogridAsync()).ConfigureAwait(true))
                return;

            // e) after 10s, mode should be 2
            await Task.Delay(TimeSpan.FromSeconds(10)).ConfigureAwait(true);

            if (!TryParseInt(txtPCSMode.Text, out int mode) || mode != 2)
            {
                StopMacroWithWarning("PCS 異常，程序停止");
                return;
            }

            _ui.AppendLog("[MACRO] MG Auto Run done");
        }

        private async Task RunSysShutdownSequenceAsync()
        {
            if (!_connect.IsPcsConnected)
            {
                StopMacroWithWarning("PCS 未連線，程序停止");
                return;
            }

            if (!_connect.IsIpcConnected)
            {
                StopMacroWithWarning("IPC 未連線，程序停止");
                return;
            }

            _ui.AppendLog("[MACRO] System Shutdown start");

            // 1) PCS Stop Microgrid
            if (!await ExecPcsOrStopAsync("PCS Stop Microgrid", () => _device.PcsStopMicrogridAsync()).ConfigureAwait(true))
                return;

            await Task.Delay(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
            _ui.SetLamp(pbPCSStatus, LampState.Green); 

            // 2) DC SW Open
            if (!await ExecIpcOrStopAsync("DC SW Open", () => _device.DcSwitchOpenAsync()).ConfigureAwait(true))
                return;

            await Task.Delay(TimeSpan.FromSeconds(5)).ConfigureAwait(true);
            _ui.SetLamp(pbDCSwStatus, LampState.Green);

            // 3) HV Open
            if (!await ExecIpcOrStopAsync("HV Open", () => _device.HvRelayOpenAsync()).ConfigureAwait(true))
                return;

            _ui.SetLamp(pbHVStatus, LampState.Green);
            _ui.AppendLog("[MACRO] System Shutdown done");
        }

        private void StopMacroWithWarning(string message)
        {
            _ui.AppendLog("[MACRO] WARNING: " + message);
            try
            {
                MessageBox.Show(this, message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch { }
        }

        private async Task<bool> ExecIpcOrStopAsync(string name, Func<Task<CommandResult>> action)
        {
            var r = await ExecuteIpcWithWaitAsync(name, action, acquireTimeout: TimeSpan.FromSeconds(3)).ConfigureAwait(true);
            if (r == null || !r.Ok)
            {
                StopMacroWithWarning("IPC 指令失敗，程序停止");
                return false;
            }
            return true;
        }

        private async Task<bool> ExecPcsOrStopAsync(string name, Func<Task<CommandResult>> action)
        {
            var r = await ExecutePcsWithWaitAsync(name, action, acquireTimeout: TimeSpan.FromSeconds(3)).ConfigureAwait(true);
            if (r == null || !r.Ok)
            {
                StopMacroWithWarning("PCS 指令失敗，程序停止");
                return false;
            }
            return true;
        }

        private async Task<CommandResult> ExecuteIpcWithWaitAsync(string name, Func<Task<CommandResult>> action, TimeSpan acquireTimeout)
        {
            if (!_connect.IsIpcConnected)
                return CommandResult.Fail("IPC not connected");

            if (action == null)
                return CommandResult.Fail("No handler");

            var start = DateTime.Now;
            while (Interlocked.CompareExchange(ref _ipcIoBusy, 1, 0) != 0)
            {
                if (DateTime.Now - start > acquireTimeout)
                    return CommandResult.Fail("IPC IO busy");

                await Task.Delay(50).ConfigureAwait(true);
            }

            try
            {
                _ui.AppendLog("[IPC] " + name);
                return await action().ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
            finally
            {
                Interlocked.Exchange(ref _ipcIoBusy, 0);
            }
        }

        private async Task<CommandResult> ExecutePcsWithWaitAsync(string name, Func<Task<CommandResult>> action, TimeSpan acquireTimeout)
        {
            if (!_connect.IsPcsConnected)
                return CommandResult.Fail("PCS not connected");

            if (action == null)
                return CommandResult.Fail("No handler");

            var start = DateTime.Now;
            while (Interlocked.CompareExchange(ref _pcsIoBusy, 1, 0) != 0)
            {
                if (DateTime.Now - start > acquireTimeout)
                    return CommandResult.Fail("PCS IO busy");

                await Task.Delay(50).ConfigureAwait(true);
            }

            try
            {
                _ui.AppendLog("[PCS] " + name);
                return await action().ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
            finally
            {
                Interlocked.Exchange(ref _pcsIoBusy, 0);
            }
        }

        private async Task<bool> EnsurePcsFaultClearedAsync(int maxTries, TimeSpan waitAfterReset)
        {
            for (int i = 1; i <= maxTries; i++)
            {
                await Task.Delay(waitAfterReset).ConfigureAwait(true);

                if (TryParseInt(txtPCSFault.Text, out int fault) && fault == 0)
                    return true;

                if (i < maxTries)
                {
                    _ui.AppendLog($"[MACRO] PCS fault != 0, retry Alarm Reset ({i}/{maxTries})");
                    var r = await ExecutePcsWithWaitAsync("PCS Alarm Reset", () => _device.PcsAlarmResetAsync(), acquireTimeout: TimeSpan.FromSeconds(3)).ConfigureAwait(true);
                    if (r == null || !r.Ok)
                        return false;
                }
            }
            return false;
        }

        private async Task<bool> WaitForDcLineVAsync(double minV, TimeSpan timeout)
        {
            var start = DateTime.Now;
            while (DateTime.Now - start < timeout)
            {
                if (TryParseDouble(txtPCSDCLineV.Text, out double v) && v >= minV)
                    return true;

                await Task.Delay(200).ConfigureAwait(true);
            }

            return false;
        }

        private async Task<bool> HoldLampStateAsync(PictureBox pb, LampState expected, TimeSpan holdDuration)
        {
            var start = DateTime.Now;
            while (DateTime.Now - start < holdDuration)
            {
                if (GetLampState(pb) != expected)
                    return false;

                await Task.Delay(100).ConfigureAwait(true);
            }
            return true;
        }

        private LampState GetLampState(PictureBox pb)
        {
            return _ui.GetLampState(pb); // default palette
        }


        private static bool TryParseDouble(string s, out double v)
        {
            v = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;

            // 允許 123, 123.4, 123.45
            return double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out v)
                   || double.TryParse(s.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out v);
        }

        private static bool TryParseInt(string s, out int v)
        {
            v = 0;
            if (string.IsNullOrWhiteSpace(s)) return false;

            return int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out v)
                   || int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out v);
        }
        private void UpdateRackUi(int rackNo, string soc, string soh, string vMax, string vMin, string tMax, string tMin)
        {
            var targets = GetRackTargets(rackNo);
            if (targets == null) return;

            void apply()
            {
                targets.Soc.Text = soc;
                targets.Soh.Text = soh;
                targets.VMax.Text = vMax;
                targets.VMin.Text = vMin;
                targets.TMax.Text = tMax;
                targets.TMin.Text = tMin;
            }

            if (InvokeRequired) BeginInvoke((Action)apply);
            else apply();
        }

        private sealed class RackTargets
        {
            public TextBox Soc;
            public TextBox Soh;
            public TextBox VMax;
            public TextBox VMin;
            public TextBox TMax;
            public TextBox TMin;
        }

        private RackTargets GetRackTargets(int rackNo)
        {
            switch (rackNo)
            {
                case 1:
                    return new RackTargets
                    {
                        Soc = Rack1Soc,
                        Soh = Rack1Soh,
                        VMax = Rack1V_max,
                        VMin = Rack1V_min,
                        TMax = Rack1Temp_max,
                        TMin = Rack1Temp_min
                    };
                case 2:
                    return new RackTargets
                    {
                        Soc = Rack2Soc,
                        Soh = Rack2Soh,
                        VMax = Rack2V_max,
                        VMin = Rack2V_min,
                        TMax = Rack2Temp_max,
                        TMin = Rack2Temp_min
                    };
                case 3:
                    return new RackTargets
                    {
                        Soc = Rack3Soc,
                        Soh = Rack3Soh,
                        VMax = Rack3V_max,
                        VMin = Rack3V_min,
                        TMax = Rack3Temp_max,
                        TMin = Rack3Temp_min
                    };
                case 4:
                    return new RackTargets
                    {
                        Soc = Rack4Soc,
                        Soh = Rack4Soh,
                        VMax = Rack4V_max,
                        VMin = Rack4V_min,
                        TMax = Rack4Temp_max,
                        TMin = Rack4Temp_min
                    };
                default:
                    return null;
            }
        }
    }
}
