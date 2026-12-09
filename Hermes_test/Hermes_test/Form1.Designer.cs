namespace Hermes_test
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.bwdlog = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.fwdlog = new System.Windows.Forms.TextBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.meslog = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.bwdIP = new System.Windows.Forms.TextBox();
            this.bwdport = new System.Windows.Forms.TextBox();
            this.fwdport = new System.Windows.Forms.TextBox();
            this.mesport = new System.Windows.Forms.TextBox();
            this.bwdstatus = new System.Windows.Forms.Label();
            this.fwdstatus = new System.Windows.Forms.Label();
            this.messtatus = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(20, 278);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 284);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.bwdlog);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(792, 258);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "BWD";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // bwdlog
            // 
            this.bwdlog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bwdlog.Location = new System.Drawing.Point(3, 3);
            this.bwdlog.Multiline = true;
            this.bwdlog.Name = "bwdlog";
            this.bwdlog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.bwdlog.Size = new System.Drawing.Size(786, 252);
            this.bwdlog.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.fwdlog);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(792, 258);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "FWD";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // fwdlog
            // 
            this.fwdlog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fwdlog.Location = new System.Drawing.Point(3, 3);
            this.fwdlog.Multiline = true;
            this.fwdlog.Name = "fwdlog";
            this.fwdlog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.fwdlog.Size = new System.Drawing.Size(786, 252);
            this.fwdlog.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.meslog);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(792, 258);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "MES";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // meslog
            // 
            this.meslog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.meslog.Location = new System.Drawing.Point(0, 0);
            this.meslog.Multiline = true;
            this.meslog.Name = "meslog";
            this.meslog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.meslog.Size = new System.Drawing.Size(792, 258);
            this.meslog.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "IP Address";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 40);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 12);
            this.label2.TabIndex = 0;
            this.label2.Text = "Port";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 12);
            this.label3.TabIndex = 0;
            this.label3.Text = "Status";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 19);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 12);
            this.label4.TabIndex = 0;
            this.label4.Text = "Listening Port";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 40);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 12);
            this.label5.TabIndex = 0;
            this.label5.Text = "Status";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 88);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 12);
            this.label6.TabIndex = 0;
            this.label6.Text = "Client IP";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 18);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 12);
            this.label7.TabIndex = 0;
            this.label7.Text = "Listening Port";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(13, 39);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 12);
            this.label8.TabIndex = 0;
            this.label8.Text = "Status";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(13, 87);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 12);
            this.label9.TabIndex = 0;
            this.label9.Text = "Client IP";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(165, 87);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(76, 35);
            this.button1.TabIndex = 1;
            this.button1.Text = "Connect";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(166, 88);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(76, 35);
            this.button2.TabIndex = 1;
            this.button2.Text = "Connect";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(167, 88);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(76, 35);
            this.button3.TabIndex = 1;
            this.button3.Text = "Connect";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // bwdIP
            // 
            this.bwdIP.Location = new System.Drawing.Point(86, 16);
            this.bwdIP.Name = "bwdIP";
            this.bwdIP.Size = new System.Drawing.Size(118, 21);
            this.bwdIP.TabIndex = 2;
            // 
            // bwdport
            // 
            this.bwdport.Location = new System.Drawing.Point(86, 43);
            this.bwdport.Name = "bwdport";
            this.bwdport.Size = new System.Drawing.Size(74, 21);
            this.bwdport.TabIndex = 2;
            // 
            // fwdport
            // 
            this.fwdport.Location = new System.Drawing.Point(101, 19);
            this.fwdport.Name = "fwdport";
            this.fwdport.Size = new System.Drawing.Size(74, 21);
            this.fwdport.TabIndex = 2;
            // 
            // mesport
            // 
            this.mesport.Location = new System.Drawing.Point(101, 18);
            this.mesport.Name = "mesport";
            this.mesport.Size = new System.Drawing.Size(74, 21);
            this.mesport.TabIndex = 2;
            // 
            // bwdstatus
            // 
            this.bwdstatus.AutoSize = true;
            this.bwdstatus.BackColor = System.Drawing.Color.Yellow;
            this.bwdstatus.Location = new System.Drawing.Point(84, 88);
            this.bwdstatus.Name = "bwdstatus";
            this.bwdstatus.Size = new System.Drawing.Size(68, 12);
            this.bwdstatus.TabIndex = 3;
            this.bwdstatus.Text = "Disconnect";
            // 
            // fwdstatus
            // 
            this.fwdstatus.AutoSize = true;
            this.fwdstatus.BackColor = System.Drawing.Color.Yellow;
            this.fwdstatus.Location = new System.Drawing.Point(99, 46);
            this.fwdstatus.Name = "fwdstatus";
            this.fwdstatus.Size = new System.Drawing.Size(68, 12);
            this.fwdstatus.TabIndex = 3;
            this.fwdstatus.Text = "Disconnect";
            // 
            // messtatus
            // 
            this.messtatus.AutoSize = true;
            this.messtatus.BackColor = System.Drawing.Color.Yellow;
            this.messtatus.Location = new System.Drawing.Point(99, 46);
            this.messtatus.Name = "messtatus";
            this.messtatus.Size = new System.Drawing.Size(68, 12);
            this.messtatus.TabIndex = 3;
            this.messtatus.Text = "Disconnect";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.bwdstatus);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.bwdport);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.bwdIP);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Location = new System.Drawing.Point(12, 29);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(247, 128);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "BWD Client(Upstream)";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.fwdstatus);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.fwdport);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Location = new System.Drawing.Point(265, 29);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(247, 128);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "FWD Server(Downstream)";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.messtatus);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.mesport);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Location = new System.Drawing.Point(518, 29);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(247, 128);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "MES Server(vertical)";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(854, 608);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label bwdstatus;
        private System.Windows.Forms.TextBox bwdport;
        private System.Windows.Forms.TextBox bwdIP;
        private System.Windows.Forms.Label fwdstatus;
        private System.Windows.Forms.TextBox fwdport;
        private System.Windows.Forms.Label messtatus;
        private System.Windows.Forms.TextBox mesport;
        private System.Windows.Forms.TextBox bwdlog;
        private System.Windows.Forms.TextBox fwdlog;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TextBox meslog;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}

