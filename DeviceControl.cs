using System;
using System.Threading.Tasks;
// 底層裝置命令層
namespace ZFO01_UI
{
    public sealed class CommandResult
    {
        public bool Ok { get; }
        public string Error { get; }

        private CommandResult(bool ok, string error)
        {
            Ok = ok;
            Error = error;
        }

        public static CommandResult Success() => new CommandResult(true, null);
        public static CommandResult Fail(string error) => new CommandResult(false, string.IsNullOrWhiteSpace(error) ? "Unknown error" : error);
    }

    public sealed class DeviceControl
    {
        private readonly ConnectManager _connect;

        public byte SlaveId { get; set; } = 1;

        // PreCharge
        public ushort PrechargeRegister { get; set; } = 8;
        public ushort PrechargeCloseValue { get; set; } = 7;
        public ushort PrechargeOpenValue { get; set; } = 0;

        // HV Close sequence: write 501=1 -> wait 10s -> write 503=1     
        public ushort HvAlarmResetRegister { get; set; } = 501;
        public ushort HvAlarmResetValue { get; set; } = 1;
        public ushort HvCommandRegister { get; set; } = 503;
        public ushort HvOpenValue { get; set; } = 2;
        public ushort HvCloseValue { get; set; } = 1;
        public int HvCloseDelayMs { get; set; } = 10_000;

        // DC Switch
        public ushort DcSwitchRegister { get; set; } = 5;
        public ushort DcSwitchOpenValue { get; set; } = 1;
        public ushort DcSwitchCloseValue { get; set; } = 2;

        // PCS
        public ushort PcsCommandRegister { get; set; } = 2000;

        // Alarm reset: write 2000=128 -> wait 5s -> write 2000=0
        public ushort PcsAlarmResetValueOn { get; set; } = 128;
        public ushort PcsAlarmResetValueOff { get; set; } = 0;
        public int PcsAlarmResetDelayMs { get; set; } = 5_000;
        public ushort PcsRunMicrogridValue { get; set; } = 1033; // 1024 + 1 + 8
        public ushort PcsStopMicrogridValue { get; set; } = 1024;
        public ushort PcsAcbSwRegister { get; set; } = 6;
        public ushort PcsAcbSwOpenValue { get; set; } = 2;
        public ushort PcsAcbSwCloseValue { get; set; } = 1;

        // PCS - Frequency adjust (2003)
        public ushort PcsFreqAdjustRegister { get; set; } = 2003;
        public ushort PcsFreqDownValue { get; set; } = 16;
        public ushort PcsFreqUpValue { get; set; } = 32;
        public ushort PcsFreqStopValue { get; set; } = 0;
        public int PcsFreqPulseMs { get; set; } = 1000;

        public DeviceControl(ConnectManager connect)
        {
            _connect = connect ?? throw new ArgumentNullException(nameof(connect));
        }

        public Task<CommandResult> PrechargeSwitchAsync(bool close)
        {
            if (!_connect.IsIpcConnected)
                return Task.FromResult(CommandResult.Fail("IPC not connected"));

            try
            {
                ushort value = close ? PrechargeCloseValue : PrechargeOpenValue;
                _connect.IpcClient.WriteSingleRegister(SlaveId, PrechargeRegister, value);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public Task<CommandResult> HvAlarmResetAsync()
        {
            if (!_connect.IsIpcConnected)
                return Task.FromResult(CommandResult.Fail("IPC not connected"));

            try
            {
                _connect.IpcClient.WriteSingleRegister(SlaveId, HvAlarmResetRegister, HvAlarmResetValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public Task<CommandResult> HvRelayOpenAsync()
        {
            if (!_connect.IsIpcConnected)
                return Task.FromResult(CommandResult.Fail("IPC not connected"));

            try
            {
                _connect.IpcClient.WriteSingleRegister(SlaveId, HvCommandRegister, HvOpenValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public Task<CommandResult> HvRelayCloseStep1Async()
        {
            if (!_connect.IsIpcConnected)
                return Task.FromResult(CommandResult.Fail("IPC not connected"));

            try
            {
                _connect.IpcClient.WriteSingleRegister(SlaveId, HvAlarmResetRegister, HvAlarmResetValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public Task<CommandResult> HvRelayCloseStep2Async()
        {
            if (!_connect.IsIpcConnected)
                return Task.FromResult(CommandResult.Fail("IPC not connected"));

            try
            {
                _connect.IpcClient.WriteSingleRegister(SlaveId, HvCommandRegister, HvCloseValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public async Task<CommandResult> HvRelayCloseAsync()
        {
            // 保留原本行為以兼容其他呼叫：step1 -> delay -> step2
            if (!_connect.IsIpcConnected)
                return CommandResult.Fail("IPC not connected");

            try
            {
                var r1 = await HvRelayCloseStep1Async().ConfigureAwait(false);
                if (r1 == null || !r1.Ok) return r1 ?? CommandResult.Fail("HvRelayClose step1 failed");

                await Task.Delay(HvCloseDelayMs).ConfigureAwait(false);

                var r2 = await HvRelayCloseStep2Async().ConfigureAwait(false);
                return r2 ?? CommandResult.Fail("HvRelayClose step2 failed");
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }

        public Task<CommandResult> DcSwitchOpenAsync()
        {
            if (!_connect.IsIpcConnected)
                return Task.FromResult(CommandResult.Fail("IPC not connected"));

            try
            {
                _connect.IpcClient.WriteSingleRegister(SlaveId, DcSwitchRegister, DcSwitchOpenValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public Task<CommandResult> DcSwitchCloseAsync()
        {
            if (!_connect.IsIpcConnected)
                return Task.FromResult(CommandResult.Fail("IPC not connected"));

            try
            {
                _connect.IpcClient.WriteSingleRegister(SlaveId, DcSwitchRegister, DcSwitchCloseValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public async Task<CommandResult> PcsAlarmResetAsync()
        {
            if (!_connect.IsPcsConnected)
                return CommandResult.Fail("PCS not connected");

            try
            {
                _connect.PcsClient.WriteSingleRegister(SlaveId, PcsCommandRegister, PcsAlarmResetValueOn);
                await Task.Delay(PcsAlarmResetDelayMs).ConfigureAwait(false);
                _connect.PcsClient.WriteSingleRegister(SlaveId, PcsCommandRegister, PcsAlarmResetValueOff);
                return CommandResult.Success();
            }
            catch (Exception ex)
            {
                return CommandResult.Fail(ex.Message);
            }
        }

        public Task<CommandResult> PcsRunMicrogridAsync()
        {
            if (!_connect.IsPcsConnected)
                return Task.FromResult(CommandResult.Fail("PCS not connected"));

            try
            {
                _connect.PcsClient.WriteSingleRegister(SlaveId, PcsCommandRegister, PcsRunMicrogridValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public Task<CommandResult> PcsStopMicrogridAsync()
        {
            if (!_connect.IsPcsConnected)
                return Task.FromResult(CommandResult.Fail("PCS not connected"));

            try
            {
                _connect.PcsClient.WriteSingleRegister(SlaveId, PcsCommandRegister, PcsStopMicrogridValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }
        public Task<CommandResult> PcsAcbSwOpenAsync()
        {
            return PcsAcbSwWriteAsync(PcsAcbSwOpenValue);
        }

        public Task<CommandResult> PcsAcbSwCloseAsync()
        {
            return PcsAcbSwWriteAsync(PcsAcbSwCloseValue);
        }

        private Task<CommandResult> PcsAcbSwWriteAsync(ushort value)
        {
            if (!_connect.IsPcsConnected)
                return Task.FromResult(CommandResult.Fail("PCS not connected"));

            try
            {
                _connect.PcsClient.WriteSingleRegister(SlaveId, PcsAcbSwRegister, value);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }

        public Task<CommandResult> PcsFreqStopAsync()
        {
            if (!_connect.IsPcsConnected)
                return Task.FromResult(CommandResult.Fail("PCS not connected"));

            try
            {
                _connect.PcsClient.WriteSingleRegister(SlaveId, PcsFreqAdjustRegister, PcsFreqStopValue);
                return Task.FromResult(CommandResult.Success());
            }
            catch (Exception ex)
            {
                return Task.FromResult(CommandResult.Fail(ex.Message));
            }
        }
        public async Task<CommandResult> PcsFreqPulseAsync(bool up)
        {
            if (!_connect.IsPcsConnected)
                return CommandResult.Fail("PCS not connected");

            ushort cmd = up ? PcsFreqUpValue : PcsFreqDownValue;

            try
            {
                _connect.PcsClient.WriteSingleRegister(SlaveId, PcsFreqAdjustRegister, cmd);
                await Task.Delay(PcsFreqPulseMs).ConfigureAwait(false);
                _connect.PcsClient.WriteSingleRegister(SlaveId, PcsFreqAdjustRegister, PcsFreqStopValue);
                return CommandResult.Success();
            }
            catch (Exception ex)
            {
                // Safety: try best to stop
                try { _connect.PcsClient?.WriteSingleRegister(SlaveId, PcsFreqAdjustRegister, PcsFreqStopValue); } catch { }
                return CommandResult.Fail(ex.Message);
            }
        }
    }
}
