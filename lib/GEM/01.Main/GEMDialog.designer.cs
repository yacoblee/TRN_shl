namespace HSMS
{
    partial class GEMDialog
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose( bool disposing )
        {
            if( disposing ) {
                ClearEvents();
            }
            if( disposing && (components != null) ) {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GEMDialog));
            this.uiBtn_SendMsg = new System.Windows.Forms.Button();
            this.uiTbx_Msg = new System.Windows.Forms.TextBox();
            this.uiList_Log = new System.Windows.Forms.ListBox();
            this.uiLbl_HostIP = new System.Windows.Forms.Label();
            this.uiLbl_ControlState = new System.Windows.Forms.Label();
            this.uiLbl_Established = new System.Windows.Forms.Label();
            this.uiLbl_Connection = new System.Windows.Forms.Label();
            this.uiBtn_SandAndApply = new System.Windows.Forms.Button();
            this.uiTbx_IP = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiTbx_T8 = new System.Windows.Forms.TextBox();
            this.uiTbx_T7 = new System.Windows.Forms.TextBox();
            this.uiTbx_T6 = new System.Windows.Forms.TextBox();
            this.uiTbx_T5 = new System.Windows.Forms.TextBox();
            this.uiTbx_T3 = new System.Windows.Forms.TextBox();
            this.uiTbx_retry = new System.Windows.Forms.TextBox();
            this.uiTbx_linkTestInterval = new System.Windows.Forms.TextBox();
            this.uiTbx_port = new System.Windows.Forms.TextBox();
            this.uiTbx_deviceID = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.Timer_setSvid = new System.Windows.Forms.Timer(this.components);
            this.uiBtn_close = new System.Windows.Forms.Button();
            this.uiLbl_IP = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.uiTbx_ModelName = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.uiTbx_SoftRev = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.uiCbx_SpoolOverwrite = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.uiTbx_SpoolMaxTransmit = new System.Windows.Forms.TextBox();
            this.uiTbx_SpoolMaxCount = new System.Windows.Forms.TextBox();
            this.uiCbx_SpoolUse = new System.Windows.Forms.CheckBox();
            this.uiRdo_Offline = new System.Windows.Forms.RadioButton();
            this.uiRdo_Local = new System.Windows.Forms.RadioButton();
            this.uiRdo_Remote = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.uiRdo_Stop = new System.Windows.Forms.RadioButton();
            this.uiRdo_Start = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.uiBtn_Option = new System.Windows.Forms.Button();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.uiRdo_Active = new System.Windows.Forms.RadioButton();
            this.uiRdo_Passive = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiBtn_SendMsg
            // 
            this.uiBtn_SendMsg.Location = new System.Drawing.Point(608, 487);
            this.uiBtn_SendMsg.Name = "uiBtn_SendMsg";
            this.uiBtn_SendMsg.Size = new System.Drawing.Size(57, 22);
            this.uiBtn_SendMsg.TabIndex = 119;
            this.uiBtn_SendMsg.Text = "Send";
            this.uiBtn_SendMsg.UseVisualStyleBackColor = true;
            this.uiBtn_SendMsg.Click += new System.EventHandler(this.UiBtn_Send_Click);
            // 
            // uiTbx_Msg
            // 
            this.uiTbx_Msg.Location = new System.Drawing.Point(331, 488);
            this.uiTbx_Msg.Name = "uiTbx_Msg";
            this.uiTbx_Msg.Size = new System.Drawing.Size(271, 21);
            this.uiTbx_Msg.TabIndex = 118;
            // 
            // uiList_Log
            // 
            this.uiList_Log.FormattingEnabled = true;
            this.uiList_Log.ItemHeight = 12;
            this.uiList_Log.Location = new System.Drawing.Point(333, 53);
            this.uiList_Log.Name = "uiList_Log";
            this.uiList_Log.Size = new System.Drawing.Size(334, 424);
            this.uiList_Log.TabIndex = 117;
            // 
            // uiLbl_HostIP
            // 
            this.uiLbl_HostIP.AutoSize = true;
            this.uiLbl_HostIP.Location = new System.Drawing.Point(614, 32);
            this.uiLbl_HostIP.Name = "uiLbl_HostIP";
            this.uiLbl_HostIP.Size = new System.Drawing.Size(53, 12);
            this.uiLbl_HostIP.TabIndex = 116;
            this.uiLbl_HostIP.Text = "127.0.0.1";
            // 
            // uiLbl_ControlState
            // 
            this.uiLbl_ControlState.AutoSize = true;
            this.uiLbl_ControlState.Location = new System.Drawing.Point(331, 32);
            this.uiLbl_ControlState.Name = "uiLbl_ControlState";
            this.uiLbl_ControlState.Size = new System.Drawing.Size(55, 12);
            this.uiLbl_ControlState.TabIndex = 115;
            this.uiLbl_ControlState.Text = "OFFLINE";
            // 
            // uiLbl_Established
            // 
            this.uiLbl_Established.AutoSize = true;
            this.uiLbl_Established.Location = new System.Drawing.Point(331, 17);
            this.uiLbl_Established.Name = "uiLbl_Established";
            this.uiLbl_Established.Size = new System.Drawing.Size(63, 12);
            this.uiLbl_Established.TabIndex = 114;
            this.uiLbl_Established.Text = "DISABLED";
            // 
            // uiLbl_Connection
            // 
            this.uiLbl_Connection.AutoSize = true;
            this.uiLbl_Connection.Location = new System.Drawing.Point(555, 17);
            this.uiLbl_Connection.Name = "uiLbl_Connection";
            this.uiLbl_Connection.Size = new System.Drawing.Size(112, 12);
            this.uiLbl_Connection.TabIndex = 113;
            this.uiLbl_Connection.Text = "NOT CONNECTED";
            // 
            // uiBtn_SandAndApply
            // 
            this.uiBtn_SandAndApply.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiBtn_SandAndApply.ForeColor = System.Drawing.SystemColors.Highlight;
            this.uiBtn_SandAndApply.Location = new System.Drawing.Point(333, 517);
            this.uiBtn_SandAndApply.Name = "uiBtn_SandAndApply";
            this.uiBtn_SandAndApply.Size = new System.Drawing.Size(332, 48);
            this.uiBtn_SandAndApply.TabIndex = 112;
            this.uiBtn_SandAndApply.Text = "SAVE && APPLY";
            this.uiBtn_SandAndApply.UseVisualStyleBackColor = true;
            this.uiBtn_SandAndApply.Click += new System.EventHandler(this.UiBtn_Apply_Click);
            // 
            // uiTbx_IP
            // 
            this.uiTbx_IP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_IP.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_IP.Location = new System.Drawing.Point(78, 3);
            this.uiTbx_IP.Name = "uiTbx_IP";
            this.uiTbx_IP.Size = new System.Drawing.Size(234, 23);
            this.uiTbx_IP.TabIndex = 109;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(-69, 225);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(16, 12);
            this.label11.TabIndex = 108;
            this.label11.Text = "IP";
            // 
            // label10
            // 
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.Location = new System.Drawing.Point(248, 119);
            this.label10.Margin = new System.Windows.Forms.Padding(3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(24, 23);
            this.label10.TabIndex = 107;
            this.label10.Text = "T8";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(248, 90);
            this.label9.Margin = new System.Windows.Forms.Padding(3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(24, 23);
            this.label9.TabIndex = 106;
            this.label9.Text = "T7";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(248, 61);
            this.label8.Margin = new System.Windows.Forms.Padding(3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(24, 23);
            this.label8.TabIndex = 105;
            this.label8.Text = "T6";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(248, 32);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(24, 23);
            this.label7.TabIndex = 104;
            this.label7.Text = "T5";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(248, 3);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(24, 23);
            this.label6.TabIndex = 103;
            this.label6.Text = "T3";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(3, 119);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 23);
            this.label5.TabIndex = 102;
            this.label5.Text = "RETRY";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(3, 90);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 23);
            this.label4.TabIndex = 101;
            this.label4.Text = "LINK TEST";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(-83, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 12);
            this.label2.TabIndex = 99;
            this.label2.Text = "PORT";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(-83, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 12);
            this.label1.TabIndex = 98;
            this.label1.Text = "DEVID";
            // 
            // uiTbx_T8
            // 
            this.uiTbx_T8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_T8.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_T8.Location = new System.Drawing.Point(278, 119);
            this.uiTbx_T8.Name = "uiTbx_T8";
            this.uiTbx_T8.Size = new System.Drawing.Size(34, 23);
            this.uiTbx_T8.TabIndex = 97;
            // 
            // uiTbx_T7
            // 
            this.uiTbx_T7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_T7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_T7.Location = new System.Drawing.Point(278, 90);
            this.uiTbx_T7.Name = "uiTbx_T7";
            this.uiTbx_T7.Size = new System.Drawing.Size(34, 23);
            this.uiTbx_T7.TabIndex = 96;
            // 
            // uiTbx_T6
            // 
            this.uiTbx_T6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_T6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_T6.Location = new System.Drawing.Point(278, 61);
            this.uiTbx_T6.Name = "uiTbx_T6";
            this.uiTbx_T6.Size = new System.Drawing.Size(34, 23);
            this.uiTbx_T6.TabIndex = 95;
            // 
            // uiTbx_T5
            // 
            this.uiTbx_T5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_T5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_T5.Location = new System.Drawing.Point(278, 32);
            this.uiTbx_T5.Name = "uiTbx_T5";
            this.uiTbx_T5.Size = new System.Drawing.Size(34, 23);
            this.uiTbx_T5.TabIndex = 94;
            // 
            // uiTbx_T3
            // 
            this.uiTbx_T3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_T3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_T3.Location = new System.Drawing.Point(278, 3);
            this.uiTbx_T3.Name = "uiTbx_T3";
            this.uiTbx_T3.Size = new System.Drawing.Size(34, 23);
            this.uiTbx_T3.TabIndex = 93;
            // 
            // uiTbx_retry
            // 
            this.uiTbx_retry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_retry.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_retry.Location = new System.Drawing.Point(78, 119);
            this.uiTbx_retry.Name = "uiTbx_retry";
            this.uiTbx_retry.Size = new System.Drawing.Size(164, 23);
            this.uiTbx_retry.TabIndex = 92;
            // 
            // uiTbx_linkTestInterval
            // 
            this.uiTbx_linkTestInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_linkTestInterval.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_linkTestInterval.Location = new System.Drawing.Point(78, 90);
            this.uiTbx_linkTestInterval.Name = "uiTbx_linkTestInterval";
            this.uiTbx_linkTestInterval.Size = new System.Drawing.Size(164, 23);
            this.uiTbx_linkTestInterval.TabIndex = 91;
            // 
            // uiTbx_port
            // 
            this.uiTbx_port.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_port.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_port.Location = new System.Drawing.Point(78, 32);
            this.uiTbx_port.Name = "uiTbx_port";
            this.uiTbx_port.Size = new System.Drawing.Size(234, 23);
            this.uiTbx_port.TabIndex = 89;
            // 
            // uiTbx_deviceID
            // 
            this.uiTbx_deviceID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_deviceID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_deviceID.Location = new System.Drawing.Point(78, 3);
            this.uiTbx_deviceID.Name = "uiTbx_deviceID";
            this.uiTbx_deviceID.Size = new System.Drawing.Size(164, 23);
            this.uiTbx_deviceID.TabIndex = 88;
            // 
            // label12
            // 
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.Location = new System.Drawing.Point(3, 32);
            this.label12.Margin = new System.Windows.Forms.Padding(3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(69, 23);
            this.label12.TabIndex = 121;
            this.label12.Text = "PORT";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label13
            // 
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.Location = new System.Drawing.Point(3, 3);
            this.label13.Margin = new System.Windows.Forms.Padding(3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(69, 23);
            this.label13.TabIndex = 120;
            this.label13.Text = "DEVID";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Timer_setSvid
            // 
            this.Timer_setSvid.Interval = 1000;
            this.Timer_setSvid.Tick += new System.EventHandler(this.Timer_setSvid_Tick);
            // 
            // uiBtn_close
            // 
            this.uiBtn_close.Location = new System.Drawing.Point(205, 15);
            this.uiBtn_close.Name = "uiBtn_close";
            this.uiBtn_close.Size = new System.Drawing.Size(119, 64);
            this.uiBtn_close.TabIndex = 124;
            this.uiBtn_close.Text = "Close";
            this.uiBtn_close.UseVisualStyleBackColor = true;
            this.uiBtn_close.Click += new System.EventHandler(this.UiBtn_Close_Click);
            // 
            // uiLbl_IP
            // 
            this.uiLbl_IP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLbl_IP.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_IP.Location = new System.Drawing.Point(3, 3);
            this.uiLbl_IP.Margin = new System.Windows.Forms.Padding(3);
            this.uiLbl_IP.Name = "uiLbl_IP";
            this.uiLbl_IP.Size = new System.Drawing.Size(69, 23);
            this.uiLbl_IP.TabIndex = 125;
            this.uiLbl_IP.Text = "IP";
            this.uiLbl_IP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(3, 32);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 23);
            this.label3.TabIndex = 129;
            this.label3.Text = "MDLN";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTbx_ModelName
            // 
            this.uiTbx_ModelName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_ModelName.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_ModelName.Location = new System.Drawing.Point(78, 32);
            this.uiTbx_ModelName.Name = "uiTbx_ModelName";
            this.uiTbx_ModelName.Size = new System.Drawing.Size(164, 23);
            this.uiTbx_ModelName.TabIndex = 128;
            // 
            // label14
            // 
            this.label14.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label14.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label14.Location = new System.Drawing.Point(3, 61);
            this.label14.Margin = new System.Windows.Forms.Padding(3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(69, 23);
            this.label14.TabIndex = 131;
            this.label14.Text = "SOFTREV";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTbx_SoftRev
            // 
            this.uiTbx_SoftRev.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_SoftRev.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_SoftRev.Location = new System.Drawing.Point(78, 61);
            this.uiTbx_SoftRev.Name = "uiTbx_SoftRev";
            this.uiTbx_SoftRev.Size = new System.Drawing.Size(164, 23);
            this.uiTbx_SoftRev.TabIndex = 130;
            // 
            // label16
            // 
            this.label16.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label16.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label16.Location = new System.Drawing.Point(157, 3);
            this.label16.Margin = new System.Windows.Forms.Padding(3);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(149, 23);
            this.label16.TabIndex = 133;
            this.label16.Text = "Max Spool Count";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label18
            // 
            this.label18.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label18.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label18.Location = new System.Drawing.Point(157, 32);
            this.label18.Margin = new System.Windows.Forms.Padding(3);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(149, 24);
            this.label18.TabIndex = 134;
            this.label18.Text = "Spool Max Transmit";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel5);
            this.groupBox1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.Location = new System.Drawing.Point(9, 374);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(315, 141);
            this.groupBox1.TabIndex = 135;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Spooling";
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel5.Controls.Add(this.uiCbx_SpoolOverwrite, 0, 1);
            this.tableLayoutPanel5.Controls.Add(this.tableLayoutPanel6, 0, 2);
            this.tableLayoutPanel5.Controls.Add(this.uiCbx_SpoolUse, 0, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 21);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 3;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(309, 117);
            this.tableLayoutPanel5.TabIndex = 143;
            // 
            // uiCbx_SpoolOverwrite
            // 
            this.uiCbx_SpoolOverwrite.AutoSize = true;
            this.uiCbx_SpoolOverwrite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCbx_SpoolOverwrite.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCbx_SpoolOverwrite.Location = new System.Drawing.Point(3, 32);
            this.uiCbx_SpoolOverwrite.Name = "uiCbx_SpoolOverwrite";
            this.uiCbx_SpoolOverwrite.Size = new System.Drawing.Size(303, 23);
            this.uiCbx_SpoolOverwrite.TabIndex = 135;
            this.uiCbx_SpoolOverwrite.Text = "Spool Overwrite";
            this.uiCbx_SpoolOverwrite.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 2;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Controls.Add(this.uiTbx_SpoolMaxTransmit, 0, 1);
            this.tableLayoutPanel6.Controls.Add(this.label18, 1, 1);
            this.tableLayoutPanel6.Controls.Add(this.uiTbx_SpoolMaxCount, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.label16, 1, 0);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(0, 58);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 2;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(309, 59);
            this.tableLayoutPanel6.TabIndex = 0;
            // 
            // uiTbx_SpoolMaxTransmit
            // 
            this.uiTbx_SpoolMaxTransmit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_SpoolMaxTransmit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_SpoolMaxTransmit.Location = new System.Drawing.Point(3, 32);
            this.uiTbx_SpoolMaxTransmit.Name = "uiTbx_SpoolMaxTransmit";
            this.uiTbx_SpoolMaxTransmit.Size = new System.Drawing.Size(148, 23);
            this.uiTbx_SpoolMaxTransmit.TabIndex = 109;
            // 
            // uiTbx_SpoolMaxCount
            // 
            this.uiTbx_SpoolMaxCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_SpoolMaxCount.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTbx_SpoolMaxCount.Location = new System.Drawing.Point(3, 3);
            this.uiTbx_SpoolMaxCount.Name = "uiTbx_SpoolMaxCount";
            this.uiTbx_SpoolMaxCount.Size = new System.Drawing.Size(148, 23);
            this.uiTbx_SpoolMaxCount.TabIndex = 109;
            // 
            // uiCbx_SpoolUse
            // 
            this.uiCbx_SpoolUse.AutoSize = true;
            this.uiCbx_SpoolUse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCbx_SpoolUse.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCbx_SpoolUse.Location = new System.Drawing.Point(3, 3);
            this.uiCbx_SpoolUse.Name = "uiCbx_SpoolUse";
            this.uiCbx_SpoolUse.Size = new System.Drawing.Size(303, 23);
            this.uiCbx_SpoolUse.TabIndex = 135;
            this.uiCbx_SpoolUse.Text = "Spooling Use";
            this.uiCbx_SpoolUse.UseVisualStyleBackColor = true;
            // 
            // uiRdo_Offline
            // 
            this.uiRdo_Offline.Appearance = System.Windows.Forms.Appearance.Button;
            this.uiRdo_Offline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_Offline.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_Offline.ForeColor = System.Drawing.Color.DarkRed;
            this.uiRdo_Offline.Location = new System.Drawing.Point(3, 3);
            this.uiRdo_Offline.Name = "uiRdo_Offline";
            this.uiRdo_Offline.Size = new System.Drawing.Size(99, 32);
            this.uiRdo_Offline.TabIndex = 136;
            this.uiRdo_Offline.TabStop = true;
            this.uiRdo_Offline.Text = "OFFLINE";
            this.uiRdo_Offline.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiRdo_Offline.UseVisualStyleBackColor = true;
            this.uiRdo_Offline.Click += new System.EventHandler(this.UiRdo_Offline_Click);
            // 
            // uiRdo_Local
            // 
            this.uiRdo_Local.Appearance = System.Windows.Forms.Appearance.Button;
            this.uiRdo_Local.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_Local.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_Local.ForeColor = System.Drawing.Color.DarkGoldenrod;
            this.uiRdo_Local.Location = new System.Drawing.Point(108, 3);
            this.uiRdo_Local.Name = "uiRdo_Local";
            this.uiRdo_Local.Size = new System.Drawing.Size(99, 32);
            this.uiRdo_Local.TabIndex = 137;
            this.uiRdo_Local.TabStop = true;
            this.uiRdo_Local.Text = "LOCAL";
            this.uiRdo_Local.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiRdo_Local.UseVisualStyleBackColor = true;
            this.uiRdo_Local.Click += new System.EventHandler(this.UiRdo_Local_Click);
            // 
            // uiRdo_Remote
            // 
            this.uiRdo_Remote.Appearance = System.Windows.Forms.Appearance.Button;
            this.uiRdo_Remote.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_Remote.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_Remote.ForeColor = System.Drawing.Color.DarkGreen;
            this.uiRdo_Remote.Location = new System.Drawing.Point(213, 3);
            this.uiRdo_Remote.Name = "uiRdo_Remote";
            this.uiRdo_Remote.Size = new System.Drawing.Size(99, 32);
            this.uiRdo_Remote.TabIndex = 138;
            this.uiRdo_Remote.TabStop = true;
            this.uiRdo_Remote.Text = "REMOTE";
            this.uiRdo_Remote.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiRdo_Remote.UseVisualStyleBackColor = true;
            this.uiRdo_Remote.Click += new System.EventHandler(this.UiRdo_Remote_Click);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.uiRdo_Offline, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiRdo_Remote, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiRdo_Local, 1, 0);
            this.tableLayoutPanel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 85);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(315, 38);
            this.tableLayoutPanel1.TabIndex = 139;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.uiRdo_Stop, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.uiRdo_Start, 0, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(190, 70);
            this.tableLayoutPanel2.TabIndex = 140;
            // 
            // uiRdo_Stop
            // 
            this.uiRdo_Stop.Appearance = System.Windows.Forms.Appearance.Button;
            this.uiRdo_Stop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_Stop.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_Stop.ForeColor = System.Drawing.Color.DarkRed;
            this.uiRdo_Stop.Location = new System.Drawing.Point(3, 38);
            this.uiRdo_Stop.Name = "uiRdo_Stop";
            this.uiRdo_Stop.Size = new System.Drawing.Size(184, 29);
            this.uiRdo_Stop.TabIndex = 138;
            this.uiRdo_Stop.TabStop = true;
            this.uiRdo_Stop.Text = "STOP";
            this.uiRdo_Stop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiRdo_Stop.UseVisualStyleBackColor = true;
            this.uiRdo_Stop.Click += new System.EventHandler(this.UiRdo_Stop_Click);
            // 
            // uiRdo_Start
            // 
            this.uiRdo_Start.Appearance = System.Windows.Forms.Appearance.Button;
            this.uiRdo_Start.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_Start.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_Start.ForeColor = System.Drawing.Color.MediumBlue;
            this.uiRdo_Start.Location = new System.Drawing.Point(3, 3);
            this.uiRdo_Start.Name = "uiRdo_Start";
            this.uiRdo_Start.Size = new System.Drawing.Size(184, 29);
            this.uiRdo_Start.TabIndex = 137;
            this.uiRdo_Start.TabStop = true;
            this.uiRdo_Start.Text = "START";
            this.uiRdo_Start.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiRdo_Start.UseVisualStyleBackColor = true;
            this.uiRdo_Start.Click += new System.EventHandler(this.UiRdo_Start_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 4;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel3.Controls.Add(this.label13, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.label6, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.label7, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this.label8, 2, 2);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_SoftRev, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.label14, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_ModelName, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.label9, 2, 3);
            this.tableLayoutPanel3.Controls.Add(this.label10, 2, 4);
            this.tableLayoutPanel3.Controls.Add(this.label3, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.label5, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.label4, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_deviceID, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_linkTestInterval, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_retry, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_T3, 3, 0);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_T5, 3, 1);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_T6, 3, 2);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_T7, 3, 3);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_T8, 3, 4);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(12, 162);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(315, 145);
            this.tableLayoutPanel3.TabIndex = 141;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 75F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Controls.Add(this.uiLbl_IP, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.label12, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.uiTbx_IP, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.uiTbx_port, 1, 1);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(12, 310);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(315, 58);
            this.tableLayoutPanel4.TabIndex = 142;
            // 
            // uiBtn_Option
            // 
            this.uiBtn_Option.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiBtn_Option.ForeColor = System.Drawing.Color.DarkGreen;
            this.uiBtn_Option.Location = new System.Drawing.Point(15, 517);
            this.uiBtn_Option.Name = "uiBtn_Option";
            this.uiBtn_Option.Size = new System.Drawing.Size(309, 48);
            this.uiBtn_Option.TabIndex = 143;
            this.uiBtn_Option.Text = "OPTION";
            this.uiBtn_Option.UseVisualStyleBackColor = true;
            this.uiBtn_Option.Click += new System.EventHandler(this.uiBtn_Option_Click);
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 2;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Controls.Add(this.uiRdo_Active, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.uiRdo_Passive, 1, 0);
            this.tableLayoutPanel7.Location = new System.Drawing.Point(12, 127);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(315, 32);
            this.tableLayoutPanel7.TabIndex = 144;
            // 
            // uiRdo_Active
            // 
            this.uiRdo_Active.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_Active.Font = new System.Drawing.Font("맑은 고딕", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_Active.ForeColor = System.Drawing.Color.DarkRed;
            this.uiRdo_Active.Location = new System.Drawing.Point(3, 3);
            this.uiRdo_Active.Name = "uiRdo_Active";
            this.uiRdo_Active.Size = new System.Drawing.Size(151, 26);
            this.uiRdo_Active.TabIndex = 0;
            this.uiRdo_Active.TabStop = true;
            this.uiRdo_Active.Text = "Active";
            this.uiRdo_Active.UseVisualStyleBackColor = true;
            this.uiRdo_Active.Click += new System.EventHandler(this.UiRdo_Active_Click);
            // 
            // uiRdo_Passive
            // 
            this.uiRdo_Passive.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_Passive.Font = new System.Drawing.Font("맑은 고딕", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_Passive.ForeColor = System.Drawing.Color.DarkGreen;
            this.uiRdo_Passive.Location = new System.Drawing.Point(160, 3);
            this.uiRdo_Passive.Name = "uiRdo_Passive";
            this.uiRdo_Passive.Size = new System.Drawing.Size(152, 26);
            this.uiRdo_Passive.TabIndex = 1;
            this.uiRdo_Passive.TabStop = true;
            this.uiRdo_Passive.Text = "Passive";
            this.uiRdo_Passive.UseVisualStyleBackColor = true;
            this.uiRdo_Passive.Click += new System.EventHandler(this.UiRdo_Passive_Click);
            // 
            // GEMDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(677, 573);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel7);
            this.Controls.Add(this.uiBtn_Option);
            this.Controls.Add(this.tableLayoutPanel4);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.uiBtn_close);
            this.Controls.Add(this.uiBtn_SendMsg);
            this.Controls.Add(this.uiTbx_Msg);
            this.Controls.Add(this.uiList_Log);
            this.Controls.Add(this.uiLbl_HostIP);
            this.Controls.Add(this.uiLbl_ControlState);
            this.Controls.Add(this.uiLbl_Established);
            this.Controls.Add(this.uiLbl_Connection);
            this.Controls.Add(this.uiBtn_SandAndApply);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GEMDialog";
            this.ShowInTaskbar = false;
            this.Text = "SECS/GEM";
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        //public AxEZGEMLib.AxEZGEM uiGEM;
        private System.Windows.Forms.Label uiLbl_HostIP;
        public System.Windows.Forms.Label uiLbl_ControlState;
        private System.Windows.Forms.Label uiLbl_Established;
        private System.Windows.Forms.Label uiLbl_Connection;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Timer Timer_setSvid;
        private System.Windows.Forms.Label uiLbl_IP;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        protected System.Windows.Forms.Button uiBtn_SendMsg;
        protected System.Windows.Forms.TextBox uiTbx_Msg;
        protected System.Windows.Forms.ListBox uiList_Log;
        protected System.Windows.Forms.Button uiBtn_SandAndApply;
        protected System.Windows.Forms.TextBox uiTbx_IP;
        protected System.Windows.Forms.TextBox uiTbx_T8;
        protected System.Windows.Forms.TextBox uiTbx_T7;
        protected System.Windows.Forms.TextBox uiTbx_T6;
        protected System.Windows.Forms.TextBox uiTbx_T5;
        protected System.Windows.Forms.TextBox uiTbx_T3;
        protected System.Windows.Forms.TextBox uiTbx_retry;
        protected System.Windows.Forms.TextBox uiTbx_linkTestInterval;
        protected System.Windows.Forms.TextBox uiTbx_port;
        protected System.Windows.Forms.TextBox uiTbx_deviceID;
        protected System.Windows.Forms.Button uiBtn_close;
        protected System.Windows.Forms.TextBox uiTbx_ModelName;
        protected System.Windows.Forms.TextBox uiTbx_SoftRev;
        protected System.Windows.Forms.CheckBox uiCbx_SpoolOverwrite;
        protected System.Windows.Forms.CheckBox uiCbx_SpoolUse;
        protected System.Windows.Forms.TextBox uiTbx_SpoolMaxTransmit;
        protected System.Windows.Forms.TextBox uiTbx_SpoolMaxCount;
        protected System.Windows.Forms.RadioButton uiRdo_Offline;
        protected System.Windows.Forms.RadioButton uiRdo_Local;
        protected System.Windows.Forms.RadioButton uiRdo_Remote;
        protected System.Windows.Forms.RadioButton uiRdo_Stop;
        protected System.Windows.Forms.RadioButton uiRdo_Start;
        protected System.Windows.Forms.Button uiBtn_Option;
        protected System.Windows.Forms.RadioButton uiRdo_Active;
        protected System.Windows.Forms.RadioButton uiRdo_Passive;
    }
}

