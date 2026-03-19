// 設定/組態
namespace ZFO01_UI
{
    public sealed class DeviceEndpoint
    {
        public string Host { get; }
        public int Port { get; }

        public DeviceEndpoint(string host, int port)
        {
            Host = host;
            Port = port;
        }

        public static DeviceEndpoint DefaultIpc => new DeviceEndpoint("192.168.127.100", 502);

        public static DeviceEndpoint DefaultPcs => new DeviceEndpoint("192.168.127.231", 502);
    }
}
