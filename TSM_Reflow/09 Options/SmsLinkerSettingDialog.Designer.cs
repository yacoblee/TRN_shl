namespace TSM_Reflow.opt.RMS
{
    partial class SmsLinkerSettingDialog
    {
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
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.uiTablelayoutPanel1 = new CustomControls.UiTablelayoutPanel();
            this.uiTablelayoutPanel2 = new CustomControls.UiTablelayoutPanel();
            this.uiApplyButton = new System.Windows.Forms.Button();
            this.uiCancelButton = new System.Windows.Forms.Button();
            this.uiTablelayoutPanel3 = new CustomControls.UiTablelayoutPanel();
            this.uiPortLabel = new CustomControls.UiLabel();
            this.uiLabel1 = new CustomControls.UiLabel();
            this.uiAddressDisplay = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiPortText = new System.Windows.Forms.TextBox();
            this.uiRestartButton = new System.Windows.Forms.Button();
            this.lblServerIP = new CustomControls.UiLabel();
            this.txtServerIP = new System.Windows.Forms.TextBox();
            this.uiTablelayoutPanel1.SuspendLayout();
            this.uiTablelayoutPanel2.SuspendLayout();
            this.uiTablelayoutPanel3.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiTablelayoutPanel1
            // 
            this.uiTablelayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiTablelayoutPanel1.ColumnCount = 1;
            this.uiTablelayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTablelayoutPanel1.Controls.Add(this.uiTablelayoutPanel2, 0, 2);
            this.uiTablelayoutPanel1.Controls.Add(this.uiTablelayoutPanel3, 0, 0);
            this.uiTablelayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTablelayoutPanel1.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.uiTablelayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiTablelayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.uiTablelayoutPanel1.Name = "uiTablelayoutPanel1";
            this.uiTablelayoutPanel1.RowCount = 3;
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.uiTablelayoutPanel1.Size = new System.Drawing.Size(326, 129);
            this.uiTablelayoutPanel1.TabIndex = 0;
            // 
            // uiTablelayoutPanel2
            // 
            this.uiTablelayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiTablelayoutPanel2.ColumnCount = 2;
            this.uiTablelayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTablelayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.uiTablelayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTablelayoutPanel2.Controls.Add(this.uiApplyButton, 0, 0);
            this.uiTablelayoutPanel2.Controls.Add(this.uiCancelButton, 1, 0);
            this.uiTablelayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTablelayoutPanel2.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.uiTablelayoutPanel2.Location = new System.Drawing.Point(0, 100);
            this.uiTablelayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.uiTablelayoutPanel2.Name = "uiTablelayoutPanel2";
            this.uiTablelayoutPanel2.RowCount = 1;
            this.uiTablelayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTablelayoutPanel2.Size = new System.Drawing.Size(326, 30);
            this.uiTablelayoutPanel2.TabIndex = 0;
            // 
            // uiApplyButton
            // 
            this.uiApplyButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiApplyButton.BackColor = System.Drawing.SystemColors.ControlLight;
            this.uiApplyButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiApplyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiApplyButton.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiApplyButton.Location = new System.Drawing.Point(3, 3);
            this.uiApplyButton.Name = "uiApplyButton";
            this.uiApplyButton.Size = new System.Drawing.Size(157, 24);
            this.uiApplyButton.TabIndex = 0;
            this.uiApplyButton.Text = "Apply";
            this.uiApplyButton.UseVisualStyleBackColor = false;
            this.uiApplyButton.Click += new System.EventHandler(this.uiApplyButton_Click);
            // 
            // uiCancelButton
            // 
            this.uiCancelButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiCancelButton.BackColor = System.Drawing.SystemColors.ControlLight;
            this.uiCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.uiCancelButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiCancelButton.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCancelButton.Location = new System.Drawing.Point(166, 3);
            this.uiCancelButton.Name = "uiCancelButton";
            this.uiCancelButton.Size = new System.Drawing.Size(157, 24);
            this.uiCancelButton.TabIndex = 1;
            this.uiCancelButton.Text = "Cancel";
            this.uiCancelButton.UseVisualStyleBackColor = false;
            // 
            // uiTablelayoutPanel3
            // 
            this.uiTablelayoutPanel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiTablelayoutPanel3.ColumnCount = 2;
            this.uiTablelayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.uiTablelayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTablelayoutPanel3.Controls.Add(this.lblServerIP, 0, 2);
            this.uiTablelayoutPanel3.Controls.Add(this.uiPortLabel, 0, 1);
            this.uiTablelayoutPanel3.Controls.Add(this.uiLabel1, 0, 0);
            this.uiTablelayoutPanel3.Controls.Add(this.uiAddressDisplay, 1, 0);
            this.uiTablelayoutPanel3.Controls.Add(this.tableLayoutPanel1, 1, 1);
            this.uiTablelayoutPanel3.Controls.Add(this.txtServerIP, 1, 2);
            this.uiTablelayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTablelayoutPanel3.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.uiTablelayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.uiTablelayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.uiTablelayoutPanel3.Name = "uiTablelayoutPanel3";
            this.uiTablelayoutPanel3.RowCount = 3;
            this.uiTablelayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.uiTablelayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.uiTablelayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTablelayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTablelayoutPanel3.Size = new System.Drawing.Size(326, 90);
            this.uiTablelayoutPanel3.TabIndex = 1;
            // 
            // uiPortLabel
            // 
            this.uiPortLabel.AutoSize = true;
            this.uiPortLabel.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.uiPortLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPortLabel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPortLabel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.uiPortLabel.Location = new System.Drawing.Point(3, 33);
            this.uiPortLabel.Margin = new System.Windows.Forms.Padding(3);
            this.uiPortLabel.Name = "uiPortLabel";
            this.uiPortLabel.Size = new System.Drawing.Size(144, 24);
            this.uiPortLabel.TabIndex = 0;
            this.uiPortLabel.Text = "Port Number";
            this.uiPortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLabel1
            // 
            this.uiLabel1.AutoSize = true;
            this.uiLabel1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.uiLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLabel1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.uiLabel1.Location = new System.Drawing.Point(3, 3);
            this.uiLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(144, 24);
            this.uiLabel1.TabIndex = 0;
            this.uiLabel1.Text = "Reflow IP Address";
            this.uiLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiAddressDisplay
            // 
            this.uiAddressDisplay.AutoSize = true;
            this.uiAddressDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiAddressDisplay.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiAddressDisplay.ForeColor = System.Drawing.Color.ForestGreen;
            this.uiAddressDisplay.Location = new System.Drawing.Point(153, 0);
            this.uiAddressDisplay.Name = "uiAddressDisplay";
            this.uiAddressDisplay.Size = new System.Drawing.Size(170, 30);
            this.uiAddressDisplay.TabIndex = 2;
            this.uiAddressDisplay.Text = "0.0.0.0";
            this.uiAddressDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.uiPortText, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiRestartButton, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(150, 30);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(176, 30);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // uiPortText
            // 
            this.uiPortText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPortText.Location = new System.Drawing.Point(3, 3);
            this.uiPortText.Name = "uiPortText";
            this.uiPortText.Size = new System.Drawing.Size(82, 23);
            this.uiPortText.TabIndex = 2;
            // 
            // uiRestartButton
            // 
            this.uiRestartButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiRestartButton.BackColor = System.Drawing.Color.Red;
            this.uiRestartButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiRestartButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiRestartButton.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRestartButton.ForeColor = System.Drawing.Color.Yellow;
            this.uiRestartButton.Location = new System.Drawing.Point(91, 3);
            this.uiRestartButton.Name = "uiRestartButton";
            this.uiRestartButton.Size = new System.Drawing.Size(82, 24);
            this.uiRestartButton.TabIndex = 3;
            this.uiRestartButton.Text = "Restart";
            this.uiRestartButton.UseVisualStyleBackColor = false;
            this.uiRestartButton.Click += new System.EventHandler(this.uiRestartButton_Click);
            // 
            // lblServerIP
            // 
            this.lblServerIP.AutoSize = true;
            this.lblServerIP.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblServerIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblServerIP.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblServerIP.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblServerIP.Location = new System.Drawing.Point(3, 63);
            this.lblServerIP.Margin = new System.Windows.Forms.Padding(3);
            this.lblServerIP.Name = "lblServerIP";
            this.lblServerIP.Size = new System.Drawing.Size(144, 24);
            this.lblServerIP.TabIndex = 4;
            this.lblServerIP.Text = "Server IP";
            this.lblServerIP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtServerIP
            // 
            this.txtServerIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtServerIP.Location = new System.Drawing.Point(153, 63);
            this.txtServerIP.Name = "txtServerIP";
            this.txtServerIP.Size = new System.Drawing.Size(170, 23);
            this.txtServerIP.TabIndex = 5;
            // 
            // SmsLinkerSettingDialog
            // 
            this.AcceptButton = this.uiApplyButton;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.CancelButton = this.uiCancelButton;
            this.ClientSize = new System.Drawing.Size(326, 129);
            this.ControlBox = false;
            this.Controls.Add(this.uiTablelayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("굴림", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SmsLinkerSettingDialog";
            this.ShowIcon = false;
            this.Text = "SMS Connection Settings";
            this.TopMost = true;
            this.uiTablelayoutPanel1.ResumeLayout(false);
            this.uiTablelayoutPanel2.ResumeLayout(false);
            this.uiTablelayoutPanel3.ResumeLayout(false);
            this.uiTablelayoutPanel3.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.UiTablelayoutPanel uiTablelayoutPanel1;
        private CustomControls.UiTablelayoutPanel uiTablelayoutPanel2;
        private System.Windows.Forms.Button uiApplyButton;
        private System.Windows.Forms.Button uiCancelButton;
        private CustomControls.UiTablelayoutPanel uiTablelayoutPanel3;
        private CustomControls.UiLabel uiPortLabel;
        private CustomControls.UiLabel uiLabel1;
        private System.Windows.Forms.Label uiAddressDisplay;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox uiPortText;
        private System.Windows.Forms.Button uiRestartButton;
        private CustomControls.UiLabel lblServerIP;
        private System.Windows.Forms.TextBox txtServerIP;
    }
}