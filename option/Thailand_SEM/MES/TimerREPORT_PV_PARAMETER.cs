using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SEMThailand
{
    public class TimerREPORT_PV_PARAMETER : System.Timers.Timer
    {
        public readonly List<string> PvNameList;

        public TimerREPORT_PV_PARAMETER() : base() { }
        public TimerREPORT_PV_PARAMETER( int interval, List<string> pvnamelist ) : base( interval )
        {
            PvNameList = pvnamelist;
        }
    }
}
