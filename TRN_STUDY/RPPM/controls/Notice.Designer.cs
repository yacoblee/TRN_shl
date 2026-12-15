namespace RPPM.Controls
{
    partial class UiNotice
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose( bool disposing )
        {
            if( disposing && (components != null) ) {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiGbx_Notice = new System.Windows.Forms.GroupBox();
            this.uiLbl_No1 = new System.Windows.Forms.Label();
            this.uiLbl_No2 = new System.Windows.Forms.Label();
            this.uiGbx_Notice.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGbx_Notice
            // 
            this.uiGbx_Notice.Controls.Add(this.uiLbl_No2);
            this.uiGbx_Notice.Controls.Add(this.uiLbl_No1);
            this.uiGbx_Notice.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGbx_Notice.ForeColor = System.Drawing.Color.DarkRed;
            this.uiGbx_Notice.Location = new System.Drawing.Point(3, 3);
            this.uiGbx_Notice.Name = "uiGbx_Notice";
            this.uiGbx_Notice.Padding = new System.Windows.Forms.Padding(6);
            this.uiGbx_Notice.Size = new System.Drawing.Size(191, 85);
            this.uiGbx_Notice.TabIndex = 0;
            this.uiGbx_Notice.TabStop = false;
            this.uiGbx_Notice.Text = "Notice";
            // 
            // uiLbl_No1
            // 
            this.uiLbl_No1.AutoSize = true;
            this.uiLbl_No1.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiLbl_No1.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_No1.ForeColor = System.Drawing.Color.DarkRed;
            this.uiLbl_No1.Location = new System.Drawing.Point(6, 24);
            this.uiLbl_No1.Margin = new System.Windows.Forms.Padding(3);
            this.uiLbl_No1.Name = "uiLbl_No1";
            this.uiLbl_No1.Size = new System.Drawing.Size(156, 17);
            this.uiLbl_No1.TabIndex = 0;
            this.uiLbl_No1.Text = "1) RPPM 전원 버튼 확인";
            // 
            // uiLbl_No2
            // 
            this.uiLbl_No2.AutoSize = true;
            this.uiLbl_No2.Dock = System.Windows.Forms.DockStyle.Top;
            this.uiLbl_No2.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_No2.ForeColor = System.Drawing.Color.DarkRed;
            this.uiLbl_No2.Location = new System.Drawing.Point(6, 41);
            this.uiLbl_No2.Margin = new System.Windows.Forms.Padding(3);
            this.uiLbl_No2.Name = "uiLbl_No2";
            this.uiLbl_No2.Size = new System.Drawing.Size(153, 17);
            this.uiLbl_No2.TabIndex = 1;
            this.uiLbl_No2.Text = "2) Reflow N2 모드 확인";
            // 
            // UiNotice
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.uiGbx_Notice);
            this.Name = "UiNotice";
            this.Size = new System.Drawing.Size(205, 96);
            this.uiGbx_Notice.ResumeLayout(false);
            this.uiGbx_Notice.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox uiGbx_Notice;
        private System.Windows.Forms.Label uiLbl_No2;
        private System.Windows.Forms.Label uiLbl_No1;
    }
}
