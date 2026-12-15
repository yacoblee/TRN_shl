namespace LGE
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
            if( disposing && (components != null) )
            {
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
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.ip = new TsmReference.IPAddressBox();
            this.port = new TsmReference.DefaultNumberBox();
            this.aliveInterval = new TsmReference.DefaultNumberBox();
            this.dirPath = new TsmReference.DefaultNumberBox();
            this.line = new TsmReference.DefaultNumberBox();
            this.lane = new TsmReference.DefaultNumberBox();
            this.workface = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblTimeoutInterval = new System.Windows.Forms.Label();
            this.txtTimeoutInterval = new TsmReference.DefaultNumberBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 84.87544F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 15.12456F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(415, 252);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.33766F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 57.66234F));
            this.tableLayoutPanel3.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.ip, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.port, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.aliveInterval, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.dirPath, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.line, 1, 5);
            this.tableLayoutPanel3.Controls.Add(this.lane, 1, 6);
            this.tableLayoutPanel3.Controls.Add(this.workface, 1, 7);
            this.tableLayoutPanel3.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.label7, 0, 7);
            this.tableLayoutPanel3.Controls.Add(this.label6, 0, 6);
            this.tableLayoutPanel3.Controls.Add(this.label5, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.label4, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.lblTimeoutInterval, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.txtTimeoutInterval, 1, 3);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(6, 6);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(6);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 8;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 25F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(403, 200);
            this.tableLayoutPanel3.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.SteelBlue;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(1, 1);
            this.label1.Margin = new System.Windows.Forms.Padding(1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP Address";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ip
            // 
            this.ip.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ip.BackColor = System.Drawing.SystemColors.Window;
            this.ip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ip.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ip.Location = new System.Drawing.Point(171, 1);
            this.ip.Margin = new System.Windows.Forms.Padding(1);
            this.ip.Name = "ip";
            this.ip.Size = new System.Drawing.Size(231, 23);
            this.ip.TabIndex = 5;
            // 
            // port
            // 
            this.port.Decimal = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.port.Dock = System.Windows.Forms.DockStyle.Fill;
            this.port.Double = 5000D;
            this.port.Float = 5000F;
            this.port.Int = 5000;
            this.port.IsDigit = false;
            this.port.IsError = false;
            this.port.Location = new System.Drawing.Point(171, 26);
            this.port.Margin = new System.Windows.Forms.Padding(1);
            this.port.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.port.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.port.Name = "port";
            this.port.Size = new System.Drawing.Size(231, 23);
            this.port.TabIndex = 6;
            this.port.Text = "5000";
            // 
            // aliveInterval
            // 
            this.aliveInterval.Decimal = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.aliveInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.aliveInterval.Double = 3D;
            this.aliveInterval.Float = 3F;
            this.aliveInterval.Int = 3;
            this.aliveInterval.IsDigit = false;
            this.aliveInterval.IsError = false;
            this.aliveInterval.Location = new System.Drawing.Point(171, 51);
            this.aliveInterval.Margin = new System.Windows.Forms.Padding(1);
            this.aliveInterval.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.aliveInterval.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.aliveInterval.Name = "aliveInterval";
            this.aliveInterval.Size = new System.Drawing.Size(231, 23);
            this.aliveInterval.TabIndex = 6;
            this.aliveInterval.Text = "3";
            // 
            // dirPath
            // 
            this.dirPath.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.dirPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dirPath.Double = 0D;
            this.dirPath.Float = 0F;
            this.dirPath.Int = 0;
            this.dirPath.IsDigit = false;
            this.dirPath.IsError = false;
            this.dirPath.Location = new System.Drawing.Point(171, 101);
            this.dirPath.Margin = new System.Windows.Forms.Padding(1);
            this.dirPath.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.dirPath.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.dirPath.Name = "dirPath";
            this.dirPath.Size = new System.Drawing.Size(231, 23);
            this.dirPath.TabIndex = 6;
            this.dirPath.Text = "C:\\RecipeList";
            // 
            // line
            // 
            this.line.Decimal = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.line.Dock = System.Windows.Forms.DockStyle.Fill;
            this.line.Double = 1D;
            this.line.Float = 1F;
            this.line.Int = 1;
            this.line.IsDigit = false;
            this.line.IsError = false;
            this.line.Location = new System.Drawing.Point(171, 126);
            this.line.Margin = new System.Windows.Forms.Padding(1);
            this.line.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.line.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.line.Name = "line";
            this.line.Size = new System.Drawing.Size(231, 23);
            this.line.TabIndex = 6;
            this.line.Text = "1";
            // 
            // lane
            // 
            this.lane.Decimal = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.lane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lane.Double = 1D;
            this.lane.Float = 1F;
            this.lane.Int = 1;
            this.lane.IsDigit = false;
            this.lane.IsError = false;
            this.lane.Location = new System.Drawing.Point(171, 151);
            this.lane.Margin = new System.Windows.Forms.Padding(1);
            this.lane.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.lane.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.lane.Name = "lane";
            this.lane.Size = new System.Drawing.Size(231, 23);
            this.lane.TabIndex = 6;
            this.lane.Text = "1";
            // 
            // workface
            // 
            this.workface.Dock = System.Windows.Forms.DockStyle.Fill;
            this.workface.Items.AddRange(new object[] {
            "TOP",
            "BOT"});
            this.workface.Location = new System.Drawing.Point(171, 176);
            this.workface.Margin = new System.Windows.Forms.Padding(1);
            this.workface.Name = "workface";
            this.workface.Size = new System.Drawing.Size(231, 23);
            this.workface.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SteelBlue;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1, 26);
            this.label2.Margin = new System.Windows.Forms.Padding(1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(168, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Port Number";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.SteelBlue;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(1, 51);
            this.label3.Margin = new System.Windows.Forms.Padding(1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(168, 23);
            this.label3.TabIndex = 2;
            this.label3.Text = "Heartbeat Interval (s)";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.SteelBlue;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(1, 176);
            this.label7.Margin = new System.Windows.Forms.Padding(1);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(168, 23);
            this.label7.TabIndex = 4;
            this.label7.Text = "Workface";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.SteelBlue;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(1, 151);
            this.label6.Margin = new System.Windows.Forms.Padding(1);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(168, 23);
            this.label6.TabIndex = 4;
            this.label6.Text = "Lane";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.SteelBlue;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(1, 126);
            this.label5.Margin = new System.Windows.Forms.Padding(1);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(168, 23);
            this.label5.TabIndex = 4;
            this.label5.Text = "Line";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.SteelBlue;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(1, 101);
            this.label4.Margin = new System.Windows.Forms.Padding(1);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(168, 23);
            this.label4.TabIndex = 3;
            this.label4.Text = "Recipe List Dir. Path";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTimeoutInterval
            // 
            this.lblTimeoutInterval.BackColor = System.Drawing.Color.SteelBlue;
            this.lblTimeoutInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTimeoutInterval.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTimeoutInterval.ForeColor = System.Drawing.Color.White;
            this.lblTimeoutInterval.Location = new System.Drawing.Point(1, 76);
            this.lblTimeoutInterval.Margin = new System.Windows.Forms.Padding(1);
            this.lblTimeoutInterval.Name = "lblTimeoutInterval";
            this.lblTimeoutInterval.Size = new System.Drawing.Size(168, 23);
            this.lblTimeoutInterval.TabIndex = 2;
            this.lblTimeoutInterval.Text = "Timeout Interval (s)";
            this.lblTimeoutInterval.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTimeoutInterval
            // 
            this.txtTimeoutInterval.Decimal = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.txtTimeoutInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTimeoutInterval.Double = 3D;
            this.txtTimeoutInterval.Float = 3F;
            this.txtTimeoutInterval.Int = 3;
            this.txtTimeoutInterval.IsDigit = false;
            this.txtTimeoutInterval.IsError = false;
            this.txtTimeoutInterval.Location = new System.Drawing.Point(171, 76);
            this.txtTimeoutInterval.Margin = new System.Windows.Forms.Padding(1);
            this.txtTimeoutInterval.Max = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.txtTimeoutInterval.Min = new decimal(new int[] {
            65535,
            0,
            0,
            -2147483648});
            this.txtTimeoutInterval.Name = "txtTimeoutInterval";
            this.txtTimeoutInterval.Size = new System.Drawing.Size(231, 23);
            this.txtTimeoutInterval.TabIndex = 6;
            this.txtTimeoutInterval.Text = "3";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Controls.Add(this.btnApply, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCancel, 2, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 216);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(409, 33);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnApply
            // 
            this.btnApply.BackColor = System.Drawing.Color.SteelBlue;
            this.btnApply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApply.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnApply.ForeColor = System.Drawing.Color.White;
            this.btnApply.Location = new System.Drawing.Point(137, 1);
            this.btnApply.Margin = new System.Windows.Forms.Padding(1);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(134, 31);
            this.btnApply.TabIndex = 0;
            this.btnApply.Text = "APPLY";
            this.btnApply.UseVisualStyleBackColor = false;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.Black;
            this.btnCancel.Location = new System.Drawing.Point(273, 1);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(1);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(135, 31);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // SettingDialog
            // 
            this.AcceptButton = this.btnApply;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(415, 252);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingDialog";
            this.Text = "SettingDialog";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Label label1;
        private TsmReference.IPAddressBox ip;
        private TsmReference.DefaultNumberBox port;
        private TsmReference.DefaultNumberBox aliveInterval;
        private TsmReference.DefaultNumberBox dirPath;
        private TsmReference.DefaultNumberBox line;
        private TsmReference.DefaultNumberBox lane;
        private System.Windows.Forms.ComboBox workface;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblTimeoutInterval;
        private TsmReference.DefaultNumberBox txtTimeoutInterval;
    }
}