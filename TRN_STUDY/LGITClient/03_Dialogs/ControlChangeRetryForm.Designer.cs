
namespace LgitClient
{
    partial class ControlChangeRetryForm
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
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tTableLayoutPanel2 = new TsmReference.UI.TTableLayoutPanel();
            this.btnAccept1 = new TsmReference.UI.BtnAccept();
            this.btnCancel1 = new TsmReference.UI.BtnCancel();
            this.tTableLayoutPanel1 = new TsmReference.UI.TTableLayoutPanel();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.txtOperatorID = new System.Windows.Forms.TextBox();
            this.cmbReasonText = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.tTableLayoutPanel2.SuspendLayout();
            this.tTableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tTableLayoutPanel2, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.tTableLayoutPanel1, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 97F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(518, 214);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tTableLayoutPanel2
            // 
            this.tTableLayoutPanel2.ColumnCount = 2;
            this.tTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.Controls.Add(this.btnAccept1, 0, 0);
            this.tTableLayoutPanel2.Controls.Add(this.btnCancel1, 1, 0);
            this.tTableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tTableLayoutPanel2.Location = new System.Drawing.Point(0, 169);
            this.tTableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tTableLayoutPanel2.Name = "tTableLayoutPanel2";
            this.tTableLayoutPanel2.RowCount = 1;
            this.tTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel2.Size = new System.Drawing.Size(518, 45);
            this.tTableLayoutPanel2.TabIndex = 1;
            // 
            // btnAccept1
            // 
            this.btnAccept1.BackColor = System.Drawing.Color.Green;
            this.btnAccept1.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnAccept1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAccept1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAccept1.ForeColor = System.Drawing.Color.White;
            this.btnAccept1.Location = new System.Drawing.Point(106, 3);
            this.btnAccept1.Name = "btnAccept1";
            this.btnAccept1.Size = new System.Drawing.Size(150, 39);
            this.btnAccept1.TabIndex = 0;
            this.btnAccept1.Text = "Retry";
            this.btnAccept1.UseVisualStyleBackColor = false;
            this.btnAccept1.Click += new System.EventHandler(this.btnAccept1_Click);
            // 
            // btnCancel1
            // 
            this.btnCancel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnCancel1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel1.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel1.Location = new System.Drawing.Point(262, 3);
            this.btnCancel1.Name = "btnCancel1";
            this.btnCancel1.Size = new System.Drawing.Size(150, 39);
            this.btnCancel1.TabIndex = 1;
            this.btnCancel1.Text = "Cancel";
            this.btnCancel1.UseVisualStyleBackColor = true;
            this.btnCancel1.Click += new System.EventHandler(this.btnCancel1_Click);
            // 
            // tTableLayoutPanel1
            // 
            this.tTableLayoutPanel1.ColumnCount = 2;
            this.tTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tTableLayoutPanel1.Controls.Add(this.tLabel1, 0, 0);
            this.tTableLayoutPanel1.Controls.Add(this.tLabel2, 0, 1);
            this.tTableLayoutPanel1.Controls.Add(this.txtOperatorID, 1, 0);
            this.tTableLayoutPanel1.Controls.Add(this.cmbReasonText, 1, 1);
            this.tTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tTableLayoutPanel1.Location = new System.Drawing.Point(0, 97);
            this.tTableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tTableLayoutPanel1.Name = "tTableLayoutPanel1";
            this.tTableLayoutPanel1.RowCount = 2;
            this.tTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tTableLayoutPanel1.Size = new System.Drawing.Size(518, 57);
            this.tTableLayoutPanel1.TabIndex = 0;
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
            this.tLabel1.Size = new System.Drawing.Size(144, 22);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "Operator ID";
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
            this.tLabel2.Location = new System.Drawing.Point(3, 31);
            this.tLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel2.Name = "tLabel2";
            this.tLabel2.Size = new System.Drawing.Size(144, 23);
            this.tLabel2.TabIndex = 0;
            this.tLabel2.Text = "Reason Text";
            this.tLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtOperatorID
            // 
            this.txtOperatorID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtOperatorID.Location = new System.Drawing.Point(153, 3);
            this.txtOperatorID.Name = "txtOperatorID";
            this.txtOperatorID.Size = new System.Drawing.Size(362, 23);
            this.txtOperatorID.TabIndex = 1;
            // 
            // cmbReasonText
            // 
            this.cmbReasonText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReasonText.FormattingEnabled = true;
            this.cmbReasonText.Location = new System.Drawing.Point(153, 31);
            this.cmbReasonText.Name = "cmbReasonText";
            this.cmbReasonText.Size = new System.Drawing.Size(362, 23);
            this.cmbReasonText.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Coral;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(512, 97);
            this.label1.TabIndex = 2;
            this.label1.Text = "Control State 변경 불가 사유 표시 !!!\r\n(Code = xxxx, Text = yyyyyy)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ControlChangeRetryForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(548, 247);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "ControlChangeRetryForm";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.Text = "Control State Change Retry";
            this.TopMost = true;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.tTableLayoutPanel2.ResumeLayout(false);
            this.tTableLayoutPanel1.ResumeLayout(false);
            this.tTableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UI.TTableLayoutPanel tTableLayoutPanel1;
        private TsmReference.UI.TTableLayoutPanel tTableLayoutPanel2;
        private TsmReference.UI.BtnAccept btnAccept1;
        private TsmReference.UI.BtnCancel btnCancel1;
        private TsmReference.TLabel tLabel1;
        private TsmReference.TLabel tLabel2;
        private System.Windows.Forms.TextBox txtOperatorID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbReasonText;
    }
}