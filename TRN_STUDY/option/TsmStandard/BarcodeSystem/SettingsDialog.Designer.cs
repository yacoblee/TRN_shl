namespace TsmStandard.BarcodeSystem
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
        protected override void Dispose( bool disposing )
        {
            if( disposing && ( components != null ) )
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
            this.uiGbx_UseAutoPcbControl = new System.Windows.Forms.GroupBox();
            this.uiTxtBarcodeLength = new System.Windows.Forms.TextBox();
            this.uiTxtBarcodeStartIndex = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiChk_UseScanner = new System.Windows.Forms.CheckBox();
            this.uiChk_UseAutoPcbControl = new System.Windows.Forms.CheckBox();
            this.uiChk_UseAutoJobChange = new System.Windows.Forms.CheckBox();
            this.uiChk_UseInputEventLog = new System.Windows.Forms.CheckBox();
            this.uiChk_UseOutputEventLog = new System.Windows.Forms.CheckBox();
            this.uiGbx_UseAutoJobChange = new System.Windows.Forms.GroupBox();
            this.uiTxtJobChangeStartIndex = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.uiTxtScannerPort = new System.Windows.Forms.TextBox();
            this.uiTxtScannerIP = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCANCEL = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtScanIntervalSec = new System.Windows.Forms.TextBox();
            this.uiGbx_UseAutoPcbControl.SuspendLayout();
            this.uiGbx_UseAutoJobChange.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGbx_UseAutoPcbControl
            // 
            this.uiGbx_UseAutoPcbControl.Controls.Add(this.uiTxtBarcodeLength);
            this.uiGbx_UseAutoPcbControl.Controls.Add(this.uiTxtBarcodeStartIndex);
            this.uiGbx_UseAutoPcbControl.Controls.Add(this.label2);
            this.uiGbx_UseAutoPcbControl.Controls.Add(this.label1);
            this.uiGbx_UseAutoPcbControl.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGbx_UseAutoPcbControl.Location = new System.Drawing.Point(13, 254);
            this.uiGbx_UseAutoPcbControl.Margin = new System.Windows.Forms.Padding(4);
            this.uiGbx_UseAutoPcbControl.Name = "uiGbx_UseAutoPcbControl";
            this.uiGbx_UseAutoPcbControl.Padding = new System.Windows.Forms.Padding(4);
            this.uiGbx_UseAutoPcbControl.Size = new System.Drawing.Size(353, 89);
            this.uiGbx_UseAutoPcbControl.TabIndex = 0;
            this.uiGbx_UseAutoPcbControl.TabStop = false;
            this.uiGbx_UseAutoPcbControl.Text = "Auto PCB Control Settings";
            // 
            // uiTxtBarcodeLength
            // 
            this.uiTxtBarcodeLength.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxtBarcodeLength.Location = new System.Drawing.Point(241, 54);
            this.uiTxtBarcodeLength.Name = "uiTxtBarcodeLength";
            this.uiTxtBarcodeLength.Size = new System.Drawing.Size(100, 26);
            this.uiTxtBarcodeLength.TabIndex = 1;
            // 
            // uiTxtBarcodeStartIndex
            // 
            this.uiTxtBarcodeStartIndex.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxtBarcodeStartIndex.Location = new System.Drawing.Point(241, 25);
            this.uiTxtBarcodeStartIndex.Name = "uiTxtBarcodeStartIndex";
            this.uiTxtBarcodeStartIndex.Size = new System.Drawing.Size(100, 26);
            this.uiTxtBarcodeStartIndex.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Location = new System.Drawing.Point(9, 54);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(226, 26);
            this.label2.TabIndex = 0;
            this.label2.Text = "Barcode Length";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Location = new System.Drawing.Point(9, 26);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(226, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Barcode Start Index";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiChk_UseScanner
            // 
            this.uiChk_UseScanner.AutoSize = true;
            this.uiChk_UseScanner.Location = new System.Drawing.Point(13, 13);
            this.uiChk_UseScanner.Margin = new System.Windows.Forms.Padding(4);
            this.uiChk_UseScanner.Name = "uiChk_UseScanner";
            this.uiChk_UseScanner.Size = new System.Drawing.Size(120, 20);
            this.uiChk_UseScanner.TabIndex = 0;
            this.uiChk_UseScanner.Text = "Use Scanner";
            this.uiChk_UseScanner.UseVisualStyleBackColor = true;
            // 
            // uiChk_UseAutoPcbControl
            // 
            this.uiChk_UseAutoPcbControl.AutoSize = true;
            this.uiChk_UseAutoPcbControl.Location = new System.Drawing.Point(13, 224);
            this.uiChk_UseAutoPcbControl.Margin = new System.Windows.Forms.Padding(4);
            this.uiChk_UseAutoPcbControl.Name = "uiChk_UseAutoPcbControl";
            this.uiChk_UseAutoPcbControl.Size = new System.Drawing.Size(188, 20);
            this.uiChk_UseAutoPcbControl.TabIndex = 0;
            this.uiChk_UseAutoPcbControl.Text = "Use Auto PCB Control";
            this.uiChk_UseAutoPcbControl.UseVisualStyleBackColor = true;
            this.uiChk_UseAutoPcbControl.CheckedChanged += new System.EventHandler(this.uiChk_UseAutoPcbControl_CheckedChanged);
            // 
            // uiChk_UseAutoJobChange
            // 
            this.uiChk_UseAutoJobChange.AutoSize = true;
            this.uiChk_UseAutoJobChange.Location = new System.Drawing.Point(13, 351);
            this.uiChk_UseAutoJobChange.Margin = new System.Windows.Forms.Padding(4);
            this.uiChk_UseAutoJobChange.Name = "uiChk_UseAutoJobChange";
            this.uiChk_UseAutoJobChange.Size = new System.Drawing.Size(185, 20);
            this.uiChk_UseAutoJobChange.TabIndex = 0;
            this.uiChk_UseAutoJobChange.Text = "Use Auto Job Change";
            this.uiChk_UseAutoJobChange.UseVisualStyleBackColor = true;
            this.uiChk_UseAutoJobChange.CheckedChanged += new System.EventHandler(this.uiChk_UseAutoJobChange_CheckedChanged);
            // 
            // uiChk_UseInputEventLog
            // 
            this.uiChk_UseInputEventLog.AutoSize = true;
            this.uiChk_UseInputEventLog.Location = new System.Drawing.Point(13, 166);
            this.uiChk_UseInputEventLog.Margin = new System.Windows.Forms.Padding(4);
            this.uiChk_UseInputEventLog.Name = "uiChk_UseInputEventLog";
            this.uiChk_UseInputEventLog.Size = new System.Drawing.Size(174, 20);
            this.uiChk_UseInputEventLog.TabIndex = 0;
            this.uiChk_UseInputEventLog.Text = "Use Input Event Log";
            this.uiChk_UseInputEventLog.UseVisualStyleBackColor = true;
            // 
            // uiChk_UseOutputEventLog
            // 
            this.uiChk_UseOutputEventLog.AutoSize = true;
            this.uiChk_UseOutputEventLog.Location = new System.Drawing.Point(13, 196);
            this.uiChk_UseOutputEventLog.Margin = new System.Windows.Forms.Padding(4);
            this.uiChk_UseOutputEventLog.Name = "uiChk_UseOutputEventLog";
            this.uiChk_UseOutputEventLog.Size = new System.Drawing.Size(188, 20);
            this.uiChk_UseOutputEventLog.TabIndex = 0;
            this.uiChk_UseOutputEventLog.Text = "Use Output Event Log";
            this.uiChk_UseOutputEventLog.UseVisualStyleBackColor = true;
            // 
            // uiGbx_UseAutoJobChange
            // 
            this.uiGbx_UseAutoJobChange.Controls.Add(this.uiTxtJobChangeStartIndex);
            this.uiGbx_UseAutoJobChange.Controls.Add(this.label4);
            this.uiGbx_UseAutoJobChange.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGbx_UseAutoJobChange.Location = new System.Drawing.Point(13, 379);
            this.uiGbx_UseAutoJobChange.Margin = new System.Windows.Forms.Padding(4);
            this.uiGbx_UseAutoJobChange.Name = "uiGbx_UseAutoJobChange";
            this.uiGbx_UseAutoJobChange.Padding = new System.Windows.Forms.Padding(4);
            this.uiGbx_UseAutoJobChange.Size = new System.Drawing.Size(353, 63);
            this.uiGbx_UseAutoJobChange.TabIndex = 0;
            this.uiGbx_UseAutoJobChange.TabStop = false;
            this.uiGbx_UseAutoJobChange.Text = "Auto Job Change Settings";
            // 
            // uiTxtJobChangeStartIndex
            // 
            this.uiTxtJobChangeStartIndex.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxtJobChangeStartIndex.Location = new System.Drawing.Point(241, 27);
            this.uiTxtJobChangeStartIndex.Name = "uiTxtJobChangeStartIndex";
            this.uiTxtJobChangeStartIndex.Size = new System.Drawing.Size(100, 26);
            this.uiTxtJobChangeStartIndex.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Location = new System.Drawing.Point(9, 27);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(226, 26);
            this.label4.TabIndex = 0;
            this.label4.Text = "Start Index of Job Name";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtScanIntervalSec);
            this.groupBox1.Controls.Add(this.uiTxtScannerPort);
            this.groupBox1.Controls.Add(this.uiTxtScannerIP);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(13, 41);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(353, 119);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Scanner Settings";
            // 
            // uiTxtScannerPort
            // 
            this.uiTxtScannerPort.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxtScannerPort.Location = new System.Drawing.Point(128, 54);
            this.uiTxtScannerPort.Name = "uiTxtScannerPort";
            this.uiTxtScannerPort.Size = new System.Drawing.Size(213, 26);
            this.uiTxtScannerPort.TabIndex = 1;
            // 
            // uiTxtScannerIP
            // 
            this.uiTxtScannerIP.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxtScannerIP.Location = new System.Drawing.Point(127, 25);
            this.uiTxtScannerIP.Name = "uiTxtScannerIP";
            this.uiTxtScannerIP.Size = new System.Drawing.Size(214, 26);
            this.uiTxtScannerIP.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Location = new System.Drawing.Point(9, 54);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 26);
            this.label3.TabIndex = 0;
            this.label3.Text = "Port";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Location = new System.Drawing.Point(9, 26);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 25);
            this.label5.TabIndex = 0;
            this.label5.Text = "IP Address";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnOK, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCANCEL, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(13, 450);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(353, 43);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // btnOK
            // 
            this.btnOK.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnOK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOK.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOK.ForeColor = System.Drawing.Color.ForestGreen;
            this.btnOK.Location = new System.Drawing.Point(3, 3);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(170, 37);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCANCEL
            // 
            this.btnCANCEL.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCANCEL.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCANCEL.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCANCEL.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCANCEL.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCANCEL.Location = new System.Drawing.Point(179, 3);
            this.btnCANCEL.Name = "btnCANCEL";
            this.btnCANCEL.Size = new System.Drawing.Size(171, 37);
            this.btnCANCEL.TabIndex = 0;
            this.btnCANCEL.Text = "CANCEL";
            this.btnCANCEL.UseVisualStyleBackColor = true;
            this.btnCANCEL.Click += new System.EventHandler(this.btnCANCEL_Click);
            // 
            // label6
            // 
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Location = new System.Drawing.Point(9, 83);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(165, 26);
            this.label6.TabIndex = 0;
            this.label6.Text = "Scan Interval (s)";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtScanIntervalSec
            // 
            this.txtScanIntervalSec.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtScanIntervalSec.Location = new System.Drawing.Point(181, 83);
            this.txtScanIntervalSec.Name = "txtScanIntervalSec";
            this.txtScanIntervalSec.Size = new System.Drawing.Size(160, 26);
            this.txtScanIntervalSec.TabIndex = 1;
            this.txtScanIntervalSec.Text = "5";
            // 
            // SettingsDialog
            // 
            this.AcceptButton = this.btnOK;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.btnCANCEL;
            this.ClientSize = new System.Drawing.Size(383, 507);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.uiChk_UseOutputEventLog);
            this.Controls.Add(this.uiGbx_UseAutoJobChange);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.uiGbx_UseAutoPcbControl);
            this.Controls.Add(this.uiChk_UseInputEventLog);
            this.Controls.Add(this.uiChk_UseScanner);
            this.Controls.Add(this.uiChk_UseAutoJobChange);
            this.Controls.Add(this.uiChk_UseAutoPcbControl);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsDialog";
            this.Text = "Barcode System Settings";
            this.uiGbx_UseAutoPcbControl.ResumeLayout(false);
            this.uiGbx_UseAutoPcbControl.PerformLayout();
            this.uiGbx_UseAutoJobChange.ResumeLayout(false);
            this.uiGbx_UseAutoJobChange.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox uiGbx_UseAutoPcbControl;
        private System.Windows.Forms.TextBox uiTxtBarcodeLength;
        private System.Windows.Forms.TextBox uiTxtBarcodeStartIndex;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox uiChk_UseScanner;
        private System.Windows.Forms.CheckBox uiChk_UseAutoPcbControl;
        private System.Windows.Forms.CheckBox uiChk_UseAutoJobChange;
        private System.Windows.Forms.CheckBox uiChk_UseInputEventLog;
        private System.Windows.Forms.CheckBox uiChk_UseOutputEventLog;
        private System.Windows.Forms.GroupBox uiGbx_UseAutoJobChange;
        private System.Windows.Forms.TextBox uiTxtJobChangeStartIndex;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox uiTxtScannerPort;
        private System.Windows.Forms.TextBox uiTxtScannerIP;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCANCEL;
        private System.Windows.Forms.TextBox txtScanIntervalSec;
        private System.Windows.Forms.Label label6;
    }
}