using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RTSMProtocol
{
    public class AlarmReset : Header
    {
        public AlarmReset() : base()
        {
            base.Head = "AlarmReset";
        }

    }
}
