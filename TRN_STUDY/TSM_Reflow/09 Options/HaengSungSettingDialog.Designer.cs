namespace TSM_Reflow.OPTIONS.HaengSung
{
    partial class HaengSungSettingDialog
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnAccept = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.defaultLabel1 = new TsmReference.TLabel();
            this.defaultLabel2 = new TsmReference.TLabel();
            this.defaultLabel3 = new TsmReference.TLabel();
            this.chkLogEnabled = new TsmReference.DefaultCheckBox();
            this.txtLogInterval = new TsmReference.DefaultNumericBox();
            this.btnFindDirPath = new TsmReference.UI.DefaultDefaultButton();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.txtLogDirPath = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtLogInterval)).BeginInit();
            this.tableLayoutPanel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(503, 189);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Controls.Add(this.btnAccept, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCancel, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 152);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(497, 34);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnAccept
            // 
            this.btnAccept.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnAccept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnAccept.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnAccept.Location = new System.Drawing.Point(168, 3);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(159, 28);
            this.btnAccept.TabIndex = 0;
            this.btnAccept.Text = "적용";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.BtnAccept_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel.Location = new System.Drawing.Point(333, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(161, 28);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "취소";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 130F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel3.Controls.Add(this.defaultLabel1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.defaultLabel2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.defaultLabel3, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.chkLogEnabled, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnFindDirPath, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel4, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.txtLogDirPath, 1, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 3;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(497, 143);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // defaultLabel1
            // 
            this.defaultLabel1.AutoSize = true;
            this.defaultLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.defaultLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.defaultLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.defaultLabel1.ForeColor = System.Drawing.Color.Black;
            this.defaultLabel1.Location = new System.Drawing.Point(3, 3);
            this.defaultLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.defaultLabel1.Name = "defaultLabel1";
            this.defaultLabel1.Size = new System.Drawing.Size(124, 24);
            this.defaultLabel1.TabIndex = 0;
            this.defaultLabel1.Text = "로그 사용";
            this.defaultLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // defaultLabel2
            // 
            this.defaultLabel2.AutoSize = true;
            this.defaultLabel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.defaultLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.defaultLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultLabel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.defaultLabel2.ForeColor = System.Drawing.Color.Black;
            this.defaultLabel2.Location = new System.Drawing.Point(3, 33);
            this.defaultLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.defaultLabel2.Name = "defaultLabel2";
            this.defaultLabel2.Size = new System.Drawing.Size(124, 77);
            this.defaultLabel2.TabIndex = 1;
            this.defaultLabel2.Text = "저장 경로";
            this.defaultLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // defaultLabel3
            // 
            this.defaultLabel3.AutoSize = true;
            this.defaultLabel3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.defaultLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.defaultLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultLabel3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.defaultLabel3.ForeColor = System.Drawing.Color.Black;
            this.defaultLabel3.Location = new System.Drawing.Point(3, 116);
            this.defaultLabel3.Margin = new System.Windows.Forms.Padding(3);
            this.defaultLabel3.Name = "defaultLabel3";
            this.defaultLabel3.Size = new System.Drawing.Size(124, 24);
            this.defaultLabel3.TabIndex = 2;
            this.defaultLabel3.Text = "저장 주기 (분)";
            this.defaultLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkLogEnabled
            // 
            this.chkLogEnabled.AutoSize = true;
            this.chkLogEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkLogEnabled.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.chkLogEnabled.Location = new System.Drawing.Point(133, 3);
            this.chkLogEnabled.Name = "chkLogEnabled";
            this.chkLogEnabled.Size = new System.Drawing.Size(311, 24);
            this.chkLogEnabled.TabIndex = 3;
            this.chkLogEnabled.UseVisualStyleBackColor = true;
            // 
            // txtLogInterval
            // 
            this.txtLogInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogInterval.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.txtLogInterval.Location = new System.Drawing.Point(3, 3);
            this.txtLogInterval.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.txtLogInterval.Name = "txtLogInterval";
            this.txtLogInterval.Size = new System.Drawing.Size(94, 23);
            this.txtLogInterval.TabIndex = 4;
            this.txtLogInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnFindDirPath
            // 
            this.btnFindDirPath.BackColor = System.Drawing.SystemColors.ControlDark;
            this.btnFindDirPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFindDirPath.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnFindDirPath.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnFindDirPath.ForeColor = System.Drawing.Color.Black;
            this.btnFindDirPath.Location = new System.Drawing.Point(450, 33);
            this.btnFindDirPath.Name = "btnFindDirPath";
            this.btnFindDirPath.Size = new System.Drawing.Size(44, 77);
            this.btnFindDirPath.TabIndex = 5;
            this.btnFindDirPath.Text = "...";
            this.btnFindDirPath.UseVisualStyleBackColor = false;
            this.btnFindDirPath.Click += new System.EventHandler(this.BtnFindDirPath_Click);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 31.8612F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 68.1388F));
            this.tableLayoutPanel4.Controls.Add(this.txtLogInterval, 0, 0);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(130, 113);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 1;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(317, 30);
            this.tableLayoutPanel4.TabIndex = 7;
            // 
            // txtLogDirPath
            // 
            this.txtLogDirPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogDirPath.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtLogDirPath.Location = new System.Drawing.Point(133, 33);
            this.txtLogDirPath.Multiline = true;
            this.txtLogDirPath.Name = "txtLogDirPath";
            this.txtLogDirPath.ReadOnly = true;
            this.txtLogDirPath.Size = new System.Drawing.Size(311, 77);
            this.txtLogDirPath.TabIndex = 8;
            // 
            // HaengSungSettingDialog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(503, 189);
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HaengSungSettingDialog";
            this.ShowIcon = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "행성디지털 - 설정창";
            this.TopMost = true;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtLogInterval)).EndInit();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private TsmReference.TLabel defaultLabel1;
        private TsmReference.TLabel defaultLabel2;
        private TsmReference.TLabel defaultLabel3;
        private TsmReference.DefaultCheckBox chkLogEnabled;
        private TsmReference.DefaultNumericBox txtLogInterval;
        private TsmReference.UI.DefaultDefaultButton btnFindDirPath;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TextBox txtLogDirPath;
    }
}