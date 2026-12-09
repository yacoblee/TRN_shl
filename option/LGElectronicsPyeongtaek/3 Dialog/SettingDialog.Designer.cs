namespace LGEPyeongTaek._3_Dialog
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
            this.btnAccept = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.TxtIpAddress = new System.Windows.Forms.TextBox();
            this.TxtPort = new System.Windows.Forms.TextBox();
            this.TxtLine = new System.Windows.Forms.TextBox();
            this.TxtLane = new System.Windows.Forms.TextBox();
            this.CmbWorkplace = new System.Windows.Forms.ComboBox();
            this.ChkUseJobChange = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.NumRecipeChangeTimeout = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.NumS6F14Timeout = new System.Windows.Forms.NumericUpDown();
            this.LblCommunicationCheckIntervalSeconds = new System.Windows.Forms.Label();
            this.NumCommunicationCheckIntervalSeconds = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumRecipeChangeTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumS6F14Timeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumCommunicationCheckIntervalSeconds)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 214F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 214F));
            this.tableLayoutPanel1.Controls.Add(this.btnAccept, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCancel, 2, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(21, 423);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(577, 74);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnAccept
            // 
            this.btnAccept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAccept.Location = new System.Drawing.Point(153, 4);
            this.btnAccept.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(206, 66);
            this.btnAccept.TabIndex = 0;
            this.btnAccept.Text = "SAVE";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.Location = new System.Drawing.Point(367, 4);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(206, 66);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 63.02729F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36.97271F));
            this.tableLayoutPanel2.Controls.Add(this.label6, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label4, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.TxtIpAddress, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.TxtPort, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.TxtLine, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.TxtLane, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.CmbWorkplace, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.ChkUseJobChange, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.label7, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.NumRecipeChangeTimeout, 1, 6);
            this.tableLayoutPanel2.Controls.Add(this.label8, 0, 7);
            this.tableLayoutPanel2.Controls.Add(this.NumS6F14Timeout, 1, 7);
            this.tableLayoutPanel2.Controls.Add(this.LblCommunicationCheckIntervalSeconds, 0, 8);
            this.tableLayoutPanel2.Controls.Add(this.NumCommunicationCheckIntervalSeconds, 1, 8);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(21, 22);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 10;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(577, 392);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.SystemColors.Control;
            this.label6.Location = new System.Drawing.Point(4, 204);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(355, 32);
            this.label6.TabIndex = 3;
            this.label6.Text = "Use Job Change";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.SystemColors.Control;
            this.label1.Location = new System.Drawing.Point(4, 4);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(355, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(4, 44);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(355, 32);
            this.label2.TabIndex = 0;
            this.label2.Text = "Port";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(4, 84);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(355, 32);
            this.label3.TabIndex = 0;
            this.label3.Text = "Line";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.SystemColors.Control;
            this.label4.Location = new System.Drawing.Point(4, 124);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(355, 32);
            this.label4.TabIndex = 0;
            this.label4.Text = "Lane";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.SystemColors.Control;
            this.label5.Location = new System.Drawing.Point(4, 164);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(355, 32);
            this.label5.TabIndex = 0;
            this.label5.Text = "Workplace";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtIpAddress
            // 
            this.TxtIpAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtIpAddress.Location = new System.Drawing.Point(367, 4);
            this.TxtIpAddress.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TxtIpAddress.Name = "TxtIpAddress";
            this.TxtIpAddress.Size = new System.Drawing.Size(206, 28);
            this.TxtIpAddress.TabIndex = 1;
            this.TxtIpAddress.Text = "192.168.0.1";
            // 
            // TxtPort
            // 
            this.TxtPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtPort.Location = new System.Drawing.Point(367, 44);
            this.TxtPort.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TxtPort.Name = "TxtPort";
            this.TxtPort.Size = new System.Drawing.Size(206, 28);
            this.TxtPort.TabIndex = 1;
            this.TxtPort.Text = "5000";
            // 
            // TxtLine
            // 
            this.TxtLine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtLine.Location = new System.Drawing.Point(367, 84);
            this.TxtLine.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TxtLine.Name = "TxtLine";
            this.TxtLine.Size = new System.Drawing.Size(206, 28);
            this.TxtLine.TabIndex = 1;
            this.TxtLine.Text = "1";
            // 
            // TxtLane
            // 
            this.TxtLane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtLane.Location = new System.Drawing.Point(367, 124);
            this.TxtLane.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.TxtLane.Name = "TxtLane";
            this.TxtLane.Size = new System.Drawing.Size(206, 28);
            this.TxtLane.TabIndex = 1;
            this.TxtLane.Text = "1";
            // 
            // CmbWorkplace
            // 
            this.CmbWorkplace.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CmbWorkplace.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbWorkplace.FormattingEnabled = true;
            this.CmbWorkplace.Items.AddRange(new object[] {
            "FRONT",
            "REAR"});
            this.CmbWorkplace.Location = new System.Drawing.Point(367, 164);
            this.CmbWorkplace.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CmbWorkplace.Name = "CmbWorkplace";
            this.CmbWorkplace.Size = new System.Drawing.Size(206, 26);
            this.CmbWorkplace.TabIndex = 2;
            // 
            // ChkUseJobChange
            // 
            this.ChkUseJobChange.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ChkUseJobChange.Location = new System.Drawing.Point(367, 204);
            this.ChkUseJobChange.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.ChkUseJobChange.Name = "ChkUseJobChange";
            this.ChkUseJobChange.Size = new System.Drawing.Size(206, 32);
            this.ChkUseJobChange.TabIndex = 4;
            this.ChkUseJobChange.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.SystemColors.Control;
            this.label7.Location = new System.Drawing.Point(4, 244);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(355, 32);
            this.label7.TabIndex = 5;
            this.label7.Text = "Recpe Change Timeout (s)";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumRecipeChangeTimeout
            // 
            this.NumRecipeChangeTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumRecipeChangeTimeout.Location = new System.Drawing.Point(367, 244);
            this.NumRecipeChangeTimeout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.NumRecipeChangeTimeout.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.NumRecipeChangeTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumRecipeChangeTimeout.Name = "NumRecipeChangeTimeout";
            this.NumRecipeChangeTimeout.Size = new System.Drawing.Size(206, 28);
            this.NumRecipeChangeTimeout.TabIndex = 6;
            this.NumRecipeChangeTimeout.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.ForeColor = System.Drawing.SystemColors.Control;
            this.label8.Location = new System.Drawing.Point(4, 284);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(355, 32);
            this.label8.TabIndex = 5;
            this.label8.Text = "S6F14 Timeout (s)";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumS6F14Timeout
            // 
            this.NumS6F14Timeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumS6F14Timeout.Location = new System.Drawing.Point(367, 284);
            this.NumS6F14Timeout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.NumS6F14Timeout.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.NumS6F14Timeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumS6F14Timeout.Name = "NumS6F14Timeout";
            this.NumS6F14Timeout.Size = new System.Drawing.Size(206, 28);
            this.NumS6F14Timeout.TabIndex = 6;
            this.NumS6F14Timeout.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // LblCommunicationCheckIntervalSeconds
            // 
            this.LblCommunicationCheckIntervalSeconds.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.LblCommunicationCheckIntervalSeconds.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblCommunicationCheckIntervalSeconds.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblCommunicationCheckIntervalSeconds.ForeColor = System.Drawing.SystemColors.Control;
            this.LblCommunicationCheckIntervalSeconds.Location = new System.Drawing.Point(4, 324);
            this.LblCommunicationCheckIntervalSeconds.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.LblCommunicationCheckIntervalSeconds.Name = "LblCommunicationCheckIntervalSeconds";
            this.LblCommunicationCheckIntervalSeconds.Size = new System.Drawing.Size(355, 32);
            this.LblCommunicationCheckIntervalSeconds.TabIndex = 8;
            this.LblCommunicationCheckIntervalSeconds.Text = "Communication Check Interval (s)";
            this.LblCommunicationCheckIntervalSeconds.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumCommunicationCheckIntervalSeconds
            // 
            this.NumCommunicationCheckIntervalSeconds.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumCommunicationCheckIntervalSeconds.Location = new System.Drawing.Point(367, 324);
            this.NumCommunicationCheckIntervalSeconds.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.NumCommunicationCheckIntervalSeconds.Maximum = new decimal(new int[] {
            6000,
            0,
            0,
            0});
            this.NumCommunicationCheckIntervalSeconds.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumCommunicationCheckIntervalSeconds.Name = "NumCommunicationCheckIntervalSeconds";
            this.NumCommunicationCheckIntervalSeconds.Size = new System.Drawing.Size(206, 28);
            this.NumCommunicationCheckIntervalSeconds.TabIndex = 7;
            this.NumCommunicationCheckIntervalSeconds.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // SettingDialog
            // 
            this.AcceptButton = this.btnAccept;
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(619, 519);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingDialog";
            this.Padding = new System.Windows.Forms.Padding(21, 22, 21, 22);
            this.Text = "SettingDialog";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumRecipeChangeTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumS6F14Timeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumCommunicationCheckIntervalSeconds)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TxtIpAddress;
        private System.Windows.Forms.TextBox TxtPort;
        private System.Windows.Forms.TextBox TxtLine;
        private System.Windows.Forms.TextBox TxtLane;
        private System.Windows.Forms.ComboBox CmbWorkplace;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox ChkUseJobChange;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown NumRecipeChangeTimeout;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown NumS6F14Timeout;
        private System.Windows.Forms.Label LblCommunicationCheckIntervalSeconds;
        private System.Windows.Forms.NumericUpDown NumCommunicationCheckIntervalSeconds;
    }
}