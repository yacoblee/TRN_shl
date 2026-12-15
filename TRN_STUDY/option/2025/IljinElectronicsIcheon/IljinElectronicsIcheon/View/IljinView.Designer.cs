namespace IljinElectronicsIcheon.View
{
    partial class IljinView
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmsLog = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmLogClear = new System.Windows.Forms.ToolStripMenuItem();
            this.btnLogPathSet = new System.Windows.Forms.Button();
            this.txtLogPath = new System.Windows.Forms.TextBox();
            this.chkUseLog = new System.Windows.Forms.CheckBox();
            this.btnXmlFileSavePath = new System.Windows.Forms.Button();
            this.txtXmlFileSavePath = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtSubBarcode2 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtSubBarcode1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtDateTime = new System.Windows.Forms.TextBox();
            this.txtMainBarcode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtEquipmentId = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSide = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMesStatus = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.settingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MesSettingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CognexSettingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.txtAlarm = new System.Windows.Forms.TextBox();
            this.btnRemoveAlarm = new System.Windows.Forms.Button();
            this.txtScannerStatus = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label15 = new System.Windows.Forms.Label();
            this.txtAlarmLogPath = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btntxtAlarmLogPathSet = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.cmsLog.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.dgvLog);
            this.groupBox2.Location = new System.Drawing.Point(8, 491);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(472, 504);
            this.groupBox2.TabIndex = 13;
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
            this.dgvLog.Size = new System.Drawing.Size(466, 482);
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
            // btnLogPathSet
            // 
            this.btnLogPathSet.BackColor = System.Drawing.Color.White;
            this.btnLogPathSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogPathSet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogPathSet.Location = new System.Drawing.Point(387, 63);
            this.btnLogPathSet.Name = "btnLogPathSet";
            this.btnLogPathSet.Size = new System.Drawing.Size(74, 24);
            this.btnLogPathSet.TabIndex = 1015;
            this.btnLogPathSet.Text = "Set";
            this.btnLogPathSet.UseVisualStyleBackColor = false;
            this.btnLogPathSet.Click += new System.EventHandler(this.btnLogPathSet_Click);
            // 
            // txtLogPath
            // 
            this.txtLogPath.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel1.SetColumnSpan(this.txtLogPath, 3);
            this.txtLogPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogPath.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLogPath.ForeColor = System.Drawing.Color.White;
            this.txtLogPath.Location = new System.Drawing.Point(143, 63);
            this.txtLogPath.Name = "txtLogPath";
            this.txtLogPath.ReadOnly = true;
            this.txtLogPath.Size = new System.Drawing.Size(238, 29);
            this.txtLogPath.TabIndex = 1014;
            // 
            // chkUseLog
            // 
            this.chkUseLog.Checked = true;
            this.chkUseLog.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkUseLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseLog.Location = new System.Drawing.Point(3, 0);
            this.chkUseLog.Name = "chkUseLog";
            this.chkUseLog.Size = new System.Drawing.Size(129, 22);
            this.chkUseLog.TabIndex = 1012;
            this.chkUseLog.Text = "Save Log";
            // 
            // btnXmlFileSavePath
            // 
            this.btnXmlFileSavePath.BackColor = System.Drawing.Color.White;
            this.btnXmlFileSavePath.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnXmlFileSavePath.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXmlFileSavePath.Location = new System.Drawing.Point(387, 3);
            this.btnXmlFileSavePath.Name = "btnXmlFileSavePath";
            this.btnXmlFileSavePath.Size = new System.Drawing.Size(74, 24);
            this.btnXmlFileSavePath.TabIndex = 1017;
            this.btnXmlFileSavePath.Text = "Set";
            this.btnXmlFileSavePath.UseVisualStyleBackColor = false;
            this.btnXmlFileSavePath.Click += new System.EventHandler(this.btnXmlFileSavePath_Click);
            // 
            // txtXmlFileSavePath
            // 
            this.txtXmlFileSavePath.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel1.SetColumnSpan(this.txtXmlFileSavePath, 3);
            this.txtXmlFileSavePath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtXmlFileSavePath.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtXmlFileSavePath.ForeColor = System.Drawing.Color.White;
            this.txtXmlFileSavePath.Location = new System.Drawing.Point(143, 3);
            this.txtXmlFileSavePath.Name = "txtXmlFileSavePath";
            this.txtXmlFileSavePath.ReadOnly = true;
            this.txtXmlFileSavePath.Size = new System.Drawing.Size(238, 29);
            this.txtXmlFileSavePath.TabIndex = 1016;
            // 
            // label12
            // 
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(3, 240);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(134, 29);
            this.label12.TabIndex = 1016;
            this.label12.Text = "Sub Barcode2";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSubBarcode2
            // 
            this.txtSubBarcode2.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel2.SetColumnSpan(this.txtSubBarcode2, 2);
            this.txtSubBarcode2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSubBarcode2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubBarcode2.ForeColor = System.Drawing.Color.White;
            this.txtSubBarcode2.Location = new System.Drawing.Point(143, 243);
            this.txtSubBarcode2.Name = "txtSubBarcode2";
            this.txtSubBarcode2.ReadOnly = true;
            this.txtSubBarcode2.Size = new System.Drawing.Size(320, 29);
            this.txtSubBarcode2.TabIndex = 1015;
            this.txtSubBarcode2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(3, 210);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(134, 29);
            this.label11.TabIndex = 1014;
            this.label11.Text = "Sub Barcode1";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSubBarcode1
            // 
            this.txtSubBarcode1.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel2.SetColumnSpan(this.txtSubBarcode1, 2);
            this.txtSubBarcode1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSubBarcode1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubBarcode1.ForeColor = System.Drawing.Color.White;
            this.txtSubBarcode1.Location = new System.Drawing.Point(143, 213);
            this.txtSubBarcode1.Name = "txtSubBarcode1";
            this.txtSubBarcode1.ReadOnly = true;
            this.txtSubBarcode1.Size = new System.Drawing.Size(320, 29);
            this.txtSubBarcode1.TabIndex = 1013;
            this.txtSubBarcode1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(3, 180);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(134, 29);
            this.label3.TabIndex = 7;
            this.label3.Text = "Main Barcode";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDateTime
            // 
            this.txtDateTime.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel2.SetColumnSpan(this.txtDateTime, 2);
            this.txtDateTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDateTime.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDateTime.ForeColor = System.Drawing.Color.White;
            this.txtDateTime.Location = new System.Drawing.Point(143, 3);
            this.txtDateTime.Name = "txtDateTime";
            this.txtDateTime.ReadOnly = true;
            this.txtDateTime.Size = new System.Drawing.Size(320, 29);
            this.txtDateTime.TabIndex = 1;
            this.txtDateTime.Text = "Time";
            this.txtDateTime.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtMainBarcode
            // 
            this.txtMainBarcode.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel2.SetColumnSpan(this.txtMainBarcode, 2);
            this.txtMainBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMainBarcode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMainBarcode.ForeColor = System.Drawing.Color.White;
            this.txtMainBarcode.Location = new System.Drawing.Point(143, 183);
            this.txtMainBarcode.Name = "txtMainBarcode";
            this.txtMainBarcode.ReadOnly = true;
            this.txtMainBarcode.Size = new System.Drawing.Size(320, 29);
            this.txtMainBarcode.TabIndex = 2;
            this.txtMainBarcode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(3, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(134, 29);
            this.label4.TabIndex = 2;
            this.label4.Text = "Time";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEquipmentId
            // 
            this.txtEquipmentId.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel2.SetColumnSpan(this.txtEquipmentId, 2);
            this.txtEquipmentId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEquipmentId.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEquipmentId.ForeColor = System.Drawing.Color.White;
            this.txtEquipmentId.Location = new System.Drawing.Point(143, 123);
            this.txtEquipmentId.Name = "txtEquipmentId";
            this.txtEquipmentId.ReadOnly = true;
            this.txtEquipmentId.Size = new System.Drawing.Size(320, 29);
            this.txtEquipmentId.TabIndex = 1022;
            this.txtEquipmentId.Text = "ID";
            this.txtEquipmentId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 29);
            this.label1.TabIndex = 1023;
            this.label1.Text = "ID";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSide
            // 
            this.txtSide.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel2.SetColumnSpan(this.txtSide, 2);
            this.txtSide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSide.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSide.ForeColor = System.Drawing.Color.White;
            this.txtSide.Location = new System.Drawing.Point(143, 153);
            this.txtSide.Name = "txtSide";
            this.txtSide.ReadOnly = true;
            this.txtSide.Size = new System.Drawing.Size(320, 29);
            this.txtSide.TabIndex = 1024;
            this.txtSide.Text = "Side";
            this.txtSide.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 29);
            this.label2.TabIndex = 1025;
            this.label2.Text = "Side";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMesStatus
            // 
            this.txtMesStatus.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel2.SetColumnSpan(this.txtMesStatus, 2);
            this.txtMesStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMesStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMesStatus.ForeColor = System.Drawing.Color.White;
            this.txtMesStatus.Location = new System.Drawing.Point(143, 33);
            this.txtMesStatus.Name = "txtMesStatus";
            this.txtMesStatus.ReadOnly = true;
            this.txtMesStatus.Size = new System.Drawing.Size(320, 29);
            this.txtMesStatus.TabIndex = 1027;
            this.txtMesStatus.Text = "Status";
            this.txtMesStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 30);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(134, 29);
            this.label7.TabIndex = 1028;
            this.label7.Text = "MES Status";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // settingToolStripMenuItem
            // 
            this.settingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MesSettingToolStripMenuItem,
            this.CognexSettingToolStripMenuItem});
            this.settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            this.settingToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.settingToolStripMenuItem.Text = "Setting";
            // 
            // MesSettingToolStripMenuItem
            // 
            this.MesSettingToolStripMenuItem.Name = "MesSettingToolStripMenuItem";
            this.MesSettingToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.MesSettingToolStripMenuItem.Text = "MES Setting";
            this.MesSettingToolStripMenuItem.Click += new System.EventHandler(this.MesSettingToolStripMenuItem_Click);
            // 
            // CognexSettingToolStripMenuItem
            // 
            this.CognexSettingToolStripMenuItem.Name = "CognexSettingToolStripMenuItem";
            this.CognexSettingToolStripMenuItem.Size = new System.Drawing.Size(157, 22);
            this.CognexSettingToolStripMenuItem.Text = "Cognex Setting";
            this.CognexSettingToolStripMenuItem.Click += new System.EventHandler(this.CognexSettingToolStripMenuItem_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(487, 24);
            this.menuStrip1.TabIndex = 1019;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.Controls.Add(this.tableLayoutPanel2);
            this.groupBox5.Location = new System.Drawing.Point(8, 29);
            this.groupBox5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox5.Size = new System.Drawing.Size(472, 297);
            this.groupBox5.TabIndex = 1029;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Data";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.tableLayoutPanel2.Controls.Add(this.label4, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtSubBarcode2, 1, 8);
            this.tableLayoutPanel2.Controls.Add(this.txtSubBarcode1, 1, 7);
            this.tableLayoutPanel2.Controls.Add(this.txtMainBarcode, 1, 6);
            this.tableLayoutPanel2.Controls.Add(this.txtAlarm, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.txtSide, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.btnRemoveAlarm, 2, 3);
            this.tableLayoutPanel2.Controls.Add(this.txtScannerStatus, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.txtEquipmentId, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.label8, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.label6, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label7, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.txtDateTime, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label11, 0, 7);
            this.tableLayoutPanel2.Controls.Add(this.label12, 0, 8);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.txtMesStatus, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 4);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 20);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 9;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(466, 273);
            this.tableLayoutPanel2.TabIndex = 1039;
            // 
            // txtAlarm
            // 
            this.txtAlarm.BackColor = System.Drawing.Color.DimGray;
            this.txtAlarm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAlarm.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlarm.ForeColor = System.Drawing.Color.White;
            this.txtAlarm.Location = new System.Drawing.Point(143, 93);
            this.txtAlarm.Name = "txtAlarm";
            this.txtAlarm.ReadOnly = true;
            this.txtAlarm.Size = new System.Drawing.Size(240, 29);
            this.txtAlarm.TabIndex = 1029;
            this.txtAlarm.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnRemoveAlarm
            // 
            this.btnRemoveAlarm.BackColor = System.Drawing.Color.White;
            this.btnRemoveAlarm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveAlarm.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveAlarm.Location = new System.Drawing.Point(389, 93);
            this.btnRemoveAlarm.Name = "btnRemoveAlarm";
            this.btnRemoveAlarm.Size = new System.Drawing.Size(74, 24);
            this.btnRemoveAlarm.TabIndex = 1030;
            this.btnRemoveAlarm.Text = "Clear";
            this.btnRemoveAlarm.UseVisualStyleBackColor = false;
            this.btnRemoveAlarm.Click += new System.EventHandler(this.btnRemoveAlarm_Click);
            // 
            // txtScannerStatus
            // 
            this.txtScannerStatus.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel2.SetColumnSpan(this.txtScannerStatus, 2);
            this.txtScannerStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtScannerStatus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtScannerStatus.ForeColor = System.Drawing.Color.White;
            this.txtScannerStatus.Location = new System.Drawing.Point(143, 63);
            this.txtScannerStatus.Name = "txtScannerStatus";
            this.txtScannerStatus.ReadOnly = true;
            this.txtScannerStatus.Size = new System.Drawing.Size(320, 29);
            this.txtScannerStatus.TabIndex = 1031;
            this.txtScannerStatus.Text = "Status";
            this.txtScannerStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label8
            // 
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(3, 60);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(134, 29);
            this.label8.TabIndex = 1032;
            this.label8.Text = "Scanner Status";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(134, 29);
            this.label6.TabIndex = 1030;
            this.label6.Text = "Alarm";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(215, 93);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(94, 34);
            this.btnSave.TabIndex = 1012;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.tableLayoutPanel1);
            this.groupBox3.Location = new System.Drawing.Point(8, 333);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(472, 152);
            this.groupBox3.TabIndex = 1013;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Setting";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 5;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82F));
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label15, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtAlarmLogPath, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtXmlFileSavePath, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtLogPath, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnSave, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.label5, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnXmlFileSavePath, 4, 0);
            this.tableLayoutPanel1.Controls.Add(this.btntxtAlarmLogPathSet, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnLogPathSet, 4, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 19);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(466, 130);
            this.tableLayoutPanel1.TabIndex = 1038;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.chkUseLog);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 63);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.panel1.Size = new System.Drawing.Size(134, 24);
            this.panel1.TabIndex = 1039;
            // 
            // label15
            // 
            this.label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label15.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(3, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(134, 29);
            this.label15.TabIndex = 1018;
            this.label15.Text = "Xml File Save Path";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtAlarmLogPath
            // 
            this.txtAlarmLogPath.BackColor = System.Drawing.Color.DimGray;
            this.tableLayoutPanel1.SetColumnSpan(this.txtAlarmLogPath, 3);
            this.txtAlarmLogPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtAlarmLogPath.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAlarmLogPath.ForeColor = System.Drawing.Color.White;
            this.txtAlarmLogPath.Location = new System.Drawing.Point(143, 33);
            this.txtAlarmLogPath.Name = "txtAlarmLogPath";
            this.txtAlarmLogPath.ReadOnly = true;
            this.txtAlarmLogPath.Size = new System.Drawing.Size(238, 29);
            this.txtAlarmLogPath.TabIndex = 1035;
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(3, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 29);
            this.label5.TabIndex = 1037;
            this.label5.Text = "Alarm Log Path";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btntxtAlarmLogPathSet
            // 
            this.btntxtAlarmLogPathSet.BackColor = System.Drawing.Color.White;
            this.btntxtAlarmLogPathSet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btntxtAlarmLogPathSet.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btntxtAlarmLogPathSet.Location = new System.Drawing.Point(387, 33);
            this.btntxtAlarmLogPathSet.Name = "btntxtAlarmLogPathSet";
            this.btntxtAlarmLogPathSet.Size = new System.Drawing.Size(74, 24);
            this.btntxtAlarmLogPathSet.TabIndex = 1036;
            this.btntxtAlarmLogPathSet.Text = "Set";
            this.btntxtAlarmLogPathSet.UseVisualStyleBackColor = false;
            this.btntxtAlarmLogPathSet.Click += new System.EventHandler(this.btntxtAlarmLogPathSet_Click);
            // 
            // IljinView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(487, 1002);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.Black;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(503, 1030);
            this.Name = "IljinView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Iljin Electronics MES";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.IljinView_FormClosing);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.cmsLog.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDateTime;
        private System.Windows.Forms.TextBox txtMainBarcode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtSubBarcode2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtSubBarcode1;
        private System.Windows.Forms.Button btnXmlFileSavePath;
        private System.Windows.Forms.TextBox txtXmlFileSavePath;
        private System.Windows.Forms.TextBox txtEquipmentId;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSide;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMesStatus;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ToolStripMenuItem settingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem MesSettingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CognexSettingToolStripMenuItem;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox txtAlarm;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnRemoveAlarm;
        private System.Windows.Forms.TextBox txtScannerStatus;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnLogPathSet;
        private System.Windows.Forms.TextBox txtLogPath;
        private System.Windows.Forms.CheckBox chkUseLog;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btntxtAlarmLogPathSet;
        private System.Windows.Forms.TextBox txtAlarmLogPath;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ContextMenuStrip cmsLog;
        private System.Windows.Forms.ToolStripMenuItem tsmLogClear;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}

