using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using System.IO;
using System.IO.Ports;
using System.Collections;
using System.Runtime.InteropServices;
using TsmReference;
using System.Diagnostics;

namespace RTPM.Setting
{
    public partial class ConfigurationSettingView : UserControl
    {
        private const string USE_MMI_ZONE_TEMP = "MMI ZONE";

        private const int ZONE_NAME_SIZE = 42;

        private MainForm main;

        private CFG _cfg;

        private Label[] uiZoneEnabledsBackgrounds = new Label[CFG.MMI_ZONE_MAX_COUNT];

        private TextBox[] uiZoneNames = new TextBox[CFG.MMI_ZONE_MAX_COUNT];

        private CheckBox[] uiZoneEnableds = new CheckBox[CFG.MMI_ZONE_MAX_COUNT];

        private NTextBox[] uiZoneValues = new NTextBox[CFG.MMI_ZONE_MAX_COUNT];

        private NTextBox[] uiZoneLengths = new NTextBox[CFG.MMI_ZONE_MAX_COUNT];

        private bool _tsmRealDisabled;

        private int[] botZoneValues = new int[16];

        private string oldProfilerName;

        private Label uiKicSampleRateGuidance;
        private Dictionary<Control, Rectangle> _kicGuidanceBaseBounds;
        private Size _kicGuidanceBaseSize;
        private bool _layingOutKicGuidance;

        public bool IsAutoShowingProfileViewer
        {
            get { return uiAutoViewEnabled.Checked; }
            set { uiAutoViewEnabled.Checked = value; }
        }

        public bool ExtraSensorPlcEnabeld
        {
            get { return uiExtraSensorPlcEnabled.Checked; }
            set { uiExtraSensorPlcEnabled.Checked = value; }
        }

        public bool _Is1stZoneEnabled
        {
            get
            {
                if (main.GetProgramType() == Program.DUAL_REAR_PROGRAMS)
                {
                    if (main.GetOtherMain() != null && main.GetOtherMain().UiSettingPage != null)
                    {
                        return main.GetOtherMain().UiSettingPage._tsmRealDisabled;
                    }
                }
                return _tsmRealDisabled;
            }
        }

        public int SensorNumber => uiSensorNumber.Value.ToInt();

        public int TsmRealSensorNumber => IsTsmRealProfile() ? _cfg.SetTSMRealTCCount : 0;

        /// <summary>
        /// 1 or 2
        /// </summary>
        public int SensorControllerNumber => uiSensorControllerNumber.Value.ToInt();

        /// <summary>
        /// 1 to 32
        /// </summary>
        public int SensorcontrollerAddress => uiSensorControllerAddress.Value.ToInt();

        public int ConveyorLength => uiConveyorLength.Value.ToInt();

        public int SensorPosition => uiSensorPosition.Value.ToInt();

        public int SensorInterval => uiSensorInterval.Value.ToInt();

        public int ZonePosition => uiZonePosition.Value.ToInt();

        public int FilteringCount => uiFilteringCount.Value.ToInt();

        public ComboBox ProfilerType => cmbProfilerType;

        public event TEvent Applied;

        public ConfigurationSettingView(MainForm main)
        {
            InitializeComponent();

            this.main = main;
            this._cfg = main.Cfg;
            this.Dock = DockStyle.Fill;

            InitializeKicSampleRateGuidance();

            MoveWindowToCenter();

            InitializeAll();
        }

        private void InitializeKicSampleRateGuidance()
        {
            _kicGuidanceBaseSize = panel8.Size;
            _kicGuidanceBaseBounds = new Dictionary<Control, Rectangle>();
            foreach (Control child in panel8.Controls)
                _kicGuidanceBaseBounds.Add(child, child.Bounds);

            uiKicSampleRateGuidance = new Label
            {
                Name = "uiKicSampleRateGuidance",
                Font = uiProfilerModelLabel.Font,
                ForeColor = uiProfilerModelLabel.ForeColor,
                AutoSize = false,
                AutoEllipsis = false,
                UseCompatibleTextRendering = true,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 4, 6, 4),
                Visible = false
            };
            panel8.Controls.Add(uiKicSampleRateGuidance);
            zz.AutoScroll = true;
            cmbProfilerType.SelectedIndexChanged += delegate { UpdateKicSampleRateGuidance(); };
            uiKicSampleRateGuidance.FontChanged += delegate { UpdateKicSampleRateGuidance(); };
            zz.SizeChanged += delegate { MoveWindowToCenter(); };
            UpdateKicSampleRateGuidance();
        }

        private void UpdateKicSampleRateGuidance()
        {
            if (uiKicSampleRateGuidance == null) return;
            var culture = Langs.Culture ?? System.Globalization.CultureInfo.CurrentUICulture;
            uiKicSampleRateGuidance.Text = culture.Name.StartsWith("ko", StringComparison.OrdinalIgnoreCase)
                ? "KIC X5 Sample Rate: 4회/초(0.25초) · 2회/초(0.5초) — 파일 시간 정보 우선, 없으면 0.25초 적용"
                : "KIC X5 Sample Rate: 4/s (0.25 s) · 2/s (0.5 s) — file timestamps first; otherwise 0.25 s";
            using (Graphics graphics = CreateGraphics())
                LayoutKicSampleRateGuidance(graphics);
        }

        private void LayoutKicSampleRateGuidance(Graphics graphics)
        {
            if (uiKicSampleRateGuidance == null || _layingOutKicGuidance) return;
            _layingOutKicGuidance = true;
            panel8.SuspendLayout();
            try
            {
                bool visible = CFG.GetProfilerType(Convert.ToString(cmbProfilerType.SelectedItem)) == ProfileType.KIC2;
                Rectangle zone = _kicGuidanceBaseBounds[uiZoneInfoPanel];
                SizeF text = graphics.MeasureString(uiKicSampleRateGuidance.Text, uiKicSampleRateGuidance.Font);
                int height = (int)Math.Ceiling(text.Height) + uiKicSampleRateGuidance.Padding.Vertical;
                int width = Math.Max(zone.Width, (int)Math.Ceiling(text.Width) + uiKicSampleRateGuidance.Padding.Horizontal);
                int offset = visible ? height + 4 : 0;

                // 모델/언어/DPI 전환 때 기존 좌표에서 계산하여 행 간격이 누적되지 않게 합니다.
                foreach (var item in _kicGuidanceBaseBounds)
                {
                    Rectangle bounds = item.Value;
                    if (bounds.Top >= zone.Top) bounds.Y += offset;
                    item.Key.Bounds = bounds;
                }
                uiKicSampleRateGuidance.SetBounds(zone.Left, zone.Top, width, height);
                uiKicSampleRateGuidance.Visible = visible;
                panel8.Size = new Size(
                    visible ? Math.Max(_kicGuidanceBaseSize.Width, zone.Left + width + (_kicGuidanceBaseSize.Width - zone.Right)) : _kicGuidanceBaseSize.Width,
                    _kicGuidanceBaseSize.Height + offset);
                zz.AutoScrollMinSize = new Size(panel8.Width + 6, panel8.Height + 6);
            }
            finally
            {
                panel8.ResumeLayout();
                _layingOutKicGuidance = false;
            }
            MoveWindowToCenter();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // 현재 화면의 글꼴/DPI 측정값을 사용하고, 기존 화면 전체의 배율 정책은 유지합니다.
            LayoutKicSampleRateGuidance(e.Graphics);
            base.OnPaint(e);
        }

        protected override void OnResize(EventArgs e)
        {
            MoveWindowToCenter();

            base.OnResize(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            numRamp1Unit.Value = PREF.Get().Ramp1Unit;
            numRamp2Unit.Value = PREF.Get().Ramp2Unit;
            numCoolUnit.Value = PREF.Get().CoolUnit;

            uiChkUseSimulation.Checked = PREF.Get().UseSimulation;

            uiChkUseZoneDisplay.Checked = PREF.Get().UseZoneDisplay;
            uiZoneInfoPanel.Visible = uiChkUseZoneDisplay.Checked;

            uiChkShowPcbMoveMarker.Checked = PREF.Get().ShowPcbMoveMarker;

        }

        protected void uiGlobalLanguageSelectedLabel_DoubleClick(object sender, EventArgs e)
        {
            //ExportLanguageFile();
        }

        protected void ui1stZoneValue_TextChanged(object sender, EventArgs e)
        {
            //if (main.GetDualMain() != null) {
            //  DualMain dmain = main.GetDualMain();
            //  if (main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS) {
            //    Main fmain = dmain.GetFrontMain();
            //    if (fmain.getSetting().UseMMIZoneTemp() && fmain.getSetting().UseFirstTemp()) {
            //      if (fmain.getSetting().zoneTempChecks[0].Visible) {
            //        fmain.getSetting().zoneTempTextBoxs[0].SetValue(fmain.getSetting().textFirstTemp.GetIntValue());
            //      }
            //    }
            //  }
            //  else if (main.GetProgramType() == Program.DUAL_REAR_PROGRAMS) {
            //    Main rmain = dmain.GetRearMain();
            //    if (rmain.getSetting().UseMMIZoneTemp() && rmain.getSetting().UseFirstTemp()) {
            //      if (rmain.getSetting().zoneTempChecks[0].Visible) {
            //        rmain.getSetting().zoneTempTextBoxs[0].SetValue(rmain.getSetting().textFirstTemp.GetIntValue());
            //      }
            //    }
            //  }
            //}
            //else {
            //  if (UseMMIZoneTemp() && UseFirstTemp()) {
            //    if (zoneTempTextBoxs[0].Visible) {
            //      zoneTempTextBoxs[0].SetValue(textFirstTemp.GetIntValue());
            //    }
            //  }
            //}
        }

        protected void uiZoneEnableds_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            for (int i = 0; i < uiZoneEnableds.Length; i++)
            {
                if (check.Equals(uiZoneEnableds[i]))
                {
                    uiZoneValues[i].Enabled = !check.Checked || uiZoneNumber.Enabled;
                    return;
                }
            }
        }

        protected void uiSpecOutCaptureEnabled_CheckedChanged(object sender, EventArgs e)
        {
            SetVisibleWarningLimits();
        }

        protected void uiMmiZoneValueEnabled_CheckedChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < uiZoneEnabledsBackgrounds.Length; i++)
            {
                uiZoneEnableds[i].Checked = uiMmiZoneValueEnabled.Checked;
            }
        }

        protected void uiPlcEnabled_CheckedChanged(object sender, EventArgs e)
        {
            SetUsePLCComponent();
            main.RS232C_SetSerial();
        }

        protected void ui1stZoneEnabled_CheckedChanged(object sender, EventArgs e)
        {
            ui1stZoneValue.Enabled = ui1stZoneEnabled.Checked;

            if (main.UiProfileDataView != null)
            {
                main.UiProfileDataView.ReDrawZoneSerise();
            }
            if (main.GetOtherMain() != null)
            {
                main.GetOtherMain().UiSettingPage.ui1stZoneValue.Enabled = main.GetOtherMain().UiSettingPage.ui1stZoneEnabled.Checked;
                main.GetOtherMain().UiProfileDataView.ReDrawZoneSerise();
            }
        }

        protected void uiDataLogPathButton_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            folderDialog.SelectedPath = uiDataLogPath.Text;

            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                SetDataLogPath(folderDialog.SelectedPath);

            }
        }

        protected void uiSaveButton_Click(object sender, EventArgs e)
        {
            var rst = MessageBox.Show(TsmLangs.ApplyThisSettings, "RTPM", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult.No == rst)
            {
                return;
            }

            PREF.Get().ProfileType = CFG.GetProfilerType(Convert.ToString(cmbProfilerType.SelectedItem));

            PREF.Get().Ramp1Unit = (int)numRamp1Unit.Value;
            PREF.Get().Ramp2Unit = (int)numRamp2Unit.Value;
            PREF.Get().CoolUnit = (int)numCoolUnit.Value;
            PREF.Get().UseZoneDisplay = uiChkUseZoneDisplay.Checked;
            PREF.Get().UseSimulation = uiChkUseSimulation.Checked;
            PREF.Get().ShowPcbMoveMarker = uiChkShowPcbMoveMarker.Checked;
            PREF.Set();

            main.NotifyChanged_UseSimulation(PREF.Get().UseSimulation);
            main.NotifyChanged_UseZoneDisplay(PREF.Get().UseZoneDisplay);

            int type = uiAnalysisType.SelectedIndex;
            main.Cfg.SelectedAnalysisType = type;

            //switch (type)
            //{
            //    case (int)RTPMsOptionProperties.AnalysisType.Seilieco:
            //        main.Pref.SelectedAnalysisType = (int)RTPMsOptionProperties.AnalysisType.Seilieco;
            //        break;

            //    case (int)RTPMsOptionProperties.AnalysisType.Kick:
            //        main.Pref.SelectedAnalysisType = (int)RTPMsOptionProperties.AnalysisType.Kick;
            //        break;

            //    case (int)RTPMsOptionProperties.AnalysisType.DeltaT:
            //        main.Pref.SelectedAnalysisType = (int)RTPMsOptionProperties.AnalysisType.DeltaT;
            //        break;

            //    case (int)RTPMsOptionProperties.AnalysisType.Div:
            //        main.Pref.SelectedAnalysisType = (int)RTPMsOptionProperties.AnalysisType.Div;
            //        break;

            //    case (int)RTPMsOptionProperties.AnalysisType.Uisys:
            //        main.Pref.SelectedAnalysisType = (int)RTPMsOptionProperties.AnalysisType.Uisys;
            //        break;

            //    default:
            //        main.Pref.SelectedAnalysisType = (int)RTPMsOptionProperties.AnalysisType.Default;
            //        break;
            //}
            //Main.//rtpmLog.Info( "[Apply] Analysis Type: " + main.Pref.SelectedAnalysisType );

            main.Cfg.SelCompany = uiCompanyType.SelectedIndex;
            //Main.//rtpmLog.Info( "[Apply] Company: " + main.Pref.SelCompany );

            main.Cfg.UseSecsGem = uiChk_UseSecsGem.Checked;
            main?.UiRecipePage?.UpdateUI_SecsGemEnabled();
            main?.UiRecipePage?.ApplySettings();

            if (main != null && main.Cfg != null && uiKickSlopeInterval != null)
                main.Cfg.KickSlopeInterval = (int)uiKickSlopeInterval.Value;
            //Main.//rtpmLog.Info( "[Apply] Kick Slope Interval: " + main.Pref.KickSlopeInterval );

            main.Cfg.ViewDataLogEnabled = uiChk_ViewDataLogEnabled.Checked;

            ApplySettings();

            main.UiProfileDataView.UpdateProfileChartSeries2(true);
            main.UiProfileDataView.ApplyPcbMoveMarkerOption();
        }

        protected void uiTsmRealSensorButton_Click(object sender, EventArgs e)
        {
            TSMRealTcDistanceSettingForm dlg = new TSMRealTcDistanceSettingForm(main);
            dlg.ShowDialog(this);
        }

        protected void uiAllApplyButton_Click(object sender, EventArgs e)
        {
            int v = uiZoneLength.GetIntValue();
            if (v >= 0)
            {
                for (int i = 0; i < uiZoneLengths.Length; i++)
                {
                    uiZoneLengths[i].SetValue(v);
                }
            }
        }

        protected void uiSensorIntervalButton_Click(object sender, EventArgs e)
        {
            TcDistanceSettingForm dlg = new TcDistanceSettingForm(main, SensorNumber);
            dlg.ShowDialog(this);
        }

        protected void uiSubLogPathButton_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            folderDialog.SelectedPath = uiSubLogPath.Text;
            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                SetSubLogPath(folderDialog.SelectedPath);

            }
        }

        protected void cmbProfilerType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            OnCmbProfilerTypeChanged();
        }

        protected void uiSerialPortNumber_SelectionChangeCommitted(object sender, EventArgs e)
        {
            NotifySerialPortNumberChanged();
        }

        protected void uiGlobalLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            NotifyLanguageChanged();
            main.UiRecipePage.SetRecipeTitlesToDefault();
        }

        protected void uiConveyorUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (main.UiRecipePage != null)
            {
                main.UiRecipePage.SetConveyorSpeedUnit(GetConveyorUnit());
            }
            if (main.UiProfileDataView != null)
            {
                main.UiProfileDataView.SetConveyorSpeedUnit(GetConveyorUnit());
            }
            if (main.UiTcSensorDataView != null)
            {
                main.UiTcSensorDataView.InitializeConveyorSpeed(GetConveyorUnit());
            }
            if (main.UiLogPage != null)
            {
                main.UiLogPage.ChangeCVSUnit(GetConveyorUnit());
            }
        }

        protected void uiSensorNumber_LostFocus(object sender, EventArgs e)
        {
            if (uiExtraSensorPlcEnabled.Checked)
            {
                if (main.ExtraSensorPlcLinker != null)
                {
                    main.ExtraSensorPlcLinker.TimerStart();
                }
            }
            else
            {
                if (main.TcSerialPort != null && !uiExtraSensorPlcEnabled.Checked)
                {
                    main.TcSerialPort.TimerStart();
                }

                if (main.ExtraSensorPlcLinker != null && uiExtraSensorPlcEnabled.Checked)
                {
                    main.ExtraSensorPlcLinker.TimerStart();
                }
            }

            if (main.UiTcSensorDataView != null)
            {
                main.UiTcSensorDataView.StartDataLoggingTimer();
            }
        }

        protected void uiSensorNumber_GotFocus(object sender, EventArgs e)
        {
            if (uiExtraSensorPlcEnabled.Checked)
            {
                if (main.ExtraSensorPlcLinker != null)
                {
                    main.ExtraSensorPlcLinker.TimerStop();
                }
            }
            else
            {
                if (main.TcSerialPort != null)
                {
                    main.TcSerialPort.TimerStop();
                }
            }
            if (main.UiTcSensorDataView != null)
            {
                main.UiTcSensorDataView.StopDataLoggingTimer();
            }
        }

        protected void uiZoneNumber_ValueChanged(object sender, EventArgs e)
        {
            NotifyZoneNumberChanged();
        }

        protected void uiSensorInfos_ValueChanged(object sender, EventArgs e)
        {
            SetChangeSerialInformation();
            if (main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS)
            {
                if (main.GetOtherMain() != null && main.GetOtherMain().UiSettingPage != null)
                {
                    main.GetOtherMain().UiSettingPage.SetSensorNumber(SensorNumber);
                }
            }
        }

        protected void uiLaneNumber_ValueChanged(object sender, EventArgs e)
        {
            SetPcbSensorNumber();
        }

        protected void uiSensorPosition_KeyDown(object sender, KeyEventArgs e)
        {
            StopSensorLinkerTimer();

            StopExtraSensorPlcLinkerTimer();
        }

        protected void uiSensorPosition_KeyUp(object sender, KeyEventArgs e)
        {
            StartSensorLinkerTimer();

            StartExtraSensorPlcLinkerTimer();
        }

        public void MoveWindowToCenter()
        {
            if (zz == null || panel8 == null) return;
            Point scroll = zz.AutoScrollPosition;
            panel8.Location = new Point(
                Math.Max(3, (zz.ClientSize.Width - panel8.Width) / 2) + scroll.X,
                Math.Max(3, (zz.ClientSize.Height - panel8.Height) / 2 - 10) + scroll.Y);
        }

        public void ApplySettings()
        {
            UpdateData(true);
        }

        private void UpdateUI()
        {
            if (cbbSerialPortNumber.Items.Count > 0 && _cfg.SetSequencer != null && _cfg.SetSequencer.Length > 0)
            {
                cbbSerialPortNumber.SelectedItem = _cfg.SetSequencer;
                if (main.GetOtherMain() != null)
                {
                    cbbSerialPortNumber.SelectedItem = _cfg.SetSequencer;
                }
            }
            var profilerModel = CFG.GetProfilerModelDisplayName(_cfg.SetProfilerModel);
            cmbProfilerType.SelectedItem = profilerModel;
            oldProfilerName = cmbProfilerType.SelectedItem == null ? profilerModel : cmbProfilerType.SelectedItem.ToString();
            uiTsmRealSensorButton.Visible = IsTsmRealProfile();
            uiTsmRealSensorNumber.Text = _cfg.SetTSMRealTCCount.ToString();
            uiTsmRealSensorNumber.Visible = IsTsmRealProfile();
            uiPcbSize.Value = _cfg.SetPcbSize;
            uiConveyorLength.Value = _cfg.SetCVLength;

            textFTPHostIP.Text = _cfg.SetIpAddress;
            textPort.Text = Convert.ToString(_cfg.SetPort);
            textUser.Text = _cfg.SetUserName;
            textPassword.Text = _cfg.SetPassword;
            textEquipment.Text = _cfg.SetEquipment;
            uiGlobalLanguage.SelectedItem = _cfg.SetLanguage;
            NotifyLanguageChanged();

            uiSpecOutCaptureEnabled.Checked = _cfg.SetUseSpecOutCapture;

            uiLogSaveInterval.Value = _cfg.SetDataSaveTime;
            uiAutoViewEnabled.Checked = _cfg.SetAutoViewer;
            checkSaveTFTemp.Checked = _cfg.IsNotSaveRfTemp;
            checkBackUpAll.Checked = _cfg.IsNotBackUpAll;

            uiSensorNumber.Value = main.GetProgramType() == Program.DUAL_REAR_PROGRAMS ? main.GetOtherMain().Cfg.SetTCChannelNo : _cfg.SetTCChannelNo;
            uiSensorControllerNumber.Value = _cfg.SetTemperatureControlNo;
            uiSensorControllerAddress.Value = _cfg.SetFirstTemperatureControlAddr;
            uiLaneNumber.Value = _cfg.SetPcbSensorNo;
            uiFilteringCount.Value = _cfg.SetFilteringCount;

            uiSensorPosition.Value = _cfg.SetDistanceSensor;
            uiSensorInterval.Value = _cfg.SetDistanceTCandTC;
            uiZonePosition.Value = _cfg.SetDistanceTCandZone;
            uiZoneNumber.Value = _cfg.SetZoneSize;

            checkUseWarning.Checked = _cfg.IsUseWarningLimits;
            uiExtraSensorPlcEnabled.Checked = _cfg.SetUsePLC;

            for (int i = 0; i < uiZoneLengths.Length; i++)
            {
                uiZoneLengths[i].SetValue(_cfg.SetZoneDistance[i]);
                uiZoneValues[i].SetValue(_cfg.SetZoneTemps[i]);
                uiZoneNames[i].Text = _cfg.SetZoneNames[i];
                uiZoneEnableds[i].Checked = _cfg.SetZoneUseMMITemps[i];
            }
            uiConveyorUnit.SelectedItem = CFG.CVS_ITEMS[_cfg.SetCvsUnit];

            ui1stZoneEnabled.Checked = _cfg.SetUseFirstTemp;
            ui1stZoneValue.SetValue(_cfg.SetFirstTemp);

            uiSubLogPathButton.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS;

            if (!string.IsNullOrEmpty(_cfg.SetProfileSubDirectory))
            {
                SetSubLogPath(_cfg.SetProfileSubDirectory);
            }

            if (string.IsNullOrEmpty(_cfg.PathOfDataSaveDirectory))
            {
                SetDataLogPath(MainForm.GetDataDirectory());
            }
            else
            {
                SetDataLogPath(main.GetDirectoryNameOfResultData());
            }

            NotifyZoneNumberChanged();
            SetVisibleWarningLimits();
            SetEnabledTempControlNumber(false);
            SetPcbSensorNumber();

            chkRightToLeft.Checked = PREF.Get().IsChartReversed;
            txtMmiSyncDelayTime.Value = PREF.Get().MmiSyncDelayTime_sec;
            chkUseDebugLog.Checked = PREF.Get().UseDebugLog;
            uiChkShowPcbMoveMarker.Checked = PREF.Get().ShowPcbMoveMarker;
        }

        public void UpdateData(bool changeOther)
        {
            if (cbbSerialPortNumber.SelectedItem != null)
            {
                _cfg.SetSequencer = cbbSerialPortNumber.SelectedItem.ToString();
            }
            _cfg.SetProfilerModel = CFG.GetProfilerModelDisplayName(Convert.ToString(cmbProfilerType.SelectedItem));
            _cfg.SetPcbSize = GetPcbSize();
            _cfg.SetCVLength = ConveyorLength;

            _cfg.SetIpAddress = textFTPHostIP.Text;
            _cfg.SetPort = Convert.ToInt32(textPort.Text);
            _cfg.SetUserName = textUser.Text;
            _cfg.SetPassword = textPassword.Text;
            _cfg.SetEquipment = textEquipment.Text;

            _cfg.SetUseSpecOutCapture = uiSpecOutCaptureEnabled.Checked;

            _cfg.SetLanguage = uiGlobalLanguage.SelectedItem.ToString();
            _cfg.SetDataSaveTime = Convert.ToInt32(uiLogSaveInterval.Value);
            _cfg.SetAutoViewer = uiAutoViewEnabled.Checked;
            _cfg.IsNotSaveRfTemp = checkSaveTFTemp.Checked;
            _cfg.IsNotBackUpAll = checkBackUpAll.Checked;

            _cfg.SetTCChannelNo = SensorNumber;
            _cfg.SetTemperatureControlNo = Convert.ToInt32(uiSensorControllerNumber.Value);
            _cfg.SetFirstTemperatureControlAddr = Convert.ToInt32(uiSensorControllerAddress.Value);
            _cfg.SetPcbSensorNo = Convert.ToInt32(uiLaneNumber.Value);
            _cfg.SetFilteringCount = Convert.ToInt32(uiFilteringCount.Value);

            _cfg.SetDistanceSensor = Convert.ToInt32(uiSensorPosition.Value);
            _cfg.SetDistanceTCandTC = Convert.ToInt32(uiSensorInterval.Value);
            _cfg.SetDistanceTCandZone = Convert.ToInt32(uiZonePosition.Value);
            _cfg.SetZoneSize = Convert.ToInt32(uiZoneNumber.Value);
            _cfg.SetUsePLC = uiExtraSensorPlcEnabled.Checked;
            _cfg.SetUseFirstTemp = ui1stZoneEnabled.Checked;
            _cfg.SetFirstTemp = ui1stZoneValue.GetIntValue();

            for (int i = 0; i < _cfg.SetZoneDistance.Length; i++)
            {
                _cfg.SetZoneDistance[i] = uiZoneLengths[i].GetIntValue();
                _cfg.SetZoneTemps[i] = uiZoneValues[i].GetIntValue();
                _cfg.SetZoneNames[i] = uiZoneNames[i].Text;
                _cfg.SetZoneUseMMITemps[i] = uiZoneEnableds[i].Checked;
            }
            //_cfg.SetZoneDistance = getZoneDistanceValues();
            //_cfg.IsUseWarningLimits = checkUseWarning.Checked;

            _cfg.SetCvsUnit = uiConveyorUnit.SelectedIndex;

            _cfg.SetProfileSubDirectory = uiSubLogPath.Text;

            if (main != null)
            {
                if (main.UiProfileDataView != null)
                {
                    _cfg.WhiteBackgroundChart = main.UiProfileDataView.IsWhiteBackgroundChart;
                    if (changeOther)
                    {
                        main.UiProfileDataView.SetDataLoggingTimer();
                    }
                }
                if (changeOther)
                {
                    if (main.UiTcSensorDataView != null)
                    {
                        main.UiTcSensorDataView.SetDataLoggingTimerInterval();
                    }
                }
            }

            CFG.Set(_cfg, main.GetProgramType() != 2);

            if (changeOther)
            {
                main.CheckSettingChangedActionIfDiff();
            }

            PREF.Get().IsChartReversed = chkRightToLeft.Checked;
            PREF.Get().MmiSyncDelayTime_sec = txtMmiSyncDelayTime.Value.ToInt();
            PREF.Get().UseDebugLog = chkUseDebugLog.Checked;
            PREF.Get().ShowPcbMoveMarker = uiChkShowPcbMoveMarker.Checked;
            PREF.Set();

            main?.UseDebugLog(PREF.Get().UseDebugLog);
            main?.UiProfileDataView?.ApplyPcbMoveMarkerOption();

            Applied?.Invoke(this);
        }

        public void SetEnabledTempControlNumber(bool change)
        {
            if (IsTsmRealProfile())
            {
                uiSensorControllerNumber.Enabled = !_cfg.SetTSMRealUseOneLineChannel;
                if (_cfg.SetTSMRealUseOneLineChannel)
                {
                    uiSensorControllerNumber.Value = 1;
                }
            }
            else
            {
                uiSensorControllerNumber.Enabled = true;
            }

            uiTsmRealSensorNumber.Text = _cfg.SetTSMRealTCCount.ToString();

            if (change)
            {
                SetTCChannelAndSerialInformation();
            }
            else
            {
                SetChangeSerialInformation();
            }
        }

        public void SetSensorNumber(int number)
        {
            uiSensorNumber.Value = number;
        }

        public void SetTCChannelAndSerialInformation()
        {
            if (main.UiTcSensorDataView != null)
            {
                main.UiTcSensorDataView.IntializeSensorDataDisplay();
            }
            SetChangeSerialInformation();
        }

        /// <summary>
        /// 현재 온도 컨트롤러 포트 상태에 따라 "TSM_REAL 프로파일 항목을 프로파일 선택 콤보박스에서 숨기거나 다시 보이게" 하고, 듀얼이면 반대편(OtherMain)까지 똑같이 동기화한다.
        /// --> MMI ZONE 상태일시 프로파일 모델에서 TSM_REAL 항목이 보이지 않는다.
        /// </summary>
        public void OnTsmRealDisabledChanged()
        {
            if (_tsmRealDisabled)
            {
                if (IsTsmRealProfile())
                {
                    cmbProfilerType.SelectedIndex = 0;
                    OnCmbProfilerTypeChanged();
                }
                cmbProfilerType.Items.Remove(CFG.PROFILE_TSM_REAL);
                main.GetOtherMain()?.UiSettingPage.ProfilerType.Items.Remove(CFG.PROFILE_TSM_REAL);
            }
            else
            {
                if (!cmbProfilerType.Items.Contains(CFG.PROFILE_TSM_REAL))
                {
                    cmbProfilerType.Items.Add(CFG.PROFILE_TSM_REAL);
                    main.GetOtherMain()?.UiSettingPage.ProfilerType.Items.Add(CFG.PROFILE_TSM_REAL);
                }
            }
        }

        /// <summary>
        /// 현재 온도 컨트롤러 포트 상태에 따라 Zone Display에서 1st, Temp 숨기거나 다시 보이게하고, 듀얼이면 반대편(OtherMain)까지 똑같이 동기화한다.
        /// --> MMI ZONE 상태일 시 Zone Display에서 1st, Temp를 보이게 한다.
        /// </summary>
        public void Notify1stZoneEnabledChanged()
        {
            ui1stZoneEnabled.Visible = _Is1stZoneEnabled;
            ui1stZoneValue.Visible = _Is1stZoneEnabled;

            if (main.GetOtherMain() != null)
            {
                main.GetOtherMain().UiSettingPage.ui1stZoneEnabled.Visible = _Is1stZoneEnabled;
                main.GetOtherMain().UiSettingPage.ui1stZoneValue.Visible = _Is1stZoneEnabled;
            }
        }

        public void SetBotZoneValue(int index, int temp)
        {
            if (botZoneValues != null && botZoneValues.Length > index)
            {
                botZoneValues[index] = temp;
            }
        }

        public void SetZoneValue(int i, int value)
        {
            if (uiZoneEnableds[i].Checked)
            {
                uiZoneValues[i].SetValue(value);
            }

            var length = uiZoneLengths[i].GetIntValue();
            value = uiZoneValues[i].GetIntValue();

            main.UiProfileDataView.AddZoneDataPoints(i, length, value);
        }

        public void SetZoneValues()
        {
            int size = uiZoneNumber.Value.ToInt();

            for (int i = 0; i < size; i++)
            {
                var value = uiZoneValues[i].GetIntValue();
                var length = uiZoneLengths[i].GetIntValue();

                main.UiProfileDataView.AddZoneDataPoints(i, length, value);
            }
        }

        public void SetZoneNumber(int i)
        {
            if (uiZoneNumber.Value != i)
            {
                if (i > uiZoneNumber.Maximum)
                {
                    uiZoneNumber.Value = uiZoneNumber.Maximum;
                }
                else if (i < uiZoneNumber.Minimum)
                {
                    uiZoneNumber.Value = uiZoneNumber.Minimum;
                }
                else
                {
                    uiZoneNumber.Value = i;
                }

                NotifyZoneNumberChanged();
            }

            if (_Is1stZoneEnabled)
            {
                if (IsFirstTemperatureEnabled())
                {
                    i = i + 1;
                }
                if (uiSensorNumber.Value != i)
                {
                    //updownTCChannelNO.Value = i;
                    if (i > uiSensorNumber.Maximum)
                    {
                        uiSensorNumber.Value = uiSensorNumber.Maximum;
                    }
                    else if (i < uiSensorNumber.Minimum)
                    {
                        uiSensorNumber.Value = uiSensorNumber.Minimum;
                    }
                    else
                    {
                        uiSensorNumber.Value = i;
                    }

                    main.CheckSettingChangedActionIfDiff();
                    if (main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS)
                    {
                        if (main.GetOtherMain() != null && main.GetOtherMain().UiSettingPage != null)
                        {
                            main.GetOtherMain().CheckSettingChangedActionIfDiff();
                        }
                    }
                }
            }
        }

        public void SetLaneNumber(int i)
        {
            uiLaneNumber.Value = i;
        }

        public void SetLinkError(bool error)
        {
            if (uiSerialPortLabel != null)
            {
                uiLinkDisplay.ButtonChecked = !error;
            }
        }

        public void SetSubLogPath(string dir)
        {
            if (!string.IsNullOrEmpty(dir))
            {
                uiSubLogPath.Text = dir;
                _cfg.SetProfileSubDirectory = dir;
                if (main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS)
                {
                    if (main.GetOtherMain() != null && main.GetOtherMain().UiSettingPage != null)
                    {
                        main.GetOtherMain().UiSettingPage.SetSubLogPath(dir);
                    }
                }
            }
        }

        public void SetDataLogPath(string dir)
        {
            if (string.IsNullOrEmpty(dir) == false)
            {
                _cfg.PathOfDataSaveDirectory = dir;
                uiDataLogPath.Text = dir;

                // Dual Option
                if (main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS)
                {
                    if (main.GetOtherMain() != null && main.GetOtherMain().UiSettingPage != null)
                    {
                        main.GetOtherMain().UiSettingPage.SetDataLogPath(dir);
                    }
                }
            }
        }

        public bool IsUseWarning()
        {
            return checkUseWarning.Checked;
        }

        public bool IsUseWarningLimits()
        {
            return checkUseWarning.Checked;
        }

        public bool IsTsmRealProfile()
        {
            return CFG.GetProfilerType(Convert.ToString(cmbProfilerType.SelectedItem)) == ProfileType.TSM_REAL;
        }

        public bool IsExcelProfiler()
        {
            var profileType = CFG.GetProfilerType(Convert.ToString(cmbProfilerType.SelectedItem));
            return profileType == ProfileType.SMP306 || profileType == ProfileType.SUPER_MOLE || profileType == ProfileType.SMP308;
        }

        public bool IsSpecOutCaptureEnabled()
        {
            return uiSpecOutCaptureEnabled.Checked;
        }

        public bool IsFirstTemperatureEnabled()
        {
            /*
            if (main.GetProgramType() == Program.DUAL_REAR_PROGRAMS) {
              if (main.GetOtherMain() != null && main.GetOtherMain().getSetting() != null) {
                return main.GetOtherMain().getSetting().checkFirstTemp.Checked;
              }
            }*/
            return ui1stZoneEnabled.Checked;
        }

        public int GetPcbSize()
        {
            try
            {
                return Convert.ToInt32(uiPcbSize.Value);
            }
            catch
            {
                return 100;
            }
        }

        public int GetZoneSize()
        {
            return Convert.ToInt32(uiZoneNumber.Value);
        }

        public int GetPcbSensorNumber()
        {
            try
            {
                return Convert.ToInt32(uiLaneNumber.Value);
            }
            catch
            {
            }
            return 1;
        }

        public int GetSelectedLanguage()
        {
            if (uiGlobalLanguage.SelectedIndex == 0)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }

        public int GetConveyorUnit()
        {
            return uiConveyorUnit.SelectedIndex;
        }

        public string GetZoneName(int index)
        {
            return uiZoneNames[index].Text;
        }

        public string GetSelectedLanguageName()
        {
            return uiGlobalLanguage.SelectedItem.ToString();
        }

        public string Get1stZoneValueHex()
        {
            return ui1stZoneValue.GetIntValue().ToHex();
        }

        public ArrayList GetTopZoneValues()
        {
            ArrayList ret = new ArrayList();
            if (uiZoneValues != null && uiZoneValues.Length > 0)
            {
                foreach (NTextBox tb in uiZoneValues)
                {
                    ret.Add(tb.GetIntValue());
                }
            }

            return ret;
        }

        public ArrayList GetBotZoneValues()
        {
            ArrayList ret = new ArrayList();
            if (botZoneValues != null)
            {
                foreach (int i in botZoneValues)
                {
                    ret.Add(i);
                }
            }
            return ret;
        }

        private TextBox GetNewTextBox(int x, int y)
        {
            TextBox box = new TextBox();
            box.Location = new System.Drawing.Point(x, y);
            box.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            box.TextAlign = HorizontalAlignment.Center;
            // box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            box.MaxLength = 5;
            box.Size = new System.Drawing.Size(ZONE_NAME_SIZE, 21);
            box.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            return box;
        }

        private NTextBox GetNewNTextBox(int x, int y)
        {
            NamkangControls.NTextBox box = new NamkangControls.NTextBox();
            box.Location = new System.Drawing.Point(x, y);
            box.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            //box.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            box.SetDecimalPlace = 1;
            box.SetMax = 5000D;
            box.SetMin = 0D;
            box.Size = new System.Drawing.Size(ZONE_NAME_SIZE, 21);
            box.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            return box;
        }

        private ArrayList GetIniFileNameWithoutExtension()
        {
            var dirPath = Path.GetDirectoryName(Application.ExecutablePath) + "\\Language";
            var retVal = new ArrayList();

            retVal.Add("Korean");
            retVal.Add("English");

            if (Directory.Exists(dirPath))
            {
                var filePaths = Directory.GetFiles(dirPath);

                for (var i = 0; i < filePaths?.Length; i++)
                {
                    if (File.Exists(filePaths[i]))
                    {
                        //var fname = filePaths[i].Substring( filePaths[i].LastIndexOf( "\\" ) + 1 );
                        //fname = fname.Remove( fname.LastIndexOf( "." ) );
                        //var ext = files[i].Substring( files[i].LastIndexOf( "." ) + 1 ).ToUpper();
                        var fileName = Path.GetFileNameWithoutExtension(filePaths[i]);
                        var extension = Path.GetExtension(filePaths[i]).ToUpper();

                        if (extension.Equals(".INI"))
                        {
                            retVal.Add(fileName);
                        }
                    }
                }
            }
            return retVal;
        }

        private void SetChangeSerialInformation()
        {
            int sensorNumber1Ctrl = SensorNumber;
            int sensorNumber2Ctrl = sensorNumber1Ctrl;
            int ctrlNumber = SensorControllerNumber;
            int ctrlAddress = SensorcontrollerAddress;

            if (IsTsmRealProfile())
            {
                if (_cfg.SetTSMRealUseOneLineChannel)
                {
                    sensorNumber2Ctrl = _cfg.SetTSMRealTCCount;
                    ctrlNumber = 2;
                }
                else
                {
                    sensorNumber1Ctrl = SensorNumber + TsmRealSensorNumber;
                }
            }

            if (main.TcSerialPort != null)
            {
                main.TcSerialPort.setTempCount = sensorNumber1Ctrl;
                main.TcSerialPort.setTempCountOther = sensorNumber2Ctrl;
                main.TcSerialPort.setChannelCount = ctrlNumber;
                main.TcSerialPort.setChannelStartAddress = ctrlAddress;
            }

            if (main.ExtraSensorPlcLinker != null)
            {
                main.ExtraSensorPlcLinker.ChangeInformation(sensorNumber1Ctrl, sensorNumber2Ctrl, ctrlNumber, ctrlAddress);
            }
        }

        private void SetSerialPortNumber(object item)
        {
            if (!string.IsNullOrEmpty(item.ToString()))
            {
                cbbSerialPortNumber.SelectedItem = item;
            }
        }

        private void SetVisibleWarningLimits()
        {
            main.SetVisibleWarningLimits(checkUseWarning.Checked);
            if (main.UiRecipePage != null)
            {
                main.UiRecipePage.SetWarningLimitEnableds(checkUseWarning.Checked);
            }
        }

        private void SetPcbSensorNumber()
        {
            if (main.GetOtherMain() != null && main.GetOtherMain().UiSettingPage != null)
            {
                int PcbSensorNumber = GetPcbSensorNumber();
                int OtherPcbSensorNumber = main.GetOtherMain().UiSettingPage.GetPcbSensorNumber();

                if (main.GetDualMain() != null)
                {
                    if (PcbSensorNumber == OtherPcbSensorNumber)
                    {
                        if (main.GetOtherMain().UiSettingPage != null)
                        {
                            main.GetOtherMain().UiSettingPage.SetLaneNumber(PcbSensorNumber == 1 ? 2 : 1);
                        }
                    }
                }
            }
        }

        private void SetUsePLCComponent()
        {
            if (main.GetOtherMain() != null)
            {
                main.GetOtherMain().UiSettingPage.ExtraSensorPlcEnabeld = uiExtraSensorPlcEnabled.Checked;
            }
            uiSerialPortLabel.Text = Langs.SETTING_TEMP_CONTROLLER_PORT + " " + (uiExtraSensorPlcEnabled.Checked ? "(PLC)" : "");
            uiLaneNumber.Maximum = uiExtraSensorPlcEnabled.Checked ? 2 : 4;
            uiSensorControllerNumber.Maximum = 2;
            //updownTempConNO.Value = 1;
            if (main.GetDualMain() != null)
            {
                uiSensorControllerNumber.Enabled = !uiExtraSensorPlcEnabled.Checked && main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS;
            }
            else
            {
                uiSensorControllerNumber.Enabled = !_tsmRealDisabled;
            }

            IntializeSensorLinkers();
        }

        private void NotifyZoneNumberChanged()
        {
            int size = Convert.ToInt32(uiZoneNumber.Value);
            for (int i = 0; i < uiZoneNames.Length; i++)
            {
                bool b = size >= i + 1;
                uiZoneNames[i].Visible = b;
                uiZoneLengths[i].Visible = b;
                uiZoneValues[i].Visible = b;
                uiZoneEnabledsBackgrounds[i].Visible = b;
            }
        }

        private void OnCmbProfilerTypeChanged()
        {
            if (!oldProfilerName.Equals(cmbProfilerType.SelectedItem.ToString()))
            {
                uiTsmRealSensorButton.Visible = IsTsmRealProfile();
                uiTsmRealSensorNumber.Text = _cfg.SetTSMRealTCCount.ToString();
                uiTsmRealSensorNumber.Visible = IsTsmRealProfile();
                if (main.UiProfileDataView != null)
                {
                    main.UiProfileDataView.InitializeProfileStartButtonText();
                }
                if (oldProfilerName.Equals(CFG.PROFILE_TSM_REAL) || IsTsmRealProfile())
                {
                    SetEnabledTempControlNumber(true);
                }
                oldProfilerName = cmbProfilerType.SelectedItem.ToString();
            }
        }

        private void NotifySerialPortNumberChanged()
        {
            IntializeSensorLinkers();
            main.GetOtherMain()?.UiSettingPage.SetSerialPortNumber(cbbSerialPortNumber.SelectedItem);

            main.RS232C_SetSerial();
        }

        private void cbbSerialPortNumber_Click(object sender, EventArgs e)
        {
            var ports = SerialPort.GetPortNames();
            if (ports == null)
                return;

            cbbSerialPortNumber.Items.Clear();
            cbbSerialPortNumber.Items.Add("MMI ZONE");
            cbbSerialPortNumber.Items.AddRange(ports);
            cbbSerialPortNumber.SelectedItem = _cfg.SetSequencer;
        }

        private void uiAnalysisType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (uiAnalysisType.SelectedIndex == (int)AnalysisType.Div ||
                uiAnalysisType.SelectedIndex == (int)AnalysisType.DeltaT)
            {
                pnlDivDeltaTRanges.Enabled = true;
            }
            else
            {
                pnlDivDeltaTRanges.Enabled = false;
            }
        }

        private void InitializeAll()
        {
            InitializeZoneInfoPanel();

            CheckMegaLock();

            InitializeSerialPorts();

            InitializeProfilerType();

            AddGlobalLanguages();

            UpdateUI();

            uiSensorNumber.GotFocus += new EventHandler(this.uiSensorNumber_GotFocus);
            uiSensorNumber.LostFocus += new EventHandler(this.uiSensorNumber_LostFocus);

            uiGlobalLanguage.SelectedIndexChanged += new EventHandler(this.uiGlobalLanguage_SelectedIndexChanged);
            cbbSerialPortNumber.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS;
            uiExtraSensorPlcEnabled.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS;
            uiSensorNumber.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS;
            uiSensorControllerNumber.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS; //main.GetProgramType() == Program.SINGLE_PROGRAMS;
            uiSensorControllerAddress.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS;
            uiExtraSensorPlcEnabled.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS;

            IntializeSensorLinkers();

            SetUsePLCComponent();

            //CheckFirstTempAction();

            //NEW
            uiAnalysisType.SelectedIndex = main.Cfg.SelectedAnalysisType;
            if (uiAnalysisType.SelectedIndex == (int)AnalysisType.Div ||
                uiAnalysisType.SelectedIndex == (int)AnalysisType.DeltaT)
            {
                pnlDivDeltaTRanges.Enabled = true;
            }
            else
            {
                pnlDivDeltaTRanges.Enabled = false;
            }

            uiKickSlopeInterval.Value = main.Cfg.KickSlopeInterval;
            uiCompanyType.SelectedIndex = main.Cfg.SelCompany;

            uiChk_UseSecsGem.Checked = main.Cfg.UseSecsGem;

            uiChk_ViewDataLogEnabled.Checked = main.Cfg.ViewDataLogEnabled;
        }

        private void InitializeProfilerType()
        {
            cmbProfilerType.Items.AddRange(CFG.GetProfilerModelDisplayNames());

            for (int i = 0; i < CFG.CVS_ITEMS.Length; i++)
            {
                uiConveyorUnit.Items.Add(CFG.CVS_ITEMS[i]);
            }
        }

        private void InitializeSerialPorts()
        {
            var ports = SerialPort.GetPortNames();
            if (ports != null && ports.Length >= 1)
            {
                cbbSerialPortNumber.Items.Clear();
                cbbSerialPortNumber.Items.Add("MMI ZONE");
                cbbSerialPortNumber.Items.AddRange(ports);
                cbbSerialPortNumber.SelectedItem = _cfg.SetSequencer;
            }
        }

        private void InitializeZoneInfoPanel()
        {
            int left = uiZoneNamesHeader.Right;
            int top = uiZoneNamesHeader.Top;
            for (int i = 0; i < uiZoneNames.Length; i++, left += ZONE_NAME_SIZE)
            {
                uiZoneInfoPanel.Controls.Add(uiZoneNames[i] = GetNewTextBox(left, top));
            }

            left = uiZonelengthsHeader.Right;
            top = uiZonelengthsHeader.Top;
            for (int i = 0; i < uiZoneLengths.Length; i++, left += ZONE_NAME_SIZE)
            {
                uiZoneInfoPanel.Controls.Add(uiZoneLengths[i] = GetNewNTextBox(left, top));
            }

            left = uiZoneValuesHeader.Right;
            top = uiZoneValuesHeader.Top;
            for (int i = 0; i < uiZoneValues.Length; i++, left += ZONE_NAME_SIZE)
            {
                uiZoneInfoPanel.Controls.Add(uiZoneValues[i] = GetNewNTextBox(left, top));
            }

            left = uiZoneEnabledsHeader.Right;
            top = uiZoneEnabledsHeader.Top;
            for (int i = 0; i < uiZoneEnableds.Length; i++, left += ZONE_NAME_SIZE)
            {
                uiZoneEnableds[i] = new CheckBox();
                uiZoneEnableds[i].Size = new Size(20, 20);
                uiZoneEnableds[i].Location = new Point(15, 0);
                uiZoneEnableds[i].CheckedChanged += new EventHandler(uiZoneEnableds_CheckedChanged);

                uiZoneEnabledsBackgrounds[i] = new Label();
                uiZoneEnabledsBackgrounds[i].BorderStyle = BorderStyle.FixedSingle;
                uiZoneEnabledsBackgrounds[i].Size = new Size(ZONE_NAME_SIZE, 21);
                uiZoneEnabledsBackgrounds[i].Location = new Point(left, top);
                uiZoneEnabledsBackgrounds[i].Controls.Add(uiZoneEnableds[i]);

                uiZoneInfoPanel.Controls.Add(uiZoneEnabledsBackgrounds[i]);
            }
        }

        public void SetGlobalLanguage()
        {
            UpdateKicSampleRateGuidance();

            uiSerialPortLabel.Text = Langs.SETTING_TEMP_CONTROLLER_PORT;
            uiProfilerModelLabel.Text = Langs.SETTING_PROFILER_MODEL;
            uiLogSaveIntervalLabel.Text = Langs.SETTING_DATA_SAVE_TIME;
            uiPcbSizeLabel.Text = Langs.SETTING_PCB_SIZE;
            uiConveyorLengthLabel.Text = Langs.SETTING_CV_LENGTH;

            label5.Text = Langs.SETTING_FTP_HOST_IP;
            label6.Text = Langs.SETTING_FTP_PORT;
            label7.Text = Langs.SETTING_FTP_USER;
            label8.Text = Langs.SETTING_FTP_PASSWORD;
            label9.Text = Langs.SETTING_FTP_EQUIPMENT;
            checkSaveTFTemp.Text = Langs.SETTING_FTP_NOT_SAVE_RF_TEMP;
            checkBackUpAll.Text = Langs.SETTING_FTP_NOT_BACK_UP_ALL;

            uiSensorNumberLabel.Text = Langs.SETTING_TC_CHANNEL_NO;
            uiSensorControllerNumberLabel.Text = Langs.SETTING_TEMPERATURE_CON_NO;
            uiSensorControllerAddressLabel.Text = Langs.SETTING_FIRST_TEMPERATURE_CON_ADDR;
            uiLaneNumberLabel.Text = Langs.SETTING_PCB_SENSOR_NO;
            uiFilteringCountLabel.Text = Langs.SETTING_FILTERING_COUNT;

            uiSensorPositionLabel.Text = Langs.SETTING_SENSOR_AND_1ST_TC_DISTANCE;
            uiSensorIntervalLabel.Text = Langs.SETTING_TC_AND_TC_DISTANCE;
            uiZonePositionLabel.Text = Langs.SETTING_1ST_TC_AND_1ST_ZONE_DISTANCE;

            //label19.Text = Langs.SETTING_ZONE_SIZE;
            uiAllApplyButton.Text = Langs.SETTING_ALL_APPLY;
            uiConveyorUnitLabel.Text = Langs.SETTING_UNIT_CVS;
            uiGlabalLanguageSelectedLabel.Text = Langs.SETTING_LANGUAGE;
            uiSaveButton.Text = Langs.SETTING_SAVE;
            labelUseWarningLimits.Text = Langs.SETTING_USE_WARNING_LIMITS;

            groupBox1.Text = Langs.SETTING_GROUP_FTP;
            uiGeneralSettingGroup.Text = Langs.SETTING_GROUP_SETTING;
            uiSensorSettingGroup.Text = Langs.SETTING_GROUP_TC_COUNT;
            uiLayoutSettingGroup.Text = Langs.SETTING_GROUP_TC_DISTANCE;
            mmiTitleLabel.Text = Langs.SETTING_GROUP_ZONE_SIZE_AND_DISTANCE;

            uiZoneLengthLabel.Text = Langs.SETTING_DISTANCE;
            uiZoneNamesHeader.Text = Langs.SETTING_TYPE;
            uiZonelengthsHeader.Text = Langs.SETTING_UNIT_DISTANCE;
            uiZoneValuesHeader.Text = Langs.SETTING_UNIT_TEMPERATURE;
            uiSpecOutCaptureEnabledLabel.Text = Langs.SETTING_USE_SPEC_OUT_CAPTURE;
            uiAutoViewEnabled.Text = Langs.SETTING_AUTO_VIEW;
            uiMmiZoneValueEnabled.Text = Langs.SETTING_MMI_TEMPERATURE;
            uiSubLogPathLabel.Text = Langs.SETTING_RECIPE_SAVE_SUBFOLDER;
            uiDataLogPathLabel.Text = Langs.SETTING_DataLogSavePath;
            uiLbl_ViewDataLogEnabled.Text = Langs.SETTING_ViewDataLogEnabled;
            lblRightToLeft.Text = Langs.SETTING_RightToLeft;
            uiLbl_AnalysisType.Text = Langs.SETTING_AnalysisType;
            uiCompanyLabel.Text = Langs.SETTING_Company;
            uiLbl_UseSecsGem.Text = Langs.SETTING_UseSECSGEM;
            uiChkShowPcbMoveMarker.Text = "Show PCB Move Marker";

        }

        public void NotifyLanguageChanged()
        {
            if (uiGlobalLanguage.SelectedItem == null)
            {
                uiGlobalLanguage.SelectedItem = "Korean";
            }
            var language = uiGlobalLanguage.SelectedItem.ToString();
            main.ChangeLanguage(language);
        }

        private void AddGlobalLanguages()
        {
            var language = GetIniFileNameWithoutExtension();

            if (language?.Count > 0)
            {
                uiGlobalLanguage.Items.Clear();
                foreach (string lang in language)
                {
                    if (!string.IsNullOrEmpty(lang))
                    {
                        uiGlobalLanguage.Items.Add(lang.ToString());
                    }
                }
            }

            //var tooltip = new ToolTip();
            //tooltip.AutoPopDelay = 5;
            //tooltip.InitialDelay = 0;
            //tooltip.ReshowDelay = 0;
            //tooltip.ShowAlways = true;
            //tooltip.SetToolTip( uiGlobalLanguageSelected, uiGlobalLanguageSelected.SelectedItem.ToString() );
        }

        public void StartLinker(string port, int tccount, int tccountother, int channelcount, int startaddress)
        {
            if (uiExtraSensorPlcEnabled.Checked)
            {
                CloseSensorLinker();
                StartExtraSensorPlcLinker(port, tccount, tccountother, channelcount, startaddress);
            }
            else
            {
                CloseExtraSensorPlcLinker();
                StartSensorLinker(port, tccount, tccountother, channelcount, startaddress);
            }
        }

        private void IntializeSensorLinkers()
        {
            if (cbbSerialPortNumber.SelectedItem != null)
            {
                try
                {
                    var port = cbbSerialPortNumber.SelectedItem.ToString();

                    if (port.ToUpper().IndexOf("COM") >= 0)
                    {
                        _tsmRealDisabled = false;
                        uiExtraSensorPlcEnabled.Enabled = true;
                        uiSensorNumber.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS;
                        uiSensorControllerNumber.Maximum = 2;
                        uiSensorControllerNumber.Enabled = main.GetProgramType() == Program.SINGLE_PROGRAMS && !_tsmRealDisabled;
                        uiSensorControllerAddress.Enabled = main.GetProgramType() != Program.DUAL_REAR_PROGRAMS;

                        int sensorNumber1Ctrl = uiSensorNumber.Value.ToInt();
                        int sensorNumber2Ctrl = sensorNumber1Ctrl;
                        int controllerNumber = uiSensorControllerNumber.Value.ToInt();
                        int controllerAddress = uiSensorControllerAddress.Value.ToInt();

                        if (IsTsmRealProfile())
                        {
                            if (_cfg.SetTSMRealUseOneLineChannel)
                            {
                                sensorNumber2Ctrl = _cfg.SetTSMRealTCCount;
                                controllerNumber = 2;
                            }
                            else
                            {
                                sensorNumber1Ctrl = uiSensorNumber.Value.ToInt() + main.UiSettingPage?.TsmRealSensorNumber ?? 3;
                            }
                        }

                        StartLinker(port, sensorNumber1Ctrl, sensorNumber2Ctrl, controllerNumber, controllerAddress);

                    }
                    else if (port.ToUpper().Equals(USE_MMI_ZONE_TEMP))
                    {
                        _tsmRealDisabled = true;
                        uiExtraSensorPlcEnabled.Enabled = false;
                        uiExtraSensorPlcEnabled.Checked = false;
                        uiSensorNumber.Enabled = false;
                        uiSensorControllerNumber.Maximum = 1;
                        uiSensorControllerNumber.Enabled = false;
                        uiSensorControllerAddress.Enabled = false;

                        CloseSensorLinker();
                        CloseExtraSensorPlcLinker();
                    }

                    OnTsmRealDisabledChanged();
                    Notify1stZoneEnabledChanged();
                }
                catch (Exception)
                {
                    return;
                }
            }
        }

        private void StartSensorLinker(string port, int tccount, int tccountother, int channelcount, int startaddress)
        {
            if (main.TcSerialPort != null && !uiExtraSensorPlcEnabled.Checked)
            {
                main.TcSerialPort.Start(port, tccount, tccountother, channelcount, startaddress, main.GetDualMain() != null);
                main.UiSettingPage.SetLinkError(false);

            }
        }

        private void CloseSensorLinker()
        {
            if (main.TcSerialPort != null)
            {
                main.TcSerialPort.TimerStop();
                if (main?.TcSerialPort?.IsOpen ?? false)
                {
                    main?.TcSerialPort?.DiscardInBuffer();
                    main?.TcSerialPort?.DiscardOutBuffer();
                    System.Threading.Tasks.Task.Factory.StartNew(() => main?.TcSerialPort?.Close())?.Wait();
                }
            }
        }

        private void StartSensorLinkerTimer()
        {
            if (main.TcSerialPort != null && !uiExtraSensorPlcEnabled.Checked)
            {
                main.TcSerialPort.TimerStart();
            }
        }

        private void StopSensorLinkerTimer()
        {
            if (main.TcSerialPort != null && !uiExtraSensorPlcEnabled.Checked)
            {
                main.TcSerialPort.TimerStop();
            }
        }

        private void StartExtraSensorPlcLinker(string port, int tccount, int tccountother, int channelcount, int startaddress)
        {
            if (main.ExtraSensorPlcLinker != null && uiExtraSensorPlcEnabled.Checked)
            {
                main.ExtraSensorPlcLinker.Start(port, tccount, tccountother, channelcount, startaddress, main.GetDualMain() != null);
                main.UiSettingPage.SetLinkError(false);
            }
        }

        private void CloseExtraSensorPlcLinker()
        {
            if (main.ExtraSensorPlcLinker != null)
            {
                main.ExtraSensorPlcLinker.TimerStop();
                if (main?.ExtraSensorPlcLinker?.IsOpen ?? false)
                {
                    main?.ExtraSensorPlcLinker?.DiscardInBuffer();
                    main?.ExtraSensorPlcLinker?.DiscardOutBuffer();
                    System.Threading.Tasks.Task.Factory.StartNew(() => main?.ExtraSensorPlcLinker?.Close())?.Wait();
                }
            }
        }

        private void StartExtraSensorPlcLinkerTimer()
        {
            if (main.ExtraSensorPlcLinker != null && !uiExtraSensorPlcEnabled.Checked)
            {
                main.ExtraSensorPlcLinker.TimerStart();
            }
        }

        private void StopExtraSensorPlcLinkerTimer()
        {
            if (main.ExtraSensorPlcLinker != null && !uiExtraSensorPlcEnabled.Checked)
            {
                main.ExtraSensorPlcLinker.TimerStop();
            }
        }

        public void NotifyMmiLinkChanged(bool disconnected)
        {
            //uiZoneNumber.Enabled = disconnected;

            if (_tsmRealDisabled)
            {
                main.UiTcSensorDataView.AlertTc1CommunicationError(disconnected);
                main.UiTcSensorDataView.AlertTc2CommunicationError(SensorControllerNumber == 2);
            }

            int num = uiZoneNumber.Value.ToInt();

            for (int i = 0; i < num; i++)
            {
                uiZoneValues[i].Enabled = !uiZoneEnableds[i].Checked/* || disconnected*/;
            }
        }

        private void CheckMegaLock()
        {
            if (main.GetProgramType() == Program.SINGLE_PROGRAMS || main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS)
            {
                if (MainForm.Lock_Init_usb(0x8) == MainForm.MEGA_ID)
                {
                    main.HasMegaLock = true;
                    cbbSerialPortNumber.Items.Add(USE_MMI_ZONE_TEMP);
                }
                else
                {
                    main.HasMegaLock = false;
                }
            }
        }

        private void uiBtnShowDebugLog_Click(object sender, EventArgs e)
        {
            try
            {
                Debugs.Get.RTPM.ShowLog();
            }
            catch (Exception ex)
            {
                Debugs.Get.RTPM.Error(ex);
            }
        }

        private void uiChkUseZoneDisplay_CheckedChanged(object sender, EventArgs e)
        {
            uiZoneInfoPanel.Visible = uiChkUseZoneDisplay.Checked;
        }
    }
}
