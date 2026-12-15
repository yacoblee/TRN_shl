namespace TSM_Reflow.Environment
{
    partial class AccountForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AccountForm));
            this.uiBtn_Cancel = new System.Windows.Forms.Button();
            this.customTabControl1 = new System.Windows.Forms.CustomTabControl();
            this.TabControl_ProductionControl_UserAccount_New = new System.Windows.Forms.TabPage();
            this.customPanel40 = new NamkangControls.CustomPanel();
            this.uiBtn_Register = new System.Windows.Forms.Button();
            this.txtRegi_ConfirmPW = new System.Windows.Forms.TextBox();
            this.txtRegi_PW = new System.Windows.Forms.TextBox();
            this.txtRegi_ID = new System.Windows.Forms.TextBox();
            this.uiCbx_NewAccount = new System.Windows.Forms.ComboBox();
            this.lblCreate_ConfirmPW = new System.Windows.Forms.Label();
            this.lblCreate_PW = new System.Windows.Forms.Label();
            this.lblCreate_ID = new System.Windows.Forms.Label();
            this.lblCreate_LV = new System.Windows.Forms.Label();
            this.TabControl_ProductionControl_UserAccount_Modify = new System.Windows.Forms.TabPage();
            this.customPanel1 = new NamkangControls.CustomPanel();
            this.uiBtn_Edit = new System.Windows.Forms.Button();
            this.txtEdit_NewPW = new System.Windows.Forms.TextBox();
            this.txtEdit_CurPW = new System.Windows.Forms.TextBox();
            this.txtEdit_ID = new System.Windows.Forms.TextBox();
            this.cbxEditAccountLV = new System.Windows.Forms.ComboBox();
            this.lblEdit_NewPW = new System.Windows.Forms.Label();
            this.lblEdit_CurPW = new System.Windows.Forms.Label();
            this.lblEdit_CurID = new System.Windows.Forms.Label();
            this.lblEdit_CurLV = new System.Windows.Forms.Label();
            this.TabControl_ProductionControl_UserAccount_Delete = new System.Windows.Forms.TabPage();
            this.customPanel2 = new NamkangControls.CustomPanel();
            this.lblDelete_SelectID = new System.Windows.Forms.Label();
            this.uiBtn_Delete = new System.Windows.Forms.Button();
            this.uiCbx_DelAccount = new System.Windows.Forms.ComboBox();
            this.customTabControl1.SuspendLayout();
            this.TabControl_ProductionControl_UserAccount_New.SuspendLayout();
            this.customPanel40.SuspendLayout();
            this.TabControl_ProductionControl_UserAccount_Modify.SuspendLayout();
            this.customPanel1.SuspendLayout();
            this.TabControl_ProductionControl_UserAccount_Delete.SuspendLayout();
            this.customPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiBtn_Cancel
            // 
            this.uiBtn_Cancel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Cancel.Location = new System.Drawing.Point(292, 191);
            this.uiBtn_Cancel.Name = "uiBtn_Cancel";
            this.uiBtn_Cancel.Size = new System.Drawing.Size(83, 25);
            this.uiBtn_Cancel.TabIndex = 1;
            this.uiBtn_Cancel.Text = "닫 기";
            this.uiBtn_Cancel.UseVisualStyleBackColor = true;
            this.uiBtn_Cancel.Click += new System.EventHandler(this.uiBtn_Cancel_Click);
            // 
            // customTabControl1
            // 
            this.customTabControl1.Controls.Add(this.TabControl_ProductionControl_UserAccount_New);
            this.customTabControl1.Controls.Add(this.TabControl_ProductionControl_UserAccount_Modify);
            this.customTabControl1.Controls.Add(this.TabControl_ProductionControl_UserAccount_Delete);
            this.customTabControl1.DisplayStyle = System.Windows.Forms.TabStyle.Angled;
            // 
            // 
            // 
            this.customTabControl1.DisplayStyleProvider.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.customTabControl1.DisplayStyleProvider.BorderColorHot = System.Drawing.SystemColors.ControlDark;
            this.customTabControl1.DisplayStyleProvider.BorderColorSelected = System.Drawing.Color.FromArgb(((int)(((byte)(127)))), ((int)(((byte)(157)))), ((int)(((byte)(185)))));
            this.customTabControl1.DisplayStyleProvider.CloserColor = System.Drawing.Color.DarkGray;
            this.customTabControl1.DisplayStyleProvider.FocusTrack = false;
            this.customTabControl1.DisplayStyleProvider.HotTrack = true;
            this.customTabControl1.DisplayStyleProvider.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.customTabControl1.DisplayStyleProvider.Opacity = 1F;
            this.customTabControl1.DisplayStyleProvider.Overlap = 7;
            this.customTabControl1.DisplayStyleProvider.Padding = new System.Drawing.Point(10, 3);
            this.customTabControl1.DisplayStyleProvider.Radius = 10;
            this.customTabControl1.DisplayStyleProvider.ShowTabCloser = false;
            this.customTabControl1.DisplayStyleProvider.TextColor = System.Drawing.SystemColors.ControlText;
            this.customTabControl1.DisplayStyleProvider.TextColorDisabled = System.Drawing.SystemColors.ControlDark;
            this.customTabControl1.DisplayStyleProvider.TextColorSelected = System.Drawing.SystemColors.ControlText;
            this.customTabControl1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.customTabControl1.HotTrack = true;
            this.customTabControl1.Location = new System.Drawing.Point(2, 6);
            this.customTabControl1.Name = "customTabControl1";
            this.customTabControl1.SelectedIndex = 0;
            this.customTabControl1.Size = new System.Drawing.Size(380, 179);
            this.customTabControl1.TabIndex = 0;
            // 
            // TabControl_ProductionControl_UserAccount_New
            // 
            this.TabControl_ProductionControl_UserAccount_New.Controls.Add(this.customPanel40);
            this.TabControl_ProductionControl_UserAccount_New.Location = new System.Drawing.Point(4, 25);
            this.TabControl_ProductionControl_UserAccount_New.Name = "TabControl_ProductionControl_UserAccount_New";
            this.TabControl_ProductionControl_UserAccount_New.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_ProductionControl_UserAccount_New.Size = new System.Drawing.Size(372, 150);
            this.TabControl_ProductionControl_UserAccount_New.TabIndex = 0;
            this.TabControl_ProductionControl_UserAccount_New.Text = "새 계정";
            this.TabControl_ProductionControl_UserAccount_New.UseVisualStyleBackColor = true;
            // 
            // customPanel40
            // 
            this.customPanel40.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel40.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel40.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel40.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel40.Controls.Add(this.uiBtn_Register);
            this.customPanel40.Controls.Add(this.txtRegi_ConfirmPW);
            this.customPanel40.Controls.Add(this.txtRegi_PW);
            this.customPanel40.Controls.Add(this.txtRegi_ID);
            this.customPanel40.Controls.Add(this.uiCbx_NewAccount);
            this.customPanel40.Controls.Add(this.lblCreate_ConfirmPW);
            this.customPanel40.Controls.Add(this.lblCreate_PW);
            this.customPanel40.Controls.Add(this.lblCreate_ID);
            this.customPanel40.Controls.Add(this.lblCreate_LV);
            this.customPanel40.Curvature = 1;
            this.customPanel40.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel40.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel40.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel40.Location = new System.Drawing.Point(3, 3);
            this.customPanel40.Name = "customPanel40";
            this.customPanel40.Size = new System.Drawing.Size(366, 144);
            this.customPanel40.TabIndex = 13;
            this.customPanel40.UseLabel = false;
            // 
            // uiBtn_Register
            // 
            this.uiBtn_Register.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Register.Location = new System.Drawing.Point(288, 44);
            this.uiBtn_Register.Name = "uiBtn_Register";
            this.uiBtn_Register.Size = new System.Drawing.Size(64, 89);
            this.uiBtn_Register.TabIndex = 5;
            this.uiBtn_Register.Text = "등록";
            this.uiBtn_Register.UseVisualStyleBackColor = true;
            this.uiBtn_Register.Click += new System.EventHandler(this.uiBtn_Register_Click);
            // 
            // textNPwConfirm
            // 
            this.txtRegi_ConfirmPW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtRegi_ConfirmPW.Location = new System.Drawing.Point(137, 110);
            this.txtRegi_ConfirmPW.Name = "textNPwConfirm";
            this.txtRegi_ConfirmPW.Size = new System.Drawing.Size(145, 23);
            this.txtRegi_ConfirmPW.TabIndex = 4;
            this.txtRegi_ConfirmPW.UseSystemPasswordChar = true;
            // 
            // textNPw
            // 
            this.txtRegi_PW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtRegi_PW.Location = new System.Drawing.Point(137, 77);
            this.txtRegi_PW.Name = "textNPw";
            this.txtRegi_PW.Size = new System.Drawing.Size(145, 23);
            this.txtRegi_PW.TabIndex = 3;
            this.txtRegi_PW.UseSystemPasswordChar = true;
            // 
            // textNId
            // 
            this.txtRegi_ID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtRegi_ID.Location = new System.Drawing.Point(137, 44);
            this.txtRegi_ID.Name = "textNId";
            this.txtRegi_ID.Size = new System.Drawing.Size(145, 23);
            this.txtRegi_ID.TabIndex = 2;
            // 
            // uiCbx_NewAccount
            // 
            this.uiCbx_NewAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.uiCbx_NewAccount.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCbx_NewAccount.FormattingEnabled = true;
            this.uiCbx_NewAccount.Items.AddRange(new object[] {
            "Manager",
            "Operator"});
            this.uiCbx_NewAccount.Location = new System.Drawing.Point(137, 11);
            this.uiCbx_NewAccount.Name = "uiCbx_NewAccount";
            this.uiCbx_NewAccount.Size = new System.Drawing.Size(215, 23);
            this.uiCbx_NewAccount.TabIndex = 1;
            // 
            // lblCreate_ConfirmPW
            // 
            this.lblCreate_ConfirmPW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCreate_ConfirmPW.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblCreate_ConfirmPW.Location = new System.Drawing.Point(5, 111);
            this.lblCreate_ConfirmPW.Name = "lblCreate_ConfirmPW";
            this.lblCreate_ConfirmPW.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCreate_ConfirmPW.Size = new System.Drawing.Size(126, 20);
            this.lblCreate_ConfirmPW.TabIndex = 0;
            this.lblCreate_ConfirmPW.Text = "비밀번호 확인";
            this.lblCreate_ConfirmPW.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCreate_PW
            // 
            this.lblCreate_PW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCreate_PW.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblCreate_PW.Location = new System.Drawing.Point(5, 78);
            this.lblCreate_PW.Name = "lblCreate_PW";
            this.lblCreate_PW.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCreate_PW.Size = new System.Drawing.Size(126, 20);
            this.lblCreate_PW.TabIndex = 0;
            this.lblCreate_PW.Text = "비밀번호";
            this.lblCreate_PW.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCreate_ID
            // 
            this.lblCreate_ID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCreate_ID.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblCreate_ID.Location = new System.Drawing.Point(5, 45);
            this.lblCreate_ID.Name = "lblCreate_ID";
            this.lblCreate_ID.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCreate_ID.Size = new System.Drawing.Size(126, 20);
            this.lblCreate_ID.TabIndex = 0;
            this.lblCreate_ID.Text = "사용자 이름";
            this.lblCreate_ID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCreate_LV
            // 
            this.lblCreate_LV.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblCreate_LV.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblCreate_LV.Location = new System.Drawing.Point(5, 12);
            this.lblCreate_LV.Name = "lblCreate_LV";
            this.lblCreate_LV.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCreate_LV.Size = new System.Drawing.Size(126, 20);
            this.lblCreate_LV.TabIndex = 0;
            this.lblCreate_LV.Text = "계정 등급";
            this.lblCreate_LV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TabControl_ProductionControl_UserAccount_Modify
            // 
            this.TabControl_ProductionControl_UserAccount_Modify.Controls.Add(this.customPanel1);
            this.TabControl_ProductionControl_UserAccount_Modify.Location = new System.Drawing.Point(4, 25);
            this.TabControl_ProductionControl_UserAccount_Modify.Name = "TabControl_ProductionControl_UserAccount_Modify";
            this.TabControl_ProductionControl_UserAccount_Modify.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_ProductionControl_UserAccount_Modify.Size = new System.Drawing.Size(372, 150);
            this.TabControl_ProductionControl_UserAccount_Modify.TabIndex = 1;
            this.TabControl_ProductionControl_UserAccount_Modify.Text = "계정 수정";
            this.TabControl_ProductionControl_UserAccount_Modify.UseVisualStyleBackColor = true;
            // 
            // customPanel1
            // 
            this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel1.Controls.Add(this.uiBtn_Edit);
            this.customPanel1.Controls.Add(this.txtEdit_NewPW);
            this.customPanel1.Controls.Add(this.txtEdit_CurPW);
            this.customPanel1.Controls.Add(this.txtEdit_ID);
            this.customPanel1.Controls.Add(this.cbxEditAccountLV);
            this.customPanel1.Controls.Add(this.lblEdit_NewPW);
            this.customPanel1.Controls.Add(this.lblEdit_CurPW);
            this.customPanel1.Controls.Add(this.lblEdit_CurID);
            this.customPanel1.Controls.Add(this.lblEdit_CurLV);
            this.customPanel1.Curvature = 1;
            this.customPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel1.Location = new System.Drawing.Point(3, 3);
            this.customPanel1.Name = "customPanel1";
            this.customPanel1.Size = new System.Drawing.Size(366, 144);
            this.customPanel1.TabIndex = 13;
            this.customPanel1.UseLabel = false;
            // 
            // uiBtn_Edit
            // 
            this.uiBtn_Edit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Edit.Location = new System.Drawing.Point(288, 44);
            this.uiBtn_Edit.Name = "uiBtn_Edit";
            this.uiBtn_Edit.Size = new System.Drawing.Size(64, 89);
            this.uiBtn_Edit.TabIndex = 5;
            this.uiBtn_Edit.Text = "수정";
            this.uiBtn_Edit.UseVisualStyleBackColor = true;
            this.uiBtn_Edit.Click += new System.EventHandler(this.uiBtn_Edit_Click);
            // 
            // txtNewPW
            // 
            this.txtEdit_NewPW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtEdit_NewPW.Location = new System.Drawing.Point(137, 110);
            this.txtEdit_NewPW.Name = "txtNewPW";
            this.txtEdit_NewPW.Size = new System.Drawing.Size(145, 23);
            this.txtEdit_NewPW.TabIndex = 4;
            this.txtEdit_NewPW.UseSystemPasswordChar = true;
            // 
            // txtCurPW
            // 
            this.txtEdit_CurPW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtEdit_CurPW.Location = new System.Drawing.Point(137, 77);
            this.txtEdit_CurPW.Name = "txtCurPW";
            this.txtEdit_CurPW.Size = new System.Drawing.Size(145, 23);
            this.txtEdit_CurPW.TabIndex = 3;
            this.txtEdit_CurPW.UseSystemPasswordChar = true;
            // 
            // txtID
            // 
            this.txtEdit_ID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtEdit_ID.Location = new System.Drawing.Point(137, 44);
            this.txtEdit_ID.Name = "txtID";
            this.txtEdit_ID.Size = new System.Drawing.Size(145, 23);
            this.txtEdit_ID.TabIndex = 2;
            // 
            // cbxEditAccountLV
            // 
            this.cbxEditAccountLV.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxEditAccountLV.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cbxEditAccountLV.FormattingEnabled = true;
            this.cbxEditAccountLV.Items.AddRange(new object[] {
            "Manager",
            "Operator"});
            this.cbxEditAccountLV.Location = new System.Drawing.Point(137, 11);
            this.cbxEditAccountLV.Name = "cbxEditAccountLV";
            this.cbxEditAccountLV.Size = new System.Drawing.Size(215, 23);
            this.cbxEditAccountLV.TabIndex = 1;
            // 
            // lblEdit_NewPW
            // 
            this.lblEdit_NewPW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEdit_NewPW.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblEdit_NewPW.Location = new System.Drawing.Point(5, 111);
            this.lblEdit_NewPW.Name = "lblEdit_NewPW";
            this.lblEdit_NewPW.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblEdit_NewPW.Size = new System.Drawing.Size(126, 20);
            this.lblEdit_NewPW.TabIndex = 5;
            this.lblEdit_NewPW.Text = "새 비밀번호";
            this.lblEdit_NewPW.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEdit_CurPW
            // 
            this.lblEdit_CurPW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEdit_CurPW.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblEdit_CurPW.Location = new System.Drawing.Point(5, 78);
            this.lblEdit_CurPW.Name = "lblEdit_CurPW";
            this.lblEdit_CurPW.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblEdit_CurPW.Size = new System.Drawing.Size(126, 20);
            this.lblEdit_CurPW.TabIndex = 4;
            this.lblEdit_CurPW.Text = "현재 비밀번호";
            this.lblEdit_CurPW.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEdit_CurID
            // 
            this.lblEdit_CurID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEdit_CurID.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblEdit_CurID.Location = new System.Drawing.Point(5, 45);
            this.lblEdit_CurID.Name = "lblEdit_CurID";
            this.lblEdit_CurID.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblEdit_CurID.Size = new System.Drawing.Size(126, 20);
            this.lblEdit_CurID.TabIndex = 7;
            this.lblEdit_CurID.Text = "사용자 이름";
            this.lblEdit_CurID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblEdit_CurLV
            // 
            this.lblEdit_CurLV.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEdit_CurLV.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblEdit_CurLV.Location = new System.Drawing.Point(5, 12);
            this.lblEdit_CurLV.Name = "lblEdit_CurLV";
            this.lblEdit_CurLV.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblEdit_CurLV.Size = new System.Drawing.Size(126, 20);
            this.lblEdit_CurLV.TabIndex = 6;
            this.lblEdit_CurLV.Text = "계정 등급";
            this.lblEdit_CurLV.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TabControl_ProductionControl_UserAccount_Delete
            // 
            this.TabControl_ProductionControl_UserAccount_Delete.Controls.Add(this.customPanel2);
            this.TabControl_ProductionControl_UserAccount_Delete.Location = new System.Drawing.Point(4, 27);
            this.TabControl_ProductionControl_UserAccount_Delete.Name = "TabControl_ProductionControl_UserAccount_Delete";
            this.TabControl_ProductionControl_UserAccount_Delete.Padding = new System.Windows.Forms.Padding(3);
            this.TabControl_ProductionControl_UserAccount_Delete.Size = new System.Drawing.Size(192, 69);
            this.TabControl_ProductionControl_UserAccount_Delete.TabIndex = 2;
            this.TabControl_ProductionControl_UserAccount_Delete.Text = "계정 삭제";
            this.TabControl_ProductionControl_UserAccount_Delete.UseVisualStyleBackColor = true;
            // 
            // customPanel2
            // 
            this.customPanel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel2.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel2.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel2.Controls.Add(this.lblDelete_SelectID);
            this.customPanel2.Controls.Add(this.uiBtn_Delete);
            this.customPanel2.Controls.Add(this.uiCbx_DelAccount);
            this.customPanel2.Curvature = 1;
            this.customPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel2.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel2.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel2.Location = new System.Drawing.Point(3, 3);
            this.customPanel2.Name = "customPanel2";
            this.customPanel2.Size = new System.Drawing.Size(186, 63);
            this.customPanel2.TabIndex = 13;
            this.customPanel2.UseLabel = false;
            // 
            // lblDelete_SelectID
            // 
            this.lblDelete_SelectID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblDelete_SelectID.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblDelete_SelectID.Location = new System.Drawing.Point(3, 11);
            this.lblDelete_SelectID.Name = "lblDelete_SelectID";
            this.lblDelete_SelectID.Size = new System.Drawing.Size(133, 25);
            this.lblDelete_SelectID.TabIndex = 16;
            this.lblDelete_SelectID.Text = "계정 선택";
            this.lblDelete_SelectID.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // uiBtn_Delete
            // 
            this.uiBtn_Delete.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Delete.Location = new System.Drawing.Point(151, 42);
            this.uiBtn_Delete.Name = "uiBtn_Delete";
            this.uiBtn_Delete.Size = new System.Drawing.Size(183, 35);
            this.uiBtn_Delete.TabIndex = 2;
            this.uiBtn_Delete.Text = "삭제";
            this.uiBtn_Delete.UseVisualStyleBackColor = true;
            this.uiBtn_Delete.Click += new System.EventHandler(this.uiBtn_Delete_Click);
            // 
            // uiCbx_DelAccount
            // 
            this.uiCbx_DelAccount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.uiCbx_DelAccount.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCbx_DelAccount.FormattingEnabled = true;
            this.uiCbx_DelAccount.Location = new System.Drawing.Point(151, 13);
            this.uiCbx_DelAccount.Name = "uiCbx_DelAccount";
            this.uiCbx_DelAccount.Size = new System.Drawing.Size(183, 23);
            this.uiCbx_DelAccount.TabIndex = 1;
            // 
            // UI_DLG_UserAccount
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(384, 219);
            this.Controls.Add(this.uiBtn_Cancel);
            this.Controls.Add(this.customTabControl1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UI_DLG_UserAccount";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "사용자 편집";
            this.Shown += new System.EventHandler(this.UserAccountDialog_Shown);
            this.customTabControl1.ResumeLayout(false);
            this.TabControl_ProductionControl_UserAccount_New.ResumeLayout(false);
            this.customPanel40.ResumeLayout(false);
            this.customPanel40.PerformLayout();
            this.TabControl_ProductionControl_UserAccount_Modify.ResumeLayout(false);
            this.customPanel1.ResumeLayout(false);
            this.customPanel1.PerformLayout();
            this.TabControl_ProductionControl_UserAccount_Delete.ResumeLayout(false);
            this.customPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.CustomTabControl customTabControl1;
        private System.Windows.Forms.TabPage TabControl_ProductionControl_UserAccount_New;
        private System.Windows.Forms.TabPage TabControl_ProductionControl_UserAccount_Modify;
        private System.Windows.Forms.TabPage TabControl_ProductionControl_UserAccount_Delete;
        private NamkangControls.CustomPanel customPanel40;
        private System.Windows.Forms.Label lblCreate_LV;
        private NamkangControls.CustomPanel customPanel1;
        private NamkangControls.CustomPanel customPanel2;
        private System.Windows.Forms.Button uiBtn_Cancel;
        private System.Windows.Forms.Button uiBtn_Register;
        private System.Windows.Forms.TextBox txtRegi_ConfirmPW;
        private System.Windows.Forms.TextBox txtRegi_PW;
        private System.Windows.Forms.TextBox txtRegi_ID;
        private System.Windows.Forms.ComboBox uiCbx_NewAccount;
        private System.Windows.Forms.Label lblCreate_ConfirmPW;
        private System.Windows.Forms.Label lblCreate_PW;
        private System.Windows.Forms.Label lblCreate_ID;
        private System.Windows.Forms.Button uiBtn_Edit;
        private System.Windows.Forms.TextBox txtEdit_NewPW;
        private System.Windows.Forms.TextBox txtEdit_CurPW;
        private System.Windows.Forms.TextBox txtEdit_ID;
        private System.Windows.Forms.ComboBox cbxEditAccountLV;
        private System.Windows.Forms.Label lblEdit_NewPW;
        private System.Windows.Forms.Label lblEdit_CurPW;
        private System.Windows.Forms.Label lblEdit_CurID;
        private System.Windows.Forms.Label lblEdit_CurLV;
        private System.Windows.Forms.Label lblDelete_SelectID;
        private System.Windows.Forms.Button uiBtn_Delete;
        private System.Windows.Forms.ComboBox uiCbx_DelAccount;
    }
}