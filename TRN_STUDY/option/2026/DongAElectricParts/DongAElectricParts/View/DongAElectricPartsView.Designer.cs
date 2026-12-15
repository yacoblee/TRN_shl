namespace DongAElectricParts
{
    partial class DongAElectricPartsView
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.LblMesUsed = new System.Windows.Forms.Label();
            this.LblScannerUsed = new System.Windows.Forms.Label();
            this.LblScannerConnectState = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.settingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.BtnManualBarcodeInput = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.BtnRescan = new System.Windows.Forms.Button();
            this.LblModelCode = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.LblMesUsed);
            this.groupBox2.Controls.Add(this.LblScannerUsed);
            this.groupBox2.Controls.Add(this.LblScannerConnectState);
            this.groupBox2.Location = new System.Drawing.Point(12, 27);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(10);
            this.groupBox2.Size = new System.Drawing.Size(410, 201);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "MES";
            // 
            // LblMesUsed
            // 
            this.LblMesUsed.BackColor = System.Drawing.Color.LightCoral;
            this.LblMesUsed.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblMesUsed.Location = new System.Drawing.Point(14, 29);
            this.LblMesUsed.Margin = new System.Windows.Forms.Padding(3);
            this.LblMesUsed.Name = "LblMesUsed";
            this.LblMesUsed.Size = new System.Drawing.Size(384, 49);
            this.LblMesUsed.TabIndex = 2;
            this.LblMesUsed.Text = "MES NOT USED";
            this.LblMesUsed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblScannerUsed
            // 
            this.LblScannerUsed.BackColor = System.Drawing.Color.LightCoral;
            this.LblScannerUsed.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblScannerUsed.Location = new System.Drawing.Point(14, 84);
            this.LblScannerUsed.Margin = new System.Windows.Forms.Padding(3);
            this.LblScannerUsed.Name = "LblScannerUsed";
            this.LblScannerUsed.Size = new System.Drawing.Size(384, 49);
            this.LblScannerUsed.TabIndex = 1;
            this.LblScannerUsed.Text = "SCANNER NOT USED";
            this.LblScannerUsed.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblScannerConnectState
            // 
            this.LblScannerConnectState.BackColor = System.Drawing.Color.LightCoral;
            this.LblScannerConnectState.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblScannerConnectState.Location = new System.Drawing.Point(15, 140);
            this.LblScannerConnectState.Margin = new System.Windows.Forms.Padding(3);
            this.LblScannerConnectState.Name = "LblScannerConnectState";
            this.LblScannerConnectState.Size = new System.Drawing.Size(384, 49);
            this.LblScannerConnectState.TabIndex = 1;
            this.LblScannerConnectState.Text = "SCANNER DISCONNECTED";
            this.LblScannerConnectState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.dgvLog);
            this.groupBox1.Location = new System.Drawing.Point(12, 442);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(413, 488);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Log";
            // 
            // dgvLog
            // 
            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.AllowUserToDeleteRows = false;
            this.dgvLog.AllowUserToResizeRows = false;
            this.dgvLog.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLog.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLog.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column3,
            this.Column5});
            this.dgvLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLog.Location = new System.Drawing.Point(3, 19);
            this.dgvLog.MultiSelect = false;
            this.dgvLog.Name = "dgvLog";
            this.dgvLog.ReadOnly = true;
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLog.Size = new System.Drawing.Size(407, 466);
            this.dgvLog.TabIndex = 36;
            // 
            // Column3
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.Column3.DefaultCellStyle = dataGridViewCellStyle5;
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
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.Column5.DefaultCellStyle = dataGridViewCellStyle6;
            this.Column5.FillWeight = 44.15584F;
            this.Column5.HeaderText = "Text";
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.settingToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(438, 24);
            this.menuStrip1.TabIndex = 15;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // settingToolStripMenuItem
            // 
            this.settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            this.settingToolStripMenuItem.Size = new System.Drawing.Size(57, 20);
            this.settingToolStripMenuItem.Text = "Setting";
            this.settingToolStripMenuItem.Click += new System.EventHandler(this.settingToolStripMenuItem_Click);
            // 
            // BtnManualBarcodeInput
            // 
            this.BtnManualBarcodeInput.Location = new System.Drawing.Point(13, 29);
            this.BtnManualBarcodeInput.Name = "BtnManualBarcodeInput";
            this.BtnManualBarcodeInput.Size = new System.Drawing.Size(384, 49);
            this.BtnManualBarcodeInput.TabIndex = 2;
            this.BtnManualBarcodeInput.Text = "Manual Barcode Input";
            this.BtnManualBarcodeInput.UseVisualStyleBackColor = true;
            this.BtnManualBarcodeInput.Click += new System.EventHandler(this.BtnManualBarcodeInput_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.BtnManualBarcodeInput);
            this.groupBox4.Controls.Add(this.BtnRescan);
            this.groupBox4.Controls.Add(this.LblModelCode);
            this.groupBox4.Location = new System.Drawing.Point(12, 234);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(10);
            this.groupBox4.Size = new System.Drawing.Size(410, 202);
            this.groupBox4.TabIndex = 17;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "BARCODE";
            // 
            // BtnRescan
            // 
            this.BtnRescan.Location = new System.Drawing.Point(13, 84);
            this.BtnRescan.Name = "BtnRescan";
            this.BtnRescan.Size = new System.Drawing.Size(384, 49);
            this.BtnRescan.TabIndex = 2;
            this.BtnRescan.Text = "Rescan";
            this.BtnRescan.UseVisualStyleBackColor = true;
            this.BtnRescan.Click += new System.EventHandler(this.BtnRescan_Click);
            // 
            // LblModelCode
            // 
            this.LblModelCode.BackColor = System.Drawing.Color.Black;
            this.LblModelCode.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblModelCode.ForeColor = System.Drawing.Color.Yellow;
            this.LblModelCode.Location = new System.Drawing.Point(13, 139);
            this.LblModelCode.Margin = new System.Windows.Forms.Padding(3);
            this.LblModelCode.Name = "LblModelCode";
            this.LblModelCode.Size = new System.Drawing.Size(384, 49);
            this.LblModelCode.TabIndex = 1;
            this.LblModelCode.Text = "Model Code";
            this.LblModelCode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DongAElectricPartsView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(438, 942);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "DongAElectricPartsView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "DongAElectricParts MES";
            this.Load += new System.EventHandler(this.DongAElectricPartsView_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label LblScannerUsed;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem settingToolStripMenuItem;
        private System.Windows.Forms.Label LblScannerConnectState;
        private System.Windows.Forms.Button BtnManualBarcodeInput;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Button BtnRescan;
        private System.Windows.Forms.Label LblModelCode;
        private System.Windows.Forms.Label LblMesUsed;
    }
}

