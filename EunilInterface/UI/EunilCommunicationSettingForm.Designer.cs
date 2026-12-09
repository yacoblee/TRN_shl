namespace EunilInterface.UI
{
    partial class EunilCommunicationSettingForm
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">
        /// 관리되는 리소스를 삭제해야 하면 true입니다.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 코드 편집기로 이 메서드의 내용을 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.grpCommunication = new System.Windows.Forms.GroupBox();
            this.cboStopBits = new System.Windows.Forms.ComboBox();
            this.lblStopBits = new System.Windows.Forms.Label();
            this.nudDataBits = new System.Windows.Forms.NumericUpDown();
            this.lblDataBits = new System.Windows.Forms.Label();
            this.cboParity = new System.Windows.Forms.ComboBox();
            this.lblParity = new System.Windows.Forms.Label();
            this.cboBaudRate = new System.Windows.Forms.ComboBox();
            this.lblBaudRate = new System.Windows.Forms.Label();
            this.btnRefreshPorts = new System.Windows.Forms.Button();
            this.cboPortName = new System.Windows.Forms.ComboBox();
            this.lblPortName = new System.Windows.Forms.Label();
            this.chkAutoConnect = new System.Windows.Forms.CheckBox();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.grpResponse = new System.Windows.Forms.GroupBox();
            this.lblReconnectIntervalUnit = new System.Windows.Forms.Label();
            this.nudReconnectInterval = new System.Windows.Forms.NumericUpDown();
            this.lblReconnectInterval = new System.Windows.Forms.Label();
            this.lblMaxRetryCountUnit = new System.Windows.Forms.Label();
            this.nudMaxRetryCount = new System.Windows.Forms.NumericUpDown();
            this.lblMaxRetryCount = new System.Windows.Forms.Label();
            this.lblResponseTimeoutUnit = new System.Windows.Forms.Label();
            this.nudResponseTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblResponseTimeout = new System.Windows.Forms.Label();
            this.lblDefaultSpecification = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpCommunication.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDataBits)).BeginInit();
            this.grpResponse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudReconnectInterval)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxRetryCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudResponseTimeout)).BeginInit();
            this.SuspendLayout();
            // 
            // grpCommunication
            // 
            this.grpCommunication.Controls.Add(this.cboStopBits);
            this.grpCommunication.Controls.Add(this.lblStopBits);
            this.grpCommunication.Controls.Add(this.nudDataBits);
            this.grpCommunication.Controls.Add(this.lblDataBits);
            this.grpCommunication.Controls.Add(this.cboParity);
            this.grpCommunication.Controls.Add(this.lblParity);
            this.grpCommunication.Controls.Add(this.cboBaudRate);
            this.grpCommunication.Controls.Add(this.lblBaudRate);
            this.grpCommunication.Controls.Add(this.btnRefreshPorts);
            this.grpCommunication.Controls.Add(this.cboPortName);
            this.grpCommunication.Controls.Add(this.lblPortName);
            this.grpCommunication.Controls.Add(this.chkAutoConnect);
            this.grpCommunication.Controls.Add(this.chkEnabled);
            this.grpCommunication.Location = new System.Drawing.Point(12, 12);
            this.grpCommunication.Name = "grpCommunication";
            this.grpCommunication.Size = new System.Drawing.Size(460, 260);
            this.grpCommunication.TabIndex = 0;
            this.grpCommunication.TabStop = false;
            this.grpCommunication.Text = "통신 설정";
            // 
            // cboStopBits
            // 
            this.cboStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStopBits.FormattingEnabled = true;
            this.cboStopBits.Location = new System.Drawing.Point(145, 219);
            this.cboStopBits.Name = "cboStopBits";
            this.cboStopBits.Size = new System.Drawing.Size(194, 23);
            this.cboStopBits.TabIndex = 12;
            // 
            // lblStopBits
            // 
            this.lblStopBits.AutoSize = true;
            this.lblStopBits.Location = new System.Drawing.Point(19, 223);
            this.lblStopBits.Name = "lblStopBits";
            this.lblStopBits.Size = new System.Drawing.Size(59, 15);
            this.lblStopBits.TabIndex = 11;
            this.lblStopBits.Text = "스톱 비트";
            // 
            // nudDataBits
            // 
            this.nudDataBits.Location = new System.Drawing.Point(145, 180);
            this.nudDataBits.Maximum = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.nudDataBits.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nudDataBits.Name = "nudDataBits";
            this.nudDataBits.Size = new System.Drawing.Size(194, 23);
            this.nudDataBits.TabIndex = 10;
            this.nudDataBits.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudDataBits.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // lblDataBits
            // 
            this.lblDataBits.AutoSize = true;
            this.lblDataBits.Location = new System.Drawing.Point(19, 184);
            this.lblDataBits.Name = "lblDataBits";
            this.lblDataBits.Size = new System.Drawing.Size(71, 15);
            this.lblDataBits.TabIndex = 9;
            this.lblDataBits.Text = "데이터 비트";
            // 
            // cboParity
            // 
            this.cboParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboParity.FormattingEnabled = true;
            this.cboParity.Location = new System.Drawing.Point(145, 141);
            this.cboParity.Name = "cboParity";
            this.cboParity.Size = new System.Drawing.Size(194, 23);
            this.cboParity.TabIndex = 8;
            // 
            // lblParity
            // 
            this.lblParity.AutoSize = true;
            this.lblParity.Location = new System.Drawing.Point(19, 145);
            this.lblParity.Name = "lblParity";
            this.lblParity.Size = new System.Drawing.Size(43, 15);
            this.lblParity.TabIndex = 7;
            this.lblParity.Text = "패리티";
            // 
            // cboBaudRate
            // 
            this.cboBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBaudRate.FormattingEnabled = true;
            this.cboBaudRate.Location = new System.Drawing.Point(145, 102);
            this.cboBaudRate.Name = "cboBaudRate";
            this.cboBaudRate.Size = new System.Drawing.Size(194, 23);
            this.cboBaudRate.TabIndex = 6;
            // 
            // lblBaudRate
            // 
            this.lblBaudRate.AutoSize = true;
            this.lblBaudRate.Location = new System.Drawing.Point(19, 106);
            this.lblBaudRate.Name = "lblBaudRate";
            this.lblBaudRate.Size = new System.Drawing.Size(59, 15);
            this.lblBaudRate.TabIndex = 5;
            this.lblBaudRate.Text = "통신 속도";
            // 
            // btnRefreshPorts
            // 
            this.btnRefreshPorts.Location = new System.Drawing.Point(345, 61);
            this.btnRefreshPorts.Name = "btnRefreshPorts";
            this.btnRefreshPorts.Size = new System.Drawing.Size(84, 27);
            this.btnRefreshPorts.TabIndex = 4;
            this.btnRefreshPorts.Text = "새로고침";
            this.btnRefreshPorts.UseVisualStyleBackColor = true;
            this.btnRefreshPorts.Click += new System.EventHandler(this.btnRefreshPorts_Click);
            // 
            // cboPortName
            // 
            this.cboPortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPortName.FormattingEnabled = true;
            this.cboPortName.Location = new System.Drawing.Point(145, 63);
            this.cboPortName.Name = "cboPortName";
            this.cboPortName.Size = new System.Drawing.Size(194, 23);
            this.cboPortName.TabIndex = 3;
            // 
            // lblPortName
            // 
            this.lblPortName.AutoSize = true;
            this.lblPortName.Location = new System.Drawing.Point(19, 67);
            this.lblPortName.Name = "lblPortName";
            this.lblPortName.Size = new System.Drawing.Size(63, 15);
            this.lblPortName.TabIndex = 2;
            this.lblPortName.Text = "COM 포트";
            // 
            // chkAutoConnect
            // 
            this.chkAutoConnect.AutoSize = true;
            this.chkAutoConnect.Location = new System.Drawing.Point(188, 28);
            this.chkAutoConnect.Name = "chkAutoConnect";
            this.chkAutoConnect.Size = new System.Drawing.Size(174, 19);
            this.chkAutoConnect.TabIndex = 1;
            this.chkAutoConnect.Text = "프로그램 시작 시 자동 연결";
            this.chkAutoConnect.UseVisualStyleBackColor = true;
            // 
            // chkEnabled
            // 
            this.chkEnabled.AutoSize = true;
            this.chkEnabled.Location = new System.Drawing.Point(22, 28);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.Size = new System.Drawing.Size(146, 19);
            this.chkEnabled.TabIndex = 0;
            this.chkEnabled.Text = "은일 폭정보 통신 사용";
            this.chkEnabled.UseVisualStyleBackColor = true;
            this.chkEnabled.CheckedChanged += new System.EventHandler(this.chkEnabled_CheckedChanged);
            // 
            // grpResponse
            // 
            this.grpResponse.Controls.Add(this.lblReconnectIntervalUnit);
            this.grpResponse.Controls.Add(this.nudReconnectInterval);
            this.grpResponse.Controls.Add(this.lblReconnectInterval);
            this.grpResponse.Controls.Add(this.lblMaxRetryCountUnit);
            this.grpResponse.Controls.Add(this.nudMaxRetryCount);
            this.grpResponse.Controls.Add(this.lblMaxRetryCount);
            this.grpResponse.Controls.Add(this.lblResponseTimeoutUnit);
            this.grpResponse.Controls.Add(this.nudResponseTimeout);
            this.grpResponse.Controls.Add(this.lblResponseTimeout);
            this.grpResponse.Location = new System.Drawing.Point(12, 286);
            this.grpResponse.Name = "grpResponse";
            this.grpResponse.Size = new System.Drawing.Size(460, 153);
            this.grpResponse.TabIndex = 1;
            this.grpResponse.TabStop = false;
            this.grpResponse.Text = "응답 및 재시도 설정";
            // 
            // lblReconnectIntervalUnit
            // 
            this.lblReconnectIntervalUnit.AutoSize = true;
            this.lblReconnectIntervalUnit.Location = new System.Drawing.Point(350, 114);
            this.lblReconnectIntervalUnit.Name = "lblReconnectIntervalUnit";
            this.lblReconnectIntervalUnit.Size = new System.Drawing.Size(23, 15);
            this.lblReconnectIntervalUnit.TabIndex = 8;
            this.lblReconnectIntervalUnit.Text = "ms";
            // 
            // nudReconnectInterval
            // 
            this.nudReconnectInterval.Increment = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudReconnectInterval.Location = new System.Drawing.Point(201, 110);
            this.nudReconnectInterval.Maximum = new decimal(new int[] {
            60000,
            0,
            0,
            0});
            this.nudReconnectInterval.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudReconnectInterval.Name = "nudReconnectInterval";
            this.nudReconnectInterval.Size = new System.Drawing.Size(138, 23);
            this.nudReconnectInterval.TabIndex = 7;
            this.nudReconnectInterval.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudReconnectInterval.ThousandsSeparator = true;
            this.nudReconnectInterval.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            // 
            // lblReconnectInterval
            // 
            this.lblReconnectInterval.AutoSize = true;
            this.lblReconnectInterval.Location = new System.Drawing.Point(19, 114);
            this.lblReconnectInterval.Name = "lblReconnectInterval";
            this.lblReconnectInterval.Size = new System.Drawing.Size(99, 15);
            this.lblReconnectInterval.TabIndex = 6;
            this.lblReconnectInterval.Text = "포트 재연결 간격";
            // 
            // lblMaxRetryCountUnit
            // 
            this.lblMaxRetryCountUnit.AutoSize = true;
            this.lblMaxRetryCountUnit.Location = new System.Drawing.Point(350, 75);
            this.lblMaxRetryCountUnit.Name = "lblMaxRetryCountUnit";
            this.lblMaxRetryCountUnit.Size = new System.Drawing.Size(19, 15);
            this.lblMaxRetryCountUnit.TabIndex = 5;
            this.lblMaxRetryCountUnit.Text = "회";
            // 
            // nudMaxRetryCount
            // 
            this.nudMaxRetryCount.Location = new System.Drawing.Point(201, 71);
            this.nudMaxRetryCount.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudMaxRetryCount.Name = "nudMaxRetryCount";
            this.nudMaxRetryCount.Size = new System.Drawing.Size(138, 23);
            this.nudMaxRetryCount.TabIndex = 4;
            this.nudMaxRetryCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudMaxRetryCount.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblMaxRetryCount
            // 
            this.lblMaxRetryCount.AutoSize = true;
            this.lblMaxRetryCount.Location = new System.Drawing.Point(19, 75);
            this.lblMaxRetryCount.Name = "lblMaxRetryCount";
            this.lblMaxRetryCount.Size = new System.Drawing.Size(99, 15);
            this.lblMaxRetryCount.TabIndex = 3;
            this.lblMaxRetryCount.Text = "최대 재전송 횟수";
            // 
            // lblResponseTimeoutUnit
            // 
            this.lblResponseTimeoutUnit.AutoSize = true;
            this.lblResponseTimeoutUnit.Location = new System.Drawing.Point(350, 36);
            this.lblResponseTimeoutUnit.Name = "lblResponseTimeoutUnit";
            this.lblResponseTimeoutUnit.Size = new System.Drawing.Size(23, 15);
            this.lblResponseTimeoutUnit.TabIndex = 2;
            this.lblResponseTimeoutUnit.Text = "ms";
            // 
            // nudResponseTimeout
            // 
            this.nudResponseTimeout.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudResponseTimeout.Location = new System.Drawing.Point(201, 32);
            this.nudResponseTimeout.Maximum = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            this.nudResponseTimeout.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudResponseTimeout.Name = "nudResponseTimeout";
            this.nudResponseTimeout.Size = new System.Drawing.Size(138, 23);
            this.nudResponseTimeout.TabIndex = 1;
            this.nudResponseTimeout.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudResponseTimeout.ThousandsSeparator = true;
            this.nudResponseTimeout.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // lblResponseTimeout
            // 
            this.lblResponseTimeout.AutoSize = true;
            this.lblResponseTimeout.Location = new System.Drawing.Point(19, 36);
            this.lblResponseTimeout.Name = "lblResponseTimeout";
            this.lblResponseTimeout.Size = new System.Drawing.Size(103, 15);
            this.lblResponseTimeout.TabIndex = 0;
            this.lblResponseTimeout.Text = "OK 응답 대기시간";
            // 
            // lblDefaultSpecification
            // 
            this.lblDefaultSpecification.AutoSize = true;
            this.lblDefaultSpecification.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblDefaultSpecification.Location = new System.Drawing.Point(14, 455);
            this.lblDefaultSpecification.Name = "lblDefaultSpecification";
            this.lblDefaultSpecification.Size = new System.Drawing.Size(205, 15);
            this.lblDefaultSpecification.TabIndex = 2;
            this.lblDefaultSpecification.Text = "기본 통신 규격: 19200 / Odd / 8 / 1";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(286, 485);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "저장";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(384, 485);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(88, 32);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "취소";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // EunilCommunicationSettingForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(484, 530);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblDefaultSpecification);
            this.Controls.Add(this.grpResponse);
            this.Controls.Add(this.grpCommunication);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EunilCommunicationSettingForm";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "은일 폭정보 통신 설정";
            this.grpCommunication.ResumeLayout(false);
            this.grpCommunication.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDataBits)).EndInit();
            this.grpResponse.ResumeLayout(false);
            this.grpResponse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudReconnectInterval)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMaxRetryCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudResponseTimeout)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpCommunication;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.CheckBox chkAutoConnect;
        private System.Windows.Forms.Label lblPortName;
        private System.Windows.Forms.ComboBox cboPortName;
        private System.Windows.Forms.Button btnRefreshPorts;
        private System.Windows.Forms.Label lblBaudRate;
        private System.Windows.Forms.ComboBox cboBaudRate;
        private System.Windows.Forms.Label lblParity;
        private System.Windows.Forms.ComboBox cboParity;
        private System.Windows.Forms.Label lblDataBits;
        private System.Windows.Forms.NumericUpDown nudDataBits;
        private System.Windows.Forms.Label lblStopBits;
        private System.Windows.Forms.ComboBox cboStopBits;

        private System.Windows.Forms.GroupBox grpResponse;
        private System.Windows.Forms.Label lblResponseTimeout;
        private System.Windows.Forms.NumericUpDown nudResponseTimeout;
        private System.Windows.Forms.Label lblResponseTimeoutUnit;
        private System.Windows.Forms.Label lblMaxRetryCount;
        private System.Windows.Forms.NumericUpDown nudMaxRetryCount;
        private System.Windows.Forms.Label lblMaxRetryCountUnit;
        private System.Windows.Forms.Label lblReconnectInterval;
        private System.Windows.Forms.NumericUpDown nudReconnectInterval;
        private System.Windows.Forms.Label lblReconnectIntervalUnit;

        private System.Windows.Forms.Label lblDefaultSpecification;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}