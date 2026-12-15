namespace TSM_Reflow.SubPanel
{
    partial class LampMonitor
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelLightOk = new System.Windows.Forms.Label();
            this.labelLightAlarm = new System.Windows.Forms.Label();
            this.labelLightError = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.labelLightOk);
            this.panel1.Controls.Add(this.labelLightAlarm);
            this.panel1.Controls.Add(this.labelLightError);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(60, 150);
            this.panel1.TabIndex = 0;
            // 
            // labelLightOk
            // 
            this.labelLightOk.BackColor = System.Drawing.Color.Lime;
            this.labelLightOk.Location = new System.Drawing.Point(0, 100);
            this.labelLightOk.Name = "labelLightOk";
            this.labelLightOk.Size = new System.Drawing.Size(60, 50);
            this.labelLightOk.TabIndex = 0;
            // 
            // labelLightAlarm
            // 
            this.labelLightAlarm.BackColor = System.Drawing.Color.Yellow;
            this.labelLightAlarm.Location = new System.Drawing.Point(0, 50);
            this.labelLightAlarm.Name = "labelLightAlarm";
            this.labelLightAlarm.Size = new System.Drawing.Size(60, 50);
            this.labelLightAlarm.TabIndex = 0;
            // 
            // labelLightError
            // 
            this.labelLightError.BackColor = System.Drawing.Color.Red;
            this.labelLightError.Location = new System.Drawing.Point(0, 0);
            this.labelLightError.Name = "labelLightError";
            this.labelLightError.Size = new System.Drawing.Size(60, 50);
            this.labelLightError.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Lime;
            this.label1.Location = new System.Drawing.Point(0, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 50);
            this.label1.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Yellow;
            this.label2.Location = new System.Drawing.Point(0, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 50);
            this.label2.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 50);
            this.label3.TabIndex = 1;
            // 
            // LightPanel
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.Controls.Add(this.panel1);
            this.Name = "LightPanel";
            this.Size = new System.Drawing.Size(60, 150);
            this.Resize += new System.EventHandler(this.LightPanel_Resize);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelLightOk;
        private System.Windows.Forms.Label labelLightAlarm;
        private System.Windows.Forms.Label labelLightError;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}
