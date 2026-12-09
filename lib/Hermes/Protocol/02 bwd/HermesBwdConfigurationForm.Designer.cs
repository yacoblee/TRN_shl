namespace HermesLib.Forms
{
    partial class HermesBwdConfigurationForm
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
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.txtMachineId = new System.Windows.Forms.TextBox();
            this.txtVersion = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.chkUseBoardForecast = new System.Windows.Forms.CheckBox();
            this.chkUseCheckAliveResponse = new System.Windows.Forms.CheckBox();
            this.chkUseSendBoardInfo = new System.Windows.Forms.CheckBox();
            this.lblLaneId = new System.Windows.Forms.Label();
            this.numLaneId = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.chkUseCommand = new System.Windows.Forms.CheckBox();
            this.chkUseQueryBoardInfo = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.numCheckAliveTimeout = new System.Windows.Forms.NumericUpDown();
            this.numPort = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.numCheckAliveInterval = new System.Windows.Forms.NumericUpDown();
            this.tableLayoutPanel1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLaneId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCheckAliveTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCheckAliveInterval)).BeginInit();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.btnOk, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnCancel, 1, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(61, 333);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(465, 50);
            this.tableLayoutPanel1.TabIndex = 1;
            // 
            // btnOk
            // 
            this.btnOk.BackColor = System.Drawing.Color.DarkGreen;
            this.btnOk.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOk.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(3, 3);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(226, 44);
            this.btnOk.TabIndex = 0;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.DarkRed;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancel.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(235, 3);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(227, 44);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "CANCEL";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.31579F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.68421F));
            this.tableLayoutPanel2.Controls.Add(this.label6, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.label7, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.txtMachineId, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.txtVersion, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.label2, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.label4, 0, 7);
            this.tableLayoutPanel2.Controls.Add(this.label8, 0, 8);
            this.tableLayoutPanel2.Controls.Add(this.chkUseBoardForecast, 1, 6);
            this.tableLayoutPanel2.Controls.Add(this.chkUseCheckAliveResponse, 1, 7);
            this.tableLayoutPanel2.Controls.Add(this.chkUseSendBoardInfo, 1, 8);
            this.tableLayoutPanel2.Controls.Add(this.lblLaneId, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.numLaneId, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.label9, 0, 10);
            this.tableLayoutPanel2.Controls.Add(this.chkUseCommand, 1, 10);
            this.tableLayoutPanel2.Controls.Add(this.chkUseQueryBoardInfo, 1, 9);
            this.tableLayoutPanel2.Controls.Add(this.label1, 0, 9);
            this.tableLayoutPanel2.Controls.Add(this.label3, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.numCheckAliveTimeout, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.numPort, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label10, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.label5, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.numCheckAliveInterval, 1, 1);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(15, 15);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 12;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(514, 311);
            this.tableLayoutPanel2.TabIndex = 2;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.SteelBlue;
            this.label6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label6.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(3, 107);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(386, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "Machine ID";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.SteelBlue;
            this.label7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label7.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.ForeColor = System.Drawing.Color.White;
            this.label7.Location = new System.Drawing.Point(3, 133);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(386, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Version";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMachineId
            // 
            this.txtMachineId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMachineId.Location = new System.Drawing.Point(395, 107);
            this.txtMachineId.Name = "txtMachineId";
            this.txtMachineId.Size = new System.Drawing.Size(116, 21);
            this.txtMachineId.TabIndex = 4;
            // 
            // txtVersion
            // 
            this.txtVersion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtVersion.Location = new System.Drawing.Point(395, 133);
            this.txtVersion.Name = "txtVersion";
            this.txtVersion.Size = new System.Drawing.Size(116, 21);
            this.txtVersion.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.SteelBlue;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(3, 159);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(386, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Use \"Board Forecast\"";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.SteelBlue;
            this.label4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label4.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(3, 185);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(386, 20);
            this.label4.TabIndex = 0;
            this.label4.Text = "Use \"Check Alive Response\"";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.SteelBlue;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(3, 211);
            this.label8.Margin = new System.Windows.Forms.Padding(3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(386, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "Use \"Send Board Info\"";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkUseBoardForecast
            // 
            this.chkUseBoardForecast.AutoSize = true;
            this.chkUseBoardForecast.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseBoardForecast.Location = new System.Drawing.Point(395, 159);
            this.chkUseBoardForecast.Name = "chkUseBoardForecast";
            this.chkUseBoardForecast.Size = new System.Drawing.Size(116, 20);
            this.chkUseBoardForecast.TabIndex = 6;
            this.chkUseBoardForecast.UseVisualStyleBackColor = true;
            // 
            // chkUseCheckAliveResponse
            // 
            this.chkUseCheckAliveResponse.AutoSize = true;
            this.chkUseCheckAliveResponse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseCheckAliveResponse.Location = new System.Drawing.Point(395, 185);
            this.chkUseCheckAliveResponse.Name = "chkUseCheckAliveResponse";
            this.chkUseCheckAliveResponse.Size = new System.Drawing.Size(116, 20);
            this.chkUseCheckAliveResponse.TabIndex = 6;
            this.chkUseCheckAliveResponse.UseVisualStyleBackColor = true;
            // 
            // chkUseSendBoardInfo
            // 
            this.chkUseSendBoardInfo.AutoSize = true;
            this.chkUseSendBoardInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseSendBoardInfo.Location = new System.Drawing.Point(395, 211);
            this.chkUseSendBoardInfo.Name = "chkUseSendBoardInfo";
            this.chkUseSendBoardInfo.Size = new System.Drawing.Size(116, 20);
            this.chkUseSendBoardInfo.TabIndex = 6;
            this.chkUseSendBoardInfo.UseVisualStyleBackColor = true;
            // 
            // lblLaneId
            // 
            this.lblLaneId.BackColor = System.Drawing.Color.SteelBlue;
            this.lblLaneId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLaneId.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblLaneId.ForeColor = System.Drawing.Color.White;
            this.lblLaneId.Location = new System.Drawing.Point(3, 81);
            this.lblLaneId.Margin = new System.Windows.Forms.Padding(3);
            this.lblLaneId.Name = "lblLaneId";
            this.lblLaneId.Size = new System.Drawing.Size(386, 20);
            this.lblLaneId.TabIndex = 0;
            this.lblLaneId.Text = "Lane ID";
            this.lblLaneId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numLaneId
            // 
            this.numLaneId.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numLaneId.Location = new System.Drawing.Point(395, 81);
            this.numLaneId.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numLaneId.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLaneId.Name = "numLaneId";
            this.numLaneId.Size = new System.Drawing.Size(116, 21);
            this.numLaneId.TabIndex = 5;
            this.numLaneId.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.SteelBlue;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.Location = new System.Drawing.Point(3, 263);
            this.label9.Margin = new System.Windows.Forms.Padding(3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(386, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Use \"Command\"";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkUseCommand
            // 
            this.chkUseCommand.AutoSize = true;
            this.chkUseCommand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseCommand.Location = new System.Drawing.Point(395, 263);
            this.chkUseCommand.Name = "chkUseCommand";
            this.chkUseCommand.Size = new System.Drawing.Size(116, 20);
            this.chkUseCommand.TabIndex = 6;
            this.chkUseCommand.UseVisualStyleBackColor = true;
            // 
            // chkUseQueryBoardInfo
            // 
            this.chkUseQueryBoardInfo.AutoSize = true;
            this.chkUseQueryBoardInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chkUseQueryBoardInfo.Location = new System.Drawing.Point(395, 237);
            this.chkUseQueryBoardInfo.Name = "chkUseQueryBoardInfo";
            this.chkUseQueryBoardInfo.Size = new System.Drawing.Size(116, 20);
            this.chkUseQueryBoardInfo.TabIndex = 6;
            this.chkUseQueryBoardInfo.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.SteelBlue;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(3, 237);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(386, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Use \"Query Board Info\"";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.SteelBlue;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(3, 55);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(386, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "Check Alive Timeout (sec)";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numCheckAliveTimeout
            // 
            this.numCheckAliveTimeout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numCheckAliveTimeout.Location = new System.Drawing.Point(395, 55);
            this.numCheckAliveTimeout.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numCheckAliveTimeout.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCheckAliveTimeout.Name = "numCheckAliveTimeout";
            this.numCheckAliveTimeout.Size = new System.Drawing.Size(116, 21);
            this.numCheckAliveTimeout.TabIndex = 3;
            this.numCheckAliveTimeout.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // numPort
            // 
            this.numPort.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numPort.Location = new System.Drawing.Point(395, 3);
            this.numPort.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numPort.Name = "numPort";
            this.numPort.Size = new System.Drawing.Size(116, 21);
            this.numPort.TabIndex = 5;
            this.numPort.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.SteelBlue;
            this.label10.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label10.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.ForeColor = System.Drawing.Color.White;
            this.label10.Location = new System.Drawing.Point(3, 3);
            this.label10.Margin = new System.Windows.Forms.Padding(3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(386, 20);
            this.label10.TabIndex = 0;
            this.label10.Text = "Port";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.SteelBlue;
            this.label5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label5.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(3, 29);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(386, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Check Alive Interval (sec)";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numCheckAliveInterval
            // 
            this.numCheckAliveInterval.Dock = System.Windows.Forms.DockStyle.Fill;
            this.numCheckAliveInterval.Location = new System.Drawing.Point(395, 29);
            this.numCheckAliveInterval.Maximum = new decimal(new int[] {
            65535,
            0,
            0,
            0});
            this.numCheckAliveInterval.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCheckAliveInterval.Name = "numCheckAliveInterval";
            this.numCheckAliveInterval.Size = new System.Drawing.Size(116, 21);
            this.numCheckAliveInterval.TabIndex = 5;
            this.numCheckAliveInterval.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // HermesBwdConfigurationForm
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(544, 401);
            this.ControlBox = false;
            this.Controls.Add(this.tableLayoutPanel2);
            this.Controls.Add(this.tableLayoutPanel1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "HermesBwdConfigurationForm";
            this.Padding = new System.Windows.Forms.Padding(15);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BackwardConfigurationForm";
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLaneId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCheckAliveTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numCheckAliveInterval)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblLaneId;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numCheckAliveTimeout;
        private System.Windows.Forms.NumericUpDown numLaneId;
        private System.Windows.Forms.TextBox txtMachineId;
        private System.Windows.Forms.TextBox txtVersion;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox chkUseBoardForecast;
        private System.Windows.Forms.CheckBox chkUseCheckAliveResponse;
        private System.Windows.Forms.CheckBox chkUseSendBoardInfo;
        private System.Windows.Forms.CheckBox chkUseCommand;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.CheckBox chkUseQueryBoardInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numCheckAliveInterval;
    }
}