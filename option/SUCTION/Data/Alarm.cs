using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RTSMProtocol
{
    public class Alarm : Header
    {
        public Alarm() : base()
        {
            base.Head = "Alarm";
        }

        public bool IsReset;

        public string ALCD;

        public string ALTX;

    }
}
