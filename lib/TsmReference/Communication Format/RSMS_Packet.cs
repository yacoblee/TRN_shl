using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public class RTSM_AlarmPacket : THeader
    {
        public RTSM_AlarmPacket()
        {
            Head = Mode.RSMS_Alarm;
        }

        public int ID { get; set; }
        public string Name { get; set; }
        public bool Occurred { get; set; }
        public int AlarmMessage { get; set; }
    }

    public class RTSM_RecipePacket : THeader
    {
        public RTSM_RecipePacket()
        {
            Head = THeader.Mode.RSMS_Recipe;
        }

        public enum RECIPE_MODE { CHANGE, SAVEAS, DELETE, REVISE }
        public RECIPE_MODE RecipeMode { get; set; }
        public string Name { get; set; }
    }
}
