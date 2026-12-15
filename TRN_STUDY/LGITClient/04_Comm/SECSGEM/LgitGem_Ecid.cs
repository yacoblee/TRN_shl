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
        private void InitializeECID()
        {
            base.ResetECID();

            AddECID(101, "EstablishCommunicationsTimeout", "sec", "U1", Cfg.Get.EcEstablishTimeout);
            AddECID(102, "HeartBeatRate", "sec", "U1", Cfg.Get.EcHeartBeatRate);
            AddECID(103, "DefaultCommState", "", "U1", Cfg.Get.EcCommState);
            AddECID(104, "DefaultCtrlState", "", "U1", Cfg.Get.EcControlState);

            // 260706 jdh
            if (Cfg.Get.IsFsConnection)
            {
                AddECID(105, "DefaultOfflineSubstate", "", "U1", Cfg.Get.EcDefaultOfflineSubstate);
            }
            //AddECID(105, "DefaultOfflineSubstate", "", "U1", 1); // 미사용.

            AddECID(106, "DefCtrlOfflineState", "", "U1", Cfg.Get.EcOfflineState);
            AddECID(107, "TimeFormat", "", "U1", Cfg.Get.EcTimeFormat);
            AddECID(108, "DefaultOnlineSubstate", "", "U1", Cfg.Get.EcOnlineState);
            AddECID(109, "ConversationTimeoutCount", "sec", "U1", Cfg.Get.EcConversationTimeout);

            AddECID(201, "EquipmentID", "", "A", "");

            // 260706 jdh
            if (Cfg.Get.IsFsConnection)
            {
                AddECID(202, "EquipmentName_1", "", "A", Cfg.Get.EquipmentName_1);
            }
        }

        public string GetEcValue(Ecid ecid)
        {
            return Ecids[(int)ecid].Value;
        }

        public void SetEcValue(Ecid id, string value)
        {
            Ecids[(int)id].Value = value;
            base.SetEcValue((int)id, value);

            switch (id)
            {
                case Ecid.ConversationTimeoutCount:
                    {
                        Cfg.Get.EcConversationTimeout = value;

                        var preEnabled = _converstationTimeoutTimer.Enabled;
                        _converstationTimeoutTimer.Enabled = false;
                        var interval = Cfg.Get.EcConversationTimeout.ToInt();
                        interval = interval > 0 ? interval : 60;
                        _converstationTimeoutTimer.Interval = interval * 1000;
                        _converstationTimeoutTimer.Enabled = preEnabled;
                    }
                    break;
                case Ecid.DefaultCommState:
                    {
                        Cfg.Get.EcCommState = value;
                        // 관련 설정만 저장하고, 관련 기능과 비연동.
                    }
                    break;
                case Ecid.DefaultCtrlState:
                    {
                        Cfg.Get.EcControlState = value;
                        // 관련 설정만 저장하고, 관련 기능과 비연동.
                    }
                    break;
                case Ecid.DefaultOnlineSubState:
                    {
                        Cfg.Get.EcOnlineState = value;
                        // 관련 설정만 저장하고, 관련 기능과 비연동.
                    }
                    break;
                case Ecid.DefCtrlOfflineState:
                    {
                        Cfg.Get.EcOfflineState = value;
                        // 관련 설정만 저장하고, 관련 기능과 비연동.
                    }
                    break;
                case Ecid.EquipmentID:
                    {
                        Cfg.Get.EquipmentID = value;

                        SetSvValue(SvidPs.EquipmentID, value);
                    }
                    break;
                case Ecid.EquipmentName_1:
                    {
                        // 260622 jdh
                        if (Cfg.Get.IsFsConnection)
                        {
                            Cfg.Get.EquipmentName_1 = value;
                            SetSvValue(SvidFs.EquipmentName, value);
                        }
                    }
                    break;
                case Ecid.EstablishCommunicationsTimeout:
                    {
                        Cfg.Get.EcEstablishTimeout = value;

                        var preEnabled = _establishTimeoutTimer.Enabled;
                        _establishTimeoutTimer.Enabled = false;
                        var interval = Cfg.Get.EcEstablishTimeout.ToInt();
                        interval = interval > 0 ? interval : 10;
                        _establishTimeoutTimer.Interval = interval * 1000;
                        _establishTimeoutTimer.Enabled = preEnabled;
                    }
                    break;
                case Ecid.HeartBeatRate:
                    {
                        Cfg.Get.EcHeartBeatRate = value;

                        var preEnabled = _heartBeatTimer.Enabled;
                        _heartBeatTimer.Enabled = false;
                        var interval = Cfg.Get.EcHeartBeatRate.ToInt();
                        interval = interval > 0 ? interval : 60;
                        _heartBeatTimer.Interval = interval * 1000;
                        _heartBeatTimer.Enabled = preEnabled;
                    }
                    break;
                case Ecid.TimeFormat:
                    {
                        Cfg.Get.EcTimeFormat = value;

                        if (Cfg.Get.EcTimeFormat == "0")
                        {
                            Gem.SetTimeFormat(12);
                        }
                        else
                        {
                            Gem.SetTimeFormat(16);
                        }
                    }
                    break;
                default:
                    {

                    }
                    break;
            }
        }

    }
}
