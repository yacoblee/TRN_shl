namespace LgitClient
{
    partial class ComsBcrSettingDialog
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
            this.BtnAccept = new TsmReference.UI.BtnAccept();
            this.BtnCancel = new TsmReference.UI.BtnCancel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.LblBCRUsed = new TsmReference.TLabel();
            this.NumCpuTime = new System.Windows.Forms.NumericUpDown();
            this.LblCpuTime = new TsmReference.TLabel();
            this.NumPlcNo = new System.Windows.Forms.NumericUpDown();
            this.LblPlcNo = new TsmReference.TLabel();
            this.NumNetNo = new System.Windows.Forms.NumericUpDown();
            this.LblNetNo = new TsmReference.TLabel();
            this.LblIpAddress = new TsmReference.TLabel();
            this.LblPortNo = new TsmReference.TLabel();
            this.NumPortNo = new System.Windows.Forms.NumericUpDown();
            this.TxtIPAddress = new System.Windows.Forms.TextBox();
            this.ChkBCRUsed = new System.Windows.Forms.CheckBox();
            this.BtnShowLog = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumCpuTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumPlcNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumNetNo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumPortNo)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.BtnAccept, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.BtnCancel, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 246);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(451, 51);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // BtnAccept
            // 
            this.BtnAccept.BackColor = System.Drawing.Color.ForestGreen;
            this.BtnAccept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnAccept.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.BtnAccept.ForeColor = System.Drawing.Color.White;
            this.BtnAccept.Location = new System.Drawing.Point(3, 3);
            this.BtnAccept.Name = "BtnAccept";
            this.BtnAccept.Size = new System.Drawing.Size(219, 45);
            this.BtnAccept.TabIndex = 0;
            this.BtnAccept.Text = "OK";
            this.BtnAccept.UseVisualStyleBackColor = false;
            this.BtnAccept.Click += new System.EventHandler(this.BtnAccept_Click);
            // 
            // BtnCancel
            // 
            this.BtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnCancel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.BtnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.BtnCancel.Location = new System.Drawing.Point(228, 3);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(220, 45);
            this.BtnCancel.TabIndex = 1;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 191F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.LblBCRUsed, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.NumCpuTime, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.LblCpuTime, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.NumPlcNo, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.LblPlcNo, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.NumNetNo, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.LblNetNo, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.LblIpAddress, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.LblPortNo, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.NumPortNo, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.TxtIPAddress, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.ChkBCRUsed, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.BtnShowLog, 1, 6);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 7;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(451, 213);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // LblBCRUsed
            // 
            this.LblBCRUsed.AutoSize = true;
            this.LblBCRUsed.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblBCRUsed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblBCRUsed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblBCRUsed.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblBCRUsed.ForeColor = System.Drawing.Color.Black;
            this.LblBCRUsed.Location = new System.Drawing.Point(3, 3);
            this.LblBCRUsed.Margin = new System.Windows.Forms.Padding(3);
            this.LblBCRUsed.Name = "LblBCRUsed";
            this.LblBCRUsed.Size = new System.Drawing.Size(185, 22);
            this.LblBCRUsed.TabIndex = 14;
            this.LblBCRUsed.Text = "BCR Used";
            this.LblBCRUsed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumCpuTime
            // 
            this.NumCpuTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumCpuTime.Location = new System.Drawing.Point(194, 143);
            this.NumCpuTime.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.NumCpuTime.Name = "NumCpuTime";
            this.NumCpuTime.Size = new System.Drawing.Size(254, 21);
            this.NumCpuTime.TabIndex = 13;
            this.NumCpuTime.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // LblCpuTime
            // 
            this.LblCpuTime.AutoSize = true;
            this.LblCpuTime.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblCpuTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblCpuTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblCpuTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblCpuTime.ForeColor = System.Drawing.Color.Black;
            this.LblCpuTime.Location = new System.Drawing.Point(3, 143);
            this.LblCpuTime.Margin = new System.Windows.Forms.Padding(3);
            this.LblCpuTime.Name = "LblCpuTime";
            this.LblCpuTime.Size = new System.Drawing.Size(185, 22);
            this.LblCpuTime.TabIndex = 12;
            this.LblCpuTime.Text = "CPU Time";
            this.LblCpuTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumPlcNo
            // 
            this.NumPlcNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumPlcNo.Location = new System.Drawing.Point(194, 115);
            this.NumPlcNo.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.NumPlcNo.Name = "NumPlcNo";
            this.NumPlcNo.Size = new System.Drawing.Size(254, 21);
            this.NumPlcNo.TabIndex = 7;
            this.NumPlcNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // LblPlcNo
            // 
            this.LblPlcNo.AutoSize = true;
            this.LblPlcNo.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblPlcNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblPlcNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblPlcNo.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblPlcNo.ForeColor = System.Drawing.Color.Black;
            this.LblPlcNo.Location = new System.Drawing.Point(3, 115);
            this.LblPlcNo.Margin = new System.Windows.Forms.Padding(3);
            this.LblPlcNo.Name = "LblPlcNo";
            this.LblPlcNo.Size = new System.Drawing.Size(185, 22);
            this.LblPlcNo.TabIndex = 6;
            this.LblPlcNo.Text = "PLC Number";
            this.LblPlcNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumNetNo
            // 
            this.NumNetNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumNetNo.Location = new System.Drawing.Point(194, 87);
            this.NumNetNo.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.NumNetNo.Name = "NumNetNo";
            this.NumNetNo.Size = new System.Drawing.Size(254, 21);
            this.NumNetNo.TabIndex = 5;
            this.NumNetNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // LblNetNo
            // 
            this.LblNetNo.AutoSize = true;
            this.LblNetNo.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblNetNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblNetNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblNetNo.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblNetNo.ForeColor = System.Drawing.Color.Black;
            this.LblNetNo.Location = new System.Drawing.Point(3, 87);
            this.LblNetNo.Margin = new System.Windows.Forms.Padding(3);
            this.LblNetNo.Name = "LblNetNo";
            this.LblNetNo.Size = new System.Drawing.Size(185, 22);
            this.LblNetNo.TabIndex = 4;
            this.LblNetNo.Text = "Network Number";
            this.LblNetNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblIpAddress
            // 
            this.LblIpAddress.AutoSize = true;
            this.LblIpAddress.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblIpAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblIpAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblIpAddress.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblIpAddress.ForeColor = System.Drawing.Color.Black;
            this.LblIpAddress.Location = new System.Drawing.Point(3, 31);
            this.LblIpAddress.Margin = new System.Windows.Forms.Padding(3);
            this.LblIpAddress.Name = "LblIpAddress";
            this.LblIpAddress.Size = new System.Drawing.Size(185, 22);
            this.LblIpAddress.TabIndex = 0;
            this.LblIpAddress.Text = "IP Address";
            this.LblIpAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblPortNo
            // 
            this.LblPortNo.AutoSize = true;
            this.LblPortNo.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblPortNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblPortNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblPortNo.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblPortNo.ForeColor = System.Drawing.Color.Black;
            this.LblPortNo.Location = new System.Drawing.Point(3, 59);
            this.LblPortNo.Margin = new System.Windows.Forms.Padding(3);
            this.LblPortNo.Name = "LblPortNo";
            this.LblPortNo.Size = new System.Drawing.Size(185, 22);
            this.LblPortNo.TabIndex = 0;
            this.LblPortNo.Text = "Port Number";
            this.LblPortNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumPortNo
            // 
            this.NumPortNo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.NumPortNo.Location = new System.Drawing.Point(194, 59);
            this.NumPortNo.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.NumPortNo.Name = "NumPortNo";
            this.NumPortNo.Size = new System.Drawing.Size(254, 21);
            this.NumPortNo.TabIndex = 2;
            this.NumPortNo.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // TxtIPAddress
            // 
            this.TxtIPAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtIPAddress.Location = new System.Drawing.Point(194, 31);
            this.TxtIPAddress.Name = "TxtIPAddress";
            this.TxtIPAddress.Size = new System.Drawing.Size(254, 21);
            this.TxtIPAddress.TabIndex = 3;
            // 
            // ChkBCRUsed
            // 
            this.ChkBCRUsed.AutoSize = true;
            this.ChkBCRUsed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ChkBCRUsed.Location = new System.Drawing.Point(194, 3);
            this.ChkBCRUsed.Name = "ChkBCRUsed";
            this.ChkBCRUsed.Size = new System.Drawing.Size(254, 22);
            this.ChkBCRUsed.TabIndex = 15;
            this.ChkBCRUsed.UseVisualStyleBackColor = true;
            // 
            // BtnShowLog
            // 
            this.BtnShowLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnShowLog.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnShowLog.Location = new System.Drawing.Point(194, 171);
            this.BtnShowLog.Name = "BtnShowLog";
            this.BtnShowLog.Size = new System.Drawing.Size(254, 39);
            this.BtnShowLog.TabIndex = 16;
            this.BtnShowLog.Text = "Show Log";
            this.BtnShowLog.UseVisualStyleBackColor = true;
            this.BtnShowLog.Click += new System.EventHandler(this.BtnShowLog_Click);
            // 
            // ComsBcrSettingDialog
            // 
            this.AcceptButton = this.BtnAccept;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.BtnCancel;
            this.ClientSize = new System.Drawing.Size(481, 312);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "ComsBcrSettingDialog";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ComsBcrSettingDialog";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumCpuTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumPlcNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumNetNo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumPortNo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UI.BtnAccept BtnAccept;
        private TsmReference.UI.BtnCancel BtnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.TLabel LblIpAddress;
        private TsmReference.TLabel LblPortNo;
        private System.Windows.Forms.NumericUpDown NumPortNo;
        private System.Windows.Forms.TextBox TxtIPAddress;
        private System.Windows.Forms.NumericUpDown NumPlcNo;
        private TsmReference.TLabel LblPlcNo;
        private System.Windows.Forms.NumericUpDown NumNetNo;
        private TsmReference.TLabel LblNetNo;
        private System.Windows.Forms.NumericUpDown NumCpuTime;
        private TsmReference.TLabel LblCpuTime;
        private TsmReference.TLabel LblBCRUsed;
        private System.Windows.Forms.CheckBox ChkBCRUsed;
        private System.Windows.Forms.Button BtnShowLog;
    }
}