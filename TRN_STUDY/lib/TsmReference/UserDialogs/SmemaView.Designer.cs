namespace TsmReference.UserDialogs
{
    partial class SmemaView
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
            this.table1 = new System.Windows.Forms.TableLayoutPanel();
            this.onOffName1 = new TsmReference.UserControls.OnOffName();
            this.onOffName2 = new TsmReference.UserControls.OnOffName();
            this.onOffName3 = new TsmReference.UserControls.OnOffName();
            this.onOffName4 = new TsmReference.UserControls.OnOffName();
            this.table1.SuspendLayout();
            this.SuspendLayout();
            // 
            // table1
            // 
            this.table1.ColumnCount = 1;
            this.table1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 63F));
            this.table1.Controls.Add(this.onOffName4, 0, 3);
            this.table1.Controls.Add(this.onOffName3, 0, 2);
            this.table1.Controls.Add(this.onOffName2, 0, 1);
            this.table1.Controls.Add(this.onOffName1, 0, 0);
            this.table1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.table1.Location = new System.Drawing.Point(0, 0);
            this.table1.Name = "table1";
            this.table1.RowCount = 4;
            this.table1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.table1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.table1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.table1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.table1.Size = new System.Drawing.Size(157, 176);
            this.table1.TabIndex = 0;
            // 
            // onOffName1
            // 
            this.onOffName1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.onOffName1.Location = new System.Drawing.Point(3, 3);
            this.onOffName1.Name = "onOffName1";
            this.onOffName1.OnOff = false;
            this.onOffName1.Size = new System.Drawing.Size(151, 38);
            this.onOffName1.TabIndex = 0;
            this.onOffName1.Title = "READY 1";
            // 
            // onOffName2
            // 
            this.onOffName2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.onOffName2.Location = new System.Drawing.Point(3, 47);
            this.onOffName2.Name = "onOffName2";
            this.onOffName2.OnOff = false;
            this.onOffName2.Size = new System.Drawing.Size(151, 38);
            this.onOffName2.TabIndex = 1;
            this.onOffName2.Title = "READY 2";
            // 
            // onOffName3
            // 
            this.onOffName3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.onOffName3.Location = new System.Drawing.Point(3, 91);
            this.onOffName3.Name = "onOffName3";
            this.onOffName3.OnOff = false;
            this.onOffName3.Size = new System.Drawing.Size(151, 38);
            this.onOffName3.TabIndex = 2;
            this.onOffName3.Title = "READY 3";
            // 
            // onOffName4
            // 
            this.onOffName4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.onOffName4.Location = new System.Drawing.Point(3, 135);
            this.onOffName4.Name = "onOffName4";
            this.onOffName4.OnOff = false;
            this.onOffName4.Size = new System.Drawing.Size(151, 38);
            this.onOffName4.TabIndex = 3;
            this.onOffName4.Title = "READY 4";
            // 
            // SmemaView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(157, 176);
            this.ControlBox = false;
            this.Controls.Add(this.table1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "SmemaView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "SMEMA";
            this.table1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel table1;
        private UserControls.OnOffName onOffName1;
        private UserControls.OnOffName onOffName4;
        private UserControls.OnOffName onOffName3;
        private UserControls.OnOffName onOffName2;
    }
}