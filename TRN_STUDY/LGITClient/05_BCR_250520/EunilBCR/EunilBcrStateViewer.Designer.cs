namespace LgitClient
{
    partial class EunilBcrStateViewer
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
            this.LblConnected = new System.Windows.Forms.Label();
            this.LblTrigger = new System.Windows.Forms.Label();
            this.LblBcd = new System.Windows.Forms.Label();
            this.LblSmema = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.LblConnected, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.LblTrigger, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.LblBcd, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.LblSmema, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(393, 219);
            this.tableLayoutPanel1.TabIndex = 2;
            // 
            // LblConnected
            // 
            this.LblConnected.BackColor = System.Drawing.Color.LightCoral;
            this.LblConnected.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblConnected.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblConnected.ForeColor = System.Drawing.Color.White;
            this.LblConnected.Location = new System.Drawing.Point(3, 3);
            this.LblConnected.Margin = new System.Windows.Forms.Padding(3);
            this.LblConnected.Name = "LblConnected";
            this.LblConnected.Size = new System.Drawing.Size(387, 34);
            this.LblConnected.TabIndex = 0;
            this.LblConnected.Text = "(SCANNER ↔ TSM) Connected";
            this.LblConnected.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblTrigger
            // 
            this.LblTrigger.BackColor = System.Drawing.Color.LightCoral;
            this.LblTrigger.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblTrigger.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblTrigger.ForeColor = System.Drawing.Color.White;
            this.LblTrigger.Location = new System.Drawing.Point(3, 43);
            this.LblTrigger.Margin = new System.Windows.Forms.Padding(3);
            this.LblTrigger.Name = "LblTrigger";
            this.LblTrigger.Size = new System.Drawing.Size(387, 34);
            this.LblTrigger.TabIndex = 0;
            this.LblTrigger.Text = "X1400: (EUNIL ▶ TSM) PCB SENSING (TRIGGER)";
            this.LblTrigger.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LblBcd
            // 
            this.LblBcd.BackColor = System.Drawing.Color.Black;
            this.LblBcd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblBcd.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblBcd.ForeColor = System.Drawing.Color.Lime;
            this.LblBcd.Location = new System.Drawing.Point(3, 123);
            this.LblBcd.Margin = new System.Windows.Forms.Padding(3);
            this.LblBcd.Name = "LblBcd";
            this.LblBcd.Size = new System.Drawing.Size(387, 93);
            this.LblBcd.TabIndex = 0;
            this.LblBcd.Text = "BARCODE INFO.";
            this.LblBcd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // LblSmema
            // 
            this.LblSmema.BackColor = System.Drawing.Color.LightCoral;
            this.LblSmema.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LblSmema.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.LblSmema.ForeColor = System.Drawing.Color.White;
            this.LblSmema.Location = new System.Drawing.Point(3, 83);
            this.LblSmema.Margin = new System.Windows.Forms.Padding(3);
            this.LblSmema.Name = "LblSmema";
            this.LblSmema.Size = new System.Drawing.Size(387, 34);
            this.LblSmema.TabIndex = 0;
            this.LblSmema.Text = "Y601: (EUNIL ◀ TSM) SMEMA";
            this.LblSmema.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // EunilBcrStateViewer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(423, 249);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "EunilBcrStateViewer";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Eunil BCR State";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label LblConnected;
        private System.Windows.Forms.Label LblTrigger;
        private System.Windows.Forms.Label LblBcd;
        private System.Windows.Forms.Label LblSmema;
    }
}