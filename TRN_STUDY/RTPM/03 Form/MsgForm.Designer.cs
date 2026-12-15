namespace RTPM
{
    partial class MsgForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose( bool disposing )
        {
            if( disposing && (components != null) ) {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.uiLbl_Message = new System.Windows.Forms.Label();
            this.uiBtn_Close = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.uiLbl_Message, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.uiBtn_Close, 0, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 68.02721F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 31.97279F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(525, 160);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // uiLbl_Message
            // 
            this.uiLbl_Message.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiLbl_Message.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLbl_Message.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_Message.Location = new System.Drawing.Point(6, 6);
            this.uiLbl_Message.Margin = new System.Windows.Forms.Padding(6);
            this.uiLbl_Message.Name = "uiLbl_Message";
            this.uiLbl_Message.Size = new System.Drawing.Size(513, 96);
            this.uiLbl_Message.TabIndex = 1;
            this.uiLbl_Message.Text = "label1";
            this.uiLbl_Message.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiBtn_Close
            // 
            this.uiBtn_Close.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiBtn_Close.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Close.ForeColor = System.Drawing.Color.DarkRed;
            this.uiBtn_Close.Location = new System.Drawing.Point(6, 114);
            this.uiBtn_Close.Margin = new System.Windows.Forms.Padding(6);
            this.uiBtn_Close.Name = "uiBtn_Close";
            this.uiBtn_Close.Size = new System.Drawing.Size(513, 40);
            this.uiBtn_Close.TabIndex = 2;
            this.uiBtn_Close.Text = "CLOSE";
            this.uiBtn_Close.UseVisualStyleBackColor = true;
            this.uiBtn_Close.Click += new System.EventHandler(this.uiBtn_Close_Click);
            // 
            // UiMsgBox
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(525, 160);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Malgun Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "UiMsgBox";
            this.Text = "MsgBox";
            this.TopMost = true;
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label uiLbl_Message;
        private System.Windows.Forms.Button uiBtn_Close;
    }
}