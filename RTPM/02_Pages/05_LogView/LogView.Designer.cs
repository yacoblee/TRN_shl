namespace RTPM.ViewProfile
{
    partial class LogView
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
            if (disposing)
            {
                if (_spcAutoAddTimer != null)
                {
                    _spcAutoAddTimer.Stop();
                    _spcAutoAddTimer.Tick -= SpcAutoAddTimer_Tick;
                    _spcAutoAddTimer.Dispose();
                    _spcAutoAddTimer = null;
                }

                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.CustomLabel customLabel2 = new System.Windows.Forms.DataVisualization.Charting.CustomLabel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.splitContainer6 = new System.Windows.Forms.SplitContainer();
            this.panel4 = new System.Windows.Forms.Panel();
            this.uiNumSpcLcl = new NamkangControls.NNumberUpDown();
            this.uiNumSpcUcl = new NamkangControls.NNumberUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.uiLblSpcName = new System.Windows.Forms.Label();
            this.lblSpcLcl = new System.Windows.Forms.Label();
            this.lblSpcUcl = new System.Windows.Forms.Label();
            this.lblSpcAutoAddSeconds = new System.Windows.Forms.Label();
            this.uiNumSpcAutoAddSeconds = new NamkangControls.NNumberUpDown();
            this.btnSpcAutoAddToggle = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnSpcAdd = new System.Windows.Forms.Button();
            this.btnSpcDelete = new System.Windows.Forms.Button();
            this.uiCmbSpcChannel = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.checkValueViewCPK = new System.Windows.Forms.CheckBox();
            this.checkValueViewCP = new System.Windows.Forms.CheckBox();
            this.checkValueViewVAL = new System.Windows.Forms.CheckBox();
            this.checkValueViewPWI = new System.Windows.Forms.CheckBox();
            this.checkCpk = new System.Windows.Forms.CheckBox();
            this.checkCP = new System.Windows.Forms.CheckBox();
            this.checkVal = new System.Windows.Forms.CheckBox();
            this.chkPWI = new System.Windows.Forms.CheckBox();
            this.txtViewCount = new NamkangControls.NTextBox();
            this.tabControl2 = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.chartLineColorControl1 = new NamkangControls.ChartLineColorControl();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.chartLineColorControl2 = new NamkangControls.ChartLineColorControl();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.chartLineColorControl9 = new NamkangControls.ChartLineColorControl();
            this.label7 = new System.Windows.Forms.Label();
            this.chartLineColorControl8 = new NamkangControls.ChartLineColorControl();
            this.chartLineColorControl3 = new NamkangControls.ChartLineColorControl();
            this.label6 = new System.Windows.Forms.Label();
            this.chartLineColorControl4 = new NamkangControls.ChartLineColorControl();
            this.label5 = new System.Windows.Forms.Label();
            this.chartLineColorControl5 = new NamkangControls.ChartLineColorControl();
            this.label4 = new System.Windows.Forms.Label();
            this.chartLineColorControl6 = new NamkangControls.ChartLineColorControl();
            this.chartLineColorControl7 = new NamkangControls.ChartLineColorControl();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.chartLineColorControl10 = new NamkangControls.ChartLineColorControl();
            this.chartLineColorControl11 = new NamkangControls.ChartLineColorControl();
            this.chartLineColorControl12 = new NamkangControls.ChartLineColorControl();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.btnAutoFit = new System.Windows.Forms.Button();
            this.txtXAxis = new NamkangControls.NTextBox();
            this.txtYAxis = new NamkangControls.NTextBox();
            this.ctProfileGraph = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lsbLogList = new System.Windows.Forms.ListBox();
            this.btnOpenTcDataFile = new System.Windows.Forms.Button();
            this.btnOpenProfileFile = new System.Windows.Forms.Button();
            this.btnOpenResultData = new System.Windows.Forms.Button();
            this.lsvLogDisplay = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader11 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader12 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader13 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader14 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader15 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader16 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader17 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader18 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader19 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader20 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader21 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader22 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblCvsUnit = new System.Windows.Forms.Label();
            this.lblCvsName = new System.Windows.Forms.Label();
            this.cbbXAxisType = new System.Windows.Forms.ComboBox();
            this.nudCvs = new NamkangControls.NNumberUpDown();
            this.tabControl1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer6)).BeginInit();
            this.splitContainer6.Panel1.SuspendLayout();
            this.splitContainer6.Panel2.SuspendLayout();
            this.splitContainer6.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiNumSpcLcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiNumSpcUcl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiNumSpcAutoAddSeconds)).BeginInit();
            this.panel3.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ctProfileGraph)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCvs)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("굴림", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tabControl1.ItemSize = new System.Drawing.Size(200, 18);
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.Padding = new System.Drawing.Point(0, 0);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1109, 567);
            this.tabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.splitContainer6);
            this.tabPage2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1101, 541);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "SPC";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // splitContainer6
            // 
            this.splitContainer6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer6.Location = new System.Drawing.Point(3, 3);
            this.splitContainer6.Margin = new System.Windows.Forms.Padding(0);
            this.splitContainer6.Name = "splitContainer6";
            this.splitContainer6.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer6.Panel1
            // 
            this.splitContainer6.Panel1.Controls.Add(this.panel4);
            this.splitContainer6.Panel1.Controls.Add(this.panel3);
            this.splitContainer6.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            // 
            // splitContainer6.Panel2
            // 
            this.splitContainer6.Panel2.Controls.Add(this.tabControl2);
            this.splitContainer6.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.splitContainer6.Size = new System.Drawing.Size(1095, 535);
            this.splitContainer6.SplitterDistance = 59;
            this.splitContainer6.SplitterIncrement = 5;
            this.splitContainer6.SplitterWidth = 10;
            this.splitContainer6.TabIndex = 30;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.btnSpcAutoAddToggle);
            this.panel4.Controls.Add(this.uiNumSpcAutoAddSeconds);
            this.panel4.Controls.Add(this.lblSpcAutoAddSeconds);
            this.panel4.Controls.Add(this.uiNumSpcLcl);
            this.panel4.Controls.Add(this.uiNumSpcUcl);
            this.panel4.Controls.Add(this.label13);
            this.panel4.Controls.Add(this.uiLblSpcName);
            this.panel4.Controls.Add(this.lblSpcLcl);
            this.panel4.Controls.Add(this.lblSpcUcl);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 28);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(1095, 31);
            this.panel4.TabIndex = 109;
            // 
            // nudSpcLcl
            // 
            this.uiNumSpcLcl.DecimalPlaces = 3;
            this.uiNumSpcLcl.Location = new System.Drawing.Point(304, 5);
            this.uiNumSpcLcl.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.uiNumSpcLcl.Minimum = new decimal(new int[] {
            99999,
            0,
            0,
            -2147483648});
            this.uiNumSpcLcl.Name = "nudSpcLcl";
            this.uiNumSpcLcl.Size = new System.Drawing.Size(100, 21);
            this.uiNumSpcLcl.TabIndex = 107;
            this.uiNumSpcLcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiNumSpcLcl.ValueChanged += new System.EventHandler(this.uiNumSpcLcl_ValueChanged);
            // 
            // nudSpcUcl
            // 
            this.uiNumSpcUcl.DecimalPlaces = 3;
            this.uiNumSpcUcl.Location = new System.Drawing.Point(176, 5);
            this.uiNumSpcUcl.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.uiNumSpcUcl.Minimum = new decimal(new int[] {
            99999,
            0,
            0,
            -2147483648});
            this.uiNumSpcUcl.Name = "nudSpcUcl";
            this.uiNumSpcUcl.Size = new System.Drawing.Size(100, 21);
            this.uiNumSpcUcl.TabIndex = 106;
            this.uiNumSpcUcl.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiNumSpcUcl.ValueChanged += new System.EventHandler(this.uiNumSpcUcl_ValueChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.Location = new System.Drawing.Point(428, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(0, 12);
            this.label13.TabIndex = 104;
            // 
            // label12
            // 
            this.uiLblSpcName.AutoSize = true;
            this.uiLblSpcName.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLblSpcName.Location = new System.Drawing.Point(9, 9);
            this.uiLblSpcName.Name = "label12";
            this.uiLblSpcName.Size = new System.Drawing.Size(0, 12);
            this.uiLblSpcName.TabIndex = 100;
            // 
            // lblSpcLcl
            // 
            this.lblSpcLcl.Location = new System.Drawing.Point(276, 9);
            this.lblSpcLcl.Name = "lblSpcLcl";
            this.lblSpcLcl.Size = new System.Drawing.Size(28, 12);
            this.lblSpcLcl.TabIndex = 103;
            this.lblSpcLcl.Text = "LCL";
            // 
            // lblSpcUcl
            // 
            this.lblSpcUcl.Location = new System.Drawing.Point(147, 9);
            this.lblSpcUcl.Name = "lblSpcUcl";
            this.lblSpcUcl.Size = new System.Drawing.Size(29, 12);
            this.lblSpcUcl.TabIndex = 102;
            this.lblSpcUcl.Text = "UCL";
            // 
            // lblSpcAutoAddSeconds
            // 
            this.lblSpcAutoAddSeconds.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSpcAutoAddSeconds.AutoSize = true;
            this.lblSpcAutoAddSeconds.Location = new System.Drawing.Point(843, 9);
            this.lblSpcAutoAddSeconds.Name = "lblSpcAutoAddSeconds";
            this.lblSpcAutoAddSeconds.Size = new System.Drawing.Size(66, 12);
            this.lblSpcAutoAddSeconds.TabIndex = 108;
            this.lblSpcAutoAddSeconds.Text = "자동추가(s)";
            // 
            // uiNumSpcAutoAddSeconds
            // 
            this.uiNumSpcAutoAddSeconds.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.uiNumSpcAutoAddSeconds.Location = new System.Drawing.Point(913, 5);
            this.uiNumSpcAutoAddSeconds.Maximum = new decimal(new int[] {
            86400,
            0,
            0,
            0});
            this.uiNumSpcAutoAddSeconds.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.uiNumSpcAutoAddSeconds.Name = "uiNumSpcAutoAddSeconds";
            this.uiNumSpcAutoAddSeconds.Size = new System.Drawing.Size(70, 21);
            this.uiNumSpcAutoAddSeconds.TabIndex = 109;
            this.uiNumSpcAutoAddSeconds.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.uiNumSpcAutoAddSeconds.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.uiNumSpcAutoAddSeconds.ValueChanged += new System.EventHandler(this.uiNumSpcAutoAddSeconds_ValueChanged);
            // 
            // btnSpcAutoAddToggle
            // 
            this.btnSpcAutoAddToggle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSpcAutoAddToggle.Location = new System.Drawing.Point(989, 4);
            this.btnSpcAutoAddToggle.Name = "btnSpcAutoAddToggle";
            this.btnSpcAutoAddToggle.Size = new System.Drawing.Size(96, 23);
            this.btnSpcAutoAddToggle.TabIndex = 110;
            this.btnSpcAutoAddToggle.Text = "활성화";
            this.btnSpcAutoAddToggle.UseVisualStyleBackColor = true;
            this.btnSpcAutoAddToggle.Click += new System.EventHandler(this.btnSpcAutoAddToggle_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.btnSpcAdd);
            this.panel3.Controls.Add(this.btnSpcDelete);
            this.panel3.Controls.Add(this.uiCmbSpcChannel);
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.label);
            this.panel3.Controls.Add(this.checkValueViewCPK);
            this.panel3.Controls.Add(this.checkValueViewCP);
            this.panel3.Controls.Add(this.checkValueViewVAL);
            this.panel3.Controls.Add(this.checkValueViewPWI);
            this.panel3.Controls.Add(this.checkCpk);
            this.panel3.Controls.Add(this.checkCP);
            this.panel3.Controls.Add(this.checkVal);
            this.panel3.Controls.Add(this.chkPWI);
            this.panel3.Controls.Add(this.txtViewCount);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1095, 28);
            this.panel3.TabIndex = 89;
            // 
            // btnSpcAdd
            // 
            this.btnSpcAdd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSpcAdd.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSpcAdd.Location = new System.Drawing.Point(955, 0);
            this.btnSpcAdd.Name = "btnSpcAdd";
            this.btnSpcAdd.Size = new System.Drawing.Size(60, 24);
            this.btnSpcAdd.TabIndex = 102;
            this.btnSpcAdd.Text = "추가";
            this.btnSpcAdd.UseVisualStyleBackColor = true;
            this.btnSpcAdd.Click += new System.EventHandler(this.uiBtnSpcAdd_Click);
            // 
            // btnSpcDelete
            // 
            this.btnSpcDelete.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnSpcDelete.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSpcDelete.Location = new System.Drawing.Point(1015, 0);
            this.btnSpcDelete.Name = "btnSpcDelete";
            this.btnSpcDelete.Size = new System.Drawing.Size(76, 24);
            this.btnSpcDelete.TabIndex = 101;
            this.btnSpcDelete.Text = "삭제";
            this.btnSpcDelete.UseVisualStyleBackColor = true;
            this.btnSpcDelete.Click += new System.EventHandler(this.uiBtnDeleteSpcDataOfCurrentRecipe_Click);
            // 
            // cbbSpcChannel
            // 
            this.uiCmbSpcChannel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.uiCmbSpcChannel.FormattingEnabled = true;
            this.uiCmbSpcChannel.Items.AddRange(new object[] {
            "TC1",
            "TC2",
            "TC3",
            "TC4",
            "TC5",
            "TC6",
            "TC7",
            "TC8",
            "TC9"});
            this.uiCmbSpcChannel.Location = new System.Drawing.Point(276, 3);
            this.uiCmbSpcChannel.Name = "cbbSpcChannel";
            this.uiCmbSpcChannel.Size = new System.Drawing.Size(81, 20);
            this.uiCmbSpcChannel.TabIndex = 100;
            this.uiCmbSpcChannel.SelectedIndexChanged += new System.EventHandler(this.cbbSPCChannel_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.Location = new System.Drawing.Point(173, 8);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(102, 12);
            this.label11.TabIndex = 99;
            this.label11.Text = "SCP TC Channel";
            // 
            // label
            // 
            this.label.Location = new System.Drawing.Point(2, 8);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(94, 12);
            this.label.TabIndex = 98;
            this.label.Text = "Board 보기 개수";
            // 
            // checkValueViewCPK
            // 
            this.checkValueViewCPK.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkValueViewCPK.Location = new System.Drawing.Point(791, 8);
            this.checkValueViewCPK.Name = "checkValueViewCPK";
            this.checkValueViewCPK.Size = new System.Drawing.Size(57, 15);
            this.checkValueViewCPK.TabIndex = 97;
            this.checkValueViewCPK.Text = "Value";
            this.checkValueViewCPK.UseVisualStyleBackColor = true;
            this.checkValueViewCPK.CheckedChanged += new System.EventHandler(this.checkValueViewCPK_CheckedChanged);
            // 
            // checkValueViewCP
            // 
            this.checkValueViewCP.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkValueViewCP.Location = new System.Drawing.Point(669, 8);
            this.checkValueViewCP.Name = "checkValueViewCP";
            this.checkValueViewCP.Size = new System.Drawing.Size(57, 15);
            this.checkValueViewCP.TabIndex = 96;
            this.checkValueViewCP.Text = "Value";
            this.checkValueViewCP.UseVisualStyleBackColor = true;
            this.checkValueViewCP.CheckedChanged += new System.EventHandler(this.checkValueViewCP_CheckedChanged);
            // 
            // checkValueViewVAL
            // 
            this.checkValueViewVAL.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkValueViewVAL.Location = new System.Drawing.Point(553, 8);
            this.checkValueViewVAL.Name = "checkValueViewVAL";
            this.checkValueViewVAL.Size = new System.Drawing.Size(57, 15);
            this.checkValueViewVAL.TabIndex = 95;
            this.checkValueViewVAL.Text = "Value";
            this.checkValueViewVAL.UseVisualStyleBackColor = true;
            this.checkValueViewVAL.CheckedChanged += new System.EventHandler(this.checkValueViewVAL_CheckedChanged);
            // 
            // checkValueViewPWI
            // 
            this.checkValueViewPWI.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkValueViewPWI.Location = new System.Drawing.Point(429, 8);
            this.checkValueViewPWI.Name = "checkValueViewPWI";
            this.checkValueViewPWI.Size = new System.Drawing.Size(57, 15);
            this.checkValueViewPWI.TabIndex = 94;
            this.checkValueViewPWI.Text = "Value";
            this.checkValueViewPWI.UseVisualStyleBackColor = true;
            this.checkValueViewPWI.CheckedChanged += new System.EventHandler(this.checkValueViewPWI_CheckedChanged);
            // 
            // checkCpk
            // 
            this.checkCpk.Checked = true;
            this.checkCpk.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkCpk.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkCpk.Location = new System.Drawing.Point(746, 8);
            this.checkCpk.Name = "checkCpk";
            this.checkCpk.Size = new System.Drawing.Size(45, 15);
            this.checkCpk.TabIndex = 93;
            this.checkCpk.Text = "Cpk";
            this.checkCpk.UseVisualStyleBackColor = true;
            this.checkCpk.CheckedChanged += new System.EventHandler(this.checkCpk_CheckedChanged);
            // 
            // checkCP
            // 
            this.checkCP.Checked = true;
            this.checkCP.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkCP.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkCP.Location = new System.Drawing.Point(630, 8);
            this.checkCP.Name = "checkCP";
            this.checkCP.Size = new System.Drawing.Size(39, 15);
            this.checkCP.TabIndex = 92;
            this.checkCP.Text = "Cp";
            this.checkCP.UseVisualStyleBackColor = true;
            this.checkCP.CheckedChanged += new System.EventHandler(this.checkCPAndCPK_CheckedChanged);
            // 
            // checkVal
            // 
            this.checkVal.Checked = true;
            this.checkVal.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkVal.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.checkVal.Location = new System.Drawing.Point(506, 8);
            this.checkVal.Name = "checkVal";
            this.checkVal.Size = new System.Drawing.Size(47, 15);
            this.checkVal.TabIndex = 91;
            this.checkVal.Text = "VAL";
            this.checkVal.UseVisualStyleBackColor = true;
            this.checkVal.CheckedChanged += new System.EventHandler(this.checkVal_CheckedChanged);
            // 
            // chkPWI
            // 
            this.chkPWI.Font = new System.Drawing.Font("굴림", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkPWI.Location = new System.Drawing.Point(383, 8);
            this.chkPWI.Name = "chkPWI";
            this.chkPWI.Size = new System.Drawing.Size(46, 15);
            this.chkPWI.TabIndex = 90;
            this.chkPWI.Text = "PWI";
            this.chkPWI.UseVisualStyleBackColor = true;
            this.chkPWI.CheckedChanged += new System.EventHandler(this.checkPWI_CheckedChanged);
            // 
            // txtViewCount
            // 
            this.txtViewCount.BackColor = System.Drawing.Color.Pink;
            this.txtViewCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtViewCount.Font = new System.Drawing.Font("맑은 고딕", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtViewCount.HasError = true;
            this.txtViewCount.Location = new System.Drawing.Point(107, 4);
            this.txtViewCount.Margin = new System.Windows.Forms.Padding(0);
            this.txtViewCount.Name = "txtViewCount";
            this.txtViewCount.SetDecimalPlace = 1;
            this.txtViewCount.SetFloat = false;
            this.txtViewCount.SetMax = 2000D;
            this.txtViewCount.SetMin = 10D;
            this.txtViewCount.SetMinus = false;
            this.txtViewCount.Size = new System.Drawing.Size(57, 20);
            this.txtViewCount.TabIndex = 89;
            this.txtViewCount.Text = "15";
            this.txtViewCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtViewCount.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtViewCount_KeyDown);
            this.txtViewCount.Validated += new System.EventHandler(this.txtViewCount_Validated);
            // 
            // tabControl2
            // 
            this.tabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl2.ItemSize = new System.Drawing.Size(200, 18);
            this.tabControl2.Location = new System.Drawing.Point(0, 0);
            this.tabControl2.Name = "tabControl2";
            this.tabControl2.SelectedIndex = 0;
            this.tabControl2.Size = new System.Drawing.Size(1095, 466);
            this.tabControl2.TabIndex = 0;
            this.tabControl2.SelectedIndexChanged += new System.EventHandler(this.uiTabControl2_SelectedIndexChanged);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.tableLayoutPanel1);
            this.tabPage3.Controls.Add(this.splitContainer1);
            this.tabPage3.Controls.Add(this.panel1);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1101, 541);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "누적정보";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 12;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 8.333333F));
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label10, 8, 1);
            this.tableLayoutPanel1.Controls.Add(this.label9, 7, 1);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.label8, 6, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl9, 8, 0);
            this.tableLayoutPanel1.Controls.Add(this.label7, 5, 1);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl8, 7, 0);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl3, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.label6, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl4, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.label5, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl5, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.label4, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl6, 5, 0);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl7, 6, 0);
            this.tableLayoutPanel1.Controls.Add(this.label16, 9, 1);
            this.tableLayoutPanel1.Controls.Add(this.label17, 10, 1);
            this.tableLayoutPanel1.Controls.Add(this.label18, 11, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl10, 9, 0);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl11, 10, 0);
            this.tableLayoutPanel1.Controls.Add(this.chartLineColorControl12, 11, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 8);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(784, 45);
            this.tableLayoutPanel1.TabIndex = 66;
            // 
            // chartLineColorControl1
            // 
            this.chartLineColorControl1.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl1.Location = new System.Drawing.Point(0, 0);
            this.chartLineColorControl1.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl1.Name = "chartLineColorControl1";
            this.chartLineColorControl1.SetLineColor = System.Drawing.Color.Red;
            this.chartLineColorControl1.SetLineWidth = 2F;
            this.chartLineColorControl1.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl1.TabIndex = 50;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.Location = new System.Drawing.Point(523, 22);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(59, 23);
            this.label10.TabIndex = 62;
            this.label10.Text = "CH9";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(458, 22);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 23);
            this.label9.TabIndex = 63;
            this.label9.Text = "CH8";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartLineColorControl2
            // 
            this.chartLineColorControl2.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl2.Location = new System.Drawing.Point(65, 0);
            this.chartLineColorControl2.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl2.Name = "chartLineColorControl2";
            this.chartLineColorControl2.SetLineColor = System.Drawing.Color.Blue;
            this.chartLineColorControl2.SetLineWidth = 2F;
            this.chartLineColorControl2.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl2.TabIndex = 49;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(393, 22);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(59, 23);
            this.label8.TabIndex = 60;
            this.label8.Text = "CH7";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(68, 22);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 23);
            this.label3.TabIndex = 65;
            this.label3.Text = "CH2";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartLineColorControl9
            // 
            this.chartLineColorControl9.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl9.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl9.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl9.Location = new System.Drawing.Point(520, 0);
            this.chartLineColorControl9.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl9.Name = "chartLineColorControl9";
            this.chartLineColorControl9.SetLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.chartLineColorControl9.SetLineWidth = 2F;
            this.chartLineColorControl9.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl9.TabIndex = 53;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(328, 22);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(59, 23);
            this.label7.TabIndex = 61;
            this.label7.Text = "CH6";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartLineColorControl8
            // 
            this.chartLineColorControl8.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl8.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl8.Location = new System.Drawing.Point(455, 0);
            this.chartLineColorControl8.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl8.Name = "chartLineColorControl8";
            this.chartLineColorControl8.SetLineColor = System.Drawing.Color.Fuchsia;
            this.chartLineColorControl8.SetLineWidth = 2F;
            this.chartLineColorControl8.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl8.TabIndex = 52;
            // 
            // chartLineColorControl3
            // 
            this.chartLineColorControl3.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl3.Location = new System.Drawing.Point(130, 0);
            this.chartLineColorControl3.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl3.Name = "chartLineColorControl3";
            this.chartLineColorControl3.SetLineColor = System.Drawing.Color.YellowGreen;
            this.chartLineColorControl3.SetLineWidth = 2F;
            this.chartLineColorControl3.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl3.TabIndex = 55;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(263, 22);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 23);
            this.label6.TabIndex = 58;
            this.label6.Text = "CH5";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartLineColorControl4
            // 
            this.chartLineColorControl4.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl4.Location = new System.Drawing.Point(195, 0);
            this.chartLineColorControl4.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl4.Name = "chartLineColorControl4";
            this.chartLineColorControl4.SetLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(121)))), ((int)(((byte)(64)))), ((int)(((byte)(191)))));
            this.chartLineColorControl4.SetLineWidth = 2F;
            this.chartLineColorControl4.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl4.TabIndex = 48;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(198, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(59, 23);
            this.label5.TabIndex = 59;
            this.label5.Text = "CH4";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartLineColorControl5
            // 
            this.chartLineColorControl5.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl5.Location = new System.Drawing.Point(260, 0);
            this.chartLineColorControl5.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl5.Name = "chartLineColorControl5";
            this.chartLineColorControl5.SetLineColor = System.Drawing.Color.Gold;
            this.chartLineColorControl5.SetLineWidth = 2F;
            this.chartLineColorControl5.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl5.TabIndex = 54;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(133, 22);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 23);
            this.label4.TabIndex = 64;
            this.label4.Text = "CH3";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartLineColorControl6
            // 
            this.chartLineColorControl6.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl6.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl6.Location = new System.Drawing.Point(325, 0);
            this.chartLineColorControl6.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl6.Name = "chartLineColorControl6";
            this.chartLineColorControl6.SetLineColor = System.Drawing.Color.Green;
            this.chartLineColorControl6.SetLineWidth = 2F;
            this.chartLineColorControl6.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl6.TabIndex = 56;
            // 
            // chartLineColorControl7
            // 
            this.chartLineColorControl7.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl7.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl7.Location = new System.Drawing.Point(390, 0);
            this.chartLineColorControl7.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl7.Name = "chartLineColorControl7";
            this.chartLineColorControl7.SetLineColor = System.Drawing.Color.DeepSkyBlue;
            this.chartLineColorControl7.SetLineWidth = 2F;
            this.chartLineColorControl7.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl7.TabIndex = 51;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.Transparent;
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label16.Location = new System.Drawing.Point(588, 22);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(59, 23);
            this.label16.TabIndex = 62;
            this.label16.Text = "CH10";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label17
            // 
            this.label17.BackColor = System.Drawing.Color.Transparent;
            this.label17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label17.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label17.Location = new System.Drawing.Point(653, 22);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(59, 23);
            this.label17.TabIndex = 62;
            this.label17.Text = "CH11";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label18
            // 
            this.label18.BackColor = System.Drawing.Color.Transparent;
            this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label18.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label18.Location = new System.Drawing.Point(718, 22);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(63, 23);
            this.label18.TabIndex = 62;
            this.label18.Text = "CH12";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(0, 22);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 23);
            this.label2.TabIndex = 57;
            this.label2.Text = "CH1";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chartLineColorControl10
            // 
            this.chartLineColorControl10.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl10.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl10.Location = new System.Drawing.Point(585, 0);
            this.chartLineColorControl10.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl10.Name = "chartLineColorControl10";
            this.chartLineColorControl10.SetLineColor = System.Drawing.Color.Purple;
            this.chartLineColorControl10.SetLineWidth = 2F;
            this.chartLineColorControl10.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl10.TabIndex = 53;
            // 
            // chartLineColorControl11
            // 
            this.chartLineColorControl11.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl11.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl11.Location = new System.Drawing.Point(650, 0);
            this.chartLineColorControl11.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl11.Name = "chartLineColorControl11";
            this.chartLineColorControl11.SetLineColor = System.Drawing.Color.Lime;
            this.chartLineColorControl11.SetLineWidth = 2F;
            this.chartLineColorControl11.Size = new System.Drawing.Size(65, 22);
            this.chartLineColorControl11.TabIndex = 53;
            // 
            // chartLineColorControl12
            // 
            this.chartLineColorControl12.BackColor = System.Drawing.Color.Transparent;
            this.chartLineColorControl12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.chartLineColorControl12.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chartLineColorControl12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartLineColorControl12.Location = new System.Drawing.Point(715, 0);
            this.chartLineColorControl12.Margin = new System.Windows.Forms.Padding(0);
            this.chartLineColorControl12.Name = "chartLineColorControl12";
            this.chartLineColorControl12.SetLineColor = System.Drawing.Color.DeepPink;
            this.chartLineColorControl12.SetLineWidth = 2F;
            this.chartLineColorControl12.Size = new System.Drawing.Size(69, 22);
            this.chartLineColorControl12.TabIndex = 53;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.splitContainer1.Location = new System.Drawing.Point(15, 53);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.lsvLogDisplay);
            this.splitContainer1.Size = new System.Drawing.Size(1071, 480);
            this.splitContainer1.SplitterDistance = 300;
            this.splitContainer1.TabIndex = 46;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.btnAutoFit);
            this.splitContainer2.Panel1.Controls.Add(this.txtXAxis);
            this.splitContainer2.Panel1.Controls.Add(this.txtYAxis);
            this.splitContainer2.Panel1.Controls.Add(this.ctProfileGraph);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.panel2);
            this.splitContainer2.Size = new System.Drawing.Size(1071, 300);
            this.splitContainer2.SplitterDistance = 818;
            this.splitContainer2.TabIndex = 0;
            // 
            // btnAutoFit
            // 
            this.btnAutoFit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAutoFit.Image = global::RTPM.Properties.Resources.fit;
            this.btnAutoFit.Location = new System.Drawing.Point(3, 271);
            this.btnAutoFit.Margin = new System.Windows.Forms.Padding(0);
            this.btnAutoFit.Name = "btnAutoFit";
            this.btnAutoFit.Size = new System.Drawing.Size(43, 27);
            this.btnAutoFit.TabIndex = 9;
            this.btnAutoFit.UseVisualStyleBackColor = true;
            this.btnAutoFit.Click += new System.EventHandler(this.btnAutoFit_Click);
            // 
            // txtXAxis
            // 
            this.txtXAxis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.txtXAxis.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtXAxis.HasError = false;
            this.txtXAxis.Location = new System.Drawing.Point(775, 276);
            this.txtXAxis.Name = "txtXAxis";
            this.txtXAxis.SetDecimalPlace = 1;
            this.txtXAxis.SetFloat = true;
            this.txtXAxis.SetMax = 500D;
            this.txtXAxis.SetMin = 0D;
            this.txtXAxis.SetMinus = false;
            this.txtXAxis.Size = new System.Drawing.Size(40, 20);
            this.txtXAxis.TabIndex = 8;
            this.txtXAxis.Text = "0";
            // 
            // txtYAxis
            // 
            this.txtYAxis.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtYAxis.HasError = false;
            this.txtYAxis.Location = new System.Drawing.Point(3, 3);
            this.txtYAxis.Name = "txtYAxis";
            this.txtYAxis.SetDecimalPlace = 1;
            this.txtYAxis.SetFloat = true;
            this.txtYAxis.SetMax = 500D;
            this.txtYAxis.SetMin = 0D;
            this.txtYAxis.SetMinus = false;
            this.txtYAxis.Size = new System.Drawing.Size(40, 20);
            this.txtYAxis.TabIndex = 7;
            this.txtYAxis.Text = "0";
            // 
            // ctProfileGraph
            // 
            this.ctProfileGraph.BackColor = System.Drawing.Color.Transparent;
            this.ctProfileGraph.BorderlineColor = System.Drawing.Color.Black;
            this.ctProfileGraph.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            this.ctProfileGraph.BorderSkin.BackColor = System.Drawing.SystemColors.ControlText;
            this.ctProfileGraph.BorderSkin.BorderWidth = 23;
            chartArea2.AxisX.Interval = 1D;
            chartArea2.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea2.AxisX.IsMarginVisible = false;
            chartArea2.AxisX.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisX.MajorGrid.Interval = 1D;
            chartArea2.AxisX.MajorGrid.LineColor = System.Drawing.Color.DimGray;
            chartArea2.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            customLabel2.ForeColor = System.Drawing.Color.Red;
            customLabel2.FromPosition = 200D;
            customLabel2.GridTicks = ((System.Windows.Forms.DataVisualization.Charting.GridTickTypes)((System.Windows.Forms.DataVisualization.Charting.GridTickTypes.TickMark | System.Windows.Forms.DataVisualization.Charting.GridTickTypes.Gridline)));
            customLabel2.ImageTransparentColor = System.Drawing.Color.Blue;
            customLabel2.LabelMark = System.Windows.Forms.DataVisualization.Charting.LabelMarkStyle.Box;
            customLabel2.MarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            customLabel2.Text = "3333";
            customLabel2.ToPosition = 400D;
            chartArea2.AxisX2.CustomLabels.Add(customLabel2);
            chartArea2.AxisX2.InterlacedColor = System.Drawing.Color.Red;
            chartArea2.AxisX2.Interval = 1D;
            chartArea2.AxisX2.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea2.AxisX2.IsMarginVisible = false;
            chartArea2.AxisX2.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisX2.MajorGrid.Interval = 1D;
            chartArea2.AxisX2.MajorGrid.LineColor = System.Drawing.Color.MediumBlue;
            chartArea2.AxisX2.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.DashDot;
            chartArea2.AxisX2.MinorGrid.Enabled = true;
            chartArea2.AxisX2.MinorGrid.LineColor = System.Drawing.Color.Maroon;
            chartArea2.AxisX2.MinorTickMark.LineColor = System.Drawing.Color.Goldenrod;
            chartArea2.AxisY.IsLabelAutoFit = false;
            chartArea2.AxisY.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisY.Maximum = 400D;
            chartArea2.AxisY.Minimum = 0D;
            chartArea2.AxisY.MinorGrid.Enabled = true;
            chartArea2.AxisY.MinorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea2.AxisY.MinorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            chartArea2.BackColor = System.Drawing.Color.White;
            chartArea2.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.TopBottom;
            chartArea2.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
            chartArea2.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.CursorX.IsUserEnabled = true;
            chartArea2.CursorX.IsUserSelectionEnabled = true;
            chartArea2.CursorX.LineColor = System.Drawing.Color.Teal;
            chartArea2.CursorX.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            chartArea2.CursorY.IsUserEnabled = true;
            chartArea2.CursorY.IsUserSelectionEnabled = true;
            chartArea2.CursorY.LineColor = System.Drawing.Color.Teal;
            chartArea2.CursorY.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            chartArea2.InnerPlotPosition.Auto = false;
            chartArea2.InnerPlotPosition.Height = 80F;
            chartArea2.InnerPlotPosition.Width = 90F;
            chartArea2.InnerPlotPosition.X = 4.5F;
            chartArea2.InnerPlotPosition.Y = 10F;
            chartArea2.Name = "ChartArea1";
            chartArea2.ShadowColor = System.Drawing.Color.DimGray;
            chartArea2.ShadowOffset = 2;
            this.ctProfileGraph.ChartAreas.Add(chartArea2);
            this.ctProfileGraph.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ctProfileGraph.IsSoftShadows = false;
            this.ctProfileGraph.Location = new System.Drawing.Point(0, 0);
            this.ctProfileGraph.Margin = new System.Windows.Forms.Padding(0);
            this.ctProfileGraph.Name = "ctProfileGraph";
            this.ctProfileGraph.Size = new System.Drawing.Size(818, 300);
            this.ctProfileGraph.TabIndex = 5;
            this.ctProfileGraph.Text = "chart1";
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lsbLogList);
            this.panel2.Controls.Add(this.btnOpenTcDataFile);
            this.panel2.Controls.Add(this.btnOpenProfileFile);
            this.panel2.Controls.Add(this.btnOpenResultData);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(249, 300);
            this.panel2.TabIndex = 10;
            // 
            // lsbLogList
            // 
            this.lsbLogList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lsbLogList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsbLogList.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lsbLogList.FormattingEnabled = true;
            this.lsbLogList.ItemHeight = 15;
            this.lsbLogList.Location = new System.Drawing.Point(0, 63);
            this.lsbLogList.Name = "lsbLogList";
            this.lsbLogList.Size = new System.Drawing.Size(247, 235);
            this.lsbLogList.TabIndex = 0;
            this.lsbLogList.SelectedIndexChanged += new System.EventHandler(this.uiLbx_LogList_SelectedIndexChanged);
            // 
            // btnOpenTcDataFile
            // 
            this.btnOpenTcDataFile.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOpenTcDataFile.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOpenTcDataFile.Location = new System.Drawing.Point(0, 42);
            this.btnOpenTcDataFile.Name = "btnOpenTcDataFile";
            this.btnOpenTcDataFile.Size = new System.Drawing.Size(247, 21);
            this.btnOpenTcDataFile.TabIndex = 2;
            this.btnOpenTcDataFile.Text = "OPEN TC Data File";
            this.btnOpenTcDataFile.UseVisualStyleBackColor = true;
            this.btnOpenTcDataFile.Click += new System.EventHandler(this.btnOpenTcData_Click);
            // 
            // btnOpenProfileFile
            // 
            this.btnOpenProfileFile.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOpenProfileFile.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOpenProfileFile.Location = new System.Drawing.Point(0, 21);
            this.btnOpenProfileFile.Name = "btnOpenProfileFile";
            this.btnOpenProfileFile.Size = new System.Drawing.Size(247, 21);
            this.btnOpenProfileFile.TabIndex = 1;
            this.btnOpenProfileFile.Text = "OPEN Profile File";
            this.btnOpenProfileFile.UseVisualStyleBackColor = true;
            this.btnOpenProfileFile.Click += new System.EventHandler(this.btnOpenProfileData_Click);
            // 
            // btnOpenResultData
            // 
            this.btnOpenResultData.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnOpenResultData.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOpenResultData.Location = new System.Drawing.Point(0, 0);
            this.btnOpenResultData.Name = "btnOpenResultData";
            this.btnOpenResultData.Size = new System.Drawing.Size(247, 21);
            this.btnOpenResultData.TabIndex = 1;
            this.btnOpenResultData.Text = "OPEN Result Data File";
            this.btnOpenResultData.UseVisualStyleBackColor = true;
            this.btnOpenResultData.Click += new System.EventHandler(this.btnOpenResultData_Click);
            // 
            // lsvLogDisplay
            // 
            this.lsvLogDisplay.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4,
            this.columnHeader5,
            this.columnHeader6,
            this.columnHeader7,
            this.columnHeader8,
            this.columnHeader9,
            this.columnHeader10,
            this.columnHeader11,
            this.columnHeader12,
            this.columnHeader13,
            this.columnHeader14,
            this.columnHeader15,
            this.columnHeader16,
            this.columnHeader17,
            this.columnHeader18,
            this.columnHeader19,
            this.columnHeader20,
            this.columnHeader21,
            this.columnHeader22});
            this.lsvLogDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lsvLogDisplay.Font = new System.Drawing.Font("맑은 고딕", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lsvLogDisplay.FullRowSelect = true;
            this.lsvLogDisplay.GridLines = true;
            this.lsvLogDisplay.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lsvLogDisplay.HideSelection = false;
            this.lsvLogDisplay.LabelWrap = false;
            this.lsvLogDisplay.Location = new System.Drawing.Point(0, 0);
            this.lsvLogDisplay.MultiSelect = false;
            this.lsvLogDisplay.Name = "lsvLogDisplay";
            this.lsvLogDisplay.ShowGroups = false;
            this.lsvLogDisplay.Size = new System.Drawing.Size(1071, 176);
            this.lsvLogDisplay.TabIndex = 0;
            this.lsvLogDisplay.UseCompatibleStateImageBehavior = false;
            this.lsvLogDisplay.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Channel";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Soak Rising Time";
            this.columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader2.Width = 120;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "PWI";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader3.Width = 50;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "\'C/sec";
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Soak Time";
            this.columnHeader5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader5.Width = 90;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "PWI";
            this.columnHeader6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader6.Width = 50;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "\'C/sec";
            this.columnHeader7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Ramp up Time";
            this.columnHeader8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader8.Width = 110;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "PWI";
            this.columnHeader9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader9.Width = 50;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "\'C/sec";
            this.columnHeader10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // columnHeader11
            // 
            this.columnHeader11.Text = "Reflow Time";
            this.columnHeader11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader11.Width = 90;
            // 
            // columnHeader12
            // 
            this.columnHeader12.Text = "PWI";
            this.columnHeader12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader12.Width = 50;
            // 
            // columnHeader13
            // 
            this.columnHeader13.Text = "Max Temp";
            this.columnHeader13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader13.Width = 80;
            // 
            // columnHeader14
            // 
            this.columnHeader14.Text = "PWI";
            this.columnHeader14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader14.Width = 50;
            // 
            // columnHeader15
            // 
            this.columnHeader15.Text = "Cool down Time";
            this.columnHeader15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader15.Width = 120;
            // 
            // columnHeader16
            // 
            this.columnHeader16.Text = "PWI";
            this.columnHeader16.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.columnHeader16.Width = 50;
            // 
            // columnHeader17
            // 
            this.columnHeader17.Text = "\'C/sec";
            this.columnHeader17.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // columnHeader18
            // 
            this.columnHeader18.Text = "";
            // 
            // columnHeader19
            // 
            this.columnHeader19.Text = "";
            // 
            // columnHeader20
            // 
            this.columnHeader20.Text = "";
            // 
            // columnHeader21
            // 
            this.columnHeader21.Text = "";
            // 
            // columnHeader22
            // 
            this.columnHeader22.Text = "";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblCvsUnit);
            this.panel1.Controls.Add(this.lblCvsName);
            this.panel1.Controls.Add(this.cbbXAxisType);
            this.panel1.Controls.Add(this.nudCvs);
            this.panel1.Location = new System.Drawing.Point(802, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(293, 45);
            this.panel1.TabIndex = 47;
            // 
            // lblCvsUnit
            // 
            this.lblCvsUnit.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCvsUnit.Location = new System.Drawing.Point(225, 7);
            this.lblCvsUnit.Name = "lblCvsUnit";
            this.lblCvsUnit.Size = new System.Drawing.Size(52, 11);
            this.lblCvsUnit.TabIndex = 26;
            this.lblCvsUnit.Text = "Cm/min";
            // 
            // lblCvsName
            // 
            this.lblCvsName.BackColor = System.Drawing.Color.Transparent;
            this.lblCvsName.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCvsName.Location = new System.Drawing.Point(51, 6);
            this.lblCvsName.Name = "lblCvsName";
            this.lblCvsName.Size = new System.Drawing.Size(107, 11);
            this.lblCvsName.TabIndex = 25;
            this.lblCvsName.Text = "C/V Speed";
            this.lblCvsName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbbXAxisType
            // 
            this.cbbXAxisType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbXAxisType.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbbXAxisType.FormattingEnabled = true;
            this.cbbXAxisType.Items.AddRange(new object[] {
            "Time(s)",
            "Distance(mm)"});
            this.cbbXAxisType.Location = new System.Drawing.Point(162, 22);
            this.cbbXAxisType.Name = "cbbXAxisType";
            this.cbbXAxisType.Size = new System.Drawing.Size(121, 19);
            this.cbbXAxisType.TabIndex = 6;
            this.cbbXAxisType.SelectionChangeCommitted += new System.EventHandler(this.comboBox1_SelectionChangeCommitted);
            // 
            // nudCvs
            // 
            this.nudCvs.DecimalPlaces = 1;
            this.nudCvs.Location = new System.Drawing.Point(162, 0);
            this.nudCvs.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudCvs.Name = "nudCvs";
            this.nudCvs.Size = new System.Drawing.Size(58, 23);
            this.nudCvs.TabIndex = 10;
            this.nudCvs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudCvs.ValueChanged += new System.EventHandler(this.updownCVS_ValueChanged);
            // 
            // UiView_Log
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.tabControl1);
            this.Name = "UiView_Log";
            this.Size = new System.Drawing.Size(1109, 567);
            this.tabControl1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.splitContainer6.Panel1.ResumeLayout(false);
            this.splitContainer6.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer6)).EndInit();
            this.splitContainer6.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiNumSpcLcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiNumSpcUcl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiNumSpcAutoAddSeconds)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ctProfileGraph)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudCvs)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.SplitContainer splitContainer6;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblCvsUnit;
        private System.Windows.Forms.Label lblCvsName;
        private System.Windows.Forms.ComboBox cbbXAxisType;
        private NamkangControls.NNumberUpDown nudCvs;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private NamkangControls.ChartLineColorControl chartLineColorControl9;
        private NamkangControls.ChartLineColorControl chartLineColorControl6;
        private NamkangControls.ChartLineColorControl chartLineColorControl4;
        private NamkangControls.ChartLineColorControl chartLineColorControl8;
        private NamkangControls.ChartLineColorControl chartLineColorControl5;
        private NamkangControls.ChartLineColorControl chartLineColorControl7;
        private NamkangControls.ChartLineColorControl chartLineColorControl2;
        private NamkangControls.ChartLineColorControl chartLineColorControl1;
        private NamkangControls.ChartLineColorControl chartLineColorControl3;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Button btnAutoFit;
        private NamkangControls.NTextBox txtXAxis;
        private NamkangControls.NTextBox txtYAxis;
        private System.Windows.Forms.DataVisualization.Charting.Chart ctProfileGraph;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnOpenProfileFile;
        private System.Windows.Forms.ListBox lsbLogList;
        private System.Windows.Forms.Button btnOpenResultData;
        private System.Windows.Forms.ListView lsvLogDisplay;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private System.Windows.Forms.ColumnHeader columnHeader11;
        private System.Windows.Forms.ColumnHeader columnHeader12;
        private System.Windows.Forms.ColumnHeader columnHeader13;
        private System.Windows.Forms.ColumnHeader columnHeader14;
        private System.Windows.Forms.ColumnHeader columnHeader15;
        private System.Windows.Forms.ColumnHeader columnHeader16;
        private System.Windows.Forms.ColumnHeader columnHeader17;
        private System.Windows.Forms.TabControl tabControl2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.CheckBox checkValueViewCPK;
        private System.Windows.Forms.CheckBox checkValueViewCP;
        private System.Windows.Forms.CheckBox checkValueViewVAL;
        private System.Windows.Forms.CheckBox checkValueViewPWI;
        private System.Windows.Forms.CheckBox checkCpk;
        private System.Windows.Forms.CheckBox checkCP;
        private System.Windows.Forms.CheckBox checkVal;
        private System.Windows.Forms.CheckBox chkPWI;
        private NamkangControls.NTextBox txtViewCount;
        private System.Windows.Forms.ComboBox uiCmbSpcChannel;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Button btnSpcDelete;
        private System.Windows.Forms.Button btnSpcAdd;
        private System.Windows.Forms.Button btnOpenTcDataFile;
        private System.Windows.Forms.Label lblSpcUcl;
        private System.Windows.Forms.Label uiLblSpcName;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblSpcLcl;
        private NamkangControls.NNumberUpDown uiNumSpcLcl;
        private NamkangControls.NNumberUpDown uiNumSpcUcl;
        private System.Windows.Forms.Label lblSpcAutoAddSeconds;
        private NamkangControls.NNumberUpDown uiNumSpcAutoAddSeconds;
        private System.Windows.Forms.Button btnSpcAutoAddToggle;
        private System.Windows.Forms.ColumnHeader columnHeader18;
        private System.Windows.Forms.ColumnHeader columnHeader19;
        private System.Windows.Forms.ColumnHeader columnHeader20;
        private System.Windows.Forms.ColumnHeader columnHeader21;
        private System.Windows.Forms.ColumnHeader columnHeader22;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private NamkangControls.ChartLineColorControl chartLineColorControl10;
        private NamkangControls.ChartLineColorControl chartLineColorControl11;
        private NamkangControls.ChartLineColorControl chartLineColorControl12;
    }
}
