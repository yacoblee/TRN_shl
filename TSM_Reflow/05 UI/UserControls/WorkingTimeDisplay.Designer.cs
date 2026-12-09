namespace TSM_Reflow.SubPanel
{
    partial class WorkingTimeMonitor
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
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent()
        {
          this.panel1 = new System.Windows.Forms.Panel();
          this.labeTotalTime = new System.Windows.Forms.Label();
          this.labelTotalTimeValue = new System.Windows.Forms.Label();
          this.SuspendLayout();
          // 
          // panel1
          // 
          this.panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.totalTime;
          this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
          this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.panel1.Location = new System.Drawing.Point(3, 4);
          this.panel1.Name = "panel1";
          this.panel1.Size = new System.Drawing.Size(71, 92);
          this.panel1.TabIndex = 0;
          // 
          // labeTotalTime
          // 
          this.labeTotalTime.BackColor = System.Drawing.Color.Green;
          this.labeTotalTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.labeTotalTime.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labeTotalTime.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
          this.labeTotalTime.Location = new System.Drawing.Point(74, 4);
          this.labeTotalTime.Name = "labeTotalTime";
          this.labeTotalTime.Size = new System.Drawing.Size(111, 42);
          this.labeTotalTime.TabIndex = 5;
          this.labeTotalTime.Text = "누적 가동 시간";
          this.labeTotalTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // labelTotalTimeValue
          // 
          this.labelTotalTimeValue.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelTotalTimeValue.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelTotalTimeValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
          this.labelTotalTimeValue.Location = new System.Drawing.Point(74, 46);
          this.labelTotalTimeValue.Margin = new System.Windows.Forms.Padding(0);
          this.labelTotalTimeValue.Name = "labelTotalTimeValue";
          this.labelTotalTimeValue.Size = new System.Drawing.Size(111, 47);
          this.labelTotalTimeValue.TabIndex = 6545661;
          this.labelTotalTimeValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // TimerPanel
          // 
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
          this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.Controls.Add(this.labelTotalTimeValue);
          this.Controls.Add(this.labeTotalTime);
          this.Controls.Add(this.panel1);
          this.Margin = new System.Windows.Forms.Padding(0);
          this.Name = "TimerPanel";
          this.Size = new System.Drawing.Size(191, 100);
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labeTotalTime;
        private System.Windows.Forms.Label labelTotalTimeValue;
    }
}
