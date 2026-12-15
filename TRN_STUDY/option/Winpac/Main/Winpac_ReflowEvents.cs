using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using TsmReference;
using HSMS;
using System.Threading.Tasks;

namespace Winpac
{
    public partial class Winpac
    {
        private void UnregisterEvents()
        {
            //WinpacMainLog?.Info();

            reflowEvents.PcbLoaded -= ReflowEvents_PCB_Loaded;
            reflowEvents.PcbUnloaded -= ReflowEvents_PCB_Unloaded;

            reflowEvents.StandbyChanged -= ReflowEvents_EQ_StandbyChanged;
            reflowEvents.PcbExists -= ReflowEvents_EQ_PCB_Exists;

            //reflowEvents.PCB_BarcodeRead -= ReflowEvents_PCB_BarcodeRead;

            reflowEvents.JobFileSelected -= ReflowEvents_RCP_Changed;
            reflowEvents.JobFileCreated -= ReflowEvents_RCP_Created;
            reflowEvents.JobFileRevised -= ReflowEvents_RCP_Revised;

            reflowEvents.AlarmStateChanged -= ReflowEvents_ALM_StateChanged;
            reflowEvents.AlarmEnabledSettingChanged -= ReflowEvents_ALM_EnabledChanged;
            //PV
            reflowEvents.TmpPvChanged -= ReflowEvents_PV_TMP_ValueChanged;
            reflowEvents.BmsPvChanged -= ReflowEvents_PV_BMS_ValueChanged;
            reflowEvents.CvsPvChanged -= ReflowEvents_PV_CVS_ValueChanged;
            reflowEvents.AirPvChanged -= ReflowEvents_PV_PPM_ValueChanged;
            //SV
            reflowEvents.TmpSvChanged += ReflowEvents_SV_TMP_ValueChanged;
            reflowEvents.BmsSvChanged += ReflowEvents_SV_BMS_ValueChanged;
            reflowEvents.CvsSvChanged += ReflowEvents_SV_CVS_ValueChanged;
            reflowEvents.AirSvChanged += ReflowEvents_SV_PPM_ValueChanged;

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
            //WinpacMainLog?.Info();

            reflowEvents.PcbLoaded += ReflowEvents_PCB_Loaded;
            reflowEvents.PcbUnloaded += ReflowEvents_PCB_Unloaded;

            reflowEvents.StandbyChanged += ReflowEvents_EQ_StandbyChanged;
            reflowEvents.PcbExists += ReflowEvents_EQ_PCB_Exists;

            //reflowEvents.PCB_BarcodeRead += ReflowEvents_PCB_BarcodeRead;

            reflowEvents.JobFileSelected += ReflowEvents_RCP_Changed;
            reflowEvents.JobFileCreated += ReflowEvents_RCP_Created;
            reflowEvents.JobFileRevised += ReflowEvents_RCP_Revised;

            reflowEvents.AlarmStateChanged += ReflowEvents_ALM_StateChanged;
            reflowEvents.AlarmEnabledSettingChanged += ReflowEvents_ALM_EnabledChanged;

            //PV
            reflowEvents.TmpPvChanged += ReflowEvents_PV_TMP_ValueChanged;
            reflowEvents.BmsPvChanged += ReflowEvents_PV_BMS_ValueChanged;
            reflowEvents.CvsPvChanged += ReflowEvents_PV_CVS_ValueChanged;
            reflowEvents.AirPvChanged += ReflowEvents_PV_PPM_ValueChanged;
            //SV
            reflowEvents.TmpSvChanged += ReflowEvents_SV_TMP_ValueChanged;
            reflowEvents.BmsSvChanged += ReflowEvents_SV_BMS_ValueChanged;
            reflowEvents.CvsSvChanged += ReflowEvents_SV_CVS_ValueChanged;
            reflowEvents.AirSvChanged += ReflowEvents_SV_PPM_ValueChanged;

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

        private void ReflowEvents_RCP_Changed(object s, string filePath)
        {
            //WinpacMainLog?.Info($"{jobFileNameWithoutExt}");
            var jobFileNameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(filePath);
            jobFileNameWithoutExt += ".tsm";

            _RecipeFileName = jobFileNameWithoutExt;

            SetSVID(SVID.RECIPE_NAME, _RecipeFileName);
            SetSVID(SVID.PPID_SELECT, _RecipeFileName);

            SendCEID(CEID.RecipeSelect);
        }
        private void ReflowEvents_RCP_Revised(object s, string filePath)
        {
            //WinpacMainLog?.Info($"{jobFileNameWithoutExt}");


            var ppid = System.IO.Path.GetFileNameWithoutExtension(filePath) + ".tsm";

            SetSVID(SVID.PPID_SAVE, ppid);

            SendCEID(CEID.RecipeSave);
        }
        private void ReflowEvents_RCP_Created(object s, string filePath)
        {
            //WinpacMainLog?.Info($"{jobFileNameWithoutExt}");

            var ppid = System.IO.Path.GetFileNameWithoutExtension(filePath) + ".tsm";

            SetSVID(SVID.PPID_CREATE, ppid);

            SendCEID(CEID.RecipeCreate);
        }


        private void ReflowEvents_PCB_Loaded(object s, PCBInfo pcb)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action<object, PCBInfo>(ReflowEvents_PCB_Loaded), s, pcb);
            }
            else
            {
                //WinpacMainLog?.Info($"{lane}, {barcode}");
                var idx = pcb.LaneNo - 1;
                SetSVID(SVID.RECIPE_NAME, _RecipeFileName);
                SetSVID(SVID.IN_SUB_ID1 + idx, pcb.Barcode);
                SetSVID(SVID.IN_LANE_NO1 + idx, pcb.LaneNo);

                SendCEID(CEID.SubLoad1 + idx);
            }
        }
        private void ReflowEvents_PCB_Unloaded(object s, PCBInfo pcb)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(() => ReflowEvents_PCB_Unloaded(s, pcb)));
            }
            else
            {
                //WinpacMainLog?.Info($"{lane}, {barcode}");
                var idx = pcb.LaneNo - 1;
                SetSVID(SVID.RECIPE_NAME, _RecipeFileName);
                SetSVID(SVID.OUT_SUB_ID1 + idx, pcb.Barcode);
                SetSVID(SVID.OUT_LANE_NO1 + idx, pcb.LaneNo);

                SendCEID(CEID.SubUnload1 + idx);
            }
        }


        private void ReflowEvents_EQ_StandbyChanged(object s, bool standby)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new TEvent<bool>(ReflowEvents_EQ_StandbyChanged), s, standby);
            }
            else
            {
                //WinpacMainLog?.Info($"{standby}");
                PV.Get().EqpStandby = standby;
                OnEqpStatusChanged();
            }
        }
        private void ReflowEvents_EQ_PCB_Exists(object s, bool pcbExists)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new TEvent<bool>(ReflowEvents_EQ_PCB_Exists), s, pcbExists);
            }
            else
            {
                //WinpacMainLog?.Info($"{pcbExists}");
                PV.Get().PcbExists = pcbExists;
                OnEqpStatusChanged();
            }
        }


        private void ReflowEvents_ALM_EnabledChanged(object s, int alarmIndex, bool enable)
        {
            //WinpacMainLog?.Info($"{alarmIndex}, {enable}");

            //var alid = alarmIndex + 9000;
            //var aled = enable;
            //SetALED(alid, aled);
        }
        private void ReflowEvents_ALM_StateChanged(object s, int id, bool occurred, string altx)
        {
            //WinpacMainLog?.Info($"{id}, {occurred}, {altx}");

            var alid = id + 9000;
            PV.Get().AlarmState[id] = occurred;
            SendALID(alid, occurred);
        }

        // PV
        private void ReflowEvents_PV_TMP_ValueChanged(object s, int idx, float pre, float val)
        {
            SetSVID(1100 + idx, val);
        }
        private void ReflowEvents_PV_BMS_ValueChanged(object s, int idx, float pre, float val)
        {
            SetSVID(1200 + idx, val);
        }
        private void ReflowEvents_PV_CVS_ValueChanged(object s, int idx, float pre, float val)
        {
            SetSVID(1300 + idx, val);
        }
        private void ReflowEvents_PV_PPM_ValueChanged(object s, float pre, float val)
        {
            SetSVID(1400, val);
        }
        // SV
        private void ReflowEvents_SV_TMP_ValueChanged(object s, int idx, float pre, float val)
        {
            SetSVID(2100 + idx, val);
        }
        private void ReflowEvents_SV_BMS_ValueChanged(object s, int idx, float pre, float val)
        {
            SetSVID(2200 + idx, val);
        }
        private void ReflowEvents_SV_CVS_ValueChanged(object s, int idx, float pre, float val)
        {
            SetSVID(2300 + idx, val);
        }
        private void ReflowEvents_SV_PPM_ValueChanged(object s, float pre, float val)
        {
            SetSVID(2400, val);
        }
        // SCT
        private void ReflowEvents_PV_SCT_ValueChanged(object s, int idx, float val)
        {
            SetSVID(1500 + idx, val);
        }
        // RPPM
        private void ReflowEvents_RPPM_PPM_PV_Changed(object s, int idx, float val)
        {
            SetSVID(1600 + idx, val);
        }
        // RTPM
        private void ReflowEvents_RTPM_Sensor_PV(object s, int idx, float val)
        {
            SetSVID(1700 + idx, val);
        }

        #region RTPM CH
        private void ReflowEvents_RTPM_CH_1stSoakTIM(object s, int idx, float time)
        {
            SetSVID(1800 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_1stSoakPWI(object s, int idx, float pwi)
        {
            SetSVID(1801 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_CH_1stSoakSLP(object s, int idx, float slope)
        {
            SetSVID(1802 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_CH_PreHeatTIM(object s, int idx, float time)
        {
            SetSVID(1803 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_PreHeatPWI(object s, int idx, float pwi)
        {
            SetSVID(1804 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_CH_PreHeatSLP(object s, int idx, float slope)
        {
            SetSVID(1805 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_CH_2ndSoakTIM(object s, int idx, float time)
        {
            SetSVID(1806 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_2ndSoakPWI(object s, int idx, float pwi)
        {
            SetSVID(1807 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_CH_2ndSoakSLP(object s, int idx, float slope)
        {
            SetSVID(1808 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_CH_ReflowTIM(object s, int idx, float time)
        {
            SetSVID(1809 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_ReflowPWI(object s, int idx, float pwi)
        {
            SetSVID(1810 + idx * 16, pwi);
        }

        private void ReflowEvents_RTPM_CH_CoolingTIM(object s, int idx, float time)
        {
            SetSVID(1811 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_CH_CoolingPWI(object s, int idx, float pwi)
        {
            SetSVID(1812 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_CH_CoolingSLP(object s, int idx, float slope)
        {
            SetSVID(1813 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_CH_PeakTMP(object s, int idx, float temp)
        {
            SetSVID(1814 + idx * 16, temp);
        }
        private void ReflowEvents_RTPM_CH_PeakPWI(object s, int idx, float pwi)
        {
            SetSVID(1815 + idx * 16, pwi);
        }
        #endregion

        #region RTPM TC
        private void ReflowEvents_RTPM_TC_1stSoakTIM(object s, int idx, float time)
        {
            SetSVID(1900 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_1stSoakPWI(object s, int idx, float pwi)
        {
            SetSVID(1901 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_TC_1stSoakSLP(object s, int idx, float slope)
        {
            SetSVID(1902 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_TC_PreHeatTIM(object s, int idx, float time)
        {
            SetSVID(1903 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_PreHeatPWI(object s, int idx, float pwi)
        {
            SetSVID(1904 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_TC_PreHeatSLP(object s, int idx, float slope)
        {
            SetSVID(1905 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_TC_2ndSoakTIM(object s, int idx, float time)
        {
            SetSVID(1906 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_2ndSoakPWI(object s, int idx, float pwi)
        {
            SetSVID(1907 + idx * 16, pwi);
        }
        private void ReflowEvents_RTPM_TC_2ndSoakSLP(object s, int idx, float slope)
        {
            SetSVID(1908 + idx * 16, slope);
        }

        private void ReflowEvents_RTPM_TC_ReflowTIM(object s, int idx, float time)
        {
            SetSVID(1909 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_ReflowPWI(object s, int idx, float pwi)
        {
            SetSVID(1910 + idx * 16, pwi);
        }

        private void ReflowEvents_RTPM_TC_CoolingTIM(object s, int idx, float time)
        {
            SetSVID(1911 + idx * 16, time);
        }
        private void ReflowEvents_RTPM_TC_CoolingPWI(object s, int idx, float value)
        {
            SetSVID(1912 + idx * 16, value);
        }
        private void ReflowEvents_RTPM_TC_CoolingSLP(object s, int idx, float value)
        {
            SetSVID(1913 + idx * 16, value);
        }

        private void ReflowEvents_RTPM_TC_PeakTMP(object s, int idx, float value)
        {
            SetSVID(1914 + idx * 16, value);
        }
        private void ReflowEvents_RTPM_TC_PeakPWI(object s, int idx, float value)
        {
            SetSVID(1915 + idx * 16, value);
        }
        #endregion
    }
}
