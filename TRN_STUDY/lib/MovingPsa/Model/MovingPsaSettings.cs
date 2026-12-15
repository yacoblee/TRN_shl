using System.IO.Ports;

namespace MovingPsa.Model
{
    public sealed class MovingPsaSettings
    {
        public bool Enabled { get; set; }
        public MovingPsaTransferRoute TransferRoute { get; set; }
        public string PortName { get; set; }
        public int StationNo { get; set; }
        public int BaudRate { get; set; }
        public int DataBits { get; set; }
        public Parity Parity { get; set; }
        public StopBits StopBits { get; set; }
        public int TimeoutMs { get; set; }
        public int BridgeTcpPort { get; set; }
        public int BridgeTimeoutMs { get; set; }
        public bool AutoSendOnPsaSettingChange { get; set; }
        public bool AskSetupBeforeAutoRun { get; set; }

        // 작업자용 주기 상태 로그 설정.
        // Connect/Send/AutoRun/READ 같은 통신 이벤트는 로그 줄로 저장하지 않고,
        // 이 설정의 인터벌에 맞춘 Periodic Status만 저장합니다.
        public bool UsePeriodicLog { get; set; }
        public int LogSaveIntervalSec { get; set; }

        public MovingPsaSettings()
        {
            Enabled = false;
            TransferRoute = MovingPsaTransferRoute.BridgeOnly;
            PortName = string.Empty;
            StationNo = 2;
            BaudRate = 19200;
            DataBits = 8;
            Parity = Parity.None;
            StopBits = StopBits.One;
            TimeoutMs = 1500;
            BridgeTcpPort = 28765;
            BridgeTimeoutMs = 800;
            AutoSendOnPsaSettingChange = true;
            AskSetupBeforeAutoRun = true;
            UsePeriodicLog = true;
            LogSaveIntervalSec = 60;
        }

        public void Normalize()
        {
            if ((int)TransferRoute < 0 || (int)TransferRoute > 2)
            {
                TransferRoute = MovingPsaTransferRoute.BridgeOnly;
            }

            PortName = string.IsNullOrWhiteSpace(PortName) ? string.Empty : PortName.Trim();

            if (StationNo < 0) StationNo = 0;
            if (StationNo > 99) StationNo = 99;
            if (BaudRate <= 0) BaudRate = 19200;
            if (DataBits != 7 && DataBits != 8) DataBits = 8;
            if (TimeoutMs <= 0) TimeoutMs = 1500;
            if (BridgeTcpPort <= 0 || BridgeTcpPort > 65535) BridgeTcpPort = 28765;
            if (BridgeTimeoutMs <= 0) BridgeTimeoutMs = 800;
            if (LogSaveIntervalSec <= 0) LogSaveIntervalSec = 60;
            if (LogSaveIntervalSec > 3600) LogSaveIntervalSec = 3600;
        }
    }
}
