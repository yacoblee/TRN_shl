namespace TSM_Reflow.SubPanel
{
  partial class AirLimitMonitor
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
          this.labelUp = new System.Windows.Forms.Label();
          this.labelLow = new System.Windows.Forms.Label();
          this.labelUpValue = new System.Windows.Forms.Label();
          this.labelLowValue = new System.Windows.Forms.Label();
          this.label1 = new System.Windows.Forms.Label();
          this.SuspendLayout();
          // 
          // labelUp
          // 
          this.labelUp.BackColor = System.Drawing.Color.PaleVioletRed;
          this.labelUp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelUp.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelUp.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
          this.labelUp.Location = new System.Drawing.Point(3, 35);
          this.labelUp.Name = "labelUp";
          this.labelUp.Size = new System.Drawing.Size(37, 30);
          this.labelUp.TabIndex = 6545671;
          this.labelUp.Text = "UP";
          this.labelUp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // labelLow
          // 
          this.labelLow.BackColor = System.Drawing.Color.Teal;
          this.labelLow.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelLow.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelLow.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
          this.labelLow.Location = new System.Drawing.Point(3, 67);
          this.labelLow.Name = "labelLow";
          this.labelLow.Size = new System.Drawing.Size(37, 30);
          this.labelLow.TabIndex = 6545672;
          this.labelLow.Text = "LOW";
          this.labelLow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // labelUpValue
          // 
          this.labelUpValue.BackColor = System.Drawing.SystemColors.InactiveBorder;
          this.labelUpValue.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelUpValue.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelUpValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
          this.labelUpValue.Location = new System.Drawing.Point(41, 35);
          this.labelUpValue.Margin = new System.Windows.Forms.Padding(0);
          this.labelUpValue.Name = "labelUpValue";
          this.labelUpValue.Size = new System.Drawing.Size(39, 30);
          this.labelUpValue.TabIndex = 6545673;
          this.labelUpValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // labelLowValue
          // 
          this.labelLowValue.BackColor = System.Drawing.SystemColors.InactiveBorder;
          this.labelLowValue.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelLowValue.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelLowValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(78)))), ((int)(((byte)(84)))));
          this.labelLowValue.Location = new System.Drawing.Point(41, 67);
          this.labelLowValue.Margin = new System.Windows.Forms.Padding(0);
          this.labelLowValue.Name = "labelLowValue";
          this.labelLowValue.Size = new System.Drawing.Size(39, 30);
          this.labelLowValue.TabIndex = 6545673;
          this.labelLowValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // label1
          // 
          this.label1.BackColor = System.Drawing.Color.DarkGray;
          this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.label1.Font = new System.Drawing.Font("Malgun Gothic", 8F, System.Drawing.FontStyle.Bold);
          this.label1.ForeColor = System.Drawing.Color.Black;
          this.label1.Location = new System.Drawing.Point(3, 3);
          this.label1.Name = "label1";
          this.label1.Size = new System.Drawing.Size(77, 30);
          this.label1.TabIndex = 6545671;
          this.label1.Text = "% PPM UP/LOW";
          this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // OxyN2Panel
          // 
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
          this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.Controls.Add(this.labelLowValue);
          this.Controls.Add(this.labelUpValue);
          this.Controls.Add(this.labelLow);
          this.Controls.Add(this.label1);
          this.Controls.Add(this.labelUp);
          this.Margin = new System.Windows.Forms.Padding(0);
          this.Name = "OxyN2Panel";
          this.Size = new System.Drawing.Size(84, 101);
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label labelUp;
        private System.Windows.Forms.Label labelLow;
        private System.Windows.Forms.Label labelUpValue;
        private System.Windows.Forms.Label labelLowValue;
        private System.Windows.Forms.Label label1;
    }
}
