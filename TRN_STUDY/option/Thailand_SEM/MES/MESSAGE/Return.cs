using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SEMThailand.MESSAGE
{
    public class Return
    {
        public string returncode = "0";
        public string returnmessage = "";

        public Return() { }
        public Return( string code, string message = "" )
        {
            this.returncode = code;
            this.returnmessage = message;
        }
    }
}
