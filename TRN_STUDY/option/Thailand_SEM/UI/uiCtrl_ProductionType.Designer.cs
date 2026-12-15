namespace SEMThailand
{
    partial class UiCtrl_ProductionType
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
            this.uiRdo_MassProduction = new System.Windows.Forms.RadioButton();
            this.uiRdo_TestProduction = new System.Windows.Forms.RadioButton();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.uiRdo_MassProduction, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiRdo_TestProduction, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(148, 29);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiRdo_MassProduction
            // 
            this.uiRdo_MassProduction.Appearance = System.Windows.Forms.Appearance.Button;
            this.uiRdo_MassProduction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_MassProduction.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.uiRdo_MassProduction.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_MassProduction.Location = new System.Drawing.Point(3, 3);
            this.uiRdo_MassProduction.Name = "uiRdo_MassProduction";
            this.uiRdo_MassProduction.Size = new System.Drawing.Size(68, 23);
            this.uiRdo_MassProduction.TabIndex = 0;
            this.uiRdo_MassProduction.TabStop = true;
            this.uiRdo_MassProduction.Text = "MASS";
            this.uiRdo_MassProduction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiRdo_MassProduction.UseVisualStyleBackColor = true;
            this.uiRdo_MassProduction.CheckedChanged += new System.EventHandler(this.uiRdo_MassProduction_CheckedChanged);
            // 
            // uiRdo_TestProduction
            // 
            this.uiRdo_TestProduction.Appearance = System.Windows.Forms.Appearance.Button;
            this.uiRdo_TestProduction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRdo_TestProduction.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.uiRdo_TestProduction.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_TestProduction.Location = new System.Drawing.Point(77, 3);
            this.uiRdo_TestProduction.Name = "uiRdo_TestProduction";
            this.uiRdo_TestProduction.Size = new System.Drawing.Size(68, 23);
            this.uiRdo_TestProduction.TabIndex = 0;
            this.uiRdo_TestProduction.TabStop = true;
            this.uiRdo_TestProduction.Text = "TEST";
            this.uiRdo_TestProduction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.uiRdo_TestProduction.UseVisualStyleBackColor = true;
            this.uiRdo_TestProduction.CheckedChanged += new System.EventHandler(this.uiRdo_TestProduction_CheckedChanged);
            // 
            // UiCtrl_ProductionType
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "UiCtrl_ProductionType";
            this.Size = new System.Drawing.Size(148, 29);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.RadioButton uiRdo_MassProduction;
        private System.Windows.Forms.RadioButton uiRdo_TestProduction;
    }
}
