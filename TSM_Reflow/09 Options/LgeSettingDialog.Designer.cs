namespace TSM_Reflow.opt.LGE
{
    partial class LgeSettingDialog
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
            this.uiApplyBtn = new System.Windows.Forms.Button();
            this.uiCancelBtn = new System.Windows.Forms.Button();
            this.uiTablelayoutPanel1 = new CustomControls.UiTablelayoutPanel();
            this.uiIpTbx = new TSM_Reflow.Controls.TInputTextbox();
            this.uiPortTbx = new TSM_Reflow.Controls.TInputTextbox();
            this.uiPcNameTbx = new TSM_Reflow.Controls.TInputTextbox();
            this.uiEqpType = new TSM_Reflow.Controls.TInputTextbox();
            this.uiEqpName = new TSM_Reflow.Controls.TInputTextbox();
            this.uiTablelayoutPanel2 = new CustomControls.UiTablelayoutPanel();
            this.uiLine = new TSM_Reflow.Controls.TInputTextbox();
            this.uiTablelayoutPanel1.SuspendLayout();
            this.uiTablelayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiApplyBtn
            // 
            this.uiApplyBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiApplyBtn.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiApplyBtn.Location = new System.Drawing.Point(140, 3);
            this.uiApplyBtn.Name = "uiApplyBtn";
            this.uiApplyBtn.Size = new System.Drawing.Size(131, 30);
            this.uiApplyBtn.TabIndex = 0;
            this.uiApplyBtn.Text = "Apply";
            this.uiApplyBtn.UseVisualStyleBackColor = true;
            this.uiApplyBtn.Click += new System.EventHandler(this.uiApplyBtn_Click);
            // 
            // uiCancelBtn
            // 
            this.uiCancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.uiCancelBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCancelBtn.Location = new System.Drawing.Point(277, 3);
            this.uiCancelBtn.Name = "uiCancelBtn";
            this.uiCancelBtn.Size = new System.Drawing.Size(133, 30);
            this.uiCancelBtn.TabIndex = 1;
            this.uiCancelBtn.Text = "Cancel";
            this.uiCancelBtn.UseVisualStyleBackColor = true;
            // 
            // uiTablelayoutPanel1
            // 
            this.uiTablelayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiTablelayoutPanel1.ColumnCount = 1;
            this.uiTablelayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTablelayoutPanel1.Controls.Add(this.uiIpTbx, 0, 0);
            this.uiTablelayoutPanel1.Controls.Add(this.uiPortTbx, 0, 1);
            this.uiTablelayoutPanel1.Controls.Add(this.uiPcNameTbx, 0, 2);
            this.uiTablelayoutPanel1.Controls.Add(this.uiEqpType, 0, 3);
            this.uiTablelayoutPanel1.Controls.Add(this.uiEqpName, 0, 4);
            this.uiTablelayoutPanel1.Controls.Add(this.uiTablelayoutPanel2, 0, 6);
            this.uiTablelayoutPanel1.Controls.Add(this.uiLine, 0, 5);
            this.uiTablelayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTablelayoutPanel1.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.uiTablelayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.uiTablelayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.uiTablelayoutPanel1.Name = "uiTablelayoutPanel1";
            this.uiTablelayoutPanel1.RowCount = 7;
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.uiTablelayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.uiTablelayoutPanel1.Size = new System.Drawing.Size(413, 210);
            this.uiTablelayoutPanel1.TabIndex = 0;
            // 
            // uiIpTbx
            // 
            this.uiIpTbx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiIpTbx.Location = new System.Drawing.Point(0, 0);
            this.uiIpTbx.Margin = new System.Windows.Forms.Padding(0);
            this.uiIpTbx.Name = "uiIpTbx";
            this.uiIpTbx.Size = new System.Drawing.Size(413, 29);
            this.uiIpTbx.TabIndex = 0;
            this.uiIpTbx.Text = "IP";
            this.uiIpTbx.Value = "";
            // 
            // uiPortTbx
            // 
            this.uiPortTbx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPortTbx.Location = new System.Drawing.Point(0, 29);
            this.uiPortTbx.Margin = new System.Windows.Forms.Padding(0);
            this.uiPortTbx.Name = "uiPortTbx";
            this.uiPortTbx.Size = new System.Drawing.Size(413, 29);
            this.uiPortTbx.TabIndex = 0;
            this.uiPortTbx.Text = "Port";
            this.uiPortTbx.Value = "";
            // 
            // uiPcNameTbx
            // 
            this.uiPcNameTbx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPcNameTbx.Location = new System.Drawing.Point(0, 58);
            this.uiPcNameTbx.Margin = new System.Windows.Forms.Padding(0);
            this.uiPcNameTbx.Name = "uiPcNameTbx";
            this.uiPcNameTbx.Size = new System.Drawing.Size(413, 29);
            this.uiPcNameTbx.TabIndex = 0;
            this.uiPcNameTbx.Text = "PC Name";
            this.uiPcNameTbx.Value = "";
            // 
            // uiEqpType
            // 
            this.uiEqpType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiEqpType.Location = new System.Drawing.Point(0, 87);
            this.uiEqpType.Margin = new System.Windows.Forms.Padding(0);
            this.uiEqpType.Name = "uiEqpType";
            this.uiEqpType.Size = new System.Drawing.Size(413, 29);
            this.uiEqpType.TabIndex = 0;
            this.uiEqpType.Text = "Equipment Type";
            this.uiEqpType.Value = "";
            // 
            // uiEqpName
            // 
            this.uiEqpName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiEqpName.Location = new System.Drawing.Point(0, 116);
            this.uiEqpName.Margin = new System.Windows.Forms.Padding(0);
            this.uiEqpName.Name = "uiEqpName";
            this.uiEqpName.Size = new System.Drawing.Size(413, 29);
            this.uiEqpName.TabIndex = 0;
            this.uiEqpName.Text = "Equipment Name";
            this.uiEqpName.Value = "";
            // 
            // uiTablelayoutPanel2
            // 
            this.uiTablelayoutPanel2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiTablelayoutPanel2.ColumnCount = 3;
            this.uiTablelayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiTablelayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiTablelayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiTablelayoutPanel2.Controls.Add(this.uiApplyBtn, 1, 0);
            this.uiTablelayoutPanel2.Controls.Add(this.uiCancelBtn, 2, 0);
            this.uiTablelayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTablelayoutPanel2.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.uiTablelayoutPanel2.Location = new System.Drawing.Point(0, 174);
            this.uiTablelayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.uiTablelayoutPanel2.Name = "uiTablelayoutPanel2";
            this.uiTablelayoutPanel2.RowCount = 1;
            this.uiTablelayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiTablelayoutPanel2.Size = new System.Drawing.Size(413, 36);
            this.uiTablelayoutPanel2.TabIndex = 1;
            // 
            // uiLine
            // 
            this.uiLine.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLine.Location = new System.Drawing.Point(0, 145);
            this.uiLine.Margin = new System.Windows.Forms.Padding(0);
            this.uiLine.Name = "uiLine";
            this.uiLine.Size = new System.Drawing.Size(413, 29);
            this.uiLine.TabIndex = 2;
            this.uiLine.Text = "Line No.";
            this.uiLine.Value = "";
            // 
            // LgeSettingDialog
            // 
            this.AcceptButton = this.uiApplyBtn;
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.uiCancelBtn;
            this.ClientSize = new System.Drawing.Size(413, 210);
            this.ControlBox = false;
            this.Controls.Add(this.uiTablelayoutPanel1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "LgeSettingDialog";
            this.Text = "LGE Setting Dialog";
            this.uiTablelayoutPanel1.ResumeLayout(false);
            this.uiTablelayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private CustomControls.UiTablelayoutPanel uiTablelayoutPanel1;
        private Controls.TInputTextbox uiIpTbx;
        private Controls.TInputTextbox uiPortTbx;
        private Controls.TInputTextbox uiPcNameTbx;
        private Controls.TInputTextbox uiEqpType;
        private Controls.TInputTextbox uiEqpName;
        private CustomControls.UiTablelayoutPanel uiTablelayoutPanel2;
        private System.Windows.Forms.Button uiApplyBtn;
        private System.Windows.Forms.Button uiCancelBtn;
        private Controls.TInputTextbox uiLine;
    }
}