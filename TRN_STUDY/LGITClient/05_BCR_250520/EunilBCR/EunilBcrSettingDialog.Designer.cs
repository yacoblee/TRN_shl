namespace LgitClient
{
    partial class EunilBcrSettingDialog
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
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.NumPortNo = new System.Windows.Forms.NumericUpDown();
            this.BtnShowLog = new System.Windows.Forms.Button();
            this.LblBCRUsed = new TsmReference.TLabel();
            this.ChkBcrUsed = new System.Windows.Forms.CheckBox();
            this.TxtIPAddress = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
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
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 163);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(440, 53);
            this.tableLayoutPanel1.TabIndex = 1;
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
            this.BtnAccept.Size = new System.Drawing.Size(214, 47);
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
            this.BtnCancel.Location = new System.Drawing.Point(223, 3);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(214, 47);
            this.BtnCancel.TabIndex = 1;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 191F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.tLabel1, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tLabel2, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.NumPortNo, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.BtnShowLog, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.LblBCRUsed, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.ChkBcrUsed, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.TxtIPAddress, 1, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(440, 133);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // tLabel1
            // 
            this.tLabel1.AutoSize = true;
            this.tLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel1.ForeColor = System.Drawing.Color.Black;
            this.tLabel1.Location = new System.Drawing.Point(3, 31);
            this.tLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel1.Name = "tLabel1";
            this.tLabel1.Size = new System.Drawing.Size(185, 22);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "IP Address";
            this.tLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel2
            // 
            this.tLabel2.AutoSize = true;
            this.tLabel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel2.ForeColor = System.Drawing.Color.Black;
            this.tLabel2.Location = new System.Drawing.Point(3, 59);
            this.tLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel2.Name = "tLabel2";
            this.tLabel2.Size = new System.Drawing.Size(185, 22);
            this.tLabel2.TabIndex = 0;
            this.tLabel2.Text = "Port Number";
            this.tLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.NumPortNo.Size = new System.Drawing.Size(243, 25);
            this.NumPortNo.TabIndex = 2;
            // 
            // BtnShowLog
            // 
            this.BtnShowLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnShowLog.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnShowLog.Location = new System.Drawing.Point(194, 87);
            this.BtnShowLog.Name = "BtnShowLog";
            this.BtnShowLog.Size = new System.Drawing.Size(243, 43);
            this.BtnShowLog.TabIndex = 17;
            this.BtnShowLog.Text = "Show Log";
            this.BtnShowLog.UseVisualStyleBackColor = true;
            this.BtnShowLog.Click += new System.EventHandler(this.BtnShowLog_Click);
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
            this.LblBCRUsed.TabIndex = 18;
            this.LblBCRUsed.Text = "BCR Used";
            this.LblBCRUsed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ChkBcrUsed
            // 
            this.ChkBcrUsed.AutoSize = true;
            this.ChkBcrUsed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ChkBcrUsed.Location = new System.Drawing.Point(194, 3);
            this.ChkBcrUsed.Name = "ChkBcrUsed";
            this.ChkBcrUsed.Size = new System.Drawing.Size(243, 22);
            this.ChkBcrUsed.TabIndex = 19;
            this.ChkBcrUsed.UseVisualStyleBackColor = true;
            // 
            // TxtIPAddress
            // 
            this.TxtIPAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtIPAddress.Location = new System.Drawing.Point(194, 31);
            this.TxtIPAddress.Name = "TxtIPAddress";
            this.TxtIPAddress.Size = new System.Drawing.Size(243, 25);
            this.TxtIPAddress.TabIndex = 20;
            // 
            // EunilBcrSettingDialog
            // 
            this.AcceptButton = this.BtnAccept;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.BtnCancel;
            this.ClientSize = new System.Drawing.Size(470, 231);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "EunilBcrSettingDialog";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EunilBcrSettingDialog";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumPortNo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UI.BtnAccept BtnAccept;
        private TsmReference.UI.BtnCancel BtnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private System.Windows.Forms.NumericUpDown NumPortNo;
        private System.Windows.Forms.Button BtnShowLog;
        private TsmReference.TLabel LblBCRUsed;
        private System.Windows.Forms.CheckBox ChkBcrUsed;
        private System.Windows.Forms.TextBox TxtIPAddress;
    }
}