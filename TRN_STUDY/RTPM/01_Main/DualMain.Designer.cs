namespace RTPM {
  partial class DualMain {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DualMain));
            this.krbTabControl2 = new NamkangControls.KRBTabControl();
            this.tabPage1 = new NamkangControls.TabPageEx();
            this.tabPage2 = new NamkangControls.TabPageEx();
            this.tabPageEx5 = new NamkangControls.TabPageEx();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.splitContainer4 = new System.Windows.Forms.SplitContainer();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.splitContainer5 = new System.Windows.Forms.SplitContainer();
            this.krbTabControl2.SuspendLayout();
            this.tabPageEx5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).BeginInit();
            this.splitContainer4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).BeginInit();
            this.splitContainer5.SuspendLayout();
            this.SuspendLayout();
            // 
            // krbTabControl2
            // 
            this.krbTabControl2.AllowDrop = true;
            this.krbTabControl2.BackgroundHatcher.HatchType = System.Drawing.Drawing2D.HatchStyle.DashedVertical;
            this.krbTabControl2.BackgroundImage = global::RTPM.Properties.Resources.TabHeader;
            this.krbTabControl2.Controls.Add(this.tabPage1);
            this.krbTabControl2.Controls.Add(this.tabPage2);
            this.krbTabControl2.Controls.Add(this.tabPageEx5);
            this.krbTabControl2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.krbTabControl2.HeaderStyle = NamkangControls.KRBTabControl.TabHeaderStyle.Texture;
            this.krbTabControl2.IsCaptionVisible = false;
            this.krbTabControl2.IsDrawTabSeparator = true;
            this.krbTabControl2.ItemSize = new System.Drawing.Size(300, 40);
            this.krbTabControl2.Location = new System.Drawing.Point(0, 0);
            this.krbTabControl2.Name = "krbTabControl2";
            this.krbTabControl2.SelectedIndex = 0;
            this.krbTabControl2.Size = new System.Drawing.Size(1008, 730);
            this.krbTabControl2.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.krbTabControl2.TabGradient.ColorEnd = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(165)))), ((int)(((byte)(177)))));
            this.krbTabControl2.TabGradient.ColorStart = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(90)))), ((int)(((byte)(121)))));
            this.krbTabControl2.TabGradient.GradientStyle = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.krbTabControl2.TabGradient.SelectedTabFontStyle = System.Drawing.FontStyle.Bold;
            this.krbTabControl2.TabGradient.TabPageSelectedTextColor = System.Drawing.Color.White;
            this.krbTabControl2.TabGradient.TabPageTextColor = System.Drawing.Color.DimGray;
            this.krbTabControl2.TabIndex = 0;
            this.krbTabControl2.TabStyles = NamkangControls.KRBTabControl.TabStyle.OfficeXP;
            this.krbTabControl2.UpDownStyle = NamkangControls.KRBTabControl.UpDown32Style.Default;
            this.krbTabControl2.UseTabScroll = false;
            this.krbTabControl2.Selected += new System.Windows.Forms.TabControlEventHandler(this.krbTabControl2_Selected);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(197)))), ((int)(((byte)(201)))));
            this.tabPage1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage1.Location = new System.Drawing.Point(1, 46);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(1006, 683);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Front";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(197)))), ((int)(((byte)(201)))));
            this.tabPage2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabPage2.Location = new System.Drawing.Point(1, 46);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(0);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(1006, 683);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Rear";
            // 
            // tabPageEx5
            // 
            this.tabPageEx5.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tabPageEx5.Controls.Add(this.splitContainer1);
            this.tabPageEx5.Font = new System.Drawing.Font("굴림", 9F);
            this.tabPageEx5.Location = new System.Drawing.Point(1, 46);
            this.tabPageEx5.Name = "tabPageEx5";
            this.tabPageEx5.Size = new System.Drawing.Size(1006, 683);
            this.tabPageEx5.TabIndex = 2;
            this.tabPageEx5.Text = "Front Rear";
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.Transparent;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer1.Size = new System.Drawing.Size(1006, 683);
            this.splitContainer1.SplitterDistance = 335;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.splitContainer4);
            this.splitContainer2.Size = new System.Drawing.Size(1006, 335);
            this.splitContainer2.SplitterDistance = 782;
            this.splitContainer2.TabIndex = 0;
            // 
            // splitContainer4
            // 
            this.splitContainer4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer4.Location = new System.Drawing.Point(0, 0);
            this.splitContainer4.Name = "splitContainer4";
            this.splitContainer4.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer4.Size = new System.Drawing.Size(782, 335);
            this.splitContainer4.SplitterDistance = 222;
            this.splitContainer4.TabIndex = 0;
            // 
            // splitContainer3
            // 
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            // 
            // splitContainer3.Panel1
            // 
            this.splitContainer3.Panel1.Controls.Add(this.splitContainer5);
            this.splitContainer3.Size = new System.Drawing.Size(1006, 344);
            this.splitContainer3.SplitterDistance = 782;
            this.splitContainer3.TabIndex = 1;
            // 
            // splitContainer5
            // 
            this.splitContainer5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer5.Location = new System.Drawing.Point(0, 0);
            this.splitContainer5.Name = "splitContainer5";
            this.splitContainer5.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer5.Size = new System.Drawing.Size(782, 344);
            this.splitContainer5.SplitterDistance = 227;
            this.splitContainer5.TabIndex = 1;
            // 
            // DualMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(197)))), ((int)(((byte)(201)))));
            this.ClientSize = new System.Drawing.Size(1008, 730);
            this.Controls.Add(this.krbTabControl2);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1024, 768);
            this.Name = "DualMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "RTPM";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DualMain_FormClosing);
            this.Resize += new System.EventHandler(this.DualMain_Resize);
            this.krbTabControl2.ResumeLayout(false);
            this.tabPageEx5.ResumeLayout(false);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer4)).EndInit();
            this.splitContainer4.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer5)).EndInit();
            this.splitContainer5.ResumeLayout(false);
            this.ResumeLayout(false);

    }

    #endregion

    private NamkangControls.KRBTabControl krbTabControl2;
    private NamkangControls.TabPageEx tabPage1;
    private NamkangControls.TabPageEx tabPage2;
    private NamkangControls.TabPageEx tabPageEx5;
    private System.Windows.Forms.SplitContainer splitContainer1;
    private System.Windows.Forms.SplitContainer splitContainer2;
    private System.Windows.Forms.SplitContainer splitContainer3;
    private System.Windows.Forms.SplitContainer splitContainer4;
    private System.Windows.Forms.SplitContainer splitContainer5;



  }
}

