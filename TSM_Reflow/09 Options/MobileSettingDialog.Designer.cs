namespace TSM_Reflow.opt.TMS
{
    partial class MobileSettingDialog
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
            this.uiTableLayoutPanel4 = new CustomControls.UiTablelayoutPanel();
            this.uiPortLabel = new CustomControls.UiLabel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiDisconnectButton = new System.Windows.Forms.Button();
            this.uiPortText = new System.Windows.Forms.TextBox();
            this.uiTableLayoutPanel3 = new CustomControls.UiTablelayoutPanel();
            this.uiReflowIPLabel = new CustomControls.UiLabel();
            this.uiReflowIpAddressDisplay = new System.Windows.Forms.Label();
            this.uiTablelayoutPanel1.SuspendLayout();
            this.uiTablelayoutPanel2.SuspendLayout();
            this.uiTableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.uiTableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiTablelayoutPanel1
            // 
            this.uiTablelayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiTablelayoutPanel1.ColumnCount = 1;
            this.uiTablelayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTablelayoutPanel1.Controls.Add(this.uiTablelayoutPanel2, 0, 3);
            this.uiTablelayoutPanel1.Controls.Add(this.uiTableLayoutPanel4, 0, 1);
            this.uiTablelayoutPanel1.Controls.Add(this.uiTableLayoutPanel3, 0, 0);
            this.uiTablelayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTablelayoutPanel1.Font = new System.Drawing.Font("Malgun Gothic", 9F);
            this.uiTablelayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiTablelayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.uiTablelayoutPanel1.Name = "uiTablelayoutPanel1";
            this.uiTablelayoutPanel1.RowCount = 4;
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.uiTablelayoutPanel1.Size = new System.Drawing.Size(322, 96);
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
            this.uiTablelayoutPanel2.Font = new System.Drawing.Font("Malgun Gothic", 9F);
            this.uiTablelayoutPanel2.Location = new System.Drawing.Point(0, 70);
            this.uiTablelayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.uiTablelayoutPanel2.Name = "uiTablelayoutPanel2";
            this.uiTablelayoutPanel2.RowCount = 1;
            this.uiTablelayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTablelayoutPanel2.Size = new System.Drawing.Size(322, 30);
            this.uiTablelayoutPanel2.TabIndex = 0;
            // 
            // uiApplyButton
            // 
            this.uiApplyButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiApplyButton.BackColor = System.Drawing.SystemColors.ControlLight;
            this.uiApplyButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiApplyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiApplyButton.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiApplyButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.uiApplyButton.Location = new System.Drawing.Point(3, 3);
            this.uiApplyButton.Name = "uiApplyButton";
            this.uiApplyButton.Size = new System.Drawing.Size(155, 24);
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
            this.uiCancelButton.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCancelButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.uiCancelButton.Location = new System.Drawing.Point(164, 3);
            this.uiCancelButton.Name = "uiCancelButton";
            this.uiCancelButton.Size = new System.Drawing.Size(155, 24);
            this.uiCancelButton.TabIndex = 1;
            this.uiCancelButton.Text = "Cancel";
            this.uiCancelButton.UseVisualStyleBackColor = false;
            // 
            // uiTableLayoutPanel4
            // 
            this.uiTableLayoutPanel4.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiTableLayoutPanel4.ColumnCount = 2;
            this.uiTableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.uiTableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel4.Controls.Add(this.uiPortLabel, 0, 0);
            this.uiTableLayoutPanel4.Controls.Add(this.tableLayoutPanel1, 1, 0);
            this.uiTableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTableLayoutPanel4.Font = new System.Drawing.Font("Malgun Gothic", 9F);
            this.uiTableLayoutPanel4.Location = new System.Drawing.Point(0, 30);
            this.uiTableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.uiTableLayoutPanel4.Name = "uiTableLayoutPanel4";
            this.uiTableLayoutPanel4.RowCount = 1;
            this.uiTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel4.Size = new System.Drawing.Size(322, 30);
            this.uiTableLayoutPanel4.TabIndex = 1;
            // 
            // uiPortLabel
            // 
            this.uiPortLabel.AutoSize = true;
            this.uiPortLabel.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.uiPortLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPortLabel.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPortLabel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.uiPortLabel.Location = new System.Drawing.Point(3, 3);
            this.uiPortLabel.Margin = new System.Windows.Forms.Padding(3);
            this.uiPortLabel.Name = "uiPortLabel";
            this.uiPortLabel.Size = new System.Drawing.Size(144, 24);
            this.uiPortLabel.TabIndex = 0;
            this.uiPortLabel.Text = "Port Number";
            this.uiPortLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.uiDisconnectButton, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiPortText, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(150, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(172, 30);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // uiDisconnectButton
            // 
            this.uiDisconnectButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiDisconnectButton.BackColor = System.Drawing.Color.LemonChiffon;
            this.uiDisconnectButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiDisconnectButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiDisconnectButton.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiDisconnectButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.uiDisconnectButton.Location = new System.Drawing.Point(89, 3);
            this.uiDisconnectButton.Name = "uiDisconnectButton";
            this.uiDisconnectButton.Size = new System.Drawing.Size(80, 24);
            this.uiDisconnectButton.TabIndex = 3;
            this.uiDisconnectButton.Text = "Stop";
            this.uiDisconnectButton.UseVisualStyleBackColor = false;
            this.uiDisconnectButton.Click += new System.EventHandler(this.uiDisconnectButton_Click);
            // 
            // uiPortText
            // 
            this.uiPortText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPortText.Location = new System.Drawing.Point(3, 3);
            this.uiPortText.Name = "uiPortText";
            this.uiPortText.Size = new System.Drawing.Size(80, 23);
            this.uiPortText.TabIndex = 2;
            // 
            // uiTableLayoutPanel3
            // 
            this.uiTableLayoutPanel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiTableLayoutPanel3.ColumnCount = 2;
            this.uiTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.uiTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel3.Controls.Add(this.uiReflowIPLabel, 0, 0);
            this.uiTableLayoutPanel3.Controls.Add(this.uiReflowIpAddressDisplay, 1, 0);
            this.uiTableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.uiTableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.uiTableLayoutPanel3.Name = "uiTableLayoutPanel3";
            this.uiTableLayoutPanel3.RowCount = 1;
            this.uiTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTableLayoutPanel3.Size = new System.Drawing.Size(322, 30);
            this.uiTableLayoutPanel3.TabIndex = 2;
            // 
            // uiReflowIPLabel
            // 
            this.uiReflowIPLabel.AutoSize = true;
            this.uiReflowIPLabel.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.uiReflowIPLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiReflowIPLabel.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiReflowIPLabel.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.uiReflowIPLabel.Location = new System.Drawing.Point(3, 3);
            this.uiReflowIPLabel.Margin = new System.Windows.Forms.Padding(3);
            this.uiReflowIPLabel.Name = "uiReflowIPLabel";
            this.uiReflowIPLabel.Size = new System.Drawing.Size(144, 24);
            this.uiReflowIPLabel.TabIndex = 1;
            this.uiReflowIPLabel.Text = "Reflow IP Address";
            this.uiReflowIPLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiReflowIpAddressDisplay
            // 
            this.uiReflowIpAddressDisplay.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiReflowIpAddressDisplay.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiReflowIpAddressDisplay.ForeColor = System.Drawing.Color.ForestGreen;
            this.uiReflowIpAddressDisplay.Location = new System.Drawing.Point(153, 0);
            this.uiReflowIpAddressDisplay.Name = "uiReflowIpAddressDisplay";
            this.uiReflowIpAddressDisplay.Size = new System.Drawing.Size(166, 30);
            this.uiReflowIpAddressDisplay.TabIndex = 2;
            this.uiReflowIpAddressDisplay.Text = "0.0.0.0";
            this.uiReflowIpAddressDisplay.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MobileSettingDialog
            // 
            this.AcceptButton = this.uiApplyButton;
            //this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.CancelButton = this.uiCancelButton;
            this.ClientSize = new System.Drawing.Size(322, 96);
            this.ControlBox = false;
            this.Controls.Add(this.uiTablelayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Gulim", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MobileSettingDialog";
            this.ShowIcon = false;
            this.Text = "SMS Mobile Connection Settings";
            this.TopMost = true;
            this.uiTablelayoutPanel1.ResumeLayout(false);
            this.uiTablelayoutPanel2.ResumeLayout(false);
            this.uiTableLayoutPanel4.ResumeLayout(false);
            this.uiTableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.uiTableLayoutPanel3.ResumeLayout(false);
            this.uiTableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.UiTablelayoutPanel uiTablelayoutPanel1;
        private CustomControls.UiTablelayoutPanel uiTablelayoutPanel2;
        private CustomControls.UiTablelayoutPanel uiTableLayoutPanel3;
        private CustomControls.UiTablelayoutPanel uiTableLayoutPanel4;
        private System.Windows.Forms.Button uiApplyButton;
        private System.Windows.Forms.Button uiCancelButton;
        private CustomControls.UiLabel uiPortLabel;
        private CustomControls.UiLabel uiReflowIPLabel;
        private System.Windows.Forms.Label uiReflowIpAddressDisplay;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button uiDisconnectButton;
        private System.Windows.Forms.TextBox uiPortText;
    }
}