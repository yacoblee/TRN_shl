namespace IljinElectronicsIcheon.View
{
    partial class IljinMesView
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
            this.cmbSide = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtEquipmentId = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.chkUseAutoStart = new System.Windows.Forms.CheckBox();
            this.chkUseMes = new System.Windows.Forms.CheckBox();
            this.rdoPassiveMode = new System.Windows.Forms.RadioButton();
            this.rdoActiveMode = new System.Windows.Forms.RadioButton();
            this.numReconnectInterval = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.numResendCount = new System.Windows.Forms.NumericUpDown();
            this.label11 = new System.Windows.Forms.Label();
            this.numTimeout = new System.Windows.Forms.NumericUpDown();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.grpMesSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReconnectInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numResendCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // GrpMesSetting
            // 
            this.grpMesSetting.Controls.Add(this.cmbSide);
            this.grpMesSetting.Controls.Add(this.label5);
            this.grpMesSetting.Controls.Add(this.txtEquipmentId);
            this.grpMesSetting.Controls.Add(this.label10);
            this.grpMesSetting.Controls.Add(this.chkUseAutoStart);
            this.grpMesSetting.Controls.Add(this.chkUseMes);
            this.grpMesSetting.Controls.Add(this.rdoPassiveMode);
            this.grpMesSetting.Controls.Add(this.rdoActiveMode);
            this.grpMesSetting.Controls.Add(this.numReconnectInterval);
            this.grpMesSetting.Controls.Add(this.label3);
            this.grpMesSetting.Controls.Add(this.txtIp);
            this.grpMesSetting.Controls.Add(this.numResendCount);
            this.grpMesSetting.Controls.Add(this.label11);
            this.grpMesSetting.Controls.Add(this.numTimeout);
            this.grpMesSetting.Controls.Add(this.numPort);
            this.grpMesSetting.Controls.Add(this.label9);
            this.grpMesSetting.Controls.Add(this.label2);
            this.grpMesSetting.Controls.Add(this.label4);
            this.grpMesSetting.Controls.Add(this.label1);
            this.grpMesSetting.Controls.Add(this.label12);
            this.grpMesSetting.Location = new System.Drawing.Point(12, 13);
            this.grpMesSetting.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpMesSetting.Name = "GrpMesSetting";
            this.grpMesSetting.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpMesSetting.Size = new System.Drawing.Size(313, 390);
            this.grpMesSetting.TabIndex = 25;
            this.grpMesSetting.TabStop = false;
            this.grpMesSetting.Text = "Server";
            // 
            // CmbSide
            // 
            this.cmbSide.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbSide.FormattingEnabled = true;
            this.cmbSide.Items.AddRange(new object[] {
            "TOP",
            "BOT"});
            this.cmbSide.Location = new System.Drawing.Point(157, 351);
            this.cmbSide.Name = "CmbSide";
            this.cmbSide.Size = new System.Drawing.Size(145, 29);
            this.cmbSide.TabIndex = 1043;
            this.cmbSide.Text = "TOP";
            this.cmbSide.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbSide_KeyPress);
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 351);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 29);
            this.label5.TabIndex = 1042;
            this.label5.Text = "Side";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtEquipmentId
            // 
            this.txtEquipmentId.BackColor = System.Drawing.Color.White;
            this.txtEquipmentId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEquipmentId.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentId.ForeColor = System.Drawing.Color.Black;
            this.txtEquipmentId.Location = new System.Drawing.Point(157, 316);
            this.txtEquipmentId.Name = "TxtEquipmentId";
            this.txtEquipmentId.Size = new System.Drawing.Size(145, 29);
            this.txtEquipmentId.TabIndex = 1039;
            this.txtEquipmentId.Text = "L1250";
            // 
            // label10
            // 
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(6, 316);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(145, 29);
            this.label10.TabIndex = 1040;
            this.label10.Text = "Equipment ID";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ChkUseAutoStart
            // 
            this.chkUseAutoStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkUseAutoStart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUseAutoStart.Location = new System.Drawing.Point(11, 78);
            this.chkUseAutoStart.Name = "ChkUseAutoStart";
            this.chkUseAutoStart.Size = new System.Drawing.Size(210, 25);
            this.chkUseAutoStart.TabIndex = 1017;
            this.chkUseAutoStart.Text = "Use Auto Start";
            // 
            // ChkUseMes
            // 
            this.chkUseMes.Checked = true;
            this.chkUseMes.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseMes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkUseMes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUseMes.Location = new System.Drawing.Point(11, 111);
            this.chkUseMes.Name = "ChkUseMes";
            this.chkUseMes.Size = new System.Drawing.Size(210, 25);
            this.chkUseMes.TabIndex = 1029;
            this.chkUseMes.Text = "Use Mes";
            // 
            // RdoPassiveMode
            // 
            this.rdoPassiveMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoPassiveMode.Checked = true;
            this.rdoPassiveMode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPassiveMode.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoPassiveMode.Location = new System.Drawing.Point(6, 23);
            this.rdoPassiveMode.Name = "RdoPassiveMode";
            this.rdoPassiveMode.Size = new System.Drawing.Size(145, 50);
            this.rdoPassiveMode.TabIndex = 0;
            this.rdoPassiveMode.TabStop = true;
            this.rdoPassiveMode.Text = "Passive Mode";
            this.rdoPassiveMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoPassiveMode.UseVisualStyleBackColor = true;
            // 
            // RdoActiveMode
            // 
            this.rdoActiveMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoActiveMode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoActiveMode.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoActiveMode.Location = new System.Drawing.Point(157, 23);
            this.rdoActiveMode.Name = "RdoActiveMode";
            this.rdoActiveMode.Size = new System.Drawing.Size(145, 50);
            this.rdoActiveMode.TabIndex = 1001;
            this.rdoActiveMode.Text = "Active Mode";
            this.rdoActiveMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoActiveMode.UseVisualStyleBackColor = true;
            // 
            // NumReconnectInterval
            // 
            this.numReconnectInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numReconnectInterval.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numReconnectInterval.Location = new System.Drawing.Point(157, 211);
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
            this.numReconnectInterval.Name = "NumReconnectInterval";
            this.numReconnectInterval.Size = new System.Drawing.Size(145, 29);
            this.numReconnectInterval.TabIndex = 1032;
            this.numReconnectInterval.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 211);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 29);
            this.label3.TabIndex = 1031;
            this.label3.Text = "Reconnect Interval (s)";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtIp
            // 
            this.txtIp.BackColor = System.Drawing.Color.White;
            this.txtIp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIp.ForeColor = System.Drawing.Color.Black;
            this.txtIp.Location = new System.Drawing.Point(157, 141);
            this.txtIp.Name = "TxtIp";
            this.txtIp.Size = new System.Drawing.Size(145, 29);
            this.txtIp.TabIndex = 1;
            this.txtIp.Text = "127.0.0.1";
            this.txtIp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIp_KeyPress);
            // 
            // NumResendCount
            // 
            this.numResendCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numResendCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numResendCount.Location = new System.Drawing.Point(157, 281);
            this.numResendCount.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numResendCount.Name = "NumResendCount";
            this.numResendCount.Size = new System.Drawing.Size(145, 29);
            this.numResendCount.TabIndex = 1016;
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
            this.label11.Location = new System.Drawing.Point(6, 141);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(145, 29);
            this.label11.TabIndex = 2;
            this.label11.Text = "IP";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumTimeout
            // 
            this.numTimeout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numTimeout.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numTimeout.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numTimeout.Location = new System.Drawing.Point(157, 246);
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
            this.numTimeout.Name = "NumTimeout";
            this.numTimeout.Size = new System.Drawing.Size(145, 29);
            this.numTimeout.TabIndex = 1015;
            this.numTimeout.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // NumPort
            // 
            this.numPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPort.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numPort.Location = new System.Drawing.Point(157, 176);
            this.numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Name = "NumPort";
            this.numPort.Size = new System.Drawing.Size(145, 29);
            this.numPort.TabIndex = 1014;
            this.numPort.Value = new decimal(new int[] {
            9004,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 176);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(145, 29);
            this.label9.TabIndex = 7;
            this.label9.Text = "Port";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 281);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 29);
            this.label2.TabIndex = 1013;
            this.label2.Text = "Resend Count";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 246);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 29);
            this.label4.TabIndex = 1011;
            this.label4.Text = "Timeout (ms)";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 109);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 29);
            this.label1.TabIndex = 1030;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(6, 76);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(296, 29);
            this.label12.TabIndex = 1017;
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.White;
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.Location = new System.Drawing.Point(157, 23);
            this.btnConnect.Name = "BtnConnect";
            this.btnConnect.Size = new System.Drawing.Size(145, 50);
            this.btnConnect.TabIndex = 1002;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // BtnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(6, 23);
            this.btnSave.Name = "BtnSave";
            this.btnSave.Size = new System.Drawing.Size(145, 50);
            this.btnSave.TabIndex = 1028;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.btnConnect);
            this.groupBox1.Location = new System.Drawing.Point(12, 411);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(313, 90);
            this.groupBox1.TabIndex = 1029;
            this.groupBox1.TabStop = false;
            // 
            // IljinMesView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(343, 512);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpMesSetting);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(359, 551);
            this.Name = "IljinMesView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MES";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MesView_KeyDown);
            this.grpMesSetting.ResumeLayout(false);
            this.grpMesSetting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReconnectInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numResendCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.GroupBox grpMesSetting;
        private System.Windows.Forms.TextBox txtEquipmentId;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.CheckBox chkUseAutoStart;
        private System.Windows.Forms.CheckBox chkUseMes;
        private System.Windows.Forms.RadioButton rdoPassiveMode;
        private System.Windows.Forms.RadioButton rdoActiveMode;
        private System.Windows.Forms.NumericUpDown numReconnectInterval;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.NumericUpDown numResendCount;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numTimeout;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbSide;
    }
}