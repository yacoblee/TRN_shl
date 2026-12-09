using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTSMProtocol
{
    public class ChangedVAL : Header
    {
        public int ID { get; set; }
        
        public decimal VAL { get; set; }

        public ChangedVAL() : base()
        {
            Head = "ChangedVAL";
        }

        public ChangedVAL(int i, decimal val) : base()
        {
            Head = "ChangedVAL";

            ID = i;
            VAL = val;
        }
    }
}
