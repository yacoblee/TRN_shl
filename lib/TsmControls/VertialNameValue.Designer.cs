namespace TsmControls
{
    partial class VertialNameValue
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiLblName = new System.Windows.Forms.Label();
            this.uiTxtValue = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.uiLblName, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiTxtValue, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(69, 47);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiLblName
            // 
            this.uiLblName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLblName.Location = new System.Drawing.Point(0, 0);
            this.uiLblName.Margin = new System.Windows.Forms.Padding(0);
            this.uiLblName.Name = "uiLblName";
            this.uiLblName.Size = new System.Drawing.Size(69, 23);
            this.uiLblName.TabIndex = 0;
            this.uiLblName.Text = "TITLE";
            this.uiLblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiTxtValue
            // 
            this.uiTxtValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiTxtValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTxtValue.Location = new System.Drawing.Point(0, 23);
            this.uiTxtValue.Margin = new System.Windows.Forms.Padding(0);
            this.uiTxtValue.Multiline = true;
            this.uiTxtValue.Name = "uiTxtValue";
            this.uiTxtValue.Size = new System.Drawing.Size(69, 24);
            this.uiTxtValue.TabIndex = 1;
            this.uiTxtValue.Text = "VALUE";
            this.uiTxtValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.uiTxtValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.uiTxtValue_KeyPress);
            this.uiTxtValue.Validated += new System.EventHandler(this.uiTxtValue_Validated);
            // 
            // VertialNameValue
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VertialNameValue";
            this.Size = new System.Drawing.Size(69, 47);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label uiLblName;
        private System.Windows.Forms.TextBox uiTxtValue;
    }
}
