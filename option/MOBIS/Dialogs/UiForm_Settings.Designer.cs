namespace MOBIS.UI
{
    partial class UiForm_Settings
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
            if (disposing && ( components != null )) {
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
            this.uiGrp_Network = new System.Windows.Forms.GroupBox();
            this.uiRdo_PassiveSocket = new System.Windows.Forms.RadioButton();
            this.uiRdo_ActiveSocket = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiTxt_T3 = new System.Windows.Forms.TextBox();
            this.uiTxt_IPAddress = new System.Windows.Forms.TextBox();
            this.uiTxt_Port = new System.Windows.Forms.TextBox();
            this.uiGrp_Message = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.uiTxt_OperID = new System.Windows.Forms.TextBox();
            this.uiTxt_LineID = new System.Windows.Forms.TextBox();
            this.uiTxt_FacID = new System.Windows.Forms.TextBox();
            this.uiTxt_MsgID = new System.Windows.Forms.TextBox();
            this.uiGrp_Equipment = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.uiRdo_DualLane = new System.Windows.Forms.RadioButton();
            this.uiTxt_RearID = new System.Windows.Forms.TextBox();
            this.uiTxt_FrontID = new System.Windows.Forms.TextBox();
            this.uiRdo_SingleLane = new System.Windows.Forms.RadioButton();
            this.uiBtn_Cancel = new System.Windows.Forms.Button();
            this.uiBtn_Apply = new System.Windows.Forms.Button();
            this.uiGrp_ScannerSerial = new System.Windows.Forms.GroupBox();
            this.uiCbx_BaudRate = new System.Windows.Forms.ComboBox();
            this.uiCbx_PortName = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.uiChk_UseMES = new System.Windows.Forms.CheckBox();
            this.uiChk_UseEthernet = new System.Windows.Forms.CheckBox();
            this.uiGrp_ScannerEthernet = new System.Windows.Forms.GroupBox();
            this.uiTxt_ScannerPort = new System.Windows.Forms.TextBox();
            this.uiTxt_ScannerIPAddress = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.uiGrp_Network.SuspendLayout();
            this.uiGrp_Message.SuspendLayout();
            this.uiGrp_Equipment.SuspendLayout();
            this.uiGrp_ScannerSerial.SuspendLayout();
            this.uiGrp_ScannerEthernet.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiGrp_Network
            // 
            this.uiGrp_Network.Controls.Add(this.uiRdo_PassiveSocket);
            this.uiGrp_Network.Controls.Add(this.uiRdo_ActiveSocket);
            this.uiGrp_Network.Controls.Add(this.label4);
            this.uiGrp_Network.Controls.Add(this.label2);
            this.uiGrp_Network.Controls.Add(this.label3);
            this.uiGrp_Network.Controls.Add(this.label1);
            this.uiGrp_Network.Controls.Add(this.uiTxt_T3);
            this.uiGrp_Network.Controls.Add(this.uiTxt_IPAddress);
            this.uiGrp_Network.Controls.Add(this.uiTxt_Port);
            this.uiGrp_Network.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_Network.Location = new System.Drawing.Point(11, 219);
            this.uiGrp_Network.Name = "uiGrp_Network";
            this.uiGrp_Network.Size = new System.Drawing.Size(345, 147);
            this.uiGrp_Network.TabIndex = 0;
            this.uiGrp_Network.TabStop = false;
            this.uiGrp_Network.Text = "NETWORK";
            // 
            // uiRdo_PassiveSocket
            // 
            this.uiRdo_PassiveSocket.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_PassiveSocket.Location = new System.Drawing.Point(245, 22);
            this.uiRdo_PassiveSocket.Name = "uiRdo_PassiveSocket";
            this.uiRdo_PassiveSocket.Size = new System.Drawing.Size(78, 21);
            this.uiRdo_PassiveSocket.TabIndex = 3;
            this.uiRdo_PassiveSocket.Text = "Passive";
            this.uiRdo_PassiveSocket.UseVisualStyleBackColor = true;
            this.uiRdo_PassiveSocket.CheckedChanged += new System.EventHandler(this.uiRdo_PassiveSocket_CheckedChanged);
            // 
            // uiRdo_ActiveSocket
            // 
            this.uiRdo_ActiveSocket.Checked = true;
            this.uiRdo_ActiveSocket.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_ActiveSocket.Location = new System.Drawing.Point(160, 22);
            this.uiRdo_ActiveSocket.Name = "uiRdo_ActiveSocket";
            this.uiRdo_ActiveSocket.Size = new System.Drawing.Size(78, 21);
            this.uiRdo_ActiveSocket.TabIndex = 3;
            this.uiRdo_ActiveSocket.TabStop = true;
            this.uiRdo_ActiveSocket.Text = "Active";
            this.uiRdo_ActiveSocket.UseVisualStyleBackColor = true;
            this.uiRdo_ActiveSocket.CheckedChanged += new System.EventHandler(this.uiRdo_ActiveSocket_CheckedChanged);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label4.Location = new System.Drawing.Point(18, 24);
            this.label4.Margin = new System.Windows.Forms.Padding(3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 21);
            this.label4.TabIndex = 2;
            this.label4.Text = "Network Type";
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(18, 54);
            this.label2.Margin = new System.Windows.Forms.Padding(3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 21);
            this.label2.TabIndex = 2;
            this.label2.Text = "IP Address";
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.Location = new System.Drawing.Point(18, 115);
            this.label3.Margin = new System.Windows.Forms.Padding(3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(136, 21);
            this.label3.TabIndex = 2;
            this.label3.Text = "T3 Timeout (s)";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(18, 84);
            this.label1.Margin = new System.Windows.Forms.Padding(3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 21);
            this.label1.TabIndex = 2;
            this.label1.Text = "Port";
            // 
            // uiTxt_T3
            // 
            this.uiTxt_T3.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_T3.Location = new System.Drawing.Point(160, 112);
            this.uiTxt_T3.Name = "uiTxt_T3";
            this.uiTxt_T3.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_T3.TabIndex = 1;
            // 
            // uiTxt_IPAddress
            // 
            this.uiTxt_IPAddress.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_IPAddress.Location = new System.Drawing.Point(160, 51);
            this.uiTxt_IPAddress.Name = "uiTxt_IPAddress";
            this.uiTxt_IPAddress.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_IPAddress.TabIndex = 1;
            // 
            // uiTxt_Port
            // 
            this.uiTxt_Port.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_Port.Location = new System.Drawing.Point(160, 81);
            this.uiTxt_Port.Name = "uiTxt_Port";
            this.uiTxt_Port.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_Port.TabIndex = 1;
            // 
            // uiGrp_Message
            // 
            this.uiGrp_Message.Controls.Add(this.label8);
            this.uiGrp_Message.Controls.Add(this.label7);
            this.uiGrp_Message.Controls.Add(this.label6);
            this.uiGrp_Message.Controls.Add(this.label5);
            this.uiGrp_Message.Controls.Add(this.uiTxt_OperID);
            this.uiGrp_Message.Controls.Add(this.uiTxt_LineID);
            this.uiGrp_Message.Controls.Add(this.uiTxt_FacID);
            this.uiGrp_Message.Controls.Add(this.uiTxt_MsgID);
            this.uiGrp_Message.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_Message.Location = new System.Drawing.Point(11, 372);
            this.uiGrp_Message.Name = "uiGrp_Message";
            this.uiGrp_Message.Size = new System.Drawing.Size(345, 142);
            this.uiGrp_Message.TabIndex = 1;
            this.uiGrp_Message.TabStop = false;
            this.uiGrp_Message.Text = "MESSAGE";
            // 
            // label8
            // 
            this.label8.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label8.Location = new System.Drawing.Point(18, 105);
            this.label8.Margin = new System.Windows.Forms.Padding(3);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(136, 21);
            this.label8.TabIndex = 2;
            this.label8.Text = "Oper ID";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label7.Location = new System.Drawing.Point(18, 78);
            this.label7.Margin = new System.Windows.Forms.Padding(3);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(136, 21);
            this.label7.TabIndex = 2;
            this.label7.Text = "Line ID";
            // 
            // label6
            // 
            this.label6.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(18, 51);
            this.label6.Margin = new System.Windows.Forms.Padding(3);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 21);
            this.label6.TabIndex = 2;
            this.label6.Text = "Factory ID";
            // 
            // label5
            // 
            this.label5.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label5.Location = new System.Drawing.Point(18, 21);
            this.label5.Margin = new System.Windows.Forms.Padding(3);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 25);
            this.label5.TabIndex = 2;
            this.label5.Text = "Message ID";
            // 
            // uiTxt_OperID
            // 
            this.uiTxt_OperID.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_OperID.Location = new System.Drawing.Point(160, 102);
            this.uiTxt_OperID.Name = "uiTxt_OperID";
            this.uiTxt_OperID.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_OperID.TabIndex = 1;
            // 
            // uiTxt_LineID
            // 
            this.uiTxt_LineID.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_LineID.Location = new System.Drawing.Point(160, 75);
            this.uiTxt_LineID.Name = "uiTxt_LineID";
            this.uiTxt_LineID.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_LineID.TabIndex = 1;
            // 
            // uiTxt_FacID
            // 
            this.uiTxt_FacID.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_FacID.Location = new System.Drawing.Point(160, 48);
            this.uiTxt_FacID.Name = "uiTxt_FacID";
            this.uiTxt_FacID.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_FacID.TabIndex = 1;
            // 
            // uiTxt_MsgID
            // 
            this.uiTxt_MsgID.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_MsgID.Location = new System.Drawing.Point(160, 18);
            this.uiTxt_MsgID.Name = "uiTxt_MsgID";
            this.uiTxt_MsgID.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_MsgID.TabIndex = 1;
            // 
            // uiGrp_Equipment
            // 
            this.uiGrp_Equipment.Controls.Add(this.label11);
            this.uiGrp_Equipment.Controls.Add(this.label10);
            this.uiGrp_Equipment.Controls.Add(this.label9);
            this.uiGrp_Equipment.Controls.Add(this.uiRdo_DualLane);
            this.uiGrp_Equipment.Controls.Add(this.uiTxt_RearID);
            this.uiGrp_Equipment.Controls.Add(this.uiTxt_FrontID);
            this.uiGrp_Equipment.Controls.Add(this.uiRdo_SingleLane);
            this.uiGrp_Equipment.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_Equipment.Location = new System.Drawing.Point(11, 520);
            this.uiGrp_Equipment.Name = "uiGrp_Equipment";
            this.uiGrp_Equipment.Size = new System.Drawing.Size(345, 110);
            this.uiGrp_Equipment.TabIndex = 1;
            this.uiGrp_Equipment.TabStop = false;
            this.uiGrp_Equipment.Text = "EQUIPMENT";
            // 
            // label11
            // 
            this.label11.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label11.Location = new System.Drawing.Point(19, 78);
            this.label11.Margin = new System.Windows.Forms.Padding(3);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(136, 21);
            this.label11.TabIndex = 2;
            this.label11.Text = "Rear ID";
            // 
            // label10
            // 
            this.label10.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label10.Location = new System.Drawing.Point(19, 51);
            this.label10.Margin = new System.Windows.Forms.Padding(3);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(136, 21);
            this.label10.TabIndex = 2;
            this.label10.Text = "Front ID";
            // 
            // label9
            // 
            this.label9.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label9.Location = new System.Drawing.Point(19, 24);
            this.label9.Margin = new System.Windows.Forms.Padding(3);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(136, 21);
            this.label9.TabIndex = 2;
            this.label9.Text = "Lane Type";
            // 
            // uiRdo_DualLane
            // 
            this.uiRdo_DualLane.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_DualLane.Location = new System.Drawing.Point(245, 22);
            this.uiRdo_DualLane.Name = "uiRdo_DualLane";
            this.uiRdo_DualLane.Size = new System.Drawing.Size(78, 21);
            this.uiRdo_DualLane.TabIndex = 3;
            this.uiRdo_DualLane.Text = "Dual";
            this.uiRdo_DualLane.UseVisualStyleBackColor = true;
            this.uiRdo_DualLane.CheckedChanged += new System.EventHandler(this.uiRdo_DualLane_CheckedChanged);
            // 
            // uiTxt_RearID
            // 
            this.uiTxt_RearID.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_RearID.Location = new System.Drawing.Point(161, 75);
            this.uiTxt_RearID.Name = "uiTxt_RearID";
            this.uiTxt_RearID.Size = new System.Drawing.Size(162, 25);
            this.uiTxt_RearID.TabIndex = 1;
            // 
            // uiTxt_FrontID
            // 
            this.uiTxt_FrontID.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_FrontID.Location = new System.Drawing.Point(161, 48);
            this.uiTxt_FrontID.Name = "uiTxt_FrontID";
            this.uiTxt_FrontID.Size = new System.Drawing.Size(162, 25);
            this.uiTxt_FrontID.TabIndex = 1;
            // 
            // uiRdo_SingleLane
            // 
            this.uiRdo_SingleLane.Checked = true;
            this.uiRdo_SingleLane.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiRdo_SingleLane.Location = new System.Drawing.Point(161, 22);
            this.uiRdo_SingleLane.Name = "uiRdo_SingleLane";
            this.uiRdo_SingleLane.Size = new System.Drawing.Size(78, 21);
            this.uiRdo_SingleLane.TabIndex = 3;
            this.uiRdo_SingleLane.TabStop = true;
            this.uiRdo_SingleLane.Text = "Single";
            this.uiRdo_SingleLane.UseVisualStyleBackColor = true;
            this.uiRdo_SingleLane.CheckedChanged += new System.EventHandler(this.uiRdo_SingleLane_CheckedChanged);
            // 
            // uiBtn_Cancel
            // 
            this.uiBtn_Cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.uiBtn_Cancel.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Cancel.ForeColor = System.Drawing.Color.Red;
            this.uiBtn_Cancel.Location = new System.Drawing.Point(280, 637);
            this.uiBtn_Cancel.Name = "uiBtn_Cancel";
            this.uiBtn_Cancel.Size = new System.Drawing.Size(75, 23);
            this.uiBtn_Cancel.TabIndex = 2;
            this.uiBtn_Cancel.Text = "CANCEL";
            this.uiBtn_Cancel.UseVisualStyleBackColor = true;
            // 
            // uiBtn_Apply
            // 
            this.uiBtn_Apply.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiBtn_Apply.ForeColor = System.Drawing.Color.Green;
            this.uiBtn_Apply.Location = new System.Drawing.Point(199, 637);
            this.uiBtn_Apply.Name = "uiBtn_Apply";
            this.uiBtn_Apply.Size = new System.Drawing.Size(75, 23);
            this.uiBtn_Apply.TabIndex = 2;
            this.uiBtn_Apply.Text = "APPLY";
            this.uiBtn_Apply.UseVisualStyleBackColor = true;
            this.uiBtn_Apply.Click += new System.EventHandler(this.uiBtn_Apply_Click);
            // 
            // uiGrp_ScannerSerial
            // 
            this.uiGrp_ScannerSerial.Controls.Add(this.uiCbx_BaudRate);
            this.uiGrp_ScannerSerial.Controls.Add(this.uiCbx_PortName);
            this.uiGrp_ScannerSerial.Controls.Add(this.label13);
            this.uiGrp_ScannerSerial.Controls.Add(this.label15);
            this.uiGrp_ScannerSerial.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_ScannerSerial.Location = new System.Drawing.Point(12, 37);
            this.uiGrp_ScannerSerial.Name = "uiGrp_ScannerSerial";
            this.uiGrp_ScannerSerial.Size = new System.Drawing.Size(345, 85);
            this.uiGrp_ScannerSerial.TabIndex = 0;
            this.uiGrp_ScannerSerial.TabStop = false;
            this.uiGrp_ScannerSerial.Text = "BARCODE RS232C";
            // 
            // uiCbx_BaudRate
            // 
            this.uiCbx_BaudRate.FormattingEnabled = true;
            this.uiCbx_BaudRate.Items.AddRange(new object[] {
            "1200",
            "2400",
            "4800",
            "9600",
            "19200",
            "38400",
            "57600",
            "115200"});
            this.uiCbx_BaudRate.Location = new System.Drawing.Point(160, 52);
            this.uiCbx_BaudRate.Name = "uiCbx_BaudRate";
            this.uiCbx_BaudRate.Size = new System.Drawing.Size(163, 25);
            this.uiCbx_BaudRate.TabIndex = 4;
            // 
            // uiCbx_PortName
            // 
            this.uiCbx_PortName.FormattingEnabled = true;
            this.uiCbx_PortName.Location = new System.Drawing.Point(160, 22);
            this.uiCbx_PortName.Name = "uiCbx_PortName";
            this.uiCbx_PortName.Size = new System.Drawing.Size(163, 25);
            this.uiCbx_PortName.TabIndex = 3;
            // 
            // label13
            // 
            this.label13.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label13.Location = new System.Drawing.Point(18, 24);
            this.label13.Margin = new System.Windows.Forms.Padding(3);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(136, 21);
            this.label13.TabIndex = 2;
            this.label13.Text = "Port Name";
            // 
            // label15
            // 
            this.label15.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label15.Location = new System.Drawing.Point(18, 54);
            this.label15.Margin = new System.Windows.Forms.Padding(3);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(136, 21);
            this.label15.TabIndex = 2;
            this.label15.Text = "Baud Rate";
            // 
            // uiChk_UseMES
            // 
            this.uiChk_UseMES.AutoSize = true;
            this.uiChk_UseMES.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiChk_UseMES.Location = new System.Drawing.Point(12, 12);
            this.uiChk_UseMES.Name = "uiChk_UseMES";
            this.uiChk_UseMES.Size = new System.Drawing.Size(77, 19);
            this.uiChk_UseMES.TabIndex = 3;
            this.uiChk_UseMES.Text = "Use MES";
            this.uiChk_UseMES.UseVisualStyleBackColor = true;
            this.uiChk_UseMES.CheckedChanged += new System.EventHandler(this.uiChk_UseMES_CheckedChanged);
            // 
            // uiChk_UseEthernet
            // 
            this.uiChk_UseEthernet.AutoSize = true;
            this.uiChk_UseEthernet.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiChk_UseEthernet.Location = new System.Drawing.Point(255, 12);
            this.uiChk_UseEthernet.Name = "uiChk_UseEthernet";
            this.uiChk_UseEthernet.Size = new System.Drawing.Size(101, 19);
            this.uiChk_UseEthernet.TabIndex = 4;
            this.uiChk_UseEthernet.Text = "Use Ethernet";
            this.uiChk_UseEthernet.UseVisualStyleBackColor = true;
            this.uiChk_UseEthernet.CheckedChanged += new System.EventHandler(this.uiChk_UseEthernet_CheckedChanged);
            // 
            // uiGrp_ScannerEthernet
            // 
            this.uiGrp_ScannerEthernet.Controls.Add(this.uiTxt_ScannerPort);
            this.uiGrp_ScannerEthernet.Controls.Add(this.uiTxt_ScannerIPAddress);
            this.uiGrp_ScannerEthernet.Controls.Add(this.label12);
            this.uiGrp_ScannerEthernet.Controls.Add(this.label14);
            this.uiGrp_ScannerEthernet.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiGrp_ScannerEthernet.Location = new System.Drawing.Point(12, 128);
            this.uiGrp_ScannerEthernet.Name = "uiGrp_ScannerEthernet";
            this.uiGrp_ScannerEthernet.Size = new System.Drawing.Size(345, 85);
            this.uiGrp_ScannerEthernet.TabIndex = 5;
            this.uiGrp_ScannerEthernet.TabStop = false;
            this.uiGrp_ScannerEthernet.Text = "BARCODE Ethernet";
            // 
            // uiTxt_ScannerPort
            // 
            this.uiTxt_ScannerPort.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_ScannerPort.Location = new System.Drawing.Point(159, 52);
            this.uiTxt_ScannerPort.Name = "uiTxt_ScannerPort";
            this.uiTxt_ScannerPort.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_ScannerPort.TabIndex = 5;
            // 
            // uiTxt_ScannerIPAddress
            // 
            this.uiTxt_ScannerIPAddress.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_ScannerIPAddress.Location = new System.Drawing.Point(159, 22);
            this.uiTxt_ScannerIPAddress.Name = "uiTxt_ScannerIPAddress";
            this.uiTxt_ScannerIPAddress.Size = new System.Drawing.Size(163, 25);
            this.uiTxt_ScannerIPAddress.TabIndex = 4;
            // 
            // label12
            // 
            this.label12.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label12.Location = new System.Drawing.Point(18, 24);
            this.label12.Margin = new System.Windows.Forms.Padding(3);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(136, 21);
            this.label12.TabIndex = 2;
            this.label12.Text = "IP Address";
            // 
            // label14
            // 
            this.label14.Font = new System.Drawing.Font("맑은 고딕", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label14.Location = new System.Drawing.Point(18, 54);
            this.label14.Margin = new System.Windows.Forms.Padding(3);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(136, 21);
            this.label14.TabIndex = 2;
            this.label14.Text = "Port";
            // 
            // UiForm_Settings
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.CancelButton = this.uiBtn_Cancel;
            this.ClientSize = new System.Drawing.Size(369, 670);
            this.Controls.Add(this.uiGrp_ScannerEthernet);
            this.Controls.Add(this.uiChk_UseEthernet);
            this.Controls.Add(this.uiChk_UseMES);
            this.Controls.Add(this.uiBtn_Apply);
            this.Controls.Add(this.uiBtn_Cancel);
            this.Controls.Add(this.uiGrp_Message);
            this.Controls.Add(this.uiGrp_Equipment);
            this.Controls.Add(this.uiGrp_ScannerSerial);
            this.Controls.Add(this.uiGrp_Network);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UiForm_Settings";
            this.Text = "MES Settings";
            this.uiGrp_Network.ResumeLayout(false);
            this.uiGrp_Network.PerformLayout();
            this.uiGrp_Message.ResumeLayout(false);
            this.uiGrp_Message.PerformLayout();
            this.uiGrp_Equipment.ResumeLayout(false);
            this.uiGrp_Equipment.PerformLayout();
            this.uiGrp_ScannerSerial.ResumeLayout(false);
            this.uiGrp_ScannerEthernet.ResumeLayout(false);
            this.uiGrp_ScannerEthernet.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox uiGrp_Network;
        private System.Windows.Forms.GroupBox uiGrp_Message;
        private System.Windows.Forms.GroupBox uiGrp_Equipment;
        private System.Windows.Forms.RadioButton uiRdo_PassiveSocket;
        private System.Windows.Forms.RadioButton uiRdo_ActiveSocket;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox uiTxt_T3;
        private System.Windows.Forms.TextBox uiTxt_IPAddress;
        private System.Windows.Forms.TextBox uiTxt_Port;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox uiTxt_OperID;
        private System.Windows.Forms.TextBox uiTxt_LineID;
        private System.Windows.Forms.TextBox uiTxt_FacID;
        private System.Windows.Forms.TextBox uiTxt_MsgID;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton uiRdo_DualLane;
        private System.Windows.Forms.TextBox uiTxt_RearID;
        private System.Windows.Forms.TextBox uiTxt_FrontID;
        private System.Windows.Forms.RadioButton uiRdo_SingleLane;
        private System.Windows.Forms.Button uiBtn_Cancel;
        private System.Windows.Forms.Button uiBtn_Apply;
        private System.Windows.Forms.GroupBox uiGrp_ScannerSerial;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.CheckBox uiChk_UseMES;
        private System.Windows.Forms.ComboBox uiCbx_BaudRate;
        private System.Windows.Forms.ComboBox uiCbx_PortName;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.CheckBox uiChk_UseEthernet;
        private System.Windows.Forms.GroupBox uiGrp_ScannerEthernet;
        private System.Windows.Forms.TextBox uiTxt_ScannerPort;
        private System.Windows.Forms.TextBox uiTxt_ScannerIPAddress;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
    }
}