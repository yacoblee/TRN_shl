namespace TSM_Reflow
{
    partial class NFluxVoltageControl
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.textFlux1 = new System.Windows.Forms.TextBox();
            this.textFlux2 = new System.Windows.Forms.TextBox();
            this.textO2 = new NamkangControls.NTextBox();
            this.textFlux = new NamkangControls.NTextBox();
            this.textSwingTime = new NamkangControls.NTextBox();
            this.nNumberUpDown2 = new NamkangControls.NNumberUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown2)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(3, 1);
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(51, 21);
            this.textBox1.TabIndex = 10;
            this.textBox1.TabStop = false;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(587, 3);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(44, 16);
            this.checkBox1.TabIndex = 4;
            this.checkBox1.Text = "     ";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // textFlux1
            // 
            this.textFlux1.Location = new System.Drawing.Point(252, 1);
            this.textFlux1.Name = "textFlux1";
            this.textFlux1.ReadOnly = true;
            this.textFlux1.Size = new System.Drawing.Size(80, 21);
            this.textFlux1.TabIndex = 8;
            // 
            // textFlux2
            // 
            this.textFlux2.Location = new System.Drawing.Point(338, 1);
            this.textFlux2.Name = "textFlux2";
            this.textFlux2.ReadOnly = true;
            this.textFlux2.Size = new System.Drawing.Size(80, 21);
            this.textFlux2.TabIndex = 9;
            // 
            // textO2
            // 
            this.textO2.HasError = false;
            this.textO2.ID = 0;
            this.textO2.Location = new System.Drawing.Point(424, 1);
            this.textO2.Name = "textO2";
            this.textO2.SetDecimalPlace = 3;
            this.textO2.SetFloat = true;
            this.textO2.SetMax = 10000D;
            this.textO2.SetMin = 0D;
            this.textO2.SetMinus = false;
            this.textO2.Size = new System.Drawing.Size(80, 21);
            this.textO2.TabIndex = 3;
            this.textO2.Text = "0";
            this.textO2.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // textFlux
            // 
            this.textFlux.HasError = false;
            this.textFlux.ID = 0;
            this.textFlux.Location = new System.Drawing.Point(166, 1);
            this.textFlux.Name = "textFlux";
            this.textFlux.SetDecimalPlace = 3;
            this.textFlux.SetFloat = true;
            this.textFlux.SetMax = 10000D;
            this.textFlux.SetMin = 0D;
            this.textFlux.SetMinus = false;
            this.textFlux.Size = new System.Drawing.Size(80, 21);
            this.textFlux.TabIndex = 2;
            this.textFlux.Text = "0";
            this.textFlux.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.textFlux.TextChanged += new System.EventHandler(this.textFlux_TextChanged);
            // 
            // textSwingTime
            // 
            this.textSwingTime.HasError = false;
            this.textSwingTime.ID = 0;
            this.textSwingTime.Location = new System.Drawing.Point(60, 1);
            this.textSwingTime.Name = "textSwingTime";
            this.textSwingTime.SetDecimalPlace = 3;
            this.textSwingTime.SetFloat = false;
            this.textSwingTime.SetMax = 240D;
            this.textSwingTime.SetMin = 0D;
            this.textSwingTime.SetMinus = false;
            this.textSwingTime.Size = new System.Drawing.Size(100, 21);
            this.textSwingTime.TabIndex = 1;
            this.textSwingTime.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // nNumberUpDown2
            // 
            this.nNumberUpDown2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.nNumberUpDown2.Location = new System.Drawing.Point(507, 0);
            this.nNumberUpDown2.Margin = new System.Windows.Forms.Padding(0);
            this.nNumberUpDown2.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nNumberUpDown2.Name = "nNumberUpDown2";
            this.nNumberUpDown2.Size = new System.Drawing.Size(77, 23);
            this.nNumberUpDown2.TabIndex = 11;
            // 
            // NFluxVoltageControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Olive;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.nNumberUpDown2);
            this.Controls.Add(this.textSwingTime);
            this.Controls.Add(this.textFlux2);
            this.Controls.Add(this.textFlux1);
            this.Controls.Add(this.textO2);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.textFlux);
            this.Controls.Add(this.textBox1);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "NFluxVoltageControl";
            this.Size = new System.Drawing.Size(633, 24);
            ((System.ComponentModel.ISupportInitialize)(this.nNumberUpDown2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox textFlux1;
        private System.Windows.Forms.TextBox textFlux2;
        private NamkangControls.NTextBox textFlux;
        private NamkangControls.NTextBox textO2;
        private NamkangControls.NTextBox textSwingTime;
        private NamkangControls.NNumberUpDown nNumberUpDown2;
    }
}
