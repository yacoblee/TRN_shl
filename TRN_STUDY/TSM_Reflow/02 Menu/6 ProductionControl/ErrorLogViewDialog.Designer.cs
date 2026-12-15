namespace TSM_Reflow.ProductionControl
{
    partial class AlarmLogViewer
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
          System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlarmLogViewer));
          this.menuStrip1 = new System.Windows.Forms.MenuStrip();
          this.fileToolStripMenuItem_ErrorLogView = new System.Windows.Forms.ToolStripMenuItem();
          this.openToolStripMenuItem_ErrorLogView = new System.Windows.Forms.ToolStripMenuItem();
          this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
          this.exitToolStripMenuItem_ErrorLogView = new System.Windows.Forms.ToolStripMenuItem();
          this.listView1 = new System.Windows.Forms.ListView();
          this.columnHeader_ErrorLogView_Date = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
          this.columnHeader_ErrorLogView_Message = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
          this.columnHeader_ErrorLogView_Status = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
          this.columnHeader_ErrorLogView_Filename = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
          this.buttonCancel = new System.Windows.Forms.Button();
          this.button1 = new System.Windows.Forms.Button();
          this.menuStrip1.SuspendLayout();
          this.SuspendLayout();
          // 
          // menuStrip1
          // 
          this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem_ErrorLogView});
          this.menuStrip1.Location = new System.Drawing.Point(0, 0);
          this.menuStrip1.Name = "menuStrip1";
          this.menuStrip1.Size = new System.Drawing.Size(779, 24);
          this.menuStrip1.TabIndex = 0;
          this.menuStrip1.Text = "menuStrip1";
          // 
          // fileToolStripMenuItem_ErrorLogView
          // 
          this.fileToolStripMenuItem_ErrorLogView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem_ErrorLogView,
            this.toolStripSeparator1,
            this.exitToolStripMenuItem_ErrorLogView});
          this.fileToolStripMenuItem_ErrorLogView.Name = "fileToolStripMenuItem_ErrorLogView";
          this.fileToolStripMenuItem_ErrorLogView.Size = new System.Drawing.Size(57, 20);
          this.fileToolStripMenuItem_ErrorLogView.Text = "파일(&F)";
          // 
          // openToolStripMenuItem_ErrorLogView
          // 
          this.openToolStripMenuItem_ErrorLogView.Name = "openToolStripMenuItem_ErrorLogView";
          this.openToolStripMenuItem_ErrorLogView.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
          this.openToolStripMenuItem_ErrorLogView.Size = new System.Drawing.Size(158, 22);
          this.openToolStripMenuItem_ErrorLogView.Text = "열기(&O)";
          this.openToolStripMenuItem_ErrorLogView.Click += new System.EventHandler(this.openToolStripMenuItem_Click);
          // 
          // toolStripSeparator1
          // 
          this.toolStripSeparator1.Name = "toolStripSeparator1";
          this.toolStripSeparator1.Size = new System.Drawing.Size(155, 6);
          // 
          // exitToolStripMenuItem_ErrorLogView
          // 
          this.exitToolStripMenuItem_ErrorLogView.Name = "exitToolStripMenuItem_ErrorLogView";
          this.exitToolStripMenuItem_ErrorLogView.ShortcutKeys = System.Windows.Forms.Keys.F12;
          this.exitToolStripMenuItem_ErrorLogView.Size = new System.Drawing.Size(158, 22);
          this.exitToolStripMenuItem_ErrorLogView.Text = "취소(&C)";
          this.exitToolStripMenuItem_ErrorLogView.Click += new System.EventHandler(this.exitToolStripMenuItem_Click);
          // 
          // listView1
          // 
          this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                      | System.Windows.Forms.AnchorStyles.Left)
                      | System.Windows.Forms.AnchorStyles.Right)));
          this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader_ErrorLogView_Date,
            this.columnHeader_ErrorLogView_Message,
            this.columnHeader_ErrorLogView_Status,
            this.columnHeader_ErrorLogView_Filename});
          this.listView1.FullRowSelect = true;
          this.listView1.GridLines = true;
          this.listView1.Location = new System.Drawing.Point(12, 28);
          this.listView1.Name = "listView1";
          this.listView1.Size = new System.Drawing.Size(755, 313);
          this.listView1.TabIndex = 1;
          this.listView1.UseCompatibleStateImageBehavior = false;
          this.listView1.View = System.Windows.Forms.View.Details;
          // 
          // columnHeader_ErrorLogView_Date
          // 
          this.columnHeader_ErrorLogView_Date.Name = "columnHeader_ErrorLogView_Date";
          this.columnHeader_ErrorLogView_Date.Text = "날짜";
          this.columnHeader_ErrorLogView_Date.Width = 160;
          // 
          // columnHeader_ErrorLogView_Message
          // 
          this.columnHeader_ErrorLogView_Message.Name = "columnHeader_ErrorLogView_Message";
          this.columnHeader_ErrorLogView_Message.Text = "메시지";
          this.columnHeader_ErrorLogView_Message.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
          this.columnHeader_ErrorLogView_Message.Width = 200;
          // 
          // columnHeader_ErrorLogView_Status
          // 
          this.columnHeader_ErrorLogView_Status.Name = "columnHeader_ErrorLogView_Status";
          this.columnHeader_ErrorLogView_Status.Text = "에러상태";
          this.columnHeader_ErrorLogView_Status.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
          // 
          // columnHeader_ErrorLogView_Filename
          // 
          this.columnHeader_ErrorLogView_Filename.Name = "columnHeader_ErrorLogView_Filename";
          this.columnHeader_ErrorLogView_Filename.Text = "파일 이름";
          this.columnHeader_ErrorLogView_Filename.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
          this.columnHeader_ErrorLogView_Filename.Width = 300;
          // 
          // buttonCancel
          // 
          this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
          this.buttonCancel.Font = new System.Drawing.Font("Gulim", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.buttonCancel.Location = new System.Drawing.Point(616, 345);
          this.buttonCancel.Name = "buttonCancel";
          this.buttonCancel.Size = new System.Drawing.Size(151, 30);
          this.buttonCancel.TabIndex = 2;
          this.buttonCancel.Text = "닫기";
          this.buttonCancel.UseVisualStyleBackColor = true;
          this.buttonCancel.Click += new System.EventHandler(this.button1_Click);
          // 
          // button1
          // 
          this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
          this.button1.Font = new System.Drawing.Font("Gulim", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.button1.Location = new System.Drawing.Point(459, 345);
          this.button1.Name = "button1";
          this.button1.Size = new System.Drawing.Size(151, 30);
          this.button1.TabIndex = 4;
          this.button1.Text = "Reset";
          this.button1.UseVisualStyleBackColor = true;
          this.button1.Click += new System.EventHandler(this.button1_Click_1);
          // 
          // ErrorLogViewDialog
          // 
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
          this.ClientSize = new System.Drawing.Size(779, 380);
          this.Controls.Add(this.button1);
          this.Controls.Add(this.buttonCancel);
          this.Controls.Add(this.listView1);
          this.Controls.Add(this.menuStrip1);
          this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
          this.MainMenuStrip = this.menuStrip1;
          this.MinimizeBox = false;
          this.Name = "ErrorLogViewDialog";
          this.ShowInTaskbar = false;
          this.Text = "현재값 보고서";
          this.Shown += new System.EventHandler(this.ErrorLogViewDialog_Shown);
          this.menuStrip1.ResumeLayout(false);
          this.menuStrip1.PerformLayout();
          this.ResumeLayout(false);
          this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem_ErrorLogView;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem_ErrorLogView;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem_ErrorLogView;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.ColumnHeader columnHeader_ErrorLogView_Date;
        private System.Windows.Forms.ColumnHeader columnHeader_ErrorLogView_Message;
        private System.Windows.Forms.ColumnHeader columnHeader_ErrorLogView_Status;
        private System.Windows.Forms.ColumnHeader columnHeader_ErrorLogView_Filename;
        private System.Windows.Forms.Button button1;
    }
}