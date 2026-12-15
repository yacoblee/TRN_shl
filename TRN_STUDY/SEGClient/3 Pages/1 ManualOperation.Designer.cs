
namespace TSMClientForSEG
{
    partial class ManualOperation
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
            this.btnSmemaUnblock1 = new TsmReference.TButton();
            this.btnSmemaUnblock2 = new TsmReference.TButton();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 327F));
            this.tableLayoutPanel1.Controls.Add(this.btnSmemaUnblock1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnSmemaUnblock2, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(26, 35);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 8;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(789, 365);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // btnSmemaUnblock1
            // 
            this.btnSmemaUnblock1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSmemaUnblock1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSmemaUnblock1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnSmemaUnblock1.ForeColor = System.Drawing.Color.Black;
            this.btnSmemaUnblock1.Location = new System.Drawing.Point(3, 3);
            this.btnSmemaUnblock1.Name = "btnSmemaUnblock1";
            this.btnSmemaUnblock1.Size = new System.Drawing.Size(783, 30);
            this.btnSmemaUnblock1.TabIndex = 0;
            this.btnSmemaUnblock1.Text = "1레인 스메마 차단 해제";
            this.btnSmemaUnblock1.ToolTipDescription = "버튼을 누르면 관련 메시지를 송신한다.";
            this.btnSmemaUnblock1.ToolTipTitle = "메시지 전송 버튼";
            this.btnSmemaUnblock1.UseVisualStyleBackColor = true;
            this.btnSmemaUnblock1.Click += new System.EventHandler(this.btnSmemaUnblock1_Click);
            // 
            // btnSmemaUnblock2
            // 
            this.btnSmemaUnblock2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnSmemaUnblock2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSmemaUnblock2.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnSmemaUnblock2.ForeColor = System.Drawing.Color.Black;
            this.btnSmemaUnblock2.Location = new System.Drawing.Point(3, 39);
            this.btnSmemaUnblock2.Name = "btnSmemaUnblock2";
            this.btnSmemaUnblock2.Size = new System.Drawing.Size(783, 30);
            this.btnSmemaUnblock2.TabIndex = 1;
            this.btnSmemaUnblock2.Text = "2레인 스메마 차단 해제";
            this.btnSmemaUnblock2.ToolTipDescription = "버튼을 누르면 관련 메시지를 송신한다.";
            this.btnSmemaUnblock2.ToolTipTitle = "메시지 전송 버튼";
            this.btnSmemaUnblock2.UseVisualStyleBackColor = true;
            this.btnSmemaUnblock2.Click += new System.EventHandler(this.btnSmemaUnblock2_Click);
            // 
            // ManualOperation
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "ManualOperation";
            this.Padding = new System.Windows.Forms.Padding(26, 35, 26, 35);
            this.Size = new System.Drawing.Size(841, 435);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.TButton btnSmemaUnblock1;
        private TsmReference.TButton btnSmemaUnblock2;
    }
}
