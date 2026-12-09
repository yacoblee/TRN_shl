namespace TSM_Reflow.SubPanel
{
    partial class NitrogenMonitor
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
          this.labelOvenPanelSv = new System.Windows.Forms.Label();
          this.labelOvenPanelPv = new System.Windows.Forms.Label();
          this.labelOvenPanelSec = new System.Windows.Forms.Label();
          this.SuspendLayout();
          // 
          // panel1
          // 
          this.panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.oven;
          this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
          this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.panel1.Location = new System.Drawing.Point(3, 3);
          this.panel1.Name = "panel1";
          this.panel1.Size = new System.Drawing.Size(71, 94);
          this.panel1.TabIndex = 0;
          // 
          // panel2
          // 
          this.panel2.Location = new System.Drawing.Point(122, 3);
          this.panel2.Margin = new System.Windows.Forms.Padding(0);
          this.panel2.Name = "panel2";
          this.panel2.Size = new System.Drawing.Size(148, 32);
          this.panel2.TabIndex = 1;
          // 
          // panel3
          // 
          this.panel3.Location = new System.Drawing.Point(122, 35);
          this.panel3.Margin = new System.Windows.Forms.Padding(0);
          this.panel3.Name = "panel3";
          this.panel3.Size = new System.Drawing.Size(148, 30);
          this.panel3.TabIndex = 2;
          // 
          // panel4
          // 
          this.panel4.Location = new System.Drawing.Point(122, 64);
          this.panel4.Margin = new System.Windows.Forms.Padding(0);
          this.panel4.Name = "panel4";
          this.panel4.Size = new System.Drawing.Size(148, 33);
          this.panel4.TabIndex = 2;
          // 
          // labelOvenPanelSv
          // 
          this.labelOvenPanelSv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelOvenPanelSv.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelOvenPanelSv.Location = new System.Drawing.Point(74, 64);
          this.labelOvenPanelSv.Name = "labelOvenPanelSv";
          this.labelOvenPanelSv.Size = new System.Drawing.Size(64, 34);
          this.labelOvenPanelSv.TabIndex = 11;
          this.labelOvenPanelSv.Text = "설정값";
          this.labelOvenPanelSv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // labelOvenPanelPv
          // 
          this.labelOvenPanelPv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.labelOvenPanelPv.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelOvenPanelPv.Location = new System.Drawing.Point(74, 33);
          this.labelOvenPanelPv.Name = "labelOvenPanelPv";
          this.labelOvenPanelPv.Size = new System.Drawing.Size(64, 32);
          this.labelOvenPanelPv.TabIndex = 10;
          this.labelOvenPanelPv.Text = "현재값";
          this.labelOvenPanelPv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // labelOvenPanelSec
          // 
          this.labelOvenPanelSec.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.labelOvenPanelSec.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelOvenPanelSec.Location = new System.Drawing.Point(74, 3);
          this.labelOvenPanelSec.Name = "labelOvenPanelSec";
          this.labelOvenPanelSec.Size = new System.Drawing.Size(65, 32);
          this.labelOvenPanelSec.TabIndex = 9;
          this.labelOvenPanelSec.Text = "구 분";
          this.labelOvenPanelSec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // OvenPanel
          // 
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
          this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.Controls.Add(this.labelOvenPanelSv);
          this.Controls.Add(this.labelOvenPanelPv);
          this.Controls.Add(this.labelOvenPanelSec);
          this.Controls.Add(this.panel4);
          this.Controls.Add(this.panel3);
          this.Controls.Add(this.panel2);
          this.Controls.Add(this.panel1);
          this.Margin = new System.Windows.Forms.Padding(0);
          this.Name = "OvenPanel";
          this.Size = new System.Drawing.Size(281, 100);
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label labelOvenPanelSv;
        private System.Windows.Forms.Label labelOvenPanelPv;
        private System.Windows.Forms.Label labelOvenPanelSec;
    }
}
