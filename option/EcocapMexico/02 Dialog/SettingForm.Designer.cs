namespace EcocabMexico
{
    partial class SettingForm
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
            this.btnAccept1 = new TsmReference.UI.BtnAccept();
            this.btnCancel1 = new TsmReference.UI.BtnCancel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.tLabel3 = new TsmReference.TLabel();
            this.tLabel4 = new TsmReference.TLabel();
            this.tLabel5 = new TsmReference.TLabel();
            this.txtScannerScanInterval = new TsmReference.TTextBox();
            this.txtScannerPort = new TsmReference.TTextBox();
            this.txtScannerIP = new TsmReference.TTextBox();
            this.chkAutoRecipeChangeEnabled = new System.Windows.Forms.CheckBox();
            this.chkAutoPcbControlEnabled = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.Controls.Add(this.btnAccept1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCancel1, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 153);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(384, 46);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnAccept1
            // 
            this.btnAccept1.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAccept1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAccept1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAccept1.ForeColor = System.Drawing.Color.White;
            this.btnAccept1.Location = new System.Drawing.Point(187, 3);
            this.btnAccept1.Name = "btnAccept1";
            this.btnAccept1.Size = new System.Drawing.Size(94, 40);
            this.btnAccept1.TabIndex = 0;
            this.btnAccept1.Text = "OK";
            this.btnAccept1.UseVisualStyleBackColor = false;
            this.btnAccept1.Click += new System.EventHandler(this.btnAccept1_Click);
            // 
            // btnCancel1
            // 
            this.btnCancel1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel1.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel1.Location = new System.Drawing.Point(287, 3);
            this.btnCancel1.Name = "btnCancel1";
            this.btnCancel1.Size = new System.Drawing.Size(94, 40);
            this.btnCancel1.TabIndex = 1;
            this.btnCancel1.Text = "CANCEL";
            this.btnCancel1.UseVisualStyleBackColor = true;
            this.btnCancel1.Click += new System.EventHandler(this.btnCancel1_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.tLabel1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tLabel2, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tLabel3, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.tLabel4, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.tLabel5, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.txtScannerScanInterval, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.txtScannerPort, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.txtScannerIP, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.chkAutoRecipeChangeEnabled, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.chkAutoPcbControlEnabled, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 6;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(384, 146);
            this.tableLayoutPanel2.TabIndex = 1;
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
            this.tLabel1.Size = new System.Drawing.Size(186, 21);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "Use Auto  PCB Control";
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
            this.tLabel2.Size = new System.Drawing.Size(186, 21);
            this.tLabel2.TabIndex = 0;
            this.tLabel2.Text = "Use Auto Recipe Change";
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
            this.tLabel3.Size = new System.Drawing.Size(186, 21);
            this.tLabel3.TabIndex = 0;
            this.tLabel3.Text = "Scanner IP Address";
            this.tLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel4
            // 
            this.tLabel4.AutoSize = true;
            this.tLabel4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel4.ForeColor = System.Drawing.Color.Black;
            this.tLabel4.Location = new System.Drawing.Point(3, 84);
            this.tLabel4.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel4.Name = "tLabel4";
            this.tLabel4.Size = new System.Drawing.Size(186, 21);
            this.tLabel4.TabIndex = 0;
            this.tLabel4.Text = "Scanner Port Number";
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
            this.tLabel5.Location = new System.Drawing.Point(3, 111);
            this.tLabel5.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel5.Name = "tLabel5";
            this.tLabel5.Size = new System.Drawing.Size(186, 21);
            this.tLabel5.TabIndex = 0;
            this.tLabel5.Text = "Scanner Scan Interval";
            this.tLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtScannerScanInterval
            // 
            this.txtScannerScanInterval.DecimalPlace = 0;
            this.txtScannerScanInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtScannerScanInterval.IsNumber = true;
            this.txtScannerScanInterval.Location = new System.Drawing.Point(195, 111);
            this.txtScannerScanInterval.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtScannerScanInterval.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtScannerScanInterval.Name = "txtScannerScanInterval";
            this.txtScannerScanInterval.Size = new System.Drawing.Size(186, 21);
            this.txtScannerScanInterval.TabIndex = 2;
            this.txtScannerScanInterval.Text = "3";
            this.txtScannerScanInterval.ToolTipDescription = "";
            this.txtScannerScanInterval.Unit = "seconds";
            this.txtScannerScanInterval.Decimal = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // txtScannerPort
            // 
            this.txtScannerPort.DecimalPlace = 0;
            this.txtScannerPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtScannerPort.IsNumber = true;
            this.txtScannerPort.Location = new System.Drawing.Point(195, 84);
            this.txtScannerPort.UCL = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.txtScannerPort.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtScannerPort.Name = "txtScannerPort";
            this.txtScannerPort.Size = new System.Drawing.Size(186, 21);
            this.txtScannerPort.TabIndex = 2;
            this.txtScannerPort.Text = "11000";
            this.txtScannerPort.ToolTipDescription = "";
            this.txtScannerPort.Unit = null;
            this.txtScannerPort.Decimal = new decimal(new int[] {
            11000,
            0,
            0,
            0});
            // 
            // txtScannerIP
            // 
            this.txtScannerIP.DecimalPlace = 0;
            this.txtScannerIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtScannerIP.IsNumber = false;
            this.txtScannerIP.Location = new System.Drawing.Point(195, 57);
            this.txtScannerIP.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtScannerIP.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtScannerIP.Name = "txtScannerIP";
            this.txtScannerIP.Size = new System.Drawing.Size(186, 21);
            this.txtScannerIP.TabIndex = 2;
            this.txtScannerIP.Text = "0";
            this.txtScannerIP.ToolTipDescription = "";
            this.txtScannerIP.Unit = null;
            this.txtScannerIP.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // chkAutoRecipeChangeEnabled
            // 
            this.chkAutoRecipeChangeEnabled.AutoSize = true;
            this.chkAutoRecipeChangeEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkAutoRecipeChangeEnabled.Location = new System.Drawing.Point(195, 30);
            this.chkAutoRecipeChangeEnabled.Name = "chkAutoRecipeChangeEnabled";
            this.chkAutoRecipeChangeEnabled.Size = new System.Drawing.Size(186, 21);
            this.chkAutoRecipeChangeEnabled.TabIndex = 3;
            this.chkAutoRecipeChangeEnabled.UseVisualStyleBackColor = true;
            // 
            // chkAutoPcbControlEnabled
            // 
            this.chkAutoPcbControlEnabled.AutoSize = true;
            this.chkAutoPcbControlEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkAutoPcbControlEnabled.Location = new System.Drawing.Point(195, 3);
            this.chkAutoPcbControlEnabled.Name = "chkAutoPcbControlEnabled";
            this.chkAutoPcbControlEnabled.Size = new System.Drawing.Size(186, 21);
            this.chkAutoPcbControlEnabled.TabIndex = 3;
            this.chkAutoPcbControlEnabled.UseVisualStyleBackColor = true;
            // 
            // SettingForm
            // 
            this.AcceptButton = this.btnAccept1;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel1;
            this.ClientSize = new System.Drawing.Size(384, 199);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "SettingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setting Dialog";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UI.BtnAccept btnAccept1;
        private TsmReference.UI.BtnCancel btnCancel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private TsmReference.TLabel tLabel3;
        private TsmReference.TLabel tLabel4;
        private TsmReference.TLabel tLabel5;
        private TsmReference.TTextBox txtScannerScanInterval;
        private TsmReference.TTextBox txtScannerPort;
        private TsmReference.TTextBox txtScannerIP;
        private System.Windows.Forms.CheckBox chkAutoRecipeChangeEnabled;
        private System.Windows.Forms.CheckBox chkAutoPcbControlEnabled;
    }
}