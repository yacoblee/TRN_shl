namespace TSM_Reflow.GEM
{
    partial class HostMSG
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
            this.m_editHostMSG = new System.Windows.Forms.TextBox();
            this.m_btOK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // m_editHostMSG
            // 
            this.m_editHostMSG.Location = new System.Drawing.Point(22, 46);
            this.m_editHostMSG.Multiline = true;
            this.m_editHostMSG.Name = "m_editHostMSG";
            this.m_editHostMSG.Size = new System.Drawing.Size(434, 40);
            this.m_editHostMSG.TabIndex = 3;
            // 
            // m_btOK
            // 
            this.m_btOK.Location = new System.Drawing.Point(462, 46);
            this.m_btOK.Name = "m_btOK";
            this.m_btOK.Size = new System.Drawing.Size(80, 40);
            this.m_btOK.TabIndex = 2;
            this.m_btOK.Text = "OK";
            this.m_btOK.UseVisualStyleBackColor = true;
            this.m_btOK.Click += new System.EventHandler(this.m_btOK_Click);
            // 
            // HostMSG
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(564, 139);
            this.ControlBox = false;
            this.Controls.Add(this.m_editHostMSG);
            this.Controls.Add(this.m_btOK);
            this.Name = "HostMSG";
            this.Text = "HostMSG";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox m_editHostMSG;
        private System.Windows.Forms.Button m_btOK;
    }
}