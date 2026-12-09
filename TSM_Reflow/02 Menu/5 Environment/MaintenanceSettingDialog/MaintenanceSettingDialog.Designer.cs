namespace TSM_Reflow.Environment
{
	partial class MaintenanceSettingDialog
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
            if (_closeTimer != null)
            {
                _closeTimer.Dispose();
                _closeTimer = null;
            }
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MaintenanceSettingDialog));
            this.uiLbl_SetTime = new System.Windows.Forms.Label();
            this.uiLbl_Message = new System.Windows.Forms.Label();
            this.textMessage10 = new System.Windows.Forms.TextBox();
            this.textMessage9 = new System.Windows.Forms.TextBox();
            this.textMessage8 = new System.Windows.Forms.TextBox();
            this.textMessage7 = new System.Windows.Forms.TextBox();
            this.textMessage6 = new System.Windows.Forms.TextBox();
            this.textMessage5 = new System.Windows.Forms.TextBox();
            this.textMessage4 = new System.Windows.Forms.TextBox();
            this.textMessage3 = new System.Windows.Forms.TextBox();
            this.textMessage2 = new System.Windows.Forms.TextBox();
            this.textMessage1 = new System.Windows.Forms.TextBox();
            this.uiBtn_NG = new System.Windows.Forms.Button();
            this.uiBtn_OK = new System.Windows.Forms.Button();
            this.customPanel1 = new NamkangControls.CustomPanel();
            this.customPanel6 = new NamkangControls.CustomPanel();
            this.customPanel7 = new NamkangControls.CustomPanel();
            this.uiLbl_Main = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.checkBox6 = new System.Windows.Forms.CheckBox();
            this.checkBox7 = new System.Windows.Forms.CheckBox();
            this.checkBox8 = new System.Windows.Forms.CheckBox();
            this.checkBox9 = new System.Windows.Forms.CheckBox();
            this.checkBox10 = new System.Windows.Forms.CheckBox();
            this.uiDateTimePicker10 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker9 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker8 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker7 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker6 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker5 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker4 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker3 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker2 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.uiDateTimePicker1 = new TSM_Reflow.Environment.UiDateTimePicker();
            this.customPanel1.SuspendLayout();
            this.customPanel6.SuspendLayout();
            this.customPanel7.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiLbl_SetTime
            // 
            this.uiLbl_SetTime.Font = new System.Drawing.Font("Malgun Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_SetTime.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiLbl_SetTime.Location = new System.Drawing.Point(467, 47);
            this.uiLbl_SetTime.Name = "uiLbl_SetTime";
            this.uiLbl_SetTime.Size = new System.Drawing.Size(213, 18);
            this.uiLbl_SetTime.TabIndex = 22;
            this.uiLbl_SetTime.Text = "SetTime";
            this.uiLbl_SetTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_Message
            // 
            this.uiLbl_Message.Font = new System.Drawing.Font("Malgun Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_Message.ForeColor = System.Drawing.Color.SteelBlue;
            this.uiLbl_Message.Location = new System.Drawing.Point(76, 47);
            this.uiLbl_Message.Name = "uiLbl_Message";
            this.uiLbl_Message.Size = new System.Drawing.Size(385, 18);
            this.uiLbl_Message.TabIndex = 21;
            this.uiLbl_Message.Text = "Maintenance Message";
            this.uiLbl_Message.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textMessage10
            // 
            this.textMessage10.Location = new System.Drawing.Point(76, 315);
            this.textMessage10.Name = "textMessage10";
            this.textMessage10.Size = new System.Drawing.Size(386, 22);
            this.textMessage10.TabIndex = 0;
            // 
            // textMessage9
            // 
            this.textMessage9.Location = new System.Drawing.Point(76, 288);
            this.textMessage9.Name = "textMessage9";
            this.textMessage9.Size = new System.Drawing.Size(386, 22);
            this.textMessage9.TabIndex = 0;
            // 
            // textMessage8
            // 
            this.textMessage8.Location = new System.Drawing.Point(76, 261);
            this.textMessage8.Name = "textMessage8";
            this.textMessage8.Size = new System.Drawing.Size(386, 22);
            this.textMessage8.TabIndex = 0;
            // 
            // textMessage7
            // 
            this.textMessage7.Location = new System.Drawing.Point(76, 234);
            this.textMessage7.Name = "textMessage7";
            this.textMessage7.Size = new System.Drawing.Size(386, 22);
            this.textMessage7.TabIndex = 0;
            // 
            // textMessage6
            // 
            this.textMessage6.Location = new System.Drawing.Point(76, 207);
            this.textMessage6.Name = "textMessage6";
            this.textMessage6.Size = new System.Drawing.Size(386, 22);
            this.textMessage6.TabIndex = 0;
            // 
            // textMessage5
            // 
            this.textMessage5.Location = new System.Drawing.Point(76, 180);
            this.textMessage5.Name = "textMessage5";
            this.textMessage5.Size = new System.Drawing.Size(386, 22);
            this.textMessage5.TabIndex = 0;
            // 
            // textMessage4
            // 
            this.textMessage4.Location = new System.Drawing.Point(76, 153);
            this.textMessage4.Name = "textMessage4";
            this.textMessage4.Size = new System.Drawing.Size(386, 22);
            this.textMessage4.TabIndex = 0;
            // 
            // textMessage3
            // 
            this.textMessage3.Location = new System.Drawing.Point(76, 126);
            this.textMessage3.Name = "textMessage3";
            this.textMessage3.Size = new System.Drawing.Size(386, 22);
            this.textMessage3.TabIndex = 0;
            // 
            // textMessage2
            // 
            this.textMessage2.Location = new System.Drawing.Point(76, 99);
            this.textMessage2.Name = "textMessage2";
            this.textMessage2.Size = new System.Drawing.Size(386, 22);
            this.textMessage2.TabIndex = 0;
            // 
            // textMessage1
            // 
            this.textMessage1.Location = new System.Drawing.Point(76, 72);
            this.textMessage1.Name = "textMessage1";
            this.textMessage1.Size = new System.Drawing.Size(386, 22);
            this.textMessage1.TabIndex = 0;
            // 
            // uiBtn_NG
            // 
            this.uiBtn_NG.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_NG.Location = new System.Drawing.Point(601, 392);
            this.uiBtn_NG.Name = "uiBtn_NG";
            this.uiBtn_NG.Size = new System.Drawing.Size(139, 39);
            this.uiBtn_NG.TabIndex = 10;
            this.uiBtn_NG.Text = "CANCEL";
            this.uiBtn_NG.UseVisualStyleBackColor = true;
            this.uiBtn_NG.Click += new System.EventHandler(this.uiBtn_Cancel_Click);
            // 
            // uiBtn_OK
            // 
            this.uiBtn_OK.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_OK.Location = new System.Drawing.Point(456, 392);
            this.uiBtn_OK.Name = "uiBtn_OK";
            this.uiBtn_OK.Size = new System.Drawing.Size(139, 39);
            this.uiBtn_OK.TabIndex = 9;
            this.uiBtn_OK.Text = "APPLY";
            this.uiBtn_OK.UseVisualStyleBackColor = true;
            this.uiBtn_OK.Click += new System.EventHandler(this.uiBtn_Apply_Click);
            // 
            // customPanel1
            // 
            this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
            this.customPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
            this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.customPanel1.Controls.Add(this.customPanel6);
            this.customPanel1.Controls.Add(this.uiBtn_NG);
            this.customPanel1.Controls.Add(this.uiBtn_OK);
            this.customPanel1.Curvature = 1;
            this.customPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.customPanel1.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.customPanel1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.customPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel1.Location = new System.Drawing.Point(0, 0);
            this.customPanel1.Name = "customPanel1";
            this.customPanel1.Size = new System.Drawing.Size(757, 439);
            this.customPanel1.TabIndex = 11;
            this.customPanel1.UseLabel = false;
            // 
            // customPanel6
            // 
            this.customPanel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(253)))));
            this.customPanel6.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel6.Controls.Add(this.checkBox10);
            this.customPanel6.Controls.Add(this.checkBox9);
            this.customPanel6.Controls.Add(this.checkBox8);
            this.customPanel6.Controls.Add(this.checkBox7);
            this.customPanel6.Controls.Add(this.checkBox6);
            this.customPanel6.Controls.Add(this.checkBox5);
            this.customPanel6.Controls.Add(this.checkBox4);
            this.customPanel6.Controls.Add(this.checkBox3);
            this.customPanel6.Controls.Add(this.checkBox2);
            this.customPanel6.Controls.Add(this.checkBox1);
            this.customPanel6.Controls.Add(this.uiDateTimePicker10);
            this.customPanel6.Controls.Add(this.uiDateTimePicker9);
            this.customPanel6.Controls.Add(this.uiDateTimePicker8);
            this.customPanel6.Controls.Add(this.uiDateTimePicker7);
            this.customPanel6.Controls.Add(this.uiDateTimePicker6);
            this.customPanel6.Controls.Add(this.uiDateTimePicker5);
            this.customPanel6.Controls.Add(this.uiDateTimePicker4);
            this.customPanel6.Controls.Add(this.uiDateTimePicker3);
            this.customPanel6.Controls.Add(this.uiDateTimePicker2);
            this.customPanel6.Controls.Add(this.uiDateTimePicker1);
            this.customPanel6.Controls.Add(this.customPanel7);
            this.customPanel6.Controls.Add(this.uiLbl_Message);
            this.customPanel6.Controls.Add(this.textMessage8);
            this.customPanel6.Controls.Add(this.textMessage7);
            this.customPanel6.Controls.Add(this.textMessage9);
            this.customPanel6.Controls.Add(this.textMessage6);
            this.customPanel6.Controls.Add(this.uiLbl_SetTime);
            this.customPanel6.Controls.Add(this.textMessage10);
            this.customPanel6.Controls.Add(this.textMessage5);
            this.customPanel6.Controls.Add(this.textMessage4);
            this.customPanel6.Controls.Add(this.textMessage1);
            this.customPanel6.Controls.Add(this.textMessage3);
            this.customPanel6.Controls.Add(this.textMessage2);
            this.customPanel6.Curvature = 1;
            this.customPanel6.Font = new System.Drawing.Font("Malgun Gothic", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.customPanel6.ForeColor = System.Drawing.Color.Black;
            this.customPanel6.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel6.Location = new System.Drawing.Point(19, 22);
            this.customPanel6.Name = "customPanel6";
            this.customPanel6.Size = new System.Drawing.Size(721, 364);
            this.customPanel6.TabIndex = 12;
            this.customPanel6.UseLabel = false;
            // 
            // customPanel7
            // 
            this.customPanel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(192)))), ((int)(((byte)(236)))));
            this.customPanel7.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(181)))), ((int)(((byte)(214)))), ((int)(((byte)(242)))));
            this.customPanel7.BorderColor = System.Drawing.SystemColors.MenuHighlight;
            this.customPanel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.customPanel7.Controls.Add(this.uiLbl_Main);
            this.customPanel7.Curvature = 1;
            this.customPanel7.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
            this.customPanel7.LabelPanel = System.Drawing.SystemColors.Window;
            this.customPanel7.Location = new System.Drawing.Point(0, 0);
            this.customPanel7.Name = "customPanel7";
            this.customPanel7.Size = new System.Drawing.Size(721, 33);
            this.customPanel7.TabIndex = 6;
            this.customPanel7.UseLabel = false;
            // 
            // uiLbl_Main
            // 
            this.uiLbl_Main.AutoSize = true;
            this.uiLbl_Main.Font = new System.Drawing.Font("Malgun Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_Main.ForeColor = System.Drawing.Color.Black;
            this.uiLbl_Main.Location = new System.Drawing.Point(15, 10);
            this.uiLbl_Main.Name = "uiLbl_Main";
            this.uiLbl_Main.Size = new System.Drawing.Size(140, 17);
            this.uiLbl_Main.TabIndex = 0;
            this.uiLbl_Main.Text = "유지 보수 메세지 설정";
            // 
            // checkBox1
            // 
            this.checkBox1.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox1.Checked = true;
            this.checkBox1.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox1.Location = new System.Drawing.Point(45, 72);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(25, 22);
            this.checkBox1.TabIndex = 32;
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox2.Checked = true;
            this.checkBox2.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox2.Location = new System.Drawing.Point(45, 98);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(25, 22);
            this.checkBox2.TabIndex = 33;
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            this.checkBox3.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox3.Checked = true;
            this.checkBox3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox3.Location = new System.Drawing.Point(45, 125);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(25, 22);
            this.checkBox3.TabIndex = 34;
            this.checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            this.checkBox4.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox4.Checked = true;
            this.checkBox4.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox4.Location = new System.Drawing.Point(45, 152);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(25, 22);
            this.checkBox4.TabIndex = 35;
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            this.checkBox5.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox5.Checked = true;
            this.checkBox5.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox5.Location = new System.Drawing.Point(45, 179);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(25, 22);
            this.checkBox5.TabIndex = 36;
            this.checkBox5.UseVisualStyleBackColor = true;
            // 
            // checkBox6
            // 
            this.checkBox6.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox6.Checked = true;
            this.checkBox6.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox6.Location = new System.Drawing.Point(45, 206);
            this.checkBox6.Name = "checkBox6";
            this.checkBox6.Size = new System.Drawing.Size(25, 22);
            this.checkBox6.TabIndex = 37;
            this.checkBox6.UseVisualStyleBackColor = true;
            // 
            // checkBox7
            // 
            this.checkBox7.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox7.Checked = true;
            this.checkBox7.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox7.Location = new System.Drawing.Point(45, 234);
            this.checkBox7.Name = "checkBox7";
            this.checkBox7.Size = new System.Drawing.Size(25, 22);
            this.checkBox7.TabIndex = 38;
            this.checkBox7.UseVisualStyleBackColor = true;
            // 
            // checkBox8
            // 
            this.checkBox8.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox8.Checked = true;
            this.checkBox8.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox8.Location = new System.Drawing.Point(45, 260);
            this.checkBox8.Name = "checkBox8";
            this.checkBox8.Size = new System.Drawing.Size(25, 22);
            this.checkBox8.TabIndex = 39;
            this.checkBox8.UseVisualStyleBackColor = true;
            // 
            // checkBox9
            // 
            this.checkBox9.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox9.Checked = true;
            this.checkBox9.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox9.Location = new System.Drawing.Point(45, 287);
            this.checkBox9.Name = "checkBox9";
            this.checkBox9.Size = new System.Drawing.Size(25, 22);
            this.checkBox9.TabIndex = 40;
            this.checkBox9.UseVisualStyleBackColor = true;
            // 
            // checkBox10
            // 
            this.checkBox10.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkBox10.Checked = true;
            this.checkBox10.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox10.Location = new System.Drawing.Point(45, 315);
            this.checkBox10.Name = "checkBox10";
            this.checkBox10.Size = new System.Drawing.Size(25, 22);
            this.checkBox10.TabIndex = 41;
            this.checkBox10.UseVisualStyleBackColor = true;
            // 
            // uiDateTimePicker10
            // 
            this.uiDateTimePicker10.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker10.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker10.Location = new System.Drawing.Point(468, 314);
            this.uiDateTimePicker10.Name = "uiDateTimePicker10";
            this.uiDateTimePicker10.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker10.TabIndex = 31;
            this.uiDateTimePicker10.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker9
            // 
            this.uiDateTimePicker9.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker9.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker9.Location = new System.Drawing.Point(468, 287);
            this.uiDateTimePicker9.Name = "uiDateTimePicker9";
            this.uiDateTimePicker9.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker9.TabIndex = 30;
            this.uiDateTimePicker9.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker8
            // 
            this.uiDateTimePicker8.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker8.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker8.Location = new System.Drawing.Point(468, 260);
            this.uiDateTimePicker8.Name = "uiDateTimePicker8";
            this.uiDateTimePicker8.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker8.TabIndex = 29;
            this.uiDateTimePicker8.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker7
            // 
            this.uiDateTimePicker7.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker7.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker7.Location = new System.Drawing.Point(468, 233);
            this.uiDateTimePicker7.Name = "uiDateTimePicker7";
            this.uiDateTimePicker7.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker7.TabIndex = 28;
            this.uiDateTimePicker7.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker6
            // 
            this.uiDateTimePicker6.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker6.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker6.Location = new System.Drawing.Point(468, 206);
            this.uiDateTimePicker6.Name = "uiDateTimePicker6";
            this.uiDateTimePicker6.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker6.TabIndex = 27;
            this.uiDateTimePicker6.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker5
            // 
            this.uiDateTimePicker5.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker5.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker5.Location = new System.Drawing.Point(468, 179);
            this.uiDateTimePicker5.Name = "uiDateTimePicker5";
            this.uiDateTimePicker5.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker5.TabIndex = 26;
            this.uiDateTimePicker5.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker4
            // 
            this.uiDateTimePicker4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker4.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker4.Location = new System.Drawing.Point(468, 152);
            this.uiDateTimePicker4.Name = "uiDateTimePicker4";
            this.uiDateTimePicker4.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker4.TabIndex = 25;
            this.uiDateTimePicker4.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker3
            // 
            this.uiDateTimePicker3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker3.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker3.Location = new System.Drawing.Point(468, 125);
            this.uiDateTimePicker3.Name = "uiDateTimePicker3";
            this.uiDateTimePicker3.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker3.TabIndex = 24;
            this.uiDateTimePicker3.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker2
            // 
            this.uiDateTimePicker2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker2.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker2.Location = new System.Drawing.Point(468, 98);
            this.uiDateTimePicker2.Name = "uiDateTimePicker2";
            this.uiDateTimePicker2.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker2.TabIndex = 23;
            this.uiDateTimePicker2.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // uiDateTimePicker1
            // 
            this.uiDateTimePicker1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDateTimePicker1.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDateTimePicker1.Location = new System.Drawing.Point(468, 71);
            this.uiDateTimePicker1.Name = "uiDateTimePicker1";
            this.uiDateTimePicker1.Size = new System.Drawing.Size(212, 23);
            this.uiDateTimePicker1.TabIndex = 13;
            this.uiDateTimePicker1.Value = new System.DateTime(2018, 3, 6, 15, 0, 0, 0);
            // 
            // UiMaintenanceSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(757, 439);
            this.Controls.Add(this.customPanel1);
            this.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UiMaintenanceSetting";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "유지 보수 메시지";
            this.customPanel1.ResumeLayout(false);
            this.customPanel6.ResumeLayout(false);
            this.customPanel6.PerformLayout();
            this.customPanel7.ResumeLayout(false);
            this.customPanel7.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

        private System.Windows.Forms.TextBox textMessage10;
		private System.Windows.Forms.TextBox textMessage9;
		private System.Windows.Forms.TextBox textMessage8;
		private System.Windows.Forms.TextBox textMessage7;
		private System.Windows.Forms.TextBox textMessage6;
		private System.Windows.Forms.TextBox textMessage5;
		private System.Windows.Forms.TextBox textMessage4;
		private System.Windows.Forms.TextBox textMessage3;
		private System.Windows.Forms.TextBox textMessage2;
        private System.Windows.Forms.TextBox textMessage1;
		private System.Windows.Forms.Button uiBtn_NG;
		private System.Windows.Forms.Button uiBtn_OK;
        private System.Windows.Forms.Label uiLbl_SetTime;
        private System.Windows.Forms.Label uiLbl_Message;
        private NamkangControls.CustomPanel customPanel1;
        private NamkangControls.CustomPanel customPanel6;
        private NamkangControls.CustomPanel customPanel7;
        private System.Windows.Forms.Label uiLbl_Main;
        private UiDateTimePicker uiDateTimePicker10;
        private UiDateTimePicker uiDateTimePicker9;
        private UiDateTimePicker uiDateTimePicker8;
        private UiDateTimePicker uiDateTimePicker7;
        private UiDateTimePicker uiDateTimePicker6;
        private UiDateTimePicker uiDateTimePicker5;
        private UiDateTimePicker uiDateTimePicker4;
        private UiDateTimePicker uiDateTimePicker3;
        private UiDateTimePicker uiDateTimePicker2;
        private UiDateTimePicker uiDateTimePicker1;
        private System.Windows.Forms.CheckBox checkBox10;
        private System.Windows.Forms.CheckBox checkBox9;
        private System.Windows.Forms.CheckBox checkBox8;
        private System.Windows.Forms.CheckBox checkBox7;
        private System.Windows.Forms.CheckBox checkBox6;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}