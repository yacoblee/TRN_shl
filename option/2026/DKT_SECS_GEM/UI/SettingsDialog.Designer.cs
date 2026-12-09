namespace DktSecsGem.UI
{
    partial class SettingsDialog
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
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.numLinkTestInterval = new TsmReference.NumberBox();
            this.tLabel12 = new TsmReference.TLabel();
            this.numRetryCount = new TsmReference.NumberBox();
            this.numT8 = new TsmReference.NumberBox();
            this.numT7 = new TsmReference.NumberBox();
            this.numT6 = new TsmReference.NumberBox();
            this.numT5 = new TsmReference.NumberBox();
            this.numT3 = new TsmReference.NumberBox();
            this.tLabel11 = new TsmReference.TLabel();
            this.tLabel10 = new TsmReference.TLabel();
            this.tLabel9 = new TsmReference.TLabel();
            this.tLabel8 = new TsmReference.TLabel();
            this.tLabel7 = new TsmReference.TLabel();
            this.tLabel6 = new TsmReference.TLabel();
            this.tLabel5 = new TsmReference.TLabel();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel13 = new TsmReference.TLabel();
            this.tLabel14 = new TsmReference.TLabel();
            this.tLabel15 = new TsmReference.TLabel();
            this.numDeviceId = new TsmReference.NumberBox();
            this.txtIP = new TsmReference.UI.IPAddressControl();
            this.numPort = new TsmReference.NumberBox();
            this.txtModelName = new TsmReference.TTextBox();
            this.cmbCommType = new System.Windows.Forms.ComboBox();
            this.chkApplyHsmsConnectionSettings = new System.Windows.Forms.CheckBox();
            this.tLabel4 = new TsmReference.TLabel();
            this.cmbTimeFormat = new System.Windows.Forms.ComboBox();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.chkUseExternalBarcodeInterface = new System.Windows.Forms.CheckBox();
            this.lblPeriodicReportInterval = new TsmReference.TLabel();
            this.tLabel16 = new TsmReference.TLabel();
            this.numPeriodicReportInterval = new TsmReference.NumberBox();
            this.lblRtpmResultDirectory = new TsmReference.TLabel();
            this.tableLayoutPanelRtpmPath = new System.Windows.Forms.TableLayoutPanel();
            this.txtRtpmResultDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowseRtpmResultDirectory = new System.Windows.Forms.Button();
            this.lblRtpmResultDirectoryHint = new System.Windows.Forms.Label();
            this.ctrEdgePcIp = new TsmReference.UI.IPAddressControl();
            this.lblEqpId = new TsmReference.TLabel();
            this.txtEqpIdValue = new System.Windows.Forms.TextBox();
            this.numTimeoutCount = new TsmReference.NumberBox();
            this.lblTimeoutCount = new TsmReference.TLabel();
            this.lblPcbReportMode = new TsmReference.TLabel();
            this.cmbPcbReportMode = new System.Windows.Forms.ComboBox();
            this.chkRequirePcbLoadConfirm = new System.Windows.Forms.CheckBox();
            this.chkRequireRecipeVerification = new System.Windows.Forms.CheckBox();
            this.chkEnableTraceDataReadyEvent = new System.Windows.Forms.CheckBox();
            this.chkEnableRestrictedStartCommand = new System.Windows.Forms.CheckBox();
            this.chkEnableRestrictedControlModeCommand = new System.Windows.Forms.CheckBox();
            this.btnDownAlarmPolicy = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanelRtpmPath.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            //
            // tableLayoutPanel5
            //
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.numLinkTestInterval, 1, 11);
            this.tableLayoutPanel5.Controls.Add(this.tLabel12, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.numRetryCount, 1, 10);
            this.tableLayoutPanel5.Controls.Add(this.numT8, 1, 9);
            this.tableLayoutPanel5.Controls.Add(this.numT7, 1, 8);
            this.tableLayoutPanel5.Controls.Add(this.numT6, 1, 7);
            this.tableLayoutPanel5.Controls.Add(this.numT5, 1, 6);
            this.tableLayoutPanel5.Controls.Add(this.numT3, 1, 5);
            this.tableLayoutPanel5.Controls.Add(this.tLabel11, 0, 11);
            this.tableLayoutPanel5.Controls.Add(this.tLabel10, 0, 10);
            this.tableLayoutPanel5.Controls.Add(this.tLabel9, 0, 9);
            this.tableLayoutPanel5.Controls.Add(this.tLabel8, 0, 8);
            this.tableLayoutPanel5.Controls.Add(this.tLabel7, 0, 7);
            this.tableLayoutPanel5.Controls.Add(this.tLabel6, 0, 6);
            this.tableLayoutPanel5.Controls.Add(this.tLabel5, 0, 5);
            this.tableLayoutPanel5.Controls.Add(this.tLabel1, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.tLabel13, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.tLabel14, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.tLabel15, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.numDeviceId, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.txtIP, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.numPort, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.txtModelName, 1, 4);
            this.tableLayoutPanel5.Controls.Add(this.cmbCommType, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.chkApplyHsmsConnectionSettings, 0, 13);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(6);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 14;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(415, 497);
            this.tableLayoutPanel5.TabIndex = 7;
            //
            // numLinkTestInterval
            //
            this.numLinkTestInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numLinkTestInterval.Decimal = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numLinkTestInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numLinkTestInterval.Double = 60D;
            this.numLinkTestInterval.Float = 60F;
            this.numLinkTestInterval.Int = 60;
            this.numLinkTestInterval.IsInt = true;
            this.numLinkTestInterval.IsPositive = true;
            this.numLinkTestInterval.Location = new System.Drawing.Point(210, 352);
            this.numLinkTestInterval.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numLinkTestInterval.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numLinkTestInterval.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numLinkTestInterval.Name = "numLinkTestInterval";
            this.numLinkTestInterval.Size = new System.Drawing.Size(202, 25);
            this.numLinkTestInterval.TabIndex = 8;
            this.numLinkTestInterval.Text = "60";
            //
            // tLabel12
            //
            this.tLabel12.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel12.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel12.ForeColor = System.Drawing.Color.Black;
            this.tLabel12.Location = new System.Drawing.Point(3, 4);
            this.tLabel12.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel12.Name = "tLabel12";
            this.tLabel12.Size = new System.Drawing.Size(201, 21);
            this.tLabel12.TabIndex = 6;
            this.tLabel12.Text = "Communication Type";
            this.tLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numRetryCount
            //
            this.numRetryCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numRetryCount.Decimal = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numRetryCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numRetryCount.Double = 3D;
            this.numRetryCount.Float = 3F;
            this.numRetryCount.Int = 3;
            this.numRetryCount.IsInt = true;
            this.numRetryCount.IsPositive = true;
            this.numRetryCount.Location = new System.Drawing.Point(210, 323);
            this.numRetryCount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numRetryCount.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numRetryCount.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numRetryCount.Name = "numRetryCount";
            this.numRetryCount.Size = new System.Drawing.Size(202, 25);
            this.numRetryCount.TabIndex = 8;
            this.numRetryCount.Text = "3";
            //
            // numT8
            //
            this.numT8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numT8.Decimal = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numT8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numT8.Double = 5D;
            this.numT8.Float = 5F;
            this.numT8.Int = 5;
            this.numT8.IsInt = true;
            this.numT8.IsPositive = true;
            this.numT8.Location = new System.Drawing.Point(210, 294);
            this.numT8.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numT8.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numT8.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numT8.Name = "numT8";
            this.numT8.Size = new System.Drawing.Size(202, 25);
            this.numT8.TabIndex = 8;
            this.numT8.Text = "5";
            //
            // numT7
            //
            this.numT7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numT7.Decimal = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numT7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numT7.Double = 10D;
            this.numT7.Float = 10F;
            this.numT7.Int = 10;
            this.numT7.IsInt = true;
            this.numT7.IsPositive = true;
            this.numT7.Location = new System.Drawing.Point(210, 265);
            this.numT7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numT7.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numT7.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numT7.Name = "numT7";
            this.numT7.Size = new System.Drawing.Size(202, 25);
            this.numT7.TabIndex = 8;
            this.numT7.Text = "10";
            //
            // numT6
            //
            this.numT6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numT6.Decimal = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numT6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numT6.Double = 5D;
            this.numT6.Float = 5F;
            this.numT6.Int = 5;
            this.numT6.IsInt = true;
            this.numT6.IsPositive = true;
            this.numT6.Location = new System.Drawing.Point(210, 236);
            this.numT6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numT6.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numT6.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numT6.Name = "numT6";
            this.numT6.Size = new System.Drawing.Size(202, 25);
            this.numT6.TabIndex = 8;
            this.numT6.Text = "5";
            //
            // numT5
            //
            this.numT5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numT5.Decimal = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numT5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numT5.Double = 10D;
            this.numT5.Float = 10F;
            this.numT5.Int = 10;
            this.numT5.IsInt = true;
            this.numT5.IsPositive = true;
            this.numT5.Location = new System.Drawing.Point(210, 207);
            this.numT5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numT5.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numT5.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numT5.Name = "numT5";
            this.numT5.Size = new System.Drawing.Size(202, 25);
            this.numT5.TabIndex = 8;
            this.numT5.Text = "10";
            //
            // numT3
            //
            this.numT3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numT3.Decimal = new decimal(new int[] {
            45,
            0,
            0,
            0});
            this.numT3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numT3.Double = 45D;
            this.numT3.Float = 45F;
            this.numT3.Int = 45;
            this.numT3.IsInt = true;
            this.numT3.IsPositive = true;
            this.numT3.Location = new System.Drawing.Point(210, 178);
            this.numT3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.numT3.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numT3.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numT3.Name = "numT3";
            this.numT3.Size = new System.Drawing.Size(202, 25);
            this.numT3.TabIndex = 8;
            this.numT3.Text = "45";
            //
            // tLabel11
            //
            this.tLabel11.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel11.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel11.ForeColor = System.Drawing.Color.Black;
            this.tLabel11.Location = new System.Drawing.Point(3, 352);
            this.tLabel11.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel11.Name = "tLabel11";
            this.tLabel11.Size = new System.Drawing.Size(201, 21);
            this.tLabel11.TabIndex = 6;
            this.tLabel11.Text = "Link Test Interval";
            this.tLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel10
            //
            this.tLabel10.AutoSize = true;
            this.tLabel10.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel10.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel10.ForeColor = System.Drawing.Color.Black;
            this.tLabel10.Location = new System.Drawing.Point(3, 323);
            this.tLabel10.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel10.Name = "tLabel10";
            this.tLabel10.Size = new System.Drawing.Size(201, 21);
            this.tLabel10.TabIndex = 5;
            this.tLabel10.Text = "Retry Count";
            this.tLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel9
            //
            this.tLabel9.AutoSize = true;
            this.tLabel9.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel9.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel9.ForeColor = System.Drawing.Color.Black;
            this.tLabel9.Location = new System.Drawing.Point(3, 294);
            this.tLabel9.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel9.Name = "tLabel9";
            this.tLabel9.Size = new System.Drawing.Size(201, 21);
            this.tLabel9.TabIndex = 4;
            this.tLabel9.Text = "T8";
            this.tLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel8
            //
            this.tLabel8.AutoSize = true;
            this.tLabel8.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel8.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel8.ForeColor = System.Drawing.Color.Black;
            this.tLabel8.Location = new System.Drawing.Point(3, 265);
            this.tLabel8.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel8.Name = "tLabel8";
            this.tLabel8.Size = new System.Drawing.Size(201, 21);
            this.tLabel8.TabIndex = 3;
            this.tLabel8.Text = "T7";
            this.tLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel7
            //
            this.tLabel7.AutoSize = true;
            this.tLabel7.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel7.ForeColor = System.Drawing.Color.Black;
            this.tLabel7.Location = new System.Drawing.Point(3, 236);
            this.tLabel7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel7.Name = "tLabel7";
            this.tLabel7.Size = new System.Drawing.Size(201, 21);
            this.tLabel7.TabIndex = 2;
            this.tLabel7.Text = "T6";
            this.tLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel6
            //
            this.tLabel6.AutoSize = true;
            this.tLabel6.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel6.ForeColor = System.Drawing.Color.Black;
            this.tLabel6.Location = new System.Drawing.Point(3, 207);
            this.tLabel6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel6.Name = "tLabel6";
            this.tLabel6.Size = new System.Drawing.Size(201, 21);
            this.tLabel6.TabIndex = 1;
            this.tLabel6.Text = "T5";
            this.tLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel5
            //
            this.tLabel5.AutoSize = true;
            this.tLabel5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel5.ForeColor = System.Drawing.Color.Black;
            this.tLabel5.Location = new System.Drawing.Point(3, 178);
            this.tLabel5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel5.Name = "tLabel5";
            this.tLabel5.Size = new System.Drawing.Size(201, 21);
            this.tLabel5.TabIndex = 0;
            this.tLabel5.Text = "T3";
            this.tLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // tLabel1
            //
            this.tLabel1.AutoSize = true;
            this.tLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel1.ForeColor = System.Drawing.Color.Black;
            this.tLabel1.Location = new System.Drawing.Point(3, 120);
            this.tLabel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel1.Name = "tLabel1";
            this.tLabel1.Size = new System.Drawing.Size(201, 21);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "Model Name";
            this.tLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel13
            //
            this.tLabel13.AutoSize = true;
            this.tLabel13.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel13.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel13.ForeColor = System.Drawing.Color.Black;
            this.tLabel13.Location = new System.Drawing.Point(3, 32);
            this.tLabel13.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel13.Name = "tLabel13";
            this.tLabel13.Size = new System.Drawing.Size(201, 23);
            this.tLabel13.TabIndex = 0;
            this.tLabel13.Text = "Device ID";
            this.tLabel13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel14
            //
            this.tLabel14.AutoSize = true;
            this.tLabel14.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel14.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel14.ForeColor = System.Drawing.Color.Black;
            this.tLabel14.Location = new System.Drawing.Point(3, 61);
            this.tLabel14.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel14.Name = "tLabel14";
            this.tLabel14.Size = new System.Drawing.Size(201, 23);
            this.tLabel14.TabIndex = 1;
            this.tLabel14.Text = "HSMS IP";
            this.tLabel14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel15
            //
            this.tLabel15.AutoSize = true;
            this.tLabel15.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel15.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel15.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel15.ForeColor = System.Drawing.Color.Black;
            this.tLabel15.Location = new System.Drawing.Point(3, 90);
            this.tLabel15.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel15.Name = "tLabel15";
            this.tLabel15.Size = new System.Drawing.Size(201, 23);
            this.tLabel15.TabIndex = 1;
            this.tLabel15.Text = "HSMS Port";
            this.tLabel15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numDeviceId
            //
            this.numDeviceId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numDeviceId.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numDeviceId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numDeviceId.Double = 0D;
            this.numDeviceId.Float = 0F;
            this.numDeviceId.Int = 0;
            this.numDeviceId.IsInt = true;
            this.numDeviceId.IsPositive = true;
            this.numDeviceId.Location = new System.Drawing.Point(210, 32);
            this.numDeviceId.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numDeviceId.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numDeviceId.Name = "numDeviceId";
            this.numDeviceId.Size = new System.Drawing.Size(202, 25);
            this.numDeviceId.TabIndex = 2;
            this.numDeviceId.Text = "0";
            //
            // txtIP
            //
            this.txtIP.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.txtIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIP.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtIP.IPAddress = "127.0.0.1";
            this.txtIP.Location = new System.Drawing.Point(210, 61);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(202, 23);
            this.txtIP.TabIndex = 3;
            //
            // numPort
            //
            this.numPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPort.Decimal = new decimal(new int[] {
            7000,
            0,
            0,
            0});
            this.numPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPort.Double = 7000D;
            this.numPort.Float = 7000F;
            this.numPort.Int = 7000;
            this.numPort.IsInt = true;
            this.numPort.IsPositive = true;
            this.numPort.Location = new System.Drawing.Point(210, 90);
            this.numPort.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(202, 25);
            this.numPort.TabIndex = 4;
            this.numPort.Text = "7000";
            //
            // txtModelName
            //
            this.txtModelName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModelName.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtModelName.DecimalPlace = 0;
            this.txtModelName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtModelName.Double = 0D;
            this.txtModelName.Float = 0F;
            this.txtModelName.ID = 0;
            this.txtModelName.Int = 0;
            this.txtModelName.IsNumber = false;
            this.txtModelName.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtModelName.Location = new System.Drawing.Point(210, 119);
            this.txtModelName.Name = "txtModelName";
            this.txtModelName.Size = new System.Drawing.Size(202, 25);
            this.txtModelName.TabIndex = 5;
            this.txtModelName.Text = "Reflow";
            this.txtModelName.ToolTipDescription = "Description";
            this.txtModelName.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtModelName.Unit = null;
            // cmbCommType
            //
            this.cmbCommType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbCommType.FormattingEnabled = true;
            this.cmbCommType.Items.AddRange(new object[] {
            "Active",
            "Passive"});
            this.cmbCommType.Location = new System.Drawing.Point(210, 3);
            this.cmbCommType.Name = "cmbCommType";
            this.cmbCommType.Size = new System.Drawing.Size(202, 25);
            this.cmbCommType.TabIndex = 9;
            //
            // chkApplyHsmsConnectionSettings
            //
            this.tableLayoutPanel5.SetColumnSpan(this.chkApplyHsmsConnectionSettings, 2);
            this.chkApplyHsmsConnectionSettings.Checked = true;
            this.chkApplyHsmsConnectionSettings.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkApplyHsmsConnectionSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkApplyHsmsConnectionSettings.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkApplyHsmsConnectionSettings.Location = new System.Drawing.Point(3, 409);
            this.chkApplyHsmsConnectionSettings.Name = "chkApplyHsmsConnectionSettings";
            this.chkApplyHsmsConnectionSettings.Size = new System.Drawing.Size(409, 24);
            this.chkApplyHsmsConnectionSettings.TabIndex = 11;
            this.chkApplyHsmsConnectionSettings.Text = "Apply HSMS settings";
            this.chkApplyHsmsConnectionSettings.UseVisualStyleBackColor = true;
            this.chkApplyHsmsConnectionSettings.Visible = false;
            //
            // tLabel4
            //
            this.tLabel4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel4.ForeColor = System.Drawing.Color.Black;
            this.tLabel4.Location = new System.Drawing.Point(3, 381);
            this.tLabel4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel4.Name = "tLabel4";
            this.tLabel4.Size = new System.Drawing.Size(201, 21);
            this.tLabel4.TabIndex = 6;
            this.tLabel4.Text = "Time Format";
            this.tLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cmbTimeFormat
            //
            this.cmbTimeFormat.FormattingEnabled = true;
            this.cmbTimeFormat.Items.AddRange(new object[] {
            "12 : yyMMddHHmmss",
            "16 : yyyyMMddHHmmssff"});
            this.cmbTimeFormat.Location = new System.Drawing.Point(210, 380);
            this.cmbTimeFormat.Name = "cmbTimeFormat";
            this.cmbTimeFormat.Size = new System.Drawing.Size(202, 25);
            this.cmbTimeFormat.TabIndex = 10;
            //
            // btnOK
            //
            this.btnOK.BackColor = System.Drawing.Color.DarkGreen;
            this.btnOK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOK.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(3, 3);
            this.btnOK.Margin = new System.Windows.Forms.Padding(0);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(421, 45);
            this.btnOK.TabIndex = 10;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // btnCancel
            //
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel.Location = new System.Drawing.Point(430, 3);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(0);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(421, 45);
            this.btnCancel.TabIndex = 10;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // tableLayoutPanel1
            //
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.btnOK, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCancel, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 548);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(854, 51);
            this.tableLayoutPanel1.TabIndex = 11;
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.tableLayoutPanel3);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(421, 521);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DKT Monitoring";
            //
            // tableLayoutPanel3
            //
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.lblPeriodicReportInterval, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.numPeriodicReportInterval, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblRtpmResultDirectory, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanelRtpmPath, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.lblRtpmResultDirectoryHint, 0, 2);
            this.tableLayoutPanel3.SetColumnSpan(this.lblRtpmResultDirectoryHint, 2);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 12;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(415, 497);
            this.tableLayoutPanel3.TabIndex = 0;
            //
            // chkUseExternalBarcodeInterface
            //
            this.tableLayoutPanel3.SetColumnSpan(this.chkUseExternalBarcodeInterface, 2);
            this.chkUseExternalBarcodeInterface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseExternalBarcodeInterface.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkUseExternalBarcodeInterface.Location = new System.Drawing.Point(3, 3);
            this.chkUseExternalBarcodeInterface.Name = "chkUseExternalBarcodeInterface";
            this.chkUseExternalBarcodeInterface.Size = new System.Drawing.Size(409, 24);
            this.chkUseExternalBarcodeInterface.TabIndex = 14;
            this.chkUseExternalBarcodeInterface.Text = "Use legacy external barcode interface";
            this.chkUseExternalBarcodeInterface.UseVisualStyleBackColor = true;
            //
            // lblPeriodicReportInterval
            //
            this.lblPeriodicReportInterval.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblPeriodicReportInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPeriodicReportInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPeriodicReportInterval.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblPeriodicReportInterval.ForeColor = System.Drawing.Color.Black;
            this.lblPeriodicReportInterval.Location = new System.Drawing.Point(3, 4);
            this.lblPeriodicReportInterval.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lblPeriodicReportInterval.Name = "lblPeriodicReportInterval";
            this.lblPeriodicReportInterval.Size = new System.Drawing.Size(201, 22);
            this.lblPeriodicReportInterval.TabIndex = 6;
            this.lblPeriodicReportInterval.Text = "Periodic Report Interval (min)";
            this.lblPeriodicReportInterval.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tLabel16
            //
            this.tLabel16.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel16.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel16.ForeColor = System.Drawing.Color.Black;
            this.tLabel16.Location = new System.Drawing.Point(3, 34);
            this.tLabel16.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel16.Name = "tLabel16";
            this.tLabel16.Size = new System.Drawing.Size(201, 22);
            this.tLabel16.TabIndex = 6;
            this.tLabel16.Text = "Legacy Barcode I/F IP";
            this.tLabel16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numPeriodicReportInterval
            //
            this.numPeriodicReportInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPeriodicReportInterval.Decimal = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPeriodicReportInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPeriodicReportInterval.Double = 1D;
            this.numPeriodicReportInterval.Float = 1F;
            this.numPeriodicReportInterval.Int = 1;
            this.numPeriodicReportInterval.IsInt = true;
            this.numPeriodicReportInterval.IsPositive = true;
            this.numPeriodicReportInterval.Location = new System.Drawing.Point(210, 3);
            this.numPeriodicReportInterval.Max = new decimal(new int[] {
            1440,
            0,
            0,
            0});
            this.numPeriodicReportInterval.Min = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPeriodicReportInterval.Name = "numPeriodicReportInterval";
            this.numPeriodicReportInterval.Size = new System.Drawing.Size(202, 25);
            this.numPeriodicReportInterval.TabIndex = 8;
            this.numPeriodicReportInterval.Text = "1";
            //
            // lblRtpmResultDirectory
            //
            this.lblRtpmResultDirectory.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblRtpmResultDirectory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRtpmResultDirectory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRtpmResultDirectory.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblRtpmResultDirectory.ForeColor = System.Drawing.Color.Black;
            this.lblRtpmResultDirectory.Location = new System.Drawing.Point(3, 34);
            this.lblRtpmResultDirectory.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lblRtpmResultDirectory.Name = "lblRtpmResultDirectory";
            this.lblRtpmResultDirectory.Size = new System.Drawing.Size(201, 22);
            this.lblRtpmResultDirectory.TabIndex = 21;
            this.lblRtpmResultDirectory.Text = "RTPM Result Folder";
            this.lblRtpmResultDirectory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tableLayoutPanelRtpmPath
            //
            this.tableLayoutPanelRtpmPath.ColumnCount = 2;
            this.tableLayoutPanelRtpmPath.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelRtpmPath.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.tableLayoutPanelRtpmPath.Controls.Add(this.txtRtpmResultDirectory, 0, 0);
            this.tableLayoutPanelRtpmPath.Controls.Add(this.btnBrowseRtpmResultDirectory, 1, 0);
            this.tableLayoutPanelRtpmPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelRtpmPath.Location = new System.Drawing.Point(207, 30);
            this.tableLayoutPanelRtpmPath.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanelRtpmPath.Name = "tableLayoutPanelRtpmPath";
            this.tableLayoutPanelRtpmPath.RowCount = 1;
            this.tableLayoutPanelRtpmPath.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelRtpmPath.Size = new System.Drawing.Size(208, 30);
            this.tableLayoutPanelRtpmPath.TabIndex = 22;
            //
            // txtRtpmResultDirectory
            //
            this.txtRtpmResultDirectory.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRtpmResultDirectory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRtpmResultDirectory.Location = new System.Drawing.Point(3, 3);
            this.txtRtpmResultDirectory.Margin = new System.Windows.Forms.Padding(3, 3, 0, 3);
            this.txtRtpmResultDirectory.Name = "txtRtpmResultDirectory";
            this.txtRtpmResultDirectory.Size = new System.Drawing.Size(173, 25);
            this.txtRtpmResultDirectory.TabIndex = 0;
            //
            // btnBrowseRtpmResultDirectory
            //
            this.btnBrowseRtpmResultDirectory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBrowseRtpmResultDirectory.Location = new System.Drawing.Point(179, 3);
            this.btnBrowseRtpmResultDirectory.Name = "btnBrowseRtpmResultDirectory";
            this.btnBrowseRtpmResultDirectory.Size = new System.Drawing.Size(26, 24);
            this.btnBrowseRtpmResultDirectory.TabIndex = 1;
            this.btnBrowseRtpmResultDirectory.Text = "...";
            this.btnBrowseRtpmResultDirectory.UseVisualStyleBackColor = true;
            this.btnBrowseRtpmResultDirectory.Click += new System.EventHandler(this.btnBrowseRtpmResultDirectory_Click);
            //
            // lblRtpmResultDirectoryHint
            //
            this.lblRtpmResultDirectoryHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRtpmResultDirectoryHint.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblRtpmResultDirectoryHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblRtpmResultDirectoryHint.Location = new System.Drawing.Point(3, 60);
            this.lblRtpmResultDirectoryHint.Name = "lblRtpmResultDirectoryHint";
            this.lblRtpmResultDirectoryHint.Size = new System.Drawing.Size(409, 30);
            this.lblRtpmResultDirectoryHint.TabIndex = 23;
            this.lblRtpmResultDirectoryHint.Text = "Reads existing RTPM results only.";
            this.lblRtpmResultDirectoryHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // ctrEdgePcIp
            //
            this.ctrEdgePcIp.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ctrEdgePcIp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ctrEdgePcIp.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ctrEdgePcIp.IPAddress = "255.255.255.255";
            this.ctrEdgePcIp.Location = new System.Drawing.Point(210, 33);
            this.ctrEdgePcIp.Name = "ctrEdgePcIp";
            this.ctrEdgePcIp.Size = new System.Drawing.Size(202, 24);
            this.ctrEdgePcIp.TabIndex = 9;
            //
            // lblEqpId
            //
            this.lblEqpId.AutoSize = true;
            this.lblEqpId.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblEqpId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEqpId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEqpId.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblEqpId.ForeColor = System.Drawing.Color.Black;
            this.lblEqpId.Location = new System.Drawing.Point(3, 93);
            this.lblEqpId.Margin = new System.Windows.Forms.Padding(3);
            this.lblEqpId.Name = "lblEqpId";
            this.lblEqpId.Size = new System.Drawing.Size(201, 24);
            this.lblEqpId.TabIndex = 10;
            this.lblEqpId.Text = "EQP ID";
            this.lblEqpId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtEqpIdValue
            //
            this.txtEqpIdValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEqpIdValue.Location = new System.Drawing.Point(210, 93);
            this.txtEqpIdValue.Name = "txtEqpIdValue";
            this.txtEqpIdValue.Size = new System.Drawing.Size(202, 25);
            this.txtEqpIdValue.TabIndex = 11;
            this.txtEqpIdValue.Text = "Reflow";
            //
            // numTimeoutCount
            //
            this.numTimeoutCount.Decimal = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numTimeoutCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numTimeoutCount.Double = 5D;
            this.numTimeoutCount.Float = 5F;
            this.numTimeoutCount.Int = 5;
            this.numTimeoutCount.IsInt = true;
            this.numTimeoutCount.IsPositive = true;
            this.numTimeoutCount.Location = new System.Drawing.Point(210, 123);
            this.numTimeoutCount.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numTimeoutCount.Min = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numTimeoutCount.Name = "numTimeoutCount";
            this.numTimeoutCount.Size = new System.Drawing.Size(202, 25);
            this.numTimeoutCount.TabIndex = 12;
            this.numTimeoutCount.Text = "5";
            //
            // lblTimeoutCount
            //
            this.lblTimeoutCount.AutoSize = true;
            this.lblTimeoutCount.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblTimeoutCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTimeoutCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTimeoutCount.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblTimeoutCount.ForeColor = System.Drawing.Color.Black;
            this.lblTimeoutCount.Location = new System.Drawing.Point(3, 123);
            this.lblTimeoutCount.Margin = new System.Windows.Forms.Padding(3);
            this.lblTimeoutCount.Name = "lblTimeoutCount";
            this.lblTimeoutCount.Size = new System.Drawing.Size(201, 24);
            this.lblTimeoutCount.TabIndex = 13;
            this.lblTimeoutCount.Text = "Legacy barcode retry count";
            this.lblTimeoutCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPcbReportMode
            //
            this.lblPcbReportMode.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblPcbReportMode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPcbReportMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPcbReportMode.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblPcbReportMode.ForeColor = System.Drawing.Color.Black;
            this.lblPcbReportMode.Location = new System.Drawing.Point(3, 153);
            this.lblPcbReportMode.Margin = new System.Windows.Forms.Padding(3);
            this.lblPcbReportMode.Name = "lblPcbReportMode";
            this.lblPcbReportMode.Size = new System.Drawing.Size(201, 24);
            this.lblPcbReportMode.TabIndex = 14;
            this.lblPcbReportMode.Text = "PCB report mode";
            this.lblPcbReportMode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cmbPcbReportMode
            //
            this.cmbPcbReportMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbPcbReportMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPcbReportMode.FormattingEnabled = true;
            this.cmbPcbReportMode.Location = new System.Drawing.Point(210, 153);
            this.cmbPcbReportMode.Name = "cmbPcbReportMode";
            this.cmbPcbReportMode.Size = new System.Drawing.Size(202, 25);
            this.cmbPcbReportMode.TabIndex = 15;
            //
            // chkRequirePcbLoadConfirm
            //
            this.tableLayoutPanel3.SetColumnSpan(this.chkRequirePcbLoadConfirm, 2);
            this.chkRequirePcbLoadConfirm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkRequirePcbLoadConfirm.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkRequirePcbLoadConfirm.Location = new System.Drawing.Point(3, 183);
            this.chkRequirePcbLoadConfirm.Name = "chkRequirePcbLoadConfirm";
            this.chkRequirePcbLoadConfirm.Size = new System.Drawing.Size(409, 24);
            this.chkRequirePcbLoadConfirm.TabIndex = 15;
            this.chkRequirePcbLoadConfirm.Text = "Require MES PCB load confirm";
            this.chkRequirePcbLoadConfirm.UseVisualStyleBackColor = true;
            //
            // chkRequireRecipeVerification
            //
            this.tableLayoutPanel3.SetColumnSpan(this.chkRequireRecipeVerification, 2);
            this.chkRequireRecipeVerification.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkRequireRecipeVerification.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkRequireRecipeVerification.Location = new System.Drawing.Point(3, 213);
            this.chkRequireRecipeVerification.Name = "chkRequireRecipeVerification";
            this.chkRequireRecipeVerification.Size = new System.Drawing.Size(409, 24);
            this.chkRequireRecipeVerification.TabIndex = 16;
            this.chkRequireRecipeVerification.Text = "Require recipe verification";
            this.chkRequireRecipeVerification.UseVisualStyleBackColor = true;
            //
            // chkEnableTraceDataReadyEvent
            //
            this.tableLayoutPanel3.SetColumnSpan(this.chkEnableTraceDataReadyEvent, 2);
            this.chkEnableTraceDataReadyEvent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkEnableTraceDataReadyEvent.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkEnableTraceDataReadyEvent.Location = new System.Drawing.Point(3, 243);
            this.chkEnableTraceDataReadyEvent.Name = "chkEnableTraceDataReadyEvent";
            this.chkEnableTraceDataReadyEvent.Size = new System.Drawing.Size(409, 24);
            this.chkEnableTraceDataReadyEvent.TabIndex = 17;
            this.chkEnableTraceDataReadyEvent.Text = "Auto send TRACE_DATA_READY on PCB out";
            this.chkEnableTraceDataReadyEvent.UseVisualStyleBackColor = true;
            //
            // chkEnableRestrictedStartCommand
            //
            this.tableLayoutPanel3.SetColumnSpan(this.chkEnableRestrictedStartCommand, 2);
            this.chkEnableRestrictedStartCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkEnableRestrictedStartCommand.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkEnableRestrictedStartCommand.Location = new System.Drawing.Point(3, 273);
            this.chkEnableRestrictedStartCommand.Name = "chkEnableRestrictedStartCommand";
            this.chkEnableRestrictedStartCommand.Size = new System.Drawing.Size(409, 24);
            this.chkEnableRestrictedStartCommand.TabIndex = 18;
            this.chkEnableRestrictedStartCommand.Text = "Enable START / AUTOSTOP remote commands";
            this.chkEnableRestrictedStartCommand.UseVisualStyleBackColor = true;
            //
            // chkEnableRestrictedControlModeCommand
            //
            this.tableLayoutPanel3.SetColumnSpan(this.chkEnableRestrictedControlModeCommand, 2);
            this.chkEnableRestrictedControlModeCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkEnableRestrictedControlModeCommand.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkEnableRestrictedControlModeCommand.Location = new System.Drawing.Point(3, 303);
            this.chkEnableRestrictedControlModeCommand.Name = "chkEnableRestrictedControlModeCommand";
            this.chkEnableRestrictedControlModeCommand.Size = new System.Drawing.Size(409, 24);
            this.chkEnableRestrictedControlModeCommand.TabIndex = 19;
            this.chkEnableRestrictedControlModeCommand.Text = "Enable CONTROL_MODE remote command";
            this.chkEnableRestrictedControlModeCommand.UseVisualStyleBackColor = true;
            //
            // btnDownAlarmPolicy
            //
            this.tableLayoutPanel3.SetColumnSpan(this.btnDownAlarmPolicy, 2);
            this.btnDownAlarmPolicy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDownAlarmPolicy.Location = new System.Drawing.Point(3, 333);
            this.btnDownAlarmPolicy.Name = "btnDownAlarmPolicy";
            this.btnDownAlarmPolicy.Size = new System.Drawing.Size(409, 32);
            this.btnDownAlarmPolicy.TabIndex = 20;
            this.btnDownAlarmPolicy.Text = "Equipment DOWN alarms...";
            this.btnDownAlarmPolicy.UseVisualStyleBackColor = true;
            this.btnDownAlarmPolicy.Visible = false;
            this.btnDownAlarmPolicy.Click += new System.EventHandler(this.btnDownAlarmPolicy_Click);
            // groupBox2
            //
            this.groupBox2.Controls.Add(this.tableLayoutPanel5);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Location = new System.Drawing.Point(430, 3);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(0);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(421, 521);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "SECS/GEM HSMS Connection";
            //
            // tableLayoutPanel2
            //
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.groupBox2, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(854, 527);
            this.tableLayoutPanel2.TabIndex = 13;
            //
            // SettingsDialog
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(884, 614);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "SettingsDialog";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.ShowIcon = false;
            this.Text = "Settings";
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanelRtpmPath.ResumeLayout(false);
            this.tableLayoutPanelRtpmPath.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private TsmReference.NumberBox numLinkTestInterval;
        private TsmReference.NumberBox numRetryCount;
        private TsmReference.NumberBox numT8;
        private TsmReference.NumberBox numT7;
        private TsmReference.NumberBox numT6;
        private TsmReference.NumberBox numT5;
        private TsmReference.NumberBox numT3;
        private TsmReference.TLabel tLabel11;
        private TsmReference.TLabel tLabel10;
        private TsmReference.TLabel tLabel9;
        private TsmReference.TLabel tLabel8;
        private TsmReference.TLabel tLabel7;
        private TsmReference.TLabel tLabel6;
        private TsmReference.TLabel tLabel5;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel13;
        private TsmReference.TLabel tLabel14;
        private TsmReference.TLabel tLabel15;
        private TsmReference.NumberBox numDeviceId;
        private TsmReference.UI.IPAddressControl txtIP;
        private TsmReference.NumberBox numPort;
        private TsmReference.TTextBox txtModelName;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private TsmReference.TLabel tLabel12;
        private System.Windows.Forms.ComboBox cmbCommType;
        private System.Windows.Forms.CheckBox chkApplyHsmsConnectionSettings;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private TsmReference.TLabel lblPeriodicReportInterval;
        private TsmReference.TLabel tLabel16;
        private System.Windows.Forms.CheckBox chkUseExternalBarcodeInterface;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.NumberBox numPeriodicReportInterval;
        private TsmReference.TLabel lblRtpmResultDirectory;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelRtpmPath;
        private System.Windows.Forms.TextBox txtRtpmResultDirectory;
        private System.Windows.Forms.Button btnBrowseRtpmResultDirectory;
        private System.Windows.Forms.Label lblRtpmResultDirectoryHint;
        private TsmReference.UI.IPAddressControl ctrEdgePcIp;
        private TsmReference.TLabel tLabel4;
        private System.Windows.Forms.ComboBox cmbTimeFormat;
        private TsmReference.TLabel lblEqpId;
        private System.Windows.Forms.TextBox txtEqpIdValue;
        private TsmReference.NumberBox numTimeoutCount;
        private TsmReference.TLabel lblTimeoutCount;
        private TsmReference.TLabel lblPcbReportMode;
        private System.Windows.Forms.ComboBox cmbPcbReportMode;
        private System.Windows.Forms.CheckBox chkRequirePcbLoadConfirm;
        private System.Windows.Forms.CheckBox chkRequireRecipeVerification;
        private System.Windows.Forms.CheckBox chkEnableTraceDataReadyEvent;
        private System.Windows.Forms.CheckBox chkEnableRestrictedStartCommand;
        private System.Windows.Forms.CheckBox chkEnableRestrictedControlModeCommand;
        private System.Windows.Forms.Button btnDownAlarmPolicy;
    }
}
