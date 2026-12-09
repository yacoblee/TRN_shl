namespace TSM_Reflow.Environment
{
	partial class OilLubricationForm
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
            DisposeAll();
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OilLubricationForm));
      this.customPanel1 = new NamkangControls.CustomPanel();
      this.buttonDefault = new System.Windows.Forms.Button();
      this.buttonCancel = new System.Windows.Forms.Button();
      this.buttonOK = new System.Windows.Forms.Button();
      this.customPanel6 = new NamkangControls.CustomPanel();
      this.uiChk_Lubri_Now = new System.Windows.Forms.CheckBox();
      this.uiTbx_LubriIntervalSV = new NamkangControls.NTextBox();
      this.label_Lubrication_LubricationLimitTime = new System.Windows.Forms.Label();
      this.customPanel7 = new NamkangControls.CustomPanel();
      this.label_Lubrication_Lubrication = new System.Windows.Forms.Label();
      this.customPanel1.SuspendLayout();
      this.customPanel6.SuspendLayout();
      this.customPanel7.SuspendLayout();
      this.SuspendLayout();
      // 
      // customPanel1
      // 
      this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
      this.customPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
      this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      this.customPanel1.Controls.Add(this.buttonDefault);
      this.customPanel1.Controls.Add(this.buttonCancel);
      this.customPanel1.Controls.Add(this.buttonOK);
      this.customPanel1.Controls.Add(this.customPanel6);
      this.customPanel1.Curvature = 1;
      this.customPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.customPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
      this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel1.Location = new System.Drawing.Point(0, 0);
      this.customPanel1.Name = "customPanel1";
      this.customPanel1.Size = new System.Drawing.Size(404, 185);
      this.customPanel1.TabIndex = 9;
      this.customPanel1.UseLabel = false;
      // 
      // buttonDefault
      // 
      this.buttonDefault.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
      this.buttonDefault.Location = new System.Drawing.Point(44, 145);
      this.buttonDefault.Name = "buttonDefault";
      this.buttonDefault.Size = new System.Drawing.Size(104, 30);
      this.buttonDefault.TabIndex = 12;
      this.buttonDefault.Text = "기본값";
      this.buttonDefault.UseVisualStyleBackColor = true;
      this.buttonDefault.Click += new System.EventHandler(this.uiBtn_SetDefault_Click);
      // 
      // buttonCancel
      // 
      this.buttonCancel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
      this.buttonCancel.Location = new System.Drawing.Point(256, 145);
      this.buttonCancel.Name = "buttonCancel";
      this.buttonCancel.Size = new System.Drawing.Size(104, 30);
      this.buttonCancel.TabIndex = 8;
      this.buttonCancel.Text = "취소";
      this.buttonCancel.UseVisualStyleBackColor = true;
      this.buttonCancel.Click += new System.EventHandler(this.uiBtn_CancelSetting_Click);
      // 
      // buttonOK
      // 
      this.buttonOK.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
      this.buttonOK.Location = new System.Drawing.Point(150, 145);
      this.buttonOK.Name = "buttonOK";
      this.buttonOK.Size = new System.Drawing.Size(104, 30);
      this.buttonOK.TabIndex = 7;
      this.buttonOK.Text = "적용";
      this.buttonOK.UseVisualStyleBackColor = true;
      this.buttonOK.Click += new System.EventHandler(this.uiBtn_ApplySetting_Click);
      // 
      // customPanel6
      // 
      this.customPanel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
      this.customPanel6.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.customPanel6.Controls.Add(this.uiChk_Lubri_Now);
      this.customPanel6.Controls.Add(this.uiTbx_LubriIntervalSV);
      this.customPanel6.Controls.Add(this.label_Lubrication_LubricationLimitTime);
      this.customPanel6.Controls.Add(this.customPanel7);
      this.customPanel6.Curvature = 1;
      this.customPanel6.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel6.Location = new System.Drawing.Point(12, 12);
      this.customPanel6.Name = "customPanel6";
      this.customPanel6.Size = new System.Drawing.Size(380, 125);
      this.customPanel6.TabIndex = 11;
      this.customPanel6.UseLabel = false;
      // 
      // checkbox_Lubrication_Now
      // 
      this.uiChk_Lubri_Now.AutoSize = true;
      this.uiChk_Lubri_Now.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.uiChk_Lubri_Now.ForeColor = System.Drawing.Color.SteelBlue;
      this.uiChk_Lubri_Now.Location = new System.Drawing.Point(24, 86);
      this.uiChk_Lubri_Now.Name = "checkbox_Lubrication_Now";
      this.uiChk_Lubri_Now.Size = new System.Drawing.Size(186, 17);
      this.uiChk_Lubri_Now.TabIndex = 0;
      this.uiChk_Lubri_Now.Text = "지금 오일을 주급 하시겠습니까?";
      this.uiChk_Lubri_Now.UseVisualStyleBackColor = true;
      // 
      // textKyuyusv
      // 
      this.uiTbx_LubriIntervalSV.BackColor = System.Drawing.Color.Pink;
      this.uiTbx_LubriIntervalSV.HasError = true;
      this.uiTbx_LubriIntervalSV.Location = new System.Drawing.Point(24, 49);
      this.uiTbx_LubriIntervalSV.Name = "textKyuyusv";
      this.uiTbx_LubriIntervalSV.SetDecimalPlace = 1;
      this.uiTbx_LubriIntervalSV.SetFloat = false;
      this.uiTbx_LubriIntervalSV.SetMax = 9999D;
      this.uiTbx_LubriIntervalSV.SetMin = 1D;
      this.uiTbx_LubriIntervalSV.SetMinus = false;
      this.uiTbx_LubriIntervalSV.Size = new System.Drawing.Size(110, 21);
      this.uiTbx_LubriIntervalSV.TabIndex = 2;
      this.uiTbx_LubriIntervalSV.KeyUp += new System.Windows.Forms.KeyEventHandler(this.uiTxt_LubriSetTime_KeyUp);
      // 
      // label_Lubrication_LubricationLimitTime
      // 
      this.label_Lubrication_LubricationLimitTime.AutoSize = true;
      this.label_Lubrication_LubricationLimitTime.Font = new System.Drawing.Font("맑은 고딕", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_Lubrication_LubricationLimitTime.ForeColor = System.Drawing.Color.SteelBlue;
      this.label_Lubrication_LubricationLimitTime.Location = new System.Drawing.Point(136, 55);
      this.label_Lubrication_LubricationLimitTime.Name = "label_Lubrication_LubricationLimitTime";
      this.label_Lubrication_LubricationLimitTime.Size = new System.Drawing.Size(141, 13);
      this.label_Lubrication_LubricationLimitTime.TabIndex = 1;
      this.label_Lubrication_LubricationLimitTime.Text = "시간(1시간 부터 9999시간)";
      // 
      // customPanel7
      // 
      this.customPanel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
      this.customPanel7.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
      this.customPanel7.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.customPanel7.Controls.Add(this.label_Lubrication_Lubrication);
      this.customPanel7.Curvature = 1;
      this.customPanel7.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
      this.customPanel7.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel7.Location = new System.Drawing.Point(0, 0);
      this.customPanel7.Name = "customPanel7";
      this.customPanel7.Size = new System.Drawing.Size(380, 33);
      this.customPanel7.TabIndex = 6;
      this.customPanel7.UseLabel = false;
      // 
      // label_Lubrication_Lubrication
      // 
      this.label_Lubrication_Lubrication.AutoSize = true;
      this.label_Lubrication_Lubrication.Font = new System.Drawing.Font("맑은 고딕", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_Lubrication_Lubrication.ForeColor = System.Drawing.Color.Black;
      this.label_Lubrication_Lubrication.Location = new System.Drawing.Point(11, 7);
      this.label_Lubrication_Lubrication.Name = "label_Lubrication_Lubrication";
      this.label_Lubrication_Lubrication.Size = new System.Drawing.Size(127, 17);
      this.label_Lubrication_Lubrication.TabIndex = 0;
      this.label_Lubrication_Lubrication.Text = "오일 주급 시간 설정";
      // 
      // LubricationDialog
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(404, 185);
      this.Controls.Add(this.customPanel1);
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "LubricationDialog";
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "오일 주급 시간 설정";
      this.Shown += new System.EventHandler(this.LubricationDialog_Shown);
      this.customPanel1.ResumeLayout(false);
      this.customPanel6.ResumeLayout(false);
      this.customPanel6.PerformLayout();
      this.customPanel7.ResumeLayout(false);
      this.customPanel7.PerformLayout();
      this.ResumeLayout(false);

		}

		#endregion

        private System.Windows.Forms.Label label_Lubrication_LubricationLimitTime;
		private System.Windows.Forms.CheckBox uiChk_Lubri_Now;
		private System.Windows.Forms.Button buttonCancel;
		private System.Windows.Forms.Button buttonOK;
        private NamkangControls.NTextBox uiTbx_LubriIntervalSV;
        private NamkangControls.CustomPanel customPanel1;
        private NamkangControls.CustomPanel customPanel6;
        private NamkangControls.CustomPanel customPanel7;
        private System.Windows.Forms.Label label_Lubrication_Lubrication;
        private System.Windows.Forms.Button buttonDefault;
	}
}