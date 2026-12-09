namespace MovingPsa.View
{
    partial class MovingPsaLogView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip MenuMain;
        private System.Windows.Forms.ToolStripMenuItem MenuFile;
        private System.Windows.Forms.ToolStripMenuItem MenuOpen;
        private System.Windows.Forms.ToolStripSeparator MenuSeparator;
        private System.Windows.Forms.ToolStripMenuItem MenuExit;
        private System.Windows.Forms.ListView ViewLogs;
        private System.Windows.Forms.Button BtnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.MenuMain = new System.Windows.Forms.MenuStrip();
            this.MenuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.MenuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.ViewLogs = new System.Windows.Forms.ListView();
            this.BtnClose = new System.Windows.Forms.Button();
            this.MenuMain.SuspendLayout();
            this.SuspendLayout();
            //
            // MenuMain
            //
            this.MenuMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuFile});
            this.MenuMain.Location = new System.Drawing.Point(0, 0);
            this.MenuMain.Name = "MenuMain";
            this.MenuMain.Size = new System.Drawing.Size(980, 24);
            this.MenuMain.TabIndex = 0;
            //
            // MenuFile
            //
            this.MenuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuOpen,
            this.MenuSeparator,
            this.MenuExit});
            this.MenuFile.Name = "MenuFile";
            this.MenuFile.Size = new System.Drawing.Size(57, 20);
            this.MenuFile.Text = "File(&F)";
            //
            // MenuOpen
            //
            this.MenuOpen.Name = "MenuOpen";
            this.MenuOpen.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.MenuOpen.Size = new System.Drawing.Size(158, 22);
            this.MenuOpen.Text = "Open...(&O)";
            this.MenuOpen.Click += new System.EventHandler(this.MenuOpen_Click);
            //
            // MenuSeparator
            //
            this.MenuSeparator.Name = "MenuSeparator";
            this.MenuSeparator.Size = new System.Drawing.Size(155, 6);
            //
            // MenuExit
            //
            this.MenuExit.Name = "MenuExit";
            this.MenuExit.ShortcutKeys = System.Windows.Forms.Keys.F12;
            this.MenuExit.Size = new System.Drawing.Size(158, 22);
            this.MenuExit.Text = "Close(&C)";
            this.MenuExit.Click += new System.EventHandler(this.MenuExit_Click);
            //
            // ViewLogs
            //
            this.ViewLogs.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ViewLogs.FullRowSelect = true;
            this.ViewLogs.GridLines = true;
            this.ViewLogs.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.ViewLogs.HideSelection = false;
            this.ViewLogs.Location = new System.Drawing.Point(12, 32);
            this.ViewLogs.Name = "ViewLogs";
            this.ViewLogs.Size = new System.Drawing.Size(956, 422);
            this.ViewLogs.TabIndex = 1;
            this.ViewLogs.UseCompatibleStateImageBehavior = false;
            this.ViewLogs.View = System.Windows.Forms.View.Details;
            this.ViewLogs.VirtualMode = true;
            this.ViewLogs.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(this.ViewLogs_RetrieveVirtualItem);
            // 
            // BtnClose
            // 
            this.BtnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnClose.Location = new System.Drawing.Point(848, 466);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.Size = new System.Drawing.Size(120, 32);
            this.BtnClose.TabIndex = 2;
            this.BtnClose.Text = "Close";
            this.BtnClose.UseVisualStyleBackColor = true;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // MovingPsaLogView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 510);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.ViewLogs);
            this.Controls.Add(this.MenuMain);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.MainMenuStrip = this.MenuMain;
            this.MinimizeBox = false;
            this.Name = "MovingPsaLogView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "(M)PSA Log";
            this.MenuMain.ResumeLayout(false);
            this.MenuMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
