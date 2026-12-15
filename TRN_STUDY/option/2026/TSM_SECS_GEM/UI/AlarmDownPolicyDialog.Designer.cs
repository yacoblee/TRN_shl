namespace TsmStandardSecsGem.UI
{
    partial class AlarmDownPolicyDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.layoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.lblDescription = new System.Windows.Forms.Label();
            this.levelPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.lblLevels = new System.Windows.Forms.Label();
            this.chkLevel1 = new System.Windows.Forms.CheckBox();
            this.chkLevel2 = new System.Windows.Forms.CheckBox();
            this.chkLevel3 = new System.Windows.Forms.CheckBox();
            this.chkLevel4 = new System.Windows.Forms.CheckBox();
            this.filterPanel = new System.Windows.Forms.TableLayoutPanel();
            this.lblFilter = new System.Windows.Forms.Label();
            this.txtFilter = new System.Windows.Forms.TextBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.gridAlarms = new System.Windows.Forms.DataGridView();
            this.colAdditionalDown = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colAlarmId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAlarmText = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMmiLevel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colActive = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEffectiveRule = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.layoutMain.SuspendLayout();
            this.levelPanel.SuspendLayout();
            this.filterPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridAlarms)).BeginInit();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // layoutMain
            //
            this.layoutMain.ColumnCount = 1;
            this.layoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.Controls.Add(this.lblDescription, 0, 0);
            this.layoutMain.Controls.Add(this.levelPanel, 0, 1);
            this.layoutMain.Controls.Add(this.filterPanel, 0, 2);
            this.layoutMain.Controls.Add(this.gridAlarms, 0, 3);
            this.layoutMain.Controls.Add(this.buttonPanel, 0, 4);
            this.layoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutMain.Location = new System.Drawing.Point(12, 12);
            this.layoutMain.Name = "layoutMain";
            this.layoutMain.RowCount = 5;
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.layoutMain.Size = new System.Drawing.Size(956, 596);
            this.layoutMain.TabIndex = 0;
            //
            // lblDescription
            //
            this.lblDescription.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDescription.Location = new System.Drawing.Point(3, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(950, 48);
            this.lblDescription.TabIndex = 0;
            this.lblDescription.Text = "MMI Level 3 and Level 4 alarms always report equipment DOWN. Optional levels and selected source alarm IDs are additive.";
            this.lblDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // levelPanel
            //
            this.levelPanel.Controls.Add(this.lblLevels);
            this.levelPanel.Controls.Add(this.chkLevel1);
            this.levelPanel.Controls.Add(this.chkLevel2);
            this.levelPanel.Controls.Add(this.chkLevel3);
            this.levelPanel.Controls.Add(this.chkLevel4);
            this.levelPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.levelPanel.Location = new System.Drawing.Point(0, 48);
            this.levelPanel.Margin = new System.Windows.Forms.Padding(0);
            this.levelPanel.Name = "levelPanel";
            this.levelPanel.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.levelPanel.Size = new System.Drawing.Size(956, 42);
            this.levelPanel.TabIndex = 1;
            //
            // lblLevels
            //
            this.lblLevels.AutoSize = true;
            this.lblLevels.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLevels.Margin = new System.Windows.Forms.Padding(3, 4, 16, 0);
            this.lblLevels.Name = "lblLevels";
            this.lblLevels.Size = new System.Drawing.Size(145, 20);
            this.lblLevels.TabIndex = 0;
            this.lblLevels.Text = "DOWN alarm levels";
            //
            // chkLevel1
            //
            this.chkLevel1.AutoSize = true;
            this.chkLevel1.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.chkLevel1.Name = "chkLevel1";
            this.chkLevel1.Size = new System.Drawing.Size(86, 24);
            this.chkLevel1.TabIndex = 1;
            this.chkLevel1.Text = "Level 1";
            this.chkLevel1.UseVisualStyleBackColor = true;
            this.chkLevel1.CheckedChanged += new System.EventHandler(this.chkOptionalLevel_CheckedChanged);
            //
            // chkLevel2
            //
            this.chkLevel2.AutoSize = true;
            this.chkLevel2.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.chkLevel2.Name = "chkLevel2";
            this.chkLevel2.Size = new System.Drawing.Size(86, 24);
            this.chkLevel2.TabIndex = 2;
            this.chkLevel2.Text = "Level 2";
            this.chkLevel2.UseVisualStyleBackColor = true;
            this.chkLevel2.CheckedChanged += new System.EventHandler(this.chkOptionalLevel_CheckedChanged);
            //
            // chkLevel3
            //
            this.chkLevel3.AutoSize = true;
            this.chkLevel3.Checked = true;
            this.chkLevel3.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLevel3.Enabled = false;
            this.chkLevel3.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.chkLevel3.Name = "chkLevel3";
            this.chkLevel3.Size = new System.Drawing.Size(86, 24);
            this.chkLevel3.TabIndex = 3;
            this.chkLevel3.Text = "Level 3";
            this.chkLevel3.UseVisualStyleBackColor = true;
            //
            // chkLevel4
            //
            this.chkLevel4.AutoSize = true;
            this.chkLevel4.Checked = true;
            this.chkLevel4.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkLevel4.Enabled = false;
            this.chkLevel4.Margin = new System.Windows.Forms.Padding(3, 3, 18, 3);
            this.chkLevel4.Name = "chkLevel4";
            this.chkLevel4.Size = new System.Drawing.Size(86, 24);
            this.chkLevel4.TabIndex = 4;
            this.chkLevel4.Text = "Level 4";
            this.chkLevel4.UseVisualStyleBackColor = true;
            //
            // filterPanel
            //
            this.filterPanel.ColumnCount = 4;
            this.filterPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.filterPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.filterPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 92F));
            this.filterPanel.Controls.Add(this.lblFilter, 0, 0);
            this.filterPanel.Controls.Add(this.txtFilter, 1, 0);
            this.filterPanel.Controls.Add(this.lblCount, 2, 0);
            this.filterPanel.Controls.Add(this.btnRefresh, 3, 0);
            this.filterPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filterPanel.Location = new System.Drawing.Point(0, 90);
            this.filterPanel.Margin = new System.Windows.Forms.Padding(0);
            this.filterPanel.Name = "filterPanel";
            this.filterPanel.RowCount = 1;
            this.filterPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filterPanel.Size = new System.Drawing.Size(956, 40);
            this.filterPanel.TabIndex = 2;
            //
            // lblFilter
            //
            this.lblFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFilter.Location = new System.Drawing.Point(3, 0);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(54, 40);
            this.lblFilter.TabIndex = 0;
            this.lblFilter.Text = "Filter";
            this.lblFilter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtFilter
            //
            this.txtFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtFilter.Location = new System.Drawing.Point(63, 6);
            this.txtFilter.Margin = new System.Windows.Forms.Padding(3, 6, 8, 6);
            this.txtFilter.Name = "txtFilter";
            this.txtFilter.Size = new System.Drawing.Size(673, 27);
            this.txtFilter.TabIndex = 1;
            this.txtFilter.TextChanged += new System.EventHandler(this.txtFilter_TextChanged);
            //
            // lblCount
            //
            this.lblCount.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCount.Location = new System.Drawing.Point(747, 0);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(114, 40);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "0 / 0 alarms";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnRefresh
            //
            this.btnRefresh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRefresh.Location = new System.Drawing.Point(867, 4);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(86, 32);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // gridAlarms
            //
            this.gridAlarms.AllowUserToAddRows = false;
            this.gridAlarms.AllowUserToDeleteRows = false;
            this.gridAlarms.AllowUserToResizeRows = false;
            this.gridAlarms.BackgroundColor = System.Drawing.SystemColors.Window;
            this.gridAlarms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridAlarms.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAdditionalDown,
            this.colAlarmId,
            this.colAlarmText,
            this.colMmiLevel,
            this.colActive,
            this.colEffectiveRule});
            this.gridAlarms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridAlarms.Location = new System.Drawing.Point(3, 133);
            this.gridAlarms.MultiSelect = false;
            this.gridAlarms.Name = "gridAlarms";
            this.gridAlarms.RowHeadersVisible = false;
            this.gridAlarms.RowTemplate.Height = 27;
            this.gridAlarms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridAlarms.Size = new System.Drawing.Size(950, 408);
            this.gridAlarms.TabIndex = 3;
            this.gridAlarms.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridAlarms_CellValueChanged);
            this.gridAlarms.CurrentCellDirtyStateChanged += new System.EventHandler(this.gridAlarms_CurrentCellDirtyStateChanged);
            //
            // colAdditionalDown
            //
            this.colAdditionalDown.HeaderText = "Additional DOWN";
            this.colAdditionalDown.MinimumWidth = 90;
            this.colAdditionalDown.Name = "colAdditionalDown";
            this.colAdditionalDown.Width = 110;
            //
            // colAlarmId
            //
            this.colAlarmId.HeaderText = "ID";
            this.colAlarmId.Name = "colAlarmId";
            this.colAlarmId.ReadOnly = true;
            this.colAlarmId.Width = 62;
            //
            // colAlarmText
            //
            this.colAlarmText.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colAlarmText.HeaderText = "MMI Alarm Text";
            this.colAlarmText.MinimumWidth = 260;
            this.colAlarmText.Name = "colAlarmText";
            this.colAlarmText.ReadOnly = true;
            //
            // colMmiLevel
            //
            this.colMmiLevel.HeaderText = "MMI Level";
            this.colMmiLevel.Name = "colMmiLevel";
            this.colMmiLevel.ReadOnly = true;
            this.colMmiLevel.Width = 86;
            //
            // colActive
            //
            this.colActive.HeaderText = "Active";
            this.colActive.Name = "colActive";
            this.colActive.ReadOnly = true;
            this.colActive.Width = 62;
            //
            // colEffectiveRule
            //
            this.colEffectiveRule.HeaderText = "Effective DOWN Rule";
            this.colEffectiveRule.Name = "colEffectiveRule";
            this.colEffectiveRule.ReadOnly = true;
            this.colEffectiveRule.Width = 138;
            //
            // buttonPanel
            //
            this.buttonPanel.Controls.Add(this.btnCancel);
            this.buttonPanel.Controls.Add(this.btnOK);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.buttonPanel.Location = new System.Drawing.Point(0, 544);
            this.buttonPanel.Margin = new System.Windows.Forms.Padding(0);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.buttonPanel.Size = new System.Drawing.Size(956, 52);
            this.buttonPanel.TabIndex = 4;
            //
            // btnCancel
            //
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(828, 11);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(125, 34);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // btnOK
            //
            this.btnOK.Location = new System.Drawing.Point(697, 11);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(125, 34);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            //
            // AlarmDownPolicyDialog
            //
            this.AcceptButton = this.btnOK;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(980, 620);
            this.Controls.Add(this.layoutMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(800, 520);
            this.Name = "AlarmDownPolicyDialog";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Equipment DOWN Alarm Policy";
            this.layoutMain.ResumeLayout(false);
            this.levelPanel.ResumeLayout(false);
            this.levelPanel.PerformLayout();
            this.filterPanel.ResumeLayout(false);
            this.filterPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridAlarms)).EndInit();
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel layoutMain;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.FlowLayoutPanel levelPanel;
        private System.Windows.Forms.Label lblLevels;
        private System.Windows.Forms.CheckBox chkLevel1;
        private System.Windows.Forms.CheckBox chkLevel2;
        private System.Windows.Forms.CheckBox chkLevel3;
        private System.Windows.Forms.CheckBox chkLevel4;
        private System.Windows.Forms.TableLayoutPanel filterPanel;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.TextBox txtFilter;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView gridAlarms;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colAdditionalDown;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAlarmText;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMmiLevel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEffectiveRule;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
    }
}
