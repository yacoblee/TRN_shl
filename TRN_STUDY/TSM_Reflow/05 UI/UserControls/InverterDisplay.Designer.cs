namespace TSM_Reflow.SubPanel
{
    partial class InverterMonitor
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
          this.panel2 = new System.Windows.Forms.Panel();
          this.panel3 = new System.Windows.Forms.Panel();
          this.panel4 = new System.Windows.Forms.Panel();
          this.labelBlowerPanelSec = new System.Windows.Forms.Label();
          this.labelBlowerPanelPv = new System.Windows.Forms.Label();
          this.labelBlowerPanelSv = new System.Windows.Forms.Label();
          this.SuspendLayout();
          // 
          // panel1
          // 
          this.panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.fanspeed;
          this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
          this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.panel1.Location = new System.Drawing.Point(3, 3);
          this.panel1.Name = "panel1";
          this.panel1.Size = new System.Drawing.Size(71, 94);
          this.panel1.TabIndex = 0;
          // 
          // panel2
          // 
          this.panel2.Location = new System.Drawing.Point(134, 3);
          this.panel2.Margin = new System.Windows.Forms.Padding(0);
          this.panel2.Name = "panel2";
          this.panel2.Size = new System.Drawing.Size(360, 32);
          this.panel2.TabIndex = 1;
          // 
          // panel3
          // 
          this.panel3.Location = new System.Drawing.Point(134, 35);
          this.panel3.Margin = new System.Windows.Forms.Padding(0);
          this.panel3.Name = "panel3";
          this.panel3.Size = new System.Drawing.Size(360, 31);
          this.panel3.TabIndex = 2;
          // 
          // panel4
          // 
          this.panel4.Location = new System.Drawing.Point(134, 66);
          this.panel4.Margin = new System.Windows.Forms.Padding(0);
          this.panel4.Name = "panel4";
          this.panel4.Size = new System.Drawing.Size(360, 31);
          this.panel4.TabIndex = 2;
          // 
          // labelBlowerPanelSec
          // 
          this.labelBlowerPanelSec.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.labelBlowerPanelSec.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelBlowerPanelSec.Location = new System.Drawing.Point(74, 3);
          this.labelBlowerPanelSec.Name = "labelBlowerPanelSec";
          this.labelBlowerPanelSec.Size = new System.Drawing.Size(61, 32);
          this.labelBlowerPanelSec.TabIndex = 3;
          this.labelBlowerPanelSec.Text = "구 분";
          this.labelBlowerPanelSec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // labelBlowerPanelPv
          // 
          this.labelBlowerPanelPv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelBlowerPanelPv.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelBlowerPanelPv.Location = new System.Drawing.Point(74, 32);
          this.labelBlowerPanelPv.Name = "labelBlowerPanelPv";
          this.labelBlowerPanelPv.Size = new System.Drawing.Size(61, 34);
          this.labelBlowerPanelPv.TabIndex = 4;
          this.labelBlowerPanelPv.Text = "현재값";
          this.labelBlowerPanelPv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // labelBlowerPanelSv
          // 
          this.labelBlowerPanelSv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelBlowerPanelSv.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelBlowerPanelSv.Location = new System.Drawing.Point(74, 63);
          this.labelBlowerPanelSv.Name = "labelBlowerPanelSv";
          this.labelBlowerPanelSv.Size = new System.Drawing.Size(61, 34);
          this.labelBlowerPanelSv.TabIndex = 5;
          this.labelBlowerPanelSv.Text = "설정값";
          this.labelBlowerPanelSv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // BlowerPanel
          // 
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
          this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.Controls.Add(this.labelBlowerPanelSv);
          this.Controls.Add(this.labelBlowerPanelPv);
          this.Controls.Add(this.labelBlowerPanelSec);
          this.Controls.Add(this.panel4);
          this.Controls.Add(this.panel3);
          this.Controls.Add(this.panel2);
          this.Controls.Add(this.panel1);
          this.Margin = new System.Windows.Forms.Padding(0);
          this.Name = "BlowerPanel";
          this.Size = new System.Drawing.Size(514, 100);
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label labelBlowerPanelSec;
        private System.Windows.Forms.Label labelBlowerPanelPv;
        private System.Windows.Forms.Label labelBlowerPanelSv;
    }
}
