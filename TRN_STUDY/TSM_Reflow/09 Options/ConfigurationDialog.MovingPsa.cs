namespace TSM_Reflow
{
    public partial class ConfigurationDialog
    {
        /// <summary>
        /// Designer에 배치된 ChkUseMovingPSA를 현재 설정과 동기화합니다.
        /// 위치/크기는 ConfigurationDialog.Designer.cs에서 관리합니다.
        /// </summary>
        private void InitializeMovingPsaOptionControls()
        {
            UpdateMovingPsaOptionStateFromPreference();
        }

        private bool GetMovingPsaOptionChecked()
        {
            return ChkUseMovingPSA != null && ChkUseMovingPSA.Enabled && ChkUseMovingPSA.Checked;
        }

        private void UpdateMovingPsaOptionStateFromPreference()
        {
            if (ChkUseMovingPSA == null)
            {
                return;
            }

            ChkUseMovingPSA.Enabled = uiMain_Rdo_N2.Checked;
            ChkUseMovingPSA.Checked = uiMain_Rdo_N2.Checked && PREF2.Get.UseMovingPSA;
        }

        private void UpdateMovingPsaOptionEnabledByAirMode()
        {
            if (ChkUseMovingPSA == null)
            {
                return;
            }

            ChkUseMovingPSA.Enabled = uiMain_Rdo_N2.Checked;
            if (!uiMain_Rdo_N2.Checked)
            {
                ChkUseMovingPSA.Checked = false;
            }
        }
    }
}
