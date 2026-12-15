namespace TsmControls
{
    partial class TGroupBox
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose( bool disposing )
        {
            if( disposing && ( components != null ) )
            {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiPnl1 = new System.Windows.Forms.TableLayoutPanel();
            this.ContentsPanel = new System.Windows.Forms.Panel();
            this.TitlePanel = new System.Windows.Forms.Panel();
            this.uiLblTitle = new System.Windows.Forms.Label();
            this.uiChkEnabled = new System.Windows.Forms.CheckBox();
            this.uiPnl1.SuspendLayout();
            this.TitlePanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPnl1
            // 
            this.uiPnl1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiPnl1.BackColor = System.Drawing.Color.Azure;
            this.uiPnl1.ColumnCount = 1;
            this.uiPnl1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl1.Controls.Add(this.ContentsPanel, 0, 1);
            this.uiPnl1.Controls.Add(this.TitlePanel, 0, 0);
            this.uiPnl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPnl1.Location = new System.Drawing.Point(0, 0);
            this.uiPnl1.Name = "uiPnl1";
            this.uiPnl1.RowCount = 2;
            this.uiPnl1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.uiPnl1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl1.Size = new System.Drawing.Size(219, 141);
            this.uiPnl1.TabIndex = 0;
            // 
            // ContentsPanel
            // 
            this.ContentsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ContentsPanel.BackColor = System.Drawing.Color.Transparent;
            this.ContentsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContentsPanel.Location = new System.Drawing.Point(0, 34);
            this.ContentsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.ContentsPanel.Name = "ContentsPanel";
            this.ContentsPanel.Padding = new System.Windows.Forms.Padding(3);
            this.ContentsPanel.Size = new System.Drawing.Size(219, 107);
            this.ContentsPanel.TabIndex = 0;
            // 
            // TitlePanel
            // 
            this.TitlePanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.TitlePanel.BackColor = System.Drawing.Color.LightSkyBlue;
            this.TitlePanel.Controls.Add(this.uiLblTitle);
            this.TitlePanel.Controls.Add(this.uiChkEnabled);
            this.TitlePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TitlePanel.Location = new System.Drawing.Point(3, 3);
            this.TitlePanel.Name = "TitlePanel";
            this.TitlePanel.Padding = new System.Windows.Forms.Padding(3);
            this.TitlePanel.Size = new System.Drawing.Size(213, 28);
            this.TitlePanel.TabIndex = 1;
            // 
            // uiLblTitle
            // 
            this.uiLblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLblTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLblTitle.Location = new System.Drawing.Point(3, 3);
            this.uiLblTitle.Margin = new System.Windows.Forms.Padding(3);
            this.uiLblTitle.Name = "uiLblTitle";
            this.uiLblTitle.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.uiLblTitle.Size = new System.Drawing.Size(153, 22);
            this.uiLblTitle.TabIndex = 1;
            this.uiLblTitle.Text = "TITLE";
            this.uiLblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiChkEnabled
            // 
            this.uiChkEnabled.AutoSize = true;
            this.uiChkEnabled.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.uiChkEnabled.Checked = true;
            this.uiChkEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            this.uiChkEnabled.Dock = System.Windows.Forms.DockStyle.Right;
            this.uiChkEnabled.Font = new System.Drawing.Font("맑은 고딕", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiChkEnabled.Location = new System.Drawing.Point(156, 3);
            this.uiChkEnabled.Name = "uiChkEnabled";
            this.uiChkEnabled.Padding = new System.Windows.Forms.Padding(0, 0, 6, 0);
            this.uiChkEnabled.Size = new System.Drawing.Size(54, 22);
            this.uiChkEnabled.TabIndex = 0;
            this.uiChkEnabled.Text = "USE";
            this.uiChkEnabled.UseVisualStyleBackColor = true;
            this.uiChkEnabled.CheckedChanged += new System.EventHandler(this.uiChkEnabled_CheckedChanged);
            // 
            // TGroupBox
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.uiPnl1);
            this.Name = "TGroupBox";
            this.Size = new System.Drawing.Size(219, 141);
            this.uiPnl1.ResumeLayout(false);
            this.TitlePanel.ResumeLayout(false);
            this.TitlePanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel uiPnl1;
        private System.Windows.Forms.Panel TitlePanel;
        private System.Windows.Forms.Label uiLblTitle;
        private System.Windows.Forms.CheckBox uiChkEnabled;
        private System.Windows.Forms.Panel ContentsPanel;
    }
}
