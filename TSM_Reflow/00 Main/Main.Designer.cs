namespace TSM_Reflow
{
    partial class Main
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.uiMainMenuStrip = new System.Windows.Forms.MenuStrip();
            this.uiMenu_LogIn = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuOpenRecipe = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuSaveAsRecipe = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuEditRecipe = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuDeleteRecipe = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.MnuExitProgram = new System.Windows.Forms.ToolStripMenuItem();
            this.Menu_Run = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuChangeAuto = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuChangeAutoStop = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuChangeManual = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Run_Clean = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.MnuChangeBypass = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuSleepMode = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuChangeStop = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowReflowSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowOperation = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuEnvironment = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Environment_Advance = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Environment_AlarmLevelSetup = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Enviroment_AlarmGuide = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Environment_MaintenanceSchedule = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Environment_Lubrication = new System.Windows.Forms.ToolStripMenuItem();
            this.Menu_ProductionControl = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_UserSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_PVCycle = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_ErrorLog = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_PVLog = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_MotorSensorStatus = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_Power = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_Flowrate = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_IODisplay = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_BMLogViewer = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_ProductionControl_HOLogViewer = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowSecsGem = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowINFAC = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_INFAC_UseSendingLog = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_A = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Help = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Help_ResetAlarm = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Help_ResetBuzzer = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_Help_Help = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.uiMenu_Help_Version = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_MultiTasking = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_SSMC = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_SSMC_SSMCLog = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowYURA = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_YURA_Setting = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_YURA_Log = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowSTF = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_PLCCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.uiMenu_AntiFlex = new System.Windows.Forms.ToolStripMenuItem();
            this.logsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowPlcLogs = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowMainLogs = new System.Windows.Forms.ToolStripMenuItem();
            this.MnuShowNoticeLog = new System.Windows.Forms.ToolStripMenuItem();
            this.uiProgressBar = new System.Windows.Forms.ProgressBar();
            this.uiMainMid = new System.Windows.Forms.SplitContainer();
            this.uiMainMidTop = new System.Windows.Forms.SplitContainer();
            this.uiMainMidTop_Notice1 = new NamkangControls.CustomPanel();
            this.uiMainMidTop_Panel_Lamp = new NamkangControls.CustomPanel();
            this.uiMainMiddleTop_LampR = new System.Windows.Forms.Label();
            this.uiMainMiddleTop_LampY = new System.Windows.Forms.Label();
            this.uiMainMiddleTop_LampG = new System.Windows.Forms.Label();
            this.uiMainMiddleTop_Lbl_BuzzerRun = new System.Windows.Forms.Label();
            this.uiMainMiddleTop_Lbl_BuzzerAlarm = new System.Windows.Forms.Label();
            this.uiMainMiddleTop_Lbl_BuzzerWarning = new System.Windows.Forms.Label();
            this._topRunStateElapsedTimer = new NamkangControls.NTimer();
            this.uiMainMidTop_Lbl_RunStatus = new System.Windows.Forms.Label();
            this.uiMainMidTop_Lbl_FileName = new System.Windows.Forms.Label();
            this.uiMainMidTop_Lbl_FilePath = new System.Windows.Forms.Label();
            this.txtRunState = new System.Windows.Forms.TextBox();
            this.uiMainMidTop_Tbx_FileName = new System.Windows.Forms.TextBox();
            this.uiMainMidTop_Tbx_FilePath = new System.Windows.Forms.TextBox();
            this.uiMainMidTop_Notice2 = new NamkangControls.CustomPanel();
            this.uiMainMidTop_Lbl_AlarmStatus = new System.Windows.Forms.Label();
            this.uiMainMidTop_Lbl_Notice = new System.Windows.Forms.Label();
            this.uiMainMidTop_Lbl_Maintenance = new System.Windows.Forms.Label();
            this.uiMainMidTop_Tbx_AlarmStatus = new System.Windows.Forms.TextBox();
            this.uiMainMidTop_Tbx_Notice = new System.Windows.Forms.TextBox();
            this.uiMainMidTop_Tbx_Maintanence = new System.Windows.Forms.TextBox();
            this.uiMainMidBot = new System.Windows.Forms.SplitContainer();
            this.MainTabPages = new System.Windows.Forms.TabControl();
            this.tabMainTemp = new System.Windows.Forms.TabPage();
            this.pnlPageDisplay1 = new NamkangControls.CustomPanel();
            this.uiBotHeaterMonitorPanel = new NamkangControls.CustomPanel();
            this.uiTopHeaterMonitorPanel = new NamkangControls.CustomPanel();
            this.tabEcMotorMonitor = new System.Windows.Forms.TabPage();
            this.pnlEcMotorMonitor = new System.Windows.Forms.FlowLayoutPanel();
            this.TabN2FlowrateControlMonitor = new System.Windows.Forms.TabPage();
            this.PnlN2FlowrateControlMonitor = new System.Windows.Forms.FlowLayoutPanel();
            this.TabRegulatorPressureMonitor = new System.Windows.Forms.TabPage();
            this.PnlRegulatorPressureMonitor = new System.Windows.Forms.FlowLayoutPanel();
            this.TabExhaustDuctControlMonitor = new System.Windows.Forms.TabPage();
            this.PnlExhaustDuctControlMonitor = new System.Windows.Forms.FlowLayoutPanel();
            this.uiExtendableMonitorPanel = new TSM_Reflow.Controls.NGradientPanel();
            this.uiMainToolStrip = new System.Windows.Forms.ToolStrip();
            this.uiMainTop_Btn_Login = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.BtnOpenRecipe = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.BtnShowReflowSetup = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.BtnShowOperation = new System.Windows.Forms.ToolStripButton();
            this.BtnShowAdvanced = new System.Windows.Forms.ToolStripButton();
            this.BtnShowAlarmLevel = new System.Windows.Forms.ToolStripButton();
            this.BtnShowMaintenaceMessage = new System.Windows.Forms.ToolStripButton();
            this.BtnShowLubrication = new System.Windows.Forms.ToolStripButton();
            this.BtnShowPSA = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.Btn_PVLog = new System.Windows.Forms.ToolStripButton();
            this.Btn_AlarmLog = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.uiMainTop_Btn_Help = new System.Windows.Forms.ToolStripButton();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.uiMainTop_Btn_TmpOffset = new System.Windows.Forms.ToolStripButton();
            this.btnTempState = new System.Windows.Forms.ToolStripButton();
            this.uiMainTop_Btn_O2Control = new System.Windows.Forms.ToolStripButton();
            this.uiMainTop_Btn_WeeklyTimer = new System.Windows.Forms.ToolStripButton();
            this.uiMainTop_Tbx_Type = new System.Windows.Forms.ToolStripButton();
            this.TslMovingPSAO2Purity = new System.Windows.Forms.ToolStripLabel();
            this.TslMovingPSASwingTime = new System.Windows.Forms.ToolStripLabel();
            this.TslPSAO2Purity = new System.Windows.Forms.ToolStripLabel();
            this.TslPSASwingTime = new System.Windows.Forms.ToolStripLabel();
            this.TsbPSAAutoTuning = new System.Windows.Forms.ToolStripButton();
            this.uiMainTop_Btn_JobName = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.uiMainTop_Btn_UPS = new System.Windows.Forms.ToolStripButton();
            this.uiLblHanwhaIdleTime = new System.Windows.Forms.ToolStripLabel();
            this.uiEventSenderConnected = new System.Windows.Forms.ToolStripLabel();
            this.LblBcdSysType = new System.Windows.Forms.ToolStripLabel();
            this.LblBarcodeDisplay = new System.Windows.Forms.ToolStripLabel();
            this._buttonStatusTimer = new System.Windows.Forms.Timer(this.components);
            this.PSAVoltTimer = new System.Windows.Forms.Timer(this.components);
            this.uiMainBot_Panel = new System.Windows.Forms.Panel();
            this.uiMainBot_Btn_Clean = new System.Windows.Forms.Button();
            this.BtnExitProgram = new System.Windows.Forms.Button();
            this.uiMainBot_Btn_ResetBuzzer = new System.Windows.Forms.Button();
            this.uiMainBot_Btn_ResetAlarm = new System.Windows.Forms.Button();
            this.BtnResetPCBCount = new System.Windows.Forms.Button();
            this.BtnDeletePCBIcon = new System.Windows.Forms.Button();
            this.BtnChangeManual = new System.Windows.Forms.Button();
            this.BtnChangeAutoStop = new System.Windows.Forms.Button();
            this.BtnChangeAuto = new System.Windows.Forms.Button();
            this.uiMainBot = new System.Windows.Forms.Panel();
            this._midRunStateElapsedTimer = new System.Windows.Forms.Timer(this.components);
            this._autoLogOutTimer = new System.Windows.Forms.Timer(this.components);
            this.uiMainBot_SecsGemStatusBar = new System.Windows.Forms.Panel();
            this.uiMainBot_SECSGEM_Lbl_Status = new System.Windows.Forms.Label();
            this.uiMainBot_SECSGEM_Btn_Stop = new System.Windows.Forms.Button();
            this.uiMainBot_SECSGEM_Btn_Start = new System.Windows.Forms.Button();
            this.uiMainBot_SECSGEM_Lbl_Title = new System.Windows.Forms.Label();
            this.uiMainBot_SECSGEM_Btn_Offline = new System.Windows.Forms.Button();
            this.uiMainBot_SECSGEM_Btn_Local = new System.Windows.Forms.Button();
            this.uiMainBot_SECSGEM_Btn_Remote = new System.Windows.Forms.Button();
            this._refreshTimer = new System.Windows.Forms.Timer(this.components);
            this.uiBtn_HideInfo = new System.Windows.Forms.Button();
            this.uiMainMenuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiMainMid)).BeginInit();
            this.uiMainMid.Panel1.SuspendLayout();
            this.uiMainMid.Panel2.SuspendLayout();
            this.uiMainMid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiMainMidTop)).BeginInit();
            this.uiMainMidTop.Panel1.SuspendLayout();
            this.uiMainMidTop.Panel2.SuspendLayout();
            this.uiMainMidTop.SuspendLayout();
            this.uiMainMidTop_Notice1.SuspendLayout();
            this.uiMainMidTop_Panel_Lamp.SuspendLayout();
            this.uiMainMidTop_Notice2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiMainMidBot)).BeginInit();
            this.uiMainMidBot.Panel1.SuspendLayout();
            this.uiMainMidBot.Panel2.SuspendLayout();
            this.uiMainMidBot.SuspendLayout();
            this.MainTabPages.SuspendLayout();
            this.tabMainTemp.SuspendLayout();
            this.pnlPageDisplay1.SuspendLayout();
            this.tabEcMotorMonitor.SuspendLayout();
            this.TabN2FlowrateControlMonitor.SuspendLayout();
            this.TabRegulatorPressureMonitor.SuspendLayout();
            this.TabExhaustDuctControlMonitor.SuspendLayout();
            this.uiMainToolStrip.SuspendLayout();
            this.uiMainBot_Panel.SuspendLayout();
            this.uiMainBot.SuspendLayout();
            this.uiMainBot_SecsGemStatusBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiMainMenuStrip
            // 
            this.uiMainMenuStrip.AutoSize = false;
            this.uiMainMenuStrip.BackColor = System.Drawing.SystemColors.Control;
            this.uiMainMenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.uiMainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uiMenu_LogIn,
            this.MnuFile,
            this.Menu_Run,
            this.MnuShowReflowSetup,
            this.MnuShowOperation,
            this.MnuEnvironment,
            this.Menu_ProductionControl,
            this.MnuShowSecsGem,
            this.MnuShowINFAC,
            this.uiMenu_Help,
            this.uiMenu_MultiTasking,
            this.uiMenu_SSMC,
            this.MnuShowYURA,
            this.MnuShowSTF,
            this.uiMenu_PLCCheck,
            this.uiMenu_AntiFlex,
            this.logsToolStripMenuItem});
            this.uiMainMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.uiMainMenuStrip.Name = "uiMainMenuStrip";
            this.uiMainMenuStrip.Size = new System.Drawing.Size(1529, 24);
            this.uiMainMenuStrip.TabIndex = 0;
            // 
            // uiMenu_LogIn
            // 
            this.uiMenu_LogIn.Checked = true;
            this.uiMenu_LogIn.CheckState = System.Windows.Forms.CheckState.Checked;
            this.uiMenu_LogIn.Name = "uiMenu_LogIn";
            this.uiMenu_LogIn.Size = new System.Drawing.Size(49, 20);
            this.uiMenu_LogIn.Text = "LogIn";
            this.uiMenu_LogIn.Click += new System.EventHandler(this.MenuLogin_Click);
            // 
            // MnuFile
            // 
            this.MnuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MnuOpenRecipe,
            this.MnuSaveAsRecipe,
            this.MnuEditRecipe,
            this.MnuDeleteRecipe,
            this.toolStripSeparator1,
            this.MnuExitProgram});
            this.MnuFile.Name = "MnuFile";
            this.MnuFile.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F)));
            this.MnuFile.Size = new System.Drawing.Size(51, 20);
            this.MnuFile.Text = "File(&F)";
            this.MnuFile.Click += new System.EventHandler(this.MenuFile_Click);
            // 
            // MnuOpenRecipe
            // 
            this.MnuOpenRecipe.Name = "MnuOpenRecipe";
            this.MnuOpenRecipe.ShortcutKeyDisplayString = "Ctrl+F1";
            this.MnuOpenRecipe.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F1)));
            this.MnuOpenRecipe.Size = new System.Drawing.Size(180, 22);
            this.MnuOpenRecipe.Text = "Open(&O)";
            this.MnuOpenRecipe.Click += new System.EventHandler(this.MenuFile_Open_Click);
            // 
            // MnuSaveAsRecipe
            // 
            this.MnuSaveAsRecipe.Name = "MnuSaveAsRecipe";
            this.MnuSaveAsRecipe.ShortcutKeyDisplayString = "Ctrl+F2";
            this.MnuSaveAsRecipe.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F2)));
            this.MnuSaveAsRecipe.Size = new System.Drawing.Size(180, 22);
            this.MnuSaveAsRecipe.Text = "Save As(&A)";
            this.MnuSaveAsRecipe.Click += new System.EventHandler(this.MenuFile_SaveAs_Click);
            // 
            // MnuEditRecipe
            // 
            this.MnuEditRecipe.Name = "MnuEditRecipe";
            this.MnuEditRecipe.ShortcutKeyDisplayString = "Ctrl+F3";
            this.MnuEditRecipe.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F3)));
            this.MnuEditRecipe.Size = new System.Drawing.Size(180, 22);
            this.MnuEditRecipe.Text = "Edit(&E)";
            this.MnuEditRecipe.Click += new System.EventHandler(this.MenuEdit_Click);
            // 
            // MnuDeleteRecipe
            // 
            this.MnuDeleteRecipe.Name = "MnuDeleteRecipe";
            this.MnuDeleteRecipe.ShortcutKeyDisplayString = "Ctrl+F4";
            this.MnuDeleteRecipe.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F4)));
            this.MnuDeleteRecipe.Size = new System.Drawing.Size(180, 22);
            this.MnuDeleteRecipe.Text = "Delete(&D)";
            this.MnuDeleteRecipe.Click += new System.EventHandler(this.MenuDelete_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // MnuExitProgram
            // 
            this.MnuExitProgram.Name = "MnuExitProgram";
            this.MnuExitProgram.ShortcutKeys = System.Windows.Forms.Keys.F12;
            this.MnuExitProgram.Size = new System.Drawing.Size(180, 22);
            this.MnuExitProgram.Text = "Exit";
            this.MnuExitProgram.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // Menu_Run
            // 
            this.Menu_Run.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MnuChangeAuto,
            this.MnuChangeAutoStop,
            this.MnuChangeManual,
            this.uiMenu_Run_Clean,
            this.toolStripSeparator6,
            this.MnuChangeBypass,
            this.MnuSleepMode,
            this.MnuChangeStop});
            this.Menu_Run.Name = "Menu_Run";
            this.Menu_Run.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.R)));
            this.Menu_Run.Size = new System.Drawing.Size(55, 20);
            this.Menu_Run.Text = "Run(&R)";
            // 
            // MnuChangeAuto
            // 
            this.MnuChangeAuto.Name = "MnuChangeAuto";
            this.MnuChangeAuto.ShortcutKeyDisplayString = "F1";
            this.MnuChangeAuto.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.MnuChangeAuto.Size = new System.Drawing.Size(145, 22);
            this.MnuChangeAuto.Text = "Auto";
            this.MnuChangeAuto.Click += new System.EventHandler(this.MenuAutoRun_Click);
            // 
            // MnuChangeAutoStop
            // 
            this.MnuChangeAutoStop.Name = "MnuChangeAutoStop";
            this.MnuChangeAutoStop.ShortcutKeyDisplayString = "F2";
            this.MnuChangeAutoStop.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.MnuChangeAutoStop.Size = new System.Drawing.Size(145, 22);
            this.MnuChangeAutoStop.Text = "AutoStop";
            this.MnuChangeAutoStop.Click += new System.EventHandler(this.MenuAutoStop_Click);
            // 
            // MnuChangeManual
            // 
            this.MnuChangeManual.Name = "MnuChangeManual";
            this.MnuChangeManual.ShortcutKeyDisplayString = "F3";
            this.MnuChangeManual.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.MnuChangeManual.Size = new System.Drawing.Size(145, 22);
            this.MnuChangeManual.Text = "Manual";
            this.MnuChangeManual.Click += new System.EventHandler(this.MenuManualRun_Click);
            // 
            // uiMenu_Run_Clean
            // 
            this.uiMenu_Run_Clean.Name = "uiMenu_Run_Clean";
            this.uiMenu_Run_Clean.ShortcutKeyDisplayString = "F4";
            this.uiMenu_Run_Clean.ShortcutKeys = System.Windows.Forms.Keys.F4;
            this.uiMenu_Run_Clean.Size = new System.Drawing.Size(145, 22);
            this.uiMenu_Run_Clean.Text = "세정";
            this.uiMenu_Run_Clean.Click += new System.EventHandler(this.MenuCleanRun_Click);
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(142, 6);
            // 
            // MnuChangeBypass
            // 
            this.MnuChangeBypass.Name = "MnuChangeBypass";
            this.MnuChangeBypass.Size = new System.Drawing.Size(145, 22);
            this.MnuChangeBypass.Text = "BY PASS";
            this.MnuChangeBypass.Click += new System.EventHandler(this.MenuBypass_Click);
            // 
            // MnuSleepMode
            // 
            this.MnuSleepMode.Name = "MnuSleepMode";
            this.MnuSleepMode.Size = new System.Drawing.Size(145, 22);
            this.MnuSleepMode.Text = "Sleep";
            this.MnuSleepMode.Click += new System.EventHandler(this.MnuSleepMode_Click);
            // 
            // MnuChangeStop
            // 
            this.MnuChangeStop.Name = "MnuChangeStop";
            this.MnuChangeStop.Size = new System.Drawing.Size(145, 22);
            this.MnuChangeStop.Text = "Stop";
            this.MnuChangeStop.Click += new System.EventHandler(this.MenuManualStop_Click);
            // 
            // MnuShowReflowSetup
            // 
            this.MnuShowReflowSetup.Name = "MnuShowReflowSetup";
            this.MnuShowReflowSetup.Size = new System.Drawing.Size(65, 20);
            this.MnuShowReflowSetup.Text = "Setup(&S)";
            this.MnuShowReflowSetup.Click += new System.EventHandler(this.MenuSetup_Click);
            // 
            // MnuShowOperation
            // 
            this.MnuShowOperation.Name = "MnuShowOperation";
            this.MnuShowOperation.Size = new System.Drawing.Size(78, 20);
            this.MnuShowOperation.Text = "Operate(&O)";
            this.MnuShowOperation.Click += new System.EventHandler(this.MenuOperate_Click);
            // 
            // MnuEnvironment
            // 
            this.MnuEnvironment.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uiMenu_Environment_Advance,
            this.uiMenu_Environment_AlarmLevelSetup,
            this.uiMenu_Enviroment_AlarmGuide,
            this.uiMenu_Environment_MaintenanceSchedule,
            this.uiMenu_Environment_Lubrication});
            this.MnuEnvironment.Name = "MnuEnvironment";
            this.MnuEnvironment.Size = new System.Drawing.Size(101, 20);
            this.MnuEnvironment.Text = "Environment(&E)";
            this.MnuEnvironment.Click += new System.EventHandler(this.MenuEnvironment_Click);
            // 
            // uiMenu_Environment_Advance
            // 
            this.uiMenu_Environment_Advance.Name = "uiMenu_Environment_Advance";
            this.uiMenu_Environment_Advance.Size = new System.Drawing.Size(273, 22);
            this.uiMenu_Environment_Advance.Text = "Advance";
            this.uiMenu_Environment_Advance.Click += new System.EventHandler(this.MenuAdvanced_Click);
            // 
            // uiMenu_Environment_AlarmLevelSetup
            // 
            this.uiMenu_Environment_AlarmLevelSetup.Name = "uiMenu_Environment_AlarmLevelSetup";
            this.uiMenu_Environment_AlarmLevelSetup.Size = new System.Drawing.Size(273, 22);
            this.uiMenu_Environment_AlarmLevelSetup.Text = "Alarm Level Setup";
            this.uiMenu_Environment_AlarmLevelSetup.Click += new System.EventHandler(this.MenuAlarmLevelSetup_Click);
            // 
            // uiMenu_Enviroment_AlarmGuide
            // 
            this.uiMenu_Enviroment_AlarmGuide.Name = "uiMenu_Enviroment_AlarmGuide";
            this.uiMenu_Enviroment_AlarmGuide.Size = new System.Drawing.Size(273, 22);
            this.uiMenu_Enviroment_AlarmGuide.Text = "Alarm Causes and Corrective Actions";
            this.uiMenu_Enviroment_AlarmGuide.Click += new System.EventHandler(this.uiMenu_Enviroment_AlarmGuide_Click);
            // 
            // uiMenu_Environment_MaintenanceSchedule
            // 
            this.uiMenu_Environment_MaintenanceSchedule.Name = "uiMenu_Environment_MaintenanceSchedule";
            this.uiMenu_Environment_MaintenanceSchedule.Size = new System.Drawing.Size(273, 22);
            this.uiMenu_Environment_MaintenanceSchedule.Text = "Maintenance schedule";
            this.uiMenu_Environment_MaintenanceSchedule.Click += new System.EventHandler(this.MenuMaintenanceSchedule_Click);
            // 
            // uiMenu_Environment_Lubrication
            // 
            this.uiMenu_Environment_Lubrication.Name = "uiMenu_Environment_Lubrication";
            this.uiMenu_Environment_Lubrication.Size = new System.Drawing.Size(273, 22);
            this.uiMenu_Environment_Lubrication.Text = "Lubrication";
            this.uiMenu_Environment_Lubrication.Visible = false;
            this.uiMenu_Environment_Lubrication.Click += new System.EventHandler(this.MenuLubrication_Click);
            // 
            // Menu_ProductionControl
            // 
            this.Menu_ProductionControl.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uiMenu_ProductionControl_UserSettings,
            this.uiMenu_ProductionControl_PVCycle,
            this.uiMenu_ProductionControl_ErrorLog,
            this.uiMenu_ProductionControl_PVLog,
            this.uiMenu_ProductionControl_MotorSensorStatus,
            this.uiMenu_ProductionControl_Power,
            this.uiMenu_ProductionControl_Flowrate,
            this.uiMenu_ProductionControl_IODisplay,
            this.uiMenu_ProductionControl_BMLogViewer,
            this.uiMenu_ProductionControl_HOLogViewer});
            this.Menu_ProductionControl.Name = "Menu_ProductionControl";
            this.Menu_ProductionControl.Size = new System.Drawing.Size(137, 20);
            this.Menu_ProductionControl.Text = "Production Control(&P)";
            // 
            // uiMenu_ProductionControl_UserSettings
            // 
            this.uiMenu_ProductionControl_UserSettings.Name = "uiMenu_ProductionControl_UserSettings";
            this.uiMenu_ProductionControl_UserSettings.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_UserSettings.Text = "User Setting";
            this.uiMenu_ProductionControl_UserSettings.Click += new System.EventHandler(this.MenuUserSettings_Click);
            // 
            // uiMenu_ProductionControl_PVCycle
            // 
            this.uiMenu_ProductionControl_PVCycle.Name = "uiMenu_ProductionControl_PVCycle";
            this.uiMenu_ProductionControl_PVCycle.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_PVCycle.Text = "Save Info.";
            this.uiMenu_ProductionControl_PVCycle.Click += new System.EventHandler(this.MenuPVCycleSetting_Click);
            // 
            // uiMenu_ProductionControl_ErrorLog
            // 
            this.uiMenu_ProductionControl_ErrorLog.Name = "uiMenu_ProductionControl_ErrorLog";
            this.uiMenu_ProductionControl_ErrorLog.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_ErrorLog.Text = "ErrorLog";
            this.uiMenu_ProductionControl_ErrorLog.Click += new System.EventHandler(this.MenuErrorLog_Click);
            // 
            // uiMenu_ProductionControl_PVLog
            // 
            this.uiMenu_ProductionControl_PVLog.Name = "uiMenu_ProductionControl_PVLog";
            this.uiMenu_ProductionControl_PVLog.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_PVLog.Text = "PVLog";
            this.uiMenu_ProductionControl_PVLog.Click += new System.EventHandler(this.MenuPVLog_Click);
            // 
            // uiMenu_ProductionControl_MotorSensorStatus
            // 
            this.uiMenu_ProductionControl_MotorSensorStatus.Name = "uiMenu_ProductionControl_MotorSensorStatus";
            this.uiMenu_ProductionControl_MotorSensorStatus.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_MotorSensorStatus.Text = "Motor Sensor Status";
            this.uiMenu_ProductionControl_MotorSensorStatus.Visible = false;
            this.uiMenu_ProductionControl_MotorSensorStatus.Click += new System.EventHandler(this.MenuMotorSensorStatus_Click);
            // 
            // uiMenu_ProductionControl_Power
            // 
            this.uiMenu_ProductionControl_Power.Name = "uiMenu_ProductionControl_Power";
            this.uiMenu_ProductionControl_Power.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_Power.Text = "전력량정보";
            this.uiMenu_ProductionControl_Power.Click += new System.EventHandler(this.MenuElectricEnergy_Click);
            // 
            // uiMenu_ProductionControl_Flowrate
            // 
            this.uiMenu_ProductionControl_Flowrate.Name = "uiMenu_ProductionControl_Flowrate";
            this.uiMenu_ProductionControl_Flowrate.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_Flowrate.Text = "유량정보";
            this.uiMenu_ProductionControl_Flowrate.Visible = false;
            this.uiMenu_ProductionControl_Flowrate.Click += new System.EventHandler(this.MenuN2Flow_Click);
            // 
            // uiMenu_ProductionControl_IODisplay
            // 
            this.uiMenu_ProductionControl_IODisplay.Name = "uiMenu_ProductionControl_IODisplay";
            this.uiMenu_ProductionControl_IODisplay.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_IODisplay.Text = "I/O Display";
            this.uiMenu_ProductionControl_IODisplay.Click += new System.EventHandler(this.MenuDisplayIO_Click);
            // 
            // uiMenu_ProductionControl_BMLogViewer
            // 
            this.uiMenu_ProductionControl_BMLogViewer.Name = "uiMenu_ProductionControl_BMLogViewer";
            this.uiMenu_ProductionControl_BMLogViewer.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_BMLogViewer.Text = "RPMS Log";
            this.uiMenu_ProductionControl_BMLogViewer.Click += new System.EventHandler(this.MenuProductionControl_BMLogViewer_Click);
            // 
            // uiMenu_ProductionControl_HOLogViewer
            // 
            this.uiMenu_ProductionControl_HOLogViewer.Name = "uiMenu_ProductionControl_HOLogViewer";
            this.uiMenu_ProductionControl_HOLogViewer.Size = new System.Drawing.Size(184, 22);
            this.uiMenu_ProductionControl_HOLogViewer.Text = "HO Log";
            this.uiMenu_ProductionControl_HOLogViewer.Click += new System.EventHandler(this.MenuProductionControl_HOLogViewer_Click);
            // 
            // MnuShowSecsGem
            // 
            this.MnuShowSecsGem.Name = "MnuShowSecsGem";
            this.MnuShowSecsGem.Size = new System.Drawing.Size(93, 20);
            this.MnuShowSecsGem.Text = "SECS/GEM(&G)";
            this.MnuShowSecsGem.Visible = false;
            this.MnuShowSecsGem.Click += new System.EventHandler(this.MenuSECSGEM_Click);
            // 
            // MnuShowINFAC
            // 
            this.MnuShowINFAC.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uiMenu_INFAC_UseSendingLog,
            this.uiMenu_A});
            this.MnuShowINFAC.Name = "MnuShowINFAC";
            this.MnuShowINFAC.Size = new System.Drawing.Size(53, 20);
            this.MnuShowINFAC.Text = "INFAC";
            // 
            // uiMenu_INFAC_UseSendingLog
            // 
            this.uiMenu_INFAC_UseSendingLog.CheckOnClick = true;
            this.uiMenu_INFAC_UseSendingLog.Name = "uiMenu_INFAC_UseSendingLog";
            this.uiMenu_INFAC_UseSendingLog.Size = new System.Drawing.Size(150, 22);
            this.uiMenu_INFAC_UseSendingLog.Text = "로그전송 사용";
            this.uiMenu_INFAC_UseSendingLog.CheckedChanged += new System.EventHandler(this.uiToolStripMenuItem_UseSendingLog_CheckedChanged);
            // 
            // uiMenu_A
            // 
            this.uiMenu_A.Name = "uiMenu_A";
            this.uiMenu_A.Size = new System.Drawing.Size(150, 22);
            this.uiMenu_A.Text = "구분 설정";
            this.uiMenu_A.Click += new System.EventHandler(this.uiMenu_INFAC_Setup_Click);
            // 
            // uiMenu_Help
            // 
            this.uiMenu_Help.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uiMenu_Help_ResetAlarm,
            this.uiMenu_Help_ResetBuzzer,
            this.uiMenu_Help_Help,
            this.toolStripSeparator7,
            this.uiMenu_Help_Version});
            this.uiMenu_Help.Name = "uiMenu_Help";
            this.uiMenu_Help.Size = new System.Drawing.Size(61, 20);
            this.uiMenu_Help.Text = "Help(&H)";
            // 
            // uiMenu_Help_ResetAlarm
            // 
            this.uiMenu_Help_ResetAlarm.Name = "uiMenu_Help_ResetAlarm";
            this.uiMenu_Help_ResetAlarm.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.uiMenu_Help_ResetAlarm.Size = new System.Drawing.Size(157, 22);
            this.uiMenu_Help_ResetAlarm.Text = "ErrorClear";
            this.uiMenu_Help_ResetAlarm.Visible = false;
            this.uiMenu_Help_ResetAlarm.Click += new System.EventHandler(this.MenuHelp_ResetAlarm_Click);
            // 
            // uiMenu_Help_ResetBuzzer
            // 
            this.uiMenu_Help_ResetBuzzer.Name = "uiMenu_Help_ResetBuzzer";
            this.uiMenu_Help_ResetBuzzer.ShortcutKeys = System.Windows.Forms.Keys.F6;
            this.uiMenu_Help_ResetBuzzer.Size = new System.Drawing.Size(157, 22);
            this.uiMenu_Help_ResetBuzzer.Text = "BuzzerClear";
            this.uiMenu_Help_ResetBuzzer.Visible = false;
            this.uiMenu_Help_ResetBuzzer.Click += new System.EventHandler(this.BtnResetBuzzer_Click);
            // 
            // uiMenu_Help_Help
            // 
            this.uiMenu_Help_Help.Name = "uiMenu_Help_Help";
            this.uiMenu_Help_Help.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.uiMenu_Help_Help.Size = new System.Drawing.Size(157, 22);
            this.uiMenu_Help_Help.Text = "Help(&H)";
            this.uiMenu_Help_Help.Click += new System.EventHandler(this.MenuHelp_Click);
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(154, 6);
            // 
            // uiMenu_Help_Version
            // 
            this.uiMenu_Help_Version.Name = "uiMenu_Help_Version";
            this.uiMenu_Help_Version.Size = new System.Drawing.Size(157, 22);
            this.uiMenu_Help_Version.Text = "Version(&V)";
            this.uiMenu_Help_Version.Click += new System.EventHandler(this.MenuVersion_Click);
            // 
            // uiMenu_MultiTasking
            // 
            this.uiMenu_MultiTasking.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.uiMenu_MultiTasking.Name = "uiMenu_MultiTasking";
            this.uiMenu_MultiTasking.Size = new System.Drawing.Size(106, 20);
            this.uiMenu_MultiTasking.Text = "MultiTasking(&M)";
            this.uiMenu_MultiTasking.Click += new System.EventHandler(this.MenuMultiTasking_Click);
            // 
            // uiMenu_SSMC
            // 
            this.uiMenu_SSMC.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.uiMenu_SSMC.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uiMenu_SSMC_SSMCLog});
            this.uiMenu_SSMC.Name = "uiMenu_SSMC";
            this.uiMenu_SSMC.Size = new System.Drawing.Size(109, 20);
            this.uiMenu_SSMC.Text = "SSMC Server On";
            this.uiMenu_SSMC.Visible = false;
            // 
            // uiMenu_SSMC_SSMCLog
            // 
            this.uiMenu_SSMC_SSMCLog.Name = "uiMenu_SSMC_SSMCLog";
            this.uiMenu_SSMC_SSMCLog.Size = new System.Drawing.Size(131, 22);
            this.uiMenu_SSMC_SSMCLog.Text = "SSMC Log";
            this.uiMenu_SSMC_SSMCLog.Click += new System.EventHandler(this.MenuSSMCLog_Click);
            // 
            // MnuShowYURA
            // 
            this.MnuShowYURA.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.MnuShowYURA.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uiMenu_YURA_Setting,
            this.uiMenu_YURA_Log});
            this.MnuShowYURA.Name = "MnuShowYURA";
            this.MnuShowYURA.Size = new System.Drawing.Size(67, 20);
            this.MnuShowYURA.Text = "POP OFF";
            this.MnuShowYURA.Visible = false;
            // 
            // uiMenu_YURA_Setting
            // 
            this.uiMenu_YURA_Setting.Name = "uiMenu_YURA_Setting";
            this.uiMenu_YURA_Setting.Size = new System.Drawing.Size(112, 22);
            this.uiMenu_YURA_Setting.Text = "Setting";
            this.uiMenu_YURA_Setting.Click += new System.EventHandler(this.MenuYuraSetting_Click);
            // 
            // uiMenu_YURA_Log
            // 
            this.uiMenu_YURA_Log.Name = "uiMenu_YURA_Log";
            this.uiMenu_YURA_Log.Size = new System.Drawing.Size(112, 22);
            this.uiMenu_YURA_Log.Text = "Log";
            this.uiMenu_YURA_Log.Click += new System.EventHandler(this.MenuYURALog_Click);
            // 
            // MnuShowSTF
            // 
            this.MnuShowSTF.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.MnuShowSTF.Name = "MnuShowSTF";
            this.MnuShowSTF.Size = new System.Drawing.Size(39, 20);
            this.MnuShowSTF.Text = "STF";
            this.MnuShowSTF.Click += new System.EventHandler(this.UI_MENU_STF_Click);
            // 
            // uiMenu_PLCCheck
            // 
            this.uiMenu_PLCCheck.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.uiMenu_PLCCheck.Name = "uiMenu_PLCCheck";
            this.uiMenu_PLCCheck.Size = new System.Drawing.Size(77, 20);
            this.uiMenu_PLCCheck.Text = "PLC Check";
            this.uiMenu_PLCCheck.Click += new System.EventHandler(this.uiTsmi_PlcCheck_Click);
            // 
            // uiMenu_AntiFlex
            // 
            this.uiMenu_AntiFlex.Name = "uiMenu_AntiFlex";
            this.uiMenu_AntiFlex.Size = new System.Drawing.Size(66, 20);
            this.uiMenu_AntiFlex.Text = "Anti Flex";
            this.uiMenu_AntiFlex.Click += new System.EventHandler(this.MenuAntiFlex_Click);
            // 
            // logsToolStripMenuItem
            // 
            this.logsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MnuShowPlcLogs,
            this.MnuShowMainLogs,
            this.MnuShowNoticeLog});
            this.logsToolStripMenuItem.Name = "logsToolStripMenuItem";
            this.logsToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.logsToolStripMenuItem.Text = "Logs";
            // 
            // MnuShowPlcLogs
            // 
            this.MnuShowPlcLogs.Name = "MnuShowPlcLogs";
            this.MnuShowPlcLogs.Size = new System.Drawing.Size(167, 22);
            this.MnuShowPlcLogs.Text = "Show PLC Log";
            this.MnuShowPlcLogs.Click += new System.EventHandler(this.menuShowPlcLogs_Click);
            // 
            // MnuShowMainLogs
            // 
            this.MnuShowMainLogs.Name = "MnuShowMainLogs";
            this.MnuShowMainLogs.Size = new System.Drawing.Size(167, 22);
            this.MnuShowMainLogs.Text = "Show Main Log";
            this.MnuShowMainLogs.Click += new System.EventHandler(this.menuShowMainLogs_Click);
            // 
            // MnuShowNoticeLog
            // 
            this.MnuShowNoticeLog.Name = "MnuShowNoticeLog";
            this.MnuShowNoticeLog.Size = new System.Drawing.Size(167, 22);
            this.MnuShowNoticeLog.Text = "Show Notice Log";
            this.MnuShowNoticeLog.Click += new System.EventHandler(this.MnuShowNoticeLog_Click);
            // 
            // uiProgressBar
            // 
            this.uiProgressBar.Location = new System.Drawing.Point(1009, 633);
            this.uiProgressBar.Name = "uiProgressBar";
            this.uiProgressBar.Size = new System.Drawing.Size(201, 20);
            this.uiProgressBar.Step = 1;
            this.uiProgressBar.TabIndex = 10;
            this.uiProgressBar.UseWaitCursor = true;
            // 
            // uiMainMid
            // 
            this.uiMainMid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uiMainMid.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.uiMainMid.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.uiMainMid.IsSplitterFixed = true;
            this.uiMainMid.Location = new System.Drawing.Point(5, 67);
            this.uiMainMid.Name = "uiMainMid";
            this.uiMainMid.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // uiMainMid.Panel1
            // 
            this.uiMainMid.Panel1.Controls.Add(this.uiMainMidTop);
            this.uiMainMid.Panel1MinSize = 50;
            // 
            // uiMainMid.Panel2
            // 
            this.uiMainMid.Panel2.Controls.Add(this.uiMainMidBot);
            this.uiMainMid.Size = new System.Drawing.Size(1511, 560);
            this.uiMainMid.SplitterDistance = 85;
            this.uiMainMid.SplitterWidth = 5;
            this.uiMainMid.TabIndex = 12;
            // 
            // uiMainMidTop
            // 
            this.uiMainMidTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiMainMidTop.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.uiMainMidTop.IsSplitterFixed = true;
            this.uiMainMidTop.Location = new System.Drawing.Point(0, 0);
            this.uiMainMidTop.Name = "uiMainMidTop";
            // 
            // uiMainMidTop.Panel1
            // 
            this.uiMainMidTop.Panel1.Controls.Add(this.uiMainMidTop_Notice1);
            // 
            // uiMainMidTop.Panel2
            // 
            this.uiMainMidTop.Panel2.Controls.Add(this.uiMainMidTop_Notice2);
            this.uiMainMidTop.Size = new System.Drawing.Size(1511, 85);
            this.uiMainMidTop.SplitterDistance = 400;
            this.uiMainMidTop.TabIndex = 0;
            // 
            // uiMainMidTop_Notice1
            // 
            this.uiMainMidTop_Notice1.BackColor = System.Drawing.Color.White;
            this.uiMainMidTop_Notice1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(238)))), ((int)(((byte)(238)))));
            this.uiMainMidTop_Notice1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiMainMidTop_Notice1.Controls.Add(this.uiMainMidTop_Panel_Lamp);
            this.uiMainMidTop_Notice1.Controls.Add(this._topRunStateElapsedTimer);
            this.uiMainMidTop_Notice1.Controls.Add(this.uiMainMidTop_Lbl_RunStatus);
            this.uiMainMidTop_Notice1.Controls.Add(this.uiMainMidTop_Lbl_FileName);
            this.uiMainMidTop_Notice1.Controls.Add(this.uiMainMidTop_Lbl_FilePath);
            this.uiMainMidTop_Notice1.Controls.Add(this.txtRunState);
            this.uiMainMidTop_Notice1.Controls.Add(this.uiMainMidTop_Tbx_FileName);
            this.uiMainMidTop_Notice1.Controls.Add(this.uiMainMidTop_Tbx_FilePath);
            this.uiMainMidTop_Notice1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiMainMidTop_Notice1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.uiMainMidTop_Notice1.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiMainMidTop_Notice1.Location = new System.Drawing.Point(0, 0);
            this.uiMainMidTop_Notice1.Name = "uiMainMidTop_Notice1";
            this.uiMainMidTop_Notice1.Size = new System.Drawing.Size(400, 85);
            this.uiMainMidTop_Notice1.TabIndex = 11;
            this.uiMainMidTop_Notice1.UseLabel = false;
            // 
            // uiMainMidTop_Panel_Lamp
            // 
            this.uiMainMidTop_Panel_Lamp.BorderColor = System.Drawing.SystemColors.InactiveCaption;
            this.uiMainMidTop_Panel_Lamp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiMainMidTop_Panel_Lamp.Controls.Add(this.uiMainMiddleTop_LampR);
            this.uiMainMidTop_Panel_Lamp.Controls.Add(this.uiMainMiddleTop_LampY);
            this.uiMainMidTop_Panel_Lamp.Controls.Add(this.uiMainMiddleTop_LampG);
            this.uiMainMidTop_Panel_Lamp.Controls.Add(this.uiMainMiddleTop_Lbl_BuzzerRun);
            this.uiMainMidTop_Panel_Lamp.Controls.Add(this.uiMainMiddleTop_Lbl_BuzzerAlarm);
            this.uiMainMidTop_Panel_Lamp.Controls.Add(this.uiMainMiddleTop_Lbl_BuzzerWarning);
            this.uiMainMidTop_Panel_Lamp.Curvature = 5;
            this.uiMainMidTop_Panel_Lamp.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiMainMidTop_Panel_Lamp.Location = new System.Drawing.Point(4, 10);
            this.uiMainMidTop_Panel_Lamp.Name = "uiMainMidTop_Panel_Lamp";
            this.uiMainMidTop_Panel_Lamp.Size = new System.Drawing.Size(93, 70);
            this.uiMainMidTop_Panel_Lamp.TabIndex = 9;
            this.uiMainMidTop_Panel_Lamp.UseLabel = false;
            // 
            // uiMainMiddleTop_LampR
            // 
            this.uiMainMiddleTop_LampR.BackColor = System.Drawing.Color.Red;
            this.uiMainMiddleTop_LampR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiMainMiddleTop_LampR.Location = new System.Drawing.Point(68, 4);
            this.uiMainMiddleTop_LampR.Name = "uiMainMiddleTop_LampR";
            this.uiMainMiddleTop_LampR.Size = new System.Drawing.Size(21, 20);
            this.uiMainMiddleTop_LampR.TabIndex = 2;
            // 
            // uiMainMiddleTop_LampY
            // 
            this.uiMainMiddleTop_LampY.BackColor = System.Drawing.Color.Yellow;
            this.uiMainMiddleTop_LampY.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiMainMiddleTop_LampY.Location = new System.Drawing.Point(68, 25);
            this.uiMainMiddleTop_LampY.Name = "uiMainMiddleTop_LampY";
            this.uiMainMiddleTop_LampY.Size = new System.Drawing.Size(21, 20);
            this.uiMainMiddleTop_LampY.TabIndex = 2;
            // 
            // uiMainMiddleTop_LampG
            // 
            this.uiMainMiddleTop_LampG.BackColor = System.Drawing.Color.Lime;
            this.uiMainMiddleTop_LampG.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiMainMiddleTop_LampG.Location = new System.Drawing.Point(68, 46);
            this.uiMainMiddleTop_LampG.Name = "uiMainMiddleTop_LampG";
            this.uiMainMiddleTop_LampG.Size = new System.Drawing.Size(21, 20);
            this.uiMainMiddleTop_LampG.TabIndex = 2;
            // 
            // uiMainMiddleTop_Lbl_BuzzerRun
            // 
            this.uiMainMiddleTop_Lbl_BuzzerRun.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMiddleTop_Lbl_BuzzerRun.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.uiMainMiddleTop_Lbl_BuzzerRun.Location = new System.Drawing.Point(3, 46);
            this.uiMainMiddleTop_Lbl_BuzzerRun.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMiddleTop_Lbl_BuzzerRun.Name = "uiMainMiddleTop_Lbl_BuzzerRun";
            this.uiMainMiddleTop_Lbl_BuzzerRun.Size = new System.Drawing.Size(62, 20);
            this.uiMainMiddleTop_Lbl_BuzzerRun.TabIndex = 1;
            this.uiMainMiddleTop_Lbl_BuzzerRun.Text = "가    동";
            this.uiMainMiddleTop_Lbl_BuzzerRun.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiMainMiddleTop_Lbl_BuzzerAlarm
            // 
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.Location = new System.Drawing.Point(3, 4);
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.Name = "uiMainMiddleTop_Lbl_BuzzerAlarm";
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.Size = new System.Drawing.Size(62, 20);
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.TabIndex = 1;
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.Text = "알    람";
            this.uiMainMiddleTop_Lbl_BuzzerAlarm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiMainMiddleTop_Lbl_BuzzerWarning
            // 
            this.uiMainMiddleTop_Lbl_BuzzerWarning.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMiddleTop_Lbl_BuzzerWarning.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.uiMainMiddleTop_Lbl_BuzzerWarning.Location = new System.Drawing.Point(3, 25);
            this.uiMainMiddleTop_Lbl_BuzzerWarning.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMiddleTop_Lbl_BuzzerWarning.Name = "uiMainMiddleTop_Lbl_BuzzerWarning";
            this.uiMainMiddleTop_Lbl_BuzzerWarning.Size = new System.Drawing.Size(62, 20);
            this.uiMainMiddleTop_Lbl_BuzzerWarning.TabIndex = 1;
            this.uiMainMiddleTop_Lbl_BuzzerWarning.Text = "경    고";
            this.uiMainMiddleTop_Lbl_BuzzerWarning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _topRunStateElapsedTimer
            // 
            this._topRunStateElapsedTimer.BackColor = System.Drawing.Color.Transparent;
            this._topRunStateElapsedTimer.EndColor = System.Drawing.Color.Red;
            this._topRunStateElapsedTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this._topRunStateElapsedTimer.FrameColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(63)))), ((int)(((byte)(102)))));
            this._topRunStateElapsedTimer.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
            this._topRunStateElapsedTimer.Location = new System.Drawing.Point(277, 13);
            this._topRunStateElapsedTimer.Maximum = 10;
            this._topRunStateElapsedTimer.Name = "_topRunStateElapsedTimer";
            this._topRunStateElapsedTimer.SetContinueTimer = false;
            this._topRunStateElapsedTimer.SetStopTimer = true;
            this._topRunStateElapsedTimer.ShowPercent = false;
            this._topRunStateElapsedTimer.Size = new System.Drawing.Size(105, 21);
            this._topRunStateElapsedTimer.StartColor = System.Drawing.Color.Snow;
            this._topRunStateElapsedTimer.StartPosition = NamkangControls.NTimer.StartPositionType.Right;
            this._topRunStateElapsedTimer.TabIndex = 8;
            this._topRunStateElapsedTimer.TabStop = false;
            this._topRunStateElapsedTimer.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this._topRunStateElapsedTimer.Value = 0;
            // 
            // uiMainMidTop_Lbl_RunStatus
            // 
            this.uiMainMidTop_Lbl_RunStatus.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Lbl_RunStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
            this.uiMainMidTop_Lbl_RunStatus.Location = new System.Drawing.Point(94, 13);
            this.uiMainMidTop_Lbl_RunStatus.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMidTop_Lbl_RunStatus.Name = "uiMainMidTop_Lbl_RunStatus";
            this.uiMainMidTop_Lbl_RunStatus.Size = new System.Drawing.Size(72, 20);
            this.uiMainMidTop_Lbl_RunStatus.TabIndex = 1;
            this.uiMainMidTop_Lbl_RunStatus.Text = "운  　전";
            this.uiMainMidTop_Lbl_RunStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiMainMidTop_Lbl_FileName
            // 
            this.uiMainMidTop_Lbl_FileName.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Lbl_FileName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
            this.uiMainMidTop_Lbl_FileName.Location = new System.Drawing.Point(94, 35);
            this.uiMainMidTop_Lbl_FileName.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMidTop_Lbl_FileName.Name = "uiMainMidTop_Lbl_FileName";
            this.uiMainMidTop_Lbl_FileName.Size = new System.Drawing.Size(72, 20);
            this.uiMainMidTop_Lbl_FileName.TabIndex = 2;
            this.uiMainMidTop_Lbl_FileName.Text = "파 일 명";
            this.uiMainMidTop_Lbl_FileName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiMainMidTop_Lbl_FilePath
            // 
            this.uiMainMidTop_Lbl_FilePath.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Lbl_FilePath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
            this.uiMainMidTop_Lbl_FilePath.Location = new System.Drawing.Point(94, 57);
            this.uiMainMidTop_Lbl_FilePath.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMidTop_Lbl_FilePath.Name = "uiMainMidTop_Lbl_FilePath";
            this.uiMainMidTop_Lbl_FilePath.Size = new System.Drawing.Size(72, 20);
            this.uiMainMidTop_Lbl_FilePath.TabIndex = 3;
            this.uiMainMidTop_Lbl_FilePath.Text = "파일경로";
            this.uiMainMidTop_Lbl_FilePath.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRunState
            // 
            this.txtRunState.BackColor = System.Drawing.Color.White;
            this.txtRunState.Location = new System.Drawing.Point(170, 13);
            this.txtRunState.Name = "txtRunState";
            this.txtRunState.ReadOnly = true;
            this.txtRunState.Size = new System.Drawing.Size(105, 21);
            this.txtRunState.TabIndex = 0;
            this.txtRunState.TabStop = false;
            this.txtRunState.TextChanged += new System.EventHandler(this.TxtRunState_TextChanged);
            // 
            // uiMainMidTop_Tbx_FileName
            // 
            this.uiMainMidTop_Tbx_FileName.BackColor = System.Drawing.Color.White;
            this.uiMainMidTop_Tbx_FileName.Location = new System.Drawing.Point(170, 35);
            this.uiMainMidTop_Tbx_FileName.Name = "uiMainMidTop_Tbx_FileName";
            this.uiMainMidTop_Tbx_FileName.ReadOnly = true;
            this.uiMainMidTop_Tbx_FileName.Size = new System.Drawing.Size(212, 21);
            this.uiMainMidTop_Tbx_FileName.TabIndex = 1;
            this.uiMainMidTop_Tbx_FileName.TabStop = false;
            // 
            // uiMainMidTop_Tbx_FilePath
            // 
            this.uiMainMidTop_Tbx_FilePath.BackColor = System.Drawing.Color.White;
            this.uiMainMidTop_Tbx_FilePath.Location = new System.Drawing.Point(170, 57);
            this.uiMainMidTop_Tbx_FilePath.Name = "uiMainMidTop_Tbx_FilePath";
            this.uiMainMidTop_Tbx_FilePath.ReadOnly = true;
            this.uiMainMidTop_Tbx_FilePath.Size = new System.Drawing.Size(212, 21);
            this.uiMainMidTop_Tbx_FilePath.TabIndex = 2;
            this.uiMainMidTop_Tbx_FilePath.TabStop = false;
            // 
            // uiMainMidTop_Notice2
            // 
            this.uiMainMidTop_Notice2.BackColor = System.Drawing.Color.White;
            this.uiMainMidTop_Notice2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(218)))), ((int)(((byte)(218)))));
            this.uiMainMidTop_Notice2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiMainMidTop_Notice2.Controls.Add(this.uiMainMidTop_Lbl_AlarmStatus);
            this.uiMainMidTop_Notice2.Controls.Add(this.uiMainMidTop_Lbl_Notice);
            this.uiMainMidTop_Notice2.Controls.Add(this.uiMainMidTop_Lbl_Maintenance);
            this.uiMainMidTop_Notice2.Controls.Add(this.uiMainMidTop_Tbx_AlarmStatus);
            this.uiMainMidTop_Notice2.Controls.Add(this.uiMainMidTop_Tbx_Notice);
            this.uiMainMidTop_Notice2.Controls.Add(this.uiMainMidTop_Tbx_Maintanence);
            this.uiMainMidTop_Notice2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiMainMidTop_Notice2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.uiMainMidTop_Notice2.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiMainMidTop_Notice2.Location = new System.Drawing.Point(0, 0);
            this.uiMainMidTop_Notice2.Name = "uiMainMidTop_Notice2";
            this.uiMainMidTop_Notice2.Size = new System.Drawing.Size(1107, 85);
            this.uiMainMidTop_Notice2.TabIndex = 12;
            this.uiMainMidTop_Notice2.UseLabel = false;
            // 
            // uiMainMidTop_Lbl_AlarmStatus
            // 
            this.uiMainMidTop_Lbl_AlarmStatus.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Lbl_AlarmStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
            this.uiMainMidTop_Lbl_AlarmStatus.Location = new System.Drawing.Point(14, 3);
            this.uiMainMidTop_Lbl_AlarmStatus.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMidTop_Lbl_AlarmStatus.Name = "uiMainMidTop_Lbl_AlarmStatus";
            this.uiMainMidTop_Lbl_AlarmStatus.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.uiMainMidTop_Lbl_AlarmStatus.Size = new System.Drawing.Size(60, 15);
            this.uiMainMidTop_Lbl_AlarmStatus.TabIndex = 1;
            this.uiMainMidTop_Lbl_AlarmStatus.Text = "오류발생";
            this.uiMainMidTop_Lbl_AlarmStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiMainMidTop_Lbl_Notice
            // 
            this.uiMainMidTop_Lbl_Notice.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Lbl_Notice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
            this.uiMainMidTop_Lbl_Notice.Location = new System.Drawing.Point(409, 3);
            this.uiMainMidTop_Lbl_Notice.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMidTop_Lbl_Notice.Name = "uiMainMidTop_Lbl_Notice";
            this.uiMainMidTop_Lbl_Notice.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.uiMainMidTop_Lbl_Notice.Size = new System.Drawing.Size(92, 15);
            this.uiMainMidTop_Lbl_Notice.TabIndex = 1;
            this.uiMainMidTop_Lbl_Notice.Text = "알림";
            this.uiMainMidTop_Lbl_Notice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiMainMidTop_Lbl_Notice.Click += new System.EventHandler(this.LblNotice_Click);
            // 
            // uiMainMidTop_Lbl_Maintenance
            // 
            this.uiMainMidTop_Lbl_Maintenance.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Lbl_Maintenance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
            this.uiMainMidTop_Lbl_Maintenance.Location = new System.Drawing.Point(211, 3);
            this.uiMainMidTop_Lbl_Maintenance.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainMidTop_Lbl_Maintenance.Name = "uiMainMidTop_Lbl_Maintenance";
            this.uiMainMidTop_Lbl_Maintenance.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.uiMainMidTop_Lbl_Maintenance.Size = new System.Drawing.Size(92, 15);
            this.uiMainMidTop_Lbl_Maintenance.TabIndex = 1;
            this.uiMainMidTop_Lbl_Maintenance.Text = "Maintenance";
            this.uiMainMidTop_Lbl_Maintenance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiMainMidTop_Tbx_AlarmStatus
            // 
            this.uiMainMidTop_Tbx_AlarmStatus.BackColor = System.Drawing.Color.Gainsboro;
            this.uiMainMidTop_Tbx_AlarmStatus.Font = new System.Drawing.Font("맑은 고딕", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Tbx_AlarmStatus.ForeColor = System.Drawing.Color.Red;
            this.uiMainMidTop_Tbx_AlarmStatus.Location = new System.Drawing.Point(16, 19);
            this.uiMainMidTop_Tbx_AlarmStatus.Multiline = true;
            this.uiMainMidTop_Tbx_AlarmStatus.Name = "uiMainMidTop_Tbx_AlarmStatus";
            this.uiMainMidTop_Tbx_AlarmStatus.ReadOnly = true;
            this.uiMainMidTop_Tbx_AlarmStatus.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.uiMainMidTop_Tbx_AlarmStatus.Size = new System.Drawing.Size(182, 61);
            this.uiMainMidTop_Tbx_AlarmStatus.TabIndex = 0;
            this.uiMainMidTop_Tbx_AlarmStatus.TabStop = false;
            // 
            // uiMainMidTop_Tbx_Notice
            // 
            this.uiMainMidTop_Tbx_Notice.BackColor = System.Drawing.Color.Gainsboro;
            this.uiMainMidTop_Tbx_Notice.Font = new System.Drawing.Font("맑은 고딕", 8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Tbx_Notice.ForeColor = System.Drawing.SystemColors.ControlText;
            this.uiMainMidTop_Tbx_Notice.Location = new System.Drawing.Point(411, 19);
            this.uiMainMidTop_Tbx_Notice.MaxLength = 32764;
            this.uiMainMidTop_Tbx_Notice.Multiline = true;
            this.uiMainMidTop_Tbx_Notice.Name = "uiMainMidTop_Tbx_Notice";
            this.uiMainMidTop_Tbx_Notice.ReadOnly = true;
            this.uiMainMidTop_Tbx_Notice.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.uiMainMidTop_Tbx_Notice.Size = new System.Drawing.Size(182, 61);
            this.uiMainMidTop_Tbx_Notice.TabIndex = 1;
            this.uiMainMidTop_Tbx_Notice.TabStop = false;
            // 
            // uiMainMidTop_Tbx_Maintanence
            // 
            this.uiMainMidTop_Tbx_Maintanence.BackColor = System.Drawing.Color.Gainsboro;
            this.uiMainMidTop_Tbx_Maintanence.Font = new System.Drawing.Font("맑은 고딕", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainMidTop_Tbx_Maintanence.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.uiMainMidTop_Tbx_Maintanence.Location = new System.Drawing.Point(213, 19);
            this.uiMainMidTop_Tbx_Maintanence.Multiline = true;
            this.uiMainMidTop_Tbx_Maintanence.Name = "uiMainMidTop_Tbx_Maintanence";
            this.uiMainMidTop_Tbx_Maintanence.ReadOnly = true;
            this.uiMainMidTop_Tbx_Maintanence.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.uiMainMidTop_Tbx_Maintanence.Size = new System.Drawing.Size(182, 61);
            this.uiMainMidTop_Tbx_Maintanence.TabIndex = 1;
            this.uiMainMidTop_Tbx_Maintanence.TabStop = false;
            // 
            // uiMainMidBot
            // 
            this.uiMainMidBot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiMainMidBot.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.uiMainMidBot.IsSplitterFixed = true;
            this.uiMainMidBot.Location = new System.Drawing.Point(0, 0);
            this.uiMainMidBot.Name = "uiMainMidBot";
            this.uiMainMidBot.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // uiMainMidBot.Panel1
            // 
            this.uiMainMidBot.Panel1.Controls.Add(this.MainTabPages);
            this.uiMainMidBot.Panel1MinSize = 50;
            // 
            // uiMainMidBot.Panel2
            // 
            this.uiMainMidBot.Panel2.Controls.Add(this.uiExtendableMonitorPanel);
            this.uiMainMidBot.Panel2MinSize = 10;
            this.uiMainMidBot.Size = new System.Drawing.Size(1511, 470);
            this.uiMainMidBot.SplitterDistance = 444;
            this.uiMainMidBot.SplitterWidth = 1;
            this.uiMainMidBot.TabIndex = 1;
            // 
            // MainTabPages
            // 
            this.MainTabPages.Controls.Add(this.tabMainTemp);
            this.MainTabPages.Controls.Add(this.tabEcMotorMonitor);
            this.MainTabPages.Controls.Add(this.TabN2FlowrateControlMonitor);
            this.MainTabPages.Controls.Add(this.TabRegulatorPressureMonitor);
            this.MainTabPages.Controls.Add(this.TabExhaustDuctControlMonitor);
            this.MainTabPages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.MainTabPages.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.MainTabPages.HotTrack = true;
            this.MainTabPages.Location = new System.Drawing.Point(0, 0);
            this.MainTabPages.Margin = new System.Windows.Forms.Padding(0);
            this.MainTabPages.Multiline = true;
            this.MainTabPages.Name = "MainTabPages";
            this.MainTabPages.Padding = new System.Drawing.Point(0, 0);
            this.MainTabPages.SelectedIndex = 0;
            this.MainTabPages.Size = new System.Drawing.Size(1511, 444);
            this.MainTabPages.TabIndex = 4;
            // 
            // tabMainTemp
            // 
            this.tabMainTemp.Controls.Add(this.pnlPageDisplay1);
            this.tabMainTemp.Location = new System.Drawing.Point(4, 22);
            this.tabMainTemp.Name = "tabMainTemp";
            this.tabMainTemp.Padding = new System.Windows.Forms.Padding(3);
            this.tabMainTemp.Size = new System.Drawing.Size(1503, 418);
            this.tabMainTemp.TabIndex = 0;
            this.tabMainTemp.Text = "Main";
            this.tabMainTemp.UseVisualStyleBackColor = true;
            // 
            // pnlPageDisplay1
            // 
            this.pnlPageDisplay1.BackColor = System.Drawing.Color.Transparent;
            this.pnlPageDisplay1.BackColor2 = System.Drawing.Color.Transparent;
            this.pnlPageDisplay1.BackgroundImage = global::TSM_Reflow.Properties.Resources.background_image_big;
            this.pnlPageDisplay1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnlPageDisplay1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlPageDisplay1.Controls.Add(this.uiBotHeaterMonitorPanel);
            this.pnlPageDisplay1.Controls.Add(this.uiTopHeaterMonitorPanel);
            this.pnlPageDisplay1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPageDisplay1.LabelPanel = System.Drawing.SystemColors.Window;
            this.pnlPageDisplay1.Location = new System.Drawing.Point(3, 3);
            this.pnlPageDisplay1.Name = "pnlPageDisplay1";
            this.pnlPageDisplay1.Size = new System.Drawing.Size(1497, 412);
            this.pnlPageDisplay1.TabIndex = 1;
            this.pnlPageDisplay1.UseLabel = false;
            // 
            // uiBotHeaterMonitorPanel
            // 
            this.uiBotHeaterMonitorPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiBotHeaterMonitorPanel.BackColor2 = System.Drawing.Color.Transparent;
            this.uiBotHeaterMonitorPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiBotHeaterMonitorPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiBotHeaterMonitorPanel.Location = new System.Drawing.Point(83, 216);
            this.uiBotHeaterMonitorPanel.Name = "uiBotHeaterMonitorPanel";
            this.uiBotHeaterMonitorPanel.Size = new System.Drawing.Size(840, 121);
            this.uiBotHeaterMonitorPanel.TabIndex = 1;
            this.uiBotHeaterMonitorPanel.UseLabel = false;
            // 
            // uiTopHeaterMonitorPanel
            // 
            this.uiTopHeaterMonitorPanel.BackColor = System.Drawing.Color.Transparent;
            this.uiTopHeaterMonitorPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiTopHeaterMonitorPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.uiTopHeaterMonitorPanel.Location = new System.Drawing.Point(83, 24);
            this.uiTopHeaterMonitorPanel.Name = "uiTopHeaterMonitorPanel";
            this.uiTopHeaterMonitorPanel.Size = new System.Drawing.Size(840, 121);
            this.uiTopHeaterMonitorPanel.TabIndex = 0;
            this.uiTopHeaterMonitorPanel.UseLabel = false;
            // 
            // tabEcMotorMonitor
            // 
            this.tabEcMotorMonitor.BackColor = System.Drawing.SystemColors.ControlLight;
            this.tabEcMotorMonitor.Controls.Add(this.pnlEcMotorMonitor);
            this.tabEcMotorMonitor.Location = new System.Drawing.Point(4, 22);
            this.tabEcMotorMonitor.Name = "tabEcMotorMonitor";
            this.tabEcMotorMonitor.Padding = new System.Windows.Forms.Padding(3);
            this.tabEcMotorMonitor.Size = new System.Drawing.Size(1503, 418);
            this.tabEcMotorMonitor.TabIndex = 1;
            this.tabEcMotorMonitor.Text = "EC Motor Monitor";
            // 
            // pnlEcMotorMonitor
            // 
            this.pnlEcMotorMonitor.AutoScroll = true;
            this.pnlEcMotorMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEcMotorMonitor.Location = new System.Drawing.Point(3, 3);
            this.pnlEcMotorMonitor.Margin = new System.Windows.Forms.Padding(0);
            this.pnlEcMotorMonitor.Name = "pnlEcMotorMonitor";
            this.pnlEcMotorMonitor.Padding = new System.Windows.Forms.Padding(5);
            this.pnlEcMotorMonitor.Size = new System.Drawing.Size(1497, 412);
            this.pnlEcMotorMonitor.TabIndex = 0;
            // 
            // TabN2FlowrateControlMonitor
            // 
            this.TabN2FlowrateControlMonitor.Controls.Add(this.PnlN2FlowrateControlMonitor);
            this.TabN2FlowrateControlMonitor.Location = new System.Drawing.Point(4, 22);
            this.TabN2FlowrateControlMonitor.Name = "TabN2FlowrateControlMonitor";
            this.TabN2FlowrateControlMonitor.Size = new System.Drawing.Size(1503, 418);
            this.TabN2FlowrateControlMonitor.TabIndex = 2;
            this.TabN2FlowrateControlMonitor.Text = "N2 Flowrate Monitor";
            this.TabN2FlowrateControlMonitor.UseVisualStyleBackColor = true;
            // 
            // PnlN2FlowrateControlMonitor
            // 
            this.PnlN2FlowrateControlMonitor.AutoScroll = true;
            this.PnlN2FlowrateControlMonitor.BackColor = System.Drawing.SystemColors.ControlLight;
            this.PnlN2FlowrateControlMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlN2FlowrateControlMonitor.Location = new System.Drawing.Point(0, 0);
            this.PnlN2FlowrateControlMonitor.Name = "PnlN2FlowrateControlMonitor";
            this.PnlN2FlowrateControlMonitor.Size = new System.Drawing.Size(1503, 418);
            this.PnlN2FlowrateControlMonitor.TabIndex = 0;
            // 
            // TabRegulatorPressureMonitor
            // 
            this.TabRegulatorPressureMonitor.Controls.Add(this.PnlRegulatorPressureMonitor);
            this.TabRegulatorPressureMonitor.Location = new System.Drawing.Point(4, 22);
            this.TabRegulatorPressureMonitor.Name = "TabRegulatorPressureMonitor";
            this.TabRegulatorPressureMonitor.Size = new System.Drawing.Size(1503, 418);
            this.TabRegulatorPressureMonitor.TabIndex = 3;
            this.TabRegulatorPressureMonitor.Text = "Regulator Monitor";
            this.TabRegulatorPressureMonitor.UseVisualStyleBackColor = true;
            // 
            // PnlRegulatorPressureMonitor
            // 
            this.PnlRegulatorPressureMonitor.AutoScroll = true;
            this.PnlRegulatorPressureMonitor.BackColor = System.Drawing.SystemColors.ControlLight;
            this.PnlRegulatorPressureMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlRegulatorPressureMonitor.Location = new System.Drawing.Point(0, 0);
            this.PnlRegulatorPressureMonitor.Name = "PnlRegulatorPressureMonitor";
            this.PnlRegulatorPressureMonitor.Size = new System.Drawing.Size(1503, 418);
            this.PnlRegulatorPressureMonitor.TabIndex = 0;
            // 
            // TabExhaustDuctControlMonitor
            // 
            this.TabExhaustDuctControlMonitor.Controls.Add(this.PnlExhaustDuctControlMonitor);
            this.TabExhaustDuctControlMonitor.Location = new System.Drawing.Point(4, 22);
            this.TabExhaustDuctControlMonitor.Name = "TabExhaustDuctControlMonitor";
            this.TabExhaustDuctControlMonitor.Size = new System.Drawing.Size(1503, 418);
            this.TabExhaustDuctControlMonitor.TabIndex = 4;
            this.TabExhaustDuctControlMonitor.Text = "Duct Monitor";
            this.TabExhaustDuctControlMonitor.UseVisualStyleBackColor = true;
            // 
            // PnlExhaustDuctControlMonitor
            // 
            this.PnlExhaustDuctControlMonitor.AutoScroll = true;
            this.PnlExhaustDuctControlMonitor.BackColor = System.Drawing.SystemColors.ControlLight;
            this.PnlExhaustDuctControlMonitor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlExhaustDuctControlMonitor.Location = new System.Drawing.Point(0, 0);
            this.PnlExhaustDuctControlMonitor.Name = "PnlExhaustDuctControlMonitor";
            this.PnlExhaustDuctControlMonitor.Size = new System.Drawing.Size(1503, 418);
            this.PnlExhaustDuctControlMonitor.TabIndex = 0;
            // 
            // uiExtendableMonitorPanel
            // 
            this.uiExtendableMonitorPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.uiExtendableMonitorPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiExtendableMonitorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiExtendableMonitorPanel.EndColor = System.Drawing.Color.White;
            this.uiExtendableMonitorPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.uiExtendableMonitorPanel.Location = new System.Drawing.Point(0, 0);
            this.uiExtendableMonitorPanel.Name = "uiExtendableMonitorPanel";
            this.uiExtendableMonitorPanel.Opacity = false;
            this.uiExtendableMonitorPanel.Size = new System.Drawing.Size(1511, 25);
            this.uiExtendableMonitorPanel.StartColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(189)))), ((int)(((byte)(189)))));
            this.uiExtendableMonitorPanel.StartPosition = TSM_Reflow.Controls.NGradientPanel.StartPositionType.Left;
            this.uiExtendableMonitorPanel.TabIndex = 0;
            this.uiExtendableMonitorPanel.UseGradient = true;
            // 
            // uiMainToolStrip
            // 
            this.uiMainToolStrip.AutoSize = false;
            this.uiMainToolStrip.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.uiMainToolStrip.ImageScalingSize = new System.Drawing.Size(32, 32);
            this.uiMainToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.uiMainTop_Btn_Login,
            this.toolStripSeparator,
            this.BtnOpenRecipe,
            this.toolStripSeparator2,
            this.BtnShowReflowSetup,
            this.toolStripSeparator3,
            this.BtnShowOperation,
            this.BtnShowAdvanced,
            this.BtnShowAlarmLevel,
            this.BtnShowMaintenaceMessage,
            this.BtnShowLubrication,
            this.BtnShowPSA,
            this.toolStripSeparator4,
            this.Btn_PVLog,
            this.Btn_AlarmLog,
            this.toolStripSeparator5,
            this.uiMainTop_Btn_Help,
            this.toolStripLabel1,
            this.uiMainTop_Btn_TmpOffset,
            this.btnTempState,
            this.uiMainTop_Btn_O2Control,
            this.uiMainTop_Btn_WeeklyTimer,
            this.uiMainTop_Tbx_Type,
            this.TslMovingPSAO2Purity,
            this.TslMovingPSASwingTime,
            this.TslPSAO2Purity,
            this.TslPSASwingTime,
            this.TsbPSAAutoTuning,
            this.uiMainTop_Btn_JobName,
            this.toolStripSeparator8,
            this.uiMainTop_Btn_UPS,
            this.uiLblHanwhaIdleTime,
            this.uiEventSenderConnected,
            this.LblBcdSysType,
            this.LblBarcodeDisplay});
            this.uiMainToolStrip.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
            this.uiMainToolStrip.Location = new System.Drawing.Point(0, 24);
            this.uiMainToolStrip.Name = "uiMainToolStrip";
            this.uiMainToolStrip.Padding = new System.Windows.Forms.Padding(0, 0, 30, 0);
            this.uiMainToolStrip.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.uiMainToolStrip.Size = new System.Drawing.Size(1529, 40);
            this.uiMainToolStrip.TabIndex = 13;
            // 
            // uiMainTop_Btn_Login
            // 
            this.uiMainTop_Btn_Login.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uiMainTop_Btn_Login.Image = global::TSM_Reflow.Properties.Resources.login;
            this.uiMainTop_Btn_Login.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uiMainTop_Btn_Login.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.uiMainTop_Btn_Login.Name = "uiMainTop_Btn_Login";
            this.uiMainTop_Btn_Login.Size = new System.Drawing.Size(36, 38);
            this.uiMainTop_Btn_Login.Text = "toolStripButton1";
            this.uiMainTop_Btn_Login.ToolTipText = "Login";
            this.uiMainTop_Btn_Login.Click += new System.EventHandler(this.MenuLogin_Click);
            // 
            // toolStripSeparator
            // 
            this.toolStripSeparator.Name = "toolStripSeparator";
            this.toolStripSeparator.Size = new System.Drawing.Size(6, 40);
            // 
            // BtnOpenRecipe
            // 
            this.BtnOpenRecipe.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtnOpenRecipe.Image = global::TSM_Reflow.Properties.Resources.open;
            this.BtnOpenRecipe.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtnOpenRecipe.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.BtnOpenRecipe.Name = "BtnOpenRecipe";
            this.BtnOpenRecipe.Size = new System.Drawing.Size(36, 38);
            this.BtnOpenRecipe.Text = "Open";
            this.BtnOpenRecipe.ToolTipText = "열기";
            this.BtnOpenRecipe.Click += new System.EventHandler(this.MenuFile_Open_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 40);
            // 
            // BtnShowReflowSetup
            // 
            this.BtnShowReflowSetup.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtnShowReflowSetup.Image = global::TSM_Reflow.Properties.Resources.run;
            this.BtnShowReflowSetup.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtnShowReflowSetup.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.BtnShowReflowSetup.Name = "BtnShowReflowSetup";
            this.BtnShowReflowSetup.Size = new System.Drawing.Size(36, 38);
            this.BtnShowReflowSetup.Text = "toolStripButton4";
            this.BtnShowReflowSetup.ToolTipText = "설정";
            this.BtnShowReflowSetup.Click += new System.EventHandler(this.MenuSetup_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 40);
            // 
            // BtnShowOperation
            // 
            this.BtnShowOperation.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtnShowOperation.Image = global::TSM_Reflow.Properties.Resources.setup;
            this.BtnShowOperation.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtnShowOperation.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.BtnShowOperation.Name = "BtnShowOperation";
            this.BtnShowOperation.Size = new System.Drawing.Size(36, 38);
            this.BtnShowOperation.Text = "toolStripButton5";
            this.BtnShowOperation.ToolTipText = "부분운전";
            this.BtnShowOperation.Click += new System.EventHandler(this.MenuOperate_Click);
            // 
            // BtnShowAdvanced
            // 
            this.BtnShowAdvanced.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtnShowAdvanced.Image = global::TSM_Reflow.Properties.Resources.advance;
            this.BtnShowAdvanced.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtnShowAdvanced.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.BtnShowAdvanced.Name = "BtnShowAdvanced";
            this.BtnShowAdvanced.Size = new System.Drawing.Size(36, 38);
            this.BtnShowAdvanced.Text = "toolStripButton6";
            this.BtnShowAdvanced.ToolTipText = "고급설정";
            this.BtnShowAdvanced.Click += new System.EventHandler(this.MenuAdvanced_Click);
            // 
            // BtnShowAlarmLevel
            // 
            this.BtnShowAlarmLevel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtnShowAlarmLevel.Image = global::TSM_Reflow.Properties.Resources.alramLevel;
            this.BtnShowAlarmLevel.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtnShowAlarmLevel.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.BtnShowAlarmLevel.Name = "BtnShowAlarmLevel";
            this.BtnShowAlarmLevel.Size = new System.Drawing.Size(36, 38);
            this.BtnShowAlarmLevel.Text = "경보수준설정";
            this.BtnShowAlarmLevel.Click += new System.EventHandler(this.MenuAlarmLevelSetup_Click);
            // 
            // BtnShowMaintenaceMessage
            // 
            this.BtnShowMaintenaceMessage.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtnShowMaintenaceMessage.Image = global::TSM_Reflow.Properties.Resources.maintenanceMess;
            this.BtnShowMaintenaceMessage.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtnShowMaintenaceMessage.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.BtnShowMaintenaceMessage.Name = "BtnShowMaintenaceMessage";
            this.BtnShowMaintenaceMessage.Size = new System.Drawing.Size(36, 38);
            this.BtnShowMaintenaceMessage.Text = "보조주기메시지";
            this.BtnShowMaintenaceMessage.Click += new System.EventHandler(this.MenuMaintenanceSchedule_Click);
            // 
            // BtnShowLubrication
            // 
            this.BtnShowLubrication.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtnShowLubrication.Image = global::TSM_Reflow.Properties.Resources.oil;
            this.BtnShowLubrication.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtnShowLubrication.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.BtnShowLubrication.Name = "BtnShowLubrication";
            this.BtnShowLubrication.Size = new System.Drawing.Size(36, 38);
            this.BtnShowLubrication.Text = "toolStripButton7";
            this.BtnShowLubrication.ToolTipText = "오일 주급 시간 설정";
            this.BtnShowLubrication.Click += new System.EventHandler(this.MenuLubrication_Click);
            // 
            // BtnShowPSA
            // 
            this.BtnShowPSA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.BtnShowPSA.Image = global::TSM_Reflow.Properties.Resources.psa;
            this.BtnShowPSA.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.BtnShowPSA.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.BtnShowPSA.Name = "BtnShowPSA";
            this.BtnShowPSA.Size = new System.Drawing.Size(36, 38);
            this.BtnShowPSA.Text = "PSA";
            this.BtnShowPSA.Click += new System.EventHandler(this.BtnPSA_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 40);
            // 
            // Btn_PVLog
            // 
            this.Btn_PVLog.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Btn_PVLog.Image = global::TSM_Reflow.Properties.Resources.pvLog;
            this.Btn_PVLog.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Btn_PVLog.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.Btn_PVLog.Name = "Btn_PVLog";
            this.Btn_PVLog.Size = new System.Drawing.Size(36, 38);
            this.Btn_PVLog.ToolTipText = "현재값 보고서";
            this.Btn_PVLog.Click += new System.EventHandler(this.MenuPVLog_Click);
            // 
            // Btn_AlarmLog
            // 
            this.Btn_AlarmLog.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.Btn_AlarmLog.Image = global::TSM_Reflow.Properties.Resources.errorLog;
            this.Btn_AlarmLog.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Btn_AlarmLog.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.Btn_AlarmLog.Name = "Btn_AlarmLog";
            this.Btn_AlarmLog.Size = new System.Drawing.Size(36, 38);
            this.Btn_AlarmLog.Text = "에러발생정보";
            this.Btn_AlarmLog.Click += new System.EventHandler(this.MenuErrorLog_Click);
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 40);
            // 
            // uiMainTop_Btn_Help
            // 
            this.uiMainTop_Btn_Help.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uiMainTop_Btn_Help.Image = global::TSM_Reflow.Properties.Resources.help;
            this.uiMainTop_Btn_Help.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uiMainTop_Btn_Help.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.uiMainTop_Btn_Help.Name = "uiMainTop_Btn_Help";
            this.uiMainTop_Btn_Help.Size = new System.Drawing.Size(36, 38);
            this.uiMainTop_Btn_Help.Text = "toolStripButton9";
            this.uiMainTop_Btn_Help.ToolTipText = "도움말";
            this.uiMainTop_Btn_Help.Click += new System.EventHandler(this.MenuHelp_Click);
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(0, 37);
            // 
            // uiMainTop_Btn_TmpOffset
            // 
            this.uiMainTop_Btn_TmpOffset.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uiMainTop_Btn_TmpOffset.Image = global::TSM_Reflow.Properties.Resources.tempoffset;
            this.uiMainTop_Btn_TmpOffset.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uiMainTop_Btn_TmpOffset.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.uiMainTop_Btn_TmpOffset.Name = "uiMainTop_Btn_TmpOffset";
            this.uiMainTop_Btn_TmpOffset.Size = new System.Drawing.Size(36, 38);
            this.uiMainTop_Btn_TmpOffset.Text = "온도 교정 사용";
            this.uiMainTop_Btn_TmpOffset.Visible = false;
            // 
            // btnTempState
            // 
            this.btnTempState.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.btnTempState.Image = ((System.Drawing.Image)(resources.GetObject("btnTempState.Image")));
            this.btnTempState.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.btnTempState.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.btnTempState.Name = "btnTempState";
            this.btnTempState.Size = new System.Drawing.Size(36, 38);
            this.btnTempState.Text = "toolStripButton1";
            this.btnTempState.Visible = false;
            // 
            // uiMainTop_Btn_O2Control
            // 
            this.uiMainTop_Btn_O2Control.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uiMainTop_Btn_O2Control.Image = global::TSM_Reflow.Properties.Resources.o2controlauto;
            this.uiMainTop_Btn_O2Control.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uiMainTop_Btn_O2Control.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.uiMainTop_Btn_O2Control.Name = "uiMainTop_Btn_O2Control";
            this.uiMainTop_Btn_O2Control.Size = new System.Drawing.Size(36, 38);
            this.uiMainTop_Btn_O2Control.Text = "O2 Control Auto 동작";
            this.uiMainTop_Btn_O2Control.Visible = false;
            // 
            // uiMainTop_Btn_WeeklyTimer
            // 
            this.uiMainTop_Btn_WeeklyTimer.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.uiMainTop_Btn_WeeklyTimer.Image = global::TSM_Reflow.Properties.Resources.weektimer;
            this.uiMainTop_Btn_WeeklyTimer.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uiMainTop_Btn_WeeklyTimer.Margin = new System.Windows.Forms.Padding(5, 1, 5, 1);
            this.uiMainTop_Btn_WeeklyTimer.Name = "uiMainTop_Btn_WeeklyTimer";
            this.uiMainTop_Btn_WeeklyTimer.Size = new System.Drawing.Size(36, 38);
            this.uiMainTop_Btn_WeeklyTimer.Text = "주간타이머 동작 중";
            this.uiMainTop_Btn_WeeklyTimer.Visible = false;
            // 
            // uiMainTop_Tbx_Type
            // 
            this.uiMainTop_Tbx_Type.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.uiMainTop_Tbx_Type.Checked = true;
            this.uiMainTop_Tbx_Type.CheckState = System.Windows.Forms.CheckState.Checked;
            this.uiMainTop_Tbx_Type.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.uiMainTop_Tbx_Type.Font = new System.Drawing.Font("맑은 고딕", 14F, System.Drawing.FontStyle.Bold);
            this.uiMainTop_Tbx_Type.Image = ((System.Drawing.Image)(resources.GetObject("uiMainTop_Tbx_Type.Image")));
            this.uiMainTop_Tbx_Type.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uiMainTop_Tbx_Type.Name = "uiMainTop_Tbx_Type";
            this.uiMainTop_Tbx_Type.Size = new System.Drawing.Size(59, 37);
            this.uiMainTop_Tbx_Type.Text = "Type";
            // 
            // TslMovingPSAO2Purity
            // 
            this.TslMovingPSAO2Purity.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.TslMovingPSAO2Purity.BackColor = System.Drawing.Color.LightCyan;
            this.TslMovingPSAO2Purity.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TslMovingPSAO2Purity.Name = "TslMovingPSAO2Purity";
            this.TslMovingPSAO2Purity.Size = new System.Drawing.Size(201, 37);
            this.TslMovingPSAO2Purity.Text = "Moving PSA O2 Purity: 0";
            this.TslMovingPSAO2Purity.Visible = false;
            // 
            // TslMovingPSASwingTime
            // 
            this.TslMovingPSASwingTime.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.TslMovingPSASwingTime.BackColor = System.Drawing.Color.LightSkyBlue;
            this.TslMovingPSASwingTime.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TslMovingPSASwingTime.Name = "TslMovingPSASwingTime";
            this.TslMovingPSASwingTime.Size = new System.Drawing.Size(237, 37);
            this.TslMovingPSASwingTime.Text = "Moving PSA Swing Time(s): 0";
            this.TslMovingPSASwingTime.Visible = false;
            // 
            // TslPSAO2Purity
            // 
            this.TslPSAO2Purity.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.TslPSAO2Purity.BackColor = System.Drawing.Color.Gold;
            this.TslPSAO2Purity.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TslPSAO2Purity.Name = "TslPSAO2Purity";
            this.TslPSAO2Purity.Size = new System.Drawing.Size(198, 37);
            this.TslPSAO2Purity.Text = "Built-in PSA O2 Purity: 0";
            // 
            // TslPSASwingTime
            // 
            this.TslPSASwingTime.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.TslPSASwingTime.BackColor = System.Drawing.Color.PaleGreen;
            this.TslPSASwingTime.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TslPSASwingTime.Name = "TslPSASwingTime";
            this.TslPSASwingTime.Size = new System.Drawing.Size(234, 37);
            this.TslPSASwingTime.Text = "Built-in PSA Swing Time(s): 0";
            // 
            // TsbPSAAutoTuning
            // 
            this.TsbPSAAutoTuning.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.TsbPSAAutoTuning.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TsbPSAAutoTuning.Checked = true;
            this.TsbPSAAutoTuning.CheckState = System.Windows.Forms.CheckState.Checked;
            this.TsbPSAAutoTuning.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.TsbPSAAutoTuning.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.TsbPSAAutoTuning.ForeColor = System.Drawing.Color.Black;
            this.TsbPSAAutoTuning.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.TsbPSAAutoTuning.Name = "TsbPSAAutoTuning";
            this.TsbPSAAutoTuning.Size = new System.Drawing.Size(103, 37);
            this.TsbPSAAutoTuning.Text = "Auto PSA Start";
            this.TsbPSAAutoTuning.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.TsbPSAAutoTuning.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.TsbPSAAutoTuning.Visible = false;
            this.TsbPSAAutoTuning.Click += new System.EventHandler(this.MenuAutoPSA_Click);
            // 
            // uiMainTop_Btn_JobName
            // 
            this.uiMainTop_Btn_JobName.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.uiMainTop_Btn_JobName.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.uiMainTop_Btn_JobName.Checked = true;
            this.uiMainTop_Btn_JobName.CheckState = System.Windows.Forms.CheckState.Checked;
            this.uiMainTop_Btn_JobName.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.uiMainTop_Btn_JobName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.uiMainTop_Btn_JobName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.uiMainTop_Btn_JobName.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uiMainTop_Btn_JobName.Name = "uiMainTop_Btn_JobName";
            this.uiMainTop_Btn_JobName.Size = new System.Drawing.Size(40, 37);
            this.uiMainTop_Btn_JobName.Text = "Job";
            this.uiMainTop_Btn_JobName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiMainTop_Btn_JobName.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(6, 40);
            // 
            // uiMainTop_Btn_UPS
            // 
            this.uiMainTop_Btn_UPS.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.uiMainTop_Btn_UPS.Checked = true;
            this.uiMainTop_Btn_UPS.CheckState = System.Windows.Forms.CheckState.Checked;
            this.uiMainTop_Btn_UPS.Image = global::TSM_Reflow.Properties.Resources.UPS_100;
            this.uiMainTop_Btn_UPS.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.uiMainTop_Btn_UPS.Name = "uiMainTop_Btn_UPS";
            this.uiMainTop_Btn_UPS.Size = new System.Drawing.Size(65, 37);
            this.uiMainTop_Btn_UPS.Text = "UPS";
            // 
            // uiLblHanwhaIdleTime
            // 
            this.uiLblHanwhaIdleTime.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.uiLblHanwhaIdleTime.AutoSize = false;
            this.uiLblHanwhaIdleTime.AutoToolTip = true;
            this.uiLblHanwhaIdleTime.BackColor = System.Drawing.Color.LightCoral;
            this.uiLblHanwhaIdleTime.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.uiLblHanwhaIdleTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiLblHanwhaIdleTime.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.uiLblHanwhaIdleTime.Margin = new System.Windows.Forms.Padding(3);
            this.uiLblHanwhaIdleTime.Name = "uiLblHanwhaIdleTime";
            this.uiLblHanwhaIdleTime.Size = new System.Drawing.Size(150, 37);
            this.uiLblHanwhaIdleTime.Text = "IDLE Time (min): 0";
            this.uiLblHanwhaIdleTime.ToolTipText = "Hanwha Idle Time";
            // 
            // uiEventSenderConnected
            // 
            this.uiEventSenderConnected.BackColor = System.Drawing.Color.DodgerBlue;
            this.uiEventSenderConnected.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.uiEventSenderConnected.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiEventSenderConnected.ForeColor = System.Drawing.Color.White;
            this.uiEventSenderConnected.Name = "uiEventSenderConnected";
            this.uiEventSenderConnected.Size = new System.Drawing.Size(77, 37);
            this.uiEventSenderConnected.Text = "LINK ON";
            this.uiEventSenderConnected.Visible = false;
            // 
            // LblBcdSysType
            // 
            this.LblBcdSysType.AutoSize = false;
            this.LblBcdSysType.AutoToolTip = true;
            this.LblBcdSysType.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.LblBcdSysType.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.LblBcdSysType.Font = new System.Drawing.Font("맑은 고딕", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblBcdSysType.Margin = new System.Windows.Forms.Padding(1);
            this.LblBcdSysType.Name = "LblBcdSysType";
            this.LblBcdSysType.Size = new System.Drawing.Size(60, 34);
            this.LblBcdSysType.Text = "NONE";
            this.LblBcdSysType.ToolTipText = "Barcode system type : NONE/MES/PLC";
            this.LblBcdSysType.Visible = false;
            // 
            // LblBarcodeDisplay
            // 
            this.LblBarcodeDisplay.AutoToolTip = true;
            this.LblBarcodeDisplay.BackColor = System.Drawing.Color.Tan;
            this.LblBarcodeDisplay.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.LblBarcodeDisplay.Font = new System.Drawing.Font("맑은 고딕", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblBarcodeDisplay.Margin = new System.Windows.Forms.Padding(1);
            this.LblBarcodeDisplay.Name = "LblBarcodeDisplay";
            this.LblBarcodeDisplay.Size = new System.Drawing.Size(45, 38);
            this.LblBarcodeDisplay.Text = "BCD";
            this.LblBarcodeDisplay.ToolTipText = "Reading Barcode Information";
            this.LblBarcodeDisplay.Visible = false;
            // 
            // _buttonStatusTimer
            // 
            this._buttonStatusTimer.Interval = 500;
            this._buttonStatusTimer.Tick += new System.EventHandler(this.buttonStatusTimer_Tick);
            // 
            // PSAVoltTimer
            // 
            this.PSAVoltTimer.Interval = 60000;
            this.PSAVoltTimer.Tick += new System.EventHandler(this.PPAVoltTimer_Tick);
            // 
            // uiMainBot_Panel
            // 
            this.uiMainBot_Panel.Controls.Add(this.uiMainBot_Btn_Clean);
            this.uiMainBot_Panel.Controls.Add(this.BtnExitProgram);
            this.uiMainBot_Panel.Controls.Add(this.uiMainBot_Btn_ResetBuzzer);
            this.uiMainBot_Panel.Controls.Add(this.uiMainBot_Btn_ResetAlarm);
            this.uiMainBot_Panel.Controls.Add(this.BtnResetPCBCount);
            this.uiMainBot_Panel.Controls.Add(this.BtnDeletePCBIcon);
            this.uiMainBot_Panel.Controls.Add(this.BtnChangeManual);
            this.uiMainBot_Panel.Controls.Add(this.BtnChangeAutoStop);
            this.uiMainBot_Panel.Controls.Add(this.BtnChangeAuto);
            this.uiMainBot_Panel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiMainBot_Panel.Location = new System.Drawing.Point(0, 0);
            this.uiMainBot_Panel.Name = "uiMainBot_Panel";
            this.uiMainBot_Panel.Size = new System.Drawing.Size(998, 69);
            this.uiMainBot_Panel.TabIndex = 0;
            // 
            // uiMainBot_Btn_Clean
            // 
            this.uiMainBot_Btn_Clean.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_Btn_Clean.Image = global::TSM_Reflow.Properties.Resources.cleanbtn;
            this.uiMainBot_Btn_Clean.Location = new System.Drawing.Point(321, 2);
            this.uiMainBot_Btn_Clean.Name = "uiMainBot_Btn_Clean";
            this.uiMainBot_Btn_Clean.Size = new System.Drawing.Size(100, 60);
            this.uiMainBot_Btn_Clean.TabIndex = 6545678;
            this.uiMainBot_Btn_Clean.TabStop = false;
            this.uiMainBot_Btn_Clean.UseVisualStyleBackColor = true;
            this.uiMainBot_Btn_Clean.Click += new System.EventHandler(this.MenuCleanRun_Click);
            // 
            // BtnExitProgram
            // 
            this.BtnExitProgram.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnExitProgram.Image = global::TSM_Reflow.Properties.Resources.exit;
            this.BtnExitProgram.Location = new System.Drawing.Point(841, 2);
            this.BtnExitProgram.Name = "BtnExitProgram";
            this.BtnExitProgram.Size = new System.Drawing.Size(100, 60);
            this.BtnExitProgram.TabIndex = 6545672;
            this.BtnExitProgram.TabStop = false;
            this.BtnExitProgram.UseVisualStyleBackColor = true;
            this.BtnExitProgram.Click += new System.EventHandler(this.BtnExit_Click);
            // 
            // uiMainBot_Btn_ResetBuzzer
            // 
            this.uiMainBot_Btn_ResetBuzzer.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_Btn_ResetBuzzer.ForeColor = System.Drawing.Color.Crimson;
            this.uiMainBot_Btn_ResetBuzzer.Image = global::TSM_Reflow.Properties.Resources.buzzeroff;
            this.uiMainBot_Btn_ResetBuzzer.Location = new System.Drawing.Point(529, 2);
            this.uiMainBot_Btn_ResetBuzzer.Name = "uiMainBot_Btn_ResetBuzzer";
            this.uiMainBot_Btn_ResetBuzzer.Size = new System.Drawing.Size(100, 60);
            this.uiMainBot_Btn_ResetBuzzer.TabIndex = 6545671;
            this.uiMainBot_Btn_ResetBuzzer.TabStop = false;
            this.uiMainBot_Btn_ResetBuzzer.Text = "OFF";
            this.uiMainBot_Btn_ResetBuzzer.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.uiMainBot_Btn_ResetBuzzer.UseVisualStyleBackColor = true;
            this.uiMainBot_Btn_ResetBuzzer.Click += new System.EventHandler(this.BtnResetBuzzer_Click);
            // 
            // uiMainBot_Btn_ResetAlarm
            // 
            this.uiMainBot_Btn_ResetAlarm.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold);
            this.uiMainBot_Btn_ResetAlarm.ForeColor = System.Drawing.Color.Red;
            this.uiMainBot_Btn_ResetAlarm.Image = global::TSM_Reflow.Properties.Resources.erroroff;
            this.uiMainBot_Btn_ResetAlarm.Location = new System.Drawing.Point(425, 2);
            this.uiMainBot_Btn_ResetAlarm.Name = "uiMainBot_Btn_ResetAlarm";
            this.uiMainBot_Btn_ResetAlarm.Size = new System.Drawing.Size(100, 60);
            this.uiMainBot_Btn_ResetAlarm.TabIndex = 6545670;
            this.uiMainBot_Btn_ResetAlarm.TabStop = false;
            this.uiMainBot_Btn_ResetAlarm.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.uiMainBot_Btn_ResetAlarm.UseVisualStyleBackColor = true;
            this.uiMainBot_Btn_ResetAlarm.Click += new System.EventHandler(this.BtnResetAlarm_Click);
            // 
            // BtnResetPCBCount
            // 
            this.BtnResetPCBCount.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnResetPCBCount.Image = global::TSM_Reflow.Properties.Resources.pcbcount;
            this.BtnResetPCBCount.Location = new System.Drawing.Point(737, 2);
            this.BtnResetPCBCount.Name = "BtnResetPCBCount";
            this.BtnResetPCBCount.Size = new System.Drawing.Size(100, 60);
            this.BtnResetPCBCount.TabIndex = 6545676;
            this.BtnResetPCBCount.TabStop = false;
            this.BtnResetPCBCount.UseVisualStyleBackColor = true;
            this.BtnResetPCBCount.Click += new System.EventHandler(this.BtnResetPCBCount_Click);
            // 
            // BtnDeletePCBIcon
            // 
            this.BtnDeletePCBIcon.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnDeletePCBIcon.Image = global::TSM_Reflow.Properties.Resources.pcbdelete;
            this.BtnDeletePCBIcon.Location = new System.Drawing.Point(633, 2);
            this.BtnDeletePCBIcon.Name = "BtnDeletePCBIcon";
            this.BtnDeletePCBIcon.Size = new System.Drawing.Size(100, 60);
            this.BtnDeletePCBIcon.TabIndex = 6545675;
            this.BtnDeletePCBIcon.TabStop = false;
            this.BtnDeletePCBIcon.UseVisualStyleBackColor = true;
            this.BtnDeletePCBIcon.Click += new System.EventHandler(this.BtnDeletePCBIcon_Click);
            // 
            // BtnChangeManual
            // 
            this.BtnChangeManual.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnChangeManual.Image = global::TSM_Reflow.Properties.Resources.manual;
            this.BtnChangeManual.Location = new System.Drawing.Point(217, 2);
            this.BtnChangeManual.Name = "BtnChangeManual";
            this.BtnChangeManual.Size = new System.Drawing.Size(100, 60);
            this.BtnChangeManual.TabIndex = 6545673;
            this.BtnChangeManual.TabStop = false;
            this.BtnChangeManual.UseVisualStyleBackColor = true;
            this.BtnChangeManual.Click += new System.EventHandler(this.MenuManualRun_Click);
            // 
            // BtnChangeAutoStop
            // 
            this.BtnChangeAutoStop.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnChangeAutoStop.Image = global::TSM_Reflow.Properties.Resources.autostop;
            this.BtnChangeAutoStop.Location = new System.Drawing.Point(113, 2);
            this.BtnChangeAutoStop.Name = "BtnChangeAutoStop";
            this.BtnChangeAutoStop.Size = new System.Drawing.Size(100, 60);
            this.BtnChangeAutoStop.TabIndex = 6545674;
            this.BtnChangeAutoStop.TabStop = false;
            this.BtnChangeAutoStop.UseVisualStyleBackColor = true;
            this.BtnChangeAutoStop.Click += new System.EventHandler(this.MenuAutoStop_Click);
            // 
            // BtnChangeAuto
            // 
            this.BtnChangeAuto.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnChangeAuto.Image = global::TSM_Reflow.Properties.Resources.auto;
            this.BtnChangeAuto.Location = new System.Drawing.Point(9, 2);
            this.BtnChangeAuto.Name = "BtnChangeAuto";
            this.BtnChangeAuto.Size = new System.Drawing.Size(100, 60);
            this.BtnChangeAuto.TabIndex = 6545677;
            this.BtnChangeAuto.TabStop = false;
            this.BtnChangeAuto.UseVisualStyleBackColor = true;
            this.BtnChangeAuto.Click += new System.EventHandler(this.MenuAutoRun_Click);
            // 
            // uiMainBot
            // 
            this.uiMainBot.Controls.Add(this.uiMainBot_Panel);
            this.uiMainBot.Location = new System.Drawing.Point(5, 657);
            this.uiMainBot.Name = "uiMainBot";
            this.uiMainBot.Size = new System.Drawing.Size(998, 69);
            this.uiMainBot.TabIndex = 2;
            // 
            // _midRunStateElapsedTimer
            // 
            this._midRunStateElapsedTimer.Interval = 90;
            this._midRunStateElapsedTimer.Tick += new System.EventHandler(this.AutoStopCleanTimer_Tick);
            // 
            // _autoLogOutTimer
            // 
            this._autoLogOutTimer.Interval = 90;
            this._autoLogOutTimer.Tick += new System.EventHandler(this.AutoLogOutTimer_Tick);
            // 
            // uiMainBot_SecsGemStatusBar
            // 
            this.uiMainBot_SecsGemStatusBar.Controls.Add(this.uiMainBot_SECSGEM_Lbl_Status);
            this.uiMainBot_SecsGemStatusBar.Controls.Add(this.uiMainBot_SECSGEM_Btn_Stop);
            this.uiMainBot_SecsGemStatusBar.Controls.Add(this.uiMainBot_SECSGEM_Btn_Start);
            this.uiMainBot_SecsGemStatusBar.Controls.Add(this.uiMainBot_SECSGEM_Lbl_Title);
            this.uiMainBot_SecsGemStatusBar.Controls.Add(this.uiMainBot_SECSGEM_Btn_Offline);
            this.uiMainBot_SecsGemStatusBar.Controls.Add(this.uiMainBot_SECSGEM_Btn_Local);
            this.uiMainBot_SecsGemStatusBar.Controls.Add(this.uiMainBot_SECSGEM_Btn_Remote);
            this.uiMainBot_SecsGemStatusBar.Location = new System.Drawing.Point(170, 633);
            this.uiMainBot_SecsGemStatusBar.Name = "uiMainBot_SecsGemStatusBar";
            this.uiMainBot_SecsGemStatusBar.Size = new System.Drawing.Size(720, 25);
            this.uiMainBot_SecsGemStatusBar.TabIndex = 6545651;
            // 
            // uiMainBot_SECSGEM_Lbl_Status
            // 
            this.uiMainBot_SECSGEM_Lbl_Status.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiMainBot_SECSGEM_Lbl_Status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiMainBot_SECSGEM_Lbl_Status.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_SECSGEM_Lbl_Status.ForeColor = System.Drawing.Color.Black;
            this.uiMainBot_SECSGEM_Lbl_Status.Location = new System.Drawing.Point(291, 0);
            this.uiMainBot_SECSGEM_Lbl_Status.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainBot_SECSGEM_Lbl_Status.Name = "uiMainBot_SECSGEM_Lbl_Status";
            this.uiMainBot_SECSGEM_Lbl_Status.Size = new System.Drawing.Size(117, 25);
            this.uiMainBot_SECSGEM_Lbl_Status.TabIndex = 6545657;
            this.uiMainBot_SECSGEM_Lbl_Status.Text = "NOT CONNECTED/NOT ESTABLISHED/OFFLINE/0.0.0.0";
            this.uiMainBot_SECSGEM_Lbl_Status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiMainBot_SECSGEM_Btn_Stop
            // 
            this.uiMainBot_SECSGEM_Btn_Stop.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiMainBot_SECSGEM_Btn_Stop.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_SECSGEM_Btn_Stop.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiMainBot_SECSGEM_Btn_Stop.Location = new System.Drawing.Point(187, 0);
            this.uiMainBot_SECSGEM_Btn_Stop.Name = "uiMainBot_SECSGEM_Btn_Stop";
            this.uiMainBot_SECSGEM_Btn_Stop.Size = new System.Drawing.Size(104, 25);
            this.uiMainBot_SECSGEM_Btn_Stop.TabIndex = 6545655;
            this.uiMainBot_SECSGEM_Btn_Stop.Text = "Stop";
            this.uiMainBot_SECSGEM_Btn_Stop.UseVisualStyleBackColor = true;
            this.uiMainBot_SECSGEM_Btn_Stop.Visible = false;
            // 
            // uiMainBot_SECSGEM_Btn_Start
            // 
            this.uiMainBot_SECSGEM_Btn_Start.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiMainBot_SECSGEM_Btn_Start.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_SECSGEM_Btn_Start.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiMainBot_SECSGEM_Btn_Start.Location = new System.Drawing.Point(83, 0);
            this.uiMainBot_SECSGEM_Btn_Start.Name = "uiMainBot_SECSGEM_Btn_Start";
            this.uiMainBot_SECSGEM_Btn_Start.Size = new System.Drawing.Size(104, 25);
            this.uiMainBot_SECSGEM_Btn_Start.TabIndex = 6545656;
            this.uiMainBot_SECSGEM_Btn_Start.Text = "Start";
            this.uiMainBot_SECSGEM_Btn_Start.UseVisualStyleBackColor = true;
            this.uiMainBot_SECSGEM_Btn_Start.Visible = false;
            // 
            // uiMainBot_SECSGEM_Lbl_Title
            // 
            this.uiMainBot_SECSGEM_Lbl_Title.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiMainBot_SECSGEM_Lbl_Title.Dock = System.Windows.Forms.DockStyle.Left;
            this.uiMainBot_SECSGEM_Lbl_Title.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_SECSGEM_Lbl_Title.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.uiMainBot_SECSGEM_Lbl_Title.Location = new System.Drawing.Point(0, 0);
            this.uiMainBot_SECSGEM_Lbl_Title.Margin = new System.Windows.Forms.Padding(0);
            this.uiMainBot_SECSGEM_Lbl_Title.Name = "uiMainBot_SECSGEM_Lbl_Title";
            this.uiMainBot_SECSGEM_Lbl_Title.Size = new System.Drawing.Size(83, 25);
            this.uiMainBot_SECSGEM_Lbl_Title.TabIndex = 6545654;
            this.uiMainBot_SECSGEM_Lbl_Title.Text = "SECS/GEM";
            this.uiMainBot_SECSGEM_Lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiMainBot_SECSGEM_Btn_Offline
            // 
            this.uiMainBot_SECSGEM_Btn_Offline.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiMainBot_SECSGEM_Btn_Offline.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_SECSGEM_Btn_Offline.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiMainBot_SECSGEM_Btn_Offline.Location = new System.Drawing.Point(408, 0);
            this.uiMainBot_SECSGEM_Btn_Offline.Name = "uiMainBot_SECSGEM_Btn_Offline";
            this.uiMainBot_SECSGEM_Btn_Offline.Size = new System.Drawing.Size(104, 25);
            this.uiMainBot_SECSGEM_Btn_Offline.TabIndex = 6545653;
            this.uiMainBot_SECSGEM_Btn_Offline.Text = "OFFLINE";
            this.uiMainBot_SECSGEM_Btn_Offline.UseVisualStyleBackColor = true;
            this.uiMainBot_SECSGEM_Btn_Offline.Visible = false;
            // 
            // uiMainBot_SECSGEM_Btn_Local
            // 
            this.uiMainBot_SECSGEM_Btn_Local.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiMainBot_SECSGEM_Btn_Local.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_SECSGEM_Btn_Local.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiMainBot_SECSGEM_Btn_Local.Location = new System.Drawing.Point(512, 0);
            this.uiMainBot_SECSGEM_Btn_Local.Name = "uiMainBot_SECSGEM_Btn_Local";
            this.uiMainBot_SECSGEM_Btn_Local.Size = new System.Drawing.Size(104, 25);
            this.uiMainBot_SECSGEM_Btn_Local.TabIndex = 6545652;
            this.uiMainBot_SECSGEM_Btn_Local.Text = "LOCAL";
            this.uiMainBot_SECSGEM_Btn_Local.UseVisualStyleBackColor = true;
            this.uiMainBot_SECSGEM_Btn_Local.Visible = false;
            // 
            // uiMainBot_SECSGEM_Btn_Remote
            // 
            this.uiMainBot_SECSGEM_Btn_Remote.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiMainBot_SECSGEM_Btn_Remote.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiMainBot_SECSGEM_Btn_Remote.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiMainBot_SECSGEM_Btn_Remote.Location = new System.Drawing.Point(616, 0);
            this.uiMainBot_SECSGEM_Btn_Remote.Name = "uiMainBot_SECSGEM_Btn_Remote";
            this.uiMainBot_SECSGEM_Btn_Remote.Size = new System.Drawing.Size(104, 25);
            this.uiMainBot_SECSGEM_Btn_Remote.TabIndex = 6545651;
            this.uiMainBot_SECSGEM_Btn_Remote.Text = "REMOTE";
            this.uiMainBot_SECSGEM_Btn_Remote.UseVisualStyleBackColor = true;
            this.uiMainBot_SECSGEM_Btn_Remote.Visible = false;
            // 
            // _refreshTimer
            // 
            this._refreshTimer.Interval = 30000;
            this._refreshTimer.Tick += new System.EventHandler(this.RefreshTimer_Tick);
            // 
            // uiBtn_HideInfo
            // 
            this.uiBtn_HideInfo.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_HideInfo.Image = global::TSM_Reflow.Properties.Resources.showinfo;
            this.uiBtn_HideInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiBtn_HideInfo.Location = new System.Drawing.Point(899, 628);
            this.uiBtn_HideInfo.Name = "uiBtn_HideInfo";
            this.uiBtn_HideInfo.Size = new System.Drawing.Size(104, 25);
            this.uiBtn_HideInfo.TabIndex = 6545650;
            this.uiBtn_HideInfo.Text = "정보숨김";
            this.uiBtn_HideInfo.UseVisualStyleBackColor = true;
            this.uiBtn_HideInfo.Click += new System.EventHandler(this.BtnHideInfo_Click);
            // 
            // Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1529, 730);
            this.Controls.Add(this.uiMainToolStrip);
            this.Controls.Add(this.uiMainMenuStrip);
            this.Controls.Add(this.uiMainBot_SecsGemStatusBar);
            this.Controls.Add(this.uiProgressBar);
            this.Controls.Add(this.uiMainBot);
            this.Controls.Add(this.uiBtn_HideInfo);
            this.Controls.Add(this.uiMainMid);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1024, 736);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "TSM Reflow Ver 5.1";
            this.uiMainMenuStrip.ResumeLayout(false);
            this.uiMainMenuStrip.PerformLayout();
            this.uiMainMid.Panel1.ResumeLayout(false);
            this.uiMainMid.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiMainMid)).EndInit();
            this.uiMainMid.ResumeLayout(false);
            this.uiMainMidTop.Panel1.ResumeLayout(false);
            this.uiMainMidTop.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiMainMidTop)).EndInit();
            this.uiMainMidTop.ResumeLayout(false);
            this.uiMainMidTop_Notice1.ResumeLayout(false);
            this.uiMainMidTop_Notice1.PerformLayout();
            this.uiMainMidTop_Panel_Lamp.ResumeLayout(false);
            this.uiMainMidTop_Notice2.ResumeLayout(false);
            this.uiMainMidTop_Notice2.PerformLayout();
            this.uiMainMidBot.Panel1.ResumeLayout(false);
            this.uiMainMidBot.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiMainMidBot)).EndInit();
            this.uiMainMidBot.ResumeLayout(false);
            this.MainTabPages.ResumeLayout(false);
            this.tabMainTemp.ResumeLayout(false);
            this.pnlPageDisplay1.ResumeLayout(false);
            this.tabEcMotorMonitor.ResumeLayout(false);
            this.TabN2FlowrateControlMonitor.ResumeLayout(false);
            this.TabRegulatorPressureMonitor.ResumeLayout(false);
            this.TabExhaustDuctControlMonitor.ResumeLayout(false);
            this.uiMainToolStrip.ResumeLayout(false);
            this.uiMainToolStrip.PerformLayout();
            this.uiMainBot_Panel.ResumeLayout(false);
            this.uiMainBot.ResumeLayout(false);
            this.uiMainBot_SecsGemStatusBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuStrip uiMainMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_LogIn;
        private System.Windows.Forms.ToolStripMenuItem MnuFile;
        private System.Windows.Forms.ProgressBar uiProgressBar;
        private System.Windows.Forms.ToolStripMenuItem Menu_Run;
        private System.Windows.Forms.ToolStripMenuItem MnuChangeAuto;
        private System.Windows.Forms.ToolStripMenuItem MnuChangeAutoStop;
        private System.Windows.Forms.ToolStripMenuItem MnuShowReflowSetup;
        private System.Windows.Forms.ToolStripMenuItem MnuShowOperation;
        private System.Windows.Forms.ToolStripMenuItem MnuEnvironment;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Environment_Lubrication;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Environment_MaintenanceSchedule;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Environment_AlarmLevelSetup;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Environment_Advance;
        private System.Windows.Forms.ToolStripMenuItem Menu_ProductionControl;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_UserSettings;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_PVCycle;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_ErrorLog;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_PVLog;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Help;
        private System.Windows.Forms.ToolStripMenuItem MnuOpenRecipe;
        private System.Windows.Forms.ToolStripMenuItem MnuSaveAsRecipe;
        private System.Windows.Forms.ToolStripMenuItem MnuEditRecipe;
        private System.Windows.Forms.ToolStripMenuItem MnuDeleteRecipe;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem MnuExitProgram;
        private System.Windows.Forms.ToolStripMenuItem MnuChangeManual;
        private System.Windows.Forms.ToolStripMenuItem MnuChangeStop;
        private System.Windows.Forms.SplitContainer uiMainMid;
        private System.Windows.Forms.Label uiMainMiddleTop_LampR;
        private System.Windows.Forms.Label uiMainMiddleTop_Lbl_BuzzerRun;
        private System.Windows.Forms.Label uiMainMiddleTop_LampG;
        private System.Windows.Forms.Label uiMainMiddleTop_Lbl_BuzzerAlarm;
        private System.Windows.Forms.Label uiMainMiddleTop_Lbl_BuzzerWarning;
        private System.Windows.Forms.Label uiMainMiddleTop_LampY;
        private System.Windows.Forms.TextBox txtRunState;
        private System.Windows.Forms.Label uiMainMidTop_Lbl_RunStatus;
        private System.Windows.Forms.Label uiMainMidTop_Lbl_FilePath;
        private System.Windows.Forms.TextBox uiMainMidTop_Tbx_FilePath;
        private System.Windows.Forms.TextBox uiMainMidTop_Tbx_FileName;
        private System.Windows.Forms.Label uiMainMidTop_Lbl_FileName;
        private System.Windows.Forms.SplitContainer uiMainMidBot;
        private System.Windows.Forms.ToolStrip uiMainToolStrip;
        private System.Windows.Forms.ToolStripButton BtnOpenRecipe;
        private System.Windows.Forms.ToolStripButton BtnShowReflowSetup;
        private System.Windows.Forms.ToolStripButton BtnShowOperation;
        private System.Windows.Forms.ToolStripButton BtnShowAdvanced;
        private System.Windows.Forms.ToolStripButton BtnShowLubrication;
        private System.Windows.Forms.ToolStripButton Btn_PVLog;
        private System.Windows.Forms.ToolStripButton uiMainTop_Btn_Help;
        private System.Windows.Forms.Panel uiMainBot_Panel;
        private System.Windows.Forms.Button BtnExitProgram;
        private System.Windows.Forms.Button uiMainBot_Btn_ResetBuzzer;
        private System.Windows.Forms.Button uiMainBot_Btn_ResetAlarm;
        private System.Windows.Forms.Button BtnResetPCBCount;
        private System.Windows.Forms.Button BtnDeletePCBIcon;
        private System.Windows.Forms.Button BtnChangeManual;
        private System.Windows.Forms.Button BtnChangeAutoStop;
        private System.Windows.Forms.Button BtnChangeAuto;
        private System.Windows.Forms.Timer _buttonStatusTimer;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.SplitContainer uiMainMidTop;
        private System.Windows.Forms.ToolStripButton uiMainTop_Btn_TmpOffset;
        private System.Windows.Forms.ToolStripButton btnTempState;
        private System.Windows.Forms.ToolStripButton uiMainTop_Btn_WeeklyTimer;
        private System.Windows.Forms.ToolStripButton uiMainTop_Btn_O2Control;
        private System.Windows.Forms.Label uiMainMidTop_Lbl_AlarmStatus;
        private System.Windows.Forms.Label uiMainMidTop_Lbl_Maintenance;
        private System.Windows.Forms.TextBox uiMainMidTop_Tbx_AlarmStatus;
        private System.Windows.Forms.TextBox uiMainMidTop_Tbx_Maintanence;
        private System.Windows.Forms.Button uiBtn_HideInfo;
        private System.Windows.Forms.Timer PSAVoltTimer;
        private System.Windows.Forms.ToolStripLabel TslMovingPSAO2Purity;
        private System.Windows.Forms.ToolStripLabel TslMovingPSASwingTime;
        private System.Windows.Forms.ToolStripLabel TslPSAO2Purity;
        private System.Windows.Forms.ToolStripLabel TslPSASwingTime;
        private System.Windows.Forms.Panel uiMainBot;
        private System.Windows.Forms.ToolStripButton TsbPSAAutoTuning;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Run_Clean;
        private System.Windows.Forms.Button uiMainBot_Btn_Clean;
        private System.Windows.Forms.Timer _midRunStateElapsedTimer;
        private System.Windows.Forms.Label uiMainMidTop_Lbl_Notice;
        private System.Windows.Forms.TextBox uiMainMidTop_Tbx_Notice;
        private System.Windows.Forms.ToolStripButton uiMainTop_Btn_Login;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton BtnShowAlarmLevel;
        private System.Windows.Forms.ToolStripButton Btn_AlarmLog;
        private System.Windows.Forms.ToolStripButton BtnShowPSA;
        private System.Windows.Forms.ToolStripButton BtnShowMaintenaceMessage;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem MnuChangeBypass;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Help_ResetAlarm;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Help_ResetBuzzer;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_MotorSensorStatus;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_Power;
        private System.Windows.Forms.Timer _autoLogOutTimer;
        private System.Windows.Forms.ToolStripMenuItem MnuShowSecsGem;
        private System.Windows.Forms.ToolStripButton uiMainTop_Tbx_Type;
        private System.Windows.Forms.ToolStripButton uiMainTop_Btn_JobName;
        private System.Windows.Forms.Panel uiMainBot_SecsGemStatusBar;
        private System.Windows.Forms.Button uiMainBot_SECSGEM_Btn_Remote;
        private System.Windows.Forms.Button uiMainBot_SECSGEM_Btn_Offline;
        private System.Windows.Forms.Button uiMainBot_SECSGEM_Btn_Local;
        private System.Windows.Forms.Label uiMainBot_SECSGEM_Lbl_Title;
        private System.Windows.Forms.Button uiMainBot_SECSGEM_Btn_Stop;
        private System.Windows.Forms.Button uiMainBot_SECSGEM_Btn_Start;
        private System.Windows.Forms.Label uiMainBot_SECSGEM_Lbl_Status;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_MultiTasking;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_Flowrate;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Help_Version;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Help_Help;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripButton uiMainTop_Btn_UPS;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_IODisplay;
        private System.Windows.Forms.ToolStripMenuItem MnuShowYURA;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_SSMC;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_SSMC_SSMCLog;
        //private System.Windows.Forms.Timer _PSALogTimer;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_YURA_Log;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_YURA_Setting;
        private System.Windows.Forms.Timer _refreshTimer;
        private System.Windows.Forms.ToolStripMenuItem MnuShowSTF;
        private System.Windows.Forms.ToolStripMenuItem MnuShowINFAC;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_INFAC_UseSendingLog;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_PLCCheck;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_AntiFlex;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_A;
        private System.Windows.Forms.ToolStripLabel uiLblHanwhaIdleTime;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_BMLogViewer;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_ProductionControl_HOLogViewer;

        private TSM_Reflow.Controls.NGradientPanel uiExtendableMonitorPanel;

        private NamkangControls.NTimer _topRunStateElapsedTimer;
        private NamkangControls.CustomPanel uiMainMidTop_Panel_Lamp;
        private NamkangControls.CustomPanel uiTopHeaterMonitorPanel;
        private NamkangControls.CustomPanel uiBotHeaterMonitorPanel;
        private NamkangControls.CustomPanel uiMainMidTop_Notice1;
        private NamkangControls.CustomPanel uiMainMidTop_Notice2;
        private NamkangControls.CustomPanel pnlPageDisplay1;
        private System.Windows.Forms.ToolStripLabel LblBcdSysType;
        private System.Windows.Forms.ToolStripLabel LblBarcodeDisplay;
        private System.Windows.Forms.ToolStripLabel uiEventSenderConnected;
        private System.Windows.Forms.TabControl MainTabPages;
        private System.Windows.Forms.TabPage tabMainTemp;
        private System.Windows.Forms.TabPage tabEcMotorMonitor;
        private System.Windows.Forms.FlowLayoutPanel pnlEcMotorMonitor;
        private System.Windows.Forms.TabPage TabN2FlowrateControlMonitor;
        private System.Windows.Forms.TabPage TabRegulatorPressureMonitor;
        private System.Windows.Forms.FlowLayoutPanel PnlN2FlowrateControlMonitor;
        private System.Windows.Forms.FlowLayoutPanel PnlRegulatorPressureMonitor;
        private System.Windows.Forms.TabPage TabExhaustDuctControlMonitor;
        private System.Windows.Forms.FlowLayoutPanel PnlExhaustDuctControlMonitor;
        private System.Windows.Forms.ToolStripMenuItem logsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MnuShowPlcLogs;
        private System.Windows.Forms.ToolStripMenuItem MnuShowMainLogs;
        private System.Windows.Forms.ToolStripMenuItem MnuShowNoticeLog;
        private System.Windows.Forms.ToolStripMenuItem MnuSleepMode;
        private System.Windows.Forms.ToolStripMenuItem uiMenu_Enviroment_AlarmGuide;
    }
}

