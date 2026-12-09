using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class RecipeChangeStatusAck : Header
    {
        public int LANE { get; set; }

        public int PROJECTREGNO { get; set; }

        public int RESULT { get; set; }

    }
}
