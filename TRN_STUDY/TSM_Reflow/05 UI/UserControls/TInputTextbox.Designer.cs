namespace TSM_Reflow.Controls
{
    partial class TInputTextbox
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
        /// </summary>
        private void InitializeComponent() {
            this.uiPnl = new CustomControls.UiTablelayoutPanel();
            this.uiNameLbl = new System.Windows.Forms.Label();
            this.uiValueTbx = new System.Windows.Forms.TextBox();
            this.uiPnl.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPnl
            // 
            this.uiPnl.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiPnl.ColumnCount = 2;
            this.uiPnl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.uiPnl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.uiPnl.Controls.Add(this.uiNameLbl, 0, 0);
            this.uiPnl.Controls.Add(this.uiValueTbx, 1, 0);
            this.uiPnl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPnl.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.uiPnl.Location = new System.Drawing.Point(0, 0);
            this.uiPnl.Margin = new System.Windows.Forms.Padding(0);
            this.uiPnl.Name = "uiPnl";
            this.uiPnl.RowCount = 1;
            this.uiPnl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl.Size = new System.Drawing.Size(338, 36);
            this.uiPnl.TabIndex = 0;
            // 
            // uiNameLbl
            // 
            this.uiNameLbl.AutoSize = true;
            this.uiNameLbl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiNameLbl.Location = new System.Drawing.Point(3, 0);
            this.uiNameLbl.Name = "uiNameLbl";
            this.uiNameLbl.Size = new System.Drawing.Size(95, 36);
            this.uiNameLbl.TabIndex = 0;
            this.uiNameLbl.Text = "label1";
            // 
            // uiValueTbx
            // 
            this.uiValueTbx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiValueTbx.Location = new System.Drawing.Point(104, 3);
            this.uiValueTbx.Name = "uiValueTbx";
            this.uiValueTbx.Size = new System.Drawing.Size(231, 31);
            this.uiValueTbx.TabIndex = 1;
            // 
            // TInputTextbox
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.uiPnl);
            this.Name = "TInputTextbox";
            this.Size = new System.Drawing.Size(338, 36);
            this.uiPnl.ResumeLayout(false);
            this.uiPnl.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.UiTablelayoutPanel uiPnl;
        private System.Windows.Forms.Label uiNameLbl;
        private System.Windows.Forms.TextBox uiValueTbx;
    }
}
