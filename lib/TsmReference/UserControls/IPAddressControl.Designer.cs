
namespace TsmReference.UI
{
    partial class IPAddressControl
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
            this.tNumBox4 = new TsmReference.TNumBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tNumBox3 = new TsmReference.TNumBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tNumBox2 = new TsmReference.TNumBox();
            this.tNumBox1 = new TsmReference.TNumBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.SystemColors.Window;
            this.tableLayoutPanel1.ColumnCount = 7;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.tNumBox4, 6, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 5, 1);
            this.tableLayoutPanel1.Controls.Add(this.tNumBox3, 4, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.tNumBox2, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.tNumBox1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 1, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(205, 35);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tNumBox4
            // 
            this.tNumBox4.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tNumBox4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tNumBox4.Location = new System.Drawing.Point(159, 9);
            this.tNumBox4.Margin = new System.Windows.Forms.Padding(0);
            this.tNumBox4.Name = "tNumBox4";
            this.tNumBox4.Size = new System.Drawing.Size(46, 16);
            this.tNumBox4.TabIndex = 3;
            this.tNumBox4.Text = "255";
            this.tNumBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tNumBox4.Unit = "";
            this.tNumBox4.Value = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.tNumBox4.ValueDecimalPlaces = 0;
            this.tNumBox4.ValueMaximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.tNumBox4.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.tNumBox4.Validated += new System.EventHandler(this.tNumBox4_Validated);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(149, 9);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(10, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = ".";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tNumBox3
            // 
            this.tNumBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tNumBox3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tNumBox3.Location = new System.Drawing.Point(106, 9);
            this.tNumBox3.Margin = new System.Windows.Forms.Padding(0);
            this.tNumBox3.Name = "tNumBox3";
            this.tNumBox3.Size = new System.Drawing.Size(43, 16);
            this.tNumBox3.TabIndex = 2;
            this.tNumBox3.Text = "255";
            this.tNumBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tNumBox3.Unit = "";
            this.tNumBox3.Value = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.tNumBox3.ValueDecimalPlaces = 0;
            this.tNumBox3.ValueMaximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.tNumBox3.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.tNumBox3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tNumBox3_KeyDown);
            this.tNumBox3.Validated += new System.EventHandler(this.tNumBox3_Validated);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(96, 9);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(10, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = ".";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tNumBox2
            // 
            this.tNumBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tNumBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tNumBox2.Location = new System.Drawing.Point(53, 9);
            this.tNumBox2.Margin = new System.Windows.Forms.Padding(0);
            this.tNumBox2.Name = "tNumBox2";
            this.tNumBox2.Size = new System.Drawing.Size(43, 16);
            this.tNumBox2.TabIndex = 1;
            this.tNumBox2.Text = "255";
            this.tNumBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tNumBox2.Unit = "";
            this.tNumBox2.Value = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.tNumBox2.ValueDecimalPlaces = 0;
            this.tNumBox2.ValueMaximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.tNumBox2.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.tNumBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tNumBox2_KeyDown);
            this.tNumBox2.Validated += new System.EventHandler(this.tNumBox2_Validated);
            // 
            // tNumBox1
            // 
            this.tNumBox1.BackColor = System.Drawing.SystemColors.Window;
            this.tNumBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tNumBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tNumBox1.Location = new System.Drawing.Point(0, 9);
            this.tNumBox1.Margin = new System.Windows.Forms.Padding(0);
            this.tNumBox1.Name = "tNumBox1";
            this.tNumBox1.Size = new System.Drawing.Size(43, 16);
            this.tNumBox1.TabIndex = 0;
            this.tNumBox1.Text = "255";
            this.tNumBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.tNumBox1.Unit = "";
            this.tNumBox1.Value = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.tNumBox1.ValueDecimalPlaces = 0;
            this.tNumBox1.ValueMaximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.tNumBox1.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.tNumBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tNumBox1_KeyDown);
            this.tNumBox1.Validated += new System.EventHandler(this.tNumBox1_Validated);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(43, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(10, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = ".";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // IPAddressControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "IPAddressControl";
            this.Size = new System.Drawing.Size(205, 35);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TNumBox tNumBox1;
        private TNumBox tNumBox2;
        private TNumBox tNumBox3;
        private TNumBox tNumBox4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}
