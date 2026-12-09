namespace DaumoEcMonitorHeaters
{
    partial class SettingDialog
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
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.numRequestCycle = new System.Windows.Forms.NumericUpDown();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.tLabel3 = new TsmReference.TLabel();
            this.txtIP = new System.Windows.Forms.TextBox();
            this.lblDataCount = new TsmReference.TLabel();
            this.numDataCount = new TsmReference.TNumBox();
            this.lblShowUI = new TsmReference.TLabel();
            this.chkShowUI = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRequestCycle)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(441, 209);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 176F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnOK, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCancel, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 157);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(435, 49);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnOK
            // 
            this.btnOK.BackColor = System.Drawing.Color.DarkGreen;
            this.btnOK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOK.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOK.ForeColor = System.Drawing.Color.White;
            this.btnOK.Location = new System.Drawing.Point(179, 3);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(123, 43);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = false;
            this.btnOK.Click += new System.EventHandler(this.BtnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkRed;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(308, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(124, 43);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.numRequestCycle, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.numPort, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.tLabel1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.tLabel2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.tLabel3, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.txtIP, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblDataCount, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.numDataCount, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.lblShowUI, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.chkShowUI, 1, 4);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 6;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(435, 148);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // numRequestCycle
            // 
            this.numRequestCycle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numRequestCycle.Location = new System.Drawing.Point(220, 57);
            this.numRequestCycle.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numRequestCycle.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numRequestCycle.Name = "numRequestCycle";
            this.numRequestCycle.Size = new System.Drawing.Size(212, 21);
            this.numRequestCycle.TabIndex = 4;
            this.numRequestCycle.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numPort
            // 
            this.numPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPort.Location = new System.Drawing.Point(220, 30);
            this.numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(212, 21);
            this.numPort.TabIndex = 0;
            this.numPort.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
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
            this.tLabel1.Size = new System.Drawing.Size(211, 21);
            this.tLabel1.TabIndex = 2;
            this.tLabel1.Text = "IP Address";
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
            this.tLabel2.Size = new System.Drawing.Size(211, 21);
            this.tLabel2.TabIndex = 2;
            this.tLabel2.Text = "Port Number";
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
            this.tLabel3.Size = new System.Drawing.Size(211, 21);
            this.tLabel3.TabIndex = 2;
            this.tLabel3.Text = "Request Cycle Time (s)";
            this.tLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtIP
            // 
            this.txtIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIP.Location = new System.Drawing.Point(220, 3);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(212, 21);
            this.txtIP.TabIndex = 5;
            this.txtIP.Text = "127.0.0.1";
            // 
            // lblDataCount
            // 
            this.lblDataCount.AutoSize = true;
            this.lblDataCount.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblDataCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblDataCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDataCount.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblDataCount.ForeColor = System.Drawing.Color.Black;
            this.lblDataCount.Location = new System.Drawing.Point(3, 84);
            this.lblDataCount.Margin = new System.Windows.Forms.Padding(3);
            this.lblDataCount.Name = "lblDataCount";
            this.lblDataCount.Size = new System.Drawing.Size(211, 21);
            this.lblDataCount.TabIndex = 6;
            this.lblDataCount.Text = "Data Count";
            this.lblDataCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numDataCount
            // 
            this.numDataCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numDataCount.Location = new System.Drawing.Point(220, 84);
            this.numDataCount.Name = "numDataCount";
            this.numDataCount.Size = new System.Drawing.Size(212, 21);
            this.numDataCount.TabIndex = 7;
            this.numDataCount.Text = "24";
            this.numDataCount.ToolTipDescription = "";
            this.numDataCount.Unit = "";
            this.numDataCount.Value = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.numDataCount.ValueDecimalPlaces = 0;
            this.numDataCount.ValueMaximum = new decimal(new int[] {
            32,
            0,
            0,
            0});
            this.numDataCount.ValueMinimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblShowUI
            // 
            this.lblShowUI.AutoSize = true;
            this.lblShowUI.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblShowUI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblShowUI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblShowUI.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblShowUI.ForeColor = System.Drawing.Color.Black;
            this.lblShowUI.Location = new System.Drawing.Point(3, 111);
            this.lblShowUI.Margin = new System.Windows.Forms.Padding(3);
            this.lblShowUI.Name = "lblShowUI";
            this.lblShowUI.Size = new System.Drawing.Size(211, 21);
            this.lblShowUI.TabIndex = 8;
            this.lblShowUI.Text = "Show UI";
            this.lblShowUI.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkShowUI
            // 
            this.chkShowUI.AutoSize = true;
            this.chkShowUI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkShowUI.Location = new System.Drawing.Point(220, 111);
            this.chkShowUI.Name = "chkShowUI";
            this.chkShowUI.Size = new System.Drawing.Size(212, 21);
            this.chkShowUI.TabIndex = 9;
            this.chkShowUI.UseVisualStyleBackColor = true;
            // 
            // SettingDialog
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(441, 209);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingDialog";
            this.Text = "SettingDialog";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRequestCycle)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.NumericUpDown numRequestCycle;
        private System.Windows.Forms.NumericUpDown numPort;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private TsmReference.TLabel tLabel3;
        private System.Windows.Forms.TextBox txtIP;
        private TsmReference.TLabel lblDataCount;
        private TsmReference.TNumBox numDataCount;
        private TsmReference.TLabel lblShowUI;
        private System.Windows.Forms.CheckBox chkShowUI;
    }
}