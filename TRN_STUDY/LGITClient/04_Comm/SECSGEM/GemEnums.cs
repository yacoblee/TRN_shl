using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LgitClient
{
    public enum LotState
    {
        Wait,
        Processing,
        Paused,
        Aborted,
        /// <summary>
        /// 이 경우 리스트에서 삭제한다.
        /// </summary>
        Completed,
    }

    public enum EquipmentOperationMode
    {
        Undefined = 0,
        FullAutoMode = 1,
        SemiAutoMode = 2,
        DryRunningMode,
        BypassMode,
        PrototypeMode, // 초품 운영 모드
        ManualMode = 9,
    }


    public enum ProcessState
    {
        INIT = 1,
        IDLE,
        SETUP,
        READY,
        EXECUTING,
        PAUSED,
    }

    public enum DefaultCtrlState
    {
        EquipmentOffline = 1,
        AttemptOnline,
        HostOffline,
        OnlineLocal,
        OnlineRemote,
    }
    
}
