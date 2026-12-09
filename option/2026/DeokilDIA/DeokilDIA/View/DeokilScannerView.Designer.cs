namespace DeokilDIA.View
{
    partial class DeokilScannerView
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.chkUseAutoStart = new System.Windows.Forms.CheckBox();
            this.chkUseBarcode = new System.Windows.Forms.CheckBox();
            this.chkConnectionPerRead = new System.Windows.Forms.CheckBox();
            this.cboScannerProfile = new System.Windows.Forms.ComboBox();
            this.rdoPassiveMode = new System.Windows.Forms.RadioButton();
            this.GrpMesSetting = new System.Windows.Forms.GroupBox();
            this.rdoActiveMode = new System.Windows.Forms.RadioButton();
            this.numReconnectInterval = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.lblProfileRequirement = new System.Windows.Forms.Label();
            this.txtIp = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.GrpMesSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReconnectInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.btnConnect);
            this.groupBox1.Location = new System.Drawing.Point(12, 435);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(313, 90);
            this.groupBox1.TabIndex = 1032;
            this.groupBox1.TabStop = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(6, 23);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(145, 50);
            this.btnSave.TabIndex = 1028;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.BackColor = System.Drawing.Color.White;
            this.btnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnect.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConnect.Location = new System.Drawing.Point(157, 23);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(145, 50);
            this.btnConnect.TabIndex = 1002;
            this.btnConnect.Text = "Connect";
            this.btnConnect.UseVisualStyleBackColor = false;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // chkUseAutoStart
            // 
            this.chkUseAutoStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkUseAutoStart.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUseAutoStart.Location = new System.Drawing.Point(11, 146);
            this.chkUseAutoStart.Name = "chkUseAutoStart";
            this.chkUseAutoStart.Size = new System.Drawing.Size(210, 25);
            this.chkUseAutoStart.TabIndex = 1017;
            this.chkUseAutoStart.Text = "Auto Connect at Startup";
            // 
            // chkUseBarcode
            // 
            this.chkUseBarcode.Checked = true;
            this.chkUseBarcode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseBarcode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkUseBarcode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkUseBarcode.Location = new System.Drawing.Point(11, 113);
            this.chkUseBarcode.Name = "chkUseBarcode";
            this.chkUseBarcode.Size = new System.Drawing.Size(210, 25);
            this.chkUseBarcode.TabIndex = 1029;
            this.chkUseBarcode.Text = "Use Barcode";
            // 
            // rdoPassiveMode
            // 
            this.rdoPassiveMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoPassiveMode.Checked = true;
            this.rdoPassiveMode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoPassiveMode.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoPassiveMode.Location = new System.Drawing.Point(6, 23);
            this.rdoPassiveMode.Name = "rdoPassiveMode";
            this.rdoPassiveMode.Size = new System.Drawing.Size(145, 50);
            this.rdoPassiveMode.TabIndex = 0;
            this.rdoPassiveMode.TabStop = true;
            this.rdoPassiveMode.Text = "PC Server\r\n(Passive)";
            this.rdoPassiveMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoPassiveMode.UseVisualStyleBackColor = true;
            this.rdoPassiveMode.CheckedChanged += new System.EventHandler(this.rdoPassiveMode_CheckedChanged);
            // 
            // GrpMesSetting
            // 
            this.GrpMesSetting.Controls.Add(this.cboScannerProfile);
            this.GrpMesSetting.Controls.Add(this.chkConnectionPerRead);
            this.GrpMesSetting.Controls.Add(this.chkUseAutoStart);
            this.GrpMesSetting.Controls.Add(this.chkUseBarcode);
            this.GrpMesSetting.Controls.Add(this.rdoPassiveMode);
            this.GrpMesSetting.Controls.Add(this.rdoActiveMode);
            this.GrpMesSetting.Controls.Add(this.numReconnectInterval);
            this.GrpMesSetting.Controls.Add(this.label3);
            this.GrpMesSetting.Controls.Add(this.lblProfileRequirement);
            this.GrpMesSetting.Controls.Add(this.txtIp);
            this.GrpMesSetting.Controls.Add(this.label11);
            this.GrpMesSetting.Controls.Add(this.numPort);
            this.GrpMesSetting.Controls.Add(this.label9);
            this.GrpMesSetting.Controls.Add(this.label12);
            this.GrpMesSetting.Location = new System.Drawing.Point(12, 13);
            this.GrpMesSetting.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.GrpMesSetting.Name = "GrpMesSetting";
            this.GrpMesSetting.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.GrpMesSetting.Size = new System.Drawing.Size(313, 414);
            this.GrpMesSetting.TabIndex = 1030;
            this.GrpMesSetting.TabStop = false;
            this.GrpMesSetting.Text = "Barcode Reader";
            // 
            // rdoActiveMode
            // 
            this.rdoActiveMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoActiveMode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.rdoActiveMode.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rdoActiveMode.Location = new System.Drawing.Point(157, 23);
            this.rdoActiveMode.Name = "rdoActiveMode";
            this.rdoActiveMode.Size = new System.Drawing.Size(145, 50);
            this.rdoActiveMode.TabIndex = 1001;
            this.rdoActiveMode.Text = "PC Client\r\n(Active)";
            this.rdoActiveMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoActiveMode.UseVisualStyleBackColor = true;
            // 
            // numReconnectInterval
            // 
            this.numReconnectInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numReconnectInterval.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numReconnectInterval.Location = new System.Drawing.Point(157, 282);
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
            this.label3.Location = new System.Drawing.Point(6, 282);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 29);
            this.label3.TabIndex = 1031;
            this.label3.Text = "Reconnect Interval (s)";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblProfileRequirement
            //
            this.lblProfileRequirement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblProfileRequirement.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProfileRequirement.Location = new System.Drawing.Point(6, 317);
            this.lblProfileRequirement.Name = "lblProfileRequirement";
            this.lblProfileRequirement.Size = new System.Drawing.Size(296, 87);
            this.lblProfileRequirement.TabIndex = 1037;
            this.lblProfileRequirement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtIp
            // 
            this.txtIp.BackColor = System.Drawing.Color.White;
            this.txtIp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIp.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIp.ForeColor = System.Drawing.Color.Black;
            this.txtIp.Location = new System.Drawing.Point(157, 212);
            this.txtIp.Name = "txtIp";
            this.txtIp.Size = new System.Drawing.Size(145, 29);
            this.txtIp.TabIndex = 1;
            this.txtIp.Text = "127.0.0.1";
            this.txtIp.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIp_KeyPress);
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(6, 212);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(145, 29);
            this.label11.TabIndex = 2;
            this.label11.Text = "IP";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numPort
            // 
            this.numPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numPort.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.numPort.Location = new System.Drawing.Point(157, 247);
            this.numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Name = "numPort";
            this.numPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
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
            this.label9.Location = new System.Drawing.Point(6, 247);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(145, 29);
            this.label9.TabIndex = 7;
            this.label9.Text = "Port";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label12
            // 
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(6, 76);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(110, 29);
            this.label12.TabIndex = 1017;
            this.label12.Text = "Input Mode";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkConnectionPerRead
            //
            this.chkConnectionPerRead.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkConnectionPerRead.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkConnectionPerRead.Location = new System.Drawing.Point(11, 179);
            this.chkConnectionPerRead.Name = "chkConnectionPerRead";
            this.chkConnectionPerRead.Size = new System.Drawing.Size(291, 25);
            this.chkConnectionPerRead.TabIndex = 1033;
            this.chkConnectionPerRead.Text = "Reader reconnects per read";
            //
            // cboScannerProfile
            //
            this.cboScannerProfile.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboScannerProfile.DropDownWidth = 285;
            this.cboScannerProfile.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboScannerProfile.FormattingEnabled = true;
            this.cboScannerProfile.Location = new System.Drawing.Point(122, 78);
            this.cboScannerProfile.Name = "cboScannerProfile";
            this.cboScannerProfile.Size = new System.Drawing.Size(180, 25);
            this.cboScannerProfile.TabIndex = 1034;
            this.cboScannerProfile.SelectedIndexChanged += new System.EventHandler(this.cboScannerProfile_SelectedIndexChanged);
            // 
            // DeokilScannerView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(347, 539);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.GrpMesSetting);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(363, 578);
            this.Name = "DeokilScannerView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KEYENCE SR-X100W";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ScannerView_KeyDown);
            this.groupBox1.ResumeLayout(false);
            this.GrpMesSetting.ResumeLayout(false);
            this.GrpMesSetting.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numReconnectInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.CheckBox chkUseAutoStart;
        private System.Windows.Forms.CheckBox chkUseBarcode;
        private System.Windows.Forms.CheckBox chkConnectionPerRead;
        private System.Windows.Forms.ComboBox cboScannerProfile;
        private System.Windows.Forms.RadioButton rdoPassiveMode;
        private System.Windows.Forms.GroupBox GrpMesSetting;
        private System.Windows.Forms.RadioButton rdoActiveMode;
        private System.Windows.Forms.NumericUpDown numReconnectInterval;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblProfileRequirement;
        private System.Windows.Forms.TextBox txtIp;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label12;
    }
}
