using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow
{
    public class PREF2 : IPREF2
    {
        #region static
        private static PREF2 _Preference;
        private static object _getLocker = new object();
        private static object _setLocker = new object();
        private static string _filepath = "Settings\\pref2.dat";

        public static PREF2 Get
        {
            get
            {
                if (_Preference == null)
                {
                    lock (_getLocker)
                    {
                        JSON.FrJsonFile(out _Preference, _filepath);
                        if (_Preference == null)
                        {
                            _Preference = new PREF2();
                        }
                    }
                }
                return _Preference;
            }
        }

        public static void Set()
        {
            if (_Preference != null)
            {
                lock (_setLocker)
                {
                    JSON.ToJsonFile(_Preference, _filepath);
                }
            }
        }
        #endregion

        public bool Opt_DisableAutoStopWhenPcbExists { get; set; } = false;

        public string JobDirPath => Path.GetDirectoryName(PREF.Get().SetCurrentJobFileName);

        //public string[] JobNames
        //{
        //    get
        //    {
        //        if (!Directory.Exists(JobDirPath))
        //            return null;
        //        var fileNameArray = Directory.GetFiles(JobDirPath, "*" + REF.JOB_FILE_EXTENSION);
        //        if (fileNameArray == null)
        //            return null;
        //        if (fileNameArray.Length < 0)
        //            return null;

        //        var list = new List<string>();
        //        foreach (string name in fileNameArray)
        //        {
        //            if (System.IO.File.GetAttributes(name) != FileAttributes.Hidden)
        //            {
        //                list.Add(Path.GetFileName(name));
        //            }
        //        }

        //        return list.ToArray();
        //    }
        //}

        //public string[] JobNamesNoExt => JobDirPath.GetFileNamesNoExt("*.tsm");

        public bool SleepModeEnabled { get; set; } = false;

        public bool EnabledFlashingUI { get; set; } = false;

        public bool EnabledDisplayOutOfRange { get; set; } = false;

        public bool EnableDisplay_SMEMA { get; set; }

        public bool EnableDisplay_TC { get; set; }

        public bool EnableDisplay_N2 { get; set; }

        /// <summary>
        /// Enabel the rpm display of the blower motor.
        /// </summary>
        public bool UseRPMS { get; set; }

        public bool RPMS_IsVisible { get; set; }

        public bool RPMS_EnableCoolMotors { get; set; }

        public bool RPMS_HideValues { get; set; }

        public bool RPMS_UseBot { get; set; } = true;

        /// <summary>
        /// Enable the % display of the heater outputs.
        /// </summary>
        public bool HO_Enabled { get; set; }

        public bool HO_IsVisible { get; set; }

        /// <summary>
        /// FMS Circulating Motors
        /// </summary>
        public bool[] FMSOverheat_EnableMotors { get; set; } = new bool[3];

        /// <summary>
        /// FMS cooling motors
        /// </summary>
        public bool[] FMSMotion_EnableMotors { get; set; } = new bool[6];

        public bool[] UseAutoCleaningMotors { get; set; } = new bool[2];

        public bool SamsungTowerLamp { get; set; }

        public bool HaengsungEnabled { get; set; } = false;

        public string HaengSungLogDirPath { get; set; } = @"C:\HaengSung";

        public int HaengsungLogInterval { get; set; } = 10;

        public int ConveyorLength { get; set; } = 0;

        public int DistanceSensorEntryZone_mm { get; set; } = 0;

        public int DistanceSensorExitZone_mm { get; set; } = 0;

        public bool OPT_UseYokokawaN2Controller { get; set; } = true;


        // 260307 jdh 전시회
        public bool AutoN2Concentration { get; set; } = false;

        // 260716 lkb 삼현 은일장비와 폭정보 송수신
        public bool UseEunilInterface { get; set; } = false;

        // 261020 TRN N2발란스 기능 적용
        public bool UseN2BalanceMode { get; set; } = false;

        // 261105 jdh 삼성전자 흡입형 f82sW 이머전시1~4, 과열알람1~2, 도어 Open시 메세지 박스 등장하는 기능
        public bool UseInterlockMessageBoxSuctionType { get; set; } = false;
       
        // 261111 체인오일 자동급유 옵션 개발
        public bool UseAutoOilLubricattion { get; set; } = false;

        // 260727 jdh
        public bool UseRppmConnectAlarmTimer { get; set; } = false;
        public bool UseRtpmConnectAlarmTimer { get; set; } = false;

        // 261008 jdh 삼성전자 온양 흡입형 리플로우 설정창에서 순차기동 옵션 설정 못하게 하는 기능 추가
        public bool LockSequentialStartupSetting { get; set; } = false;

        public int CvsTolerancePercent { get; set; } = 10;

        public bool UseFmsTempMonitoring { get; set; } = false;

        public bool NewPcbDropSettingsUsed { get; set; } = false;

        /// <summary>
        /// 엔코더의 [pulse/rotation] = 엔코더 1바퀴 당 펄스 수.
        /// </summary>
        public decimal Encoder_PulsePerRotation { get; set; } = 360m;        // 360 pulse/rot

        /// <summary>
        /// 엔코더의 [mm/rotation] = 엔코더 1바퀴 당 컨베이어 이동 거리.
        /// </summary>
        public decimal Encoder_DistancePerRotation { get; set; } = 36.38m;     // 36.38 mm/rot

        /// <summary>
        /// [pulse/rot] ÷ [mm/rot] = [pulse/mm] = 컨베이어 이동 거리 1mm 당 엔코더 펄스 수.
        /// </summary>
        public decimal PulsePerDistance => Encoder_PulsePerRotation / Encoder_DistancePerRotation;

        /// <summary>
        /// [mm] ÷ [bit] = [mm/bit]; 낙하에러 감지 위치는 500 bit 고정.
        /// </summary>
        public decimal DistancePerBit => (decimal)ConveyorLength / 500m;

        /// <summary>
        /// [pulse/mm] * [mm/bit] = [pulse/bit]
        /// </summary>
        public decimal PulsePerBit => DistancePerBit * PulsePerDistance;

        public bool UseTurningOffTowerLampInManualMode { get; set; }

        public bool ShowBigPcbIcon { get; set; }

        public int BigPcbIconHeight => 58;

        public int BigPcbIconWidth => 58;

        public decimal[] ExitZoneSettingLimits { get; set; } = { 0, 350 };

        public bool UseAlarmLevels2 { get; set; } = false;

        public string GetJobFilePath(string jobNameNoExt)
        {
            return Path.Combine(JobDirPath, $"{jobNameNoExt}.tsm");
        }

        public int LogRetentionDays { get; set; } = 30;

        public bool DebugLogEnabled { get; set; } = true;

        public bool UseFamecsAutoCvwChange { get; set; }

        public bool UseVerifyCvs { get; set; }

        public bool UseEcMonitorHeaters { get; set; }

        public bool UseEcMonitorMotors { get; set; }

        public bool UseExitZone { get; set; } = false;

        public string ExitZoneName { get; set; } = "Exit";

        public int CountAllZone => PREF.Get().NumEntireZone;

        public int CountHeatZone => PREF.Get().NumHeatZone;

        public int CountCoolZone => PREF.Get().NumCoolZone;

        public int CountEntryZone => PREF.Get().NumEntryZone;

        public int CountExitZone => UseExitZone ? 1 : 0;

        public int CountHeatTopZone => PREF.Get().SetZoneNo;

        public int IndexCoolZone => PREF.Get().IdxCoolZone;

        public int IndexEntryZone => PREF.Get().IdxEntryZone;

        public int IndexExitZone => PREF.Get().NumHeatZone + PREF.Get().NumEntryZone + PREF.Get().NumCoolZone;

        public bool Plc2Enabled { get; set; }

        public string PortName_Plc2 { get; set; }

        public int LogInterval_Plc2 { get; set; } = 60;

        #region Company Type

        public bool UseSLSeongseoHermes => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SLSeongSeo;

        public bool IsHaengSung => PREF.Get().CompanyIndex == (int)PREF.COMPANY.HAENGSUNG;

        public bool IsPJE => PREF.Get().CompanyIndex == (int)PREF.COMPANY.PJE;

        public bool IsKS2 => PREF.Get().CompanyIndex == (int)PREF.COMPANY.KS2;

        public bool IsWinpac => PREF.Get().CompanyIndex == (int)PREF.COMPANY.WINPAC;

        public bool IsMobase => PREF.Get().CompanyIndex == (int)PREF.COMPANY.MOBASE;

        public bool IsPungsan => PREF.Get().CompanyIndex == (int)PREF.COMPANY.PUNGSAN;

        public bool IsSamsungWafer => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SamsungWaferTRN3A124S;

        public bool IsSamsungGwangJu => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SamsungGwangJu;

        /// <summary>
        /// 삼성전자 온양 2라인 LSC의 FDC 사양 사용.
        /// LDO 폴더에 추가 저장.
        /// </summary>
        public bool IsSSOY_FC_LSC_FDC2 => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SE_FDC_V2;

        /// <summary>
        /// [N70-B82SW (일반형)] 삼성전자 온양 플립칩 FDC ver.1.
        /// </summary>
        public bool IsSsOyFlipChipFdc1_Std => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SEOY_FC_STD_FDC1_N70B82SW;

        /// <summary>
        /// [N70-F82SW (흡입형)] 삼성전자 온양 플립칩. FDC ver.1.
        /// </summary>
        public bool IsSsOyFlipChipFdc1_Sct => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SEOY_FC_SCT_FDC1_N70F82SW;

        /// <summary>
        /// [N70-B82SW (일반형)] 삼성전자 온양 플립칩. FDC ver.2. 
        /// 1분에 1번씩 FDC 파일을 생성한다.
        /// </summary>
        public bool IsSsOyFlipChipFdc2_Std => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SEOY_FC_STD_FDC2_N70B82SW;

        /// <summary>
        /// [N70-F82SW (흡입형)] 삼성전자 온양 플립칩. FDC ver.2. 
        /// 1분에 1번씩 FDC 파일을 생성한다.
        /// </summary>
        public bool IsSsOyFlipChipFdc2_Sct => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SEOY_FC_SCT_FDC2_N70F82SW;

        public bool IsLGEP => PREF.Get().CompanyIndex == (int)PREF.COMPANY.LGEP;

        public bool IsAjinextek => PREF.Get().CompanyIndex == (int)PREF.COMPANY.Ajinextek;

        public bool IsHanwhaPrecisionMachinery => PREF.Get().CompanyIndex == (int)PREF.COMPANY.HanwhaPrecisionMachinery;

        public bool IsJLTech => PREF.Get().CompanyIndex == (int)PREF.COMPANY.JLTech;

        public bool IsEcocabMx => PREF.Get().CompanyIndex == (int)PREF.COMPANY.EcocabMx;

        public bool IsBomare => PREF.Get().CompanyIndex == (int)PREF.COMPANY.Bomare;

        public bool IsSamsungMedison => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SamsungMedison;

        public bool IsHanYangSC => PREF.Get().CompanyIndex == (int)PREF.COMPANY.HanYangSemiconductor;

        public bool IsSamsungCheonanAvpPlpTRN3A124SW => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SamsungCheonanAVP;

        public bool IsSkHynixIcheon => PREF.Get().CompanyIndex == (int)PREF.COMPANY.IsSkHynixIcheon;

        public bool IsLgitGwangju => PREF.Get().CompanyIndex == (int)PREF.COMPANY.LgitGwangju;

        public bool IsSKH_ICN_2F_N70E103M => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SKH_ICN_2F_N70E103M;

        public bool IsTATA => PREF.Get().CompanyIndex == (int)PREF.COMPANY.TATA;

        public bool IsDKT => PREF.Get().CompanyIndex == (int)PREF.COMPANY.DKT;

        public bool IsDeokilDIA => PREF.Get().CompanyIndex == (int)PREF.COMPANY.DeokilDIA;


        public bool IsIljinElectronicsIcheon => PREF.Get().CompanyIndex == (int)PREF.COMPANY.IljinElectronicsIcheon;

        // 260923 jdh
        public bool IsDongAElectricParts => PREF.Get().CompanyIndex == (int)PREF.COMPANY.DongAElectricParts;

        public bool IsSTD_TSM => PREF.Get().CompanyIndex == (int)PREF.COMPANY.STD_TSM;

        public bool isSamHyun => PREF.Get().CompanyIndex == (int)PREF.COMPANY.SamHyun;

        public bool isNamuga_Vina => PREF.Get().CompanyIndex == (int)PREF.COMPANY.Namuga_Vina;

        #endregion

        public bool IsCvw1Enabled => 1 <= PREF.Get().CvwNum;

        public bool IsCvw2Enabled => 2 <= PREF.Get().CvwNum;

        public bool IsCvs1Enabled => 1 <= PREF.Get().CvsNum;

        public bool IsCvs2Enabled => 2 <= PREF.Get().CvsNum;

        /// <summary>
        /// 온도 안정화 지연시간
        /// </summary>
        public int TemperatureStabilizationDelayCheckTimeMinutes { get; set; } = 40;

        public int CountBlower => PREF.Get().BmsNum;
        public int CountCvs => PREF.Get().CvsNum;
        public int CountCvw => PREF.Get().CvwNum;
        public int CountAcw => PREF.Get().AcwCnt;
        public int CountLane => PREF.Get().SetPWBMonitor;

        public bool IsSmemaIntervalSec { get; set; } = true;

        public bool PpmUnitOption { get; set; } = false;

        public bool UseConfirmationMessageForCvw { get; set; } = true;
        public bool UseConfirmationMessageForAcw { get; set; } = true;

        public decimal[] ActiveDurationsOfBwdBA { get; set; } = new decimal[4] { 3, 3, 3, 3 };

        /// <summary>
        /// 26.03.28 lkb 전시회 에너지 슬립 모드
        /// </summary>
        public bool isSleepMode { get; set; } = false;

        public int energyPercent { get; set; } = 60;
        public bool isN2Block { get; set; } = false;

        public string energySleepModePassword { get; set; } = "1111";

        // Moving PSA / LS PLC option
        // UseExternalPSA는 이전 패치 호환용 alias로 유지합니다.
        private bool _useMovingPSA = false;

        public bool UseMovingPSA
        {
            get { return _useMovingPSA; }
            set { _useMovingPSA = value; }
        }

        public string MovingPSAAccessPassword { get; set; } = "1111";

        [Obsolete("Use UseMovingPSA instead.")]
        public bool UseExternalPSA
        {
            get { return _useMovingPSA; }
            set { _useMovingPSA = value; }
        }

        // 외부 PSA 전송 경로입니다.
        // 0 = ESP_CSharp bridge only. Reflow가 COM 포트를 직접 열지 않습니다.
        // 1 = Direct COM selected port only. 사용자가 선택한 ExternalPSAPortName만 사용합니다.
        // 2 = Bridge first, then Direct COM selected port fallback. (기본값, RS-485 1선 환경)
        //     ESP_CSharp 가 실행 중이면 그쪽을 통해 전송하고, 종료되어 있으면 Reflow 가 직접 COM 을 엽니다.
        //     자동 COM 스캔은 하지 않으므로 ExternalPSAPortName 이 미리 선택되어 있어야 합니다.
        public int ExternalPSATransferRoute { get; set; } = 2;

        // 기존 설정 호환용입니다. 새 코드는 ExternalPSATransferRoute를 우선 사용합니다.
        public bool ExternalPSABridgeFirst { get; set; } = true;

        // 옛 NamedPipe 명. 호환을 위해 유지하지만 새 코드는 TCP 를 사용합니다.
        public string ExternalPSABridgePipeName { get; set; } = "TSM_EXTERNAL_PSA_BRIDGE";

        // Bridge 연결 시도 timeout (ms). TCP connect 시도 시간.
        // 800ms 면 ESP_CSharp 가 살아있을 때 안전하게 응답을 받고,
        // 종료된 상태에서도 Direct COM fallback 까지의 추가 지연이 1초 미만으로 유지됩니다.
        public int ExternalPSABridgeTimeoutMs { get; set; } = 800;

        // ESP_CSharp Bridge TCP 포트.
        // IANA 미할당, Reflow 의 다른 옵션 포트(7682/8080/8808/9090/9999/20000/20001/50000)와 겹치지 않습니다.
        // 127.0.0.1 루프백에만 바인딩하므로 방화벽 영향이 없습니다.
        public int ExternalPSABridgeTcpPort { get; set; } = 28765;

        // Reflow 운전/설정 변경 흐름에서 외장 PSA로 자동 전송할지 여부입니다.
        // 현장 자동 적용이 필요하면 true, TEST 버튼 위주 검증이면 false로 두십시오.
        public bool ExternalPSAAutoSendOnPsaSettingChange { get; set; } = true;

        // Setup 화면 [확인]/[적용] 시 즉시 전송할지 여부입니다.
        // 저장만 하고 통신은 [설정 전송 TEST]로 검증하려면 false가 안전합니다.
        public bool ExternalPSASendOnSetupApply { get; set; } = false;

        // 안전상 자동 COM 스캔은 기본 사용하지 않습니다.
        // Reflow에 연결된 다른 모듈 COM을 선점할 수 있으므로 직접 선택한 포트만 사용하십시오.
        public bool ExternalPSAAutoScanComPort { get; set; } = false;
        public int ExternalPSAPortScanTimeoutMs { get; set; } = 300;

        public string ExternalPSAPortName { get; set; } = string.Empty;
        public int ExternalPSAStationNo { get; set; } = 2;
        public int ExternalPSATimeoutMs { get; set; } = 1500;

        // Direct COM 경로의 재시도 횟수.
        // 시뮬레이터/실장비에서 첫 시도가 실패하면 두 번째도 실패할 가능성이 높고, 그동안 UI 가 길게 멈춰 보입니다.
        // 빠른 사용자 피드백을 위해 기본을 0(재시도 없음) 으로 둡니다.
        public int ExternalPSARetryCount { get; set; } = 0;

        // 외부 PSA RS-485 시리얼 파라미터.
        // 기본값은 ESP_CSharp PSA(SerialPortSettings.CreateDefault) 와 동일합니다.
        //   BaudRate = 19200
        //   DataBits = 8
        //   Parity   = 0 (None)
        //   StopBits = 1 (One)
        // 기존 빌드는 Parity=Even 으로 하드코딩되어 있어 현장 PSA PLC 가 None 으로 세팅된 경우
        // 응답이 오지 않아 설정값이 적용되지 않는 문제가 발생했습니다. 현장 PLC 설정에 맞추어 조정하십시오.
        public int ExternalPSABaudRate { get; set; } = 19200;
        public int ExternalPSADataBits { get; set; } = 8;

        // System.IO.Ports.Parity enum 정수값.
        // 0=None, 1=Odd, 2=Even, 3=Mark, 4=Space. 기본은 None.
        public int ExternalPSAParity { get; set; } = 0;

        // System.IO.Ports.StopBits enum 정수값.
        // 0=None(사용 안 함), 1=One, 2=Two, 3=OnePointFive. 기본은 One.
        public int ExternalPSAStopBits { get; set; } = 1;

        // RS-485 프레임 사이 최소 대기(ms). ESP_CSharp 기본은 30. 일부 PLC 는 50~100 이 필요합니다.
        public int ExternalPSAInterFrameDelayMs { get; set; } = 30;

        // 외부 PSA LS PLC 주소
        public int ExternalPSASwingTimeAddress { get; set; } = 3010;
        public int ExternalPSAVentTimeAddress { get; set; } = 3011;
        public int ExternalPSAVentDelayTimeAddress { get; set; } = 3012;
        public int ExternalPSAEqTimeAddress { get; set; } = 3013;
        public int ExternalPSASwingDelayTimeAddress { get; set; } = 3014;

        public int ExternalPSACommandAddress { get; set; } = 961;
        public int ExternalPSACommandValue { get; set; } = 2;

        // 실제 read-back은 D4512보다 D1000을 우선 권장합니다.
        // D1000=650이면 65.0초입니다.
        public int ExternalPSASwingReadBackAddress { get; set; } = 1000;

        // D234가 유효하지 않을 때 쓸 기본값
        public int ExternalPSAVentDelayTimeSec { get; set; } = 0;
        public int ExternalPSAEqTimeSec { get; set; } = 5;
        public int ExternalPSASwingDelayTimeSec { get; set; } = 1;

        // Moving PSA 전용 적용값입니다. Built-in PSA의 PREF.Get().PSASettingIndex 및 D234 cache와 분리해서 저장합니다.
        public int MovingPSASettingIndex { get; set; } = 0;
        public int MovingPSASwingTimeSec { get; set; } = 65;
        public int MovingPSAVentTimeSec { get; set; } = 59;
        public bool MovingPSAAutoCalculateVentTime { get; set; } = true;
        public int MovingPSAVentDelayTimeSec { get; set; } = 0;
        public int MovingPSAEqTimeSec { get; set; } = 5;
        public int MovingPSASwingDelayTimeSec { get; set; } = 1;
        public int MovingPSAO2Ppm { get; set; } = 0;

        // 자동운전 진입 전에 Moving PSA 창이 닫혀 있으면 설정 확인 여부를 묻습니다.
        public bool MovingPSAAskSetupBeforeAutoRun { get; set; } = true;

        // Moving PSA 작업자용 주기 상태 로그 설정입니다. 이벤트 로그는 즉시 저장됩니다.
        public bool MovingPSAUsePeriodicLog { get; set; } = true;
        public int MovingPSALogSaveIntervalSec { get; set; } = 60;
        public string N2ModeName { get; set; } = "N2 MODE";

        /// <summary>
        /// 260819 lkb 로그 보관기간 사용여부
        /// </summary>
        public bool useNewLogRetentionDays { get; set; } = false;
        /// <summary>
        /// 260819 lkb 로그 보관기간 설정
        /// </summary>
        public int NewLogRetentionDays { get; set; } = 0;

        #region Alarm Guide

        /// <summary>
        /// 현재 MMI에서 사용하는 최대 알람 ID
        /// 
        /// Alarms 클래스에는 ID 0부터 66까지
        /// 총 67개의 알람이 등록되어 있다.
        /// </summary>
        private const int MAX_ALARM_GUIDE_ID = 66;

        /// <summary>
        /// 알람 원인 및 조치 기능 사용 여부
        /// 
        /// false:
        /// - 알람 메시지 창에서 원인 및 조치 버튼을 숨긴다.
        /// 
        /// true:
        /// - 알람 메시지 창에서 원인 및 조치 버튼을 표시한다.
        /// </summary>
        public bool UseAlarmGuide { get; set; } = false;

        /// <summary>
        /// 알람별 원인 및 조치 정보 목록
        ///
        /// public 자동 속성으로 선언하여
        /// Settings\pref2.dat에 직접 저장하고 복원한다.
        /// </summary>
        public List<AlarmGuideInfo> AlarmGuides { get; set; } = new List<AlarmGuideInfo>();

        /// <summary>
        /// 알람 ID 0~66에 대한 기본 원인 및 조치 목록을 생성한다.
        /// 
        /// 원인이나 조치 내용이 정의되지 않은 경우
        /// 빈 문자열("")을 저장한다.
        /// </summary>
        /// <returns>기본 원인 및 조치 목록</returns>
        private List<AlarmGuideInfo> CreateDefaultAlarmGuides()
        {
            var result = new List<AlarmGuideInfo>();

            for (int alarmId = 0; alarmId <= MAX_ALARM_GUIDE_ID; alarmId++)
            {
                result.Add(
                    new AlarmGuideInfo(
                        alarmId,
                        GetDefaultAlarmCause(alarmId),
                        GetDefaultAlarmAction(alarmId)));
            }

            return result;
        }

        /// <summary>
        /// 저장된 알람 가이드 목록을 확인하고
        /// 누락된 알람 ID만 XML 기본값으로 추가한다.
        /// </summary>
        private void EnsureAlarmGuides()
        {
            if (AlarmGuides == null) AlarmGuides = new List<AlarmGuideInfo>();

            for (int alarmId = 0; alarmId <= MAX_ALARM_GUIDE_ID; alarmId++)
            {
                bool exists = false;

                for (int i = 0; i < AlarmGuides.Count; i++)
                {
                    AlarmGuideInfo guide = AlarmGuides[i];

                    if (guide != null && guide.AlarmId == alarmId)
                    {
                        exists = true;
                        break;
                    }
                }

                // 저장된 항목은 수정하지 않고 누락된 항목만 기본값으로 추가한다.
                if (!exists)
                {
                    AlarmGuides.Add(
                        new AlarmGuideInfo(
                            alarmId,
                            GetDefaultAlarmCause(alarmId),
                            GetDefaultAlarmAction(alarmId)));
                }
            }

            // 최초로 기본 항목을 생성한 경우 현재 언어를 기록한다.
            if (AlarmGuideLanguage < 0) AlarmGuideLanguage = PREF.Get().Language;
        }

        /// <summary>
        /// 실제 Alarm.ID를 기준으로 저장된 원인 및 조치 정보를 조회한다.
        /// </summary>
        public AlarmGuideInfo GetAlarmGuide(int alarmId)
        {
            if (alarmId < 0 || alarmId > MAX_ALARM_GUIDE_ID) return new AlarmGuideInfo(alarmId, "", "");

            EnsureAlarmGuides();

            for (int i = 0; i < AlarmGuides.Count; i++)
            {
                AlarmGuideInfo guide = AlarmGuides[i];
                if (guide != null && guide.AlarmId == alarmId) return guide;
            }

            AlarmGuideInfo newGuide = new AlarmGuideInfo(
                alarmId,
                GetDefaultAlarmCause(alarmId),
                GetDefaultAlarmAction(alarmId));

            AlarmGuides.Add(newGuide);

            return newGuide;
        }

        /// <summary>
        /// 알람 원인 및 조치 내용을 메모리에 반영한다.
        /// </summary>
        public void SetAlarmGuide(int alarmId, string cause, string action)
        {
            if (alarmId < 0 || alarmId > MAX_ALARM_GUIDE_ID) return;

            AlarmGuideInfo guide = GetAlarmGuide(alarmId);

            guide.Cause = cause ?? "";
            guide.Action = action ?? "";
        }

        // <summary>
        /// 알람 ID에 해당하는 기본 발생 원인을 반환한다.
        ///
        /// 현재 설정된 언어에 해당하는 Langs 리소스에서
        /// 알람 발생 원인을 조회한다.
        ///
        /// 원인 내용이 정의되지 않았거나 리소스 조회에 실패하면
        /// 빈 문자열("")을 반환한다.
        /// </summary>
        /// <param name="alarmId">실제 Alarm.ID 값</param>
        /// <returns>기본 알람 발생 원인</returns>
        private string GetDefaultAlarmCause(int alarmId)
        {
            try
            {
                // Alarm.ID 50은 PLC 통신 에러이므로 별도 리소스를 사용한다.
                if (alarmId == 50) return Langs.MESSAGE_COMMUNICATION_ERROR_CAUSE ?? "";

                // Alarm.ID 0~49는 AL0001~AL0050에 대응하므로 1을 더한다.
                int resourceId = alarmId <= 49 ? alarmId + 1 : alarmId;

                // 현재 정의된 알람 범위를 벗어나면 빈 문자열을 반환한다.
                if (resourceId < 1 || resourceId > 66) return "";

                string resourceKey = string.Format("ALARM_CAUSE_{0:000}", resourceId);
                string cause = Langs.ResourceManager.GetString(resourceKey, Langs.Culture);

                return cause ?? "";
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// 알람 ID에 해당하는 기본 조치 방법을 반환한다.
        ///
        /// 현재 설정된 언어에 해당하는 Langs 리소스에서
        /// 알람 조치 방법을 조회한다.
        ///
        /// 조치 내용이 정의되지 않았거나 리소스 조회에 실패하면
        /// 빈 문자열("")을 반환한다.
        /// </summary>
        /// <param name="alarmId">실제 Alarm.ID 값</param>
        /// <returns>기본 알람 조치 방법</returns>
        private string GetDefaultAlarmAction(int alarmId)
        {
            try
            {
                // Alarm.ID 50은 PLC 통신 에러이므로 별도 리소스를 사용한다.
                if (alarmId == 50) return Langs.MESSAGE_COMMUNICATION_ERROR_ACTION ?? "";

                // Alarm.ID 0~49는 AL0001~AL0050에 대응하므로 1을 더한다.
                int resourceId = alarmId <= 49 ? alarmId + 1 : alarmId;

                // 현재 정의된 알람 범위를 벗어나면 빈 문자열을 반환한다.
                if (resourceId < 1 || resourceId > 66) return "";

                string resourceKey = string.Format("ALARM_ACTION_{0:000}", resourceId);
                string action = Langs.ResourceManager.GetString(resourceKey, Langs.Culture);

                return action ?? "";
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// 현재 저장된 모든 원인 및 조치 내용을
        /// 현재 언어 기준의 기본값으로 초기화한다.
        /// 
        /// 기존에 사용자가 수정한 내용이 삭제되므로
        /// 관리자용 라이브러리 화면에서만 호출해야 한다.
        /// </summary>
        public void ResetAlarmGuidesToDefault()
        {
            // 현재 설정 언어의 기본 원인 및 조치 목록을 새로 생성한다.
            AlarmGuides = CreateDefaultAlarmGuides();

            // 기본값을 생성한 현재 언어를 저장한다.
            AlarmGuideLanguage = PREF.Get().Language;

            // Settings\pref2.dat에 초기화된 내용을 저장한다.
            PREF2.Set();
        }

        /// <summary>
        /// 현재 알람 가이드가 생성된 언어 번호
        ///
        /// 기존 pref2.dat에는 해당 값이 없으므로
        /// 최초 확인 시 갱신되도록 기본값을 -1로 설정한다.
        /// </summary>
        public int AlarmGuideLanguage { get; set; } = -1;

        /// <summary>
        /// 현재 설정 언어와 알람 가이드 생성 언어를 비교한다.
        ///
        /// 언어가 변경된 경우 현재 언어의 XML 리소스를 이용하여
        /// 알람 원인 및 조치 기본값을 다시 생성한다.
        /// </summary>
        public void RefreshAlarmGuidesLanguage()
        {
            int currentLanguage = PREF.Get().Language;

            // 이미 현재 언어로 생성된 상태이면 갱신하지 않는다.
            if (AlarmGuideLanguage == currentLanguage) return;

            // 현재 언어의 XML 리소스를 기준으로 기본값을 다시 생성한다.
            AlarmGuides = CreateDefaultAlarmGuides();

            // 알람 가이드가 생성된 언어를 기록한다.
            AlarmGuideLanguage = currentLanguage;

            // 변경된 내용을 Settings\pref2.dat에 저장한다.
            PREF2.Set();
        }

        #endregion

        // 261020 lkb TRN N2 발란스 적용
        // N2 Balance 메뉴 접근 비밀번호
        public string N2BaalnaceModePassword { get; set; } = "0000";

        // 261020 lkb TRN N2 발란스 적용
        // N2 Balance CSV 로그 저장 주기 (ms)
        public int N2BalanceDataLogIntervalMs { get; set; } = 10000;

        // 261020 lkb TRN N2 발란스 적용
        // O2 Analyzer 측정 위치 변경 후 대기시간 (ms)
        public int O2AnalyzerWaitingTimeMs { get; set; } = 20000;

    }
}
