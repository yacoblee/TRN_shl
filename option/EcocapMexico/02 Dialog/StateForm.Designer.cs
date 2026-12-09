namespace EcocabMexico
{
    partial class StateForm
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
            this.lblBarcode = new System.Windows.Forms.Label();
            this.lblScanner = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.lblPass = new System.Windows.Forms.Label();
            this.lblRecipe = new System.Windows.Forms.Label();
            this.lblAutoPcb = new System.Windows.Forms.Label();
            this.lblAutoRecipe = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBarcode
            // 
            this.lblBarcode.BackColor = System.Drawing.Color.Black;
            this.lblBarcode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBarcode.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblBarcode.ForeColor = System.Drawing.Color.Lime;
            this.lblBarcode.Location = new System.Drawing.Point(5, 359);
            this.lblBarcode.Margin = new System.Windows.Forms.Padding(5);
            this.lblBarcode.Name = "lblBarcode";
            this.lblBarcode.Size = new System.Drawing.Size(308, 108);
            this.lblBarcode.TabIndex = 0;
            this.lblBarcode.Text = "[BARCODE] AAABBBBCCC";
            this.lblBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblScanner
            // 
            this.lblScanner.BackColor = System.Drawing.Color.Black;
            this.lblScanner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblScanner.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblScanner.ForeColor = System.Drawing.Color.Lime;
            this.lblScanner.Location = new System.Drawing.Point(5, 241);
            this.lblScanner.Margin = new System.Windows.Forms.Padding(5);
            this.lblScanner.Name = "lblScanner";
            this.lblScanner.Size = new System.Drawing.Size(308, 108);
            this.lblScanner.TabIndex = 1;
            this.lblScanner.Text = "[SCANNER] Disconnected";
            this.lblScanner.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.lblScanner, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.lblBarcode, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblPass, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblRecipe, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lblAutoPcb, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblAutoRecipe, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(5, 5);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 7;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(318, 832);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // lblPass
            // 
            this.lblPass.BackColor = System.Drawing.Color.Black;
            this.lblPass.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPass.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblPass.ForeColor = System.Drawing.Color.Lime;
            this.lblPass.Location = new System.Drawing.Point(5, 477);
            this.lblPass.Margin = new System.Windows.Forms.Padding(5);
            this.lblPass.Name = "lblPass";
            this.lblPass.Size = new System.Drawing.Size(308, 108);
            this.lblPass.TabIndex = 0;
            this.lblPass.Text = "[PCB PASS] NG";
            this.lblPass.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRecipe
            // 
            this.lblRecipe.BackColor = System.Drawing.Color.Black;
            this.lblRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRecipe.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblRecipe.ForeColor = System.Drawing.Color.Lime;
            this.lblRecipe.Location = new System.Drawing.Point(5, 595);
            this.lblRecipe.Margin = new System.Windows.Forms.Padding(5);
            this.lblRecipe.Name = "lblRecipe";
            this.lblRecipe.Size = new System.Drawing.Size(308, 108);
            this.lblRecipe.TabIndex = 0;
            this.lblRecipe.Text = "[RECIPE] Job Name";
            this.lblRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAutoPcb
            // 
            this.lblAutoPcb.BackColor = System.Drawing.Color.Black;
            this.lblAutoPcb.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAutoPcb.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblAutoPcb.ForeColor = System.Drawing.Color.Lime;
            this.lblAutoPcb.Location = new System.Drawing.Point(5, 5);
            this.lblAutoPcb.Margin = new System.Windows.Forms.Padding(5);
            this.lblAutoPcb.Name = "lblAutoPcb";
            this.lblAutoPcb.Size = new System.Drawing.Size(308, 108);
            this.lblAutoPcb.TabIndex = 0;
            this.lblAutoPcb.Text = "[AUTO PCB CONTROL] OFF";
            this.lblAutoPcb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAutoRecipe
            // 
            this.lblAutoRecipe.BackColor = System.Drawing.Color.Black;
            this.lblAutoRecipe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAutoRecipe.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblAutoRecipe.ForeColor = System.Drawing.Color.Lime;
            this.lblAutoRecipe.Location = new System.Drawing.Point(5, 123);
            this.lblAutoRecipe.Margin = new System.Windows.Forms.Padding(5);
            this.lblAutoRecipe.Name = "lblAutoRecipe";
            this.lblAutoRecipe.Size = new System.Drawing.Size(308, 108);
            this.lblAutoRecipe.TabIndex = 0;
            this.lblAutoRecipe.Text = "[AUTO RECIPE CONTROL] OFF";
            this.lblAutoRecipe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // StateForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(328, 842);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "StateForm";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "State";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBarcode;
        private System.Windows.Forms.Label lblScanner;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.Label lblRecipe;
        private System.Windows.Forms.Label lblAutoPcb;
        private System.Windows.Forms.Label lblAutoRecipe;
    }
}