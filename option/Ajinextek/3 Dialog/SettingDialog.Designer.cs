namespace Ajinextek._3_Dialog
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
            this.numScanInterval = new System.Windows.Forms.NumericUpDown();
            this.numInsertInterval = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnAccept = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tLabel10 = new TsmReference.TLabel();
            this.tLabel9 = new TsmReference.TLabel();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.tLabel3 = new TsmReference.TLabel();
            this.tLabel4 = new TsmReference.TLabel();
            this.tLabel5 = new TsmReference.TLabel();
            this.tLabel6 = new TsmReference.TLabel();
            this.txtIP = new TsmReference.TTextBox();
            this.txtPort = new TsmReference.TTextBox();
            this.txtServiceName = new TsmReference.TTextBox();
            this.txtUserID = new TsmReference.TTextBox();
            this.txtUserPW = new TsmReference.TTextBox();
            this.txtEqCode = new TsmReference.TTextBox();
            this.tLabel7 = new TsmReference.TLabel();
            this.txtScannerIP = new TsmReference.TTextBox();
            this.tLabel8 = new TsmReference.TLabel();
            this.txtScannerPort = new TsmReference.TTextBox();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScanInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInsertInterval)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.tLabel10, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.tLabel9, 0, 10);
            this.tableLayoutPanel1.Controls.Add(this.tLabel1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tLabel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tLabel3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.tLabel4, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.tLabel5, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.tLabel6, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.txtIP, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtPort, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtServiceName, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtUserID, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.txtUserPW, 1, 4);
            this.tableLayoutPanel1.Controls.Add(this.txtEqCode, 1, 5);
            this.tableLayoutPanel1.Controls.Add(this.tLabel7, 0, 8);
            this.tableLayoutPanel1.Controls.Add(this.txtScannerIP, 1, 8);
            this.tableLayoutPanel1.Controls.Add(this.tLabel8, 0, 9);
            this.tableLayoutPanel1.Controls.Add(this.txtScannerPort, 1, 9);
            this.tableLayoutPanel1.Controls.Add(this.numScanInterval, 1, 10);
            this.tableLayoutPanel1.Controls.Add(this.numInsertInterval, 1, 6);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 11;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(351, 298);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // numScanInterval
            // 
            this.numScanInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numScanInterval.Location = new System.Drawing.Point(178, 273);
            this.numScanInterval.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.numScanInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numScanInterval.Name = "numScanInterval";
            this.numScanInterval.Size = new System.Drawing.Size(170, 21);
            this.numScanInterval.TabIndex = 5;
            this.numScanInterval.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numInsertInterval
            // 
            this.numInsertInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numInsertInterval.Location = new System.Drawing.Point(178, 165);
            this.numInsertInterval.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numInsertInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numInsertInterval.Name = "numInsertInterval";
            this.numInsertInterval.Size = new System.Drawing.Size(170, 21);
            this.numInsertInterval.TabIndex = 7;
            this.numInsertInterval.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel2.Controls.Add(this.btnAccept, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCancel, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(15, 334);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(351, 39);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // btnAccept
            // 
            this.btnAccept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAccept.Location = new System.Drawing.Point(54, 3);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(144, 33);
            this.btnAccept.TabIndex = 0;
            this.btnAccept.Text = "Accept";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.Location = new System.Drawing.Point(204, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(144, 33);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // tLabel10
            // 
            this.tLabel10.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel10.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel10.ForeColor = System.Drawing.Color.Black;
            this.tLabel10.Location = new System.Drawing.Point(3, 165);
            this.tLabel10.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel10.Name = "tLabel10";
            this.tLabel10.Size = new System.Drawing.Size(169, 21);
            this.tLabel10.TabIndex = 6;
            this.tLabel10.Text = "Insert Interval (m)";
            this.tLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel9
            // 
            this.tLabel9.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel9.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel9.ForeColor = System.Drawing.Color.Black;
            this.tLabel9.Location = new System.Drawing.Point(3, 273);
            this.tLabel9.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel9.Name = "tLabel9";
            this.tLabel9.Size = new System.Drawing.Size(169, 22);
            this.tLabel9.TabIndex = 4;
            this.tLabel9.Text = "Scan Interval (s)";
            this.tLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel1
            // 
            this.tLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel1.ForeColor = System.Drawing.Color.Black;
            this.tLabel1.Location = new System.Drawing.Point(3, 3);
            this.tLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel1.Name = "tLabel1";
            this.tLabel1.Size = new System.Drawing.Size(169, 21);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "IP";
            this.tLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel2
            // 
            this.tLabel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel2.ForeColor = System.Drawing.Color.Black;
            this.tLabel2.Location = new System.Drawing.Point(3, 30);
            this.tLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel2.Name = "tLabel2";
            this.tLabel2.Size = new System.Drawing.Size(169, 21);
            this.tLabel2.TabIndex = 0;
            this.tLabel2.Text = "Port";
            this.tLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel3
            // 
            this.tLabel3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel3.ForeColor = System.Drawing.Color.Black;
            this.tLabel3.Location = new System.Drawing.Point(3, 57);
            this.tLabel3.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel3.Name = "tLabel3";
            this.tLabel3.Size = new System.Drawing.Size(169, 21);
            this.tLabel3.TabIndex = 0;
            this.tLabel3.Text = "Service Name";
            this.tLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel4
            // 
            this.tLabel4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel4.ForeColor = System.Drawing.Color.Black;
            this.tLabel4.Location = new System.Drawing.Point(3, 84);
            this.tLabel4.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel4.Name = "tLabel4";
            this.tLabel4.Size = new System.Drawing.Size(169, 21);
            this.tLabel4.TabIndex = 0;
            this.tLabel4.Text = "User ID";
            this.tLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel5
            // 
            this.tLabel5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel5.ForeColor = System.Drawing.Color.Black;
            this.tLabel5.Location = new System.Drawing.Point(3, 111);
            this.tLabel5.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel5.Name = "tLabel5";
            this.tLabel5.Size = new System.Drawing.Size(169, 21);
            this.tLabel5.TabIndex = 0;
            this.tLabel5.Text = "User PW";
            this.tLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel6
            // 
            this.tLabel6.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel6.ForeColor = System.Drawing.Color.Black;
            this.tLabel6.Location = new System.Drawing.Point(3, 138);
            this.tLabel6.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel6.Name = "tLabel6";
            this.tLabel6.Size = new System.Drawing.Size(169, 21);
            this.tLabel6.TabIndex = 0;
            this.tLabel6.Text = "EQ Code";
            this.tLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtIP
            // 
            this.txtIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIP.Location = new System.Drawing.Point(178, 3);
            this.txtIP.Name = "txtIP";
            this.txtIP.Size = new System.Drawing.Size(170, 21);
            this.txtIP.TabIndex = 1;
            this.txtIP.ToolTipDescription = "Description";
            // 
            // txtPort
            // 
            this.txtPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPort.Location = new System.Drawing.Point(178, 30);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(170, 21);
            this.txtPort.TabIndex = 1;
            this.txtPort.ToolTipDescription = "Description";
            // 
            // txtServiceName
            // 
            this.txtServiceName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtServiceName.Location = new System.Drawing.Point(178, 57);
            this.txtServiceName.Name = "txtServiceName";
            this.txtServiceName.Size = new System.Drawing.Size(170, 21);
            this.txtServiceName.TabIndex = 1;
            this.txtServiceName.ToolTipDescription = "Description";
            // 
            // txtUserID
            // 
            this.txtUserID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUserID.Location = new System.Drawing.Point(178, 84);
            this.txtUserID.Name = "txtUserID";
            this.txtUserID.Size = new System.Drawing.Size(170, 21);
            this.txtUserID.TabIndex = 1;
            this.txtUserID.ToolTipDescription = "Description";
            // 
            // txtUserPW
            // 
            this.txtUserPW.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtUserPW.Location = new System.Drawing.Point(178, 111);
            this.txtUserPW.Name = "txtUserPW";
            this.txtUserPW.Size = new System.Drawing.Size(170, 21);
            this.txtUserPW.TabIndex = 1;
            this.txtUserPW.ToolTipDescription = "Description";
            // 
            // txtEqCode
            // 
            this.txtEqCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEqCode.Location = new System.Drawing.Point(178, 138);
            this.txtEqCode.Name = "txtEqCode";
            this.txtEqCode.Size = new System.Drawing.Size(170, 21);
            this.txtEqCode.TabIndex = 1;
            this.txtEqCode.ToolTipDescription = "Description";
            // 
            // tLabel7
            // 
            this.tLabel7.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel7.ForeColor = System.Drawing.Color.Black;
            this.tLabel7.Location = new System.Drawing.Point(3, 219);
            this.tLabel7.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel7.Name = "tLabel7";
            this.tLabel7.Size = new System.Drawing.Size(169, 21);
            this.tLabel7.TabIndex = 2;
            this.tLabel7.Text = "Scanner IP";
            this.tLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtScannerIP
            // 
            this.txtScannerIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtScannerIP.Location = new System.Drawing.Point(178, 219);
            this.txtScannerIP.Name = "txtScannerIP";
            this.txtScannerIP.Size = new System.Drawing.Size(170, 21);
            this.txtScannerIP.TabIndex = 3;
            this.txtScannerIP.ToolTipDescription = "Description";
            // 
            // tLabel8
            // 
            this.tLabel8.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel8.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel8.ForeColor = System.Drawing.Color.Black;
            this.tLabel8.Location = new System.Drawing.Point(3, 246);
            this.tLabel8.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel8.Name = "tLabel8";
            this.tLabel8.Size = new System.Drawing.Size(169, 21);
            this.tLabel8.TabIndex = 2;
            this.tLabel8.Text = "Scanner Port";
            this.tLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtScannerPort
            // 
            this.txtScannerPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtScannerPort.Location = new System.Drawing.Point(178, 246);
            this.txtScannerPort.Name = "txtScannerPort";
            this.txtScannerPort.Size = new System.Drawing.Size(170, 21);
            this.txtScannerPort.TabIndex = 3;
            this.txtScannerPort.ToolTipDescription = "Description";
            // 
            // SettingDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(381, 388);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "SettingDialog";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.Text = "SettingDialog";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScanInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numInsertInterval)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnCancel;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private TsmReference.TLabel tLabel3;
        private TsmReference.TLabel tLabel4;
        private TsmReference.TLabel tLabel5;
        private TsmReference.TLabel tLabel6;
        private TsmReference.TTextBox txtIP;
        private TsmReference.TTextBox txtPort;
        private TsmReference.TTextBox txtServiceName;
        private TsmReference.TTextBox txtUserID;
        private TsmReference.TTextBox txtUserPW;
        private TsmReference.TTextBox txtEqCode;
        private TsmReference.TLabel tLabel7;
        private TsmReference.TTextBox txtScannerIP;
        private TsmReference.TLabel tLabel8;
        private TsmReference.TTextBox txtScannerPort;
        private TsmReference.TLabel tLabel9;
        private System.Windows.Forms.NumericUpDown numScanInterval;
        private TsmReference.TLabel tLabel10;
        private System.Windows.Forms.NumericUpDown numInsertInterval;
    }
}