namespace FamecsAutoCvwChange
{
    partial class FamecsSettingDialog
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
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.btnAccept1 = new TsmReference.UI.BtnAccept();
            this.btnCancel1 = new TsmReference.UI.BtnCancel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.lblIP1 = new TsmReference.TLabel();
            this.tLabel1 = new TsmReference.TLabel();
            this.txtIP1 = new TsmReference.UI.IPAddressControl();
            this.numPort1 = new TsmReference.TNumBox();
            this.tLabel2 = new TsmReference.TLabel();
            this.cmbReflowSide = new TsmReference.UI.TComboBox();
            this.lblId = new TsmReference.TLabel();
            this.numID = new TsmReference.TNumBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 51F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(388, 161);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.btnAccept1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.btnCancel1, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Right;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(185, 113);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(200, 45);
            this.tableLayoutPanel2.TabIndex = 0;
            // 
            // btnAccept1
            // 
            this.btnAccept1.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAccept1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnAccept1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAccept1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnAccept1.ForeColor = System.Drawing.Color.White;
            this.btnAccept1.Location = new System.Drawing.Point(3, 3);
            this.btnAccept1.Name = "btnAccept1";
            this.btnAccept1.Size = new System.Drawing.Size(94, 39);
            this.btnAccept1.TabIndex = 0;
            this.btnAccept1.Text = "ACCEPT";
            this.btnAccept1.UseVisualStyleBackColor = false;
            this.btnAccept1.Click += new System.EventHandler(this.btnAccept1_Click);
            // 
            // btnCancel1
            // 
            this.btnCancel1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel1.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.btnCancel1.ForeColor = System.Drawing.Color.DarkRed;
            this.btnCancel1.Location = new System.Drawing.Point(103, 3);
            this.btnCancel1.Name = "btnCancel1";
            this.btnCancel1.Size = new System.Drawing.Size(94, 39);
            this.btnCancel1.TabIndex = 1;
            this.btnCancel1.Text = "CANCEL";
            this.btnCancel1.UseVisualStyleBackColor = true;
            this.btnCancel1.Click += new System.EventHandler(this.btnCancel1_Click);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.lblIP1, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.tLabel1, 0, 2);
            this.tableLayoutPanel3.Controls.Add(this.txtIP1, 1, 1);
            this.tableLayoutPanel3.Controls.Add(this.numPort1, 1, 2);
            this.tableLayoutPanel3.Controls.Add(this.tLabel2, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.cmbReflowSide, 1, 3);
            this.tableLayoutPanel3.Controls.Add(this.lblId, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.numID, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 4;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(382, 104);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // lblIP1
            // 
            this.lblIP1.AutoSize = true;
            this.lblIP1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblIP1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIP1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIP1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblIP1.ForeColor = System.Drawing.Color.Black;
            this.lblIP1.Location = new System.Drawing.Point(3, 29);
            this.lblIP1.Margin = new System.Windows.Forms.Padding(3);
            this.lblIP1.Name = "lblIP1";
            this.lblIP1.Size = new System.Drawing.Size(185, 20);
            this.lblIP1.TabIndex = 0;
            this.lblIP1.Text = "IP";
            this.lblIP1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tLabel1
            // 
            this.tLabel1.AutoSize = true;
            this.tLabel1.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel1.ForeColor = System.Drawing.Color.Black;
            this.tLabel1.Location = new System.Drawing.Point(3, 55);
            this.tLabel1.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel1.Name = "tLabel1";
            this.tLabel1.Size = new System.Drawing.Size(185, 20);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "PORT";
            this.tLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtIP1
            // 
            this.txtIP1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.txtIP1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIP1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIP1.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.txtIP1.IPAddress = "192.1.1.70";
            this.txtIP1.Location = new System.Drawing.Point(194, 29);
            this.txtIP1.Name = "txtIP1";
            this.txtIP1.Size = new System.Drawing.Size(185, 20);
            this.txtIP1.TabIndex = 1;
            // 
            // numPort1
            // 
            this.numPort1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPort1.Location = new System.Drawing.Point(194, 55);
            this.numPort1.Name = "numPort1";
            this.numPort1.Size = new System.Drawing.Size(185, 21);
            this.numPort1.TabIndex = 2;
            this.numPort1.Text = "10000";
            this.numPort1.ToolTipDescription = "[Port Number]";
            this.numPort1.Unit = "";
            this.numPort1.Value = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numPort1.ValueDecimalPlaces = 0;
            this.numPort1.ValueMaximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort1.ValueMinimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // tLabel2
            // 
            this.tLabel2.AutoSize = true;
            this.tLabel2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tLabel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tLabel2.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.tLabel2.ForeColor = System.Drawing.Color.Black;
            this.tLabel2.Location = new System.Drawing.Point(3, 81);
            this.tLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel2.Name = "tLabel2";
            this.tLabel2.Size = new System.Drawing.Size(185, 20);
            this.tLabel2.TabIndex = 3;
            this.tLabel2.Text = "Reflow Side";
            this.tLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbReflowSide
            // 
            this.cmbReflowSide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbReflowSide.FormattingEnabled = true;
            this.cmbReflowSide.Items.AddRange(new object[] {
            "Front",
            "Rear"});
            this.cmbReflowSide.Location = new System.Drawing.Point(194, 81);
            this.cmbReflowSide.Name = "cmbReflowSide";
            this.cmbReflowSide.Size = new System.Drawing.Size(185, 20);
            this.cmbReflowSide.TabIndex = 4;
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lblId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblId.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.Black;
            this.lblId.Location = new System.Drawing.Point(3, 3);
            this.lblId.Margin = new System.Windows.Forms.Padding(3);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(185, 20);
            this.lblId.TabIndex = 5;
            this.lblId.Text = "Device ID";
            this.lblId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numID
            // 
            this.numID.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numID.Location = new System.Drawing.Point(194, 3);
            this.numID.Name = "numID";
            this.numID.Size = new System.Drawing.Size(185, 21);
            this.numID.TabIndex = 6;
            this.numID.Text = "1";
            this.numID.ToolTipDescription = "[PLC Device ID]";
            this.numID.Unit = "";
            this.numID.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numID.ValueDecimalPlaces = 0;
            this.numID.ValueMaximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this.numID.ValueMinimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // FamecsSettingDialog
            // 
            this.AcceptButton = this.btnAccept1;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel1;
            this.ClientSize = new System.Drawing.Size(408, 181);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "FamecsSettingDialog";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Text = "SETTINGS";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.UI.BtnAccept btnAccept1;
        private TsmReference.UI.BtnCancel btnCancel1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private TsmReference.TLabel lblIP1;
        private TsmReference.TLabel tLabel1;
        private TsmReference.UI.IPAddressControl txtIP1;
        private TsmReference.TNumBox numPort1;
        private TsmReference.TLabel tLabel2;
        private TsmReference.UI.TComboBox cmbReflowSide;
        private TsmReference.TLabel lblId;
        private TsmReference.TNumBox numID;
    }
}