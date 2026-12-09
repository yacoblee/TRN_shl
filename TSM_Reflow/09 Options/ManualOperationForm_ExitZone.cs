using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.Operate
{
    public partial class ManualOperationForm
    {

        private void ExitZone_Initialize(int heaterPowerOn1, int heaterPowerOn2)
        {
            PnlExitZone.Visible = PREF2.Get.UseExitZone;

            if (PREF2.Get.UseExitZone)
            {
                if (PREF2.Get.IndexExitZone < 16)
                {
                    ChkExitZone.Checked = heaterPowerOn1.IsBitOn(PREF2.Get.IndexExitZone);
                }
                else
                {
                    ChkExitZone.Checked = heaterPowerOn2.IsBitOn(PREF2.Get.IndexExitZone - 16);
                }
            }
        }

        private void ExitZone_ChangeLanguage()
        {
            LblExitZone.Text = Langs.OPERATE_DIALOG_HEATER;
            ChkExitZone.Text = PREF2.Get.ExitZoneName;
        }

        private void ExitZone_Apply(ref int heaterPowerOn1, ref int heaterPowerOn2)
        {
            if (PREF2.Get.UseExitZone)
            {
                if (ChkExitZone.Checked)
                {
                    int index = PREF2.Get.IndexExitZone;
                    if (index < 16)
                    {
                        heaterPowerOn1 = heaterPowerOn1.SetBit(index);
                    }
                    else
                    {
                        heaterPowerOn2 = heaterPowerOn2.SetBit(index - 16);
                    }
                }
            }
        }

    }
}
