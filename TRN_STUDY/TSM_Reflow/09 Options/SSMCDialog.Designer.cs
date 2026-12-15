namespace TSM_Reflow.SSMC {
  partial class SSMCDialog {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      this.customPanel1 = new NamkangControls.CustomPanel();
      this.textSSMCPort = new NamkangControls.NTextBox();
      this.buttonSMEMADefault = new System.Windows.Forms.Button();
      this.buttonOK = new System.Windows.Forms.Button();
      this.textSSMCIPAddress = new System.Windows.Forms.TextBox();
      this.label_Login_Password = new System.Windows.Forms.Label();
      this.label_Login_UserName = new System.Windows.Forms.Label();
      this.customPanel1.SuspendLayout();
      this.SuspendLayout();
      // 
      // customPanel1
      // 
      this.customPanel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(222)))), ((int)(((byte)(242)))));
      this.customPanel1.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(195)))), ((int)(((byte)(231)))));
      this.customPanel1.BorderColor = System.Drawing.SystemColors.MenuHighlight;
      this.customPanel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      this.customPanel1.Controls.Add(this.textSSMCPort);
      this.customPanel1.Controls.Add(this.buttonSMEMADefault);
      this.customPanel1.Controls.Add(this.buttonOK);
      this.customPanel1.Controls.Add(this.textSSMCIPAddress);
      this.customPanel1.Controls.Add(this.label_Login_Password);
      this.customPanel1.Controls.Add(this.label_Login_UserName);
      this.customPanel1.Curvature = 1;
      this.customPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
      this.customPanel1.GradientMode = NamkangControls.CustomPanel.LinearGradientModes.Vertical;
      this.customPanel1.LabelPanel = System.Drawing.SystemColors.Window;
      this.customPanel1.Location = new System.Drawing.Point(0, 0);
      this.customPanel1.Name = "customPanel1";
      this.customPanel1.Size = new System.Drawing.Size(336, 114);
      this.customPanel1.TabIndex = 9;
      this.customPanel1.UseLabel = false;
      // 
      // textSSMCPort
      // 
      this.textSSMCPort.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold);
      this.textSSMCPort.HasError = false;
      this.textSSMCPort.Location = new System.Drawing.Point(88, 42);
      this.textSSMCPort.Name = "textSSMCPort";
      this.textSSMCPort.SetDecimalPlace = 1;
      this.textSSMCPort.SetFloat = false;
      this.textSSMCPort.SetMax = 99999D;
      this.textSSMCPort.SetMin = 0D;
      this.textSSMCPort.SetMinus = false;
      this.textSSMCPort.Size = new System.Drawing.Size(120, 23);
      this.textSSMCPort.TabIndex = 10;
      // 
      // buttonSMEMADefault
      // 
      this.buttonSMEMADefault.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.buttonSMEMADefault.Location = new System.Drawing.Point(88, 71);
      this.buttonSMEMADefault.Name = "buttonSMEMADefault";
      this.buttonSMEMADefault.Size = new System.Drawing.Size(222, 31);
      this.buttonSMEMADefault.TabIndex = 8;
      this.buttonSMEMADefault.Text = "SMEMA Default";
      this.buttonSMEMADefault.UseVisualStyleBackColor = true;
      this.buttonSMEMADefault.Click += new System.EventHandler(this.buttonSMEMADefault_Click);
      // 
      // buttonOK
      // 
      this.buttonOK.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.buttonOK.Location = new System.Drawing.Point(232, 16);
      this.buttonOK.Name = "buttonOK";
      this.buttonOK.Size = new System.Drawing.Size(78, 49);
      this.buttonOK.TabIndex = 8;
      this.buttonOK.Text = "시작";
      this.buttonOK.UseVisualStyleBackColor = true;
      this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
      // 
      // textSSMCIPAddress
      // 
      this.textSSMCIPAddress.Font = new System.Drawing.Font("Malgun Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.textSSMCIPAddress.Location = new System.Drawing.Point(88, 16);
      this.textSSMCIPAddress.Name = "textSSMCIPAddress";
      this.textSSMCIPAddress.ReadOnly = true;
      this.textSSMCIPAddress.Size = new System.Drawing.Size(120, 23);
      this.textSSMCIPAddress.TabIndex = 5;
      // 
      // label_Login_Password
      // 
      this.label_Login_Password.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_Login_Password.ForeColor = System.Drawing.Color.SteelBlue;
      this.label_Login_Password.Location = new System.Drawing.Point(27, 48);
      this.label_Login_Password.Name = "label_Login_Password";
      this.label_Login_Password.Size = new System.Drawing.Size(55, 11);
      this.label_Login_Password.TabIndex = 6;
      this.label_Login_Password.Text = "PORT";
      this.label_Login_Password.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
      // 
      // label_Login_UserName
      // 
      this.label_Login_UserName.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.label_Login_UserName.ForeColor = System.Drawing.Color.SteelBlue;
      this.label_Login_UserName.Location = new System.Drawing.Point(27, 22);
      this.label_Login_UserName.Name = "label_Login_UserName";
      this.label_Login_UserName.Size = new System.Drawing.Size(55, 11);
      this.label_Login_UserName.TabIndex = 4;
      this.label_Login_UserName.Text = "IP";
      this.label_Login_UserName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
      // 
      // SSMCDialog
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(336, 114);
      this.Controls.Add(this.customPanel1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "SSMCDialog";
      this.ShowIcon = false;
      this.ShowInTaskbar = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "SSMC";
      this.customPanel1.ResumeLayout(false);
      this.customPanel1.PerformLayout();
      this.ResumeLayout(false);
    }

    #endregion

    private NamkangControls.CustomPanel customPanel1;
    private System.Windows.Forms.Button buttonOK;
    private System.Windows.Forms.TextBox textSSMCIPAddress;
    private System.Windows.Forms.Label label_Login_Password;
    private System.Windows.Forms.Label label_Login_UserName;
    private NamkangControls.NTextBox textSSMCPort;
    private System.Windows.Forms.Button buttonSMEMADefault;
  }
}