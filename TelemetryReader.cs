using System;
//資料讀取/解析
namespace ZFO01_UI
{
    public sealed class UpsStatus
    {
        public ushort OutputI { get; set; }       // 133
        public ushort InputV { get; set; }        // 136
        public ushort OutputV { get; set; }       // 139
        public ushort OutputP { get; set; }       // 142
        public ushort RemainTime { get; set; }    // 143
        public ushort Soc { get; set; }           // 144
        public ushort OutputLoad { get; set; }    // 145
        public ushort BatteryV { get; set; }      // 146
    }

    public sealed class RackStatus
    {
        public int RackNo { get; set; }

        // SOC/SOH
        public int Soc { get; set; }          // %
        public int Soh { get; set; }          // %

        // Cell voltage
        public double CellVmax { get; set; }  // V
        public double CellVmin { get; set; }  // V

        // Cell temperature
        public int CellTmax { get; set; }     // °C
        public int CellTmin { get; set; }     // °C
    }

    public static class TelemetryReader
    {

        public const byte DefaultSlaveId = 1;

        public const ushort UpsStartAddress = 133;
        public const ushort UpsCount = 14;

        public const ushort PcsSummaryStartAddress = 2101;
        public const ushort PcsSummaryCount = 11;

        // Rack (Input registers)
        public const ushort RackStartAddressBase = 100;
        public const ushort RackAddressStride = 3000;
        public const ushort RackReadCount = 100;

        // PCS Summary
        public static ushort[] ReadPcsSummary(ModbusClient client, byte slaveId = 1, ushort startAddress = 2101, ushort count = 11)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            return client.ReadHoldingRegisters(slaveId, startAddress, count);
        }

        // UPS：回傳強型別 UpsStatus
        public static UpsStatus ReadUpsStatus(ModbusClient client, byte slaveId = 1, ushort startAddress = 133)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));

            // ReadHoldingRegisters(1, 133, 14)
            ushort[] regs = client.ReadHoldingRegisters(slaveId, startAddress, 14);
            if (regs == null || regs.Length < 14)
                throw new InvalidOperationException("UPS registers length < 14");

            // index = (addr - 133)
            return new UpsStatus
            {
                OutputI = regs[133 - 133],  // 0
                InputV = regs[136 - 133],   // 3
                OutputV = regs[139 - 133],  // 6
                OutputP = regs[142 - 133],  // 9
                RemainTime = regs[143 - 133], // 10
                Soc = regs[144 - 133],        // 11
                OutputLoad = regs[145 - 133], // 12
                BatteryV = regs[146 - 133],   // 13
            };
        }

        // Rack：回傳強型別 RackStatus
        public static RackStatus ReadRackStatus(ModbusClient client, int rackNo, byte slaveId = 1)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            if (rackNo < 1) throw new ArgumentOutOfRangeException(nameof(rackNo), "rackNo must be >= 1");

            // start = 100 + 3000*(rackNo-1), count=100
            ushort startAddress = (ushort)(RackStartAddressBase + RackAddressStride * (rackNo - 1));

            // NOTE: rack data uses Input Registers
            ushort[] regs = client.ReadInputRegisters(slaveId, startAddress, RackReadCount);
            return ParseRackStatus(regs, rackNo);
        }

        private static RackStatus ParseRackStatus(ushort[] regs, int rackNo)
        {
            if (regs == null) throw new InvalidOperationException("Rack registers is null");
            if (regs.Length < 30) throw new InvalidOperationException("Rack registers length < 30");

            // 欄位對應：
            // SOC = regs[18] (%)               SOH = regs[19] (%)
            // CVmax = regs[23] / 1000.0 (V)    CVmin = regs[25] / 1000.0 (V)
            // CTmax = regs[27] - 40 (°C)       CTmin = regs[29] - 40 (°C)
            return new RackStatus
            {
                RackNo = rackNo,
                Soc = regs[18],
                Soh = regs[19],
                CellVmax = regs[23] / 1000.0,
                CellVmin = regs[25] / 1000.0,
                CellTmax = regs[27] - 40,
                CellTmin = regs[29] - 40
            };
        }
    }
}
