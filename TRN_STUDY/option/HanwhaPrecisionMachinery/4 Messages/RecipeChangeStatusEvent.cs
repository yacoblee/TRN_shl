using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class RecipeChangeStatusEvent : Header
    {
        public int LANE { get; set; }

        public int PROJECTREGNO { get; set; }

        public string RECIPEID { get; set; }

        public string LOTID { get; set; }

        public double BOARDSIZEX { get; set; }

        public double BOARDSIZEY { get; set; }

        public int PLANQTY { get; set; }

        public int RESULT { get; set; }

        public string REASON { get; set; }

    }
}
