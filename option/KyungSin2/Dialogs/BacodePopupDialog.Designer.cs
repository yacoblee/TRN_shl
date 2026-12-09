namespace KyungSin2
{
    partial class BacodePopupDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiLbl_Barcode = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // uiLbl_Barcode
            // 
            this.uiLbl_Barcode.BackColor = System.Drawing.Color.Black;
            this.uiLbl_Barcode.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiLbl_Barcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLbl_Barcode.Font = new System.Drawing.Font("Malgun Gothic", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiLbl_Barcode.ForeColor = System.Drawing.Color.Lime;
            this.uiLbl_Barcode.Location = new System.Drawing.Point(0, 0);
            this.uiLbl_Barcode.Name = "uiLbl_Barcode";
            this.uiLbl_Barcode.Size = new System.Drawing.Size(707, 150);
            this.uiLbl_Barcode.TabIndex = 0;
            this.uiLbl_Barcode.Text = "BARCODE";
            this.uiLbl_Barcode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // BacodePopupDialog
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(707, 150);
            this.Controls.Add(this.uiLbl_Barcode);
            this.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BacodePopupDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "BARCODE";
            this.TopMost = true;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label uiLbl_Barcode;
    }
}