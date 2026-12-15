namespace MOBIS.Dialogs
{
    partial class UiForm_LogViewer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && ( components != null )) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiTxt_LogView = new System.Windows.Forms.RichTextBox();
            this.uiPic_MESState = new System.Windows.Forms.PictureBox();
            this.uiLbl_MESState = new System.Windows.Forms.Label();
            this.uiGrp_MESState = new System.Windows.Forms.GroupBox();
            this.uiGrp_PLCState = new System.Windows.Forms.GroupBox();
            this.uiPic_PLCState = new System.Windows.Forms.PictureBox();
            this.uiLbl_PLCState = new System.Windows.Forms.Label();
            this.uiChk_LogTrace = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.uiPic_MESState)).BeginInit();
            this.uiGrp_MESState.SuspendLayout();
            this.uiGrp_PLCState.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiPic_PLCState)).BeginInit();
            this.SuspendLayout();
            // 
            // uiTxt_LogView
            // 
            this.uiTxt_LogView.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiTxt_LogView.Location = new System.Drawing.Point(9, 82);
            this.uiTxt_LogView.Name = "uiTxt_LogView";
            this.uiTxt_LogView.ReadOnly = true;
            this.uiTxt_LogView.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.ForcedBoth;
            this.uiTxt_LogView.Size = new System.Drawing.Size(966, 348);
            this.uiTxt_LogView.TabIndex = 3;
            this.uiTxt_LogView.Text = "";
            // 
            // uiPic_MESState
            // 
            this.uiPic_MESState.Location = new System.Drawing.Point(6, 29);
            this.uiPic_MESState.Name = "uiPic_MESState";
            this.uiPic_MESState.Size = new System.Drawing.Size(30, 30);
            this.uiPic_MESState.TabIndex = 5;
            this.uiPic_MESState.TabStop = false;
            // 
            // uiLbl_MESState
            // 
            this.uiLbl_MESState.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiLbl_MESState.Location = new System.Drawing.Point(42, 29);
            this.uiLbl_MESState.Name = "uiLbl_MESState";
            this.uiLbl_MESState.Size = new System.Drawing.Size(150, 30);
            this.uiLbl_MESState.TabIndex = 6;
            this.uiLbl_MESState.Text = "Connected";
            this.uiLbl_MESState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiGrp_MESState
            // 
            this.uiGrp_MESState.Controls.Add(this.uiPic_MESState);
            this.uiGrp_MESState.Controls.Add(this.uiLbl_MESState);
            this.uiGrp_MESState.Font = new System.Drawing.Font("맑은 고딕", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_MESState.Location = new System.Drawing.Point(9, 9);
            this.uiGrp_MESState.Name = "uiGrp_MESState";
            this.uiGrp_MESState.Size = new System.Drawing.Size(202, 67);
            this.uiGrp_MESState.TabIndex = 7;
            this.uiGrp_MESState.TabStop = false;
            this.uiGrp_MESState.Text = "MES 연결상태";
            // 
            // uiGrp_PLCState
            // 
            this.uiGrp_PLCState.Controls.Add(this.uiPic_PLCState);
            this.uiGrp_PLCState.Controls.Add(this.uiLbl_PLCState);
            this.uiGrp_PLCState.Font = new System.Drawing.Font("맑은 고딕", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_PLCState.Location = new System.Drawing.Point(217, 9);
            this.uiGrp_PLCState.Name = "uiGrp_PLCState";
            this.uiGrp_PLCState.Size = new System.Drawing.Size(202, 67);
            this.uiGrp_PLCState.TabIndex = 8;
            this.uiGrp_PLCState.TabStop = false;
            this.uiGrp_PLCState.Text = "PLC 연결상태";
            // 
            // uiPic_PLCState
            // 
            this.uiPic_PLCState.Location = new System.Drawing.Point(6, 29);
            this.uiPic_PLCState.Name = "uiPic_PLCState";
            this.uiPic_PLCState.Size = new System.Drawing.Size(30, 30);
            this.uiPic_PLCState.TabIndex = 5;
            this.uiPic_PLCState.TabStop = false;
            // 
            // uiLbl_PLCState
            // 
            this.uiLbl_PLCState.Font = new System.Drawing.Font("맑은 고딕", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiLbl_PLCState.Location = new System.Drawing.Point(42, 29);
            this.uiLbl_PLCState.Name = "uiLbl_PLCState";
            this.uiLbl_PLCState.Size = new System.Drawing.Size(150, 30);
            this.uiLbl_PLCState.TabIndex = 6;
            this.uiLbl_PLCState.Text = "Connected";
            this.uiLbl_PLCState.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiChk_LogTrace
            // 
            this.uiChk_LogTrace.AutoSize = true;
            this.uiChk_LogTrace.Checked = true;
            this.uiChk_LogTrace.CheckState = System.Windows.Forms.CheckState.Checked;
            this.uiChk_LogTrace.Font = new System.Drawing.Font("맑은 고딕", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiChk_LogTrace.Location = new System.Drawing.Point(871, 51);
            this.uiChk_LogTrace.Name = "uiChk_LogTrace";
            this.uiChk_LogTrace.Size = new System.Drawing.Size(104, 25);
            this.uiChk_LogTrace.TabIndex = 9;
            this.uiChk_LogTrace.Text = "Trace Log";
            this.uiChk_LogTrace.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.button1.Location = new System.Drawing.Point(425, 24);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(140, 52);
            this.button1.TabIndex = 10;
            this.button1.Text = "Clear Messages";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // UiForm_LogViewer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(984, 439);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.uiChk_LogTrace);
            this.Controls.Add(this.uiGrp_PLCState);
            this.Controls.Add(this.uiGrp_MESState);
            this.Controls.Add(this.uiTxt_LogView);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UiForm_LogViewer";
            this.Padding = new System.Windows.Forms.Padding(6);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LOG VIEWER";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.uiPic_MESState)).EndInit();
            this.uiGrp_MESState.ResumeLayout(false);
            this.uiGrp_PLCState.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiPic_PLCState)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox uiTxt_LogView;
        private System.Windows.Forms.PictureBox uiPic_MESState;
        private System.Windows.Forms.Label uiLbl_MESState;
        private System.Windows.Forms.GroupBox uiGrp_MESState;
        private System.Windows.Forms.GroupBox uiGrp_PLCState;
        private System.Windows.Forms.PictureBox uiPic_PLCState;
        private System.Windows.Forms.Label uiLbl_PLCState;
        private System.Windows.Forms.CheckBox uiChk_LogTrace;
        private System.Windows.Forms.Button button1;
    }
}