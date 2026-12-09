namespace TSM_Reflow.Environment {
  partial class AlarmLevelControl {
    /// <summary> 
    /// 필수 디자이너 변수입니다.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// 사용 중인 모든 리소스를 정리합니다.
    /// </summary>
    /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
    protected override void Dispose(bool disposing) {
      if (disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region 구성 요소 디자이너에서 생성한 코드

    /// <summary> 
    /// 디자이너 지원에 필요한 메서드입니다. 
    /// 이 메서드의 내용을 코드 편집기로 수정하지 마십시오.
    /// </summary>
    private void InitializeComponent() {
            this.labelTitle = new System.Windows.Forms.Label();
            this.checkRed = new System.Windows.Forms.CheckBox();
            this.comboLevel = new System.Windows.Forms.ComboBox();
            this.checkGreen = new System.Windows.Forms.CheckBox();
            this.checkYellow = new System.Windows.Forms.CheckBox();
            this.labelC = new System.Windows.Forms.Label();
            this.labelH = new System.Windows.Forms.Label();
            this.labelB = new System.Windows.Forms.Label();
            this.labelM = new System.Windows.Forms.Label();
            this.buttonSmema = new NamkangControls.VistaButton();
            this.buttonPop = new NamkangControls.VistaButton();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.BackColor = System.Drawing.Color.Transparent;
            this.labelTitle.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.labelTitle.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this.labelTitle.ForeColor = System.Drawing.Color.Black;
            this.labelTitle.Location = new System.Drawing.Point(2, 3);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(235, 20);
            this.labelTitle.TabIndex = 6;
            this.labelTitle.Text = "Title";
            this.labelTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // checkRed
            // 
            this.checkRed.BackColor = System.Drawing.Color.Red;
            this.checkRed.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkRed.Location = new System.Drawing.Point(411, 3);
            this.checkRed.Name = "checkRed";
            this.checkRed.Size = new System.Drawing.Size(32, 20);
            this.checkRed.TabIndex = 3;
            this.checkRed.UseVisualStyleBackColor = false;
            // 
            // comboLevel
            // 
            this.comboLevel.BackColor = System.Drawing.SystemColors.Window;
            this.comboLevel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboLevel.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.comboLevel.FormattingEnabled = true;
            this.comboLevel.Location = new System.Drawing.Point(239, 1);
            this.comboLevel.Name = "comboLevel";
            this.comboLevel.Size = new System.Drawing.Size(105, 23);
            this.comboLevel.TabIndex = 0;
            this.comboLevel.SelectedIndexChanged += new System.EventHandler(this.comboLevel_SelectedIndexChanged);
            // 
            // checkGreen
            // 
            this.checkGreen.BackColor = System.Drawing.Color.Green;
            this.checkGreen.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkGreen.Location = new System.Drawing.Point(379, 3);
            this.checkGreen.Name = "checkGreen";
            this.checkGreen.Size = new System.Drawing.Size(32, 20);
            this.checkGreen.TabIndex = 2;
            this.checkGreen.UseVisualStyleBackColor = false;
            // 
            // checkYellow
            // 
            this.checkYellow.BackColor = System.Drawing.Color.Yellow;
            this.checkYellow.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.checkYellow.Location = new System.Drawing.Point(347, 3);
            this.checkYellow.Name = "checkYellow";
            this.checkYellow.Size = new System.Drawing.Size(32, 20);
            this.checkYellow.TabIndex = 1;
            this.checkYellow.UseVisualStyleBackColor = false;
            // 
            // labelC
            // 
            this.labelC.BackColor = System.Drawing.Color.Red;
            this.labelC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelC.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelC.Location = new System.Drawing.Point(835, 3);
            this.labelC.Name = "labelC";
            this.labelC.Size = new System.Drawing.Size(32, 20);
            this.labelC.TabIndex = 10;
            this.labelC.Text = "C";
            this.labelC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelC.Visible = false;
            // 
            // labelH
            // 
            this.labelH.BackColor = System.Drawing.Color.Orange;
            this.labelH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelH.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelH.Location = new System.Drawing.Point(804, 3);
            this.labelH.Name = "labelH";
            this.labelH.Size = new System.Drawing.Size(32, 20);
            this.labelH.TabIndex = 9;
            this.labelH.Text = "H";
            this.labelH.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelH.Visible = false;
            // 
            // labelB
            // 
            this.labelB.BackColor = System.Drawing.Color.Yellow;
            this.labelB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelB.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelB.Location = new System.Drawing.Point(773, 3);
            this.labelB.Name = "labelB";
            this.labelB.Size = new System.Drawing.Size(32, 20);
            this.labelB.TabIndex = 8;
            this.labelB.Text = "B";
            this.labelB.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelB.Visible = false;
            // 
            // labelM
            // 
            this.labelM.BackColor = System.Drawing.Color.LightGreen;
            this.labelM.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.labelM.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.labelM.Location = new System.Drawing.Point(742, 3);
            this.labelM.Name = "labelM";
            this.labelM.Size = new System.Drawing.Size(32, 20);
            this.labelM.TabIndex = 7;
            this.labelM.Text = "M";
            this.labelM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.labelM.Visible = false;
            // 
            // buttonSmema
            // 
            this.buttonSmema.BackColor = System.Drawing.Color.Transparent;
            this.buttonSmema.BaseColor = System.Drawing.Color.Gray;
            this.buttonSmema.ButtonChecked = false;
            this.buttonSmema.ButtonColor = System.Drawing.Color.Gray;
            this.buttonSmema.ButtonText = "OFF";
            this.buttonSmema.CheckedColor = System.Drawing.Color.Green;
            this.buttonSmema.CornerRadius = 2;
            this.buttonSmema.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.buttonSmema.Location = new System.Drawing.Point(870, 2);
            this.buttonSmema.Margin = new System.Windows.Forms.Padding(0);
            this.buttonSmema.Name = "buttonSmema";
            this.buttonSmema.Size = new System.Drawing.Size(74, 22);
            this.buttonSmema.TabIndex = 4;
            this.buttonSmema.Click += new System.EventHandler(this.buttonSmema_Click);
            // 
            // buttonPop
            // 
            this.buttonPop.BackColor = System.Drawing.Color.Transparent;
            this.buttonPop.BaseColor = System.Drawing.Color.Gray;
            this.buttonPop.ButtonChecked = false;
            this.buttonPop.ButtonColor = System.Drawing.Color.Gray;
            this.buttonPop.ButtonText = "OFF";
            this.buttonPop.CheckedColor = System.Drawing.Color.Green;
            this.buttonPop.CornerRadius = 2;
            this.buttonPop.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.buttonPop.Location = new System.Drawing.Point(947, 2);
            this.buttonPop.Margin = new System.Windows.Forms.Padding(0);
            this.buttonPop.Name = "buttonPop";
            this.buttonPop.Size = new System.Drawing.Size(74, 22);
            this.buttonPop.TabIndex = 5;
            this.buttonPop.Click += new System.EventHandler(this.buttonPop_Click);
            // 
            // AlarmLevelControl
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Controls.Add(this.buttonPop);
            this.Controls.Add(this.buttonSmema);
            this.Controls.Add(this.labelC);
            this.Controls.Add(this.labelH);
            this.Controls.Add(this.labelB);
            this.Controls.Add(this.labelM);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.checkRed);
            this.Controls.Add(this.comboLevel);
            this.Controls.Add(this.checkGreen);
            this.Controls.Add(this.checkYellow);
            this.Margin = new System.Windows.Forms.Padding(0);
            this.Name = "AlarmLevelControl";
            this.Size = new System.Drawing.Size(1022, 24);
            this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Label labelTitle;
    private System.Windows.Forms.CheckBox checkRed;
    private System.Windows.Forms.ComboBox comboLevel;
    private System.Windows.Forms.CheckBox checkGreen;
    private System.Windows.Forms.CheckBox checkYellow;
    private System.Windows.Forms.Label labelC;
    private System.Windows.Forms.Label labelH;
    private System.Windows.Forms.Label labelB;
    private System.Windows.Forms.Label labelM;
    private NamkangControls.VistaButton buttonSmema;
    private NamkangControls.VistaButton buttonPop;
  }
}
