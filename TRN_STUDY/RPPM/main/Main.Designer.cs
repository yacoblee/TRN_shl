namespace RPPM {
  partial class Main {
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
      this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
      this.panel2 = new System.Windows.Forms.Panel();
      this.krbTabControl1 = new NamkangControls.KRBTabControl();
      this.tabPageEx1 = new NamkangControls.TabPageEx();
      this.tabPageEx4 = new NamkangControls.TabPageEx();
      this.tabPageEx6 = new NamkangControls.TabPageEx();
      this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
      this.panel4 = new System.Windows.Forms.Panel();
      this.panel1 = new System.Windows.Forms.Panel();
      this.label2 = new System.Windows.Forms.Label();
      this.panel3 = new System.Windows.Forms.Panel();
      this.label1 = new System.Windows.Forms.Label();
      this.tabPageEx2 = new NamkangControls.TabPageEx();
      this.tableLayoutPanel1.SuspendLayout();
      this.panel2.SuspendLayout();
      this.krbTabControl1.SuspendLayout();
      this.tableLayoutPanel2.SuspendLayout();
      this.panel1.SuspendLayout();
      this.SuspendLayout();
      // 
      // tableLayoutPanel1
      // 
      this.tableLayoutPanel1.ColumnCount = 1;
      this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.tableLayoutPanel1.Controls.Add(this.panel2, 0, 1);
      this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
      this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
      this.tableLayoutPanel1.Name = "tableLayoutPanel1";
      this.tableLayoutPanel1.RowCount = 2;
      this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
      this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.tableLayoutPanel1.Size = new System.Drawing.Size(1008, 730);
      this.tableLayoutPanel1.TabIndex = 0;
      // 
      // panel2
      // 
      this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.panel2.Controls.Add(this.krbTabControl1);
      this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
      this.panel2.Location = new System.Drawing.Point(3, 83);
      this.panel2.Name = "panel2";
      this.panel2.Size = new System.Drawing.Size(1002, 644);
      this.panel2.TabIndex = 1;
      // 
      // krbTabControl1
      // 
      this.krbTabControl1.Alignment = System.Windows.Forms.TabAlignment.Bottom;
      this.krbTabControl1.Alignments = NamkangControls.KRBTabControl.TabAlignments.Bottom;
      this.krbTabControl1.AllowDrop = true;
      this.krbTabControl1.BackgroundHatcher.HatchType = System.Drawing.Drawing2D.HatchStyle.DashedVertical;
      this.krbTabControl1.BackgroundImage = global::RPPM.Properties.Resources.TabHeader;
      this.krbTabControl1.Controls.Add(this.tabPageEx1);
      this.krbTabControl1.Controls.Add(this.tabPageEx2);
      this.krbTabControl1.Controls.Add(this.tabPageEx4);
      this.krbTabControl1.Controls.Add(this.tabPageEx6);
      this.krbTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.krbTabControl1.HeaderStyle = NamkangControls.KRBTabControl.TabHeaderStyle.Texture;
      this.krbTabControl1.IsCaptionVisible = false;
      this.krbTabControl1.IsDrawTabSeparator = true;
      this.krbTabControl1.ItemSize = new System.Drawing.Size(166, 70);
      this.krbTabControl1.Location = new System.Drawing.Point(0, 0);
      this.krbTabControl1.Name = "krbTabControl1";
      this.krbTabControl1.SelectedIndex = 0;
      this.krbTabControl1.Size = new System.Drawing.Size(1000, 642);
      this.krbTabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
      this.krbTabControl1.TabGradient.ColorEnd = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(165)))), ((int)(((byte)(177)))));
      this.krbTabControl1.TabGradient.ColorStart = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(90)))), ((int)(((byte)(121)))));
      this.krbTabControl1.TabGradient.GradientStyle = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
      this.krbTabControl1.TabGradient.SelectedTabFontStyle = System.Drawing.FontStyle.Bold;
      this.krbTabControl1.TabGradient.TabPageSelectedTextColor = System.Drawing.Color.White;
      this.krbTabControl1.TabGradient.TabPageTextColor = System.Drawing.Color.DimGray;
      this.krbTabControl1.TabIndex = 0;
      this.krbTabControl1.TabStyles = NamkangControls.KRBTabControl.TabStyle.OfficeXP;
      this.krbTabControl1.UpDownStyle = NamkangControls.KRBTabControl.UpDown32Style.Default;
      this.krbTabControl1.UseTabScroll = false;
      this.krbTabControl1.SelectedIndexChanging += new System.EventHandler<NamkangControls.KRBTabControl.SelectedIndexChangingEventArgs>(this.MainTabControl_SelectedIndexChanging);
      this.krbTabControl1.Selected += new System.Windows.Forms.TabControlEventHandler(this.MainTabControl_Selected);
      this.krbTabControl1.Deselected += new System.Windows.Forms.TabControlEventHandler(this.MainTabControl_Deselected);
      // 
      // tabPageEx1
      // 
      this.tabPageEx1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(197)))), ((int)(((byte)(201)))));
      this.tabPageEx1.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.tabPageEx1.Location = new System.Drawing.Point(1, 1);
      this.tabPageEx1.Margin = new System.Windows.Forms.Padding(0);
      this.tabPageEx1.Name = "tabPageEx1";
      this.tabPageEx1.Size = new System.Drawing.Size(998, 565);
      this.tabPageEx1.TabIndex = 0;
      this.tabPageEx1.Text = "SETTING";
      // 
      // tabPageEx4
      // 
      this.tabPageEx4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(197)))), ((int)(((byte)(201)))));
      this.tabPageEx4.Font = new System.Drawing.Font("Gulim", 9F);
      this.tabPageEx4.Location = new System.Drawing.Point(1, 1);
      this.tabPageEx4.Name = "tabPageEx4";
      this.tabPageEx4.Size = new System.Drawing.Size(998, 565);
      this.tabPageEx4.TabIndex = 3;
      this.tabPageEx4.Text = "RUN PROFILE";
      // 
      // tabPageEx6
      // 
      this.tabPageEx6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(197)))), ((int)(((byte)(201)))));
      this.tabPageEx6.Font = new System.Drawing.Font("Arial", 10F);
      this.tabPageEx6.Location = new System.Drawing.Point(1, 1);
      this.tabPageEx6.Name = "tabPageEx6";
      this.tabPageEx6.Size = new System.Drawing.Size(998, 565);
      this.tabPageEx6.TabIndex = 5;
      this.tabPageEx6.Text = "EXIT";
      // 
      // tableLayoutPanel2
      // 
      this.tableLayoutPanel2.ColumnCount = 3;
      this.tableLayoutPanel1.SetColumnSpan(this.tableLayoutPanel2, 2);
      this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 390F));
      this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 148F));
      this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.tableLayoutPanel2.Controls.Add(this.panel4, 2, 0);
      this.tableLayoutPanel2.Controls.Add(this.panel1, 0, 0);
      this.tableLayoutPanel2.Controls.Add(this.panel3, 1, 0);
      this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
      this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 3);
      this.tableLayoutPanel2.Name = "tableLayoutPanel2";
      this.tableLayoutPanel2.RowCount = 1;
      this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
      this.tableLayoutPanel2.Size = new System.Drawing.Size(1002, 74);
      this.tableLayoutPanel2.TabIndex = 2;
      // 
      // panel4
      // 
      this.panel4.BackColor = System.Drawing.SystemColors.Control;
      this.panel4.BackgroundImage = global::RPPM.Properties.Resources.Header_Controls;
      this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
      this.panel4.Location = new System.Drawing.Point(538, 0);
      this.panel4.Margin = new System.Windows.Forms.Padding(0);
      this.panel4.Name = "panel4";
      this.panel4.Size = new System.Drawing.Size(464, 74);
      this.panel4.TabIndex = 2;
      // 
      // panel1
      // 
      this.panel1.BackgroundImage = global::RPPM.Properties.Resources.Header_Title;
      this.panel1.Controls.Add(this.label2);
      this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.panel1.Location = new System.Drawing.Point(0, 0);
      this.panel1.Margin = new System.Windows.Forms.Padding(0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new System.Drawing.Size(390, 74);
      this.panel1.TabIndex = 3;
      // 
      // label2
      // 
      this.label2.BackColor = System.Drawing.Color.Transparent;
      this.label2.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold);
      this.label2.ForeColor = System.Drawing.Color.White;
      this.label2.Location = new System.Drawing.Point(3, -2);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(355, 67);
      this.label2.TabIndex = 0;
      this.label2.Text = "Real-time PPM Profile Monitoring System";
      this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // panel3
      // 
      this.panel3.BackColor = System.Drawing.SystemColors.Control;
      this.panel3.BackgroundImage = global::RPPM.Properties.Resources.Header_Seperator;
      this.panel3.Location = new System.Drawing.Point(390, 0);
      this.panel3.Margin = new System.Windows.Forms.Padding(0);
      this.panel3.Name = "panel3";
      this.panel3.Size = new System.Drawing.Size(148, 74);
      this.panel3.TabIndex = 1;
      // 
      // label1
      // 
      this.label1.BackColor = System.Drawing.Color.Transparent;
      this.label1.Font = new System.Drawing.Font("Verdana", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label1.ForeColor = System.Drawing.Color.White;
      this.label1.Location = new System.Drawing.Point(24, 9);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(355, 52);
      this.label1.TabIndex = 0;
      this.label1.Text = "Real Time Profile Monitoring";
      this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // tabPageEx2
      // 
      this.tabPageEx2.BackColor = System.Drawing.Color.White;
      this.tabPageEx2.Font = new System.Drawing.Font("Arial", 10F);
      this.tabPageEx2.Location = new System.Drawing.Point(1, 1);
      this.tabPageEx2.Name = "tabPageEx2";
      this.tabPageEx2.Size = new System.Drawing.Size(998, 565);
      this.tabPageEx2.TabIndex = 6;
      this.tabPageEx2.Text = "VIEW PROFILE";
      // 
      // Main
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(197)))), ((int)(((byte)(201)))));
      this.ClientSize = new System.Drawing.Size(1008, 730);
      this.Controls.Add(this.tableLayoutPanel1);
      this.DoubleBuffered = true;
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.MinimumSize = new System.Drawing.Size(1024, 758);
      this.Name = "Main";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "RPPM";
      this.Resize += new System.EventHandler(this.Main_Resize);
      this.tableLayoutPanel1.ResumeLayout(false);
      this.panel2.ResumeLayout(false);
      this.krbTabControl1.ResumeLayout(false);
      this.tableLayoutPanel2.ResumeLayout(false);
      this.panel1.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    private System.Windows.Forms.Panel panel2;
    private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
    private System.Windows.Forms.Panel panel3;
    private System.Windows.Forms.Panel panel4;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.Label label2;
    private NamkangControls.KRBTabControl krbTabControl1;
    private NamkangControls.TabPageEx tabPageEx1;
    private NamkangControls.TabPageEx tabPageEx4;
    private NamkangControls.TabPageEx tabPageEx6;
    private NamkangControls.TabPageEx tabPageEx2;
  }
}

