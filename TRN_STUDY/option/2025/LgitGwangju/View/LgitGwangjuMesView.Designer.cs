namespace LgitGwangju.View
{
    partial class LgitGwangjuMesView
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
            this.grpMesSetting = new System.Windows.Forms.GroupBox();
            this.numResendCount = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.cmbModelIdType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.numReconnectInterval = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.cmbRmsLevel = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbLine = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.chkUseAutoStart = new System.Windows.Forms.CheckBox();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.btnConnect = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtIpAddress = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.rdoActiveMode = new System.Windows.Forms.RadioButton();
            this.rdoPassiveMode = new System.Windows.Forms.RadioButton();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.grpMesSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numResendCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numReconnectInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            // 
            // grpMesSetting
            // 
            this.grpMesSetting.Controls.Add(this.txtPassword);
            this.grpMesSetting.Controls.Add(this.label4);
            this.grpMesSetting.Controls.Add(this.numResendCount);
            this.grpMesSetting.Controls.Add(this.label11);
            this.grpMesSetting.Controls.Add(this.cmbModelIdType);
            this.grpMesSetting.Controls.Add(this.label6);
            this.grpMesSetting.Controls.Add(this.numReconnectInterval);
            this.grpMesSetting.Controls.Add(this.label9);
            this.grpMesSetting.Controls.Add(this.cmbRmsLevel);
            this.grpMesSetting.Controls.Add(this.label12);
            this.grpMesSetting.Controls.Add(this.cmbLine);
            this.grpMesSetting.Controls.Add(this.btnSave);
            this.grpMesSetting.Controls.Add(this.label8);
            this.grpMesSetting.Controls.Add(this.label7);
            this.grpMesSetting.Controls.Add(this.chkUseAutoStart);
            this.grpMesSetting.Controls.Add(this.numTimeout);
            this.grpMesSetting.Controls.Add(this.numPort);
            this.grpMesSetting.Controls.Add(this.btnConnect);
            this.grpMesSetting.Controls.Add(this.label2);
            this.grpMesSetting.Controls.Add(this.txtIpAddress);
            this.grpMesSetting.Controls.Add(this.label1);
            this.grpMesSetting.Controls.Add(this.rdoActiveMode);
            this.grpMesSetting.Controls.Add(this.rdoPassiveMode);
            this.grpMesSetting.Controls.Add(this.label3);
            this.grpMesSetting.Location = new System.Drawing.Point(12, 13);
            this.grpMesSetting.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpMesSetting.Name = "grpMesSetting";
            this.grpMesSetting.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpMesSetting.Size = new System.Drawing.Size(412, 501);
            this.grpMesSetting.TabIndex = 1;
            this.grpMesSetting.TabStop = false;
            this.grpMesSetting.Text = "Communication Setting";
            // 
            // numResendCount
            // 
            this.numResendCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numResendCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numResendCount.Location = new System.Drawing.Point(209, 249);
            this.numResendCount.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numResendCount.Name = "numResendCount";
            this.numResendCount.Size = new System.Drawing.Size(197, 29);
            this.numResendCount.TabIndex = 1038;
            this.numResendCount.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(6, 249);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(197, 29);
            this.label11.TabIndex = 1036;
            this.label11.Text = "Resend Count";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbModelIdType
            // 
            this.cmbModelIdType.BackColor = System.Drawing.Color.White;
            this.cmbModelIdType.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbModelIdType.ForeColor = System.Drawing.Color.Black;
            this.cmbModelIdType.FormattingEnabled = true;
            this.cmbModelIdType.Items.AddRange(new object[] {
            "제품(PRODID)",
            "대제품군(REP_PRODID)"});
            this.cmbModelIdType.Location = new System.Drawing.Point(209, 354);
            this.cmbModelIdType.Name = "cmbModelIdType";
            this.cmbModelIdType.Size = new System.Drawing.Size(197, 29);
            this.cmbModelIdType.TabIndex = 1030;
            this.cmbModelIdType.Text = "제품(PRODID)";
            this.cmbModelIdType.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CmbKeyPress);
            // 
            // label6
            // 
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 354);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(197, 29);
            this.label6.TabIndex = 1029;
            this.label6.Text = "Model ID Type";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numReconnectInterval
            // 
            this.numReconnectInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numReconnectInterval.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numReconnectInterval.Location = new System.Drawing.Point(209, 179);
            this.numReconnectInterval.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numReconnectInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numReconnectInterval.Name = "numReconnectInterval";
            this.numReconnectInterval.Size = new System.Drawing.Size(197, 29);
            this.numReconnectInterval.TabIndex = 1034;
            this.numReconnectInterval.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 179);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(197, 29);
            this.label9.TabIndex = 1033;
            this.label9.Text = "Reconnect Interval (s)";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbRmsLevel
            // 
            this.cmbRmsLevel.BackColor = System.Drawing.Color.White;
            this.cmbRmsLevel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbRmsLevel.ForeColor = System.Drawing.Color.Black;
            this.cmbRmsLevel.FormattingEnabled = true;
            this.cmbRmsLevel.Items.AddRange(new object[] {
            "Lv2",
            "Lv3",
            "Lv4",
            "Lv5"});
            this.cmbRmsLevel.Location = new System.Drawing.Point(209, 284);
            this.cmbRmsLevel.Name = "cmbRmsLevel";
            this.cmbRmsLevel.Size = new System.Drawing.Size(197, 29);
            this.cmbRmsLevel.TabIndex = 1028;
            this.cmbRmsLevel.Text = "Lv2";
            this.cmbRmsLevel.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CmbKeyPress);
            // 
            // label12
            // 
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(6, 214);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(197, 29);
            this.label12.TabIndex = 1035;
            this.label12.Text = "Timeout (ms)";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbLine
            // 
            this.cmbLine.BackColor = System.Drawing.Color.White;
            this.cmbLine.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbLine.ForeColor = System.Drawing.Color.Black;
            this.cmbLine.FormattingEnabled = true;
            this.cmbLine.Items.AddRange(new object[] {
            "라인 정보 활용",
            "Lot ID 활용"});
            this.cmbLine.Location = new System.Drawing.Point(209, 319);
            this.cmbLine.Name = "cmbLine";
            this.cmbLine.Size = new System.Drawing.Size(197, 29);
            this.cmbLine.TabIndex = 1027;
            this.cmbLine.Text = "라인 정보 활용";
            this.cmbLine.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.CmbKeyPress);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(6, 435);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(197, 51);
            this.btnSave.TabIndex = 1028;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label8
            // 
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 319);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(197, 29);
            this.label8.TabIndex = 1006;
            this.label8.Text = "Line";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 284);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(197, 29);
            this.label7.TabIndex = 1004;
            this.label7.Text = "RMS Level";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkUseAutoStart
            // 
            this.chkUseAutoStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkUseAutoStart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUseAutoStart.Location = new System.Drawing.Point(11, 78);
            this.chkUseAutoStart.Name = "chkUseAutoStart";
            this.chkUseAutoStart.Size = new System.Drawing.Size(335, 25);
            this.chkUseAutoStart.TabIndex = 1017;
            this.chkUseAutoStart.Text = "Use Auto Start";
            // 
            // numTimeout
            // 
            this.numTimeout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numTimeout.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numTimeout.Location = new System.Drawing.Point(209, 214);
            this.numTimeout.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.numTimeout.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numTimeout.Name = "numTimeout";
            this.numTimeout.Size = new System.Drawing.Size(197, 29);
            this.numTimeout.TabIndex = 1015;
            this.numTimeout.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // numPort
            // 
            this.numPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPort.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numPort.Location = new System.Drawing.Point(209, 144);
            this.numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(197, 29);
            this.numPort.TabIndex = 1014;
            this.numPort.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.White;
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.Location = new System.Drawing.Point(209, 434);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(197, 51);
            this.btnConnect.TabIndex = 1002;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 144);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(197, 29);
            this.label2.TabIndex = 7;
            this.label2.Text = "Port";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtIpAddress
            // 
            this.txtIpAddress.BackColor = System.Drawing.Color.White;
            this.txtIpAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIpAddress.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIpAddress.ForeColor = System.Drawing.Color.Black;
            this.txtIpAddress.Location = new System.Drawing.Point(209, 109);
            this.txtIpAddress.Name = "txtIpAddress";
            this.txtIpAddress.Size = new System.Drawing.Size(197, 29);
            this.txtIpAddress.TabIndex = 1;
            this.txtIpAddress.Text = "127.0.0.1";
            this.txtIpAddress.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIpAddress_KeyPress);
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(197, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "IP";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // rdoActiveMode
            // 
            this.rdoActiveMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoActiveMode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoActiveMode.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoActiveMode.Location = new System.Drawing.Point(209, 23);
            this.rdoActiveMode.Name = "rdoActiveMode";
            this.rdoActiveMode.Size = new System.Drawing.Size(197, 50);
            this.rdoActiveMode.TabIndex = 1001;
            this.rdoActiveMode.Text = "Active Mode";
            this.rdoActiveMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoActiveMode.UseVisualStyleBackColor = true;
            // 
            // rdoPassiveMode
            // 
            this.rdoPassiveMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoPassiveMode.Checked = true;
            this.rdoPassiveMode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPassiveMode.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoPassiveMode.Location = new System.Drawing.Point(6, 23);
            this.rdoPassiveMode.Name = "rdoPassiveMode";
            this.rdoPassiveMode.Size = new System.Drawing.Size(197, 50);
            this.rdoPassiveMode.TabIndex = 0;
            this.rdoPassiveMode.TabStop = true;
            this.rdoPassiveMode.Text = "Passive Mode";
            this.rdoPassiveMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoPassiveMode.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(400, 29);
            this.label3.TabIndex = 1017;
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 389);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(197, 29);
            this.label4.TabIndex = 1039;
            this.label4.Text = "Password";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.ForeColor = System.Drawing.Color.Black;
            this.txtPassword.Location = new System.Drawing.Point(209, 389);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.Size = new System.Drawing.Size(197, 29);
            this.txtPassword.TabIndex = 1040;
            this.txtPassword.Text = "0000";
            // 
            // LgitGwangjuMesView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(435, 527);
            this.Controls.Add(this.grpMesSetting);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "LgitGwangjuMesView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MES";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MesView_KeyDown);
            this.grpMesSetting.ResumeLayout(false);
            this.grpMesSetting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numResendCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numReconnectInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpMesSetting;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIpAddress;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton rdoActiveMode;
        private System.Windows.Forms.RadioButton rdoPassiveMode;
        private System.Windows.Forms.CheckBox chkUseAutoStart;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cmbLine;
        private System.Windows.Forms.ComboBox cmbRmsLevel;
        private System.Windows.Forms.ComboBox cmbModelIdType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numReconnectInterval;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown numResendCount;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label4;
    }
}