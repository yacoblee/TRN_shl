namespace TSM_Reflow.SSMC {
  partial class ModelChangeWaitingProgress {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
            this.uiLbl_Running = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // uiLbl_Running
            // 
            this.uiLbl_Running.BackColor = System.Drawing.Color.Transparent;
            this.uiLbl_Running.Image = global::TSM_Reflow.Properties.Resources.Running_message_420x420;
            this.uiLbl_Running.Location = new System.Drawing.Point(-1, -1);
            this.uiLbl_Running.Name = "uiLbl_Running";
            this.uiLbl_Running.Size = new System.Drawing.Size(420, 420);
            this.uiLbl_Running.TabIndex = 1;
            this.uiLbl_Running.Click += new System.EventHandler(this.uiLbl_Running_Click);
            // 
            // ModelChangeWaitingProgress
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(420, 420);
            this.Controls.Add(this.uiLbl_Running);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModelChangeWaitingProgress";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ModelChangeWaitingProgress";
            this.TransparencyKey = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Label uiLbl_Running;



  }
}