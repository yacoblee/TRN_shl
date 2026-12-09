using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TSM_Reflow.opt.LGE
{
    public class StatusData
    {
        public enum STAT { Working = 1, IDLE = 2, EQP_ERROR = 3 }

        public STAT MODE;

        public string status {
            get {
                return Convert.ToInt32( MODE ).ToString();
            }
        }

        public string alarm;
    }
}
