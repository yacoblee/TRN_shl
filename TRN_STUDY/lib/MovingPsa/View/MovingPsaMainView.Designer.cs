namespace MovingPsa.View
{
    partial class MovingPsaMainView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip MenuMain;
        private System.Windows.Forms.ToolStripMenuItem MenuSettings;
        private System.Windows.Forms.ToolStripMenuItem MenuLog;
        private System.Windows.Forms.GroupBox GrpTankValve;
        private System.Windows.Forms.Panel PnlTankDrawing;
        private System.Windows.Forms.PictureBox PicTank;
        private System.Windows.Forms.Panel PnlTankAFill;
        private System.Windows.Forms.Panel PnlTankBFill;
        private System.Windows.Forms.Label LblTankA;
        private System.Windows.Forms.Label LblTankB;
        private System.Windows.Forms.Label LblN2Out;
        private System.Windows.Forms.Label LblV910;
        private System.Windows.Forms.Label LblV1112;
        private System.Windows.Forms.Label LblV1314;
        private System.Windows.Forms.Label LblV12;
        private System.Windows.Forms.Label LblV34;
        private System.Windows.Forms.Label LblV5;
        private System.Windows.Forms.Label LblV6;
        private System.Windows.Forms.Label LblV78;
        private System.Windows.Forms.Label MarkV910;
        private System.Windows.Forms.Label MarkV1112;
        private System.Windows.Forms.Label MarkV1314;
        private System.Windows.Forms.Label MarkV12;
        private System.Windows.Forms.Label MarkV34;
        private System.Windows.Forms.Label MarkV5;
        private System.Windows.Forms.Label MarkV6;
        private System.Windows.Forms.Label MarkV78;
        private System.Windows.Forms.GroupBox GrpPsaSetup;
        private System.Windows.Forms.Label LblSetTimeTitle;
        private System.Windows.Forms.Label LblSwingTime;
        private System.Windows.Forms.TextBox TxtSwingTime;
        private System.Windows.Forms.Label LblVentTime;
        private System.Windows.Forms.TextBox TxtVentTime;
        private System.Windows.Forms.CheckBox ChkAutoCalculateVentTime;
        private System.Windows.Forms.Label LblVentDelay;
        private System.Windows.Forms.TextBox TxtVentDelay;
        private System.Windows.Forms.Label LblEq;
        private System.Windows.Forms.TextBox TxtEq;
        private System.Windows.Forms.Label LblSwingDelay;
        private System.Windows.Forms.TextBox TxtSwingDelay;
        private System.Windows.Forms.Label LblO2Ppm;
        private System.Windows.Forms.TextBox TxtO2Ppm;
        private System.Windows.Forms.Label LblEcoPsa;
        private System.Windows.Forms.ComboBox CmbEcoPsa;
        private System.Windows.Forms.Button BtnReset;
        private System.Windows.Forms.Button BtnSendTest;
        private System.Windows.Forms.Panel PnlNotice;
        private System.Windows.Forms.Label LblNotice;
        private System.Windows.Forms.ProgressBar ProgressConnecting;
        private System.Windows.Forms.Label LblStatus;
        private System.Windows.Forms.Button BtnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.MenuMain = new System.Windows.Forms.MenuStrip();
            this.MenuSettings = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuLog = new System.Windows.Forms.ToolStripMenuItem();
            this.GrpTankValve = new System.Windows.Forms.GroupBox();
            this.PnlTankDrawing = new System.Windows.Forms.Panel();
            this.PicTank = new System.Windows.Forms.PictureBox();
            this.PnlTankAFill = new System.Windows.Forms.Panel();
            this.PnlTankBFill = new System.Windows.Forms.Panel();
            this.LblTankA = new System.Windows.Forms.Label();
            this.LblTankB = new System.Windows.Forms.Label();
            this.LblN2Out = new System.Windows.Forms.Label();
            this.LblV910 = new System.Windows.Forms.Label();
            this.LblV1112 = new System.Windows.Forms.Label();
            this.LblV1314 = new System.Windows.Forms.Label();
            this.LblV12 = new System.Windows.Forms.Label();
            this.LblV34 = new System.Windows.Forms.Label();
            this.LblV5 = new System.Windows.Forms.Label();
            this.LblV6 = new System.Windows.Forms.Label();
            this.LblV78 = new System.Windows.Forms.Label();
            this.MarkV910 = new System.Windows.Forms.Label();
            this.MarkV1112 = new System.Windows.Forms.Label();
            this.MarkV1314 = new System.Windows.Forms.Label();
            this.MarkV12 = new System.Windows.Forms.Label();
            this.MarkV34 = new System.Windows.Forms.Label();
            this.MarkV5 = new System.Windows.Forms.Label();
            this.MarkV6 = new System.Windows.Forms.Label();
            this.MarkV78 = new System.Windows.Forms.Label();
            this.GrpPsaSetup = new System.Windows.Forms.GroupBox();
            this.LblSetTimeTitle = new System.Windows.Forms.Label();
            this.LblSwingTime = new System.Windows.Forms.Label();
            this.TxtSwingTime = new System.Windows.Forms.TextBox();
            this.LblVentTime = new System.Windows.Forms.Label();
            this.TxtVentTime = new System.Windows.Forms.TextBox();
            this.ChkAutoCalculateVentTime = new System.Windows.Forms.CheckBox();
            this.LblVentDelay = new System.Windows.Forms.Label();
            this.TxtVentDelay = new System.Windows.Forms.TextBox();
            this.LblEq = new System.Windows.Forms.Label();
            this.TxtEq = new System.Windows.Forms.TextBox();
            this.LblSwingDelay = new System.Windows.Forms.Label();
            this.TxtSwingDelay = new System.Windows.Forms.TextBox();
            this.LblO2Ppm = new System.Windows.Forms.Label();
            this.TxtO2Ppm = new System.Windows.Forms.TextBox();
            this.LblEcoPsa = new System.Windows.Forms.Label();
            this.CmbEcoPsa = new System.Windows.Forms.ComboBox();
            this.BtnReset = new System.Windows.Forms.Button();
            this.BtnSendTest = new System.Windows.Forms.Button();
            this.PnlNotice = new System.Windows.Forms.Panel();
            this.LblNotice = new System.Windows.Forms.Label();
            this.ProgressConnecting = new System.Windows.Forms.ProgressBar();
            this.LblStatus = new System.Windows.Forms.Label();
            this.BtnClose = new System.Windows.Forms.Button();
            this.MenuMain.SuspendLayout();
            this.GrpTankValve.SuspendLayout();
            this.PnlTankDrawing.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.PicTank)).BeginInit();
            this.GrpPsaSetup.SuspendLayout();
            this.PnlNotice.SuspendLayout();
            this.SuspendLayout();
            // 
            // MenuMain
            // 
            this.MenuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.MenuSettings, this.MenuLog });
            this.MenuMain.Location = new System.Drawing.Point(0, 0);
            this.MenuMain.Name = "MenuMain";
            this.MenuMain.Size = new System.Drawing.Size(980, 24);
            this.MenuMain.TabIndex = 0;
            this.MenuMain.Text = "menuStrip1";
            // 
            // MenuSettings
            // 
            this.MenuSettings.Name = "MenuSettings";
            this.MenuSettings.Size = new System.Drawing.Size(61, 20);
            this.MenuSettings.Text = "연결 설정";
            this.MenuSettings.Click += new System.EventHandler(this.MenuSettings_Click);
            // 
            // MenuLog
            // 
            this.MenuLog.Name = "MenuLog";
            this.MenuLog.Size = new System.Drawing.Size(39, 20);
            this.MenuLog.Text = "Log";
            this.MenuLog.Click += new System.EventHandler(this.MenuLog_Click);
            // 
            // GrpTankValve
            // 
            this.GrpTankValve.Controls.Add(this.PnlTankDrawing);
            this.GrpTankValve.Location = new System.Drawing.Point(12, 36);
            this.GrpTankValve.Name = "GrpTankValve";
            this.GrpTankValve.Size = new System.Drawing.Size(480, 330);
            this.GrpTankValve.TabIndex = 1;
            this.GrpTankValve.TabStop = false;
            this.GrpTankValve.Text = "(M)PSA Tank Valve";
            // 
            // PnlTankDrawing
            // 
            this.PnlTankDrawing.BackColor = System.Drawing.Color.White;
            this.PnlTankDrawing.BackgroundImage = global::MovingPsa.Properties.Resources.PSATank;
            this.PnlTankDrawing.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.PnlTankDrawing.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PnlTankDrawing.Controls.Add(this.PicTank);
            this.PnlTankDrawing.Controls.Add(this.PnlTankAFill);
            this.PnlTankDrawing.Controls.Add(this.PnlTankBFill);
            this.PnlTankDrawing.Controls.Add(this.MarkV910);
            this.PnlTankDrawing.Controls.Add(this.MarkV1112);
            this.PnlTankDrawing.Controls.Add(this.MarkV1314);
            this.PnlTankDrawing.Controls.Add(this.MarkV12);
            this.PnlTankDrawing.Controls.Add(this.MarkV34);
            this.PnlTankDrawing.Controls.Add(this.MarkV5);
            this.PnlTankDrawing.Controls.Add(this.MarkV6);
            this.PnlTankDrawing.Controls.Add(this.MarkV78);
            this.PnlTankDrawing.Controls.Add(this.LblTankA);
            this.PnlTankDrawing.Controls.Add(this.LblTankB);
            this.PnlTankDrawing.Controls.Add(this.LblN2Out);
            this.PnlTankDrawing.Controls.Add(this.LblV910);
            this.PnlTankDrawing.Controls.Add(this.LblV1112);
            this.PnlTankDrawing.Controls.Add(this.LblV1314);
            this.PnlTankDrawing.Controls.Add(this.LblV12);
            this.PnlTankDrawing.Controls.Add(this.LblV34);
            this.PnlTankDrawing.Controls.Add(this.LblV5);
            this.PnlTankDrawing.Controls.Add(this.LblV6);
            this.PnlTankDrawing.Controls.Add(this.LblV78);
            this.PnlTankDrawing.Location = new System.Drawing.Point(14, 24);
            this.PnlTankDrawing.Name = "PnlTankDrawing";
            this.PnlTankDrawing.Size = new System.Drawing.Size(451, 266);
            this.PnlTankDrawing.TabIndex = 0;
            // 
            // PicTank
            // 
            this.PicTank.BackColor = System.Drawing.Color.White;
            this.PicTank.Location = new System.Drawing.Point(0, 0);
            this.PicTank.Name = "PicTank";
            this.PicTank.Size = new System.Drawing.Size(451, 266);
            this.PicTank.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Normal;
            this.PicTank.TabIndex = 0;
            this.PicTank.TabStop = false;
            this.PicTank.Visible = false;
            // 
            this.PnlTankAFill.BackColor = System.Drawing.Color.FromArgb(72, 164, 235);
            this.PnlTankAFill.Location = new System.Drawing.Point(43, 83);
            this.PnlTankAFill.Name = "PnlTankAFill";
            this.PnlTankAFill.Size = new System.Drawing.Size(18, 1);
            this.PnlTankBFill.BackColor = System.Drawing.Color.FromArgb(72, 164, 235);
            this.PnlTankBFill.Location = new System.Drawing.Point(252, 83);
            this.PnlTankBFill.Name = "PnlTankBFill";
            this.PnlTankBFill.Size = new System.Drawing.Size(18, 1);
            // Labels
            // 
            // PSATank.png 원본(451 x 266)을 PnlTankDrawing.BackgroundImageLayout=None 으로 표시한다.
            // 아래 좌표는 이미지 원본 좌표계 기준이므로 PictureBox 확대/축소 영향을 받지 않는다.
            ConfigureValveTextLabel(this.LblV910, "V9,10", 78, 48, 48, 18);
            ConfigureValveTextLabel(this.LblV1112, "V11,12", 190, 48, 56, 18);
            ConfigureValveTextLabel(this.LblV1314, "V13,14", 134, 78, 58, 18);
            ConfigureValveTextLabel(this.LblV5, "V5", 86, 154, 28, 18);
            ConfigureValveTextLabel(this.LblV6, "V6", 200, 154, 28, 18);
            ConfigureValveTextLabel(this.LblTankA, "TankA", 2, 44, 45, 18);
            ConfigureValveTextLabel(this.LblTankB, "TankB", 268, 44, 45, 18);
            ConfigureValveTextLabel(this.LblV78, "V7,8", 140, 220, 42, 18);
            ConfigureValveTextLabel(this.LblV12, "V1,2", 77, 244, 42, 18);
            ConfigureValveTextLabel(this.LblV34, "V3,4", 195, 244, 42, 18);
            ConfigureValveTextLabel(this.LblN2Out, "N2 Out", 350, 44, 45, 18);
            ConfigureValveMark(this.MarkV910, 92, 29);
            ConfigureValveMark(this.MarkV1112, 207, 29);
            ConfigureValveMark(this.MarkV1314, 153, 59);
            ConfigureValveMark(this.MarkV5, 93, 176);
            ConfigureValveMark(this.MarkV6, 207, 176);
            ConfigureValveMark(this.MarkV78, 153, 199);
            ConfigureValveMark(this.MarkV12, 93, 225);
            ConfigureValveMark(this.MarkV34, 207, 225);
            // 
            // GrpPsaSetup
            // 
            this.GrpPsaSetup.Controls.Add(this.LblSetTimeTitle);
            this.GrpPsaSetup.Controls.Add(this.LblSwingTime);
            this.GrpPsaSetup.Controls.Add(this.TxtSwingTime);
            this.GrpPsaSetup.Controls.Add(this.LblVentTime);
            this.GrpPsaSetup.Controls.Add(this.TxtVentTime);
            this.GrpPsaSetup.Controls.Add(this.ChkAutoCalculateVentTime);
            this.GrpPsaSetup.Controls.Add(this.LblVentDelay);
            this.GrpPsaSetup.Controls.Add(this.TxtVentDelay);
            this.GrpPsaSetup.Controls.Add(this.LblEq);
            this.GrpPsaSetup.Controls.Add(this.TxtEq);
            this.GrpPsaSetup.Controls.Add(this.LblSwingDelay);
            this.GrpPsaSetup.Controls.Add(this.TxtSwingDelay);
            this.GrpPsaSetup.Controls.Add(this.LblO2Ppm);
            this.GrpPsaSetup.Controls.Add(this.TxtO2Ppm);
            this.GrpPsaSetup.Controls.Add(this.LblEcoPsa);
            this.GrpPsaSetup.Controls.Add(this.CmbEcoPsa);
            this.GrpPsaSetup.Controls.Add(this.BtnReset);
            this.GrpPsaSetup.Controls.Add(this.PnlNotice);
            this.GrpPsaSetup.Location = new System.Drawing.Point(500, 36);
            this.GrpPsaSetup.Name = "GrpPsaSetup";
            this.GrpPsaSetup.Size = new System.Drawing.Size(460, 330);
            this.GrpPsaSetup.TabIndex = 2;
            this.GrpPsaSetup.TabStop = false;
            this.GrpPsaSetup.Text = "(M)PSA Setup";
            // 
            // Labels / TextBoxes
            // 
            this.LblSetTimeTitle.ForeColor = System.Drawing.Color.RoyalBlue;
            this.LblSetTimeTitle.Location = new System.Drawing.Point(36, 28);
            this.LblSetTimeTitle.Name = "LblSetTimeTitle";
            this.LblSetTimeTitle.Size = new System.Drawing.Size(120, 22);
            this.LblSetTimeTitle.Text = "Set Time";
            ConfigurePsaLabel(this.LblSwingTime, "Swing Time", 158, 54);
            this.TxtSwingTime.Location = new System.Drawing.Point(290, 53);
            this.TxtSwingTime.Size = new System.Drawing.Size(76, 23);
            this.TxtSwingTime.TextChanged += new System.EventHandler(this.TimingText_TextChanged);
            ConfigurePsaLabel(this.LblVentTime, "Vent Time", 158, 82);
            this.TxtVentTime.Location = new System.Drawing.Point(290, 81);
            this.TxtVentTime.Size = new System.Drawing.Size(76, 23);
            this.TxtVentTime.ReadOnly = true;
            this.TxtVentTime.BackColor = System.Drawing.SystemColors.Control;
            this.TxtVentTime.TextChanged += new System.EventHandler(this.TimingText_TextChanged);
            this.ChkAutoCalculateVentTime.AutoSize = true;
            this.ChkAutoCalculateVentTime.Checked = true;
            this.ChkAutoCalculateVentTime.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkAutoCalculateVentTime.Location = new System.Drawing.Point(158, 110);
            this.ChkAutoCalculateVentTime.Name = "ChkAutoCalculateVentTime";
            this.ChkAutoCalculateVentTime.Size = new System.Drawing.Size(160, 19);
            this.ChkAutoCalculateVentTime.TabIndex = 18;
            this.ChkAutoCalculateVentTime.Text = "Vent Time 자동 계산";
            this.ChkAutoCalculateVentTime.UseVisualStyleBackColor = true;
            this.ChkAutoCalculateVentTime.CheckedChanged += new System.EventHandler(this.ChkAutoCalculateVentTime_CheckedChanged);
            ConfigurePsaLabel(this.LblVentDelay, "Vent Delay Time", 158, 138);
            this.TxtVentDelay.Location = new System.Drawing.Point(290, 137);
            this.TxtVentDelay.Size = new System.Drawing.Size(76, 23);
            this.TxtVentDelay.TextChanged += new System.EventHandler(this.TimingText_TextChanged);
            ConfigurePsaLabel(this.LblEq, "EQ Time", 158, 166);
            this.TxtEq.Location = new System.Drawing.Point(290, 165);
            this.TxtEq.Size = new System.Drawing.Size(76, 23);
            this.TxtEq.TextChanged += new System.EventHandler(this.TimingText_TextChanged);
            ConfigurePsaLabel(this.LblSwingDelay, "Swing Delay Time", 158, 194);
            this.TxtSwingDelay.Location = new System.Drawing.Point(290, 193);
            this.TxtSwingDelay.Size = new System.Drawing.Size(76, 23);
            this.TxtSwingDelay.TextChanged += new System.EventHandler(this.TimingText_TextChanged);
            ConfigurePsaLabel(this.LblO2Ppm, "O2 PPM", 158, 222);
            this.LblO2Ppm.Visible = false;
            this.TxtO2Ppm.Location = new System.Drawing.Point(290, 221);
            this.TxtO2Ppm.Size = new System.Drawing.Size(76, 23);
            this.TxtO2Ppm.ReadOnly = true;
            this.TxtO2Ppm.BackColor = System.Drawing.SystemColors.Control;
            this.TxtO2Ppm.Visible = false;
            ConfigurePsaLabel(this.LblEcoPsa, "Eco PSA", 158, 250);
            this.LblEcoPsa.Visible = false;
            this.CmbEcoPsa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbEcoPsa.Location = new System.Drawing.Point(290, 249);
            this.CmbEcoPsa.Name = "CmbEcoPsa";
            this.CmbEcoPsa.Size = new System.Drawing.Size(120, 23);
            this.CmbEcoPsa.TabIndex = 16;
            this.CmbEcoPsa.Visible = false;
            this.CmbEcoPsa.SelectedIndexChanged += new System.EventHandler(this.CmbEcoPsa_SelectedIndexChanged);
            this.BtnReset.Location = new System.Drawing.Point(382, 53);
            this.BtnReset.Size = new System.Drawing.Size(58, 160);
            this.BtnReset.Text = "Reset";
            this.BtnReset.UseVisualStyleBackColor = true;
            this.BtnReset.Click += new System.EventHandler(this.BtnReset_Click);
            this.BtnSendTest.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnSendTest.Location = new System.Drawing.Point(768, 458);
            this.BtnSendTest.Name = "BtnSendTest";
            this.BtnSendTest.Size = new System.Drawing.Size(90, 30);
            this.BtnSendTest.Text = "확인";
            this.BtnSendTest.ForeColor = System.Drawing.Color.Black;
            this.BtnSendTest.UseVisualStyleBackColor = true;
            this.BtnSendTest.Click += new System.EventHandler(this.BtnSendTest_Click);
            this.PnlNotice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PnlNotice.Controls.Add(this.LblNotice);
            this.PnlNotice.Location = new System.Drawing.Point(36, 260);
            this.PnlNotice.Size = new System.Drawing.Size(404, 1);
            this.PnlNotice.Visible = false;
            this.LblNotice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblNotice.ForeColor = System.Drawing.Color.Black;
            this.LblNotice.Text = string.Empty;
            this.LblNotice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ProgressConnecting / Status / Close
            // 
            this.ProgressConnecting.Location = new System.Drawing.Point(12, 382);
            this.ProgressConnecting.MarqueeAnimationSpeed = 35;
            this.ProgressConnecting.Name = "ProgressConnecting";
            this.ProgressConnecting.Size = new System.Drawing.Size(948, 10);
            this.ProgressConnecting.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.ProgressConnecting.Visible = false;
            this.LblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblStatus.Location = new System.Drawing.Point(12, 402);
            this.LblStatus.Name = "LblStatus";
            this.LblStatus.Size = new System.Drawing.Size(948, 32);
            this.LblStatus.Text = "(M)PSA [Disconnected]";
            this.LblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.BtnClose.Location = new System.Drawing.Point(870, 458);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(90, 30);
            this.BtnClose.Text = "취소";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // MovingPsaMainView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 500);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnSendTest);
            this.Controls.Add(this.LblStatus);
            this.Controls.Add(this.ProgressConnecting);
            this.Controls.Add(this.GrpPsaSetup);
            this.Controls.Add(this.GrpTankValve);
            this.Controls.Add(this.MenuMain);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MainMenuStrip = this.MenuMain;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MovingPsaMainView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "(M)PSA";
            this.MenuMain.ResumeLayout(false);
            this.MenuMain.PerformLayout();
            this.GrpTankValve.ResumeLayout(false);
            this.PnlTankDrawing.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.PicTank)).EndInit();
            this.GrpPsaSetup.ResumeLayout(false);
            this.GrpPsaSetup.PerformLayout();
            this.PnlNotice.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static void ConfigureValveTextLabel(System.Windows.Forms.Label label, string text, int x, int y, int w, int h)
        {
            label.BackColor = System.Drawing.Color.White;
            label.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            label.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold);
            label.Location = new System.Drawing.Point(x, y);
            label.Name = "Lbl" + text.Replace(",", "").Replace(" ", "");
            label.Size = new System.Drawing.Size(w, h);
            label.Text = text;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        }

        private static void ConfigureValveMark(System.Windows.Forms.Label label, int x, int y)
        {
            label.BackColor = System.Drawing.Color.DarkSlateGray;
            label.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            label.Location = new System.Drawing.Point(x, y);
            label.Name = "MarkValve";
            label.Size = new System.Drawing.Size(14, 14);
            label.Text = string.Empty;
        }

        private static void ConfigurePsaLabel(System.Windows.Forms.Label label, string text, int x, int y)
        {
            label.Location = new System.Drawing.Point(x, y);
            label.Size = new System.Drawing.Size(126, 22);
            label.Text = text;
            label.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        }
    }
}
