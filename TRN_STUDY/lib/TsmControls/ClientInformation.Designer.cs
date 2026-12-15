namespace TsmControls
{
	partial class ClientInformation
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
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region 구성 요소 디자이너에서 생성한 코드

		/// <summary> 
		/// 디자이너 지원에 필요한 메서드입니다. 
		/// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
		/// </summary>
		private void InitializeComponent()
		{
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.lblPort = new System.Windows.Forms.Label();
			this.lblIp = new System.Windows.Forms.Label();
			this.lblStat = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.lblPort);
			this.groupBox1.Controls.Add(this.lblIp);
			this.groupBox1.Controls.Add(this.lblStat);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label1);
			this.groupBox1.Controls.Add(this.label2);
			this.groupBox1.Location = new System.Drawing.Point(3, 3);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(340, 96);
			this.groupBox1.TabIndex = 9;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Client Information (MMI)";
			// 
			// lblPort
			// 
			this.lblPort.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.lblPort.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPort.Location = new System.Drawing.Point(182, 63);
			this.lblPort.Name = "lblPort";
			this.lblPort.Size = new System.Drawing.Size(152, 23);
			this.lblPort.TabIndex = 0;
			this.lblPort.Text = "Status";
			this.lblPort.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// lblIp
			// 
			this.lblIp.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.lblIp.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblIp.Location = new System.Drawing.Point(182, 40);
			this.lblIp.Name = "lblIp";
			this.lblIp.Size = new System.Drawing.Size(152, 23);
			this.lblIp.TabIndex = 0;
			this.lblIp.Text = "Status";
			this.lblIp.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// lblStat
			// 
			this.lblStat.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
			this.lblStat.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblStat.Location = new System.Drawing.Point(182, 17);
			this.lblStat.Name = "lblStat";
			this.lblStat.Size = new System.Drawing.Size(152, 23);
			this.lblStat.TabIndex = 0;
			this.lblStat.Text = "Status";
			this.lblStat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// label3
			// 
			this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label3.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(21, 17);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(158, 23);
			this.label3.TabIndex = 0;
			this.label3.Text = "Status";
			this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// label1
			// 
			this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label1.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(21, 63);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(158, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Port";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// label2
			// 
			this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.label2.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(21, 40);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(158, 23);
			this.label2.TabIndex = 0;
			this.label2.Text = "IP";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			// 
			// ClientInformation
			// 
			//this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.Controls.Add(this.groupBox1);
			this.Name = "ClientInformation";
			this.Size = new System.Drawing.Size(345, 101);
			this.groupBox1.ResumeLayout(false);
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label lblPort;
		private System.Windows.Forms.Label lblIp;
		private System.Windows.Forms.Label lblStat;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
	}
}
