using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GEM2_STANDARD
{
    public class ECID
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Format { get; set; }
        public string Value { get; set; }

        public ECID(int id, string name, string unit, string format, object value)
        {
            ID = id;
            Name = name;
            Unit = unit;
            Format = format;
            Value = value?.ToString();
        }
    }

    public class EcidAttribute : Attribute
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Unit { get; set; }
        public string Format { get; set; }
        public string Value { get; set; }

        public EcidAttribute(int id, string name, string unit, string format, object value)
        {
            ID = id;
            Name = name;
            Unit = unit;
            Format = format;
            Value = value?.ToString();
        }
    }
}
