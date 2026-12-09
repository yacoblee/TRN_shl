using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using TsmReference;

namespace TSM_Reflow
{
    public partial class RTPM : IRtpmData
    {
        public float[] RealSensor { get; private set; } = new float[40];

        #region SVs
        public float[] SV_1stSoak_TMP { get; private set; } = new float[2];
        public float[] SV_1stSoak_SLP { get; private set; } = new float[2];
        public float[] SV_1stSoak_TIM { get; private set; } = new float[2];
        public float[] SV_2ndSoak_TMP { get; private set; } = new float[2];
        public float[] SV_2ndSoak_SLP { get; private set; } = new float[2];
        public float[] SV_2ndSoak_TIM { get; private set; } = new float[2];
        public float[] SV_Cooling_TMP { get; private set; } = new float[2];
        public float[] SV_Cooling_SLP { get; private set; } = new float[2];
        public float[] SV_Cooling_TIM { get; private set; } = new float[2];
        public float[] SV_Reflow1_TMP { get; private set; } = new float[2];
        public float[] SV_Reflow1_TIM { get; private set; } = new float[2];
        public float[] SV_Reflow2_TMP { get; private set; } = new float[2];
        public float[] SV_Reflow2_TIM { get; private set; } = new float[2];
        public float[] SV_PeakTmp_TMP { get; private set; } = new float[2];
        #endregion

        #region CHs
        public float[] CH_1stSoak_TIM { get; private set; } = new float[12];
        public float[] CH_1stSoak_PWI { get; private set; } = new float[12];
        public float[] CH_1stSoak_SLP { get; private set; } = new float[12];
        public float[] CH_2ndSoak_TIM { get; private set; } = new float[12];
        public float[] CH_2ndSoak_PWI { get; private set; } = new float[12];
        public float[] CH_2ndSoak_SLP { get; private set; } = new float[12];
        public float[] CH_Cooling_TIM { get; private set; } = new float[12];
        public float[] CH_Cooling_PWI { get; private set; } = new float[12];
        public float[] CH_Cooling_SLP { get; private set; } = new float[12];
        public float[] CH_Reflow1_TIM { get; private set; } = new float[12];
        public float[] CH_Reflow1_PWI { get; private set; } = new float[12];
        public float[] CH_Reflow1_SLP { get; private set; } = new float[12];
        public float[] CH_Reflow2_TIM { get; private set; } = new float[12];
        public float[] CH_Reflow2_PWI { get; private set; } = new float[12];
        public float[] CH_Reflow2_SLP { get; private set; } = new float[12];
        public float[] CH_PeakTmp_TMP { get; private set; } = new float[12];
        public float[] CH_PeakTmp_PWI { get; private set; } = new float[12];
        #endregion

        #region TCs
        public float[] TC_1stSoak_TIM { get; private set; } = new float[12];
        public float[] TC_1stSoak_PWI { get; private set; } = new float[12];
        public float[] TC_1stSoak_SLP { get; private set; } = new float[12];
        public float[] TC_2ndSoak_TIM { get; private set; } = new float[12];
        public float[] TC_2ndSoak_PWI { get; private set; } = new float[12];
        public float[] TC_2ndSoak_SLP { get; private set; } = new float[12];
        public float[] TC_Cooling_TIM { get; private set; } = new float[12];
        public float[] TC_Cooling_PWI { get; private set; } = new float[12];
        public float[] TC_Cooling_SLP { get; private set; } = new float[12];
        public float[] TC_Reflow1_TIM { get; private set; } = new float[12];
        public float[] TC_Reflow1_PWI { get; private set; } = new float[12];
        public float[] TC_Reflow1_SLP { get; private set; } = new float[12];
        public float[] TC_Reflow2_TIM { get; private set; } = new float[12];
        public float[] TC_Reflow2_PWI { get; private set; } = new float[12];
        public float[] TC_Reflow2_SLP { get; private set; } = new float[12];
        public float[] TC_PeakTmp_TMP { get; private set; } = new float[12];
        public float[] TC_PeakTmp_PWI { get; private set; } = new float[12];
        #endregion

    }
    public partial class RTPM
    {
        public void GetCurrentData()
        {
            GetRealSensor1();
            GetSV();
            GetCH();
            GetTC();
        }
        private void GetRealSensor1()
        {
            for (int i = 0; i < RealSensor?.Length; i++)
            {
                OnRealSensor_ValueChanged(i, RealSensor[i]);
            }
        }

        private void GetSV()
        {
            OnSV_1stSoak_TMP_ValueChanged(SV_1stSoak_TMP[0], SV_1stSoak_TMP[1]);
            OnSV_1stSoak_SLP_ValueChanged(SV_1stSoak_SLP[0], SV_1stSoak_SLP[1]);
            OnSV_1stSoak_TIM_ValueChanged(SV_1stSoak_TIM[0], SV_1stSoak_TIM[1]);
            OnSV_2ndSoak_TMP_ValueChanged(SV_2ndSoak_TMP[0], SV_2ndSoak_TMP[1]);
            OnSV_2ndSoak_SLP_ValueChanged(SV_2ndSoak_SLP[0], SV_2ndSoak_SLP[1]);
            OnSV_2ndSoak_TIM_ValueChanged(SV_2ndSoak_TIM[0], SV_2ndSoak_TIM[1]);
            OnSV_Cooling_TMP_ValueChanged(SV_Cooling_TMP[0], SV_Cooling_TMP[1]);
            OnSV_Cooling_SLP_ValueChanged(SV_Cooling_SLP[0], SV_Cooling_SLP[1]);
            OnSV_Cooling_TIM_ValueChanged(SV_Cooling_TIM[0], SV_Cooling_TIM[1]);
            OnSV_Reflow1_TMP_ValueChanged(SV_Reflow1_TMP[0], SV_Reflow1_TMP[1]);
            OnSV_Reflow1_TIM_ValueChanged(SV_Reflow1_TIM[0], SV_Reflow1_TIM[1]);
            OnSV_Reflow2_TMP_ValueChanged(SV_Reflow2_TMP[0], SV_Reflow2_TMP[1]);
            OnSV_Reflow2_TIM_ValueChanged(SV_Reflow2_TIM[0], SV_Reflow2_TIM[1]);
            OnSV_PeakTmp_TMP_ValueChanged(SV_PeakTmp_TMP[0], SV_PeakTmp_TMP[1]);
        }
        private void GetCH()
        {
            for (int idx = 0; idx < CH_1stSoak_TIM?.Length; idx++)
            {
                OnCH_1stSoak_TIM_ValueChanged(idx, CH_1stSoak_TIM[idx]);
                OnCH_1stSoak_PWI_ValueChanged(idx, CH_1stSoak_PWI[idx]);
                OnCH_1stSoak_SLP_ValueChanged(idx, CH_1stSoak_SLP[idx]);

                OnCH_2ndSoak_TIM_ValueChanged(idx, CH_2ndSoak_TIM[idx]);
                OnCH_2ndSoak_PWI_ValueChanged(idx, CH_2ndSoak_PWI[idx]);
                OnCH_2ndSoak_SLP_ValueChanged(idx, CH_2ndSoak_SLP[idx]);

                OnCH_Cooling_TIM_ValueChanged(idx, CH_Cooling_TIM[idx]);
                OnCH_Cooling_PWI_ValueChanged(idx, CH_Cooling_PWI[idx]);
                OnCH_Cooling_SLP_ValueChanged(idx, CH_Cooling_SLP[idx]);

                OnCH_Reflow1_TIM_ValueChanged(idx, CH_Reflow1_TIM[idx]);
                OnCH_Reflow1_PWI_ValueChanged(idx, CH_Reflow1_PWI[idx]);
                OnCH_Reflow1_SLP_ValueChanged(idx, CH_Reflow1_SLP[idx]);

                OnCH_Reflow2_TIM_ValueChanged(idx, CH_Reflow2_TIM[idx]);
                OnCH_Reflow2_PWI_ValueChanged(idx, CH_Reflow2_PWI[idx]);
                OnCH_Reflow2_SLP_ValueChanged(idx, CH_Reflow2_SLP[idx]);

                OnCH_PeakTmp_TMP_ValueChanged(idx, CH_PeakTmp_TMP[idx]);
                OnCH_PeakTmp_PWI_ValueChanged(idx, CH_PeakTmp_PWI[idx]);
            }
        }
        private void GetTC()
        {
            for (int idx = 0; idx < TC_1stSoak_TIM?.Length; idx++)
            {
                OnTC_1stSoak_TIM_ValueChanged(idx, TC_1stSoak_TIM[idx]);
                OnTC_1stSoak_PWI_ValueChanged(idx, TC_1stSoak_PWI[idx]);
                OnTC_1stSoak_SLP_ValueChanged(idx, TC_1stSoak_SLP[idx]);
            }
        }

        public void SetRealSensor(int index, float value)
        {
            if (RealSensor.Length <= index)
                return;

            if (RealSensor[index] != value)
            {
                RealSensor[index] = value;
                OnRealSensor_ValueChanged(index, value);
            }
        }

        #region SetSV
        public void SetSV_1stSoak_TMP(float lcl, float ucl)
        {
            if (lcl != SV_1stSoak_TMP[0] || ucl != SV_1stSoak_TMP[1])
            {
                SV_1stSoak_TMP[0] = lcl;
                SV_1stSoak_TMP[1] = ucl;
                OnSV_1stSoak_TMP_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_1stSoak_SLP(float lcl, float ucl)
        {
            if (lcl != SV_1stSoak_SLP[0] || ucl != SV_1stSoak_SLP[1])
            {
                SV_1stSoak_SLP[0] = lcl;
                SV_1stSoak_SLP[1] = ucl;
                OnSV_1stSoak_SLP_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_1stSoak_TIM(float lcl, float ucl)
        {
            if (lcl != SV_1stSoak_TIM[0] || ucl != SV_1stSoak_TIM[1])
            {
                SV_1stSoak_TIM[0] = lcl;
                SV_1stSoak_TIM[1] = ucl;
                OnSV_1stSoak_TIM_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_2ndSoak_TMP(float lcl, float ucl)
        {
            if (lcl != SV_2ndSoak_TMP[0] || ucl != SV_2ndSoak_TMP[1])
            {
                SV_2ndSoak_TMP[0] = lcl;
                SV_2ndSoak_TMP[1] = ucl;
                OnSV_2ndSoak_TMP_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_2ndSoak_SLP(float lcl, float ucl)
        {
            if (lcl != SV_2ndSoak_SLP[0] || ucl != SV_2ndSoak_SLP[1])
            {
                SV_2ndSoak_SLP[0] = lcl;
                SV_2ndSoak_SLP[1] = ucl;
                OnSV_2ndSoak_SLP_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_2ndSoak_TIM(float lcl, float ucl)
        {
            if (lcl != SV_2ndSoak_TIM[0] || ucl != SV_2ndSoak_TIM[1])
            {
                SV_2ndSoak_TIM[0] = lcl;
                SV_2ndSoak_TIM[1] = ucl;
                OnSV_2ndSoak_TIM_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_Cooling_TMP(float lcl, float ucl)
        {
            if (lcl != SV_Cooling_TMP[0] || ucl != SV_Cooling_TMP[1])
            {
                SV_Cooling_TMP[0] = lcl;
                SV_Cooling_TMP[1] = ucl;
                OnSV_Cooling_TMP_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_Cooling_SLP(float lcl, float ucl)
        {
            if (lcl != SV_Cooling_SLP[0] || ucl != SV_Cooling_SLP[1])
            {
                SV_Cooling_SLP[0] = lcl;
                SV_Cooling_SLP[1] = ucl;
                OnSV_Cooling_SLP_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_Cooling_TIM(float lcl, float ucl)
        {
            if (lcl != SV_Cooling_TIM[0] || ucl != SV_Cooling_TIM[1])
            {
                SV_Cooling_TIM[0] = lcl;
                SV_Cooling_TIM[1] = ucl;
                OnSV_Cooling_TIM_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_Reflow1_TMP(float lcl, float ucl)
        {
            if (lcl != SV_Reflow1_TMP[0] || ucl != SV_Reflow1_TMP[1])
            {
                SV_Reflow1_TMP[0] = lcl;
                SV_Reflow1_TMP[1] = ucl;
                OnSV_Reflow1_TMP_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_Reflow1_TIM(float lcl, float ucl)
        {
            if (lcl != SV_Reflow1_TIM[0] || ucl != SV_Reflow1_TIM[1])
            {
                SV_Reflow1_TIM[0] = lcl;
                SV_Reflow1_TIM[1] = ucl;

                OnSV_Reflow1_TIM_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_Reflow2_TMP(float lcl, float ucl)
        {
            if (lcl != SV_Reflow2_TMP[0] || ucl != SV_Reflow2_TMP[1])
            {
                SV_Reflow2_TMP[0] = lcl;
                SV_Reflow2_TMP[1] = ucl;
                OnSV_Reflow2_TMP_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_Reflow2_TIM(float lcl, float ucl)
        {
            if (lcl != SV_Reflow2_TIM[0] || ucl != SV_Reflow2_TIM[1])
            {
                SV_Reflow2_TIM[0] = lcl;
                SV_Reflow2_TIM[1] = ucl;
                OnSV_Reflow2_TIM_ValueChanged(lcl, ucl);
            }
        }
        public void SetSV_PeakTmp_TMP(float lcl, float ucl)
        {
            if (lcl != SV_PeakTmp_TMP[0] || ucl != SV_PeakTmp_TMP[1])
            {
                SV_PeakTmp_TMP[0] = lcl;
                SV_PeakTmp_TMP[1] = ucl;
                OnSV_PeakTmp_TMP_ValueChanged(lcl, ucl);
            }
        }
        #endregion

        #region SetCH
        public void SetCH_1stSoak_TIM(int idx, float value)
        {
            if (CH_1stSoak_TIM.Length <= idx)
                return;

            if (CH_1stSoak_TIM[idx] != value)
            {
                CH_1stSoak_TIM[idx] = value;
                OnCH_1stSoak_TIM_ValueChanged(idx, value);
            }
        }
        public void SetCH_1stSoak_PWI(int idx, float value)
        {
            if (CH_1stSoak_PWI.Length <= idx)
                return;

            if (CH_1stSoak_PWI[idx] != value)
            {
                CH_1stSoak_PWI[idx] = value;
                OnCH_1stSoak_PWI_ValueChanged(idx, value);
            }
        }
        public void SetCH_1stSoak_SLP(int idx, float value)
        {
            if (CH_1stSoak_SLP.Length <= idx)
                return;

            if (CH_1stSoak_SLP[idx] != value)
            {
                CH_1stSoak_SLP[idx] = value;
                OnCH_1stSoak_SLP_ValueChanged(idx, value);
            }
        }

        public void SetCH_2ndSoak_TIM(int idx, float value)
        {
            if (CH_2ndSoak_TIM.Length <= idx)
                return;

            if (CH_2ndSoak_TIM[idx] != value)
            {
                CH_2ndSoak_TIM[idx] = value;
                OnCH_2ndSoak_TIM_ValueChanged(idx, value);
            }
        }
        public void SetCH_2ndSoak_PWI(int idx, float value)
        {
            if (CH_2ndSoak_PWI.Length <= idx)
                return;

            if (CH_2ndSoak_PWI[idx] != value)
            {
                CH_2ndSoak_PWI[idx] = value;
                OnCH_2ndSoak_PWI_ValueChanged(idx, value);
            }
        }
        public void SetCH_2ndSoak_SLP(int idx, float value)
        {
            if (CH_2ndSoak_SLP.Length <= idx)
                return;

            if (CH_2ndSoak_SLP[idx] != value)
            {
                CH_2ndSoak_SLP[idx] = value;
                OnCH_2ndSoak_SLP_ValueChanged(idx, value);
            }
        }

        public void SetCH_Cooling_TIM(int idx, float value)
        {
            if (CH_Cooling_TIM.Length <= idx)
                return;

            if (CH_Cooling_TIM[idx] != value)
            {
                CH_Cooling_TIM[idx] = value;
                OnCH_Cooling_TIM_ValueChanged(idx, value);
            }
        }
        public void SetCH_Cooling_PWI(int idx, float value)
        {
            if (CH_Cooling_PWI.Length <= idx)
                return;

            if (CH_Cooling_PWI[idx] != value)
            {
                CH_Cooling_PWI[idx] = value;
                OnCH_Cooling_PWI_ValueChanged(idx, value);
            }
        }
        public void SetCH_Cooling_SLP(int idx, float value)
        {
            if (CH_Cooling_SLP.Length <= idx)
                return;

            if (CH_Cooling_SLP[idx] != value)
            {
                CH_Cooling_SLP[idx] = value;
                OnCH_Cooling_SLP_ValueChanged(idx, value);
            }
        }

        public void SetCH_Reflow1_TIM(int idx, float value)
        {
            if (CH_Reflow1_TIM.Length <= idx)
                return;

            if (CH_Reflow1_TIM[idx] != value)
            {
                CH_Reflow1_TIM[idx] = value;
                OnCH_Reflow1_TIM_ValueChanged(idx, value);
            }
        }
        public void SetCH_Reflow1_PWI(int idx, float value)
        {
            if (CH_Reflow1_PWI.Length <= idx)
                return;

            if (CH_Reflow1_PWI[idx] != value)
            {
                CH_Reflow1_PWI[idx] = value;
                OnCH_Reflow1_PWI_ValueChanged(idx, value);
            }
        }
        public void SetCH_Reflow1_SLP(int idx, float value)
        {
            if (CH_Reflow1_SLP.Length <= idx)
                return;

            if (CH_Reflow1_SLP[idx] != value)
            {
                CH_Reflow1_SLP[idx] = value;
                OnCH_Reflow1_SLP_ValueChanged(idx, value);
            }
        }

        public void SetCH_Reflow2_TIM(int idx, float value)
        {
            if (CH_Reflow2_TIM.Length <= idx)
                return;

            if (CH_Reflow2_TIM[idx] != value)
            {
                CH_Reflow2_TIM[idx] = value;
                OnCH_Reflow2_TIM_ValueChanged(idx, value);
            }
        }
        public void SetCH_Reflow2_PWI(int idx, float value)
        {
            if (CH_Reflow2_PWI.Length <= idx)
                return;

            if (CH_Reflow2_PWI[idx] != value)
            {
                CH_Reflow2_PWI[idx] = value;
                OnCH_Reflow2_PWI_ValueChanged(idx, value);
            }
        }
        public void SetCH_Reflow2_SLP(int idx, float value)
        {
            if (CH_Reflow2_SLP.Length <= idx)
                return;

            if (CH_Reflow2_SLP[idx] != value)
            {
                CH_Reflow2_SLP[idx] = value;
                OnCH_Reflow2_SLP_ValueChanged(idx, value);
            }
        }

        public void SetCH_PeakTmp_TMP(int idx, float value)
        {
            if (CH_PeakTmp_TMP.Length <= idx)
                return;

            if (CH_PeakTmp_TMP[idx] != value)
            {
                CH_PeakTmp_TMP[idx] = value;
                OnCH_PeakTmp_TMP_ValueChanged(idx, value);
            }
        }
        public void SetCH_PeakTmp_PWI(int idx, float value)
        {
            if (CH_Reflow2_SLP.Length <= idx)
                return;

            if (CH_Reflow2_SLP[idx] != value)
            {
                CH_PeakTmp_PWI[idx] = value;
                OnCH_PeakTmp_PWI_ValueChanged(idx, value);
            }
        }
        #endregion

        #region SetTC
        public void SetTC_1stSoak_TIM(int idx, float value)
        {
            if (TC_1stSoak_TIM.Length <= idx)
                return;

            if (TC_1stSoak_TIM[idx] != value)
            {
                TC_1stSoak_TIM[idx] = value;
                OnTC_1stSoak_TIM_ValueChanged(idx, value);
            }
        }
        public void SetTC_1stSoak_PWI(int idx, float value)
        {
            if (TC_1stSoak_PWI.Length <= idx)
                return;

            if (TC_1stSoak_PWI[idx] != value)
            {
                TC_1stSoak_PWI[idx] = value;
                OnTC_1stSoak_PWI_ValueChanged(idx, value);
            }
        }
        public void SetTC_1stSoak_SLP(int idx, float value)
        {
            if (TC_1stSoak_SLP.Length <= idx)
                return;

            if (TC_1stSoak_SLP[idx] != value)
            {
                TC_1stSoak_SLP[idx] = value;
                OnTC_1stSoak_SLP_ValueChanged(idx, value);
            }
        }

        public void SetTC_2ndSoak_TIM(int idx, float value)
        {
            if (TC_2ndSoak_TIM.Length <= idx)
                return;

            if (TC_2ndSoak_TIM[idx] != value)
            {
                TC_2ndSoak_TIM[idx] = value;
                OnTC_2ndSoak_TIM_ValueChanged(idx, value);
            }
        }
        public void SetTC_2ndSoak_PWI(int idx, float value)
        {
            if (TC_2ndSoak_PWI.Length <= idx)
                return;

            if (TC_2ndSoak_PWI[idx] != value)
            {
                TC_2ndSoak_PWI[idx] = value;
                OnTC_2ndSoak_PWI_ValueChanged(idx, value);
            }
        }
        public void SetTC_2ndSoak_SLP(int idx, float value)
        {
            if (CH_1stSoak_TIM.Length <= idx)
                return;

            if (TC_2ndSoak_SLP[idx] != value)
            {
                TC_2ndSoak_SLP[idx] = value;
                OnTC_2ndSoak_SLP_ValueChanged(idx, value);
            }
        }

        public void SetTC_Cooling_TIM(int idx, float value)
        {
            if (TC_Cooling_TIM.Length <= idx)
                return;

            if (TC_Cooling_TIM[idx] != value)
            {
                TC_Cooling_TIM[idx] = value;
                OnTC_Cooling_TIM_ValueChanged(idx, value);
            }
        }
        public void SetTC_Cooling_PWI(int idx, float value)
        {
            if (TC_Cooling_PWI.Length <= idx)
                return;

            if (TC_Cooling_PWI[idx] != value)
            {
                TC_Cooling_PWI[idx] = value;
                OnTC_Cooling_PWI_ValueChanged(idx, value);
            }
        }
        public void SetTC_Cooling_SLP(int idx, float value)
        {
            if (TC_Cooling_SLP.Length <= idx)
                return;

            if (TC_Cooling_SLP[idx] != value)
            {
                TC_Cooling_SLP[idx] = value;
                OnTC_Cooling_SLP_ValueChanged(idx, value);
            }
        }

        public void SetTC_Reflow1_TIM(int idx, float value)
        {
            if (TC_Reflow1_TIM.Length <= idx)
                return;

            if (TC_Reflow1_TIM[idx] != value)
            {
                TC_Reflow1_TIM[idx] = value;
                OnTC_Reflow1_TIM_ValueChanged(idx, value);
            }
        }
        public void SetTC_Reflow1_PWI(int idx, float value)
        {
            if (TC_Reflow1_PWI.Length <= idx)
                return;

            if (TC_Reflow1_PWI[idx] != value)
            {
                TC_Reflow1_PWI[idx] = value;
                OnTC_Reflow1_PWI_ValueChanged(idx, value);
            }
        }
        public void SetTC_Reflow1_SLP(int idx, float value)
        {
            if (TC_Reflow1_SLP.Length <= idx)
                return;

            if (TC_Reflow1_SLP[idx] != value)
            {
                TC_Reflow1_SLP[idx] = value;
                OnTC_Reflow1_SLP_ValueChanged(idx, value);
            }
        }

        public void SetTC_Reflow2_TIM(int idx, float value)
        {
            if (TC_Reflow2_TIM.Length <= idx)
                return;

            if (TC_Reflow2_TIM[idx] != value)
            {
                TC_Reflow2_TIM[idx] = value;
                OnTC_Reflow2_TIM_ValueChanged(idx, value);
            }
        }
        public void SetTC_Reflow2_PWI(int idx, float value)
        {
            if (TC_Reflow2_PWI.Length <= idx)
                return;

            if (TC_Reflow2_PWI[idx] != value)
            {
                TC_Reflow2_PWI[idx] = value;
                OnTC_Reflow2_PWI_ValueChanged(idx, value);
            }
        }
        public void SetTC_Reflow2_SLP(int idx, float value)
        {
            if (TC_Reflow2_SLP.Length <= idx)
                return;

            if (TC_Reflow2_SLP[idx] != value)
            {
                TC_Reflow2_SLP[idx] = value;
                OnTC_Reflow2_SLP_ValueChanged(idx, value);
            }
        }

        public void SetTC_PeakTmp_TMP(int idx, float value)
        {
            if (TC_PeakTmp_TMP.Length <= idx)
                return;

            if (TC_PeakTmp_TMP[idx] != value)
            {
                TC_PeakTmp_TMP[idx] = value;
                OnTC_PeakTmp_TMP_ValueChanged(idx, value);
            }
        }
        public void SetTC_PeakTmp_PWI(int idx, float value)
        {
            if (TC_PeakTmp_PWI.Length <= idx)
                return;

            if (TC_PeakTmp_PWI[idx] != value)
            {
                TC_PeakTmp_PWI[idx] = value;
                OnTC_PeakTmp_PWI_ValueChanged(idx, value);
            }
        }
        #endregion
    }
    public partial class RTPM
    {
        public event TEvent<int, float> RealSensor_ValueChanged;
        protected virtual void OnRealSensor_ValueChanged(int index, float value)
        {
            RealSensor_ValueChanged?.BeginInvoke(this, index, value, new AsyncCallback(RealSensorValueChangedCallback), null);
        }
        private void RealSensorValueChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<int, float>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #region SV Events
        public event TEvent<float, float> SV_1stSoak_TMP_ValueChanged;
        public event TEvent<float, float> SV_1stSoak_TIM_ValueChanged;
        public event TEvent<float, float> SV_1stSoak_SLP_ValueChanged;

        public event TEvent<float, float> SV_2ndSoak_TMP_ValueChanged;
        public event TEvent<float, float> SV_2ndSoak_TIM_ValueChanged;
        public event TEvent<float, float> SV_2ndSoak_SLP_ValueChanged;

        public event TEvent<float, float> SV_Cooling_TMP_ValueChanged;
        public event TEvent<float, float> SV_Cooling_TIM_ValueChanged;
        public event TEvent<float, float> SV_Cooling_SLP_ValueChanged;

        public event TEvent<float, float> SV_Reflow1_TMP_ValueChanged;
        public event TEvent<float, float> SV_Reflow1_TIM_ValueChanged;

        public event TEvent<float, float> SV_Reflow2_TMP_ValueChanged;
        public event TEvent<float, float> SV_Reflow2_TIM_ValueChanged;

        public event TEvent<float, float> SV_PeakTmp_TMP_ValueChanged;

        protected virtual void OnSV_1stSoak_TMP_ValueChanged(float lcl, float ucl)
        {
            SV_1stSoak_TMP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_1stSoak_SLP_ValueChanged(float lcl, float ucl)
        {
            SV_1stSoak_SLP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_1stSoak_TIM_ValueChanged(float lcl, float ucl)
        {
            SV_1stSoak_TIM_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_2ndSoak_TMP_ValueChanged(float lcl, float ucl)
        {
            SV_2ndSoak_TMP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_2ndSoak_SLP_ValueChanged(float lcl, float ucl)
        {
            SV_2ndSoak_SLP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_2ndSoak_TIM_ValueChanged(float lcl, float ucl)
        {
            SV_2ndSoak_TIM_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_Cooling_TMP_ValueChanged(float lcl, float ucl)
        {
            SV_Cooling_TMP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_Cooling_SLP_ValueChanged(float lcl, float ucl)
        {
            SV_Cooling_SLP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_Cooling_TIM_ValueChanged(float lcl, float ucl)
        {
            SV_Cooling_TIM_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_Reflow1_TMP_ValueChanged(float lcl, float ucl)
        {
            SV_Reflow1_TMP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_Reflow1_TIM_ValueChanged(float lcl, float ucl)
        {
            SV_Reflow1_TIM_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_Reflow2_TMP_ValueChanged(float lcl, float ucl)
        {
            SV_Reflow2_TMP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_Reflow2_TIM_ValueChanged(float lcl, float ucl)
        {
            SV_Reflow2_TIM_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_PeakTmp_TMP_ValueChanged(float lcl, float ucl)
        {
            SV_PeakTmp_TMP_ValueChanged?.BeginInvoke(this, lcl, ucl, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<float, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        #endregion

        #region CH Events
        public event TEvent<int, float> CH_1stSoak_TIM_ValueChanged;
        public event TEvent<int, float> CH_1stSoak_PWI_ValueChanged;
        public event TEvent<int, float> CH_1stSoak_SLP_ValueChanged;

        public event TEvent<int, float> CH_2ndSoak_TIM_ValueChanged;
        public event TEvent<int, float> CH_2ndSoak_PWI_ValueChanged;
        public event TEvent<int, float> CH_2ndSoak_SLP_ValueChanged;

        public event TEvent<int, float> CH_Cooling_TIM_ValueChanged;
        public event TEvent<int, float> CH_Cooling_PWI_ValueChanged;
        public event TEvent<int, float> CH_Cooling_SLP_ValueChanged;

        public event TEvent<int, float> CH_Reflow1_TIM_ValueChanged;
        public event TEvent<int, float> CH_Reflow1_PWI_ValueChanged;
        public event TEvent<int, float> CH_Reflow1_SLP_ValueChanged;

        public event TEvent<int, float> CH_Reflow2_TIM_ValueChanged;
        public event TEvent<int, float> CH_Reflow2_PWI_ValueChanged;
        public event TEvent<int, float> CH_Reflow2_SLP_ValueChanged;

        public event TEvent<int, float> CH_PeakTmp_TMP_ValueChanged;
        public event TEvent<int, float> CH_PeakTmp_PWI_ValueChanged;

        protected virtual void OnCH_1stSoak_TIM_ValueChanged(int idx, float value)
        {
            CH_1stSoak_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_1stSoak_PWI_ValueChanged(int idx, float value)
        {
            CH_1stSoak_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_1stSoak_SLP_ValueChanged(int idx, float value)
        {
            CH_1stSoak_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_2ndSoak_TIM_ValueChanged(int idx, float value)
        {
            CH_2ndSoak_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_2ndSoak_PWI_ValueChanged(int idx, float value)
        {
            CH_2ndSoak_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_2ndSoak_SLP_ValueChanged(int idx, float value)
        {
            CH_2ndSoak_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Cooling_TIM_ValueChanged(int idx, float value)
        {
            CH_Cooling_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Cooling_PWI_ValueChanged(int idx, float value)
        {
            CH_Cooling_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Cooling_SLP_ValueChanged(int idx, float value)
        {
            CH_Cooling_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Reflow1_TIM_ValueChanged(int idx, float value)
        {
            CH_Reflow1_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Reflow1_PWI_ValueChanged(int idx, float value)
        {
            CH_Reflow1_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Reflow1_SLP_ValueChanged(int idx, float value)
        {
            CH_Reflow1_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Reflow2_TIM_ValueChanged(int idx, float value)
        {
            CH_Reflow2_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Reflow2_PWI_ValueChanged(int idx, float value)
        {
            CH_Reflow2_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_Reflow2_SLP_ValueChanged(int idx, float value)
        {
            CH_Reflow2_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_PeakTmp_TMP_ValueChanged(int idx, float value)
        {
            CH_PeakTmp_TMP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnCH_PeakTmp_PWI_ValueChanged(int idx, float value)
        {
            CH_PeakTmp_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        #endregion

        #region TC Events
        public event TEvent<int, float> TC_PreHeat_TIM_ValueChanged;
        public event TEvent<int, float> TC_PreHeat_PWI_ValueChanged;
        public event TEvent<int, float> TC_PreHeat_SLP_ValueChanged;

        public event TEvent<int, float> TC_Soaking_TIM_ValueChanged;
        public event TEvent<int, float> TC_Soaking_PWI_ValueChanged;
        public event TEvent<int, float> TC_Soaking_SLP_ValueChanged;

        public event TEvent<int, float> TC_RampUp_TIM_ValueChanged;
        public event TEvent<int, float> TC_RampUp_PWI_ValueChanged;
        public event TEvent<int, float> TC_RampUp_SLP_ValueChanged;

        public event TEvent<int, float> TC_Reflow_TIM_ValueChanged;
        public event TEvent<int, float> TC_Reflow_PWI_ValueChanged;
        public event TEvent<int, float> TC_Reflow_SLP_ValueChanged;

        public event TEvent<int, float> TC_PeakTmp_TMP_ValueChanged;
        public event TEvent<int, float> TC_PeakTmp_PWI_ValueChanged;

        public event TEvent<int, float> TC_Cooling_TIM_ValueChanged;
        public event TEvent<int, float> TC_Cooling_PWI_ValueChanged;
        public event TEvent<int, float> TC_Cooling_SLP_ValueChanged;

        protected virtual void OnTC_1stSoak_TIM_ValueChanged(int idx, float value)
        {
            TC_PreHeat_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_1stSoak_PWI_ValueChanged(int idx, float value)
        {
            TC_PreHeat_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_1stSoak_SLP_ValueChanged(int idx, float value)
        {
            TC_PreHeat_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        protected virtual void OnTC_2ndSoak_TIM_ValueChanged(int idx, float value)
        {
            TC_RampUp_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_2ndSoak_PWI_ValueChanged(int idx, float value)
        {
            TC_RampUp_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_2ndSoak_SLP_ValueChanged(int idx, float value)
        {
            TC_RampUp_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        protected virtual void OnTC_Cooling_TIM_ValueChanged(int idx, float value)
        {
            TC_Cooling_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_Cooling_PWI_ValueChanged(int idx, float value)
        {
            TC_Cooling_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_Cooling_SLP_ValueChanged(int idx, float value)
        {
            TC_Cooling_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        protected virtual void OnTC_Reflow1_TIM_ValueChanged(int idx, float value)
        {
            TC_Soaking_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_Reflow1_PWI_ValueChanged(int idx, float value)
        {
            TC_Soaking_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_Reflow1_SLP_ValueChanged(int idx, float value)
        {
            TC_Soaking_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        protected virtual void OnTC_Reflow2_TIM_ValueChanged(int idx, float value)
        {
            TC_Reflow_TIM_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_Reflow2_PWI_ValueChanged(int idx, float value)
        {
            TC_Reflow_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_Reflow2_SLP_ValueChanged(int idx, float value)
        {
            TC_Reflow_SLP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        protected virtual void OnTC_PeakTmp_TMP_ValueChanged(int idx, float value)
        {
            TC_PeakTmp_TMP_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnTC_PeakTmp_PWI_ValueChanged(int idx, float value)
        {
            TC_PeakTmp_PWI_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        #endregion
    }
    public partial class RTPM
    {
        private static RTPM rtpm;
        private static object locker = new object();

        public static RTPM Get()
        {
            if (rtpm == null)
            {
                lock (locker)
                {
                    rtpm = new RTPM();
                }
            }
            return rtpm;
        }
    }
}
