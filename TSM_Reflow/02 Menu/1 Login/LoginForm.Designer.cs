namespace TSM_Reflow.Login
{
    partial class LoginForm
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
            DisposeAll();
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
      this.customPanel1 = new NamkangControls.CustomPanel();
      this.customPanel6 = new NamkangControls.CustomPanel();
      this.buttonCancel = new System.Windows.Forms.Button();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.radioManual = new System.Windows.Forms.RadioButton();
      this.radioAuto = new System.Windows.Forms.RadioButton();
      this.buttonOK = new System.Windows.Forms.Button();
      this.uiTbx_ID = new System.Windows.Forms.TextBox();
      this.uiTbx_PW = new System.Windows.Forms.TextBox();
      this.label_Login_Password = new System.Windows.Forms.Label();
      this.label_Login_UserName = new System.Windows.Forms.Label();
      this.customPanel7 = new NamkangControls.CustomPanel();
      this.label_Login_LoginInfo = new System.Windows.Forms.Label();
      this.groupbox_Login_AfterWork = new System.Windows.Forms.GroupBox();
      this.radioButton_Login_NoneWork = new System.Windows.Forms.RadioButton();
      this.radioButton_Login_ViewList = new System.Windows.Forms.RadioButton();
      this.radioButton_Login_OptionFileOpen = new System.Windows.Forms.RadioButton();
      this.customPanel1.SuspendLayout();
      this.customPanel6.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.customPanel7.SuspendLayout();
      this.groupbox_Login_AfterWork.SuspendLayout();
      this.SuspendLayout();
      // 
      // customPanel1
      // 
      this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
      this.customPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
      this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      this.customPanel1.Controls.Add(this.customPanel6);
      this.customPanel1.Controls.Add(this.groupbox_Login_AfterWork);
      this.customPanel1.Curvature = 1;
      this.customPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.customPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
      this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel1.Location = new System.Drawing.Point(0, 0);
      this.customPanel1.Name = "customPanel1";
      this.customPanel1.Size = new System.Drawing.Size(560, 194);
      this.customPanel1.TabIndex = 8;
      this.customPanel1.UseLabel = false;
      // 
      // customPanel6
      // 
      this.customPanel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
      this.customPanel6.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.customPanel6.Controls.Add(this.buttonCancel);
      this.customPanel6.Controls.Add(this.groupBox1);
      this.customPanel6.Controls.Add(this.buttonOK);
      this.customPanel6.Controls.Add(this.uiTbx_ID);
      this.customPanel6.Controls.Add(this.uiTbx_PW);
      this.customPanel6.Controls.Add(this.label_Login_Password);
      this.customPanel6.Controls.Add(this.label_Login_UserName);
      this.customPanel6.Controls.Add(this.customPanel7);
      this.customPanel6.Curvature = 1;
      this.customPanel6.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel6.Location = new System.Drawing.Point(12, 12);
      this.customPanel6.Name = "customPanel6";
      this.customPanel6.Size = new System.Drawing.Size(536, 170);
      this.customPanel6.TabIndex = 11;
      this.customPanel6.UseLabel = false;
      // 
      // buttonCancel
      // 
      this.buttonCancel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.buttonCancel.Location = new System.Drawing.Point(435, 50);
      this.buttonCancel.Name = "buttonCancel";
      this.buttonCancel.Size = new System.Drawing.Size(78, 50);
      this.buttonCancel.TabIndex = 3;
      this.buttonCancel.Text = "취소";
      this.buttonCancel.UseVisualStyleBackColor = true;
      this.buttonCancel.Click += new System.EventHandler(this.BtnCancel_Click);
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.radioManual);
      this.groupBox1.Controls.Add(this.radioAuto);
      this.groupBox1.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.groupBox1.ForeColor = System.Drawing.Color.SteelBlue;
      this.groupBox1.Location = new System.Drawing.Point(20, 109);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(496, 52);
      this.groupBox1.TabIndex = 13;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "모드 선택";
      // 
      // radioManual
      // 
      this.radioManual.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.radioManual.Location = new System.Drawing.Point(257, 19);
      this.radioManual.Name = "radioManual";
      this.radioManual.Size = new System.Drawing.Size(205, 15);
      this.radioManual.TabIndex = 1;
      this.radioManual.Text = "수동 모드";
      this.radioManual.UseVisualStyleBackColor = true;
      // 
      // radioAuto
      // 
      this.radioAuto.Checked = true;
      this.radioAuto.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.radioAuto.Location = new System.Drawing.Point(35, 19);
      this.radioAuto.Name = "radioAuto";
      this.radioAuto.Size = new System.Drawing.Size(211, 15);
      this.radioAuto.TabIndex = 0;
      this.radioAuto.TabStop = true;
      this.radioAuto.Text = "자동 모드";
      this.radioAuto.UseVisualStyleBackColor = true;
      // 
      // buttonOK
      // 
      this.buttonOK.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.buttonOK.Location = new System.Drawing.Point(351, 50);
      this.buttonOK.Name = "buttonOK";
      this.buttonOK.Size = new System.Drawing.Size(78, 50);
      this.buttonOK.TabIndex = 2;
      this.buttonOK.Text = "확인";
      this.buttonOK.UseVisualStyleBackColor = true;
      this.buttonOK.Click += new System.EventHandler(this.BtnOK_Click);
      // 
      // textId
      // 
      this.uiTbx_ID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.uiTbx_ID.Location = new System.Drawing.Point(225, 53);
      this.uiTbx_ID.Name = "textId";
      this.uiTbx_ID.Size = new System.Drawing.Size(120, 23);
      this.uiTbx_ID.TabIndex = 0;
      // 
      // textPw
      // 
      this.uiTbx_PW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.uiTbx_PW.ForeColor = System.Drawing.SystemColors.WindowText;
      this.uiTbx_PW.Location = new System.Drawing.Point(225, 80);
      this.uiTbx_PW.Name = "textPw";
      this.uiTbx_PW.Size = new System.Drawing.Size(120, 23);
      this.uiTbx_PW.TabIndex = 1;
      this.uiTbx_PW.UseSystemPasswordChar = true;
      // 
      // label_Login_Password
      // 
      this.label_Login_Password.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_Login_Password.ForeColor = System.Drawing.Color.SteelBlue;
      this.label_Login_Password.Location = new System.Drawing.Point(38, 84);
      this.label_Login_Password.Name = "label_Login_Password";
      this.label_Login_Password.Size = new System.Drawing.Size(181, 11);
      this.label_Login_Password.TabIndex = 1;
      this.label_Login_Password.Text = "비밀 번호";
      this.label_Login_Password.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
      // 
      // label_Login_UserName
      // 
      this.label_Login_UserName.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_Login_UserName.ForeColor = System.Drawing.Color.SteelBlue;
      this.label_Login_UserName.Location = new System.Drawing.Point(38, 58);
      this.label_Login_UserName.Name = "label_Login_UserName";
      this.label_Login_UserName.Size = new System.Drawing.Size(181, 11);
      this.label_Login_UserName.TabIndex = 0;
      this.label_Login_UserName.Text = "사용자 이름";
      this.label_Login_UserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
      // 
      // customPanel7
      // 
      this.customPanel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
      this.customPanel7.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
      this.customPanel7.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.customPanel7.Controls.Add(this.label_Login_LoginInfo);
      this.customPanel7.Curvature = 1;
      this.customPanel7.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
      this.customPanel7.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel7.Location = new System.Drawing.Point(0, 0);
      this.customPanel7.Name = "customPanel7";
      this.customPanel7.Size = new System.Drawing.Size(536, 33);
      this.customPanel7.TabIndex = 6;
      this.customPanel7.UseLabel = false;
      // 
      // label_Login_LoginInfo
      // 
      this.label_Login_LoginInfo.AutoSize = true;
      this.label_Login_LoginInfo.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_Login_LoginInfo.ForeColor = System.Drawing.Color.Black;
      this.label_Login_LoginInfo.Location = new System.Drawing.Point(15, 10);
      this.label_Login_LoginInfo.Name = "label_Login_LoginInfo";
      this.label_Login_LoginInfo.Size = new System.Drawing.Size(71, 15);
      this.label_Login_LoginInfo.TabIndex = 0;
      this.label_Login_LoginInfo.Text = "로그인 정보";
      // 
      // groupbox_Login_AfterWork
      // 
      this.groupbox_Login_AfterWork.Controls.Add(this.radioButton_Login_NoneWork);
      this.groupbox_Login_AfterWork.Controls.Add(this.radioButton_Login_ViewList);
      this.groupbox_Login_AfterWork.Controls.Add(this.radioButton_Login_OptionFileOpen);
      this.groupbox_Login_AfterWork.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.groupbox_Login_AfterWork.ForeColor = System.Drawing.Color.SteelBlue;
      this.groupbox_Login_AfterWork.Location = new System.Drawing.Point(12, 188);
      this.groupbox_Login_AfterWork.Name = "groupbox_Login_AfterWork";
      this.groupbox_Login_AfterWork.Size = new System.Drawing.Size(263, 86);
      this.groupbox_Login_AfterWork.TabIndex = 12;
      this.groupbox_Login_AfterWork.TabStop = false;
      this.groupbox_Login_AfterWork.Text = "정상 로그인 후 작업";
      this.groupbox_Login_AfterWork.Visible = false;
      // 
      // radioButton_Login_NoneWork
      // 
      this.radioButton_Login_NoneWork.AutoSize = true;
      this.radioButton_Login_NoneWork.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.radioButton_Login_NoneWork.Location = new System.Drawing.Point(7, 64);
      this.radioButton_Login_NoneWork.Name = "radioButton_Login_NoneWork";
      this.radioButton_Login_NoneWork.Size = new System.Drawing.Size(76, 15);
      this.radioButton_Login_NoneWork.TabIndex = 2;
      this.radioButton_Login_NoneWork.TabStop = true;
      this.radioButton_Login_NoneWork.Text = "작업 없음";
      this.radioButton_Login_NoneWork.UseVisualStyleBackColor = true;
      // 
      // radioButton_Login_ViewList
      // 
      this.radioButton_Login_ViewList.AutoSize = true;
      this.radioButton_Login_ViewList.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.radioButton_Login_ViewList.Location = new System.Drawing.Point(7, 42);
      this.radioButton_Login_ViewList.Name = "radioButton_Login_ViewList";
      this.radioButton_Login_ViewList.Size = new System.Drawing.Size(105, 15);
      this.radioButton_Login_ViewList.TabIndex = 1;
      this.radioButton_Login_ViewList.TabStop = true;
      this.radioButton_Login_ViewList.Text = "설정 List 보기";
      this.radioButton_Login_ViewList.UseVisualStyleBackColor = true;
      // 
      // radioButton_Login_OptionFileOpen
      // 
      this.radioButton_Login_OptionFileOpen.AutoSize = true;
      this.radioButton_Login_OptionFileOpen.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.radioButton_Login_OptionFileOpen.Location = new System.Drawing.Point(7, 20);
      this.radioButton_Login_OptionFileOpen.Name = "radioButton_Login_OptionFileOpen";
      this.radioButton_Login_OptionFileOpen.Size = new System.Drawing.Size(129, 15);
      this.radioButton_Login_OptionFileOpen.TabIndex = 0;
      this.radioButton_Login_OptionFileOpen.TabStop = true;
      this.radioButton_Login_OptionFileOpen.Text = "자동 설정파일 열기";
      this.radioButton_Login_OptionFileOpen.UseVisualStyleBackColor = true;
      // 
      // LoginDialog
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(560, 194);
      this.Controls.Add(this.customPanel1);
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "LoginDialog";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Login";
      this.Shown += new System.EventHandler(this.LoginDialog_Shown);
      this.customPanel1.ResumeLayout(false);
      this.customPanel6.ResumeLayout(false);
      this.customPanel6.PerformLayout();
      this.groupBox1.ResumeLayout(false);
      this.customPanel7.ResumeLayout(false);
      this.customPanel7.PerformLayout();
      this.groupbox_Login_AfterWork.ResumeLayout(false);
      this.groupbox_Login_AfterWork.PerformLayout();
      this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
        private NamkangControls.CustomPanel customPanel1;
        private System.Windows.Forms.GroupBox groupbox_Login_AfterWork;
        private System.Windows.Forms.RadioButton radioButton_Login_NoneWork;
        private System.Windows.Forms.RadioButton radioButton_Login_ViewList;
        private System.Windows.Forms.RadioButton radioButton_Login_OptionFileOpen;
        private NamkangControls.CustomPanel customPanel6;
        private System.Windows.Forms.Label label_Login_Password;
        private System.Windows.Forms.Label label_Login_UserName;
        private NamkangControls.CustomPanel customPanel7;
        private System.Windows.Forms.Label label_Login_LoginInfo;
        private System.Windows.Forms.TextBox uiTbx_ID;
        private System.Windows.Forms.TextBox uiTbx_PW;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioManual;
        private System.Windows.Forms.RadioButton radioAuto;
    }
}