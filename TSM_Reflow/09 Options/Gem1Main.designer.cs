namespace TSM_Reflow.GEM
{
    partial class GEM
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

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GEM));
            this.m_btSend = new System.Windows.Forms.Button();
            this.m_editMSG = new System.Windows.Forms.TextBox();
            this.m_listLog = new System.Windows.Forms.ListBox();
            this.m_staticHostIP = new System.Windows.Forms.Label();
            this.m_staticControl = new System.Windows.Forms.Label();
            this.m_staticCommState = new System.Windows.Forms.Label();
            this.m_staticConnect = new System.Windows.Forms.Label();
            this.m_btSave = new System.Windows.Forms.Button();
            this.m_btLoopBack = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.m_radioPassive = new System.Windows.Forms.RadioButton();
            this.m_radioActive = new System.Windows.Forms.RadioButton();
            this.m_editIP = new System.Windows.Forms.TextBox();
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
            this.m_editT8 = new System.Windows.Forms.TextBox();
            this.m_editT7 = new System.Windows.Forms.TextBox();
            this.m_editT6 = new System.Windows.Forms.TextBox();
            this.m_editT5 = new System.Windows.Forms.TextBox();
            this.m_editT3 = new System.Windows.Forms.TextBox();
            this.m_editRetry = new System.Windows.Forms.TextBox();
            this.m_editLinkTest = new System.Windows.Forms.TextBox();
            this.m_editPort = new System.Windows.Forms.TextBox();
            this.m_editDevid = new System.Windows.Forms.TextBox();
            this.m_btRemote = new System.Windows.Forms.Button();
            this.m_btLocal = new System.Windows.Forms.Button();
            this.m_btOffline = new System.Windows.Forms.Button();
            this.m_btExit = new System.Windows.Forms.Button();
            this.m_btStop = new System.Windows.Forms.Button();
            this.m_btStart = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.Time_Start = new System.Windows.Forms.Timer(this.components);
            this.btnLog = new System.Windows.Forms.Button();
            this.btnFileList = new System.Windows.Forms.Button();
            this.Timer_setSvid = new System.Windows.Forms.Timer(this.components);
            this.buttonClose = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // m_btSend
            // 
            this.m_btSend.Location = new System.Drawing.Point(537, 427);
            this.m_btSend.Name = "m_btSend";
            this.m_btSend.Size = new System.Drawing.Size(57, 22);
            this.m_btSend.TabIndex = 119;
            this.m_btSend.Text = "Send";
            this.m_btSend.UseVisualStyleBackColor = true;
            this.m_btSend.Click += new System.EventHandler(this.m_btSend_Click);
            // 
            // m_editMSG
            // 
            this.m_editMSG.Location = new System.Drawing.Point(261, 428);
            this.m_editMSG.Name = "m_editMSG";
            this.m_editMSG.Size = new System.Drawing.Size(271, 21);
            this.m_editMSG.TabIndex = 118;
            // 
            // m_listLog
            // 
            this.m_listLog.FormattingEnabled = true;
            this.m_listLog.ItemHeight = 12;
            this.m_listLog.Location = new System.Drawing.Point(258, 28);
            this.m_listLog.Name = "m_listLog";
            this.m_listLog.Size = new System.Drawing.Size(334, 388);
            this.m_listLog.TabIndex = 117;
            // 
            // m_staticHostIP
            // 
            this.m_staticHostIP.AutoSize = true;
            this.m_staticHostIP.Location = new System.Drawing.Point(147, 479);
            this.m_staticHostIP.Name = "m_staticHostIP";
            this.m_staticHostIP.Size = new System.Drawing.Size(53, 12);
            this.m_staticHostIP.TabIndex = 116;
            this.m_staticHostIP.Text = "127.0.0.1";
            // 
            // m_staticControl
            // 
            this.m_staticControl.AutoSize = true;
            this.m_staticControl.Location = new System.Drawing.Point(147, 463);
            this.m_staticControl.Name = "m_staticControl";
            this.m_staticControl.Size = new System.Drawing.Size(55, 12);
            this.m_staticControl.TabIndex = 115;
            this.m_staticControl.Text = "OFFLINE";
            // 
            // m_staticCommState
            // 
            this.m_staticCommState.AutoSize = true;
            this.m_staticCommState.Location = new System.Drawing.Point(147, 447);
            this.m_staticCommState.Name = "m_staticCommState";
            this.m_staticCommState.Size = new System.Drawing.Size(63, 12);
            this.m_staticCommState.TabIndex = 114;
            this.m_staticCommState.Text = "DISABLED";
            // 
            // m_staticConnect
            // 
            this.m_staticConnect.AutoSize = true;
            this.m_staticConnect.Location = new System.Drawing.Point(147, 431);
            this.m_staticConnect.Name = "m_staticConnect";
            this.m_staticConnect.Size = new System.Drawing.Size(112, 12);
            this.m_staticConnect.TabIndex = 113;
            this.m_staticConnect.Text = "NOT CONNECTED";
            // 
            // m_btSave
            // 
            this.m_btSave.Location = new System.Drawing.Point(33, 379);
            this.m_btSave.Name = "m_btSave";
            this.m_btSave.Size = new System.Drawing.Size(195, 34);
            this.m_btSave.TabIndex = 112;
            this.m_btSave.Text = "SAVE && APPLY";
            this.m_btSave.UseVisualStyleBackColor = true;
            this.m_btSave.Click += new System.EventHandler(this.m_btSave_Click);
            // 
            // m_btLoopBack
            // 
            this.m_btLoopBack.Location = new System.Drawing.Point(159, 309);
            this.m_btLoopBack.Name = "m_btLoopBack";
            this.m_btLoopBack.Size = new System.Drawing.Size(76, 62);
            this.m_btLoopBack.TabIndex = 111;
            this.m_btLoopBack.Text = "LOOP BACK";
            this.m_btLoopBack.UseVisualStyleBackColor = true;
            this.m_btLoopBack.Visible = false;
            this.m_btLoopBack.Click += new System.EventHandler(this.m_btLoopBack_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.m_radioPassive);
            this.groupBox1.Controls.Add(this.m_radioActive);
            this.groupBox1.Location = new System.Drawing.Point(26, 299);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(126, 74);
            this.groupBox1.TabIndex = 110;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Mode Select";
            this.groupBox1.Visible = false;
            // 
            // m_radioPassive
            // 
            this.m_radioPassive.AutoSize = true;
            this.m_radioPassive.Location = new System.Drawing.Point(6, 42);
            this.m_radioPassive.Name = "m_radioPassive";
            this.m_radioPassive.Size = new System.Drawing.Size(114, 16);
            this.m_radioPassive.TabIndex = 1;
            this.m_radioPassive.TabStop = true;
            this.m_radioPassive.Text = "PASSIVE MODE";
            this.m_radioPassive.UseVisualStyleBackColor = true;
            this.m_radioPassive.CheckedChanged += new System.EventHandler(this.m_radioPassive_CheckedChanged);
            // 
            // m_radioActive
            // 
            this.m_radioActive.AutoSize = true;
            this.m_radioActive.Location = new System.Drawing.Point(6, 20);
            this.m_radioActive.Name = "m_radioActive";
            this.m_radioActive.Size = new System.Drawing.Size(107, 16);
            this.m_radioActive.TabIndex = 0;
            this.m_radioActive.TabStop = true;
            this.m_radioActive.Text = "ACTIVE MODE";
            this.m_radioActive.UseVisualStyleBackColor = true;
            this.m_radioActive.CheckedChanged += new System.EventHandler(this.m_radioActive_CheckedChanged);
            // 
            // m_editIP
            // 
            this.m_editIP.Location = new System.Drawing.Point(79, 273);
            this.m_editIP.Name = "m_editIP";
            this.m_editIP.Size = new System.Drawing.Size(147, 21);
            this.m_editIP.TabIndex = 109;
            this.m_editIP.Visible = false;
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
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(145, 243);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(19, 12);
            this.label10.TabIndex = 107;
            this.label10.Text = "T8";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(145, 219);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(19, 12);
            this.label9.TabIndex = 106;
            this.label9.Text = "T7";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(145, 193);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(19, 12);
            this.label8.TabIndex = 105;
            this.label8.Text = "T6";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(145, 165);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(19, 12);
            this.label7.TabIndex = 104;
            this.label7.Text = "T5";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(145, 139);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(19, 12);
            this.label6.TabIndex = 103;
            this.label6.Text = "T3";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(21, 220);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 12);
            this.label5.TabIndex = 102;
            this.label5.Text = "RETRY";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 12);
            this.label4.TabIndex = 101;
            this.label4.Text = "Link Test";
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
            // m_editT8
            // 
            this.m_editT8.Location = new System.Drawing.Point(175, 243);
            this.m_editT8.Name = "m_editT8";
            this.m_editT8.Size = new System.Drawing.Size(52, 21);
            this.m_editT8.TabIndex = 97;
            // 
            // m_editT7
            // 
            this.m_editT7.Location = new System.Drawing.Point(175, 217);
            this.m_editT7.Name = "m_editT7";
            this.m_editT7.Size = new System.Drawing.Size(52, 21);
            this.m_editT7.TabIndex = 96;
            // 
            // m_editT6
            // 
            this.m_editT6.Location = new System.Drawing.Point(175, 189);
            this.m_editT6.Name = "m_editT6";
            this.m_editT6.Size = new System.Drawing.Size(52, 21);
            this.m_editT6.TabIndex = 95;
            // 
            // m_editT5
            // 
            this.m_editT5.Location = new System.Drawing.Point(175, 163);
            this.m_editT5.Name = "m_editT5";
            this.m_editT5.Size = new System.Drawing.Size(52, 21);
            this.m_editT5.TabIndex = 94;
            // 
            // m_editT3
            // 
            this.m_editT3.Location = new System.Drawing.Point(175, 135);
            this.m_editT3.Name = "m_editT3";
            this.m_editT3.Size = new System.Drawing.Size(52, 21);
            this.m_editT3.TabIndex = 93;
            // 
            // m_editRetry
            // 
            this.m_editRetry.Location = new System.Drawing.Point(79, 216);
            this.m_editRetry.Name = "m_editRetry";
            this.m_editRetry.Size = new System.Drawing.Size(52, 21);
            this.m_editRetry.TabIndex = 92;
            // 
            // m_editLinkTest
            // 
            this.m_editLinkTest.Location = new System.Drawing.Point(79, 190);
            this.m_editLinkTest.Name = "m_editLinkTest";
            this.m_editLinkTest.Size = new System.Drawing.Size(52, 21);
            this.m_editLinkTest.TabIndex = 91;
            // 
            // m_editPort
            // 
            this.m_editPort.Location = new System.Drawing.Point(79, 163);
            this.m_editPort.Name = "m_editPort";
            this.m_editPort.Size = new System.Drawing.Size(52, 21);
            this.m_editPort.TabIndex = 89;
            // 
            // m_editDevid
            // 
            this.m_editDevid.Location = new System.Drawing.Point(79, 135);
            this.m_editDevid.Name = "m_editDevid";
            this.m_editDevid.Size = new System.Drawing.Size(52, 21);
            this.m_editDevid.TabIndex = 88;
            // 
            // m_btRemote
            // 
            this.m_btRemote.Location = new System.Drawing.Point(180, 89);
            this.m_btRemote.Name = "m_btRemote";
            this.m_btRemote.Size = new System.Drawing.Size(76, 36);
            this.m_btRemote.TabIndex = 87;
            this.m_btRemote.Text = "REMOTE";
            this.m_btRemote.UseVisualStyleBackColor = true;
            this.m_btRemote.Click += new System.EventHandler(this.m_btRemote_Click);
            // 
            // m_btLocal
            // 
            this.m_btLocal.Location = new System.Drawing.Point(98, 89);
            this.m_btLocal.Name = "m_btLocal";
            this.m_btLocal.Size = new System.Drawing.Size(76, 36);
            this.m_btLocal.TabIndex = 86;
            this.m_btLocal.Text = "LOCAL";
            this.m_btLocal.UseVisualStyleBackColor = true;
            this.m_btLocal.Click += new System.EventHandler(this.m_btLocal_Click);
            // 
            // m_btOffline
            // 
            this.m_btOffline.Location = new System.Drawing.Point(19, 89);
            this.m_btOffline.Name = "m_btOffline";
            this.m_btOffline.Size = new System.Drawing.Size(76, 36);
            this.m_btOffline.TabIndex = 85;
            this.m_btOffline.Text = "OFFLINE";
            this.m_btOffline.UseVisualStyleBackColor = true;
            this.m_btOffline.Click += new System.EventHandler(this.m_btOffline_Click);
            // 
            // m_btExit
            // 
            this.m_btExit.Location = new System.Drawing.Point(553, 463);
            this.m_btExit.Name = "m_btExit";
            this.m_btExit.Size = new System.Drawing.Size(155, 52);
            this.m_btExit.TabIndex = 84;
            this.m_btExit.Text = "EXIT";
            this.m_btExit.UseVisualStyleBackColor = true;
            this.m_btExit.Visible = false;
            this.m_btExit.Click += new System.EventHandler(this.m_btExit_Click);
            // 
            // m_btStop
            // 
            this.m_btStop.Location = new System.Drawing.Point(19, 57);
            this.m_btStop.Name = "m_btStop";
            this.m_btStop.Size = new System.Drawing.Size(76, 22);
            this.m_btStop.TabIndex = 83;
            this.m_btStop.Text = "STOP";
            this.m_btStop.UseVisualStyleBackColor = true;
            this.m_btStop.Click += new System.EventHandler(this.m_btStop_Click);
            // 
            // m_btStart
            // 
            this.m_btStart.Location = new System.Drawing.Point(19, 29);
            this.m_btStart.Name = "m_btStart";
            this.m_btStart.Size = new System.Drawing.Size(76, 22);
            this.m_btStart.TabIndex = 82;
            this.m_btStart.Text = "START";
            this.m_btStart.UseVisualStyleBackColor = true;
            this.m_btStart.Click += new System.EventHandler(this.m_btStart_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(21, 164);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(38, 12);
            this.label12.TabIndex = 121;
            this.label12.Text = "PORT";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(21, 138);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(40, 12);
            this.label13.TabIndex = 120;
            this.label13.Text = "DEVID";
            // 
            // Time_Start
            // 
            this.Time_Start.Tick += new System.EventHandler(this.Time_Start_Tick);
            // 
            // btnLog
            // 
            this.btnLog.Location = new System.Drawing.Point(625, 52);
            this.btnLog.Name = "btnLog";
            this.btnLog.Size = new System.Drawing.Size(62, 26);
            this.btnLog.TabIndex = 122;
            this.btnLog.Text = "log";
            this.btnLog.UseVisualStyleBackColor = true;
            this.btnLog.Visible = false;
            this.btnLog.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnFileList
            // 
            this.btnFileList.Location = new System.Drawing.Point(627, 93);
            this.btnFileList.Name = "btnFileList";
            this.btnFileList.Size = new System.Drawing.Size(59, 22);
            this.btnFileList.TabIndex = 123;
            this.btnFileList.Text = "file list";
            this.btnFileList.UseVisualStyleBackColor = true;
            this.btnFileList.Visible = false;
            this.btnFileList.Click += new System.EventHandler(this.btnFileList_Click);
            // 
            // Timer_setSvid
            // 
            this.Timer_setSvid.Interval = 1000;
            this.Timer_setSvid.Tick += new System.EventHandler(this.Timer_setSvid_Tick);
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(98, 28);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(155, 52);
            this.buttonClose.TabIndex = 124;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // GEM
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(711, 515);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.btnFileList);
            this.Controls.Add(this.btnLog);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.m_btSend);
            this.Controls.Add(this.m_editMSG);
            this.Controls.Add(this.m_listLog);
            this.Controls.Add(this.m_staticHostIP);
            this.Controls.Add(this.m_staticControl);
            this.Controls.Add(this.m_staticCommState);
            this.Controls.Add(this.m_staticConnect);
            this.Controls.Add(this.m_btSave);
            this.Controls.Add(this.m_btLoopBack);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.m_editIP);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.m_editT8);
            this.Controls.Add(this.m_editT7);
            this.Controls.Add(this.m_editT6);
            this.Controls.Add(this.m_editT5);
            this.Controls.Add(this.m_editT3);
            this.Controls.Add(this.m_editRetry);
            this.Controls.Add(this.m_editLinkTest);
            this.Controls.Add(this.m_editPort);
            this.Controls.Add(this.m_editDevid);
            this.Controls.Add(this.m_btRemote);
            this.Controls.Add(this.m_btLocal);
            this.Controls.Add(this.m_btOffline);
            this.Controls.Add(this.m_btExit);
            this.Controls.Add(this.m_btStop);
            this.Controls.Add(this.m_btStart);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GEM";
            this.ShowInTaskbar = false;
            this.Text = "SECS/GEM";
            this.Load += new System.EventHandler(this.GEM_Load);
            this.Shown += new System.EventHandler(this.GEM_Shown);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button m_btSend;
        private System.Windows.Forms.TextBox m_editMSG;
        private System.Windows.Forms.ListBox m_listLog;
        private System.Windows.Forms.Label m_staticHostIP;
        public System.Windows.Forms.Label m_staticControl;
        private System.Windows.Forms.Label m_staticCommState;
        private System.Windows.Forms.Label m_staticConnect;
        private System.Windows.Forms.Button m_btSave;
        private System.Windows.Forms.Button m_btLoopBack;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton m_radioPassive;
        private System.Windows.Forms.RadioButton m_radioActive;
        private System.Windows.Forms.TextBox m_editIP;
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
        private System.Windows.Forms.TextBox m_editT8;
        private System.Windows.Forms.TextBox m_editT7;
        private System.Windows.Forms.TextBox m_editT6;
        private System.Windows.Forms.TextBox m_editT5;
        private System.Windows.Forms.TextBox m_editT3;
        private System.Windows.Forms.TextBox m_editRetry;
        private System.Windows.Forms.TextBox m_editLinkTest;
        private System.Windows.Forms.TextBox m_editPort;
        private System.Windows.Forms.TextBox m_editDevid;
        public System.Windows.Forms.Button m_btRemote;
        public System.Windows.Forms.Button m_btLocal;
        public System.Windows.Forms.Button m_btOffline;
        private System.Windows.Forms.Button m_btExit;
        private System.Windows.Forms.Button m_btStop;
        private System.Windows.Forms.Button m_btStart;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Timer Time_Start;
        private System.Windows.Forms.Button btnLog;
        private System.Windows.Forms.Button btnFileList;
        private System.Windows.Forms.Timer Timer_setSvid;
        private System.Windows.Forms.Button buttonClose;
    }
}

