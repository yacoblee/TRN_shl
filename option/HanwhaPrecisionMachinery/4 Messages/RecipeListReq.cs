using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class RecipeListReq : Header
    {
        public int PERIOD { get; set; }

        public int MAXCOUNT { get; set; }

    }
}
