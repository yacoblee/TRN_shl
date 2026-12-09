namespace TSM_Reflow.SubPanel
{
    partial class PcbCountMonitor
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
              try {
                components.Dispose();
              }
              catch {
              }
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
          this.panel1 = new System.Windows.Forms.Panel();
          this.SuspendLayout();
          // 
          // panel1
          // 
          this.panel1.BackColor = System.Drawing.Color.Transparent;
          this.panel1.Location = new System.Drawing.Point(8, 6);
          this.panel1.Name = "panel1";
          this.panel1.Size = new System.Drawing.Size(51, 88);
          this.panel1.TabIndex = 0;
          // 
          // InOutCountPanel
          // 
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
          this.BackColor = System.Drawing.Color.LightBlue;
          this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
          this.Controls.Add(this.panel1);
          this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.Name = "InOutCountPanel";
          this.Size = new System.Drawing.Size(61, 96);
          this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
    }
}
