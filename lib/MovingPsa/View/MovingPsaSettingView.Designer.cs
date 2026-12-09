namespace MovingPsa.View
{
    partial class MovingPsaSettingView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label LblTitle;
        private System.Windows.Forms.GroupBox GrpCommunication;
        private System.Windows.Forms.Label LblRoute;
        private System.Windows.Forms.ComboBox CmbRoute;
        private System.Windows.Forms.Label LblPort;
        private System.Windows.Forms.ComboBox CmbPort;
        private System.Windows.Forms.Button BtnRefreshPort;
        private System.Windows.Forms.Button BtnConnect;
        private System.Windows.Forms.Label LblDescription;
        private System.Windows.Forms.CheckBox ChkPeriodicLog;
        private System.Windows.Forms.CheckBox ChkAskSetupBeforeAutoRun;
        private System.Windows.Forms.Label LblLogInterval;
        private System.Windows.Forms.NumericUpDown NumLogInterval;
        private System.Windows.Forms.Label LblLogIntervalUnit;
        private System.Windows.Forms.ProgressBar ProgressConnecting;
        private System.Windows.Forms.Label LblStatus;
        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.LblTitle = new System.Windows.Forms.Label();
            this.GrpCommunication = new System.Windows.Forms.GroupBox();
            this.LblRoute = new System.Windows.Forms.Label();
            this.CmbRoute = new System.Windows.Forms.ComboBox();
            this.LblPort = new System.Windows.Forms.Label();
            this.CmbPort = new System.Windows.Forms.ComboBox();
            this.BtnRefreshPort = new System.Windows.Forms.Button();
            this.BtnConnect = new System.Windows.Forms.Button();
            this.LblDescription = new System.Windows.Forms.Label();
            this.ChkPeriodicLog = new System.Windows.Forms.CheckBox();
            this.ChkAskSetupBeforeAutoRun = new System.Windows.Forms.CheckBox();
            this.LblLogInterval = new System.Windows.Forms.Label();
            this.NumLogInterval = new System.Windows.Forms.NumericUpDown();
            this.LblLogIntervalUnit = new System.Windows.Forms.Label();
            this.ProgressConnecting = new System.Windows.Forms.ProgressBar();
            this.LblStatus = new System.Windows.Forms.Label();
            this.BtnSave = new System.Windows.Forms.Button();
            this.BtnClose = new System.Windows.Forms.Button();
            this.GrpCommunication.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumLogInterval)).BeginInit();
            this.SuspendLayout();
            // 
            // LblTitle
            // 
            this.LblTitle.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblTitle.Location = new System.Drawing.Point(16, 16);
            this.LblTitle.Name = "LblTitle";
            this.LblTitle.Size = new System.Drawing.Size(560, 28);
            this.LblTitle.TabIndex = 0;
            this.LblTitle.Text = "(M)PSA 연결 설정";
            this.LblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // GrpCommunication
            // 
            this.GrpCommunication.Controls.Add(this.LblRoute);
            this.GrpCommunication.Controls.Add(this.CmbRoute);
            this.GrpCommunication.Controls.Add(this.LblPort);
            this.GrpCommunication.Controls.Add(this.CmbPort);
            this.GrpCommunication.Controls.Add(this.BtnRefreshPort);
            this.GrpCommunication.Controls.Add(this.BtnConnect);
            this.GrpCommunication.Controls.Add(this.LblDescription);
            this.GrpCommunication.Controls.Add(this.ChkPeriodicLog);
            this.GrpCommunication.Controls.Add(this.ChkAskSetupBeforeAutoRun);
            this.GrpCommunication.Controls.Add(this.LblLogInterval);
            this.GrpCommunication.Controls.Add(this.NumLogInterval);
            this.GrpCommunication.Controls.Add(this.LblLogIntervalUnit);
            this.GrpCommunication.Location = new System.Drawing.Point(16, 56);
            this.GrpCommunication.Name = "GrpCommunication";
            this.GrpCommunication.Size = new System.Drawing.Size(590, 218);
            this.GrpCommunication.TabIndex = 1;
            this.GrpCommunication.TabStop = false;
            this.GrpCommunication.Text = "연결 설정 / 로그 기록 인터벌";
            // 
            // LblRoute
            // 
            this.LblRoute.Location = new System.Drawing.Point(18, 30);
            this.LblRoute.Name = "LblRoute";
            this.LblRoute.Size = new System.Drawing.Size(90, 23);
            this.LblRoute.TabIndex = 0;
            this.LblRoute.Text = "연결 방식";
            this.LblRoute.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // CmbRoute
            // 
            this.CmbRoute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbRoute.FormattingEnabled = true;
            this.CmbRoute.Items.AddRange(new object[] {
            "COM 포트 직접 연결",
            "TCP 연결 (C# 변환 프로그램을 통한 연결)"});
            this.CmbRoute.Location = new System.Drawing.Point(116, 30);
            this.CmbRoute.Name = "CmbRoute";
            this.CmbRoute.Size = new System.Drawing.Size(370, 23);
            this.CmbRoute.TabIndex = 1;
            this.CmbRoute.SelectedIndexChanged += new System.EventHandler(this.CmbRoute_SelectedIndexChanged);
            // 
            // LblPort
            // 
            this.LblPort.Location = new System.Drawing.Point(18, 66);
            this.LblPort.Name = "LblPort";
            this.LblPort.Size = new System.Drawing.Size(90, 23);
            this.LblPort.TabIndex = 2;
            this.LblPort.Text = "Port Name";
            this.LblPort.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // CmbPort
            // 
            this.CmbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPort.FormattingEnabled = true;
            this.CmbPort.Location = new System.Drawing.Point(116, 66);
            this.CmbPort.Name = "CmbPort";
            this.CmbPort.Size = new System.Drawing.Size(180, 23);
            this.CmbPort.TabIndex = 3;
            // 
            // BtnRefreshPort
            // 
            this.BtnRefreshPort.Location = new System.Drawing.Point(304, 64);
            this.BtnRefreshPort.Name = "BtnRefreshPort";
            this.BtnRefreshPort.Size = new System.Drawing.Size(88, 27);
            this.BtnRefreshPort.TabIndex = 4;
            this.BtnRefreshPort.Text = "Refresh";
            this.BtnRefreshPort.UseVisualStyleBackColor = true;
            this.BtnRefreshPort.Click += new System.EventHandler(this.BtnRefreshPort_Click);
            // 
            // BtnConnect
            // 
            this.BtnConnect.Location = new System.Drawing.Point(398, 64);
            this.BtnConnect.Name = "BtnConnect";
            this.BtnConnect.Size = new System.Drawing.Size(88, 27);
            this.BtnConnect.TabIndex = 5;
            this.BtnConnect.Text = "Connect";
            this.BtnConnect.UseVisualStyleBackColor = true;
            this.BtnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            // 
            // LblDescription
            // 
            this.LblDescription.ForeColor = System.Drawing.Color.DimGray;
            this.LblDescription.Location = new System.Drawing.Point(20, 96);
            this.LblDescription.Name = "LblDescription";
            this.LblDescription.Size = new System.Drawing.Size(566, 36);
            this.LblDescription.TabIndex = 6;
            this.LblDescription.Text = "COM 포트 직접 연결: 실제 연결된 COM 포트만 목록에 표시됩니다.";
            this.LblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ChkPeriodicLog
            // 
            this.ChkPeriodicLog.AutoSize = true;
            this.ChkPeriodicLog.Location = new System.Drawing.Point(116, 142);
            this.ChkPeriodicLog.Name = "ChkPeriodicLog";
            this.ChkPeriodicLog.Size = new System.Drawing.Size(144, 19);
            this.ChkPeriodicLog.TabIndex = 7;
            this.ChkPeriodicLog.Text = "로그 기록 사용";
            this.ChkPeriodicLog.UseVisualStyleBackColor = true;
            this.ChkPeriodicLog.CheckedChanged += new System.EventHandler(this.ChkPeriodicLog_CheckedChanged);
            // 
            // ChkAskSetupBeforeAutoRun
            // 
            this.ChkAskSetupBeforeAutoRun.AutoSize = true;
            this.ChkAskSetupBeforeAutoRun.Location = new System.Drawing.Point(20, 172);
            this.ChkAskSetupBeforeAutoRun.Name = "ChkAskSetupBeforeAutoRun";
            this.ChkAskSetupBeforeAutoRun.Size = new System.Drawing.Size(416, 19);
            this.ChkAskSetupBeforeAutoRun.TabIndex = 11;
            this.ChkAskSetupBeforeAutoRun.Text = "자동운전 진입 전 (M)PSA 설정 확인 메시지 표시";
            this.ChkAskSetupBeforeAutoRun.UseVisualStyleBackColor = true;
            // 
            // LblLogInterval
            // 
            this.LblLogInterval.Location = new System.Drawing.Point(280, 138);
            this.LblLogInterval.Name = "LblLogInterval";
            this.LblLogInterval.Size = new System.Drawing.Size(100, 23);
            this.LblLogInterval.TabIndex = 8;
            this.LblLogInterval.Text = "로그 기록 인터벌";
            this.LblLogInterval.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // NumLogInterval
            // 
            this.NumLogInterval.Location = new System.Drawing.Point(386, 138);
            this.NumLogInterval.Maximum = new decimal(new int[] {3600, 0, 0, 0});
            this.NumLogInterval.Minimum = new decimal(new int[] {1, 0, 0, 0});
            this.NumLogInterval.Name = "NumLogInterval";
            this.NumLogInterval.Size = new System.Drawing.Size(70, 23);
            this.NumLogInterval.TabIndex = 9;
            this.NumLogInterval.Value = new decimal(new int[] {60, 0, 0, 0});
            // 
            // LblLogIntervalUnit
            // 
            this.LblLogIntervalUnit.Location = new System.Drawing.Point(462, 138);
            this.LblLogIntervalUnit.Name = "LblLogIntervalUnit";
            this.LblLogIntervalUnit.Size = new System.Drawing.Size(35, 23);
            this.LblLogIntervalUnit.TabIndex = 10;
            this.LblLogIntervalUnit.Text = "초";
            this.LblLogIntervalUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ProgressConnecting
            // 
            this.ProgressConnecting.Location = new System.Drawing.Point(16, 286);
            this.ProgressConnecting.MarqueeAnimationSpeed = 35;
            this.ProgressConnecting.Name = "ProgressConnecting";
            this.ProgressConnecting.Size = new System.Drawing.Size(590, 10);
            this.ProgressConnecting.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.ProgressConnecting.TabIndex = 2;
            this.ProgressConnecting.Visible = false;
            // 
            // LblStatus
            // 
            this.LblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblStatus.Location = new System.Drawing.Point(16, 306);
            this.LblStatus.Name = "LblStatus";
            this.LblStatus.Size = new System.Drawing.Size(590, 28);
            this.LblStatus.TabIndex = 3;
            this.LblStatus.Text = "(M)PSA";
            this.LblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnSave
            // 
            this.BtnSave.Location = new System.Drawing.Point(320, 348);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(90, 30);
            this.BtnSave.TabIndex = 4;
            this.BtnSave.Text = "OK";
            this.BtnSave.UseVisualStyleBackColor = true;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // BtnClose
            // 
            this.BtnClose.Location = new System.Drawing.Point(416, 348);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(90, 30);
            this.BtnClose.TabIndex = 5;
            this.BtnClose.Text = "Cancel";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // MovingPsaSettingView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(622, 394);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.BtnSave);
            this.Controls.Add(this.LblStatus);
            this.Controls.Add(this.ProgressConnecting);
            this.Controls.Add(this.GrpCommunication);
            this.Controls.Add(this.LblTitle);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MovingPsaSettingView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "(M)PSA 연결 설정";
            this.GrpCommunication.ResumeLayout(false);
            this.GrpCommunication.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumLogInterval)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
