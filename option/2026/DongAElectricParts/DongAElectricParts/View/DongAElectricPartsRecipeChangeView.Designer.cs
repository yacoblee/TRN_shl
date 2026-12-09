namespace DongAElectricParts.View
{
    partial class DongAElectricPartsRecipeChangeView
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
            this.LblText = new System.Windows.Forms.Label();
            this.BtnCancel = new System.Windows.Forms.Button();
            this.BtnOk = new System.Windows.Forms.Button();
            this.LstRecipeNames = new System.Windows.Forms.ListBox();
            this.LblRecipeName = new System.Windows.Forms.Label();
            this.LblSelectedRecipeName = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // LblText
            // 
            this.LblText.AutoSize = true;
            this.LblText.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblText.Location = new System.Drawing.Point(12, 219);
            this.LblText.Name = "LblText";
            this.LblText.Size = new System.Drawing.Size(743, 50);
            this.LblText.TabIndex = 0;
            this.LblText.Text = "Would You Like To Switch To This Recipe?";
            // 
            // BtnCancel
            // 
            this.BtnCancel.BackColor = System.Drawing.Color.White;
            this.BtnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnCancel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnCancel.Location = new System.Drawing.Point(386, 282);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(145, 50);
            this.BtnCancel.TabIndex = 1044;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.UseVisualStyleBackColor = false;
            this.BtnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // BtnOk
            // 
            this.BtnOk.BackColor = System.Drawing.Color.White;
            this.BtnOk.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnOk.Enabled = false;
            this.BtnOk.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnOk.Location = new System.Drawing.Point(235, 282);
            this.BtnOk.Name = "BtnOk";
            this.BtnOk.Size = new System.Drawing.Size(145, 50);
            this.BtnOk.TabIndex = 1043;
            this.BtnOk.Text = "OK";
            this.BtnOk.UseVisualStyleBackColor = false;
            this.BtnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // LstRecipeNames
            // 
            this.LstRecipeNames.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LstRecipeNames.FormattingEnabled = true;
            this.LstRecipeNames.ItemHeight = 25;
            this.LstRecipeNames.Location = new System.Drawing.Point(12, 12);
            this.LstRecipeNames.Name = "LstRecipeNames";
            this.LstRecipeNames.ScrollAlwaysVisible = true;
            this.LstRecipeNames.Size = new System.Drawing.Size(743, 154);
            this.LstRecipeNames.TabIndex = 1045;
            this.LstRecipeNames.SelectedIndexChanged += new System.EventHandler(this.LstRecipeNames_SelectedIndexChanged);
            // 
            // LblRecipeName
            // 
            this.LblRecipeName.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblRecipeName.Location = new System.Drawing.Point(12, 169);
            this.LblRecipeName.Name = "LblRecipeName";
            this.LblRecipeName.Size = new System.Drawing.Size(260, 50);
            this.LblRecipeName.TabIndex = 1046;
            this.LblRecipeName.Text = "Recipe Name:";
            // 
            // LblSelectedRecipeName
            // 
            this.LblSelectedRecipeName.Font = new System.Drawing.Font("Segoe UI", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblSelectedRecipeName.ForeColor = System.Drawing.Color.Crimson;
            this.LblSelectedRecipeName.Location = new System.Drawing.Point(278, 169);
            this.LblSelectedRecipeName.Name = "LblSelectedRecipeName";
            this.LblSelectedRecipeName.Size = new System.Drawing.Size(477, 50);
            this.LblSelectedRecipeName.TabIndex = 1047;
            this.LblSelectedRecipeName.Text = "Recipe Name";
            this.LblSelectedRecipeName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DongAElectricPartsRecipeChangeView
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(767, 352);
            this.Controls.Add(this.LblSelectedRecipeName);
            this.Controls.Add(this.LblRecipeName);
            this.Controls.Add(this.LstRecipeNames);
            this.Controls.Add(this.BtnCancel);
            this.Controls.Add(this.BtnOk);
            this.Controls.Add(this.LblText);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "DongAElectricPartsRecipeChangeView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Recipe Change";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.DongAElectricPartsRecipeChangeView_FormClosing);
            this.Load += new System.EventHandler(this.DongAElectricPartsRecipeChangeView_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblText;
        private System.Windows.Forms.Button BtnCancel;
        private System.Windows.Forms.Button BtnOk;
        private System.Windows.Forms.ListBox LstRecipeNames;
        private System.Windows.Forms.Label LblRecipeName;
        private System.Windows.Forms.Label LblSelectedRecipeName;
    }
}