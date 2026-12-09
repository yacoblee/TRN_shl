namespace TSM_Reflow.YURA {
  partial class YuraLogViewer {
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YuraLogViewer));
      this.button1 = new System.Windows.Forms.Button();
      this.splitContainer1 = new System.Windows.Forms.SplitContainer();
      this.FileList = new System.Windows.Forms.ListBox();
      this.LogViewer = new System.Windows.Forms.ListBox();
      this.textBox1 = new System.Windows.Forms.TextBox();
      this.button2 = new System.Windows.Forms.Button();
      this.checkBox1 = new System.Windows.Forms.CheckBox();
      this.button3 = new System.Windows.Forms.Button();
      this.splitContainer1.Panel1.SuspendLayout();
      this.splitContainer1.Panel2.SuspendLayout();
      this.splitContainer1.SuspendLayout();
      this.SuspendLayout();
      // 
      // button1
      // 
      this.button1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.button1.Location = new System.Drawing.Point(336, 442);
      this.button1.Name = "button1";
      this.button1.Size = new System.Drawing.Size(81, 41);
      this.button1.TabIndex = 1;
      this.button1.Text = "ReLoad";
      this.button1.UseVisualStyleBackColor = true;
      this.button1.Visible = false;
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
      this.splitContainer1.SplitterDistance = 172;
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
      this.FileList.Size = new System.Drawing.Size(172, 424);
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
      this.LogViewer.Size = new System.Drawing.Size(553, 424);
      this.LogViewer.TabIndex = 0;
      // 
      // textBox1
      // 
      this.textBox1.Location = new System.Drawing.Point(12, 443);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new System.Drawing.Size(199, 21);
      this.textBox1.TabIndex = 3;
      this.textBox1.Visible = false;
      // 
      // button2
      // 
      this.button2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.button2.Location = new System.Drawing.Point(215, 443);
      this.button2.Name = "button2";
      this.button2.Size = new System.Drawing.Size(81, 21);
      this.button2.TabIndex = 4;
      this.button2.Text = "Send";
      this.button2.UseVisualStyleBackColor = true;
      this.button2.Visible = false;
      this.button2.Click += new System.EventHandler(this.SendButton_Click);
      // 
      // checkBox1
      // 
      this.checkBox1.AutoSize = true;
      this.checkBox1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.checkBox1.Location = new System.Drawing.Point(13, 466);
      this.checkBox1.Name = "checkBox1";
      this.checkBox1.Size = new System.Drawing.Size(55, 19);
      this.checkBox1.TabIndex = 5;
      this.checkBox1.Text = "Insert";
      this.checkBox1.UseVisualStyleBackColor = true;
      this.checkBox1.Visible = false;
      // 
      // button3
      // 
      this.button3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.button3.Location = new System.Drawing.Point(423, 443);
      this.button3.Name = "button3";
      this.button3.Size = new System.Drawing.Size(318, 41);
      this.button3.TabIndex = 6;
      this.button3.Text = "CLOSE";
      this.button3.UseVisualStyleBackColor = true;
      this.button3.Click += new System.EventHandler(this.CloseButton_Click);
      // 
      // YURALogDialog
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(753, 495);
      this.Controls.Add(this.button3);
      this.Controls.Add(this.checkBox1);
      this.Controls.Add(this.button2);
      this.Controls.Add(this.textBox1);
      this.Controls.Add(this.splitContainer1);
      this.Controls.Add(this.button1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.MaximizeBox = false;
      this.Name = "YURALogDialog";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "POP Log";
      this.Shown += new System.EventHandler(this.YURALogDialog_Shown);
      this.splitContainer1.Panel1.ResumeLayout(false);
      this.splitContainer1.Panel2.ResumeLayout(false);
      this.splitContainer1.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.SplitContainer splitContainer1;
    private System.Windows.Forms.ListBox FileList;
    private System.Windows.Forms.ListBox LogViewer;
    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.CheckBox checkBox1;
    private System.Windows.Forms.Button button3;
  }
}