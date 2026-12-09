namespace TSM_Reflow.YURA {
  partial class YuraSettingDialog {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(YuraSettingDialog));
            this.uiBtn_Apply = new System.Windows.Forms.Button();
            this.uiBtn_Cancel = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.uiLbl_EQID = new System.Windows.Forms.Label();
            this.uiTxt_EQID = new System.Windows.Forms.TextBox();
            this.uiLbl_UseProcCheck = new System.Windows.Forms.Label();
            this.uiChk_UseProcCheck = new System.Windows.Forms.CheckBox();
            this.uiLbl_ProcValidNum = new System.Windows.Forms.Label();
            this.uiTxt_ProcValidNum = new System.Windows.Forms.TextBox();
            this.uiLbl_ProcInsertCode = new System.Windows.Forms.Label();
            this.uiTxt_ProcInsertCode = new System.Windows.Forms.TextBox();
            this.uiLbl_ProcSelectCode = new System.Windows.Forms.Label();
            this.uiTxt_ProcSelectCode = new System.Windows.Forms.TextBox();
            this.uiChk_UseCompress = new System.Windows.Forms.CheckBox();
            this.uiLbl_UseCompress = new System.Windows.Forms.Label();
            this.uiCmb_Phase = new System.Windows.Forms.ComboBox();
            this.uiLbl_Phase = new System.Windows.Forms.Label();
            this.uiLbl_BarcodeDigit = new System.Windows.Forms.Label();
            this.uiLbl_ArrayCount = new System.Windows.Forms.Label();
            this.uiLbl_UseNet = new System.Windows.Forms.Label();
            this.uiLbl_InsertCode = new System.Windows.Forms.Label();
            this.uiLbl_SelectCode = new System.Windows.Forms.Label();
            this.uiLbl_ProcCode = new System.Windows.Forms.Label();
            this.uiLbl_IP = new System.Windows.Forms.Label();
            this.uiLbl_Port = new System.Windows.Forms.Label();
            this.uiRbx_InsertTimeWhenExit = new System.Windows.Forms.RadioButton();
            this.uiRbx_InsertTimeWhenEntry = new System.Windows.Forms.RadioButton();
            this.uiChk_UsePlc = new System.Windows.Forms.CheckBox();
            this.uiChk_UseNet = new System.Windows.Forms.CheckBox();
            this.uiTxt_IP = new System.Windows.Forms.TextBox();
            this.uiTxt_Port = new NamkangControls.NTextBox();
            this.uiTxt_ProcCode = new System.Windows.Forms.TextBox();
            this.uiTxt_ArrayCount = new NamkangControls.NTextBox();
            this.uiTxt_InsertCode = new NamkangControls.NTextBox();
            this.uiTxt_SelectCode = new NamkangControls.NTextBox();
            this.uiTbx_BcdNo = new NamkangControls.NTextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiGrp_SerbiaOption = new System.Windows.Forms.GroupBox();
            this.uiChk_BDLine = new System.Windows.Forms.CheckBox();
            this.uiChk_CMCLine = new System.Windows.Forms.CheckBox();
            this.uiLbl_BDLine = new System.Windows.Forms.Label();
            this.uiLbl_CMCLine = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.uiGrp_SerbiaOption.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiBtn_Apply
            // 
            this.uiBtn_Apply.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Apply.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.uiBtn_Apply.Location = new System.Drawing.Point(3, 3);
            this.uiBtn_Apply.Name = "uiBtn_Apply";
            this.uiBtn_Apply.Size = new System.Drawing.Size(232, 31);
            this.uiBtn_Apply.TabIndex = 144;
            this.uiBtn_Apply.Text = "적용";
            this.uiBtn_Apply.UseVisualStyleBackColor = true;
            this.uiBtn_Apply.Click += new System.EventHandler(this.uiBtn_Apply_Click);
            // 
            // uiBtn_Cancel
            // 
            this.uiBtn_Cancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Cancel.Font = new System.Drawing.Font("Malgun Gothic", 12F, System.Drawing.FontStyle.Bold);
            this.uiBtn_Cancel.Location = new System.Drawing.Point(241, 3);
            this.uiBtn_Cancel.Name = "uiBtn_Cancel";
            this.uiBtn_Cancel.Size = new System.Drawing.Size(233, 31);
            this.uiBtn_Cancel.TabIndex = 145;
            this.uiBtn_Cancel.Text = "취소";
            this.uiBtn_Cancel.UseVisualStyleBackColor = true;
            this.uiBtn_Cancel.Click += new System.EventHandler(this.uiBtn_Cancel_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.tableLayoutPanel1);
            this.splitContainer1.Size = new System.Drawing.Size(477, 561);
            this.splitContainer1.SplitterDistance = 520;
            this.splitContainer1.TabIndex = 146;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.uiChk_BDLine);
            this.groupBox1.Controls.Add(this.uiChk_CMCLine);
            this.groupBox1.Controls.Add(this.uiLbl_BDLine);
            this.groupBox1.Controls.Add(this.uiLbl_CMCLine);
            this.groupBox1.Controls.Add(this.uiGrp_SerbiaOption);
            this.groupBox1.Controls.Add(this.uiChk_UseCompress);
            this.groupBox1.Controls.Add(this.uiLbl_UseCompress);
            this.groupBox1.Controls.Add(this.uiCmb_Phase);
            this.groupBox1.Controls.Add(this.uiLbl_Phase);
            this.groupBox1.Controls.Add(this.uiLbl_BarcodeDigit);
            this.groupBox1.Controls.Add(this.uiLbl_ArrayCount);
            this.groupBox1.Controls.Add(this.uiLbl_UseNet);
            this.groupBox1.Controls.Add(this.uiLbl_InsertCode);
            this.groupBox1.Controls.Add(this.uiLbl_SelectCode);
            this.groupBox1.Controls.Add(this.uiLbl_ProcCode);
            this.groupBox1.Controls.Add(this.uiLbl_IP);
            this.groupBox1.Controls.Add(this.uiLbl_Port);
            this.groupBox1.Controls.Add(this.uiRbx_InsertTimeWhenExit);
            this.groupBox1.Controls.Add(this.uiRbx_InsertTimeWhenEntry);
            this.groupBox1.Controls.Add(this.uiChk_UsePlc);
            this.groupBox1.Controls.Add(this.uiChk_UseNet);
            this.groupBox1.Controls.Add(this.uiTxt_IP);
            this.groupBox1.Controls.Add(this.uiTxt_Port);
            this.groupBox1.Controls.Add(this.uiTxt_ProcCode);
            this.groupBox1.Controls.Add(this.uiTxt_ArrayCount);
            this.groupBox1.Controls.Add(this.uiTxt_InsertCode);
            this.groupBox1.Controls.Add(this.uiTxt_SelectCode);
            this.groupBox1.Controls.Add(this.uiTbx_BcdNo);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.groupBox1.ForeColor = System.Drawing.Color.Black;
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(477, 520);
            this.groupBox1.TabIndex = 219;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "POP Setting";
            // 
            // uiLbl_EQID
            // 
            this.uiLbl_EQID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_EQID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_EQID.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_EQID.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_EQID.Location = new System.Drawing.Point(6, 117);
            this.uiLbl_EQID.Name = "uiLbl_EQID";
            this.uiLbl_EQID.Size = new System.Drawing.Size(225, 23);
            this.uiLbl_EQID.TabIndex = 228;
            this.uiLbl_EQID.Text = "설비 ID";
            this.uiLbl_EQID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTxt_EQID
            // 
            this.uiTxt_EQID.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_EQID.Location = new System.Drawing.Point(236, 117);
            this.uiTxt_EQID.Name = "uiTxt_EQID";
            this.uiTxt_EQID.Size = new System.Drawing.Size(215, 23);
            this.uiTxt_EQID.TabIndex = 229;
            // 
            // uiLbl_UseProcCheck
            // 
            this.uiLbl_UseProcCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_UseProcCheck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_UseProcCheck.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_UseProcCheck.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_UseProcCheck.Location = new System.Drawing.Point(6, 88);
            this.uiLbl_UseProcCheck.Name = "uiLbl_UseProcCheck";
            this.uiLbl_UseProcCheck.Size = new System.Drawing.Size(225, 23);
            this.uiLbl_UseProcCheck.TabIndex = 226;
            this.uiLbl_UseProcCheck.Text = "공정 체크 유무";
            this.uiLbl_UseProcCheck.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiChk_UseProcCheck
            // 
            this.uiChk_UseProcCheck.BackColor = System.Drawing.Color.WhiteSmoke;
            this.uiChk_UseProcCheck.Location = new System.Drawing.Point(236, 88);
            this.uiChk_UseProcCheck.Name = "uiChk_UseProcCheck";
            this.uiChk_UseProcCheck.Size = new System.Drawing.Size(215, 23);
            this.uiChk_UseProcCheck.TabIndex = 227;
            this.uiChk_UseProcCheck.UseVisualStyleBackColor = false;
            // 
            // uiLbl_ProcValidNum
            // 
            this.uiLbl_ProcValidNum.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_ProcValidNum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_ProcValidNum.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_ProcValidNum.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_ProcValidNum.Location = new System.Drawing.Point(6, 65);
            this.uiLbl_ProcValidNum.Name = "uiLbl_ProcValidNum";
            this.uiLbl_ProcValidNum.Size = new System.Drawing.Size(225, 23);
            this.uiLbl_ProcValidNum.TabIndex = 224;
            this.uiLbl_ProcValidNum.Text = "공정 횟수";
            this.uiLbl_ProcValidNum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTxt_ProcValidNum
            // 
            this.uiTxt_ProcValidNum.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_ProcValidNum.Location = new System.Drawing.Point(236, 65);
            this.uiTxt_ProcValidNum.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.uiTxt_ProcValidNum.Name = "uiTxt_ProcValidNum";
            this.uiTxt_ProcValidNum.Size = new System.Drawing.Size(215, 23);
            this.uiTxt_ProcValidNum.TabIndex = 225;
            // 
            // uiLbl_ProcInsertCode
            // 
            this.uiLbl_ProcInsertCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_ProcInsertCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_ProcInsertCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_ProcInsertCode.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_ProcInsertCode.Location = new System.Drawing.Point(6, 42);
            this.uiLbl_ProcInsertCode.Name = "uiLbl_ProcInsertCode";
            this.uiLbl_ProcInsertCode.Size = new System.Drawing.Size(225, 23);
            this.uiLbl_ProcInsertCode.TabIndex = 222;
            this.uiLbl_ProcInsertCode.Text = "공정 입력 코드";
            this.uiLbl_ProcInsertCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTxt_ProcInsertCode
            // 
            this.uiTxt_ProcInsertCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_ProcInsertCode.Location = new System.Drawing.Point(236, 42);
            this.uiTxt_ProcInsertCode.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.uiTxt_ProcInsertCode.Name = "uiTxt_ProcInsertCode";
            this.uiTxt_ProcInsertCode.Size = new System.Drawing.Size(215, 23);
            this.uiTxt_ProcInsertCode.TabIndex = 223;
            // 
            // uiLbl_ProcSelectCode
            // 
            this.uiLbl_ProcSelectCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_ProcSelectCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_ProcSelectCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_ProcSelectCode.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_ProcSelectCode.Location = new System.Drawing.Point(6, 19);
            this.uiLbl_ProcSelectCode.Name = "uiLbl_ProcSelectCode";
            this.uiLbl_ProcSelectCode.Size = new System.Drawing.Size(225, 23);
            this.uiLbl_ProcSelectCode.TabIndex = 220;
            this.uiLbl_ProcSelectCode.Text = "공정 조회 코드";
            this.uiLbl_ProcSelectCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiTxt_ProcSelectCode
            // 
            this.uiTxt_ProcSelectCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_ProcSelectCode.Location = new System.Drawing.Point(236, 19);
            this.uiTxt_ProcSelectCode.Name = "uiTxt_ProcSelectCode";
            this.uiTxt_ProcSelectCode.Size = new System.Drawing.Size(215, 23);
            this.uiTxt_ProcSelectCode.TabIndex = 221;
            // 
            // uiChk_UseCompress
            // 
            this.uiChk_UseCompress.BackColor = System.Drawing.Color.WhiteSmoke;
            this.uiChk_UseCompress.Location = new System.Drawing.Point(356, 267);
            this.uiChk_UseCompress.Name = "uiChk_UseCompress";
            this.uiChk_UseCompress.Size = new System.Drawing.Size(111, 23);
            this.uiChk_UseCompress.TabIndex = 219;
            this.uiChk_UseCompress.UseVisualStyleBackColor = false;
            // 
            // uiLbl_UseCompress
            // 
            this.uiLbl_UseCompress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_UseCompress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_UseCompress.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_UseCompress.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_UseCompress.Location = new System.Drawing.Point(239, 267);
            this.uiLbl_UseCompress.Name = "uiLbl_UseCompress";
            this.uiLbl_UseCompress.Size = new System.Drawing.Size(111, 23);
            this.uiLbl_UseCompress.TabIndex = 218;
            this.uiLbl_UseCompress.Text = "Use Compress";
            this.uiLbl_UseCompress.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiCmb_Phase
            // 
            this.uiCmb_Phase.FormattingEnabled = true;
            this.uiCmb_Phase.Items.AddRange(new object[] {
            "1",
            "2"});
            this.uiCmb_Phase.Location = new System.Drawing.Point(239, 241);
            this.uiCmb_Phase.Name = "uiCmb_Phase";
            this.uiCmb_Phase.Size = new System.Drawing.Size(227, 23);
            this.uiCmb_Phase.TabIndex = 217;
            // 
            // uiLbl_Phase
            // 
            this.uiLbl_Phase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_Phase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_Phase.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_Phase.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_Phase.Location = new System.Drawing.Point(8, 241);
            this.uiLbl_Phase.Name = "uiLbl_Phase";
            this.uiLbl_Phase.Size = new System.Drawing.Size(225, 23);
            this.uiLbl_Phase.TabIndex = 216;
            this.uiLbl_Phase.Text = "차수";
            this.uiLbl_Phase.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_BarcodeDigit
            // 
            this.uiLbl_BarcodeDigit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_BarcodeDigit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_BarcodeDigit.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_BarcodeDigit.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_BarcodeDigit.Location = new System.Drawing.Point(8, 214);
            this.uiLbl_BarcodeDigit.Name = "uiLbl_BarcodeDigit";
            this.uiLbl_BarcodeDigit.Size = new System.Drawing.Size(225, 27);
            this.uiLbl_BarcodeDigit.TabIndex = 214;
            this.uiLbl_BarcodeDigit.Text = "Barcode No.";
            this.uiLbl_BarcodeDigit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_ArrayCount
            // 
            this.uiLbl_ArrayCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_ArrayCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_ArrayCount.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_ArrayCount.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_ArrayCount.Location = new System.Drawing.Point(8, 133);
            this.uiLbl_ArrayCount.Name = "uiLbl_ArrayCount";
            this.uiLbl_ArrayCount.Size = new System.Drawing.Size(225, 27);
            this.uiLbl_ArrayCount.TabIndex = 207;
            this.uiLbl_ArrayCount.Text = "ArrayCount";
            this.uiLbl_ArrayCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_UseNet
            // 
            this.uiLbl_UseNet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_UseNet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_UseNet.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_UseNet.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_UseNet.Location = new System.Drawing.Point(8, 79);
            this.uiLbl_UseNet.Name = "uiLbl_UseNet";
            this.uiLbl_UseNet.Size = new System.Drawing.Size(225, 27);
            this.uiLbl_UseNet.TabIndex = 205;
            this.uiLbl_UseNet.Text = "네크워크 사용";
            this.uiLbl_UseNet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_InsertCode
            // 
            this.uiLbl_InsertCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_InsertCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_InsertCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_InsertCode.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_InsertCode.Location = new System.Drawing.Point(8, 187);
            this.uiLbl_InsertCode.Name = "uiLbl_InsertCode";
            this.uiLbl_InsertCode.Size = new System.Drawing.Size(225, 27);
            this.uiLbl_InsertCode.TabIndex = 145;
            this.uiLbl_InsertCode.Text = "입력 코드";
            this.uiLbl_InsertCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_SelectCode
            // 
            this.uiLbl_SelectCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_SelectCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_SelectCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_SelectCode.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_SelectCode.Location = new System.Drawing.Point(8, 160);
            this.uiLbl_SelectCode.Name = "uiLbl_SelectCode";
            this.uiLbl_SelectCode.Size = new System.Drawing.Size(225, 27);
            this.uiLbl_SelectCode.TabIndex = 143;
            this.uiLbl_SelectCode.Text = "조회 코드";
            this.uiLbl_SelectCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_ProcCode
            // 
            this.uiLbl_ProcCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_ProcCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_ProcCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_ProcCode.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_ProcCode.Location = new System.Drawing.Point(8, 106);
            this.uiLbl_ProcCode.Name = "uiLbl_ProcCode";
            this.uiLbl_ProcCode.Size = new System.Drawing.Size(225, 27);
            this.uiLbl_ProcCode.TabIndex = 141;
            this.uiLbl_ProcCode.Text = "공정코드";
            this.uiLbl_ProcCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_IP
            // 
            this.uiLbl_IP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_IP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_IP.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_IP.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_IP.Location = new System.Drawing.Point(8, 25);
            this.uiLbl_IP.Name = "uiLbl_IP";
            this.uiLbl_IP.Size = new System.Drawing.Size(225, 27);
            this.uiLbl_IP.TabIndex = 138;
            this.uiLbl_IP.Text = "서버 IP";
            this.uiLbl_IP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_Port
            // 
            this.uiLbl_Port.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_Port.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_Port.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_Port.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_Port.Location = new System.Drawing.Point(8, 52);
            this.uiLbl_Port.Name = "uiLbl_Port";
            this.uiLbl_Port.Size = new System.Drawing.Size(225, 27);
            this.uiLbl_Port.TabIndex = 138;
            this.uiLbl_Port.Text = "서버 PORT";
            this.uiLbl_Port.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiRbx_InsertTimeWhenExit
            // 
            this.uiRbx_InsertTimeWhenExit.AutoSize = true;
            this.uiRbx_InsertTimeWhenExit.Location = new System.Drawing.Point(8, 292);
            this.uiRbx_InsertTimeWhenExit.Name = "uiRbx_InsertTimeWhenExit";
            this.uiRbx_InsertTimeWhenExit.Size = new System.Drawing.Size(149, 19);
            this.uiRbx_InsertTimeWhenExit.TabIndex = 213;
            this.uiRbx_InsertTimeWhenExit.Text = "배출 시 품질 정보 전송";
            this.uiRbx_InsertTimeWhenExit.UseVisualStyleBackColor = true;
            // 
            // uiRbx_InsertTimeWhenEntry
            // 
            this.uiRbx_InsertTimeWhenEntry.AutoSize = true;
            this.uiRbx_InsertTimeWhenEntry.Location = new System.Drawing.Point(8, 267);
            this.uiRbx_InsertTimeWhenEntry.Name = "uiRbx_InsertTimeWhenEntry";
            this.uiRbx_InsertTimeWhenEntry.Size = new System.Drawing.Size(149, 19);
            this.uiRbx_InsertTimeWhenEntry.TabIndex = 212;
            this.uiRbx_InsertTimeWhenEntry.Text = "투입 시 품질 정보 전송";
            this.uiRbx_InsertTimeWhenEntry.UseVisualStyleBackColor = true;
            // 
            // uiChk_UsePlc
            // 
            this.uiChk_UsePlc.BackColor = System.Drawing.Color.WhiteSmoke;
            this.uiChk_UsePlc.Location = new System.Drawing.Point(340, 79);
            this.uiChk_UsePlc.Name = "uiChk_UsePlc";
            this.uiChk_UsePlc.Size = new System.Drawing.Size(127, 27);
            this.uiChk_UsePlc.TabIndex = 209;
            this.uiChk_UsePlc.Text = "PLC CHECK";
            this.uiChk_UsePlc.UseVisualStyleBackColor = false;
            // 
            // uiChk_UseNet
            // 
            this.uiChk_UseNet.BackColor = System.Drawing.Color.WhiteSmoke;
            this.uiChk_UseNet.Location = new System.Drawing.Point(239, 79);
            this.uiChk_UseNet.Name = "uiChk_UseNet";
            this.uiChk_UseNet.Size = new System.Drawing.Size(123, 27);
            this.uiChk_UseNet.TabIndex = 206;
            this.uiChk_UseNet.UseVisualStyleBackColor = false;
            // 
            // uiTxt_IP
            // 
            this.uiTxt_IP.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_IP.Location = new System.Drawing.Point(239, 25);
            this.uiTxt_IP.Name = "uiTxt_IP";
            this.uiTxt_IP.Size = new System.Drawing.Size(228, 23);
            this.uiTxt_IP.TabIndex = 139;
            // 
            // uiTxt_Port
            // 
            this.uiTxt_Port.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.uiTxt_Port.HasError = false;
            this.uiTxt_Port.Location = new System.Drawing.Point(239, 52);
            this.uiTxt_Port.Name = "uiTxt_Port";
            this.uiTxt_Port.SetDecimalPlace = 1;
            this.uiTxt_Port.SetFloat = false;
            this.uiTxt_Port.SetMax = 99999D;
            this.uiTxt_Port.SetMin = 0D;
            this.uiTxt_Port.SetMinus = false;
            this.uiTxt_Port.Size = new System.Drawing.Size(228, 23);
            this.uiTxt_Port.TabIndex = 140;
            // 
            // uiTxt_ProcCode
            // 
            this.uiTxt_ProcCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_ProcCode.Location = new System.Drawing.Point(239, 106);
            this.uiTxt_ProcCode.Name = "uiTxt_ProcCode";
            this.uiTxt_ProcCode.Size = new System.Drawing.Size(228, 23);
            this.uiTxt_ProcCode.TabIndex = 142;
            // 
            // uiTxt_ArrayCount
            // 
            this.uiTxt_ArrayCount.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.uiTxt_ArrayCount.HasError = false;
            this.uiTxt_ArrayCount.Location = new System.Drawing.Point(239, 133);
            this.uiTxt_ArrayCount.Name = "uiTxt_ArrayCount";
            this.uiTxt_ArrayCount.SetDecimalPlace = 1;
            this.uiTxt_ArrayCount.SetFloat = false;
            this.uiTxt_ArrayCount.SetMax = 10D;
            this.uiTxt_ArrayCount.SetMin = 0D;
            this.uiTxt_ArrayCount.SetMinus = false;
            this.uiTxt_ArrayCount.Size = new System.Drawing.Size(228, 23);
            this.uiTxt_ArrayCount.TabIndex = 208;
            // 
            // uiTxt_InsertCode
            // 
            this.uiTxt_InsertCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.uiTxt_InsertCode.HasError = false;
            this.uiTxt_InsertCode.Location = new System.Drawing.Point(239, 187);
            this.uiTxt_InsertCode.Name = "uiTxt_InsertCode";
            this.uiTxt_InsertCode.SetDecimalPlace = 1;
            this.uiTxt_InsertCode.SetFloat = false;
            this.uiTxt_InsertCode.SetMax = 9999999D;
            this.uiTxt_InsertCode.SetMin = 0D;
            this.uiTxt_InsertCode.SetMinus = false;
            this.uiTxt_InsertCode.Size = new System.Drawing.Size(228, 23);
            this.uiTxt_InsertCode.TabIndex = 146;
            // 
            // uiTxt_SelectCode
            // 
            this.uiTxt_SelectCode.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.uiTxt_SelectCode.HasError = false;
            this.uiTxt_SelectCode.Location = new System.Drawing.Point(239, 160);
            this.uiTxt_SelectCode.Name = "uiTxt_SelectCode";
            this.uiTxt_SelectCode.SetDecimalPlace = 1;
            this.uiTxt_SelectCode.SetFloat = false;
            this.uiTxt_SelectCode.SetMax = 9999999D;
            this.uiTxt_SelectCode.SetMin = 0D;
            this.uiTxt_SelectCode.SetMinus = false;
            this.uiTxt_SelectCode.Size = new System.Drawing.Size(228, 23);
            this.uiTxt_SelectCode.TabIndex = 144;
            // 
            // uiTbx_BcdNo
            // 
            this.uiTbx_BcdNo.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
            this.uiTbx_BcdNo.HasError = false;
            this.uiTbx_BcdNo.Location = new System.Drawing.Point(239, 214);
            this.uiTbx_BcdNo.Name = "uiTbx_BcdNo";
            this.uiTbx_BcdNo.SetDecimalPlace = 1;
            this.uiTbx_BcdNo.SetFloat = false;
            this.uiTbx_BcdNo.SetMax = 9999999D;
            this.uiTbx_BcdNo.SetMin = 0D;
            this.uiTbx_BcdNo.SetMinus = false;
            this.uiTbx_BcdNo.Size = new System.Drawing.Size(228, 23);
            this.uiTbx_BcdNo.TabIndex = 215;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.uiBtn_Apply, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiBtn_Cancel, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(477, 37);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiGrp_SerbiaOption
            // 
            this.uiGrp_SerbiaOption.Controls.Add(this.uiLbl_ProcSelectCode);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiTxt_ProcSelectCode);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiTxt_ProcInsertCode);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiLbl_ProcInsertCode);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiTxt_ProcValidNum);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiLbl_EQID);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiLbl_ProcValidNum);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiTxt_EQID);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiChk_UseProcCheck);
            this.uiGrp_SerbiaOption.Controls.Add(this.uiLbl_UseProcCheck);
            this.uiGrp_SerbiaOption.Location = new System.Drawing.Point(8, 366);
            this.uiGrp_SerbiaOption.Name = "uiGrp_SerbiaOption";
            this.uiGrp_SerbiaOption.Size = new System.Drawing.Size(457, 148);
            this.uiGrp_SerbiaOption.TabIndex = 234;
            this.uiGrp_SerbiaOption.TabStop = false;
            this.uiGrp_SerbiaOption.Text = "CMC Line (Serbia)";
            // 
            // uiChk_BDLine
            // 
            this.uiChk_BDLine.BackColor = System.Drawing.Color.WhiteSmoke;
            this.uiChk_BDLine.Location = new System.Drawing.Point(236, 314);
            this.uiChk_BDLine.Name = "uiChk_BDLine";
            this.uiChk_BDLine.Size = new System.Drawing.Size(231, 23);
            this.uiChk_BDLine.TabIndex = 238;
            this.uiChk_BDLine.UseVisualStyleBackColor = false;
            // 
            // uiChk_CMCLine
            // 
            this.uiChk_CMCLine.BackColor = System.Drawing.Color.WhiteSmoke;
            this.uiChk_CMCLine.Location = new System.Drawing.Point(236, 337);
            this.uiChk_CMCLine.Name = "uiChk_CMCLine";
            this.uiChk_CMCLine.Size = new System.Drawing.Size(231, 23);
            this.uiChk_CMCLine.TabIndex = 236;
            this.uiChk_CMCLine.UseVisualStyleBackColor = false;
            this.uiChk_CMCLine.CheckedChanged += new System.EventHandler(this.uiChk_CMCLine_CheckedChanged);
            // 
            // uiLbl_BDLine
            // 
            this.uiLbl_BDLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_BDLine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_BDLine.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_BDLine.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_BDLine.Location = new System.Drawing.Point(6, 314);
            this.uiLbl_BDLine.Name = "uiLbl_BDLine";
            this.uiLbl_BDLine.Size = new System.Drawing.Size(225, 23);
            this.uiLbl_BDLine.TabIndex = 237;
            this.uiLbl_BDLine.Text = "BD Line";
            this.uiLbl_BDLine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiLbl_CMCLine
            // 
            this.uiLbl_CMCLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.uiLbl_CMCLine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiLbl_CMCLine.Font = new System.Drawing.Font("Malgun Gothic", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_CMCLine.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.uiLbl_CMCLine.Location = new System.Drawing.Point(6, 337);
            this.uiLbl_CMCLine.Name = "uiLbl_CMCLine";
            this.uiLbl_CMCLine.Size = new System.Drawing.Size(225, 23);
            this.uiLbl_CMCLine.TabIndex = 235;
            this.uiLbl_CMCLine.Text = "CMC Line (Serbia)";
            this.uiLbl_CMCLine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // YURASettingDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(477, 561);
            this.Controls.Add(this.splitContainer1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "YURASettingDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "POP Setting";
            this.Shown += new System.EventHandler(this.YURASettingDialog_Shown);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.uiGrp_SerbiaOption.ResumeLayout(false);
            this.uiGrp_SerbiaOption.PerformLayout();
            this.ResumeLayout(false);

    }

    #endregion
    private System.Windows.Forms.Button uiBtn_Apply;
    private System.Windows.Forms.Button uiBtn_Cancel;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label uiLbl_EQID;
        private System.Windows.Forms.TextBox uiTxt_EQID;
        private System.Windows.Forms.Label uiLbl_UseProcCheck;
        private System.Windows.Forms.CheckBox uiChk_UseProcCheck;
        private System.Windows.Forms.Label uiLbl_ProcValidNum;
        private System.Windows.Forms.TextBox uiTxt_ProcValidNum;
        private System.Windows.Forms.Label uiLbl_ProcInsertCode;
        private System.Windows.Forms.TextBox uiTxt_ProcInsertCode;
        private System.Windows.Forms.Label uiLbl_ProcSelectCode;
        private System.Windows.Forms.TextBox uiTxt_ProcSelectCode;
        private System.Windows.Forms.CheckBox uiChk_UseCompress;
        private System.Windows.Forms.Label uiLbl_UseCompress;
        private System.Windows.Forms.ComboBox uiCmb_Phase;
        private System.Windows.Forms.Label uiLbl_Phase;
        private System.Windows.Forms.Label uiLbl_BarcodeDigit;
        private System.Windows.Forms.Label uiLbl_ArrayCount;
        private System.Windows.Forms.Label uiLbl_UseNet;
        private System.Windows.Forms.Label uiLbl_InsertCode;
        private System.Windows.Forms.Label uiLbl_SelectCode;
        private System.Windows.Forms.Label uiLbl_ProcCode;
        private System.Windows.Forms.Label uiLbl_IP;
        private System.Windows.Forms.Label uiLbl_Port;
        private System.Windows.Forms.RadioButton uiRbx_InsertTimeWhenExit;
        private System.Windows.Forms.RadioButton uiRbx_InsertTimeWhenEntry;
        private System.Windows.Forms.CheckBox uiChk_UsePlc;
        private System.Windows.Forms.CheckBox uiChk_UseNet;
        private System.Windows.Forms.TextBox uiTxt_IP;
        private NamkangControls.NTextBox uiTxt_Port;
        private System.Windows.Forms.TextBox uiTxt_ProcCode;
        private NamkangControls.NTextBox uiTxt_ArrayCount;
        private NamkangControls.NTextBox uiTxt_InsertCode;
        private NamkangControls.NTextBox uiTxt_SelectCode;
        private NamkangControls.NTextBox uiTbx_BcdNo;
        private System.Windows.Forms.GroupBox uiGrp_SerbiaOption;
        private System.Windows.Forms.CheckBox uiChk_BDLine;
        private System.Windows.Forms.CheckBox uiChk_CMCLine;
        private System.Windows.Forms.Label uiLbl_BDLine;
        private System.Windows.Forms.Label uiLbl_CMCLine;
    }
}