namespace MovingPsa.View
{
    partial class MovingPsaLoginView
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.BtnOk = new System.Windows.Forms.Button();
            this.BtnCancel = new System.Windows.Forms.Button();
            this.TxtPassword = new System.Windows.Forms.TextBox();
            this.LblPassword = new System.Windows.Forms.Label();
            this.LblPasswordIncorrect = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // BtnOk
            //
            this.BtnOk.Location = new System.Drawing.Point(16, 70);
            this.BtnOk.Name = "BtnOk";
            this.BtnOk.Size = new System.Drawing.Size(110, 35);
            this.BtnOk.TabIndex = 1;
            this.BtnOk.Text = "OK";
            this.BtnOk.UseVisualStyleBackColor = true;
            this.BtnOk.Click += new System.EventHandler(this.BtnOk_Click);
            //
            // BtnCancel
            //
            this.BtnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.BtnCancel.Location = new System.Drawing.Point(132, 70);
            this.BtnCancel.Name = "BtnCancel";
            this.BtnCancel.Size = new System.Drawing.Size(110, 35);
            this.BtnCancel.TabIndex = 2;
            this.BtnCancel.Text = "Cancel";
            this.BtnCancel.UseVisualStyleBackColor = true;
            this.BtnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            //
            // TxtPassword
            //
            this.TxtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.TxtPassword.Location = new System.Drawing.Point(86, 18);
            this.TxtPassword.Name = "TxtPassword";
            this.TxtPassword.PasswordChar = '*';
            this.TxtPassword.Size = new System.Drawing.Size(156, 23);
            this.TxtPassword.TabIndex = 0;
            //
            // LblPassword
            //
            this.LblPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.LblPassword.Location = new System.Drawing.Point(16, 18);
            this.LblPassword.Name = "LblPassword";
            this.LblPassword.Size = new System.Drawing.Size(64, 23);
            this.LblPassword.TabIndex = 7;
            this.LblPassword.Text = "Password";
            this.LblPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // LblPasswordIncorrect
            //
            this.LblPasswordIncorrect.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.LblPasswordIncorrect.ForeColor = System.Drawing.Color.Crimson;
            this.LblPasswordIncorrect.Location = new System.Drawing.Point(16, 44);
            this.LblPasswordIncorrect.Name = "LblPasswordIncorrect";
            this.LblPasswordIncorrect.Size = new System.Drawing.Size(226, 23);
            this.LblPasswordIncorrect.TabIndex = 9;
            this.LblPasswordIncorrect.Text = "The password is incorrect.";
            this.LblPasswordIncorrect.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LblPasswordIncorrect.Visible = false;
            //
            // MovingPsaLoginView
            //
            this.AcceptButton = this.BtnOk;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.BtnCancel;
            this.ClientSize = new System.Drawing.Size(258, 118);
            this.Controls.Add(this.LblPasswordIncorrect);
            this.Controls.Add(this.BtnOk);
            this.Controls.Add(this.BtnCancel);
            this.Controls.Add(this.TxtPassword);
            this.Controls.Add(this.LblPassword);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MovingPsaLoginView";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Password";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button BtnOk;
        private System.Windows.Forms.Button BtnCancel;
        private System.Windows.Forms.TextBox TxtPassword;
        private System.Windows.Forms.Label LblPassword;
        private System.Windows.Forms.Label LblPasswordIncorrect;
    }
}
