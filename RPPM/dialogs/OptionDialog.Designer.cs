namespace RPPM.dialogs
{
    partial class OptionDialog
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
            this.uiCmbCompany = new System.Windows.Forms.ComboBox();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.uiOkCancelButtons = new TsmReference.UserControls.OkCancelButtons();
            this.tLabel1 = new TsmReference.TLabel();
            this.tLabel2 = new TsmReference.TLabel();
            this.uiNumAlarmDelayCycleSEOY5L = new TsmReference.NumberBox();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(555, 80);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.tLabel1, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.uiCmbCompany, 1, 0);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(555, 30);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // uiCmbCompany
            // 
            this.uiCmbCompany.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiCmbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.uiCmbCompany.FormattingEnabled = true;
            this.uiCmbCompany.Location = new System.Drawing.Point(280, 3);
            this.uiCmbCompany.Name = "uiCmbCompany";
            this.uiCmbCompany.Size = new System.Drawing.Size(272, 20);
            this.uiCmbCompany.TabIndex = 1;
            this.uiCmbCompany.SelectedIndexChanged += new System.EventHandler(this.uiCmbCompany_SelectedIndexChanged);
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 2;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.tLabel2, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.uiNumAlarmDelayCycleSEOY5L, 1, 0);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(0, 30);
            this.tableLayoutPanel3.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 1;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(555, 30);
            this.tableLayoutPanel3.TabIndex = 2;
            // 
            // uiOkCancelButtons
            // 
            this.uiOkCancelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.uiOkCancelButtons.Location = new System.Drawing.Point(15, 110);
            this.uiOkCancelButtons.Name = "uiOkCancelButtons";
            this.uiOkCancelButtons.Size = new System.Drawing.Size(555, 38);
            this.uiOkCancelButtons.TabIndex = 1;
            this.uiOkCancelButtons.OkClicked += new System.EventHandler(this.okCancelButtons1_OkClicked);
            this.uiOkCancelButtons.CancelClicked += new System.EventHandler(this.okCancelButtons1_CancelClicked);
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
            this.tLabel1.Size = new System.Drawing.Size(271, 24);
            this.tLabel1.TabIndex = 0;
            this.tLabel1.Text = "Company";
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
            this.tLabel2.Location = new System.Drawing.Point(3, 3);
            this.tLabel2.Margin = new System.Windows.Forms.Padding(3);
            this.tLabel2.Name = "tLabel2";
            this.tLabel2.Size = new System.Drawing.Size(271, 24);
            this.tLabel2.TabIndex = 1;
            this.tLabel2.Text = "Alarm Delay Cycle (SE OY 5L)";
            this.tLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiNumAlarmDelayCycleSEOY5L
            // 
            this.uiNumAlarmDelayCycleSEOY5L.Decimal = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.uiNumAlarmDelayCycleSEOY5L.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiNumAlarmDelayCycleSEOY5L.Double = 3D;
            this.uiNumAlarmDelayCycleSEOY5L.Float = 3F;
            this.uiNumAlarmDelayCycleSEOY5L.Int = 3;
            this.uiNumAlarmDelayCycleSEOY5L.IsInt = true;
            this.uiNumAlarmDelayCycleSEOY5L.IsPositive = true;
            this.uiNumAlarmDelayCycleSEOY5L.Location = new System.Drawing.Point(280, 3);
            this.uiNumAlarmDelayCycleSEOY5L.Max = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.uiNumAlarmDelayCycleSEOY5L.Min = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.uiNumAlarmDelayCycleSEOY5L.Name = "uiNumAlarmDelayCycleSEOY5L";
            this.uiNumAlarmDelayCycleSEOY5L.Size = new System.Drawing.Size(272, 21);
            this.uiNumAlarmDelayCycleSEOY5L.TabIndex = 2;
            this.uiNumAlarmDelayCycleSEOY5L.Text = "3";
            // 
            // OptionDialog
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(585, 163);
            this.ControlBox = false;
            this.Controls.Add(this.uiOkCancelButtons);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "OptionDialog";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "OPTION";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.UserControls.OkCancelButtons uiOkCancelButtons;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private TsmReference.TLabel tLabel1;
        private System.Windows.Forms.ComboBox uiCmbCompany;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        private TsmReference.TLabel tLabel2;
        private TsmReference.NumberBox uiNumAlarmDelayCycleSEOY5L;
    }
}