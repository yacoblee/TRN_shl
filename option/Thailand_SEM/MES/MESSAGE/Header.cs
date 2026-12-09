using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SEMThailand.MESSAGE
{
    public class Header
    {
        public string messagename;

        public Header() { }
        public Header( string name )
        {
            messagename = name;
        }
    }
}
