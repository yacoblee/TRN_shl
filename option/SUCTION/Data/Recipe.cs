using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RTSMProtocol
{
    public class Recipe : Header
    {
        public Recipe() : base()
        {
            base.Head = "Recipe";
        }

        public enum MODE { Open, Save, Delete, Edit }

        public MODE Mode;

        public string Name;
    }
}
