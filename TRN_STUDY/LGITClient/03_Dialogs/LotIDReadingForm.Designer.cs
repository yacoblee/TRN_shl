
namespace LgitClient
{
    partial class LotIDReadingForm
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
            if (disposing && (components != null))
            {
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
            this.tTableLayoutPanel1 = new TsmReference.UI.TTableLayoutPanel();
            this.tTableLayoutPanel2 = new TsmReference.UI.TTableLayoutPanel();
            this.btnOk = new TsmReference.UI.BtnAccept();
            this.btnCancel = new TsmReference.UI.BtnCancel();
            this.tTableLayoutPanel3 = new TsmReference.UI.TTableLayoutPanel();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.tLabel3 = new TsmReference.TLabel();
            this.tLabel4 = new TsmReference.TLabel();
            this.txtLotId = new TsmReference.TTextBox();
            this.txtPq = new TsmReference.TTextBox();
            this.cbbLotRunningType = new TsmReference.UI.TComboBox();
            this.cbbRecipeId = new TsmReference.UI.TComboBox();
            this.tTableLayoutPanel1.SuspendLayout();
            this.tTableLayoutPanel2.SuspendLayout();
            this.tTableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tTableLayoutPanel1
            // 
            this.tTableLayoutPanel1.ColumnCount = 1;
            this.tTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tTableLayoutPanel1.Controls.Add(this.tTableLayoutPanel2, 0, 1);
            this.tTableLayoutPanel1.Controls.Add(this.tTableLayoutPanel3, 0, 0);
            this.tTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tTableLayoutPanel1.Location = new System.Drawing.Point(15, 19);
            this.tTableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tTableLayoutPanel1.Name = "tTableLayoutPanel1";
            this.tTableLayoutPanel1.RowCount = 2;
            this.tTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tTableLayoutPanel1.Size = new System.Drawing.Size(453, 171);
            this.tTableLayoutPanel1.TabIndex = 0;
            // 
            // tTableLayoutPanel2
            // 
            this.tTableLayoutPanel2.ColumnCount = 2;
            this.tTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.Controls.Add(this.btnOk, 0, 0);
            this.tTableLayoutPanel2.Controls.Add(this.btnCancel, 1, 0);
            this.tTableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tTableLayoutPanel2.Location = new System.Drawing.Point(0, 121);
            this.tTableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tTableLayoutPanel2.Name = "tTableLayoutPanel2";
            this.tTableLayoutPanel2.RowCount = 1;
            this.tTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.Size = new System.Drawing.Size(453, 50);
            this.tTableLayoutPanel2.TabIndex = 0;
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.ForestGreen;
            this.btnOk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOk.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(15, 3);
            this.btnOk.Margin = new System.Windows.Forms.Padding(15, 3, 15, 3);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(196, 44);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel.Location = new System.Drawing.Point(241, 3);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(15, 3, 15, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(197, 44);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // tTableLayoutPanel3
            // 
            this.tTableLayoutPanel3.ColumnCount = 2;
            this.tTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.8521F));
            this.tTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 69.1479F));
            this.tTableLayoutPanel3.Controls.Add(this.tLabel1, 0, 0);
            this.tTableLayoutPanel3.Controls.Add(this.tLabel2, 0, 1);
            this.tTableLayoutPanel3.Controls.Add(this.tLabel3, 0, 2);
            this.tTableLayoutPanel3.Controls.Add(this.tLabel4, 0, 3);
            this.tTableLayoutPanel3.Controls.Add(this.txtLotId, 1, 0);
            this.tTableLayoutPanel3.Controls.Add(this.txtPq, 1, 2);
            this.tTableLayoutPanel3.Controls.Add(this.cbbLotRunningType, 1, 1);
            this.tTableLayoutPanel3.Controls.Add(this.cbbRecipeId, 1, 3);
            this.tTableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.tTableLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.tTableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tTableLayoutPanel3.Name = "tTableLayoutPanel3";
            this.tTableLayoutPanel3.RowCount = 5;
            this.tTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel3.Size = new System.Drawing.Size(453, 121);
            this.tTableLayoutPanel3.TabIndex = 1;
            // 
            // tLabel1
            // 
            this.tLabel1.AutoSize = true;
            this.tLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel1.ForeColor = System.Drawing.Color.Black;
            this.tLabel1.Location = new System.Drawing.Point(3, 3);
            this.tLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel1.Name = "tLabel1";
            this.tLabel1.Size = new System.Drawing.Size(133, 24);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "Lot ID";
            this.tLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel2
            // 
            this.tLabel2.AutoSize = true;
            this.tLabel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel2.ForeColor = System.Drawing.Color.Black;
            this.tLabel2.Location = new System.Drawing.Point(3, 33);
            this.tLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel2.Name = "tLabel2";
            this.tLabel2.Size = new System.Drawing.Size(133, 24);
            this.tLabel2.TabIndex = 1;
            this.tLabel2.Text = "Lot 운영 Type";
            this.tLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel3
            // 
            this.tLabel3.AutoSize = true;
            this.tLabel3.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel3.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel3.ForeColor = System.Drawing.Color.Black;
            this.tLabel3.Location = new System.Drawing.Point(3, 63);
            this.tLabel3.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel3.Name = "tLabel3";
            this.tLabel3.Size = new System.Drawing.Size(133, 24);
            this.tLabel3.TabIndex = 2;
            this.tLabel3.Text = "작업 수량";
            this.tLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel4
            // 
            this.tLabel4.AutoSize = true;
            this.tLabel4.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel4.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel4.ForeColor = System.Drawing.Color.Black;
            this.tLabel4.Location = new System.Drawing.Point(3, 93);
            this.tLabel4.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel4.Name = "tLabel4";
            this.tLabel4.Size = new System.Drawing.Size(133, 24);
            this.tLabel4.TabIndex = 3;
            this.tLabel4.Text = "진행 Recipe ID";
            this.tLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtLotId
            // 
            this.txtLotId.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLotId.DecimalPlace = 0;
            this.txtLotId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLotId.Double = 0D;
            this.txtLotId.Float = 0F;
            this.txtLotId.ID = 0;
            this.txtLotId.Int = 0;
            this.txtLotId.IsNumber = false;
            this.txtLotId.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtLotId.Location = new System.Drawing.Point(142, 3);
            this.txtLotId.Name = "txtLotId";
            this.txtLotId.Size = new System.Drawing.Size(308, 23);
            this.txtLotId.TabIndex = 5;
            this.txtLotId.ToolTipDescription = "Lot ID Display";
            this.txtLotId.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtLotId.Unit = null;
            // 
            // txtPq
            // 
            this.txtPq.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPq.DecimalPlace = 0;
            this.txtPq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPq.Double = 0D;
            this.txtPq.Float = 0F;
            this.txtPq.ID = 0;
            this.txtPq.Int = 0;
            this.txtPq.IsNumber = false;
            this.txtPq.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.txtPq.Location = new System.Drawing.Point(142, 63);
            this.txtPq.Name = "txtPq";
            this.txtPq.Size = new System.Drawing.Size(308, 23);
            this.txtPq.TabIndex = 6;
            this.txtPq.ToolTipDescription = "Description";
            this.txtPq.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.txtPq.Unit = null;
            // 
            // cbbLotRunningType
            // 
            this.cbbLotRunningType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbbLotRunningType.FormattingEnabled = true;
            this.cbbLotRunningType.Items.AddRange(new object[] {
            "Normal Lot",
            "Test Lot",
            "Dummy Lot"});
            this.cbbLotRunningType.Location = new System.Drawing.Point(142, 33);
            this.cbbLotRunningType.Name = "cbbLotRunningType";
            this.cbbLotRunningType.Size = new System.Drawing.Size(308, 23);
            this.cbbLotRunningType.TabIndex = 7;
            // 
            // cbbRecipeId
            // 
            this.cbbRecipeId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cbbRecipeId.FormattingEnabled = true;
            this.cbbRecipeId.Location = new System.Drawing.Point(142, 93);
            this.cbbRecipeId.Name = "cbbRecipeId";
            this.cbbRecipeId.Size = new System.Drawing.Size(308, 23);
            this.cbbRecipeId.TabIndex = 8;
            // 
            // LotIDReadingForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(483, 209);
            this.ControlBox = false;
            this.Controls.Add(this.tTableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "LotIDReadingForm";
            this.Padding = new System.Windows.Forms.Padding(15, 19, 15, 19);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lot ID Scan / 입력";
            this.TopMost = true;
            this.tTableLayoutPanel1.ResumeLayout(false);
            this.tTableLayoutPanel2.ResumeLayout(false);
            this.tTableLayoutPanel3.ResumeLayout(false);
            this.tTableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private TsmReference.UI.TTableLayoutPanel tTableLayoutPanel1;
        private TsmReference.UI.TTableLayoutPanel tTableLayoutPanel2;
        private TsmReference.UI.BtnAccept btnOk;
        private TsmReference.UI.BtnCancel btnCancel;
        private TsmReference.UI.TTableLayoutPanel tTableLayoutPanel3;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private TsmReference.TLabel tLabel3;
        private TsmReference.TLabel tLabel4;
        private TsmReference.TTextBox txtLotId;
        private TsmReference.TTextBox txtPq;
        private TsmReference.UI.TComboBox cbbLotRunningType;
        private TsmReference.UI.TComboBox cbbRecipeId;
    }
}