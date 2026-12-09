namespace N2Balance.UI
{
    partial class N2BalanceOperationForm
    {
        /// <summary>
        /// WinForms Designer에서 사용하는 컨테이너.
        /// 폼에 올라간 컨트롤 리소스 정리용이다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private NamkangControls.CustomPanel pnlRoot;

        private NamkangControls.CustomPanel pnlN2Supply;
        private NamkangControls.CustomPanel pnlN2SupplyHeader;
        private System.Windows.Forms.Label lblN2SupplyTitle;
        private System.Windows.Forms.CheckBox chkN2In;

        private NamkangControls.CustomPanel pnlN2FlowRate;
        private NamkangControls.CustomPanel pnlN2FlowRateHeader;
        private System.Windows.Forms.Label lblN2FlowRateTitle;

        private NamkangControls.CustomPanel pnlN2Pressure;
        private NamkangControls.CustomPanel pnlN2PressureHeader;
        private System.Windows.Forms.Label lblN2PressureHeader;
        private System.Windows.Forms.Label lblN2Pressure;
        private System.Windows.Forms.Label lblN2PressureUnit;

        private NamkangControls.CustomPanel pnlFrontZoneFlowRate;
        private NamkangControls.CustomPanel pnlFrontZoneFlowRateHeader;
        private System.Windows.Forms.CheckBox chkFrontZoneFlowRate;
        private System.Windows.Forms.Label lblFrontZoneSvTitle;
        private System.Windows.Forms.TextBox txtFrontZoneFlowRateSv;
        private System.Windows.Forms.Label lblFrontZonePvTitle;
        private System.Windows.Forms.Label lblFrontZoneFlowRatePv;
        private System.Windows.Forms.Label lblFrontZoneUnit;

        private NamkangControls.CustomPanel pnlExitZoneFlowRate;
        private NamkangControls.CustomPanel pnlExitZoneFlowRateHeader;
        private System.Windows.Forms.CheckBox chkExitZoneFlowRate;
        private System.Windows.Forms.Label lblExitZoneSvTitle;
        private System.Windows.Forms.TextBox txtExitZoneFlowRateSv;
        private System.Windows.Forms.Label lblExitZonePvTitle;
        private System.Windows.Forms.Label lblExitZoneFlowRatePv;
        private System.Windows.Forms.Label lblExitZoneUnit;

        private NamkangControls.CustomPanel pnlPpmMonitoring;
        private NamkangControls.CustomPanel pnlPpmMonitoringHeader;
        private System.Windows.Forms.Label lblO2AnalyzerTitle;

        private NamkangControls.CustomPanel pnlO2AnalyzerFrontZone;
        private NamkangControls.CustomPanel pnlO2AnalyzerFrontZoneHeader;
        private System.Windows.Forms.CheckBox chkO2AnalyzerFrontZone;
        private System.Windows.Forms.Label lblO2AnalyzerFrontZone;
        private System.Windows.Forms.Label lblO2AnalyzerFrontZoneUnit;

        private NamkangControls.CustomPanel pnlO2AnalyzerExitZone;
        private NamkangControls.CustomPanel pnlO2AnalyzerExitZoneHeader;
        private System.Windows.Forms.CheckBox chkO2AAnalyzerExitZone;
        private System.Windows.Forms.Label lblO2AnalyzerExitZone;
        private System.Windows.Forms.Label lblO2AnalyzerExitZoneUnit;

        private NamkangControls.CustomPanel pnlO2AnalyzerReflow;
        private NamkangControls.CustomPanel pnlO2AnalyzerReflowHeader;
        private System.Windows.Forms.CheckBox chkO2AnalyzerReflow;
        private System.Windows.Forms.Label lblO2AnalyzerReflow;
        private System.Windows.Forms.Label lblO2AnalyzerReflowUnit;

        private NamkangControls.CustomPanel pnlO2AnalyzerSupply;
        private NamkangControls.CustomPanel pnlO2AnalyzerSupplyHeader;
        private System.Windows.Forms.CheckBox chkO2AnalyzerSupply;
        private System.Windows.Forms.Label lblO2AnalyzerSupply;
        private System.Windows.Forms.Label lblO2AnalyzerSupplyUnit;

        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuN2Balance;
        private System.Windows.Forms.ToolStripMenuItem menuShowDataLog;
        private System.Windows.Forms.ToolStripMenuItem menuClearDataLog;
        private System.Windows.Forms.ToolStripSeparator menuSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuChangePassword;
        private System.Windows.Forms.ToolStripSeparator menuSeparator2;
        private System.Windows.Forms.ToolStripMenuItem menuClose;
        private System.Windows.Forms.ToolStripMenuItem menuSetting;

        /// <summary>
        /// 폼 리소스 해제.
        /// Designer에서 자동 생성되는 기본 Dispose 패턴이다.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// 폼 디자인 초기화.
        /// 주의:
        /// Designer.cs 안에는 동작 판단 로직을 넣지 않는다.
        /// 컨트롤 생성, 위치, 크기, 색상, 이벤트 연결만 담당한다.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(N2BalanceOperationForm));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuN2Balance = new System.Windows.Forms.ToolStripMenuItem();
            this.menuShowDataLog = new System.Windows.Forms.ToolStripMenuItem();
            this.menuClearDataLog = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuSetting = new System.Windows.Forms.ToolStripMenuItem();
            this.menuChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuClose = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlRoot = new NamkangControls.CustomPanel();
            this.customPanel1 = new NamkangControls.CustomPanel();
            this.customPanel2 = new NamkangControls.CustomPanel();
            this.labelForceAirO2Sv1Ppm = new System.Windows.Forms.Label();
            this.chkForceAirO2Sv1Ppm = new System.Windows.Forms.CheckBox();
            this.pnlN2Supply = new NamkangControls.CustomPanel();
            this.pnlN2SupplyHeader = new NamkangControls.CustomPanel();
            this.lblN2SupplyTitle = new System.Windows.Forms.Label();
            this.chkN2In = new System.Windows.Forms.CheckBox();
            this.pnlN2FlowRate = new NamkangControls.CustomPanel();
            this.pnlN2FlowRateHeader = new NamkangControls.CustomPanel();
            this.lblN2FlowRateTitle = new System.Windows.Forms.Label();
            this.pnlN2Pressure = new NamkangControls.CustomPanel();
            this.pnlN2PressureHeader = new NamkangControls.CustomPanel();
            this.lblN2PressureHeader = new System.Windows.Forms.Label();
            this.lblN2Pressure = new System.Windows.Forms.Label();
            this.lblN2PressureUnit = new System.Windows.Forms.Label();
            this.pnlFrontZoneFlowRate = new NamkangControls.CustomPanel();
            this.pnlFrontZoneFlowRateHeader = new NamkangControls.CustomPanel();
            this.chkFrontZoneFlowRate = new System.Windows.Forms.CheckBox();
            this.lblFrontZoneSvTitle = new System.Windows.Forms.Label();
            this.txtFrontZoneFlowRateSv = new System.Windows.Forms.TextBox();
            this.lblFrontZonePvTitle = new System.Windows.Forms.Label();
            this.lblFrontZoneFlowRatePv = new System.Windows.Forms.Label();
            this.lblFrontZoneUnit = new System.Windows.Forms.Label();
            this.pnlExitZoneFlowRate = new NamkangControls.CustomPanel();
            this.pnlExitZoneFlowRateHeader = new NamkangControls.CustomPanel();
            this.chkExitZoneFlowRate = new System.Windows.Forms.CheckBox();
            this.lblExitZoneSvTitle = new System.Windows.Forms.Label();
            this.txtExitZoneFlowRateSv = new System.Windows.Forms.TextBox();
            this.lblExitZonePvTitle = new System.Windows.Forms.Label();
            this.lblExitZoneFlowRatePv = new System.Windows.Forms.Label();
            this.lblExitZoneUnit = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.pnlPpmMonitoring = new NamkangControls.CustomPanel();
            this.pnlPpmMonitoringHeader = new NamkangControls.CustomPanel();
            this.lblO2AnalyzerTitle = new System.Windows.Forms.Label();
            this.lblO2AnalyzerWaitingTime = new System.Windows.Forms.Label();
            this.pnlO2AnalyzerFrontZone = new NamkangControls.CustomPanel();
            this.pnlO2AnalyzerFrontZoneHeader = new NamkangControls.CustomPanel();
            this.chkO2AnalyzerFrontZone = new System.Windows.Forms.CheckBox();
            this.lblO2AnalyzerFrontZone = new System.Windows.Forms.Label();
            this.lblO2AnalyzerFrontZoneUnit = new System.Windows.Forms.Label();
            this.pnlO2AnalyzerExitZone = new NamkangControls.CustomPanel();
            this.pnlO2AnalyzerExitZoneHeader = new NamkangControls.CustomPanel();
            this.chkO2AAnalyzerExitZone = new System.Windows.Forms.CheckBox();
            this.lblO2AnalyzerExitZone = new System.Windows.Forms.Label();
            this.lblO2AnalyzerExitZoneUnit = new System.Windows.Forms.Label();
            this.pnlO2AnalyzerReflow = new NamkangControls.CustomPanel();
            this.pnlO2AnalyzerReflowHeader = new NamkangControls.CustomPanel();
            this.chkO2AnalyzerReflow = new System.Windows.Forms.CheckBox();
            this.lblO2AnalyzerReflow = new System.Windows.Forms.Label();
            this.lblO2AnalyzerReflowUnit = new System.Windows.Forms.Label();
            this.pnlO2AnalyzerSupply = new NamkangControls.CustomPanel();
            this.pnlO2AnalyzerSupplyHeader = new NamkangControls.CustomPanel();
            this.chkO2AnalyzerSupply = new System.Windows.Forms.CheckBox();
            this.lblO2AnalyzerSupply = new System.Windows.Forms.Label();
            this.lblO2AnalyzerSupplyUnit = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip.SuspendLayout();
            this.pnlRoot.SuspendLayout();
            this.customPanel1.SuspendLayout();
            this.customPanel2.SuspendLayout();
            this.pnlN2Supply.SuspendLayout();
            this.pnlN2SupplyHeader.SuspendLayout();
            this.pnlN2FlowRate.SuspendLayout();
            this.pnlN2FlowRateHeader.SuspendLayout();
            this.pnlN2Pressure.SuspendLayout();
            this.pnlN2PressureHeader.SuspendLayout();
            this.pnlFrontZoneFlowRate.SuspendLayout();
            this.pnlFrontZoneFlowRateHeader.SuspendLayout();
            this.pnlExitZoneFlowRate.SuspendLayout();
            this.pnlExitZoneFlowRateHeader.SuspendLayout();
            this.pnlPpmMonitoring.SuspendLayout();
            this.pnlPpmMonitoringHeader.SuspendLayout();
            this.pnlO2AnalyzerFrontZone.SuspendLayout();
            this.pnlO2AnalyzerFrontZoneHeader.SuspendLayout();
            this.pnlO2AnalyzerExitZone.SuspendLayout();
            this.pnlO2AnalyzerExitZoneHeader.SuspendLayout();
            this.pnlO2AnalyzerReflow.SuspendLayout();
            this.pnlO2AnalyzerReflowHeader.SuspendLayout();
            this.pnlO2AnalyzerSupply.SuspendLayout();
            this.pnlO2AnalyzerSupplyHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuN2Balance});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1000, 24);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "menuStrip";
            // 
            // menuN2Balance
            // 
            this.menuN2Balance.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuShowDataLog,
            this.menuClearDataLog,
            this.menuSeparator1,
            this.menuSetting,
            this.menuChangePassword,
            this.menuSeparator2,
            this.menuClose});
            this.menuN2Balance.Name = "menuN2Balance";
            this.menuN2Balance.Size = new System.Drawing.Size(50, 20);
            this.menuN2Balance.Text = "Menu";
            // 
            // menuShowDataLog
            // 
            this.menuShowDataLog.Name = "menuShowDataLog";
            this.menuShowDataLog.Size = new System.Drawing.Size(169, 22);
            this.menuShowDataLog.Text = "Show Data Log";
            this.menuShowDataLog.Click += new System.EventHandler(this.menuShowDataLog_Click);
            // 
            // menuClearDataLog
            // 
            this.menuClearDataLog.Name = "menuClearDataLog";
            this.menuClearDataLog.Size = new System.Drawing.Size(169, 22);
            this.menuClearDataLog.Text = "Clear Data Log";
            this.menuClearDataLog.Click += new System.EventHandler(this.menuClearDataLog_Click);
            // 
            // menuSeparator1
            // 
            this.menuSeparator1.Name = "menuSeparator1";
            this.menuSeparator1.Size = new System.Drawing.Size(166, 6);
            // 
            // menuSetting
            // 
            this.menuSetting.Name = "menuSetting";
            this.menuSetting.Size = new System.Drawing.Size(169, 22);
            this.menuSetting.Text = "Setting";
            this.menuSetting.Click += new System.EventHandler(this.menuSetting_Click);
            // 
            // menuChangePassword
            // 
            this.menuChangePassword.Name = "menuChangePassword";
            this.menuChangePassword.Size = new System.Drawing.Size(169, 22);
            this.menuChangePassword.Text = "Change Password";
            this.menuChangePassword.Click += new System.EventHandler(this.menuChangePassword_Click);
            // 
            // menuSeparator2
            // 
            this.menuSeparator2.Name = "menuSeparator2";
            this.menuSeparator2.Size = new System.Drawing.Size(166, 6);
            // 
            // menuClose
            // 
            this.menuClose.Name = "menuClose";
            this.menuClose.Size = new System.Drawing.Size(169, 22);
            this.menuClose.Text = "Close";
            this.menuClose.Click += new System.EventHandler(this.menuClose_Click);
            // 
            // pnlRoot
            // 
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.pnlRoot.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.pnlRoot.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlRoot.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlRoot.Controls.Add(this.customPanel1);
            this.pnlRoot.Controls.Add(this.pnlN2Supply);
            this.pnlRoot.Controls.Add(this.pnlN2FlowRate);
            this.pnlRoot.Controls.Add(this.btnCancel);
            this.pnlRoot.Controls.Add(this.btnOk);
            this.pnlRoot.Controls.Add(this.pnlPpmMonitoring);
            this.pnlRoot.Curvature = 1;
            this.pnlRoot.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlRoot.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlRoot.Location = new System.Drawing.Point(0, 24);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Size = new System.Drawing.Size(1000, 328);
            this.pnlRoot.TabIndex = 0;
            this.pnlRoot.UseLabel = false;
            // 
            // customPanel1
            // 
            this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel1.Controls.Add(this.customPanel2);
            this.customPanel1.Controls.Add(this.chkForceAirO2Sv1Ppm);
            this.customPanel1.Curvature = 1;
            this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel1.Location = new System.Drawing.Point(195, 12);
            this.customPanel1.Name = "customPanel1";
            this.customPanel1.Size = new System.Drawing.Size(174, 33);
            this.customPanel1.TabIndex = 2;
            this.customPanel1.UseLabel = false;
            // 
            // customPanel2
            // 
            this.customPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel2.Controls.Add(this.labelForceAirO2Sv1Ppm);
            this.customPanel2.Curvature = 1;
            this.customPanel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.customPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel2.Location = new System.Drawing.Point(0, 0);
            this.customPanel2.Name = "customPanel2";
            this.customPanel2.Size = new System.Drawing.Size(95, 33);
            this.customPanel2.TabIndex = 0;
            this.customPanel2.UseLabel = false;
            // 
            // labelForceAirO2Sv1Ppm
            // 
            this.labelForceAirO2Sv1Ppm.AutoSize = true;
            this.labelForceAirO2Sv1Ppm.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.labelForceAirO2Sv1Ppm.Location = new System.Drawing.Point(12, 8);
            this.labelForceAirO2Sv1Ppm.Name = "labelForceAirO2Sv1Ppm";
            this.labelForceAirO2Sv1Ppm.Size = new System.Drawing.Size(77, 15);
            this.labelForceAirO2Sv1Ppm.TabIndex = 0;
            this.labelForceAirO2Sv1Ppm.Text = "O2 SV FIxed";
            // 
            // chkForceAirO2Sv1Ppm
            // 
            this.chkForceAirO2Sv1Ppm.AutoSize = true;
            this.chkForceAirO2Sv1Ppm.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkForceAirO2Sv1Ppm.ForeColor = System.Drawing.Color.SteelBlue;
            this.chkForceAirO2Sv1Ppm.Location = new System.Drawing.Point(105, 7);
            this.chkForceAirO2Sv1Ppm.Name = "chkForceAirO2Sv1Ppm";
            this.chkForceAirO2Sv1Ppm.Size = new System.Drawing.Size(59, 19);
            this.chkForceAirO2Sv1Ppm.TabIndex = 1;
            this.chkForceAirO2Sv1Ppm.Text = "1PPM";
            this.chkForceAirO2Sv1Ppm.UseVisualStyleBackColor = true;
            this.chkForceAirO2Sv1Ppm.Click += new System.EventHandler(this.chkForceAirO2Sv1Ppm_Click);
            // 
            // pnlN2Supply
            // 
            this.pnlN2Supply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlN2Supply.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlN2Supply.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlN2Supply.Controls.Add(this.pnlN2SupplyHeader);
            this.pnlN2Supply.Controls.Add(this.chkN2In);
            this.pnlN2Supply.Curvature = 1;
            this.pnlN2Supply.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlN2Supply.Location = new System.Drawing.Point(10, 12);
            this.pnlN2Supply.Name = "pnlN2Supply";
            this.pnlN2Supply.Size = new System.Drawing.Size(148, 33);
            this.pnlN2Supply.TabIndex = 0;
            this.pnlN2Supply.UseLabel = false;
            // 
            // pnlN2SupplyHeader
            // 
            this.pnlN2SupplyHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.pnlN2SupplyHeader.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.pnlN2SupplyHeader.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlN2SupplyHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlN2SupplyHeader.Controls.Add(this.lblN2SupplyTitle);
            this.pnlN2SupplyHeader.Curvature = 1;
            this.pnlN2SupplyHeader.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlN2SupplyHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlN2SupplyHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlN2SupplyHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlN2SupplyHeader.Name = "pnlN2SupplyHeader";
            this.pnlN2SupplyHeader.Size = new System.Drawing.Size(50, 33);
            this.pnlN2SupplyHeader.TabIndex = 0;
            this.pnlN2SupplyHeader.UseLabel = false;
            // 
            // lblN2SupplyTitle
            // 
            this.lblN2SupplyTitle.AutoSize = true;
            this.lblN2SupplyTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblN2SupplyTitle.Location = new System.Drawing.Point(12, 8);
            this.lblN2SupplyTitle.Name = "lblN2SupplyTitle";
            this.lblN2SupplyTitle.Size = new System.Drawing.Size(24, 15);
            this.lblN2SupplyTitle.TabIndex = 0;
            this.lblN2SupplyTitle.Text = "N2";
            // 
            // chkN2In
            // 
            this.chkN2In.AutoSize = true;
            this.chkN2In.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkN2In.ForeColor = System.Drawing.Color.SteelBlue;
            this.chkN2In.Location = new System.Drawing.Point(58, 8);
            this.chkN2In.Name = "chkN2In";
            this.chkN2In.Size = new System.Drawing.Size(61, 19);
            this.chkN2In.TabIndex = 1;
            this.chkN2In.Text = "N2 IN";
            this.chkN2In.UseVisualStyleBackColor = true;
            this.chkN2In.Click += new System.EventHandler(this.ChkN2In_Click);
            // 
            // pnlN2FlowRate
            // 
            this.pnlN2FlowRate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlN2FlowRate.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlN2FlowRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlN2FlowRate.Controls.Add(this.pnlN2FlowRateHeader);
            this.pnlN2FlowRate.Controls.Add(this.pnlN2Pressure);
            this.pnlN2FlowRate.Controls.Add(this.pnlFrontZoneFlowRate);
            this.pnlN2FlowRate.Controls.Add(this.pnlExitZoneFlowRate);
            this.pnlN2FlowRate.Curvature = 1;
            this.pnlN2FlowRate.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlN2FlowRate.Location = new System.Drawing.Point(10, 63);
            this.pnlN2FlowRate.Name = "pnlN2FlowRate";
            this.pnlN2FlowRate.Size = new System.Drawing.Size(450, 205);
            this.pnlN2FlowRate.TabIndex = 1;
            this.pnlN2FlowRate.UseLabel = false;
            // 
            // pnlN2FlowRateHeader
            // 
            this.pnlN2FlowRateHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.pnlN2FlowRateHeader.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.pnlN2FlowRateHeader.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlN2FlowRateHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlN2FlowRateHeader.Controls.Add(this.lblN2FlowRateTitle);
            this.pnlN2FlowRateHeader.Curvature = 1;
            this.pnlN2FlowRateHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlN2FlowRateHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlN2FlowRateHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlN2FlowRateHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlN2FlowRateHeader.Name = "pnlN2FlowRateHeader";
            this.pnlN2FlowRateHeader.Size = new System.Drawing.Size(450, 33);
            this.pnlN2FlowRateHeader.TabIndex = 0;
            this.pnlN2FlowRateHeader.UseLabel = false;
            // 
            // lblN2FlowRateTitle
            // 
            this.lblN2FlowRateTitle.AutoSize = true;
            this.lblN2FlowRateTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblN2FlowRateTitle.Location = new System.Drawing.Point(15, 9);
            this.lblN2FlowRateTitle.Name = "lblN2FlowRateTitle";
            this.lblN2FlowRateTitle.Size = new System.Drawing.Size(85, 15);
            this.lblN2FlowRateTitle.TabIndex = 0;
            this.lblN2FlowRateTitle.Text = "N2 Flow Rate";
            // 
            // pnlN2Pressure
            // 
            this.pnlN2Pressure.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlN2Pressure.BorderColor = System.Drawing.Color.Black;
            this.pnlN2Pressure.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlN2Pressure.Controls.Add(this.label1);
            this.pnlN2Pressure.Controls.Add(this.pnlN2PressureHeader);
            this.pnlN2Pressure.Controls.Add(this.lblN2Pressure);
            this.pnlN2Pressure.Controls.Add(this.lblN2PressureUnit);
            this.pnlN2Pressure.Curvature = 1;
            this.pnlN2Pressure.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlN2Pressure.Location = new System.Drawing.Point(15, 60);
            this.pnlN2Pressure.Name = "pnlN2Pressure";
            this.pnlN2Pressure.Size = new System.Drawing.Size(135, 130);
            this.pnlN2Pressure.TabIndex = 1;
            this.pnlN2Pressure.UseLabel = false;
            // 
            // pnlN2PressureHeader
            // 
            this.pnlN2PressureHeader.BackColor = System.Drawing.Color.Gray;
            this.pnlN2PressureHeader.BackColor2 = System.Drawing.Color.LightGray;
            this.pnlN2PressureHeader.BorderColor = System.Drawing.Color.Gray;
            this.pnlN2PressureHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlN2PressureHeader.Controls.Add(this.lblN2PressureHeader);
            this.pnlN2PressureHeader.Curvature = 1;
            this.pnlN2PressureHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlN2PressureHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlN2PressureHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlN2PressureHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlN2PressureHeader.Name = "pnlN2PressureHeader";
            this.pnlN2PressureHeader.Size = new System.Drawing.Size(135, 33);
            this.pnlN2PressureHeader.TabIndex = 0;
            this.pnlN2PressureHeader.UseLabel = false;
            // 
            // lblN2PressureHeader
            // 
            this.lblN2PressureHeader.AutoSize = true;
            this.lblN2PressureHeader.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblN2PressureHeader.Location = new System.Drawing.Point(10, 8);
            this.lblN2PressureHeader.Name = "lblN2PressureHeader";
            this.lblN2PressureHeader.Size = new System.Drawing.Size(78, 15);
            this.lblN2PressureHeader.TabIndex = 0;
            this.lblN2PressureHeader.Text = "N2 Pressure";
            // 
            // lblN2Pressure
            // 
            this.lblN2Pressure.Font = new System.Drawing.Font("맑은 고딕", 26.25F, System.Drawing.FontStyle.Bold);
            this.lblN2Pressure.Location = new System.Drawing.Point(0, 35);
            this.lblN2Pressure.Name = "lblN2Pressure";
            this.lblN2Pressure.Size = new System.Drawing.Size(133, 45);
            this.lblN2Pressure.TabIndex = 1;
            this.lblN2Pressure.Text = "0";
            this.lblN2Pressure.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblN2PressureUnit
            // 
            this.lblN2PressureUnit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblN2PressureUnit.Location = new System.Drawing.Point(0, 83);
            this.lblN2PressureUnit.Name = "lblN2PressureUnit";
            this.lblN2PressureUnit.Size = new System.Drawing.Size(133, 22);
            this.lblN2PressureUnit.TabIndex = 2;
            this.lblN2PressureUnit.Text = "kPa";
            this.lblN2PressureUnit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlFrontZoneFlowRate
            // 
            this.pnlFrontZoneFlowRate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlFrontZoneFlowRate.BorderColor = System.Drawing.Color.Black;
            this.pnlFrontZoneFlowRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFrontZoneFlowRate.Controls.Add(this.pnlFrontZoneFlowRateHeader);
            this.pnlFrontZoneFlowRate.Controls.Add(this.lblFrontZoneSvTitle);
            this.pnlFrontZoneFlowRate.Controls.Add(this.txtFrontZoneFlowRateSv);
            this.pnlFrontZoneFlowRate.Controls.Add(this.lblFrontZonePvTitle);
            this.pnlFrontZoneFlowRate.Controls.Add(this.lblFrontZoneFlowRatePv);
            this.pnlFrontZoneFlowRate.Controls.Add(this.lblFrontZoneUnit);
            this.pnlFrontZoneFlowRate.Curvature = 1;
            this.pnlFrontZoneFlowRate.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlFrontZoneFlowRate.Location = new System.Drawing.Point(155, 60);
            this.pnlFrontZoneFlowRate.Name = "pnlFrontZoneFlowRate";
            this.pnlFrontZoneFlowRate.Size = new System.Drawing.Size(135, 130);
            this.pnlFrontZoneFlowRate.TabIndex = 2;
            this.pnlFrontZoneFlowRate.UseLabel = false;
            // 
            // pnlFrontZoneFlowRateHeader
            // 
            this.pnlFrontZoneFlowRateHeader.BackColor = System.Drawing.Color.Gray;
            this.pnlFrontZoneFlowRateHeader.BackColor2 = System.Drawing.Color.LightGray;
            this.pnlFrontZoneFlowRateHeader.BorderColor = System.Drawing.Color.Gray;
            this.pnlFrontZoneFlowRateHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFrontZoneFlowRateHeader.Controls.Add(this.chkFrontZoneFlowRate);
            this.pnlFrontZoneFlowRateHeader.Curvature = 1;
            this.pnlFrontZoneFlowRateHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFrontZoneFlowRateHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlFrontZoneFlowRateHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlFrontZoneFlowRateHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlFrontZoneFlowRateHeader.Name = "pnlFrontZoneFlowRateHeader";
            this.pnlFrontZoneFlowRateHeader.Size = new System.Drawing.Size(135, 33);
            this.pnlFrontZoneFlowRateHeader.TabIndex = 0;
            this.pnlFrontZoneFlowRateHeader.UseLabel = false;
            // 
            // chkFrontZoneFlowRate
            // 
            this.chkFrontZoneFlowRate.AutoSize = true;
            this.chkFrontZoneFlowRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkFrontZoneFlowRate.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkFrontZoneFlowRate.Location = new System.Drawing.Point(0, 0);
            this.chkFrontZoneFlowRate.Name = "chkFrontZoneFlowRate";
            this.chkFrontZoneFlowRate.Padding = new System.Windows.Forms.Padding(6);
            this.chkFrontZoneFlowRate.Size = new System.Drawing.Size(135, 33);
            this.chkFrontZoneFlowRate.TabIndex = 0;
            this.chkFrontZoneFlowRate.Text = "Front Zone";
            this.chkFrontZoneFlowRate.UseVisualStyleBackColor = true;
            this.chkFrontZoneFlowRate.Click += new System.EventHandler(this.chkFrontZoneFlowRate_Click);
            // 
            // lblFrontZoneSvTitle
            // 
            this.lblFrontZoneSvTitle.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblFrontZoneSvTitle.Location = new System.Drawing.Point(15, 45);
            this.lblFrontZoneSvTitle.Name = "lblFrontZoneSvTitle";
            this.lblFrontZoneSvTitle.Size = new System.Drawing.Size(35, 25);
            this.lblFrontZoneSvTitle.TabIndex = 1;
            this.lblFrontZoneSvTitle.Text = "SV";
            // 
            // txtFrontZoneFlowRateSv
            // 
            this.txtFrontZoneFlowRateSv.Location = new System.Drawing.Point(75, 47);
            this.txtFrontZoneFlowRateSv.Name = "txtFrontZoneFlowRateSv";
            this.txtFrontZoneFlowRateSv.Size = new System.Drawing.Size(50, 23);
            this.txtFrontZoneFlowRateSv.TabIndex = 2;
            this.txtFrontZoneFlowRateSv.Text = "0";
            this.txtFrontZoneFlowRateSv.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtFrontZoneFlowRateSv.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFrontZoneFlowRateSv_KeyPress);
            this.txtFrontZoneFlowRateSv.Leave += new System.EventHandler(this.txtFrontZoneFlowRateSv_Leave);
            // 
            // lblFrontZonePvTitle
            // 
            this.lblFrontZonePvTitle.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblFrontZonePvTitle.Location = new System.Drawing.Point(15, 78);
            this.lblFrontZonePvTitle.Name = "lblFrontZonePvTitle";
            this.lblFrontZonePvTitle.Size = new System.Drawing.Size(35, 25);
            this.lblFrontZonePvTitle.TabIndex = 3;
            this.lblFrontZonePvTitle.Text = "PV";
            // 
            // lblFrontZoneFlowRatePv
            // 
            this.lblFrontZoneFlowRatePv.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblFrontZoneFlowRatePv.Location = new System.Drawing.Point(75, 78);
            this.lblFrontZoneFlowRatePv.Name = "lblFrontZoneFlowRatePv";
            this.lblFrontZoneFlowRatePv.Size = new System.Drawing.Size(50, 25);
            this.lblFrontZoneFlowRatePv.TabIndex = 4;
            this.lblFrontZoneFlowRatePv.Text = "0";
            this.lblFrontZoneFlowRatePv.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFrontZoneUnit
            // 
            this.lblFrontZoneUnit.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblFrontZoneUnit.Location = new System.Drawing.Point(70, 105);
            this.lblFrontZoneUnit.Name = "lblFrontZoneUnit";
            this.lblFrontZoneUnit.Size = new System.Drawing.Size(55, 20);
            this.lblFrontZoneUnit.TabIndex = 5;
            this.lblFrontZoneUnit.Text = "L/min";
            this.lblFrontZoneUnit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlExitZoneFlowRate
            // 
            this.pnlExitZoneFlowRate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlExitZoneFlowRate.BorderColor = System.Drawing.Color.Black;
            this.pnlExitZoneFlowRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlExitZoneFlowRate.Controls.Add(this.pnlExitZoneFlowRateHeader);
            this.pnlExitZoneFlowRate.Controls.Add(this.lblExitZoneSvTitle);
            this.pnlExitZoneFlowRate.Controls.Add(this.txtExitZoneFlowRateSv);
            this.pnlExitZoneFlowRate.Controls.Add(this.lblExitZonePvTitle);
            this.pnlExitZoneFlowRate.Controls.Add(this.lblExitZoneFlowRatePv);
            this.pnlExitZoneFlowRate.Controls.Add(this.lblExitZoneUnit);
            this.pnlExitZoneFlowRate.Curvature = 1;
            this.pnlExitZoneFlowRate.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlExitZoneFlowRate.Location = new System.Drawing.Point(295, 60);
            this.pnlExitZoneFlowRate.Name = "pnlExitZoneFlowRate";
            this.pnlExitZoneFlowRate.Size = new System.Drawing.Size(135, 130);
            this.pnlExitZoneFlowRate.TabIndex = 3;
            this.pnlExitZoneFlowRate.UseLabel = false;
            // 
            // pnlExitZoneFlowRateHeader
            // 
            this.pnlExitZoneFlowRateHeader.BackColor = System.Drawing.Color.Gray;
            this.pnlExitZoneFlowRateHeader.BackColor2 = System.Drawing.Color.LightGray;
            this.pnlExitZoneFlowRateHeader.BorderColor = System.Drawing.Color.Gray;
            this.pnlExitZoneFlowRateHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlExitZoneFlowRateHeader.Controls.Add(this.chkExitZoneFlowRate);
            this.pnlExitZoneFlowRateHeader.Curvature = 1;
            this.pnlExitZoneFlowRateHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlExitZoneFlowRateHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlExitZoneFlowRateHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlExitZoneFlowRateHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlExitZoneFlowRateHeader.Name = "pnlExitZoneFlowRateHeader";
            this.pnlExitZoneFlowRateHeader.Size = new System.Drawing.Size(135, 33);
            this.pnlExitZoneFlowRateHeader.TabIndex = 0;
            this.pnlExitZoneFlowRateHeader.UseLabel = false;
            // 
            // chkExitZoneFlowRate
            // 
            this.chkExitZoneFlowRate.AutoSize = true;
            this.chkExitZoneFlowRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkExitZoneFlowRate.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkExitZoneFlowRate.Location = new System.Drawing.Point(0, 0);
            this.chkExitZoneFlowRate.Name = "chkExitZoneFlowRate";
            this.chkExitZoneFlowRate.Padding = new System.Windows.Forms.Padding(6);
            this.chkExitZoneFlowRate.Size = new System.Drawing.Size(135, 33);
            this.chkExitZoneFlowRate.TabIndex = 0;
            this.chkExitZoneFlowRate.Text = "Exit Zone";
            this.chkExitZoneFlowRate.UseVisualStyleBackColor = true;
            this.chkExitZoneFlowRate.Click += new System.EventHandler(this.chkExitZoneFlowRate_Click);
            // 
            // lblExitZoneSvTitle
            // 
            this.lblExitZoneSvTitle.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblExitZoneSvTitle.Location = new System.Drawing.Point(15, 45);
            this.lblExitZoneSvTitle.Name = "lblExitZoneSvTitle";
            this.lblExitZoneSvTitle.Size = new System.Drawing.Size(35, 25);
            this.lblExitZoneSvTitle.TabIndex = 1;
            this.lblExitZoneSvTitle.Text = "SV";
            // 
            // txtExitZoneFlowRateSv
            // 
            this.txtExitZoneFlowRateSv.Location = new System.Drawing.Point(75, 47);
            this.txtExitZoneFlowRateSv.Name = "txtExitZoneFlowRateSv";
            this.txtExitZoneFlowRateSv.Size = new System.Drawing.Size(50, 23);
            this.txtExitZoneFlowRateSv.TabIndex = 2;
            this.txtExitZoneFlowRateSv.Text = "0";
            this.txtExitZoneFlowRateSv.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtExitZoneFlowRateSv.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtExitZoneFlowRateSv_KeyPress);
            this.txtExitZoneFlowRateSv.Leave += new System.EventHandler(this.txtExitZoneFlowRateSv_Leave);
            // 
            // lblExitZonePvTitle
            // 
            this.lblExitZonePvTitle.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblExitZonePvTitle.Location = new System.Drawing.Point(15, 78);
            this.lblExitZonePvTitle.Name = "lblExitZonePvTitle";
            this.lblExitZonePvTitle.Size = new System.Drawing.Size(35, 25);
            this.lblExitZonePvTitle.TabIndex = 3;
            this.lblExitZonePvTitle.Text = "PV";
            // 
            // lblExitZoneFlowRatePv
            // 
            this.lblExitZoneFlowRatePv.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.lblExitZoneFlowRatePv.Location = new System.Drawing.Point(75, 78);
            this.lblExitZoneFlowRatePv.Name = "lblExitZoneFlowRatePv";
            this.lblExitZoneFlowRatePv.Size = new System.Drawing.Size(50, 25);
            this.lblExitZoneFlowRatePv.TabIndex = 4;
            this.lblExitZoneFlowRatePv.Text = "0";
            this.lblExitZoneFlowRatePv.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblExitZoneUnit
            // 
            this.lblExitZoneUnit.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblExitZoneUnit.Location = new System.Drawing.Point(70, 105);
            this.lblExitZoneUnit.Name = "lblExitZoneUnit";
            this.lblExitZoneUnit.Size = new System.Drawing.Size(55, 20);
            this.lblExitZoneUnit.TabIndex = 5;
            this.lblExitZoneUnit.Text = "L/min";
            this.lblExitZoneUnit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(855, 281);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(135, 35);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOk
            // 
            this.btnOk.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.btnOk.Location = new System.Drawing.Point(713, 281);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(135, 35);
            this.btnOk.TabIndex = 1;
            this.btnOk.Text = "Apply";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // pnlPpmMonitoring
            // 
            this.pnlPpmMonitoring.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlPpmMonitoring.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlPpmMonitoring.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPpmMonitoring.Controls.Add(this.pnlPpmMonitoringHeader);
            this.pnlPpmMonitoring.Controls.Add(this.pnlO2AnalyzerFrontZone);
            this.pnlPpmMonitoring.Controls.Add(this.pnlO2AnalyzerExitZone);
            this.pnlPpmMonitoring.Controls.Add(this.pnlO2AnalyzerReflow);
            this.pnlPpmMonitoring.Controls.Add(this.pnlO2AnalyzerSupply);
            this.pnlPpmMonitoring.Curvature = 1;
            this.pnlPpmMonitoring.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlPpmMonitoring.Location = new System.Drawing.Point(470, 63);
            this.pnlPpmMonitoring.Name = "pnlPpmMonitoring";
            this.pnlPpmMonitoring.Size = new System.Drawing.Size(520, 205);
            this.pnlPpmMonitoring.TabIndex = 2;
            this.pnlPpmMonitoring.UseLabel = false;
            // 
            // pnlPpmMonitoringHeader
            // 
            this.pnlPpmMonitoringHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.pnlPpmMonitoringHeader.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.pnlPpmMonitoringHeader.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.pnlPpmMonitoringHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPpmMonitoringHeader.Controls.Add(this.lblO2AnalyzerTitle);
            this.pnlPpmMonitoringHeader.Controls.Add(this.lblO2AnalyzerWaitingTime);
            this.pnlPpmMonitoringHeader.Curvature = 1;
            this.pnlPpmMonitoringHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPpmMonitoringHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlPpmMonitoringHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlPpmMonitoringHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlPpmMonitoringHeader.Name = "pnlPpmMonitoringHeader";
            this.pnlPpmMonitoringHeader.Size = new System.Drawing.Size(520, 33);
            this.pnlPpmMonitoringHeader.TabIndex = 0;
            this.pnlPpmMonitoringHeader.UseLabel = false;
            // 
            // lblO2AnalyzerTitle
            // 
            this.lblO2AnalyzerTitle.AutoSize = true;
            this.lblO2AnalyzerTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerTitle.Location = new System.Drawing.Point(15, 9);
            this.lblO2AnalyzerTitle.Name = "lblO2AnalyzerTitle";
            this.lblO2AnalyzerTitle.Size = new System.Drawing.Size(76, 15);
            this.lblO2AnalyzerTitle.TabIndex = 0;
            this.lblO2AnalyzerTitle.Text = "O2 Analyzer";
            // 
            // lblO2AnalyzerWaitingTime
            // 
            this.lblO2AnalyzerWaitingTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerWaitingTime.ForeColor = System.Drawing.Color.Red;
            this.lblO2AnalyzerWaitingTime.Location = new System.Drawing.Point(320, 5);
            this.lblO2AnalyzerWaitingTime.Name = "lblO2AnalyzerWaitingTime";
            this.lblO2AnalyzerWaitingTime.Size = new System.Drawing.Size(190, 23);
            this.lblO2AnalyzerWaitingTime.TabIndex = 999;
            this.lblO2AnalyzerWaitingTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblO2AnalyzerWaitingTime.Visible = false;
            // 
            // pnlO2AnalyzerFrontZone
            // 
            this.pnlO2AnalyzerFrontZone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlO2AnalyzerFrontZone.BorderColor = System.Drawing.Color.Black;
            this.pnlO2AnalyzerFrontZone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlO2AnalyzerFrontZone.Controls.Add(this.pnlO2AnalyzerFrontZoneHeader);
            this.pnlO2AnalyzerFrontZone.Controls.Add(this.lblO2AnalyzerFrontZone);
            this.pnlO2AnalyzerFrontZone.Controls.Add(this.lblO2AnalyzerFrontZoneUnit);
            this.pnlO2AnalyzerFrontZone.Curvature = 1;
            this.pnlO2AnalyzerFrontZone.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlO2AnalyzerFrontZone.Location = new System.Drawing.Point(15, 60);
            this.pnlO2AnalyzerFrontZone.Name = "pnlO2AnalyzerFrontZone";
            this.pnlO2AnalyzerFrontZone.Size = new System.Drawing.Size(115, 130);
            this.pnlO2AnalyzerFrontZone.TabIndex = 1;
            this.pnlO2AnalyzerFrontZone.UseLabel = false;
            // 
            // pnlO2AnalyzerFrontZoneHeader
            // 
            this.pnlO2AnalyzerFrontZoneHeader.BackColor = System.Drawing.Color.Gray;
            this.pnlO2AnalyzerFrontZoneHeader.BackColor2 = System.Drawing.Color.LightGray;
            this.pnlO2AnalyzerFrontZoneHeader.BorderColor = System.Drawing.Color.Gray;
            this.pnlO2AnalyzerFrontZoneHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlO2AnalyzerFrontZoneHeader.Controls.Add(this.chkO2AnalyzerFrontZone);
            this.pnlO2AnalyzerFrontZoneHeader.Curvature = 1;
            this.pnlO2AnalyzerFrontZoneHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlO2AnalyzerFrontZoneHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlO2AnalyzerFrontZoneHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlO2AnalyzerFrontZoneHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlO2AnalyzerFrontZoneHeader.Name = "pnlO2AnalyzerFrontZoneHeader";
            this.pnlO2AnalyzerFrontZoneHeader.Size = new System.Drawing.Size(115, 33);
            this.pnlO2AnalyzerFrontZoneHeader.TabIndex = 0;
            this.pnlO2AnalyzerFrontZoneHeader.UseLabel = false;
            // 
            // chkO2AnalyzerFrontZone
            // 
            this.chkO2AnalyzerFrontZone.AutoSize = true;
            this.chkO2AnalyzerFrontZone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkO2AnalyzerFrontZone.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkO2AnalyzerFrontZone.Location = new System.Drawing.Point(0, 0);
            this.chkO2AnalyzerFrontZone.Name = "chkO2AnalyzerFrontZone";
            this.chkO2AnalyzerFrontZone.Padding = new System.Windows.Forms.Padding(6);
            this.chkO2AnalyzerFrontZone.Size = new System.Drawing.Size(115, 33);
            this.chkO2AnalyzerFrontZone.TabIndex = 0;
            this.chkO2AnalyzerFrontZone.Text = "Front Zone";
            this.chkO2AnalyzerFrontZone.UseVisualStyleBackColor = false;
            this.chkO2AnalyzerFrontZone.Click += new System.EventHandler(this.chkPpmMonitoringFrontZone_Click);
            // 
            // lblO2AnalyzerFrontZone
            // 
            this.lblO2AnalyzerFrontZone.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerFrontZone.Location = new System.Drawing.Point(0, 43);
            this.lblO2AnalyzerFrontZone.Name = "lblO2AnalyzerFrontZone";
            this.lblO2AnalyzerFrontZone.Size = new System.Drawing.Size(113, 45);
            this.lblO2AnalyzerFrontZone.TabIndex = 1;
            this.lblO2AnalyzerFrontZone.Text = "0";
            this.lblO2AnalyzerFrontZone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblO2AnalyzerFrontZoneUnit
            // 
            this.lblO2AnalyzerFrontZoneUnit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerFrontZoneUnit.Location = new System.Drawing.Point(0, 98);
            this.lblO2AnalyzerFrontZoneUnit.Name = "lblO2AnalyzerFrontZoneUnit";
            this.lblO2AnalyzerFrontZoneUnit.Size = new System.Drawing.Size(113, 25);
            this.lblO2AnalyzerFrontZoneUnit.TabIndex = 2;
            this.lblO2AnalyzerFrontZoneUnit.Text = "ppm";
            this.lblO2AnalyzerFrontZoneUnit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlO2AnalyzerExitZone
            // 
            this.pnlO2AnalyzerExitZone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlO2AnalyzerExitZone.BorderColor = System.Drawing.Color.Black;
            this.pnlO2AnalyzerExitZone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlO2AnalyzerExitZone.Controls.Add(this.pnlO2AnalyzerExitZoneHeader);
            this.pnlO2AnalyzerExitZone.Controls.Add(this.lblO2AnalyzerExitZone);
            this.pnlO2AnalyzerExitZone.Controls.Add(this.lblO2AnalyzerExitZoneUnit);
            this.pnlO2AnalyzerExitZone.Curvature = 1;
            this.pnlO2AnalyzerExitZone.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlO2AnalyzerExitZone.Location = new System.Drawing.Point(140, 60);
            this.pnlO2AnalyzerExitZone.Name = "pnlO2AnalyzerExitZone";
            this.pnlO2AnalyzerExitZone.Size = new System.Drawing.Size(115, 130);
            this.pnlO2AnalyzerExitZone.TabIndex = 2;
            this.pnlO2AnalyzerExitZone.UseLabel = false;
            // 
            // pnlO2AnalyzerExitZoneHeader
            // 
            this.pnlO2AnalyzerExitZoneHeader.BackColor = System.Drawing.Color.Gray;
            this.pnlO2AnalyzerExitZoneHeader.BackColor2 = System.Drawing.Color.LightGray;
            this.pnlO2AnalyzerExitZoneHeader.BorderColor = System.Drawing.Color.Gray;
            this.pnlO2AnalyzerExitZoneHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlO2AnalyzerExitZoneHeader.Controls.Add(this.chkO2AAnalyzerExitZone);
            this.pnlO2AnalyzerExitZoneHeader.Curvature = 1;
            this.pnlO2AnalyzerExitZoneHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlO2AnalyzerExitZoneHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlO2AnalyzerExitZoneHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlO2AnalyzerExitZoneHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlO2AnalyzerExitZoneHeader.Name = "pnlO2AnalyzerExitZoneHeader";
            this.pnlO2AnalyzerExitZoneHeader.Size = new System.Drawing.Size(115, 33);
            this.pnlO2AnalyzerExitZoneHeader.TabIndex = 0;
            this.pnlO2AnalyzerExitZoneHeader.UseLabel = false;
            // 
            // chkO2AAnalyzerExitZone
            // 
            this.chkO2AAnalyzerExitZone.AutoSize = true;
            this.chkO2AAnalyzerExitZone.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkO2AAnalyzerExitZone.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkO2AAnalyzerExitZone.Location = new System.Drawing.Point(0, 0);
            this.chkO2AAnalyzerExitZone.Name = "chkO2AAnalyzerExitZone";
            this.chkO2AAnalyzerExitZone.Padding = new System.Windows.Forms.Padding(6);
            this.chkO2AAnalyzerExitZone.Size = new System.Drawing.Size(115, 33);
            this.chkO2AAnalyzerExitZone.TabIndex = 0;
            this.chkO2AAnalyzerExitZone.Text = "Exit Zone";
            this.chkO2AAnalyzerExitZone.UseVisualStyleBackColor = false;
            this.chkO2AAnalyzerExitZone.Click += new System.EventHandler(this.chkPpmMonitoringExitZone_Click);
            // 
            // lblO2AnalyzerExitZone
            // 
            this.lblO2AnalyzerExitZone.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerExitZone.Location = new System.Drawing.Point(0, 43);
            this.lblO2AnalyzerExitZone.Name = "lblO2AnalyzerExitZone";
            this.lblO2AnalyzerExitZone.Size = new System.Drawing.Size(113, 45);
            this.lblO2AnalyzerExitZone.TabIndex = 1;
            this.lblO2AnalyzerExitZone.Text = "0";
            this.lblO2AnalyzerExitZone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblO2AnalyzerExitZoneUnit
            // 
            this.lblO2AnalyzerExitZoneUnit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerExitZoneUnit.Location = new System.Drawing.Point(0, 98);
            this.lblO2AnalyzerExitZoneUnit.Name = "lblO2AnalyzerExitZoneUnit";
            this.lblO2AnalyzerExitZoneUnit.Size = new System.Drawing.Size(113, 25);
            this.lblO2AnalyzerExitZoneUnit.TabIndex = 2;
            this.lblO2AnalyzerExitZoneUnit.Text = "ppm";
            this.lblO2AnalyzerExitZoneUnit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlO2AnalyzerReflow
            // 
            this.pnlO2AnalyzerReflow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlO2AnalyzerReflow.BorderColor = System.Drawing.Color.Black;
            this.pnlO2AnalyzerReflow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlO2AnalyzerReflow.Controls.Add(this.pnlO2AnalyzerReflowHeader);
            this.pnlO2AnalyzerReflow.Controls.Add(this.lblO2AnalyzerReflow);
            this.pnlO2AnalyzerReflow.Controls.Add(this.lblO2AnalyzerReflowUnit);
            this.pnlO2AnalyzerReflow.Curvature = 1;
            this.pnlO2AnalyzerReflow.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlO2AnalyzerReflow.Location = new System.Drawing.Point(265, 60);
            this.pnlO2AnalyzerReflow.Name = "pnlO2AnalyzerReflow";
            this.pnlO2AnalyzerReflow.Size = new System.Drawing.Size(115, 130);
            this.pnlO2AnalyzerReflow.TabIndex = 3;
            this.pnlO2AnalyzerReflow.UseLabel = false;
            // 
            // pnlO2AnalyzerReflowHeader
            // 
            this.pnlO2AnalyzerReflowHeader.BackColor = System.Drawing.Color.Gray;
            this.pnlO2AnalyzerReflowHeader.BackColor2 = System.Drawing.Color.LightGray;
            this.pnlO2AnalyzerReflowHeader.BorderColor = System.Drawing.Color.Gray;
            this.pnlO2AnalyzerReflowHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlO2AnalyzerReflowHeader.Controls.Add(this.chkO2AnalyzerReflow);
            this.pnlO2AnalyzerReflowHeader.Curvature = 1;
            this.pnlO2AnalyzerReflowHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlO2AnalyzerReflowHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlO2AnalyzerReflowHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlO2AnalyzerReflowHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlO2AnalyzerReflowHeader.Name = "pnlO2AnalyzerReflowHeader";
            this.pnlO2AnalyzerReflowHeader.Size = new System.Drawing.Size(115, 33);
            this.pnlO2AnalyzerReflowHeader.TabIndex = 0;
            this.pnlO2AnalyzerReflowHeader.UseLabel = false;
            // 
            // chkO2AnalyzerReflow
            // 
            this.chkO2AnalyzerReflow.AutoSize = true;
            this.chkO2AnalyzerReflow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkO2AnalyzerReflow.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkO2AnalyzerReflow.Location = new System.Drawing.Point(0, 0);
            this.chkO2AnalyzerReflow.Name = "chkO2AnalyzerReflow";
            this.chkO2AnalyzerReflow.Padding = new System.Windows.Forms.Padding(6);
            this.chkO2AnalyzerReflow.Size = new System.Drawing.Size(115, 33);
            this.chkO2AnalyzerReflow.TabIndex = 0;
            this.chkO2AnalyzerReflow.Text = "Reflow";
            this.chkO2AnalyzerReflow.UseVisualStyleBackColor = false;
            this.chkO2AnalyzerReflow.Click += new System.EventHandler(this.chkPpmMonitoringReflow_Click);
            // 
            // lblO2AnalyzerReflow
            // 
            this.lblO2AnalyzerReflow.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerReflow.Location = new System.Drawing.Point(0, 43);
            this.lblO2AnalyzerReflow.Name = "lblO2AnalyzerReflow";
            this.lblO2AnalyzerReflow.Size = new System.Drawing.Size(113, 45);
            this.lblO2AnalyzerReflow.TabIndex = 1;
            this.lblO2AnalyzerReflow.Text = "0";
            this.lblO2AnalyzerReflow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblO2AnalyzerReflowUnit
            // 
            this.lblO2AnalyzerReflowUnit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerReflowUnit.Location = new System.Drawing.Point(0, 98);
            this.lblO2AnalyzerReflowUnit.Name = "lblO2AnalyzerReflowUnit";
            this.lblO2AnalyzerReflowUnit.Size = new System.Drawing.Size(113, 25);
            this.lblO2AnalyzerReflowUnit.TabIndex = 2;
            this.lblO2AnalyzerReflowUnit.Text = "ppm";
            this.lblO2AnalyzerReflowUnit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlO2AnalyzerSupply
            // 
            this.pnlO2AnalyzerSupply.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.pnlO2AnalyzerSupply.BorderColor = System.Drawing.Color.Black;
            this.pnlO2AnalyzerSupply.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlO2AnalyzerSupply.Controls.Add(this.pnlO2AnalyzerSupplyHeader);
            this.pnlO2AnalyzerSupply.Controls.Add(this.lblO2AnalyzerSupply);
            this.pnlO2AnalyzerSupply.Controls.Add(this.lblO2AnalyzerSupplyUnit);
            this.pnlO2AnalyzerSupply.Curvature = 1;
            this.pnlO2AnalyzerSupply.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlO2AnalyzerSupply.Location = new System.Drawing.Point(390, 60);
            this.pnlO2AnalyzerSupply.Name = "pnlO2AnalyzerSupply";
            this.pnlO2AnalyzerSupply.Size = new System.Drawing.Size(115, 130);
            this.pnlO2AnalyzerSupply.TabIndex = 4;
            this.pnlO2AnalyzerSupply.UseLabel = false;
            // 
            // pnlO2AnalyzerSupplyHeader
            // 
            this.pnlO2AnalyzerSupplyHeader.BackColor = System.Drawing.Color.Gray;
            this.pnlO2AnalyzerSupplyHeader.BackColor2 = System.Drawing.Color.LightGray;
            this.pnlO2AnalyzerSupplyHeader.BorderColor = System.Drawing.Color.Gray;
            this.pnlO2AnalyzerSupplyHeader.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlO2AnalyzerSupplyHeader.Controls.Add(this.chkO2AnalyzerSupply);
            this.pnlO2AnalyzerSupplyHeader.Curvature = 1;
            this.pnlO2AnalyzerSupplyHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlO2AnalyzerSupplyHeader.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.pnlO2AnalyzerSupplyHeader.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlO2AnalyzerSupplyHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlO2AnalyzerSupplyHeader.Name = "pnlO2AnalyzerSupplyHeader";
            this.pnlO2AnalyzerSupplyHeader.Size = new System.Drawing.Size(115, 33);
            this.pnlO2AnalyzerSupplyHeader.TabIndex = 0;
            this.pnlO2AnalyzerSupplyHeader.UseLabel = false;
            // 
            // chkO2AnalyzerSupply
            // 
            this.chkO2AnalyzerSupply.AutoSize = true;
            this.chkO2AnalyzerSupply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkO2AnalyzerSupply.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkO2AnalyzerSupply.Location = new System.Drawing.Point(0, 0);
            this.chkO2AnalyzerSupply.Name = "chkO2AnalyzerSupply";
            this.chkO2AnalyzerSupply.Padding = new System.Windows.Forms.Padding(6);
            this.chkO2AnalyzerSupply.Size = new System.Drawing.Size(115, 33);
            this.chkO2AnalyzerSupply.TabIndex = 0;
            this.chkO2AnalyzerSupply.Text = "Supply";
            this.chkO2AnalyzerSupply.UseVisualStyleBackColor = false;
            this.chkO2AnalyzerSupply.Click += new System.EventHandler(this.chkPpmMonitoringSupply_Click);
            // 
            // lblO2AnalyzerSupply
            // 
            this.lblO2AnalyzerSupply.Font = new System.Drawing.Font("맑은 고딕", 24F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerSupply.Location = new System.Drawing.Point(0, 43);
            this.lblO2AnalyzerSupply.Name = "lblO2AnalyzerSupply";
            this.lblO2AnalyzerSupply.Size = new System.Drawing.Size(113, 45);
            this.lblO2AnalyzerSupply.TabIndex = 1;
            this.lblO2AnalyzerSupply.Text = "0";
            this.lblO2AnalyzerSupply.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblO2AnalyzerSupplyUnit
            // 
            this.lblO2AnalyzerSupplyUnit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblO2AnalyzerSupplyUnit.Location = new System.Drawing.Point(0, 98);
            this.lblO2AnalyzerSupplyUnit.Name = "lblO2AnalyzerSupplyUnit";
            this.lblO2AnalyzerSupplyUnit.Size = new System.Drawing.Size(113, 25);
            this.lblO2AnalyzerSupplyUnit.TabIndex = 2;
            this.lblO2AnalyzerSupplyUnit.Text = "ppm";
            this.lblO2AnalyzerSupplyUnit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(0, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 22);
            this.label1.TabIndex = 3;
            this.label1.Text = "( 250~350 kpa )";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // N2BalanceOperationForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1000, 353);
            this.Controls.Add(this.menuStrip);
            this.Controls.Add(this.pnlRoot);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "N2BalanceOperationForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "N2 Balance";
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.pnlRoot.ResumeLayout(false);
            this.customPanel1.ResumeLayout(false);
            this.customPanel1.PerformLayout();
            this.customPanel2.ResumeLayout(false);
            this.customPanel2.PerformLayout();
            this.pnlN2Supply.ResumeLayout(false);
            this.pnlN2Supply.PerformLayout();
            this.pnlN2SupplyHeader.ResumeLayout(false);
            this.pnlN2SupplyHeader.PerformLayout();
            this.pnlN2FlowRate.ResumeLayout(false);
            this.pnlN2FlowRateHeader.ResumeLayout(false);
            this.pnlN2FlowRateHeader.PerformLayout();
            this.pnlN2Pressure.ResumeLayout(false);
            this.pnlN2PressureHeader.ResumeLayout(false);
            this.pnlN2PressureHeader.PerformLayout();
            this.pnlFrontZoneFlowRate.ResumeLayout(false);
            this.pnlFrontZoneFlowRate.PerformLayout();
            this.pnlFrontZoneFlowRateHeader.ResumeLayout(false);
            this.pnlFrontZoneFlowRateHeader.PerformLayout();
            this.pnlExitZoneFlowRate.ResumeLayout(false);
            this.pnlExitZoneFlowRate.PerformLayout();
            this.pnlExitZoneFlowRateHeader.ResumeLayout(false);
            this.pnlExitZoneFlowRateHeader.PerformLayout();
            this.pnlPpmMonitoring.ResumeLayout(false);
            this.pnlPpmMonitoringHeader.ResumeLayout(false);
            this.pnlPpmMonitoringHeader.PerformLayout();
            this.pnlO2AnalyzerFrontZone.ResumeLayout(false);
            this.pnlO2AnalyzerFrontZoneHeader.ResumeLayout(false);
            this.pnlO2AnalyzerFrontZoneHeader.PerformLayout();
            this.pnlO2AnalyzerExitZone.ResumeLayout(false);
            this.pnlO2AnalyzerExitZoneHeader.ResumeLayout(false);
            this.pnlO2AnalyzerExitZoneHeader.PerformLayout();
            this.pnlO2AnalyzerReflow.ResumeLayout(false);
            this.pnlO2AnalyzerReflowHeader.ResumeLayout(false);
            this.pnlO2AnalyzerReflowHeader.PerformLayout();
            this.pnlO2AnalyzerSupply.ResumeLayout(false);
            this.pnlO2AnalyzerSupplyHeader.ResumeLayout(false);
            this.pnlO2AnalyzerSupplyHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private NamkangControls.CustomPanel customPanel1;
        private NamkangControls.CustomPanel customPanel2;
        private System.Windows.Forms.Label labelForceAirO2Sv1Ppm;
        private System.Windows.Forms.CheckBox chkForceAirO2Sv1Ppm;
        private System.Windows.Forms.Label lblO2AnalyzerWaitingTime;
        private System.Windows.Forms.Label label1;
    }
}