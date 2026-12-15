namespace PJELEC.SettingDialog
{
    partial class MesSettingDialog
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
            this.btnAccept = new TsmReference.UI.BtnAccept();
            this.btnCancel = new TsmReference.UI.BtnCancel();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.txtEqid = new System.Windows.Forms.TextBox();
            this.lblEqid = new System.Windows.Forms.Label();
            this.chkUseMes = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.LblNoResponseWaitTime = new System.Windows.Forms.Label();
            this.TxtNoResponseWaitTime = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TxtNoResponseWaitTime)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnAccept, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCancel, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 173);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(264, 36);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnAccept
            // 
            this.btnAccept.BackColor = System.Drawing.Color.DarkGreen;
            this.btnAccept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAccept.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAccept.ForeColor = System.Drawing.Color.White;
            this.btnAccept.Location = new System.Drawing.Point(3, 3);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(126, 30);
            this.btnAccept.TabIndex = 0;
            this.btnAccept.Text = "Accept";
            this.btnAccept.UseVisualStyleBackColor = false;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel.Location = new System.Drawing.Point(135, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(126, 30);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // lblPort
            // 
            this.lblPort.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPort.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblPort.Location = new System.Drawing.Point(6, 21);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(144, 25);
            this.lblPort.TabIndex = 1;
            this.lblPort.Text = "Port";
            this.lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPort
            // 
            this.txtPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPort.Location = new System.Drawing.Point(156, 21);
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(100, 25);
            this.txtPort.TabIndex = 2;
            // 
            // txtEqid
            // 
            this.txtEqid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEqid.Location = new System.Drawing.Point(156, 55);
            this.txtEqid.Name = "txtEqid";
            this.txtEqid.Size = new System.Drawing.Size(100, 25);
            this.txtEqid.TabIndex = 4;
            // 
            // lblEqid
            // 
            this.lblEqid.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblEqid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEqid.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEqid.Location = new System.Drawing.Point(6, 55);
            this.lblEqid.Name = "lblEqid";
            this.lblEqid.Size = new System.Drawing.Size(144, 25);
            this.lblEqid.TabIndex = 3;
            this.lblEqid.Text = "Equip ID";
            this.lblEqid.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkUseMes
            // 
            this.chkUseMes.AutoSize = true;
            this.chkUseMes.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.chkUseMes.Location = new System.Drawing.Point(15, 13);
            this.chkUseMes.Name = "chkUseMes";
            this.chkUseMes.Size = new System.Drawing.Size(185, 21);
            this.chkUseMes.TabIndex = 5;
            this.chkUseMes.Text = "Use MES Communication";
            this.chkUseMes.UseVisualStyleBackColor = true;
            this.chkUseMes.CheckedChanged += new System.EventHandler(this.chkUseMes_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.TxtNoResponseWaitTime);
            this.groupBox1.Controls.Add(this.LblNoResponseWaitTime);
            this.groupBox1.Controls.Add(this.lblPort);
            this.groupBox1.Controls.Add(this.txtPort);
            this.groupBox1.Controls.Add(this.txtEqid);
            this.groupBox1.Controls.Add(this.lblEqid);
            this.groupBox1.Location = new System.Drawing.Point(15, 40);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(264, 127);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "MES";
            // 
            // LblNoResponseWaitTime
            // 
            this.LblNoResponseWaitTime.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblNoResponseWaitTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblNoResponseWaitTime.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblNoResponseWaitTime.Location = new System.Drawing.Point(6, 91);
            this.LblNoResponseWaitTime.Name = "LblNoResponseWaitTime";
            this.LblNoResponseWaitTime.Size = new System.Drawing.Size(144, 25);
            this.LblNoResponseWaitTime.TabIndex = 5;
            this.LblNoResponseWaitTime.Text = "미응답 대기 시간 (초)";
            this.LblNoResponseWaitTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtNoResponseWaitTime
            // 
            this.TxtNoResponseWaitTime.Location = new System.Drawing.Point(156, 91);
            this.TxtNoResponseWaitTime.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.TxtNoResponseWaitTime.Name = "TxtNoResponseWaitTime";
            this.TxtNoResponseWaitTime.Size = new System.Drawing.Size(100, 25);
            this.TxtNoResponseWaitTime.TabIndex = 6;
            this.TxtNoResponseWaitTime.ThousandsSeparator = true;
            this.TxtNoResponseWaitTime.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // MesSettingDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(293, 218);
            this.ControlBox = false;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.chkUseMes);
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "MesSettingDialog";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MES SETTINGS";
            this.TopMost = true;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TxtNoResponseWaitTime)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UI.BtnAccept btnAccept;
        private TsmReference.UI.BtnCancel btnCancel;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.TextBox txtEqid;
        private System.Windows.Forms.Label lblEqid;
        private System.Windows.Forms.CheckBox chkUseMes;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label LblNoResponseWaitTime;
        private System.Windows.Forms.NumericUpDown TxtNoResponseWaitTime;
    }
}