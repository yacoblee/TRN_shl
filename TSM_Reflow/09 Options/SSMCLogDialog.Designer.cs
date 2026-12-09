namespace TSM_Reflow.SSMC {
  partial class SSMCLogDialog {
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
      this.button1 = new System.Windows.Forms.Button();
      this.splitContainer1 = new System.Windows.Forms.SplitContainer();
      this.FileList = new System.Windows.Forms.ListBox();
      this.LogViewer = new System.Windows.Forms.ListBox();
      this.splitContainer1.Panel1.SuspendLayout();
      this.splitContainer1.Panel2.SuspendLayout();
      this.splitContainer1.SuspendLayout();
      this.SuspendLayout();
      // 
      // button1
      // 
      this.button1.Location = new System.Drawing.Point(336, 442);
      this.button1.Name = "button1";
      this.button1.Size = new System.Drawing.Size(81, 41);
      this.button1.TabIndex = 1;
      this.button1.Text = "ReLoad";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Click += new System.EventHandler(this.button1_Click);
      // 
      // splitContainer1
      // 
      this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.splitContainer1.Location = new System.Drawing.Point(12, 12);
      this.splitContainer1.Name = "splitContainer1";
      // 
      // splitContainer1.Panel1
      // 
      this.splitContainer1.Panel1.Controls.Add(this.FileList);
      // 
      // splitContainer1.Panel2
      // 
      this.splitContainer1.Panel2.Controls.Add(this.LogViewer);
      this.splitContainer1.Size = new System.Drawing.Size(729, 424);
      this.splitContainer1.SplitterDistance = 199;
      this.splitContainer1.TabIndex = 2;
      // 
      // FileList
      // 
      this.FileList.Dock = System.Windows.Forms.DockStyle.Fill;
      this.FileList.FormattingEnabled = true;
      this.FileList.HorizontalScrollbar = true;
      this.FileList.ItemHeight = 12;
      this.FileList.Location = new System.Drawing.Point(0, 0);
      this.FileList.Name = "FileList";
      this.FileList.Size = new System.Drawing.Size(199, 424);
      this.FileList.TabIndex = 0;
      this.FileList.SelectedIndexChanged += new System.EventHandler(this.FileList_SelectedIndexChanged);
      // 
      // LogViewer
      // 
      this.LogViewer.Dock = System.Windows.Forms.DockStyle.Fill;
      this.LogViewer.HorizontalScrollbar = true;
      this.LogViewer.IntegralHeight = false;
      this.LogViewer.ItemHeight = 12;
      this.LogViewer.Location = new System.Drawing.Point(0, 0);
      this.LogViewer.Name = "LogViewer";
      this.LogViewer.Size = new System.Drawing.Size(526, 424);
      this.LogViewer.TabIndex = 0;
      // 
      // SSMCLogDialog
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(753, 495);
      this.Controls.Add(this.splitContainer1);
      this.Controls.Add(this.button1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "SSMCLogDialog";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "SSMC Log";
      this.Shown += new System.EventHandler(this.SSMCLogDialog_Shown);
      this.splitContainer1.Panel1.ResumeLayout(false);
      this.splitContainer1.Panel2.ResumeLayout(false);
      this.splitContainer1.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.SplitContainer splitContainer1;
    private System.Windows.Forms.ListBox FileList;
    private System.Windows.Forms.ListBox LogViewer;
  }
}