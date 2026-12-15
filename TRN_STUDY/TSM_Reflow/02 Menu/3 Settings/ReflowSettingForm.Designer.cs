using System;
namespace TSM_Reflow.Setup
{
    partial class ReflowSettingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (uiPsaValveDisplay != null) {
              uiPsaValveDisplay.Dispose();
              uiPsaValveDisplay = null;
            }
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReflowSettingForm));
            this.buttonCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.uiPsaEnableCheckGroup = new Microsoft.VisualBasic.PowerPacks.RectangleShape();
            this.psaTab = new System.Windows.Forms.CustomTabControl();
            this.TabControl_Setup_Temp = new System.Windows.Forms.TabPage();
            this.zoneSettingsPanel = new NamkangControls.CustomPanel();
            this.pnlExitZone = new NamkangControls.CustomPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.LblExitZoneLcl = new System.Windows.Forms.Label();
            this.LblExitZoneUcl = new System.Windows.Forms.Label();
            this.PnlExitZoneUcl = new System.Windows.Forms.TableLayoutPanel();
            this.PnlExitZoneLcl = new System.Windows.Forms.TableLayoutPanel();
            this.customPanel8 = new NamkangControls.CustomPanel();
            this.LblExitZone = new System.Windows.Forms.Label();
            this.PnlExitZoneName = new NamkangControls.CustomPanel();
            this.PnlExitZoneValue = new NamkangControls.CustomPanel();
            this.pnlEntryZone = new NamkangControls.CustomPanel();
            this.uiPanel_entryLimit1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiLabel_entryLimit2 = new System.Windows.Forms.Label();
            this.uiLabel_entryLimit1 = new System.Windows.Forms.Label();
            this.uiEntryZoneMaxPanel = new System.Windows.Forms.TableLayoutPanel();
            this.uiEntryZoneMinPanel = new System.Windows.Forms.TableLayoutPanel();
            this.entryZoneSettingsPanel2 = new NamkangControls.CustomPanel();
            this.label_Setup_TabTemp_InputZone = new System.Windows.Forms.Label();
            this.uiEntryZoneLabelPanel = new NamkangControls.CustomPanel();
            this.uiEntryZoneTextPanel = new NamkangControls.CustomPanel();
            this.pnlCoolZone = new NamkangControls.CustomPanel();
            this.uiPanel_coolLimit1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiLabel_coolLimit2 = new System.Windows.Forms.Label();
            this.uiLabel_coolLimit1 = new System.Windows.Forms.Label();
            this.uiCoolZoneMaxTextsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.uiCoolZoneMinTextsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.coolZoneSettingsPanel2 = new NamkangControls.CustomPanel();
            this.uiText_coolAllApply = new System.Windows.Forms.TextBox();
            this.uiButton_coolAllApply = new System.Windows.Forms.Button();
            this.label_Setup_TabTemp_CoolingZone = new System.Windows.Forms.Label();
            this.uiCoolZoneLabelsPanel = new NamkangControls.CustomPanel();
            this.uiCoolZoneTextsPanel = new NamkangControls.CustomPanel();
            this.heatZoneSettingsPanel1 = new NamkangControls.CustomPanel();
            this.uiGrp_LoTmpErr = new System.Windows.Forms.GroupBox();
            this.uiHeatZoneMinTextsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.uiGrp_UpTmpErr = new System.Windows.Forms.GroupBox();
            this.uiHeatZoneMaxTextsPanel = new System.Windows.Forms.TableLayoutPanel();
            this.heatZoneSettingsPanel2 = new NamkangControls.CustomPanel();
            this.uiText_heatAllApply = new System.Windows.Forms.TextBox();
            this.uiButton_heatAllApply = new System.Windows.Forms.Button();
            this.label_Setup_TabTemp_Oven = new System.Windows.Forms.Label();
            this.uiBotHeatZoneLabelsPanel = new NamkangControls.CustomPanel();
            this.uiTopHeatZoneLabelsPanel = new NamkangControls.CustomPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiHeatZoneTextsPanel = new System.Windows.Forms.Panel();
            this.TabControl_Setup_BlowerFan = new System.Windows.Forms.TabPage();
            this.customPanel12 = new NamkangControls.CustomPanel();
            this.customPanel13 = new NamkangControls.CustomPanel();
            this.uiOnlyCool1On = new System.Windows.Forms.CheckBox();
            this.customPanel14 = new NamkangControls.CustomPanel();
            this.label_Setup_TabBlowerFan_Cooling = new System.Windows.Forms.Label();
            this.inverterSettingPanel1 = new NamkangControls.CustomPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.customPanel18 = new NamkangControls.CustomPanel();
            this.label_Setup_TabBlowerFan_Blower = new System.Windows.Forms.Label();
            this.uiInverterLabelsPanel = new NamkangControls.CustomPanel();
            this.uiInverterTextsPanel = new NamkangControls.CustomPanel();
            this.TabControl_Setup_Conveyor = new System.Windows.Forms.TabPage();
            this.customPanel22 = new NamkangControls.CustomPanel();
            this.chkCvwApplyAll = new System.Windows.Forms.CheckBox();
            this.acwPanel1 = new NamkangControls.CustomPanel();
            this.customPanel16 = new NamkangControls.CustomPanel();
            this.uiUseConfirmationMessageForAcw = new System.Windows.Forms.CheckBox();
            this.uiAutoAcwTitle = new System.Windows.Forms.Label();
            this.uiAutoAcwNamePanel = new NamkangControls.CustomPanel();
            this.uiAutoAcwValuePanel = new NamkangControls.CustomPanel();
            this.conveyorWidthPanel1 = new NamkangControls.CustomPanel();
            this.tblCvwSvs = new System.Windows.Forms.TableLayoutPanel();
            this.customPanel34 = new NamkangControls.CustomPanel();
            this.uiUseConfirmationMessageForCvw = new System.Windows.Forms.CheckBox();
            this.conveyerTestButton = new System.Windows.Forms.Button();
            this.label_Setup_TabConveyor_CVW = new System.Windows.Forms.Label();
            this.customPanel23 = new NamkangControls.CustomPanel();
            this.label14 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.textPcbStopSv = new NamkangControls.NTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.customPanel24 = new NamkangControls.CustomPanel();
            this.label_Setup_TabConveyor_BoardStopTime = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.uiTxt_CVS = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.uiTxt_PcbSize = new NamkangControls.NTextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.uiComputedPcbStopTimeText = new System.Windows.Forms.TextBox();
            this.conveyorSpeedSettingPanel1 = new NamkangControls.CustomPanel();
            this.customPanel28 = new NamkangControls.CustomPanel();
            this.label_Setup_TabConveyor_CVS = new System.Windows.Forms.Label();
            this.uiConveyorSpeedLabelsPanel = new NamkangControls.CustomPanel();
            this.uiConveyorSpeedTextsPanel = new NamkangControls.CustomPanel();
            this.TabControl_Setup_N2Air = new System.Windows.Forms.TabPage();
            this.customPanel25 = new NamkangControls.CustomPanel();
            this.uiEmbeddedPsaOptionPanel1 = new NamkangControls.CustomPanel();
            this.LblSwingTime_PSA = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.LblO2Level_PSA = new System.Windows.Forms.Label();
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM = new System.Windows.Forms.Label();
            this.uiEmbeddedPsaSettingApplyButton = new System.Windows.Forms.Button();
            this.LblFlow3_PSA = new System.Windows.Forms.Label();
            this.LblFlow2_PSA = new System.Windows.Forms.Label();
            this.LblFlow1_PSA = new System.Windows.Forms.Label();
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube = new System.Windows.Forms.Label();
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin = new System.Windows.Forms.Label();
            this.label_Setup_TabN2Air_N2FlowRate_Volt = new System.Windows.Forms.Label();
            this.label_Setup_TabN2Air_N2FlowRate_No = new System.Windows.Forms.Label();
            this.CbbSelectedSetting_BuiltInPSA = new System.Windows.Forms.ComboBox();
            this.uiEmbeddedPsaOptionPanel2 = new NamkangControls.CustomPanel();
            this.ChkUsePSASettings = new System.Windows.Forms.CheckBox();
            this.uiEmbeddedPsaSettingTitleLabel = new System.Windows.Forms.Label();
            this.uiSmemaIntervalPanel1 = new NamkangControls.CustomPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.TxtSmemaIntervalSec = new NamkangControls.NTextBox();
            this.RdoSmemaIntervalSec = new System.Windows.Forms.RadioButton();
            this.RdoSmemaIntervalMm = new System.Windows.Forms.RadioButton();
            this.NumSmemaIntervalMm = new TsmReference.NumberBox();
            this.uiSmemaIntervalPanel2 = new NamkangControls.CustomPanel();
            this.uiSmemaIntervalTitleLabel = new System.Windows.Forms.Label();
            this.uiSmemaIntervalLabel = new System.Windows.Forms.Label();
            this.uiN2SettingPanel1 = new NamkangControls.CustomPanel();
            this.TxtValPcbInterlockLL = new NamkangControls.NTextBox();
            this.uiO2InterlockDashLabel = new System.Windows.Forms.Label();
            this.TxtValPcbInterlockUL = new NamkangControls.NTextBox();
            this.uiO2InterlockLabel = new System.Windows.Forms.Label();
            this.TxtValAir = new NamkangControls.NTextBox();
            this.RdoPercentUnitOption = new System.Windows.Forms.RadioButton();
            this.uiAirUnitOptionLabel = new System.Windows.Forms.Label();
            this.RdoPpmUnitOption = new System.Windows.Forms.RadioButton();
            this.uiAirModeOptionGroup = new System.Windows.Forms.GroupBox();
            this.uiN2ModeOptionRadio = new System.Windows.Forms.RadioButton();
            this.uiO2ModeOptionRadio = new System.Windows.Forms.RadioButton();
            this.uiN2SettingPanel2 = new NamkangControls.CustomPanel();
            this.uiN2SettingTitleLabel = new System.Windows.Forms.Label();
            this.TabBuiltInPSA = new System.Windows.Forms.TabPage();
            this.psaPanel1 = new NamkangControls.CustomPanel();
            this.uiPsaValveDisplayPanel1 = new NamkangControls.CustomPanel();
            this.uiPsaValveDisplayPanel2 = new NamkangControls.CustomPanel();
            this.psaValveDisplayLabel = new System.Windows.Forms.Label();
            this.uiPsaSettingsPanel1 = new NamkangControls.CustomPanel();
            this.uiPsaEnableCheckLabel2 = new System.Windows.Forms.Label();
            this.uiPsaEnableCheck = new System.Windows.Forms.CheckBox();
            this.uiPsaEnableCheckLabel1 = new System.Windows.Forms.Label();
            this.uiPsaDefaultButton = new System.Windows.Forms.Button();
            this.uiPsaSettingsGroup = new System.Windows.Forms.GroupBox();
            this.uiPsaSwingTimeLabel = new System.Windows.Forms.Label();
            this.TxtBuiltInPSA_SwingTime = new NamkangControls.NTextBox();
            this.uiPsaSwingDelayTimeLabel = new System.Windows.Forms.Label();
            this.TxtBuiltInPSA_VentTime = new NamkangControls.NTextBox();
            this.uiPsaEqTimeLabel = new System.Windows.Forms.Label();
            this.TxtBuiltInPSA_VentDelayTime = new NamkangControls.NTextBox();
            this.uiPsaVentDelayTimeLabel = new System.Windows.Forms.Label();
            this.TxtBuiltInPSA_EqTime = new NamkangControls.NTextBox();
            this.uiPsaVentTimeLabel = new System.Windows.Forms.Label();
            this.TxtBuiltInPSA_SwingDelayTime = new NamkangControls.NTextBox();
            this.uiPsaTestButton = new System.Windows.Forms.Button();
            this.uiPsaSettingsPanel2 = new NamkangControls.CustomPanel();
            this.psaSettingsLabel = new System.Windows.Forms.Label();
            this.shapeContainer1 = new Microsoft.VisualBasic.PowerPacks.ShapeContainer();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.customPanel15 = new NamkangControls.CustomPanel();
            this.customPanel2 = new NamkangControls.CustomPanel();
            this.uiN2ModeNameSet = new System.Windows.Forms.TextBox();
            this.customPanel1 = new NamkangControls.CustomPanel();
            this.label15 = new System.Windows.Forms.Label();
            this.labelN2ModeName = new System.Windows.Forms.Label();
            this.customPanel52 = new NamkangControls.CustomPanel();
            this.TxtExitZoneName = new System.Windows.Forms.TextBox();
            this.LblExitZoneName = new System.Windows.Forms.Label();
            this.uiCoolZoneNameText = new System.Windows.Forms.TextBox();
            this.uiBotHeatZoneNameText = new System.Windows.Forms.TextBox();
            this.uiEntryZoneNameText = new System.Windows.Forms.TextBox();
            this.uiTopHeatZoneNameText = new System.Windows.Forms.TextBox();
            this.label29 = new System.Windows.Forms.Label();
            this.customPanel53 = new NamkangControls.CustomPanel();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.psaTab.SuspendLayout();
            this.TabControl_Setup_Temp.SuspendLayout();
            this.zoneSettingsPanel.SuspendLayout();
            this.pnlExitZone.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.customPanel8.SuspendLayout();
            this.pnlEntryZone.SuspendLayout();
            this.uiPanel_entryLimit1.SuspendLayout();
            this.entryZoneSettingsPanel2.SuspendLayout();
            this.pnlCoolZone.SuspendLayout();
            this.uiPanel_coolLimit1.SuspendLayout();
            this.coolZoneSettingsPanel2.SuspendLayout();
            this.heatZoneSettingsPanel1.SuspendLayout();
            this.uiGrp_LoTmpErr.SuspendLayout();
            this.uiGrp_UpTmpErr.SuspendLayout();
            this.heatZoneSettingsPanel2.SuspendLayout();
            this.TabControl_Setup_BlowerFan.SuspendLayout();
            this.customPanel12.SuspendLayout();
            this.customPanel13.SuspendLayout();
            this.customPanel14.SuspendLayout();
            this.inverterSettingPanel1.SuspendLayout();
            this.customPanel18.SuspendLayout();
            this.TabControl_Setup_Conveyor.SuspendLayout();
            this.customPanel22.SuspendLayout();
            this.acwPanel1.SuspendLayout();
            this.customPanel16.SuspendLayout();
            this.conveyorWidthPanel1.SuspendLayout();
            this.customPanel34.SuspendLayout();
            this.customPanel23.SuspendLayout();
            this.customPanel24.SuspendLayout();
            this.conveyorSpeedSettingPanel1.SuspendLayout();
            this.customPanel28.SuspendLayout();
            this.TabControl_Setup_N2Air.SuspendLayout();
            this.customPanel25.SuspendLayout();
            this.uiEmbeddedPsaOptionPanel1.SuspendLayout();
            this.uiEmbeddedPsaOptionPanel2.SuspendLayout();
            this.uiSmemaIntervalPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.uiSmemaIntervalPanel2.SuspendLayout();
            this.uiN2SettingPanel1.SuspendLayout();
            this.uiAirModeOptionGroup.SuspendLayout();
            this.uiN2SettingPanel2.SuspendLayout();
            this.TabBuiltInPSA.SuspendLayout();
            this.psaPanel1.SuspendLayout();
            this.uiPsaValveDisplayPanel1.SuspendLayout();
            this.uiPsaValveDisplayPanel2.SuspendLayout();
            this.uiPsaSettingsPanel1.SuspendLayout();
            this.uiPsaSettingsGroup.SuspendLayout();
            this.uiPsaSettingsPanel2.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.customPanel15.SuspendLayout();
            this.customPanel2.SuspendLayout();
            this.customPanel1.SuspendLayout();
            this.customPanel52.SuspendLayout();
            this.customPanel53.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonCancel
            // 
            this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCancel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.buttonCancel.Location = new System.Drawing.Point(762, 607);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(139, 39);
            this.buttonCancel.TabIndex = 3;
            this.buttonCancel.Text = "취 소";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnOk.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOk.Location = new System.Drawing.Point(617, 607);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(139, 39);
            this.btnOk.TabIndex = 2;
            this.btnOk.Text = "적 용";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.BtnApply_Click);
            // 
            // uiPsaEnableCheckGroup
            // 
            this.uiPsaEnableCheckGroup.BorderColor = System.Drawing.Color.Red;
            this.uiPsaEnableCheckGroup.BorderWidth = 2;
            this.uiPsaEnableCheckGroup.Location = new System.Drawing.Point(33, 219);
            this.uiPsaEnableCheckGroup.Name = "uiPsaEnableCheckGroup";
            this.uiPsaEnableCheckGroup.Size = new System.Drawing.Size(437, 70);
            // 
            // psaTab
            // 
            this.psaTab.Controls.Add(this.TabControl_Setup_Temp);
            this.psaTab.Controls.Add(this.TabControl_Setup_BlowerFan);
            this.psaTab.Controls.Add(this.TabControl_Setup_Conveyor);
            this.psaTab.Controls.Add(this.TabControl_Setup_N2Air);
            this.psaTab.Controls.Add(this.TabBuiltInPSA);
            this.psaTab.Controls.Add(this.tabPage1);
            this.psaTab.DisplayStyle = System.Windows.Forms.TabStyle.Angled;
            // 
            // 
            // 
            this.psaTab.DisplayStyleProvider.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.psaTab.DisplayStyleProvider.BorderColorHot = System.Drawing.SystemColors.ControlDark;
            this.psaTab.DisplayStyleProvider.BorderColorSelected = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(157)))), ((int)(((byte)(185)))));
            this.psaTab.DisplayStyleProvider.CloserColor = System.Drawing.Color.DarkGray;
            this.psaTab.DisplayStyleProvider.FocusTrack = false;
            this.psaTab.DisplayStyleProvider.HotTrack = true;
            this.psaTab.DisplayStyleProvider.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.psaTab.DisplayStyleProvider.Opacity = 1F;
            this.psaTab.DisplayStyleProvider.Overlap = 7;
            this.psaTab.DisplayStyleProvider.Padding = new System.Drawing.Point(10, 3);
            this.psaTab.DisplayStyleProvider.Radius = 10;
            this.psaTab.DisplayStyleProvider.ShowTabCloser = false;
            this.psaTab.DisplayStyleProvider.TextColor = System.Drawing.SystemColors.ControlText;
            this.psaTab.DisplayStyleProvider.TextColorDisabled = System.Drawing.SystemColors.ControlDark;
            this.psaTab.DisplayStyleProvider.TextColorSelected = System.Drawing.SystemColors.ControlText;
            this.psaTab.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.psaTab.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.psaTab.HotTrack = true;
            this.psaTab.ItemSize = new System.Drawing.Size(76, 21);
            this.psaTab.Location = new System.Drawing.Point(2, 12);
            this.psaTab.Name = "psaTab";
            this.psaTab.SelectedIndex = 0;
            this.psaTab.Size = new System.Drawing.Size(902, 589);
            this.psaTab.TabIndex = 0;
            // 
            // TabControl_Setup_Temp
            // 
            this.TabControl_Setup_Temp.Controls.Add(this.zoneSettingsPanel);
            this.TabControl_Setup_Temp.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TabControl_Setup_Temp.Location = new System.Drawing.Point(4, 26);
            this.TabControl_Setup_Temp.Name = "TabControl_Setup_Temp";
            this.TabControl_Setup_Temp.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_Setup_Temp.Size = new System.Drawing.Size(894, 559);
            this.TabControl_Setup_Temp.TabIndex = 0;
            this.TabControl_Setup_Temp.Text = "온도설정";
            this.TabControl_Setup_Temp.UseVisualStyleBackColor = true;
            // 
            // zoneSettingsPanel
            // 
            this.zoneSettingsPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.zoneSettingsPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.zoneSettingsPanel.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.zoneSettingsPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.zoneSettingsPanel.Controls.Add(this.pnlExitZone);
            this.zoneSettingsPanel.Controls.Add(this.pnlEntryZone);
            this.zoneSettingsPanel.Controls.Add(this.pnlCoolZone);
            this.zoneSettingsPanel.Controls.Add(this.heatZoneSettingsPanel1);
            this.zoneSettingsPanel.Curvature = 1;
            this.zoneSettingsPanel.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.zoneSettingsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.zoneSettingsPanel.Location = new System.Drawing.Point(3, 3);
            this.zoneSettingsPanel.Name = "zoneSettingsPanel";
            this.zoneSettingsPanel.Size = new System.Drawing.Size(888, 553);
            this.zoneSettingsPanel.TabIndex = 0;
            this.zoneSettingsPanel.UseLabel = false;
            // 
            // pnlExitZone
            // 
            this.pnlExitZone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlExitZone.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlExitZone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlExitZone.Controls.Add(this.tableLayoutPanel1);
            this.pnlExitZone.Controls.Add(this.customPanel8);
            this.pnlExitZone.Controls.Add(this.PnlExitZoneName);
            this.pnlExitZone.Controls.Add(this.PnlExitZoneValue);
            this.pnlExitZone.Curvature = 1;
            this.pnlExitZone.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlExitZone.Location = new System.Drawing.Point(228, 322);
            this.pnlExitZone.Name = "pnlExitZone";
            this.pnlExitZone.Size = new System.Drawing.Size(211, 228);
            this.pnlExitZone.TabIndex = 13;
            this.pnlExitZone.UseLabel = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.LblExitZoneLcl, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.LblExitZoneUcl, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.PnlExitZoneUcl, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.PnlExitZoneLcl, 1, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(34, 136);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(141, 56);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // LblExitZoneLcl
            // 
            this.LblExitZoneLcl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblExitZoneLcl.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblExitZoneLcl.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblExitZoneLcl.Location = new System.Drawing.Point(0, 28);
            this.LblExitZoneLcl.Margin = new System.Windows.Forms.Padding(0);
            this.LblExitZoneLcl.Name = "LblExitZoneLcl";
            this.LblExitZoneLcl.Size = new System.Drawing.Size(40, 28);
            this.LblExitZoneLcl.TabIndex = 9;
            this.LblExitZoneLcl.Text = "하한";
            this.LblExitZoneLcl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblExitZoneUcl
            // 
            this.LblExitZoneUcl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblExitZoneUcl.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblExitZoneUcl.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblExitZoneUcl.Location = new System.Drawing.Point(0, 0);
            this.LblExitZoneUcl.Margin = new System.Windows.Forms.Padding(0);
            this.LblExitZoneUcl.Name = "LblExitZoneUcl";
            this.LblExitZoneUcl.Size = new System.Drawing.Size(40, 28);
            this.LblExitZoneUcl.TabIndex = 9;
            this.LblExitZoneUcl.Text = "상한";
            this.LblExitZoneUcl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // PnlExitZoneUcl
            // 
            this.PnlExitZoneUcl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlExitZoneUcl.ColumnCount = 1;
            this.PnlExitZoneUcl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.PnlExitZoneUcl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlExitZoneUcl.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.PnlExitZoneUcl.Location = new System.Drawing.Point(40, 0);
            this.PnlExitZoneUcl.Margin = new System.Windows.Forms.Padding(0);
            this.PnlExitZoneUcl.Name = "PnlExitZoneUcl";
            this.PnlExitZoneUcl.RowCount = 1;
            this.PnlExitZoneUcl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.PnlExitZoneUcl.Size = new System.Drawing.Size(101, 28);
            this.PnlExitZoneUcl.TabIndex = 10;
            // 
            // PnlExitZoneLcl
            // 
            this.PnlExitZoneLcl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PnlExitZoneLcl.ColumnCount = 1;
            this.PnlExitZoneLcl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.PnlExitZoneLcl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlExitZoneLcl.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.PnlExitZoneLcl.Location = new System.Drawing.Point(40, 28);
            this.PnlExitZoneLcl.Margin = new System.Windows.Forms.Padding(0);
            this.PnlExitZoneLcl.Name = "PnlExitZoneLcl";
            this.PnlExitZoneLcl.RowCount = 1;
            this.PnlExitZoneLcl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.PnlExitZoneLcl.Size = new System.Drawing.Size(101, 28);
            this.PnlExitZoneLcl.TabIndex = 10;
            // 
            // customPanel8
            // 
            this.customPanel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel8.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel8.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel8.Controls.Add(this.LblExitZone);
            this.customPanel8.Curvature = 1;
            this.customPanel8.Dock = System.Windows.Forms.DockStyle.Top;
            this.customPanel8.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel8.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel8.Location = new System.Drawing.Point(0, 0);
            this.customPanel8.Name = "customPanel8";
            this.customPanel8.Size = new System.Drawing.Size(211, 28);
            this.customPanel8.TabIndex = 0;
            this.customPanel8.UseLabel = false;
            // 
            // LblExitZone
            // 
            this.LblExitZone.AutoSize = true;
            this.LblExitZone.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblExitZone.Location = new System.Drawing.Point(7, 10);
            this.LblExitZone.Name = "LblExitZone";
            this.LblExitZone.Size = new System.Drawing.Size(41, 11);
            this.LblExitZone.TabIndex = 1;
            this.LblExitZone.Text = "출구존";
            // 
            // PnlExitZoneName
            // 
            this.PnlExitZoneName.BackColor = System.Drawing.Color.Transparent;
            this.PnlExitZoneName.LabelPanel = System.Drawing.SystemColors.Window;
            this.PnlExitZoneName.Location = new System.Drawing.Point(74, 53);
            this.PnlExitZoneName.Name = "PnlExitZoneName";
            this.PnlExitZoneName.Size = new System.Drawing.Size(101, 21);
            this.PnlExitZoneName.TabIndex = 6;
            this.PnlExitZoneName.UseLabel = false;
            // 
            // PnlExitZoneValue
            // 
            this.PnlExitZoneValue.BackColor = System.Drawing.Color.Transparent;
            this.PnlExitZoneValue.LabelPanel = System.Drawing.SystemColors.Window;
            this.PnlExitZoneValue.Location = new System.Drawing.Point(74, 75);
            this.PnlExitZoneValue.Name = "PnlExitZoneValue";
            this.PnlExitZoneValue.Size = new System.Drawing.Size(101, 21);
            this.PnlExitZoneValue.TabIndex = 6;
            this.PnlExitZoneValue.UseLabel = false;
            // 
            // pnlEntryZone
            // 
            this.pnlEntryZone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlEntryZone.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlEntryZone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEntryZone.Controls.Add(this.uiPanel_entryLimit1);
            this.pnlEntryZone.Controls.Add(this.entryZoneSettingsPanel2);
            this.pnlEntryZone.Controls.Add(this.uiEntryZoneLabelPanel);
            this.pnlEntryZone.Controls.Add(this.uiEntryZoneTextPanel);
            this.pnlEntryZone.Curvature = 1;
            this.pnlEntryZone.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlEntryZone.Location = new System.Drawing.Point(8, 322);
            this.pnlEntryZone.Name = "pnlEntryZone";
            this.pnlEntryZone.Size = new System.Drawing.Size(214, 228);
            this.pnlEntryZone.TabIndex = 11;
            this.pnlEntryZone.UseLabel = false;
            // 
            // uiPanel_entryLimit1
            // 
            this.uiPanel_entryLimit1.ColumnCount = 2;
            this.uiPanel_entryLimit1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 39F));
            this.uiPanel_entryLimit1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPanel_entryLimit1.Controls.Add(this.uiLabel_entryLimit2, 0, 1);
            this.uiPanel_entryLimit1.Controls.Add(this.uiLabel_entryLimit1, 0, 0);
            this.uiPanel_entryLimit1.Controls.Add(this.uiEntryZoneMaxPanel, 1, 0);
            this.uiPanel_entryLimit1.Controls.Add(this.uiEntryZoneMinPanel, 1, 1);
            this.uiPanel_entryLimit1.Location = new System.Drawing.Point(28, 136);
            this.uiPanel_entryLimit1.Name = "uiPanel_entryLimit1";
            this.uiPanel_entryLimit1.RowCount = 2;
            this.uiPanel_entryLimit1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiPanel_entryLimit1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiPanel_entryLimit1.Size = new System.Drawing.Size(149, 56);
            this.uiPanel_entryLimit1.TabIndex = 7;
            // 
            // uiLabel_entryLimit2
            // 
            this.uiLabel_entryLimit2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLabel_entryLimit2.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiLabel_entryLimit2.Location = new System.Drawing.Point(3, 28);
            this.uiLabel_entryLimit2.Name = "uiLabel_entryLimit2";
            this.uiLabel_entryLimit2.Size = new System.Drawing.Size(31, 23);
            this.uiLabel_entryLimit2.TabIndex = 9;
            this.uiLabel_entryLimit2.Text = "하한";
            // 
            // uiLabel_entryLimit1
            // 
            this.uiLabel_entryLimit1.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLabel_entryLimit1.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiLabel_entryLimit1.Location = new System.Drawing.Point(0, 0);
            this.uiLabel_entryLimit1.Margin = new System.Windows.Forms.Padding(0);
            this.uiLabel_entryLimit1.Name = "uiLabel_entryLimit1";
            this.uiLabel_entryLimit1.Size = new System.Drawing.Size(31, 23);
            this.uiLabel_entryLimit1.TabIndex = 9;
            this.uiLabel_entryLimit1.Text = "상한";
            // 
            // uiEntryZoneMaxPanel
            // 
            this.uiEntryZoneMaxPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiEntryZoneMaxPanel.ColumnCount = 1;
            this.uiEntryZoneMaxPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiEntryZoneMaxPanel.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.uiEntryZoneMaxPanel.Location = new System.Drawing.Point(42, 3);
            this.uiEntryZoneMaxPanel.Name = "uiEntryZoneMaxPanel";
            this.uiEntryZoneMaxPanel.RowCount = 1;
            this.uiEntryZoneMaxPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiEntryZoneMaxPanel.Size = new System.Drawing.Size(84, 22);
            this.uiEntryZoneMaxPanel.TabIndex = 10;
            // 
            // uiEntryZoneMinPanel
            // 
            this.uiEntryZoneMinPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiEntryZoneMinPanel.ColumnCount = 1;
            this.uiEntryZoneMinPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiEntryZoneMinPanel.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.uiEntryZoneMinPanel.Location = new System.Drawing.Point(42, 31);
            this.uiEntryZoneMinPanel.Name = "uiEntryZoneMinPanel";
            this.uiEntryZoneMinPanel.RowCount = 1;
            this.uiEntryZoneMinPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiEntryZoneMinPanel.Size = new System.Drawing.Size(84, 22);
            this.uiEntryZoneMinPanel.TabIndex = 10;
            // 
            // entryZoneSettingsPanel2
            // 
            this.entryZoneSettingsPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.entryZoneSettingsPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.entryZoneSettingsPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.entryZoneSettingsPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.entryZoneSettingsPanel2.Controls.Add(this.label_Setup_TabTemp_InputZone);
            this.entryZoneSettingsPanel2.Curvature = 1;
            this.entryZoneSettingsPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.entryZoneSettingsPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.entryZoneSettingsPanel2.Location = new System.Drawing.Point(0, 0);
            this.entryZoneSettingsPanel2.Name = "entryZoneSettingsPanel2";
            this.entryZoneSettingsPanel2.Size = new System.Drawing.Size(431, 28);
            this.entryZoneSettingsPanel2.TabIndex = 0;
            this.entryZoneSettingsPanel2.UseLabel = false;
            // 
            // label_Setup_TabTemp_InputZone
            // 
            this.label_Setup_TabTemp_InputZone.AutoSize = true;
            this.label_Setup_TabTemp_InputZone.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabTemp_InputZone.Location = new System.Drawing.Point(7, 10);
            this.label_Setup_TabTemp_InputZone.Name = "label_Setup_TabTemp_InputZone";
            this.label_Setup_TabTemp_InputZone.Size = new System.Drawing.Size(41, 11);
            this.label_Setup_TabTemp_InputZone.TabIndex = 1;
            this.label_Setup_TabTemp_InputZone.Text = "입구존";
            // 
            // uiEntryZoneLabelPanel
            // 
            this.uiEntryZoneLabelPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiEntryZoneLabelPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiEntryZoneLabelPanel.Location = new System.Drawing.Point(67, 53);
            this.uiEntryZoneLabelPanel.Name = "uiEntryZoneLabelPanel";
            this.uiEntryZoneLabelPanel.Size = new System.Drawing.Size(110, 21);
            this.uiEntryZoneLabelPanel.TabIndex = 6;
            this.uiEntryZoneLabelPanel.UseLabel = false;
            // 
            // uiEntryZoneTextPanel
            // 
            this.uiEntryZoneTextPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiEntryZoneTextPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiEntryZoneTextPanel.Location = new System.Drawing.Point(67, 75);
            this.uiEntryZoneTextPanel.Name = "uiEntryZoneTextPanel";
            this.uiEntryZoneTextPanel.Size = new System.Drawing.Size(110, 21);
            this.uiEntryZoneTextPanel.TabIndex = 6;
            this.uiEntryZoneTextPanel.UseLabel = false;
            // 
            // pnlCoolZone
            // 
            this.pnlCoolZone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlCoolZone.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlCoolZone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCoolZone.Controls.Add(this.uiPanel_coolLimit1);
            this.pnlCoolZone.Controls.Add(this.coolZoneSettingsPanel2);
            this.pnlCoolZone.Controls.Add(this.uiCoolZoneLabelsPanel);
            this.pnlCoolZone.Controls.Add(this.uiCoolZoneTextsPanel);
            this.pnlCoolZone.Curvature = 1;
            this.pnlCoolZone.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlCoolZone.Location = new System.Drawing.Point(445, 322);
            this.pnlCoolZone.Name = "pnlCoolZone";
            this.pnlCoolZone.Size = new System.Drawing.Size(431, 228);
            this.pnlCoolZone.TabIndex = 11;
            this.pnlCoolZone.UseLabel = false;
            // 
            // uiPanel_coolLimit1
            // 
            this.uiPanel_coolLimit1.ColumnCount = 2;
            this.uiPanel_coolLimit1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 12.58278F));
            this.uiPanel_coolLimit1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 87.41722F));
            this.uiPanel_coolLimit1.Controls.Add(this.uiLabel_coolLimit2, 0, 1);
            this.uiPanel_coolLimit1.Controls.Add(this.uiLabel_coolLimit1, 0, 0);
            this.uiPanel_coolLimit1.Controls.Add(this.uiCoolZoneMaxTextsPanel, 1, 0);
            this.uiPanel_coolLimit1.Controls.Add(this.uiCoolZoneMinTextsPanel, 1, 1);
            this.uiPanel_coolLimit1.Location = new System.Drawing.Point(44, 136);
            this.uiPanel_coolLimit1.Name = "uiPanel_coolLimit1";
            this.uiPanel_coolLimit1.RowCount = 2;
            this.uiPanel_coolLimit1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiPanel_coolLimit1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiPanel_coolLimit1.Size = new System.Drawing.Size(305, 56);
            this.uiPanel_coolLimit1.TabIndex = 7;
            // 
            // uiLabel_coolLimit2
            // 
            this.uiLabel_coolLimit2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLabel_coolLimit2.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiLabel_coolLimit2.Location = new System.Drawing.Point(3, 28);
            this.uiLabel_coolLimit2.Name = "uiLabel_coolLimit2";
            this.uiLabel_coolLimit2.Size = new System.Drawing.Size(31, 23);
            this.uiLabel_coolLimit2.TabIndex = 9;
            this.uiLabel_coolLimit2.Text = "하한";
            // 
            // uiLabel_coolLimit1
            // 
            this.uiLabel_coolLimit1.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLabel_coolLimit1.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiLabel_coolLimit1.Location = new System.Drawing.Point(3, 0);
            this.uiLabel_coolLimit1.Name = "uiLabel_coolLimit1";
            this.uiLabel_coolLimit1.Size = new System.Drawing.Size(31, 23);
            this.uiLabel_coolLimit1.TabIndex = 9;
            this.uiLabel_coolLimit1.Text = "상한";
            // 
            // uiCoolZoneMaxTextsPanel
            // 
            this.uiCoolZoneMaxTextsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiCoolZoneMaxTextsPanel.ColumnCount = 1;
            this.uiCoolZoneMaxTextsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiCoolZoneMaxTextsPanel.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.uiCoolZoneMaxTextsPanel.Location = new System.Drawing.Point(41, 3);
            this.uiCoolZoneMaxTextsPanel.Name = "uiCoolZoneMaxTextsPanel";
            this.uiCoolZoneMaxTextsPanel.RowCount = 1;
            this.uiCoolZoneMaxTextsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiCoolZoneMaxTextsPanel.Size = new System.Drawing.Size(200, 22);
            this.uiCoolZoneMaxTextsPanel.TabIndex = 10;
            // 
            // uiCoolZoneMinTextsPanel
            // 
            this.uiCoolZoneMinTextsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiCoolZoneMinTextsPanel.ColumnCount = 1;
            this.uiCoolZoneMinTextsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiCoolZoneMinTextsPanel.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.uiCoolZoneMinTextsPanel.Location = new System.Drawing.Point(41, 31);
            this.uiCoolZoneMinTextsPanel.Name = "uiCoolZoneMinTextsPanel";
            this.uiCoolZoneMinTextsPanel.RowCount = 1;
            this.uiCoolZoneMinTextsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiCoolZoneMinTextsPanel.Size = new System.Drawing.Size(200, 22);
            this.uiCoolZoneMinTextsPanel.TabIndex = 10;
            // 
            // coolZoneSettingsPanel2
            // 
            this.coolZoneSettingsPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.coolZoneSettingsPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.coolZoneSettingsPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.coolZoneSettingsPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.coolZoneSettingsPanel2.Controls.Add(this.uiText_coolAllApply);
            this.coolZoneSettingsPanel2.Controls.Add(this.uiButton_coolAllApply);
            this.coolZoneSettingsPanel2.Controls.Add(this.label_Setup_TabTemp_CoolingZone);
            this.coolZoneSettingsPanel2.Curvature = 1;
            this.coolZoneSettingsPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.coolZoneSettingsPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.coolZoneSettingsPanel2.Location = new System.Drawing.Point(0, 0);
            this.coolZoneSettingsPanel2.Name = "coolZoneSettingsPanel2";
            this.coolZoneSettingsPanel2.Size = new System.Drawing.Size(431, 28);
            this.coolZoneSettingsPanel2.TabIndex = 0;
            this.coolZoneSettingsPanel2.UseLabel = false;
            // 
            // uiText_coolAllApply
            // 
            this.uiText_coolAllApply.Location = new System.Drawing.Point(247, 3);
            this.uiText_coolAllApply.Name = "uiText_coolAllApply";
            this.uiText_coolAllApply.Size = new System.Drawing.Size(100, 21);
            this.uiText_coolAllApply.TabIndex = 3;
            // 
            // uiButton_coolAllApply
            // 
            this.uiButton_coolAllApply.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiButton_coolAllApply.Location = new System.Drawing.Point(353, 3);
            this.uiButton_coolAllApply.Name = "uiButton_coolAllApply";
            this.uiButton_coolAllApply.Size = new System.Drawing.Size(75, 23);
            this.uiButton_coolAllApply.TabIndex = 3;
            this.uiButton_coolAllApply.Text = "모두적용";
            this.uiButton_coolAllApply.UseVisualStyleBackColor = true;
            this.uiButton_coolAllApply.Click += new System.EventHandler(this.BtnCoolZoneSettingAllApply_Click);
            // 
            // label_Setup_TabTemp_CoolingZone
            // 
            this.label_Setup_TabTemp_CoolingZone.AutoSize = true;
            this.label_Setup_TabTemp_CoolingZone.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabTemp_CoolingZone.Location = new System.Drawing.Point(12, 10);
            this.label_Setup_TabTemp_CoolingZone.Name = "label_Setup_TabTemp_CoolingZone";
            this.label_Setup_TabTemp_CoolingZone.Size = new System.Drawing.Size(41, 11);
            this.label_Setup_TabTemp_CoolingZone.TabIndex = 2;
            this.label_Setup_TabTemp_CoolingZone.Text = "냉각존";
            // 
            // uiCoolZoneLabelsPanel
            // 
            this.uiCoolZoneLabelsPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiCoolZoneLabelsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiCoolZoneLabelsPanel.Location = new System.Drawing.Point(83, 53);
            this.uiCoolZoneLabelsPanel.Name = "uiCoolZoneLabelsPanel";
            this.uiCoolZoneLabelsPanel.Size = new System.Drawing.Size(264, 21);
            this.uiCoolZoneLabelsPanel.TabIndex = 6;
            this.uiCoolZoneLabelsPanel.UseLabel = false;
            // 
            // uiCoolZoneTextsPanel
            // 
            this.uiCoolZoneTextsPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiCoolZoneTextsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiCoolZoneTextsPanel.Location = new System.Drawing.Point(83, 75);
            this.uiCoolZoneTextsPanel.Name = "uiCoolZoneTextsPanel";
            this.uiCoolZoneTextsPanel.Size = new System.Drawing.Size(264, 21);
            this.uiCoolZoneTextsPanel.TabIndex = 6;
            this.uiCoolZoneTextsPanel.UseLabel = false;
            // 
            // heatZoneSettingsPanel1
            // 
            this.heatZoneSettingsPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.heatZoneSettingsPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.heatZoneSettingsPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.heatZoneSettingsPanel1.Controls.Add(this.uiGrp_LoTmpErr);
            this.heatZoneSettingsPanel1.Controls.Add(this.uiGrp_UpTmpErr);
            this.heatZoneSettingsPanel1.Controls.Add(this.heatZoneSettingsPanel2);
            this.heatZoneSettingsPanel1.Controls.Add(this.uiBotHeatZoneLabelsPanel);
            this.heatZoneSettingsPanel1.Controls.Add(this.uiTopHeatZoneLabelsPanel);
            this.heatZoneSettingsPanel1.Controls.Add(this.label2);
            this.heatZoneSettingsPanel1.Controls.Add(this.label1);
            this.heatZoneSettingsPanel1.Controls.Add(this.uiHeatZoneTextsPanel);
            this.heatZoneSettingsPanel1.Curvature = 1;
            this.heatZoneSettingsPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.heatZoneSettingsPanel1.Location = new System.Drawing.Point(10, 16);
            this.heatZoneSettingsPanel1.Name = "heatZoneSettingsPanel1";
            this.heatZoneSettingsPanel1.Size = new System.Drawing.Size(866, 300);
            this.heatZoneSettingsPanel1.TabIndex = 11;
            this.heatZoneSettingsPanel1.UseLabel = false;
            // 
            // uiGrp_LoTmpErr
            // 
            this.uiGrp_LoTmpErr.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiGrp_LoTmpErr.Controls.Add(this.uiHeatZoneMinTextsPanel);
            this.uiGrp_LoTmpErr.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_LoTmpErr.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiGrp_LoTmpErr.Location = new System.Drawing.Point(43, 226);
            this.uiGrp_LoTmpErr.Name = "uiGrp_LoTmpErr";
            this.uiGrp_LoTmpErr.Size = new System.Drawing.Size(817, 66);
            this.uiGrp_LoTmpErr.TabIndex = 11;
            this.uiGrp_LoTmpErr.TabStop = false;
            this.uiGrp_LoTmpErr.Text = "하한";
            // 
            // uiHeatZoneMinTextsPanel
            // 
            this.uiHeatZoneMinTextsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiHeatZoneMinTextsPanel.ColumnCount = 1;
            this.uiHeatZoneMinTextsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiHeatZoneMinTextsPanel.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.uiHeatZoneMinTextsPanel.Location = new System.Drawing.Point(6, 12);
            this.uiHeatZoneMinTextsPanel.Name = "uiHeatZoneMinTextsPanel";
            this.uiHeatZoneMinTextsPanel.RowCount = 2;
            this.uiHeatZoneMinTextsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiHeatZoneMinTextsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiHeatZoneMinTextsPanel.Size = new System.Drawing.Size(200, 51);
            this.uiHeatZoneMinTextsPanel.TabIndex = 10;
            // 
            // uiGrp_UpTmpErr
            // 
            this.uiGrp_UpTmpErr.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiGrp_UpTmpErr.Controls.Add(this.uiHeatZoneMaxTextsPanel);
            this.uiGrp_UpTmpErr.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_UpTmpErr.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiGrp_UpTmpErr.Location = new System.Drawing.Point(43, 149);
            this.uiGrp_UpTmpErr.Name = "uiGrp_UpTmpErr";
            this.uiGrp_UpTmpErr.Size = new System.Drawing.Size(817, 74);
            this.uiGrp_UpTmpErr.TabIndex = 10;
            this.uiGrp_UpTmpErr.TabStop = false;
            this.uiGrp_UpTmpErr.Text = "상한";
            // 
            // uiHeatZoneMaxTextsPanel
            // 
            this.uiHeatZoneMaxTextsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiHeatZoneMaxTextsPanel.ColumnCount = 1;
            this.uiHeatZoneMaxTextsPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiHeatZoneMaxTextsPanel.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.uiHeatZoneMaxTextsPanel.Location = new System.Drawing.Point(3, 17);
            this.uiHeatZoneMaxTextsPanel.Name = "uiHeatZoneMaxTextsPanel";
            this.uiHeatZoneMaxTextsPanel.RowCount = 2;
            this.uiHeatZoneMaxTextsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiHeatZoneMaxTextsPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiHeatZoneMaxTextsPanel.Size = new System.Drawing.Size(203, 54);
            this.uiHeatZoneMaxTextsPanel.TabIndex = 10;
            // 
            // heatZoneSettingsPanel2
            // 
            this.heatZoneSettingsPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.heatZoneSettingsPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.heatZoneSettingsPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.heatZoneSettingsPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.heatZoneSettingsPanel2.Controls.Add(this.uiText_heatAllApply);
            this.heatZoneSettingsPanel2.Controls.Add(this.uiButton_heatAllApply);
            this.heatZoneSettingsPanel2.Controls.Add(this.label_Setup_TabTemp_Oven);
            this.heatZoneSettingsPanel2.Curvature = 1;
            this.heatZoneSettingsPanel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.heatZoneSettingsPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.heatZoneSettingsPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.heatZoneSettingsPanel2.Location = new System.Drawing.Point(0, 0);
            this.heatZoneSettingsPanel2.Name = "heatZoneSettingsPanel2";
            this.heatZoneSettingsPanel2.Size = new System.Drawing.Size(866, 28);
            this.heatZoneSettingsPanel2.TabIndex = 0;
            this.heatZoneSettingsPanel2.UseLabel = false;
            // 
            // uiText_heatAllApply
            // 
            this.uiText_heatAllApply.Location = new System.Drawing.Point(682, 3);
            this.uiText_heatAllApply.Name = "uiText_heatAllApply";
            this.uiText_heatAllApply.Size = new System.Drawing.Size(100, 23);
            this.uiText_heatAllApply.TabIndex = 2;
            // 
            // uiButton_heatAllApply
            // 
            this.uiButton_heatAllApply.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiButton_heatAllApply.Location = new System.Drawing.Point(788, 3);
            this.uiButton_heatAllApply.Name = "uiButton_heatAllApply";
            this.uiButton_heatAllApply.Size = new System.Drawing.Size(75, 23);
            this.uiButton_heatAllApply.TabIndex = 1;
            this.uiButton_heatAllApply.Text = "모두적용";
            this.uiButton_heatAllApply.UseVisualStyleBackColor = true;
            this.uiButton_heatAllApply.Click += new System.EventHandler(this.BtnHeatZoneSettingAllApply_Click);
            // 
            // label_Setup_TabTemp_Oven
            // 
            this.label_Setup_TabTemp_Oven.AutoSize = true;
            this.label_Setup_TabTemp_Oven.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabTemp_Oven.Location = new System.Drawing.Point(12, 9);
            this.label_Setup_TabTemp_Oven.Name = "label_Setup_TabTemp_Oven";
            this.label_Setup_TabTemp_Oven.Size = new System.Drawing.Size(29, 11);
            this.label_Setup_TabTemp_Oven.TabIndex = 0;
            this.label_Setup_TabTemp_Oven.Text = "오븐";
            // 
            // uiBotHeatZoneLabelsPanel
            // 
            this.uiBotHeatZoneLabelsPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiBotHeatZoneLabelsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiBotHeatZoneLabelsPanel.Location = new System.Drawing.Point(43, 122);
            this.uiBotHeatZoneLabelsPanel.Name = "uiBotHeatZoneLabelsPanel";
            this.uiBotHeatZoneLabelsPanel.Size = new System.Drawing.Size(812, 21);
            this.uiBotHeatZoneLabelsPanel.TabIndex = 6;
            this.uiBotHeatZoneLabelsPanel.UseLabel = false;
            // 
            // uiTopHeatZoneLabelsPanel
            // 
            this.uiTopHeatZoneLabelsPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiTopHeatZoneLabelsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiTopHeatZoneLabelsPanel.Location = new System.Drawing.Point(43, 40);
            this.uiTopHeatZoneLabelsPanel.Name = "uiTopHeatZoneLabelsPanel";
            this.uiTopHeatZoneLabelsPanel.Size = new System.Drawing.Size(812, 21);
            this.uiTopHeatZoneLabelsPanel.TabIndex = 6;
            this.uiTopHeatZoneLabelsPanel.UseLabel = false;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.SteelBlue;
            this.label2.Location = new System.Drawing.Point(7, 101);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 23);
            this.label2.TabIndex = 9;
            this.label2.Text = "BOT";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.SteelBlue;
            this.label1.Location = new System.Drawing.Point(7, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(32, 23);
            this.label1.TabIndex = 8;
            this.label1.Text = "Superior";
            // 
            // uiHeatZoneTextsPanel
            // 
            this.uiHeatZoneTextsPanel.Location = new System.Drawing.Point(43, 62);
            this.uiHeatZoneTextsPanel.Name = "uiHeatZoneTextsPanel";
            this.uiHeatZoneTextsPanel.Size = new System.Drawing.Size(812, 59);
            this.uiHeatZoneTextsPanel.TabIndex = 7;
            // 
            // TabControl_Setup_BlowerFan
            // 
            this.TabControl_Setup_BlowerFan.Controls.Add(this.customPanel12);
            this.TabControl_Setup_BlowerFan.Location = new System.Drawing.Point(4, 26);
            this.TabControl_Setup_BlowerFan.Name = "TabControl_Setup_BlowerFan";
            this.TabControl_Setup_BlowerFan.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_Setup_BlowerFan.Size = new System.Drawing.Size(894, 559);
            this.TabControl_Setup_BlowerFan.TabIndex = 1;
            this.TabControl_Setup_BlowerFan.Text = "블로워 팬";
            this.TabControl_Setup_BlowerFan.UseVisualStyleBackColor = true;
            // 
            // customPanel12
            // 
            this.customPanel12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel12.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel12.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel12.Controls.Add(this.customPanel13);
            this.customPanel12.Controls.Add(this.inverterSettingPanel1);
            this.customPanel12.Curvature = 1;
            this.customPanel12.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel12.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel12.Location = new System.Drawing.Point(3, 3);
            this.customPanel12.Name = "customPanel12";
            this.customPanel12.Size = new System.Drawing.Size(888, 550);
            this.customPanel12.TabIndex = 1;
            this.customPanel12.UseLabel = false;
            // 
            // customPanel13
            // 
            this.customPanel13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel13.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel13.Controls.Add(this.uiOnlyCool1On);
            this.customPanel13.Controls.Add(this.customPanel14);
            this.customPanel13.Curvature = 1;
            this.customPanel13.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel13.Location = new System.Drawing.Point(6, 153);
            this.customPanel13.Name = "customPanel13";
            this.customPanel13.Size = new System.Drawing.Size(879, 130);
            this.customPanel13.TabIndex = 11;
            this.customPanel13.UseLabel = false;
            // 
            // uiOnlyCool1On
            // 
            this.uiOnlyCool1On.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiOnlyCool1On.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiOnlyCool1On.Location = new System.Drawing.Point(18, 51);
            this.uiOnlyCool1On.Name = "uiOnlyCool1On";
            this.uiOnlyCool1On.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.uiOnlyCool1On.Size = new System.Drawing.Size(858, 64);
            this.uiOnlyCool1On.TabIndex = 12;
            this.uiOnlyCool1On.Text = "쿨링모터 1번존외 OFF";
            this.uiOnlyCool1On.UseVisualStyleBackColor = true;
            // 
            // customPanel14
            // 
            this.customPanel14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel14.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel14.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel14.Controls.Add(this.label_Setup_TabBlowerFan_Cooling);
            this.customPanel14.Curvature = 1;
            this.customPanel14.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel14.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel14.Location = new System.Drawing.Point(0, 0);
            this.customPanel14.Name = "customPanel14";
            this.customPanel14.Size = new System.Drawing.Size(879, 28);
            this.customPanel14.TabIndex = 0;
            this.customPanel14.UseLabel = false;
            // 
            // label_Setup_TabBlowerFan_Cooling
            // 
            this.label_Setup_TabBlowerFan_Cooling.AutoSize = true;
            this.label_Setup_TabBlowerFan_Cooling.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabBlowerFan_Cooling.Location = new System.Drawing.Point(15, 9);
            this.label_Setup_TabBlowerFan_Cooling.Name = "label_Setup_TabBlowerFan_Cooling";
            this.label_Setup_TabBlowerFan_Cooling.Size = new System.Drawing.Size(29, 13);
            this.label_Setup_TabBlowerFan_Cooling.TabIndex = 0;
            this.label_Setup_TabBlowerFan_Cooling.Text = "옵션";
            // 
            // inverterSettingPanel1
            // 
            this.inverterSettingPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.inverterSettingPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.inverterSettingPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inverterSettingPanel1.Controls.Add(this.label5);
            this.inverterSettingPanel1.Controls.Add(this.customPanel18);
            this.inverterSettingPanel1.Controls.Add(this.uiInverterLabelsPanel);
            this.inverterSettingPanel1.Controls.Add(this.uiInverterTextsPanel);
            this.inverterSettingPanel1.Curvature = 1;
            this.inverterSettingPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.inverterSettingPanel1.Location = new System.Drawing.Point(6, 27);
            this.inverterSettingPanel1.Name = "inverterSettingPanel1";
            this.inverterSettingPanel1.Size = new System.Drawing.Size(879, 120);
            this.inverterSettingPanel1.TabIndex = 11;
            this.inverterSettingPanel1.UseLabel = false;
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.SteelBlue;
            this.label5.Location = new System.Drawing.Point(18, 62);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label5.Size = new System.Drawing.Size(194, 40);
            this.label5.TabIndex = 10;
            this.label5.Text = "Blower";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel18
            // 
            this.customPanel18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel18.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel18.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel18.Controls.Add(this.label_Setup_TabBlowerFan_Blower);
            this.customPanel18.Curvature = 1;
            this.customPanel18.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel18.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel18.Location = new System.Drawing.Point(0, 0);
            this.customPanel18.Name = "customPanel18";
            this.customPanel18.Size = new System.Drawing.Size(879, 28);
            this.customPanel18.TabIndex = 0;
            this.customPanel18.UseLabel = false;
            // 
            // label_Setup_TabBlowerFan_Blower
            // 
            this.label_Setup_TabBlowerFan_Blower.AutoSize = true;
            this.label_Setup_TabBlowerFan_Blower.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabBlowerFan_Blower.Location = new System.Drawing.Point(12, 9);
            this.label_Setup_TabBlowerFan_Blower.Name = "label_Setup_TabBlowerFan_Blower";
            this.label_Setup_TabBlowerFan_Blower.Size = new System.Drawing.Size(29, 11);
            this.label_Setup_TabBlowerFan_Blower.TabIndex = 0;
            this.label_Setup_TabBlowerFan_Blower.Text = "오븐";
            // 
            // uiInverterLabelsPanel
            // 
            this.uiInverterLabelsPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiInverterLabelsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiInverterLabelsPanel.Location = new System.Drawing.Point(214, 49);
            this.uiInverterLabelsPanel.Name = "uiInverterLabelsPanel";
            this.uiInverterLabelsPanel.Size = new System.Drawing.Size(491, 21);
            this.uiInverterLabelsPanel.TabIndex = 6;
            this.uiInverterLabelsPanel.UseLabel = false;
            // 
            // uiInverterTextsPanel
            // 
            this.uiInverterTextsPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiInverterTextsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiInverterTextsPanel.Location = new System.Drawing.Point(214, 71);
            this.uiInverterTextsPanel.Name = "uiInverterTextsPanel";
            this.uiInverterTextsPanel.Size = new System.Drawing.Size(491, 21);
            this.uiInverterTextsPanel.TabIndex = 6;
            this.uiInverterTextsPanel.UseLabel = false;
            // 
            // TabControl_Setup_Conveyor
            // 
            this.TabControl_Setup_Conveyor.Controls.Add(this.customPanel22);
            this.TabControl_Setup_Conveyor.Location = new System.Drawing.Point(4, 26);
            this.TabControl_Setup_Conveyor.Name = "TabControl_Setup_Conveyor";
            this.TabControl_Setup_Conveyor.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_Setup_Conveyor.Size = new System.Drawing.Size(894, 559);
            this.TabControl_Setup_Conveyor.TabIndex = 2;
            this.TabControl_Setup_Conveyor.Text = "컨베이어 설정";
            this.TabControl_Setup_Conveyor.UseVisualStyleBackColor = true;
            // 
            // customPanel22
            // 
            this.customPanel22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel22.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel22.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel22.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel22.Controls.Add(this.chkCvwApplyAll);
            this.customPanel22.Controls.Add(this.acwPanel1);
            this.customPanel22.Controls.Add(this.conveyorWidthPanel1);
            this.customPanel22.Controls.Add(this.customPanel23);
            this.customPanel22.Controls.Add(this.conveyorSpeedSettingPanel1);
            this.customPanel22.Curvature = 1;
            this.customPanel22.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel22.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel22.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel22.Location = new System.Drawing.Point(3, 3);
            this.customPanel22.Name = "customPanel22";
            this.customPanel22.Size = new System.Drawing.Size(888, 553);
            this.customPanel22.TabIndex = 2;
            this.customPanel22.UseLabel = false;
            // 
            // chkCvwApplyAll
            // 
            this.chkCvwApplyAll.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkCvwApplyAll.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkCvwApplyAll.Location = new System.Drawing.Point(683, 157);
            this.chkCvwApplyAll.Name = "chkCvwApplyAll";
            this.chkCvwApplyAll.Size = new System.Drawing.Size(73, 78);
            this.chkCvwApplyAll.TabIndex = 14;
            this.chkCvwApplyAll.Text = "Apply All";
            this.chkCvwApplyAll.UseVisualStyleBackColor = true;
            this.chkCvwApplyAll.CheckedChanged += new System.EventHandler(this.chkCvwApplyAll_CheckedChanged);
            // 
            // acwPanel1
            // 
            this.acwPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.acwPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.acwPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.acwPanel1.Controls.Add(this.customPanel16);
            this.acwPanel1.Controls.Add(this.uiAutoAcwNamePanel);
            this.acwPanel1.Controls.Add(this.uiAutoAcwValuePanel);
            this.acwPanel1.Curvature = 1;
            this.acwPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.acwPanel1.Location = new System.Drawing.Point(211, 241);
            this.acwPanel1.Name = "acwPanel1";
            this.acwPanel1.Size = new System.Drawing.Size(466, 82);
            this.acwPanel1.TabIndex = 13;
            this.acwPanel1.UseLabel = false;
            // 
            // customPanel16
            // 
            this.customPanel16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel16.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel16.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel16.Controls.Add(this.uiUseConfirmationMessageForAcw);
            this.customPanel16.Controls.Add(this.uiAutoAcwTitle);
            this.customPanel16.Curvature = 1;
            this.customPanel16.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel16.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel16.Location = new System.Drawing.Point(0, 0);
            this.customPanel16.Name = "customPanel16";
            this.customPanel16.Size = new System.Drawing.Size(466, 28);
            this.customPanel16.TabIndex = 0;
            this.customPanel16.UseLabel = false;
            // 
            // uiUseConfirmationMessageForAcw
            // 
            this.uiUseConfirmationMessageForAcw.AutoSize = true;
            this.uiUseConfirmationMessageForAcw.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiUseConfirmationMessageForAcw.Location = new System.Drawing.Point(298, 0);
            this.uiUseConfirmationMessageForAcw.Name = "uiUseConfirmationMessageForAcw";
            this.uiUseConfirmationMessageForAcw.Size = new System.Drawing.Size(168, 28);
            this.uiUseConfirmationMessageForAcw.TabIndex = 15;
            this.uiUseConfirmationMessageForAcw.Text = "Use confirmation message";
            this.uiUseConfirmationMessageForAcw.UseVisualStyleBackColor = true;
            // 
            // uiAutoAcwTitle
            // 
            this.uiAutoAcwTitle.AutoSize = true;
            this.uiAutoAcwTitle.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiAutoAcwTitle.Location = new System.Drawing.Point(12, 9);
            this.uiAutoAcwTitle.Name = "uiAutoAcwTitle";
            this.uiAutoAcwTitle.Size = new System.Drawing.Size(180, 13);
            this.uiAutoAcwTitle.TabIndex = 0;
            this.uiAutoAcwTitle.Text = "Auto Anti-conveyor Width (mm)";
            // 
            // uiAutoAcwNamePanel
            // 
            this.uiAutoAcwNamePanel.BackColor = System.Drawing.Color.Transparent;
            this.uiAutoAcwNamePanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiAutoAcwNamePanel.Location = new System.Drawing.Point(14, 29);
            this.uiAutoAcwNamePanel.Name = "uiAutoAcwNamePanel";
            this.uiAutoAcwNamePanel.Size = new System.Drawing.Size(437, 23);
            this.uiAutoAcwNamePanel.TabIndex = 6;
            this.uiAutoAcwNamePanel.UseLabel = false;
            // 
            // uiAutoAcwValuePanel
            // 
            this.uiAutoAcwValuePanel.BackColor = System.Drawing.Color.Transparent;
            this.uiAutoAcwValuePanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiAutoAcwValuePanel.Location = new System.Drawing.Point(14, 53);
            this.uiAutoAcwValuePanel.Name = "uiAutoAcwValuePanel";
            this.uiAutoAcwValuePanel.Size = new System.Drawing.Size(437, 23);
            this.uiAutoAcwValuePanel.TabIndex = 6;
            this.uiAutoAcwValuePanel.UseLabel = false;
            // 
            // conveyorWidthPanel1
            // 
            this.conveyorWidthPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.conveyorWidthPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.conveyorWidthPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.conveyorWidthPanel1.Controls.Add(this.tblCvwSvs);
            this.conveyorWidthPanel1.Controls.Add(this.customPanel34);
            this.conveyorWidthPanel1.Curvature = 1;
            this.conveyorWidthPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.conveyorWidthPanel1.Location = new System.Drawing.Point(211, 157);
            this.conveyorWidthPanel1.Name = "conveyorWidthPanel1";
            this.conveyorWidthPanel1.Size = new System.Drawing.Size(466, 78);
            this.conveyorWidthPanel1.TabIndex = 12;
            this.conveyorWidthPanel1.UseLabel = false;
            // 
            // tblCvwSvs
            // 
            this.tblCvwSvs.ColumnCount = 2;
            this.tblCvwSvs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCvwSvs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCvwSvs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblCvwSvs.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.tblCvwSvs.Location = new System.Drawing.Point(0, 28);
            this.tblCvwSvs.Margin = new System.Windows.Forms.Padding(0);
            this.tblCvwSvs.Name = "tblCvwSvs";
            this.tblCvwSvs.Padding = new System.Windows.Forms.Padding(15, 5, 15, 5);
            this.tblCvwSvs.RowCount = 2;
            this.tblCvwSvs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCvwSvs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCvwSvs.Size = new System.Drawing.Size(466, 50);
            this.tblCvwSvs.TabIndex = 1;
            // 
            // customPanel34
            // 
            this.customPanel34.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel34.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel34.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel34.Controls.Add(this.uiUseConfirmationMessageForCvw);
            this.customPanel34.Controls.Add(this.conveyerTestButton);
            this.customPanel34.Controls.Add(this.label_Setup_TabConveyor_CVW);
            this.customPanel34.Curvature = 1;
            this.customPanel34.Dock = System.Windows.Forms.DockStyle.Top;
            this.customPanel34.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel34.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel34.Location = new System.Drawing.Point(0, 0);
            this.customPanel34.Name = "customPanel34";
            this.customPanel34.Size = new System.Drawing.Size(466, 28);
            this.customPanel34.TabIndex = 0;
            this.customPanel34.UseLabel = false;
            // 
            // uiUseConfirmationMessageForCvw
            // 
            this.uiUseConfirmationMessageForCvw.AutoSize = true;
            this.uiUseConfirmationMessageForCvw.Location = new System.Drawing.Point(148, 3);
            this.uiUseConfirmationMessageForCvw.Name = "uiUseConfirmationMessageForCvw";
            this.uiUseConfirmationMessageForCvw.Size = new System.Drawing.Size(176, 16);
            this.uiUseConfirmationMessageForCvw.TabIndex = 16;
            this.uiUseConfirmationMessageForCvw.Text = "Use confirmation message";
            this.uiUseConfirmationMessageForCvw.UseVisualStyleBackColor = true;
            // 
            // conveyerTestButton
            // 
            this.conveyerTestButton.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.conveyerTestButton.Location = new System.Drawing.Point(322, 3);
            this.conveyerTestButton.Name = "conveyerTestButton";
            this.conveyerTestButton.Size = new System.Drawing.Size(132, 21);
            this.conveyerTestButton.TabIndex = 13;
            this.conveyerTestButton.Text = "자동 폭 조절 TEST";
            this.conveyerTestButton.UseVisualStyleBackColor = true;
            this.conveyerTestButton.Click += new System.EventHandler(this.BtnConveyorTest_Click);
            // 
            // label_Setup_TabConveyor_CVW
            // 
            this.label_Setup_TabConveyor_CVW.AutoSize = true;
            this.label_Setup_TabConveyor_CVW.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabConveyor_CVW.Location = new System.Drawing.Point(12, 9);
            this.label_Setup_TabConveyor_CVW.Name = "label_Setup_TabConveyor_CVW";
            this.label_Setup_TabConveyor_CVW.Size = new System.Drawing.Size(98, 13);
            this.label_Setup_TabConveyor_CVW.TabIndex = 0;
            this.label_Setup_TabConveyor_CVW.Text = "컨베이어 폭 (mm)";
            // 
            // customPanel23
            // 
            this.customPanel23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel23.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel23.Controls.Add(this.label14);
            this.customPanel23.Controls.Add(this.label9);
            this.customPanel23.Controls.Add(this.textPcbStopSv);
            this.customPanel23.Controls.Add(this.label13);
            this.customPanel23.Controls.Add(this.customPanel24);
            this.customPanel23.Controls.Add(this.label4);
            this.customPanel23.Controls.Add(this.textBox1);
            this.customPanel23.Controls.Add(this.uiTxt_CVS);
            this.customPanel23.Controls.Add(this.label7);
            this.customPanel23.Controls.Add(this.label12);
            this.customPanel23.Controls.Add(this.label6);
            this.customPanel23.Controls.Add(this.uiTxt_PcbSize);
            this.customPanel23.Controls.Add(this.label10);
            this.customPanel23.Controls.Add(this.label8);
            this.customPanel23.Controls.Add(this.textBox7);
            this.customPanel23.Controls.Add(this.label11);
            this.customPanel23.Controls.Add(this.uiComputedPcbStopTimeText);
            this.customPanel23.Curvature = 1;
            this.customPanel23.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel23.Location = new System.Drawing.Point(211, 329);
            this.customPanel23.Name = "customPanel23";
            this.customPanel23.Size = new System.Drawing.Size(466, 135);
            this.customPanel23.TabIndex = 11;
            this.customPanel23.UseLabel = false;
            this.customPanel23.Visible = false;
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label14.Location = new System.Drawing.Point(174, 111);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(18, 16);
            this.label14.TabIndex = 13;
            this.label14.Text = "/";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(14, 34);
            this.label9.Margin = new System.Windows.Forms.Padding(0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(139, 15);
            this.label9.TabIndex = 14;
            this.label9.Text = "[기판정지에러] 검사시간";
            // 
            // textPcbStopSv
            // 
            this.textPcbStopSv.HasError = false;
            this.textPcbStopSv.ID = 0;
            this.textPcbStopSv.Location = new System.Drawing.Point(14, 57);
            this.textPcbStopSv.Name = "textPcbStopSv";
            this.textPcbStopSv.SetDecimalPlace = 1;
            this.textPcbStopSv.SetFloat = false;
            this.textPcbStopSv.SetMax = 0D;
            this.textPcbStopSv.SetMin = 0D;
            this.textPcbStopSv.SetMinus = false;
            this.textPcbStopSv.Size = new System.Drawing.Size(437, 21);
            this.textPcbStopSv.TabIndex = 8;
            this.textPcbStopSv.Text = "0";
            this.textPcbStopSv.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.Location = new System.Drawing.Point(139, 93);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(24, 13);
            this.label13.TabIndex = 18;
            this.label13.Text = "Sec";
            // 
            // customPanel24
            // 
            this.customPanel24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel24.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel24.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel24.Controls.Add(this.label_Setup_TabConveyor_BoardStopTime);
            this.customPanel24.Curvature = 1;
            this.customPanel24.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel24.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel24.Location = new System.Drawing.Point(0, 0);
            this.customPanel24.Name = "customPanel24";
            this.customPanel24.Size = new System.Drawing.Size(466, 28);
            this.customPanel24.TabIndex = 0;
            this.customPanel24.UseLabel = false;
            // 
            // label_Setup_TabConveyor_BoardStopTime
            // 
            this.label_Setup_TabConveyor_BoardStopTime.AutoSize = true;
            this.label_Setup_TabConveyor_BoardStopTime.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabConveyor_BoardStopTime.Location = new System.Drawing.Point(15, 9);
            this.label_Setup_TabConveyor_BoardStopTime.Name = "label_Setup_TabConveyor_BoardStopTime";
            this.label_Setup_TabConveyor_BoardStopTime.Size = new System.Drawing.Size(81, 13);
            this.label_Setup_TabConveyor_BoardStopTime.TabIndex = 0;
            this.label_Setup_TabConveyor_BoardStopTime.Text = "기판 정지 시간";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(15, 93);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "보드사이즈 X[mm]";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(136, 107);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(35, 21);
            this.textBox1.TabIndex = 17;
            this.textBox1.Text = "60";
            // 
            // uiTxt_CVS
            // 
            this.uiTxt_CVS.Location = new System.Drawing.Point(190, 107);
            this.uiTxt_CVS.Name = "uiTxt_CVS";
            this.uiTxt_CVS.ReadOnly = true;
            this.uiTxt_CVS.Size = new System.Drawing.Size(103, 21);
            this.uiTxt_CVS.TabIndex = 11;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(189, 93);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(110, 13);
            this.label7.TabIndex = 12;
            this.label7.Text = "CV Speed[mm/min]";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.Location = new System.Drawing.Point(368, 93);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(73, 13);
            this.label12.TabIndex = 16;
            this.label12.Text = "가상검사시간";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(118, 111);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(18, 16);
            this.label6.TabIndex = 10;
            this.label6.Text = "*";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiTxt_PcbSize
            // 
            this.uiTxt_PcbSize.HasError = false;
            this.uiTxt_PcbSize.ID = 0;
            this.uiTxt_PcbSize.Location = new System.Drawing.Point(14, 107);
            this.uiTxt_PcbSize.Name = "uiTxt_PcbSize";
            this.uiTxt_PcbSize.SetDecimalPlace = 1;
            this.uiTxt_PcbSize.SetFloat = false;
            this.uiTxt_PcbSize.SetMax = 50000D;
            this.uiTxt_PcbSize.SetMin = 0D;
            this.uiTxt_PcbSize.SetMinus = false;
            this.uiTxt_PcbSize.Size = new System.Drawing.Size(103, 21);
            this.uiTxt_PcbSize.TabIndex = 13;
            this.uiTxt_PcbSize.Text = "0";
            this.uiTxt_PcbSize.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.uiTxt_PcbSize.TextChanged += new System.EventHandler(this.TxtBoardX_TextChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.Location = new System.Drawing.Point(313, 93);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(24, 13);
            this.label10.TabIndex = 13;
            this.label10.Text = "Sec";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(352, 112);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(11, 12);
            this.label8.TabIndex = 7;
            this.label8.Text = "=";
            // 
            // textBox7
            // 
            this.textBox7.Location = new System.Drawing.Point(310, 108);
            this.textBox7.Name = "textBox7";
            this.textBox7.ReadOnly = true;
            this.textBox7.Size = new System.Drawing.Size(35, 21);
            this.textBox7.TabIndex = 4;
            this.textBox7.Text = "10";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(292, 112);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(11, 12);
            this.label11.TabIndex = 6;
            this.label11.Text = "+";
            // 
            // uiComputedPcbStopTimeText
            // 
            this.uiComputedPcbStopTimeText.Location = new System.Drawing.Point(369, 107);
            this.uiComputedPcbStopTimeText.Name = "uiComputedPcbStopTimeText";
            this.uiComputedPcbStopTimeText.ReadOnly = true;
            this.uiComputedPcbStopTimeText.Size = new System.Drawing.Size(82, 21);
            this.uiComputedPcbStopTimeText.TabIndex = 15;
            // 
            // conveyorSpeedSettingPanel1
            // 
            this.conveyorSpeedSettingPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.conveyorSpeedSettingPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.conveyorSpeedSettingPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.conveyorSpeedSettingPanel1.Controls.Add(this.customPanel28);
            this.conveyorSpeedSettingPanel1.Controls.Add(this.uiConveyorSpeedLabelsPanel);
            this.conveyorSpeedSettingPanel1.Controls.Add(this.uiConveyorSpeedTextsPanel);
            this.conveyorSpeedSettingPanel1.Curvature = 1;
            this.conveyorSpeedSettingPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.conveyorSpeedSettingPanel1.Location = new System.Drawing.Point(211, 73);
            this.conveyorSpeedSettingPanel1.Name = "conveyorSpeedSettingPanel1";
            this.conveyorSpeedSettingPanel1.Size = new System.Drawing.Size(466, 78);
            this.conveyorSpeedSettingPanel1.TabIndex = 11;
            this.conveyorSpeedSettingPanel1.UseLabel = false;
            // 
            // customPanel28
            // 
            this.customPanel28.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel28.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel28.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel28.Controls.Add(this.label_Setup_TabConveyor_CVS);
            this.customPanel28.Curvature = 1;
            this.customPanel28.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel28.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel28.Location = new System.Drawing.Point(0, 0);
            this.customPanel28.Name = "customPanel28";
            this.customPanel28.Size = new System.Drawing.Size(466, 28);
            this.customPanel28.TabIndex = 0;
            this.customPanel28.UseLabel = false;
            // 
            // label_Setup_TabConveyor_CVS
            // 
            this.label_Setup_TabConveyor_CVS.AutoSize = true;
            this.label_Setup_TabConveyor_CVS.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabConveyor_CVS.Location = new System.Drawing.Point(12, 9);
            this.label_Setup_TabConveyor_CVS.Name = "label_Setup_TabConveyor_CVS";
            this.label_Setup_TabConveyor_CVS.Size = new System.Drawing.Size(129, 13);
            this.label_Setup_TabConveyor_CVS.TabIndex = 0;
            this.label_Setup_TabConveyor_CVS.Text = "컨베이어 속도 (cm/min)";
            // 
            // uiConveyorSpeedLabelsPanel
            // 
            this.uiConveyorSpeedLabelsPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiConveyorSpeedLabelsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiConveyorSpeedLabelsPanel.Location = new System.Drawing.Point(14, 29);
            this.uiConveyorSpeedLabelsPanel.Name = "uiConveyorSpeedLabelsPanel";
            this.uiConveyorSpeedLabelsPanel.Size = new System.Drawing.Size(437, 21);
            this.uiConveyorSpeedLabelsPanel.TabIndex = 6;
            this.uiConveyorSpeedLabelsPanel.UseLabel = false;
            // 
            // uiConveyorSpeedTextsPanel
            // 
            this.uiConveyorSpeedTextsPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiConveyorSpeedTextsPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiConveyorSpeedTextsPanel.Location = new System.Drawing.Point(14, 51);
            this.uiConveyorSpeedTextsPanel.Name = "uiConveyorSpeedTextsPanel";
            this.uiConveyorSpeedTextsPanel.Size = new System.Drawing.Size(437, 21);
            this.uiConveyorSpeedTextsPanel.TabIndex = 6;
            this.uiConveyorSpeedTextsPanel.UseLabel = false;
            // 
            // TabControl_Setup_N2Air
            // 
            this.TabControl_Setup_N2Air.Controls.Add(this.customPanel25);
            this.TabControl_Setup_N2Air.Location = new System.Drawing.Point(4, 26);
            this.TabControl_Setup_N2Air.Name = "TabControl_Setup_N2Air";
            this.TabControl_Setup_N2Air.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_Setup_N2Air.Size = new System.Drawing.Size(894, 559);
            this.TabControl_Setup_N2Air.TabIndex = 3;
            this.TabControl_Setup_N2Air.Text = "질소/에어 모드";
            this.TabControl_Setup_N2Air.UseVisualStyleBackColor = true;
            // 
            // customPanel25
            // 
            this.customPanel25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel25.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel25.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel25.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel25.Controls.Add(this.uiEmbeddedPsaOptionPanel1);
            this.customPanel25.Controls.Add(this.uiSmemaIntervalPanel1);
            this.customPanel25.Controls.Add(this.uiN2SettingPanel1);
            this.customPanel25.Curvature = 1;
            this.customPanel25.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel25.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel25.Location = new System.Drawing.Point(3, 3);
            this.customPanel25.Name = "customPanel25";
            this.customPanel25.Size = new System.Drawing.Size(888, 553);
            this.customPanel25.TabIndex = 2;
            this.customPanel25.UseLabel = false;
            // 
            // uiEmbeddedPsaOptionPanel1
            // 
            this.uiEmbeddedPsaOptionPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.uiEmbeddedPsaOptionPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiEmbeddedPsaOptionPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.LblSwingTime_PSA);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.label25);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.LblO2Level_PSA);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.label_Setup_TabN2Air_N2FlowRate_O2PPM);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.uiEmbeddedPsaSettingApplyButton);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.LblFlow3_PSA);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.LblFlow2_PSA);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.LblFlow1_PSA);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.label_Setup_TabN2Air_N2FlowRate_Volt);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.label_Setup_TabN2Air_N2FlowRate_No);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.CbbSelectedSetting_BuiltInPSA);
            this.uiEmbeddedPsaOptionPanel1.Controls.Add(this.uiEmbeddedPsaOptionPanel2);
            this.uiEmbeddedPsaOptionPanel1.Curvature = 1;
            this.uiEmbeddedPsaOptionPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiEmbeddedPsaOptionPanel1.Location = new System.Drawing.Point(7, 203);
            this.uiEmbeddedPsaOptionPanel1.Name = "uiEmbeddedPsaOptionPanel1";
            this.uiEmbeddedPsaOptionPanel1.Size = new System.Drawing.Size(673, 138);
            this.uiEmbeddedPsaOptionPanel1.TabIndex = 13;
            this.uiEmbeddedPsaOptionPanel1.UseLabel = false;
            // 
            // LblSwingTime_PSA
            // 
            this.LblSwingTime_PSA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblSwingTime_PSA.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblSwingTime_PSA.ForeColor = System.Drawing.Color.Red;
            this.LblSwingTime_PSA.Location = new System.Drawing.Point(81, 69);
            this.LblSwingTime_PSA.Name = "LblSwingTime_PSA";
            this.LblSwingTime_PSA.Size = new System.Drawing.Size(120, 21);
            this.LblSwingTime_PSA.TabIndex = 14;
            this.LblSwingTime_PSA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label25
            // 
            this.label25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label25.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label25.ForeColor = System.Drawing.Color.SteelBlue;
            this.label25.Location = new System.Drawing.Point(81, 47);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(120, 21);
            this.label25.TabIndex = 13;
            this.label25.Text = "SwingTime[Sec]";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblO2Level_PSA
            // 
            this.LblO2Level_PSA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblO2Level_PSA.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblO2Level_PSA.ForeColor = System.Drawing.Color.Red;
            this.LblO2Level_PSA.Location = new System.Drawing.Point(568, 69);
            this.LblO2Level_PSA.Name = "LblO2Level_PSA";
            this.LblO2Level_PSA.Size = new System.Drawing.Size(100, 21);
            this.LblO2Level_PSA.TabIndex = 12;
            this.LblO2Level_PSA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Setup_TabN2Air_N2FlowRate_O2PPM
            // 
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.Location = new System.Drawing.Point(568, 47);
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.Name = "label_Setup_TabN2Air_N2FlowRate_O2PPM";
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.Size = new System.Drawing.Size(100, 21);
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.TabIndex = 11;
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.Text = "O2[ppm]";
            this.label_Setup_TabN2Air_N2FlowRate_O2PPM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiEmbeddedPsaSettingApplyButton
            // 
            this.uiEmbeddedPsaSettingApplyButton.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiEmbeddedPsaSettingApplyButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.uiEmbeddedPsaSettingApplyButton.Location = new System.Drawing.Point(471, 97);
            this.uiEmbeddedPsaSettingApplyButton.Name = "uiEmbeddedPsaSettingApplyButton";
            this.uiEmbeddedPsaSettingApplyButton.Size = new System.Drawing.Size(197, 34);
            this.uiEmbeddedPsaSettingApplyButton.TabIndex = 10;
            this.uiEmbeddedPsaSettingApplyButton.Text = "설정 변경";
            this.uiEmbeddedPsaSettingApplyButton.UseVisualStyleBackColor = true;
            this.uiEmbeddedPsaSettingApplyButton.Visible = false;
            this.uiEmbeddedPsaSettingApplyButton.Click += new System.EventHandler(this.BtnEmbeddedPsaSettingApply_Click);
            // 
            // LblFlow3_PSA
            // 
            this.LblFlow3_PSA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblFlow3_PSA.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblFlow3_PSA.ForeColor = System.Drawing.Color.Red;
            this.LblFlow3_PSA.Location = new System.Drawing.Point(446, 69);
            this.LblFlow3_PSA.Name = "LblFlow3_PSA";
            this.LblFlow3_PSA.Size = new System.Drawing.Size(121, 21);
            this.LblFlow3_PSA.TabIndex = 9;
            this.LblFlow3_PSA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblFlow2_PSA
            // 
            this.LblFlow2_PSA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblFlow2_PSA.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblFlow2_PSA.ForeColor = System.Drawing.Color.Red;
            this.LblFlow2_PSA.Location = new System.Drawing.Point(324, 69);
            this.LblFlow2_PSA.Name = "LblFlow2_PSA";
            this.LblFlow2_PSA.Size = new System.Drawing.Size(121, 21);
            this.LblFlow2_PSA.TabIndex = 8;
            this.LblFlow2_PSA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblFlow1_PSA
            // 
            this.LblFlow1_PSA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblFlow1_PSA.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblFlow1_PSA.ForeColor = System.Drawing.Color.Red;
            this.LblFlow1_PSA.Location = new System.Drawing.Point(202, 69);
            this.LblFlow1_PSA.Name = "LblFlow1_PSA";
            this.LblFlow1_PSA.Size = new System.Drawing.Size(121, 21);
            this.LblFlow1_PSA.TabIndex = 7;
            this.LblFlow1_PSA.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube
            // 
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.Location = new System.Drawing.Point(446, 47);
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.Name = "label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube";
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.Size = new System.Drawing.Size(121, 21);
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.TabIndex = 6;
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.Text = "유량[SCFH]";
            this.label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin
            // 
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.Location = new System.Drawing.Point(324, 47);
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.Name = "label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin";
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.Size = new System.Drawing.Size(121, 21);
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.TabIndex = 5;
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.Text = "유량[㎥/h]";
            this.label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Setup_TabN2Air_N2FlowRate_Volt
            // 
            this.label_Setup_TabN2Air_N2FlowRate_Volt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Setup_TabN2Air_N2FlowRate_Volt.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabN2Air_N2FlowRate_Volt.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Setup_TabN2Air_N2FlowRate_Volt.Location = new System.Drawing.Point(202, 47);
            this.label_Setup_TabN2Air_N2FlowRate_Volt.Name = "label_Setup_TabN2Air_N2FlowRate_Volt";
            this.label_Setup_TabN2Air_N2FlowRate_Volt.Size = new System.Drawing.Size(121, 21);
            this.label_Setup_TabN2Air_N2FlowRate_Volt.TabIndex = 4;
            this.label_Setup_TabN2Air_N2FlowRate_Volt.Text = "유량[L/min]";
            this.label_Setup_TabN2Air_N2FlowRate_Volt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Setup_TabN2Air_N2FlowRate_No
            // 
            this.label_Setup_TabN2Air_N2FlowRate_No.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label_Setup_TabN2Air_N2FlowRate_No.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabN2Air_N2FlowRate_No.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Setup_TabN2Air_N2FlowRate_No.Location = new System.Drawing.Point(10, 47);
            this.label_Setup_TabN2Air_N2FlowRate_No.Name = "label_Setup_TabN2Air_N2FlowRate_No";
            this.label_Setup_TabN2Air_N2FlowRate_No.Size = new System.Drawing.Size(70, 21);
            this.label_Setup_TabN2Air_N2FlowRate_No.TabIndex = 3;
            this.label_Setup_TabN2Air_N2FlowRate_No.Text = "번호";
            this.label_Setup_TabN2Air_N2FlowRate_No.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CbbSelectedSetting_BuiltInPSA
            // 
            this.CbbSelectedSetting_BuiltInPSA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbbSelectedSetting_BuiltInPSA.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.CbbSelectedSetting_BuiltInPSA.ForeColor = System.Drawing.Color.SteelBlue;
            this.CbbSelectedSetting_BuiltInPSA.FormattingEnabled = true;
            this.CbbSelectedSetting_BuiltInPSA.Items.AddRange(new object[] {
            "2단계",
            "3단계"});
            this.CbbSelectedSetting_BuiltInPSA.Location = new System.Drawing.Point(10, 69);
            this.CbbSelectedSetting_BuiltInPSA.Name = "CbbSelectedSetting_BuiltInPSA";
            this.CbbSelectedSetting_BuiltInPSA.Size = new System.Drawing.Size(70, 21);
            this.CbbSelectedSetting_BuiltInPSA.TabIndex = 2;
            this.CbbSelectedSetting_BuiltInPSA.SelectedIndexChanged += new System.EventHandler(this.CbbSelectedSetting_BuiltInPSA_SelectedIndexChanged);
            // 
            // uiEmbeddedPsaOptionPanel2
            // 
            this.uiEmbeddedPsaOptionPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.uiEmbeddedPsaOptionPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.uiEmbeddedPsaOptionPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiEmbeddedPsaOptionPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiEmbeddedPsaOptionPanel2.Controls.Add(this.ChkUsePSASettings);
            this.uiEmbeddedPsaOptionPanel2.Controls.Add(this.uiEmbeddedPsaSettingTitleLabel);
            this.uiEmbeddedPsaOptionPanel2.Curvature = 1;
            this.uiEmbeddedPsaOptionPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.uiEmbeddedPsaOptionPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiEmbeddedPsaOptionPanel2.Location = new System.Drawing.Point(0, 0);
            this.uiEmbeddedPsaOptionPanel2.Name = "uiEmbeddedPsaOptionPanel2";
            this.uiEmbeddedPsaOptionPanel2.Size = new System.Drawing.Size(673, 28);
            this.uiEmbeddedPsaOptionPanel2.TabIndex = 0;
            this.uiEmbeddedPsaOptionPanel2.UseLabel = false;
            // 
            // ChkUsePSASettings
            // 
            this.ChkUsePSASettings.AutoSize = true;
            this.ChkUsePSASettings.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ChkUsePSASettings.Location = new System.Drawing.Point(615, 8);
            this.ChkUsePSASettings.Name = "ChkUsePSASettings";
            this.ChkUsePSASettings.Size = new System.Drawing.Size(48, 15);
            this.ChkUsePSASettings.TabIndex = 2;
            this.ChkUsePSASettings.Text = "사용";
            this.ChkUsePSASettings.UseVisualStyleBackColor = true;
            this.ChkUsePSASettings.CheckedChanged += new System.EventHandler(this.ChkEnableEmbeddedPsa_CheckedChanged);
            // 
            // uiEmbeddedPsaSettingTitleLabel
            // 
            this.uiEmbeddedPsaSettingTitleLabel.AutoSize = true;
            this.uiEmbeddedPsaSettingTitleLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiEmbeddedPsaSettingTitleLabel.Location = new System.Drawing.Point(12, 9);
            this.uiEmbeddedPsaSettingTitleLabel.Name = "uiEmbeddedPsaSettingTitleLabel";
            this.uiEmbeddedPsaSettingTitleLabel.Size = new System.Drawing.Size(87, 11);
            this.uiEmbeddedPsaSettingTitleLabel.TabIndex = 0;
            this.uiEmbeddedPsaSettingTitleLabel.Text = "질소 유량 제어";
            // 
            // uiSmemaIntervalPanel1
            // 
            this.uiSmemaIntervalPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.uiSmemaIntervalPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiSmemaIntervalPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiSmemaIntervalPanel1.Controls.Add(this.label3);
            this.uiSmemaIntervalPanel1.Controls.Add(this.tableLayoutPanel2);
            this.uiSmemaIntervalPanel1.Controls.Add(this.uiSmemaIntervalPanel2);
            this.uiSmemaIntervalPanel1.Curvature = 1;
            this.uiSmemaIntervalPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiSmemaIntervalPanel1.Location = new System.Drawing.Point(522, 23);
            this.uiSmemaIntervalPanel1.Name = "uiSmemaIntervalPanel1";
            this.uiSmemaIntervalPanel1.Size = new System.Drawing.Size(357, 174);
            this.uiSmemaIntervalPanel1.TabIndex = 12;
            this.uiSmemaIntervalPanel1.UseLabel = false;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.DarkRed;
            this.label3.Location = new System.Drawing.Point(12, 115);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(335, 47);
            this.label3.TabIndex = 9;
            this.label3.Text = "※ \'mm\'를 사용할 경우 1 레인 컨베이어 속도 설정에 따라 계산된 시간이 PLC에 설정됩니다.";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.TxtSmemaIntervalSec, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.RdoSmemaIntervalSec, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.RdoSmemaIntervalMm, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.NumSmemaIntervalMm, 1, 1);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(94, 42);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 51.66667F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(172, 58);
            this.tableLayoutPanel2.TabIndex = 8;
            // 
            // TxtSmemaIntervalSec
            // 
            this.TxtSmemaIntervalSec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtSmemaIntervalSec.HasError = false;
            this.TxtSmemaIntervalSec.ID = 0;
            this.TxtSmemaIntervalSec.Location = new System.Drawing.Point(63, 3);
            this.TxtSmemaIntervalSec.Name = "TxtSmemaIntervalSec";
            this.TxtSmemaIntervalSec.SetDecimalPlace = 1;
            this.TxtSmemaIntervalSec.SetFloat = false;
            this.TxtSmemaIntervalSec.SetMax = 60D;
            this.TxtSmemaIntervalSec.SetMin = 0D;
            this.TxtSmemaIntervalSec.SetMinus = false;
            this.TxtSmemaIntervalSec.Size = new System.Drawing.Size(106, 21);
            this.TxtSmemaIntervalSec.TabIndex = 6;
            this.TxtSmemaIntervalSec.Text = "0";
            this.TxtSmemaIntervalSec.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // RdoSmemaIntervalSec
            // 
            this.RdoSmemaIntervalSec.AutoSize = true;
            this.RdoSmemaIntervalSec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RdoSmemaIntervalSec.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RdoSmemaIntervalSec.ForeColor = System.Drawing.Color.SteelBlue;
            this.RdoSmemaIntervalSec.Location = new System.Drawing.Point(3, 3);
            this.RdoSmemaIntervalSec.Name = "RdoSmemaIntervalSec";
            this.RdoSmemaIntervalSec.Size = new System.Drawing.Size(54, 22);
            this.RdoSmemaIntervalSec.TabIndex = 7;
            this.RdoSmemaIntervalSec.TabStop = true;
            this.RdoSmemaIntervalSec.Text = "sec";
            this.RdoSmemaIntervalSec.UseVisualStyleBackColor = true;
            this.RdoSmemaIntervalSec.CheckedChanged += new System.EventHandler(this.rdoSmemaIntervalSec_CheckedChanged);
            // 
            // RdoSmemaIntervalMm
            // 
            this.RdoSmemaIntervalMm.AutoSize = true;
            this.RdoSmemaIntervalMm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RdoSmemaIntervalMm.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RdoSmemaIntervalMm.ForeColor = System.Drawing.Color.SteelBlue;
            this.RdoSmemaIntervalMm.Location = new System.Drawing.Point(3, 31);
            this.RdoSmemaIntervalMm.Name = "RdoSmemaIntervalMm";
            this.RdoSmemaIntervalMm.Size = new System.Drawing.Size(54, 24);
            this.RdoSmemaIntervalMm.TabIndex = 7;
            this.RdoSmemaIntervalMm.TabStop = true;
            this.RdoSmemaIntervalMm.Text = "mm";
            this.RdoSmemaIntervalMm.UseVisualStyleBackColor = true;
            this.RdoSmemaIntervalMm.CheckedChanged += new System.EventHandler(this.rdoSmemaIntervalMm_CheckedChanged);
            // 
            // NumSmemaIntervalMm
            // 
            this.NumSmemaIntervalMm.Decimal = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.NumSmemaIntervalMm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumSmemaIntervalMm.Double = 5D;
            this.NumSmemaIntervalMm.Float = 5F;
            this.NumSmemaIntervalMm.Int = 5;
            this.NumSmemaIntervalMm.IsInt = true;
            this.NumSmemaIntervalMm.IsPositive = true;
            this.NumSmemaIntervalMm.Location = new System.Drawing.Point(63, 31);
            this.NumSmemaIntervalMm.Max = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.NumSmemaIntervalMm.Min = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.NumSmemaIntervalMm.Name = "NumSmemaIntervalMm";
            this.NumSmemaIntervalMm.Size = new System.Drawing.Size(106, 21);
            this.NumSmemaIntervalMm.TabIndex = 8;
            this.NumSmemaIntervalMm.Text = "5";
            // 
            // uiSmemaIntervalPanel2
            // 
            this.uiSmemaIntervalPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.uiSmemaIntervalPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.uiSmemaIntervalPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiSmemaIntervalPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiSmemaIntervalPanel2.Controls.Add(this.uiSmemaIntervalTitleLabel);
            this.uiSmemaIntervalPanel2.Controls.Add(this.uiSmemaIntervalLabel);
            this.uiSmemaIntervalPanel2.Curvature = 1;
            this.uiSmemaIntervalPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiSmemaIntervalPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.uiSmemaIntervalPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiSmemaIntervalPanel2.Location = new System.Drawing.Point(0, 0);
            this.uiSmemaIntervalPanel2.Name = "uiSmemaIntervalPanel2";
            this.uiSmemaIntervalPanel2.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.uiSmemaIntervalPanel2.Size = new System.Drawing.Size(357, 28);
            this.uiSmemaIntervalPanel2.TabIndex = 0;
            this.uiSmemaIntervalPanel2.UseLabel = false;
            // 
            // uiSmemaIntervalTitleLabel
            // 
            this.uiSmemaIntervalTitleLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiSmemaIntervalTitleLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiSmemaIntervalTitleLabel.Location = new System.Drawing.Point(10, 0);
            this.uiSmemaIntervalTitleLabel.Margin = new System.Windows.Forms.Padding(3);
            this.uiSmemaIntervalTitleLabel.Name = "uiSmemaIntervalTitleLabel";
            this.uiSmemaIntervalTitleLabel.Size = new System.Drawing.Size(180, 28);
            this.uiSmemaIntervalTitleLabel.TabIndex = 0;
            this.uiSmemaIntervalTitleLabel.Text = "옵션기능";
            this.uiSmemaIntervalTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiSmemaIntervalLabel
            // 
            this.uiSmemaIntervalLabel.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiSmemaIntervalLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiSmemaIntervalLabel.ForeColor = System.Drawing.Color.Black;
            this.uiSmemaIntervalLabel.Location = new System.Drawing.Point(168, 0);
            this.uiSmemaIntervalLabel.Margin = new System.Windows.Forms.Padding(3);
            this.uiSmemaIntervalLabel.Name = "uiSmemaIntervalLabel";
            this.uiSmemaIntervalLabel.Size = new System.Drawing.Size(179, 28);
            this.uiSmemaIntervalLabel.TabIndex = 7;
            this.uiSmemaIntervalLabel.Text = "보드요청신호 지연시간";
            this.uiSmemaIntervalLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiN2SettingPanel1
            // 
            this.uiN2SettingPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.uiN2SettingPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiN2SettingPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiN2SettingPanel1.Controls.Add(this.TxtValPcbInterlockLL);
            this.uiN2SettingPanel1.Controls.Add(this.uiO2InterlockDashLabel);
            this.uiN2SettingPanel1.Controls.Add(this.TxtValPcbInterlockUL);
            this.uiN2SettingPanel1.Controls.Add(this.uiO2InterlockLabel);
            this.uiN2SettingPanel1.Controls.Add(this.TxtValAir);
            this.uiN2SettingPanel1.Controls.Add(this.RdoPercentUnitOption);
            this.uiN2SettingPanel1.Controls.Add(this.uiAirUnitOptionLabel);
            this.uiN2SettingPanel1.Controls.Add(this.RdoPpmUnitOption);
            this.uiN2SettingPanel1.Controls.Add(this.uiAirModeOptionGroup);
            this.uiN2SettingPanel1.Controls.Add(this.uiN2SettingPanel2);
            this.uiN2SettingPanel1.Curvature = 1;
            this.uiN2SettingPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiN2SettingPanel1.Location = new System.Drawing.Point(6, 23);
            this.uiN2SettingPanel1.Name = "uiN2SettingPanel1";
            this.uiN2SettingPanel1.Size = new System.Drawing.Size(510, 120);
            this.uiN2SettingPanel1.TabIndex = 11;
            this.uiN2SettingPanel1.UseLabel = false;
            // 
            // TxtValPcbInterlockLL
            // 
            this.TxtValPcbInterlockLL.HasError = false;
            this.TxtValPcbInterlockLL.ID = 0;
            this.TxtValPcbInterlockLL.Location = new System.Drawing.Point(442, 88);
            this.TxtValPcbInterlockLL.Name = "TxtValPcbInterlockLL";
            this.TxtValPcbInterlockLL.SetDecimalPlace = 1;
            this.TxtValPcbInterlockLL.SetFloat = true;
            this.TxtValPcbInterlockLL.SetMax = 9999D;
            this.TxtValPcbInterlockLL.SetMin = 0D;
            this.TxtValPcbInterlockLL.SetMinus = false;
            this.TxtValPcbInterlockLL.Size = new System.Drawing.Size(40, 21);
            this.TxtValPcbInterlockLL.TabIndex = 14;
            this.TxtValPcbInterlockLL.Text = "0";
            this.TxtValPcbInterlockLL.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtValPcbInterlockLL.Visible = false;
            // 
            // uiO2InterlockDashLabel
            // 
            this.uiO2InterlockDashLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiO2InterlockDashLabel.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiO2InterlockDashLabel.Location = new System.Drawing.Point(423, 88);
            this.uiO2InterlockDashLabel.Name = "uiO2InterlockDashLabel";
            this.uiO2InterlockDashLabel.Size = new System.Drawing.Size(17, 22);
            this.uiO2InterlockDashLabel.TabIndex = 13;
            this.uiO2InterlockDashLabel.Text = "/";
            this.uiO2InterlockDashLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiO2InterlockDashLabel.Visible = false;
            // 
            // TxtValPcbInterlockUL
            // 
            this.TxtValPcbInterlockUL.HasError = false;
            this.TxtValPcbInterlockUL.ID = 0;
            this.TxtValPcbInterlockUL.Location = new System.Drawing.Point(379, 88);
            this.TxtValPcbInterlockUL.Name = "TxtValPcbInterlockUL";
            this.TxtValPcbInterlockUL.SetDecimalPlace = 1;
            this.TxtValPcbInterlockUL.SetFloat = true;
            this.TxtValPcbInterlockUL.SetMax = 9999D;
            this.TxtValPcbInterlockUL.SetMin = 0D;
            this.TxtValPcbInterlockUL.SetMinus = false;
            this.TxtValPcbInterlockUL.Size = new System.Drawing.Size(40, 21);
            this.TxtValPcbInterlockUL.TabIndex = 12;
            this.TxtValPcbInterlockUL.Text = "9999";
            this.TxtValPcbInterlockUL.Value = new decimal(new int[] {
            9999,
            0,
            0,
            0});
            this.TxtValPcbInterlockUL.Visible = false;
            // 
            // uiO2InterlockLabel
            // 
            this.uiO2InterlockLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiO2InterlockLabel.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiO2InterlockLabel.Location = new System.Drawing.Point(153, 87);
            this.uiO2InterlockLabel.Name = "uiO2InterlockLabel";
            this.uiO2InterlockLabel.Size = new System.Drawing.Size(223, 22);
            this.uiO2InterlockLabel.TabIndex = 11;
            this.uiO2InterlockLabel.Text = "제품 투입 O₂ 기준값";
            this.uiO2InterlockLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiO2InterlockLabel.Visible = false;
            // 
            // TxtValAir
            // 
            this.TxtValAir.HasError = false;
            this.TxtValAir.ID = 0;
            this.TxtValAir.Location = new System.Drawing.Point(379, 59);
            this.TxtValAir.Name = "TxtValAir";
            this.TxtValAir.SetDecimalPlace = 1;
            this.TxtValAir.SetFloat = true;
            this.TxtValAir.SetMax = 0D;
            this.TxtValAir.SetMin = 0D;
            this.TxtValAir.SetMinus = false;
            this.TxtValAir.Size = new System.Drawing.Size(103, 21);
            this.TxtValAir.TabIndex = 3;
            this.TxtValAir.Text = "0";
            this.TxtValAir.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // RdoPercentUnitOption
            // 
            this.RdoPercentUnitOption.BackColor = System.Drawing.Color.Transparent;
            this.RdoPercentUnitOption.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RdoPercentUnitOption.ForeColor = System.Drawing.Color.SteelBlue;
            this.RdoPercentUnitOption.Location = new System.Drawing.Point(210, 58);
            this.RdoPercentUnitOption.Name = "RdoPercentUnitOption";
            this.RdoPercentUnitOption.Size = new System.Drawing.Size(37, 22);
            this.RdoPercentUnitOption.TabIndex = 5;
            this.RdoPercentUnitOption.TabStop = true;
            this.RdoPercentUnitOption.Text = "%";
            this.RdoPercentUnitOption.UseVisualStyleBackColor = false;
            this.RdoPercentUnitOption.CheckedChanged += new System.EventHandler(this.RdoAirUnitOption_CheckedChanged);
            // 
            // uiAirUnitOptionLabel
            // 
            this.uiAirUnitOptionLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiAirUnitOptionLabel.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiAirUnitOptionLabel.Location = new System.Drawing.Point(153, 34);
            this.uiAirUnitOptionLabel.Name = "uiAirUnitOptionLabel";
            this.uiAirUnitOptionLabel.Size = new System.Drawing.Size(329, 22);
            this.uiAirUnitOptionLabel.TabIndex = 10;
            this.uiAirUnitOptionLabel.Text = "에어 밀도 설정";
            this.uiAirUnitOptionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // RdoPpmUnitOption
            // 
            this.RdoPpmUnitOption.BackColor = System.Drawing.Color.Transparent;
            this.RdoPpmUnitOption.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RdoPpmUnitOption.ForeColor = System.Drawing.Color.SteelBlue;
            this.RdoPpmUnitOption.Location = new System.Drawing.Point(155, 59);
            this.RdoPpmUnitOption.Name = "RdoPpmUnitOption";
            this.RdoPpmUnitOption.Size = new System.Drawing.Size(49, 22);
            this.RdoPpmUnitOption.TabIndex = 4;
            this.RdoPpmUnitOption.TabStop = true;
            this.RdoPpmUnitOption.Text = "ppm";
            this.RdoPpmUnitOption.UseVisualStyleBackColor = false;
            this.RdoPpmUnitOption.CheckedChanged += new System.EventHandler(this.RdoAirUnitOption_CheckedChanged);
            // 
            // uiAirModeOptionGroup
            // 
            this.uiAirModeOptionGroup.Controls.Add(this.uiN2ModeOptionRadio);
            this.uiAirModeOptionGroup.Controls.Add(this.uiO2ModeOptionRadio);
            this.uiAirModeOptionGroup.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiAirModeOptionGroup.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiAirModeOptionGroup.Location = new System.Drawing.Point(11, 33);
            this.uiAirModeOptionGroup.Name = "uiAirModeOptionGroup";
            this.uiAirModeOptionGroup.Size = new System.Drawing.Size(136, 82);
            this.uiAirModeOptionGroup.TabIndex = 1;
            this.uiAirModeOptionGroup.TabStop = false;
            this.uiAirModeOptionGroup.Text = "모드 선택";
            // 
            // uiN2ModeOptionRadio
            // 
            this.uiN2ModeOptionRadio.BackColor = System.Drawing.Color.Transparent;
            this.uiN2ModeOptionRadio.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiN2ModeOptionRadio.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiN2ModeOptionRadio.Location = new System.Drawing.Point(6, 19);
            this.uiN2ModeOptionRadio.Name = "uiN2ModeOptionRadio";
            this.uiN2ModeOptionRadio.Size = new System.Drawing.Size(61, 28);
            this.uiN2ModeOptionRadio.TabIndex = 3;
            this.uiN2ModeOptionRadio.TabStop = true;
            this.uiN2ModeOptionRadio.Text = "N2";
            this.uiN2ModeOptionRadio.UseVisualStyleBackColor = false;
            this.uiN2ModeOptionRadio.CheckedChanged += new System.EventHandler(this.RdoAirModeOption_CheckedChanged);
            // 
            // uiO2ModeOptionRadio
            // 
            this.uiO2ModeOptionRadio.BackColor = System.Drawing.Color.Transparent;
            this.uiO2ModeOptionRadio.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiO2ModeOptionRadio.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiO2ModeOptionRadio.Location = new System.Drawing.Point(6, 48);
            this.uiO2ModeOptionRadio.Name = "uiO2ModeOptionRadio";
            this.uiO2ModeOptionRadio.Size = new System.Drawing.Size(61, 28);
            this.uiO2ModeOptionRadio.TabIndex = 4;
            this.uiO2ModeOptionRadio.TabStop = true;
            this.uiO2ModeOptionRadio.Text = "Air";
            this.uiO2ModeOptionRadio.UseVisualStyleBackColor = false;
            this.uiO2ModeOptionRadio.CheckedChanged += new System.EventHandler(this.RdoAirModeOption_CheckedChanged);
            // 
            // uiN2SettingPanel2
            // 
            this.uiN2SettingPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.uiN2SettingPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.uiN2SettingPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiN2SettingPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiN2SettingPanel2.Controls.Add(this.uiN2SettingTitleLabel);
            this.uiN2SettingPanel2.Curvature = 1;
            this.uiN2SettingPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.uiN2SettingPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiN2SettingPanel2.Location = new System.Drawing.Point(0, 0);
            this.uiN2SettingPanel2.Name = "uiN2SettingPanel2";
            this.uiN2SettingPanel2.Size = new System.Drawing.Size(510, 28);
            this.uiN2SettingPanel2.TabIndex = 0;
            this.uiN2SettingPanel2.UseLabel = false;
            // 
            // uiN2SettingTitleLabel
            // 
            this.uiN2SettingTitleLabel.AutoSize = true;
            this.uiN2SettingTitleLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiN2SettingTitleLabel.Location = new System.Drawing.Point(12, 9);
            this.uiN2SettingTitleLabel.Name = "uiN2SettingTitleLabel";
            this.uiN2SettingTitleLabel.Size = new System.Drawing.Size(116, 11);
            this.uiN2SettingTitleLabel.TabIndex = 0;
            this.uiN2SettingTitleLabel.Text = "질소 에어 모드 정보";
            // 
            // TabBuiltInPSA
            // 
            this.TabBuiltInPSA.Controls.Add(this.psaPanel1);
            this.TabBuiltInPSA.Location = new System.Drawing.Point(4, 26);
            this.TabBuiltInPSA.Name = "TabBuiltInPSA";
            this.TabBuiltInPSA.Padding = new System.Windows.Forms.Padding(3);
            this.TabBuiltInPSA.Size = new System.Drawing.Size(894, 559);
            this.TabBuiltInPSA.TabIndex = 5;
            this.TabBuiltInPSA.Text = "PSA";
            this.TabBuiltInPSA.UseVisualStyleBackColor = true;
            // 
            // psaPanel1
            // 
            this.psaPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.psaPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.psaPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.psaPanel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.psaPanel1.Controls.Add(this.uiPsaValveDisplayPanel1);
            this.psaPanel1.Controls.Add(this.uiPsaSettingsPanel1);
            this.psaPanel1.Curvature = 1;
            this.psaPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.psaPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.psaPanel1.Location = new System.Drawing.Point(3, 2);
            this.psaPanel1.Name = "psaPanel1";
            this.psaPanel1.Size = new System.Drawing.Size(888, 551);
            this.psaPanel1.TabIndex = 3;
            this.psaPanel1.UseLabel = false;
            // 
            // uiPsaValveDisplayPanel1
            // 
            this.uiPsaValveDisplayPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.uiPsaValveDisplayPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiPsaValveDisplayPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiPsaValveDisplayPanel1.Controls.Add(this.uiPsaValveDisplayPanel2);
            this.uiPsaValveDisplayPanel1.Curvature = 1;
            this.uiPsaValveDisplayPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiPsaValveDisplayPanel1.Location = new System.Drawing.Point(5, 5);
            this.uiPsaValveDisplayPanel1.Margin = new System.Windows.Forms.Padding(5);
            this.uiPsaValveDisplayPanel1.Name = "uiPsaValveDisplayPanel1";
            this.uiPsaValveDisplayPanel1.Size = new System.Drawing.Size(388, 305);
            this.uiPsaValveDisplayPanel1.TabIndex = 18;
            this.uiPsaValveDisplayPanel1.UseLabel = false;
            // 
            // uiPsaValveDisplayPanel2
            // 
            this.uiPsaValveDisplayPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.uiPsaValveDisplayPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.uiPsaValveDisplayPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiPsaValveDisplayPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiPsaValveDisplayPanel2.Controls.Add(this.psaValveDisplayLabel);
            this.uiPsaValveDisplayPanel2.Curvature = 1;
            this.uiPsaValveDisplayPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.uiPsaValveDisplayPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiPsaValveDisplayPanel2.Location = new System.Drawing.Point(0, 0);
            this.uiPsaValveDisplayPanel2.Name = "uiPsaValveDisplayPanel2";
            this.uiPsaValveDisplayPanel2.Size = new System.Drawing.Size(388, 28);
            this.uiPsaValveDisplayPanel2.TabIndex = 16;
            this.uiPsaValveDisplayPanel2.UseLabel = false;
            // 
            // psaValveDisplayLabel
            // 
            this.psaValveDisplayLabel.AutoSize = true;
            this.psaValveDisplayLabel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.psaValveDisplayLabel.Location = new System.Drawing.Point(12, 9);
            this.psaValveDisplayLabel.Name = "psaValveDisplayLabel";
            this.psaValveDisplayLabel.Size = new System.Drawing.Size(89, 13);
            this.psaValveDisplayLabel.TabIndex = 0;
            this.psaValveDisplayLabel.Text = "PSA Tank Valve";
            // 
            // uiPsaSettingsPanel1
            // 
            this.uiPsaSettingsPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.uiPsaSettingsPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiPsaSettingsPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiPsaSettingsPanel1.Controls.Add(this.uiPsaEnableCheckLabel2);
            this.uiPsaSettingsPanel1.Controls.Add(this.uiPsaEnableCheck);
            this.uiPsaSettingsPanel1.Controls.Add(this.uiPsaEnableCheckLabel1);
            this.uiPsaSettingsPanel1.Controls.Add(this.uiPsaDefaultButton);
            this.uiPsaSettingsPanel1.Controls.Add(this.uiPsaSettingsGroup);
            this.uiPsaSettingsPanel1.Controls.Add(this.uiPsaTestButton);
            this.uiPsaSettingsPanel1.Controls.Add(this.uiPsaSettingsPanel2);
            this.uiPsaSettingsPanel1.Controls.Add(this.shapeContainer1);
            this.uiPsaSettingsPanel1.Curvature = 1;
            this.uiPsaSettingsPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiPsaSettingsPanel1.Location = new System.Drawing.Point(398, 6);
            this.uiPsaSettingsPanel1.Name = "uiPsaSettingsPanel1";
            this.uiPsaSettingsPanel1.Size = new System.Drawing.Size(487, 305);
            this.uiPsaSettingsPanel1.TabIndex = 17;
            this.uiPsaSettingsPanel1.UseLabel = false;
            // 
            // uiPsaEnableCheckLabel2
            // 
            this.uiPsaEnableCheckLabel2.Location = new System.Drawing.Point(35, 264);
            this.uiPsaEnableCheckLabel2.Name = "uiPsaEnableCheckLabel2";
            this.uiPsaEnableCheckLabel2.Size = new System.Drawing.Size(427, 15);
            this.uiPsaEnableCheckLabel2.TabIndex = 21;
            this.uiPsaEnableCheckLabel2.Text = "* 자동 정지, 정지 모드 변경 시 PSA Off";
            // 
            // uiPsaEnableCheck
            // 
            this.uiPsaEnableCheck.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaEnableCheck.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiPsaEnableCheck.Location = new System.Drawing.Point(37, 224);
            this.uiPsaEnableCheck.Name = "uiPsaEnableCheck";
            this.uiPsaEnableCheck.Size = new System.Drawing.Size(418, 15);
            this.uiPsaEnableCheck.TabIndex = 8;
            this.uiPsaEnableCheck.UseVisualStyleBackColor = true;
            // 
            // uiPsaEnableCheckLabel1
            // 
            this.uiPsaEnableCheckLabel1.Location = new System.Drawing.Point(35, 244);
            this.uiPsaEnableCheckLabel1.Name = "uiPsaEnableCheckLabel1";
            this.uiPsaEnableCheckLabel1.Size = new System.Drawing.Size(428, 15);
            this.uiPsaEnableCheckLabel1.TabIndex = 20;
            this.uiPsaEnableCheckLabel1.Text = "* 자동, 세정 모드 변경 시 PSA On";
            // 
            // uiPsaDefaultButton
            // 
            this.uiPsaDefaultButton.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaDefaultButton.Location = new System.Drawing.Point(379, 51);
            this.uiPsaDefaultButton.Name = "uiPsaDefaultButton";
            this.uiPsaDefaultButton.Size = new System.Drawing.Size(84, 123);
            this.uiPsaDefaultButton.TabIndex = 18;
            this.uiPsaDefaultButton.Text = "초기화";
            this.uiPsaDefaultButton.UseVisualStyleBackColor = true;
            this.uiPsaDefaultButton.Click += new System.EventHandler(this.BtnSetPsaDefault_Click);
            // 
            // uiPsaSettingsGroup
            // 
            this.uiPsaSettingsGroup.Controls.Add(this.uiPsaSwingTimeLabel);
            this.uiPsaSettingsGroup.Controls.Add(this.TxtBuiltInPSA_SwingTime);
            this.uiPsaSettingsGroup.Controls.Add(this.uiPsaSwingDelayTimeLabel);
            this.uiPsaSettingsGroup.Controls.Add(this.TxtBuiltInPSA_VentTime);
            this.uiPsaSettingsGroup.Controls.Add(this.uiPsaEqTimeLabel);
            this.uiPsaSettingsGroup.Controls.Add(this.TxtBuiltInPSA_VentDelayTime);
            this.uiPsaSettingsGroup.Controls.Add(this.uiPsaVentDelayTimeLabel);
            this.uiPsaSettingsGroup.Controls.Add(this.TxtBuiltInPSA_EqTime);
            this.uiPsaSettingsGroup.Controls.Add(this.uiPsaVentTimeLabel);
            this.uiPsaSettingsGroup.Controls.Add(this.TxtBuiltInPSA_SwingDelayTime);
            this.uiPsaSettingsGroup.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaSettingsGroup.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiPsaSettingsGroup.Location = new System.Drawing.Point(33, 35);
            this.uiPsaSettingsGroup.Name = "uiPsaSettingsGroup";
            this.uiPsaSettingsGroup.Size = new System.Drawing.Size(438, 145);
            this.uiPsaSettingsGroup.TabIndex = 16;
            this.uiPsaSettingsGroup.TabStop = false;
            this.uiPsaSettingsGroup.Text = "시간 설정";
            // 
            // uiPsaSwingTimeLabel
            // 
            this.uiPsaSwingTimeLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaSwingTimeLabel.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiPsaSwingTimeLabel.Location = new System.Drawing.Point(6, 20);
            this.uiPsaSwingTimeLabel.Name = "uiPsaSwingTimeLabel";
            this.uiPsaSwingTimeLabel.Size = new System.Drawing.Size(252, 11);
            this.uiPsaSwingTimeLabel.TabIndex = 0;
            this.uiPsaSwingTimeLabel.Text = "Swing Time";
            this.uiPsaSwingTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtBuiltInPSA_SwingTime
            // 
            this.TxtBuiltInPSA_SwingTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtBuiltInPSA_SwingTime.HasError = false;
            this.TxtBuiltInPSA_SwingTime.ID = 0;
            this.TxtBuiltInPSA_SwingTime.Location = new System.Drawing.Point(264, 16);
            this.TxtBuiltInPSA_SwingTime.Name = "TxtBuiltInPSA_SwingTime";
            this.TxtBuiltInPSA_SwingTime.SetDecimalPlace = 1;
            this.TxtBuiltInPSA_SwingTime.SetFloat = false;
            this.TxtBuiltInPSA_SwingTime.SetMax = 240D;
            this.TxtBuiltInPSA_SwingTime.SetMin = 0D;
            this.TxtBuiltInPSA_SwingTime.SetMinus = false;
            this.TxtBuiltInPSA_SwingTime.Size = new System.Drawing.Size(76, 23);
            this.TxtBuiltInPSA_SwingTime.TabIndex = 10;
            this.TxtBuiltInPSA_SwingTime.Text = "0";
            this.TxtBuiltInPSA_SwingTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtBuiltInPSA_SwingTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TxtPsaSwingTime_KeyUp);
            // 
            // uiPsaSwingDelayTimeLabel
            // 
            this.uiPsaSwingDelayTimeLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaSwingDelayTimeLabel.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiPsaSwingDelayTimeLabel.Location = new System.Drawing.Point(14, 126);
            this.uiPsaSwingDelayTimeLabel.Name = "uiPsaSwingDelayTimeLabel";
            this.uiPsaSwingDelayTimeLabel.Size = new System.Drawing.Size(244, 11);
            this.uiPsaSwingDelayTimeLabel.TabIndex = 1;
            this.uiPsaSwingDelayTimeLabel.Text = "Swing Delay Time";
            this.uiPsaSwingDelayTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtBuiltInPSA_VentTime
            // 
            this.TxtBuiltInPSA_VentTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtBuiltInPSA_VentTime.HasError = false;
            this.TxtBuiltInPSA_VentTime.ID = 0;
            this.TxtBuiltInPSA_VentTime.Location = new System.Drawing.Point(264, 42);
            this.TxtBuiltInPSA_VentTime.Name = "TxtBuiltInPSA_VentTime";
            this.TxtBuiltInPSA_VentTime.ReadOnly = true;
            this.TxtBuiltInPSA_VentTime.SetDecimalPlace = 1;
            this.TxtBuiltInPSA_VentTime.SetFloat = false;
            this.TxtBuiltInPSA_VentTime.SetMax = 240D;
            this.TxtBuiltInPSA_VentTime.SetMin = 0D;
            this.TxtBuiltInPSA_VentTime.SetMinus = false;
            this.TxtBuiltInPSA_VentTime.Size = new System.Drawing.Size(76, 23);
            this.TxtBuiltInPSA_VentTime.TabIndex = 11;
            this.TxtBuiltInPSA_VentTime.Text = "0";
            this.TxtBuiltInPSA_VentTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // uiPsaEqTimeLabel
            // 
            this.uiPsaEqTimeLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaEqTimeLabel.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiPsaEqTimeLabel.Location = new System.Drawing.Point(12, 100);
            this.uiPsaEqTimeLabel.Name = "uiPsaEqTimeLabel";
            this.uiPsaEqTimeLabel.Size = new System.Drawing.Size(246, 11);
            this.uiPsaEqTimeLabel.TabIndex = 1;
            this.uiPsaEqTimeLabel.Text = "EQ Time";
            this.uiPsaEqTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtBuiltInPSA_VentDelayTime
            // 
            this.TxtBuiltInPSA_VentDelayTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtBuiltInPSA_VentDelayTime.HasError = false;
            this.TxtBuiltInPSA_VentDelayTime.ID = 0;
            this.TxtBuiltInPSA_VentDelayTime.Location = new System.Drawing.Point(264, 68);
            this.TxtBuiltInPSA_VentDelayTime.Name = "TxtBuiltInPSA_VentDelayTime";
            this.TxtBuiltInPSA_VentDelayTime.SetDecimalPlace = 1;
            this.TxtBuiltInPSA_VentDelayTime.SetFloat = false;
            this.TxtBuiltInPSA_VentDelayTime.SetMax = 10D;
            this.TxtBuiltInPSA_VentDelayTime.SetMin = 0D;
            this.TxtBuiltInPSA_VentDelayTime.SetMinus = false;
            this.TxtBuiltInPSA_VentDelayTime.Size = new System.Drawing.Size(76, 23);
            this.TxtBuiltInPSA_VentDelayTime.TabIndex = 12;
            this.TxtBuiltInPSA_VentDelayTime.Text = "0";
            this.TxtBuiltInPSA_VentDelayTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtBuiltInPSA_VentDelayTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TxtPsaSwingTime_KeyUp);
            // 
            // uiPsaVentDelayTimeLabel
            // 
            this.uiPsaVentDelayTimeLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaVentDelayTimeLabel.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiPsaVentDelayTimeLabel.Location = new System.Drawing.Point(10, 72);
            this.uiPsaVentDelayTimeLabel.Name = "uiPsaVentDelayTimeLabel";
            this.uiPsaVentDelayTimeLabel.Size = new System.Drawing.Size(248, 11);
            this.uiPsaVentDelayTimeLabel.TabIndex = 0;
            this.uiPsaVentDelayTimeLabel.Text = "Vent Delay Time";
            this.uiPsaVentDelayTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtBuiltInPSA_EqTime
            // 
            this.TxtBuiltInPSA_EqTime.BackColor = System.Drawing.Color.Pink;
            this.TxtBuiltInPSA_EqTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtBuiltInPSA_EqTime.HasError = true;
            this.TxtBuiltInPSA_EqTime.ID = 0;
            this.TxtBuiltInPSA_EqTime.Location = new System.Drawing.Point(264, 94);
            this.TxtBuiltInPSA_EqTime.Name = "TxtBuiltInPSA_EqTime";
            this.TxtBuiltInPSA_EqTime.SetDecimalPlace = 1;
            this.TxtBuiltInPSA_EqTime.SetFloat = false;
            this.TxtBuiltInPSA_EqTime.SetMax = 10D;
            this.TxtBuiltInPSA_EqTime.SetMin = 1D;
            this.TxtBuiltInPSA_EqTime.SetMinus = false;
            this.TxtBuiltInPSA_EqTime.Size = new System.Drawing.Size(76, 23);
            this.TxtBuiltInPSA_EqTime.TabIndex = 13;
            this.TxtBuiltInPSA_EqTime.Text = "0";
            this.TxtBuiltInPSA_EqTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtBuiltInPSA_EqTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TxtPsaSwingTime_KeyUp);
            // 
            // uiPsaVentTimeLabel
            // 
            this.uiPsaVentTimeLabel.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaVentTimeLabel.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiPsaVentTimeLabel.Location = new System.Drawing.Point(8, 48);
            this.uiPsaVentTimeLabel.Name = "uiPsaVentTimeLabel";
            this.uiPsaVentTimeLabel.Size = new System.Drawing.Size(250, 11);
            this.uiPsaVentTimeLabel.TabIndex = 1;
            this.uiPsaVentTimeLabel.Text = "Vent Time";
            this.uiPsaVentTimeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtBuiltInPSA_SwingDelayTime
            // 
            this.TxtBuiltInPSA_SwingDelayTime.BackColor = System.Drawing.Color.Pink;
            this.TxtBuiltInPSA_SwingDelayTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtBuiltInPSA_SwingDelayTime.HasError = true;
            this.TxtBuiltInPSA_SwingDelayTime.ID = 0;
            this.TxtBuiltInPSA_SwingDelayTime.Location = new System.Drawing.Point(264, 120);
            this.TxtBuiltInPSA_SwingDelayTime.Name = "TxtBuiltInPSA_SwingDelayTime";
            this.TxtBuiltInPSA_SwingDelayTime.SetDecimalPlace = 1;
            this.TxtBuiltInPSA_SwingDelayTime.SetFloat = false;
            this.TxtBuiltInPSA_SwingDelayTime.SetMax = 10D;
            this.TxtBuiltInPSA_SwingDelayTime.SetMin = 1D;
            this.TxtBuiltInPSA_SwingDelayTime.SetMinus = false;
            this.TxtBuiltInPSA_SwingDelayTime.Size = new System.Drawing.Size(76, 23);
            this.TxtBuiltInPSA_SwingDelayTime.TabIndex = 14;
            this.TxtBuiltInPSA_SwingDelayTime.Text = "0";
            this.TxtBuiltInPSA_SwingDelayTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtBuiltInPSA_SwingDelayTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.TxtPsaSwingTime_KeyUp);
            // 
            // uiPsaTestButton
            // 
            this.uiPsaTestButton.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPsaTestButton.Location = new System.Drawing.Point(33, 185);
            this.uiPsaTestButton.Name = "uiPsaTestButton";
            this.uiPsaTestButton.Size = new System.Drawing.Size(438, 29);
            this.uiPsaTestButton.TabIndex = 19;
            this.uiPsaTestButton.Text = "테스트";
            this.uiPsaTestButton.UseVisualStyleBackColor = true;
            this.uiPsaTestButton.Click += new System.EventHandler(this.BtnStartPsaTest_Click);
            // 
            // uiPsaSettingsPanel2
            // 
            this.uiPsaSettingsPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.uiPsaSettingsPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.uiPsaSettingsPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiPsaSettingsPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiPsaSettingsPanel2.Controls.Add(this.psaSettingsLabel);
            this.uiPsaSettingsPanel2.Curvature = 1;
            this.uiPsaSettingsPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.uiPsaSettingsPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiPsaSettingsPanel2.Location = new System.Drawing.Point(0, 0);
            this.uiPsaSettingsPanel2.Name = "uiPsaSettingsPanel2";
            this.uiPsaSettingsPanel2.Size = new System.Drawing.Size(487, 28);
            this.uiPsaSettingsPanel2.TabIndex = 15;
            this.uiPsaSettingsPanel2.UseLabel = false;
            // 
            // psaSettingsLabel
            // 
            this.psaSettingsLabel.AutoSize = true;
            this.psaSettingsLabel.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.psaSettingsLabel.Location = new System.Drawing.Point(12, 9);
            this.psaSettingsLabel.Name = "psaSettingsLabel";
            this.psaSettingsLabel.Size = new System.Drawing.Size(54, 13);
            this.psaSettingsLabel.TabIndex = 0;
            this.psaSettingsLabel.Text = "PSA 설정";
            // 
            // shapeContainer1
            // 
            this.shapeContainer1.Location = new System.Drawing.Point(0, 0);
            this.shapeContainer1.Margin = new System.Windows.Forms.Padding(0);
            this.shapeContainer1.Name = "shapeContainer1";
            this.shapeContainer1.Shapes.AddRange(new Microsoft.VisualBasic.PowerPacks.Shape[] {
            this.uiPsaEnableCheckGroup});
            this.shapeContainer1.Size = new System.Drawing.Size(487, 305);
            this.shapeContainer1.TabIndex = 20;
            this.shapeContainer1.TabStop = false;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.customPanel15);
            this.tabPage1.Location = new System.Drawing.Point(4, 26);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(894, 559);
            this.tabPage1.TabIndex = 6;
            this.tabPage1.Text = "이름설정";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // customPanel15
            // 
            this.customPanel15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel15.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel15.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel15.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel15.Controls.Add(this.customPanel2);
            this.customPanel15.Controls.Add(this.customPanel52);
            this.customPanel15.Curvature = 1;
            this.customPanel15.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel15.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel15.Location = new System.Drawing.Point(3, 2);
            this.customPanel15.Name = "customPanel15";
            this.customPanel15.Size = new System.Drawing.Size(888, 551);
            this.customPanel15.TabIndex = 1;
            this.customPanel15.UseLabel = false;
            // 
            // customPanel2
            // 
            this.customPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel2.Controls.Add(this.uiN2ModeNameSet);
            this.customPanel2.Controls.Add(this.customPanel1);
            this.customPanel2.Controls.Add(this.labelN2ModeName);
            this.customPanel2.Curvature = 1;
            this.customPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel2.Location = new System.Drawing.Point(22, 274);
            this.customPanel2.Name = "customPanel2";
            this.customPanel2.Size = new System.Drawing.Size(850, 91);
            this.customPanel2.TabIndex = 15;
            this.customPanel2.UseLabel = false;
            // 
            // uiN2ModeNameSet
            // 
            this.uiN2ModeNameSet.Location = new System.Drawing.Point(268, 50);
            this.uiN2ModeNameSet.Name = "uiN2ModeNameSet";
            this.uiN2ModeNameSet.Size = new System.Drawing.Size(100, 21);
            this.uiN2ModeNameSet.TabIndex = 10;
            // 
            // customPanel1
            // 
            this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel1.Controls.Add(this.label15);
            this.customPanel1.Curvature = 1;
            this.customPanel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.customPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel1.Location = new System.Drawing.Point(0, 0);
            this.customPanel1.Name = "customPanel1";
            this.customPanel1.Size = new System.Drawing.Size(850, 28);
            this.customPanel1.TabIndex = 0;
            this.customPanel1.UseLabel = false;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label15.Location = new System.Drawing.Point(12, 9);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(58, 11);
            this.label15.TabIndex = 0;
            this.label15.Text = "이름 설정";
            // 
            // labelN2ModeName
            // 
            this.labelN2ModeName.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelN2ModeName.ForeColor = System.Drawing.Color.SteelBlue;
            this.labelN2ModeName.Location = new System.Drawing.Point(34, 45);
            this.labelN2ModeName.Name = "labelN2ModeName";
            this.labelN2ModeName.Size = new System.Drawing.Size(231, 31);
            this.labelN2ModeName.TabIndex = 8;
            this.labelN2ModeName.Text = "질소 모드 이름";
            this.labelN2ModeName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel52
            // 
            this.customPanel52.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel52.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel52.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel52.Controls.Add(this.TxtExitZoneName);
            this.customPanel52.Controls.Add(this.LblExitZoneName);
            this.customPanel52.Controls.Add(this.uiCoolZoneNameText);
            this.customPanel52.Controls.Add(this.uiBotHeatZoneNameText);
            this.customPanel52.Controls.Add(this.uiEntryZoneNameText);
            this.customPanel52.Controls.Add(this.uiTopHeatZoneNameText);
            this.customPanel52.Controls.Add(this.label29);
            this.customPanel52.Controls.Add(this.customPanel53);
            this.customPanel52.Controls.Add(this.label33);
            this.customPanel52.Controls.Add(this.label28);
            this.customPanel52.Controls.Add(this.label35);
            this.customPanel52.Curvature = 1;
            this.customPanel52.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel52.Location = new System.Drawing.Point(22, 74);
            this.customPanel52.Name = "customPanel52";
            this.customPanel52.Size = new System.Drawing.Size(850, 194);
            this.customPanel52.TabIndex = 11;
            this.customPanel52.UseLabel = false;
            // 
            // TxtExitZoneName
            // 
            this.TxtExitZoneName.Location = new System.Drawing.Point(268, 151);
            this.TxtExitZoneName.Name = "TxtExitZoneName";
            this.TxtExitZoneName.Size = new System.Drawing.Size(100, 21);
            this.TxtExitZoneName.TabIndex = 14;
            // 
            // LblExitZoneName
            // 
            this.LblExitZoneName.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblExitZoneName.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblExitZoneName.Location = new System.Drawing.Point(34, 151);
            this.LblExitZoneName.Name = "LblExitZoneName";
            this.LblExitZoneName.Size = new System.Drawing.Size(231, 21);
            this.LblExitZoneName.TabIndex = 13;
            this.LblExitZoneName.Text = "출구존 이름";
            this.LblExitZoneName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiCoolZoneNameText
            // 
            this.uiCoolZoneNameText.Location = new System.Drawing.Point(625, 100);
            this.uiCoolZoneNameText.Name = "uiCoolZoneNameText";
            this.uiCoolZoneNameText.Size = new System.Drawing.Size(100, 21);
            this.uiCoolZoneNameText.TabIndex = 10;
            // 
            // uiBotHeatZoneNameText
            // 
            this.uiBotHeatZoneNameText.Location = new System.Drawing.Point(625, 50);
            this.uiBotHeatZoneNameText.Name = "uiBotHeatZoneNameText";
            this.uiBotHeatZoneNameText.Size = new System.Drawing.Size(100, 21);
            this.uiBotHeatZoneNameText.TabIndex = 10;
            // 
            // uiEntryZoneNameText
            // 
            this.uiEntryZoneNameText.Location = new System.Drawing.Point(268, 100);
            this.uiEntryZoneNameText.Name = "uiEntryZoneNameText";
            this.uiEntryZoneNameText.Size = new System.Drawing.Size(100, 21);
            this.uiEntryZoneNameText.TabIndex = 10;
            // 
            // uiTopHeatZoneNameText
            // 
            this.uiTopHeatZoneNameText.Location = new System.Drawing.Point(268, 50);
            this.uiTopHeatZoneNameText.Name = "uiTopHeatZoneNameText";
            this.uiTopHeatZoneNameText.Size = new System.Drawing.Size(100, 21);
            this.uiTopHeatZoneNameText.TabIndex = 10;
            // 
            // label29
            // 
            this.label29.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label29.ForeColor = System.Drawing.Color.SteelBlue;
            this.label29.Location = new System.Drawing.Point(397, 96);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(226, 31);
            this.label29.TabIndex = 8;
            this.label29.Text = "냉각존 이름";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel53
            // 
            this.customPanel53.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel53.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel53.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel53.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel53.Controls.Add(this.label32);
            this.customPanel53.Curvature = 1;
            this.customPanel53.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.customPanel53.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel53.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel53.Location = new System.Drawing.Point(0, 0);
            this.customPanel53.Name = "customPanel53";
            this.customPanel53.Size = new System.Drawing.Size(850, 28);
            this.customPanel53.TabIndex = 0;
            this.customPanel53.UseLabel = false;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label32.Location = new System.Drawing.Point(12, 9);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(58, 11);
            this.label32.TabIndex = 0;
            this.label32.Text = "이름 설정";
            // 
            // label33
            // 
            this.label33.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label33.ForeColor = System.Drawing.Color.SteelBlue;
            this.label33.Location = new System.Drawing.Point(397, 47);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(226, 31);
            this.label33.TabIndex = 8;
            this.label33.Text = "존 이름(BOT)";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label28
            // 
            this.label28.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label28.ForeColor = System.Drawing.Color.SteelBlue;
            this.label28.Location = new System.Drawing.Point(34, 97);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(231, 31);
            this.label28.TabIndex = 8;
            this.label28.Text = "입구존 이름";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label35
            // 
            this.label35.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label35.ForeColor = System.Drawing.Color.SteelBlue;
            this.label35.Location = new System.Drawing.Point(34, 45);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(231, 31);
            this.label35.TabIndex = 8;
            this.label35.Text = "존 이름(TOP)";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // ReflowSettingForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(907, 656);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.psaTab);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ReflowSettingForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "설정";
            this.psaTab.ResumeLayout(false);
            this.TabControl_Setup_Temp.ResumeLayout(false);
            this.zoneSettingsPanel.ResumeLayout(false);
            this.pnlExitZone.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.customPanel8.ResumeLayout(false);
            this.customPanel8.PerformLayout();
            this.pnlEntryZone.ResumeLayout(false);
            this.uiPanel_entryLimit1.ResumeLayout(false);
            this.entryZoneSettingsPanel2.ResumeLayout(false);
            this.entryZoneSettingsPanel2.PerformLayout();
            this.pnlCoolZone.ResumeLayout(false);
            this.uiPanel_coolLimit1.ResumeLayout(false);
            this.coolZoneSettingsPanel2.ResumeLayout(false);
            this.coolZoneSettingsPanel2.PerformLayout();
            this.heatZoneSettingsPanel1.ResumeLayout(false);
            this.uiGrp_LoTmpErr.ResumeLayout(false);
            this.uiGrp_UpTmpErr.ResumeLayout(false);
            this.heatZoneSettingsPanel2.ResumeLayout(false);
            this.heatZoneSettingsPanel2.PerformLayout();
            this.TabControl_Setup_BlowerFan.ResumeLayout(false);
            this.customPanel12.ResumeLayout(false);
            this.customPanel13.ResumeLayout(false);
            this.customPanel14.ResumeLayout(false);
            this.customPanel14.PerformLayout();
            this.inverterSettingPanel1.ResumeLayout(false);
            this.customPanel18.ResumeLayout(false);
            this.customPanel18.PerformLayout();
            this.TabControl_Setup_Conveyor.ResumeLayout(false);
            this.customPanel22.ResumeLayout(false);
            this.acwPanel1.ResumeLayout(false);
            this.customPanel16.ResumeLayout(false);
            this.customPanel16.PerformLayout();
            this.conveyorWidthPanel1.ResumeLayout(false);
            this.customPanel34.ResumeLayout(false);
            this.customPanel34.PerformLayout();
            this.customPanel23.ResumeLayout(false);
            this.customPanel23.PerformLayout();
            this.customPanel24.ResumeLayout(false);
            this.customPanel24.PerformLayout();
            this.conveyorSpeedSettingPanel1.ResumeLayout(false);
            this.customPanel28.ResumeLayout(false);
            this.customPanel28.PerformLayout();
            this.TabControl_Setup_N2Air.ResumeLayout(false);
            this.customPanel25.ResumeLayout(false);
            this.uiEmbeddedPsaOptionPanel1.ResumeLayout(false);
            this.uiEmbeddedPsaOptionPanel2.ResumeLayout(false);
            this.uiEmbeddedPsaOptionPanel2.PerformLayout();
            this.uiSmemaIntervalPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.uiSmemaIntervalPanel2.ResumeLayout(false);
            this.uiN2SettingPanel1.ResumeLayout(false);
            this.uiN2SettingPanel1.PerformLayout();
            this.uiAirModeOptionGroup.ResumeLayout(false);
            this.uiN2SettingPanel2.ResumeLayout(false);
            this.uiN2SettingPanel2.PerformLayout();
            this.TabBuiltInPSA.ResumeLayout(false);
            this.psaPanel1.ResumeLayout(false);
            this.uiPsaValveDisplayPanel1.ResumeLayout(false);
            this.uiPsaValveDisplayPanel2.ResumeLayout(false);
            this.uiPsaValveDisplayPanel2.PerformLayout();
            this.uiPsaSettingsPanel1.ResumeLayout(false);
            this.uiPsaSettingsGroup.ResumeLayout(false);
            this.uiPsaSettingsGroup.PerformLayout();
            this.uiPsaSettingsPanel2.ResumeLayout(false);
            this.uiPsaSettingsPanel2.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.customPanel15.ResumeLayout(false);
            this.customPanel2.ResumeLayout(false);
            this.customPanel2.PerformLayout();
            this.customPanel1.ResumeLayout(false);
            this.customPanel1.PerformLayout();
            this.customPanel52.ResumeLayout(false);
            this.customPanel52.PerformLayout();
            this.customPanel53.ResumeLayout(false);
            this.customPanel53.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CustomTabControl psaTab;
        private System.Windows.Forms.TabPage TabControl_Setup_Temp;
        private System.Windows.Forms.TabPage TabControl_Setup_BlowerFan;
        private System.Windows.Forms.TabPage TabControl_Setup_Conveyor;
        private System.Windows.Forms.TabPage TabControl_Setup_N2Air;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.Button btnOk;
        private NamkangControls.CustomPanel zoneSettingsPanel;
        private NamkangControls.CustomPanel uiCoolZoneLabelsPanel;
        private NamkangControls.CustomPanel uiCoolZoneTextsPanel;
        private NamkangControls.CustomPanel pnlCoolZone;
        private NamkangControls.CustomPanel coolZoneSettingsPanel2;
        private NamkangControls.CustomPanel pnlEntryZone;
        private NamkangControls.CustomPanel entryZoneSettingsPanel2;
        private NamkangControls.CustomPanel uiEntryZoneLabelPanel;
        private NamkangControls.CustomPanel uiEntryZoneTextPanel;
        private NamkangControls.CustomPanel customPanel12;
        private NamkangControls.CustomPanel customPanel13;
        private NamkangControls.CustomPanel customPanel14;
        private NamkangControls.CustomPanel inverterSettingPanel1;
        private NamkangControls.CustomPanel customPanel18;
        private NamkangControls.CustomPanel uiInverterLabelsPanel;
        private NamkangControls.CustomPanel uiInverterTextsPanel;
        private NamkangControls.CustomPanel heatZoneSettingsPanel1;
        private NamkangControls.CustomPanel heatZoneSettingsPanel2;
        private System.Windows.Forms.Label label_Setup_TabTemp_Oven;
        private NamkangControls.CustomPanel uiTopHeatZoneLabelsPanel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel uiHeatZoneTextsPanel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label_Setup_TabBlowerFan_Blower;
        private System.Windows.Forms.Label label_Setup_TabBlowerFan_Cooling;
        private NamkangControls.CustomPanel customPanel22;
        private NamkangControls.CustomPanel customPanel23;
        private NamkangControls.CustomPanel customPanel24;
        private System.Windows.Forms.Label label_Setup_TabConveyor_BoardStopTime;
        private NamkangControls.CustomPanel conveyorSpeedSettingPanel1;
        private NamkangControls.CustomPanel customPanel28;
        private System.Windows.Forms.Label label_Setup_TabConveyor_CVS;
        private NamkangControls.CustomPanel uiConveyorSpeedTextsPanel;
        private NamkangControls.CustomPanel conveyorWidthPanel1;
        private NamkangControls.CustomPanel customPanel34;
        private System.Windows.Forms.Label label_Setup_TabConveyor_CVW;
        private NamkangControls.CustomPanel uiConveyorSpeedLabelsPanel;
        private NamkangControls.NTextBox textPcbStopSv;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.Button conveyerTestButton;
        private NamkangControls.CustomPanel customPanel25;
        private NamkangControls.CustomPanel uiN2SettingPanel1;
        private NamkangControls.CustomPanel uiN2SettingPanel2;
        private System.Windows.Forms.Label uiN2SettingTitleLabel;
        private NamkangControls.NTextBox TxtValAir;
        private System.Windows.Forms.RadioButton uiO2ModeOptionRadio;
        private System.Windows.Forms.RadioButton uiN2ModeOptionRadio;
        private System.Windows.Forms.RadioButton RdoPercentUnitOption;
        private System.Windows.Forms.RadioButton RdoPpmUnitOption;
        private NamkangControls.CustomPanel uiSmemaIntervalPanel1;
        private NamkangControls.CustomPanel uiSmemaIntervalPanel2;
        private System.Windows.Forms.Label uiSmemaIntervalTitleLabel;
        private System.Windows.Forms.Label uiSmemaIntervalLabel;
        private NamkangControls.NTextBox TxtSmemaIntervalSec;
        private System.Windows.Forms.Label label_Setup_TabTemp_InputZone;
        private System.Windows.Forms.Label label_Setup_TabTemp_CoolingZone;
        private System.Windows.Forms.Label uiAirUnitOptionLabel;
        private System.Windows.Forms.GroupBox uiAirModeOptionGroup;
        private NamkangControls.CustomPanel uiEmbeddedPsaOptionPanel1;
        private System.Windows.Forms.Label LblO2Level_PSA;
        private System.Windows.Forms.Label label_Setup_TabN2Air_N2FlowRate_O2PPM;
        private System.Windows.Forms.Button uiEmbeddedPsaSettingApplyButton;
        private System.Windows.Forms.Label LblFlow3_PSA;
        private System.Windows.Forms.Label LblFlow2_PSA;
        private System.Windows.Forms.Label LblFlow1_PSA;
        private System.Windows.Forms.Label label_Setup_TabN2Air_N2FlowRate_FlowRat_Cube;
        private System.Windows.Forms.Label label_Setup_TabN2Air_N2FlowRate_FlowRateLiterPerMin;
        private System.Windows.Forms.Label label_Setup_TabN2Air_N2FlowRate_Volt;
        private System.Windows.Forms.Label label_Setup_TabN2Air_N2FlowRate_No;
        private System.Windows.Forms.ComboBox CbbSelectedSetting_BuiltInPSA;
        private NamkangControls.CustomPanel uiEmbeddedPsaOptionPanel2;
        private System.Windows.Forms.CheckBox ChkUsePSASettings;
        private System.Windows.Forms.Label uiEmbeddedPsaSettingTitleLabel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox uiComputedPcbStopTimeText;
        private System.Windows.Forms.Label label9;
        private NamkangControls.NTextBox uiTxt_PcbSize;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox uiTxt_CVS;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TabPage TabBuiltInPSA;
        private NamkangControls.CustomPanel psaPanel1;
        private NamkangControls.CustomPanel uiPsaSettingsPanel1;
        private System.Windows.Forms.Button uiPsaDefaultButton;
        private System.Windows.Forms.GroupBox uiPsaSettingsGroup;
        private System.Windows.Forms.Label uiPsaSwingTimeLabel;
        private NamkangControls.NTextBox TxtBuiltInPSA_SwingTime;
        private System.Windows.Forms.Label uiPsaSwingDelayTimeLabel;
        private NamkangControls.NTextBox TxtBuiltInPSA_VentTime;
        private System.Windows.Forms.Label uiPsaEqTimeLabel;
        private NamkangControls.NTextBox TxtBuiltInPSA_VentDelayTime;
        private System.Windows.Forms.Label uiPsaVentDelayTimeLabel;
        private NamkangControls.NTextBox TxtBuiltInPSA_EqTime;
        private System.Windows.Forms.Label uiPsaVentTimeLabel;
        private NamkangControls.NTextBox TxtBuiltInPSA_SwingDelayTime;
        private System.Windows.Forms.Button uiPsaTestButton;
        private System.Windows.Forms.CheckBox uiPsaEnableCheck;
        private NamkangControls.CustomPanel uiPsaSettingsPanel2;
        private System.Windows.Forms.Label psaSettingsLabel;
        private NamkangControls.CustomPanel uiPsaValveDisplayPanel1;
        private System.Windows.Forms.Label uiPsaEnableCheckLabel2;
        private System.Windows.Forms.Label uiPsaEnableCheckLabel1;
        private Microsoft.VisualBasic.PowerPacks.ShapeContainer shapeContainer1;
        private Microsoft.VisualBasic.PowerPacks.RectangleShape uiPsaEnableCheckGroup;
        private NamkangControls.CustomPanel uiPsaValveDisplayPanel2;
        private System.Windows.Forms.Label psaValveDisplayLabel;
        private System.Windows.Forms.CheckBox uiOnlyCool1On;
        private System.Windows.Forms.Label LblSwingTime_PSA;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TabPage tabPage1;
        private NamkangControls.CustomPanel customPanel15;
        private NamkangControls.CustomPanel customPanel52;
        private System.Windows.Forms.TextBox uiCoolZoneNameText;
        private System.Windows.Forms.TextBox uiBotHeatZoneNameText;
        private System.Windows.Forms.TextBox uiEntryZoneNameText;
        private System.Windows.Forms.TextBox uiTopHeatZoneNameText;
        private System.Windows.Forms.Label label29;
        private NamkangControls.CustomPanel customPanel53;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label35;
        private NamkangControls.CustomPanel uiBotHeatZoneLabelsPanel;
        private System.Windows.Forms.TableLayoutPanel uiPanel_entryLimit1;
        private System.Windows.Forms.Label uiLabel_entryLimit2;
        private System.Windows.Forms.Label uiLabel_entryLimit1;
        private System.Windows.Forms.TableLayoutPanel uiEntryZoneMaxPanel;
        private System.Windows.Forms.TableLayoutPanel uiEntryZoneMinPanel;
        private System.Windows.Forms.TableLayoutPanel uiPanel_coolLimit1;
        private System.Windows.Forms.Label uiLabel_coolLimit2;
        private System.Windows.Forms.Label uiLabel_coolLimit1;
        private System.Windows.Forms.TableLayoutPanel uiCoolZoneMaxTextsPanel;
        private System.Windows.Forms.TableLayoutPanel uiCoolZoneMinTextsPanel;
        private System.Windows.Forms.TableLayoutPanel uiHeatZoneMaxTextsPanel;
        private System.Windows.Forms.TableLayoutPanel uiHeatZoneMinTextsPanel;
        private System.Windows.Forms.GroupBox uiGrp_LoTmpErr;
        private System.Windows.Forms.GroupBox uiGrp_UpTmpErr;
        private System.Windows.Forms.TextBox uiText_heatAllApply;
        private System.Windows.Forms.Button uiButton_heatAllApply;
        private System.Windows.Forms.TextBox uiText_coolAllApply;
        private System.Windows.Forms.Button uiButton_coolAllApply;
        private NamkangControls.CustomPanel acwPanel1;
        private NamkangControls.CustomPanel customPanel16;
        private System.Windows.Forms.Label uiAutoAcwTitle;
        private NamkangControls.CustomPanel uiAutoAcwNamePanel;
        private NamkangControls.CustomPanel uiAutoAcwValuePanel;
        private NamkangControls.CustomPanel pnlExitZone;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label LblExitZoneLcl;
        private System.Windows.Forms.Label LblExitZoneUcl;
        private System.Windows.Forms.TableLayoutPanel PnlExitZoneUcl;
        private System.Windows.Forms.TableLayoutPanel PnlExitZoneLcl;
        private NamkangControls.CustomPanel customPanel8;
        private System.Windows.Forms.Label LblExitZone;
        private NamkangControls.CustomPanel PnlExitZoneName;
        private NamkangControls.CustomPanel PnlExitZoneValue;
        private System.Windows.Forms.TextBox TxtExitZoneName;
        private System.Windows.Forms.Label LblExitZoneName;
        private System.Windows.Forms.TableLayoutPanel tblCvwSvs;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.RadioButton RdoSmemaIntervalSec;
        private System.Windows.Forms.RadioButton RdoSmemaIntervalMm;
        private TsmReference.NumberBox NumSmemaIntervalMm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkCvwApplyAll;
        private System.Windows.Forms.CheckBox uiUseConfirmationMessageForAcw;
        private System.Windows.Forms.CheckBox uiUseConfirmationMessageForCvw;
        private NamkangControls.CustomPanel customPanel2;
        private System.Windows.Forms.TextBox uiN2ModeNameSet;
        private NamkangControls.CustomPanel customPanel1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label labelN2ModeName;
        private System.Windows.Forms.Label uiO2InterlockLabel;
        private NamkangControls.NTextBox TxtValPcbInterlockUL;
        private System.Windows.Forms.Label uiO2InterlockDashLabel;
        private NamkangControls.NTextBox TxtValPcbInterlockLL;
    }
}