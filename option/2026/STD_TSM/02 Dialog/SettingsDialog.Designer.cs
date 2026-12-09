namespace STD_TSM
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.chkUseSaveInputLog = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.txtIP2 = new System.Windows.Forms.TextBox();
            this.numPort2 = new System.Windows.Forms.NumericUpDown();
            this.numScanInterval2 = new System.Windows.Forms.NumericUpDown();
            this.chkUseAutoJobchange = new System.Windows.Forms.CheckBox();
            this.chkUseAutoPcbInputControl = new System.Windows.Forms.CheckBox();
            this.chkUseBarcodeScanner = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.txtIP1 = new System.Windows.Forms.TextBox();
            this.numPort1 = new System.Windows.Forms.NumericUpDown();
            this.numScanInterval1 = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.numProductExitTimeout = new System.Windows.Forms.NumericUpDown();
            this.tLabel7 = new TsmReference.TLabel();
            this.lblBarcodeDigitNumber = new TsmReference.TLabel();
            this.txtBarcodeDigitNumber = new TsmReference.TTextBox();
            this.tLabel4 = new TsmReference.TLabel();
            this.tLabel5 = new TsmReference.TLabel();
            this.tLabel6 = new TsmReference.TLabel();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.tLabel3 = new TsmReference.TLabel();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScanInterval2)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScanInterval1)).BeginInit();
            this.tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numProductExitTimeout)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 99.99999F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(382, 452);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 184F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnOK, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCancel, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 393);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(376, 56);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.DarkGreen;
            this.btnOK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOK.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(187, 3);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(90, 50);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkRed;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(283, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 50);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tableLayoutPanel5);
            this.panel1.Controls.Add(this.tableLayoutPanel4);
            this.panel1.Controls.Add(this.chkUseSaveInputLog);
            this.panel1.Controls.Add(this.groupBox4);
            this.panel1.Controls.Add(this.chkUseAutoJobchange);
            this.panel1.Controls.Add(this.chkUseAutoPcbInputControl);
            this.panel1.Controls.Add(this.chkUseBarcodeScanner);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(376, 384);
            this.panel1.TabIndex = 1;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.lblBarcodeDigitNumber, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.txtBarcodeDigitNumber, 1, 0);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(9, 253);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(356, 25);
            this.tableLayoutPanel4.TabIndex = 5;
            // 
            // chkUseSaveInputLog
            // 
            this.chkUseSaveInputLog.AutoSize = true;
            this.chkUseSaveInputLog.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkUseSaveInputLog.Location = new System.Drawing.Point(9, 361);
            this.chkUseSaveInputLog.Name = "chkUseSaveInputLog";
            this.chkUseSaveInputLog.Size = new System.Drawing.Size(166, 16);
            this.chkUseSaveInputLog.TabIndex = 4;
            this.chkUseSaveInputLog.Text = "Use [Save Input Log]";
            this.chkUseSaveInputLog.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.tableLayoutPanel6);
            this.groupBox4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox4.Location = new System.Drawing.Point(9, 143);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(5);
            this.groupBox4.Size = new System.Drawing.Size(356, 105);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "[Barcode Scanner #2] Settings";
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 2;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Controls.Add(this.tLabel4, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.tLabel5, 0, 1);
            this.tableLayoutPanel6.Controls.Add(this.tLabel6, 0, 2);
            this.tableLayoutPanel6.Controls.Add(this.txtIP2, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.numPort2, 1, 1);
            this.tableLayoutPanel6.Controls.Add(this.numScanInterval2, 1, 2);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(5, 19);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 3;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(346, 81);
            this.tableLayoutPanel6.TabIndex = 0;
            // 
            // txtIP2
            // 
            this.txtIP2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIP2.Location = new System.Drawing.Point(176, 3);
            this.txtIP2.Name = "txtIP2";
            this.txtIP2.Size = new System.Drawing.Size(167, 21);
            this.txtIP2.TabIndex = 5;
            // 
            // numPort2
            // 
            this.numPort2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPort2.Location = new System.Drawing.Point(176, 30);
            this.numPort2.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort2.Name = "numPort2";
            this.numPort2.Size = new System.Drawing.Size(167, 21);
            this.numPort2.TabIndex = 6;
            // 
            // numScanInterval2
            // 
            this.numScanInterval2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numScanInterval2.Location = new System.Drawing.Point(176, 57);
            this.numScanInterval2.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numScanInterval2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numScanInterval2.Name = "numScanInterval2";
            this.numScanInterval2.Size = new System.Drawing.Size(167, 21);
            this.numScanInterval2.TabIndex = 7;
            this.numScanInterval2.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // chkUseAutoJobchange
            // 
            this.chkUseAutoJobchange.AutoSize = true;
            this.chkUseAutoJobchange.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkUseAutoJobchange.Location = new System.Drawing.Point(9, 339);
            this.chkUseAutoJobchange.Name = "chkUseAutoJobchange";
            this.chkUseAutoJobchange.Size = new System.Drawing.Size(180, 16);
            this.chkUseAutoJobchange.TabIndex = 3;
            this.chkUseAutoJobchange.Text = "Use [Auto Job Change]";
            this.chkUseAutoJobchange.UseVisualStyleBackColor = true;
            // 
            // chkUseAutoPcbInputControl
            // 
            this.chkUseAutoPcbInputControl.AutoSize = true;
            this.chkUseAutoPcbInputControl.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkUseAutoPcbInputControl.Location = new System.Drawing.Point(9, 315);
            this.chkUseAutoPcbInputControl.Name = "chkUseAutoPcbInputControl";
            this.chkUseAutoPcbInputControl.Size = new System.Drawing.Size(219, 16);
            this.chkUseAutoPcbInputControl.TabIndex = 3;
            this.chkUseAutoPcbInputControl.Text = "Use [Auto PCB Input Control]";
            this.chkUseAutoPcbInputControl.UseVisualStyleBackColor = true;
            // 
            // chkUseBarcodeScanner
            // 
            this.chkUseBarcodeScanner.AutoSize = true;
            this.chkUseBarcodeScanner.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkUseBarcodeScanner.Location = new System.Drawing.Point(9, 10);
            this.chkUseBarcodeScanner.Name = "chkUseBarcodeScanner";
            this.chkUseBarcodeScanner.Size = new System.Drawing.Size(181, 16);
            this.chkUseBarcodeScanner.TabIndex = 3;
            this.chkUseBarcodeScanner.Text = "Use [Barcode Scanner]";
            this.chkUseBarcodeScanner.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel3);
            this.groupBox1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(9, 32);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(5);
            this.groupBox1.Size = new System.Drawing.Size(356, 105);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "[Barcode Scanner #1] Settings";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.tLabel1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.tLabel2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.tLabel3, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.txtIP1, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.numPort1, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.numScanInterval1, 1, 2);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(5, 19);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(346, 81);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // txtIP1
            // 
            this.txtIP1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIP1.Location = new System.Drawing.Point(176, 3);
            this.txtIP1.Name = "txtIP1";
            this.txtIP1.Size = new System.Drawing.Size(167, 21);
            this.txtIP1.TabIndex = 5;
            // 
            // numPort1
            // 
            this.numPort1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPort1.Location = new System.Drawing.Point(176, 30);
            this.numPort1.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort1.Name = "numPort1";
            this.numPort1.Size = new System.Drawing.Size(167, 21);
            this.numPort1.TabIndex = 6;
            // 
            // numScanInterval1
            // 
            this.numScanInterval1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numScanInterval1.Location = new System.Drawing.Point(176, 57);
            this.numScanInterval1.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numScanInterval1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numScanInterval1.Name = "numScanInterval1";
            this.numScanInterval1.Size = new System.Drawing.Size(167, 21);
            this.numScanInterval1.TabIndex = 7;
            this.numScanInterval1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.numProductExitTimeout, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.tLabel7, 0, 0);
            this.tableLayoutPanel5.Location = new System.Drawing.Point(9, 284);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(356, 25);
            this.tableLayoutPanel5.TabIndex = 6;
            // 
            // numProductExitTimeout
            // 
            this.numProductExitTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numProductExitTimeout.Location = new System.Drawing.Point(181, 3);
            this.numProductExitTimeout.Maximum = new decimal(new int[] {
            6553,
            0,
            0,
            0});
            this.numProductExitTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numProductExitTimeout.Name = "numProductExitTimeout";
            this.numProductExitTimeout.Size = new System.Drawing.Size(172, 21);
            this.numProductExitTimeout.TabIndex = 8;
            this.numProductExitTimeout.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tLabel7
            // 
            this.tLabel7.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel7.ForeColor = System.Drawing.Color.Black;
            this.tLabel7.Location = new System.Drawing.Point(3, 3);
            this.tLabel7.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel7.Name = "tLabel7";
            this.tLabel7.Size = new System.Drawing.Size(172, 19);
            this.tLabel7.TabIndex = 0;
            this.tLabel7.Text = "Product Exit Timeout (Sec)";
            this.tLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblBarcodeDigitNumber
            // 
            this.lblBarcodeDigitNumber.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblBarcodeDigitNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBarcodeDigitNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBarcodeDigitNumber.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblBarcodeDigitNumber.ForeColor = System.Drawing.Color.Black;
            this.lblBarcodeDigitNumber.Location = new System.Drawing.Point(3, 3);
            this.lblBarcodeDigitNumber.Margin = new System.Windows.Forms.Padding(3);
            this.lblBarcodeDigitNumber.Name = "lblBarcodeDigitNumber";
            this.lblBarcodeDigitNumber.Size = new System.Drawing.Size(172, 19);
            this.lblBarcodeDigitNumber.TabIndex = 0;
            this.lblBarcodeDigitNumber.Text = "Barcode Digit Number";
            this.lblBarcodeDigitNumber.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtBarcodeDigitNumber
            // 
            this.txtBarcodeDigitNumber.BackColor = System.Drawing.SystemColors.Window;
            this.txtBarcodeDigitNumber.Decimal = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.txtBarcodeDigitNumber.DecimalPlace = 0;
            this.txtBarcodeDigitNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBarcodeDigitNumber.Double = 18D;
            this.txtBarcodeDigitNumber.Float = 18F;
            this.txtBarcodeDigitNumber.ID = 0;
            this.txtBarcodeDigitNumber.Int = 18;
            this.txtBarcodeDigitNumber.IsNumber = true;
            this.txtBarcodeDigitNumber.LCL = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtBarcodeDigitNumber.Location = new System.Drawing.Point(181, 3);
            this.txtBarcodeDigitNumber.MaxLength = 2;
            this.txtBarcodeDigitNumber.Name = "txtBarcodeDigitNumber";
            this.txtBarcodeDigitNumber.Size = new System.Drawing.Size(172, 21);
            this.txtBarcodeDigitNumber.TabIndex = 1;
            this.txtBarcodeDigitNumber.Text = "18";
            this.txtBarcodeDigitNumber.ToolTipDescription = "1 ~ 60 ";
            this.txtBarcodeDigitNumber.UCL = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.txtBarcodeDigitNumber.Unit = null;
            // 
            // tLabel4
            // 
            this.tLabel4.AutoSize = true;
            this.tLabel4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel4.ForeColor = System.Drawing.Color.Black;
            this.tLabel4.Location = new System.Drawing.Point(3, 3);
            this.tLabel4.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel4.Name = "tLabel4";
            this.tLabel4.Size = new System.Drawing.Size(167, 21);
            this.tLabel4.TabIndex = 0;
            this.tLabel4.Text = "IP";
            this.tLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel5
            // 
            this.tLabel5.AutoSize = true;
            this.tLabel5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel5.ForeColor = System.Drawing.Color.Black;
            this.tLabel5.Location = new System.Drawing.Point(3, 30);
            this.tLabel5.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel5.Name = "tLabel5";
            this.tLabel5.Size = new System.Drawing.Size(167, 21);
            this.tLabel5.TabIndex = 1;
            this.tLabel5.Text = "Port";
            this.tLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel6
            // 
            this.tLabel6.AutoSize = true;
            this.tLabel6.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel6.ForeColor = System.Drawing.Color.Black;
            this.tLabel6.Location = new System.Drawing.Point(3, 57);
            this.tLabel6.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel6.Name = "tLabel6";
            this.tLabel6.Size = new System.Drawing.Size(167, 21);
            this.tLabel6.TabIndex = 2;
            this.tLabel6.Text = "Scan Interval";
            this.tLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel1
            // 
            this.tLabel1.AutoSize = true;
            this.tLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel1.ForeColor = System.Drawing.Color.Black;
            this.tLabel1.Location = new System.Drawing.Point(3, 3);
            this.tLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel1.Name = "tLabel1";
            this.tLabel1.Size = new System.Drawing.Size(167, 21);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "IP";
            this.tLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel2
            // 
            this.tLabel2.AutoSize = true;
            this.tLabel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel2.ForeColor = System.Drawing.Color.Black;
            this.tLabel2.Location = new System.Drawing.Point(3, 30);
            this.tLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel2.Name = "tLabel2";
            this.tLabel2.Size = new System.Drawing.Size(167, 21);
            this.tLabel2.TabIndex = 1;
            this.tLabel2.Text = "Port";
            this.tLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel3
            // 
            this.tLabel3.AutoSize = true;
            this.tLabel3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel3.ForeColor = System.Drawing.Color.Black;
            this.tLabel3.Location = new System.Drawing.Point(3, 57);
            this.tLabel3.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel3.Name = "tLabel3";
            this.tLabel3.Size = new System.Drawing.Size(167, 21);
            this.tLabel3.TabIndex = 2;
            this.tLabel3.Text = "Scan Interval";
            this.tLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // SettingsDialog
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(382, 452);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "SettingsDialog";
            this.Text = "Settings";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScanInterval2)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPort1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScanInterval1)).EndInit();
            this.tableLayoutPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numProductExitTimeout)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private TsmReference.TLabel tLabel3;
        private System.Windows.Forms.TextBox txtIP1;
        private System.Windows.Forms.NumericUpDown numPort1;
        private System.Windows.Forms.NumericUpDown numScanInterval1;
        private System.Windows.Forms.CheckBox chkUseAutoJobchange;
        private System.Windows.Forms.CheckBox chkUseAutoPcbInputControl;
        private System.Windows.Forms.CheckBox chkUseBarcodeScanner;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private TsmReference.TLabel tLabel4;
        private TsmReference.TLabel tLabel5;
        private TsmReference.TLabel tLabel6;
        private System.Windows.Forms.TextBox txtIP2;
        private System.Windows.Forms.NumericUpDown numPort2;
        private System.Windows.Forms.NumericUpDown numScanInterval2;
        private System.Windows.Forms.CheckBox chkUseSaveInputLog;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private TsmReference.TLabel lblBarcodeDigitNumber;
        private TsmReference.TTextBox txtBarcodeDigitNumber;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.NumericUpDown numProductExitTimeout;
        private TsmReference.TLabel tLabel7;
    }
}