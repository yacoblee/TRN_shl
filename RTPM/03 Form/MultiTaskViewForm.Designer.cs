namespace RTPM {
  partial class MultiTaskViewForm {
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MultiTaskViewForm));
      this.SuspendLayout();
      // 
      // Navigator
      // 
      //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(284, 262);
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.Location = new System.Drawing.Point(700, 0);
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "Navigator";
      this.Text = "RTPM Navigator";
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Navigator_FormClosed);
      this.Shown += new System.EventHandler(this.Navigator_Shown);
      this.ResumeLayout(false);

    }

    #endregion
  }
}