namespace TSM_Reflow
{
    partial class UiSamsungMobileSettingsDialog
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
            if(disposing && (components != null))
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
            this.uiSavePathText = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiSaveIntervalText = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.uiCancelButton = new System.Windows.Forms.Button();
            this.uiApplyButton = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tableLayoutPanel1.Controls.Add(this.uiSavePathText, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiSaveIntervalText, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.button1, 2, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(12, 12);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(461, 56);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiSavePathText
            // 
            this.uiSavePathText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiSavePathText.Location = new System.Drawing.Point(153, 31);
            this.uiSavePathText.Name = "uiSavePathText";
            this.uiSavePathText.Size = new System.Drawing.Size(255, 22);
            this.uiSavePathText.TabIndex = 3;
            this.uiSavePathText.Text = "c:\\\\STATUS";
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(3, 31);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(144, 22);
            this.label2.TabIndex = 2;
            this.label2.Text = "Save Path";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 3);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Save Interval (s)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiSaveIntervalText
            // 
            this.uiSaveIntervalText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiSaveIntervalText.Location = new System.Drawing.Point(153, 3);
            this.uiSaveIntervalText.Name = "uiSaveIntervalText";
            this.uiSaveIntervalText.Size = new System.Drawing.Size(255, 22);
            this.uiSaveIntervalText.TabIndex = 1;
            this.uiSaveIntervalText.Text = "10";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(414, 31);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(44, 22);
            this.button1.TabIndex = 4;
            this.button1.Text = "...";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // uiCancelButton
            // 
            this.uiCancelButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiCancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.uiCancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiCancelButton.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiCancelButton.ForeColor = System.Drawing.Color.Red;
            this.uiCancelButton.Location = new System.Drawing.Point(398, 74);
            this.uiCancelButton.Name = "uiCancelButton";
            this.uiCancelButton.Size = new System.Drawing.Size(75, 23);
            this.uiCancelButton.TabIndex = 1;
            this.uiCancelButton.Text = "CANCEL";
            this.uiCancelButton.UseVisualStyleBackColor = true;
            // 
            // uiApplyButton
            // 
            this.uiApplyButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiApplyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.uiApplyButton.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiApplyButton.ForeColor = System.Drawing.Color.Green;
            this.uiApplyButton.Location = new System.Drawing.Point(317, 74);
            this.uiApplyButton.Name = "uiApplyButton";
            this.uiApplyButton.Size = new System.Drawing.Size(75, 23);
            this.uiApplyButton.TabIndex = 2;
            this.uiApplyButton.Text = "APPLY";
            this.uiApplyButton.UseVisualStyleBackColor = true;
            this.uiApplyButton.Click += new System.EventHandler(this.uiApplyButton_Click);
            // 
            // UiSamsungMobileSettingsDialog
            // 
            this.AcceptButton = this.uiApplyButton;
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.uiCancelButton;
            this.ClientSize = new System.Drawing.Size(485, 107);
            this.Controls.Add(this.uiApplyButton);
            this.Controls.Add(this.uiCancelButton);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UiSamsungMobileSettingsDialog";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.TopMost = true;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox uiSavePathText;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox uiSaveIntervalText;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button uiCancelButton;
        private System.Windows.Forms.Button uiApplyButton;
    }
}