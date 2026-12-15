namespace HanwhaTechwin
{
    partial class UiDlg_IdleSetting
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.uiBtn_Apply = new System.Windows.Forms.Button();
            this.uiBtn_Cancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiTbx_IdleDirPath = new System.Windows.Forms.TextBox();
            this.uiBtn_FindIdleFolderPath = new System.Windows.Forms.Button();
            this.uiBtn_StateFolderPath = new System.Windows.Forms.Button();
            this.uiBtn_EventFolderPath = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.uiTbx_StateDirPath = new System.Windows.Forms.TextBox();
            this.uiTbx_EventDirPath = new System.Windows.Forms.TextBox();
            this.uiTbx_IdleTime = new System.Windows.Forms.TextBox();
            this.uiCbxLaneID = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(686, 193);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Controls.Add(this.uiBtn_Apply, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.uiBtn_Cancel, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 148);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(680, 42);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // uiBtn_Apply
            // 
            this.uiBtn_Apply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Apply.ForeColor = System.Drawing.Color.DarkGreen;
            this.uiBtn_Apply.Location = new System.Drawing.Point(229, 3);
            this.uiBtn_Apply.Name = "uiBtn_Apply";
            this.uiBtn_Apply.Size = new System.Drawing.Size(220, 36);
            this.uiBtn_Apply.TabIndex = 0;
            this.uiBtn_Apply.Text = "Apply";
            this.uiBtn_Apply.UseVisualStyleBackColor = true;
            this.uiBtn_Apply.Click += new System.EventHandler(this.uiBtn_Apply_Click);
            // 
            // uiBtn_Cancel
            // 
            this.uiBtn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.uiBtn_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Cancel.Location = new System.Drawing.Point(455, 3);
            this.uiBtn_Cancel.Name = "uiBtn_Cancel";
            this.uiBtn_Cancel.Size = new System.Drawing.Size(222, 36);
            this.uiBtn_Cancel.TabIndex = 1;
            this.uiBtn_Cancel.Text = "Cancel";
            this.uiBtn_Cancel.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 3;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 143F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel3.Controls.Add(this.label5, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_IdleDirPath, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.uiBtn_FindIdleFolderPath, 2, 0);
            this.tableLayoutPanel3.Controls.Add(this.uiBtn_StateFolderPath, 2, 1);
            this.tableLayoutPanel3.Controls.Add(this.uiBtn_EventFolderPath, 2, 2);
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.label4, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_StateDirPath, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_EventDirPath, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.uiTbx_IdleTime, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.uiCbxLaneID, 1, 4);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 5;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(680, 139);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Location = new System.Drawing.Point(3, 108);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 31);
            this.label5.TabIndex = 3;
            this.label5.Text = "Lane ID";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(137, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Idle Folder Path";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTbx_IdleDirPath
            // 
            this.uiTbx_IdleDirPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_IdleDirPath.Location = new System.Drawing.Point(146, 3);
            this.uiTbx_IdleDirPath.Name = "uiTbx_IdleDirPath";
            this.uiTbx_IdleDirPath.Size = new System.Drawing.Size(481, 22);
            this.uiTbx_IdleDirPath.TabIndex = 1;
            // 
            // uiBtn_FindIdleFolderPath
            // 
            this.uiBtn_FindIdleFolderPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_FindIdleFolderPath.Location = new System.Drawing.Point(633, 3);
            this.uiBtn_FindIdleFolderPath.Name = "uiBtn_FindIdleFolderPath";
            this.uiBtn_FindIdleFolderPath.Size = new System.Drawing.Size(44, 21);
            this.uiBtn_FindIdleFolderPath.TabIndex = 2;
            this.uiBtn_FindIdleFolderPath.Text = "...";
            this.uiBtn_FindIdleFolderPath.UseVisualStyleBackColor = true;
            this.uiBtn_FindIdleFolderPath.Click += new System.EventHandler(this.uiBtn_FindIdleFolderPath_Click);
            // 
            // uiBtn_StateFolderPath
            // 
            this.uiBtn_StateFolderPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_StateFolderPath.Location = new System.Drawing.Point(633, 30);
            this.uiBtn_StateFolderPath.Name = "uiBtn_StateFolderPath";
            this.uiBtn_StateFolderPath.Size = new System.Drawing.Size(44, 21);
            this.uiBtn_StateFolderPath.TabIndex = 2;
            this.uiBtn_StateFolderPath.Text = "...";
            this.uiBtn_StateFolderPath.UseVisualStyleBackColor = true;
            this.uiBtn_StateFolderPath.Click += new System.EventHandler(this.uiBtn_StateFolderPath_Click);
            // 
            // uiBtn_EventFolderPath
            // 
            this.uiBtn_EventFolderPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_EventFolderPath.Location = new System.Drawing.Point(633, 57);
            this.uiBtn_EventFolderPath.Name = "uiBtn_EventFolderPath";
            this.uiBtn_EventFolderPath.Size = new System.Drawing.Size(44, 21);
            this.uiBtn_EventFolderPath.TabIndex = 2;
            this.uiBtn_EventFolderPath.Text = "...";
            this.uiBtn_EventFolderPath.UseVisualStyleBackColor = true;
            this.uiBtn_EventFolderPath.Click += new System.EventHandler(this.uiBtn_EventFolderPath_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Location = new System.Drawing.Point(3, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(137, 27);
            this.label2.TabIndex = 0;
            this.label2.Text = "State Folder Path";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Location = new System.Drawing.Point(3, 54);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(137, 27);
            this.label3.TabIndex = 0;
            this.label3.Text = "Event Folder Path";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Location = new System.Drawing.Point(3, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(137, 27);
            this.label4.TabIndex = 0;
            this.label4.Text = "Idle Time (min)";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTbx_StateDirPath
            // 
            this.uiTbx_StateDirPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_StateDirPath.Location = new System.Drawing.Point(146, 30);
            this.uiTbx_StateDirPath.Name = "uiTbx_StateDirPath";
            this.uiTbx_StateDirPath.Size = new System.Drawing.Size(481, 22);
            this.uiTbx_StateDirPath.TabIndex = 1;
            // 
            // uiTbx_EventDirPath
            // 
            this.uiTbx_EventDirPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiTbx_EventDirPath.Location = new System.Drawing.Point(146, 57);
            this.uiTbx_EventDirPath.Name = "uiTbx_EventDirPath";
            this.uiTbx_EventDirPath.Size = new System.Drawing.Size(481, 22);
            this.uiTbx_EventDirPath.TabIndex = 1;
            // 
            // uiTbx_IdleTime
            // 
            this.uiTbx_IdleTime.Location = new System.Drawing.Point(146, 84);
            this.uiTbx_IdleTime.Name = "uiTbx_IdleTime";
            this.uiTbx_IdleTime.Size = new System.Drawing.Size(73, 22);
            this.uiTbx_IdleTime.TabIndex = 1;
            // 
            // uiCbxLaneID
            // 
            this.uiCbxLaneID.FormattingEnabled = true;
            this.uiCbxLaneID.Items.AddRange(new object[] {
            "SINGLE",
            "DUAL - FRONT",
            "DUAL - REAR"});
            this.uiCbxLaneID.Location = new System.Drawing.Point(146, 111);
            this.uiCbxLaneID.Name = "uiCbxLaneID";
            this.uiCbxLaneID.Size = new System.Drawing.Size(230, 22);
            this.uiCbxLaneID.TabIndex = 4;
            // 
            // UiDlg_IdleSetting
            // 
            this.AcceptButton = this.uiBtn_Apply;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.uiBtn_Cancel;
            this.ClientSize = new System.Drawing.Size(686, 193);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UiDlg_IdleSetting";
            this.Text = "IDLE TIME Setting";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button uiBtn_Apply;
        private System.Windows.Forms.Button uiBtn_Cancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox uiTbx_IdleDirPath;
        private System.Windows.Forms.Button uiBtn_FindIdleFolderPath;
        private System.Windows.Forms.Button uiBtn_StateFolderPath;
        private System.Windows.Forms.Button uiBtn_EventFolderPath;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox uiTbx_StateDirPath;
        private System.Windows.Forms.TextBox uiTbx_EventDirPath;
        private System.Windows.Forms.TextBox uiTbx_IdleTime;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox uiCbxLaneID;
    }
}