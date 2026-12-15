namespace TSM_Reflow
{
    partial class AutoCleanForm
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
            this.customPanel = new NamkangControls.CustomPanel();
            this.BtnCancel = new System.Windows.Forms.Button();
            this.BtnApply = new System.Windows.Forms.Button();
            this.customPanel31 = new NamkangControls.CustomPanel();
            this.AcmGrpModeAfterCleaning = new System.Windows.Forms.GroupBox();
            this.AcmRdoChangeManualRunMode = new System.Windows.Forms.RadioButton();
            this.AcmRdoChangeAutoRunMode = new System.Windows.Forms.RadioButton();
            this.AcmRdoChangeAutoStopMode = new System.Windows.Forms.RadioButton();
            this.BtnAcmEditRecipe = new System.Windows.Forms.Button();
            this.TxtAcmUptime = new System.Windows.Forms.MaskedTextBox();
            this.AcmLblUptime = new System.Windows.Forms.Label();
            this.customPanel40 = new NamkangControls.CustomPanel();
            this.AcmLblOption = new System.Windows.Forms.Label();
            this.customPanel.SuspendLayout();
            this.customPanel31.SuspendLayout();
            this.AcmGrpModeAfterCleaning.SuspendLayout();
            this.customPanel40.SuspendLayout();
            this.SuspendLayout();
            // 
            // customPanel
            // 
            this.customPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel.Controls.Add(this.BtnCancel);
            this.customPanel.Controls.Add(this.BtnApply);
            this.customPanel.Controls.Add(this.customPanel31);
            this.customPanel.Curvature = 1;
            this.customPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel.Location = new System.Drawing.Point(0, 0);
            this.customPanel.Name = "customPanel";
            this.customPanel.Size = new System.Drawing.Size(513, 327);
            this.customPanel.TabIndex = 7;
            this.customPanel.UseLabel = false;
            // 
            // BtnCancel
            // 
            this.BtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancel.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnCancel.Location = new System.Drawing.Point(335, 252);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(139, 39);
            this.BtnCancel.TabIndex = 13;
            this.BtnCancel.Text = "취 소";
            this.BtnCancel.UseVisualStyleBackColor = true;
            // 
            // BtnApply
            // 
            this.BtnApply.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnApply.Location = new System.Drawing.Point(190, 252);
            this.BtnApply.Name = "BtnApply";
            this.BtnApply.Size = new System.Drawing.Size(139, 39);
            this.BtnApply.TabIndex = 12;
            this.BtnApply.Text = "적 용";
            this.BtnApply.UseVisualStyleBackColor = true;
            this.BtnApply.Click += new System.EventHandler(this.BtnAccept_Click);
            // 
            // customPanel31
            // 
            this.customPanel31.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel31.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel31.Controls.Add(this.AcmGrpModeAfterCleaning);
            this.customPanel31.Controls.Add(this.BtnAcmEditRecipe);
            this.customPanel31.Controls.Add(this.TxtAcmUptime);
            this.customPanel31.Controls.Add(this.AcmLblUptime);
            this.customPanel31.Controls.Add(this.customPanel40);
            this.customPanel31.Curvature = 1;
            this.customPanel31.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel31.Location = new System.Drawing.Point(42, 35);
            this.customPanel31.Name = "customPanel31";
            this.customPanel31.Size = new System.Drawing.Size(431, 211);
            this.customPanel31.TabIndex = 11;
            this.customPanel31.UseLabel = false;
            // 
            // AcmGrpModeAfterCleaning
            // 
            this.AcmGrpModeAfterCleaning.Controls.Add(this.AcmRdoChangeManualRunMode);
            this.AcmGrpModeAfterCleaning.Controls.Add(this.AcmRdoChangeAutoRunMode);
            this.AcmGrpModeAfterCleaning.Controls.Add(this.AcmRdoChangeAutoStopMode);
            this.AcmGrpModeAfterCleaning.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.AcmGrpModeAfterCleaning.ForeColor = System.Drawing.Color.SteelBlue;
            this.AcmGrpModeAfterCleaning.Location = new System.Drawing.Point(14, 90);
            this.AcmGrpModeAfterCleaning.Name = "AcmGrpModeAfterCleaning";
            this.AcmGrpModeAfterCleaning.Size = new System.Drawing.Size(401, 106);
            this.AcmGrpModeAfterCleaning.TabIndex = 19;
            this.AcmGrpModeAfterCleaning.TabStop = false;
            this.AcmGrpModeAfterCleaning.Text = "동작 시간 진행 뒤 작동";
            // 
            // AcmRdoChangeManualRunMode
            // 
            this.AcmRdoChangeManualRunMode.AutoSize = true;
            this.AcmRdoChangeManualRunMode.Location = new System.Drawing.Point(7, 73);
            this.AcmRdoChangeManualRunMode.Name = "AcmRdoChangeManualRunMode";
            this.AcmRdoChangeManualRunMode.Size = new System.Drawing.Size(146, 15);
            this.AcmRdoChangeManualRunMode.TabIndex = 2;
            this.AcmRdoChangeManualRunMode.TabStop = true;
            this.AcmRdoChangeManualRunMode.Text = "수동 운전 모드로 변경";
            this.AcmRdoChangeManualRunMode.UseVisualStyleBackColor = true;
            // 
            // AcmRdoChangeAutoRunMode
            // 
            this.AcmRdoChangeAutoRunMode.AutoSize = true;
            this.AcmRdoChangeAutoRunMode.Location = new System.Drawing.Point(7, 48);
            this.AcmRdoChangeAutoRunMode.Name = "AcmRdoChangeAutoRunMode";
            this.AcmRdoChangeAutoRunMode.Size = new System.Drawing.Size(146, 15);
            this.AcmRdoChangeAutoRunMode.TabIndex = 1;
            this.AcmRdoChangeAutoRunMode.TabStop = true;
            this.AcmRdoChangeAutoRunMode.Text = "자동 운전 모드로 변경";
            this.AcmRdoChangeAutoRunMode.UseVisualStyleBackColor = true;
            // 
            // AcmRdoChangeAutoStopMode
            // 
            this.AcmRdoChangeAutoStopMode.AutoSize = true;
            this.AcmRdoChangeAutoStopMode.Location = new System.Drawing.Point(7, 23);
            this.AcmRdoChangeAutoStopMode.Name = "AcmRdoChangeAutoStopMode";
            this.AcmRdoChangeAutoStopMode.Size = new System.Drawing.Size(146, 15);
            this.AcmRdoChangeAutoStopMode.TabIndex = 0;
            this.AcmRdoChangeAutoStopMode.TabStop = true;
            this.AcmRdoChangeAutoStopMode.Text = "자동 정지 모드로 변경";
            this.AcmRdoChangeAutoStopMode.UseVisualStyleBackColor = true;
            // 
            // BtnAcmEditRecipe
            // 
            this.BtnAcmEditRecipe.Location = new System.Drawing.Point(315, 61);
            this.BtnAcmEditRecipe.Name = "BtnAcmEditRecipe";
            this.BtnAcmEditRecipe.Size = new System.Drawing.Size(100, 23);
            this.BtnAcmEditRecipe.TabIndex = 18;
            this.BtnAcmEditRecipe.Text = "편집";
            this.BtnAcmEditRecipe.UseVisualStyleBackColor = true;
            this.BtnAcmEditRecipe.Click += new System.EventHandler(this.BtnAcmEditRecipe_Click);
            // 
            // TxtAcmUptime
            // 
            this.TxtAcmUptime.BackColor = System.Drawing.SystemColors.Window;
            this.TxtAcmUptime.Location = new System.Drawing.Point(315, 34);
            this.TxtAcmUptime.Mask = "99:99:99";
            this.TxtAcmUptime.Name = "TxtAcmUptime";
            this.TxtAcmUptime.ResetOnSpace = false;
            this.TxtAcmUptime.Size = new System.Drawing.Size(100, 21);
            this.TxtAcmUptime.TabIndex = 17;
            this.TxtAcmUptime.Text = "235959";
            this.TxtAcmUptime.ValidatingType = typeof(System.DateTime);
            // 
            // AcmLblUptime
            // 
            this.AcmLblUptime.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.AcmLblUptime.ForeColor = System.Drawing.Color.SteelBlue;
            this.AcmLblUptime.Location = new System.Drawing.Point(12, 32);
            this.AcmLblUptime.Margin = new System.Windows.Forms.Padding(3);
            this.AcmLblUptime.Name = "AcmLblUptime";
            this.AcmLblUptime.Size = new System.Drawing.Size(297, 23);
            this.AcmLblUptime.TabIndex = 16;
            this.AcmLblUptime.Text = "세척 가동 시간 (시:분:초)";
            this.AcmLblUptime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // customPanel40
            // 
            this.customPanel40.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel40.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel40.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel40.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel40.Controls.Add(this.AcmLblOption);
            this.customPanel40.Curvature = 1;
            this.customPanel40.Dock = System.Windows.Forms.DockStyle.Top;
            this.customPanel40.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel40.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel40.Location = new System.Drawing.Point(0, 0);
            this.customPanel40.Name = "customPanel40";
            this.customPanel40.Size = new System.Drawing.Size(431, 28);
            this.customPanel40.TabIndex = 0;
            this.customPanel40.UseLabel = false;
            // 
            // AcmLblOption
            // 
            this.AcmLblOption.AutoSize = true;
            this.AcmLblOption.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.AcmLblOption.Location = new System.Drawing.Point(12, 9);
            this.AcmLblOption.Name = "AcmLblOption";
            this.AcmLblOption.Size = new System.Drawing.Size(29, 11);
            this.AcmLblOption.TabIndex = 0;
            this.AcmLblOption.Text = "설정";
            // 
            // AutoCleanSettingsDialog
            // 
            this.AcceptButton = this.BtnApply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.BtnCancel;
            this.ClientSize = new System.Drawing.Size(513, 327);
            this.Controls.Add(this.customPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AutoCleanSettingsDialog";
            this.Text = "Auto Clean Settings";
            this.customPanel.ResumeLayout(false);
            this.customPanel31.ResumeLayout(false);
            this.customPanel31.PerformLayout();
            this.AcmGrpModeAfterCleaning.ResumeLayout(false);
            this.AcmGrpModeAfterCleaning.PerformLayout();
            this.customPanel40.ResumeLayout(false);
            this.customPanel40.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private NamkangControls.CustomPanel customPanel;
        private NamkangControls.CustomPanel customPanel31;
        private System.Windows.Forms.GroupBox AcmGrpModeAfterCleaning;
        private System.Windows.Forms.RadioButton AcmRdoChangeManualRunMode;
        private System.Windows.Forms.RadioButton AcmRdoChangeAutoRunMode;
        private System.Windows.Forms.RadioButton AcmRdoChangeAutoStopMode;
        private System.Windows.Forms.Button BtnAcmEditRecipe;
        private System.Windows.Forms.MaskedTextBox TxtAcmUptime;
        private System.Windows.Forms.Label AcmLblUptime;
        private NamkangControls.CustomPanel customPanel40;
        private System.Windows.Forms.Label AcmLblOption;
        private System.Windows.Forms.Button BtnCancel;
        private System.Windows.Forms.Button BtnApply;
    }
}