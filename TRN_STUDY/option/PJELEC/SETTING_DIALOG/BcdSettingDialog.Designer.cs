namespace PJELEC.SettingDialog
{
    partial class BcdSettingDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose( bool disposing )
        {
            if( disposing && (components != null) )
            {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnAccept = new TsmReference.UI.BtnAccept();
            this.btnCancel = new TsmReference.UI.BtnCancel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.chkUseScanner = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CbxPortName = new System.Windows.Forms.ComboBox();
            this.CbxBaudrate = new System.Windows.Forms.ComboBox();
            this.CbxDataBits = new System.Windows.Forms.ComboBox();
            this.CbxParity = new System.Windows.Forms.ComboBox();
            this.CbxStopBits = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.LblDelayTime = new System.Windows.Forms.Label();
            this.TxtScannerDelayTime = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TxtScannerDelayTime)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAccept
            // 
            this.btnAccept.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAccept.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAccept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAccept.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAccept.ForeColor = System.Drawing.Color.White;
            this.btnAccept.Location = new System.Drawing.Point(3, 3);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(140, 31);
            this.btnAccept.TabIndex = 8;
            this.btnAccept.Text = "Accept";
            this.btnAccept.UseVisualStyleBackColor = false;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel.Location = new System.Drawing.Point(149, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(141, 31);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnAccept, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCancel, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(11, 271);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(293, 37);
            this.tableLayoutPanel1.TabIndex = 10;
            // 
            // chkUseScanner
            // 
            this.chkUseScanner.AutoSize = true;
            this.chkUseScanner.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkUseScanner.Location = new System.Drawing.Point(12, 12);
            this.chkUseScanner.Name = "chkUseScanner";
            this.chkUseScanner.Size = new System.Drawing.Size(206, 21);
            this.chkUseScanner.TabIndex = 11;
            this.chkUseScanner.Text = "Use Scanner Communication";
            this.chkUseScanner.UseVisualStyleBackColor = true;
            this.chkUseScanner.CheckedChanged += new System.EventHandler(this.chkUseScanner_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.TxtScannerDelayTime);
            this.groupBox1.Controls.Add(this.LblDelayTime);
            this.groupBox1.Controls.Add(this.CbxPortName);
            this.groupBox1.Controls.Add(this.CbxBaudrate);
            this.groupBox1.Controls.Add(this.CbxDataBits);
            this.groupBox1.Controls.Add(this.CbxParity);
            this.groupBox1.Controls.Add(this.CbxStopBits);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(11, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(293, 226);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Settings";
            // 
            // CbxPortName
            // 
            this.CbxPortName.FormattingEnabled = true;
            this.CbxPortName.Location = new System.Drawing.Point(114, 25);
            this.CbxPortName.Name = "CbxPortName";
            this.CbxPortName.Size = new System.Drawing.Size(171, 25);
            this.CbxPortName.TabIndex = 17;
            // 
            // CbxBaudrate
            // 
            this.CbxBaudrate.FormattingEnabled = true;
            this.CbxBaudrate.Items.AddRange(new object[] {
            "9600",
            "14400",
            "19200",
            "38400",
            "57600",
            "115200",
            "128000"});
            this.CbxBaudrate.Location = new System.Drawing.Point(114, 58);
            this.CbxBaudrate.Name = "CbxBaudrate";
            this.CbxBaudrate.Size = new System.Drawing.Size(171, 25);
            this.CbxBaudrate.TabIndex = 16;
            // 
            // CbxDataBits
            // 
            this.CbxDataBits.FormattingEnabled = true;
            this.CbxDataBits.Items.AddRange(new object[] {
            "4",
            "5",
            "6",
            "7",
            "8"});
            this.CbxDataBits.Location = new System.Drawing.Point(114, 91);
            this.CbxDataBits.Name = "CbxDataBits";
            this.CbxDataBits.Size = new System.Drawing.Size(171, 25);
            this.CbxDataBits.TabIndex = 15;
            // 
            // CbxParity
            // 
            this.CbxParity.FormattingEnabled = true;
            this.CbxParity.Items.AddRange(new object[] {
            "None",
            "Odd",
            "Even",
            "Mark",
            "Space"});
            this.CbxParity.Location = new System.Drawing.Point(114, 157);
            this.CbxParity.Name = "CbxParity";
            this.CbxParity.Size = new System.Drawing.Size(171, 25);
            this.CbxParity.TabIndex = 14;
            // 
            // CbxStopBits
            // 
            this.CbxStopBits.FormattingEnabled = true;
            this.CbxStopBits.Items.AddRange(new object[] {
            "None",
            "One",
            "Two",
            "OnePointFive"});
            this.CbxStopBits.Location = new System.Drawing.Point(114, 124);
            this.CbxStopBits.Name = "CbxStopBits";
            this.CbxStopBits.Size = new System.Drawing.Size(171, 25);
            this.CbxStopBits.TabIndex = 13;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(6, 124);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 25);
            this.label5.TabIndex = 12;
            this.label5.Text = "Stop Bits";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(6, 91);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(100, 25);
            this.label4.TabIndex = 11;
            this.label4.Text = "Data Bits";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(6, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 25);
            this.label3.TabIndex = 10;
            this.label3.Text = "Parity";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(6, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Port Name";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(6, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 25);
            this.label1.TabIndex = 4;
            this.label1.Text = "Baudrate";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblDelayTime
            // 
            this.LblDelayTime.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblDelayTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblDelayTime.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblDelayTime.Location = new System.Drawing.Point(6, 191);
            this.LblDelayTime.Name = "LblDelayTime";
            this.LblDelayTime.Size = new System.Drawing.Size(100, 25);
            this.LblDelayTime.TabIndex = 18;
            this.LblDelayTime.Text = "지연시간 (초)";
            this.LblDelayTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtScannerDelayTime
            // 
            this.TxtScannerDelayTime.Location = new System.Drawing.Point(113, 191);
            this.TxtScannerDelayTime.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.TxtScannerDelayTime.Name = "TxtScannerDelayTime";
            this.TxtScannerDelayTime.Size = new System.Drawing.Size(172, 25);
            this.TxtScannerDelayTime.TabIndex = 19;
            this.TxtScannerDelayTime.ThousandsSeparator = true;
            this.TxtScannerDelayTime.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // BcdSettingDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(322, 320);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chkUseScanner);
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BcdSettingDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SCANNER SETTINGS";
            this.TopMost = true;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TxtScannerDelayTime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private TsmReference.UI.BtnAccept btnAccept;
        private TsmReference.UI.BtnCancel btnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.CheckBox chkUseScanner;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CbxPortName;
        private System.Windows.Forms.ComboBox CbxBaudrate;
        private System.Windows.Forms.ComboBox CbxDataBits;
        private System.Windows.Forms.ComboBox CbxParity;
        private System.Windows.Forms.ComboBox CbxStopBits;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label LblDelayTime;
        private System.Windows.Forms.NumericUpDown TxtScannerDelayTime;
    }
}