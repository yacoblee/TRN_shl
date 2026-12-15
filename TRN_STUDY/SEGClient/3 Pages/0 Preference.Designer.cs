
namespace TSMClientForSEG
{
    partial class Preference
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tButton1 = new TsmReference.TButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.txtPort = new TsmReference.TNumBox();
            this.defaultLabel2 = new TsmReference.TLabel();
            this.defaultLabel3 = new TsmReference.TLabel();
            this.txtEquipmentName = new TsmReference.TTextBox();
            this.defaultLabel4 = new TsmReference.TLabel();
            this.defaultLabel5 = new TsmReference.TLabel();
            this.nbxRetryNumber = new TsmReference.TNumBox();
            this.nbxRetryInterval = new TsmReference.TNumBox();
            this.tLabel1 = new TsmReference.TLabel();
            this.nbxSameJobDelayTime = new TsmReference.TNumBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.panel1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(20, 25);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 88.64542F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 11.35458F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(903, 628);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.tButton1, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 560);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(897, 64);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // tButton1
            // 
            this.tButton1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tButton1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold);
            this.tButton1.Location = new System.Drawing.Point(376, 4);
            this.tButton1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tButton1.Name = "tButton1";
            this.tButton1.Size = new System.Drawing.Size(144, 56);
            this.tButton1.TabIndex = 6;
            this.tButton1.Text = "SAVE";
            this.tButton1.ToolTipDescription = "Description";
            this.tButton1.ToolTipTitle = "Title";
            this.tButton1.UseVisualStyleBackColor = true;
            this.tButton1.Click += new System.EventHandler(this.tButton1_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 4);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(897, 548);
            this.panel1.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel3);
            this.groupBox1.Location = new System.Drawing.Point(292, 200);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(332, 272);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Server";
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 121F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.Controls.Add(this.txtPort, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.defaultLabel2, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.defaultLabel3, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.txtEquipmentName, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.defaultLabel4, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.defaultLabel5, 0, 4);
            this.tableLayoutPanel3.Controls.Add(this.nbxRetryNumber, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.nbxRetryInterval, 1, 4);
            this.tableLayoutPanel3.Controls.Add(this.tLabel1, 0, 5);
            this.tableLayoutPanel3.Controls.Add(this.nbxSameJobDelayTime, 1, 5);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 20);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 7;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(326, 248);
            this.tableLayoutPanel3.TabIndex = 0;
            // 
            // txtPort
            // 
            this.txtPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPort.Location = new System.Drawing.Point(124, 32);
            this.txtPort.Multiline = true;
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(199, 23);
            this.txtPort.TabIndex = 2;
            this.txtPort.Text = "5000";
            this.txtPort.Unit = "";
            this.txtPort.Value = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.txtPort.ValueDecimalPlaces = 0;
            this.txtPort.ValueMaximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.txtPort.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // defaultLabel2
            // 
            this.defaultLabel2.AutoSize = true;
            this.defaultLabel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.defaultLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.defaultLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultLabel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.defaultLabel2.ForeColor = System.Drawing.Color.Black;
            this.defaultLabel2.Location = new System.Drawing.Point(3, 32);
            this.defaultLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.defaultLabel2.Name = "defaultLabel2";
            this.defaultLabel2.Size = new System.Drawing.Size(115, 23);
            this.defaultLabel2.TabIndex = 5;
            this.defaultLabel2.Text = "포트 번호";
            this.defaultLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // defaultLabel3
            // 
            this.defaultLabel3.AutoSize = true;
            this.defaultLabel3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.defaultLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.defaultLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultLabel3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.defaultLabel3.ForeColor = System.Drawing.Color.Black;
            this.defaultLabel3.Location = new System.Drawing.Point(3, 61);
            this.defaultLabel3.Margin = new System.Windows.Forms.Padding(3);
            this.defaultLabel3.Name = "defaultLabel3";
            this.defaultLabel3.Size = new System.Drawing.Size(115, 23);
            this.defaultLabel3.TabIndex = 7;
            this.defaultLabel3.Text = "설비명";
            this.defaultLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtEquipmentName
            // 
            this.txtEquipmentName.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEquipmentName.Location = new System.Drawing.Point(124, 61);
            this.txtEquipmentName.Name = "txtEquipmentName";
            this.txtEquipmentName.Size = new System.Drawing.Size(199, 23);
            this.txtEquipmentName.TabIndex = 3;
            this.txtEquipmentName.Text = "Reflow";
            this.txtEquipmentName.ToolTipDescription = "서버에 전송할 설비명을 작성한다.";
            // 
            // defaultLabel4
            // 
            this.defaultLabel4.AutoSize = true;
            this.defaultLabel4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.defaultLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.defaultLabel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultLabel4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.defaultLabel4.ForeColor = System.Drawing.Color.Black;
            this.defaultLabel4.Location = new System.Drawing.Point(3, 90);
            this.defaultLabel4.Margin = new System.Windows.Forms.Padding(3);
            this.defaultLabel4.Name = "defaultLabel4";
            this.defaultLabel4.Size = new System.Drawing.Size(115, 23);
            this.defaultLabel4.TabIndex = 9;
            this.defaultLabel4.Text = "재시도 횟수 (회)";
            this.defaultLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // defaultLabel5
            // 
            this.defaultLabel5.AutoSize = true;
            this.defaultLabel5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.defaultLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.defaultLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.defaultLabel5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.defaultLabel5.ForeColor = System.Drawing.Color.Black;
            this.defaultLabel5.Location = new System.Drawing.Point(3, 119);
            this.defaultLabel5.Margin = new System.Windows.Forms.Padding(3);
            this.defaultLabel5.Name = "defaultLabel5";
            this.defaultLabel5.Size = new System.Drawing.Size(115, 23);
            this.defaultLabel5.TabIndex = 10;
            this.defaultLabel5.Text = "재시도 간격 (ms)";
            this.defaultLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nbxRetryNumber
            // 
            this.nbxRetryNumber.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbxRetryNumber.Location = new System.Drawing.Point(124, 90);
            this.nbxRetryNumber.Name = "nbxRetryNumber";
            this.nbxRetryNumber.Size = new System.Drawing.Size(199, 23);
            this.nbxRetryNumber.TabIndex = 4;
            this.nbxRetryNumber.Text = "3";
            this.nbxRetryNumber.Unit = "";
            this.nbxRetryNumber.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.nbxRetryNumber.ValueDecimalPlaces = 0;
            this.nbxRetryNumber.ValueMaximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nbxRetryNumber.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // nbxRetryInterval
            // 
            this.nbxRetryInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbxRetryInterval.Location = new System.Drawing.Point(124, 119);
            this.nbxRetryInterval.Name = "nbxRetryInterval";
            this.nbxRetryInterval.Size = new System.Drawing.Size(199, 23);
            this.nbxRetryInterval.TabIndex = 5;
            this.nbxRetryInterval.Text = "3000";
            this.nbxRetryInterval.Unit = "";
            this.nbxRetryInterval.Value = new decimal(new int[] {
            3000,
            0,
            0,
            0});
            this.nbxRetryInterval.ValueDecimalPlaces = 0;
            this.nbxRetryInterval.ValueMaximum = new decimal(new int[] {
            600000,
            0,
            0,
            0});
            this.nbxRetryInterval.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // tLabel1
            // 
            this.tLabel1.AutoSize = true;
            this.tLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel1.ForeColor = System.Drawing.Color.Black;
            this.tLabel1.Location = new System.Drawing.Point(3, 148);
            this.tLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel1.Name = "tLabel1";
            this.tLabel1.Size = new System.Drawing.Size(115, 23);
            this.tLabel1.TabIndex = 11;
            this.tLabel1.Text = "동종 지연 시간 (s)";
            this.tLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nbxSameJobDelayTime
            // 
            this.nbxSameJobDelayTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nbxSameJobDelayTime.Location = new System.Drawing.Point(124, 148);
            this.nbxSameJobDelayTime.Name = "nbxSameJobDelayTime";
            this.nbxSameJobDelayTime.Size = new System.Drawing.Size(199, 23);
            this.nbxSameJobDelayTime.TabIndex = 5;
            this.nbxSameJobDelayTime.Text = "30";
            this.nbxSameJobDelayTime.Unit = "";
            this.nbxSameJobDelayTime.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nbxSameJobDelayTime.ValueDecimalPlaces = 0;
            this.nbxSameJobDelayTime.ValueMaximum = new decimal(new int[] {
            600000,
            0,
            0,
            0});
            this.nbxSameJobDelayTime.ValueMinimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            // 
            // Preference
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Preference";
            this.Padding = new System.Windows.Forms.Padding(20, 25, 20, 25);
            this.Size = new System.Drawing.Size(943, 678);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private TsmReference.TNumBox txtPort;
        private TsmReference.TLabel defaultLabel2;
        private TsmReference.TButton tButton1;
        private TsmReference.TLabel defaultLabel3;
        private TsmReference.TTextBox txtEquipmentName;
        private TsmReference.TLabel defaultLabel4;
        private TsmReference.TLabel defaultLabel5;
        private TsmReference.TNumBox nbxRetryNumber;
        private TsmReference.TNumBox nbxRetryInterval;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TNumBox nbxSameJobDelayTime;
    }
}
