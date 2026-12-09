namespace TSM_Reflow.ProductionControl
{
	partial class PvLogSettingDialog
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PvLogSettingDialog));
      this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
      this.checkbox_ProductionControl_PVCycle_PVCycleUse = new System.Windows.Forms.CheckBox();
      this.label_ProductionControl_PVCycle_TimeUnit = new System.Windows.Forms.Label();
      this.buttonCancel = new System.Windows.Forms.Button();
      this.buttonOK = new System.Windows.Forms.Button();
      this.customPanel1 = new NamkangControls.CustomPanel();
      this.customPanel6 = new NamkangControls.CustomPanel();
      this.customPanel7 = new NamkangControls.CustomPanel();
      this.label_ProductionControl_PVCycle = new System.Windows.Forms.Label();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
      this.customPanel1.SuspendLayout();
      this.customPanel6.SuspendLayout();
      this.customPanel7.SuspendLayout();
      this.SuspendLayout();
      // 
      // numericUpDown1
      // 
      this.numericUpDown1.Location = new System.Drawing.Point(67, 48);
      this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
      this.numericUpDown1.Name = "numericUpDown1";
      this.numericUpDown1.Size = new System.Drawing.Size(56, 21);
      this.numericUpDown1.TabIndex = 0;
      this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
      // 
      // checkbox_ProductionControl_PVCycle_PVCycleUse
      // 
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.ForeColor = System.Drawing.Color.SteelBlue;
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.Location = new System.Drawing.Point(189, 54);
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.Name = "checkbox_ProductionControl_PVCycle_PVCycleUse";
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.Size = new System.Drawing.Size(240, 15);
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.TabIndex = 2;
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.Text = "로그저장 사용";
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.UseVisualStyleBackColor = true;
      this.checkbox_ProductionControl_PVCycle_PVCycleUse.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
      // 
      // label_ProductionControl_PVCycle_TimeUnit
      // 
      this.label_ProductionControl_PVCycle_TimeUnit.AutoSize = true;
      this.label_ProductionControl_PVCycle_TimeUnit.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_ProductionControl_PVCycle_TimeUnit.ForeColor = System.Drawing.Color.SteelBlue;
      this.label_ProductionControl_PVCycle_TimeUnit.Location = new System.Drawing.Point(127, 56);
      this.label_ProductionControl_PVCycle_TimeUnit.Name = "label_ProductionControl_PVCycle_TimeUnit";
      this.label_ProductionControl_PVCycle_TimeUnit.Size = new System.Drawing.Size(27, 11);
      this.label_ProductionControl_PVCycle_TimeUnit.TabIndex = 1;
      this.label_ProductionControl_PVCycle_TimeUnit.Text = "Min";
      // 
      // buttonCancel
      // 
      this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.buttonCancel.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.buttonCancel.Location = new System.Drawing.Point(306, 105);
      this.buttonCancel.Name = "buttonCancel";
      this.buttonCancel.Size = new System.Drawing.Size(138, 31);
      this.buttonCancel.TabIndex = 12;
      this.buttonCancel.Text = "닫 기";
      this.buttonCancel.UseVisualStyleBackColor = true;
      this.buttonCancel.Click += new System.EventHandler(this.button8_Click);
      // 
      // buttonOK
      // 
      this.buttonOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.buttonOK.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.buttonOK.Location = new System.Drawing.Point(153, 105);
      this.buttonOK.Name = "buttonOK";
      this.buttonOK.Size = new System.Drawing.Size(138, 31);
      this.buttonOK.TabIndex = 11;
      this.buttonOK.Text = "적 용";
      this.buttonOK.UseVisualStyleBackColor = true;
      this.buttonOK.Click += new System.EventHandler(this.button9_Click);
      // 
      // customPanel1
      // 
      this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
      this.customPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
      this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      this.customPanel1.Controls.Add(this.customPanel6);
      this.customPanel1.Controls.Add(this.buttonCancel);
      this.customPanel1.Controls.Add(this.buttonOK);
      this.customPanel1.Curvature = 1;
      this.customPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.customPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
      this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel1.Location = new System.Drawing.Point(0, 0);
      this.customPanel1.Name = "customPanel1";
      this.customPanel1.Size = new System.Drawing.Size(459, 148);
      this.customPanel1.TabIndex = 13;
      this.customPanel1.UseLabel = false;
      // 
      // customPanel6
      // 
      this.customPanel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
      this.customPanel6.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.customPanel6.Controls.Add(this.checkbox_ProductionControl_PVCycle_PVCycleUse);
      this.customPanel6.Controls.Add(this.label_ProductionControl_PVCycle_TimeUnit);
      this.customPanel6.Controls.Add(this.customPanel7);
      this.customPanel6.Controls.Add(this.numericUpDown1);
      this.customPanel6.Curvature = 1;
      this.customPanel6.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel6.Location = new System.Drawing.Point(12, 12);
      this.customPanel6.Name = "customPanel6";
      this.customPanel6.Size = new System.Drawing.Size(432, 86);
      this.customPanel6.TabIndex = 11;
      this.customPanel6.UseLabel = false;
      // 
      // customPanel7
      // 
      this.customPanel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
      this.customPanel7.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
      this.customPanel7.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.customPanel7.Controls.Add(this.label_ProductionControl_PVCycle);
      this.customPanel7.Curvature = 1;
      this.customPanel7.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
      this.customPanel7.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel7.Location = new System.Drawing.Point(0, 0);
      this.customPanel7.Name = "customPanel7";
      this.customPanel7.Size = new System.Drawing.Size(432, 33);
      this.customPanel7.TabIndex = 6;
      this.customPanel7.UseLabel = false;
      // 
      // label_ProductionControl_PVCycle
      // 
      this.label_ProductionControl_PVCycle.AutoSize = true;
      this.label_ProductionControl_PVCycle.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_ProductionControl_PVCycle.ForeColor = System.Drawing.Color.Black;
      this.label_ProductionControl_PVCycle.Location = new System.Drawing.Point(15, 10);
      this.label_ProductionControl_PVCycle.Name = "label_ProductionControl_PVCycle";
      this.label_ProductionControl_PVCycle.Size = new System.Drawing.Size(82, 11);
      this.label_ProductionControl_PVCycle.TabIndex = 0;
      this.label_ProductionControl_PVCycle.Text = "PV 설정 주기";
      // 
      // PVCycleSettingDialog
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(459, 148);
      this.Controls.Add(this.customPanel1);
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "PVCycleSettingDialog";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "로그 저장 주기";
      this.Shown += new System.EventHandler(this.PVCycleSettingDialog_Shown);
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
      this.customPanel1.ResumeLayout(false);
      this.customPanel6.ResumeLayout(false);
      this.customPanel6.PerformLayout();
      this.customPanel7.ResumeLayout(false);
      this.customPanel7.PerformLayout();
      this.ResumeLayout(false);

		}

		#endregion

        private System.Windows.Forms.NumericUpDown numericUpDown1;
		private System.Windows.Forms.CheckBox checkbox_ProductionControl_PVCycle_PVCycleUse;
		private System.Windows.Forms.Label label_ProductionControl_PVCycle_TimeUnit;
		private System.Windows.Forms.Button buttonCancel;
		private System.Windows.Forms.Button buttonOK;
        private NamkangControls.CustomPanel customPanel1;
        private NamkangControls.CustomPanel customPanel6;
        private NamkangControls.CustomPanel customPanel7;
        private System.Windows.Forms.Label label_ProductionControl_PVCycle;
	}
}