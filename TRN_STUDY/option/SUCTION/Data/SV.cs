using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RTSMProtocol
{
    public class SV : Header
    {
        public SV() : base()
        {
            base.Head = "SV";
        }

        public List<float> SVs = new List<float>();
    }
}
