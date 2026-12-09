
namespace LgitClient
{
    partial class LogViewPage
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
            this.btnOpenLogFile = new TsmReference.TButton();
            this.txtLogFilePath = new TsmReference.TTextBox();
            this.rtbLogView = new System.Windows.Forms.RichTextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.rtbLogView, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(20, 25);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 29F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(691, 449);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 3;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 87F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 73F));
            this.tableLayoutPanel2.Controls.Add(this.btnOpenLogFile, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.txtLogFilePath, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(691, 29);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // btnOpenLogFile
            // 
            this.btnOpenLogFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOpenLogFile.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOpenLogFile.Location = new System.Drawing.Point(3, 3);
            this.btnOpenLogFile.Name = "btnOpenLogFile";
            this.btnOpenLogFile.Size = new System.Drawing.Size(81, 23);
            this.btnOpenLogFile.TabIndex = 0;
            this.btnOpenLogFile.Text = "열기";
            this.btnOpenLogFile.ToolTipDescription = "Description";
            this.btnOpenLogFile.ToolTipTitle = "Title";
            this.btnOpenLogFile.UseVisualStyleBackColor = true;
            this.btnOpenLogFile.Click += new System.EventHandler(this.BtnOpenLogFile_Click);
            // 
            // txtLogFilePath
            // 
            this.txtLogFilePath.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLogFilePath.DecimalPlace = 0;
            this.txtLogFilePath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLogFilePath.Double = 0D;
            this.txtLogFilePath.Float = 0F;
            this.txtLogFilePath.ID = 0;
            this.txtLogFilePath.Int = 0;
            this.txtLogFilePath.IsNumber = false;
            this.txtLogFilePath.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLogFilePath.Location = new System.Drawing.Point(90, 3);
            this.txtLogFilePath.Name = "txtLogFilePath";
            this.txtLogFilePath.ReadOnly = true;
            this.txtLogFilePath.Size = new System.Drawing.Size(525, 27);
            this.txtLogFilePath.TabIndex = 1;
            this.txtLogFilePath.ToolTipDescription = "로그 경로를 표시합니다.";
            this.txtLogFilePath.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtLogFilePath.Unit = null;
            // 
            // rtbLogView
            // 
            this.rtbLogView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rtbLogView.Location = new System.Drawing.Point(3, 32);
            this.rtbLogView.Name = "rtbLogView";
            this.rtbLogView.ReadOnly = true;
            this.rtbLogView.Size = new System.Drawing.Size(685, 414);
            this.rtbLogView.TabIndex = 2;
            this.rtbLogView.Text = "";
            // 
            // LogViewPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "LogViewPage";
            this.Padding = new System.Windows.Forms.Padding(20, 25, 20, 25);
            this.Size = new System.Drawing.Size(731, 499);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.TButton btnOpenLogFile;
        private TsmReference.TTextBox txtLogFilePath;
        private System.Windows.Forms.RichTextBox rtbLogView;
    }
}
