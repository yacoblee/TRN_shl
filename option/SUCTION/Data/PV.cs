using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RTSMProtocol
{
    public class PV : Header
    {
        public PV() : base()
        {
            base.Head = "PV";
        }

        public List<float> PVs = new List<float>();
        
    }
}
