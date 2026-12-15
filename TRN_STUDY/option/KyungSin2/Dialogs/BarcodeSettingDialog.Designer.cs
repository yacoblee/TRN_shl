namespace KyungSin2
{
    partial class BarcodeSettingDialog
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
            this.TxtRecipeName = new System.Windows.Forms.TextBox();
            this.TxtBarcodePattern = new System.Windows.Forms.TextBox();
            this.LblRecipeName = new System.Windows.Forms.Label();
            this.LblBarcodePattern = new System.Windows.Forms.Label();
            this.BtnRegister = new System.Windows.Forms.Button();
            this.BtnDelete = new System.Windows.Forms.Button();
            this.ListViewBarcodes = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.BtnGetRecipeName = new System.Windows.Forms.Button();
            this.ChkUseInputLog = new System.Windows.Forms.CheckBox();
            this.ChkUseScanner = new System.Windows.Forms.CheckBox();
            this.ChkUseRecipeCheck = new System.Windows.Forms.CheckBox();
            this.BtnSelectFileName = new System.Windows.Forms.Button();
            this.BtnGetBarcode = new System.Windows.Forms.Button();
            this.BtnRescan = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // TxtRecipeName
            // 
            this.TxtRecipeName.Location = new System.Drawing.Point(137, 59);
            this.TxtRecipeName.Name = "TxtRecipeName";
            this.TxtRecipeName.Size = new System.Drawing.Size(497, 23);
            this.TxtRecipeName.TabIndex = 0;
            // 
            // TxtBarcodePattern
            // 
            this.TxtBarcodePattern.Location = new System.Drawing.Point(137, 88);
            this.TxtBarcodePattern.Name = "TxtBarcodePattern";
            this.TxtBarcodePattern.Size = new System.Drawing.Size(497, 23);
            this.TxtBarcodePattern.TabIndex = 1;
            // 
            // LblRecipeName
            // 
            this.LblRecipeName.Location = new System.Drawing.Point(12, 59);
            this.LblRecipeName.Name = "LblRecipeName";
            this.LblRecipeName.Size = new System.Drawing.Size(119, 23);
            this.LblRecipeName.TabIndex = 2;
            this.LblRecipeName.Text = "파일명";
            this.LblRecipeName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblBarcodePattern
            // 
            this.LblBarcodePattern.Location = new System.Drawing.Point(12, 88);
            this.LblBarcodePattern.Name = "LblBarcodePattern";
            this.LblBarcodePattern.Size = new System.Drawing.Size(119, 23);
            this.LblBarcodePattern.TabIndex = 3;
            this.LblBarcodePattern.Text = "바코드 패턴";
            this.LblBarcodePattern.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnRegister
            // 
            this.BtnRegister.Location = new System.Drawing.Point(576, 118);
            this.BtnRegister.Name = "BtnRegister";
            this.BtnRegister.Size = new System.Drawing.Size(139, 23);
            this.BtnRegister.TabIndex = 4;
            this.BtnRegister.Text = "등록";
            this.BtnRegister.UseVisualStyleBackColor = true;
            this.BtnRegister.Click += new System.EventHandler(this.BtnRegister_Click);
            // 
            // BtnDelete
            // 
            this.BtnDelete.Location = new System.Drawing.Point(11, 118);
            this.BtnDelete.Name = "BtnDelete";
            this.BtnDelete.Size = new System.Drawing.Size(83, 23);
            this.BtnDelete.TabIndex = 5;
            this.BtnDelete.Text = "삭제";
            this.BtnDelete.UseVisualStyleBackColor = true;
            this.BtnDelete.Click += new System.EventHandler(this.BtnDelete_Click);
            // 
            // ListViewBarcodes
            // 
            this.ListViewBarcodes.CheckBoxes = true;
            this.ListViewBarcodes.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3});
            this.ListViewBarcodes.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.ListViewBarcodes.FullRowSelect = true;
            this.ListViewBarcodes.GridLines = true;
            this.ListViewBarcodes.Location = new System.Drawing.Point(11, 147);
            this.ListViewBarcodes.Name = "ListViewBarcodes";
            this.ListViewBarcodes.OwnerDraw = true;
            this.ListViewBarcodes.Size = new System.Drawing.Size(704, 420);
            this.ListViewBarcodes.TabIndex = 7;
            this.ListViewBarcodes.UseCompatibleStateImageBehavior = false;
            this.ListViewBarcodes.View = System.Windows.Forms.View.Details;
            this.ListViewBarcodes.VirtualMode = true;
            this.ListViewBarcodes.CacheVirtualItems += new System.Windows.Forms.CacheVirtualItemsEventHandler(this.ListViewBarcodes_CacheVirtualItems);
            this.ListViewBarcodes.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.ListViewBarcodes_ColumnClick);
            this.ListViewBarcodes.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.ListViewBarcodes_DrawColumnHeader);
            this.ListViewBarcodes.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.ListViewBarcodes_DrawItem);
            this.ListViewBarcodes.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.ListViewBarcodes_DrawSubItem);
            this.ListViewBarcodes.ItemActivate += new System.EventHandler(this.ListViewBarcodes_ItemActivate);
            this.ListViewBarcodes.RetrieveVirtualItem += new System.Windows.Forms.RetrieveVirtualItemEventHandler(this.ListViewBarcodes_RetrieveVirtualItem);
            this.ListViewBarcodes.SearchForVirtualItem += new System.Windows.Forms.SearchForVirtualItemEventHandler(this.ListViewBarcodes_SearchForVirtualItem);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "";
            this.columnHeader1.Width = 30;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "파일명";
            this.columnHeader2.Width = 200;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "바코드";
            this.columnHeader3.Width = 200;
            // 
            // BtnGetRecipeName
            // 
            this.BtnGetRecipeName.Location = new System.Drawing.Point(404, 117);
            this.BtnGetRecipeName.Name = "BtnGetRecipeName";
            this.BtnGetRecipeName.Size = new System.Drawing.Size(166, 23);
            this.BtnGetRecipeName.TabIndex = 8;
            this.BtnGetRecipeName.Text = "현재 파일명 가져오기";
            this.BtnGetRecipeName.UseVisualStyleBackColor = true;
            this.BtnGetRecipeName.Click += new System.EventHandler(this.BtnGetRecipeName_Click);
            // 
            // ChkUseInputLog
            // 
            this.ChkUseInputLog.AutoSize = true;
            this.ChkUseInputLog.Location = new System.Drawing.Point(404, 12);
            this.ChkUseInputLog.Name = "ChkUseInputLog";
            this.ChkUseInputLog.Size = new System.Drawing.Size(160, 19);
            this.ChkUseInputLog.TabIndex = 10;
            this.ChkUseInputLog.Text = "PCB 투입 정보 저장 사용";
            this.ChkUseInputLog.UseVisualStyleBackColor = true;
            this.ChkUseInputLog.CheckedChanged += new System.EventHandler(this.ChkInputLogUsed_CheckedChanged);
            // 
            // ChkUseScanner
            // 
            this.ChkUseScanner.AutoSize = true;
            this.ChkUseScanner.Location = new System.Drawing.Point(12, 12);
            this.ChkUseScanner.Name = "ChkUseScanner";
            this.ChkUseScanner.Size = new System.Drawing.Size(90, 19);
            this.ChkUseScanner.TabIndex = 11;
            this.ChkUseScanner.Text = "스캐너 사용";
            this.ChkUseScanner.UseVisualStyleBackColor = true;
            this.ChkUseScanner.CheckedChanged += new System.EventHandler(this.ChkScannerUsed_CheckedChanged);
            // 
            // ChkUseRecipeCheck
            // 
            this.ChkUseRecipeCheck.AutoSize = true;
            this.ChkUseRecipeCheck.Location = new System.Drawing.Point(12, 34);
            this.ChkUseRecipeCheck.Name = "ChkUseRecipeCheck";
            this.ChkUseRecipeCheck.Size = new System.Drawing.Size(118, 19);
            this.ChkUseRecipeCheck.TabIndex = 12;
            this.ChkUseRecipeCheck.Text = "바코드 기능 사용";
            this.ChkUseRecipeCheck.UseVisualStyleBackColor = true;
            this.ChkUseRecipeCheck.CheckedChanged += new System.EventHandler(this.ChkRecipeCheckUsed_CheckedChanged);
            // 
            // BtnSelectFileName
            // 
            this.BtnSelectFileName.Location = new System.Drawing.Point(641, 59);
            this.BtnSelectFileName.Name = "BtnSelectFileName";
            this.BtnSelectFileName.Size = new System.Drawing.Size(74, 23);
            this.BtnSelectFileName.TabIndex = 13;
            this.BtnSelectFileName.Text = "...";
            this.BtnSelectFileName.UseVisualStyleBackColor = true;
            this.BtnSelectFileName.Click += new System.EventHandler(this.BtnSelectFileName_Click);
            // 
            // BtnGetBarcode
            // 
            this.BtnGetBarcode.Location = new System.Drawing.Point(640, 87);
            this.BtnGetBarcode.Name = "BtnGetBarcode";
            this.BtnGetBarcode.Size = new System.Drawing.Size(74, 23);
            this.BtnGetBarcode.TabIndex = 14;
            this.BtnGetBarcode.Text = "GET";
            this.BtnGetBarcode.UseVisualStyleBackColor = true;
            this.BtnGetBarcode.Click += new System.EventHandler(this.BtnGetBarcode_Click);
            // 
            // BtnRescan
            // 
            this.BtnRescan.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.BtnRescan.ForeColor = System.Drawing.Color.Red;
            this.BtnRescan.Location = new System.Drawing.Point(641, 34);
            this.BtnRescan.Name = "BtnRescan";
            this.BtnRescan.Size = new System.Drawing.Size(73, 23);
            this.BtnRescan.TabIndex = 15;
            this.BtnRescan.Text = "RESCAN";
            this.BtnRescan.UseVisualStyleBackColor = true;
            this.BtnRescan.Click += new System.EventHandler(this.BtnRescan_Click);
            // 
            // BarcodeSettingDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(735, 607);
            this.Controls.Add(this.BtnRescan);
            this.Controls.Add(this.BtnGetBarcode);
            this.Controls.Add(this.BtnSelectFileName);
            this.Controls.Add(this.ChkUseRecipeCheck);
            this.Controls.Add(this.ChkUseScanner);
            this.Controls.Add(this.ChkUseInputLog);
            this.Controls.Add(this.BtnGetRecipeName);
            this.Controls.Add(this.ListViewBarcodes);
            this.Controls.Add(this.BtnDelete);
            this.Controls.Add(this.BtnRegister);
            this.Controls.Add(this.LblBarcodePattern);
            this.Controls.Add(this.LblRecipeName);
            this.Controls.Add(this.TxtBarcodePattern);
            this.Controls.Add(this.TxtRecipeName);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BarcodeSettingDialog";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "바코드 패턴 등록";
            this.TopMost = true;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox TxtRecipeName;
        private System.Windows.Forms.TextBox TxtBarcodePattern;
        private System.Windows.Forms.Label LblRecipeName;
        private System.Windows.Forms.Label LblBarcodePattern;
        private System.Windows.Forms.Button BtnRegister;
        private System.Windows.Forms.Button BtnDelete;
        private System.Windows.Forms.ListView ListViewBarcodes;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.Button BtnGetRecipeName;
        private System.Windows.Forms.CheckBox ChkUseInputLog;
        private System.Windows.Forms.CheckBox ChkUseScanner;
        private System.Windows.Forms.CheckBox ChkUseRecipeCheck;
        private System.Windows.Forms.Button BtnSelectFileName;
        private System.Windows.Forms.Button BtnGetBarcode;
        private System.Windows.Forms.Button BtnRescan;
    }
}