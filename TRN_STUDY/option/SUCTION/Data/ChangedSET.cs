using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RTSMProtocol
{
    public class ChangedSET : Header
    {
        public int ID { get; set; }

        public decimal SET { get; set; }

        public ChangedSET() : base()
        {
            Head = "ChangedSET";
        }

        public ChangedSET(int id, decimal set) : base()
        {
            Head = "ChangedSET";

            ID = id;
            SET = set;
        }
    }
}
