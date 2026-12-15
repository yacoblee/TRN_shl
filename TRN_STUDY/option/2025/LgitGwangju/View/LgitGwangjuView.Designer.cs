namespace LgitGwangju.View
{
    partial class LgitGwangjuView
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.settingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmMES = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtModelIdType = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtRmsLevel = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnRemoveAlarm = new System.Windows.Forms.Button();
            this.txtAlarm = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMesStatus = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDateTime = new System.Windows.Forms.TextBox();
            this.txtLine = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnAlarmLogPathSet = new System.Windows.Forms.Button();
            this.txtAlarmLogPath = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chkUseLog = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnLogPathSet = new System.Windows.Forms.Button();
            this.txtLogPath = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmsLog = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmLogClear = new System.Windows.Forms.ToolStripMenuItem();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.cmsLog.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(487, 24);
            this.menuStrip1.TabIndex = 1020;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // settingToolStripMenuItem
            // 
            this.settingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmMES});
            this.settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            this.settingToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.settingToolStripMenuItem.Text = "Setting";
            // 
            // tsmMES
            // 
            this.tsmMES.Name = "tsmMES";
            this.tsmMES.Size = new System.Drawing.Size(180, 22);
            this.tsmMES.Text = "MES";
            this.tsmMES.Click += new System.EventHandler(this.tsmMES_Click);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtModelIdType);
            this.groupBox5.Controls.Add(this.label3);
            this.groupBox5.Controls.Add(this.txtRmsLevel);
            this.groupBox5.Controls.Add(this.label2);
            this.groupBox5.Controls.Add(this.btnRemoveAlarm);
            this.groupBox5.Controls.Add(this.txtAlarm);
            this.groupBox5.Controls.Add(this.label6);
            this.groupBox5.Controls.Add(this.label4);
            this.groupBox5.Controls.Add(this.txtMesStatus);
            this.groupBox5.Controls.Add(this.label7);
            this.groupBox5.Controls.Add(this.txtDateTime);
            this.groupBox5.Controls.Add(this.txtLine);
            this.groupBox5.Controls.Add(this.label1);
            this.groupBox5.Location = new System.Drawing.Point(8, 28);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox5.Size = new System.Drawing.Size(472, 232);
            this.groupBox5.TabIndex = 1030;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Data";
            // 
            // txtModelIdType
            // 
            this.txtModelIdType.BackColor = System.Drawing.Color.DimGray;
            this.txtModelIdType.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModelIdType.ForeColor = System.Drawing.Color.White;
            this.txtModelIdType.Location = new System.Drawing.Point(152, 195);
            this.txtModelIdType.Name = "txtModelIdType";
            this.txtModelIdType.ReadOnly = true;
            this.txtModelIdType.Size = new System.Drawing.Size(314, 29);
            this.txtModelIdType.TabIndex = 1033;
            this.txtModelIdType.Text = "Model ID Type";
            this.txtModelIdType.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 195);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(140, 29);
            this.label3.TabIndex = 1034;
            this.label3.Text = "Model ID Type";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtRmsLevel
            // 
            this.txtRmsLevel.BackColor = System.Drawing.Color.DimGray;
            this.txtRmsLevel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRmsLevel.ForeColor = System.Drawing.Color.White;
            this.txtRmsLevel.Location = new System.Drawing.Point(152, 125);
            this.txtRmsLevel.Name = "txtRmsLevel";
            this.txtRmsLevel.ReadOnly = true;
            this.txtRmsLevel.Size = new System.Drawing.Size(314, 29);
            this.txtRmsLevel.TabIndex = 1031;
            this.txtRmsLevel.Text = "RMS Level";
            this.txtRmsLevel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(140, 29);
            this.label2.TabIndex = 1032;
            this.label2.Text = "RMS Level";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnRemoveAlarm
            // 
            this.btnRemoveAlarm.BackColor = System.Drawing.Color.White;
            this.btnRemoveAlarm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveAlarm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveAlarm.Location = new System.Drawing.Point(380, 90);
            this.btnRemoveAlarm.Name = "btnRemoveAlarm";
            this.btnRemoveAlarm.Size = new System.Drawing.Size(86, 29);
            this.btnRemoveAlarm.TabIndex = 1030;
            this.btnRemoveAlarm.Text = "Alarm Clear";
            this.btnRemoveAlarm.UseVisualStyleBackColor = false;
            this.btnRemoveAlarm.Click += new System.EventHandler(this.btnRemoveAlarm_Click);
            // 
            // txtAlarm
            // 
            this.txtAlarm.BackColor = System.Drawing.Color.DimGray;
            this.txtAlarm.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlarm.ForeColor = System.Drawing.Color.White;
            this.txtAlarm.Location = new System.Drawing.Point(152, 90);
            this.txtAlarm.Name = "txtAlarm";
            this.txtAlarm.ReadOnly = true;
            this.txtAlarm.Size = new System.Drawing.Size(222, 29);
            this.txtAlarm.TabIndex = 1029;
            this.txtAlarm.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(140, 29);
            this.label6.TabIndex = 1030;
            this.label6.Text = "Alarm";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 29);
            this.label4.TabIndex = 2;
            this.label4.Text = "Time";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMesStatus
            // 
            this.txtMesStatus.BackColor = System.Drawing.Color.DimGray;
            this.txtMesStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMesStatus.ForeColor = System.Drawing.Color.White;
            this.txtMesStatus.Location = new System.Drawing.Point(152, 55);
            this.txtMesStatus.Name = "txtMesStatus";
            this.txtMesStatus.ReadOnly = true;
            this.txtMesStatus.Size = new System.Drawing.Size(314, 29);
            this.txtMesStatus.TabIndex = 1027;
            this.txtMesStatus.Text = "Status";
            this.txtMesStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 55);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(140, 29);
            this.label7.TabIndex = 1028;
            this.label7.Text = "MES Status";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDateTime
            // 
            this.txtDateTime.BackColor = System.Drawing.Color.DimGray;
            this.txtDateTime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateTime.ForeColor = System.Drawing.Color.White;
            this.txtDateTime.Location = new System.Drawing.Point(152, 20);
            this.txtDateTime.Name = "txtDateTime";
            this.txtDateTime.ReadOnly = true;
            this.txtDateTime.Size = new System.Drawing.Size(314, 29);
            this.txtDateTime.TabIndex = 1;
            this.txtDateTime.Text = "Time";
            this.txtDateTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtLine
            // 
            this.txtLine.BackColor = System.Drawing.Color.DimGray;
            this.txtLine.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLine.ForeColor = System.Drawing.Color.White;
            this.txtLine.Location = new System.Drawing.Point(152, 160);
            this.txtLine.Name = "txtLine";
            this.txtLine.ReadOnly = true;
            this.txtLine.Size = new System.Drawing.Size(314, 29);
            this.txtLine.TabIndex = 1022;
            this.txtLine.Text = "Line";
            this.txtLine.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 160);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 29);
            this.label1.TabIndex = 1023;
            this.label1.Text = "Line";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnAlarmLogPathSet);
            this.groupBox3.Controls.Add(this.txtAlarmLogPath);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.chkUseLog);
            this.groupBox3.Controls.Add(this.btnSave);
            this.groupBox3.Controls.Add(this.btnLogPathSet);
            this.groupBox3.Controls.Add(this.txtLogPath);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Location = new System.Drawing.Point(8, 267);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(472, 138);
            this.groupBox3.TabIndex = 1031;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Setting";
            // 
            // btnAlarmLogPathSet
            // 
            this.btnAlarmLogPathSet.BackColor = System.Drawing.Color.White;
            this.btnAlarmLogPathSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlarmLogPathSet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAlarmLogPathSet.Location = new System.Drawing.Point(380, 22);
            this.btnAlarmLogPathSet.Name = "btnAlarmLogPathSet";
            this.btnAlarmLogPathSet.Size = new System.Drawing.Size(86, 29);
            this.btnAlarmLogPathSet.TabIndex = 1036;
            this.btnAlarmLogPathSet.Text = "Set";
            this.btnAlarmLogPathSet.UseVisualStyleBackColor = false;
            this.btnAlarmLogPathSet.Click += new System.EventHandler(this.btnAlarmLogPathSet_Click);
            // 
            // txtAlarmLogPath
            // 
            this.txtAlarmLogPath.BackColor = System.Drawing.Color.DimGray;
            this.txtAlarmLogPath.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlarmLogPath.ForeColor = System.Drawing.Color.White;
            this.txtAlarmLogPath.Location = new System.Drawing.Point(152, 22);
            this.txtAlarmLogPath.Name = "txtAlarmLogPath";
            this.txtAlarmLogPath.ReadOnly = true;
            this.txtAlarmLogPath.Size = new System.Drawing.Size(222, 29);
            this.txtAlarmLogPath.TabIndex = 1035;
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 22);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 29);
            this.label5.TabIndex = 1037;
            this.label5.Text = "Alarm Log Path";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkUseLog
            // 
            this.chkUseLog.Checked = true;
            this.chkUseLog.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseLog.Location = new System.Drawing.Point(10, 62);
            this.chkUseLog.Name = "chkUseLog";
            this.chkUseLog.Size = new System.Drawing.Size(76, 21);
            this.chkUseLog.TabIndex = 1012;
            this.chkUseLog.Text = "Use Log";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(181, 92);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(111, 37);
            this.btnSave.TabIndex = 1012;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnLogPathSet
            // 
            this.btnLogPathSet.BackColor = System.Drawing.Color.White;
            this.btnLogPathSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogPathSet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogPathSet.Location = new System.Drawing.Point(380, 57);
            this.btnLogPathSet.Name = "btnLogPathSet";
            this.btnLogPathSet.Size = new System.Drawing.Size(86, 29);
            this.btnLogPathSet.TabIndex = 1015;
            this.btnLogPathSet.Text = "Set";
            this.btnLogPathSet.UseVisualStyleBackColor = false;
            this.btnLogPathSet.Click += new System.EventHandler(this.btnLogPathSet_Click);
            // 
            // txtLogPath
            // 
            this.txtLogPath.BackColor = System.Drawing.Color.DimGray;
            this.txtLogPath.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogPath.ForeColor = System.Drawing.Color.White;
            this.txtLogPath.Location = new System.Drawing.Point(152, 57);
            this.txtLogPath.Name = "txtLogPath";
            this.txtLogPath.ReadOnly = true;
            this.txtLogPath.Size = new System.Drawing.Size(222, 29);
            this.txtLogPath.TabIndex = 1014;
            // 
            // label9
            // 
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 57);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(140, 29);
            this.label9.TabIndex = 1033;
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmsLog
            // 
            this.cmsLog.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmLogClear});
            this.cmsLog.Name = "cmsLog";
            this.cmsLog.Size = new System.Drawing.Size(102, 26);
            // 
            // tsmLogClear
            // 
            this.tsmLogClear.Name = "tsmLogClear";
            this.tsmLogClear.Size = new System.Drawing.Size(101, 22);
            this.tsmLogClear.Text = "Clear";
            this.tsmLogClear.Click += new System.EventHandler(this.tsmLogClear_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.dgvLog);
            this.groupBox2.Location = new System.Drawing.Point(7, 411);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(472, 579);
            this.groupBox2.TabIndex = 1033;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Log";
            // 
            // dgvLog
            // 
            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.AllowUserToDeleteRows = false;
            this.dgvLog.AllowUserToResizeRows = false;
            this.dgvLog.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column3,
            this.Column5});
            this.dgvLog.ContextMenuStrip = this.cmsLog;
            this.dgvLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLog.Location = new System.Drawing.Point(3, 19);
            this.dgvLog.MultiSelect = false;
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.ReadOnly = true;
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLog.Size = new System.Drawing.Size(466, 557);
            this.dgvLog.TabIndex = 36;
            // 
            // Column3
            // 
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column3.DefaultCellStyle = dataGridViewCellStyle2;
            this.Column3.HeaderText = "Time";
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column3.Width = 120;
            // 
            // Column5
            // 
            this.Column5.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Column5.DefaultCellStyle = dataGridViewCellStyle3;
            this.Column5.FillWeight = 44.15584F;
            this.Column5.HeaderText = "Text";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // LgitGwangjuView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(487, 1002);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.MaximizeBox = false;
            this.Name = "LgitGwangjuView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lgit Gwangju";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LgitGwangjuView_FormClosing);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.cmsLog.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem settingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsmMES;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Button btnRemoveAlarm;
        private System.Windows.Forms.TextBox txtAlarm;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMesStatus;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDateTime;
        private System.Windows.Forms.TextBox txtLine;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtRmsLevel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnAlarmLogPathSet;
        private System.Windows.Forms.TextBox txtAlarmLogPath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkUseLog;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnLogPathSet;
        private System.Windows.Forms.TextBox txtLogPath;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtModelIdType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ContextMenuStrip cmsLog;
        private System.Windows.Forms.ToolStripMenuItem tsmLogClear;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}