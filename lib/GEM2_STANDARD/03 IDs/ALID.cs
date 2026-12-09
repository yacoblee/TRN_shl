using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GEM2_STANDARD
{
    public class ALID
    {
        public int ID { get; set; }

        public string Altx { get; set; }

        public bool Alcd { get; set; }

        public ALID(int id, string altx, bool alcd = false)
        {
            ID = id;
            Altx = altx;
            Alcd = alcd;
        }
    }

    public class AlidAttribute : Attribute
    {
        public int ID { get; set; }

        public string Altx { get; set; }

        public AlidAttribute(int id, string altx)
        {
            ID = id;
            Altx = altx;
        }
    }
}
