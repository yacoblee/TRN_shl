namespace TsmReference
{
    partial class UiForm_AutoLoggingPopup1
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
            this.uiLbl_MessageDisplay = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // uiLbl_MessageDisplay
            // 
            this.uiLbl_MessageDisplay.BackColor = System.Drawing.Color.Black;
            this.uiLbl_MessageDisplay.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiLbl_MessageDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLbl_MessageDisplay.Font = new System.Drawing.Font("맑은 고딕", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_MessageDisplay.ForeColor = System.Drawing.Color.Lime;
            this.uiLbl_MessageDisplay.Location = new System.Drawing.Point(0, 0);
            this.uiLbl_MessageDisplay.Name = "uiLbl_MessageDisplay";
            this.uiLbl_MessageDisplay.Size = new System.Drawing.Size(707, 150);
            this.uiLbl_MessageDisplay.TabIndex = 0;
            this.uiLbl_MessageDisplay.Text = "Terminal Message";
            this.uiLbl_MessageDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UiForm_LoggingPopup1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(707, 150);
            this.Controls.Add(this.uiLbl_MessageDisplay);
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UiForm_LoggingPopup1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.TopMost = true;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label uiLbl_MessageDisplay;
    }
}