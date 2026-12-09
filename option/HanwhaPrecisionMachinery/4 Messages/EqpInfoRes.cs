using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class EqpInfoRes : Header
    {

        public int RESULT { get; set; }

        public string PROTOCOLVER { get; set; }

        public string SWVERSION { get; set; }

        public string MODELNAME { get; set; }

        public int ISDUAL { get; set; }
    }
}
