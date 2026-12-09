namespace SEMThailand
{
    partial class UiLabelLabel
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
            this.uiName = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiValue = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiName
            // 
            this.uiName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiName.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiName.Location = new System.Drawing.Point(0, 0);
            this.uiName.Margin = new System.Windows.Forms.Padding(0);
            this.uiName.Name = "uiName";
            this.uiName.Size = new System.Drawing.Size(100, 22);
            this.uiName.TabIndex = 0;
            this.uiName.Text = "LOTID";
            this.uiName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel1.Controls.Add(this.uiName, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiValue, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(245, 22);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // uiValue
            // 
            this.uiValue.BackColor = System.Drawing.Color.Wheat;
            this.uiValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiValue.Font = new System.Drawing.Font("Consolas", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiValue.ForeColor = System.Drawing.Color.Black;
            this.uiValue.Location = new System.Drawing.Point(100, 0);
            this.uiValue.Margin = new System.Windows.Forms.Padding(0);
            this.uiValue.Name = "uiValue";
            this.uiValue.Size = new System.Drawing.Size(145, 22);
            this.uiValue.TabIndex = 0;
            this.uiValue.Text = "LOTID1234567890";
            this.uiValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // UiLabelLabel
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "UiLabelLabel";
            this.Size = new System.Drawing.Size(245, 22);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label uiName;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label uiValue;
    }
}
