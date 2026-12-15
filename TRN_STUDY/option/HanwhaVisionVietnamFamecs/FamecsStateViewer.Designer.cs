namespace FamecsAutoCvwChange
{
    partial class FamecsStateViewer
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
            this.lblIp = new TsmReference.TState();
            this.lblPort = new TsmReference.TState();
            this.lblReq = new TsmReference.TState();
            this.lblAck = new TsmReference.TState();
            this.lblCvw = new TsmReference.TState();
            this.lblComm = new TsmReference.TState();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.lblIp, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblPort, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblReq, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.lblAck, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.lblCvw, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.lblComm, 0, 2);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(5, 5);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 6;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(290, 201);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // lblIp
            // 
            this.lblIp.AutoSize = true;
            this.lblIp.BackColor = System.Drawing.Color.Goldenrod;
            this.lblIp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblIp.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblIp.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblIp.ForeColor = System.Drawing.Color.White;
            this.lblIp.Location = new System.Drawing.Point(3, 3);
            this.lblIp.Margin = new System.Windows.Forms.Padding(3);
            this.lblIp.Name = "lblIp";
            this.lblIp.Size = new System.Drawing.Size(284, 27);
            this.lblIp.TabIndex = 0;
            this.lblIp.Text = "192.1.1.70";
            this.lblIp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIp.ToolTipDescription = "IP Address";
            this.lblIp.ToolTipTitle = "Title";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.BackColor = System.Drawing.Color.Goldenrod;
            this.lblPort.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPort.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblPort.ForeColor = System.Drawing.Color.White;
            this.lblPort.Location = new System.Drawing.Point(3, 36);
            this.lblPort.Margin = new System.Windows.Forms.Padding(3);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(284, 27);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "60003";
            this.lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPort.ToolTipDescription = "Port Number";
            this.lblPort.ToolTipTitle = "Title";
            // 
            // lblReq
            // 
            this.lblReq.AutoSize = true;
            this.lblReq.BackColor = System.Drawing.Color.DarkRed;
            this.lblReq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblReq.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblReq.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblReq.ForeColor = System.Drawing.Color.White;
            this.lblReq.Location = new System.Drawing.Point(3, 135);
            this.lblReq.Margin = new System.Windows.Forms.Padding(3);
            this.lblReq.Name = "lblReq";
            this.lblReq.Size = new System.Drawing.Size(284, 27);
            this.lblReq.TabIndex = 0;
            this.lblReq.Text = "R702 [REQ]";
            this.lblReq.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblReq.ToolTipDescription = "Conveyor Width Change Requested";
            this.lblReq.ToolTipTitle = "Title";
            // 
            // lblAck
            // 
            this.lblAck.AutoSize = true;
            this.lblAck.BackColor = System.Drawing.Color.DarkRed;
            this.lblAck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblAck.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAck.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblAck.ForeColor = System.Drawing.Color.White;
            this.lblAck.Location = new System.Drawing.Point(3, 168);
            this.lblAck.Margin = new System.Windows.Forms.Padding(3);
            this.lblAck.Name = "lblAck";
            this.lblAck.Size = new System.Drawing.Size(284, 30);
            this.lblAck.TabIndex = 0;
            this.lblAck.Text = "R703 [ACK]";
            this.lblAck.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAck.ToolTipDescription = "Conveyor Width Change ACK";
            this.lblAck.ToolTipTitle = "Title";
            // 
            // lblCvw
            // 
            this.lblCvw.AutoSize = true;
            this.lblCvw.BackColor = System.Drawing.Color.YellowGreen;
            this.lblCvw.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblCvw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCvw.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblCvw.ForeColor = System.Drawing.Color.White;
            this.lblCvw.Location = new System.Drawing.Point(3, 102);
            this.lblCvw.Margin = new System.Windows.Forms.Padding(3);
            this.lblCvw.Name = "lblCvw";
            this.lblCvw.Size = new System.Drawing.Size(284, 27);
            this.lblCvw.TabIndex = 0;
            this.lblCvw.Text = "100.0 [mm]";
            this.lblCvw.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCvw.ToolTipDescription = "Current Conveyor Width";
            this.lblCvw.ToolTipTitle = "Title";
            // 
            // lblComm
            // 
            this.lblComm.AutoSize = true;
            this.lblComm.BackColor = System.Drawing.Color.DarkRed;
            this.lblComm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblComm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblComm.Font = new System.Drawing.Font("맑은 고딕", 12F, System.Drawing.FontStyle.Bold);
            this.lblComm.ForeColor = System.Drawing.Color.White;
            this.lblComm.Location = new System.Drawing.Point(3, 69);
            this.lblComm.Margin = new System.Windows.Forms.Padding(3);
            this.lblComm.Name = "lblComm";
            this.lblComm.Size = new System.Drawing.Size(284, 27);
            this.lblComm.TabIndex = 0;
            this.lblComm.Text = "OFF";
            this.lblComm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblComm.ToolTipDescription = "Communication State";
            this.lblComm.ToolTipTitle = "Title";
            // 
            // FamecsStateViewer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(300, 211);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FamecsStateViewer";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "FAMECS CVW CHANGE INFO";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private TsmReference.TState lblIp;
        private TsmReference.TState lblPort;
        private TsmReference.TState lblComm;
        private TsmReference.TState lblCvw;
        private TsmReference.TState lblReq;
        private TsmReference.TState lblAck;
    }
}