using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class ConnectionLoginRes : Header
    {


        public int RESULT { get; set; }

        public string PROTOCOLVER { get; set; }

        public string SWVERSION { get; set; }

    }
}
