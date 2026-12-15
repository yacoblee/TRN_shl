namespace TSM_Reflow.Dialog
{
    partial class uiDlg_DevSetup_PlcCheck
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
            this.uiPnl_Base = new System.Windows.Forms.TableLayoutPanel();
            this.uiPnl_Btns = new System.Windows.Forms.TableLayoutPanel();
            this.uiBtn_Apply = new System.Windows.Forms.Button();
            this.uiBtn_Cancel = new System.Windows.Forms.Button();
            this.uiCbx_SaveLog = new TSM_Reflow.Controls.TsmCheckbox();
            this.uiCbx_PlcCheck = new TSM_Reflow.Controls.TsmCheckbox();
            this.uiPnl_Base.SuspendLayout();
            this.uiPnl_Btns.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiPnl_Base
            // 
            this.uiPnl_Base.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiPnl_Base.ColumnCount = 1;
            this.uiPnl_Base.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl_Base.Controls.Add(this.uiCbx_SaveLog, 0, 1);
            this.uiPnl_Base.Controls.Add(this.uiPnl_Btns, 0, 2);
            this.uiPnl_Base.Controls.Add(this.uiCbx_PlcCheck, 0, 0);
            this.uiPnl_Base.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiPnl_Base.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiPnl_Base.Location = new System.Drawing.Point(0, 0);
            this.uiPnl_Base.Name = "uiPnl_Base";
            this.uiPnl_Base.RowCount = 3;
            this.uiPnl_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiPnl_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiPnl_Base.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.uiPnl_Base.Size = new System.Drawing.Size(267, 114);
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
            this.uiPnl_Btns.Location = new System.Drawing.Point(3, 79);
            this.uiPnl_Btns.Name = "uiPnl_Btns";
            this.uiPnl_Btns.RowCount = 1;
            this.uiPnl_Btns.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.uiPnl_Btns.Size = new System.Drawing.Size(261, 32);
            this.uiPnl_Btns.TabIndex = 2;
            // 
            // uiBtn_Apply
            // 
            this.uiBtn_Apply.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiBtn_Apply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Apply.Font = new System.Drawing.Font("맑은 고딕", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Apply.ForeColor = System.Drawing.Color.DarkGreen;
            this.uiBtn_Apply.Location = new System.Drawing.Point(90, 3);
            this.uiBtn_Apply.Name = "uiBtn_Apply";
            this.uiBtn_Apply.Size = new System.Drawing.Size(81, 26);
            this.uiBtn_Apply.TabIndex = 0;
            this.uiBtn_Apply.Text = "Apply";
            this.uiBtn_Apply.UseVisualStyleBackColor = true;
            this.uiBtn_Apply.Click += new System.EventHandler(this.uiBtn_Apply_Click);
            // 
            // uiBtn_Cancel
            // 
            this.uiBtn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.uiBtn_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Cancel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Cancel.ForeColor = System.Drawing.Color.DarkRed;
            this.uiBtn_Cancel.Location = new System.Drawing.Point(177, 3);
            this.uiBtn_Cancel.Name = "uiBtn_Cancel";
            this.uiBtn_Cancel.Size = new System.Drawing.Size(81, 26);
            this.uiBtn_Cancel.TabIndex = 1;
            this.uiBtn_Cancel.Text = "Cancel";
            this.uiBtn_Cancel.UseVisualStyleBackColor = true;
            // 
            // uiCbx_SaveLog
            // 
            this.uiCbx_SaveLog.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiCbx_SaveLog.BackColor = System.Drawing.Color.Transparent;
            this.uiCbx_SaveLog.Checked = false;
            this.uiCbx_SaveLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCbx_SaveLog.Location = new System.Drawing.Point(6, 44);
            this.uiCbx_SaveLog.Margin = new System.Windows.Forms.Padding(6);
            this.uiCbx_SaveLog.MinimumSize = new System.Drawing.Size(0, 20);
            this.uiCbx_SaveLog.Name = "uiCbx_SaveLog";
            this.uiCbx_SaveLog.Size = new System.Drawing.Size(255, 26);
            this.uiCbx_SaveLog.TabIndex = 4;
            // 
            // uiCbx_PlcCheck
            // 
            this.uiCbx_PlcCheck.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiCbx_PlcCheck.BackColor = System.Drawing.Color.Transparent;
            this.uiCbx_PlcCheck.Checked = false;
            this.uiCbx_PlcCheck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCbx_PlcCheck.Location = new System.Drawing.Point(6, 6);
            this.uiCbx_PlcCheck.Margin = new System.Windows.Forms.Padding(6);
            this.uiCbx_PlcCheck.MinimumSize = new System.Drawing.Size(0, 20);
            this.uiCbx_PlcCheck.Name = "uiCbx_PlcCheck";
            this.uiCbx_PlcCheck.Size = new System.Drawing.Size(255, 26);
            this.uiCbx_PlcCheck.TabIndex = 3;
            // 
            // uiDlg_DevSetup_PlcCheck
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.uiBtn_Cancel;
            this.ClientSize = new System.Drawing.Size(267, 114);
            this.Controls.Add(this.uiPnl_Base);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "uiDlg_DevSetup_PlcCheck";
            this.Text = "B/N PLC Check Setup Dialog";
            this.uiPnl_Base.ResumeLayout(false);
            this.uiPnl_Btns.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel uiPnl_Base;
        private System.Windows.Forms.TableLayoutPanel uiPnl_Btns;
        private System.Windows.Forms.Button uiBtn_Apply;
        private System.Windows.Forms.Button uiBtn_Cancel;
        private TSM_Reflow.Controls.TsmCheckbox uiCbx_SaveLog;
        private TSM_Reflow.Controls.TsmCheckbox uiCbx_PlcCheck;
    }
}