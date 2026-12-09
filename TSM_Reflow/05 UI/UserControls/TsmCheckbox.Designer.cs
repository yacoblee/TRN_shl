namespace TSM_Reflow.Controls
{
    partial class TsmCheckbox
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
            this.uiPnl_Base = new System.Windows.Forms.TableLayoutPanel();
            this.uiLbl_Name = new System.Windows.Forms.Label();
            this.uiCbx_Val = new System.Windows.Forms.CheckBox();
            this.uiPnl_Base.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPnl_Base
            // 
            this.uiPnl_Base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiPnl_Base.BackColor = System.Drawing.Color.Transparent;
            this.uiPnl_Base.ColumnCount = 2;
            this.uiPnl_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.uiPnl_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.uiPnl_Base.Controls.Add(this.uiLbl_Name, 0, 0);
            this.uiPnl_Base.Controls.Add(this.uiCbx_Val, 1, 0);
            this.uiPnl_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPnl_Base.Location = new System.Drawing.Point(0, 0);
            this.uiPnl_Base.Name = "uiPnl_Base";
            this.uiPnl_Base.RowCount = 1;
            this.uiPnl_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl_Base.Size = new System.Drawing.Size(266, 24);
            this.uiPnl_Base.TabIndex = 0;
            // 
            // uiLbl_Name
            // 
            this.uiLbl_Name.AutoSize = true;
            this.uiLbl_Name.BackColor = System.Drawing.Color.Transparent;
            this.uiLbl_Name.Location = new System.Drawing.Point(3, 0);
            this.uiLbl_Name.Name = "uiLbl_Name";
            this.uiLbl_Name.Size = new System.Drawing.Size(38, 12);
            this.uiLbl_Name.TabIndex = 0;
            this.uiLbl_Name.Text = "label1";
            // 
            // uiCbx_Val
            // 
            this.uiCbx_Val.AutoSize = true;
            this.uiCbx_Val.Location = new System.Drawing.Point(189, 3);
            this.uiCbx_Val.Name = "uiCbx_Val";
            this.uiCbx_Val.Size = new System.Drawing.Size(46, 16);
            this.uiCbx_Val.TabIndex = 1;
            this.uiCbx_Val.Text = "Use";
            this.uiCbx_Val.UseVisualStyleBackColor = true;
            // 
            // TsmCheckbox
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.uiPnl_Base);
            this.Name = "TsmCheckbox";
            this.Size = new System.Drawing.Size(266, 24);
            this.uiPnl_Base.ResumeLayout(false);
            this.uiPnl_Base.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel uiPnl_Base;
        private System.Windows.Forms.Label uiLbl_Name;
        private System.Windows.Forms.CheckBox uiCbx_Val;
    }
}
