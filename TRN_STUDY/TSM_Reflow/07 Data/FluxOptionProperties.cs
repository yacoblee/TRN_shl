using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TSM_Reflow
{
    [Serializable]
    public class FluxOptionProperties
    {
        public FluxOptionProperties(
            int swingTime,
            float flux,
            float psaPPMVoltage,
            int cycleTime,
            bool use)
        {
            SwingTimeD234 = swingTime;
            Flow = flux;
            O2Level = psaPPMVoltage;
            CycleTime = cycleTime;
            Use = use;
        }

        public int SwingTimeD234 { get; set; }

        /// <summary> L/min. Liter Per Minute. </summary>
        public float Flow { get; set; }
        
        public float O2Level { get; set; }
        
        public int CycleTime { get; set; }
        
        public bool Use { get; set; }

    }
}
