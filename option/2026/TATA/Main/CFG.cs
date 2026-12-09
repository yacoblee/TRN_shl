using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Windows.Forms;
using TsmSecsGem.PcbReporting;
using TsmReference;

namespace TATA.Main
{
    /// <summary>
    /// KO: Host 승인 후 PC가 PLC에 어떤 SMEMA 관련 출력을 쓸지 구분한다.
    /// EN: Selects the PLC-side SMEMA output family used after Host approval.
    /// KO: 여러 회사 레더에서 관찰된 주소 계열을 self-test와 로그에서 설명하기 위해 enum은 유지하지만,
    ///     TATA 설정창에는 선택 항목으로 노출하지 않는다.
    /// EN: The enum is kept so self-tests and logs can describe several observed ladder families, but TATA does not
    ///     expose it as a settings-dialog choice.
    /// KO: 이번 TATA 납품 기준은 준비된 TN932 PLC 작업본이 D1206.04~.07 block 접점과 D1206.12~.15 trigger 접점을
    ///     최대 4 Lane FReady 경로에 넣을 수 있는 구조이므로 D1206BlockAndToggle로 고정한다.
    /// EN: The TATA delivery fixes the active mode to D1206BlockAndToggle because the prepared TN932 PLC copy wires
    ///     D1206.04-.07 block contacts and D1206.12-.15 trigger contacts into up to four lane FReady paths.
    /// KO: 다른 현장 레더가 확인되면 기존 값을 억지로 재사용하지 말고 새 enum 값과 주석을 추가해야 한다.
    /// EN: If another site ladder is confirmed later, add a new enum value and document that ladder separately.
    /// </summary>
    public enum TataPlcSmemaOutputMode
    {
        /// <summary>
        /// KO: PLC SMEMA 출력은 쓰지 않고 SECS/GEM 상태와 데이터만 처리한다.
        /// EN: Does not write PLC SMEMA outputs; only SECS/GEM state and data are handled.
        /// </summary>
        None = 0,

        /// <summary>
        /// KO: D1206.12-.15 trigger pulse만 쓴다.
        /// EN: Writes only D1206.12-.15 trigger pulses.
        /// KO: 물리 SMEMA 허가 경로가 이미 레더에 준비되어 있고, PC는 Host 승인 후 확인된 trigger bit만 pulse하면 되는 경우를 표현한다.
        /// EN: This represents ladder copies where the physical SMEMA permissive path is already prepared and the PC only pulses a confirmed trigger bit.
        /// </summary>
        D1206ToggleOnly = 1,

        /// <summary>
        /// KO: 시작/종료 시 D1206.04-.07 block bit를 쓰고, Host 승인 후 D1206.12-.15 trigger pulse를 쓴다.
        /// EN: Writes D1206.04-.07 block bits on start/stop and D1206.12-.15 trigger pulses after Host approval.
        /// KO: 준비된 TATA/TN932 PLC 작업본은 D1206.04~.07을 투입 차단, D1206.12~.15를 승인 해제 trigger로 사용한다.
        /// EN: The prepared TATA/TN932 PLC copy uses D1206.04-.07 for load blocking and D1206.12-.15 for Host-approved release.
        /// KO: 실제 대상 장비가 2 Lane 또는 3 Lane이면 해당 Lane까지만 레더에서 소비하면 된다.
        /// EN: When the actual equipment has two or three lanes, the ladder only needs to consume the lanes that physically exist.
        /// </summary>
        D1206BlockAndToggle = 2,

        /// <summary>
        /// KO: STD_TSM 계열처럼 D3602 Scanner OK와 D1206 trigger를 함께 쓰는 호환 모드이다.
        /// EN: Writes STD_TSM-style D3602 Scanner OK together with D1206 triggers.
        /// KO: 다른 회사 레더 참고 자료에서 발견된 경로라 남겨두지만 TATA/TN932 기준이 아니며, 현장 PLC에 해당 소비 접점이 명확히 있을 때만 사용한다.
        /// EN: This mode is documented because it appeared in other company ladder references, but it is not the TATA/TN932 baseline.
        /// </summary>
        StdTsmD3602AndD1206 = 3,
    }

    /// <summary>
    /// KO: Settings\TATA\CFG.dat에 저장되는 TATA 옵션 설정값을 보관한다.
    /// EN: Stores the TATA option settings saved in Settings\TATA\CFG.dat.
    /// KO: 현장마다 바뀌는 값과 엔지니어링 기준으로 고정해야 하는 값을 의도적으로 분리한다.
    /// EN: This class deliberately separates field-configurable values from engineering-fixed values.
    /// KO: HSMS endpoint, Device ID, 검증 스위치, 선택적 barcode interface는 현장별로 달라질 수 있어 설정창에 남긴다.
    /// EN: HSMS endpoint, Device ID, validation switches, and optional barcode interface values remain editable because they vary by installation.
    /// KO: PLC SMEMA 출력 모드와 SOFTREV는 설정값이 아니다. SMEMA는 준비된 PLC 레더 계약을 따르고, SOFTREV는 배포된 TRN 실행 파일 버전을 따른다.
    /// EN: PLC SMEMA output and SOFTREV are not settings. SMEMA follows the prepared PLC ladder contract, and SOFTREV follows the deployed TRN executable version.
    /// KO: 고정 속성의 no-op setter는 기존 CFG.dat 역직렬화 호환을 보존하면서도 예전 파일이 검증되지 않은 동작을 다시 켜지 못하게 한다.
    /// EN: The no-op setters preserve CFG.dat compatibility without allowing old files to re-enable unverified field behavior.
    /// </summary>
    public class CFG
    {
        /// <summary>
        /// KO: CFG.dat load/save 과정에서 설정 인스턴스가 동시에 초기화되지 않도록 보호한다.
        /// EN: Synchronizes access so the persisted settings instance is not initialized concurrently.
        /// </summary>
        private static readonly object _locker = new object();

        /// <summary>
        /// KO: TATA 옵션 설정 파일 경로이다.
        /// EN: Path of the TATA option settings file.
        /// KO: 기존 TRN 설정 구조와 호환되도록 상대 경로를 유지한다.
        /// EN: The relative path is kept for compatibility with the existing TRN settings layout.
        /// </summary>
        private static readonly string _filePath = @"Settings\TATA\CFG.dat";

        /// <summary>
        /// KO: 메모리에 로드된 현재 설정 인스턴스이다.
        /// EN: Current settings instance loaded in memory.
        /// </summary>
        private static CFG _dat;

        /// <summary>
        /// KO: 현재 설정을 반환하고 최초 접근 시 CFG.dat를 로드한다.
        /// EN: Gets the current settings and loads CFG.dat on first access.
        /// KO: 파일이 없거나 역직렬화가 실패하면 기본값으로 새 CFG를 만들어 로컬 개발 PC에서도 바로 실행되게 한다.
        /// EN: If the file is missing or cannot be deserialized, a default CFG is created so local developer runs can start cleanly.
        /// </summary>
        public static CFG Get
        {
            get
            {
                if (_dat == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _dat, _filePath);
                        if (_dat == null)
                        {
                            _dat = new CFG();
                        }
                    }
                }
                return _dat;
            }
        }

        /// <summary>
        /// KO: 현재 설정을 CFG.dat에 저장한다.
        /// EN: Saves the current settings to CFG.dat.
        /// KO: 설정창에서 보이는 field-configurable 값만 실제로 변경되며, PLC SMEMA mode와 SOFTREV 같은 고정 속성은 no-op setter로 보호된다.
        /// EN: Only visible field-configurable values are changed by the settings dialog; fixed values such as PLC SMEMA mode and SOFTREV are protected by no-op setters.
        /// </summary>
        public static void Set()
        {
            if (_dat != null)
            {
                JSON.ToJsonFile(_dat, _filePath);
            }
        }

        /// <summary>
        /// PCB 보고에서 ID를 사용하지 않는 사양과 ID를 필수로 사용하는 사양을 선택한다.
        /// 기존 설정 파일에는 이 값이 없으므로 기본값은 CountOnly이다.
        /// </summary>
        public PcbReportMode PcbReportMode { get; set; } = PcbReportMode.CountOnly;

        public static PcbReportMode NormalizePcbReportMode(PcbReportMode mode)
        {
            return mode == PcbReportMode.PcbIdRequired
                ? PcbReportMode.PcbIdRequired
                : PcbReportMode.CountOnly;
        }

        /// <summary>
        /// PCB ID 필수 사양에서 선택적 외부 바코드 TCP 인터페이스를 사용할지 결정한다.
        /// 기존 호환 필드의 오래된 값이 자동으로 되살아나지 않도록 새 필드에 저장한다.
        /// </summary>
        public bool EnableExternalPcbIdInterface { get; set; } = false;

        /// <summary>
        /// PCB ID 필수 사양에서 Host PCB_LOAD_CONFIRM 승인을 필수로 받을지 결정한다.
        /// </summary>
        public bool RequireHostPcbLoadConfirm { get; set; } = false;

        /// <summary>
        /// KO: 선택적 외부 barcode TCP interface 사용 여부이다.
        /// EN: Controls whether the optional external barcode TCP interface is used.
        /// PCB ID 필수 사양에서만 활성화할 수 있으며 장비 기본 스캐너와는 독립된 선택 경로이다.
        /// </summary>
        public bool UseExternalBarcodeInterface
        {
            get { return NormalizePcbReportMode(PcbReportMode) == TsmSecsGem.PcbReporting.PcbReportMode.PcbIdRequired && EnableExternalPcbIdInterface; }
            set { }
        }

        /// <summary>
        /// KO: 선택적 외부 barcode interface 접속 endpoint이다.
        /// EN: Endpoint used by the optional external barcode interface.
        /// KO: EdgePcAddress라는 기존 필드명은 CFG.dat 역직렬화 호환 때문에 유지한다.
        /// EN: The legacy EdgePcAddress property name is kept only so existing CFG.dat files deserialize safely.
        /// PCB ID 필수 사양에서 외부 TCP 입력을 선택한 경우에만 사용한다.
        /// </summary>
        public IpPort EdgePcAddress { get; set; } = new IpPort()
        {
            IP = "192.168.10.2",
            Port = 44444,
        };

        /// <summary>
        /// KO: Host에 노출되는 장비 ID이다.
        /// EN: Equipment ID exposed to the Host.
        /// KO: 고객 Host가 EqpId를 별도로 요구하지 않으면 Reflow 기본값을 사용한다.
        /// EN: The Reflow default is used unless the customer Host requires a different equipment identifier.
        /// </summary>
        public string EqpId { get; set; } = "Reflow";

        /// <summary>
        /// KO: 선택적 외부 바코드 인터페이스의 리딩 응답을 기다릴 때 반복 확인하는 횟수이다.
        /// EN: Retry loop count while waiting for the optional external barcode interface read response.
        /// KO: 이 값은 선택적 barcode interface 경로에만 적용되며 HSMS T3/T5/T6/T7/T8 timer와는 별개이다.
        /// EN: This value belongs to the optional barcode interface path and does not change HSMS T3/T5/T6/T7/T8 timers.
        /// </summary>
        public int TimeoutCountOfRequest05 { get; set; } = 20;

        /// <summary>
        /// KO: PCB 투입 전에 Host의 S2F41 PCB_LOAD_CONFIRM을 필수로 받을지 결정한다.
        /// EN: Controls whether S2F41 PCB_LOAD_CONFIRM from Host is mandatory before PCB loading.
        /// CountOnly 사양에서는 저장된 과거 값과 관계없이 항상 false이다.
        /// </summary>
        public bool RequirePcbLoadConfirm
        {
            get
            {
                return NormalizePcbReportMode(PcbReportMode) == TsmSecsGem.PcbReporting.PcbReportMode.PcbIdRequired &&
                    EnableExternalPcbIdInterface &&
                    RequireHostPcbLoadConfirm;
            }
            set { }
        }

        /// <summary>
        /// KO: recipe verification 실패 시 장비 투입을 막을지 결정한다.
        /// EN: Controls whether recipe verification failure blocks equipment loading.
        /// KO: 현재 TATA 현장은 PCB 단위 투입 차단/추적 조건이 준비되지 않았으므로 recipe mismatch를 투입 차단 조건으로 쓰지 않는다.
        /// EN: The current TATA field setup is not prepared for PCB-level load blocking/tracking, so recipe mismatch is not used as a load-block condition.
        /// KO: PP_SELECT와 VERIFY_RECIPE 응답 자체는 유지한다.
        /// EN: PP_SELECT and VERIFY_RECIPE responses remain available.
        /// </summary>
        public bool RequireRecipeVerification
        {
            get { return false; }
            set { }
        }

        /// <summary>
        /// KO: Host 원격 운전모드 명령 허용 여부이다.
        /// EN: Enables Host-originated Reflow operation mode commands.
        /// KO: 기본값은 false이다. 현장 승인된 절차 테스트 때만 사용자가 켠다.
        /// EN: The default is false. Enable only for approved site procedure tests.
        /// </summary>
        public bool EnableRestrictedStartCommand { get; set; } = false;

        /// <summary>
        /// KO: 제한 remote command인 CONTROL_MODE 허용 여부이다.
        /// EN: Enables the restricted CONTROL_MODE remote command.
        /// KO: protocol 계약에는 존재하지만 장비 state transition 영향이 있어 현장 검증 전까지 false로 둔다.
        /// EN: The command exists in the protocol contract, but field use requires explicit validation of the equipment state transition.
        /// </summary>
        public bool EnableRestrictedControlModeCommand { get; set; } = false;

        /// <summary>
        /// KO: MMI LV1 알람을 장비 DOWN 판정에 포함할지 결정한다.
        /// EN: Includes MMI LV1 alarms in the equipment DOWN policy.
        /// KO: 기본값은 false이며 현재 LV3/LV4 기준을 변경하지 않는다.
        /// EN: The default is false and preserves the current LV3/LV4 baseline.
        /// </summary>
        public bool IncludeLevel1ForDown { get; set; } = false;

        /// <summary>
        /// KO: MMI LV2 알람을 장비 DOWN 판정에 포함할지 결정한다.
        /// EN: Includes MMI LV2 alarms in the equipment DOWN policy.
        /// KO: 기본값은 false이며 고객 요청이 확정된 경우에만 설정창에서 켠다.
        /// EN: The default is false and should be enabled only for an agreed customer requirement.
        /// </summary>
        public bool IncludeLevel2ForDown { get; set; } = false;

        /// <summary>
        /// KO: 알람 레벨과 별개로 DOWN 판정에 추가하는 MMI 원본 알람 ID 목록이다.
        /// EN: MMI source alarm IDs additionally included in the DOWN policy regardless of level.
        /// KO: LV3/LV4는 항상 기본 적용되므로 이 목록에는 고객이 별도로 지정한 알람만 저장한다.
        /// EN: LV3/LV4 always remain active by default, so this list stores only customer-specific additions.
        /// </summary>
        public List<int> AdditionalDownAlarmIds { get; set; } = new List<int>();

        /// <summary>
        /// KO: PCB 배출 시 TRACE_DATA_READY event를 보고할지 결정한다.
        /// EN: Controls whether TRACE_DATA_READY is reported when a PCB is unloaded.
        /// KO: 현재 TATA 현장 Host 범위에서 제외됐으므로 배포에서는 항상 false로 고정한다.
        /// EN: The current TATA field Host scope excludes this event, so the delivery keeps it disabled.
        /// </summary>
        public bool EnableTraceDataReadyEvent
        {
            get { return false; }
            set { }
        }

        /// <summary>
        /// KO: Host 승인 후 사용할 PLC SMEMA 출력 mapping이다.
        /// EN: Fixed PLC SMEMA output mapping used after Host approval.
        /// KO: protocol log, self-test, helper method가 선택된 출력 계열을 설명해야 하므로 속성은 코드에 남긴다.
        /// EN: This property remains because protocol logging, self-tests, and helper methods describe the selected output family through this enum.
        /// KO: 하지만 설정창에서 사용자가 고르는 값은 아니다. TATA/TN932 PLC 작업본은 D1206.04~.07을 block 접점,
        ///     D1206.12~.15를 승인 trigger 접점으로 소비하는 구조로 준비된다.
        /// EN: It is not user-selectable. The prepared TATA/TN932 PLC copy consumes D1206.04-.07 as block contacts and D1206.12-.15 as approval trigger contacts.
        /// KO: setter는 고의로 no-op이다. 오래된 CFG.dat나 수동 편집으로 검증되지 않은 PLC mode가 켜지는 것을 막는다.
        /// EN: The setter is intentionally a no-op so older CFG.dat files or manual edits cannot switch the runtime to an unverified PLC mode.
        /// </summary>
        public TataPlcSmemaOutputMode PlcSmemaOutputMode
        {
            get { return TataPlcSmemaOutputMode.D1206BlockAndToggle; }
            set { }
        }

        /// <summary>
        /// KO: scanner retry 호환 flag이다.
        /// EN: Fixed scanner retry compatibility flag.
        /// KO: D1206.00은 다른 회사 레더에서 barcode rescan request로 관찰됐지만, 현재 TATA 범위에서는 공용 PLC library를 통해 쓰면 안 된다.
        /// EN: D1206.00 was observed in other ladder families as a barcode rescan request, but the current TATA scope must not write it through shared PLC libraries.
        /// KO: 나중에 TATA 전용 rescan bit가 확정되면 TATA-only adapter에서 구현하고, 그 전까지 이 legacy flag는 false로 고정한다.
        /// EN: If a TATA-specific rescan bit is confirmed later, implement it in a TATA-only adapter and keep this legacy flag disabled until then.
        /// </summary>
        public bool UseD1206ScannerRetry
        {
            get { return false; }
            set { }
        }

        /// <summary>
        /// KO: 설정창의 HSMS 연결값을 EZGem runtime에 적용할지 결정한다.
        /// EN: Controls whether HSMS connection values from this settings dialog are applied to the EZGem runtime.
        /// KO: true이면 GemProtocol restart 시 IP, Port, PassiveMode, DeviceID, T3-T8, RetryCount, LinkTestInterval을 EZGem에 주입한다.
        /// EN: When true, GemProtocol pushes IP, Port, PassiveMode, DeviceID, T3-T8, RetryCount, and LinkTestInterval into EZGem during restart.
        /// KO: 현장에서는 설정창 값이 항상 runtime에 적용되어야 하므로 true로 고정한다.
        /// EN: Field setup must always apply the dialog values to runtime, so this is fixed to true.
        /// </summary>
        public bool ApplyHsmsConnectionSettings
        {
            get { return true; }
            set { }
        }

        /// <summary>
        /// KO: 장비가 HSMS Passive로 동작할지 결정한다.
        /// EN: Controls whether the equipment runs in HSMS Passive mode.
        /// KO: Passive이면 장비가 CFG.IP:CFG.Port에서 listen하고 Host가 접속한다.
        /// EN: Passive means the equipment listens on CFG.IP:CFG.Port and the Host initiates the socket connection.
        /// KO: Active이면 장비가 CFG.IP:CFG.Port에 저장된 Host endpoint로 접속한다.
        /// EN: Active means the equipment connects to the Host endpoint stored in CFG.IP:CFG.Port.
        /// </summary>
        public bool PassiveMode { get; set; } = true;

        /// <summary>
        /// KO: SECS/GEM Device ID이다.
        /// EN: SECS/GEM Device ID.
        /// KO: 현장 Host 설정과 반드시 일치해야 하며 기본값 0은 로컬 테스트 기준이다.
        /// EN: This must match the site Host configuration; the default 0 is for local testing.
        /// </summary>
        public int DeviceID { get; set; } = 0;

        /// <summary>
        /// KO: HSMS IP이다.
        /// EN: HSMS IP.
        /// KO: Passive mode에서는 장비 listen IP이고, Active mode에서는 Host target IP이다.
        /// EN: In Passive mode this is the equipment listen IP. In Active mode this is the Host target IP.
        /// KO: 기존 EZGem wrapper가 이 필드명을 기대하므로 이름은 IP로 유지한다.
        /// EN: The field name remains IP because the existing EZGem wrapper expects that shape.
        /// </summary>
        public string IP { get; set; } = "127.0.0.1";

        /// <summary>
        /// KO: HSMS Port이다.
        /// EN: HSMS Port.
        /// KO: Passive mode에서는 장비 listen port이고, Active mode에서는 Host target port이다.
        /// EN: In Passive mode this is the equipment listen port. In Active mode this is the Host target port.
        /// KO: 기본값은 local HSMS test port 기준이므로 현장 setup에서 고객 Host 값으로 바꿔야 한다.
        /// EN: The default follows the common local HSMS test port and should be changed during field setup.
        /// </summary>
        public int Port { get; set; } = 5000;

        /// <summary>
        /// KO: HSMS/SECS message reply timeout인 T3 값이다.
        /// EN: T3 message reply timeout for HSMS/SECS transactions.
        /// </summary>
        public int T3 { get; set; } = 45;

        /// <summary>
        /// KO: connection retry 전에 대기하는 T5 값이다.
        /// EN: T5 wait time before retrying connection setup.
        /// </summary>
        public int T5 { get; set; } = 10;

        /// <summary>
        /// KO: control message reply timeout인 T6 값이다.
        /// EN: T6 control message reply timeout.
        /// </summary>
        public int T6 { get; set; } = 5;

        /// <summary>
        /// KO: TCP 연결 후 Selected state까지 허용하는 T7 값이다.
        /// EN: T7 allowed wait time from TCP connection to Selected state.
        /// </summary>
        public int T7 { get; set; } = 10;

        /// <summary>
        /// KO: character transmission 사이에 허용되는 T8 값이다.
        /// EN: T8 allowed time between character transmissions.
        /// </summary>
        public int T8 { get; set; } = 5;

        /// <summary>
        /// KO: 응답이 없을 때 재시도하는 횟수이다.
        /// EN: Retry count when no response is received.
        /// KO: HSMS timeout 자체는 T3-T8이 담당하고, 이 값은 option layer의 반복 시도 정책에 사용된다.
        /// EN: HSMS timeout behavior is governed by T3-T8; this value belongs to the option-layer retry policy.
        /// </summary>
        public int RetryCount { get; set; } = 3;

        /// <summary>
        /// KO: HSMS LinkTest request 주기이다.
        /// EN: HSMS LinkTest request interval.
        /// </summary>
        public int LinkTestInterval { get; set; } = 60;

        /// <summary>
        /// KO: Host에 노출되는 장비 model name이다.
        /// EN: Equipment model name exposed to the Host.
        /// KO: SOFTREV와 달리 model name은 현장/옵션 단위로 다를 수 있어 설정값으로 남긴다.
        /// EN: Unlike SOFTREV, the model name may vary by site or option, so it remains configurable.
        /// </summary>
        public string ModelName { get; set; } = "Reflow";

        /// <summary>
        /// KO: Host에 노출되는 software revision이다.
        /// EN: Software revision exposed to the Host.
        /// KO: SOFTREV는 현장 설정값이 아니라 배포 binary의 release identity이므로 CFG.dat를 무시하고 실행 중인 TRN executable version을 따른다.
        /// EN: The value follows the running TRN executable version and intentionally ignores CFG.dat, because SOFTREV is release identity rather than a field setting.
        /// KO: 이렇게 해야 설정창에 남은 옛 값이 실제 배포 binary와 다른 revision을 Host에 보고하는 상황을 막을 수 있다.
        /// EN: This prevents old settings from reporting a revision that no longer matches the deployed binary.
        /// </summary>
        public string SoftRev
        {
            get { return GetRuntimeSoftRev(); }
            set { }
        }

        /// <summary>
        /// KO: recipe backup directory이다.
        /// EN: Recipe backup directory.
        /// KO: 현장 PC의 TRN 설치 경로가 다르면 이 경로도 같이 확인해야 한다.
        /// EN: Confirm this path when the site PC uses a different TRN installation layout.
        /// </summary>
        public string BackupDirPath { get; set; } = @"C:\TSM\TSM_Reflow\JobBackup";

        /// <summary>
        /// KO: Host에 보낼 timestamp format 선택값이다.
        /// EN: Timestamp format selector for Host-facing SECS/GEM values.
        /// KO: 0은 12자리 format, 1은 16자리 format을 사용한다.
        /// EN: 0 uses the 12-character format, and 1 uses the 16-character format.
        /// </summary>
        public int TimeFormat { get; set; } = 1;

        /// <summary>
        /// KO: Host-facing SECS/GEM SOFTREV로 사용할 실행 중인 TRN executable version을 반환한다.
        /// EN: Returns the running TRN executable version as the Host-facing SECS/GEM SOFTREV value.
        /// KO: 배포 WinForms entry assembly metadata를 따르기 위해 Application.ProductVersion을 우선 사용한다.
        /// EN: Application.ProductVersion is used first because it follows the WinForms entry assembly metadata in the deployed application.
        /// KO: hosted/test context에서 ProductVersion을 얻지 못하는 경우 FileVersionInfo를 fallback으로 사용한다.
        /// EN: FileVersionInfo is kept as a fallback for hosted or test contexts.
        /// </summary>
        private static string GetRuntimeSoftRev()
        {
            if (!string.IsNullOrWhiteSpace(Application.ProductVersion))
                return NormalizeSoftRev(Application.ProductVersion);

            var entryAssembly = Assembly.GetEntryAssembly();
            if (entryAssembly != null)
            {
                var productVersion = FileVersionInfo.GetVersionInfo(entryAssembly.Location).ProductVersion;
                if (!string.IsNullOrWhiteSpace(productVersion))
                    return NormalizeSoftRev(productVersion);
            }

            return "V1.0.0.0";
        }

        /// <summary>
        /// KO: Host에 노출되는 software revision 형식을 맞추기 위해 선행 V를 하나만 보장한다.
        /// EN: Adds exactly one leading V to keep the existing Host-facing software revision format stable.
        /// </summary>
        private static string NormalizeSoftRev(string version)
        {
            var text = version.Trim();
            if (text.StartsWith("V", StringComparison.OrdinalIgnoreCase))
                return "V" + text.Substring(1);

            return "V" + text;
        }
    }
}
