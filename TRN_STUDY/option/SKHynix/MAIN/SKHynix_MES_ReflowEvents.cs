using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using HSMS;
using System.Threading.Tasks;

namespace SKHynix
{
    public partial class SKHynix_MES
    {
        private void UnregisterEvents()
        {
            reflowEvents.StandbyChanged -= ReflowEvents_EQP_StandbyChanged;

            reflowEvents.PcbExists -= ReflowEvents_PV_PCB_Exists;
            reflowEvents.PcbBarcodeRead -= ReflowEvents_PCB_BarcodeRead;
            reflowEvents.PcbLoaded -= ReflowEvents_PCB_Loaded;
            reflowEvents.PcbUnloaded -= ReflowEvents_PCB_Unloaded;

            reflowEvents.JobFileSelected -= ReflowEvents_RCP_Changed;

            reflowEvents.AlarmStateChanged -= ReflowEvents_ALM_StateChanged;
            reflowEvents.AlarmEnabledSettingChanged -= ReflowEvents_ALM_EnabledChanged;

            reflowEvents.TmpPvChanged -= ReflowEvents_PV_TMP_ValueChanged;
            reflowEvents.BmsPvChanged -= ReflowEvents_PV_BMS_ValueChanged;
            reflowEvents.CvsPvChanged -= ReflowEvents_PV_CVS_ValueChanged;
            reflowEvents.AirPvChanged -= ReflowEvents_PV_PPM_ValueChanged;

            reflowEvents.RtsmPvChanged -= ReflowEvents_PV_SCT_ValueChanged;

            reflowEvents.RppmPvChanged -= ReflowEvents_RPPM_PPM_PV_Changed;

            #region RTPM
            reflowEvents.RtpmSensorChanged -= ReflowEvents_RTPM_Sensor_PV;

            reflowEvents.RtpmSvRising1TimeValueChanged -= ReflowEvents_RTPM_CH_1stSoakTIM;
            reflowEvents.RtpmSvRising1PwiValueChanged -= ReflowEvents_RTPM_CH_1stSoakPWI;
            reflowEvents.RtpmSvRising1SlopeValueChanged -= ReflowEvents_RTPM_CH_1stSoakSLP;
            reflowEvents.RtpmSvRising2TimeValueChanged -= ReflowEvents_RTPM_CH_2ndSoakTIM;
            reflowEvents.RtpmSvRising2PwiValueChanged -= ReflowEvents_RTPM_CH_2ndSoakPWI;
            reflowEvents.RtpmSvRising2SlopeValueChanged -= ReflowEvents_RTPM_CH_2ndSoakSLP;
            reflowEvents.RtpmSvCoolingTimeValueChanged -= ReflowEvents_RTPM_CH_CoolingTIM;
            reflowEvents.RtpmSvCoolingPwiValueChanged -= ReflowEvents_RTPM_CH_CoolingPWI;
            reflowEvents.RtpmSvCoolingSlopeValueChanged -= ReflowEvents_RTPM_CH_CoolingSLP;
            reflowEvents.RtpmSvPreHeatTimeValueChanged -= ReflowEvents_RTPM_CH_PreHeatTIM;
            reflowEvents.RtpmSvPreHeatPwiValueChanged -= ReflowEvents_RTPM_CH_PreHeatPWI;
            reflowEvents.RtpmSvPreHeatSlopeValueChanged -= ReflowEvents_RTPM_CH_PreHeatSLP;
            reflowEvents.RtpmSvReflowTimeValueChanged -= ReflowEvents_RTPM_CH_ReflowTIM;
            reflowEvents.RtpmSvReflowPwiValueChanged -= ReflowEvents_RTPM_CH_ReflowPWI;
            reflowEvents.RtpmSvPeakTmpTempValueChanged -= ReflowEvents_RTPM_CH_PeakTMP;
            reflowEvents.RtpmSvPeakTmpPwiValueChanged -= ReflowEvents_RTPM_CH_PeakPWI;

            reflowEvents.RtpmPvPreheat_TimeValueChanged -= ReflowEvents_RTPM_TC_1stSoakTIM;
            reflowEvents.RtpmPvPreheat_PwiValueChanged -= ReflowEvents_RTPM_TC_1stSoakPWI;
            reflowEvents.RtpmPvPreheat_SlopeValueChanged -= ReflowEvents_RTPM_TC_1stSoakSLP;
            reflowEvents.RtpmPvRampUp_TimeValueChanged -= ReflowEvents_RTPM_TC_2ndSoakTIM;
            reflowEvents.RtpmPvRampUp_PwiValueChanged -= ReflowEvents_RTPM_TC_2ndSoakPWI;
            reflowEvents.RtpmPvRampUp_SlopeValueChanged -= ReflowEvents_RTPM_TC_2ndSoakSLP;
            reflowEvents.RtpmPvCooling_TimeValueChanged -= ReflowEvents_RTPM_TC_CoolingTIM;
            reflowEvents.RtpmPvCooling_PwiValueChanged -= ReflowEvents_RTPM_TC_CoolingPWI;
            reflowEvents.RtpmPvCooling_SlopeValueChanged -= ReflowEvents_RTPM_TC_CoolingSLP;
            reflowEvents.RtpmPvSoaking_TimeValueChanged -= ReflowEvents_RTPM_TC_PreHeatTIM;
            reflowEvents.RtpmPvSoaking_PwiValueChanged -= ReflowEvents_RTPM_TC_PreHeatPWI;
            reflowEvents.RtpmPvSoaking_SlopeValueChanged -= ReflowEvents_RTPM_TC_PreHeatSLP;
            reflowEvents.RtpmPvReflow_TimeValueChanged -= ReflowEvents_RTPM_TC_ReflowTIM;
            reflowEvents.RtpmPvReflow_PwiValueChanged -= ReflowEvents_RTPM_TC_ReflowPWI;
            reflowEvents.RtpmPvPeakTmp_TempValueChanged -= ReflowEvents_RTPM_TC_PeakTMP;
            reflowEvents.RtpmPvPeakTmp_PwiValueChanged -= ReflowEvents_RTPM_TC_PeakPWI;
            #endregion
        }

        private void RegisterEvents()
        {
            reflowEvents.StandbyChanged += ReflowEvents_EQP_StandbyChanged;

            reflowEvents.PcbExists += ReflowEvents_PV_PCB_Exists;
            reflowEvents.PcbBarcodeRead += ReflowEvents_PCB_BarcodeRead;
            reflowEvents.PcbLoaded += ReflowEvents_PCB_Loaded;
            reflowEvents.PcbUnloaded += ReflowEvents_PCB_Unloaded;

            reflowEvents.JobFileSelected += ReflowEvents_RCP_Changed;

            reflowEvents.AlarmStateChanged += ReflowEvents_ALM_StateChanged;
            reflowEvents.AlarmEnabledSettingChanged += ReflowEvents_ALM_EnabledChanged;

            reflowEvents.TmpPvChanged += ReflowEvents_PV_TMP_ValueChanged;
            reflowEvents.BmsPvChanged += ReflowEvents_PV_BMS_ValueChanged;
            reflowEvents.CvsPvChanged += ReflowEvents_PV_CVS_ValueChanged;
            reflowEvents.AirPvChanged += ReflowEvents_PV_PPM_ValueChanged;

            // SCT
            reflowEvents.RtsmPvChanged += ReflowEvents_PV_SCT_ValueChanged;

            // RPPM
            reflowEvents.RppmPvChanged += ReflowEvents_RPPM_PPM_PV_Changed;

            #region RTPM
            reflowEvents.RtpmSensorChanged += ReflowEvents_RTPM_Sensor_PV;

            reflowEvents.RtpmSvRising1TimeValueChanged += ReflowEvents_RTPM_CH_1stSoakTIM;
            reflowEvents.RtpmSvRising1PwiValueChanged += ReflowEvents_RTPM_CH_1stSoakPWI;
            reflowEvents.RtpmSvRising1SlopeValueChanged += ReflowEvents_RTPM_CH_1stSoakSLP;
            reflowEvents.RtpmSvRising2TimeValueChanged += ReflowEvents_RTPM_CH_2ndSoakTIM;
            reflowEvents.RtpmSvRising2PwiValueChanged += ReflowEvents_RTPM_CH_2ndSoakPWI;
            reflowEvents.RtpmSvRising2SlopeValueChanged += ReflowEvents_RTPM_CH_2ndSoakSLP;
            reflowEvents.RtpmSvCoolingTimeValueChanged += ReflowEvents_RTPM_CH_CoolingTIM;
            reflowEvents.RtpmSvCoolingPwiValueChanged += ReflowEvents_RTPM_CH_CoolingPWI;
            reflowEvents.RtpmSvCoolingSlopeValueChanged += ReflowEvents_RTPM_CH_CoolingSLP;
            reflowEvents.RtpmSvPreHeatTimeValueChanged += ReflowEvents_RTPM_CH_PreHeatTIM;
            reflowEvents.RtpmSvPreHeatPwiValueChanged += ReflowEvents_RTPM_CH_PreHeatPWI;
            reflowEvents.RtpmSvPreHeatSlopeValueChanged += ReflowEvents_RTPM_CH_PreHeatSLP;
            reflowEvents.RtpmSvReflowTimeValueChanged += ReflowEvents_RTPM_CH_ReflowTIM;
            reflowEvents.RtpmSvReflowPwiValueChanged += ReflowEvents_RTPM_CH_ReflowPWI;
            reflowEvents.RtpmSvPeakTmpTempValueChanged += ReflowEvents_RTPM_CH_PeakTMP;
            reflowEvents.RtpmSvPeakTmpPwiValueChanged += ReflowEvents_RTPM_CH_PeakPWI;

            reflowEvents.RtpmPvPreheat_TimeValueChanged += ReflowEvents_RTPM_TC_1stSoakTIM;
            reflowEvents.RtpmPvPreheat_PwiValueChanged += ReflowEvents_RTPM_TC_1stSoakPWI;
            reflowEvents.RtpmPvPreheat_SlopeValueChanged += ReflowEvents_RTPM_TC_1stSoakSLP;
            reflowEvents.RtpmPvRampUp_TimeValueChanged += ReflowEvents_RTPM_TC_2ndSoakTIM;
            reflowEvents.RtpmPvRampUp_PwiValueChanged += ReflowEvents_RTPM_TC_2ndSoakPWI;
            reflowEvents.RtpmPvRampUp_SlopeValueChanged += ReflowEvents_RTPM_TC_2ndSoakSLP;
            reflowEvents.RtpmPvCooling_TimeValueChanged += ReflowEvents_RTPM_TC_CoolingTIM;
            reflowEvents.RtpmPvCooling_PwiValueChanged += ReflowEvents_RTPM_TC_CoolingPWI;
            reflowEvents.RtpmPvCooling_SlopeValueChanged += ReflowEvents_RTPM_TC_CoolingSLP;
            reflowEvents.RtpmPvSoaking_TimeValueChanged += ReflowEvents_RTPM_TC_PreHeatTIM;
            reflowEvents.RtpmPvSoaking_PwiValueChanged += ReflowEvents_RTPM_TC_PreHeatPWI;
            reflowEvents.RtpmPvSoaking_SlopeValueChanged += ReflowEvents_RTPM_TC_PreHeatSLP;
            reflowEvents.RtpmPvReflow_TimeValueChanged += ReflowEvents_RTPM_TC_ReflowTIM;
            reflowEvents.RtpmPvReflow_PwiValueChanged += ReflowEvents_RTPM_TC_ReflowPWI;
            reflowEvents.RtpmPvPeakTmp_TempValueChanged += ReflowEvents_RTPM_TC_PeakTMP;
            reflowEvents.RtpmPvPeakTmp_PwiValueChanged += ReflowEvents_RTPM_TC_PeakPWI;
            #endregion
        }

        private void ReflowEvents_EQP_StandbyChanged(object s, bool standby)
        {
            PV.Get().EqpStandby = standby;
            CheckEqMode();
        }

        private void ReflowEvents_PV_PCB_Exists(object s, bool pcbExists)
        {
            PV.Get().PcbExists = pcbExists;
            CheckEqMode();
        }

        private void ReflowEvents_PCB_BarcodeRead(object s, int laneIndex, string barcode)
        {
            SVID_SetValue(1000 + laneIndex, laneIndex + 1);
            SVID_SetValue(1004 + laneIndex, barcode);

            SendEvent(1000 + laneIndex);
        }

        private void ReflowEvents_PCB_Loaded(object s, PCBInfo pcb)
        {
            CheckDummyMode();
        }

        private void ReflowEvents_PCB_Unloaded(object s, PCBInfo pcb)
        {
            SVID_SetValue(1010 + pcb.LaneNo - 1, pcb.LaneNo);
            SVID_SetValue(1014 + pcb.LaneNo - 1, pcb.Barcode);

            SendEvent(1004 + pcb.LaneNo - 1);
        }

        private void ReflowEvents_RCP_Changed(object s, string filePath)
        {
            var rcpName = System.IO.Path.GetFileNameWithoutExtension(filePath);
            PV.Get().RCP_NAME = rcpName;
            SVID_SetValue(1022, rcpName);

            SendEvent(CEID.RecipeSave);
        }

        private void ReflowEvents_ALM_EnabledChanged(object s, int alarmIndex, bool enable)
        {
            var alid = alarmIndex + 9000;
            var aled = enable;

            //ALED_SetValue( alid, aled );
        }

        private void ReflowEvents_ALM_StateChanged(object s, int id, bool occurred, string altx)
        {
            var alid = id + 9000;

            PV.Get().AlarmState[id] = occurred;

            ALCD_SetValue(alid, occurred);
        }

        // MMI
        private void ReflowEvents_PV_TMP_ValueChanged(object s, int idx, float pre, float val)
        {
            PV.Get().TMP[idx] = val;
            SVID_SetValue(1100 + idx, val);
        }

        private void ReflowEvents_PV_BMS_ValueChanged(object s, int idx, float pre, float val)
        {
            PV.Get().BMS[idx] = val;
            SVID_SetValue(1200 + idx, val);
        }

        private void ReflowEvents_PV_CVS_ValueChanged(object s, int idx, float pre, float val)
        {
            PV.Get().CVS[idx] = val;
            SVID_SetValue(1300 + idx, val);
        }

        private void ReflowEvents_PV_PPM_ValueChanged(object s, float pre, float val)
        {
            PV.Get().PPM = val;
            SVID_SetValue(1400, val);
        }

        // SCT
        private void ReflowEvents_PV_SCT_ValueChanged(object s, int idx, float val)
        {
            PV.Get().SUCTION_SPEED[idx] = val;
            SVID_SetValue(1500 + idx, val);
        }

        // RPPM
        private void ReflowEvents_RPPM_PPM_PV_Changed(object s, int idx, float val)
        {
            PV.Get().RPPM_PPM_PV[idx] = val;
            SVID_SetValue(1600 + idx, val);
        }

        // RTPM
        private void ReflowEvents_RTPM_Sensor_PV(object s, int idx, float val)
        {
            PV.Get().RTPM_Sensor_PV[idx] = val;
            SVID_SetValue(1700 + idx, val);
        }

        #region RTPM CH
        private void ReflowEvents_RTPM_CH_1stSoakTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_CH_1stSoakTIM[idx] = time;
            SVID_SetValue(1800 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_1stSoakPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_CH_1stSoakPWI[idx] = pwi;
            SVID_SetValue(1801 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_CH_1stSoakSLP(object s, int idx, float slope)
        {
            PV.Get().RTPM_CH_1stSoakSLP[idx] = slope;
            SVID_SetValue(1802 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_CH_PreHeatTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_CH_PreHeatingTIM[idx] = time;
            SVID_SetValue(1803 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_PreHeatPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_CH_PreHeatingPWI[idx] = pwi;
            SVID_SetValue(1804 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_CH_PreHeatSLP(object s, int idx, float slope)
        {
            PV.Get().RTPM_CH_PreHeatingSLP[idx] = slope;
            SVID_SetValue(1805 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_CH_2ndSoakTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_CH_2ndSoakTIM[idx] = time;
            SVID_SetValue(1806 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_2ndSoakPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_CH_2ndSoakPWI[idx] = pwi;
            SVID_SetValue(1807 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_CH_2ndSoakSLP(object s, int idx, float slope)
        {
            PV.Get().RTPM_CH_2ndSoakSLP[idx] = slope;
            SVID_SetValue(1808 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_CH_ReflowTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_CH_ReflowTIM[idx] = time;
            SVID_SetValue(1809 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_ReflowPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_CH_ReflowPWI[idx] = pwi;
            SVID_SetValue(1810 + idx * 16, pwi);
        }

        private void ReflowEvents_RTPM_CH_CoolingTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_CH_CoolingDownTIM[idx] = time;
            SVID_SetValue(1811 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_CoolingPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_CH_CoolingDownPWI[idx] = pwi;
            SVID_SetValue(1812 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_CH_CoolingSLP(object s, int idx, float slope)
        {
            PV.Get().RTPM_CH_CoolingDownSLP[idx] = slope;
            SVID_SetValue(1813 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_CH_PeakTMP(object s, int idx, float temp)
        {
            PV.Get().RTPM_CH_PeakTMP[idx] = temp;
            SVID_SetValue(1814 + idx * 16, temp);
        }
        private void ReflowEvents_RTPM_CH_PeakPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_CH_PeakPWI[idx] = pwi;
            SVID_SetValue(1815 + idx * 16, pwi);
        }
        #endregion

        #region RTPM TC
        private void ReflowEvents_RTPM_TC_1stSoakTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_TC_1stSoakTIM[idx] = time;
            SVID_SetValue(1900 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_1stSoakPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_TC_1stSoakPWI[idx] = pwi;
            SVID_SetValue(1901 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_TC_1stSoakSLP(object s, int idx, float slope)
        {
            PV.Get().RTPM_TC_1stSoakSLP[idx] = slope;
            SVID_SetValue(1902 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_TC_PreHeatTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_TC_PreHeatingTIM[idx] = time;
            SVID_SetValue(1903 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_PreHeatPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_TC_PreHeatingPWI[idx] = pwi;
            SVID_SetValue(1904 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_TC_PreHeatSLP(object s, int idx, float slope)
        {
            PV.Get().RTPM_TC_PreHeatingSLP[idx] = slope;
            SVID_SetValue(1905 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_TC_2ndSoakTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_TC_2ndSoakTIM[idx] = time;
            SVID_SetValue(1906 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_2ndSoakPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_TC_2ndSoakPWI[idx] = pwi;
            SVID_SetValue(1907 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_TC_2ndSoakSLP(object s, int idx, float slope)
        {
            PV.Get().RTPM_TC_2ndSoakSLP[idx] = slope;
            SVID_SetValue(1908 + idx * 16, slope);
        }
        private void ReflowEvents_RTPM_TC_ReflowTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_TC_ReflowTIM[idx] = time;
            SVID_SetValue(1909 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_ReflowPWI(object s, int idx, float pwi)
        {
            PV.Get().RTPM_TC_ReflowPWI[idx] = pwi;
            SVID_SetValue(1910 + idx * 16, pwi);
        }

        private void ReflowEvents_RTPM_TC_CoolingTIM(object s, int idx, float time)
        {
            PV.Get().RTPM_TC_CoolingDownTIM[idx] = time;
            SVID_SetValue(1911 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_CoolingPWI(object s, int idx, float value)
        {
            PV.Get().RTPM_TC_CoolingDownPWI[idx] = value;
            SVID_SetValue(1912 + idx * 16, value);
        }
        private void ReflowEvents_RTPM_TC_CoolingSLP(object s, int idx, float value)
        {
            PV.Get().RTPM_TC_CoolingDownSLP[idx] = value;
            SVID_SetValue(1913 + idx * 16, value);
        }

        private void ReflowEvents_RTPM_TC_PeakTMP(object s, int idx, float value)
        {
            PV.Get().RTPM_TC_PeakTMP[idx] = value;
            SVID_SetValue(1914 + idx * 16, value);
        }
        private void ReflowEvents_RTPM_TC_PeakPWI(object s, int idx, float value)
        {
            PV.Get().RTPM_TC_PeakPWI[idx] = value;
            SVID_SetValue(1915 + idx * 16, value);
        }
        #endregion
    }
}
