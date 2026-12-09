namespace TSM_Reflow.GEM
{
    partial class Equip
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
            this.btn1 = new System.Windows.Forms.Button();
            this.textNumber = new System.Windows.Forms.TextBox();
            this.textValue = new System.Windows.Forms.TextBox();
            this.textCEID = new System.Windows.Forms.TextBox();
            this.btnEvent = new System.Windows.Forms.Button();
            this.textALID = new System.Windows.Forms.TextBox();
            this.btnALARMOCCUR = new System.Windows.Forms.Button();
            this.btnAlarmReset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(142, 34);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(120, 52);
            this.btn1.TabIndex = 0;
            this.btn1.Text = "SVID Setting";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click);
            // 
            // textNumber
            // 
            this.textNumber.Location = new System.Drawing.Point(34, 36);
            this.textNumber.Name = "textNumber";
            this.textNumber.Size = new System.Drawing.Size(104, 21);
            this.textNumber.TabIndex = 1;
            // 
            // textValue
            // 
            this.textValue.Location = new System.Drawing.Point(34, 61);
            this.textValue.Name = "textValue";
            this.textValue.Size = new System.Drawing.Size(104, 21);
            this.textValue.TabIndex = 2;
            // 
            // textCEID
            // 
            this.textCEID.Location = new System.Drawing.Point(360, 34);
            this.textCEID.Name = "textCEID";
            this.textCEID.Size = new System.Drawing.Size(100, 21);
            this.textCEID.TabIndex = 3;
            // 
            // btnEvent
            // 
            this.btnEvent.Location = new System.Drawing.Point(466, 32);
            this.btnEvent.Name = "btnEvent";
            this.btnEvent.Size = new System.Drawing.Size(120, 54);
            this.btnEvent.TabIndex = 4;
            this.btnEvent.Text = "CEID SEND";
            this.btnEvent.UseVisualStyleBackColor = true;
            this.btnEvent.Click += new System.EventHandler(this.btnEvent_Click);
            // 
            // textALID
            // 
            this.textALID.Location = new System.Drawing.Point(34, 220);
            this.textALID.Name = "textALID";
            this.textALID.Size = new System.Drawing.Size(100, 21);
            this.textALID.TabIndex = 5;
            // 
            // btnALARMOCCUR
            // 
            this.btnALARMOCCUR.Location = new System.Drawing.Point(142, 217);
            this.btnALARMOCCUR.Name = "btnALARMOCCUR";
            this.btnALARMOCCUR.Size = new System.Drawing.Size(120, 53);
            this.btnALARMOCCUR.TabIndex = 6;
            this.btnALARMOCCUR.Text = "ALARM OCCUR";
            this.btnALARMOCCUR.UseVisualStyleBackColor = true;
            this.btnALARMOCCUR.Click += new System.EventHandler(this.btnALARMOCCUR_Click);
            // 
            // btnAlarmReset
            // 
            this.btnAlarmReset.Location = new System.Drawing.Point(268, 218);
            this.btnAlarmReset.Name = "btnAlarmReset";
            this.btnAlarmReset.Size = new System.Drawing.Size(120, 53);
            this.btnAlarmReset.TabIndex = 8;
            this.btnAlarmReset.Text = "ALARM RESET";
            this.btnAlarmReset.UseVisualStyleBackColor = true;
            this.btnAlarmReset.Click += new System.EventHandler(this.btnAlarmReset_Click);
            // 
            // Equip
            // 
            //this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(598, 407);
            this.Controls.Add(this.btnAlarmReset);
            this.Controls.Add(this.btnALARMOCCUR);
            this.Controls.Add(this.textALID);
            this.Controls.Add(this.btnEvent);
            this.Controls.Add(this.textCEID);
            this.Controls.Add(this.textValue);
            this.Controls.Add(this.textNumber);
            this.Controls.Add(this.btn1);
            this.Name = "Equip";
            this.Text = "Equipment";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.TextBox textNumber;
        private System.Windows.Forms.TextBox textValue;
        private System.Windows.Forms.TextBox textCEID;
        private System.Windows.Forms.Button btnEvent;
        private System.Windows.Forms.TextBox textALID;
        private System.Windows.Forms.Button btnALARMOCCUR;
        private System.Windows.Forms.Button btnAlarmReset;
    }
}