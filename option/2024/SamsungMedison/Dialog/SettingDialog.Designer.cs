namespace SamsungMedison
{
    partial class SettingDialog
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblEnabled = new TsmReference.TLabel();
            this.lblTotalCvw = new TsmReference.TLabel();
            this.lblMinGapBetween1And2Lane = new TsmReference.TLabel();
            this.txtTotalCvw = new TsmReference.TTextBox();
            this.txtMinGapBetween1And2Lane = new TsmReference.TTextBox();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnAccept1 = new TsmReference.UI.BtnAccept();
            this.btnCancel1 = new TsmReference.UI.BtnCancel();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 61.77285F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 38.22715F));
            this.tableLayoutPanel1.Controls.Add(this.lblEnabled, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblTotalCvw, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblMinGapBetween1And2Lane, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.txtTotalCvw, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.txtMinGapBetween1And2Lane, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.chkEnabled, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(21, 22);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(517, 126);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lblEnabled
            // 
            this.lblEnabled.AutoSize = true;
            this.lblEnabled.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblEnabled.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEnabled.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblEnabled.ForeColor = System.Drawing.Color.Black;
            this.lblEnabled.Location = new System.Drawing.Point(4, 4);
            this.lblEnabled.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblEnabled.Name = "lblEnabled";
            this.lblEnabled.Size = new System.Drawing.Size(311, 34);
            this.lblEnabled.TabIndex = 0;
            this.lblEnabled.Text = "사용";
            this.lblEnabled.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTotalCvw
            // 
            this.lblTotalCvw.AutoSize = true;
            this.lblTotalCvw.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblTotalCvw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblTotalCvw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalCvw.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalCvw.ForeColor = System.Drawing.Color.Black;
            this.lblTotalCvw.Location = new System.Drawing.Point(4, 46);
            this.lblTotalCvw.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblTotalCvw.Name = "lblTotalCvw";
            this.lblTotalCvw.Size = new System.Drawing.Size(311, 34);
            this.lblTotalCvw.TabIndex = 1;
            this.lblTotalCvw.Text = "총 컨베이어 폭 (mm)";
            this.lblTotalCvw.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMinGapBetween1And2Lane
            // 
            this.lblMinGapBetween1And2Lane.AutoSize = true;
            this.lblMinGapBetween1And2Lane.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblMinGapBetween1And2Lane.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMinGapBetween1And2Lane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMinGapBetween1And2Lane.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblMinGapBetween1And2Lane.ForeColor = System.Drawing.Color.Black;
            this.lblMinGapBetween1And2Lane.Location = new System.Drawing.Point(4, 88);
            this.lblMinGapBetween1And2Lane.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lblMinGapBetween1And2Lane.Name = "lblMinGapBetween1And2Lane";
            this.lblMinGapBetween1And2Lane.Size = new System.Drawing.Size(311, 34);
            this.lblMinGapBetween1And2Lane.TabIndex = 2;
            this.lblMinGapBetween1And2Lane.Text = "1레인과 2레인 사이의 최소 간격";
            this.lblMinGapBetween1And2Lane.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTotalCvw
            // 
            this.txtTotalCvw.BackColor = System.Drawing.SystemColors.Window;
            this.txtTotalCvw.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            65536});
            this.txtTotalCvw.DecimalPlace = 1;
            this.txtTotalCvw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTotalCvw.Double = 0D;
            this.txtTotalCvw.Float = 0F;
            this.txtTotalCvw.ID = 0;
            this.txtTotalCvw.Int = 0;
            this.txtTotalCvw.IsNumber = true;
            this.txtTotalCvw.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtTotalCvw.Location = new System.Drawing.Point(323, 46);
            this.txtTotalCvw.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTotalCvw.MaxLength = 3;
            this.txtTotalCvw.Name = "txtTotalCvw";
            this.txtTotalCvw.Size = new System.Drawing.Size(190, 28);
            this.txtTotalCvw.TabIndex = 3;
            this.txtTotalCvw.Text = "0.0";
            this.txtTotalCvw.ToolTipDescription = "0.0 ~ 686.0 [mm]";
            this.txtTotalCvw.UCL = new decimal(new int[] {
            686,
            0,
            0,
            0});
            this.txtTotalCvw.Unit = "mm";
            // 
            // txtMinGapBetween1And2Lane
            // 
            this.txtMinGapBetween1And2Lane.BackColor = System.Drawing.SystemColors.Window;
            this.txtMinGapBetween1And2Lane.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            65536});
            this.txtMinGapBetween1And2Lane.DecimalPlace = 1;
            this.txtMinGapBetween1And2Lane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMinGapBetween1And2Lane.Double = 0D;
            this.txtMinGapBetween1And2Lane.Float = 0F;
            this.txtMinGapBetween1And2Lane.ID = 0;
            this.txtMinGapBetween1And2Lane.Int = 0;
            this.txtMinGapBetween1And2Lane.IsNumber = true;
            this.txtMinGapBetween1And2Lane.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtMinGapBetween1And2Lane.Location = new System.Drawing.Point(323, 88);
            this.txtMinGapBetween1And2Lane.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtMinGapBetween1And2Lane.MaxLength = 3;
            this.txtMinGapBetween1And2Lane.Name = "txtMinGapBetween1And2Lane";
            this.txtMinGapBetween1And2Lane.Size = new System.Drawing.Size(190, 28);
            this.txtMinGapBetween1And2Lane.TabIndex = 4;
            this.txtMinGapBetween1And2Lane.Text = "0.0";
            this.txtMinGapBetween1And2Lane.ToolTipDescription = "0.0 ~ 100.0 [mm]";
            this.txtMinGapBetween1And2Lane.UCL = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.txtMinGapBetween1And2Lane.Unit = "mm";
            // 
            // chkEnabled
            // 
            this.chkEnabled.AutoSize = true;
            this.chkEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkEnabled.Location = new System.Drawing.Point(323, 4);
            this.chkEnabled.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.Size = new System.Drawing.Size(190, 34);
            this.chkEnabled.TabIndex = 5;
            this.chkEnabled.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnAccept1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCancel1, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(21, 183);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(517, 63);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // btnAccept1
            // 
            this.btnAccept1.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAccept1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAccept1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAccept1.ForeColor = System.Drawing.Color.White;
            this.btnAccept1.Location = new System.Drawing.Point(4, 4);
            this.btnAccept1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAccept1.Name = "btnAccept1";
            this.btnAccept1.Size = new System.Drawing.Size(250, 55);
            this.btnAccept1.TabIndex = 0;
            this.btnAccept1.Text = "OK";
            this.btnAccept1.UseVisualStyleBackColor = false;
            this.btnAccept1.Click += new System.EventHandler(this.btnAccept1_Click);
            // 
            // btnCancel1
            // 
            this.btnCancel1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel1.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel1.Location = new System.Drawing.Point(262, 4);
            this.btnCancel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCancel1.Name = "btnCancel1";
            this.btnCancel1.Size = new System.Drawing.Size(251, 55);
            this.btnCancel1.TabIndex = 1;
            this.btnCancel1.Text = "CANCEL";
            this.btnCancel1.UseVisualStyleBackColor = true;
            this.btnCancel1.Click += new System.EventHandler(this.btnCancel1_Click);
            // 
            // SettingDialog
            // 
            this.AcceptButton = this.btnAccept1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel1;
            this.ClientSize = new System.Drawing.Size(559, 268);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "SettingDialog";
            this.Padding = new System.Windows.Forms.Padding(21, 22, 21, 22);
            this.Text = "삼성 메디슨 설정";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.TLabel lblEnabled;
        private TsmReference.TLabel lblTotalCvw;
        private TsmReference.TLabel lblMinGapBetween1And2Lane;
        private TsmReference.TTextBox txtTotalCvw;
        private TsmReference.TTextBox txtMinGapBetween1And2Lane;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.UI.BtnAccept btnAccept1;
        private TsmReference.UI.BtnCancel btnCancel1;
    }
}