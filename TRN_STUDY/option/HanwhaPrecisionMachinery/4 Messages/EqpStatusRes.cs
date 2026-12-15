using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class EqpStatusRes : Header
    {

        public int RESULT { get; set; }

        public string[] RECIPEID { get; set; }

        public string[] LOTID { get; set; }

        public int[] CUMAULATIVEQTY { get; set; }

        public string[] STATUS { get; set; }

        public int[] LANE { get; set; }

        public int[] PROJECTREGNO { get; set; }

        public int ISDUAL { get; set; }

    }
}
