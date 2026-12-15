namespace JLTech.Dialog
{
    partial class SettingForm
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
            this.tableLayout1 = new System.Windows.Forms.TableLayoutPanel();
            this.txtLogDirPath = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtScannerIP = new System.Windows.Forms.TextBox();
            this.btnFileSearch = new System.Windows.Forms.Button();
            this.numScannerPort = new System.Windows.Forms.NumericUpDown();
            this.numScanIntervalSec = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblEnabled = new System.Windows.Forms.Label();
            this.chkScannerEnabled = new System.Windows.Forms.CheckBox();
            this.tableLayout1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScannerPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScanIntervalSec)).BeginInit();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayout1
            // 
            this.tableLayout1.ColumnCount = 3;
            this.tableLayout1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210F));
            this.tableLayout1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayout1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 69F));
            this.tableLayout1.Controls.Add(this.txtLogDirPath, 1, 4);
            this.tableLayout1.Controls.Add(this.label4, 0, 4);
            this.tableLayout1.Controls.Add(this.label1, 0, 1);
            this.tableLayout1.Controls.Add(this.label2, 0, 2);
            this.tableLayout1.Controls.Add(this.label3, 0, 3);
            this.tableLayout1.Controls.Add(this.txtScannerIP, 1, 1);
            this.tableLayout1.Controls.Add(this.btnFileSearch, 2, 4);
            this.tableLayout1.Controls.Add(this.numScannerPort, 1, 2);
            this.tableLayout1.Controls.Add(this.numScanIntervalSec, 1, 3);
            this.tableLayout1.Controls.Add(this.lblEnabled, 0, 0);
            this.tableLayout1.Controls.Add(this.chkScannerEnabled, 1, 0);
            this.tableLayout1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayout1.Location = new System.Drawing.Point(10, 10);
            this.tableLayout1.Name = "tableLayout1";
            this.tableLayout1.RowCount = 6;
            this.tableLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 27F));
            this.tableLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayout1.Size = new System.Drawing.Size(612, 349);
            this.tableLayout1.TabIndex = 0;
            // 
            // txtLogDirPath
            // 
            this.txtLogDirPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogDirPath.Location = new System.Drawing.Point(213, 111);
            this.txtLogDirPath.Multiline = true;
            this.txtLogDirPath.Name = "txtLogDirPath";
            this.txtLogDirPath.Size = new System.Drawing.Size(327, 204);
            this.txtLogDirPath.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.SteelBlue;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 111);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(204, 204);
            this.label4.TabIndex = 2;
            this.label4.Text = "Log Folder Path";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.SteelBlue;
            this.label1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 30);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(204, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "Scanner IP";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SteelBlue;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 57);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(204, 21);
            this.label2.TabIndex = 0;
            this.label2.Text = "Scanner Port";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.SteelBlue;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(3, 84);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(204, 21);
            this.label3.TabIndex = 0;
            this.label3.Text = "Scan Interval (sec)";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtScannerIP
            // 
            this.txtScannerIP.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtScannerIP.Location = new System.Drawing.Point(213, 30);
            this.txtScannerIP.Name = "txtScannerIP";
            this.txtScannerIP.Size = new System.Drawing.Size(327, 21);
            this.txtScannerIP.TabIndex = 1;
            // 
            // btnFileSearch
            // 
            this.btnFileSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnFileSearch.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnFileSearch.Location = new System.Drawing.Point(546, 111);
            this.btnFileSearch.Name = "btnFileSearch";
            this.btnFileSearch.Size = new System.Drawing.Size(63, 204);
            this.btnFileSearch.TabIndex = 4;
            this.btnFileSearch.Text = "...";
            this.btnFileSearch.UseVisualStyleBackColor = true;
            this.btnFileSearch.Click += new System.EventHandler(this.btnFileSearch_Click);
            // 
            // numScannerPort
            // 
            this.numScannerPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numScannerPort.Location = new System.Drawing.Point(213, 57);
            this.numScannerPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numScannerPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numScannerPort.Name = "numScannerPort";
            this.numScannerPort.Size = new System.Drawing.Size(327, 21);
            this.numScannerPort.TabIndex = 6;
            this.numScannerPort.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numScanIntervalSec
            // 
            this.numScanIntervalSec.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numScanIntervalSec.Location = new System.Drawing.Point(213, 84);
            this.numScanIntervalSec.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numScanIntervalSec.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numScanIntervalSec.Name = "numScanIntervalSec";
            this.numScanIntervalSec.Size = new System.Drawing.Size(327, 21);
            this.numScanIntervalSec.TabIndex = 6;
            this.numScanIntervalSec.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnOk, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCancel, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(10, 376);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(612, 50);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.DarkGreen;
            this.btnOk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOk.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(3, 3);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(300, 44);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkRed;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(309, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(300, 44);
            this.btnCancel.TabIndex = 0;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // lblEnabled
            // 
            this.lblEnabled.BackColor = System.Drawing.Color.SteelBlue;
            this.lblEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEnabled.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblEnabled.ForeColor = System.Drawing.Color.White;
            this.lblEnabled.Location = new System.Drawing.Point(3, 3);
            this.lblEnabled.Margin = new System.Windows.Forms.Padding(3);
            this.lblEnabled.Name = "lblEnabled";
            this.lblEnabled.Size = new System.Drawing.Size(204, 21);
            this.lblEnabled.TabIndex = 0;
            this.lblEnabled.Text = "Use Scanner";
            this.lblEnabled.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkEnabled
            // 
            this.chkScannerEnabled.AutoSize = true;
            this.chkScannerEnabled.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkScannerEnabled.Location = new System.Drawing.Point(213, 3);
            this.chkScannerEnabled.Name = "chkEnabled";
            this.chkScannerEnabled.Size = new System.Drawing.Size(327, 21);
            this.chkScannerEnabled.TabIndex = 7;
            this.chkScannerEnabled.UseVisualStyleBackColor = true;
            // 
            // SettingForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(632, 436);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayout1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingForm";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.tableLayout1.ResumeLayout(false);
            this.tableLayout1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScannerPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numScanIntervalSec)).EndInit();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayout1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtScannerIP;
        private System.Windows.Forms.TextBox txtLogDirPath;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnFileSearch;
        private System.Windows.Forms.NumericUpDown numScannerPort;
        private System.Windows.Forms.NumericUpDown numScanIntervalSec;
        private System.Windows.Forms.Label lblEnabled;
        private System.Windows.Forms.CheckBox chkScannerEnabled;
    }
}