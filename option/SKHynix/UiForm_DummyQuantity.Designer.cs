namespace SKHynix
{
    partial class UiForm_DummyQuantity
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
            if( disposing && ( components != null ) )
            {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiLbl_SubQty = new System.Windows.Forms.Label();
            this.uiTxt_SubQuantity = new System.Windows.Forms.TextBox();
            this.uiBtn_OK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // uiLbl_SubQty
            // 
            this.uiLbl_SubQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_SubQty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiLbl_SubQty.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_SubQty.Location = new System.Drawing.Point(13, 13);
            this.uiLbl_SubQty.Name = "uiLbl_SubQty";
            this.uiLbl_SubQty.Size = new System.Drawing.Size(100, 29);
            this.uiLbl_SubQty.TabIndex = 0;
            this.uiLbl_SubQty.Text = "Sub Qty";
            this.uiLbl_SubQty.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTxt_SubQuantity
            // 
            this.uiTxt_SubQuantity.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_SubQuantity.Location = new System.Drawing.Point(120, 13);
            this.uiTxt_SubQuantity.Name = "uiTxt_SubQuantity";
            this.uiTxt_SubQuantity.Size = new System.Drawing.Size(51, 29);
            this.uiTxt_SubQuantity.TabIndex = 1;
            this.uiTxt_SubQuantity.Text = "1";
            this.uiTxt_SubQuantity.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // uiBtn_OK
            // 
            this.uiBtn_OK.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_OK.Location = new System.Drawing.Point(56, 45);
            this.uiBtn_OK.Name = "uiBtn_OK";
            this.uiBtn_OK.Size = new System.Drawing.Size(75, 30);
            this.uiBtn_OK.TabIndex = 2;
            this.uiBtn_OK.Text = "OK";
            this.uiBtn_OK.UseVisualStyleBackColor = true;
            this.uiBtn_OK.Click += new System.EventHandler(this.uiBtn_OK_Click);
            // 
            // UiForm_DummyQuantity
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(177, 77);
            this.ControlBox = false;
            this.Controls.Add(this.uiBtn_OK);
            this.Controls.Add(this.uiTxt_SubQuantity);
            this.Controls.Add(this.uiLbl_SubQty);
            this.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UiForm_DummyQuantity";
            this.ShowIcon = false;
            this.Text = "Dummy QTY";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label uiLbl_SubQty;
        private System.Windows.Forms.TextBox uiTxt_SubQuantity;
        private System.Windows.Forms.Button uiBtn_OK;
    }
}