namespace TsmReference
{
    partial class IdCheckDialog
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
            this.BtnAccept = new TsmReference.UI.BtnAccept();
            this.BtnCancel = new TsmReference.UI.BtnCancel();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.LblID = new TsmReference.TLabel();
            this.LblPW = new TsmReference.TLabel();
            this.TxtID = new TsmReference.TTextBox();
            this.TxtPW = new TsmReference.TTextBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.BtnAccept, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.BtnCancel, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 80);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(423, 40);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // BtnAccept
            // 
            this.BtnAccept.BackColor = System.Drawing.Color.ForestGreen;
            this.BtnAccept.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnAccept.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnAccept.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.BtnAccept.ForeColor = System.Drawing.Color.White;
            this.BtnAccept.Location = new System.Drawing.Point(3, 3);
            this.BtnAccept.Name = "BtnAccept";
            this.BtnAccept.Size = new System.Drawing.Size(205, 34);
            this.BtnAccept.TabIndex = 0;
            this.BtnAccept.Text = "OK";
            this.BtnAccept.UseVisualStyleBackColor = false;
            this.BtnAccept.Click += new System.EventHandler(this.BtnAccept_Click);
            // 
            // BtnCancel
            // 
            this.BtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BtnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BtnCancel.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.BtnCancel.ForeColor = System.Drawing.Color.DarkRed;
            this.BtnCancel.Location = new System.Drawing.Point(214, 3);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(206, 34);
            this.BtnCancel.TabIndex = 1;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.UseVisualStyleBackColor = true;
            this.BtnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.LblID, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.LblPW, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.TxtID, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.TxtPW, 1, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 2;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(423, 50);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // LblID
            // 
            this.LblID.AutoSize = true;
            this.LblID.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblID.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblID.ForeColor = System.Drawing.Color.Black;
            this.LblID.Location = new System.Drawing.Point(2, 2);
            this.LblID.Margin = new System.Windows.Forms.Padding(2);
            this.LblID.Name = "LblID";
            this.LblID.Size = new System.Drawing.Size(207, 21);
            this.LblID.TabIndex = 0;
            this.LblID.Text = "ID";
            this.LblID.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblPW
            // 
            this.LblPW.AutoSize = true;
            this.LblPW.BackColor = System.Drawing.Color.LightSteelBlue;
            this.LblPW.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LblPW.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblPW.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.LblPW.ForeColor = System.Drawing.Color.Black;
            this.LblPW.Location = new System.Drawing.Point(2, 27);
            this.LblPW.Margin = new System.Windows.Forms.Padding(2);
            this.LblPW.Name = "LblPW";
            this.LblPW.Size = new System.Drawing.Size(207, 21);
            this.LblPW.TabIndex = 1;
            this.LblPW.Text = "Password";
            this.LblPW.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TxtID
            // 
            this.TxtID.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtID.DecimalPlace = 0;
            this.TxtID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtID.Double = 0D;
            this.TxtID.Float = 0F;
            this.TxtID.ID = 0;
            this.TxtID.Int = 0;
            this.TxtID.IsNumber = false;
            this.TxtID.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtID.Location = new System.Drawing.Point(213, 2);
            this.TxtID.Margin = new System.Windows.Forms.Padding(2);
            this.TxtID.Name = "TxtID";
            this.TxtID.Size = new System.Drawing.Size(208, 21);
            this.TxtID.TabIndex = 2;
            this.TxtID.ToolTipDescription = "";
            this.TxtID.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.TxtID.Unit = null;
            // 
            // TxtPW
            // 
            this.TxtPW.Decimal = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtPW.DecimalPlace = 0;
            this.TxtPW.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TxtPW.Double = 0D;
            this.TxtPW.Float = 0F;
            this.TxtPW.ID = 0;
            this.TxtPW.Int = 0;
            this.TxtPW.IsNumber = false;
            this.TxtPW.LCL = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.TxtPW.Location = new System.Drawing.Point(213, 27);
            this.TxtPW.Margin = new System.Windows.Forms.Padding(2);
            this.TxtPW.Name = "TxtPW";
            this.TxtPW.Size = new System.Drawing.Size(208, 21);
            this.TxtPW.TabIndex = 3;
            this.TxtPW.ToolTipDescription = "";
            this.TxtPW.UCL = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.TxtPW.Unit = null;
            // 
            // IdCheckDialog
            // 
            this.AcceptButton = this.BtnAccept;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.BtnCancel;
            this.ClientSize = new System.Drawing.Size(453, 135);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "IdCheckDialog";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ID CHECK";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private UI.BtnAccept BtnAccept;
        private UI.BtnCancel BtnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TLabel LblID;
        private TLabel LblPW;
        private TTextBox TxtID;
        private TTextBox TxtPW;
    }
}