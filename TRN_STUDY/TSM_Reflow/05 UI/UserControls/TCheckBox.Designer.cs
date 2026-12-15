namespace TSM_Reflow.Controls
{
    partial class TCheckBox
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiCbx = new System.Windows.Forms.CheckBox();
            this.uiLblTitle = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.uiCbx, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiLblTitle, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(428, 32);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiCbx
            // 
            this.uiCbx.BackColor = System.Drawing.Color.Transparent;
            this.uiCbx.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiCbx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCbx.Location = new System.Drawing.Point(1, 1);
            this.uiCbx.Margin = new System.Windows.Forms.Padding(1);
            this.uiCbx.Name = "uiCbx";
            this.uiCbx.Size = new System.Drawing.Size(23, 30);
            this.uiCbx.TabIndex = 236;
            this.uiCbx.UseVisualStyleBackColor = false;
            this.uiCbx.CheckedChanged += new System.EventHandler(this.uiCbx_CheckedChanged);
            // 
            // uiLblTitle
            // 
            this.uiLblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLblTitle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLblTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLblTitle.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLblTitle.Location = new System.Drawing.Point(26, 1);
            this.uiLblTitle.Margin = new System.Windows.Forms.Padding(1);
            this.uiLblTitle.Name = "uiLblTitle";
            this.uiLblTitle.Size = new System.Drawing.Size(401, 30);
            this.uiLblTitle.TabIndex = 235;
            this.uiLblTitle.Text = "Title";
            this.uiLblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TCheckBox
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "TCheckBox";
            this.Size = new System.Drawing.Size(428, 32);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.CheckBox uiCbx;
        private System.Windows.Forms.Label uiLblTitle;
    }
}
