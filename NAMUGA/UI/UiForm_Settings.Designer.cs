namespace NAMUGA.UI
{
    partial class UiForm_Settings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed; otherwise, false.
        /// </param>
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
        /// Designer support method.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpMES = new System.Windows.Forms.GroupBox();
            this.chkUseMES = new System.Windows.Forms.CheckBox();
            this.lblServerURL = new System.Windows.Forms.Label();
            this.txtServerURL = new System.Windows.Forms.TextBox();
            this.lblEquipmentIDLane1 = new System.Windows.Forms.Label();
            this.txtEquipmentIDLane1 = new System.Windows.Forms.TextBox();
            this.lblEquipmentIDLane2 = new System.Windows.Forms.Label();
            this.txtEquipmentIDLane2 = new System.Windows.Forms.TextBox();
            this.lblMessageTypeLogin = new System.Windows.Forms.Label();
            this.txtMessageTypeLogin = new System.Windows.Forms.TextBox();
            this.lblMessageTypeEquipmentState = new System.Windows.Forms.Label();
            this.txtMessageTypeEquipmentState = new System.Windows.Forms.TextBox();
            this.lblMessageTypeReflowIn = new System.Windows.Forms.Label();
            this.txtMessageTypeReflowIn = new System.Windows.Forms.TextBox();
            this.lblMessageTypeReflowOut = new System.Windows.Forms.Label();
            this.txtMessageTypeReflowOut = new System.Windows.Forms.TextBox();
            this.grpScanner = new System.Windows.Forms.GroupBox();
            this.lblScannerIPLane1 = new System.Windows.Forms.Label();
            this.txtScannerIPLane1 = new System.Windows.Forms.TextBox();
            this.lblScannerPortLane1 = new System.Windows.Forms.Label();
            this.numScannerPortLane1 = new System.Windows.Forms.NumericUpDown();
            this.lblScannerIPLane2 = new System.Windows.Forms.Label();
            this.txtScannerIPLane2 = new System.Windows.Forms.TextBox();
            this.lblScannerPortLane2 = new System.Windows.Forms.Label();
            this.numScannerPortLane2 = new System.Windows.Forms.NumericUpDown();
            this.btnOK = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpLogin = new System.Windows.Forms.GroupBox();
            this.dtpAutoLogoutTime2 = new System.Windows.Forms.DateTimePicker();
            this.dtpAutoLogoutTime1 = new System.Windows.Forms.DateTimePicker();
            this.numLoginTimeoutHours = new System.Windows.Forms.NumericUpDown();
            this.chkUseScheduledLogout = new System.Windows.Forms.CheckBox();
            this.chkUseLoginTimeout = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblLogDirectory = new System.Windows.Forms.Label();
            this.txtLogDirectory = new System.Windows.Forms.TextBox();
            this.btnLogDirectory = new System.Windows.Forms.Button();
            this.grpMES.SuspendLayout();
            this.grpScanner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScannerPortLane1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScannerPortLane2)).BeginInit();
            this.grpLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLoginTimeoutHours)).BeginInit();
            this.SuspendLayout();
            // 
            // grpMES
            // 
            this.grpMES.Controls.Add(this.btnLogDirectory);
            this.grpMES.Controls.Add(this.lblLogDirectory);
            this.grpMES.Controls.Add(this.txtLogDirectory);
            this.grpMES.Controls.Add(this.chkUseMES);
            this.grpMES.Controls.Add(this.lblServerURL);
            this.grpMES.Controls.Add(this.txtServerURL);
            this.grpMES.Controls.Add(this.lblEquipmentIDLane1);
            this.grpMES.Controls.Add(this.txtEquipmentIDLane1);
            this.grpMES.Controls.Add(this.lblEquipmentIDLane2);
            this.grpMES.Controls.Add(this.txtEquipmentIDLane2);
            this.grpMES.Controls.Add(this.lblMessageTypeLogin);
            this.grpMES.Controls.Add(this.txtMessageTypeLogin);
            this.grpMES.Controls.Add(this.lblMessageTypeEquipmentState);
            this.grpMES.Controls.Add(this.txtMessageTypeEquipmentState);
            this.grpMES.Controls.Add(this.lblMessageTypeReflowIn);
            this.grpMES.Controls.Add(this.txtMessageTypeReflowIn);
            this.grpMES.Controls.Add(this.lblMessageTypeReflowOut);
            this.grpMES.Controls.Add(this.txtMessageTypeReflowOut);
            this.grpMES.Location = new System.Drawing.Point(12, 12);
            this.grpMES.Name = "grpMES";
            this.grpMES.Size = new System.Drawing.Size(650, 262);
            this.grpMES.TabIndex = 0;
            this.grpMES.TabStop = false;
            this.grpMES.Text = "MES Setting";
            // 
            // chkUseMES
            // 
            this.chkUseMES.AutoSize = true;
            this.chkUseMES.Location = new System.Drawing.Point(20, 23);
            this.chkUseMES.Name = "chkUseMES";
            this.chkUseMES.Size = new System.Drawing.Size(77, 16);
            this.chkUseMES.TabIndex = 0;
            this.chkUseMES.Text = "Use MES";
            this.chkUseMES.UseVisualStyleBackColor = true;
            // 
            // lblServerURL
            // 
            this.lblServerURL.AutoSize = true;
            this.lblServerURL.Location = new System.Drawing.Point(18, 47);
            this.lblServerURL.Name = "lblServerURL";
            this.lblServerURL.Size = new System.Drawing.Size(68, 12);
            this.lblServerURL.TabIndex = 1;
            this.lblServerURL.Text = "Server URL";
            // 
            // txtServerURL
            // 
            this.txtServerURL.Location = new System.Drawing.Point(239, 44);
            this.txtServerURL.Name = "txtServerURL";
            this.txtServerURL.Size = new System.Drawing.Size(381, 21);
            this.txtServerURL.TabIndex = 2;
            // 
            // lblEquipmentIDLane1
            // 
            this.lblEquipmentIDLane1.AutoSize = true;
            this.lblEquipmentIDLane1.Location = new System.Drawing.Point(18, 100);
            this.lblEquipmentIDLane1.Name = "lblEquipmentIDLane1";
            this.lblEquipmentIDLane1.Size = new System.Drawing.Size(122, 12);
            this.lblEquipmentIDLane1.TabIndex = 3;
            this.lblEquipmentIDLane1.Text = "Lane 1 Equipment ID";
            // 
            // txtEquipmentIDLane1
            // 
            this.txtEquipmentIDLane1.Location = new System.Drawing.Point(239, 97);
            this.txtEquipmentIDLane1.Name = "txtEquipmentIDLane1";
            this.txtEquipmentIDLane1.Size = new System.Drawing.Size(215, 21);
            this.txtEquipmentIDLane1.TabIndex = 4;
            // 
            // lblEquipmentIDLane2
            // 
            this.lblEquipmentIDLane2.AutoSize = true;
            this.lblEquipmentIDLane2.Location = new System.Drawing.Point(18, 127);
            this.lblEquipmentIDLane2.Name = "lblEquipmentIDLane2";
            this.lblEquipmentIDLane2.Size = new System.Drawing.Size(122, 12);
            this.lblEquipmentIDLane2.TabIndex = 5;
            this.lblEquipmentIDLane2.Text = "Lane 2 Equipment ID";
            // 
            // txtEquipmentIDLane2
            // 
            this.txtEquipmentIDLane2.Location = new System.Drawing.Point(239, 124);
            this.txtEquipmentIDLane2.Name = "txtEquipmentIDLane2";
            this.txtEquipmentIDLane2.Size = new System.Drawing.Size(215, 21);
            this.txtEquipmentIDLane2.TabIndex = 6;
            // 
            // lblMessageTypeLogin
            // 
            this.lblMessageTypeLogin.AutoSize = true;
            this.lblMessageTypeLogin.Location = new System.Drawing.Point(18, 154);
            this.lblMessageTypeLogin.Name = "lblMessageTypeLogin";
            this.lblMessageTypeLogin.Size = new System.Drawing.Size(132, 12);
            this.lblMessageTypeLogin.TabIndex = 7;
            this.lblMessageTypeLogin.Text = "LOGIN Message Type";
            // 
            // txtMessageTypeLogin
            // 
            this.txtMessageTypeLogin.Location = new System.Drawing.Point(239, 151);
            this.txtMessageTypeLogin.Name = "txtMessageTypeLogin";
            this.txtMessageTypeLogin.Size = new System.Drawing.Size(215, 21);
            this.txtMessageTypeLogin.TabIndex = 8;
            // 
            // lblMessageTypeEquipmentState
            // 
            this.lblMessageTypeEquipmentState.AutoSize = true;
            this.lblMessageTypeEquipmentState.Location = new System.Drawing.Point(18, 181);
            this.lblMessageTypeEquipmentState.Name = "lblMessageTypeEquipmentState";
            this.lblMessageTypeEquipmentState.Size = new System.Drawing.Size(213, 12);
            this.lblMessageTypeEquipmentState.TabIndex = 9;
            this.lblMessageTypeEquipmentState.Text = "EQUIPMENT_STATE Message Type";
            // 
            // txtMessageTypeEquipmentState
            // 
            this.txtMessageTypeEquipmentState.Location = new System.Drawing.Point(239, 178);
            this.txtMessageTypeEquipmentState.Name = "txtMessageTypeEquipmentState";
            this.txtMessageTypeEquipmentState.Size = new System.Drawing.Size(215, 21);
            this.txtMessageTypeEquipmentState.TabIndex = 10;
            // 
            // lblMessageTypeReflowIn
            // 
            this.lblMessageTypeReflowIn.AutoSize = true;
            this.lblMessageTypeReflowIn.Location = new System.Drawing.Point(18, 208);
            this.lblMessageTypeReflowIn.Name = "lblMessageTypeReflowIn";
            this.lblMessageTypeReflowIn.Size = new System.Drawing.Size(162, 12);
            this.lblMessageTypeReflowIn.TabIndex = 11;
            this.lblMessageTypeReflowIn.Text = "REFLOW_IN Message Type";
            // 
            // txtMessageTypeReflowIn
            // 
            this.txtMessageTypeReflowIn.Location = new System.Drawing.Point(239, 205);
            this.txtMessageTypeReflowIn.Name = "txtMessageTypeReflowIn";
            this.txtMessageTypeReflowIn.Size = new System.Drawing.Size(215, 21);
            this.txtMessageTypeReflowIn.TabIndex = 12;
            // 
            // lblMessageTypeReflowOut
            // 
            this.lblMessageTypeReflowOut.AutoSize = true;
            this.lblMessageTypeReflowOut.Location = new System.Drawing.Point(18, 235);
            this.lblMessageTypeReflowOut.Name = "lblMessageTypeReflowOut";
            this.lblMessageTypeReflowOut.Size = new System.Drawing.Size(175, 12);
            this.lblMessageTypeReflowOut.TabIndex = 13;
            this.lblMessageTypeReflowOut.Text = "REFLOW_OUT Message Type";
            // 
            // txtMessageTypeReflowOut
            // 
            this.txtMessageTypeReflowOut.Location = new System.Drawing.Point(239, 232);
            this.txtMessageTypeReflowOut.Name = "txtMessageTypeReflowOut";
            this.txtMessageTypeReflowOut.Size = new System.Drawing.Size(215, 21);
            this.txtMessageTypeReflowOut.TabIndex = 14;
            // 
            // grpScanner
            // 
            this.grpScanner.Controls.Add(this.lblScannerIPLane1);
            this.grpScanner.Controls.Add(this.txtScannerIPLane1);
            this.grpScanner.Controls.Add(this.lblScannerPortLane1);
            this.grpScanner.Controls.Add(this.numScannerPortLane1);
            this.grpScanner.Controls.Add(this.lblScannerIPLane2);
            this.grpScanner.Controls.Add(this.txtScannerIPLane2);
            this.grpScanner.Controls.Add(this.lblScannerPortLane2);
            this.grpScanner.Controls.Add(this.numScannerPortLane2);
            this.grpScanner.Location = new System.Drawing.Point(12, 436);
            this.grpScanner.Name = "grpScanner";
            this.grpScanner.Size = new System.Drawing.Size(650, 135);
            this.grpScanner.TabIndex = 1;
            this.grpScanner.TabStop = false;
            this.grpScanner.Text = "Barcode Scanner";
            // 
            // lblScannerIPLane1
            // 
            this.lblScannerIPLane1.AutoSize = true;
            this.lblScannerIPLane1.Location = new System.Drawing.Point(18, 23);
            this.lblScannerIPLane1.Name = "lblScannerIPLane1";
            this.lblScannerIPLane1.Size = new System.Drawing.Size(109, 12);
            this.lblScannerIPLane1.TabIndex = 0;
            this.lblScannerIPLane1.Text = "Lane 1 Scanner IP";
            // 
            // txtScannerIPLane1
            // 
            this.txtScannerIPLane1.Location = new System.Drawing.Point(239, 20);
            this.txtScannerIPLane1.Name = "txtScannerIPLane1";
            this.txtScannerIPLane1.Size = new System.Drawing.Size(215, 21);
            this.txtScannerIPLane1.TabIndex = 1;
            // 
            // lblScannerPortLane1
            // 
            this.lblScannerPortLane1.AutoSize = true;
            this.lblScannerPortLane1.Location = new System.Drawing.Point(20, 49);
            this.lblScannerPortLane1.Name = "lblScannerPortLane1";
            this.lblScannerPortLane1.Size = new System.Drawing.Size(120, 12);
            this.lblScannerPortLane1.TabIndex = 2;
            this.lblScannerPortLane1.Text = "Lane 1 Scanner Port";
            // 
            // numScannerPortLane1
            // 
            this.numScannerPortLane1.Location = new System.Drawing.Point(239, 47);
            this.numScannerPortLane1.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numScannerPortLane1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numScannerPortLane1.Name = "numScannerPortLane1";
            this.numScannerPortLane1.Size = new System.Drawing.Size(215, 21);
            this.numScannerPortLane1.TabIndex = 3;
            this.numScannerPortLane1.Value = new decimal(new int[] {
            9004,
            0,
            0,
            0});
            // 
            // lblScannerIPLane2
            // 
            this.lblScannerIPLane2.AutoSize = true;
            this.lblScannerIPLane2.Location = new System.Drawing.Point(20, 77);
            this.lblScannerIPLane2.Name = "lblScannerIPLane2";
            this.lblScannerIPLane2.Size = new System.Drawing.Size(109, 12);
            this.lblScannerIPLane2.TabIndex = 4;
            this.lblScannerIPLane2.Text = "Lane 2 Scanner IP";
            // 
            // txtScannerIPLane2
            // 
            this.txtScannerIPLane2.Location = new System.Drawing.Point(239, 74);
            this.txtScannerIPLane2.Name = "txtScannerIPLane2";
            this.txtScannerIPLane2.Size = new System.Drawing.Size(215, 21);
            this.txtScannerIPLane2.TabIndex = 5;
            // 
            // lblScannerPortLane2
            // 
            this.lblScannerPortLane2.AutoSize = true;
            this.lblScannerPortLane2.Location = new System.Drawing.Point(18, 103);
            this.lblScannerPortLane2.Name = "lblScannerPortLane2";
            this.lblScannerPortLane2.Size = new System.Drawing.Size(120, 12);
            this.lblScannerPortLane2.TabIndex = 6;
            this.lblScannerPortLane2.Text = "Lane 2 Scanner Port";
            // 
            // numScannerPortLane2
            // 
            this.numScannerPortLane2.Location = new System.Drawing.Point(239, 101);
            this.numScannerPortLane2.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numScannerPortLane2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numScannerPortLane2.Name = "numScannerPortLane2";
            this.numScannerPortLane2.Size = new System.Drawing.Size(215, 21);
            this.numScannerPortLane2.TabIndex = 7;
            this.numScannerPortLane2.Value = new decimal(new int[] {
            9004,
            0,
            0,
            0});
            // 
            // btnOK
            // 
            this.btnOK.Location = new System.Drawing.Point(472, 577);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(90, 30);
            this.btnOK.TabIndex = 2;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(574, 577);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // grpLogin
            // 
            this.grpLogin.Controls.Add(this.dtpAutoLogoutTime2);
            this.grpLogin.Controls.Add(this.dtpAutoLogoutTime1);
            this.grpLogin.Controls.Add(this.numLoginTimeoutHours);
            this.grpLogin.Controls.Add(this.chkUseScheduledLogout);
            this.grpLogin.Controls.Add(this.chkUseLoginTimeout);
            this.grpLogin.Controls.Add(this.label2);
            this.grpLogin.Controls.Add(this.label3);
            this.grpLogin.Controls.Add(this.label4);
            this.grpLogin.Location = new System.Drawing.Point(12, 280);
            this.grpLogin.Name = "grpLogin";
            this.grpLogin.Size = new System.Drawing.Size(650, 152);
            this.grpLogin.TabIndex = 8;
            this.grpLogin.TabStop = false;
            this.grpLogin.Text = "MES Login";
            // 
            // dtpAutoLogoutTime2
            // 
            this.dtpAutoLogoutTime2.CustomFormat = "HH:mm";
            this.dtpAutoLogoutTime2.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAutoLogoutTime2.Location = new System.Drawing.Point(239, 125);
            this.dtpAutoLogoutTime2.Name = "dtpAutoLogoutTime2";
            this.dtpAutoLogoutTime2.ShowUpDown = true;
            this.dtpAutoLogoutTime2.Size = new System.Drawing.Size(215, 21);
            this.dtpAutoLogoutTime2.TabIndex = 20;
            // 
            // dtpAutoLogoutTime1
            // 
            this.dtpAutoLogoutTime1.CustomFormat = "HH:mm";
            this.dtpAutoLogoutTime1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAutoLogoutTime1.Location = new System.Drawing.Point(239, 95);
            this.dtpAutoLogoutTime1.Name = "dtpAutoLogoutTime1";
            this.dtpAutoLogoutTime1.ShowUpDown = true;
            this.dtpAutoLogoutTime1.Size = new System.Drawing.Size(215, 21);
            this.dtpAutoLogoutTime1.TabIndex = 19;
            // 
            // numLoginTimeoutHours
            // 
            this.numLoginTimeoutHours.Location = new System.Drawing.Point(239, 45);
            this.numLoginTimeoutHours.Maximum = new decimal(new int[] {
            24,
            0,
            0,
            0});
            this.numLoginTimeoutHours.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLoginTimeoutHours.Name = "numLoginTimeoutHours";
            this.numLoginTimeoutHours.Size = new System.Drawing.Size(215, 21);
            this.numLoginTimeoutHours.TabIndex = 18;
            this.numLoginTimeoutHours.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            // 
            // chkUseScheduledLogout
            // 
            this.chkUseScheduledLogout.AutoSize = true;
            this.chkUseScheduledLogout.Location = new System.Drawing.Point(20, 74);
            this.chkUseScheduledLogout.Name = "chkUseScheduledLogout";
            this.chkUseScheduledLogout.Size = new System.Drawing.Size(126, 16);
            this.chkUseScheduledLogout.TabIndex = 17;
            this.chkUseScheduledLogout.Text = "Scheduled Logout";
            this.chkUseScheduledLogout.UseVisualStyleBackColor = true;
            this.chkUseScheduledLogout.CheckedChanged += new System.EventHandler(this.chkUseScheduledLogout_CheckedChanged);
            // 
            // chkUseLoginTimeout
            // 
            this.chkUseLoginTimeout.AutoSize = true;
            this.chkUseLoginTimeout.Location = new System.Drawing.Point(20, 23);
            this.chkUseLoginTimeout.Name = "chkUseLoginTimeout";
            this.chkUseLoginTimeout.Size = new System.Drawing.Size(105, 16);
            this.chkUseLoginTimeout.TabIndex = 15;
            this.chkUseLoginTimeout.Text = "Login Timeout";
            this.chkUseLoginTimeout.UseVisualStyleBackColor = true;
            this.chkUseLoginTimeout.CheckedChanged += new System.EventHandler(this.chkUseLoginTimeout_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 47);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 12);
            this.label2.TabIndex = 2;
            this.label2.Text = "Timeout Hours";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 101);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 12);
            this.label3.TabIndex = 4;
            this.label3.Text = "Logout Time 1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 128);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 12);
            this.label4.TabIndex = 6;
            this.label4.Text = "Logout Time 2";
            // 
            // lblLogDirectory
            // 
            this.lblLogDirectory.AutoSize = true;
            this.lblLogDirectory.Location = new System.Drawing.Point(18, 73);
            this.lblLogDirectory.Name = "lblLogDirectory";
            this.lblLogDirectory.Size = new System.Drawing.Size(80, 12);
            this.lblLogDirectory.TabIndex = 15;
            this.lblLogDirectory.Text = "Log Directory";
            // 
            // txtLogDirectory
            // 
            this.txtLogDirectory.Location = new System.Drawing.Point(239, 70);
            this.txtLogDirectory.Name = "txtLogDirectory";
            this.txtLogDirectory.Size = new System.Drawing.Size(286, 21);
            this.txtLogDirectory.TabIndex = 16;
            // 
            // btnLogDirectory
            // 
            this.btnLogDirectory.Location = new System.Drawing.Point(531, 70);
            this.btnLogDirectory.Name = "btnLogDirectory";
            this.btnLogDirectory.Size = new System.Drawing.Size(89, 21);
            this.btnLogDirectory.TabIndex = 17;
            this.btnLogDirectory.Text = "Browse...";
            this.btnLogDirectory.UseVisualStyleBackColor = true;
            this.btnLogDirectory.Click += new System.EventHandler(this.btnLogDirectory_Click);
            // 
            // UiForm_Settings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(674, 615);
            this.Controls.Add(this.grpLogin);
            this.Controls.Add(this.grpMES);
            this.Controls.Add(this.grpScanner);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UiForm_Settings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NAMUGA Setting";
            this.grpMES.ResumeLayout(false);
            this.grpMES.PerformLayout();
            this.grpScanner.ResumeLayout(false);
            this.grpScanner.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScannerPortLane1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScannerPortLane2)).EndInit();
            this.grpLogin.ResumeLayout(false);
            this.grpLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLoginTimeoutHours)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion


        private System.Windows.Forms.GroupBox grpMES;

        private System.Windows.Forms.CheckBox chkUseMES;

        private System.Windows.Forms.Label lblServerURL;
        private System.Windows.Forms.TextBox txtServerURL;

        private System.Windows.Forms.Label lblEquipmentIDLane1;
        private System.Windows.Forms.TextBox txtEquipmentIDLane1;

        private System.Windows.Forms.Label lblEquipmentIDLane2;
        private System.Windows.Forms.TextBox txtEquipmentIDLane2;

        private System.Windows.Forms.Label lblMessageTypeLogin;
        private System.Windows.Forms.TextBox txtMessageTypeLogin;

        private System.Windows.Forms.Label lblMessageTypeEquipmentState;
        private System.Windows.Forms.TextBox txtMessageTypeEquipmentState;

        private System.Windows.Forms.Label lblMessageTypeReflowIn;
        private System.Windows.Forms.TextBox txtMessageTypeReflowIn;

        private System.Windows.Forms.Label lblMessageTypeReflowOut;
        private System.Windows.Forms.TextBox txtMessageTypeReflowOut;


        private System.Windows.Forms.GroupBox grpScanner;

        private System.Windows.Forms.Label lblScannerIPLane1;
        private System.Windows.Forms.TextBox txtScannerIPLane1;

        private System.Windows.Forms.Label lblScannerPortLane1;
        private System.Windows.Forms.NumericUpDown numScannerPortLane1;

        private System.Windows.Forms.Label lblScannerIPLane2;
        private System.Windows.Forms.TextBox txtScannerIPLane2;

        private System.Windows.Forms.Label lblScannerPortLane2;
        private System.Windows.Forms.NumericUpDown numScannerPortLane2;


        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpLogin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkUseLoginTimeout;
        private System.Windows.Forms.CheckBox chkUseScheduledLogout;
        private System.Windows.Forms.DateTimePicker dtpAutoLogoutTime2;
        private System.Windows.Forms.DateTimePicker dtpAutoLogoutTime1;
        private System.Windows.Forms.NumericUpDown numLoginTimeoutHours;
        private System.Windows.Forms.Button btnLogDirectory;
        private System.Windows.Forms.Label lblLogDirectory;
        private System.Windows.Forms.TextBox txtLogDirectory;
    }
}