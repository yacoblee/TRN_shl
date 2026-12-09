namespace TSM_Reflow._05_UI.Forms
{
    partial class AlarmGuideLibraryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlarmGuideLibraryForm));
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
            this.buttonImageAdd = new System.Windows.Forms.Button();
            this.buttonImageReplace = new System.Windows.Forms.Button();
            this.buttonImageDelete = new System.Windows.Forms.Button();
            this.buttonImageZoom = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.checkEditEnabled = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureAlarmGuide)).BeginInit();
            this.SuspendLayout();
            // 
            // listAlarms
            // 
            this.listAlarms.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listAlarms.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.listAlarms.FormattingEnabled = true;
            this.listAlarms.HorizontalScrollbar = true;
            this.listAlarms.ItemHeight = 17;
            this.listAlarms.Location = new System.Drawing.Point(12, 43);
            this.listAlarms.Name = "listAlarms";
            this.listAlarms.Size = new System.Drawing.Size(300, 531);
            this.listAlarms.TabIndex = 0;
            this.listAlarms.SelectedIndexChanged += new System.EventHandler(this.listAlarms_SelectedIndexChanged);
            this.listAlarms.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.listAlarms_Format);
            // 
            // labelAlarmList
            // 
            this.labelAlarmList.AutoSize = true;
            this.labelAlarmList.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.labelAlarmList.Location = new System.Drawing.Point(12, 15);
            this.labelAlarmList.Name = "labelAlarmList";
            this.labelAlarmList.Size = new System.Drawing.Size(103, 19);
            this.labelAlarmList.TabIndex = 1;
            this.labelAlarmList.Text = "전체 알람 목록";
            // 
            // labelAlarmMessage
            // 
            this.labelAlarmMessage.AutoSize = true;
            this.labelAlarmMessage.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.labelAlarmMessage.Location = new System.Drawing.Point(330, 15);
            this.labelAlarmMessage.Name = "labelAlarmMessage";
            this.labelAlarmMessage.Size = new System.Drawing.Size(70, 19);
            this.labelAlarmMessage.TabIndex = 2;
            this.labelAlarmMessage.Text = "알람 내용";
            // 
            // txtAlarmMessage
            // 
            this.txtAlarmMessage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAlarmMessage.BackColor = System.Drawing.Color.Gainsboro;
            this.txtAlarmMessage.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this.txtAlarmMessage.Location = new System.Drawing.Point(321, 43);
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
            this.labelCause.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.labelCause.Location = new System.Drawing.Point(330, 143);
            this.labelCause.Name = "labelCause";
            this.labelCause.Size = new System.Drawing.Size(70, 19);
            this.labelCause.TabIndex = 4;
            this.labelCause.Text = "발생 원인";
            // 
            // txtCause
            // 
            this.txtCause.AcceptsReturn = true;
            this.txtCause.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCause.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtCause.Location = new System.Drawing.Point(321, 165);
            this.txtCause.Multiline = true;
            this.txtCause.Name = "txtCause";
            this.txtCause.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCause.Size = new System.Drawing.Size(712, 172);
            this.txtCause.TabIndex = 1;
            this.txtCause.TextChanged += new System.EventHandler(this.txtCause_TextChanged);
            // 
            // labelAction
            // 
            this.labelAction.AutoSize = true;
            this.labelAction.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.labelAction.Location = new System.Drawing.Point(330, 346);
            this.labelAction.Name = "labelAction";
            this.labelAction.Size = new System.Drawing.Size(70, 19);
            this.labelAction.TabIndex = 6;
            this.labelAction.Text = "조치 방법";
            // 
            // txtAction
            // 
            this.txtAction.AcceptsReturn = true;
            this.txtAction.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAction.Font = new System.Drawing.Font("맑은 고딕", 11F);
            this.txtAction.Location = new System.Drawing.Point(321, 378);
            this.txtAction.Multiline = true;
            this.txtAction.Name = "txtAction";
            this.txtAction.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAction.Size = new System.Drawing.Size(712, 196);
            this.txtAction.TabIndex = 2;
            this.txtAction.TextChanged += new System.EventHandler(this.txtAction_TextChanged);
            // 
            // labelImage
            // 
            this.labelImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImage.AutoSize = true;
            this.labelImage.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.labelImage.Location = new System.Drawing.Point(599, 15);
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
            this.pictureAlarmGuide.Location = new System.Drawing.Point(599, 43);
            this.pictureAlarmGuide.Name = "pictureAlarmGuide";
            this.pictureAlarmGuide.Size = new System.Drawing.Size(330, 381);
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
            this.labelNoImage.Font = new System.Drawing.Font("맑은 고딕", 10F);
            this.labelNoImage.ForeColor = System.Drawing.Color.DimGray;
            this.labelNoImage.Location = new System.Drawing.Point(624, 190);
            this.labelNoImage.Name = "labelNoImage";
            this.labelNoImage.Size = new System.Drawing.Size(280, 50);
            this.labelNoImage.TabIndex = 10;
            this.labelNoImage.Text = "등록된 이미지가 없습니다.";
            this.labelNoImage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelNoImage.Visible = false;
            // 
            // buttonImagePrevious
            // 
            this.buttonImagePrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImagePrevious.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.buttonImagePrevious.Location = new System.Drawing.Point(599, 436);
            this.buttonImagePrevious.Name = "buttonImagePrevious";
            this.buttonImagePrevious.Size = new System.Drawing.Size(95, 34);
            this.buttonImagePrevious.TabIndex = 3;
            this.buttonImagePrevious.Text = "이전";
            this.buttonImagePrevious.UseVisualStyleBackColor = true;
            this.buttonImagePrevious.Visible = false;
            this.buttonImagePrevious.Click += new System.EventHandler(this.buttonImagePrevious_Click);
            // 
            // labelImageCount
            // 
            this.labelImageCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.labelImageCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelImageCount.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.labelImageCount.Location = new System.Drawing.Point(704, 436);
            this.labelImageCount.Name = "labelImageCount";
            this.labelImageCount.Size = new System.Drawing.Size(120, 34);
            this.labelImageCount.TabIndex = 12;
            this.labelImageCount.Text = "이미지 0 / 3";
            this.labelImageCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelImageCount.Visible = false;
            // 
            // buttonImageNext
            // 
            this.buttonImageNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImageNext.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.buttonImageNext.Location = new System.Drawing.Point(834, 436);
            this.buttonImageNext.Name = "buttonImageNext";
            this.buttonImageNext.Size = new System.Drawing.Size(95, 34);
            this.buttonImageNext.TabIndex = 4;
            this.buttonImageNext.Text = "다음";
            this.buttonImageNext.UseVisualStyleBackColor = true;
            this.buttonImageNext.Visible = false;
            this.buttonImageNext.Click += new System.EventHandler(this.buttonImageNext_Click);
            // 
            // buttonImageAdd
            // 
            this.buttonImageAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImageAdd.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.buttonImageAdd.Location = new System.Drawing.Point(599, 480);
            this.buttonImageAdd.Name = "buttonImageAdd";
            this.buttonImageAdd.Size = new System.Drawing.Size(103, 34);
            this.buttonImageAdd.TabIndex = 5;
            this.buttonImageAdd.Text = "이미지 추가";
            this.buttonImageAdd.UseVisualStyleBackColor = true;
            this.buttonImageAdd.Visible = false;
            this.buttonImageAdd.Click += new System.EventHandler(this.buttonImageAdd_Click);
            // 
            // buttonImageReplace
            // 
            this.buttonImageReplace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImageReplace.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.buttonImageReplace.Location = new System.Drawing.Point(712, 480);
            this.buttonImageReplace.Name = "buttonImageReplace";
            this.buttonImageReplace.Size = new System.Drawing.Size(103, 34);
            this.buttonImageReplace.TabIndex = 6;
            this.buttonImageReplace.Text = "이미지 교체";
            this.buttonImageReplace.UseVisualStyleBackColor = true;
            this.buttonImageReplace.Visible = false;
            this.buttonImageReplace.Click += new System.EventHandler(this.buttonImageReplace_Click);
            // 
            // buttonImageDelete
            // 
            this.buttonImageDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImageDelete.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.buttonImageDelete.Location = new System.Drawing.Point(825, 480);
            this.buttonImageDelete.Name = "buttonImageDelete";
            this.buttonImageDelete.Size = new System.Drawing.Size(104, 34);
            this.buttonImageDelete.TabIndex = 7;
            this.buttonImageDelete.Text = "이미지 삭제";
            this.buttonImageDelete.UseVisualStyleBackColor = true;
            this.buttonImageDelete.Visible = false;
            this.buttonImageDelete.Click += new System.EventHandler(this.buttonImageDelete_Click);
            // 
            // buttonImageZoom
            // 
            this.buttonImageZoom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonImageZoom.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.buttonImageZoom.Location = new System.Drawing.Point(599, 524);
            this.buttonImageZoom.Name = "buttonImageZoom";
            this.buttonImageZoom.Size = new System.Drawing.Size(330, 34);
            this.buttonImageZoom.TabIndex = 8;
            this.buttonImageZoom.Text = "확대 보기";
            this.buttonImageZoom.UseVisualStyleBackColor = true;
            this.buttonImageZoom.Visible = false;
            this.buttonImageZoom.Click += new System.EventHandler(this.buttonImageZoom_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonSave.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.buttonSave.Location = new System.Drawing.Point(759, 589);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(130, 38);
            this.buttonSave.TabIndex = 9;
            this.buttonSave.Text = "저장";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.buttonClose.Location = new System.Drawing.Point(899, 589);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(130, 38);
            this.buttonClose.TabIndex = 10;
            this.buttonClose.Text = "닫기";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            // 
            // checkEditEnabled
            // 
            this.checkEditEnabled.AutoSize = true;
            this.checkEditEnabled.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold);
            this.checkEditEnabled.Location = new System.Drawing.Point(330, 114);
            this.checkEditEnabled.Name = "checkEditEnabled";
            this.checkEditEnabled.Size = new System.Drawing.Size(103, 23);
            this.checkEditEnabled.TabIndex = 9;
            this.checkEditEnabled.Text = "편집 활성화";
            this.checkEditEnabled.UseVisualStyleBackColor = true;
            this.checkEditEnabled.CheckedChanged += new System.EventHandler(this.checkEditEnabled_CheckedChanged);
            // 
            // AlarmGuideLibraryForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1041, 641);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonImageZoom);
            this.Controls.Add(this.buttonImageDelete);
            this.Controls.Add(this.buttonImageReplace);
            this.Controls.Add(this.buttonImageAdd);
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
            this.Controls.Add(this.checkEditEnabled);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1050, 680);
            this.Name = "AlarmGuideLibraryForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "알람 원인 및 조치 라이브러리";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AlarmGuideLibraryForm_FormClosing);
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
        private System.Windows.Forms.Button buttonImageAdd;
        private System.Windows.Forms.Button buttonImageReplace;
        private System.Windows.Forms.Button buttonImageDelete;
        private System.Windows.Forms.Button buttonImageZoom;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.CheckBox checkEditEnabled;
    }
}