using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GEM2_STANDARD
{
    public class CEID
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public string Unit { get; set; }

        public CEID(int id, string name, string comment)
        {
            ID = id;
            Name = name;
            Comment = comment;
        }
    }

    public class CeidAttribute : Attribute
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public string Unit { get; set; }

        public CeidAttribute(int id, string name, string comment)
        {
            ID = id;
            Name = name;
            Comment = comment;
        }
    }
}
