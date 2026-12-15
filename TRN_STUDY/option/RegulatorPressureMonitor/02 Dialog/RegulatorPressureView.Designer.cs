namespace RegulatorPressureMonitor
{
    partial class RegulatorPressureView
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblPvName = new System.Windows.Forms.Label();
            this.lblUclName = new System.Windows.Forms.Label();
            this.lblLclName = new System.Windows.Forms.Label();
            this.lblPv = new System.Windows.Forms.Label();
            this.lblUcl = new System.Windows.Forms.Label();
            this.lblLcl = new System.Windows.Forms.Label();
            this.btnShowLog = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.lblName, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.btnShowLog, 0, 3);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(283, 255);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.SteelBlue;
            this.lblName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName.Font = new System.Drawing.Font("나눔스퀘어 네오 Regular", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName.ForeColor = System.Drawing.Color.White;
            this.lblName.Location = new System.Drawing.Point(3, 3);
            this.lblName.Margin = new System.Windows.Forms.Padding(3);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(277, 70);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "REGULATOR";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblName.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblName_MouseDoubleClick);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel2.Controls.Add(this.lblPvName, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblUclName, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblLclName, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.lblPv, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblUcl, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblLcl, 1, 2);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 89);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(277, 113);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // lblPvName
            // 
            this.lblPvName.AutoSize = true;
            this.lblPvName.BackColor = System.Drawing.Color.DarkGreen;
            this.lblPvName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPvName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPvName.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblPvName.ForeColor = System.Drawing.Color.White;
            this.lblPvName.Location = new System.Drawing.Point(3, 3);
            this.lblPvName.Margin = new System.Windows.Forms.Padding(3);
            this.lblPvName.Name = "lblPvName";
            this.lblPvName.Size = new System.Drawing.Size(104, 31);
            this.lblPvName.TabIndex = 0;
            this.lblPvName.Text = "PV";
            this.lblPvName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUclName
            // 
            this.lblUclName.AutoSize = true;
            this.lblUclName.BackColor = System.Drawing.Color.DarkGreen;
            this.lblUclName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUclName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUclName.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblUclName.ForeColor = System.Drawing.Color.White;
            this.lblUclName.Location = new System.Drawing.Point(3, 40);
            this.lblUclName.Margin = new System.Windows.Forms.Padding(3);
            this.lblUclName.Name = "lblUclName";
            this.lblUclName.Size = new System.Drawing.Size(104, 31);
            this.lblUclName.TabIndex = 0;
            this.lblUclName.Text = "UCL";
            this.lblUclName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLclName
            // 
            this.lblLclName.AutoSize = true;
            this.lblLclName.BackColor = System.Drawing.Color.DarkGreen;
            this.lblLclName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLclName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblLclName.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLclName.ForeColor = System.Drawing.Color.White;
            this.lblLclName.Location = new System.Drawing.Point(3, 77);
            this.lblLclName.Margin = new System.Windows.Forms.Padding(3);
            this.lblLclName.Name = "lblLclName";
            this.lblLclName.Size = new System.Drawing.Size(104, 33);
            this.lblLclName.TabIndex = 0;
            this.lblLclName.Text = "LCL";
            this.lblLclName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPv
            // 
            this.lblPv.AutoSize = true;
            this.lblPv.BackColor = System.Drawing.Color.White;
            this.lblPv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblPv.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblPv.Location = new System.Drawing.Point(113, 3);
            this.lblPv.Margin = new System.Windows.Forms.Padding(3);
            this.lblPv.Name = "lblPv";
            this.lblPv.Size = new System.Drawing.Size(161, 31);
            this.lblPv.TabIndex = 0;
            this.lblPv.Text = "0.000 [kpa]";
            this.lblPv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUcl
            // 
            this.lblUcl.AutoSize = true;
            this.lblUcl.BackColor = System.Drawing.Color.White;
            this.lblUcl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblUcl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblUcl.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblUcl.Location = new System.Drawing.Point(113, 40);
            this.lblUcl.Margin = new System.Windows.Forms.Padding(3);
            this.lblUcl.Name = "lblUcl";
            this.lblUcl.Size = new System.Drawing.Size(161, 31);
            this.lblUcl.TabIndex = 0;
            this.lblUcl.Text = "0.000 [kpa]";
            this.lblUcl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblUcl.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblUcl_MouseDoubleClick);
            // 
            // lblLcl
            // 
            this.lblLcl.AutoSize = true;
            this.lblLcl.BackColor = System.Drawing.Color.White;
            this.lblLcl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLcl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblLcl.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLcl.Location = new System.Drawing.Point(113, 77);
            this.lblLcl.Margin = new System.Windows.Forms.Padding(3);
            this.lblLcl.Name = "lblLcl";
            this.lblLcl.Size = new System.Drawing.Size(161, 33);
            this.lblLcl.TabIndex = 0;
            this.lblLcl.Text = "0.000 [kpa]";
            this.lblLcl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLcl.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblLcl_MouseDoubleClick);
            // 
            // btnShowLog
            // 
            this.btnShowLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnShowLog.Font = new System.Drawing.Font("나눔스퀘어 네오 OTF Regular", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnShowLog.Location = new System.Drawing.Point(3, 215);
            this.btnShowLog.Margin = new System.Windows.Forms.Padding(3, 10, 3, 3);
            this.btnShowLog.Name = "btnShowLog";
            this.btnShowLog.Size = new System.Drawing.Size(277, 37);
            this.btnShowLog.TabIndex = 2;
            this.btnShowLog.Text = "LOG";
            this.btnShowLog.UseVisualStyleBackColor = true;
            this.btnShowLog.Click += new System.EventHandler(this.btnShowLog_Click);
            // 
            // RegulatorPressureView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("나눔스퀘어 네오 Regular", 8.999999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(10);
            this.Name = "RegulatorPressureView";
            this.Size = new System.Drawing.Size(283, 255);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label lblPvName;
        private System.Windows.Forms.Label lblUclName;
        private System.Windows.Forms.Label lblLclName;
        private System.Windows.Forms.Label lblPv;
        private System.Windows.Forms.Label lblUcl;
        private System.Windows.Forms.Label lblLcl;
        private System.Windows.Forms.Button btnShowLog;
    }
}
