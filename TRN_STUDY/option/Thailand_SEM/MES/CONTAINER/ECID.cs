using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public class ECID
    {
        public string NAME { get; set; }
        public string VALUE { get; set; }
        public string UNIT { get; set; }
        public string LSL { get; set; }
        public string USL { get; set; }
        public string CLASS { get; set; }

        public ECID()
        {
            this.NAME = "";
            this.VALUE = "";
            this.UNIT = "";
            this.LSL = "";
            this.USL = "";
            this.CLASS = "";
        }

        public ECID( string name, string unit, string lcl, string ucl, string @class )
        {
            this.NAME = name;
            this.VALUE = "0";
            this.UNIT = unit;
            this.LSL = lcl;
            this.USL = ucl;
            this.CLASS = @class;
        }
    }
}
