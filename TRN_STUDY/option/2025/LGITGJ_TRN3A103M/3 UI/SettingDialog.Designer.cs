namespace LGITGJ_TRN3A103M._3_UI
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
            this.BtnOk = new System.Windows.Forms.Button();
            this.UiBtnCancel = new System.Windows.Forms.Button();
            this.UiPanel = new System.Windows.Forms.TableLayoutPanel();
            this.UiLblIpAddress = new System.Windows.Forms.Label();
            this.uiConnectionTimeout = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.UiScannerIP = new System.Windows.Forms.TextBox();
            this.UiScannerPort = new System.Windows.Forms.NumericUpDown();
            this.uiScannerConnectionTimeout = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.UiMesIP = new System.Windows.Forms.TextBox();
            this.UiMesConnectionTimeout = new System.Windows.Forms.NumericUpDown();
            this.UiMesPort = new System.Windows.Forms.NumericUpDown();
            this.UiMesReplyTimeout = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.UiPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UiScannerPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiScannerConnectionTimeout)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UiMesConnectionTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UiMesPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UiMesReplyTimeout)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.BtnOk, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.UiBtnCancel, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 516);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(567, 53);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // BtnOk
            // 
            this.BtnOk.BackColor = System.Drawing.Color.LightGreen;
            this.BtnOk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnOk.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnOk.ForeColor = System.Drawing.Color.Black;
            this.BtnOk.Location = new System.Drawing.Point(3, 3);
            this.BtnOk.Name = "BtnOk";
            this.BtnOk.Size = new System.Drawing.Size(277, 47);
            this.BtnOk.TabIndex = 0;
            this.BtnOk.Text = "OK";
            this.BtnOk.UseVisualStyleBackColor = false;
            this.BtnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // UiBtnCancel
            // 
            this.UiBtnCancel.BackColor = System.Drawing.Color.LightCoral;
            this.UiBtnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiBtnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.UiBtnCancel.Location = new System.Drawing.Point(286, 3);
            this.UiBtnCancel.Name = "UiBtnCancel";
            this.UiBtnCancel.Size = new System.Drawing.Size(278, 47);
            this.UiBtnCancel.TabIndex = 0;
            this.UiBtnCancel.Text = "CANCEL";
            this.UiBtnCancel.UseVisualStyleBackColor = false;
            this.UiBtnCancel.Click += new System.EventHandler(this.UiBtnCancel_Click);
            // 
            // UiPanel
            // 
            this.UiPanel.ColumnCount = 2;
            this.UiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.UiPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.UiPanel.Controls.Add(this.UiLblIpAddress, 0, 0);
            this.UiPanel.Controls.Add(this.uiConnectionTimeout, 0, 2);
            this.UiPanel.Controls.Add(this.label5, 0, 1);
            this.UiPanel.Controls.Add(this.UiScannerIP, 1, 0);
            this.UiPanel.Controls.Add(this.UiScannerPort, 1, 1);
            this.UiPanel.Controls.Add(this.uiScannerConnectionTimeout, 1, 2);
            this.UiPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiPanel.Location = new System.Drawing.Point(10, 29);
            this.UiPanel.Name = "UiPanel";
            this.UiPanel.RowCount = 4;
            this.UiPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.UiPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.UiPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.UiPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.UiPanel.Size = new System.Drawing.Size(496, 157);
            this.UiPanel.TabIndex = 1;
            // 
            // UiLblIpAddress
            // 
            this.UiLblIpAddress.AutoSize = true;
            this.UiLblIpAddress.BackColor = System.Drawing.Color.LightSteelBlue;
            this.UiLblIpAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiLblIpAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.UiLblIpAddress.Location = new System.Drawing.Point(3, 3);
            this.UiLblIpAddress.Margin = new System.Windows.Forms.Padding(3);
            this.UiLblIpAddress.Name = "UiLblIpAddress";
            this.UiLblIpAddress.Size = new System.Drawing.Size(242, 24);
            this.UiLblIpAddress.TabIndex = 0;
            this.UiLblIpAddress.Text = "IP Address";
            // 
            // uiConnectionTimeout
            // 
            this.uiConnectionTimeout.AutoSize = true;
            this.uiConnectionTimeout.BackColor = System.Drawing.Color.LightSteelBlue;
            this.uiConnectionTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiConnectionTimeout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiConnectionTimeout.Location = new System.Drawing.Point(3, 63);
            this.uiConnectionTimeout.Margin = new System.Windows.Forms.Padding(3);
            this.uiConnectionTimeout.Name = "uiConnectionTimeout";
            this.uiConnectionTimeout.Size = new System.Drawing.Size(242, 24);
            this.uiConnectionTimeout.TabIndex = 0;
            this.uiConnectionTimeout.Text = "Connection Timeout";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(3, 33);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(242, 24);
            this.label5.TabIndex = 1;
            this.label5.Text = "Port Number";
            // 
            // UiScannerIP
            // 
            this.UiScannerIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiScannerIP.Location = new System.Drawing.Point(251, 3);
            this.UiScannerIP.Name = "UiScannerIP";
            this.UiScannerIP.Size = new System.Drawing.Size(242, 26);
            this.UiScannerIP.TabIndex = 2;
            // 
            // UiScannerPort
            // 
            this.UiScannerPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiScannerPort.Location = new System.Drawing.Point(251, 33);
            this.UiScannerPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.UiScannerPort.Name = "UiScannerPort";
            this.UiScannerPort.Size = new System.Drawing.Size(242, 26);
            this.UiScannerPort.TabIndex = 3;
            // 
            // uiScannerConnectionTimeout
            // 
            this.uiScannerConnectionTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiScannerConnectionTimeout.Location = new System.Drawing.Point(251, 63);
            this.uiScannerConnectionTimeout.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.uiScannerConnectionTimeout.Name = "uiScannerConnectionTimeout";
            this.uiScannerConnectionTimeout.Size = new System.Drawing.Size(242, 26);
            this.uiScannerConnectionTimeout.TabIndex = 4;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label6, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label7, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label9, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.UiMesIP, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.UiMesConnectionTimeout, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.UiMesPort, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.UiMesReplyTimeout, 1, 3);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(10, 29);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 5;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(489, 185);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(3, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(238, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP Address";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(3, 63);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(238, 24);
            this.label6.TabIndex = 0;
            this.label6.Text = "Connection Timeout";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(3, 93);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(238, 24);
            this.label7.TabIndex = 0;
            this.label7.Text = "Reply Timeout";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BackColor = System.Drawing.Color.LightSteelBlue;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(3, 33);
            this.label9.Margin = new System.Windows.Forms.Padding(3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(238, 24);
            this.label9.TabIndex = 1;
            this.label9.Text = "Port Number";
            // 
            // UiMesIP
            // 
            this.UiMesIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiMesIP.Location = new System.Drawing.Point(247, 3);
            this.UiMesIP.Name = "UiMesIP";
            this.UiMesIP.Size = new System.Drawing.Size(239, 26);
            this.UiMesIP.TabIndex = 2;
            // 
            // UiMesConnectionTimeout
            // 
            this.UiMesConnectionTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiMesConnectionTimeout.Location = new System.Drawing.Point(247, 63);
            this.UiMesConnectionTimeout.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.UiMesConnectionTimeout.Name = "UiMesConnectionTimeout";
            this.UiMesConnectionTimeout.Size = new System.Drawing.Size(239, 26);
            this.UiMesConnectionTimeout.TabIndex = 3;
            // 
            // UiMesPort
            // 
            this.UiMesPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiMesPort.Location = new System.Drawing.Point(247, 33);
            this.UiMesPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.UiMesPort.Name = "UiMesPort";
            this.UiMesPort.Size = new System.Drawing.Size(239, 26);
            this.UiMesPort.TabIndex = 3;
            // 
            // UiMesReplyTimeout
            // 
            this.UiMesReplyTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.UiMesReplyTimeout.Location = new System.Drawing.Point(247, 93);
            this.UiMesReplyTimeout.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.UiMesReplyTimeout.Name = "UiMesReplyTimeout";
            this.UiMesReplyTimeout.Size = new System.Drawing.Size(239, 26);
            this.UiMesReplyTimeout.TabIndex = 3;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.UiPanel);
            this.groupBox1.Location = new System.Drawing.Point(34, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(10);
            this.groupBox1.Size = new System.Drawing.Size(516, 196);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SCANNER";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.tableLayoutPanel2);
            this.groupBox2.Location = new System.Drawing.Point(44, 265);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(10);
            this.groupBox2.Size = new System.Drawing.Size(509, 224);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "MES";
            // 
            // SettingDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(597, 584);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "SettingDialog";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "SettingDialog";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.UiPanel.ResumeLayout(false);
            this.UiPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UiScannerPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.uiScannerConnectionTimeout)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UiMesConnectionTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UiMesPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UiMesReplyTimeout)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button BtnOk;
        private System.Windows.Forms.Button UiBtnCancel;
        private System.Windows.Forms.TableLayoutPanel UiPanel;
        private System.Windows.Forms.Label UiLblIpAddress;
        private System.Windows.Forms.Label uiConnectionTimeout;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox UiScannerIP;
        private System.Windows.Forms.NumericUpDown UiScannerPort;
        private System.Windows.Forms.TextBox UiMesIP;
        private System.Windows.Forms.NumericUpDown UiMesConnectionTimeout;
        private System.Windows.Forms.NumericUpDown UiMesPort;
        private System.Windows.Forms.NumericUpDown UiMesReplyTimeout;
        private System.Windows.Forms.NumericUpDown uiScannerConnectionTimeout;
    }
}