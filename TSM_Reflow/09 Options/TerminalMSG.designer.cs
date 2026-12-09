namespace TSM_Reflow.GEM
{
    partial class TerminalMSG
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
          System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TerminalMSG));
          this.textError = new System.Windows.Forms.TextBox();
          this.buttonClose = new System.Windows.Forms.Button();
          this.button1 = new System.Windows.Forms.Button();
          this.labelFont = new System.Windows.Forms.Label();
          this.panel1 = new System.Windows.Forms.Panel();
          this.button2 = new System.Windows.Forms.Button();
          this.panel1.SuspendLayout();
          this.SuspendLayout();
          // 
          // textError
          // 
          this.textError.BackColor = System.Drawing.Color.Gainsboro;
          this.textError.Dock = System.Windows.Forms.DockStyle.Fill;
          this.textError.Font = new System.Drawing.Font("맑은 고딕", 15F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.textError.ForeColor = System.Drawing.Color.Black;
          this.textError.Location = new System.Drawing.Point(0, 0);
          this.textError.Multiline = true;
          this.textError.Name = "textError";
          this.textError.ReadOnly = true;
          this.textError.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
          this.textError.Size = new System.Drawing.Size(769, 203);
          this.textError.TabIndex = 7;
          this.textError.TabStop = false;
          this.textError.WordWrap = false;
          // 
          // buttonClose
          // 
          this.buttonClose.Dock = System.Windows.Forms.DockStyle.Right;
          this.buttonClose.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.buttonClose.Location = new System.Drawing.Point(400, 0);
          this.buttonClose.Name = "buttonClose";
          this.buttonClose.Size = new System.Drawing.Size(367, 31);
          this.buttonClose.TabIndex = 1;
          this.buttonClose.Text = "닫기";
          this.buttonClose.UseVisualStyleBackColor = true;
          this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
          // 
          // button1
          // 
          this.button1.Dock = System.Windows.Forms.DockStyle.Left;
          this.button1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.button1.Location = new System.Drawing.Point(143, 0);
          this.button1.Name = "button1";
          this.button1.Size = new System.Drawing.Size(63, 31);
          this.button1.TabIndex = 2;
          this.button1.Text = "+++";
          this.button1.UseVisualStyleBackColor = true;
          this.button1.Click += new System.EventHandler(this.button1_Click);
          // 
          // labelFont
          // 
          this.labelFont.Dock = System.Windows.Forms.DockStyle.Left;
          this.labelFont.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.labelFont.Location = new System.Drawing.Point(63, 0);
          this.labelFont.Name = "labelFont";
          this.labelFont.Size = new System.Drawing.Size(80, 31);
          this.labelFont.TabIndex = 4;
          this.labelFont.Text = "FontSize";
          this.labelFont.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
          // 
          // panel1
          // 
          this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
          this.panel1.Controls.Add(this.buttonClose);
          this.panel1.Controls.Add(this.button1);
          this.panel1.Controls.Add(this.labelFont);
          this.panel1.Controls.Add(this.button2);
          this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
          this.panel1.Location = new System.Drawing.Point(0, 203);
          this.panel1.Name = "panel1";
          this.panel1.Size = new System.Drawing.Size(769, 33);
          this.panel1.TabIndex = 6;
          // 
          // button2
          // 
          this.button2.Dock = System.Windows.Forms.DockStyle.Left;
          this.button2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
          this.button2.Location = new System.Drawing.Point(0, 0);
          this.button2.Name = "button2";
          this.button2.Size = new System.Drawing.Size(63, 31);
          this.button2.TabIndex = 3;
          this.button2.Text = "---";
          this.button2.UseVisualStyleBackColor = true;
          this.button2.Click += new System.EventHandler(this.button2_Click);
          // 
          // TerminalMSG
          // 
          //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
          this.ClientSize = new System.Drawing.Size(769, 236);
          this.Controls.Add(this.textError);
          this.Controls.Add(this.panel1);
          this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
          this.MaximizeBox = false;
          this.MinimizeBox = false;
          this.Name = "TerminalMSG";
          this.Text = "Terminal Message";
          this.Shown += new System.EventHandler(this.TerminalMSG_Shown);
          this.panel1.ResumeLayout(false);
          this.ResumeLayout(false);
          this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textError;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label labelFont;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button2;

    }
}