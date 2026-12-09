using System.Windows.Forms;
using System.Drawing;
using System.Collections;
using NamkangControls;
using TSM_Reflow.SubPanel;
using TsmReference;

namespace TSM_Reflow.Setup
{
    public partial class ReflowSettingForm
    {
        private Label LblExitZoneTmp;
        private NTextBox TxtValExitZone;
        private NTextBox TxtUclExitZone;
        private NTextBox TxtLclExitZone;

        private void ExitZoneName_Initialize()
        {
            TxtExitZoneName.Text = PREF2.Get.ExitZoneName;
        }

        private void ExitZone_ChangeGlobalLanguage()
        {
            LblExitZone.Text    = Langs.LblExitZone;
            LblExitZoneUcl.Text = Langs.TmpUpperLimit1;
			LblExitZoneLcl.Text = Langs.TmpLowerLimit1;
        }

		private void ExitZone_InitialControls()
        {
            if (!PREF2.Get.UseExitZone)
            {
                return;
            }

            #region LblExitZoneTmp
            LblExitZoneTmp = new Label();
            LblExitZoneTmp.Text = PREF2.Get.ExitZoneName;
            LblExitZoneTmp.Font = new Font("Gulim", 8, FontStyle.Bold);
            LblExitZoneTmp.ForeColor = Color.FromArgb(255, 70, 130, 180);
            LblExitZoneTmp.TextAlign = ContentAlignment.MiddleCenter;
            LblExitZoneTmp.Dock = DockStyle.Fill;

            PnlExitZoneName.Controls.Add(LblExitZoneTmp);
            #endregion

            #region TxtExitZoneTmp
            var min = PREF2.Get.ExitZoneSettingLimits[0];
            var max = PREF2.Get.ExitZoneSettingLimits[1];

            TxtValExitZone = new NTextBox(_main.SV_TMP[PREF2.Get.IndexExitZone], (double)min, (double)max, "℃", PREF2.Get.ExitZoneName);
            TxtValExitZone.Dock = DockStyle.Fill;

            PnlExitZoneValue.Controls.Add(TxtValExitZone);
            #endregion

            #region TxtExitZoneUcl
            TxtUclExitZone = new NTextBox(_main.RD2300_TmpErrUcl[PREF2.Get.IndexExitZone], (double)min, (double)max, "℃", PREF2.Get.ExitZoneName);
            TxtUclExitZone.Dock = DockStyle.Fill;

            PnlExitZoneUcl.Controls.Add(TxtUclExitZone, 0, 0);
            #endregion

            #region TxtExitZoneLcl
            TxtLclExitZone = new NTextBox(_main.RD2400_TmpErrLcl[PREF2.Get.IndexExitZone], (double)min, (double)max, "℃", PREF2.Get.ExitZoneName);
            TxtLclExitZone.Dock = DockStyle.Fill;

            PnlExitZoneLcl.Controls.Add(TxtLclExitZone, 0, 0); 
            #endregion
        }

        private bool ExitZoneTmp_CheckError()
        {
            if (TxtValExitZone?.HasError ?? false)
            {
                psaTab.SelectedTab = TabControl_Setup_Temp;
                return true;
            }
            return false;
        }

        private void ExitZone_UpdateUI(Main data)
        {
            if (PREF2.Get.UseExitZone)
            {
                TxtValExitZone.Text = data.SV_TMP[PREF2.Get.IndexExitZone].ToString();
                TxtUclExitZone.Text = data.RD2300_TmpErrUcl[PREF2.Get.IndexExitZone].ToString();
                TxtLclExitZone.Text = data.RD2400_TmpErrLcl[PREF2.Get.IndexExitZone].ToString();
            }
        }
    }
}
