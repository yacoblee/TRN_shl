using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SKH_ICN_2F_N70E103M
{
    public enum EEquipmentState
    {
        Down = 1,       //장비 Fault 상태 + 적색 경광등
        Idle = 2,       //RCP 변경 상태 or Yellow 경광등  
        Run = 4,        //장비 모드 상태(Run) + 녹색 경광등 
                        //Standby,  //미사용(Run으로 통합).
                        //Pause,    //미사용(상황에 따라 Down / Idle / Run 으로 운영)
    }
}
