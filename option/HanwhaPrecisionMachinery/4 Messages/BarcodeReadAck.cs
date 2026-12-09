using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class BarcodeReadAck : Header
    {


        public int LANE { get; set; } = 1;

        public int RESULT { get; set; }

        public string BARCODENAME { get; set; }

    }
}
