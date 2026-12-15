using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeokilDIA.Data
{
    public enum DeokilMesInspectionResultPayloadFormat
    {
        DimesV3NineFieldsWithEmployeeId = 0,
        EightFieldsWithoutEmployeeIdProbe = 1
    }

    public class DeokilMesConfig
    {
        private const string SectionName = "DeokilMes";
        public const int DefaultInspectionResultTrCode = 95032;


        // 덕일 운전자는 TSM 로그인 전에 DIMES 연결 상태를 확인해야 한다.
        // 기존 저장 설정은 그대로 존중하고, 설정 파일이 없는 신규 설치만 자동 연결을 기본값으로 한다.
        public bool UseAutoStart { get; set; } = true;
        public bool UseMes { get; set; } = true;
        // 26.06.12 ssy 이엠포커스가 제공한 DIMES 개발서버 endpoint.
        // 신규 설치는 자동 연결하며, 현장 endpoint는 설정창에서 명시적으로 저장한다.
        public string Ip { get; set; } = "222.98.102.154";
        public int Port { get; set; } = 9000;
        public int ReconnectInterval { get; set; } = 1;
        // DIMES V3 p.4의 무응답 Polling(PacketID=0x10, TrCd=00000) 주기.
        // 실서버의 약 30초 idle 종료보다 충분히 짧게 유지한다. 0 이하는 비활성화다.
        public int PollingIntervalMilliseconds { get; set; } = 10000;
        public int Timeout { get; set; } = 3000;
        public int ResendCount { get; set; } = 2;
        public string EquipmentId { get; set; } = "";
        // DIMES V3 공식 사양은 TR95032와 사번을 포함한 9개 필드다.
        // 개발/구형 서버가 다른 프로시저 또는 사번 없는 형식을 배포한 경우에만
        // 현장 JSON에서 명시적으로 바꾸며 작업자 설정 UI에는 노출하지 않는다.
        public int InspectionResultTrCode { get; set; } = DefaultInspectionResultTrCode;
        public DeokilMesInspectionResultPayloadFormat InspectionResultPayloadFormat { get; set; } =
            DeokilMesInspectionResultPayloadFormat.DimesV3NineFieldsWithEmployeeId;
        public DeokilMesWorkflowConfig Workflow { get; set; } = new DeokilMesWorkflowConfig();
        public void Save()
        {
            DeokilAppConfig.Save(SectionName, this);
        }

        public static DeokilMesConfig Load()
        {
            DeokilMesConfig config = DeokilAppConfig.Load<DeokilMesConfig>(SectionName);
            if (string.Equals(config.EquipmentId, "L1250", StringComparison.OrdinalIgnoreCase))
            {
                config.EquipmentId = "";
            }
            if (config.Workflow == null) { config.Workflow = new DeokilMesWorkflowConfig(); }
            config.Workflow.EnsureDefaults();
            return config;
        }
    }
}

