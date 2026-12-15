using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LgitClient
{
    public enum BCRTYPE { NONE = 0, EUNIL, COMS }

    public enum LINE { L5_6 = 0, L8_9_10 }

    public enum EControlState
    {
        EquipmentOffline_1 = 1,
        AttemptOffline_2,
        HostOffline_3,
        OnlineLocal_4,
        OnlineRemote_5,
    }
}
