namespace SEMThailand
{
    partial class UiForm_Setting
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
            if( disposing && ( components != null ) )
            {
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
            this.uiChk_UseMES = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.uiNetworkAdapterName = new System.Windows.Forms.TextBox();
            this.uiTxt_IP = new System.Windows.Forms.TextBox();
            this.uiTxt_Port = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.uiBtns_OkCancel = new CustomControls.Ui2Button();
            this.uiNetConn = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // uiChk_UseMES
            // 
            this.uiChk_UseMES.AutoSize = true;
            this.uiChk_UseMES.Location = new System.Drawing.Point(13, 12);
            this.uiChk_UseMES.Name = "uiChk_UseMES";
            this.uiChk_UseMES.Size = new System.Drawing.Size(77, 16);
            this.uiChk_UseMES.TabIndex = 0;
            this.uiChk_UseMES.Text = "Use MES";
            this.uiChk_UseMES.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.uiNetworkAdapterName);
            this.groupBox2.Controls.Add(this.uiTxt_IP);
            this.groupBox2.Controls.Add(this.uiTxt_Port);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(12, 34);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(319, 95);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Network Setting";
            // 
            // uiNetworkAdapterName
            // 
            this.uiNetworkAdapterName.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiNetworkAdapterName.Location = new System.Drawing.Point(114, 18);
            this.uiNetworkAdapterName.Name = "uiNetworkAdapterName";
            this.uiNetworkAdapterName.Size = new System.Drawing.Size(199, 22);
            this.uiNetworkAdapterName.TabIndex = 2;
            // 
            // uiTxt_IP
            // 
            this.uiTxt_IP.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_IP.Location = new System.Drawing.Point(114, 42);
            this.uiTxt_IP.Name = "uiTxt_IP";
            this.uiTxt_IP.ReadOnly = true;
            this.uiTxt_IP.Size = new System.Drawing.Size(199, 22);
            this.uiTxt_IP.TabIndex = 1;
            // 
            // uiTxt_Port
            // 
            this.uiTxt_Port.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiTxt_Port.Location = new System.Drawing.Point(114, 66);
            this.uiTxt_Port.Name = "uiTxt_Port";
            this.uiTxt_Port.Size = new System.Drawing.Size(199, 22);
            this.uiTxt_Port.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label3.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(8, 18);
            this.label3.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 22);
            this.label3.TabIndex = 0;
            this.label3.Text = "Net. Name";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label2.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(8, 42);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 22);
            this.label2.TabIndex = 0;
            this.label2.Text = "IP";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(8, 66);
            this.label1.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "PORT";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // uiBtns_OkCancel
            // 
            this.uiBtns_OkCancel.Button1BackColor = System.Drawing.SystemColors.Control;
            this.uiBtns_OkCancel.Button1ForeColor = System.Drawing.Color.ForestGreen;
            this.uiBtns_OkCancel.Button2BackColor = System.Drawing.SystemColors.Control;
            this.uiBtns_OkCancel.Button2ForeColor = System.Drawing.Color.DarkRed;
            this.uiBtns_OkCancel.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiBtns_OkCancel.Location = new System.Drawing.Point(12, 135);
            this.uiBtns_OkCancel.Name = "uiBtns_OkCancel";
            this.uiBtns_OkCancel.Size = new System.Drawing.Size(319, 30);
            this.uiBtns_OkCancel.TabIndex = 2;
            this.uiBtns_OkCancel.Button1Clicked += new System.EventHandler(this.uiBtns_OkCancel_Button1Clicked_1);
            this.uiBtns_OkCancel.Button2Clicked += new System.EventHandler(this.uiBtns_OkCancel_Button2Clicked);
            // 
            // uiNetConn
            // 
            this.uiNetConn.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.uiNetConn.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiNetConn.Location = new System.Drawing.Point(240, 8);
            this.uiNetConn.Name = "uiNetConn";
            this.uiNetConn.Size = new System.Drawing.Size(91, 23);
            this.uiNetConn.TabIndex = 3;
            this.uiNetConn.Text = "Net. Conn.";
            this.uiNetConn.UseVisualStyleBackColor = true;
            this.uiNetConn.Click += new System.EventHandler(this.uiNetConn_Click);
            // 
            // UiForm_Setting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(344, 173);
            this.Controls.Add(this.uiNetConn);
            this.Controls.Add(this.uiChk_UseMES);
            this.Controls.Add(this.uiBtns_OkCancel);
            this.Controls.Add(this.groupBox2);
            this.Name = "UiForm_Setting";
            this.Text = "SEM Thailand Setting";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.CheckBox uiChk_UseMES;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox uiTxt_Port;
        private CustomControls.Ui2Button uiBtns_OkCancel;
        private System.Windows.Forms.TextBox uiTxt_IP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button uiNetConn;
        private System.Windows.Forms.TextBox uiNetworkAdapterName;
        private System.Windows.Forms.Label label3;
    }
}