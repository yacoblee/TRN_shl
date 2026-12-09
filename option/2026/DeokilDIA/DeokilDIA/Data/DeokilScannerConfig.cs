using Newtonsoft.Json;
using System.ComponentModel;

namespace DeokilDIA.Data
{
    public enum DeokilScannerProfile
    {
        KeyenceExternalInput = 1,
        PlcBarcode = 4
    }

    public class DeokilScannerConfig
    {
        private const string SectionName = "DeokilScanner";


        public bool IsPassiveMode { get; set; } = false;
        // 덕일 운전자는 TSM 로그인 전에 코드리더 연결 상태를 확인해야 한다.
        // 기존 저장 설정은 그대로 존중하고, 설정 파일이 없는 신규 설치만 자동 연결을 기본값으로 한다.
        public bool UseAutoStart { get; set; } = true;
        public bool UseBarcode { get; set; } = true;
        public string Ip { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 9004;
        public int ReconnectInterval { get; set; } = 1;
        // TN1176/TN1177의 기존 PLC 바코드 수신 경로를 기본으로 한다.
        [DefaultValue(DeokilScannerProfile.KeyenceExternalInput)]
        [JsonProperty(DefaultValueHandling = DefaultValueHandling.Populate)]
        public DeokilScannerProfile ScannerProfile { get; set; } =
            DeokilScannerProfile.PlcBarcode;
        // 일부 Keyence 구성은 판독할 때마다 TRN server에 접속하여 한 건을 보내고 종료한다.
        // 이 경우 정상적인 연결 종료가 방금 수신한 PCB 승인을 취소하지 않도록 한다.
        public bool IsConnectionPerRead { get; set; } = false;


        public void Save()
        {
            DeokilAppConfig.Save(SectionName, this);
        }

        public static DeokilScannerConfig Load()
        {
            var config = DeokilAppConfig.Load<DeokilScannerConfig>(SectionName, "DeokilCognex");
            if ((int)config.ScannerProfile == 0)
            {
                config.ScannerProfile = DeokilScannerProfile.KeyenceExternalInput;
                config.Save();
            }
            return config;
        }
    }
}

