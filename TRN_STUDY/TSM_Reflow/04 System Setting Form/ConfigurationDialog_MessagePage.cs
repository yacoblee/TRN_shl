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
        #region Message Page
        private void MessagePage_InitializeGlobalLanguage()
        {
            for (int i = 0; i < uiLblList_AlarmMsg.Length; i++)
            {
                if (uiLblList_AlarmMsg[i] != null)
                {
                    uiLblList_AlarmMsg[i].Text = Langs.ERROR + " " + (i + 1).ToString();
                }
            }

            if (uiTbxList_AlarmMsg != null)
            {
                var msgs = PREF.Get().AlarmMsgs;

                if (msgs != null)
                {
                    for (int i = 0; i < msgs.Length; i++)
                    {
                        uiTbxList_AlarmMsg[i].Text = msgs[i];
                    }
                }
            }

            for (int i = 0; i < uiLbl_MaintenanceMessages.Length; i++)
            {
                if (uiLbl_MaintenanceMessages[i] != null)
                {
                    uiLbl_MaintenanceMessages[i].Text = (i + 1).ToString() + " " + Langs.SYSTEM_SETTING_TAB_MACHINE;
                }
            }

            if (uiMaintenanceMessageTexts != null)
            {
                var maintenanceMassage = PREF.Get().MaintenanceMsgs;

                for (int i = 0; i < maintenanceMassage?.Length; i++)
                {
                    uiMaintenanceMessageTexts[i].Text = maintenanceMassage[i];
                }
            }
        }

        private void TxtMaintenanceMessages_Init()
        {
            if (uiMaintenanceMessageTexts == null)
                return;

            var maintenanceMassage = PREF.Get().GetList_MaintenanceMessages();

            for (int i = 0; i < maintenanceMassage?.Length; i++)
            {
                uiMaintenanceMessageTexts[i].Text = maintenanceMassage[i];
            }
        }

        private void TxtAlarmMessages_Init()
        {
            var alarmMsgList = PREF.Get().GetDefaultAlarmMessages();

            for (int i = 0; i < alarmMsgList.Length; i++)
            {
                uiTbxList_AlarmMsg[i].Text = alarmMsgList[i];
            }
        }
        #endregion
    }
}
