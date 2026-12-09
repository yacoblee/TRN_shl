namespace MOBASE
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.BtnApply = new System.Windows.Forms.Button();
            this.BtnCancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.TxtFacilityno = new TsmReference.UI.TLabelText();
            this.TxtPartno = new TsmReference.UI.TLabelText();
            this.TxtWorkorder = new TsmReference.UI.TLabelText();
            this.TxtBizcd = new TsmReference.UI.TLabelText();
            this.TxtCorcd = new TsmReference.UI.TLabelText();
            this.TxtID = new TsmReference.UI.TLabelText();
            this.TxtPw = new TsmReference.UI.TLabelText();
            this.TxtIP = new TsmReference.UI.TLabelText();
            this.TxtPort = new TsmReference.UI.TLabelText();
            this.TxtServiceName = new TsmReference.UI.TLabelText();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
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
            this.tableLayoutPanel1.Size = new System.Drawing.Size(531, 357);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.BtnApply, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.BtnCancel, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 320);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(525, 34);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // BtnApply
            // 
            this.BtnApply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnApply.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnApply.ForeColor = System.Drawing.Color.DarkGreen;
            this.BtnApply.Location = new System.Drawing.Point(3, 3);
            this.BtnApply.Name = "BtnApply";
            this.BtnApply.Size = new System.Drawing.Size(256, 28);
            this.BtnApply.TabIndex = 0;
            this.BtnApply.Text = "APPLY";
            this.BtnApply.UseVisualStyleBackColor = true;
            this.BtnApply.Click += new System.EventHandler(this.BtnApply_Click);
            // 
            // BtnCancel
            // 
            this.BtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnCancel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.BtnCancel.Location = new System.Drawing.Point(265, 3);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(257, 28);
            this.BtnCancel.TabIndex = 1;
            this.BtnCancel.Text = "CANCEL";
            this.BtnCancel.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.TxtFacilityno, 0, 9);
            this.tableLayoutPanel3.Controls.Add(this.TxtPartno, 0, 8);
            this.tableLayoutPanel3.Controls.Add(this.TxtWorkorder, 0, 7);
            this.tableLayoutPanel3.Controls.Add(this.TxtBizcd, 0, 6);
            this.tableLayoutPanel3.Controls.Add(this.TxtCorcd, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.TxtID, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.TxtPw, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.TxtIP, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.TxtPort, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.TxtServiceName, 0, 4);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 10;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(525, 311);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // TxtFacilityno
            // 
            this.TxtFacilityno.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtFacilityno.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtFacilityno.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtFacilityno.Location = new System.Drawing.Point(3, 282);
            this.TxtFacilityno.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtFacilityno.Name = "TxtFacilityno";
            this.TxtFacilityno.Size = new System.Drawing.Size(519, 26);
            this.TxtFacilityno.TabIndex = 4;
            this.TxtFacilityno.Title = "설비번호";
            this.TxtFacilityno.Value = "";
            // 
            // TxtPartno
            // 
            this.TxtPartno.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtPartno.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtPartno.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtPartno.Location = new System.Drawing.Point(3, 251);
            this.TxtPartno.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtPartno.Name = "TxtPartno";
            this.TxtPartno.Size = new System.Drawing.Size(519, 25);
            this.TxtPartno.TabIndex = 3;
            this.TxtPartno.Title = "품번";
            this.TxtPartno.Value = "";
            // 
            // TxtWorkorder
            // 
            this.TxtWorkorder.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtWorkorder.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtWorkorder.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtWorkorder.Location = new System.Drawing.Point(3, 220);
            this.TxtWorkorder.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtWorkorder.Name = "TxtWorkorder";
            this.TxtWorkorder.Size = new System.Drawing.Size(519, 25);
            this.TxtWorkorder.TabIndex = 2;
            this.TxtWorkorder.Title = "작업지시번호";
            this.TxtWorkorder.Value = "";
            // 
            // TxtBizcd
            // 
            this.TxtBizcd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtBizcd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtBizcd.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtBizcd.Location = new System.Drawing.Point(3, 189);
            this.TxtBizcd.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtBizcd.Name = "TxtBizcd";
            this.TxtBizcd.Size = new System.Drawing.Size(519, 25);
            this.TxtBizcd.TabIndex = 1;
            this.TxtBizcd.Title = "사업장";
            this.TxtBizcd.Value = "";
            // 
            // TxtCorcd
            // 
            this.TxtCorcd.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtCorcd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtCorcd.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtCorcd.Location = new System.Drawing.Point(3, 158);
            this.TxtCorcd.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtCorcd.Name = "TxtCorcd";
            this.TxtCorcd.Size = new System.Drawing.Size(519, 25);
            this.TxtCorcd.TabIndex = 0;
            this.TxtCorcd.Title = "법인";
            this.TxtCorcd.Value = "";
            // 
            // TxtID
            // 
            this.TxtID.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtID.Location = new System.Drawing.Point(3, 3);
            this.TxtID.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtID.Name = "TxtID";
            this.TxtID.Size = new System.Drawing.Size(519, 25);
            this.TxtID.TabIndex = 0;
            this.TxtID.Title = "로그인 ID";
            this.TxtID.Value = "SYGUEST";
            // 
            // TxtPw
            // 
            this.TxtPw.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtPw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtPw.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtPw.Location = new System.Drawing.Point(3, 34);
            this.TxtPw.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtPw.Name = "TxtPw";
            this.TxtPw.Size = new System.Drawing.Size(519, 25);
            this.TxtPw.TabIndex = 0;
            this.TxtPw.Title = "로그인 PW";
            this.TxtPw.Value = "seoguest92";
            // 
            // TxtIP
            // 
            this.TxtIP.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtIP.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtIP.Location = new System.Drawing.Point(3, 65);
            this.TxtIP.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtIP.Name = "TxtIP";
            this.TxtIP.Size = new System.Drawing.Size(519, 25);
            this.TxtIP.TabIndex = 0;
            this.TxtIP.Title = "HOST IP";
            this.TxtIP.Value = "192.168.200.35";
            // 
            // TxtPort
            // 
            this.TxtPort.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtPort.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtPort.Location = new System.Drawing.Point(3, 96);
            this.TxtPort.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtPort.Name = "TxtPort";
            this.TxtPort.Size = new System.Drawing.Size(519, 25);
            this.TxtPort.TabIndex = 0;
            this.TxtPort.Title = "HOST PORT";
            this.TxtPort.Value = "1524";
            // 
            // TxtServiceName
            // 
            this.TxtServiceName.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TxtServiceName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtServiceName.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.TxtServiceName.Location = new System.Drawing.Point(3, 127);
            this.TxtServiceName.MinimumSize = new System.Drawing.Size(100, 25);
            this.TxtServiceName.Name = "TxtServiceName";
            this.TxtServiceName.Size = new System.Drawing.Size(519, 25);
            this.TxtServiceName.TabIndex = 0;
            this.TxtServiceName.Title = "SERVICE_NAME";
            this.TxtServiceName.Value = "SYERP";
            // 
            // SettingDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.BtnCancel;
            this.ClientSize = new System.Drawing.Size(531, 357);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingDialog";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MOBASE Settings";
            this.TopMost = true;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button BtnApply;
        private System.Windows.Forms.Button BtnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private TsmReference.UI.TLabelText TxtBizcd;
        private TsmReference.UI.TLabelText TxtCorcd;
        private TsmReference.UI.TLabelText TxtFacilityno;
        private TsmReference.UI.TLabelText TxtPartno;
        private TsmReference.UI.TLabelText TxtWorkorder;
        private TsmReference.UI.TLabelText TxtID;
        private TsmReference.UI.TLabelText TxtPw;
        private TsmReference.UI.TLabelText TxtIP;
        private TsmReference.UI.TLabelText TxtPort;
        private TsmReference.UI.TLabelText TxtServiceName;
    }
}