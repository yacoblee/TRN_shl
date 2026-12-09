using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public class SVID
    {
        public string NAME { get; set; } = "";
        public string LCL { get; set; } = "";
        public string UCL { get; set; } = "";
        public string UNIT { get; set; } = "";
        public string VALUE { get; set; } = "";
        public string CLASS { get; set; } = "";

        public SVID() { }

        public SVID( string name, float lcl, float ucl, string unit, string @class )
        {
            NAME = name;
            LCL = lcl.ToString();
            UCL = ucl.ToString();
            UNIT = unit;
            CLASS = @class;
        }
    }
}
