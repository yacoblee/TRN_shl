
namespace LgitClient
{
    partial class ConfigurationPage
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tTableLayoutPanel1 = new TsmReference.UI.TTableLayoutPanel();
            this.btnSave = new TsmReference.TButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblNowFactoryConnection = new System.Windows.Forms.Label();
            this.rdoPsConnection = new System.Windows.Forms.RadioButton();
            this.lblFactoryConnection = new System.Windows.Forms.Label();
            this.rdoFsConnection = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.CmbBcrType = new System.Windows.Forms.ComboBox();
            this.LblBcrType = new TsmReference.TLabel();
            this.BtnShowDialog_BcrSettings = new System.Windows.Forms.Button();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.CbbLine = new System.Windows.Forms.ComboBox();
            this.LblLine = new TsmReference.TLabel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.btnActiveMode = new System.Windows.Forms.RadioButton();
            this.btnPassiveMode = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tLabel3 = new TsmReference.TLabel();
            this.tLabel4 = new TsmReference.TLabel();
            this.tLabel12 = new TsmReference.TLabel();
            this.tLabel16 = new TsmReference.TLabel();
            this.tLabel17 = new TsmReference.TLabel();
            this.tLabel18 = new TsmReference.TLabel();
            this.tLabel19 = new TsmReference.TLabel();
            this.tLabel20 = new TsmReference.TLabel();
            this.txtEstablishTimeout = new System.Windows.Forms.TextBox();
            this.txtHeartBeatRate = new System.Windows.Forms.TextBox();
            this.txtCommState = new System.Windows.Forms.TextBox();
            this.txtControlState = new System.Windows.Forms.TextBox();
            this.txtOfflineState = new System.Windows.Forms.TextBox();
            this.txtTimeFormat = new System.Windows.Forms.TextBox();
            this.txtOnlineSubState = new System.Windows.Forms.TextBox();
            this.txtConversationTimeoutCount = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.txtEqpId = new TsmReference.TTextBox();
            this.tLabel14 = new TsmReference.TLabel();
            this.lblPsIpAddress = new TsmReference.TLabel();
            this.lblPsPort = new TsmReference.TLabel();
            this.txtPsIP = new TsmReference.UI.IPAddressControl();
            this.txtPsPort = new TsmReference.TNumBox();
            this.tLabel13 = new TsmReference.TLabel();
            this.txtDeviceId = new TsmReference.TNumBox();
            this.lblFsIpAddress = new TsmReference.TLabel();
            this.lblFsPort = new TsmReference.TLabel();
            this.txtFsIP = new TsmReference.UI.IPAddressControl();
            this.txtFsPort = new TsmReference.TNumBox();
            this.txtLinkTestInterval = new TsmReference.TNumBox();
            this.tLabel11 = new TsmReference.TLabel();
            this.txtRetryCount = new TsmReference.TNumBox();
            this.tLabel10 = new TsmReference.TLabel();
            this.txtT8 = new TsmReference.TNumBox();
            this.tLabel9 = new TsmReference.TLabel();
            this.txtT7 = new TsmReference.TNumBox();
            this.tLabel8 = new TsmReference.TLabel();
            this.txtT6 = new TsmReference.TNumBox();
            this.txtT5 = new TsmReference.TNumBox();
            this.tLabel7 = new TsmReference.TLabel();
            this.tLabel6 = new TsmReference.TLabel();
            this.txtT3 = new TsmReference.TNumBox();
            this.tLabel5 = new TsmReference.TLabel();
            this.txtSoftRev = new TsmReference.TTextBox();
            this.tLabel2 = new TsmReference.TLabel();
            this.tLabel1 = new TsmReference.TLabel();
            this.txtModelName = new TsmReference.TTextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tTableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.Control;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tTableLayoutPanel1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 62F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1347, 544);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tTableLayoutPanel1
            // 
            this.tTableLayoutPanel1.ColumnCount = 3;
            this.tTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel1.Controls.Add(this.btnSave, 1, 0);
            this.tTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tTableLayoutPanel1.Location = new System.Drawing.Point(0, 482);
            this.tTableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tTableLayoutPanel1.Name = "tTableLayoutPanel1";
            this.tTableLayoutPanel1.RowCount = 1;
            this.tTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tTableLayoutPanel1.Size = new System.Drawing.Size(1347, 62);
            this.tTableLayoutPanel1.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSave.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.Location = new System.Drawing.Point(601, 4);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(144, 54);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "SAVE";
            this.btnSave.ToolTipDescription = "Description";
            this.btnSave.ToolTipTitle = "Title";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.tableLayoutPanel2);
            this.panel1.Controls.Add(this.tableLayoutPanel4);
            this.panel1.Controls.Add(this.tableLayoutPanel3);
            this.panel1.Controls.Add(this.tableLayoutPanel5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(15);
            this.panel1.Size = new System.Drawing.Size(1347, 482);
            this.panel1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.lblNowFactoryConnection);
            this.panel2.Controls.Add(this.rdoPsConnection);
            this.panel2.Controls.Add(this.lblFactoryConnection);
            this.panel2.Controls.Add(this.rdoFsConnection);
            this.panel2.Location = new System.Drawing.Point(1055, 21);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(200, 123);
            this.panel2.TabIndex = 9;
            // 
            // lblNowFactoryConnection
            // 
            this.lblNowFactoryConnection.AutoSize = true;
            this.lblNowFactoryConnection.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblNowFactoryConnection.Location = new System.Drawing.Point(3, 91);
            this.lblNowFactoryConnection.Name = "lblNowFactoryConnection";
            this.lblNowFactoryConnection.Size = new System.Drawing.Size(129, 21);
            this.lblNowFactoryConnection.TabIndex = 10;
            this.lblNowFactoryConnection.Text = "Now Server: PS";
            // 
            // rdoPsConnection
            // 
            this.rdoPsConnection.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoPsConnection.BackColor = System.Drawing.Color.DarkGreen;
            this.rdoPsConnection.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdoPsConnection.ForeColor = System.Drawing.Color.White;
            this.rdoPsConnection.Location = new System.Drawing.Point(103, 34);
            this.rdoPsConnection.Name = "rdoPsConnection";
            this.rdoPsConnection.Size = new System.Drawing.Size(94, 51);
            this.rdoPsConnection.TabIndex = 1;
            this.rdoPsConnection.TabStop = true;
            this.rdoPsConnection.Text = "PS";
            this.rdoPsConnection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoPsConnection.UseVisualStyleBackColor = false;
            this.rdoPsConnection.Click += new System.EventHandler(this.rdoPsConnection_Click);
            // 
            // lblFactoryConnection
            // 
            this.lblFactoryConnection.BackColor = System.Drawing.Color.Yellow;
            this.lblFactoryConnection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFactoryConnection.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFactoryConnection.Font = new System.Drawing.Font("맑은 고딕", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblFactoryConnection.Location = new System.Drawing.Point(0, 0);
            this.lblFactoryConnection.Name = "lblFactoryConnection";
            this.lblFactoryConnection.Size = new System.Drawing.Size(198, 31);
            this.lblFactoryConnection.TabIndex = 8;
            this.lblFactoryConnection.Text = "Factory Connection";
            this.lblFactoryConnection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdoFsConnection
            // 
            this.rdoFsConnection.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdoFsConnection.BackColor = System.Drawing.Color.Tomato;
            this.rdoFsConnection.Font = new System.Drawing.Font("맑은 고딕", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.rdoFsConnection.ForeColor = System.Drawing.Color.White;
            this.rdoFsConnection.Location = new System.Drawing.Point(3, 34);
            this.rdoFsConnection.Name = "rdoFsConnection";
            this.rdoFsConnection.Size = new System.Drawing.Size(94, 51);
            this.rdoFsConnection.TabIndex = 0;
            this.rdoFsConnection.TabStop = true;
            this.rdoFsConnection.Text = "FS";
            this.rdoFsConnection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdoFsConnection.UseVisualStyleBackColor = false;
            this.rdoFsConnection.Click += new System.EventHandler(this.rdoFsConnection_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel6, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.BtnShowDialog_BcrSettings, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel7, 0, 1);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(663, 375);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(383, 89);
            this.tableLayoutPanel2.TabIndex = 7;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 2;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Controls.Add(this.CmbBcrType, 1, 0);
            this.tableLayoutPanel6.Controls.Add(this.LblBcrType, 0, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 1;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(383, 25);
            this.tableLayoutPanel6.TabIndex = 0;
            // 
            // CmbBcrType
            // 
            this.CmbBcrType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CmbBcrType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbBcrType.FormattingEnabled = true;
            this.CmbBcrType.Items.AddRange(new object[] {
            "None",
            "Eunil",
            "CO-MS"});
            this.CmbBcrType.Location = new System.Drawing.Point(192, 1);
            this.CmbBcrType.Margin = new System.Windows.Forms.Padding(1);
            this.CmbBcrType.Name = "CmbBcrType";
            this.CmbBcrType.Size = new System.Drawing.Size(190, 23);
            this.CmbBcrType.TabIndex = 8;
            // 
            // LblBcrType
            // 
            this.LblBcrType.AutoSize = true;
            this.LblBcrType.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblBcrType.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblBcrType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblBcrType.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblBcrType.ForeColor = System.Drawing.Color.Black;
            this.LblBcrType.Location = new System.Drawing.Point(1, 1);
            this.LblBcrType.Margin = new System.Windows.Forms.Padding(1);
            this.LblBcrType.Name = "LblBcrType";
            this.LblBcrType.Size = new System.Drawing.Size(189, 23);
            this.LblBcrType.TabIndex = 7;
            this.LblBcrType.Text = "BCR Type";
            this.LblBcrType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnShowDialog_BcrSettings
            // 
            this.BtnShowDialog_BcrSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnShowDialog_BcrSettings.Location = new System.Drawing.Point(1, 51);
            this.BtnShowDialog_BcrSettings.Margin = new System.Windows.Forms.Padding(1);
            this.BtnShowDialog_BcrSettings.Name = "BtnShowDialog_BcrSettings";
            this.BtnShowDialog_BcrSettings.Size = new System.Drawing.Size(381, 37);
            this.BtnShowDialog_BcrSettings.TabIndex = 9;
            this.BtnShowDialog_BcrSettings.Text = "Show Dialog [BCR Settings]";
            this.BtnShowDialog_BcrSettings.UseVisualStyleBackColor = true;
            this.BtnShowDialog_BcrSettings.Click += new System.EventHandler(this.BtnShowDialog_BcrSettings_Click);
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 2;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Controls.Add(this.CbbLine, 1, 0);
            this.tableLayoutPanel7.Controls.Add(this.LblLine, 0, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(0, 25);
            this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(383, 25);
            this.tableLayoutPanel7.TabIndex = 0;
            // 
            // CbbLine
            // 
            this.CbbLine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CbbLine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbbLine.FormattingEnabled = true;
            this.CbbLine.Items.AddRange(new object[] {
            "5, 6 호기",
            "8, 9, 10호기"});
            this.CbbLine.Location = new System.Drawing.Point(192, 1);
            this.CbbLine.Margin = new System.Windows.Forms.Padding(1);
            this.CbbLine.Name = "CbbLine";
            this.CbbLine.Size = new System.Drawing.Size(190, 23);
            this.CbbLine.TabIndex = 8;
            // 
            // LblLine
            // 
            this.LblLine.AutoSize = true;
            this.LblLine.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblLine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblLine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblLine.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblLine.ForeColor = System.Drawing.Color.Black;
            this.LblLine.Location = new System.Drawing.Point(1, 1);
            this.LblLine.Margin = new System.Windows.Forms.Padding(1);
            this.LblLine.Name = "LblLine";
            this.LblLine.Size = new System.Drawing.Size(189, 23);
            this.LblLine.TabIndex = 7;
            this.LblLine.Text = "Line";
            this.LblLine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.btnActiveMode, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.btnPassiveMode, 0, 1);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(663, 288);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(6);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(383, 78);
            this.tableLayoutPanel4.TabIndex = 5;
            // 
            // btnActiveMode
            // 
            this.btnActiveMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnActiveMode.AutoSize = true;
            this.btnActiveMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnActiveMode.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnActiveMode.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnActiveMode.Location = new System.Drawing.Point(3, 4);
            this.btnActiveMode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnActiveMode.Name = "btnActiveMode";
            this.btnActiveMode.Size = new System.Drawing.Size(377, 31);
            this.btnActiveMode.TabIndex = 0;
            this.btnActiveMode.TabStop = true;
            this.btnActiveMode.Text = "Active Mode";
            this.btnActiveMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnActiveMode.UseVisualStyleBackColor = true;
            this.btnActiveMode.CheckedChanged += new System.EventHandler(this.btnActiveMode_CheckedChanged);
            // 
            // btnPassiveMode
            // 
            this.btnPassiveMode.Appearance = System.Windows.Forms.Appearance.Button;
            this.btnPassiveMode.AutoSize = true;
            this.btnPassiveMode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPassiveMode.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnPassiveMode.ForeColor = System.Drawing.Color.DarkViolet;
            this.btnPassiveMode.Location = new System.Drawing.Point(3, 43);
            this.btnPassiveMode.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnPassiveMode.Name = "btnPassiveMode";
            this.btnPassiveMode.Size = new System.Drawing.Size(377, 31);
            this.btnPassiveMode.TabIndex = 1;
            this.btnPassiveMode.TabStop = true;
            this.btnPassiveMode.Text = "Passive Mode";
            this.btnPassiveMode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPassiveMode.UseVisualStyleBackColor = true;
            this.btnPassiveMode.CheckedChanged += new System.EventHandler(this.btnPassiveMode_CheckedChanged);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.tLabel3, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.tLabel4, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.tLabel12, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.tLabel16, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.tLabel17, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.tLabel18, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.tLabel19, 0, 6);
            this.tableLayoutPanel3.Controls.Add(this.tLabel20, 0, 7);
            this.tableLayoutPanel3.Controls.Add(this.txtEstablishTimeout, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.txtHeartBeatRate, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.txtCommState, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.txtControlState, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.txtOfflineState, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.txtTimeFormat, 1, 5);
            this.tableLayoutPanel3.Controls.Add(this.txtOnlineSubState, 1, 6);
            this.tableLayoutPanel3.Controls.Add(this.txtConversationTimeoutCount, 1, 7);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(663, 21);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(6);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 9;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(383, 263);
            this.tableLayoutPanel3.TabIndex = 4;
            // 
            // tLabel3
            // 
            this.tLabel3.AutoSize = true;
            this.tLabel3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel3.ForeColor = System.Drawing.Color.Black;
            this.tLabel3.Location = new System.Drawing.Point(3, 4);
            this.tLabel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel3.Name = "tLabel3";
            this.tLabel3.Size = new System.Drawing.Size(185, 21);
            this.tLabel3.TabIndex = 6;
            this.tLabel3.Text = "Establish Timeout";
            this.tLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel4
            // 
            this.tLabel4.AutoSize = true;
            this.tLabel4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel4.ForeColor = System.Drawing.Color.Black;
            this.tLabel4.Location = new System.Drawing.Point(3, 33);
            this.tLabel4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel4.Name = "tLabel4";
            this.tLabel4.Size = new System.Drawing.Size(185, 21);
            this.tLabel4.TabIndex = 6;
            this.tLabel4.Text = "Heart Beat Rate";
            this.tLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel12
            // 
            this.tLabel12.AutoSize = true;
            this.tLabel12.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel12.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel12.ForeColor = System.Drawing.Color.Black;
            this.tLabel12.Location = new System.Drawing.Point(3, 62);
            this.tLabel12.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel12.Name = "tLabel12";
            this.tLabel12.Size = new System.Drawing.Size(185, 21);
            this.tLabel12.TabIndex = 6;
            this.tLabel12.Text = "Default Comm State";
            this.tLabel12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel16
            // 
            this.tLabel16.AutoSize = true;
            this.tLabel16.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel16.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel16.ForeColor = System.Drawing.Color.Black;
            this.tLabel16.Location = new System.Drawing.Point(3, 91);
            this.tLabel16.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel16.Name = "tLabel16";
            this.tLabel16.Size = new System.Drawing.Size(185, 21);
            this.tLabel16.TabIndex = 6;
            this.tLabel16.Text = "Default Control State";
            this.tLabel16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel17
            // 
            this.tLabel17.AutoSize = true;
            this.tLabel17.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel17.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel17.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel17.ForeColor = System.Drawing.Color.Black;
            this.tLabel17.Location = new System.Drawing.Point(3, 120);
            this.tLabel17.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel17.Name = "tLabel17";
            this.tLabel17.Size = new System.Drawing.Size(185, 21);
            this.tLabel17.TabIndex = 6;
            this.tLabel17.Text = "Default Offline State";
            this.tLabel17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel18
            // 
            this.tLabel18.AutoSize = true;
            this.tLabel18.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel18.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel18.ForeColor = System.Drawing.Color.Black;
            this.tLabel18.Location = new System.Drawing.Point(3, 149);
            this.tLabel18.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel18.Name = "tLabel18";
            this.tLabel18.Size = new System.Drawing.Size(185, 21);
            this.tLabel18.TabIndex = 6;
            this.tLabel18.Text = "Time Format";
            this.tLabel18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel19
            // 
            this.tLabel19.AutoSize = true;
            this.tLabel19.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel19.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel19.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel19.ForeColor = System.Drawing.Color.Black;
            this.tLabel19.Location = new System.Drawing.Point(3, 178);
            this.tLabel19.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel19.Name = "tLabel19";
            this.tLabel19.Size = new System.Drawing.Size(185, 21);
            this.tLabel19.TabIndex = 6;
            this.tLabel19.Text = "Default Online Sub State";
            this.tLabel19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel20
            // 
            this.tLabel20.AutoSize = true;
            this.tLabel20.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel20.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel20.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel20.ForeColor = System.Drawing.Color.Black;
            this.tLabel20.Location = new System.Drawing.Point(3, 207);
            this.tLabel20.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel20.Name = "tLabel20";
            this.tLabel20.Size = new System.Drawing.Size(185, 21);
            this.tLabel20.TabIndex = 6;
            this.tLabel20.Text = "Conversation Timeout Count";
            this.tLabel20.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEstablishTimeout
            // 
            this.txtEstablishTimeout.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEstablishTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEstablishTimeout.Location = new System.Drawing.Point(194, 3);
            this.txtEstablishTimeout.Name = "txtEstablishTimeout";
            this.txtEstablishTimeout.Size = new System.Drawing.Size(186, 23);
            this.txtEstablishTimeout.TabIndex = 9;
            // 
            // txtHeartBeatRate
            // 
            this.txtHeartBeatRate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHeartBeatRate.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtHeartBeatRate.Location = new System.Drawing.Point(194, 32);
            this.txtHeartBeatRate.Name = "txtHeartBeatRate";
            this.txtHeartBeatRate.Size = new System.Drawing.Size(186, 23);
            this.txtHeartBeatRate.TabIndex = 9;
            // 
            // txtCommState
            // 
            this.txtCommState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCommState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCommState.Location = new System.Drawing.Point(194, 61);
            this.txtCommState.Name = "txtCommState";
            this.txtCommState.Size = new System.Drawing.Size(186, 23);
            this.txtCommState.TabIndex = 9;
            // 
            // txtControlState
            // 
            this.txtControlState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtControlState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtControlState.Location = new System.Drawing.Point(194, 90);
            this.txtControlState.Name = "txtControlState";
            this.txtControlState.Size = new System.Drawing.Size(186, 23);
            this.txtControlState.TabIndex = 9;
            // 
            // txtOfflineState
            // 
            this.txtOfflineState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOfflineState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOfflineState.Location = new System.Drawing.Point(194, 119);
            this.txtOfflineState.Name = "txtOfflineState";
            this.txtOfflineState.Size = new System.Drawing.Size(186, 23);
            this.txtOfflineState.TabIndex = 9;
            // 
            // txtTimeFormat
            // 
            this.txtTimeFormat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimeFormat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimeFormat.Location = new System.Drawing.Point(194, 148);
            this.txtTimeFormat.Name = "txtTimeFormat";
            this.txtTimeFormat.Size = new System.Drawing.Size(186, 23);
            this.txtTimeFormat.TabIndex = 9;
            // 
            // txtOnlineSubState
            // 
            this.txtOnlineSubState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOnlineSubState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOnlineSubState.Location = new System.Drawing.Point(194, 177);
            this.txtOnlineSubState.Name = "txtOnlineSubState";
            this.txtOnlineSubState.Size = new System.Drawing.Size(186, 23);
            this.txtOnlineSubState.TabIndex = 9;
            // 
            // txtConversationTimeoutCount
            // 
            this.txtConversationTimeoutCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtConversationTimeoutCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtConversationTimeoutCount.Location = new System.Drawing.Point(194, 206);
            this.txtConversationTimeoutCount.Name = "txtConversationTimeoutCount";
            this.txtConversationTimeoutCount.Size = new System.Drawing.Size(186, 23);
            this.txtConversationTimeoutCount.TabIndex = 9;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.txtEqpId, 1, 5);
            this.tableLayoutPanel5.Controls.Add(this.tLabel14, 0, 5);
            this.tableLayoutPanel5.Controls.Add(this.lblPsIpAddress, 0, 3);
            this.tableLayoutPanel5.Controls.Add(this.lblPsPort, 0, 4);
            this.tableLayoutPanel5.Controls.Add(this.txtPsIP, 1, 3);
            this.tableLayoutPanel5.Controls.Add(this.txtPsPort, 1, 4);
            this.tableLayoutPanel5.Controls.Add(this.tLabel13, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.txtDeviceId, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.lblFsIpAddress, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.lblFsPort, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.txtFsIP, 1, 1);
            this.tableLayoutPanel5.Controls.Add(this.txtFsPort, 1, 2);
            this.tableLayoutPanel5.Controls.Add(this.txtLinkTestInterval, 1, 14);
            this.tableLayoutPanel5.Controls.Add(this.tLabel11, 0, 14);
            this.tableLayoutPanel5.Controls.Add(this.txtRetryCount, 1, 13);
            this.tableLayoutPanel5.Controls.Add(this.tLabel10, 0, 13);
            this.tableLayoutPanel5.Controls.Add(this.txtT8, 1, 12);
            this.tableLayoutPanel5.Controls.Add(this.tLabel9, 0, 12);
            this.tableLayoutPanel5.Controls.Add(this.txtT7, 1, 11);
            this.tableLayoutPanel5.Controls.Add(this.tLabel8, 0, 11);
            this.tableLayoutPanel5.Controls.Add(this.txtT6, 1, 10);
            this.tableLayoutPanel5.Controls.Add(this.txtT5, 1, 9);
            this.tableLayoutPanel5.Controls.Add(this.tLabel7, 0, 10);
            this.tableLayoutPanel5.Controls.Add(this.tLabel6, 0, 9);
            this.tableLayoutPanel5.Controls.Add(this.txtT3, 1, 8);
            this.tableLayoutPanel5.Controls.Add(this.tLabel5, 0, 8);
            this.tableLayoutPanel5.Controls.Add(this.txtSoftRev, 1, 7);
            this.tableLayoutPanel5.Controls.Add(this.tLabel2, 0, 7);
            this.tableLayoutPanel5.Controls.Add(this.tLabel1, 0, 6);
            this.tableLayoutPanel5.Controls.Add(this.txtModelName, 1, 6);
            this.tableLayoutPanel5.Location = new System.Drawing.Point(241, 21);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(6);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 15;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(410, 435);
            this.tableLayoutPanel5.TabIndex = 6;
            // 
            // txtEqpId
            // 
            this.txtEqpId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEqpId.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtEqpId.DecimalPlace = 0;
            this.txtEqpId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEqpId.Double = 0D;
            this.txtEqpId.Float = 0F;
            this.txtEqpId.ID = 0;
            this.txtEqpId.Int = 0;
            this.txtEqpId.IsNumber = false;
            this.txtEqpId.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtEqpId.Location = new System.Drawing.Point(208, 148);
            this.txtEqpId.Name = "txtEqpId";
            this.txtEqpId.Size = new System.Drawing.Size(199, 23);
            this.txtEqpId.TabIndex = 14;
            this.txtEqpId.Text = "FK1SLD-00091";
            this.txtEqpId.ToolTipDescription = "Description";
            this.txtEqpId.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtEqpId.Unit = null;
            // 
            // tLabel14
            // 
            this.tLabel14.AutoSize = true;
            this.tLabel14.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel14.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel14.ForeColor = System.Drawing.Color.Black;
            this.tLabel14.Location = new System.Drawing.Point(3, 149);
            this.tLabel14.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel14.Name = "tLabel14";
            this.tLabel14.Size = new System.Drawing.Size(199, 21);
            this.tLabel14.TabIndex = 13;
            this.tLabel14.Text = "Equipment ID";
            this.tLabel14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPsIpAddress
            // 
            this.lblPsIpAddress.AutoSize = true;
            this.lblPsIpAddress.BackColor = System.Drawing.Color.DarkGreen;
            this.lblPsIpAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPsIpAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPsIpAddress.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblPsIpAddress.ForeColor = System.Drawing.Color.White;
            this.lblPsIpAddress.Location = new System.Drawing.Point(3, 90);
            this.lblPsIpAddress.Margin = new System.Windows.Forms.Padding(3);
            this.lblPsIpAddress.Name = "lblPsIpAddress";
            this.lblPsIpAddress.Size = new System.Drawing.Size(199, 23);
            this.lblPsIpAddress.TabIndex = 1;
            this.lblPsIpAddress.Text = "PS IP Address";
            this.lblPsIpAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblPsPort
            // 
            this.lblPsPort.AutoSize = true;
            this.lblPsPort.BackColor = System.Drawing.Color.DarkGreen;
            this.lblPsPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPsPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPsPort.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblPsPort.ForeColor = System.Drawing.Color.White;
            this.lblPsPort.Location = new System.Drawing.Point(3, 119);
            this.lblPsPort.Margin = new System.Windows.Forms.Padding(3);
            this.lblPsPort.Name = "lblPsPort";
            this.lblPsPort.Size = new System.Drawing.Size(199, 23);
            this.lblPsPort.TabIndex = 1;
            this.lblPsPort.Text = "PS Port";
            this.lblPsPort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPsIP
            // 
            this.txtPsIP.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.txtPsIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPsIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPsIP.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtPsIP.IPAddress = "127.0.0.1";
            this.txtPsIP.Location = new System.Drawing.Point(208, 90);
            this.txtPsIP.Name = "txtPsIP";
            this.txtPsIP.Size = new System.Drawing.Size(199, 23);
            this.txtPsIP.TabIndex = 3;
            // 
            // txtPsPort
            // 
            this.txtPsPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPsPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPsPort.Location = new System.Drawing.Point(208, 119);
            this.txtPsPort.Name = "txtPsPort";
            this.txtPsPort.Size = new System.Drawing.Size(199, 23);
            this.txtPsPort.TabIndex = 4;
            this.txtPsPort.Text = "7000";
            this.txtPsPort.ToolTipDescription = "";
            this.txtPsPort.Unit = "";
            this.txtPsPort.Value = new decimal(new int[] {
            7000,
            0,
            0,
            0});
            this.txtPsPort.ValueDecimalPlaces = 0;
            this.txtPsPort.ValueMaximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.txtPsPort.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tLabel13
            // 
            this.tLabel13.AutoSize = true;
            this.tLabel13.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel13.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel13.ForeColor = System.Drawing.Color.Black;
            this.tLabel13.Location = new System.Drawing.Point(3, 3);
            this.tLabel13.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel13.Name = "tLabel13";
            this.tLabel13.Size = new System.Drawing.Size(199, 23);
            this.tLabel13.TabIndex = 0;
            this.tLabel13.Text = "Device ID";
            this.tLabel13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDeviceId
            // 
            this.txtDeviceId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDeviceId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDeviceId.Location = new System.Drawing.Point(208, 3);
            this.txtDeviceId.Name = "txtDeviceId";
            this.txtDeviceId.Size = new System.Drawing.Size(199, 23);
            this.txtDeviceId.TabIndex = 2;
            this.txtDeviceId.Text = "0";
            this.txtDeviceId.ToolTipDescription = "";
            this.txtDeviceId.Unit = "";
            this.txtDeviceId.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtDeviceId.ValueDecimalPlaces = 0;
            this.txtDeviceId.ValueMaximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtDeviceId.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // lblFsIpAddress
            // 
            this.lblFsIpAddress.AutoSize = true;
            this.lblFsIpAddress.BackColor = System.Drawing.Color.Tomato;
            this.lblFsIpAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFsIpAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFsIpAddress.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblFsIpAddress.ForeColor = System.Drawing.Color.White;
            this.lblFsIpAddress.Location = new System.Drawing.Point(3, 32);
            this.lblFsIpAddress.Margin = new System.Windows.Forms.Padding(3);
            this.lblFsIpAddress.Name = "lblFsIpAddress";
            this.lblFsIpAddress.Size = new System.Drawing.Size(199, 23);
            this.lblFsIpAddress.TabIndex = 9;
            this.lblFsIpAddress.Text = "FS IP Address";
            this.lblFsIpAddress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblFsPort
            // 
            this.lblFsPort.AutoSize = true;
            this.lblFsPort.BackColor = System.Drawing.Color.Tomato;
            this.lblFsPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblFsPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFsPort.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblFsPort.ForeColor = System.Drawing.Color.White;
            this.lblFsPort.Location = new System.Drawing.Point(3, 61);
            this.lblFsPort.Margin = new System.Windows.Forms.Padding(3);
            this.lblFsPort.Name = "lblFsPort";
            this.lblFsPort.Size = new System.Drawing.Size(199, 23);
            this.lblFsPort.TabIndex = 10;
            this.lblFsPort.Text = "FS Port";
            this.lblFsPort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtFsIP
            // 
            this.txtFsIP.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.txtFsIP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFsIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFsIP.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtFsIP.IPAddress = "127.0.0.1";
            this.txtFsIP.Location = new System.Drawing.Point(208, 32);
            this.txtFsIP.Name = "txtFsIP";
            this.txtFsIP.Size = new System.Drawing.Size(199, 23);
            this.txtFsIP.TabIndex = 11;
            // 
            // txtFsPort
            // 
            this.txtFsPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFsPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFsPort.Location = new System.Drawing.Point(208, 61);
            this.txtFsPort.Name = "txtFsPort";
            this.txtFsPort.Size = new System.Drawing.Size(199, 23);
            this.txtFsPort.TabIndex = 12;
            this.txtFsPort.Text = "7000";
            this.txtFsPort.ToolTipDescription = "";
            this.txtFsPort.Unit = "";
            this.txtFsPort.Value = new decimal(new int[] {
            7000,
            0,
            0,
            0});
            this.txtFsPort.ValueDecimalPlaces = 0;
            this.txtFsPort.ValueMaximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.txtFsPort.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtLinkTestInterval
            // 
            this.txtLinkTestInterval.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLinkTestInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLinkTestInterval.Location = new System.Drawing.Point(208, 410);
            this.txtLinkTestInterval.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtLinkTestInterval.Name = "txtLinkTestInterval";
            this.txtLinkTestInterval.Size = new System.Drawing.Size(199, 23);
            this.txtLinkTestInterval.TabIndex = 8;
            this.txtLinkTestInterval.Text = "60";
            this.txtLinkTestInterval.ToolTipDescription = "";
            this.txtLinkTestInterval.Unit = "";
            this.txtLinkTestInterval.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLinkTestInterval.ValueDecimalPlaces = 0;
            this.txtLinkTestInterval.ValueMaximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtLinkTestInterval.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tLabel11
            // 
            this.tLabel11.AutoSize = true;
            this.tLabel11.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel11.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel11.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel11.ForeColor = System.Drawing.Color.Black;
            this.tLabel11.Location = new System.Drawing.Point(3, 410);
            this.tLabel11.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel11.Name = "tLabel11";
            this.tLabel11.Size = new System.Drawing.Size(199, 21);
            this.tLabel11.TabIndex = 6;
            this.tLabel11.Text = "Link Test Interval";
            this.tLabel11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRetryCount
            // 
            this.txtRetryCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRetryCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRetryCount.Location = new System.Drawing.Point(208, 381);
            this.txtRetryCount.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtRetryCount.Name = "txtRetryCount";
            this.txtRetryCount.Size = new System.Drawing.Size(199, 23);
            this.txtRetryCount.TabIndex = 8;
            this.txtRetryCount.Text = "3";
            this.txtRetryCount.ToolTipDescription = "";
            this.txtRetryCount.Unit = "";
            this.txtRetryCount.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtRetryCount.ValueDecimalPlaces = 0;
            this.txtRetryCount.ValueMaximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtRetryCount.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tLabel10
            // 
            this.tLabel10.AutoSize = true;
            this.tLabel10.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel10.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel10.ForeColor = System.Drawing.Color.Black;
            this.tLabel10.Location = new System.Drawing.Point(3, 381);
            this.tLabel10.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel10.Name = "tLabel10";
            this.tLabel10.Size = new System.Drawing.Size(199, 21);
            this.tLabel10.TabIndex = 5;
            this.tLabel10.Text = "Retry Count";
            this.tLabel10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtT8
            // 
            this.txtT8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtT8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtT8.Location = new System.Drawing.Point(208, 352);
            this.txtT8.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtT8.Name = "txtT8";
            this.txtT8.Size = new System.Drawing.Size(199, 23);
            this.txtT8.TabIndex = 8;
            this.txtT8.Text = "5";
            this.txtT8.ToolTipDescription = "";
            this.txtT8.Unit = "";
            this.txtT8.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtT8.ValueDecimalPlaces = 0;
            this.txtT8.ValueMaximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtT8.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tLabel9
            // 
            this.tLabel9.AutoSize = true;
            this.tLabel9.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel9.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel9.ForeColor = System.Drawing.Color.Black;
            this.tLabel9.Location = new System.Drawing.Point(3, 352);
            this.tLabel9.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel9.Name = "tLabel9";
            this.tLabel9.Size = new System.Drawing.Size(199, 21);
            this.tLabel9.TabIndex = 4;
            this.tLabel9.Text = "T8";
            this.tLabel9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtT7
            // 
            this.txtT7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtT7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtT7.Location = new System.Drawing.Point(208, 323);
            this.txtT7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtT7.Name = "txtT7";
            this.txtT7.Size = new System.Drawing.Size(199, 23);
            this.txtT7.TabIndex = 8;
            this.txtT7.Text = "10";
            this.txtT7.ToolTipDescription = "";
            this.txtT7.Unit = "";
            this.txtT7.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtT7.ValueDecimalPlaces = 0;
            this.txtT7.ValueMaximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtT7.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tLabel8
            // 
            this.tLabel8.AutoSize = true;
            this.tLabel8.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel8.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel8.ForeColor = System.Drawing.Color.Black;
            this.tLabel8.Location = new System.Drawing.Point(3, 323);
            this.tLabel8.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel8.Name = "tLabel8";
            this.tLabel8.Size = new System.Drawing.Size(199, 21);
            this.tLabel8.TabIndex = 3;
            this.tLabel8.Text = "T7";
            this.tLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtT6
            // 
            this.txtT6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtT6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtT6.Location = new System.Drawing.Point(208, 294);
            this.txtT6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtT6.Name = "txtT6";
            this.txtT6.Size = new System.Drawing.Size(199, 23);
            this.txtT6.TabIndex = 8;
            this.txtT6.Text = "5";
            this.txtT6.ToolTipDescription = "";
            this.txtT6.Unit = "";
            this.txtT6.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtT6.ValueDecimalPlaces = 0;
            this.txtT6.ValueMaximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtT6.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // txtT5
            // 
            this.txtT5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtT5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtT5.Location = new System.Drawing.Point(208, 265);
            this.txtT5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtT5.Name = "txtT5";
            this.txtT5.Size = new System.Drawing.Size(199, 23);
            this.txtT5.TabIndex = 8;
            this.txtT5.Text = "10";
            this.txtT5.ToolTipDescription = "";
            this.txtT5.Unit = "";
            this.txtT5.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtT5.ValueDecimalPlaces = 0;
            this.txtT5.ValueMaximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtT5.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tLabel7
            // 
            this.tLabel7.AutoSize = true;
            this.tLabel7.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel7.ForeColor = System.Drawing.Color.Black;
            this.tLabel7.Location = new System.Drawing.Point(3, 294);
            this.tLabel7.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel7.Name = "tLabel7";
            this.tLabel7.Size = new System.Drawing.Size(199, 21);
            this.tLabel7.TabIndex = 2;
            this.tLabel7.Text = "T6";
            this.tLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel6
            // 
            this.tLabel6.AutoSize = true;
            this.tLabel6.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel6.ForeColor = System.Drawing.Color.Black;
            this.tLabel6.Location = new System.Drawing.Point(3, 265);
            this.tLabel6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel6.Name = "tLabel6";
            this.tLabel6.Size = new System.Drawing.Size(199, 21);
            this.tLabel6.TabIndex = 1;
            this.tLabel6.Text = "T5";
            this.tLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtT3
            // 
            this.txtT3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtT3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtT3.Location = new System.Drawing.Point(208, 236);
            this.txtT3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtT3.Name = "txtT3";
            this.txtT3.Size = new System.Drawing.Size(199, 23);
            this.txtT3.TabIndex = 8;
            this.txtT3.Text = "45";
            this.txtT3.ToolTipDescription = "";
            this.txtT3.Unit = "";
            this.txtT3.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtT3.ValueDecimalPlaces = 0;
            this.txtT3.ValueMaximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtT3.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tLabel5
            // 
            this.tLabel5.AutoSize = true;
            this.tLabel5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel5.ForeColor = System.Drawing.Color.Black;
            this.tLabel5.Location = new System.Drawing.Point(3, 236);
            this.tLabel5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel5.Name = "tLabel5";
            this.tLabel5.Size = new System.Drawing.Size(199, 21);
            this.tLabel5.TabIndex = 0;
            this.tLabel5.Text = "T3";
            this.tLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSoftRev
            // 
            this.txtSoftRev.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoftRev.Decimal = new decimal(new int[] {
            24,
            0,
            0,
            65536});
            this.txtSoftRev.DecimalPlace = 0;
            this.txtSoftRev.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSoftRev.Double = 2.4D;
            this.txtSoftRev.Float = 2.4F;
            this.txtSoftRev.ID = 0;
            this.txtSoftRev.Int = 2;
            this.txtSoftRev.IsNumber = false;
            this.txtSoftRev.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtSoftRev.Location = new System.Drawing.Point(208, 206);
            this.txtSoftRev.Name = "txtSoftRev";
            this.txtSoftRev.Size = new System.Drawing.Size(199, 23);
            this.txtSoftRev.TabIndex = 6;
            this.txtSoftRev.Text = "2.4";
            this.txtSoftRev.ToolTipDescription = "Description";
            this.txtSoftRev.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtSoftRev.Unit = null;
            // 
            // tLabel2
            // 
            this.tLabel2.AutoSize = true;
            this.tLabel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel2.ForeColor = System.Drawing.Color.Black;
            this.tLabel2.Location = new System.Drawing.Point(3, 207);
            this.tLabel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel2.Name = "tLabel2";
            this.tLabel2.Size = new System.Drawing.Size(199, 21);
            this.tLabel2.TabIndex = 1;
            this.tLabel2.Text = "Soft Rev.";
            this.tLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel1
            // 
            this.tLabel1.AutoSize = true;
            this.tLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel1.ForeColor = System.Drawing.Color.Black;
            this.tLabel1.Location = new System.Drawing.Point(3, 178);
            this.tLabel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tLabel1.Name = "tLabel1";
            this.tLabel1.Size = new System.Drawing.Size(199, 21);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "Model Name";
            this.tLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtModelName
            // 
            this.txtModelName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModelName.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtModelName.DecimalPlace = 0;
            this.txtModelName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtModelName.Double = 0D;
            this.txtModelName.Float = 0F;
            this.txtModelName.ID = 0;
            this.txtModelName.Int = 0;
            this.txtModelName.IsNumber = false;
            this.txtModelName.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtModelName.Location = new System.Drawing.Point(208, 177);
            this.txtModelName.Name = "txtModelName";
            this.txtModelName.Size = new System.Drawing.Size(199, 23);
            this.txtModelName.TabIndex = 5;
            this.txtModelName.Text = "Reflow";
            this.txtModelName.ToolTipDescription = "Description";
            this.txtModelName.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtModelName.Unit = null;
            // 
            // ConfigurationPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Red;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ConfigurationPage";
            this.Size = new System.Drawing.Size(1347, 544);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tTableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UI.TTableLayoutPanel tTableLayoutPanel1;
        private TsmReference.TButton btnSave;
        private System.Windows.Forms.Panel panel1;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private TsmReference.TLabel tLabel13;
        private TsmReference.TLabel lblPsIpAddress;
        private TsmReference.TLabel lblPsPort;
        private TsmReference.TNumBox txtDeviceId;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.RadioButton btnPassiveMode;
        private System.Windows.Forms.RadioButton btnActiveMode;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private TsmReference.TLabel tLabel5;
        private TsmReference.TLabel tLabel6;
        private TsmReference.TLabel tLabel7;
        private TsmReference.TLabel tLabel8;
        private TsmReference.TLabel tLabel9;
        private TsmReference.TLabel tLabel10;
        private TsmReference.TNumBox txtT3;
        private TsmReference.TNumBox txtT5;
        private TsmReference.TNumBox txtT6;
        private TsmReference.TNumBox txtT7;
        private TsmReference.TNumBox txtT8;
        private TsmReference.TNumBox txtRetryCount;
        private TsmReference.TNumBox txtLinkTestInterval;
        private TsmReference.UI.IPAddressControl txtPsIP;
        private TsmReference.TNumBox txtPsPort;
        private TsmReference.TTextBox txtModelName;
        private TsmReference.TTextBox txtSoftRev;
        private TsmReference.TLabel tLabel3;
        private TsmReference.TLabel tLabel4;
        private TsmReference.TLabel tLabel12;
        private TsmReference.TLabel tLabel16;
        private TsmReference.TLabel tLabel17;
        private TsmReference.TLabel tLabel18;
        private TsmReference.TLabel tLabel19;
        private TsmReference.TLabel tLabel20;
        private System.Windows.Forms.TextBox txtEstablishTimeout;
        private System.Windows.Forms.TextBox txtHeartBeatRate;
        private System.Windows.Forms.TextBox txtCommState;
        private System.Windows.Forms.TextBox txtControlState;
        private System.Windows.Forms.TextBox txtOfflineState;
        private System.Windows.Forms.TextBox txtTimeFormat;
        private System.Windows.Forms.TextBox txtOnlineSubState;
        private System.Windows.Forms.TextBox txtConversationTimeoutCount;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.TLabel LblBcrType;
        private System.Windows.Forms.ComboBox CmbBcrType;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Button BtnShowDialog_BcrSettings;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.ComboBox CbbLine;
        private TsmReference.TLabel LblLine;
        private TsmReference.TLabel lblFsIpAddress;
        private TsmReference.UI.IPAddressControl txtFsIP;
        private TsmReference.TLabel lblFsPort;
        private TsmReference.TNumBox txtFsPort;
        private TsmReference.TLabel tLabel11;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdoPsConnection;
        private System.Windows.Forms.Label lblFactoryConnection;
        private System.Windows.Forms.RadioButton rdoFsConnection;
        private TsmReference.TTextBox txtEqpId;
        private TsmReference.TLabel tLabel14;
        private System.Windows.Forms.Label lblNowFactoryConnection;
    }
}
