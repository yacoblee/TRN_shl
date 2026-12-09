using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GEM2_TATA
{
    public class RcmdAttribute : Attribute
    {
        public string Name { get; set; }

        public RcmdAttribute(string name)
        {
            Name = name;
        }
    }
}
