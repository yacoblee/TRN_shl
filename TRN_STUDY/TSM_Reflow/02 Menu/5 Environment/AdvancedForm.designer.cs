namespace TSM_Reflow.Environment
{
    partial class AdvancedForm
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
            if (closeTimer != null)
            {
                closeTimer.Dispose();
                closeTimer = null;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdvancedForm));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAccept = new System.Windows.Forms.Button();
            this.tabControl = new System.Windows.Forms.CustomTabControl();
            this.TabControl_Advance_AutoStopTime = new System.Windows.Forms.TabPage();
            this.customPanel1 = new NamkangControls.CustomPanel();
            this.customPanel49 = new NamkangControls.CustomPanel();
            this.label12 = new System.Windows.Forms.Label();
            this.NumStabilizationTime = new System.Windows.Forms.NumericUpDown();
            this.customPanel50 = new NamkangControls.CustomPanel();
            this.LblStabilizationTime = new System.Windows.Forms.Label();
            this.ChkUseStabilizationTime = new System.Windows.Forms.CheckBox();
            this.pnlN2QuickChargeSettings = new NamkangControls.CustomPanel();
            this.customPanel25 = new NamkangControls.CustomPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.checkQuickCharge = new System.Windows.Forms.CheckBox();
            this.pnlN2BlockTimeSettings = new NamkangControls.CustomPanel();
            this.label15 = new System.Windows.Forms.Label();
            this.uiTxtN2BlockTime = new NamkangControls.NTextBox();
            this.customPanel28 = new NamkangControls.CustomPanel();
            this.uiChkUseN2Block = new System.Windows.Forms.CheckBox();
            this.label_Setup_TabN2Air_Info_N2BlockTime = new System.Windows.Forms.Label();
            this.customPanel3 = new NamkangControls.CustomPanel();
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial = new System.Windows.Forms.Button();
            this.combobox_Advance_TabAutoStopTime_Partial_PartialStep = new System.Windows.Forms.ComboBox();
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse = new System.Windows.Forms.CheckBox();
            this.label_Advance_TabAutoStopTime_Partial_PartialStep = new System.Windows.Forms.Label();
            this.label_Advance_TabAutoStopTime_Partial_Partial = new System.Windows.Forms.Label();
            this.customPanel6 = new NamkangControls.CustomPanel();
            this.label_Advance_TabAutoStopTime_Partial = new System.Windows.Forms.Label();
            this.customPanel4 = new NamkangControls.CustomPanel();
            this.textAutoStopTime = new NamkangControls.NTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label_Advance_TabAutoStopTime_Notice = new System.Windows.Forms.Label();
            this.customPanel5 = new NamkangControls.CustomPanel();
            this.label_Advance_TabAutoStopTime_AutoStopTime = new System.Windows.Forms.Label();
            this.TabControl_Advance_ReservStart = new System.Windows.Forms.TabPage();
            this.customPanel7 = new NamkangControls.CustomPanel();
            this.customPanel8 = new NamkangControls.CustomPanel();
            this.textSAT = new System.Windows.Forms.TextBox();
            this.textFRI = new System.Windows.Forms.TextBox();
            this.textTHU = new System.Windows.Forms.TextBox();
            this.textWED = new System.Windows.Forms.TextBox();
            this.textTUE = new System.Windows.Forms.TextBox();
            this.textMON = new System.Windows.Forms.TextBox();
            this.textSUN = new System.Windows.Forms.TextBox();
            this.button_Advance_TabReservStart_Saterday = new System.Windows.Forms.Button();
            this.button_Advance_TabReservStart_Friday = new System.Windows.Forms.Button();
            this.button_Advance_TabReservStart_Thursday = new System.Windows.Forms.Button();
            this.button_Advance_TabReservStart_Wednesday = new System.Windows.Forms.Button();
            this.button_Advance_TabReservStart_Tuesday = new System.Windows.Forms.Button();
            this.button_Advance_TabReservStart_Monday = new System.Windows.Forms.Button();
            this.button_Advance_TabReservStart_Sunday = new System.Windows.Forms.Button();
            this.label_Advance_TabReservStart_DayOfWeek = new System.Windows.Forms.Label();
            this.label_Advance_TabReservStart_Time = new System.Windows.Forms.Label();
            this.label_Advance_TabReservStart_Notice = new System.Windows.Forms.Label();
            this.customPanel9 = new NamkangControls.CustomPanel();
            this.label_Advance_TabReservStart_ReservStart = new System.Windows.Forms.Label();
            this.TabControl_Advance_HeaterStop = new System.Windows.Forms.TabPage();
            this.customPanel10 = new NamkangControls.CustomPanel();
            this.customPanel11 = new NamkangControls.CustomPanel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label_TabHeaterStop_HeaterStopSetting_Notice = new System.Windows.Forms.Label();
            this.label_TabHeaterStop_PcbDropTime = new System.Windows.Forms.Label();
            this.radioPDTOn = new System.Windows.Forms.RadioButton();
            this.label10 = new System.Windows.Forms.Label();
            this.radioPDTOff = new System.Windows.Forms.RadioButton();
            this.textPcbDropTime = new NamkangControls.NTextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label_TabHeaterStop_TempLimitTime = new System.Windows.Forms.Label();
            this.radioTLTOn = new System.Windows.Forms.RadioButton();
            this.label_TabHeaterStop_TempLimitTime_Notice = new System.Windows.Forms.Label();
            this.radioTLTOff = new System.Windows.Forms.RadioButton();
            this.label20 = new System.Windows.Forms.Label();
            this.textTempLimitTime = new NamkangControls.NTextBox();
            this.customPanel12 = new NamkangControls.CustomPanel();
            this.label_TabHeaterStop_HeaterStopSetting = new System.Windows.Forms.Label();
            this.TabControl_Advance_DropOffsetEtc = new System.Windows.Forms.TabPage();
            this.customPanel13 = new NamkangControls.CustomPanel();
            this.customPanel20 = new NamkangControls.CustomPanel();
            this.TxtStandbyDelayCheckTime = new TsmReference.TTextBox();
            this.LblTemperatureStabilizationDelayCheckTime = new System.Windows.Forms.Label();
            this.labelAutoLogout = new System.Windows.Forms.Label();
            this.textAutoLogOut = new NamkangControls.NTextBox();
            this.LblStandbyDelayCheckTimeUnit = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse = new System.Windows.Forms.CheckBox();
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse = new System.Windows.Forms.CheckBox();
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer = new System.Windows.Forms.Label();
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer = new System.Windows.Forms.Label();
            this.customPanel21 = new NamkangControls.CustomPanel();
            this.label_Advance_DropOffsetEtc_OtherSetting = new System.Windows.Forms.Label();
            this.customPanel17 = new NamkangControls.CustomPanel();
            this.txtAcwToleranceValue = new NamkangControls.NTextBox();
            this.uiAcwToleranceUnit = new System.Windows.Forms.Label();
            this.LblAcwTolerance = new System.Windows.Forms.Label();
            this.txtAcwOffsetValue = new NamkangControls.NTextBox();
            this.uiAcwOffsetUnit = new System.Windows.Forms.Label();
            this.LblAcwOffset = new System.Windows.Forms.Label();
            this.txtCvwTolerance = new NamkangControls.NTextBox();
            this.txtCvwOffset = new NamkangControls.NTextBox();
            this.LblCvwTolerance = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.LblCvwOffset = new System.Windows.Forms.Label();
            this.customPanel18 = new NamkangControls.CustomPanel();
            this.LblCvwSettings = new System.Windows.Forms.Label();
            this.customPanel14 = new NamkangControls.CustomPanel();
            this.TxtDistancePerRotation = new NamkangControls.NTextBox();
            this.Label28 = new System.Windows.Forms.Label();
            this.LblDistancePerRotation = new System.Windows.Forms.Label();
            this.TxtConveyorLength = new NamkangControls.NTextBox();
            this.TxtPulsePerRotation = new NamkangControls.NTextBox();
            this.LblPulsePerRotation = new System.Windows.Forms.Label();
            this.Label27 = new System.Windows.Forms.Label();
            this.Label29 = new System.Windows.Forms.Label();
            this.LblConveyorLength = new System.Windows.Forms.Label();
            this.customPanel15 = new NamkangControls.CustomPanel();
            this.label_Advance_DropOffsetEtc_SensorPeriod = new System.Windows.Forms.Label();
            this.TabSmema = new System.Windows.Forms.TabPage();
            this.customPanel29 = new NamkangControls.CustomPanel();
            this.customPanel30 = new NamkangControls.CustomPanel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.LblActiveDurationUnitOfBwdBA0 = new System.Windows.Forms.Label();
            this.LblActiveDurationNameOfBwdBA0 = new System.Windows.Forms.Label();
            this.NumActiveDurationOfBwdBA0 = new System.Windows.Forms.NumericUpDown();
            this.LblActiveDurationNameOfBwdBA1 = new System.Windows.Forms.Label();
            this.LblActiveDurationNameOfBwdBA2 = new System.Windows.Forms.Label();
            this.LblActiveDurationNameOfBwdBA3 = new System.Windows.Forms.Label();
            this.LblActiveDurationUnitOfBwdBA1 = new System.Windows.Forms.Label();
            this.LblActiveDurationUnitOfBwdBA2 = new System.Windows.Forms.Label();
            this.LblActiveDurationUnitOfBwdBA3 = new System.Windows.Forms.Label();
            this.NumActiveDurationOfBwdBA1 = new System.Windows.Forms.NumericUpDown();
            this.NumActiveDurationOfBwdBA2 = new System.Windows.Forms.NumericUpDown();
            this.NumActiveDurationOfBwdBA3 = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.customPanel31 = new NamkangControls.CustomPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.customPanel2 = new NamkangControls.CustomPanel();
            this.labelCalibrationNotice1 = new System.Windows.Forms.Label();
            this.uiLblCalibrationNotice = new System.Windows.Forms.Label();
            this.uiPnlN2Calib = new NamkangControls.CustomPanel();
            this.uiBtnN2CalibStop = new System.Windows.Forms.Button();
            this.uiBtnN2CalibStart = new System.Windows.Forms.Button();
            this.customPanel19 = new NamkangControls.CustomPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.uiPnlTCCalib = new NamkangControls.CustomPanel();
            this.uiBtnTCCalibStop = new System.Windows.Forms.Button();
            this.uiBtnTCCalibStart = new System.Windows.Forms.Button();
            this.customPanel23 = new NamkangControls.CustomPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.tabSleepMode = new System.Windows.Forms.TabPage();
            this.customPanel16 = new NamkangControls.CustomPanel();
            this.customPanel22 = new NamkangControls.CustomPanel();
            this.BtnEditSleep2Recipe = new System.Windows.Forms.Button();
            this.txtSleepLv2Interval = new System.Windows.Forms.MaskedTextBox();
            this.lblSleepLv2Interval = new System.Windows.Forms.Label();
            this.customPanel24 = new NamkangControls.CustomPanel();
            this.lblSleepModeLv2 = new System.Windows.Forms.Label();
            this.chkSleepLv2Enabled = new System.Windows.Forms.CheckBox();
            this.customPanel26 = new NamkangControls.CustomPanel();
            this.BtnEditSleep1Recipe = new System.Windows.Forms.Button();
            this.txtSleepLv1Interval = new System.Windows.Forms.MaskedTextBox();
            this.lblSleepLv1Interval = new System.Windows.Forms.Label();
            this.customPanel27 = new NamkangControls.CustomPanel();
            this.chkSleepLv1Enabled = new System.Windows.Forms.CheckBox();
            this.lblSleepModeLv1 = new System.Windows.Forms.Label();
            this.tabRPMS = new System.Windows.Forms.TabPage();
            this.customPanel32 = new NamkangControls.CustomPanel();
            this.customPanel33 = new NamkangControls.CustomPanel();
            this.RPMS_pnlLcls = new System.Windows.Forms.TableLayoutPanel();
            this.customPanel34 = new NamkangControls.CustomPanel();
            this.RPMS_btnAllApplyLcl = new System.Windows.Forms.Button();
            this.txtAllApplyBmmLcl = new System.Windows.Forms.TextBox();
            this.RPMS_lblLcls = new System.Windows.Forms.Label();
            this.customPanel35 = new NamkangControls.CustomPanel();
            this.RPMS_pnlUcls = new System.Windows.Forms.TableLayoutPanel();
            this.customPanel36 = new NamkangControls.CustomPanel();
            this.RPMS_btnAllApplyUcl = new System.Windows.Forms.Button();
            this.txtAllApplyBmmUcl = new System.Windows.Forms.TextBox();
            this.RPMS_lblUcls = new System.Windows.Forms.Label();
            this.customPanel37 = new NamkangControls.CustomPanel();
            this.RPMS_pnlSets = new System.Windows.Forms.TableLayoutPanel();
            this.customPanel38 = new NamkangControls.CustomPanel();
            this.RPMS_ChkUseBot = new System.Windows.Forms.CheckBox();
            this.RPMS_chkHideValues = new System.Windows.Forms.CheckBox();
            this.RPMS_chkEnableCoolMotors = new System.Windows.Forms.CheckBox();
            this.RPMS_chkHideUI = new System.Windows.Forms.CheckBox();
            this.RPMS_lblSets = new System.Windows.Forms.Label();
            this.tabHoMonitor = new System.Windows.Forms.TabPage();
            this.customPanel39 = new NamkangControls.CustomPanel();
            this.customPanel44 = new NamkangControls.CustomPanel();
            this.HO_chkHideUI = new System.Windows.Forms.CheckBox();
            this.customPanel45 = new NamkangControls.CustomPanel();
            this.HO_lblOption = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.TabControl_Advance_AutoStopTime.SuspendLayout();
            this.customPanel1.SuspendLayout();
            this.customPanel49.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumStabilizationTime)).BeginInit();
            this.customPanel50.SuspendLayout();
            this.pnlN2QuickChargeSettings.SuspendLayout();
            this.customPanel25.SuspendLayout();
            this.pnlN2BlockTimeSettings.SuspendLayout();
            this.customPanel28.SuspendLayout();
            this.customPanel3.SuspendLayout();
            this.customPanel6.SuspendLayout();
            this.customPanel4.SuspendLayout();
            this.customPanel5.SuspendLayout();
            this.TabControl_Advance_ReservStart.SuspendLayout();
            this.customPanel7.SuspendLayout();
            this.customPanel8.SuspendLayout();
            this.customPanel9.SuspendLayout();
            this.TabControl_Advance_HeaterStop.SuspendLayout();
            this.customPanel10.SuspendLayout();
            this.customPanel11.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.customPanel12.SuspendLayout();
            this.TabControl_Advance_DropOffsetEtc.SuspendLayout();
            this.customPanel13.SuspendLayout();
            this.customPanel20.SuspendLayout();
            this.customPanel21.SuspendLayout();
            this.customPanel17.SuspendLayout();
            this.customPanel18.SuspendLayout();
            this.customPanel14.SuspendLayout();
            this.customPanel15.SuspendLayout();
            this.TabSmema.SuspendLayout();
            this.customPanel29.SuspendLayout();
            this.customPanel30.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumActiveDurationOfBwdBA0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumActiveDurationOfBwdBA1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumActiveDurationOfBwdBA2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumActiveDurationOfBwdBA3)).BeginInit();
            this.customPanel31.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.customPanel2.SuspendLayout();
            this.uiPnlN2Calib.SuspendLayout();
            this.customPanel19.SuspendLayout();
            this.uiPnlTCCalib.SuspendLayout();
            this.customPanel23.SuspendLayout();
            this.tabSleepMode.SuspendLayout();
            this.customPanel16.SuspendLayout();
            this.customPanel22.SuspendLayout();
            this.customPanel24.SuspendLayout();
            this.customPanel26.SuspendLayout();
            this.customPanel27.SuspendLayout();
            this.tabRPMS.SuspendLayout();
            this.customPanel32.SuspendLayout();
            this.customPanel33.SuspendLayout();
            this.customPanel34.SuspendLayout();
            this.customPanel35.SuspendLayout();
            this.customPanel36.SuspendLayout();
            this.customPanel37.SuspendLayout();
            this.customPanel38.SuspendLayout();
            this.tabHoMonitor.SuspendLayout();
            this.customPanel39.SuspendLayout();
            this.customPanel44.SuspendLayout();
            this.customPanel45.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.Location = new System.Drawing.Point(758, 411);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(139, 39);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "취 소";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnAccept
            // 
            this.btnAccept.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAccept.Location = new System.Drawing.Point(613, 411);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(139, 39);
            this.btnAccept.TabIndex = 4;
            this.btnAccept.Text = "적 용";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.BtnAccept_Click);
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.TabControl_Advance_AutoStopTime);
            this.tabControl.Controls.Add(this.TabControl_Advance_ReservStart);
            this.tabControl.Controls.Add(this.TabControl_Advance_HeaterStop);
            this.tabControl.Controls.Add(this.TabControl_Advance_DropOffsetEtc);
            this.tabControl.Controls.Add(this.TabSmema);
            this.tabControl.Controls.Add(this.tabPage1);
            this.tabControl.Controls.Add(this.tabSleepMode);
            this.tabControl.Controls.Add(this.tabRPMS);
            this.tabControl.Controls.Add(this.tabHoMonitor);
            this.tabControl.DisplayStyle = System.Windows.Forms.TabStyle.Angled;
            // 
            // 
            // 
            this.tabControl.DisplayStyleProvider.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.tabControl.DisplayStyleProvider.BorderColorHot = System.Drawing.SystemColors.ControlDark;
            this.tabControl.DisplayStyleProvider.BorderColorSelected = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(157)))), ((int)(((byte)(185)))));
            this.tabControl.DisplayStyleProvider.CloserColor = System.Drawing.Color.DarkGray;
            this.tabControl.DisplayStyleProvider.FocusTrack = false;
            this.tabControl.DisplayStyleProvider.HotTrack = true;
            this.tabControl.DisplayStyleProvider.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.tabControl.DisplayStyleProvider.Opacity = 1F;
            this.tabControl.DisplayStyleProvider.Overlap = 7;
            this.tabControl.DisplayStyleProvider.Padding = new System.Drawing.Point(10, 3);
            this.tabControl.DisplayStyleProvider.Radius = 10;
            this.tabControl.DisplayStyleProvider.ShowTabCloser = false;
            this.tabControl.DisplayStyleProvider.TextColor = System.Drawing.SystemColors.ControlText;
            this.tabControl.DisplayStyleProvider.TextColorDisabled = System.Drawing.SystemColors.ControlDark;
            this.tabControl.DisplayStyleProvider.TextColorSelected = System.Drawing.SystemColors.ControlText;
            this.tabControl.HotTrack = true;
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(889, 390);
            this.tabControl.TabIndex = 0;
            // 
            // TabControl_Advance_AutoStopTime
            // 
            this.TabControl_Advance_AutoStopTime.Controls.Add(this.customPanel1);
            this.TabControl_Advance_AutoStopTime.Location = new System.Drawing.Point(4, 29);
            this.TabControl_Advance_AutoStopTime.Name = "TabControl_Advance_AutoStopTime";
            this.TabControl_Advance_AutoStopTime.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_Advance_AutoStopTime.Size = new System.Drawing.Size(881, 357);
            this.TabControl_Advance_AutoStopTime.TabIndex = 0;
            this.TabControl_Advance_AutoStopTime.Text = "자동 정지 시간 / 순차 가동";
            this.TabControl_Advance_AutoStopTime.UseVisualStyleBackColor = true;
            // 
            // customPanel1
            // 
            this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel1.Controls.Add(this.customPanel49);
            this.customPanel1.Controls.Add(this.pnlN2QuickChargeSettings);
            this.customPanel1.Controls.Add(this.pnlN2BlockTimeSettings);
            this.customPanel1.Controls.Add(this.customPanel3);
            this.customPanel1.Controls.Add(this.customPanel4);
            this.customPanel1.Curvature = 1;
            this.customPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel1.Location = new System.Drawing.Point(3, 3);
            this.customPanel1.Name = "customPanel1";
            this.customPanel1.Size = new System.Drawing.Size(875, 351);
            this.customPanel1.TabIndex = 2;
            this.customPanel1.UseLabel = false;
            // 
            // customPanel49
            // 
            this.customPanel49.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel49.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel49.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel49.Controls.Add(this.label12);
            this.customPanel49.Controls.Add(this.NumStabilizationTime);
            this.customPanel49.Controls.Add(this.customPanel50);
            this.customPanel49.Curvature = 1;
            this.customPanel49.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel49.Location = new System.Drawing.Point(421, 241);
            this.customPanel49.Name = "customPanel49";
            this.customPanel49.Size = new System.Drawing.Size(230, 88);
            this.customPanel49.TabIndex = 14;
            this.customPanel49.UseLabel = false;
            this.customPanel49.Visible = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.ForeColor = System.Drawing.Color.SteelBlue;
            this.label12.Location = new System.Drawing.Point(138, 52);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(36, 17);
            this.label12.TabIndex = 14;
            this.label12.Text = "min";
            // 
            // NumStabilizationTime
            // 
            this.NumStabilizationTime.Location = new System.Drawing.Point(67, 47);
            this.NumStabilizationTime.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.NumStabilizationTime.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumStabilizationTime.Name = "NumStabilizationTime";
            this.NumStabilizationTime.Size = new System.Drawing.Size(65, 28);
            this.NumStabilizationTime.TabIndex = 3;
            this.NumStabilizationTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NumStabilizationTime.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // customPanel50
            // 
            this.customPanel50.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel50.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel50.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel50.Controls.Add(this.LblStabilizationTime);
            this.customPanel50.Controls.Add(this.ChkUseStabilizationTime);
            this.customPanel50.Curvature = 1;
            this.customPanel50.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel50.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel50.Location = new System.Drawing.Point(0, 0);
            this.customPanel50.Name = "customPanel50";
            this.customPanel50.Size = new System.Drawing.Size(230, 28);
            this.customPanel50.TabIndex = 0;
            this.customPanel50.UseLabel = false;
            // 
            // LblStabilizationTime
            // 
            this.LblStabilizationTime.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblStabilizationTime.Location = new System.Drawing.Point(12, 3);
            this.LblStabilizationTime.Name = "LblStabilizationTime";
            this.LblStabilizationTime.Size = new System.Drawing.Size(138, 22);
            this.LblStabilizationTime.TabIndex = 0;
            this.LblStabilizationTime.Text = "안정화 시간";
            this.LblStabilizationTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ChkUseStabilizationTime
            // 
            this.ChkUseStabilizationTime.AutoSize = true;
            this.ChkUseStabilizationTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ChkUseStabilizationTime.Location = new System.Drawing.Point(177, 6);
            this.ChkUseStabilizationTime.Name = "ChkUseStabilizationTime";
            this.ChkUseStabilizationTime.Size = new System.Drawing.Size(74, 29);
            this.ChkUseStabilizationTime.TabIndex = 2;
            this.ChkUseStabilizationTime.Text = "사용";
            this.ChkUseStabilizationTime.UseVisualStyleBackColor = true;
            this.ChkUseStabilizationTime.Click += new System.EventHandler(this.ChkUseStabilizationTime_Click);
            // 
            // pnlN2QuickChargeSettings
            // 
            this.pnlN2QuickChargeSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlN2QuickChargeSettings.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlN2QuickChargeSettings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlN2QuickChargeSettings.Controls.Add(this.customPanel25);
            this.pnlN2QuickChargeSettings.Controls.Add(this.checkQuickCharge);
            this.pnlN2QuickChargeSettings.Curvature = 1;
            this.pnlN2QuickChargeSettings.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlN2QuickChargeSettings.Location = new System.Drawing.Point(657, 241);
            this.pnlN2QuickChargeSettings.Name = "pnlN2QuickChargeSettings";
            this.pnlN2QuickChargeSettings.Size = new System.Drawing.Size(122, 88);
            this.pnlN2QuickChargeSettings.TabIndex = 13;
            this.pnlN2QuickChargeSettings.UseLabel = false;
            // 
            // customPanel25
            // 
            this.customPanel25.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel25.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel25.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel25.Controls.Add(this.label7);
            this.customPanel25.Curvature = 1;
            this.customPanel25.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel25.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel25.Location = new System.Drawing.Point(0, 0);
            this.customPanel25.Name = "customPanel25";
            this.customPanel25.Size = new System.Drawing.Size(122, 28);
            this.customPanel25.TabIndex = 0;
            this.customPanel25.UseLabel = false;
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label7.Location = new System.Drawing.Point(12, 3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 22);
            this.label7.TabIndex = 14;
            this.label7.Text = "질소 퀵차지";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkQuickCharge
            // 
            this.checkQuickCharge.AutoSize = true;
            this.checkQuickCharge.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkQuickCharge.Location = new System.Drawing.Point(34, 48);
            this.checkQuickCharge.Name = "checkQuickCharge";
            this.checkQuickCharge.Size = new System.Drawing.Size(74, 29);
            this.checkQuickCharge.TabIndex = 1;
            this.checkQuickCharge.Text = "사용";
            this.checkQuickCharge.UseVisualStyleBackColor = true;
            // 
            // pnlN2BlockTimeSettings
            // 
            this.pnlN2BlockTimeSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlN2BlockTimeSettings.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlN2BlockTimeSettings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlN2BlockTimeSettings.Controls.Add(this.label15);
            this.pnlN2BlockTimeSettings.Controls.Add(this.uiTxtN2BlockTime);
            this.pnlN2BlockTimeSettings.Controls.Add(this.customPanel28);
            this.pnlN2BlockTimeSettings.Curvature = 1;
            this.pnlN2BlockTimeSettings.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlN2BlockTimeSettings.Location = new System.Drawing.Point(421, 147);
            this.pnlN2BlockTimeSettings.Name = "pnlN2BlockTimeSettings";
            this.pnlN2BlockTimeSettings.Size = new System.Drawing.Size(358, 88);
            this.pnlN2BlockTimeSettings.TabIndex = 13;
            this.pnlN2BlockTimeSettings.UseLabel = false;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label15.ForeColor = System.Drawing.Color.SteelBlue;
            this.label15.Location = new System.Drawing.Point(245, 50);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(36, 17);
            this.label15.TabIndex = 13;
            this.label15.Text = "min";
            // 
            // uiTxtN2BlockTime
            // 
            this.uiTxtN2BlockTime.HasError = false;
            this.uiTxtN2BlockTime.ID = 0;
            this.uiTxtN2BlockTime.Location = new System.Drawing.Point(139, 44);
            this.uiTxtN2BlockTime.Name = "uiTxtN2BlockTime";
            this.uiTxtN2BlockTime.SetDecimalPlace = 1;
            this.uiTxtN2BlockTime.SetFloat = false;
            this.uiTxtN2BlockTime.SetMax = 0D;
            this.uiTxtN2BlockTime.SetMin = 0D;
            this.uiTxtN2BlockTime.SetMinus = false;
            this.uiTxtN2BlockTime.Size = new System.Drawing.Size(100, 28);
            this.uiTxtN2BlockTime.TabIndex = 12;
            this.uiTxtN2BlockTime.Text = "0";
            this.uiTxtN2BlockTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // customPanel28
            // 
            this.customPanel28.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel28.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel28.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel28.Controls.Add(this.uiChkUseN2Block);
            this.customPanel28.Controls.Add(this.label_Setup_TabN2Air_Info_N2BlockTime);
            this.customPanel28.Curvature = 1;
            this.customPanel28.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel28.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel28.Location = new System.Drawing.Point(0, 0);
            this.customPanel28.Name = "customPanel28";
            this.customPanel28.Size = new System.Drawing.Size(358, 28);
            this.customPanel28.TabIndex = 0;
            this.customPanel28.UseLabel = false;
            // 
            // uiChkUseN2Block
            // 
            this.uiChkUseN2Block.AutoSize = true;
            this.uiChkUseN2Block.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiChkUseN2Block.Location = new System.Drawing.Point(305, 5);
            this.uiChkUseN2Block.Name = "uiChkUseN2Block";
            this.uiChkUseN2Block.Size = new System.Drawing.Size(74, 29);
            this.uiChkUseN2Block.TabIndex = 2;
            this.uiChkUseN2Block.Text = "사용";
            this.uiChkUseN2Block.UseVisualStyleBackColor = true;
            this.uiChkUseN2Block.Click += new System.EventHandler(this.uiChkUseN2Block_Click);
            // 
            // label_Setup_TabN2Air_Info_N2BlockTime
            // 
            this.label_Setup_TabN2Air_Info_N2BlockTime.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Setup_TabN2Air_Info_N2BlockTime.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label_Setup_TabN2Air_Info_N2BlockTime.Location = new System.Drawing.Point(12, 3);
            this.label_Setup_TabN2Air_Info_N2BlockTime.Name = "label_Setup_TabN2Air_Info_N2BlockTime";
            this.label_Setup_TabN2Air_Info_N2BlockTime.Size = new System.Drawing.Size(319, 22);
            this.label_Setup_TabN2Air_Info_N2BlockTime.TabIndex = 14;
            this.label_Setup_TabN2Air_Info_N2BlockTime.Text = "질소 차단 시간";
            this.label_Setup_TabN2Air_Info_N2BlockTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // customPanel3
            // 
            this.customPanel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel3.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel3.Controls.Add(this.button_Advance_TabAutoStopTime_Partial_ChangePartial);
            this.customPanel3.Controls.Add(this.combobox_Advance_TabAutoStopTime_Partial_PartialStep);
            this.customPanel3.Controls.Add(this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse);
            this.customPanel3.Controls.Add(this.label_Advance_TabAutoStopTime_Partial_PartialStep);
            this.customPanel3.Controls.Add(this.label_Advance_TabAutoStopTime_Partial_Partial);
            this.customPanel3.Controls.Add(this.customPanel6);
            this.customPanel3.Curvature = 1;
            this.customPanel3.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel3.Location = new System.Drawing.Point(96, 147);
            this.customPanel3.Name = "customPanel3";
            this.customPanel3.Size = new System.Drawing.Size(319, 182);
            this.customPanel3.TabIndex = 12;
            this.customPanel3.UseLabel = false;
            // 
            // button_Advance_TabAutoStopTime_Partial_ChangePartial
            // 
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.Location = new System.Drawing.Point(172, 113);
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.Name = "button_Advance_TabAutoStopTime_Partial_ChangePartial";
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.Size = new System.Drawing.Size(115, 57);
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.TabIndex = 3;
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.Text = "순차 가동 변경";
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.UseVisualStyleBackColor = true;
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.Visible = false;
            this.button_Advance_TabAutoStopTime_Partial_ChangePartial.Click += new System.EventHandler(this.btnHeaterStep_Click);
            // 
            // combobox_Advance_TabAutoStopTime_Partial_PartialStep
            // 
            this.combobox_Advance_TabAutoStopTime_Partial_PartialStep.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combobox_Advance_TabAutoStopTime_Partial_PartialStep.FormattingEnabled = true;
            this.combobox_Advance_TabAutoStopTime_Partial_PartialStep.Items.AddRange(new object[] {
            "2Step",
            "3Step"});
            this.combobox_Advance_TabAutoStopTime_Partial_PartialStep.Location = new System.Drawing.Point(172, 76);
            this.combobox_Advance_TabAutoStopTime_Partial_PartialStep.Name = "combobox_Advance_TabAutoStopTime_Partial_PartialStep";
            this.combobox_Advance_TabAutoStopTime_Partial_PartialStep.Size = new System.Drawing.Size(120, 26);
            this.combobox_Advance_TabAutoStopTime_Partial_PartialStep.TabIndex = 2;
            // 
            // checkbox_Advance_TabAutoStopTime_Partial_PartialUse
            // 
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.AutoSize = true;
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Location = new System.Drawing.Point(172, 44);
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Name = "checkbox_Advance_TabAutoStopTime_Partial_PartialUse";
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Size = new System.Drawing.Size(74, 29);
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.TabIndex = 1;
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.Text = "사용";
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.UseVisualStyleBackColor = true;
            this.checkbox_Advance_TabAutoStopTime_Partial_PartialUse.CheckedChanged += new System.EventHandler(this.checkPartial_CheckedChanged);
            // 
            // label_Advance_TabAutoStopTime_Partial_PartialStep
            // 
            this.label_Advance_TabAutoStopTime_Partial_PartialStep.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabAutoStopTime_Partial_PartialStep.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Advance_TabAutoStopTime_Partial_PartialStep.Location = new System.Drawing.Point(23, 80);
            this.label_Advance_TabAutoStopTime_Partial_PartialStep.Name = "label_Advance_TabAutoStopTime_Partial_PartialStep";
            this.label_Advance_TabAutoStopTime_Partial_PartialStep.Size = new System.Drawing.Size(143, 10);
            this.label_Advance_TabAutoStopTime_Partial_PartialStep.TabIndex = 0;
            this.label_Advance_TabAutoStopTime_Partial_PartialStep.Text = "기동 단계 선택";
            this.label_Advance_TabAutoStopTime_Partial_PartialStep.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_Advance_TabAutoStopTime_Partial_Partial
            // 
            this.label_Advance_TabAutoStopTime_Partial_Partial.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabAutoStopTime_Partial_Partial.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Advance_TabAutoStopTime_Partial_Partial.Location = new System.Drawing.Point(23, 46);
            this.label_Advance_TabAutoStopTime_Partial_Partial.Name = "label_Advance_TabAutoStopTime_Partial_Partial";
            this.label_Advance_TabAutoStopTime_Partial_Partial.Size = new System.Drawing.Size(143, 10);
            this.label_Advance_TabAutoStopTime_Partial_Partial.TabIndex = 0;
            this.label_Advance_TabAutoStopTime_Partial_Partial.Text = "순차 가동";
            this.label_Advance_TabAutoStopTime_Partial_Partial.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel6
            // 
            this.customPanel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel6.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel6.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel6.Controls.Add(this.label_Advance_TabAutoStopTime_Partial);
            this.customPanel6.Curvature = 1;
            this.customPanel6.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel6.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel6.Location = new System.Drawing.Point(0, 0);
            this.customPanel6.Name = "customPanel6";
            this.customPanel6.Size = new System.Drawing.Size(319, 28);
            this.customPanel6.TabIndex = 0;
            this.customPanel6.UseLabel = false;
            // 
            // label_Advance_TabAutoStopTime_Partial
            // 
            this.label_Advance_TabAutoStopTime_Partial.AutoSize = true;
            this.label_Advance_TabAutoStopTime_Partial.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabAutoStopTime_Partial.Location = new System.Drawing.Point(12, 9);
            this.label_Advance_TabAutoStopTime_Partial.Name = "label_Advance_TabAutoStopTime_Partial";
            this.label_Advance_TabAutoStopTime_Partial.Size = new System.Drawing.Size(86, 17);
            this.label_Advance_TabAutoStopTime_Partial.TabIndex = 0;
            this.label_Advance_TabAutoStopTime_Partial.Text = "순차 가동";
            // 
            // customPanel4
            // 
            this.customPanel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel4.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel4.Controls.Add(this.textAutoStopTime);
            this.customPanel4.Controls.Add(this.label2);
            this.customPanel4.Controls.Add(this.label_Advance_TabAutoStopTime_Notice);
            this.customPanel4.Controls.Add(this.customPanel5);
            this.customPanel4.Curvature = 1;
            this.customPanel4.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel4.Location = new System.Drawing.Point(96, 8);
            this.customPanel4.Name = "customPanel4";
            this.customPanel4.Size = new System.Drawing.Size(683, 133);
            this.customPanel4.TabIndex = 11;
            this.customPanel4.UseLabel = false;
            // 
            // textAutoStopTime
            // 
            this.textAutoStopTime.BackColor = System.Drawing.Color.Pink;
            this.textAutoStopTime.HasError = true;
            this.textAutoStopTime.ID = 0;
            this.textAutoStopTime.Location = new System.Drawing.Point(476, 100);
            this.textAutoStopTime.Name = "textAutoStopTime";
            this.textAutoStopTime.SetDecimalPlace = 1;
            this.textAutoStopTime.SetFloat = false;
            this.textAutoStopTime.SetMax = 10000D;
            this.textAutoStopTime.SetMin = 20D;
            this.textAutoStopTime.SetMinus = false;
            this.textAutoStopTime.Size = new System.Drawing.Size(100, 28);
            this.textAutoStopTime.TabIndex = 4;
            this.textAutoStopTime.Text = "0";
            this.textAutoStopTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.textAutoStopTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Text_KeyUp);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.SteelBlue;
            this.label2.Location = new System.Drawing.Point(582, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "min";
            // 
            // label_Advance_TabAutoStopTime_Notice
            // 
            this.label_Advance_TabAutoStopTime_Notice.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabAutoStopTime_Notice.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Advance_TabAutoStopTime_Notice.Location = new System.Drawing.Point(15, 39);
            this.label_Advance_TabAutoStopTime_Notice.Name = "label_Advance_TabAutoStopTime_Notice";
            this.label_Advance_TabAutoStopTime_Notice.Size = new System.Drawing.Size(665, 46);
            this.label_Advance_TabAutoStopTime_Notice.TabIndex = 1;
            this.label_Advance_TabAutoStopTime_Notice.Text = "* 자동 정지 모드 시 설정 시간 경과 응용 프로그램이 자동 정지 합니다.";
            this.label_Advance_TabAutoStopTime_Notice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // customPanel5
            // 
            this.customPanel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel5.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel5.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel5.Controls.Add(this.label_Advance_TabAutoStopTime_AutoStopTime);
            this.customPanel5.Curvature = 1;
            this.customPanel5.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel5.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel5.Location = new System.Drawing.Point(0, 0);
            this.customPanel5.Name = "customPanel5";
            this.customPanel5.Size = new System.Drawing.Size(683, 28);
            this.customPanel5.TabIndex = 0;
            this.customPanel5.UseLabel = false;
            // 
            // label_Advance_TabAutoStopTime_AutoStopTime
            // 
            this.label_Advance_TabAutoStopTime_AutoStopTime.AutoSize = true;
            this.label_Advance_TabAutoStopTime_AutoStopTime.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabAutoStopTime_AutoStopTime.Location = new System.Drawing.Point(12, 9);
            this.label_Advance_TabAutoStopTime_AutoStopTime.Name = "label_Advance_TabAutoStopTime_AutoStopTime";
            this.label_Advance_TabAutoStopTime_AutoStopTime.Size = new System.Drawing.Size(128, 17);
            this.label_Advance_TabAutoStopTime_AutoStopTime.TabIndex = 0;
            this.label_Advance_TabAutoStopTime_AutoStopTime.Text = "자동 정지 시간";
            // 
            // TabControl_Advance_ReservStart
            // 
            this.TabControl_Advance_ReservStart.Controls.Add(this.customPanel7);
            this.TabControl_Advance_ReservStart.Location = new System.Drawing.Point(4, 29);
            this.TabControl_Advance_ReservStart.Name = "TabControl_Advance_ReservStart";
            this.TabControl_Advance_ReservStart.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_Advance_ReservStart.Size = new System.Drawing.Size(881, 357);
            this.TabControl_Advance_ReservStart.TabIndex = 2;
            this.TabControl_Advance_ReservStart.Text = "예약 기동";
            this.TabControl_Advance_ReservStart.UseVisualStyleBackColor = true;
            // 
            // customPanel7
            // 
            this.customPanel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel7.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel7.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel7.Controls.Add(this.customPanel8);
            this.customPanel7.Curvature = 1;
            this.customPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel7.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel7.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel7.Location = new System.Drawing.Point(3, 3);
            this.customPanel7.Name = "customPanel7";
            this.customPanel7.Size = new System.Drawing.Size(875, 351);
            this.customPanel7.TabIndex = 4;
            this.customPanel7.UseLabel = false;
            // 
            // customPanel8
            // 
            this.customPanel8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel8.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel8.Controls.Add(this.textSAT);
            this.customPanel8.Controls.Add(this.textFRI);
            this.customPanel8.Controls.Add(this.textTHU);
            this.customPanel8.Controls.Add(this.textWED);
            this.customPanel8.Controls.Add(this.textTUE);
            this.customPanel8.Controls.Add(this.textMON);
            this.customPanel8.Controls.Add(this.textSUN);
            this.customPanel8.Controls.Add(this.button_Advance_TabReservStart_Saterday);
            this.customPanel8.Controls.Add(this.button_Advance_TabReservStart_Friday);
            this.customPanel8.Controls.Add(this.button_Advance_TabReservStart_Thursday);
            this.customPanel8.Controls.Add(this.button_Advance_TabReservStart_Wednesday);
            this.customPanel8.Controls.Add(this.button_Advance_TabReservStart_Tuesday);
            this.customPanel8.Controls.Add(this.button_Advance_TabReservStart_Monday);
            this.customPanel8.Controls.Add(this.button_Advance_TabReservStart_Sunday);
            this.customPanel8.Controls.Add(this.label_Advance_TabReservStart_DayOfWeek);
            this.customPanel8.Controls.Add(this.label_Advance_TabReservStart_Time);
            this.customPanel8.Controls.Add(this.label_Advance_TabReservStart_Notice);
            this.customPanel8.Controls.Add(this.customPanel9);
            this.customPanel8.Curvature = 1;
            this.customPanel8.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel8.Location = new System.Drawing.Point(127, 9);
            this.customPanel8.Name = "customPanel8";
            this.customPanel8.Size = new System.Drawing.Size(621, 320);
            this.customPanel8.TabIndex = 11;
            this.customPanel8.UseLabel = false;
            // 
            // textSAT
            // 
            this.textSAT.Location = new System.Drawing.Point(360, 239);
            this.textSAT.Name = "textSAT";
            this.textSAT.Size = new System.Drawing.Size(75, 28);
            this.textSAT.TabIndex = 13;
            this.textSAT.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textSAT.Leave += new System.EventHandler(this.FocusLost);
            // 
            // textFRI
            // 
            this.textFRI.Location = new System.Drawing.Point(360, 210);
            this.textFRI.Name = "textFRI";
            this.textFRI.Size = new System.Drawing.Size(75, 28);
            this.textFRI.TabIndex = 14;
            this.textFRI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textFRI.Leave += new System.EventHandler(this.FocusLost);
            // 
            // textTHU
            // 
            this.textTHU.Location = new System.Drawing.Point(360, 181);
            this.textTHU.Name = "textTHU";
            this.textTHU.Size = new System.Drawing.Size(75, 28);
            this.textTHU.TabIndex = 15;
            this.textTHU.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textTHU.Leave += new System.EventHandler(this.FocusLost);
            // 
            // textWED
            // 
            this.textWED.Location = new System.Drawing.Point(360, 152);
            this.textWED.Name = "textWED";
            this.textWED.Size = new System.Drawing.Size(75, 28);
            this.textWED.TabIndex = 12;
            this.textWED.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textWED.Leave += new System.EventHandler(this.FocusLost);
            // 
            // textTUE
            // 
            this.textTUE.Location = new System.Drawing.Point(360, 123);
            this.textTUE.Name = "textTUE";
            this.textTUE.Size = new System.Drawing.Size(75, 28);
            this.textTUE.TabIndex = 9;
            this.textTUE.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textTUE.Leave += new System.EventHandler(this.FocusLost);
            // 
            // textMON
            // 
            this.textMON.Location = new System.Drawing.Point(360, 94);
            this.textMON.Name = "textMON";
            this.textMON.Size = new System.Drawing.Size(75, 28);
            this.textMON.TabIndex = 10;
            this.textMON.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textMON.Leave += new System.EventHandler(this.FocusLost);
            // 
            // textSUN
            // 
            this.textSUN.Location = new System.Drawing.Point(360, 65);
            this.textSUN.Name = "textSUN";
            this.textSUN.Size = new System.Drawing.Size(75, 28);
            this.textSUN.TabIndex = 11;
            this.textSUN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.textSUN.Leave += new System.EventHandler(this.FocusLost);
            // 
            // button_Advance_TabReservStart_Saterday
            // 
            this.button_Advance_TabReservStart_Saterday.BackColor = System.Drawing.Color.Green;
            this.button_Advance_TabReservStart_Saterday.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_Advance_TabReservStart_Saterday.Location = new System.Drawing.Point(186, 238);
            this.button_Advance_TabReservStart_Saterday.Name = "button_Advance_TabReservStart_Saterday";
            this.button_Advance_TabReservStart_Saterday.Size = new System.Drawing.Size(156, 23);
            this.button_Advance_TabReservStart_Saterday.TabIndex = 6;
            this.button_Advance_TabReservStart_Saterday.Text = "SAT";
            this.button_Advance_TabReservStart_Saterday.UseVisualStyleBackColor = false;
            this.button_Advance_TabReservStart_Saterday.Click += new System.EventHandler(this.uiBtn_SaturdayOn_Click);
            // 
            // button_Advance_TabReservStart_Friday
            // 
            this.button_Advance_TabReservStart_Friday.BackColor = System.Drawing.Color.Green;
            this.button_Advance_TabReservStart_Friday.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_Advance_TabReservStart_Friday.Location = new System.Drawing.Point(186, 209);
            this.button_Advance_TabReservStart_Friday.Name = "button_Advance_TabReservStart_Friday";
            this.button_Advance_TabReservStart_Friday.Size = new System.Drawing.Size(156, 23);
            this.button_Advance_TabReservStart_Friday.TabIndex = 7;
            this.button_Advance_TabReservStart_Friday.Text = "FRI";
            this.button_Advance_TabReservStart_Friday.UseVisualStyleBackColor = false;
            this.button_Advance_TabReservStart_Friday.Click += new System.EventHandler(this.uiBtn_FridayOn_Click);
            // 
            // button_Advance_TabReservStart_Thursday
            // 
            this.button_Advance_TabReservStart_Thursday.BackColor = System.Drawing.Color.Green;
            this.button_Advance_TabReservStart_Thursday.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_Advance_TabReservStart_Thursday.Location = new System.Drawing.Point(186, 180);
            this.button_Advance_TabReservStart_Thursday.Name = "button_Advance_TabReservStart_Thursday";
            this.button_Advance_TabReservStart_Thursday.Size = new System.Drawing.Size(156, 23);
            this.button_Advance_TabReservStart_Thursday.TabIndex = 8;
            this.button_Advance_TabReservStart_Thursday.Text = "THU";
            this.button_Advance_TabReservStart_Thursday.UseVisualStyleBackColor = false;
            this.button_Advance_TabReservStart_Thursday.Click += new System.EventHandler(this.uiBtn_ThursdayOn_Click);
            // 
            // button_Advance_TabReservStart_Wednesday
            // 
            this.button_Advance_TabReservStart_Wednesday.BackColor = System.Drawing.Color.Green;
            this.button_Advance_TabReservStart_Wednesday.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_Advance_TabReservStart_Wednesday.Location = new System.Drawing.Point(186, 151);
            this.button_Advance_TabReservStart_Wednesday.Name = "button_Advance_TabReservStart_Wednesday";
            this.button_Advance_TabReservStart_Wednesday.Size = new System.Drawing.Size(156, 23);
            this.button_Advance_TabReservStart_Wednesday.TabIndex = 5;
            this.button_Advance_TabReservStart_Wednesday.Text = "WED";
            this.button_Advance_TabReservStart_Wednesday.UseVisualStyleBackColor = false;
            this.button_Advance_TabReservStart_Wednesday.Click += new System.EventHandler(this.uiBtn_WednesdayOn_Click);
            // 
            // button_Advance_TabReservStart_Tuesday
            // 
            this.button_Advance_TabReservStart_Tuesday.BackColor = System.Drawing.Color.Green;
            this.button_Advance_TabReservStart_Tuesday.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_Advance_TabReservStart_Tuesday.Location = new System.Drawing.Point(186, 122);
            this.button_Advance_TabReservStart_Tuesday.Name = "button_Advance_TabReservStart_Tuesday";
            this.button_Advance_TabReservStart_Tuesday.Size = new System.Drawing.Size(156, 23);
            this.button_Advance_TabReservStart_Tuesday.TabIndex = 2;
            this.button_Advance_TabReservStart_Tuesday.Text = "TUE";
            this.button_Advance_TabReservStart_Tuesday.UseVisualStyleBackColor = false;
            this.button_Advance_TabReservStart_Tuesday.Click += new System.EventHandler(this.uiBtn_TuesdayOn_Click);
            // 
            // button_Advance_TabReservStart_Monday
            // 
            this.button_Advance_TabReservStart_Monday.BackColor = System.Drawing.Color.Green;
            this.button_Advance_TabReservStart_Monday.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_Advance_TabReservStart_Monday.Location = new System.Drawing.Point(186, 93);
            this.button_Advance_TabReservStart_Monday.Name = "button_Advance_TabReservStart_Monday";
            this.button_Advance_TabReservStart_Monday.Size = new System.Drawing.Size(156, 23);
            this.button_Advance_TabReservStart_Monday.TabIndex = 3;
            this.button_Advance_TabReservStart_Monday.Text = "MON";
            this.button_Advance_TabReservStart_Monday.UseVisualStyleBackColor = false;
            this.button_Advance_TabReservStart_Monday.Click += new System.EventHandler(this.uiBtn_MondayOn_Click);
            // 
            // button_Advance_TabReservStart_Sunday
            // 
            this.button_Advance_TabReservStart_Sunday.BackColor = System.Drawing.Color.Green;
            this.button_Advance_TabReservStart_Sunday.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.button_Advance_TabReservStart_Sunday.Location = new System.Drawing.Point(186, 64);
            this.button_Advance_TabReservStart_Sunday.Name = "button_Advance_TabReservStart_Sunday";
            this.button_Advance_TabReservStart_Sunday.Size = new System.Drawing.Size(156, 23);
            this.button_Advance_TabReservStart_Sunday.TabIndex = 4;
            this.button_Advance_TabReservStart_Sunday.Text = "SUN";
            this.button_Advance_TabReservStart_Sunday.UseVisualStyleBackColor = false;
            this.button_Advance_TabReservStart_Sunday.Click += new System.EventHandler(this.uiBtn_SundayOn_Click);
            // 
            // label_Advance_TabReservStart_DayOfWeek
            // 
            this.label_Advance_TabReservStart_DayOfWeek.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabReservStart_DayOfWeek.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Advance_TabReservStart_DayOfWeek.Location = new System.Drawing.Point(186, 41);
            this.label_Advance_TabReservStart_DayOfWeek.Name = "label_Advance_TabReservStart_DayOfWeek";
            this.label_Advance_TabReservStart_DayOfWeek.Size = new System.Drawing.Size(156, 11);
            this.label_Advance_TabReservStart_DayOfWeek.TabIndex = 1;
            this.label_Advance_TabReservStart_DayOfWeek.Text = "요일";
            this.label_Advance_TabReservStart_DayOfWeek.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Advance_TabReservStart_Time
            // 
            this.label_Advance_TabReservStart_Time.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabReservStart_Time.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Advance_TabReservStart_Time.Location = new System.Drawing.Point(358, 41);
            this.label_Advance_TabReservStart_Time.Name = "label_Advance_TabReservStart_Time";
            this.label_Advance_TabReservStart_Time.Size = new System.Drawing.Size(77, 11);
            this.label_Advance_TabReservStart_Time.TabIndex = 1;
            this.label_Advance_TabReservStart_Time.Text = "시간";
            this.label_Advance_TabReservStart_Time.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label_Advance_TabReservStart_Notice
            // 
            this.label_Advance_TabReservStart_Notice.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabReservStart_Notice.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Advance_TabReservStart_Notice.Location = new System.Drawing.Point(15, 264);
            this.label_Advance_TabReservStart_Notice.Name = "label_Advance_TabReservStart_Notice";
            this.label_Advance_TabReservStart_Notice.Size = new System.Drawing.Size(606, 32);
            this.label_Advance_TabReservStart_Notice.TabIndex = 1;
            this.label_Advance_TabReservStart_Notice.Text = "자동 정지 종료시 본 설정이 적용 됩니다.";
            this.label_Advance_TabReservStart_Notice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // customPanel9
            // 
            this.customPanel9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel9.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel9.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel9.Controls.Add(this.label_Advance_TabReservStart_ReservStart);
            this.customPanel9.Curvature = 1;
            this.customPanel9.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel9.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel9.Location = new System.Drawing.Point(0, 0);
            this.customPanel9.Name = "customPanel9";
            this.customPanel9.Size = new System.Drawing.Size(621, 28);
            this.customPanel9.TabIndex = 0;
            this.customPanel9.UseLabel = false;
            // 
            // label_Advance_TabReservStart_ReservStart
            // 
            this.label_Advance_TabReservStart_ReservStart.AutoSize = true;
            this.label_Advance_TabReservStart_ReservStart.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_TabReservStart_ReservStart.Location = new System.Drawing.Point(12, 9);
            this.label_Advance_TabReservStart_ReservStart.Name = "label_Advance_TabReservStart_ReservStart";
            this.label_Advance_TabReservStart_ReservStart.Size = new System.Drawing.Size(86, 17);
            this.label_Advance_TabReservStart_ReservStart.TabIndex = 0;
            this.label_Advance_TabReservStart_ReservStart.Text = "예약 기동";
            // 
            // TabControl_Advance_HeaterStop
            // 
            this.TabControl_Advance_HeaterStop.Controls.Add(this.customPanel10);
            this.TabControl_Advance_HeaterStop.Location = new System.Drawing.Point(4, 29);
            this.TabControl_Advance_HeaterStop.Name = "TabControl_Advance_HeaterStop";
            this.TabControl_Advance_HeaterStop.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_Advance_HeaterStop.Size = new System.Drawing.Size(881, 357);
            this.TabControl_Advance_HeaterStop.TabIndex = 3;
            this.TabControl_Advance_HeaterStop.Text = "히타 정지 설정";
            this.TabControl_Advance_HeaterStop.UseVisualStyleBackColor = true;
            // 
            // customPanel10
            // 
            this.customPanel10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel10.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel10.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel10.Controls.Add(this.customPanel11);
            this.customPanel10.Curvature = 1;
            this.customPanel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel10.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel10.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel10.Location = new System.Drawing.Point(3, 3);
            this.customPanel10.Name = "customPanel10";
            this.customPanel10.Size = new System.Drawing.Size(875, 351);
            this.customPanel10.TabIndex = 4;
            this.customPanel10.UseLabel = false;
            // 
            // customPanel11
            // 
            this.customPanel11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel11.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel11.Controls.Add(this.groupBox2);
            this.customPanel11.Controls.Add(this.groupBox1);
            this.customPanel11.Controls.Add(this.customPanel12);
            this.customPanel11.Curvature = 1;
            this.customPanel11.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel11.Location = new System.Drawing.Point(36, 28);
            this.customPanel11.Name = "customPanel11";
            this.customPanel11.Size = new System.Drawing.Size(803, 311);
            this.customPanel11.TabIndex = 11;
            this.customPanel11.UseLabel = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label_TabHeaterStop_HeaterStopSetting_Notice);
            this.groupBox2.Controls.Add(this.label_TabHeaterStop_PcbDropTime);
            this.groupBox2.Controls.Add(this.radioPDTOn);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.radioPDTOff);
            this.groupBox2.Controls.Add(this.textPcbDropTime);
            this.groupBox2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox2.Location = new System.Drawing.Point(14, 34);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(778, 116);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // label_TabHeaterStop_HeaterStopSetting_Notice
            // 
            this.label_TabHeaterStop_HeaterStopSetting_Notice.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_TabHeaterStop_HeaterStopSetting_Notice.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_TabHeaterStop_HeaterStopSetting_Notice.Location = new System.Drawing.Point(6, 63);
            this.label_TabHeaterStop_HeaterStopSetting_Notice.Name = "label_TabHeaterStop_HeaterStopSetting_Notice";
            this.label_TabHeaterStop_HeaterStopSetting_Notice.Size = new System.Drawing.Size(643, 50);
            this.label_TabHeaterStop_HeaterStopSetting_Notice.TabIndex = 1;
            this.label_TabHeaterStop_HeaterStopSetting_Notice.Text = "* 기판낙하 시 설정 시간 경과 후 히터가 정지 됩니다.";
            this.label_TabHeaterStop_HeaterStopSetting_Notice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_TabHeaterStop_PcbDropTime
            // 
            this.label_TabHeaterStop_PcbDropTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_TabHeaterStop_PcbDropTime.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_TabHeaterStop_PcbDropTime.Location = new System.Drawing.Point(9, 19);
            this.label_TabHeaterStop_PcbDropTime.Name = "label_TabHeaterStop_PcbDropTime";
            this.label_TabHeaterStop_PcbDropTime.Size = new System.Drawing.Size(604, 15);
            this.label_TabHeaterStop_PcbDropTime.TabIndex = 1;
            this.label_TabHeaterStop_PcbDropTime.Text = "기판 낙하 히터 정지 시간";
            this.label_TabHeaterStop_PcbDropTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // radioPDTOn
            // 
            this.radioPDTOn.AutoSize = true;
            this.radioPDTOn.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.radioPDTOn.ForeColor = System.Drawing.Color.SteelBlue;
            this.radioPDTOn.Location = new System.Drawing.Point(689, 15);
            this.radioPDTOn.Name = "radioPDTOn";
            this.radioPDTOn.Size = new System.Drawing.Size(65, 29);
            this.radioPDTOn.TabIndex = 15;
            this.radioPDTOn.TabStop = true;
            this.radioPDTOn.Text = "ON";
            this.radioPDTOn.UseVisualStyleBackColor = true;
            this.radioPDTOn.CheckedChanged += new System.EventHandler(this.radioPDT_CheckedChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.ForeColor = System.Drawing.Color.SteelBlue;
            this.label10.Location = new System.Drawing.Point(736, 43);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(45, 25);
            this.label10.TabIndex = 1;
            this.label10.Text = "min";
            // 
            // radioPDTOff
            // 
            this.radioPDTOff.AutoSize = true;
            this.radioPDTOff.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.radioPDTOff.ForeColor = System.Drawing.Color.SteelBlue;
            this.radioPDTOff.Location = new System.Drawing.Point(630, 15);
            this.radioPDTOff.Name = "radioPDTOff";
            this.radioPDTOff.Size = new System.Drawing.Size(69, 29);
            this.radioPDTOff.TabIndex = 14;
            this.radioPDTOff.TabStop = true;
            this.radioPDTOff.Text = "OFF";
            this.radioPDTOff.UseVisualStyleBackColor = true;
            this.radioPDTOff.CheckedChanged += new System.EventHandler(this.radioPDT_CheckedChanged);
            // 
            // textPcbDropTime
            // 
            this.textPcbDropTime.HasError = false;
            this.textPcbDropTime.ID = 0;
            this.textPcbDropTime.Location = new System.Drawing.Point(630, 39);
            this.textPcbDropTime.Name = "textPcbDropTime";
            this.textPcbDropTime.SetDecimalPlace = 1;
            this.textPcbDropTime.SetFloat = false;
            this.textPcbDropTime.SetMax = 1000D;
            this.textPcbDropTime.SetMin = 0D;
            this.textPcbDropTime.SetMinus = false;
            this.textPcbDropTime.Size = new System.Drawing.Size(100, 31);
            this.textPcbDropTime.TabIndex = 12;
            this.textPcbDropTime.Text = "0";
            this.textPcbDropTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.textPcbDropTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Text_KeyUp);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label_TabHeaterStop_TempLimitTime);
            this.groupBox1.Controls.Add(this.radioTLTOn);
            this.groupBox1.Controls.Add(this.label_TabHeaterStop_TempLimitTime_Notice);
            this.groupBox1.Controls.Add(this.radioTLTOff);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.textTempLimitTime);
            this.groupBox1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(14, 156);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(778, 130);
            this.groupBox1.TabIndex = 18;
            this.groupBox1.TabStop = false;
            // 
            // label_TabHeaterStop_TempLimitTime
            // 
            this.label_TabHeaterStop_TempLimitTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_TabHeaterStop_TempLimitTime.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_TabHeaterStop_TempLimitTime.Location = new System.Drawing.Point(12, 22);
            this.label_TabHeaterStop_TempLimitTime.Name = "label_TabHeaterStop_TempLimitTime";
            this.label_TabHeaterStop_TempLimitTime.Size = new System.Drawing.Size(599, 15);
            this.label_TabHeaterStop_TempLimitTime.TabIndex = 1;
            this.label_TabHeaterStop_TempLimitTime.Text = "온도 에러 히터 정지 시간";
            this.label_TabHeaterStop_TempLimitTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // radioTLTOn
            // 
            this.radioTLTOn.AutoSize = true;
            this.radioTLTOn.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.radioTLTOn.ForeColor = System.Drawing.Color.SteelBlue;
            this.radioTLTOn.Location = new System.Drawing.Point(686, 22);
            this.radioTLTOn.Name = "radioTLTOn";
            this.radioTLTOn.Size = new System.Drawing.Size(65, 29);
            this.radioTLTOn.TabIndex = 17;
            this.radioTLTOn.TabStop = true;
            this.radioTLTOn.Text = "ON";
            this.radioTLTOn.UseVisualStyleBackColor = true;
            this.radioTLTOn.CheckedChanged += new System.EventHandler(this.radioTLT_CheckedChanged);
            // 
            // label_TabHeaterStop_TempLimitTime_Notice
            // 
            this.label_TabHeaterStop_TempLimitTime_Notice.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_TabHeaterStop_TempLimitTime_Notice.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_TabHeaterStop_TempLimitTime_Notice.Location = new System.Drawing.Point(6, 75);
            this.label_TabHeaterStop_TempLimitTime_Notice.Name = "label_TabHeaterStop_TempLimitTime_Notice";
            this.label_TabHeaterStop_TempLimitTime_Notice.Size = new System.Drawing.Size(643, 52);
            this.label_TabHeaterStop_TempLimitTime_Notice.TabIndex = 1;
            this.label_TabHeaterStop_TempLimitTime_Notice.Text = "* 온도에러 시 설정 시간 경과 후 히터가 정지 됩니다.";
            this.label_TabHeaterStop_TempLimitTime_Notice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // radioTLTOff
            // 
            this.radioTLTOff.AutoSize = true;
            this.radioTLTOff.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.radioTLTOff.ForeColor = System.Drawing.Color.SteelBlue;
            this.radioTLTOff.Location = new System.Drawing.Point(628, 22);
            this.radioTLTOff.Name = "radioTLTOff";
            this.radioTLTOff.Size = new System.Drawing.Size(69, 29);
            this.radioTLTOff.TabIndex = 16;
            this.radioTLTOff.TabStop = true;
            this.radioTLTOff.Text = "OFF";
            this.radioTLTOff.UseVisualStyleBackColor = true;
            this.radioTLTOff.CheckedChanged += new System.EventHandler(this.radioTLT_CheckedChanged);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label20.ForeColor = System.Drawing.Color.SteelBlue;
            this.label20.Location = new System.Drawing.Point(733, 48);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(45, 25);
            this.label20.TabIndex = 1;
            this.label20.Text = "min";
            // 
            // textTempLimitTime
            // 
            this.textTempLimitTime.HasError = false;
            this.textTempLimitTime.ID = 0;
            this.textTempLimitTime.Location = new System.Drawing.Point(627, 44);
            this.textTempLimitTime.Name = "textTempLimitTime";
            this.textTempLimitTime.SetDecimalPlace = 1;
            this.textTempLimitTime.SetFloat = false;
            this.textTempLimitTime.SetMax = 1000D;
            this.textTempLimitTime.SetMin = 0D;
            this.textTempLimitTime.SetMinus = false;
            this.textTempLimitTime.Size = new System.Drawing.Size(100, 31);
            this.textTempLimitTime.TabIndex = 13;
            this.textTempLimitTime.Text = "0";
            this.textTempLimitTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.textTempLimitTime.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Text_KeyUp);
            // 
            // customPanel12
            // 
            this.customPanel12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel12.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel12.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel12.Controls.Add(this.label_TabHeaterStop_HeaterStopSetting);
            this.customPanel12.Curvature = 1;
            this.customPanel12.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel12.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel12.Location = new System.Drawing.Point(0, 0);
            this.customPanel12.Name = "customPanel12";
            this.customPanel12.Size = new System.Drawing.Size(803, 28);
            this.customPanel12.TabIndex = 0;
            this.customPanel12.UseLabel = false;
            // 
            // label_TabHeaterStop_HeaterStopSetting
            // 
            this.label_TabHeaterStop_HeaterStopSetting.AutoSize = true;
            this.label_TabHeaterStop_HeaterStopSetting.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_TabHeaterStop_HeaterStopSetting.Location = new System.Drawing.Point(12, 9);
            this.label_TabHeaterStop_HeaterStopSetting.Name = "label_TabHeaterStop_HeaterStopSetting";
            this.label_TabHeaterStop_HeaterStopSetting.Size = new System.Drawing.Size(128, 17);
            this.label_TabHeaterStop_HeaterStopSetting.TabIndex = 0;
            this.label_TabHeaterStop_HeaterStopSetting.Text = "히타 정지 설정";
            // 
            // TabControl_Advance_DropOffsetEtc
            // 
            this.TabControl_Advance_DropOffsetEtc.Controls.Add(this.customPanel13);
            this.TabControl_Advance_DropOffsetEtc.Location = new System.Drawing.Point(4, 29);
            this.TabControl_Advance_DropOffsetEtc.Name = "TabControl_Advance_DropOffsetEtc";
            this.TabControl_Advance_DropOffsetEtc.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_Advance_DropOffsetEtc.Size = new System.Drawing.Size(881, 357);
            this.TabControl_Advance_DropOffsetEtc.TabIndex = 4;
            this.TabControl_Advance_DropOffsetEtc.Text = "기판 낙하 / 컨베어 폭 오차 / 기타";
            this.TabControl_Advance_DropOffsetEtc.UseVisualStyleBackColor = true;
            // 
            // customPanel13
            // 
            this.customPanel13.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel13.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel13.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel13.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel13.Controls.Add(this.customPanel20);
            this.customPanel13.Controls.Add(this.customPanel17);
            this.customPanel13.Controls.Add(this.customPanel14);
            this.customPanel13.Curvature = 1;
            this.customPanel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel13.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel13.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel13.Location = new System.Drawing.Point(3, 3);
            this.customPanel13.Name = "customPanel13";
            this.customPanel13.Size = new System.Drawing.Size(875, 351);
            this.customPanel13.TabIndex = 4;
            this.customPanel13.UseLabel = false;
            // 
            // customPanel20
            // 
            this.customPanel20.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel20.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel20.Controls.Add(this.TxtStandbyDelayCheckTime);
            this.customPanel20.Controls.Add(this.LblTemperatureStabilizationDelayCheckTime);
            this.customPanel20.Controls.Add(this.labelAutoLogout);
            this.customPanel20.Controls.Add(this.textAutoLogOut);
            this.customPanel20.Controls.Add(this.LblStandbyDelayCheckTimeUnit);
            this.customPanel20.Controls.Add(this.label1);
            this.customPanel20.Controls.Add(this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse);
            this.customPanel20.Controls.Add(this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse);
            this.customPanel20.Controls.Add(this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer);
            this.customPanel20.Controls.Add(this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer);
            this.customPanel20.Controls.Add(this.customPanel21);
            this.customPanel20.Curvature = 1;
            this.customPanel20.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel20.Location = new System.Drawing.Point(16, 232);
            this.customPanel20.Name = "customPanel20";
            this.customPanel20.Size = new System.Drawing.Size(842, 122);
            this.customPanel20.TabIndex = 13;
            this.customPanel20.UseLabel = false;
            // 
            // TxtStandbyDelayCheckTime
            // 
            this.TxtStandbyDelayCheckTime.BackColor = System.Drawing.SystemColors.Window;
            this.TxtStandbyDelayCheckTime.Decimal = new decimal(new int[] {
            40,
            0,
            0,
            0});
            this.TxtStandbyDelayCheckTime.DecimalPlace = 0;
            this.TxtStandbyDelayCheckTime.Double = 40D;
            this.TxtStandbyDelayCheckTime.Float = 40F;
            this.TxtStandbyDelayCheckTime.ID = 0;
            this.TxtStandbyDelayCheckTime.Int = 40;
            this.TxtStandbyDelayCheckTime.IsNumber = true;
            this.TxtStandbyDelayCheckTime.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtStandbyDelayCheckTime.Location = new System.Drawing.Point(678, 76);
            this.TxtStandbyDelayCheckTime.MaxLength = 2;
            this.TxtStandbyDelayCheckTime.Name = "TxtStandbyDelayCheckTime";
            this.TxtStandbyDelayCheckTime.Size = new System.Drawing.Size(100, 28);
            this.TxtStandbyDelayCheckTime.TabIndex = 9;
            this.TxtStandbyDelayCheckTime.Text = "40";
            this.TxtStandbyDelayCheckTime.ToolTipDescription = "0 ~ 60 [Minutes]";
            this.TxtStandbyDelayCheckTime.UCL = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.TxtStandbyDelayCheckTime.Unit = "Minutes";
            // 
            // LblTemperatureStabilizationDelayCheckTime
            // 
            this.LblTemperatureStabilizationDelayCheckTime.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblTemperatureStabilizationDelayCheckTime.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblTemperatureStabilizationDelayCheckTime.Location = new System.Drawing.Point(420, 81);
            this.LblTemperatureStabilizationDelayCheckTime.Name = "LblTemperatureStabilizationDelayCheckTime";
            this.LblTemperatureStabilizationDelayCheckTime.Size = new System.Drawing.Size(247, 11);
            this.LblTemperatureStabilizationDelayCheckTime.TabIndex = 8;
            this.LblTemperatureStabilizationDelayCheckTime.Text = "온도 안정화 지연 알람 시간";
            this.LblTemperatureStabilizationDelayCheckTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // labelAutoLogout
            // 
            this.labelAutoLogout.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelAutoLogout.ForeColor = System.Drawing.Color.SteelBlue;
            this.labelAutoLogout.Location = new System.Drawing.Point(420, 56);
            this.labelAutoLogout.Name = "labelAutoLogout";
            this.labelAutoLogout.Size = new System.Drawing.Size(247, 11);
            this.labelAutoLogout.TabIndex = 7;
            this.labelAutoLogout.Text = "자동 로그아웃 시간";
            this.labelAutoLogout.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // textAutoLogOut
            // 
            this.textAutoLogOut.HasError = false;
            this.textAutoLogOut.ID = 0;
            this.textAutoLogOut.Location = new System.Drawing.Point(678, 51);
            this.textAutoLogOut.Name = "textAutoLogOut";
            this.textAutoLogOut.SetDecimalPlace = 1;
            this.textAutoLogOut.SetFloat = false;
            this.textAutoLogOut.SetMax = 10000D;
            this.textAutoLogOut.SetMin = 0D;
            this.textAutoLogOut.SetMinus = false;
            this.textAutoLogOut.Size = new System.Drawing.Size(100, 28);
            this.textAutoLogOut.TabIndex = 6;
            this.textAutoLogOut.Text = "0";
            this.textAutoLogOut.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // LblStandbyDelayCheckTimeUnit
            // 
            this.LblStandbyDelayCheckTimeUnit.AutoSize = true;
            this.LblStandbyDelayCheckTimeUnit.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblStandbyDelayCheckTimeUnit.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblStandbyDelayCheckTimeUnit.Location = new System.Drawing.Point(784, 81);
            this.LblStandbyDelayCheckTimeUnit.Name = "LblStandbyDelayCheckTimeUnit";
            this.LblStandbyDelayCheckTimeUnit.Size = new System.Drawing.Size(36, 17);
            this.LblStandbyDelayCheckTimeUnit.TabIndex = 5;
            this.LblStandbyDelayCheckTimeUnit.Text = "min";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.SteelBlue;
            this.label1.Location = new System.Drawing.Point(784, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 17);
            this.label1.TabIndex = 5;
            this.label1.Text = "min";
            // 
            // label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse
            // 
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.AutoSize = true;
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Location = new System.Drawing.Point(316, 78);
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Name = "label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse";
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Size = new System.Drawing.Size(74, 29);
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.TabIndex = 3;
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.Text = "사용";
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse.UseVisualStyleBackColor = true;
            // 
            // checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse
            // 
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.AutoSize = true;
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Location = new System.Drawing.Point(316, 53);
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Name = "checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse";
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Size = new System.Drawing.Size(74, 29);
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.TabIndex = 2;
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.Text = "사용";
            this.checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse.UseVisualStyleBackColor = true;
            // 
            // label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer
            // 
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.Location = new System.Drawing.Point(18, 81);
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.Name = "label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer";
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.Size = new System.Drawing.Size(293, 11);
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.TabIndex = 0;
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.Text = "커버 부져";
            this.label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer
            // 
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.ForeColor = System.Drawing.Color.SteelBlue;
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.Location = new System.Drawing.Point(18, 56);
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.Name = "label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer";
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.Size = new System.Drawing.Size(293, 11);
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.TabIndex = 0;
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.Text = "컨베이어 부져";
            this.label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel21
            // 
            this.customPanel21.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel21.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel21.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel21.Controls.Add(this.label_Advance_DropOffsetEtc_OtherSetting);
            this.customPanel21.Curvature = 1;
            this.customPanel21.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel21.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel21.Location = new System.Drawing.Point(0, 0);
            this.customPanel21.Name = "customPanel21";
            this.customPanel21.Size = new System.Drawing.Size(842, 28);
            this.customPanel21.TabIndex = 0;
            this.customPanel21.UseLabel = false;
            // 
            // label_Advance_DropOffsetEtc_OtherSetting
            // 
            this.label_Advance_DropOffsetEtc_OtherSetting.AutoSize = true;
            this.label_Advance_DropOffsetEtc_OtherSetting.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_DropOffsetEtc_OtherSetting.Location = new System.Drawing.Point(12, 9);
            this.label_Advance_DropOffsetEtc_OtherSetting.Name = "label_Advance_DropOffsetEtc_OtherSetting";
            this.label_Advance_DropOffsetEtc_OtherSetting.Size = new System.Drawing.Size(86, 17);
            this.label_Advance_DropOffsetEtc_OtherSetting.TabIndex = 0;
            this.label_Advance_DropOffsetEtc_OtherSetting.Text = "기타 설정";
            // 
            // customPanel17
            // 
            this.customPanel17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel17.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel17.Controls.Add(this.txtAcwToleranceValue);
            this.customPanel17.Controls.Add(this.uiAcwToleranceUnit);
            this.customPanel17.Controls.Add(this.LblAcwTolerance);
            this.customPanel17.Controls.Add(this.txtAcwOffsetValue);
            this.customPanel17.Controls.Add(this.uiAcwOffsetUnit);
            this.customPanel17.Controls.Add(this.LblAcwOffset);
            this.customPanel17.Controls.Add(this.txtCvwTolerance);
            this.customPanel17.Controls.Add(this.txtCvwOffset);
            this.customPanel17.Controls.Add(this.LblCvwTolerance);
            this.customPanel17.Controls.Add(this.label26);
            this.customPanel17.Controls.Add(this.label25);
            this.customPanel17.Controls.Add(this.LblCvwOffset);
            this.customPanel17.Controls.Add(this.customPanel18);
            this.customPanel17.Curvature = 1;
            this.customPanel17.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel17.Location = new System.Drawing.Point(422, 36);
            this.customPanel17.Name = "customPanel17";
            this.customPanel17.Size = new System.Drawing.Size(436, 190);
            this.customPanel17.TabIndex = 12;
            this.customPanel17.UseLabel = false;
            // 
            // txtAcwToleranceValue
            // 
            this.txtAcwToleranceValue.HasError = false;
            this.txtAcwToleranceValue.ID = 0;
            this.txtAcwToleranceValue.Location = new System.Drawing.Point(223, 145);
            this.txtAcwToleranceValue.Name = "txtAcwToleranceValue";
            this.txtAcwToleranceValue.SetDecimalPlace = 1;
            this.txtAcwToleranceValue.SetFloat = true;
            this.txtAcwToleranceValue.SetMax = 10000D;
            this.txtAcwToleranceValue.SetMin = 0D;
            this.txtAcwToleranceValue.SetMinus = false;
            this.txtAcwToleranceValue.Size = new System.Drawing.Size(65, 28);
            this.txtAcwToleranceValue.TabIndex = 21;
            this.txtAcwToleranceValue.Text = "0";
            this.txtAcwToleranceValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // uiAcwToleranceUnit
            // 
            this.uiAcwToleranceUnit.AutoSize = true;
            this.uiAcwToleranceUnit.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiAcwToleranceUnit.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiAcwToleranceUnit.Location = new System.Drawing.Point(294, 150);
            this.uiAcwToleranceUnit.Name = "uiAcwToleranceUnit";
            this.uiAcwToleranceUnit.Size = new System.Drawing.Size(36, 17);
            this.uiAcwToleranceUnit.TabIndex = 19;
            this.uiAcwToleranceUnit.Text = "mm";
            // 
            // LblAcwTolerance
            // 
            this.LblAcwTolerance.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblAcwTolerance.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblAcwTolerance.Location = new System.Drawing.Point(13, 150);
            this.LblAcwTolerance.Name = "LblAcwTolerance";
            this.LblAcwTolerance.Size = new System.Drawing.Size(207, 11);
            this.LblAcwTolerance.TabIndex = 20;
            this.LblAcwTolerance.Text = "안티 컨베이어 폭 허용오차 설정";
            this.LblAcwTolerance.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAcwOffsetValue
            // 
            this.txtAcwOffsetValue.HasError = false;
            this.txtAcwOffsetValue.ID = 0;
            this.txtAcwOffsetValue.Location = new System.Drawing.Point(223, 115);
            this.txtAcwOffsetValue.Name = "txtAcwOffsetValue";
            this.txtAcwOffsetValue.SetDecimalPlace = 1;
            this.txtAcwOffsetValue.SetFloat = true;
            this.txtAcwOffsetValue.SetMax = 10000D;
            this.txtAcwOffsetValue.SetMin = 0D;
            this.txtAcwOffsetValue.SetMinus = false;
            this.txtAcwOffsetValue.Size = new System.Drawing.Size(65, 28);
            this.txtAcwOffsetValue.TabIndex = 18;
            this.txtAcwOffsetValue.Text = "0";
            this.txtAcwOffsetValue.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // uiAcwOffsetUnit
            // 
            this.uiAcwOffsetUnit.AutoSize = true;
            this.uiAcwOffsetUnit.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiAcwOffsetUnit.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiAcwOffsetUnit.Location = new System.Drawing.Point(294, 120);
            this.uiAcwOffsetUnit.Name = "uiAcwOffsetUnit";
            this.uiAcwOffsetUnit.Size = new System.Drawing.Size(36, 17);
            this.uiAcwOffsetUnit.TabIndex = 16;
            this.uiAcwOffsetUnit.Text = "mm";
            // 
            // LblAcwOffset
            // 
            this.LblAcwOffset.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblAcwOffset.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblAcwOffset.Location = new System.Drawing.Point(13, 120);
            this.LblAcwOffset.Name = "LblAcwOffset";
            this.LblAcwOffset.Size = new System.Drawing.Size(207, 11);
            this.LblAcwOffset.TabIndex = 17;
            this.LblAcwOffset.Text = "안티 컨베이어 폭 보상값 설정";
            this.LblAcwOffset.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCvwTolerance
            // 
            this.txtCvwTolerance.HasError = false;
            this.txtCvwTolerance.ID = 0;
            this.txtCvwTolerance.Location = new System.Drawing.Point(223, 84);
            this.txtCvwTolerance.Name = "txtCvwTolerance";
            this.txtCvwTolerance.SetDecimalPlace = 1;
            this.txtCvwTolerance.SetFloat = true;
            this.txtCvwTolerance.SetMax = 10000D;
            this.txtCvwTolerance.SetMin = 0D;
            this.txtCvwTolerance.SetMinus = false;
            this.txtCvwTolerance.Size = new System.Drawing.Size(65, 28);
            this.txtCvwTolerance.TabIndex = 15;
            this.txtCvwTolerance.Text = "0";
            this.txtCvwTolerance.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtCvwOffset
            // 
            this.txtCvwOffset.HasError = false;
            this.txtCvwOffset.ID = 0;
            this.txtCvwOffset.Location = new System.Drawing.Point(223, 54);
            this.txtCvwOffset.Name = "txtCvwOffset";
            this.txtCvwOffset.SetDecimalPlace = 1;
            this.txtCvwOffset.SetFloat = true;
            this.txtCvwOffset.SetMax = 1000D;
            this.txtCvwOffset.SetMin = -50D;
            this.txtCvwOffset.SetMinus = false;
            this.txtCvwOffset.Size = new System.Drawing.Size(65, 28);
            this.txtCvwOffset.TabIndex = 14;
            this.txtCvwOffset.Text = "0";
            this.txtCvwOffset.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // LblCvwTolerance
            // 
            this.LblCvwTolerance.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblCvwTolerance.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblCvwTolerance.Location = new System.Drawing.Point(13, 88);
            this.LblCvwTolerance.Name = "LblCvwTolerance";
            this.LblCvwTolerance.Size = new System.Drawing.Size(207, 11);
            this.LblCvwTolerance.TabIndex = 0;
            this.LblCvwTolerance.Text = "컨베이어 폭 허용 오차 설정";
            this.LblCvwTolerance.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label26.ForeColor = System.Drawing.Color.SteelBlue;
            this.label26.Location = new System.Drawing.Point(294, 88);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(36, 17);
            this.label26.TabIndex = 0;
            this.label26.Text = "mm";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label25.ForeColor = System.Drawing.Color.SteelBlue;
            this.label25.Location = new System.Drawing.Point(294, 58);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(36, 17);
            this.label25.TabIndex = 0;
            this.label25.Text = "mm";
            // 
            // LblCvwOffset
            // 
            this.LblCvwOffset.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblCvwOffset.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblCvwOffset.Location = new System.Drawing.Point(13, 56);
            this.LblCvwOffset.Name = "LblCvwOffset";
            this.LblCvwOffset.Size = new System.Drawing.Size(207, 11);
            this.LblCvwOffset.TabIndex = 0;
            this.LblCvwOffset.Text = "컨베이어 폭 보상값 설정";
            this.LblCvwOffset.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel18
            // 
            this.customPanel18.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel18.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel18.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel18.Controls.Add(this.LblCvwSettings);
            this.customPanel18.Curvature = 1;
            this.customPanel18.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel18.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel18.Location = new System.Drawing.Point(0, 0);
            this.customPanel18.Name = "customPanel18";
            this.customPanel18.Size = new System.Drawing.Size(436, 28);
            this.customPanel18.TabIndex = 0;
            this.customPanel18.UseLabel = false;
            // 
            // LblCvwSettings
            // 
            this.LblCvwSettings.AutoSize = true;
            this.LblCvwSettings.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblCvwSettings.Location = new System.Drawing.Point(12, 9);
            this.LblCvwSettings.Name = "LblCvwSettings";
            this.LblCvwSettings.Size = new System.Drawing.Size(170, 17);
            this.LblCvwSettings.TabIndex = 0;
            this.LblCvwSettings.Text = "컨베어 폭 오차 설정";
            // 
            // customPanel14
            // 
            this.customPanel14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel14.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel14.Controls.Add(this.TxtDistancePerRotation);
            this.customPanel14.Controls.Add(this.Label28);
            this.customPanel14.Controls.Add(this.LblDistancePerRotation);
            this.customPanel14.Controls.Add(this.TxtConveyorLength);
            this.customPanel14.Controls.Add(this.TxtPulsePerRotation);
            this.customPanel14.Controls.Add(this.LblPulsePerRotation);
            this.customPanel14.Controls.Add(this.Label27);
            this.customPanel14.Controls.Add(this.Label29);
            this.customPanel14.Controls.Add(this.LblConveyorLength);
            this.customPanel14.Controls.Add(this.customPanel15);
            this.customPanel14.Curvature = 1;
            this.customPanel14.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel14.Location = new System.Drawing.Point(16, 36);
            this.customPanel14.Name = "customPanel14";
            this.customPanel14.Size = new System.Drawing.Size(400, 190);
            this.customPanel14.TabIndex = 11;
            this.customPanel14.UseLabel = false;
            // 
            // TxtDistancePerRotation
            // 
            this.TxtDistancePerRotation.HasError = false;
            this.TxtDistancePerRotation.ID = 0;
            this.TxtDistancePerRotation.Location = new System.Drawing.Point(200, 66);
            this.TxtDistancePerRotation.Name = "TxtDistancePerRotation";
            this.TxtDistancePerRotation.SetDecimalPlace = 2;
            this.TxtDistancePerRotation.SetFloat = true;
            this.TxtDistancePerRotation.SetMax = 9999D;
            this.TxtDistancePerRotation.SetMin = 0D;
            this.TxtDistancePerRotation.SetMinus = false;
            this.TxtDistancePerRotation.Size = new System.Drawing.Size(66, 28);
            this.TxtDistancePerRotation.TabIndex = 19;
            this.TxtDistancePerRotation.Text = "0";
            this.TxtDistancePerRotation.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // Label28
            // 
            this.Label28.AutoSize = true;
            this.Label28.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Label28.ForeColor = System.Drawing.Color.SteelBlue;
            this.Label28.Location = new System.Drawing.Point(272, 71);
            this.Label28.Name = "Label28";
            this.Label28.Size = new System.Drawing.Size(107, 17);
            this.Label28.TabIndex = 17;
            this.Label28.Text = "mm/rotation";
            // 
            // LblDistancePerRotation
            // 
            this.LblDistancePerRotation.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblDistancePerRotation.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblDistancePerRotation.Location = new System.Drawing.Point(21, 71);
            this.LblDistancePerRotation.Name = "LblDistancePerRotation";
            this.LblDistancePerRotation.Size = new System.Drawing.Size(173, 11);
            this.LblDistancePerRotation.TabIndex = 18;
            this.LblDistancePerRotation.Text = "엔코더 1바퀴 당 이동 거리";
            this.LblDistancePerRotation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtConveyorLength
            // 
            this.TxtConveyorLength.HasError = false;
            this.TxtConveyorLength.ID = 0;
            this.TxtConveyorLength.Location = new System.Drawing.Point(200, 120);
            this.TxtConveyorLength.Name = "TxtConveyorLength";
            this.TxtConveyorLength.SetDecimalPlace = 2;
            this.TxtConveyorLength.SetFloat = true;
            this.TxtConveyorLength.SetMax = 9999D;
            this.TxtConveyorLength.SetMin = 0D;
            this.TxtConveyorLength.SetMinus = false;
            this.TxtConveyorLength.Size = new System.Drawing.Size(66, 28);
            this.TxtConveyorLength.TabIndex = 16;
            this.TxtConveyorLength.Text = "0";
            this.TxtConveyorLength.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtConveyorLength.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Text_KeyUp);
            // 
            // TxtPulsePerRotation
            // 
            this.TxtPulsePerRotation.BackColor = System.Drawing.SystemColors.Window;
            this.TxtPulsePerRotation.HasError = false;
            this.TxtPulsePerRotation.ID = 0;
            this.TxtPulsePerRotation.Location = new System.Drawing.Point(200, 93);
            this.TxtPulsePerRotation.Name = "TxtPulsePerRotation";
            this.TxtPulsePerRotation.SetDecimalPlace = 2;
            this.TxtPulsePerRotation.SetFloat = true;
            this.TxtPulsePerRotation.SetMax = 10000D;
            this.TxtPulsePerRotation.SetMin = 0D;
            this.TxtPulsePerRotation.SetMinus = false;
            this.TxtPulsePerRotation.Size = new System.Drawing.Size(66, 28);
            this.TxtPulsePerRotation.TabIndex = 13;
            this.TxtPulsePerRotation.Text = "0";
            this.TxtPulsePerRotation.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtPulsePerRotation.KeyUp += new System.Windows.Forms.KeyEventHandler(this.Text_KeyUp);
            // 
            // LblPulsePerRotation
            // 
            this.LblPulsePerRotation.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblPulsePerRotation.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblPulsePerRotation.Location = new System.Drawing.Point(21, 98);
            this.LblPulsePerRotation.Name = "LblPulsePerRotation";
            this.LblPulsePerRotation.Size = new System.Drawing.Size(173, 11);
            this.LblPulsePerRotation.TabIndex = 0;
            this.LblPulsePerRotation.Text = "엔코더 1바퀴 당 펄스 수";
            this.LblPulsePerRotation.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // Label27
            // 
            this.Label27.AutoSize = true;
            this.Label27.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Label27.ForeColor = System.Drawing.Color.SteelBlue;
            this.Label27.Location = new System.Drawing.Point(272, 98);
            this.Label27.Name = "Label27";
            this.Label27.Size = new System.Drawing.Size(123, 17);
            this.Label27.TabIndex = 0;
            this.Label27.Text = "pulse/rotation";
            // 
            // Label29
            // 
            this.Label29.AutoSize = true;
            this.Label29.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Label29.ForeColor = System.Drawing.Color.SteelBlue;
            this.Label29.Location = new System.Drawing.Point(272, 125);
            this.Label29.Name = "Label29";
            this.Label29.Size = new System.Drawing.Size(36, 17);
            this.Label29.TabIndex = 0;
            this.Label29.Text = "mm";
            // 
            // LblConveyorLength
            // 
            this.LblConveyorLength.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblConveyorLength.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblConveyorLength.Location = new System.Drawing.Point(21, 125);
            this.LblConveyorLength.Name = "LblConveyorLength";
            this.LblConveyorLength.Size = new System.Drawing.Size(173, 11);
            this.LblConveyorLength.TabIndex = 0;
            this.LblConveyorLength.Text = "컨베이어 길이";
            this.LblConveyorLength.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel15
            // 
            this.customPanel15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel15.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel15.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel15.Controls.Add(this.label_Advance_DropOffsetEtc_SensorPeriod);
            this.customPanel15.Curvature = 1;
            this.customPanel15.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel15.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel15.Location = new System.Drawing.Point(0, 0);
            this.customPanel15.Name = "customPanel15";
            this.customPanel15.Size = new System.Drawing.Size(400, 28);
            this.customPanel15.TabIndex = 0;
            this.customPanel15.UseLabel = false;
            // 
            // label_Advance_DropOffsetEtc_SensorPeriod
            // 
            this.label_Advance_DropOffsetEtc_SensorPeriod.AutoSize = true;
            this.label_Advance_DropOffsetEtc_SensorPeriod.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label_Advance_DropOffsetEtc_SensorPeriod.Location = new System.Drawing.Point(12, 9);
            this.label_Advance_DropOffsetEtc_SensorPeriod.Name = "label_Advance_DropOffsetEtc_SensorPeriod";
            this.label_Advance_DropOffsetEtc_SensorPeriod.Size = new System.Drawing.Size(128, 17);
            this.label_Advance_DropOffsetEtc_SensorPeriod.TabIndex = 0;
            this.label_Advance_DropOffsetEtc_SensorPeriod.Text = "기판 낙하 설정";
            // 
            // TabSmema
            // 
            this.TabSmema.Controls.Add(this.customPanel29);
            this.TabSmema.Location = new System.Drawing.Point(4, 29);
            this.TabSmema.Name = "TabSmema";
            this.TabSmema.Padding = new System.Windows.Forms.Padding(3);
            this.TabSmema.Size = new System.Drawing.Size(881, 357);
            this.TabSmema.TabIndex = 9;
            this.TabSmema.Text = "SMEMA";
            this.TabSmema.UseVisualStyleBackColor = true;
            // 
            // customPanel29
            // 
            this.customPanel29.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel29.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel29.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel29.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel29.Controls.Add(this.customPanel30);
            this.customPanel29.Curvature = 1;
            this.customPanel29.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel29.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel29.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel29.Location = new System.Drawing.Point(3, 3);
            this.customPanel29.Name = "customPanel29";
            this.customPanel29.Size = new System.Drawing.Size(875, 351);
            this.customPanel29.TabIndex = 6;
            this.customPanel29.UseLabel = false;
            // 
            // customPanel30
            // 
            this.customPanel30.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel30.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel30.Controls.Add(this.tableLayoutPanel1);
            this.customPanel30.Controls.Add(this.customPanel31);
            this.customPanel30.Curvature = 1;
            this.customPanel30.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel30.Location = new System.Drawing.Point(221, 79);
            this.customPanel30.Name = "customPanel30";
            this.customPanel30.Size = new System.Drawing.Size(400, 176);
            this.customPanel30.TabIndex = 11;
            this.customPanel30.UseLabel = false;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 105F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel1.Controls.Add(this.LblActiveDurationUnitOfBwdBA0, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.LblActiveDurationNameOfBwdBA0, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.NumActiveDurationOfBwdBA0, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.LblActiveDurationNameOfBwdBA1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.LblActiveDurationNameOfBwdBA2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.LblActiveDurationNameOfBwdBA3, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.LblActiveDurationUnitOfBwdBA1, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.LblActiveDurationUnitOfBwdBA2, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.LblActiveDurationUnitOfBwdBA3, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.NumActiveDurationOfBwdBA1, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.NumActiveDurationOfBwdBA2, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.NumActiveDurationOfBwdBA3, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.label4, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label6, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.label9, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.label11, 3, 3);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(31, 51);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(343, 92);
            this.tableLayoutPanel1.TabIndex = 12;
            // 
            // LblActiveDurationUnitOfBwdBA0
            // 
            this.LblActiveDurationUnitOfBwdBA0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblActiveDurationUnitOfBwdBA0.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblActiveDurationUnitOfBwdBA0.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblActiveDurationUnitOfBwdBA0.Location = new System.Drawing.Point(184, 1);
            this.LblActiveDurationUnitOfBwdBA0.Margin = new System.Windows.Forms.Padding(1);
            this.LblActiveDurationUnitOfBwdBA0.Name = "LblActiveDurationUnitOfBwdBA0";
            this.LblActiveDurationUnitOfBwdBA0.Size = new System.Drawing.Size(78, 21);
            this.LblActiveDurationUnitOfBwdBA0.TabIndex = 15;
            this.LblActiveDurationUnitOfBwdBA0.Text = "seconds";
            this.LblActiveDurationUnitOfBwdBA0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblActiveDurationNameOfBwdBA0
            // 
            this.LblActiveDurationNameOfBwdBA0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblActiveDurationNameOfBwdBA0.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblActiveDurationNameOfBwdBA0.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblActiveDurationNameOfBwdBA0.Location = new System.Drawing.Point(1, 1);
            this.LblActiveDurationNameOfBwdBA0.Margin = new System.Windows.Forms.Padding(1);
            this.LblActiveDurationNameOfBwdBA0.Name = "LblActiveDurationNameOfBwdBA0";
            this.LblActiveDurationNameOfBwdBA0.Size = new System.Drawing.Size(103, 21);
            this.LblActiveDurationNameOfBwdBA0.TabIndex = 16;
            this.LblActiveDurationNameOfBwdBA0.Text = "Lane 1";
            this.LblActiveDurationNameOfBwdBA0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // NumActiveDurationOfBwdBA0
            // 
            this.NumActiveDurationOfBwdBA0.DecimalPlaces = 1;
            this.NumActiveDurationOfBwdBA0.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumActiveDurationOfBwdBA0.Location = new System.Drawing.Point(106, 1);
            this.NumActiveDurationOfBwdBA0.Margin = new System.Windows.Forms.Padding(1);
            this.NumActiveDurationOfBwdBA0.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.NumActiveDurationOfBwdBA0.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumActiveDurationOfBwdBA0.Name = "NumActiveDurationOfBwdBA0";
            this.NumActiveDurationOfBwdBA0.Size = new System.Drawing.Size(76, 28);
            this.NumActiveDurationOfBwdBA0.TabIndex = 17;
            this.NumActiveDurationOfBwdBA0.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // LblActiveDurationNameOfBwdBA1
            // 
            this.LblActiveDurationNameOfBwdBA1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblActiveDurationNameOfBwdBA1.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblActiveDurationNameOfBwdBA1.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblActiveDurationNameOfBwdBA1.Location = new System.Drawing.Point(1, 24);
            this.LblActiveDurationNameOfBwdBA1.Margin = new System.Windows.Forms.Padding(1);
            this.LblActiveDurationNameOfBwdBA1.Name = "LblActiveDurationNameOfBwdBA1";
            this.LblActiveDurationNameOfBwdBA1.Size = new System.Drawing.Size(103, 21);
            this.LblActiveDurationNameOfBwdBA1.TabIndex = 16;
            this.LblActiveDurationNameOfBwdBA1.Text = "Lane 2";
            this.LblActiveDurationNameOfBwdBA1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblActiveDurationNameOfBwdBA2
            // 
            this.LblActiveDurationNameOfBwdBA2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblActiveDurationNameOfBwdBA2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblActiveDurationNameOfBwdBA2.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblActiveDurationNameOfBwdBA2.Location = new System.Drawing.Point(1, 47);
            this.LblActiveDurationNameOfBwdBA2.Margin = new System.Windows.Forms.Padding(1);
            this.LblActiveDurationNameOfBwdBA2.Name = "LblActiveDurationNameOfBwdBA2";
            this.LblActiveDurationNameOfBwdBA2.Size = new System.Drawing.Size(103, 21);
            this.LblActiveDurationNameOfBwdBA2.TabIndex = 16;
            this.LblActiveDurationNameOfBwdBA2.Text = "Lane 3";
            this.LblActiveDurationNameOfBwdBA2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblActiveDurationNameOfBwdBA3
            // 
            this.LblActiveDurationNameOfBwdBA3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblActiveDurationNameOfBwdBA3.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblActiveDurationNameOfBwdBA3.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblActiveDurationNameOfBwdBA3.Location = new System.Drawing.Point(1, 70);
            this.LblActiveDurationNameOfBwdBA3.Margin = new System.Windows.Forms.Padding(1);
            this.LblActiveDurationNameOfBwdBA3.Name = "LblActiveDurationNameOfBwdBA3";
            this.LblActiveDurationNameOfBwdBA3.Size = new System.Drawing.Size(103, 21);
            this.LblActiveDurationNameOfBwdBA3.TabIndex = 16;
            this.LblActiveDurationNameOfBwdBA3.Text = "Lane 4";
            this.LblActiveDurationNameOfBwdBA3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblActiveDurationUnitOfBwdBA1
            // 
            this.LblActiveDurationUnitOfBwdBA1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblActiveDurationUnitOfBwdBA1.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblActiveDurationUnitOfBwdBA1.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblActiveDurationUnitOfBwdBA1.Location = new System.Drawing.Point(184, 24);
            this.LblActiveDurationUnitOfBwdBA1.Margin = new System.Windows.Forms.Padding(1);
            this.LblActiveDurationUnitOfBwdBA1.Name = "LblActiveDurationUnitOfBwdBA1";
            this.LblActiveDurationUnitOfBwdBA1.Size = new System.Drawing.Size(78, 21);
            this.LblActiveDurationUnitOfBwdBA1.TabIndex = 15;
            this.LblActiveDurationUnitOfBwdBA1.Text = "seconds";
            this.LblActiveDurationUnitOfBwdBA1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblActiveDurationUnitOfBwdBA2
            // 
            this.LblActiveDurationUnitOfBwdBA2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblActiveDurationUnitOfBwdBA2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblActiveDurationUnitOfBwdBA2.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblActiveDurationUnitOfBwdBA2.Location = new System.Drawing.Point(184, 47);
            this.LblActiveDurationUnitOfBwdBA2.Margin = new System.Windows.Forms.Padding(1);
            this.LblActiveDurationUnitOfBwdBA2.Name = "LblActiveDurationUnitOfBwdBA2";
            this.LblActiveDurationUnitOfBwdBA2.Size = new System.Drawing.Size(78, 21);
            this.LblActiveDurationUnitOfBwdBA2.TabIndex = 15;
            this.LblActiveDurationUnitOfBwdBA2.Text = "seconds";
            this.LblActiveDurationUnitOfBwdBA2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblActiveDurationUnitOfBwdBA3
            // 
            this.LblActiveDurationUnitOfBwdBA3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblActiveDurationUnitOfBwdBA3.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblActiveDurationUnitOfBwdBA3.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblActiveDurationUnitOfBwdBA3.Location = new System.Drawing.Point(184, 70);
            this.LblActiveDurationUnitOfBwdBA3.Margin = new System.Windows.Forms.Padding(1);
            this.LblActiveDurationUnitOfBwdBA3.Name = "LblActiveDurationUnitOfBwdBA3";
            this.LblActiveDurationUnitOfBwdBA3.Size = new System.Drawing.Size(78, 21);
            this.LblActiveDurationUnitOfBwdBA3.TabIndex = 15;
            this.LblActiveDurationUnitOfBwdBA3.Text = "seconds";
            this.LblActiveDurationUnitOfBwdBA3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // NumActiveDurationOfBwdBA1
            // 
            this.NumActiveDurationOfBwdBA1.DecimalPlaces = 1;
            this.NumActiveDurationOfBwdBA1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumActiveDurationOfBwdBA1.Location = new System.Drawing.Point(106, 24);
            this.NumActiveDurationOfBwdBA1.Margin = new System.Windows.Forms.Padding(1);
            this.NumActiveDurationOfBwdBA1.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.NumActiveDurationOfBwdBA1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumActiveDurationOfBwdBA1.Name = "NumActiveDurationOfBwdBA1";
            this.NumActiveDurationOfBwdBA1.Size = new System.Drawing.Size(76, 28);
            this.NumActiveDurationOfBwdBA1.TabIndex = 17;
            this.NumActiveDurationOfBwdBA1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // NumActiveDurationOfBwdBA2
            // 
            this.NumActiveDurationOfBwdBA2.DecimalPlaces = 1;
            this.NumActiveDurationOfBwdBA2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumActiveDurationOfBwdBA2.Location = new System.Drawing.Point(106, 47);
            this.NumActiveDurationOfBwdBA2.Margin = new System.Windows.Forms.Padding(1);
            this.NumActiveDurationOfBwdBA2.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.NumActiveDurationOfBwdBA2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumActiveDurationOfBwdBA2.Name = "NumActiveDurationOfBwdBA2";
            this.NumActiveDurationOfBwdBA2.Size = new System.Drawing.Size(76, 28);
            this.NumActiveDurationOfBwdBA2.TabIndex = 17;
            this.NumActiveDurationOfBwdBA2.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // NumActiveDurationOfBwdBA3
            // 
            this.NumActiveDurationOfBwdBA3.DecimalPlaces = 1;
            this.NumActiveDurationOfBwdBA3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumActiveDurationOfBwdBA3.Location = new System.Drawing.Point(106, 70);
            this.NumActiveDurationOfBwdBA3.Margin = new System.Windows.Forms.Padding(1);
            this.NumActiveDurationOfBwdBA3.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.NumActiveDurationOfBwdBA3.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumActiveDurationOfBwdBA3.Name = "NumActiveDurationOfBwdBA3";
            this.NumActiveDurationOfBwdBA3.Size = new System.Drawing.Size(76, 28);
            this.NumActiveDurationOfBwdBA3.TabIndex = 17;
            this.NumActiveDurationOfBwdBA3.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.SteelBlue;
            this.label4.Location = new System.Drawing.Point(264, 1);
            this.label4.Margin = new System.Windows.Forms.Padding(1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 21);
            this.label4.TabIndex = 15;
            this.label4.Text = "(1 ~ 300)";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.SteelBlue;
            this.label6.Location = new System.Drawing.Point(264, 24);
            this.label6.Margin = new System.Windows.Forms.Padding(1);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 21);
            this.label6.TabIndex = 15;
            this.label6.Text = "(1 ~ 300)";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.ForeColor = System.Drawing.Color.SteelBlue;
            this.label9.Location = new System.Drawing.Point(264, 47);
            this.label9.Margin = new System.Windows.Forms.Padding(1);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(78, 21);
            this.label9.TabIndex = 15;
            this.label9.Text = "(1 ~ 300)";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label11.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label11.ForeColor = System.Drawing.Color.SteelBlue;
            this.label11.Location = new System.Drawing.Point(264, 70);
            this.label11.Margin = new System.Windows.Forms.Padding(1);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(78, 21);
            this.label11.TabIndex = 15;
            this.label11.Text = "(1 ~ 300)";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // customPanel31
            // 
            this.customPanel31.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel31.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel31.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel31.Controls.Add(this.label3);
            this.customPanel31.Curvature = 1;
            this.customPanel31.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel31.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel31.Location = new System.Drawing.Point(0, 0);
            this.customPanel31.Name = "customPanel31";
            this.customPanel31.Size = new System.Drawing.Size(400, 28);
            this.customPanel31.TabIndex = 0;
            this.customPanel31.UseLabel = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(12, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(372, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "Active Duration Of Backward Board Available";
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.customPanel2);
            this.tabPage1.Location = new System.Drawing.Point(4, 29);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(881, 357);
            this.tabPage1.TabIndex = 5;
            this.tabPage1.Text = "켈리브레이션";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // customPanel2
            // 
            this.customPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel2.Controls.Add(this.labelCalibrationNotice1);
            this.customPanel2.Controls.Add(this.uiLblCalibrationNotice);
            this.customPanel2.Controls.Add(this.uiPnlN2Calib);
            this.customPanel2.Controls.Add(this.uiPnlTCCalib);
            this.customPanel2.Curvature = 1;
            this.customPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel2.Location = new System.Drawing.Point(3, 3);
            this.customPanel2.Name = "customPanel2";
            this.customPanel2.Size = new System.Drawing.Size(875, 351);
            this.customPanel2.TabIndex = 3;
            this.customPanel2.UseLabel = false;
            // 
            // labelCalibrationNotice1
            // 
            this.labelCalibrationNotice1.Font = new System.Drawing.Font("맑은 고딕", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelCalibrationNotice1.ForeColor = System.Drawing.Color.Red;
            this.labelCalibrationNotice1.Location = new System.Drawing.Point(3, 301);
            this.labelCalibrationNotice1.Name = "labelCalibrationNotice1";
            this.labelCalibrationNotice1.Size = new System.Drawing.Size(869, 34);
            this.labelCalibrationNotice1.TabIndex = 14;
            this.labelCalibrationNotice1.Text = "하나의 장치가 완료 또는 정지 후 작업하여 주십시오!";
            this.labelCalibrationNotice1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiLblCalibrationNotice
            // 
            this.uiLblCalibrationNotice.Font = new System.Drawing.Font("맑은 고딕", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLblCalibrationNotice.ForeColor = System.Drawing.Color.Blue;
            this.uiLblCalibrationNotice.Location = new System.Drawing.Point(3, 258);
            this.uiLblCalibrationNotice.Name = "uiLblCalibrationNotice";
            this.uiLblCalibrationNotice.Size = new System.Drawing.Size(869, 35);
            this.uiLblCalibrationNotice.TabIndex = 13;
            this.uiLblCalibrationNotice.Text = "주의 : 온도계, 산소계 캘리브레이션은 동시작업은 불가합니다.";
            this.uiLblCalibrationNotice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiLblCalibrationNotice.Visible = false;
            // 
            // uiPnlN2Calib
            // 
            this.uiPnlN2Calib.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.uiPnlN2Calib.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiPnlN2Calib.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiPnlN2Calib.Controls.Add(this.uiBtnN2CalibStop);
            this.uiPnlN2Calib.Controls.Add(this.uiBtnN2CalibStart);
            this.uiPnlN2Calib.Controls.Add(this.customPanel19);
            this.uiPnlN2Calib.Curvature = 1;
            this.uiPnlN2Calib.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiPnlN2Calib.Location = new System.Drawing.Point(221, 142);
            this.uiPnlN2Calib.Name = "uiPnlN2Calib";
            this.uiPnlN2Calib.Size = new System.Drawing.Size(433, 107);
            this.uiPnlN2Calib.TabIndex = 12;
            this.uiPnlN2Calib.UseLabel = false;
            // 
            // uiBtnN2CalibStop
            // 
            this.uiBtnN2CalibStop.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtnN2CalibStop.Location = new System.Drawing.Point(233, 36);
            this.uiBtnN2CalibStop.Name = "uiBtnN2CalibStop";
            this.uiBtnN2CalibStop.Size = new System.Drawing.Size(183, 57);
            this.uiBtnN2CalibStop.TabIndex = 6;
            this.uiBtnN2CalibStop.Text = "정지";
            this.uiBtnN2CalibStop.UseVisualStyleBackColor = true;
            this.uiBtnN2CalibStop.Click += new System.EventHandler(this.uiBtn_N2CalibStop_Click);
            // 
            // uiBtnN2CalibStart
            // 
            this.uiBtnN2CalibStart.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtnN2CalibStart.Location = new System.Drawing.Point(16, 36);
            this.uiBtnN2CalibStart.Name = "uiBtnN2CalibStart";
            this.uiBtnN2CalibStart.Size = new System.Drawing.Size(183, 57);
            this.uiBtnN2CalibStart.TabIndex = 5;
            this.uiBtnN2CalibStart.Text = "시작";
            this.uiBtnN2CalibStart.UseVisualStyleBackColor = true;
            this.uiBtnN2CalibStart.Click += new System.EventHandler(this.uiBtn_N2CalibStart_Click);
            // 
            // customPanel19
            // 
            this.customPanel19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel19.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel19.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel19.Controls.Add(this.label5);
            this.customPanel19.Curvature = 1;
            this.customPanel19.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel19.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel19.Location = new System.Drawing.Point(0, 0);
            this.customPanel19.Name = "customPanel19";
            this.customPanel19.Size = new System.Drawing.Size(433, 28);
            this.customPanel19.TabIndex = 0;
            this.customPanel19.UseLabel = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(12, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(62, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "산소계";
            // 
            // uiPnlTCCalib
            // 
            this.uiPnlTCCalib.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.uiPnlTCCalib.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiPnlTCCalib.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiPnlTCCalib.Controls.Add(this.uiBtnTCCalibStop);
            this.uiPnlTCCalib.Controls.Add(this.uiBtnTCCalibStart);
            this.uiPnlTCCalib.Controls.Add(this.customPanel23);
            this.uiPnlTCCalib.Curvature = 1;
            this.uiPnlTCCalib.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiPnlTCCalib.Location = new System.Drawing.Point(221, 20);
            this.uiPnlTCCalib.Name = "uiPnlTCCalib";
            this.uiPnlTCCalib.Size = new System.Drawing.Size(433, 111);
            this.uiPnlTCCalib.TabIndex = 11;
            this.uiPnlTCCalib.UseLabel = false;
            // 
            // uiBtnTCCalibStop
            // 
            this.uiBtnTCCalibStop.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtnTCCalibStop.Location = new System.Drawing.Point(233, 36);
            this.uiBtnTCCalibStop.Name = "uiBtnTCCalibStop";
            this.uiBtnTCCalibStop.Size = new System.Drawing.Size(183, 57);
            this.uiBtnTCCalibStop.TabIndex = 4;
            this.uiBtnTCCalibStop.Text = "정지";
            this.uiBtnTCCalibStop.UseVisualStyleBackColor = true;
            this.uiBtnTCCalibStop.Click += new System.EventHandler(this.uiBtn_TCCalibStop_Click);
            // 
            // uiBtnTCCalibStart
            // 
            this.uiBtnTCCalibStart.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtnTCCalibStart.Location = new System.Drawing.Point(16, 36);
            this.uiBtnTCCalibStart.Name = "uiBtnTCCalibStart";
            this.uiBtnTCCalibStart.Size = new System.Drawing.Size(183, 57);
            this.uiBtnTCCalibStart.TabIndex = 3;
            this.uiBtnTCCalibStart.Text = "시작";
            this.uiBtnTCCalibStart.UseVisualStyleBackColor = true;
            this.uiBtnTCCalibStart.Click += new System.EventHandler(this.uiBtn_TCCalibStart_Click);
            // 
            // customPanel23
            // 
            this.customPanel23.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel23.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel23.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel23.Controls.Add(this.label8);
            this.customPanel23.Curvature = 1;
            this.customPanel23.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel23.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel23.Location = new System.Drawing.Point(0, 0);
            this.customPanel23.Name = "customPanel23";
            this.customPanel23.Size = new System.Drawing.Size(433, 28);
            this.customPanel23.TabIndex = 0;
            this.customPanel23.UseLabel = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(12, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 17);
            this.label8.TabIndex = 0;
            this.label8.Text = "온도계";
            // 
            // tabSleepMode
            // 
            this.tabSleepMode.Controls.Add(this.customPanel16);
            this.tabSleepMode.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tabSleepMode.Location = new System.Drawing.Point(4, 29);
            this.tabSleepMode.Name = "tabSleepMode";
            this.tabSleepMode.Size = new System.Drawing.Size(881, 357);
            this.tabSleepMode.TabIndex = 6;
            this.tabSleepMode.Text = "슬립모드";
            this.tabSleepMode.UseVisualStyleBackColor = true;
            // 
            // customPanel16
            // 
            this.customPanel16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel16.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel16.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel16.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel16.Controls.Add(this.customPanel22);
            this.customPanel16.Controls.Add(this.customPanel26);
            this.customPanel16.Curvature = 1;
            this.customPanel16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel16.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel16.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel16.Location = new System.Drawing.Point(0, 0);
            this.customPanel16.Name = "customPanel16";
            this.customPanel16.Size = new System.Drawing.Size(881, 357);
            this.customPanel16.TabIndex = 4;
            this.customPanel16.UseLabel = false;
            // 
            // customPanel22
            // 
            this.customPanel22.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel22.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel22.Controls.Add(this.BtnEditSleep2Recipe);
            this.customPanel22.Controls.Add(this.txtSleepLv2Interval);
            this.customPanel22.Controls.Add(this.lblSleepLv2Interval);
            this.customPanel22.Controls.Add(this.customPanel24);
            this.customPanel22.Curvature = 1;
            this.customPanel22.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel22.Location = new System.Drawing.Point(221, 178);
            this.customPanel22.Name = "customPanel22";
            this.customPanel22.Size = new System.Drawing.Size(433, 107);
            this.customPanel22.TabIndex = 12;
            this.customPanel22.UseLabel = false;
            // 
            // BtnEditSleep2Recipe
            // 
            this.BtnEditSleep2Recipe.Location = new System.Drawing.Point(322, 69);
            this.BtnEditSleep2Recipe.Name = "BtnEditSleep2Recipe";
            this.BtnEditSleep2Recipe.Size = new System.Drawing.Size(100, 23);
            this.BtnEditSleep2Recipe.TabIndex = 14;
            this.BtnEditSleep2Recipe.Text = "편집";
            this.BtnEditSleep2Recipe.UseVisualStyleBackColor = true;
            this.BtnEditSleep2Recipe.Click += new System.EventHandler(this.BtnEditSleep2Recipe_Click);
            // 
            // txtSleepLv2Interval
            // 
            this.txtSleepLv2Interval.Location = new System.Drawing.Point(322, 40);
            this.txtSleepLv2Interval.Mask = "99:99:99";
            this.txtSleepLv2Interval.Name = "txtSleepLv2Interval";
            this.txtSleepLv2Interval.ResetOnSpace = false;
            this.txtSleepLv2Interval.Size = new System.Drawing.Size(100, 31);
            this.txtSleepLv2Interval.TabIndex = 14;
            this.txtSleepLv2Interval.Text = "235959";
            this.txtSleepLv2Interval.ValidatingType = typeof(System.DateTime);
            this.txtSleepLv2Interval.TextChanged += new System.EventHandler(this.txtSleepLv2Interval_TextChanged);
            // 
            // lblSleepLv2Interval
            // 
            this.lblSleepLv2Interval.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSleepLv2Interval.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblSleepLv2Interval.Location = new System.Drawing.Point(10, 40);
            this.lblSleepLv2Interval.Margin = new System.Windows.Forms.Padding(3);
            this.lblSleepLv2Interval.Name = "lblSleepLv2Interval";
            this.lblSleepLv2Interval.Size = new System.Drawing.Size(306, 23);
            this.lblSleepLv2Interval.TabIndex = 8;
            this.lblSleepLv2Interval.Text = "지연 시간 (시:분:초)";
            this.lblSleepLv2Interval.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel24
            // 
            this.customPanel24.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel24.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel24.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel24.Controls.Add(this.lblSleepModeLv2);
            this.customPanel24.Controls.Add(this.chkSleepLv2Enabled);
            this.customPanel24.Curvature = 1;
            this.customPanel24.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel24.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel24.Location = new System.Drawing.Point(0, 0);
            this.customPanel24.Name = "customPanel24";
            this.customPanel24.Size = new System.Drawing.Size(433, 28);
            this.customPanel24.TabIndex = 0;
            this.customPanel24.UseLabel = false;
            // 
            // lblSleepModeLv2
            // 
            this.lblSleepModeLv2.AutoSize = true;
            this.lblSleepModeLv2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSleepModeLv2.Location = new System.Drawing.Point(12, 9);
            this.lblSleepModeLv2.Name = "lblSleepModeLv2";
            this.lblSleepModeLv2.Size = new System.Drawing.Size(114, 17);
            this.lblSleepModeLv2.TabIndex = 0;
            this.lblSleepModeLv2.Text = "슬립모드 Lv2";
            // 
            // chkSleepLv2Enabled
            // 
            this.chkSleepLv2Enabled.AutoSize = true;
            this.chkSleepLv2Enabled.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkSleepLv2Enabled.Location = new System.Drawing.Point(376, 5);
            this.chkSleepLv2Enabled.Name = "chkSleepLv2Enabled";
            this.chkSleepLv2Enabled.Size = new System.Drawing.Size(74, 29);
            this.chkSleepLv2Enabled.TabIndex = 9;
            this.chkSleepLv2Enabled.Text = "사용";
            this.chkSleepLv2Enabled.UseVisualStyleBackColor = true;
            this.chkSleepLv2Enabled.CheckedChanged += new System.EventHandler(this.chkSleepLv2Enabled_CheckedChanged);
            // 
            // customPanel26
            // 
            this.customPanel26.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel26.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel26.Controls.Add(this.BtnEditSleep1Recipe);
            this.customPanel26.Controls.Add(this.txtSleepLv1Interval);
            this.customPanel26.Controls.Add(this.lblSleepLv1Interval);
            this.customPanel26.Controls.Add(this.customPanel27);
            this.customPanel26.Curvature = 1;
            this.customPanel26.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel26.Location = new System.Drawing.Point(221, 61);
            this.customPanel26.Name = "customPanel26";
            this.customPanel26.Size = new System.Drawing.Size(433, 111);
            this.customPanel26.TabIndex = 11;
            this.customPanel26.UseLabel = false;
            // 
            // BtnEditSleep1Recipe
            // 
            this.BtnEditSleep1Recipe.Location = new System.Drawing.Point(322, 69);
            this.BtnEditSleep1Recipe.Name = "BtnEditSleep1Recipe";
            this.BtnEditSleep1Recipe.Size = new System.Drawing.Size(100, 23);
            this.BtnEditSleep1Recipe.TabIndex = 14;
            this.BtnEditSleep1Recipe.Text = "편집";
            this.BtnEditSleep1Recipe.UseVisualStyleBackColor = true;
            this.BtnEditSleep1Recipe.Click += new System.EventHandler(this.BtnEditSleep1Recipe_Click);
            // 
            // txtSleepLv1Interval
            // 
            this.txtSleepLv1Interval.BackColor = System.Drawing.SystemColors.Window;
            this.txtSleepLv1Interval.Location = new System.Drawing.Point(322, 40);
            this.txtSleepLv1Interval.Mask = "99:99:99";
            this.txtSleepLv1Interval.Name = "txtSleepLv1Interval";
            this.txtSleepLv1Interval.ResetOnSpace = false;
            this.txtSleepLv1Interval.Size = new System.Drawing.Size(100, 31);
            this.txtSleepLv1Interval.TabIndex = 15;
            this.txtSleepLv1Interval.Text = "235959";
            this.txtSleepLv1Interval.ValidatingType = typeof(System.DateTime);
            this.txtSleepLv1Interval.TextChanged += new System.EventHandler(this.txtSleepLv1Interval_TextChanged);
            // 
            // lblSleepLv1Interval
            // 
            this.lblSleepLv1Interval.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSleepLv1Interval.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblSleepLv1Interval.Location = new System.Drawing.Point(14, 40);
            this.lblSleepLv1Interval.Margin = new System.Windows.Forms.Padding(3);
            this.lblSleepLv1Interval.Name = "lblSleepLv1Interval";
            this.lblSleepLv1Interval.Size = new System.Drawing.Size(302, 23);
            this.lblSleepLv1Interval.TabIndex = 3;
            this.lblSleepLv1Interval.Text = "지연 시간 (시:분:초)";
            this.lblSleepLv1Interval.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel27
            // 
            this.customPanel27.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel27.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel27.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel27.Controls.Add(this.chkSleepLv1Enabled);
            this.customPanel27.Controls.Add(this.lblSleepModeLv1);
            this.customPanel27.Curvature = 1;
            this.customPanel27.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel27.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel27.Location = new System.Drawing.Point(0, 0);
            this.customPanel27.Name = "customPanel27";
            this.customPanel27.Size = new System.Drawing.Size(433, 28);
            this.customPanel27.TabIndex = 0;
            this.customPanel27.UseLabel = false;
            // 
            // chkSleepLv1Enabled
            // 
            this.chkSleepLv1Enabled.AutoSize = true;
            this.chkSleepLv1Enabled.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkSleepLv1Enabled.Location = new System.Drawing.Point(376, 5);
            this.chkSleepLv1Enabled.Name = "chkSleepLv1Enabled";
            this.chkSleepLv1Enabled.Size = new System.Drawing.Size(74, 29);
            this.chkSleepLv1Enabled.TabIndex = 4;
            this.chkSleepLv1Enabled.Text = "사용";
            this.chkSleepLv1Enabled.UseVisualStyleBackColor = true;
            this.chkSleepLv1Enabled.CheckedChanged += new System.EventHandler(this.chkSleepLv1Enabled_CheckedChanged);
            // 
            // lblSleepModeLv1
            // 
            this.lblSleepModeLv1.AutoSize = true;
            this.lblSleepModeLv1.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblSleepModeLv1.Location = new System.Drawing.Point(12, 9);
            this.lblSleepModeLv1.Name = "lblSleepModeLv1";
            this.lblSleepModeLv1.Size = new System.Drawing.Size(114, 17);
            this.lblSleepModeLv1.TabIndex = 0;
            this.lblSleepModeLv1.Text = "슬립모드 Lv1";
            // 
            // tabRPMS
            // 
            this.tabRPMS.Controls.Add(this.customPanel32);
            this.tabRPMS.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tabRPMS.Location = new System.Drawing.Point(4, 29);
            this.tabRPMS.Name = "tabRPMS";
            this.tabRPMS.Size = new System.Drawing.Size(881, 357);
            this.tabRPMS.TabIndex = 7;
            this.tabRPMS.Text = "BM 모니터";
            this.tabRPMS.UseVisualStyleBackColor = true;
            // 
            // customPanel32
            // 
            this.customPanel32.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel32.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel32.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel32.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel32.Controls.Add(this.customPanel33);
            this.customPanel32.Controls.Add(this.customPanel35);
            this.customPanel32.Controls.Add(this.customPanel37);
            this.customPanel32.Curvature = 1;
            this.customPanel32.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel32.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel32.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel32.Location = new System.Drawing.Point(0, 0);
            this.customPanel32.Name = "customPanel32";
            this.customPanel32.Size = new System.Drawing.Size(881, 357);
            this.customPanel32.TabIndex = 5;
            this.customPanel32.UseLabel = false;
            // 
            // customPanel33
            // 
            this.customPanel33.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel33.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel33.Controls.Add(this.RPMS_pnlLcls);
            this.customPanel33.Controls.Add(this.customPanel34);
            this.customPanel33.Curvature = 1;
            this.customPanel33.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel33.Location = new System.Drawing.Point(16, 244);
            this.customPanel33.Name = "customPanel33";
            this.customPanel33.Size = new System.Drawing.Size(847, 107);
            this.customPanel33.TabIndex = 13;
            this.customPanel33.UseLabel = false;
            // 
            // RPMS_pnlLcls
            // 
            this.RPMS_pnlLcls.ColumnCount = 1;
            this.RPMS_pnlLcls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlLcls.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.RPMS_pnlLcls.Location = new System.Drawing.Point(14, 34);
            this.RPMS_pnlLcls.Name = "RPMS_pnlLcls";
            this.RPMS_pnlLcls.RowCount = 2;
            this.RPMS_pnlLcls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlLcls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlLcls.Size = new System.Drawing.Size(817, 68);
            this.RPMS_pnlLcls.TabIndex = 1;
            // 
            // customPanel34
            // 
            this.customPanel34.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel34.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel34.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel34.Controls.Add(this.RPMS_btnAllApplyLcl);
            this.customPanel34.Controls.Add(this.txtAllApplyBmmLcl);
            this.customPanel34.Controls.Add(this.RPMS_lblLcls);
            this.customPanel34.Curvature = 1;
            this.customPanel34.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel34.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel34.Location = new System.Drawing.Point(0, 0);
            this.customPanel34.Name = "customPanel34";
            this.customPanel34.Size = new System.Drawing.Size(847, 28);
            this.customPanel34.TabIndex = 0;
            this.customPanel34.UseLabel = false;
            // 
            // RPMS_btnAllApplyLcl
            // 
            this.RPMS_btnAllApplyLcl.Location = new System.Drawing.Point(726, 3);
            this.RPMS_btnAllApplyLcl.Name = "RPMS_btnAllApplyLcl";
            this.RPMS_btnAllApplyLcl.Size = new System.Drawing.Size(105, 23);
            this.RPMS_btnAllApplyLcl.TabIndex = 3;
            this.RPMS_btnAllApplyLcl.Text = "모두 적용";
            this.RPMS_btnAllApplyLcl.UseVisualStyleBackColor = true;
            this.RPMS_btnAllApplyLcl.Click += new System.EventHandler(this.RPMS_BtnAllApplyBmmLcl_Click);
            // 
            // txtAllApplyBmmLcl
            // 
            this.txtAllApplyBmmLcl.Location = new System.Drawing.Point(620, 3);
            this.txtAllApplyBmmLcl.Name = "txtAllApplyBmmLcl";
            this.txtAllApplyBmmLcl.Size = new System.Drawing.Size(100, 31);
            this.txtAllApplyBmmLcl.TabIndex = 2;
            // 
            // RPMS_lblLcls
            // 
            this.RPMS_lblLcls.AutoSize = true;
            this.RPMS_lblLcls.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RPMS_lblLcls.Location = new System.Drawing.Point(12, 9);
            this.RPMS_lblLcls.Name = "RPMS_lblLcls";
            this.RPMS_lblLcls.Size = new System.Drawing.Size(62, 17);
            this.RPMS_lblLcls.TabIndex = 0;
            this.RPMS_lblLcls.Text = "하한값";
            // 
            // customPanel35
            // 
            this.customPanel35.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel35.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel35.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel35.Controls.Add(this.RPMS_pnlUcls);
            this.customPanel35.Controls.Add(this.customPanel36);
            this.customPanel35.Curvature = 1;
            this.customPanel35.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel35.Location = new System.Drawing.Point(16, 131);
            this.customPanel35.Name = "customPanel35";
            this.customPanel35.Size = new System.Drawing.Size(847, 107);
            this.customPanel35.TabIndex = 12;
            this.customPanel35.UseLabel = false;
            // 
            // RPMS_pnlUcls
            // 
            this.RPMS_pnlUcls.ColumnCount = 1;
            this.RPMS_pnlUcls.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlUcls.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.RPMS_pnlUcls.Location = new System.Drawing.Point(14, 34);
            this.RPMS_pnlUcls.Name = "RPMS_pnlUcls";
            this.RPMS_pnlUcls.RowCount = 2;
            this.RPMS_pnlUcls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlUcls.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlUcls.Size = new System.Drawing.Size(817, 68);
            this.RPMS_pnlUcls.TabIndex = 1;
            // 
            // customPanel36
            // 
            this.customPanel36.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel36.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel36.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel36.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel36.Controls.Add(this.RPMS_btnAllApplyUcl);
            this.customPanel36.Controls.Add(this.txtAllApplyBmmUcl);
            this.customPanel36.Controls.Add(this.RPMS_lblUcls);
            this.customPanel36.Curvature = 1;
            this.customPanel36.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel36.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel36.Location = new System.Drawing.Point(0, 0);
            this.customPanel36.Name = "customPanel36";
            this.customPanel36.Size = new System.Drawing.Size(847, 28);
            this.customPanel36.TabIndex = 0;
            this.customPanel36.UseLabel = false;
            // 
            // RPMS_btnAllApplyUcl
            // 
            this.RPMS_btnAllApplyUcl.Location = new System.Drawing.Point(726, 3);
            this.RPMS_btnAllApplyUcl.Name = "RPMS_btnAllApplyUcl";
            this.RPMS_btnAllApplyUcl.Size = new System.Drawing.Size(105, 23);
            this.RPMS_btnAllApplyUcl.TabIndex = 2;
            this.RPMS_btnAllApplyUcl.Text = "모두 적용";
            this.RPMS_btnAllApplyUcl.UseVisualStyleBackColor = true;
            this.RPMS_btnAllApplyUcl.Click += new System.EventHandler(this.RPMS_BtnAllApplyBmmUcl_Click);
            // 
            // txtAllApplyBmmUcl
            // 
            this.txtAllApplyBmmUcl.Location = new System.Drawing.Point(620, 3);
            this.txtAllApplyBmmUcl.Name = "txtAllApplyBmmUcl";
            this.txtAllApplyBmmUcl.Size = new System.Drawing.Size(100, 31);
            this.txtAllApplyBmmUcl.TabIndex = 1;
            // 
            // RPMS_lblUcls
            // 
            this.RPMS_lblUcls.AutoSize = true;
            this.RPMS_lblUcls.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RPMS_lblUcls.Location = new System.Drawing.Point(12, 9);
            this.RPMS_lblUcls.Name = "RPMS_lblUcls";
            this.RPMS_lblUcls.Size = new System.Drawing.Size(62, 17);
            this.RPMS_lblUcls.TabIndex = 0;
            this.RPMS_lblUcls.Text = "상한값";
            // 
            // customPanel37
            // 
            this.customPanel37.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel37.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel37.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel37.Controls.Add(this.RPMS_pnlSets);
            this.customPanel37.Controls.Add(this.customPanel38);
            this.customPanel37.Curvature = 1;
            this.customPanel37.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel37.Location = new System.Drawing.Point(16, 14);
            this.customPanel37.Name = "customPanel37";
            this.customPanel37.Size = new System.Drawing.Size(847, 107);
            this.customPanel37.TabIndex = 11;
            this.customPanel37.UseLabel = false;
            // 
            // RPMS_pnlSets
            // 
            this.RPMS_pnlSets.ColumnCount = 1;
            this.RPMS_pnlSets.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlSets.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.AddColumns;
            this.RPMS_pnlSets.Location = new System.Drawing.Point(14, 35);
            this.RPMS_pnlSets.Name = "RPMS_pnlSets";
            this.RPMS_pnlSets.RowCount = 2;
            this.RPMS_pnlSets.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlSets.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.RPMS_pnlSets.Size = new System.Drawing.Size(817, 68);
            this.RPMS_pnlSets.TabIndex = 1;
            // 
            // customPanel38
            // 
            this.customPanel38.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel38.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel38.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel38.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel38.Controls.Add(this.RPMS_ChkUseBot);
            this.customPanel38.Controls.Add(this.RPMS_chkHideValues);
            this.customPanel38.Controls.Add(this.RPMS_chkEnableCoolMotors);
            this.customPanel38.Controls.Add(this.RPMS_chkHideUI);
            this.customPanel38.Controls.Add(this.RPMS_lblSets);
            this.customPanel38.Curvature = 1;
            this.customPanel38.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel38.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel38.Location = new System.Drawing.Point(0, 0);
            this.customPanel38.Name = "customPanel38";
            this.customPanel38.Size = new System.Drawing.Size(847, 28);
            this.customPanel38.TabIndex = 0;
            this.customPanel38.UseLabel = false;
            // 
            // RPMS_ChkUseBot
            // 
            this.RPMS_ChkUseBot.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RPMS_ChkUseBot.Location = new System.Drawing.Point(501, 0);
            this.RPMS_ChkUseBot.Name = "RPMS_ChkUseBot";
            this.RPMS_ChkUseBot.Size = new System.Drawing.Size(142, 28);
            this.RPMS_ChkUseBot.TabIndex = 8;
            this.RPMS_ChkUseBot.Text = "Use Bottom";
            this.RPMS_ChkUseBot.UseVisualStyleBackColor = true;
            this.RPMS_ChkUseBot.CheckedChanged += new System.EventHandler(this.RPMS_ChkUseBot_CheckedChanged);
            // 
            // RPMS_chkHideValues
            // 
            this.RPMS_chkHideValues.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RPMS_chkHideValues.Location = new System.Drawing.Point(349, 0);
            this.RPMS_chkHideValues.Name = "RPMS_chkHideValues";
            this.RPMS_chkHideValues.Size = new System.Drawing.Size(146, 28);
            this.RPMS_chkHideValues.TabIndex = 7;
            this.RPMS_chkHideValues.Text = "Hide Values";
            this.RPMS_chkHideValues.UseVisualStyleBackColor = true;
            // 
            // RPMS_chkEnableCoolMotors
            // 
            this.RPMS_chkEnableCoolMotors.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RPMS_chkEnableCoolMotors.Location = new System.Drawing.Point(183, 0);
            this.RPMS_chkEnableCoolMotors.Name = "RPMS_chkEnableCoolMotors";
            this.RPMS_chkEnableCoolMotors.Size = new System.Drawing.Size(160, 28);
            this.RPMS_chkEnableCoolMotors.TabIndex = 6;
            this.RPMS_chkEnableCoolMotors.Text = "Use Cool Zones";
            this.RPMS_chkEnableCoolMotors.UseVisualStyleBackColor = true;
            this.RPMS_chkEnableCoolMotors.CheckedChanged += new System.EventHandler(this.RPMS_ChkEnableCoolMotors_CheckedChanged);
            // 
            // RPMS_chkHideUI
            // 
            this.RPMS_chkHideUI.AutoSize = true;
            this.RPMS_chkHideUI.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.RPMS_chkHideUI.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RPMS_chkHideUI.Location = new System.Drawing.Point(761, 5);
            this.RPMS_chkHideUI.Name = "RPMS_chkHideUI";
            this.RPMS_chkHideUI.Size = new System.Drawing.Size(103, 29);
            this.RPMS_chkHideUI.TabIndex = 5;
            this.RPMS_chkHideUI.Text = "Hide UI";
            this.RPMS_chkHideUI.UseVisualStyleBackColor = true;
            // 
            // RPMS_lblSets
            // 
            this.RPMS_lblSets.AutoSize = true;
            this.RPMS_lblSets.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.RPMS_lblSets.Location = new System.Drawing.Point(12, 9);
            this.RPMS_lblSets.Name = "RPMS_lblSets";
            this.RPMS_lblSets.Size = new System.Drawing.Size(104, 17);
            this.RPMS_lblSets.TabIndex = 0;
            this.RPMS_lblSets.Text = "인버터 매칭";
            // 
            // tabHoMonitor
            // 
            this.tabHoMonitor.Controls.Add(this.customPanel39);
            this.tabHoMonitor.Location = new System.Drawing.Point(4, 29);
            this.tabHoMonitor.Name = "tabHoMonitor";
            this.tabHoMonitor.Padding = new System.Windows.Forms.Padding(3);
            this.tabHoMonitor.Size = new System.Drawing.Size(881, 357);
            this.tabHoMonitor.TabIndex = 8;
            this.tabHoMonitor.Text = "HO 모니터";
            this.tabHoMonitor.UseVisualStyleBackColor = true;
            // 
            // customPanel39
            // 
            this.customPanel39.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel39.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel39.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel39.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel39.Controls.Add(this.customPanel44);
            this.customPanel39.Curvature = 1;
            this.customPanel39.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel39.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel39.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel39.Location = new System.Drawing.Point(3, 3);
            this.customPanel39.Name = "customPanel39";
            this.customPanel39.Size = new System.Drawing.Size(875, 351);
            this.customPanel39.TabIndex = 5;
            this.customPanel39.UseLabel = false;
            // 
            // customPanel44
            // 
            this.customPanel44.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel44.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel44.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel44.Controls.Add(this.HO_chkHideUI);
            this.customPanel44.Controls.Add(this.customPanel45);
            this.customPanel44.Curvature = 1;
            this.customPanel44.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel44.Location = new System.Drawing.Point(216, 108);
            this.customPanel44.Name = "customPanel44";
            this.customPanel44.Size = new System.Drawing.Size(400, 64);
            this.customPanel44.TabIndex = 11;
            this.customPanel44.UseLabel = false;
            // 
            // HO_chkHideUI
            // 
            this.HO_chkHideUI.AutoSize = true;
            this.HO_chkHideUI.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.HO_chkHideUI.Location = new System.Drawing.Point(27, 34);
            this.HO_chkHideUI.Name = "HO_chkHideUI";
            this.HO_chkHideUI.Size = new System.Drawing.Size(103, 29);
            this.HO_chkHideUI.TabIndex = 6;
            this.HO_chkHideUI.Text = "Hide UI";
            this.HO_chkHideUI.UseVisualStyleBackColor = true;
            // 
            // customPanel45
            // 
            this.customPanel45.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel45.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel45.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel45.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel45.Controls.Add(this.HO_lblOption);
            this.customPanel45.Curvature = 1;
            this.customPanel45.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel45.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel45.Location = new System.Drawing.Point(0, 0);
            this.customPanel45.Name = "customPanel45";
            this.customPanel45.Size = new System.Drawing.Size(400, 28);
            this.customPanel45.TabIndex = 0;
            this.customPanel45.UseLabel = false;
            // 
            // HO_lblOption
            // 
            this.HO_lblOption.AutoSize = true;
            this.HO_lblOption.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.HO_lblOption.Location = new System.Drawing.Point(12, 9);
            this.HO_lblOption.Name = "HO_lblOption";
            this.HO_lblOption.Size = new System.Drawing.Size(134, 17);
            this.HO_lblOption.TabIndex = 0;
            this.HO_lblOption.Text = "HO 모니터 옵션";
            // 
            // AdvancedForm
            // 
            this.AcceptButton = this.btnAccept;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(913, 457);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnAccept);
            this.Controls.Add(this.tabControl);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdvancedForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "고급";
            this.Shown += new System.EventHandler(this.FrmAdvancedSettings_Shown);
            this.tabControl.ResumeLayout(false);
            this.TabControl_Advance_AutoStopTime.ResumeLayout(false);
            this.customPanel1.ResumeLayout(false);
            this.customPanel49.ResumeLayout(false);
            this.customPanel49.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumStabilizationTime)).EndInit();
            this.customPanel50.ResumeLayout(false);
            this.customPanel50.PerformLayout();
            this.pnlN2QuickChargeSettings.ResumeLayout(false);
            this.pnlN2QuickChargeSettings.PerformLayout();
            this.customPanel25.ResumeLayout(false);
            this.pnlN2BlockTimeSettings.ResumeLayout(false);
            this.pnlN2BlockTimeSettings.PerformLayout();
            this.customPanel28.ResumeLayout(false);
            this.customPanel28.PerformLayout();
            this.customPanel3.ResumeLayout(false);
            this.customPanel3.PerformLayout();
            this.customPanel6.ResumeLayout(false);
            this.customPanel6.PerformLayout();
            this.customPanel4.ResumeLayout(false);
            this.customPanel4.PerformLayout();
            this.customPanel5.ResumeLayout(false);
            this.customPanel5.PerformLayout();
            this.TabControl_Advance_ReservStart.ResumeLayout(false);
            this.customPanel7.ResumeLayout(false);
            this.customPanel8.ResumeLayout(false);
            this.customPanel8.PerformLayout();
            this.customPanel9.ResumeLayout(false);
            this.customPanel9.PerformLayout();
            this.TabControl_Advance_HeaterStop.ResumeLayout(false);
            this.customPanel10.ResumeLayout(false);
            this.customPanel11.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.customPanel12.ResumeLayout(false);
            this.customPanel12.PerformLayout();
            this.TabControl_Advance_DropOffsetEtc.ResumeLayout(false);
            this.customPanel13.ResumeLayout(false);
            this.customPanel20.ResumeLayout(false);
            this.customPanel20.PerformLayout();
            this.customPanel21.ResumeLayout(false);
            this.customPanel21.PerformLayout();
            this.customPanel17.ResumeLayout(false);
            this.customPanel17.PerformLayout();
            this.customPanel18.ResumeLayout(false);
            this.customPanel18.PerformLayout();
            this.customPanel14.ResumeLayout(false);
            this.customPanel14.PerformLayout();
            this.customPanel15.ResumeLayout(false);
            this.customPanel15.PerformLayout();
            this.TabSmema.ResumeLayout(false);
            this.customPanel29.ResumeLayout(false);
            this.customPanel30.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.NumActiveDurationOfBwdBA0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumActiveDurationOfBwdBA1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumActiveDurationOfBwdBA2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumActiveDurationOfBwdBA3)).EndInit();
            this.customPanel31.ResumeLayout(false);
            this.customPanel31.PerformLayout();
            this.tabPage1.ResumeLayout(false);
            this.customPanel2.ResumeLayout(false);
            this.uiPnlN2Calib.ResumeLayout(false);
            this.customPanel19.ResumeLayout(false);
            this.customPanel19.PerformLayout();
            this.uiPnlTCCalib.ResumeLayout(false);
            this.customPanel23.ResumeLayout(false);
            this.customPanel23.PerformLayout();
            this.tabSleepMode.ResumeLayout(false);
            this.customPanel16.ResumeLayout(false);
            this.customPanel22.ResumeLayout(false);
            this.customPanel22.PerformLayout();
            this.customPanel24.ResumeLayout(false);
            this.customPanel24.PerformLayout();
            this.customPanel26.ResumeLayout(false);
            this.customPanel26.PerformLayout();
            this.customPanel27.ResumeLayout(false);
            this.customPanel27.PerformLayout();
            this.tabRPMS.ResumeLayout(false);
            this.customPanel32.ResumeLayout(false);
            this.customPanel33.ResumeLayout(false);
            this.customPanel34.ResumeLayout(false);
            this.customPanel34.PerformLayout();
            this.customPanel35.ResumeLayout(false);
            this.customPanel36.ResumeLayout(false);
            this.customPanel36.PerformLayout();
            this.customPanel37.ResumeLayout(false);
            this.customPanel38.ResumeLayout(false);
            this.customPanel38.PerformLayout();
            this.tabHoMonitor.ResumeLayout(false);
            this.customPanel39.ResumeLayout(false);
            this.customPanel44.ResumeLayout(false);
            this.customPanel44.PerformLayout();
            this.customPanel45.ResumeLayout(false);
            this.customPanel45.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabPage TabControl_Advance_DropOffsetEtc;
        private System.Windows.Forms.TabPage TabControl_Advance_HeaterStop;
        private System.Windows.Forms.TabPage TabControl_Advance_ReservStart;
        private System.Windows.Forms.TabPage TabControl_Advance_AutoStopTime;
        private System.Windows.Forms.CustomTabControl tabControl;
        private NamkangControls.CustomPanel customPanel1;
        private NamkangControls.CustomPanel customPanel4;
        private System.Windows.Forms.Label label_Advance_TabAutoStopTime_Notice;
        private NamkangControls.CustomPanel customPanel5;
        private System.Windows.Forms.Label label_Advance_TabAutoStopTime_AutoStopTime;
        private System.Windows.Forms.Label label2;
        private NamkangControls.CustomPanel customPanel13;
        private NamkangControls.CustomPanel customPanel14;
        private System.Windows.Forms.Label LblPulsePerRotation;
        private System.Windows.Forms.Label LblConveyorLength;
        private NamkangControls.CustomPanel customPanel15;
        private System.Windows.Forms.Label label_Advance_DropOffsetEtc_SensorPeriod;
        private NamkangControls.CustomPanel customPanel10;
        private NamkangControls.CustomPanel customPanel11;
        private NamkangControls.CustomPanel customPanel12;
        private System.Windows.Forms.Label label_TabHeaterStop_HeaterStopSetting;
        private NamkangControls.CustomPanel customPanel7;
        private NamkangControls.CustomPanel customPanel8;
        private System.Windows.Forms.Label label_Advance_TabReservStart_Time;
        private System.Windows.Forms.Label label_Advance_TabReservStart_Notice;
        private NamkangControls.CustomPanel customPanel9;
        private System.Windows.Forms.Label label_Advance_TabReservStart_ReservStart;
        private System.Windows.Forms.Button button_Advance_TabReservStart_Saterday;
        private System.Windows.Forms.Button button_Advance_TabReservStart_Friday;
        private System.Windows.Forms.Button button_Advance_TabReservStart_Thursday;
        private System.Windows.Forms.Button button_Advance_TabReservStart_Wednesday;
        private System.Windows.Forms.Button button_Advance_TabReservStart_Tuesday;
        private System.Windows.Forms.Button button_Advance_TabReservStart_Monday;
        private System.Windows.Forms.Button button_Advance_TabReservStart_Sunday;
        private System.Windows.Forms.TextBox textSAT;
        private System.Windows.Forms.TextBox textFRI;
        private System.Windows.Forms.TextBox textTHU;
        private System.Windows.Forms.TextBox textWED;
        private System.Windows.Forms.TextBox textTUE;
        private System.Windows.Forms.TextBox textMON;
        private System.Windows.Forms.TextBox textSUN;
        private System.Windows.Forms.Label label_Advance_TabReservStart_DayOfWeek;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label_TabHeaterStop_TempLimitTime;
        private System.Windows.Forms.Label label_TabHeaterStop_TempLimitTime_Notice;
        private System.Windows.Forms.Label label_TabHeaterStop_HeaterStopSetting_Notice;
        private System.Windows.Forms.Label label_TabHeaterStop_PcbDropTime;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Label Label27;
        private System.Windows.Forms.Label Label29;
        private NamkangControls.NTextBox textAutoStopTime;
        private NamkangControls.NTextBox textPcbDropTime;
        private NamkangControls.NTextBox textTempLimitTime;
        private System.Windows.Forms.RadioButton radioPDTOn;
        private System.Windows.Forms.RadioButton radioPDTOff;
        private System.Windows.Forms.RadioButton radioTLTOn;
        private System.Windows.Forms.RadioButton radioTLTOff;
        private NamkangControls.NTextBox TxtPulsePerRotation;
        private NamkangControls.NTextBox TxtConveyorLength;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox1;
        private NamkangControls.CustomPanel customPanel17;
        private NamkangControls.NTextBox txtCvwTolerance;
        private NamkangControls.NTextBox txtCvwOffset;
        private System.Windows.Forms.Label LblCvwTolerance;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label LblCvwOffset;
        private NamkangControls.CustomPanel customPanel18;
        private System.Windows.Forms.Label LblCvwSettings;
        private NamkangControls.CustomPanel customPanel3;
        private System.Windows.Forms.Button button_Advance_TabAutoStopTime_Partial_ChangePartial;
        private System.Windows.Forms.ComboBox combobox_Advance_TabAutoStopTime_Partial_PartialStep;
        private System.Windows.Forms.CheckBox checkbox_Advance_TabAutoStopTime_Partial_PartialUse;
        private System.Windows.Forms.Label label_Advance_TabAutoStopTime_Partial_PartialStep;
        private System.Windows.Forms.Label label_Advance_TabAutoStopTime_Partial_Partial;
        private NamkangControls.CustomPanel customPanel6;
        private System.Windows.Forms.Label label_Advance_TabAutoStopTime_Partial;
        private NamkangControls.CustomPanel customPanel20;
        private System.Windows.Forms.CheckBox label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzerUse;
        private System.Windows.Forms.CheckBox checkbox_Advance_DropOffsetEtc_EtcSetting_CVBuzzerUse;
        private System.Windows.Forms.Label label_Advance_DropOffsetEtc_EtcSetting_CoverBuzzer;
        private System.Windows.Forms.Label label_Advance_DropOffsetEtc_EtcSetting_CVBuzzer;
        private NamkangControls.CustomPanel customPanel21;
        private System.Windows.Forms.Label label_Advance_DropOffsetEtc_OtherSetting;
        private System.Windows.Forms.Label labelAutoLogout;
        private NamkangControls.NTextBox textAutoLogOut;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage1;
        private NamkangControls.CustomPanel customPanel2;
        private NamkangControls.CustomPanel uiPnlN2Calib;
        private System.Windows.Forms.Button uiBtnN2CalibStop;
        private System.Windows.Forms.Button uiBtnN2CalibStart;
        private NamkangControls.CustomPanel customPanel19;
        private System.Windows.Forms.Label label5;
        private NamkangControls.CustomPanel uiPnlTCCalib;
        private System.Windows.Forms.Button uiBtnTCCalibStop;
        private System.Windows.Forms.Button uiBtnTCCalibStart;
        private NamkangControls.CustomPanel customPanel23;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label uiLblCalibrationNotice;
        private System.Windows.Forms.Label labelCalibrationNotice1;
        private NamkangControls.CustomPanel pnlN2BlockTimeSettings;
        private System.Windows.Forms.Label label15;
        private NamkangControls.NTextBox uiTxtN2BlockTime;
        private NamkangControls.CustomPanel customPanel28;
        private System.Windows.Forms.Label label_Setup_TabN2Air_Info_N2BlockTime;
        private NamkangControls.CustomPanel pnlN2QuickChargeSettings;
        private NamkangControls.CustomPanel customPanel25;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.CheckBox checkQuickCharge;
        private System.Windows.Forms.CheckBox uiChkUseN2Block;
        private NamkangControls.NTextBox txtAcwToleranceValue;
        private System.Windows.Forms.Label uiAcwToleranceUnit;
        private System.Windows.Forms.Label LblAcwTolerance;
        private NamkangControls.NTextBox txtAcwOffsetValue;
        private System.Windows.Forms.Label uiAcwOffsetUnit;
        private System.Windows.Forms.Label LblAcwOffset;
        private System.Windows.Forms.TabPage tabSleepMode;
        private NamkangControls.CustomPanel customPanel16;
        private NamkangControls.CustomPanel customPanel22;
        private NamkangControls.CustomPanel customPanel24;
        private System.Windows.Forms.Label lblSleepModeLv2;
        private NamkangControls.CustomPanel customPanel26;
        private NamkangControls.CustomPanel customPanel27;
        private System.Windows.Forms.Label lblSleepModeLv1;
        private System.Windows.Forms.Label lblSleepLv1Interval;
        private System.Windows.Forms.CheckBox chkSleepLv1Enabled;
        private System.Windows.Forms.CheckBox chkSleepLv2Enabled;
        private System.Windows.Forms.Label lblSleepLv2Interval;
        private System.Windows.Forms.MaskedTextBox txtSleepLv2Interval;
        private System.Windows.Forms.MaskedTextBox txtSleepLv1Interval;
        private System.Windows.Forms.TabPage tabRPMS;
        private NamkangControls.CustomPanel customPanel32;
        private NamkangControls.CustomPanel customPanel33;
        private NamkangControls.CustomPanel customPanel34;
        private System.Windows.Forms.Label RPMS_lblLcls;
        private NamkangControls.CustomPanel customPanel35;
        private NamkangControls.CustomPanel customPanel36;
        private System.Windows.Forms.Label RPMS_lblUcls;
        private NamkangControls.CustomPanel customPanel37;
        private System.Windows.Forms.TableLayoutPanel RPMS_pnlSets;
        private NamkangControls.CustomPanel customPanel38;
        private System.Windows.Forms.Label RPMS_lblSets;
        private System.Windows.Forms.TableLayoutPanel RPMS_pnlLcls;
        private System.Windows.Forms.TableLayoutPanel RPMS_pnlUcls;
        private System.Windows.Forms.Button RPMS_btnAllApplyLcl;
        private System.Windows.Forms.TextBox txtAllApplyBmmLcl;
        private System.Windows.Forms.Button RPMS_btnAllApplyUcl;
        private System.Windows.Forms.TextBox txtAllApplyBmmUcl;
        private System.Windows.Forms.CheckBox RPMS_chkHideUI;
        private System.Windows.Forms.TabPage tabHoMonitor;
        private NamkangControls.CustomPanel customPanel39;
        private NamkangControls.CustomPanel customPanel44;
        private System.Windows.Forms.CheckBox HO_chkHideUI;
        private NamkangControls.CustomPanel customPanel45;
        private System.Windows.Forms.Label HO_lblOption;
        private System.Windows.Forms.CheckBox RPMS_chkEnableCoolMotors;
        private System.Windows.Forms.CheckBox RPMS_chkHideValues;
        private System.Windows.Forms.Button BtnEditSleep2Recipe;
        private System.Windows.Forms.Button BtnEditSleep1Recipe;
        private System.Windows.Forms.CheckBox RPMS_ChkUseBot;
        private NamkangControls.NTextBox TxtDistancePerRotation;
        private System.Windows.Forms.Label Label28;
        private System.Windows.Forms.Label LblDistancePerRotation;
        private TsmReference.TTextBox TxtStandbyDelayCheckTime;
        private System.Windows.Forms.Label LblTemperatureStabilizationDelayCheckTime;
        private System.Windows.Forms.Label LblStandbyDelayCheckTimeUnit;
        private System.Windows.Forms.TabPage TabSmema;
        private NamkangControls.CustomPanel customPanel29;
        private NamkangControls.CustomPanel customPanel30;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label LblActiveDurationUnitOfBwdBA0;
        private System.Windows.Forms.Label LblActiveDurationNameOfBwdBA0;
        private System.Windows.Forms.NumericUpDown NumActiveDurationOfBwdBA0;
        private System.Windows.Forms.Label LblActiveDurationNameOfBwdBA1;
        private System.Windows.Forms.Label LblActiveDurationNameOfBwdBA2;
        private System.Windows.Forms.Label LblActiveDurationNameOfBwdBA3;
        private System.Windows.Forms.Label LblActiveDurationUnitOfBwdBA1;
        private System.Windows.Forms.Label LblActiveDurationUnitOfBwdBA2;
        private System.Windows.Forms.Label LblActiveDurationUnitOfBwdBA3;
        private System.Windows.Forms.NumericUpDown NumActiveDurationOfBwdBA1;
        private System.Windows.Forms.NumericUpDown NumActiveDurationOfBwdBA2;
        private System.Windows.Forms.NumericUpDown NumActiveDurationOfBwdBA3;
        private NamkangControls.CustomPanel customPanel31;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label11;
        private NamkangControls.CustomPanel customPanel49;
        private System.Windows.Forms.NumericUpDown NumStabilizationTime;
        private System.Windows.Forms.CheckBox ChkUseStabilizationTime;
        private NamkangControls.CustomPanel customPanel50;
        private System.Windows.Forms.Label LblStabilizationTime;
        private System.Windows.Forms.Label label12;
    }
}