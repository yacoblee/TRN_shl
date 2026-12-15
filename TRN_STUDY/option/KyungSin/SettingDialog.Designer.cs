namespace KyungSin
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
        protected override void Dispose( bool disposing )
        {
            if( disposing && (components != null) ) {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiPnl_Base = new System.Windows.Forms.TableLayoutPanel();
            this.uiPnl_Btns = new System.Windows.Forms.TableLayoutPanel();
            this.uiBtn_Apply = new System.Windows.Forms.Button();
            this.uiBtn_Cancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiChk_BarcodeUsed = new System.Windows.Forms.CheckBox();
            this.uiChk_LogUsed = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.uiCbx_ComPort = new System.Windows.Forms.ComboBox();
            this.uiPnl_Base.SuspendLayout();
            this.uiPnl_Btns.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPnl_Base
            // 
            this.uiPnl_Base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiPnl_Base.ColumnCount = 1;
            this.uiPnl_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl_Base.Controls.Add(this.uiPnl_Btns, 0, 1);
            this.uiPnl_Base.Controls.Add(this.tableLayoutPanel1, 0, 0);
            this.uiPnl_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPnl_Base.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPnl_Base.Location = new System.Drawing.Point(0, 0);
            this.uiPnl_Base.Name = "uiPnl_Base";
            this.uiPnl_Base.RowCount = 2;
            this.uiPnl_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.uiPnl_Base.Size = new System.Drawing.Size(409, 147);
            this.uiPnl_Base.TabIndex = 0;
            // 
            // uiPnl_Btns
            // 
            this.uiPnl_Btns.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiPnl_Btns.ColumnCount = 3;
            this.uiPnl_Btns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiPnl_Btns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiPnl_Btns.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiPnl_Btns.Controls.Add(this.uiBtn_Apply, 1, 0);
            this.uiPnl_Btns.Controls.Add(this.uiBtn_Cancel, 2, 0);
            this.uiPnl_Btns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPnl_Btns.Location = new System.Drawing.Point(3, 110);
            this.uiPnl_Btns.Name = "uiPnl_Btns";
            this.uiPnl_Btns.RowCount = 1;
            this.uiPnl_Btns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl_Btns.Size = new System.Drawing.Size(403, 34);
            this.uiPnl_Btns.TabIndex = 2;
            // 
            // uiBtn_Apply
            // 
            this.uiBtn_Apply.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiBtn_Apply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Apply.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Apply.ForeColor = System.Drawing.Color.DarkGreen;
            this.uiBtn_Apply.Location = new System.Drawing.Point(137, 3);
            this.uiBtn_Apply.Name = "uiBtn_Apply";
            this.uiBtn_Apply.Size = new System.Drawing.Size(128, 28);
            this.uiBtn_Apply.TabIndex = 0;
            this.uiBtn_Apply.Text = "Apply";
            this.uiBtn_Apply.UseVisualStyleBackColor = true;
            this.uiBtn_Apply.Click += new System.EventHandler(this.uiBtn_Apply_Click);
            // 
            // uiBtn_Cancel
            // 
            this.uiBtn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.uiBtn_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Cancel.Font = new System.Drawing.Font("Malgun Gothic", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Cancel.ForeColor = System.Drawing.Color.DarkRed;
            this.uiBtn_Cancel.Location = new System.Drawing.Point(271, 3);
            this.uiBtn_Cancel.Name = "uiBtn_Cancel";
            this.uiBtn_Cancel.Size = new System.Drawing.Size(129, 28);
            this.uiBtn_Cancel.TabIndex = 1;
            this.uiBtn_Cancel.Text = "Cancel";
            this.uiBtn_Cancel.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiChk_BarcodeUsed, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiChk_LogUsed, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.uiCbx_ComPort, 1, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(403, 101);
            this.tableLayoutPanel1.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label3.Location = new System.Drawing.Point(3, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(155, 35);
            this.label3.TabIndex = 2;
            this.label3.Text = "COM Port";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 35);
            this.label1.TabIndex = 0;
            this.label1.Text = "Barcode Used";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiChk_BarcodeUsed
            // 
            this.uiChk_BarcodeUsed.AutoSize = true;
            this.uiChk_BarcodeUsed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiChk_BarcodeUsed.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiChk_BarcodeUsed.Location = new System.Drawing.Point(164, 3);
            this.uiChk_BarcodeUsed.Name = "uiChk_BarcodeUsed";
            this.uiChk_BarcodeUsed.Size = new System.Drawing.Size(236, 29);
            this.uiChk_BarcodeUsed.TabIndex = 1;
            this.uiChk_BarcodeUsed.UseVisualStyleBackColor = true;
            // 
            // uiChk_LogUsed
            // 
            this.uiChk_LogUsed.AutoSize = true;
            this.uiChk_LogUsed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiChk_LogUsed.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiChk_LogUsed.Location = new System.Drawing.Point(164, 38);
            this.uiChk_LogUsed.Name = "uiChk_LogUsed";
            this.uiChk_LogUsed.Size = new System.Drawing.Size(236, 29);
            this.uiChk_LogUsed.TabIndex = 1;
            this.uiChk_LogUsed.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.label2.Location = new System.Drawing.Point(3, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(155, 35);
            this.label2.TabIndex = 0;
            this.label2.Text = "Use the input log";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiCbx_ComPort
            // 
            this.uiCbx_ComPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCbx_ComPort.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiCbx_ComPort.FormattingEnabled = true;
            this.uiCbx_ComPort.Location = new System.Drawing.Point(164, 73);
            this.uiCbx_ComPort.Name = "uiCbx_ComPort";
            this.uiCbx_ComPort.Size = new System.Drawing.Size(236, 23);
            this.uiCbx_ComPort.TabIndex = 3;
            this.uiCbx_ComPort.Click += new System.EventHandler(this.uiCbx_ComPort_Click);
            // 
            // SettingDialog
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.uiBtn_Cancel;
            this.ClientSize = new System.Drawing.Size(409, 147);
            this.Controls.Add(this.uiPnl_Base);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "SettingDialog";
            this.Text = "KyungSin Setting Dialog";
            this.uiPnl_Base.ResumeLayout(false);
            this.uiPnl_Btns.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel uiPnl_Base;
        private System.Windows.Forms.TableLayoutPanel uiPnl_Btns;
        private System.Windows.Forms.Button uiBtn_Apply;
        private System.Windows.Forms.Button uiBtn_Cancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox uiChk_BarcodeUsed;
        private System.Windows.Forms.CheckBox uiChk_LogUsed;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox uiCbx_ComPort;
    }
}