using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;
using System.Collections;
using System.Runtime.InteropServices;
using NamkangControls;
using TSM_Reflow.Controls;
using System.Net;
using System.Net.Sockets;
using System.Globalization;
using System.Threading;
using TsmReference;
using System.Linq;

namespace TSM_Reflow
{
    public partial class ConfigurationDialog
    {
        #region Anti Conveyor Width
        private Label[] uiLbl_AcwNames = new Label[2];
        private NTextBox[] uiTxt_AcwMins = new NTextBox[2];
        private NTextBox[] uiTxt_AcwMaxs = new NTextBox[2];

        private void ACW_InitUI()
        {
            uiGrp_AutoAcvwLimit.Visible = false;

            uiLbl_AcwNames[0] = uiLbl_AutoAcvw1;
            uiLbl_AcwNames[1] = uiLbl_AutoAcvw2;

            uiTxt_AcwMins[0] = uiTxt_AutoAcvwMin1;
            uiTxt_AcwMins[1] = uiTxt_AutoAcvwMin2;

            uiTxt_AcwMaxs[0] = uiTxt_AutoAcvwMax1;
            uiTxt_AcwMaxs[1] = uiTxt_AutoAcvwMax2;
        }

        private void ACW_UpdateGUI_LimitPage()
        {
            var names = PREF.Get().AcwNames;
            var mins = PREF.Get().AcwMin;
            var maxs = PREF.Get().AcwMax;

            for (var i = 0; i < names?.Length; i++)
            {
                uiLbl_AcwNames[i].Text = names[i];
                uiTxt_AcwMins[i].SetValue(mins[i]);
                uiTxt_AcwMaxs[i].SetValue(maxs[i]);
            }
        }

        private void ACW_UpdateUI()
        {
            uiChk_AutoAcwUsed.Checked = PREF.Get().AcwUsed;
            uiTxt_AutoAcwName.Text = PREF.Get().AcwName;
            uiTxt_AutoAcwOrg.Text = PREF.Get().AcwOrg.ToString();
            if (PREF.Get().AcwUsed && PREF.Get().AcwNames != null)
            {
                for (var i = 0; i < PREF.Get().AcwNames?.Length; i++)
                {
                    uiLbl_AcwNames[i].Text = PREF.Get().AcwNames[i];
                }
            }
        }

        private void ACW_UpdateData()
        {
            PREF.Get().AcwUsed = uiChk_AutoAcwUsed.Checked;
            PREF.Get().AcwName = uiTxt_AutoAcwName.Text;
            PREF.Get().AcwMin = new float[2] { uiTxt_AutoAcvwMin1.GetFloat(), uiTxt_AutoAcvwMin2.GetFloat() };
            PREF.Get().AcwMax = new float[2] { uiTxt_AutoAcvwMax1.GetFloat(), uiTxt_AutoAcvwMax2.GetFloat() };
            PREF.Get().AcwOrg = uiTxt_AutoAcwOrg.Text.ToDecimal();
        }
        #endregion
    }
}
