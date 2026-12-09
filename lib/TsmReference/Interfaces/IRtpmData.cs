using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public interface IRtpmData
    {
        float[] RealSensor { get; }

        float[] SV_1stSoak_TMP { get; }
        float[] SV_1stSoak_SLP { get; }
        float[] SV_1stSoak_TIM { get; }

        float[] SV_2ndSoak_TMP { get; }
        float[] SV_2ndSoak_SLP { get; }
        float[] SV_2ndSoak_TIM { get; }

        float[] SV_Cooling_TMP { get; }
        float[] SV_Cooling_SLP { get; }
        float[] SV_Cooling_TIM { get; }

        float[] SV_Reflow1_TMP { get; }
        float[] SV_Reflow1_TIM { get; }

        float[] SV_Reflow2_TMP { get; }
        float[] SV_Reflow2_TIM { get; }

        float[] SV_PeakTmp_TMP { get; }

        float[] CH_1stSoak_TIM { get; }
        float[] CH_1stSoak_PWI { get; }
        float[] CH_1stSoak_SLP { get; }

        float[] CH_2ndSoak_TIM { get; }
        float[] CH_2ndSoak_PWI { get; }
        float[] CH_2ndSoak_SLP { get; }

        float[] CH_Cooling_TIM { get; }
        float[] CH_Cooling_PWI { get; }
        float[] CH_Cooling_SLP { get; }

        float[] CH_Reflow1_TIM { get; }
        float[] CH_Reflow1_PWI { get; }
        float[] CH_Reflow1_SLP { get; }

        float[] CH_Reflow2_TIM { get; }
        float[] CH_Reflow2_PWI { get; }
        float[] CH_Reflow2_SLP { get; }

        float[] CH_PeakTmp_TMP { get; }
        float[] CH_PeakTmp_PWI { get; }

        float[] TC_1stSoak_TIM { get; }
        float[] TC_1stSoak_PWI { get; }
        float[] TC_1stSoak_SLP { get; }

        float[] TC_2ndSoak_TIM { get; }
        float[] TC_2ndSoak_PWI { get; }
        float[] TC_2ndSoak_SLP { get; }

        float[] TC_Cooling_TIM { get; }
        float[] TC_Cooling_PWI { get; }
        float[] TC_Cooling_SLP { get; }

        float[] TC_Reflow1_TIM { get; }
        float[] TC_Reflow1_PWI { get; }
        float[] TC_Reflow1_SLP { get; }

        float[] TC_Reflow2_TIM { get; }
        float[] TC_Reflow2_PWI { get; }
        float[] TC_Reflow2_SLP { get; }

        float[] TC_PeakTmp_TMP { get; }
        float[] TC_PeakTmp_PWI { get; }

    }
}
