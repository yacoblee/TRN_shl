using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TATA.Main;
using TsmSecsGem.PcbReporting;
using TsmReference;

namespace TATA.UI
{
    /// <summary>
    /// KO: CFG.dat에 저장되는 TATA 옵션 설정을 편집하는 WinForms designer 기반 설정창이다.
    /// EN: Designer-backed dialog for editing the TATA option settings stored in CFG.dat.
    /// KO: HSMS 항목은 CFG.IP, CFG.Port, CFG.DeviceID, CFG.PassiveMode와 직접 매핑되며,
    ///     현장 배포에서는 항상 GemProtocol.SetGemConfig가 EZGem runtime에 적용한다.
    /// EN: The HSMS fields map directly to CFG.IP, CFG.Port, CFG.DeviceID, and CFG.PassiveMode, which
    ///     GemProtocol.SetGemConfig always applies to EZGem in this field delivery.
    /// KO: Passive mode는 장비 listen endpoint, Active mode는 Host target endpoint를 의미한다.
    /// EN: Passive mode means the equipment listen endpoint; Active mode means the Host target endpoint.
    /// KO: PLC SMEMA output mode는 설정창에서 고르는 옵션이 아니다. 현재 현장 PLC에는 Host 투입 차단 레더가 적용되지 않았다.
    /// EN: PLC SMEMA output mode is not a user setting. The current field PLC has no Host load-blocking ladder applied.
    /// KO: SOFTREV도 설정값이 아니라 배포 binary의 version identity이므로 설정창에서 제거하고 CFG.SoftRev가 실행 파일 버전을 계산한다.
    /// EN: SOFTREV is release identity, not a setting, so it is removed from this dialog and CFG.SoftRev calculates it from the running executable version.
    /// </summary>
    public partial class SettingsDialog : Form
    {
        // TATA 고객의 PCB ID/바코드 보고 사양은 아직 요청·확정되지 않았다.
        // 구현은 향후 사양 대응을 위해 유지하되, PCB ID 입력원과 Host 계약이 확정될 때까지 설정 화면에는 노출하지 않는다.
        private const bool ExposePcbReportingSettings = false;

        private readonly IRF _rf;
        private readonly Func<bool> _canChangePcbReportMode;
        private bool _includeLevel1ForDown;
        private bool _includeLevel2ForDown;
        private int[] _additionalDownAlarmIds = new int[0];

        /// <summary>
        /// KO: WinForms designer가 관리하는 설정창을 생성한다.
        /// EN: Creates the WinForms designer-backed settings dialog.
        /// KO: 동적 UI 생성 대신 Designer.cs에 컨트롤을 유지해 현장 개발자가 Visual Studio 디자이너에서 레이아웃을 직접 확인할 수 있게 한다.
        /// EN: Controls stay in Designer.cs instead of dynamic UI code so field developers can inspect the layout in the Visual Studio designer.
        /// </summary>
        public SettingsDialog()
            : this(null, () => true)
        {
        }

        public SettingsDialog(IRF rf)
            : this(rf, () => true)
        {
        }

        internal SettingsDialog(IRF rf, Func<bool> canChangePcbReportMode)
        {
            Debugs.Get.TATA.Info();

            _rf = rf;
            _canChangePcbReportMode = canChangePcbReportMode ?? (() => true);
            InitializeComponent();
            cmbPcbReportMode.SelectedIndexChanged += PcbReportSettingChanged;
            chkUseExternalBarcodeInterface.CheckedChanged += PcbReportSettingChanged;
            ShowInTaskbar = false;
        }

        /// <summary>
        /// KO: 설정창의 사용자 표시 문자열을 TATA.Langs 리소스 테이블에서 적용한다.
        /// EN: Applies user-visible settings-dialog text from the TATA.Langs resource table.
        /// KO: 디자이너에는 기본 영문 문자열을 남기고 런타임에만 덮어써서 WinForms 디자이너 유지보수성을 보존한다.
        /// EN: Default English strings remain in the designer, and runtime text is overwritten here to keep the WinForms designer maintainable.
        /// </summary>
        private void ApplyLanguage()
        {
            Text = L("SettingsDialogTitle", "Settings");

            btnOK.Text = L("SettingsButtonOK", "OK");
            btnCancel.Text = L("SettingsButtonCancel", "Cancel");

            groupBox1.Text = L("SettingsBarcodeInterface", "Host Recipe/Lane Control");
            chkUseExternalBarcodeInterface.Text = L("SettingsUseExternalBarcodeInterface", "Use legacy external barcode interface");
            tLabel3.Text = L("SettingsBarcodeIfPort", "Legacy Barcode I/F Port");
            tLabel16.Text = L("SettingsBarcodeIfIp", "Legacy Barcode I/F IP");
            lblEqpId.Text = L("SettingsEqpId", "EQP ID");
            lblTimeoutCount.Text = L("SettingsTimeoutCountRequest05", "Legacy barcode retry count");
            lblPcbReportMode.Text = L("SettingsPcbReportMode", "PCB report mode");
            chkRequirePcbLoadConfirm.Text = L("SettingsRequirePcbLoadConfirm", "Require MES PCB load confirm");
            chkRequireRecipeVerification.Text = L("SettingsRequireRecipeVerification", "Require recipe verification");
            chkEnableTraceDataReadyEvent.Text = L("SettingsEnableTraceDataReadyEvent", "Auto send TRACE_DATA_READY on PCB out");
            chkEnableRestrictedStartCommand.Text = L("SettingsEnableRestrictedStartCommand", "Enable START remote command");
            chkEnableRestrictedControlModeCommand.Text = L("SettingsEnableRestrictedControlModeCommand", "Enable CONTROL_MODE remote command");
            btnDownAlarmPolicy.Text = L("SettingsDownAlarmPolicy", "Equipment DOWN alarms...");

            groupBox2.Text = L("SettingsHsmsConnection", "SECS/GEM HSMS Connection");
            tLabel12.Text = L("SettingsCommunicationType", "Communication Type");
            tLabel13.Text = L("SettingsDeviceId", "Device ID");
            tLabel14.Text = L("SettingsHsmsIp", "HSMS IP");
            tLabel15.Text = L("SettingsHsmsPort", "HSMS Port");
            tLabel1.Text = L("SettingsModelName", "Model Name");
            tLabel11.Text = L("SettingsLinkTestInterval", "Link Test Interval");
            tLabel10.Text = L("SettingsRetryCount", "Retry Count");
            tLabel4.Text = L("SettingsTimeFormat", "Time Format");
            chkApplyHsmsConnectionSettings.Text = L("SettingsApplyHsmsSettings", "Apply HSMS settings");

            cmbCommType.Items.Clear();
            cmbCommType.Items.AddRange(new object[]
            {
                L("SettingsCommTypeActive", "Active"),
                L("SettingsCommTypePassive", "Passive"),
            });

            ApplyPcbReportingPolicy();
            ApplyCurrentHostScopePolicy();
        }

        private void UpdateDownAlarmPolicyButton()
        {
            var levels = new List<string> { "LV3", "LV4" };
            if (_includeLevel1ForDown)
                levels.Insert(0, "LV1");
            if (_includeLevel2ForDown)
                levels.Insert(_includeLevel1ForDown ? 1 : 0, "LV2");

            btnDownAlarmPolicy.Text = string.Format(
                "{0}  [{1}; +{2} IDs]",
                L("SettingsDownAlarmPolicy", "Equipment DOWN alarms..."),
                string.Join("/", levels),
                _additionalDownAlarmIds.Length);
        }

        private void btnDownAlarmPolicy_Click(object sender, EventArgs e)
        {
            using (var dialog = new AlarmDownPolicyDialog(
                _rf,
                _includeLevel1ForDown,
                _includeLevel2ForDown,
                _additionalDownAlarmIds))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                _includeLevel1ForDown = dialog.IncludeLevel1;
                _includeLevel2ForDown = dialog.IncludeLevel2;
                _additionalDownAlarmIds = dialog.AdditionalAlarmIds ?? new int[0];
                UpdateDownAlarmPolicyButton();
            }
        }

        /// <summary>
        /// KO: TATA.Langs 리소스 문자열을 읽고 누락 시 fallback을 반환한다.
        /// EN: Reads a TATA.Langs resource string and returns the fallback when the key is missing.
        /// </summary>
        private static string L(string key, string fallback)
        {
            var value = Langs.ResourceManager.GetString(key, Langs.Culture);
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        /// <summary>
        /// KO: 설정창이 표시될 때 CFG.dat에 저장된 값을 화면 컨트롤에 반영한다.
        /// EN: Loads persisted settings into the visible controls when the dialog is shown.
        /// KO: 화면에 보이는 항목만 load한다. PLC SMEMA output mode와 SOFTREV는 engineering-fixed 값이라 여기서 읽어오지 않는다.
        /// EN: Only visible field settings are loaded. PLC SMEMA output mode and SOFTREV are engineering-fixed values and are not loaded here.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            Debugs.Get.TATA.Info();

            ApplyLanguage();

            numDeviceId.Int = CFG.Get.DeviceID;
            txtIP.IPAddress = CFG.Get.IP;
            numPort.Int = CFG.Get.Port;
            chkApplyHsmsConnectionSettings.Checked = CFG.Get.ApplyHsmsConnectionSettings;

            cmbCommType.SelectedIndex = CFG.Get.PassiveMode ? 1 : 0;
            txtModelName.Text = CFG.Get.ModelName;
            numT3.Int = CFG.Get.T3;
            numT5.Int = CFG.Get.T5;
            numT6.Int = CFG.Get.T6;
            numT7.Int = CFG.Get.T7;
            numT8.Int = CFG.Get.T8;
            numRetryCount.Int = CFG.Get.RetryCount;
            numLinkTestInterval.Int = CFG.Get.LinkTestInterval;
            cmbTimeFormat.SelectedIndex = CFG.Get.TimeFormat;

            ctrEdgePcIp.IPAddress = CFG.Get.EdgePcAddress.IP;
            numEdgePcPort.Int = CFG.Get.EdgePcAddress.Port;
            txtEqpIdValue.Text = CFG.Get.EqpId;
            numTimeoutCount.Int = CFG.Get.TimeoutCountOfRequest05;
            cmbPcbReportMode.Items.Clear();
            cmbPcbReportMode.Items.Add(L("SettingsPcbReportCountOnly", "Count only (no PCB ID)"));
            cmbPcbReportMode.Items.Add(L("SettingsPcbReportIdRequired", "PCB ID required"));
            cmbPcbReportMode.SelectedIndex = CFG.NormalizePcbReportMode(CFG.Get.PcbReportMode) == PcbReportMode.PcbIdRequired ? 1 : 0;
            cmbPcbReportMode.Enabled = _canChangePcbReportMode();
            chkUseExternalBarcodeInterface.Checked = CFG.Get.EnableExternalPcbIdInterface;
            chkRequirePcbLoadConfirm.Checked = CFG.Get.RequireHostPcbLoadConfirm;
            chkRequireRecipeVerification.Checked = CFG.Get.RequireRecipeVerification;
            chkEnableTraceDataReadyEvent.Checked = CFG.Get.EnableTraceDataReadyEvent;
            chkEnableRestrictedStartCommand.Checked = CFG.Get.EnableRestrictedStartCommand;
            chkEnableRestrictedControlModeCommand.Checked = CFG.Get.EnableRestrictedControlModeCommand;
            // Hidden in the current TATA field UI, but preserved for future agreed requirements.
            _includeLevel1ForDown = CFG.Get.IncludeLevel1ForDown;
            _includeLevel2ForDown = CFG.Get.IncludeLevel2ForDown;
            _additionalDownAlarmIds = TataDownAlarmPolicy.NormalizeAdditionalAlarmIds(CFG.Get.AdditionalDownAlarmIds);
            UpdateDownAlarmPolicyButton();

            ApplyPcbReportingPolicy();
            ApplyCurrentHostScopePolicy();
        }

        private void PcbReportSettingChanged(object sender, EventArgs e)
        {
            ApplyPcbReportingPolicy();
        }

        /// <summary>
        /// CountOnly 사양에서는 ID 입력 경로를 숨기고, PCB ID 필수 사양에서만 입력 경로를 설정하게 한다.
        /// </summary>
        private void ApplyPcbReportingPolicy()
        {
            var idRequired = cmbPcbReportMode.SelectedIndex == 1;
            var useExternal = idRequired && chkUseExternalBarcodeInterface.Checked;
            var exposeIdSettings = ExposePcbReportingSettings && idRequired;
            var exposeExternalSettings = ExposePcbReportingSettings && useExternal;

            lblPcbReportMode.Visible = ExposePcbReportingSettings;
            cmbPcbReportMode.Visible = ExposePcbReportingSettings;
            chkUseExternalBarcodeInterface.Visible = exposeIdSettings;
            tLabel16.Visible = exposeExternalSettings;
            ctrEdgePcIp.Visible = exposeExternalSettings;
            tLabel3.Visible = exposeExternalSettings;
            numEdgePcPort.Visible = exposeExternalSettings;
            lblTimeoutCount.Visible = exposeExternalSettings;
            numTimeoutCount.Visible = exposeExternalSettings;
            chkRequirePcbLoadConfirm.Visible = exposeIdSettings;
            chkRequirePcbLoadConfirm.Enabled = useExternal;
            if (!useExternal)
                chkRequirePcbLoadConfirm.Checked = false;
            chkRequireRecipeVerification.Visible = false;

            if (tableLayoutPanel3.RowStyles.Count >= 8)
            {
                tableLayoutPanel3.RowStyles[0].Height = exposeIdSettings ? 30 : 0;
                tableLayoutPanel3.RowStyles[1].Height = exposeExternalSettings ? 30 : 0;
                tableLayoutPanel3.RowStyles[2].Height = exposeExternalSettings ? 30 : 0;
                tableLayoutPanel3.RowStyles[4].Height = exposeExternalSettings ? 30 : 0;
                tableLayoutPanel3.RowStyles[5].Height = ExposePcbReportingSettings ? 30 : 0;
                tableLayoutPanel3.RowStyles[6].Height = exposeIdSettings ? 30 : 0;
                tableLayoutPanel3.RowStyles[7].Height = 0;
            }
        }

        /// <summary>
        /// KO: 현재 TATA 현장 Host 범위에서 제외된 옵션은 설정창에서 노출하지 않는다.
        /// EN: Options outside the current TATA field Host scope are not exposed in the settings dialog.
        /// </summary>
        private void ApplyCurrentHostScopePolicy()
        {
            chkApplyHsmsConnectionSettings.Checked = true;
            chkApplyHsmsConnectionSettings.Visible = false;

            chkEnableTraceDataReadyEvent.Checked = false;
            chkEnableTraceDataReadyEvent.Visible = false;

            // Customer-specific DOWN alarm selection was exercised only for development testing.
            // Keep the editor implementation available, but do not expose it in the TATA field UI.
            btnDownAlarmPolicy.Visible = false;

            if (tableLayoutPanel3.RowStyles.Count > 8)
                tableLayoutPanel3.RowStyles[8].Height = 0;

            if (tableLayoutPanel3.RowStyles.Count > 11)
                tableLayoutPanel3.RowStyles[11].Height = 0;

            if (tableLayoutPanel5.RowStyles.Count > 13)
                tableLayoutPanel5.RowStyles[13].Height = 0;
        }

        /// <summary>
        /// KO: 화면의 field-configurable 값만 CFG.dat에 저장한다.
        /// EN: Saves only field-configurable values from the visible controls to CFG.dat.
        /// KO: PLC SMEMA output mode와 SOFTREV는 이 이벤트에서 저장하지 않는다. 두 값은 각각 PLC 작업본과 배포 binary version에 의해 결정된다.
        /// EN: PLC SMEMA output mode and SOFTREV are not saved here; they are determined by the prepared PLC copy and the deployed binary version.
        /// </summary>
        private void btnOK_Click(object sender, EventArgs e)
        {
            var no = L("SettingsButtonNo", "No");
            var res = MsgBox2.ShowDialog(
                this,
                L("SettingsApplyTitle", "Apply"),
                L("SettingsApplyPrompt", "Apply these settings?"),
                L("SettingsButtonYes", "Yes"),
                no);
            if (res == no)
                return;

            var selectedPcbReportMode = cmbPcbReportMode.SelectedIndex == 1
                ? PcbReportMode.PcbIdRequired
                : PcbReportMode.CountOnly;
            var currentPcbReportMode = CFG.NormalizePcbReportMode(CFG.Get.PcbReportMode);
            var selectedExternalPcbId = selectedPcbReportMode == PcbReportMode.PcbIdRequired && chkUseExternalBarcodeInterface.Checked;
            var selectedHostConfirm = selectedExternalPcbId && chkRequirePcbLoadConfirm.Checked;
            var pcbContractChanged = selectedPcbReportMode != currentPcbReportMode ||
                selectedExternalPcbId != CFG.Get.EnableExternalPcbIdInterface ||
                selectedHostConfirm != CFG.Get.RequireHostPcbLoadConfirm ||
                !string.Equals(ctrEdgePcIp.IPAddress, CFG.Get.EdgePcAddress.IP, StringComparison.OrdinalIgnoreCase) ||
                numEdgePcPort.Int != CFG.Get.EdgePcAddress.Port ||
                numTimeoutCount.Int != CFG.Get.TimeoutCountOfRequest05;
            if (pcbContractChanged &&
                (!_canChangePcbReportMode() || _rf == null || _rf.Pv == null || !_rf.Pv.IsReflowStandby || _rf.Pv.PcbExistsAll))
            {
                MessageBox.Show(
                    this,
                    L("SettingsPcbReportModePcbExists", "PCB report mode can be changed only when the equipment is empty."),
                    L("SettingsApplyTitle", "Apply"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            CFG.Get.DeviceID = numDeviceId.Int;
            CFG.Get.IP = txtIP.IPAddress;
            CFG.Get.Port = numPort.Int;
            CFG.Get.ApplyHsmsConnectionSettings = true;

            CFG.Get.PassiveMode = cmbCommType.SelectedIndex != 0;
            CFG.Get.ModelName = txtModelName.Text;
            CFG.Get.T3 = numT3.Int;
            CFG.Get.T5 = numT5.Int;
            CFG.Get.T6 = numT6.Int;
            CFG.Get.T7 = numT7.Int;
            CFG.Get.T8 = numT8.Int;
            CFG.Get.RetryCount = numRetryCount.Int;
            CFG.Get.LinkTestInterval = numLinkTestInterval.Int;
            CFG.Get.TimeFormat = cmbTimeFormat.SelectedIndex;

            CFG.Get.PcbReportMode = selectedPcbReportMode;
            CFG.Get.EnableExternalPcbIdInterface = selectedExternalPcbId;
            CFG.Get.EdgePcAddress.IP = ctrEdgePcIp.IPAddress;
            CFG.Get.EdgePcAddress.Port = numEdgePcPort.Int;
            CFG.Get.TimeoutCountOfRequest05 = numTimeoutCount.Int;
            CFG.Get.EqpId = txtEqpIdValue.Text;
            CFG.Get.RequireHostPcbLoadConfirm = selectedHostConfirm;
            CFG.Get.RequireRecipeVerification = false;
            CFG.Get.EnableTraceDataReadyEvent = false;
            CFG.Get.EnableRestrictedStartCommand = chkEnableRestrictedStartCommand.Checked;
            CFG.Get.EnableRestrictedControlModeCommand = chkEnableRestrictedControlModeCommand.Checked;
            CFG.Get.IncludeLevel1ForDown = _includeLevel1ForDown;
            CFG.Get.IncludeLevel2ForDown = _includeLevel2ForDown;
            CFG.Get.AdditionalDownAlarmIds = _additionalDownAlarmIds.ToList();

            CFG.Set();

            Debugs.Get.TATA.Info(new { cfg = CFG.Get.ToJson() });

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// KO: 사용자가 설정 적용을 취소하면 CFG.dat를 변경하지 않고 창을 닫는다.
        /// EN: Closes the dialog without changing CFG.dat when the user cancels the settings flow.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Debugs.Get.TATA.Info();

            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
