namespace TsmReference
{
    partial class AutoClosingPopupForm1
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
            if (disposing && ( components != null ))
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
            this.uiLabel_Message = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // uiLabel_Message
            // 
            this.uiLabel_Message.AutoEllipsis = true;
            this.uiLabel_Message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLabel_Message.Font = new System.Drawing.Font("맑은 고딕", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLabel_Message.Location = new System.Drawing.Point(3, 3);
            this.uiLabel_Message.Margin = new System.Windows.Forms.Padding(3);
            this.uiLabel_Message.Name = "uiLabel_Message";
            this.uiLabel_Message.Size = new System.Drawing.Size(864, 275);
            this.uiLabel_Message.TabIndex = 0;
            this.uiLabel_Message.Text = "WIP-0044 : This lot does not exist. Please check lot id. ";
            this.uiLabel_Message.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AutoClosingPopupForm1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.LemonChiffon;
            this.ClientSize = new System.Drawing.Size(870, 281);
            this.ControlBox = false;
            this.Controls.Add(this.uiLabel_Message);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AutoClosingPopupForm1";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "POPUP";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label uiLabel_Message;
    }
}