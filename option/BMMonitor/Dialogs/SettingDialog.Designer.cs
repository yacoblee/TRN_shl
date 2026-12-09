namespace RPMS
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
            this.defaultTableLayoutPanel1 = new TsmReference.UI.TTableLayoutPanel();
            this.defaultTableLayoutPanel2 = new TsmReference.UI.TTableLayoutPanel();
            this.btnDefault = new TsmReference.UI.DefaultDefaultButton();
            this.btnCancel = new TsmReference.UI.BtnCancel();
            this.btnAceept = new TsmReference.UI.BtnAccept();
            this.defaultTableLayoutPanel3 = new TsmReference.UI.TTableLayoutPanel();
            this.lblRequestInterval = new TsmReference.TLabel();
            this.lblPortName = new TsmReference.TLabel();
            this.lblPortBaudrate = new TsmReference.TLabel();
            this.lblTimeoutInterval = new TsmReference.TLabel();
            this.cbxPortName = new System.Windows.Forms.ComboBox();
            this.cbxBaudrate = new System.Windows.Forms.ComboBox();
            this.txtTimeoutInterval = new TsmReference.DefaultNumberBox();
            this.txtRequestInterval = new TsmReference.DefaultNumberBox();
            this.lblStopDetectionInterval = new TsmReference.TLabel();
            this.txtStopDetectionInterval = new TsmReference.DefaultNumberBox();
            this.defaultTableLayoutPanel1.SuspendLayout();
            this.defaultTableLayoutPanel2.SuspendLayout();
            this.defaultTableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // defaultTableLayoutPanel1
            // 
            this.defaultTableLayoutPanel1.ColumnCount = 1;
            this.defaultTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.defaultTableLayoutPanel1.Controls.Add(this.defaultTableLayoutPanel2, 0, 1);
            this.defaultTableLayoutPanel1.Controls.Add(this.defaultTableLayoutPanel3, 0, 0);
            this.defaultTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultTableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.defaultTableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.defaultTableLayoutPanel1.Name = "defaultTableLayoutPanel1";
            this.defaultTableLayoutPanel1.RowCount = 2;
            this.defaultTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.defaultTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.defaultTableLayoutPanel1.Size = new System.Drawing.Size(431, 181);
            this.defaultTableLayoutPanel1.TabIndex = 0;
            // 
            // defaultTableLayoutPanel2
            // 
            this.defaultTableLayoutPanel2.ColumnCount = 4;
            this.defaultTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.defaultTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.defaultTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.defaultTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.defaultTableLayoutPanel2.Controls.Add(this.btnDefault, 0, 0);
            this.defaultTableLayoutPanel2.Controls.Add(this.btnCancel, 3, 0);
            this.defaultTableLayoutPanel2.Controls.Add(this.btnAceept, 2, 0);
            this.defaultTableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultTableLayoutPanel2.Location = new System.Drawing.Point(0, 133);
            this.defaultTableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.defaultTableLayoutPanel2.Name = "defaultTableLayoutPanel2";
            this.defaultTableLayoutPanel2.RowCount = 1;
            this.defaultTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.defaultTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.defaultTableLayoutPanel2.Size = new System.Drawing.Size(431, 48);
            this.defaultTableLayoutPanel2.TabIndex = 0;
            // 
            // btnDefault
            // 
            this.btnDefault.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnDefault.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDefault.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnDefault.ForeColor = System.Drawing.Color.Black;
            this.btnDefault.Location = new System.Drawing.Point(3, 3);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(101, 42);
            this.btnDefault.TabIndex = 0;
            this.btnDefault.Text = "DEFAULT";
            this.btnDefault.UseVisualStyleBackColor = true;
            this.btnDefault.Click += new System.EventHandler(this.BtnDefault_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel.Location = new System.Drawing.Point(324, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(104, 42);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // btnAceept
            // 
            this.btnAceept.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAceept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAceept.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAceept.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAceept.ForeColor = System.Drawing.Color.White;
            this.btnAceept.Location = new System.Drawing.Point(217, 3);
            this.btnAceept.Name = "btnAceept";
            this.btnAceept.Size = new System.Drawing.Size(101, 42);
            this.btnAceept.TabIndex = 2;
            this.btnAceept.Text = "ACCEPT";
            this.btnAceept.UseVisualStyleBackColor = false;
            this.btnAceept.Click += new System.EventHandler(this.BtnAceept_Click);
            // 
            // defaultTableLayoutPanel3
            // 
            this.defaultTableLayoutPanel3.ColumnCount = 2;
            this.defaultTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.defaultTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.defaultTableLayoutPanel3.Controls.Add(this.lblRequestInterval, 0, 3);
            this.defaultTableLayoutPanel3.Controls.Add(this.lblPortName, 0, 0);
            this.defaultTableLayoutPanel3.Controls.Add(this.lblPortBaudrate, 0, 1);
            this.defaultTableLayoutPanel3.Controls.Add(this.lblTimeoutInterval, 0, 2);
            this.defaultTableLayoutPanel3.Controls.Add(this.cbxPortName, 1, 0);
            this.defaultTableLayoutPanel3.Controls.Add(this.cbxBaudrate, 1, 1);
            this.defaultTableLayoutPanel3.Controls.Add(this.txtTimeoutInterval, 1, 2);
            this.defaultTableLayoutPanel3.Controls.Add(this.txtRequestInterval, 1, 3);
            this.defaultTableLayoutPanel3.Controls.Add(this.lblStopDetectionInterval, 0, 4);
            this.defaultTableLayoutPanel3.Controls.Add(this.txtStopDetectionInterval, 1, 4);
            this.defaultTableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultTableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.defaultTableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.defaultTableLayoutPanel3.Name = "defaultTableLayoutPanel3";
            this.defaultTableLayoutPanel3.RowCount = 5;
            this.defaultTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0005F));
            this.defaultTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0005F));
            this.defaultTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20.0005F));
            this.defaultTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 19.99851F));
            this.defaultTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.defaultTableLayoutPanel3.Size = new System.Drawing.Size(431, 133);
            this.defaultTableLayoutPanel3.TabIndex = 1;
            // 
            // lblRequestInterval
            // 
            this.lblRequestInterval.AutoSize = true;
            this.lblRequestInterval.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblRequestInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblRequestInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRequestInterval.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRequestInterval.ForeColor = System.Drawing.Color.Black;
            this.lblRequestInterval.Location = new System.Drawing.Point(3, 81);
            this.lblRequestInterval.Margin = new System.Windows.Forms.Padding(3);
            this.lblRequestInterval.Name = "lblRequestInterval";
            this.lblRequestInterval.Size = new System.Drawing.Size(209, 20);
            this.lblRequestInterval.TabIndex = 6;
            this.lblRequestInterval.Text = "REQUEST INTERVAL (s)";
            this.lblRequestInterval.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPortName
            // 
            this.lblPortName.AutoSize = true;
            this.lblPortName.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblPortName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPortName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPortName.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPortName.ForeColor = System.Drawing.Color.Black;
            this.lblPortName.Location = new System.Drawing.Point(3, 3);
            this.lblPortName.Margin = new System.Windows.Forms.Padding(3);
            this.lblPortName.Name = "lblPortName";
            this.lblPortName.Size = new System.Drawing.Size(209, 20);
            this.lblPortName.TabIndex = 0;
            this.lblPortName.Text = "PORT NAME";
            this.lblPortName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPortBaudrate
            // 
            this.lblPortBaudrate.AutoSize = true;
            this.lblPortBaudrate.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblPortBaudrate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPortBaudrate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPortBaudrate.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPortBaudrate.ForeColor = System.Drawing.Color.Black;
            this.lblPortBaudrate.Location = new System.Drawing.Point(3, 29);
            this.lblPortBaudrate.Margin = new System.Windows.Forms.Padding(3);
            this.lblPortBaudrate.Name = "lblPortBaudrate";
            this.lblPortBaudrate.Size = new System.Drawing.Size(209, 20);
            this.lblPortBaudrate.TabIndex = 1;
            this.lblPortBaudrate.Text = "PORT BAUDRATE";
            this.lblPortBaudrate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTimeoutInterval
            // 
            this.lblTimeoutInterval.AutoSize = true;
            this.lblTimeoutInterval.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblTimeoutInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTimeoutInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTimeoutInterval.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTimeoutInterval.ForeColor = System.Drawing.Color.Black;
            this.lblTimeoutInterval.Location = new System.Drawing.Point(3, 55);
            this.lblTimeoutInterval.Margin = new System.Windows.Forms.Padding(3);
            this.lblTimeoutInterval.Name = "lblTimeoutInterval";
            this.lblTimeoutInterval.Size = new System.Drawing.Size(209, 20);
            this.lblTimeoutInterval.TabIndex = 2;
            this.lblTimeoutInterval.Text = "TIMEOUT INTERVAL (s)";
            this.lblTimeoutInterval.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxPortName
            // 
            this.cbxPortName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbxPortName.FormattingEnabled = true;
            this.cbxPortName.Location = new System.Drawing.Point(218, 3);
            this.cbxPortName.Name = "cbxPortName";
            this.cbxPortName.Size = new System.Drawing.Size(210, 20);
            this.cbxPortName.TabIndex = 3;
            // 
            // cbxBaudrate
            // 
            this.cbxBaudrate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbxBaudrate.FormattingEnabled = true;
            this.cbxBaudrate.Items.AddRange(new object[] {
            "9600",
            "19200",
            "57600",
            "115200",
            "200000",
            "250000",
            "400000",
            "500000",
            "1000000"});
            this.cbxBaudrate.Location = new System.Drawing.Point(218, 29);
            this.cbxBaudrate.Name = "cbxBaudrate";
            this.cbxBaudrate.Size = new System.Drawing.Size(210, 20);
            this.cbxBaudrate.TabIndex = 4;
            this.cbxBaudrate.Text = "19200";
            // 
            // txtTimeoutInterval
            // 
            this.txtTimeoutInterval.Decimal = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.txtTimeoutInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimeoutInterval.Double = 3D;
            this.txtTimeoutInterval.Float = 3F;
            this.txtTimeoutInterval.Int = 3;
            this.txtTimeoutInterval.IsDigit = true;
            this.txtTimeoutInterval.IsError = false;
            this.txtTimeoutInterval.Location = new System.Drawing.Point(218, 55);
            this.txtTimeoutInterval.Max = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.txtTimeoutInterval.Min = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtTimeoutInterval.Name = "txtTimeoutInterval";
            this.txtTimeoutInterval.Size = new System.Drawing.Size(210, 21);
            this.txtTimeoutInterval.TabIndex = 5;
            this.txtTimeoutInterval.Text = "3";
            // 
            // txtRequestInterval
            // 
            this.txtRequestInterval.Decimal = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.txtRequestInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRequestInterval.Double = 30D;
            this.txtRequestInterval.Float = 30F;
            this.txtRequestInterval.Int = 30;
            this.txtRequestInterval.IsDigit = true;
            this.txtRequestInterval.IsError = false;
            this.txtRequestInterval.Location = new System.Drawing.Point(218, 81);
            this.txtRequestInterval.Max = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.txtRequestInterval.Min = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtRequestInterval.Name = "txtRequestInterval";
            this.txtRequestInterval.Size = new System.Drawing.Size(210, 21);
            this.txtRequestInterval.TabIndex = 5;
            this.txtRequestInterval.Text = "30";
            // 
            // lblStopDetectionInterval
            // 
            this.lblStopDetectionInterval.AutoSize = true;
            this.lblStopDetectionInterval.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblStopDetectionInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStopDetectionInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStopDetectionInterval.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStopDetectionInterval.ForeColor = System.Drawing.Color.Black;
            this.lblStopDetectionInterval.Location = new System.Drawing.Point(3, 107);
            this.lblStopDetectionInterval.Margin = new System.Windows.Forms.Padding(3);
            this.lblStopDetectionInterval.Name = "lblStopDetectionInterval";
            this.lblStopDetectionInterval.Size = new System.Drawing.Size(209, 23);
            this.lblStopDetectionInterval.TabIndex = 6;
            this.lblStopDetectionInterval.Text = "STOP DETECTION INTERVAL (s)";
            this.lblStopDetectionInterval.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtStopDetectionInterval
            // 
            this.txtStopDetectionInterval.Decimal = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.txtStopDetectionInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtStopDetectionInterval.Double = 60D;
            this.txtStopDetectionInterval.Float = 60F;
            this.txtStopDetectionInterval.Int = 60;
            this.txtStopDetectionInterval.IsDigit = true;
            this.txtStopDetectionInterval.IsError = false;
            this.txtStopDetectionInterval.Location = new System.Drawing.Point(218, 107);
            this.txtStopDetectionInterval.Max = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.txtStopDetectionInterval.Min = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.txtStopDetectionInterval.Name = "txtStopDetectionInterval";
            this.txtStopDetectionInterval.Size = new System.Drawing.Size(210, 21);
            this.txtStopDetectionInterval.TabIndex = 5;
            this.txtStopDetectionInterval.Text = "60";
            // 
            // SettingDialog
            // 
            this.AcceptButton = this.btnAceept;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(431, 181);
            this.Controls.Add(this.defaultTableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingDialog";
            this.Text = "SettingDialog";
            this.defaultTableLayoutPanel1.ResumeLayout(false);
            this.defaultTableLayoutPanel2.ResumeLayout(false);
            this.defaultTableLayoutPanel3.ResumeLayout(false);
            this.defaultTableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private TsmReference.UI.TTableLayoutPanel defaultTableLayoutPanel1;
        private TsmReference.UI.TTableLayoutPanel defaultTableLayoutPanel2;
        private TsmReference.UI.TTableLayoutPanel defaultTableLayoutPanel3;
        private TsmReference.TLabel lblPortName;
        private TsmReference.TLabel lblPortBaudrate;
        private TsmReference.TLabel lblTimeoutInterval;
        private System.Windows.Forms.ComboBox cbxPortName;
        private System.Windows.Forms.ComboBox cbxBaudrate;
        private TsmReference.DefaultNumberBox txtTimeoutInterval;
        private TsmReference.UI.DefaultDefaultButton btnDefault;
        private TsmReference.UI.BtnCancel btnCancel;
        private TsmReference.UI.BtnAccept btnAceept;
        private TsmReference.TLabel lblRequestInterval;
        private TsmReference.DefaultNumberBox txtRequestInterval;
        private TsmReference.TLabel lblStopDetectionInterval;
        private TsmReference.DefaultNumberBox txtStopDetectionInterval;
    }
}