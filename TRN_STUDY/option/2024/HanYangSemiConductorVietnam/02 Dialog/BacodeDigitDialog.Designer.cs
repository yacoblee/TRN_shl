namespace HanYangSemiConductorVietnam._02_Dialog
{
    partial class BacodeDigitDialog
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
            this.btnAccept1 = new TsmReference.UI.BtnAccept();
            this.ChkUseBarcodePrefixComparison = new System.Windows.Forms.CheckBox();
            this.NumBarcodeDigit = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumBarcodeDigit)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.btnAccept1, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 46);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(340, 39);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // btnAccept1
            // 
            this.btnAccept1.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAccept1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAccept1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAccept1.ForeColor = System.Drawing.Color.White;
            this.btnAccept1.Location = new System.Drawing.Point(116, 3);
            this.btnAccept1.Name = "btnAccept1";
            this.btnAccept1.Size = new System.Drawing.Size(107, 33);
            this.btnAccept1.TabIndex = 0;
            this.btnAccept1.Text = "OK";
            this.btnAccept1.UseVisualStyleBackColor = false;
            this.btnAccept1.Click += new System.EventHandler(this.btnAccept1_Click);
            // 
            // ChkUseBarcodePrefixComparison
            // 
            this.ChkUseBarcodePrefixComparison.AutoSize = true;
            this.ChkUseBarcodePrefixComparison.Location = new System.Drawing.Point(10, 13);
            this.ChkUseBarcodePrefixComparison.Name = "ChkUseBarcodePrefixComparison";
            this.ChkUseBarcodePrefixComparison.Size = new System.Drawing.Size(206, 16);
            this.ChkUseBarcodePrefixComparison.TabIndex = 2;
            this.ChkUseBarcodePrefixComparison.Text = "Use Barcode Prefix Comparison";
            this.ChkUseBarcodePrefixComparison.UseVisualStyleBackColor = true;
            // 
            // NumBarcodeDigit
            // 
            this.NumBarcodeDigit.Location = new System.Drawing.Point(222, 11);
            this.NumBarcodeDigit.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.NumBarcodeDigit.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumBarcodeDigit.Name = "NumBarcodeDigit";
            this.NumBarcodeDigit.Size = new System.Drawing.Size(120, 21);
            this.NumBarcodeDigit.TabIndex = 3;
            this.NumBarcodeDigit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NumBarcodeDigit.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // BacodeDigitDialog
            // 
            this.AcceptButton = this.btnAccept1;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(360, 95);
            this.Controls.Add(this.NumBarcodeDigit);
            this.Controls.Add(this.ChkUseBarcodePrefixComparison);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "BacodeDigitDialog";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Barcode Digit Setting";
            this.tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.NumBarcodeDigit)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UI.BtnAccept btnAccept1;
        private System.Windows.Forms.CheckBox ChkUseBarcodePrefixComparison;
        private System.Windows.Forms.NumericUpDown NumBarcodeDigit;
    }
}