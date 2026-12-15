namespace EcoScience.View
{
    partial class O2AnalyzerSettingView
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
            this.lblLogInterval = new System.Windows.Forms.Label();
            this.lblAtmosphereIntervalUnit = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.numAtmosphereLogInterval = new System.Windows.Forms.NumericUpDown();
            this.TxtPassword = new System.Windows.Forms.TextBox();
            this.LblPassword = new System.Windows.Forms.Label();
            this.cmbPortName = new System.Windows.Forms.ComboBox();
            this.lblPortName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numAtmosphereLogInterval)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLogInterval
            // 
            this.lblLogInterval.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLogInterval.Location = new System.Drawing.Point(18, 76);
            this.lblLogInterval.Margin = new System.Windows.Forms.Padding(3);
            this.lblLogInterval.Name = "lblLogInterval";
            this.lblLogInterval.Size = new System.Drawing.Size(167, 23);
            this.lblLogInterval.TabIndex = 0;
            this.lblLogInterval.Text = "Log Interval";
            this.lblLogInterval.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAtmosphereIntervalUnit
            // 
            this.lblAtmosphereIntervalUnit.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAtmosphereIntervalUnit.Location = new System.Drawing.Point(317, 76);
            this.lblAtmosphereIntervalUnit.Margin = new System.Windows.Forms.Padding(3);
            this.lblAtmosphereIntervalUnit.Name = "lblAtmosphereIntervalUnit";
            this.lblAtmosphereIntervalUnit.Size = new System.Drawing.Size(30, 23);
            this.lblAtmosphereIntervalUnit.TabIndex = 0;
            this.lblAtmosphereIntervalUnit.Text = "s";
            this.lblAtmosphereIntervalUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(74, 110);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(110, 35);
            this.btnOk.TabIndex = 3;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(201, 110);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 35);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // numAtmosphereLogInterval
            // 
            this.numAtmosphereLogInterval.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numAtmosphereLogInterval.Location = new System.Drawing.Point(191, 76);
            this.numAtmosphereLogInterval.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numAtmosphereLogInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numAtmosphereLogInterval.Name = "numAtmosphereLogInterval";
            this.numAtmosphereLogInterval.Size = new System.Drawing.Size(120, 23);
            this.numAtmosphereLogInterval.TabIndex = 11;
            this.numAtmosphereLogInterval.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // TxtPassword
            // 
            this.TxtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.TxtPassword.Location = new System.Drawing.Point(191, 47);
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.PasswordChar = '*';
            this.TxtPassword.Size = new System.Drawing.Size(156, 23);
            this.TxtPassword.TabIndex = 8;
            this.TxtPassword.Text = "1234";
            // 
            // LblPassword
            // 
            this.LblPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.LblPassword.Location = new System.Drawing.Point(18, 47);
            this.LblPassword.Name = "LblPassword";
            this.LblPassword.Size = new System.Drawing.Size(167, 23);
            this.LblPassword.TabIndex = 7;
            this.LblPassword.Text = "Password";
            this.LblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPortName
            // 
            this.cmbPortName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPortName.FormattingEnabled = true;
            this.cmbPortName.Location = new System.Drawing.Point(191, 18);
            this.cmbPortName.Name = "cmbPortName";
            this.cmbPortName.Size = new System.Drawing.Size(156, 23);
            this.cmbPortName.TabIndex = 1;
            this.cmbPortName.Text = "COM1";
            this.cmbPortName.DropDown += new System.EventHandler(this.cmbPortName_DropDown);
            this.cmbPortName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.cmbPortName_KeyPress);
            // 
            // lblPortName
            // 
            this.lblPortName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPortName.Location = new System.Drawing.Point(18, 18);
            this.lblPortName.Margin = new System.Windows.Forms.Padding(3);
            this.lblPortName.Name = "lblPortName";
            this.lblPortName.Size = new System.Drawing.Size(167, 23);
            this.lblPortName.TabIndex = 0;
            this.lblPortName.Text = "Port Name";
            this.lblPortName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // O2AnalyzerSettingView
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(370, 160);
            this.Controls.Add(this.numAtmosphereLogInterval);
            this.Controls.Add(this.lblPortName);
            this.Controls.Add(this.cmbPortName);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.LblPassword);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.TxtPassword);
            this.Controls.Add(this.lblLogInterval);
            this.Controls.Add(this.lblAtmosphereIntervalUnit);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "O2AnalyzerSettingView";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Settings";
            ((System.ComponentModel.ISupportInitialize)(this.numAtmosphereLogInterval)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLogInterval;
        private System.Windows.Forms.Label lblAtmosphereIntervalUnit;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblPortName;
        private System.Windows.Forms.ComboBox cmbPortName;
        private System.Windows.Forms.TextBox TxtPassword;
        private System.Windows.Forms.Label LblPassword;
        private System.Windows.Forms.NumericUpDown numAtmosphereLogInterval;
    }
}