namespace TSM_Reflow._05_UI.Forms
{
    partial class AlarmGuideDialog
    {
        /// <summary>
        /// 디자이너에서 사용하는 구성 요소
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 리소스를 해제한다.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// 화면의 컨트롤을 초기화한다.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlarmGuideDialog));
            this.listAlarms = new System.Windows.Forms.ListBox();
            this.labelAlarmList = new System.Windows.Forms.Label();
            this.labelAlarmMessage = new System.Windows.Forms.Label();
            this.txtAlarmMessage = new System.Windows.Forms.TextBox();
            this.labelCause = new System.Windows.Forms.Label();
            this.txtCause = new System.Windows.Forms.TextBox();
            this.labelAction = new System.Windows.Forms.Label();
            this.txtAction = new System.Windows.Forms.TextBox();
            this.labelImage = new System.Windows.Forms.Label();
            this.pictureAlarmGuide = new System.Windows.Forms.PictureBox();
            this.labelNoImage = new System.Windows.Forms.Label();
            this.buttonImagePrevious = new System.Windows.Forms.Button();
            this.labelImageCount = new System.Windows.Forms.Label();
            this.buttonImageNext = new System.Windows.Forms.Button();
            this.buttonImageZoom = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureAlarmGuide)).BeginInit();
            this.SuspendLayout();
            // 
            // listAlarms
            // 
            this.listAlarms.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listAlarms.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.listAlarms.FormattingEnabled = true;
            this.listAlarms.HorizontalScrollbar = true;
            this.listAlarms.ItemHeight = 20;
            this.listAlarms.Location = new System.Drawing.Point(12, 43);
            this.listAlarms.Name = "listAlarms";
            this.listAlarms.Size = new System.Drawing.Size(280, 524);
            this.listAlarms.TabIndex = 0;
            this.listAlarms.SelectedIndexChanged += new System.EventHandler(this.listAlarms_SelectedIndexChanged);
            this.listAlarms.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.listAlarms_Format);
            // 
            // labelAlarmList
            // 
            this.labelAlarmList.AutoSize = true;
            this.labelAlarmList.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelAlarmList.Location = new System.Drawing.Point(12, 15);
            this.labelAlarmList.Name = "labelAlarmList";
            this.labelAlarmList.Size = new System.Drawing.Size(103, 19);
            this.labelAlarmList.TabIndex = 1;
            this.labelAlarmList.Text = "발생 알람 목록";
            // 
            // labelAlarmMessage
            // 
            this.labelAlarmMessage.AutoSize = true;
            this.labelAlarmMessage.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelAlarmMessage.Location = new System.Drawing.Point(310, 15);
            this.labelAlarmMessage.Name = "labelAlarmMessage";
            this.labelAlarmMessage.Size = new System.Drawing.Size(70, 19);
            this.labelAlarmMessage.TabIndex = 2;
            this.labelAlarmMessage.Text = "알람 내용";
            // 
            // txtAlarmMessage
            // 
            this.txtAlarmMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAlarmMessage.BackColor = System.Drawing.Color.White;
            this.txtAlarmMessage.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtAlarmMessage.Location = new System.Drawing.Point(310, 43);
            this.txtAlarmMessage.Multiline = true;
            this.txtAlarmMessage.Name = "txtAlarmMessage";
            this.txtAlarmMessage.ReadOnly = true;
            this.txtAlarmMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAlarmMessage.Size = new System.Drawing.Size(712, 65);
            this.txtAlarmMessage.TabIndex = 3;
            this.txtAlarmMessage.TabStop = false;
            // 
            // labelCause
            // 
            this.labelCause.AutoSize = true;
            this.labelCause.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelCause.Location = new System.Drawing.Point(310, 125);
            this.labelCause.Name = "labelCause";
            this.labelCause.Size = new System.Drawing.Size(70, 19);
            this.labelCause.TabIndex = 4;
            this.labelCause.Text = "발생 원인";
            // 
            // txtCause
            // 
            this.txtCause.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCause.BackColor = System.Drawing.Color.White;
            this.txtCause.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtCause.Location = new System.Drawing.Point(310, 153);
            this.txtCause.Multiline = true;
            this.txtCause.Name = "txtCause";
            this.txtCause.ReadOnly = true;
            this.txtCause.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCause.Size = new System.Drawing.Size(712, 160);
            this.txtCause.TabIndex = 5;
            this.txtCause.TabStop = false;
            // 
            // labelAction
            // 
            this.labelAction.AutoSize = true;
            this.labelAction.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelAction.Location = new System.Drawing.Point(310, 330);
            this.labelAction.Name = "labelAction";
            this.labelAction.Size = new System.Drawing.Size(70, 19);
            this.labelAction.TabIndex = 6;
            this.labelAction.Text = "조치 방법";
            // 
            // txtAction
            // 
            this.txtAction.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAction.BackColor = System.Drawing.Color.White;
            this.txtAction.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtAction.Location = new System.Drawing.Point(310, 358);
            this.txtAction.Multiline = true;
            this.txtAction.Name = "txtAction";
            this.txtAction.ReadOnly = true;
            this.txtAction.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAction.Size = new System.Drawing.Size(712, 209);
            this.txtAction.TabIndex = 7;
            this.txtAction.TabStop = false;
            // 
            // labelImage
            // 
            this.labelImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImage.AutoSize = true;
            this.labelImage.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelImage.Location = new System.Drawing.Point(680, 15);
            this.labelImage.Name = "labelImage";
            this.labelImage.Size = new System.Drawing.Size(98, 19);
            this.labelImage.TabIndex = 8;
            this.labelImage.Text = "가이드 이미지";
            this.labelImage.Visible = false;
            // 
            // pictureAlarmGuide
            // 
            this.pictureAlarmGuide.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureAlarmGuide.BackColor = System.Drawing.Color.Gainsboro;
            this.pictureAlarmGuide.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureAlarmGuide.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureAlarmGuide.Location = new System.Drawing.Point(680, 43);
            this.pictureAlarmGuide.Name = "pictureAlarmGuide";
            this.pictureAlarmGuide.Size = new System.Drawing.Size(342, 400);
            this.pictureAlarmGuide.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureAlarmGuide.TabIndex = 9;
            this.pictureAlarmGuide.TabStop = false;
            this.pictureAlarmGuide.Visible = false;
            this.pictureAlarmGuide.DoubleClick += new System.EventHandler(this.buttonImageZoom_Click);
            // 
            // labelNoImage
            // 
            this.labelNoImage.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.labelNoImage.BackColor = System.Drawing.Color.Gainsboro;
            this.labelNoImage.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelNoImage.ForeColor = System.Drawing.Color.DimGray;
            this.labelNoImage.Location = new System.Drawing.Point(705, 215);
            this.labelNoImage.Name = "labelNoImage";
            this.labelNoImage.Size = new System.Drawing.Size(292, 50);
            this.labelNoImage.TabIndex = 10;
            this.labelNoImage.Text = "등록된 이미지가 없습니다.";
            this.labelNoImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelNoImage.Visible = false;
            // 
            // buttonImagePrevious
            // 
            this.buttonImagePrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImagePrevious.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.buttonImagePrevious.Location = new System.Drawing.Point(680, 455);
            this.buttonImagePrevious.Name = "buttonImagePrevious";
            this.buttonImagePrevious.Size = new System.Drawing.Size(100, 36);
            this.buttonImagePrevious.TabIndex = 1;
            this.buttonImagePrevious.Text = "이전";
            this.buttonImagePrevious.UseVisualStyleBackColor = true;
            this.buttonImagePrevious.Visible = false;
            this.buttonImagePrevious.Click += new System.EventHandler(this.buttonImagePrevious_Click);
            // 
            // labelImageCount
            // 
            this.labelImageCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImageCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelImageCount.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelImageCount.Location = new System.Drawing.Point(790, 455);
            this.labelImageCount.Name = "labelImageCount";
            this.labelImageCount.Size = new System.Drawing.Size(122, 36);
            this.labelImageCount.TabIndex = 12;
            this.labelImageCount.Text = "이미지 0 / 3";
            this.labelImageCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelImageCount.Visible = false;
            // 
            // buttonImageNext
            // 
            this.buttonImageNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImageNext.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.buttonImageNext.Location = new System.Drawing.Point(922, 455);
            this.buttonImageNext.Name = "buttonImageNext";
            this.buttonImageNext.Size = new System.Drawing.Size(100, 36);
            this.buttonImageNext.TabIndex = 2;
            this.buttonImageNext.Text = "다음";
            this.buttonImageNext.UseVisualStyleBackColor = true;
            this.buttonImageNext.Visible = false;
            this.buttonImageNext.Click += new System.EventHandler(this.buttonImageNext_Click);
            // 
            // buttonImageZoom
            // 
            this.buttonImageZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImageZoom.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.buttonImageZoom.Location = new System.Drawing.Point(680, 501);
            this.buttonImageZoom.Name = "buttonImageZoom";
            this.buttonImageZoom.Size = new System.Drawing.Size(342, 36);
            this.buttonImageZoom.TabIndex = 3;
            this.buttonImageZoom.Text = "확대 보기";
            this.buttonImageZoom.UseVisualStyleBackColor = true;
            this.buttonImageZoom.Visible = false;
            this.buttonImageZoom.Click += new System.EventHandler(this.buttonImageZoom_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.buttonClose.Location = new System.Drawing.Point(892, 573);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(130, 38);
            this.buttonClose.TabIndex = 4;
            this.buttonClose.Text = "닫기";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // AlarmGuideDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1034, 620);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonImageZoom);
            this.Controls.Add(this.buttonImageNext);
            this.Controls.Add(this.labelImageCount);
            this.Controls.Add(this.buttonImagePrevious);
            this.Controls.Add(this.labelNoImage);
            this.Controls.Add(this.pictureAlarmGuide);
            this.Controls.Add(this.labelImage);
            this.Controls.Add(this.txtAction);
            this.Controls.Add(this.labelAction);
            this.Controls.Add(this.txtCause);
            this.Controls.Add(this.labelCause);
            this.Controls.Add(this.txtAlarmMessage);
            this.Controls.Add(this.labelAlarmMessage);
            this.Controls.Add(this.labelAlarmList);
            this.Controls.Add(this.listAlarms);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "AlarmGuideDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "알람 원인 및 조치";
            ((System.ComponentModel.ISupportInitialize)(this.pictureAlarmGuide)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listAlarms;
        private System.Windows.Forms.Label labelAlarmList;
        private System.Windows.Forms.Label labelAlarmMessage;
        private System.Windows.Forms.TextBox txtAlarmMessage;
        private System.Windows.Forms.Label labelCause;
        private System.Windows.Forms.TextBox txtCause;
        private System.Windows.Forms.Label labelAction;
        private System.Windows.Forms.TextBox txtAction;
        private System.Windows.Forms.Label labelImage;
        private System.Windows.Forms.PictureBox pictureAlarmGuide;
        private System.Windows.Forms.Label labelNoImage;
        private System.Windows.Forms.Button buttonImagePrevious;
        private System.Windows.Forms.Label labelImageCount;
        private System.Windows.Forms.Button buttonImageNext;
        private System.Windows.Forms.Button buttonImageZoom;
        private System.Windows.Forms.Button buttonClose;
    }
}