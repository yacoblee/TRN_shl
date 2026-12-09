namespace DongAElectricParts.View
{
    partial class DongAElectricPartsSettingView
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
            this.ChkUseBarcode = new System.Windows.Forms.CheckBox();
            this.GrpMesSetting = new System.Windows.Forms.GroupBox();
            this.NumScanErrorCount = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.ChkUseMes = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.CmbModelName = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.NumModelStringLength = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.BtnSave = new System.Windows.Forms.Button();
            this.BtnConnect = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.CmbStopBits = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.CmbParity = new System.Windows.Forms.ComboBox();
            this.CmbDataBits = new System.Windows.Forms.ComboBox();
            this.CmbBaudRate = new System.Windows.Forms.ComboBox();
            this.CmbPortName = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.GrpMesSetting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NumScanErrorCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumModelStringLength)).BeginInit();
            this.SuspendLayout();
            // 
            // ChkUseBarcode
            // 
            this.ChkUseBarcode.Checked = true;
            this.ChkUseBarcode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkUseBarcode.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ChkUseBarcode.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkUseBarcode.Location = new System.Drawing.Point(11, 54);
            this.ChkUseBarcode.Name = "ChkUseBarcode";
            this.ChkUseBarcode.Size = new System.Drawing.Size(210, 25);
            this.ChkUseBarcode.TabIndex = 1029;
            this.ChkUseBarcode.Text = "Use Barcode";
            // 
            // GrpMesSetting
            // 
            this.GrpMesSetting.Controls.Add(this.NumScanErrorCount);
            this.GrpMesSetting.Controls.Add(this.label8);
            this.GrpMesSetting.Controls.Add(this.ChkUseMes);
            this.GrpMesSetting.Controls.Add(this.label7);
            this.GrpMesSetting.Controls.Add(this.CmbModelName);
            this.GrpMesSetting.Controls.Add(this.label6);
            this.GrpMesSetting.Controls.Add(this.NumModelStringLength);
            this.GrpMesSetting.Controls.Add(this.label5);
            this.GrpMesSetting.Controls.Add(this.BtnSave);
            this.GrpMesSetting.Controls.Add(this.BtnConnect);
            this.GrpMesSetting.Controls.Add(this.label4);
            this.GrpMesSetting.Controls.Add(this.CmbStopBits);
            this.GrpMesSetting.Controls.Add(this.label3);
            this.GrpMesSetting.Controls.Add(this.label2);
            this.GrpMesSetting.Controls.Add(this.CmbParity);
            this.GrpMesSetting.Controls.Add(this.CmbDataBits);
            this.GrpMesSetting.Controls.Add(this.CmbBaudRate);
            this.GrpMesSetting.Controls.Add(this.CmbPortName);
            this.GrpMesSetting.Controls.Add(this.ChkUseBarcode);
            this.GrpMesSetting.Controls.Add(this.label11);
            this.GrpMesSetting.Controls.Add(this.label9);
            this.GrpMesSetting.Controls.Add(this.label1);
            this.GrpMesSetting.Location = new System.Drawing.Point(12, 13);
            this.GrpMesSetting.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.GrpMesSetting.Name = "GrpMesSetting";
            this.GrpMesSetting.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.GrpMesSetting.Size = new System.Drawing.Size(313, 388);
            this.GrpMesSetting.TabIndex = 1030;
            this.GrpMesSetting.TabStop = false;
            this.GrpMesSetting.Text = "MES";
            // 
            // NumScanErrorCount
            // 
            this.NumScanErrorCount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.NumScanErrorCount.Location = new System.Drawing.Point(157, 269);
            this.NumScanErrorCount.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.NumScanErrorCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumScanErrorCount.Name = "NumScanErrorCount";
            this.NumScanErrorCount.Size = new System.Drawing.Size(145, 25);
            this.NumScanErrorCount.TabIndex = 1049;
            this.NumScanErrorCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(6, 269);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(145, 25);
            this.label8.TabIndex = 1048;
            this.label8.Text = "Scan Error Count";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ChkUseMes
            // 
            this.ChkUseMes.Checked = true;
            this.ChkUseMes.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ChkUseMes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ChkUseMes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ChkUseMes.Location = new System.Drawing.Point(11, 22);
            this.ChkUseMes.Name = "ChkUseMes";
            this.ChkUseMes.Size = new System.Drawing.Size(210, 25);
            this.ChkUseMes.TabIndex = 1046;
            this.ChkUseMes.Text = "Use MES";
            // 
            // label7
            // 
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(6, 20);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(296, 29);
            this.label7.TabIndex = 1047;
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CmbModelName
            // 
            this.CmbModelName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbModelName.FormattingEnabled = true;
            this.CmbModelName.Items.AddRange(new object[] {
            "DM152",
            "DM290"});
            this.CmbModelName.Location = new System.Drawing.Point(157, 84);
            this.CmbModelName.Name = "CmbModelName";
            this.CmbModelName.Size = new System.Drawing.Size(145, 25);
            this.CmbModelName.TabIndex = 1045;
            this.CmbModelName.Text = "DM152";
            this.CmbModelName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CognexView_KeyDown);
            // 
            // label6
            // 
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 84);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(145, 25);
            this.label6.TabIndex = 1044;
            this.label6.Text = "Scanner Model";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // NumModelStringLength
            // 
            this.NumModelStringLength.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.NumModelStringLength.Location = new System.Drawing.Point(157, 300);
            this.NumModelStringLength.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.NumModelStringLength.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NumModelStringLength.Name = "NumModelStringLength";
            this.NumModelStringLength.Size = new System.Drawing.Size(145, 25);
            this.NumModelStringLength.TabIndex = 1043;
            this.NumModelStringLength.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(6, 300);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(145, 25);
            this.label5.TabIndex = 1042;
            this.label5.Text = "Model String Length";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // BtnSave
            // 
            this.BtnSave.BackColor = System.Drawing.Color.White;
            this.BtnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnSave.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnSave.Location = new System.Drawing.Point(6, 331);
            this.BtnSave.Name = "BtnSave";
            this.BtnSave.Size = new System.Drawing.Size(145, 50);
            this.BtnSave.TabIndex = 1040;
            this.BtnSave.Text = "Save";
            this.BtnSave.UseVisualStyleBackColor = false;
            this.BtnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // BtnConnect
            // 
            this.BtnConnect.BackColor = System.Drawing.Color.White;
            this.BtnConnect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.BtnConnect.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnConnect.Location = new System.Drawing.Point(157, 331);
            this.BtnConnect.Name = "BtnConnect";
            this.BtnConnect.Size = new System.Drawing.Size(145, 50);
            this.BtnConnect.TabIndex = 1039;
            this.BtnConnect.Text = "Connect";
            this.BtnConnect.UseVisualStyleBackColor = false;
            this.BtnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            // 
            // label4
            // 
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(6, 238);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(145, 25);
            this.label4.TabIndex = 1038;
            this.label4.Text = "StopBits";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CmbStopBits
            // 
            this.CmbStopBits.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbStopBits.FormattingEnabled = true;
            this.CmbStopBits.Items.AddRange(new object[] {
            "1",
            "2"});
            this.CmbStopBits.Location = new System.Drawing.Point(157, 238);
            this.CmbStopBits.Name = "CmbStopBits";
            this.CmbStopBits.Size = new System.Drawing.Size(145, 25);
            this.CmbStopBits.TabIndex = 1037;
            this.CmbStopBits.Text = "1";
            this.CmbStopBits.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CognexView_KeyDown);
            // 
            // label3
            // 
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(6, 207);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(145, 25);
            this.label3.TabIndex = 1036;
            this.label3.Text = "Parity";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(6, 176);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(145, 25);
            this.label2.TabIndex = 1035;
            this.label2.Text = "DataBits";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CmbParity
            // 
            this.CmbParity.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbParity.FormattingEnabled = true;
            this.CmbParity.Items.AddRange(new object[] {
            "None",
            "Even",
            "Odd",
            "Mark",
            "Space"});
            this.CmbParity.Location = new System.Drawing.Point(157, 207);
            this.CmbParity.Name = "CmbParity";
            this.CmbParity.Size = new System.Drawing.Size(145, 25);
            this.CmbParity.TabIndex = 1034;
            this.CmbParity.Text = "None";
            this.CmbParity.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CognexView_KeyDown);
            // 
            // CmbDataBits
            // 
            this.CmbDataBits.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbDataBits.FormattingEnabled = true;
            this.CmbDataBits.Items.AddRange(new object[] {
            "7",
            "8"});
            this.CmbDataBits.Location = new System.Drawing.Point(157, 176);
            this.CmbDataBits.Name = "CmbDataBits";
            this.CmbDataBits.Size = new System.Drawing.Size(145, 25);
            this.CmbDataBits.TabIndex = 1033;
            this.CmbDataBits.Text = "8";
            this.CmbDataBits.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CognexView_KeyDown);
            // 
            // CmbBaudRate
            // 
            this.CmbBaudRate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbBaudRate.FormattingEnabled = true;
            this.CmbBaudRate.Items.AddRange(new object[] {
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.CmbBaudRate.Location = new System.Drawing.Point(157, 145);
            this.CmbBaudRate.Name = "CmbBaudRate";
            this.CmbBaudRate.Size = new System.Drawing.Size(145, 25);
            this.CmbBaudRate.TabIndex = 1032;
            this.CmbBaudRate.Text = "9600";
            this.CmbBaudRate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CognexView_KeyDown);
            // 
            // CmbPortName
            // 
            this.CmbPortName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CmbPortName.FormattingEnabled = true;
            this.CmbPortName.Location = new System.Drawing.Point(157, 114);
            this.CmbPortName.Name = "CmbPortName";
            this.CmbPortName.Size = new System.Drawing.Size(145, 25);
            this.CmbPortName.TabIndex = 1031;
            this.CmbPortName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CognexView_KeyDown);
            // 
            // label11
            // 
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(6, 114);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(145, 25);
            this.label11.TabIndex = 2;
            this.label11.Text = "PortName";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label9
            // 
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(6, 145);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(145, 25);
            this.label9.TabIndex = 7;
            this.label9.Text = "BaudRate";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(6, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 29);
            this.label1.TabIndex = 1030;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // DongAElectricPartsSettingView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(337, 412);
            this.Controls.Add(this.GrpMesSetting);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.Name = "DongAElectricPartsSettingView";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MES Settings";
            this.Load += new System.EventHandler(this.DongAElectricPartsCognexView_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CognexView_KeyDown);
            this.GrpMesSetting.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.NumScanErrorCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NumModelStringLength)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.CheckBox ChkUseBarcode;
        private System.Windows.Forms.GroupBox GrpMesSetting;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CmbPortName;
        private System.Windows.Forms.ComboBox CmbBaudRate;
        private System.Windows.Forms.ComboBox CmbParity;
        private System.Windows.Forms.ComboBox CmbDataBits;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox CmbStopBits;
        private System.Windows.Forms.Button BtnSave;
        private System.Windows.Forms.Button BtnConnect;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown NumModelStringLength;
        private System.Windows.Forms.ComboBox CmbModelName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox ChkUseMes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown NumScanErrorCount;
        private System.Windows.Forms.Label label8;
    }
}