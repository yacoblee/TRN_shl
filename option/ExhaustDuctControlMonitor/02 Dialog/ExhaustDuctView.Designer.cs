namespace ExhaustDuctControl
{
    partial class ExhaustDuctView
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.btnResetAlarm = new System.Windows.Forms.Button();
            this.btnReturnOrigin = new System.Windows.Forms.Button();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.lblName3 = new System.Windows.Forms.Label();
            this.lblValue1 = new System.Windows.Forms.Label();
            this.lblName1 = new System.Windows.Forms.Label();
            this.lblValue2 = new System.Windows.Forms.Label();
            this.lblName2 = new System.Windows.Forms.Label();
            this.lblValue3 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblValue5 = new System.Windows.Forms.Label();
            this.lblValue4 = new System.Windows.Forms.Label();
            this.lblName5 = new System.Windows.Forms.Label();
            this.lblName4 = new System.Windows.Forms.Label();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.lblName6 = new System.Windows.Forms.Label();
            this.lblValue6 = new System.Windows.Forms.Label();
            this.lblValue7 = new System.Windows.Forms.Label();
            this.lblValue8 = new System.Windows.Forms.Label();
            this.lblName7 = new System.Windows.Forms.Label();
            this.lblName8 = new System.Windows.Forms.Label();
            this.lblName9 = new System.Windows.Forms.Label();
            this.lblValue9 = new System.Windows.Forms.Label();
            this.btnShowLog = new System.Windows.Forms.Button();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.SteelBlue;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblTitle.Font = new System.Drawing.Font("나눔스퀘어 네오 Regular", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(5, 5);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(5);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(346, 70);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "DUCT (1)";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblTitle_MouseDoubleClick);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.btnResetAlarm, 1, 0);
            this.tableLayoutPanel3.Controls.Add(this.btnReturnOrigin, 0, 0);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(5, 445);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(346, 44);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // btnResetAlarm
            // 
            this.btnResetAlarm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnResetAlarm.Font = new System.Drawing.Font("나눔스퀘어 네오 OTF Regular", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnResetAlarm.Location = new System.Drawing.Point(176, 3);
            this.btnResetAlarm.Name = "btnResetAlarm";
            this.btnResetAlarm.Size = new System.Drawing.Size(167, 38);
            this.btnResetAlarm.TabIndex = 3;
            this.btnResetAlarm.Text = "알람 리셋";
            this.btnResetAlarm.UseVisualStyleBackColor = true;
            this.btnResetAlarm.Click += new System.EventHandler(this.btnResetAlarm_Click);
            // 
            // btnReturnOrigin
            // 
            this.btnReturnOrigin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnReturnOrigin.Font = new System.Drawing.Font("나눔스퀘어 네오 OTF Regular", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnReturnOrigin.Location = new System.Drawing.Point(3, 3);
            this.btnReturnOrigin.Name = "btnReturnOrigin";
            this.btnReturnOrigin.Size = new System.Drawing.Size(167, 38);
            this.btnReturnOrigin.TabIndex = 2;
            this.btnReturnOrigin.Text = "원점 복귀";
            this.btnReturnOrigin.UseVisualStyleBackColor = true;
            this.btnReturnOrigin.Click += new System.EventHandler(this.btnReturnOrigin_Click);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 2;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.lblName3, 0, 2);
            this.tableLayoutPanel4.Controls.Add(this.lblValue1, 1, 0);
            this.tableLayoutPanel4.Controls.Add(this.lblName1, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.lblValue2, 1, 1);
            this.tableLayoutPanel4.Controls.Add(this.lblName2, 0, 1);
            this.tableLayoutPanel4.Controls.Add(this.lblValue3, 1, 2);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(5, 75);
            this.tableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.tableLayoutPanel4.RowCount = 3;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(346, 119);
            this.tableLayoutPanel4.TabIndex = 5;
            // 
            // lblName3
            // 
            this.lblName3.AutoSize = true;
            this.lblName3.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName3.ForeColor = System.Drawing.Color.White;
            this.lblName3.Location = new System.Drawing.Point(3, 89);
            this.lblName3.Margin = new System.Windows.Forms.Padding(3);
            this.lblName3.Name = "lblName3";
            this.lblName3.Size = new System.Drawing.Size(167, 27);
            this.lblName3.TabIndex = 6;
            this.lblName3.Text = "하한";
            this.lblName3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblValue1
            // 
            this.lblValue1.AutoSize = true;
            this.lblValue1.BackColor = System.Drawing.Color.White;
            this.lblValue1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue1.Location = new System.Drawing.Point(176, 23);
            this.lblValue1.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue1.Name = "lblValue1";
            this.lblValue1.Size = new System.Drawing.Size(167, 27);
            this.lblValue1.TabIndex = 2;
            this.lblValue1.Text = "0000 [pa]";
            this.lblValue1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblName1
            // 
            this.lblName1.AutoSize = true;
            this.lblName1.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName1.ForeColor = System.Drawing.Color.White;
            this.lblName1.Location = new System.Drawing.Point(3, 23);
            this.lblName1.Margin = new System.Windows.Forms.Padding(3);
            this.lblName1.Name = "lblName1";
            this.lblName1.Size = new System.Drawing.Size(167, 27);
            this.lblName1.TabIndex = 1;
            this.lblName1.Text = "배기덕트압력";
            this.lblName1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblValue2
            // 
            this.lblValue2.AutoSize = true;
            this.lblValue2.BackColor = System.Drawing.Color.White;
            this.lblValue2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue2.Location = new System.Drawing.Point(176, 56);
            this.lblValue2.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue2.Name = "lblValue2";
            this.lblValue2.Size = new System.Drawing.Size(167, 27);
            this.lblValue2.TabIndex = 3;
            this.lblValue2.Text = "0000 [pa]";
            this.lblValue2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValue2.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblValue2_MouseDoubleClick);
            // 
            // lblName2
            // 
            this.lblName2.AutoSize = true;
            this.lblName2.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName2.ForeColor = System.Drawing.Color.White;
            this.lblName2.Location = new System.Drawing.Point(3, 56);
            this.lblName2.Margin = new System.Windows.Forms.Padding(3);
            this.lblName2.Name = "lblName2";
            this.lblName2.Size = new System.Drawing.Size(167, 27);
            this.lblName2.TabIndex = 4;
            this.lblName2.Text = "상한";
            this.lblName2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblValue3
            // 
            this.lblValue3.AutoSize = true;
            this.lblValue3.BackColor = System.Drawing.Color.White;
            this.lblValue3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue3.Location = new System.Drawing.Point(176, 89);
            this.lblValue3.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue3.Name = "lblValue3";
            this.lblValue3.Size = new System.Drawing.Size(167, 27);
            this.lblValue3.TabIndex = 3;
            this.lblValue3.Text = "0000 [pa]";
            this.lblValue3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValue3.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblValue3_MouseDoubleClick);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.lblValue5, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblValue4, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblName5, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblName4, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(5, 194);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(346, 86);
            this.tableLayoutPanel1.TabIndex = 7;
            // 
            // lblValue5
            // 
            this.lblValue5.AutoSize = true;
            this.lblValue5.BackColor = System.Drawing.Color.White;
            this.lblValue5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue5.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue5.Location = new System.Drawing.Point(176, 56);
            this.lblValue5.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue5.Name = "lblValue5";
            this.lblValue5.Size = new System.Drawing.Size(167, 27);
            this.lblValue5.TabIndex = 0;
            this.lblValue5.Text = "000 [%]";
            this.lblValue5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValue5.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblValue5_MouseDoubleClick);
            // 
            // lblValue4
            // 
            this.lblValue4.AutoSize = true;
            this.lblValue4.BackColor = System.Drawing.Color.White;
            this.lblValue4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue4.Location = new System.Drawing.Point(176, 23);
            this.lblValue4.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue4.Name = "lblValue4";
            this.lblValue4.Size = new System.Drawing.Size(167, 27);
            this.lblValue4.TabIndex = 0;
            this.lblValue4.Text = "000 [%]";
            this.lblValue4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblName5
            // 
            this.lblName5.AutoSize = true;
            this.lblName5.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName5.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName5.ForeColor = System.Drawing.Color.White;
            this.lblName5.Location = new System.Drawing.Point(3, 56);
            this.lblName5.Margin = new System.Windows.Forms.Padding(3);
            this.lblName5.Name = "lblName5";
            this.lblName5.Size = new System.Drawing.Size(167, 27);
            this.lblName5.TabIndex = 0;
            this.lblName5.Text = "덕트 개폐량 설정값";
            this.lblName5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblName4
            // 
            this.lblName4.AutoSize = true;
            this.lblName4.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName4.ForeColor = System.Drawing.Color.White;
            this.lblName4.Location = new System.Drawing.Point(3, 23);
            this.lblName4.Margin = new System.Windows.Forms.Padding(3);
            this.lblName4.Name = "lblName4";
            this.lblName4.Size = new System.Drawing.Size(167, 27);
            this.lblName4.TabIndex = 0;
            this.lblName4.Text = "덕트 개폐량 현재값";
            this.lblName4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.lblName6, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblValue6, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblValue7, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblValue8, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.lblName7, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblName8, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.lblName9, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.lblValue9, 1, 3);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(5, 280);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.Padding = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 33F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(346, 152);
            this.tableLayoutPanel2.TabIndex = 8;
            // 
            // lblName6
            // 
            this.lblName6.AutoSize = true;
            this.lblName6.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName6.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName6.ForeColor = System.Drawing.Color.White;
            this.lblName6.Location = new System.Drawing.Point(3, 23);
            this.lblName6.Margin = new System.Windows.Forms.Padding(3);
            this.lblName6.Name = "lblName6";
            this.lblName6.Size = new System.Drawing.Size(167, 27);
            this.lblName6.TabIndex = 0;
            this.lblName6.Text = "시작속도 PPS";
            this.lblName6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblValue6
            // 
            this.lblValue6.AutoSize = true;
            this.lblValue6.BackColor = System.Drawing.Color.White;
            this.lblValue6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue6.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue6.ForeColor = System.Drawing.Color.DarkGray;
            this.lblValue6.Location = new System.Drawing.Point(176, 23);
            this.lblValue6.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue6.Name = "lblValue6";
            this.lblValue6.Size = new System.Drawing.Size(167, 27);
            this.lblValue6.TabIndex = 0;
            this.lblValue6.Text = "100";
            this.lblValue6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValue6.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblValue6_MouseDoubleClick);
            // 
            // lblValue7
            // 
            this.lblValue7.AutoSize = true;
            this.lblValue7.BackColor = System.Drawing.Color.White;
            this.lblValue7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue7.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue7.ForeColor = System.Drawing.Color.DarkGray;
            this.lblValue7.Location = new System.Drawing.Point(176, 56);
            this.lblValue7.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue7.Name = "lblValue7";
            this.lblValue7.Size = new System.Drawing.Size(167, 27);
            this.lblValue7.TabIndex = 0;
            this.lblValue7.Text = "50";
            this.lblValue7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValue7.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblValue7_MouseDoubleClick);
            // 
            // lblValue8
            // 
            this.lblValue8.AutoSize = true;
            this.lblValue8.BackColor = System.Drawing.Color.White;
            this.lblValue8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue8.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue8.ForeColor = System.Drawing.Color.DarkGray;
            this.lblValue8.Location = new System.Drawing.Point(176, 89);
            this.lblValue8.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue8.Name = "lblValue8";
            this.lblValue8.Size = new System.Drawing.Size(167, 27);
            this.lblValue8.TabIndex = 0;
            this.lblValue8.Text = "100 [ms]";
            this.lblValue8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValue8.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblValue8_MouseDoubleClick);
            // 
            // lblName7
            // 
            this.lblName7.AutoSize = true;
            this.lblName7.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName7.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName7.ForeColor = System.Drawing.Color.White;
            this.lblName7.Location = new System.Drawing.Point(3, 56);
            this.lblName7.Margin = new System.Windows.Forms.Padding(3);
            this.lblName7.Name = "lblName7";
            this.lblName7.Size = new System.Drawing.Size(167, 27);
            this.lblName7.TabIndex = 0;
            this.lblName7.Text = "최대속도 PPS";
            this.lblName7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblName8
            // 
            this.lblName8.AutoSize = true;
            this.lblName8.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName8.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName8.ForeColor = System.Drawing.Color.White;
            this.lblName8.Location = new System.Drawing.Point(3, 89);
            this.lblName8.Margin = new System.Windows.Forms.Padding(3);
            this.lblName8.Name = "lblName8";
            this.lblName8.Size = new System.Drawing.Size(167, 27);
            this.lblName8.TabIndex = 0;
            this.lblName8.Text = "가속시간";
            this.lblName8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblName9
            // 
            this.lblName9.AutoSize = true;
            this.lblName9.BackColor = System.Drawing.Color.DarkGreen;
            this.lblName9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblName9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblName9.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblName9.ForeColor = System.Drawing.Color.White;
            this.lblName9.Location = new System.Drawing.Point(3, 122);
            this.lblName9.Margin = new System.Windows.Forms.Padding(3);
            this.lblName9.Name = "lblName9";
            this.lblName9.Size = new System.Drawing.Size(167, 27);
            this.lblName9.TabIndex = 0;
            this.lblName9.Text = "감속시간";
            this.lblName9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblValue9
            // 
            this.lblValue9.AutoSize = true;
            this.lblValue9.BackColor = System.Drawing.Color.White;
            this.lblValue9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValue9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblValue9.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblValue9.ForeColor = System.Drawing.Color.DarkGray;
            this.lblValue9.Location = new System.Drawing.Point(176, 122);
            this.lblValue9.Margin = new System.Windows.Forms.Padding(3);
            this.lblValue9.Name = "lblValue9";
            this.lblValue9.Size = new System.Drawing.Size(167, 27);
            this.lblValue9.TabIndex = 1;
            this.lblValue9.Text = "100 [ms]";
            this.lblValue9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblValue9.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.lblValue9_MouseDoubleClick);
            // 
            // btnShowLog
            // 
            this.btnShowLog.Font = new System.Drawing.Font("나눔스퀘어 네오 OTF Regular", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnShowLog.Location = new System.Drawing.Point(5, 495);
            this.btnShowLog.Name = "btnShowLog";
            this.btnShowLog.Size = new System.Drawing.Size(343, 40);
            this.btnShowLog.TabIndex = 9;
            this.btnShowLog.Text = "LOG";
            this.btnShowLog.UseVisualStyleBackColor = true;
            this.btnShowLog.Click += new System.EventHandler(this.btnShowLog_Click);
            // 
            // ExhaustDuctView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnShowLog);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.tableLayoutPanel4);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tableLayoutPanel3);
            this.Font = new System.Drawing.Font("나눔스퀘어 네오 Regular", 8.999999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(10);
            this.Name = "ExhaustDuctView";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Size = new System.Drawing.Size(356, 542);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private System.Windows.Forms.Button btnResetAlarm;
        private System.Windows.Forms.Button btnReturnOrigin;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.Label lblName3;
        private System.Windows.Forms.Label lblValue1;
        private System.Windows.Forms.Label lblName1;
        private System.Windows.Forms.Label lblValue2;
        private System.Windows.Forms.Label lblName2;
        private System.Windows.Forms.Label lblValue3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblValue5;
        private System.Windows.Forms.Label lblValue4;
        private System.Windows.Forms.Label lblName5;
        private System.Windows.Forms.Label lblName4;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label lblName6;
        private System.Windows.Forms.Label lblValue6;
        private System.Windows.Forms.Label lblValue7;
        private System.Windows.Forms.Label lblValue8;
        private System.Windows.Forms.Label lblName7;
        private System.Windows.Forms.Label lblName8;
        private System.Windows.Forms.Label lblName9;
        private System.Windows.Forms.Label lblValue9;
        private System.Windows.Forms.Button btnShowLog;
    }
}
