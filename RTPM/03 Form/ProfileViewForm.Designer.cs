namespace RTPM.ViewProfile {
  partial class ProfileViewForm {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProfileViewForm));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lstProfileFiles = new System.Windows.Forms.ListBox();
            this.btnRefreshList = new System.Windows.Forms.Button();
            this.btnBrowser = new System.Windows.Forms.Button();
            this.labelDirectory = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.lstProfileFiles);
            this.splitContainer1.Panel2.Controls.Add(this.btnRefreshList);
            this.splitContainer1.Panel2.Controls.Add(this.btnBrowser);
            this.splitContainer1.Panel2.Controls.Add(this.labelDirectory);
            this.splitContainer1.Size = new System.Drawing.Size(1008, 730);
            this.splitContainer1.SplitterDistance = 803;
            this.splitContainer1.TabIndex = 0;
            // 
            // lstProfileFiles
            // 
            this.lstProfileFiles.AllowDrop = true;
            this.lstProfileFiles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstProfileFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstProfileFiles.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lstProfileFiles.ItemHeight = 15;
            this.lstProfileFiles.Location = new System.Drawing.Point(0, 60);
            this.lstProfileFiles.Name = "lstProfileFiles";
            this.lstProfileFiles.Size = new System.Drawing.Size(201, 670);
            this.lstProfileFiles.TabIndex = 1;
            this.lstProfileFiles.SelectedIndexChanged += new System.EventHandler(this.lstProfileFiles_SelectedIndexChanged);
            this.lstProfileFiles.DragDrop += new System.Windows.Forms.DragEventHandler(this.lstProfileFiles_DragDrop);
            this.lstProfileFiles.DragEnter += new System.Windows.Forms.DragEventHandler(this.lstProfileFiles_DragEnter);
            // 
            // btnRefreshList
            // 
            this.btnRefreshList.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRefreshList.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnRefreshList.Location = new System.Drawing.Point(0, 39);
            this.btnRefreshList.Name = "btnRefreshList";
            this.btnRefreshList.Size = new System.Drawing.Size(201, 21);
            this.btnRefreshList.TabIndex = 2;
            this.btnRefreshList.Text = "Refresh LIST";
            this.btnRefreshList.UseVisualStyleBackColor = true;
            this.btnRefreshList.Click += new System.EventHandler(this.btnRefreshList_Click);
            // 
            // btnBrowser
            // 
            this.btnBrowser.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnBrowser.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnBrowser.Location = new System.Drawing.Point(0, 18);
            this.btnBrowser.Name = "btnBrowser";
            this.btnBrowser.Size = new System.Drawing.Size(201, 21);
            this.btnBrowser.TabIndex = 3;
            this.btnBrowser.Text = "Browser";
            this.btnBrowser.UseVisualStyleBackColor = true;
            this.btnBrowser.Click += new System.EventHandler(this.btnBrowser_Click);
            // 
            // labelDirectory
            // 
            this.labelDirectory.Dock = System.Windows.Forms.DockStyle.Top;
            this.labelDirectory.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.labelDirectory.Location = new System.Drawing.Point(0, 0);
            this.labelDirectory.Name = "labelDirectory";
            this.labelDirectory.Size = new System.Drawing.Size(201, 18);
            this.labelDirectory.TabIndex = 4;
            this.labelDirectory.Text = "--------------------";
            this.labelDirectory.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ProfileViewer
            // 
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1008, 730);
            this.Controls.Add(this.splitContainer1);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ProfileViewer";
            this.Text = "ProfileViewer";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ProfileViewer_FormClosing);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.lstProfileFiles_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.lstProfileFiles_DragEnter);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.SplitContainer splitContainer1;
    private System.Windows.Forms.ListBox lstProfileFiles;
    private System.Windows.Forms.Button btnRefreshList;
    private System.Windows.Forms.Button btnBrowser;
    private System.Windows.Forms.Label labelDirectory;
  }
}