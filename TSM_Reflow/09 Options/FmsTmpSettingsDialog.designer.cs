namespace TSM_Reflow
{
    partial class FMSTempreatureSettingDialog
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
            this.customPanel10 = new NamkangControls.CustomPanel();
            this.customPanel11 = new NamkangControls.CustomPanel();
            this.LblSensorCount = new System.Windows.Forms.Label();
            this.TxtSensorCount = new System.Windows.Forms.NumericUpDown();
            this.GrpUpperLimit = new System.Windows.Forms.GroupBox();
            this.PnlUppers = new System.Windows.Forms.TableLayoutPanel();
            this.GrpLowerLimit = new System.Windows.Forms.GroupBox();
            this.PnlLowers = new System.Windows.Forms.TableLayoutPanel();
            this.customPanel12 = new NamkangControls.CustomPanel();
            this.LblFmsTemperatureUpLoAlarmSetting = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.BtnCancel = new System.Windows.Forms.Button();
            this.BtnOK = new System.Windows.Forms.Button();
            this.customPanel10.SuspendLayout();
            this.customPanel11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.TxtSensorCount)).BeginInit();
            this.GrpUpperLimit.SuspendLayout();
            this.GrpLowerLimit.SuspendLayout();
            this.customPanel12.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // customPanel10
            // 
            this.customPanel10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel10.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel10.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel10.Controls.Add(this.customPanel11);
            this.customPanel10.Curvature = 1;
            this.customPanel10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel10.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel10.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel10.Location = new System.Drawing.Point(3, 3);
            this.customPanel10.Name = "customPanel10";
            this.customPanel10.Size = new System.Drawing.Size(617, 369);
            this.customPanel10.TabIndex = 5;
            this.customPanel10.UseLabel = false;
            // 
            // customPanel11
            // 
            this.customPanel11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel11.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel11.Controls.Add(this.LblSensorCount);
            this.customPanel11.Controls.Add(this.TxtSensorCount);
            this.customPanel11.Controls.Add(this.GrpUpperLimit);
            this.customPanel11.Controls.Add(this.GrpLowerLimit);
            this.customPanel11.Controls.Add(this.customPanel12);
            this.customPanel11.Curvature = 1;
            this.customPanel11.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel11.Location = new System.Drawing.Point(36, 28);
            this.customPanel11.Name = "customPanel11";
            this.customPanel11.Size = new System.Drawing.Size(547, 304);
            this.customPanel11.TabIndex = 11;
            this.customPanel11.UseLabel = false;
            // 
            // LblSensorCount
            // 
            this.LblSensorCount.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblSensorCount.ForeColor = System.Drawing.Color.SteelBlue;
            this.LblSensorCount.Location = new System.Drawing.Point(216, 36);
            this.LblSensorCount.Name = "LblSensorCount";
            this.LblSensorCount.Size = new System.Drawing.Size(181, 21);
            this.LblSensorCount.TabIndex = 21;
            this.LblSensorCount.Text = "센서수";
            this.LblSensorCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // TxtSensorCount
            // 
            this.TxtSensorCount.Location = new System.Drawing.Point(403, 36);
            this.TxtSensorCount.Maximum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.TxtSensorCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.TxtSensorCount.Name = "TxtSensorCount";
            this.TxtSensorCount.Size = new System.Drawing.Size(120, 21);
            this.TxtSensorCount.TabIndex = 19;
            this.TxtSensorCount.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.TxtSensorCount.ValueChanged += new System.EventHandler(this.TxtSensorCount_ValueChanged);
            // 
            // GrpUpperLimit
            // 
            this.GrpUpperLimit.Controls.Add(this.PnlUppers);
            this.GrpUpperLimit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.GrpUpperLimit.Location = new System.Drawing.Point(14, 68);
            this.GrpUpperLimit.Margin = new System.Windows.Forms.Padding(6);
            this.GrpUpperLimit.Name = "GrpUpperLimit";
            this.GrpUpperLimit.Padding = new System.Windows.Forms.Padding(6);
            this.GrpUpperLimit.Size = new System.Drawing.Size(515, 106);
            this.GrpUpperLimit.TabIndex = 1;
            this.GrpUpperLimit.TabStop = false;
            this.GrpUpperLimit.Text = "상한";
            // 
            // PnlUppers
            // 
            this.PnlUppers.ColumnCount = 4;
            this.PnlUppers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.PnlUppers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.PnlUppers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.PnlUppers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.PnlUppers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlUppers.Location = new System.Drawing.Point(6, 22);
            this.PnlUppers.Name = "PnlUppers";
            this.PnlUppers.Padding = new System.Windows.Forms.Padding(6);
            this.PnlUppers.RowCount = 2;
            this.PnlUppers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.PnlUppers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.PnlUppers.Size = new System.Drawing.Size(503, 78);
            this.PnlUppers.TabIndex = 0;
            // 
            // GrpLowerLimit
            // 
            this.GrpLowerLimit.Controls.Add(this.PnlLowers);
            this.GrpLowerLimit.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.GrpLowerLimit.Location = new System.Drawing.Point(14, 183);
            this.GrpLowerLimit.Name = "GrpLowerLimit";
            this.GrpLowerLimit.Padding = new System.Windows.Forms.Padding(6);
            this.GrpLowerLimit.Size = new System.Drawing.Size(515, 106);
            this.GrpLowerLimit.TabIndex = 18;
            this.GrpLowerLimit.TabStop = false;
            this.GrpLowerLimit.Text = "하한";
            // 
            // PnlLowers
            // 
            this.PnlLowers.ColumnCount = 4;
            this.PnlLowers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.PnlLowers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.PnlLowers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.PnlLowers.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.PnlLowers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PnlLowers.Location = new System.Drawing.Point(6, 22);
            this.PnlLowers.Name = "PnlLowers";
            this.PnlLowers.Padding = new System.Windows.Forms.Padding(6);
            this.PnlLowers.RowCount = 2;
            this.PnlLowers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.PnlLowers.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.PnlLowers.Size = new System.Drawing.Size(503, 78);
            this.PnlLowers.TabIndex = 0;
            // 
            // customPanel12
            // 
            this.customPanel12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel12.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel12.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel12.Controls.Add(this.LblFmsTemperatureUpLoAlarmSetting);
            this.customPanel12.Curvature = 1;
            this.customPanel12.Dock = System.Windows.Forms.DockStyle.Top;
            this.customPanel12.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel12.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel12.Location = new System.Drawing.Point(0, 0);
            this.customPanel12.Name = "customPanel12";
            this.customPanel12.Size = new System.Drawing.Size(547, 28);
            this.customPanel12.TabIndex = 0;
            this.customPanel12.UseLabel = false;
            // 
            // LblFmsTemperatureUpLoAlarmSetting
            // 
            this.LblFmsTemperatureUpLoAlarmSetting.AutoSize = true;
            this.LblFmsTemperatureUpLoAlarmSetting.Font = new System.Drawing.Font("굴림", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblFmsTemperatureUpLoAlarmSetting.Location = new System.Drawing.Point(12, 9);
            this.LblFmsTemperatureUpLoAlarmSetting.Name = "LblFmsTemperatureUpLoAlarmSetting";
            this.LblFmsTemperatureUpLoAlarmSetting.Size = new System.Drawing.Size(160, 11);
            this.LblFmsTemperatureUpLoAlarmSetting.TabIndex = 0;
            this.LblFmsTemperatureUpLoAlarmSetting.Text = "FMS 온도 상하한 알람 설정";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.customPanel10, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(623, 425);
            this.tableLayoutPanel1.TabIndex = 6;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.tableLayoutPanel2.Controls.Add(this.BtnCancel, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.BtnOK, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 378);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(617, 44);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // BtnCancel
            // 
            this.BtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnCancel.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.BtnCancel.Location = new System.Drawing.Point(420, 3);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(194, 38);
            this.BtnCancel.TabIndex = 0;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.UseVisualStyleBackColor = true;
            // 
            // BtnOK
            // 
            this.BtnOK.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnOK.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnOK.ForeColor = System.Drawing.Color.DarkGreen;
            this.BtnOK.Location = new System.Drawing.Point(220, 3);
            this.BtnOK.Name = "BtnOK";
            this.BtnOK.Size = new System.Drawing.Size(194, 38);
            this.BtnOK.TabIndex = 0;
            this.BtnOK.Text = "OK";
            this.BtnOK.UseVisualStyleBackColor = true;
            this.BtnOK.Click += new System.EventHandler(this.BtnOK_Click);
            // 
            // FMSTempreatureSettingDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.BtnCancel;
            this.ClientSize = new System.Drawing.Size(623, 425);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FMSTempreatureSettingDialog";
            this.Text = "FMS 온도 모니터링 설정";
            this.customPanel10.ResumeLayout(false);
            this.customPanel11.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.TxtSensorCount)).EndInit();
            this.GrpUpperLimit.ResumeLayout(false);
            this.GrpLowerLimit.ResumeLayout(false);
            this.customPanel12.ResumeLayout(false);
            this.customPanel12.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private NamkangControls.CustomPanel customPanel10;
        private NamkangControls.CustomPanel customPanel11;
        private System.Windows.Forms.GroupBox GrpUpperLimit;
        private System.Windows.Forms.GroupBox GrpLowerLimit;
        private NamkangControls.CustomPanel customPanel12;
        private System.Windows.Forms.Label LblFmsTemperatureUpLoAlarmSetting;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel PnlUppers;
        private System.Windows.Forms.TableLayoutPanel PnlLowers;
        private System.Windows.Forms.Button BtnCancel;
        private System.Windows.Forms.Button BtnOK;
        private System.Windows.Forms.NumericUpDown TxtSensorCount;
        private System.Windows.Forms.Label LblSensorCount;
    }
}