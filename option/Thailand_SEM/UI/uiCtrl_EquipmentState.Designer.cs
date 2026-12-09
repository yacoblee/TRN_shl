namespace SEMThailand
{
    partial class UiCtrl_EquipmentState
    {
        /// <summary> 
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose( bool disposing )
        {
            if( disposing && ( components != null ) )
            {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary> 
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.uiLbl_EquipState = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // uiLbl_EquipState
            // 
            this.uiLbl_EquipState.BackColor = System.Drawing.Color.Yellow;
            this.uiLbl_EquipState.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLbl_EquipState.Font = new System.Drawing.Font("굴림", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLbl_EquipState.ForeColor = System.Drawing.Color.Black;
            this.uiLbl_EquipState.Location = new System.Drawing.Point(0, 0);
            this.uiLbl_EquipState.Name = "uiLbl_EquipState";
            this.uiLbl_EquipState.Size = new System.Drawing.Size(125, 24);
            this.uiLbl_EquipState.TabIndex = 0;
            this.uiLbl_EquipState.Text = "IDLE";
            this.uiLbl_EquipState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // UiCtrl_EquipmentState
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Controls.Add(this.uiLbl_EquipState);
            this.DoubleBuffered = true;
            this.Name = "UiCtrl_EquipmentState";
            this.Size = new System.Drawing.Size(125, 24);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label uiLbl_EquipState;
    }
}
