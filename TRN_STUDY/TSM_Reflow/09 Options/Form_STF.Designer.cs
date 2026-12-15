namespace TSM_Reflow.STF
{
	partial class Form_STF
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
			if (disposing && (components != null))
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
			this.UI_LBL_SERVER = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.UI_TXT_PORT = new System.Windows.Forms.TextBox();
			this.UI_BTN_CANCEL = new System.Windows.Forms.Button();
			this.UI_BTN_APPLY = new System.Windows.Forms.Button();
			this.uiChk_BARCODE_SYSTEM = new System.Windows.Forms.CheckBox();
			this.uiGrp_BarcodeSystem = new System.Windows.Forms.GroupBox();
			this.uiRdo_PlcCheck = new System.Windows.Forms.RadioButton();
			this.uiRdo_UseNetworkCheck = new System.Windows.Forms.RadioButton();
			this.UI_TXT_SERVER_STF = new iptb.IPTextBox();
			this.uiGrp_BarcodeSystem.SuspendLayout();
			this.SuspendLayout();
			// 
			// UI_LBL_SERVER
			// 
			this.UI_LBL_SERVER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.UI_LBL_SERVER.Font = new System.Drawing.Font( "굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte) (129)) );
			this.UI_LBL_SERVER.Location = new System.Drawing.Point( 12, 9 );
			this.UI_LBL_SERVER.Name = "UI_LBL_SERVER";
			this.UI_LBL_SERVER.Size = new System.Drawing.Size( 126, 18 );
			this.UI_LBL_SERVER.TabIndex = 1;
			this.UI_LBL_SERVER.Text = "Server IP";
			this.UI_LBL_SERVER.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// label1
			// 
			this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label1.Font = new System.Drawing.Font( "굴림", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte) (129)) );
			this.label1.Location = new System.Drawing.Point( 12, 33 );
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size( 126, 21 );
			this.label1.TabIndex = 1;
			this.label1.Text = "Port";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// UI_TXT_PORT
			// 
			this.UI_TXT_PORT.ImeMode = System.Windows.Forms.ImeMode.Disable;
			this.UI_TXT_PORT.Location = new System.Drawing.Point( 145, 33 );
			this.UI_TXT_PORT.Name = "UI_TXT_PORT";
			this.UI_TXT_PORT.Size = new System.Drawing.Size( 127, 21 );
			this.UI_TXT_PORT.TabIndex = 2;
			this.UI_TXT_PORT.KeyPress += new System.Windows.Forms.KeyPressEventHandler( this.UI_TXT_PORT_KeyPress );
			// 
			// UI_BTN_CANCEL
			// 
			this.UI_BTN_CANCEL.Font = new System.Drawing.Font( "굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte) (129)) );
			this.UI_BTN_CANCEL.Location = new System.Drawing.Point( 145, 131 );
			this.UI_BTN_CANCEL.Name = "UI_BTN_CANCEL";
			this.UI_BTN_CANCEL.Size = new System.Drawing.Size( 127, 34 );
			this.UI_BTN_CANCEL.TabIndex = 3;
			this.UI_BTN_CANCEL.Text = "CANCEL";
			this.UI_BTN_CANCEL.UseVisualStyleBackColor = true;
			this.UI_BTN_CANCEL.Click += new System.EventHandler( this.UI_BTN_CANCEL_Click );
			// 
			// UI_BTN_APPLY
			// 
			this.UI_BTN_APPLY.Font = new System.Drawing.Font( "굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte) (129)) );
			this.UI_BTN_APPLY.ForeColor = System.Drawing.Color.DarkRed;
			this.UI_BTN_APPLY.Location = new System.Drawing.Point( 12, 131 );
			this.UI_BTN_APPLY.Name = "UI_BTN_APPLY";
			this.UI_BTN_APPLY.Size = new System.Drawing.Size( 126, 34 );
			this.UI_BTN_APPLY.TabIndex = 3;
			this.UI_BTN_APPLY.Text = "APPLY";
			this.UI_BTN_APPLY.UseVisualStyleBackColor = true;
			this.UI_BTN_APPLY.Click += new System.EventHandler( this.UI_BTN_APPLY_Click );
			// 
			// uiChk_BARCODE_SYSTEM
			// 
			this.uiChk_BARCODE_SYSTEM.AutoSize = true;
			this.uiChk_BARCODE_SYSTEM.Location = new System.Drawing.Point( 12, 57 );
			this.uiChk_BARCODE_SYSTEM.Name = "uiChk_BARCODE_SYSTEM";
			this.uiChk_BARCODE_SYSTEM.Size = new System.Drawing.Size( 128, 16 );
			this.uiChk_BARCODE_SYSTEM.TabIndex = 4;
			this.uiChk_BARCODE_SYSTEM.Text = "바코드 시스템 사용";
			this.uiChk_BARCODE_SYSTEM.UseVisualStyleBackColor = true;
			this.uiChk_BARCODE_SYSTEM.CheckedChanged += new System.EventHandler( this.uiChk_BARCODE_SYSTEM_CheckedChanged );
			// 
			// uiGrp_BarcodeSystem
			// 
			this.uiGrp_BarcodeSystem.Controls.Add( this.uiRdo_UseNetworkCheck );
			this.uiGrp_BarcodeSystem.Controls.Add( this.uiRdo_PlcCheck );
			this.uiGrp_BarcodeSystem.Location = new System.Drawing.Point( 12, 79 );
			this.uiGrp_BarcodeSystem.Name = "uiGrp_BarcodeSystem";
			this.uiGrp_BarcodeSystem.Size = new System.Drawing.Size( 260, 46 );
			this.uiGrp_BarcodeSystem.TabIndex = 5;
			this.uiGrp_BarcodeSystem.TabStop = false;
			this.uiGrp_BarcodeSystem.Text = "바코드 시스템 타입";
			// 
			// uiRdo_PlcCheck
			// 
			this.uiRdo_PlcCheck.AutoSize = true;
			this.uiRdo_PlcCheck.Location = new System.Drawing.Point( 6, 20 );
			this.uiRdo_PlcCheck.Name = "uiRdo_PlcCheck";
			this.uiRdo_PlcCheck.Size = new System.Drawing.Size( 75, 16 );
			this.uiRdo_PlcCheck.TabIndex = 5;
			this.uiRdo_PlcCheck.TabStop = true;
			this.uiRdo_PlcCheck.Text = "PLC 비교";
			this.uiRdo_PlcCheck.UseVisualStyleBackColor = true;
			this.uiRdo_PlcCheck.CheckedChanged += new System.EventHandler( this.uiRdo_PlcCheck_CheckedChanged );
			// 
			// uiRdo_UseNetworkCheck
			// 
			this.uiRdo_UseNetworkCheck.AutoSize = true;
			this.uiRdo_UseNetworkCheck.Location = new System.Drawing.Point( 138, 20 );
			this.uiRdo_UseNetworkCheck.Name = "uiRdo_UseNetworkCheck";
			this.uiRdo_UseNetworkCheck.Size = new System.Drawing.Size( 99, 16 );
			this.uiRdo_UseNetworkCheck.TabIndex = 5;
			this.uiRdo_UseNetworkCheck.TabStop = true;
			this.uiRdo_UseNetworkCheck.Text = "네트워크 비교";
			this.uiRdo_UseNetworkCheck.UseVisualStyleBackColor = true;
			this.uiRdo_UseNetworkCheck.CheckedChanged += new System.EventHandler( this.uiRdo_UseNetworkCheck_CheckedChanged );
			// 
			// UI_TXT_SERVER_STF
			// 
			this.UI_TXT_SERVER_STF.Location = new System.Drawing.Point( 144, 9 );
			this.UI_TXT_SERVER_STF.Name = "UI_TXT_SERVER_STF";
			this.UI_TXT_SERVER_STF.Size = new System.Drawing.Size( 128, 18 );
			this.UI_TXT_SERVER_STF.TabIndex = 0;
			this.UI_TXT_SERVER_STF.ToolTipText = "";
			// 
			// Form_STF
			// 
			//this.AutoScaleDimensions = new System.Drawing.SizeF( 7F, 12F );
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.ClientSize = new System.Drawing.Size( 284, 173 );
			this.Controls.Add( this.uiGrp_BarcodeSystem );
			this.Controls.Add( this.uiChk_BARCODE_SYSTEM );
			this.Controls.Add( this.UI_BTN_APPLY );
			this.Controls.Add( this.UI_BTN_CANCEL );
			this.Controls.Add( this.UI_TXT_PORT );
			this.Controls.Add( this.label1 );
			this.Controls.Add( this.UI_LBL_SERVER );
			this.Controls.Add( this.UI_TXT_SERVER_STF );
			this.Name = "Form_STF";
			this.Text = "STF Configuration";
			this.uiGrp_BarcodeSystem.ResumeLayout( false );
			this.uiGrp_BarcodeSystem.PerformLayout();
			this.ResumeLayout( false );
			this.PerformLayout();

		}

		#endregion

		private iptb.IPTextBox UI_TXT_SERVER_STF;
		private System.Windows.Forms.Label UI_LBL_SERVER;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox UI_TXT_PORT;
		private System.Windows.Forms.Button UI_BTN_CANCEL;
		private System.Windows.Forms.Button UI_BTN_APPLY;
		private System.Windows.Forms.CheckBox uiChk_BARCODE_SYSTEM;
		private System.Windows.Forms.GroupBox uiGrp_BarcodeSystem;
		private System.Windows.Forms.RadioButton uiRdo_UseNetworkCheck;
		private System.Windows.Forms.RadioButton uiRdo_PlcCheck;
	}
}