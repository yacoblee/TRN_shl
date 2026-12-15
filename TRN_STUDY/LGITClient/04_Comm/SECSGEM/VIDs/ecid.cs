using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LgitClient
{
    public enum Ecid
    {
        EstablishCommunicationsTimeout = 101,
        HeartBeatRate = 102,
        DefaultCommState = 103,
        DefaultCtrlState = 104,

        // 260622 jdh
        DefaultOfflineSubstate = 105,

        DefCtrlOfflineState = 106,
        /// <summary>
        /// | 0 = 12 digits
        /// | 1 = 16 digits
        /// </summary>
        TimeFormat = 107,
        /// <summary>
        /// | 4 = Local
        /// | 5 = Remote
        /// </summary>
        DefaultOnlineSubState = 108,
        ConversationTimeoutCount = 109,
        EquipmentID = 201,
        EquipmentName_1 = 202,
    }
}
