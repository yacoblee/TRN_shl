namespace N2Balance.UI
{
    partial class N2BalanceSettingForm
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label labelTitle;

        private System.Windows.Forms.Label labelPressureLowerLimit;
        private System.Windows.Forms.Label labelPressureUpperLimit;
        private System.Windows.Forms.Label labelDataLogInterval;

        private System.Windows.Forms.TextBox txtPressureLowerLimit;
        private System.Windows.Forms.TextBox txtPressureUpperLimit;
        private System.Windows.Forms.TextBox txtDataLogIntervalSec;

        private System.Windows.Forms.Label labelPressureLowerUnit;
        private System.Windows.Forms.Label labelPressureUpperUnit;
        private System.Windows.Forms.Label labelDataLogIntervalUnit;

        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.Label labelO2WaitingTime;
        private System.Windows.Forms.TextBox txtO2WaitingTimeSec;
        private System.Windows.Forms.Label labelO2WaitingTimeUnit;

        // 261020 lkb TRN N2 발란스 적용 - EcoScience 통신 설정 UI
        private System.Windows.Forms.GroupBox grpO2AnalyzerConnection;
        private System.Windows.Forms.Label lblO2AnalyzerPortTitle;
        private System.Windows.Forms.ComboBox _cmbAnalyzerPort;
        private System.Windows.Forms.Label lblO2AnalyzerStatusTitle;
        private System.Windows.Forms.Label _lblAnalyzerConnection;
        private System.Windows.Forms.Button btnApplyO2AnalyzerPort;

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

        #region Windows Form Designer generated code

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.labelPressureLowerLimit = new System.Windows.Forms.Label();
            this.labelPressureUpperLimit = new System.Windows.Forms.Label();
            this.labelDataLogInterval = new System.Windows.Forms.Label();
            this.txtPressureLowerLimit = new System.Windows.Forms.TextBox();
            this.txtPressureUpperLimit = new System.Windows.Forms.TextBox();
            this.txtDataLogIntervalSec = new System.Windows.Forms.TextBox();
            this.labelPressureLowerUnit = new System.Windows.Forms.Label();
            this.labelPressureUpperUnit = new System.Windows.Forms.Label();
            this.labelDataLogIntervalUnit = new System.Windows.Forms.Label();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.labelO2WaitingTime = new System.Windows.Forms.Label();
            this.txtO2WaitingTimeSec = new System.Windows.Forms.TextBox();
            this.labelO2WaitingTimeUnit = new System.Windows.Forms.Label();
            // 261020 lkb TRN N2 발란스 적용
            this.grpO2AnalyzerConnection = new System.Windows.Forms.GroupBox();
            this.lblO2AnalyzerPortTitle = new System.Windows.Forms.Label();
            this._cmbAnalyzerPort = new System.Windows.Forms.ComboBox();
            this.lblO2AnalyzerStatusTitle = new System.Windows.Forms.Label();
            this._lblAnalyzerConnection = new System.Windows.Forms.Label();
            this.btnApplyO2AnalyzerPort = new System.Windows.Forms.Button();
            this.grpO2AnalyzerConnection.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(250, 25);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "N2 Balance Setting";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelPressureLowerLimit
            // 
            this.labelPressureLowerLimit.Location = new System.Drawing.Point(25, 197);
            this.labelPressureLowerLimit.Name = "labelPressureLowerLimit";
            this.labelPressureLowerLimit.Size = new System.Drawing.Size(160, 25);
            this.labelPressureLowerLimit.TabIndex = 1;
            this.labelPressureLowerLimit.Text = "Pressure Lower Limit";
            this.labelPressureLowerLimit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelPressureUpperLimit
            // 
            this.labelPressureUpperLimit.Location = new System.Drawing.Point(25, 232);
            this.labelPressureUpperLimit.Name = "labelPressureUpperLimit";
            this.labelPressureUpperLimit.Size = new System.Drawing.Size(160, 25);
            this.labelPressureUpperLimit.TabIndex = 4;
            this.labelPressureUpperLimit.Text = "Pressure Upper Limit";
            this.labelPressureUpperLimit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelDataLogInterval
            // 
            this.labelDataLogInterval.Location = new System.Drawing.Point(25, 267);
            this.labelDataLogInterval.Name = "labelDataLogInterval";
            this.labelDataLogInterval.Size = new System.Drawing.Size(160, 25);
            this.labelDataLogInterval.TabIndex = 7;
            this.labelDataLogInterval.Text = "Data Log Interval";
            this.labelDataLogInterval.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtPressureLowerLimit
            // 
            this.txtPressureLowerLimit.Location = new System.Drawing.Point(190, 198);
            this.txtPressureLowerLimit.Name = "txtPressureLowerLimit";
            this.txtPressureLowerLimit.Size = new System.Drawing.Size(90, 23);
            this.txtPressureLowerLimit.TabIndex = 2;
            this.txtPressureLowerLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtPressureLowerLimit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DecimalTextBox_KeyPress);
            // 
            // txtPressureUpperLimit
            // 
            this.txtPressureUpperLimit.Location = new System.Drawing.Point(190, 233);
            this.txtPressureUpperLimit.Name = "txtPressureUpperLimit";
            this.txtPressureUpperLimit.Size = new System.Drawing.Size(90, 23);
            this.txtPressureUpperLimit.TabIndex = 5;
            this.txtPressureUpperLimit.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtPressureUpperLimit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DecimalTextBox_KeyPress);
            // 
            // txtDataLogIntervalSec
            // 
            this.txtDataLogIntervalSec.Location = new System.Drawing.Point(190, 268);
            this.txtDataLogIntervalSec.Name = "txtDataLogIntervalSec";
            this.txtDataLogIntervalSec.Size = new System.Drawing.Size(90, 23);
            this.txtDataLogIntervalSec.TabIndex = 8;
            this.txtDataLogIntervalSec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtDataLogIntervalSec.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.IntegerTextBox_KeyPress);
            // 
            // labelPressureLowerUnit
            // 
            this.labelPressureLowerUnit.Location = new System.Drawing.Point(290, 197);
            this.labelPressureLowerUnit.Name = "labelPressureLowerUnit";
            this.labelPressureLowerUnit.Size = new System.Drawing.Size(50, 25);
            this.labelPressureLowerUnit.TabIndex = 3;
            this.labelPressureLowerUnit.Text = "kPa";
            this.labelPressureLowerUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelPressureUpperUnit
            // 
            this.labelPressureUpperUnit.Location = new System.Drawing.Point(290, 232);
            this.labelPressureUpperUnit.Name = "labelPressureUpperUnit";
            this.labelPressureUpperUnit.Size = new System.Drawing.Size(50, 25);
            this.labelPressureUpperUnit.TabIndex = 6;
            this.labelPressureUpperUnit.Text = "kPa";
            this.labelPressureUpperUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // labelDataLogIntervalUnit
            // 
            this.labelDataLogIntervalUnit.Location = new System.Drawing.Point(290, 267);
            this.labelDataLogIntervalUnit.Name = "labelDataLogIntervalUnit";
            this.labelDataLogIntervalUnit.Size = new System.Drawing.Size(50, 25);
            this.labelDataLogIntervalUnit.TabIndex = 9;
            this.labelDataLogIntervalUnit.Text = "sec";
            this.labelDataLogIntervalUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(190, 347);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(80, 30);
            this.btnApply.TabIndex = 13;
            this.btnApply.Text = "Apply";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(280, 347);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 30);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // labelO2WaitingTime
            // 
            this.labelO2WaitingTime.Location = new System.Drawing.Point(25, 302);
            this.labelO2WaitingTime.Name = "labelO2WaitingTime";
            this.labelO2WaitingTime.Size = new System.Drawing.Size(160, 25);
            this.labelO2WaitingTime.TabIndex = 10;
            this.labelO2WaitingTime.Text = "O2 Waiting Time";
            this.labelO2WaitingTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtO2WaitingTimeSec
            // 
            this.txtO2WaitingTimeSec.Location = new System.Drawing.Point(190, 303);
            this.txtO2WaitingTimeSec.Name = "txtO2WaitingTimeSec";
            this.txtO2WaitingTimeSec.Size = new System.Drawing.Size(90, 23);
            this.txtO2WaitingTimeSec.TabIndex = 12;
            this.txtO2WaitingTimeSec.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtO2WaitingTimeSec.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.IntegerTextBox_KeyPress);
            // 
            // labelO2WaitingTimeUnit
            // 
            this.labelO2WaitingTimeUnit.Location = new System.Drawing.Point(290, 302);
            this.labelO2WaitingTimeUnit.Name = "labelO2WaitingTimeUnit";
            this.labelO2WaitingTimeUnit.Size = new System.Drawing.Size(50, 25);
            this.labelO2WaitingTimeUnit.TabIndex = 12;
            this.labelO2WaitingTimeUnit.Text = "sec";
            this.labelO2WaitingTimeUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            //
            // 261020 lkb TRN N2 발란스 적용 - O2 Analyzer Connection
            //
            this.grpO2AnalyzerConnection.Location = new System.Drawing.Point(20, 52);
            this.grpO2AnalyzerConnection.Name = "grpO2AnalyzerConnection";
            this.grpO2AnalyzerConnection.Size = new System.Drawing.Size(345, 125);
            this.grpO2AnalyzerConnection.TabIndex = 1;
            this.grpO2AnalyzerConnection.TabStop = false;
            this.grpO2AnalyzerConnection.Text = "O2 Analyzer Connection";
            //
            // lblO2AnalyzerPortTitle
            //
            this.lblO2AnalyzerPortTitle.Location = new System.Drawing.Point(12, 26);
            this.lblO2AnalyzerPortTitle.Name = "lblO2AnalyzerPortTitle";
            this.lblO2AnalyzerPortTitle.Size = new System.Drawing.Size(88, 24);
            this.lblO2AnalyzerPortTitle.Text = "COM Port";
            this.lblO2AnalyzerPortTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _cmbAnalyzerPort
            //
            this._cmbAnalyzerPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbAnalyzerPort.FormattingEnabled = true;
            this._cmbAnalyzerPort.Location = new System.Drawing.Point(105, 27);
            this._cmbAnalyzerPort.Name = "_cmbAnalyzerPort";
            this._cmbAnalyzerPort.Size = new System.Drawing.Size(120, 23);
            this._cmbAnalyzerPort.TabIndex = 0;
            this._cmbAnalyzerPort.DropDown += new System.EventHandler(this.O2AnalyzerPort_DropDown);
            //
            // btnApplyO2AnalyzerPort
            //
            this.btnApplyO2AnalyzerPort.Location = new System.Drawing.Point(239, 26);
            this.btnApplyO2AnalyzerPort.Name = "btnApplyO2AnalyzerPort";
            this.btnApplyO2AnalyzerPort.Size = new System.Drawing.Size(88, 25);
            this.btnApplyO2AnalyzerPort.TabIndex = 1;
            this.btnApplyO2AnalyzerPort.Text = "Apply Port";
            this.btnApplyO2AnalyzerPort.UseVisualStyleBackColor = true;
            this.btnApplyO2AnalyzerPort.Click += new System.EventHandler(this.ApplyO2AnalyzerPort_Click);
            //
            // lblO2AnalyzerStatusTitle
            //
            this.lblO2AnalyzerStatusTitle.Location = new System.Drawing.Point(12, 70);
            this.lblO2AnalyzerStatusTitle.Name = "lblO2AnalyzerStatusTitle";
            this.lblO2AnalyzerStatusTitle.Size = new System.Drawing.Size(88, 24);
            this.lblO2AnalyzerStatusTitle.Text = "Status";
            this.lblO2AnalyzerStatusTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _lblAnalyzerConnection
            //
            this._lblAnalyzerConnection.Location = new System.Drawing.Point(105, 70);
            this._lblAnalyzerConnection.Name = "_lblAnalyzerConnection";
            this._lblAnalyzerConnection.Size = new System.Drawing.Size(210, 24);
            this._lblAnalyzerConnection.Text = "Disconnected";
            this._lblAnalyzerConnection.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            this.grpO2AnalyzerConnection.Controls.Add(this.lblO2AnalyzerPortTitle);
            this.grpO2AnalyzerConnection.Controls.Add(this._cmbAnalyzerPort);
            this.grpO2AnalyzerConnection.Controls.Add(this.btnApplyO2AnalyzerPort);
            this.grpO2AnalyzerConnection.Controls.Add(this.lblO2AnalyzerStatusTitle);
            this.grpO2AnalyzerConnection.Controls.Add(this._lblAnalyzerConnection);
            //
            // N2BalanceSettingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(385, 392);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.grpO2AnalyzerConnection);
            this.Controls.Add(this.labelPressureLowerLimit);
            this.Controls.Add(this.txtPressureLowerLimit);
            this.Controls.Add(this.labelPressureLowerUnit);
            this.Controls.Add(this.labelPressureUpperLimit);
            this.Controls.Add(this.txtPressureUpperLimit);
            this.Controls.Add(this.labelPressureUpperUnit);
            this.Controls.Add(this.labelDataLogInterval);
            this.Controls.Add(this.txtDataLogIntervalSec);
            this.Controls.Add(this.labelDataLogIntervalUnit);
            this.Controls.Add(this.labelO2WaitingTime);
            this.Controls.Add(this.txtO2WaitingTimeSec);
            this.Controls.Add(this.labelO2WaitingTimeUnit);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "N2BalanceSettingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "N2 Balance Setting";
            this.grpO2AnalyzerConnection.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}