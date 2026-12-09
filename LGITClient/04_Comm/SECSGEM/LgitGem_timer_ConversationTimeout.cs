using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading.Tasks;
using System.IO;

using TsmReference;
using GEM2;
using EZGemPlusCS;
using System.Xml.Linq;
using static LgitClient.LotIDReadingForm;
using System.Diagnostics;
using System.Security.Cryptography;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms.VisualStyles;
using System.Reflection.Emit;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Data.SqlTypes;

namespace LgitClient
{
    public partial class LgitGem
    {
        private System.Timers.Timer _converstationTimeoutTimer;

        private void _converstationTimeoutTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                // S9F13 전송
                SendS9F13(Pv.Get.CtData.Mexp, Pv.Get.CtData.Edid);

                Send_CTTimeoutReport(Pv.Get.CtData.CtTimeoutData);

                var eventName = "";
                switch (Pv.Get.CtData.CtTimeoutData)
                {
                    case "1": eventName = "S6F11 - Offline Change Request"; break;
                    case "2": eventName = "S6F11 - Loaded Lot Data Report"; break;
                    case "3": eventName = "S6F11 - Process Program Selected Report"; break;
                }

                var dlg = new MsgBox("Conversation Timeout Error", $"{eventName}\r\n{Pv.Get.CtData.Mexp}, {Pv.Get.CtData.Edid}", "Retry", "Cancel");
                var res = dlg.ShowDialog();
                if (res == MsgBoxResult.B1)
                {
                    switch (Pv.Get.CtData.CtTimeoutData)
                    {
                        case "1":
                        {
                            Pv.Get.LatestControlState = EControlState.EquipmentOffline_1;
                            SendOfflineChangeRequest(Pv.Get.CtData.ControlState, Pv.Get.CtData.Code, Pv.Get.CtData.Text, Pv.Get.CtData.Order);
                        }
                        break;
                        case "2":
                        {
                            Send_LoadedLotDataReport(Pv.Get.CtData.Lot);
                        }
                        break;
                        case "3":
                        {
                            Send_PPSelectedReport(Pv.Get.CtData.Lot);
                        }
                        break;
                    }
                }
                else
                {
                    _main.StartLotCancelByOperator(Pv.Get.CtData.Lot);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.LgitGm.Error(ex);
            }
        }
    }
}
