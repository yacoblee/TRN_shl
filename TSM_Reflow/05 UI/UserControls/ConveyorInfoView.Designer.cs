namespace TSM_Reflow.SubPanel
{
    partial class ConveyorMonitor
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
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.labelConveyorPanelSv = new System.Windows.Forms.Label();
            this.labelConveyorPanelPv = new System.Windows.Forms.Label();
            this.labelConveyorPanelSec = new System.Windows.Forms.Label();
            this.uiPnl_AcwTL = new System.Windows.Forms.Panel();
            this.uiPnl_AcwPV = new System.Windows.Forms.Panel();
            this.uiPnl_AcwSV = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.conyeor;
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(71, 94);
            this.panel1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Location = new System.Drawing.Point(136, 3);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(195, 29);
            this.panel2.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.Location = new System.Drawing.Point(136, 32);
            this.panel3.Margin = new System.Windows.Forms.Padding(0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(195, 31);
            this.panel3.TabIndex = 2;
            // 
            // panel4
            // 
            this.panel4.Location = new System.Drawing.Point(136, 63);
            this.panel4.Margin = new System.Windows.Forms.Padding(0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(195, 34);
            this.panel4.TabIndex = 2;
            // 
            // panel5
            // 
            this.panel5.Location = new System.Drawing.Point(331, 3);
            this.panel5.Margin = new System.Windows.Forms.Padding(0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(195, 29);
            this.panel5.TabIndex = 4;
            // 
            // panel6
            // 
            this.panel6.Location = new System.Drawing.Point(331, 32);
            this.panel6.Margin = new System.Windows.Forms.Padding(0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(195, 31);
            this.panel6.TabIndex = 5;
            // 
            // panel7
            // 
            this.panel7.Location = new System.Drawing.Point(331, 63);
            this.panel7.Margin = new System.Windows.Forms.Padding(0);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(195, 34);
            this.panel7.TabIndex = 3;
            // 
            // labelConveyorPanelSv
            // 
            this.labelConveyorPanelSv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelConveyorPanelSv.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelConveyorPanelSv.Location = new System.Drawing.Point(74, 63);
            this.labelConveyorPanelSv.Name = "labelConveyorPanelSv";
            this.labelConveyorPanelSv.Size = new System.Drawing.Size(62, 34);
            this.labelConveyorPanelSv.TabIndex = 8;
            this.labelConveyorPanelSv.Text = "설정값";
            this.labelConveyorPanelSv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelConveyorPanelPv
            // 
            this.labelConveyorPanelPv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelConveyorPanelPv.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelConveyorPanelPv.Location = new System.Drawing.Point(74, 32);
            this.labelConveyorPanelPv.Name = "labelConveyorPanelPv";
            this.labelConveyorPanelPv.Size = new System.Drawing.Size(62, 34);
            this.labelConveyorPanelPv.TabIndex = 7;
            this.labelConveyorPanelPv.Text = "현재값";
            this.labelConveyorPanelPv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // labelConveyorPanelSec
            // 
            this.labelConveyorPanelSec.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelConveyorPanelSec.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelConveyorPanelSec.Location = new System.Drawing.Point(74, 3);
            this.labelConveyorPanelSec.Name = "labelConveyorPanelSec";
            this.labelConveyorPanelSec.Size = new System.Drawing.Size(62, 32);
            this.labelConveyorPanelSec.TabIndex = 6;
            this.labelConveyorPanelSec.Text = "구 분";
            this.labelConveyorPanelSec.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiPnl_AcwName
            // 
            this.uiPnl_AcwTL.Location = new System.Drawing.Point(526, 3);
            this.uiPnl_AcwTL.Margin = new System.Windows.Forms.Padding(0);
            this.uiPnl_AcwTL.Name = "uiPnl_AcwName";
            this.uiPnl_AcwTL.Size = new System.Drawing.Size(195, 29);
            this.uiPnl_AcwTL.TabIndex = 10;
            // 
            // uiPnl_AcwPV
            // 
            this.uiPnl_AcwPV.Location = new System.Drawing.Point(526, 32);
            this.uiPnl_AcwPV.Margin = new System.Windows.Forms.Padding(0);
            this.uiPnl_AcwPV.Name = "uiPnl_AcwPV";
            this.uiPnl_AcwPV.Size = new System.Drawing.Size(195, 31);
            this.uiPnl_AcwPV.TabIndex = 11;
            // 
            // uiPnl_AcwSV
            // 
            this.uiPnl_AcwSV.Location = new System.Drawing.Point(526, 63);
            this.uiPnl_AcwSV.Margin = new System.Windows.Forms.Padding(0);
            this.uiPnl_AcwSV.Name = "uiPnl_AcwSV";
            this.uiPnl_AcwSV.Size = new System.Drawing.Size(195, 34);
            this.uiPnl_AcwSV.TabIndex = 9;
            // 
            // UI_VIEW_CVS_CVW
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.uiPnl_AcwTL);
            this.Controls.Add(this.uiPnl_AcwPV);
            this.Controls.Add(this.uiPnl_AcwSV);
            this.Controls.Add(this.labelConveyorPanelSv);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.labelConveyorPanelPv);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.labelConveyorPanelSec);
            this.Controls.Add(this.panel7);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "UI_VIEW_CVS_CVW";
            this.Size = new System.Drawing.Size(799, 100);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label labelConveyorPanelSv;
        private System.Windows.Forms.Label labelConveyorPanelPv;
        private System.Windows.Forms.Label labelConveyorPanelSec;
        private System.Windows.Forms.Panel uiPnl_AcwTL;
        private System.Windows.Forms.Panel uiPnl_AcwPV;
        private System.Windows.Forms.Panel uiPnl_AcwSV;
    }
}
