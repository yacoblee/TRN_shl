namespace INFAC
{
    partial class UiDlg_InfacSetup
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiLbl_EQID = new System.Windows.Forms.Label();
            this.uiBtn_Apply = new System.Windows.Forms.Button();
            this.uiTbx_EQID = new System.Windows.Forms.TextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tableLayoutPanel1.Controls.Add(this.uiLbl_EQID, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiBtn_Apply, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.uiTbx_EQID, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(249, 55);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiLbl_EQID
            // 
            this.uiLbl_EQID.AutoSize = true;
            this.uiLbl_EQID.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.uiLbl_EQID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLbl_EQID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_EQID.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.uiLbl_EQID.Location = new System.Drawing.Point(3, 3);
            this.uiLbl_EQID.Margin = new System.Windows.Forms.Padding(3);
            this.uiLbl_EQID.Name = "uiLbl_EQID";
            this.uiLbl_EQID.Size = new System.Drawing.Size(68, 21);
            this.uiLbl_EQID.TabIndex = 0;
            this.uiLbl_EQID.Text = "EQID";
            this.uiLbl_EQID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiBtn_Apply
            // 
            this.uiBtn_Apply.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.uiBtn_Apply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Apply.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Apply.Location = new System.Drawing.Point(77, 30);
            this.uiBtn_Apply.Name = "uiBtn_Apply";
            this.uiBtn_Apply.Size = new System.Drawing.Size(169, 22);
            this.uiBtn_Apply.TabIndex = 1;
            this.uiBtn_Apply.Text = "APPLY";
            this.uiBtn_Apply.UseVisualStyleBackColor = false;
            this.uiBtn_Apply.Click += new System.EventHandler(this.uiBtn_Apply_Click);
            // 
            // uiTbx_EQID
            // 
            this.uiTbx_EQID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_EQID.Location = new System.Drawing.Point(77, 3);
            this.uiTbx_EQID.Name = "uiTbx_EQID";
            this.uiTbx_EQID.Size = new System.Drawing.Size(169, 23);
            this.uiTbx_EQID.TabIndex = 2;
            // 
            // UiDlg_InfacSetup
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(249, 55);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(265, 94);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(265, 94);
            this.Name = "UiDlg_InfacSetup";
            this.ShowIcon = false;
            this.Text = "SETUP";
            this.TopMost = true;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label uiLbl_EQID;
        private System.Windows.Forms.Button uiBtn_Apply;
        private System.Windows.Forms.TextBox uiTbx_EQID;
    }
}