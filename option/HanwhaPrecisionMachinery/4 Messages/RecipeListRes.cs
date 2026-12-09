using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaPrecisionMachinery._4_Messages
{
    internal class RecipeListRes : Header
    {
        public int RESULT { get; set; }

        public int RECIPECOUNT { get; set; }

        public string[] RECIPE { get; set; }

    }
}
