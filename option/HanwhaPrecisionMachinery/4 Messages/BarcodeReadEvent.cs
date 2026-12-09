using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class BarcodeReadEvent : Header
    {


        public int LANE { get; set; } = 1;

        public string BARCODENAME { get; set; }

    }
}
