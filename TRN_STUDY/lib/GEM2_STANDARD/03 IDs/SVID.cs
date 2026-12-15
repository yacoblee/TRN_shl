using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GEM2_STANDARD
{
    public class SVID
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Format { get; set; }

        public SVID(int id, string name, string unit, string format)
        {
            ID = id;
            Name = name;
            Unit = unit;
            Format = format;
        }
    }

    public class SvidAttribute : Attribute
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Format { get; set; }

        public SvidAttribute(int id, string name, string unit, string format)
        {
            ID = id;
            Name = name;
            Unit = unit;
            Format = format;
        }
    }
}
