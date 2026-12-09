
namespace LgitClient
{
    partial class UserConfirmForm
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
            this.tTableLayoutPanel2 = new TsmReference.UI.TTableLayoutPanel();
            this.btnOk = new TsmReference.UI.BtnAccept();
            this.btnCancel = new TsmReference.UI.BtnCancel();
            this.tTableLayoutPanel4 = new TsmReference.UI.TTableLayoutPanel();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.tLabel3 = new TsmReference.TLabel();
            this.tLabel4 = new TsmReference.TLabel();
            this.tLabel5 = new TsmReference.TLabel();
            this.tLabel6 = new TsmReference.TLabel();
            this.tLabel7 = new TsmReference.TLabel();
            this.txtLotId = new System.Windows.Forms.TextBox();
            this.txtProdId = new System.Windows.Forms.TextBox();
            this.txtProcSeq = new System.Windows.Forms.TextBox();
            this.txtTq = new System.Windows.Forms.TextBox();
            this.txtPq = new System.Windows.Forms.TextBox();
            this.txtLotType = new System.Windows.Forms.TextBox();
            this.txtRecipeId = new System.Windows.Forms.TextBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.tTableLayoutPanel2.SuspendLayout();
            this.tTableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // tTableLayoutPanel2
            // 
            this.tTableLayoutPanel2.ColumnCount = 2;
            this.tTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.Controls.Add(this.btnOk, 0, 0);
            this.tTableLayoutPanel2.Controls.Add(this.btnCancel, 1, 0);
            this.tTableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tTableLayoutPanel2.Location = new System.Drawing.Point(15, 762);
            this.tTableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tTableLayoutPanel2.Name = "tTableLayoutPanel2";
            this.tTableLayoutPanel2.RowCount = 1;
            this.tTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.Size = new System.Drawing.Size(480, 50);
            this.tTableLayoutPanel2.TabIndex = 0;
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.ForestGreen;
            this.btnOk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOk.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(3, 3);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(234, 44);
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
            this.btnCancel.Location = new System.Drawing.Point(243, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(234, 44);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "NG";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // tTableLayoutPanel4
            // 
            this.tTableLayoutPanel4.ColumnCount = 2;
            this.tTableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 173F));
            this.tTableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tTableLayoutPanel4.Controls.Add(this.tLabel1, 0, 0);
            this.tTableLayoutPanel4.Controls.Add(this.tLabel2, 0, 1);
            this.tTableLayoutPanel4.Controls.Add(this.tLabel3, 0, 2);
            this.tTableLayoutPanel4.Controls.Add(this.tLabel4, 0, 3);
            this.tTableLayoutPanel4.Controls.Add(this.tLabel5, 0, 4);
            this.tTableLayoutPanel4.Controls.Add(this.tLabel6, 0, 5);
            this.tTableLayoutPanel4.Controls.Add(this.tLabel7, 0, 6);
            this.tTableLayoutPanel4.Controls.Add(this.txtLotId, 1, 0);
            this.tTableLayoutPanel4.Controls.Add(this.txtProdId, 1, 1);
            this.tTableLayoutPanel4.Controls.Add(this.txtProcSeq, 1, 2);
            this.tTableLayoutPanel4.Controls.Add(this.txtTq, 1, 3);
            this.tTableLayoutPanel4.Controls.Add(this.txtPq, 1, 4);
            this.tTableLayoutPanel4.Controls.Add(this.txtLotType, 1, 5);
            this.tTableLayoutPanel4.Controls.Add(this.txtRecipeId, 1, 6);
            this.tTableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.tTableLayoutPanel4.Location = new System.Drawing.Point(15, 15);
            this.tTableLayoutPanel4.Margin = new System.Windows.Forms.Padding(0);
            this.tTableLayoutPanel4.Name = "tTableLayoutPanel4";
            this.tTableLayoutPanel4.RowCount = 8;
            this.tTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tTableLayoutPanel4.Size = new System.Drawing.Size(480, 231);
            this.tTableLayoutPanel4.TabIndex = 0;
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
            this.tLabel1.Size = new System.Drawing.Size(167, 24);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "LOT ID";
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
            this.tLabel2.Size = new System.Drawing.Size(167, 24);
            this.tLabel2.TabIndex = 0;
            this.tLabel2.Text = "PROD ID";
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
            this.tLabel3.Size = new System.Drawing.Size(167, 24);
            this.tLabel3.TabIndex = 0;
            this.tLabel3.Text = "PROC SEQ";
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
            this.tLabel4.Size = new System.Drawing.Size(167, 24);
            this.tLabel4.TabIndex = 0;
            this.tLabel4.Text = "TQ";
            this.tLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel5
            // 
            this.tLabel5.AutoSize = true;
            this.tLabel5.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel5.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel5.ForeColor = System.Drawing.Color.Black;
            this.tLabel5.Location = new System.Drawing.Point(3, 123);
            this.tLabel5.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel5.Name = "tLabel5";
            this.tLabel5.Size = new System.Drawing.Size(167, 24);
            this.tLabel5.TabIndex = 0;
            this.tLabel5.Text = "PQ";
            this.tLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel6
            // 
            this.tLabel6.AutoSize = true;
            this.tLabel6.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel6.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel6.ForeColor = System.Drawing.Color.Black;
            this.tLabel6.Location = new System.Drawing.Point(3, 153);
            this.tLabel6.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel6.Name = "tLabel6";
            this.tLabel6.Size = new System.Drawing.Size(167, 24);
            this.tLabel6.TabIndex = 0;
            this.tLabel6.Text = "LOT TYPE";
            this.tLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel7
            // 
            this.tLabel7.AutoSize = true;
            this.tLabel7.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel7.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel7.ForeColor = System.Drawing.Color.Black;
            this.tLabel7.Location = new System.Drawing.Point(3, 183);
            this.tLabel7.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel7.Name = "tLabel7";
            this.tLabel7.Size = new System.Drawing.Size(167, 24);
            this.tLabel7.TabIndex = 0;
            this.tLabel7.Text = "RECIPE ID";
            this.tLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtLotId
            // 
            this.txtLotId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLotId.Location = new System.Drawing.Point(176, 3);
            this.txtLotId.Name = "txtLotId";
            this.txtLotId.ReadOnly = true;
            this.txtLotId.Size = new System.Drawing.Size(301, 23);
            this.txtLotId.TabIndex = 1;
            // 
            // txtProdId
            // 
            this.txtProdId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProdId.Location = new System.Drawing.Point(176, 33);
            this.txtProdId.Name = "txtProdId";
            this.txtProdId.ReadOnly = true;
            this.txtProdId.Size = new System.Drawing.Size(301, 23);
            this.txtProdId.TabIndex = 1;
            // 
            // txtProcSeq
            // 
            this.txtProcSeq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProcSeq.Location = new System.Drawing.Point(176, 63);
            this.txtProcSeq.Name = "txtProcSeq";
            this.txtProcSeq.ReadOnly = true;
            this.txtProcSeq.Size = new System.Drawing.Size(301, 23);
            this.txtProcSeq.TabIndex = 1;
            // 
            // txtTq
            // 
            this.txtTq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTq.Location = new System.Drawing.Point(176, 93);
            this.txtTq.Name = "txtTq";
            this.txtTq.ReadOnly = true;
            this.txtTq.Size = new System.Drawing.Size(301, 23);
            this.txtTq.TabIndex = 1;
            // 
            // txtPq
            // 
            this.txtPq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPq.Location = new System.Drawing.Point(176, 123);
            this.txtPq.Name = "txtPq";
            this.txtPq.ReadOnly = true;
            this.txtPq.Size = new System.Drawing.Size(301, 23);
            this.txtPq.TabIndex = 1;
            // 
            // txtLotType
            // 
            this.txtLotType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLotType.Location = new System.Drawing.Point(176, 153);
            this.txtLotType.Name = "txtLotType";
            this.txtLotType.ReadOnly = true;
            this.txtLotType.Size = new System.Drawing.Size(301, 23);
            this.txtLotType.TabIndex = 1;
            // 
            // txtRecipeId
            // 
            this.txtRecipeId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRecipeId.Location = new System.Drawing.Point(176, 183);
            this.txtRecipeId.Name = "txtRecipeId";
            this.txtRecipeId.ReadOnly = true;
            this.txtRecipeId.Size = new System.Drawing.Size(301, 23);
            this.txtRecipeId.TabIndex = 1;
            // 
            // dgv
            // 
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(15, 249);
            this.dgv.Name = "dgv";
            this.dgv.RowTemplate.Height = 23;
            this.dgv.Size = new System.Drawing.Size(479, 510);
            this.dgv.TabIndex = 1;
            // 
            // UserConfirmForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(510, 827);
            this.ControlBox = false;
            this.Controls.Add(this.dgv);
            this.Controls.Add(this.tTableLayoutPanel4);
            this.Controls.Add(this.tTableLayoutPanel2);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "UserConfirmForm";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "USER CONFIRMATION";
            this.tTableLayoutPanel2.ResumeLayout(false);
            this.tTableLayoutPanel4.ResumeLayout(false);
            this.tTableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private TsmReference.UI.TTableLayoutPanel tTableLayoutPanel2;
        private TsmReference.UI.TTableLayoutPanel tTableLayoutPanel4;
        private TsmReference.UI.BtnAccept btnOk;
        private TsmReference.UI.BtnCancel btnCancel;
        private System.Windows.Forms.DataGridView dgv;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private TsmReference.TLabel tLabel3;
        private TsmReference.TLabel tLabel4;
        private TsmReference.TLabel tLabel5;
        private TsmReference.TLabel tLabel6;
        private TsmReference.TLabel tLabel7;
        private System.Windows.Forms.TextBox txtLotId;
        private System.Windows.Forms.TextBox txtProdId;
        private System.Windows.Forms.TextBox txtProcSeq;
        private System.Windows.Forms.TextBox txtTq;
        private System.Windows.Forms.TextBox txtPq;
        private System.Windows.Forms.TextBox txtLotType;
        private System.Windows.Forms.TextBox txtRecipeId;
    }
}