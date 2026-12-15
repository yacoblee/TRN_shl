using GEM2;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;


namespace SKH_ICN_2F_N70E103M
{
    public partial class GemProtocol
    {
        private void RF_JobFileCreated(object s, string filePath)
        {
            Debugs.Get.SKHICN2.Info(new { filePath });

            SendS6F11_RecipeSave(filePath.GetFileNameNoExt());

            SendS6F11_RecipeCreate(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileSelected(object s, string filePath)
        {
            Debugs.Get.SKHICN2.Info(new { filePath });

            //SendEvent_RecipeSelect(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileChangedByUser(object s, string filePath)
        {
            Debugs.Get.SKHICN2.Info(new { filePath });

            SendS6F11_RecipeSelect(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileChangedByComm(object s, string filePath)
        {
            Debugs.Get.SKHICN2.Info(new { filePath });

            SendS6F11_RecipeSelect(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileDeletedByUser(object s, string filePath)
        {
            Debugs.Get.SKHICN2.Info(new { filePath });

            SendS6F11_RecipeDelete(filePath.GetFileNameNoExt());
        }

        private void RF_AlarmStateChanged(object s, int id, bool isAlarmed, string text)
        {

            if (_isAlarmed != isAlarmed)
            {
                _isAlarmed = isAlarmed;
                Debugs.Get.SKHICN2.Info(new { id, isAlarmed, text });

                var alid = 9000 + id;
                SendS5F1_AlarmReport(alid, isAlarmed);

                if (isAlarmed)
                {
                    SendS6F11_AlarmSet(isAlarmed, alid, text);
                }

                SendS6F11_EqpStatusChange();
            }
        }

        private void RF_PcbLoaded(object s, PCBInfo pcb)
        {
            Debugs.Get.SKHICN2.Info(new { pcb = pcb.ToJson() });

            SetSVValue_PcbIDList();
        }

        private void RF_PcbUnloaded(object s, PCBInfo pcb)
        {
            if (pcb.BoardInfo == null)
            {
                Debugs.Get.SKHICN2.Error("Pcb Info is empty.");
                return;
            }

            Debugs.Get.SKHICN2.Info(new { pcb = pcb.ToJson() });

            SetSVValue_PcbIDList();

            var info = pcb.BoardInfo as PcbLoadConfirmInfo;
            var laneNo = pcb.LaneNo;
            var pcbId = info.PcbId;
            var lotId = info.LotId;
            var now = DateTime.Now;
            if (!_is1stPcbUnloaded)
            {
                _is1stPcbUnloaded = true;
                _preUnloadedPCBTime = now;
            }
            var diff = now - _preUnloadedPCBTime;
            _preUnloadedPCBTime = now;
            var tactTime = diff.ToString("hh':'mm':'ss");
            var cycleTime = pcb.ElapsedTime.ToString("hh':'mm':'ss");

            SendS6F11_PcbUnload(laneNo, pcbId, lotId, tactTime, cycleTime);

            var kicDataTime = DateTime.Now.ToString("HH:mm:ss");

            SendS6F11_KicUnload(pcbId, lotId, kicDataTime);
        }

        private async void RF_StandbyChanged(object s, bool isStandby)
        {
            await Task.Run(() =>
            {
                SendS6F11_EqpStatusChange();

                Debugs.Get.SKHICN2.Info(new { _rf.Pv.IsReflowStandby });
                if (_rf.Pv.IsReflowStandby)
                {
                    if (_doPcbLoadRestart1)
                    {
                        Debugs.Get.SKHICN2.Info(new { _doPcbLoadRestart1 });
                        _doPcbLoadRestart1 = false;

                        Debugs.Get.SKHICN2.Info("RESCAN 1");
                        RescanBarcode?.Invoke(this, Lane.Lane1);
                    }
                    if (_doPcbLoadRestart2)
                    {
                        Debugs.Get.SKHICN2.Info(new { _doPcbLoadRestart2 });
                        _doPcbLoadRestart2 = false;

                        Debugs.Get.SKHICN2.Info("RESCAN 2");
                        RescanBarcode?.Invoke(this, Lane.Lane2);
                    }
                }

                Debugs.Get.SKHICN2.Info(new { D6132_B04_IO1604 = _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(4) });
                if (_rf.Pv.IsReflowStandby && _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(4))
                {
                    Debugs.Get.SKHICN2.Info("RESCAN 1");
                    RescanBarcode?.Invoke(this, Lane.Lane1);
                }
                Debugs.Get.SKHICN2.Info(new { D6132_B05_IO1605 = _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(5) });
                if (_rf.Pv.IsReflowStandby && _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(5))
                {
                    Debugs.Get.SKHICN2.Info("RESCAN 2");
                    RescanBarcode?.Invoke(this, Lane.Lane2);
                }
            });
        }

        private async void Ev_IO1604Changed(bool bit)
        {
            await Task.Run(() =>
            {
                if (bit)
                {
                    Debugs.Get.SKHICN2.Info(new { _rf.Pv.IsReflowStandby, bit });
                    if (_rf.Pv.IsReflowStandby && bit)
                    {
                        Debugs.Get.SKHICN2.Info("RESCAN 1");
                        RescanBarcode?.Invoke(this, Lane.Lane1);
                    }
                }
            });
        }

        private async void Ev_IO1605Changed(bool bit)
        {
            await Task.Run(() =>
            {
                if (bit)
                {
                    Debugs.Get.SKHICN2.Info(new { _rf.Pv.IsReflowStandby, bit });
                    if (_rf.Pv.IsReflowStandby && bit)
                    {
                        Debugs.Get.SKHICN2.Info("RESCAN 2");
                        RescanBarcode?.Invoke(this, Lane.Lane2);
                    }
                }
            });
        }

        private void RF_RtpmPvCooling_SlopeValueChanged(object s, int ch, float slope)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, slope });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1CoolingSlope, slope.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2CoolingSlope, slope.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3CoolingSlope, slope.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4CoolingSlope, slope.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5CoolingSlope, slope.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6CoolingSlope, slope.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvCooling_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, pwi });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1CoolingPwi, pwi.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2CoolingPwi, pwi.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3CoolingPwi, pwi.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4CoolingPwi, pwi.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5CoolingPwi, pwi.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6CoolingPwi, pwi.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvPeakTmp_TempValueChanged(object s, int ch, float temp)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, temp });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1PeakTemp, temp.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2PeakTemp, temp.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3PeakTemp, temp.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4PeakTemp, temp.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5PeakTemp, temp.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6PeakTemp, temp.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvPeakTmp_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, pwi });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1PeakPwi, pwi.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2PeakPwi, pwi.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3PeakPwi, pwi.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4PeakPwi, pwi.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5PeakPwi, pwi.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6PeakPwi, pwi.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvReflow_TimeValueChanged(object s, int ch, float time)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, time });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1ReflowTime, time.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2ReflowTime, time.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3ReflowTime, time.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4ReflowTime, time.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5ReflowTime, time.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6ReflowTime, time.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvReflow_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, pwi });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1ReflowPwi, pwi.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2ReflowPwi, pwi.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3ReflowPwi, pwi.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4ReflowPwi, pwi.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5ReflowPwi, pwi.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6ReflowPwi, pwi.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvRampUp_SlopeValueChanged(object s, int ch, float slope)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, slope });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1RampUpSlope, slope.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2RampUpSlope, slope.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3RampUpSlope, slope.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4RampUpSlope, slope.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5RampUpSlope, slope.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6RampUpSlope, slope.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvRampUp_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, pwi });
            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1RampUpPwi, pwi.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2RampUpPwi, pwi.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3RampUpPwi, pwi.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4RampUpPwi, pwi.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5RampUpPwi, pwi.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6RampUpPwi, pwi.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvSoaking_TimeValueChanged(object s, int ch, float time)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, time });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1SoakingTime, time.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2SoakingTime, time.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3SoakingTime, time.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4SoakingTime, time.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5SoakingTime, time.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6SoakingTime, time.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvSoaking_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, pwi });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1SoakingPwi, pwi.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2SoakingPwi, pwi.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3SoakingPwi, pwi.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4SoakingPwi, pwi.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5SoakingPwi, pwi.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6SoakingPwi, pwi.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvPreheat_SlopeValueChanged(object s, int ch, float slope)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, slope });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1PreHeatSlope, slope.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2PreHeatSlope, slope.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3PreHeatSlope, slope.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4PreHeatSlope, slope.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5PreHeatSlope, slope.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6PreHeatSlope, slope.ToString("0.00")); break;
            }
        }

        private void RF_RtpmPvPreheat_PwiValueChanged(object s, int ch, float pwi)
        {
            Debugs.Get.SKHICN2Data.Info(new { ch, pwi });

            switch (ch)
            {
                case 00: SetSvValue(Svid.Tc1PreHeatPwi, pwi.ToString("0.00")); break;
                case 01: SetSvValue(Svid.Tc2PreHeatPwi, pwi.ToString("0.00")); break;
                case 02: SetSvValue(Svid.Tc3PreHeatPwi, pwi.ToString("0.00")); break;
                case 03: SetSvValue(Svid.Tc4PreHeatPwi, pwi.ToString("0.00")); break;
                case 04: SetSvValue(Svid.Tc5PreHeatPwi, pwi.ToString("0.00")); break;
                case 05: SetSvValue(Svid.Tc6PreHeatPwi, pwi.ToString("0.00")); break;
            }
        }

        private void RF_RpmsPvChanged(object s, int id, decimal val)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, val });

            switch (id)
            {
                case 00: SetSvValue(Svid.RpmsTopPv01, val.ToString("0")); break;
                case 01: SetSvValue(Svid.RpmsTopPv02, val.ToString("0")); break;
                case 02: SetSvValue(Svid.RpmsTopPv03, val.ToString("0")); break;
                case 03: SetSvValue(Svid.RpmsTopPv04, val.ToString("0")); break;
                case 04: SetSvValue(Svid.RpmsTopPv05, val.ToString("0")); break;
                case 05: SetSvValue(Svid.RpmsTopPv06, val.ToString("0")); break;
                case 06: SetSvValue(Svid.RpmsTopPv07, val.ToString("0")); break;
                case 07: SetSvValue(Svid.RpmsTopPv08, val.ToString("0")); break;
                case 08: SetSvValue(Svid.RpmsTopPv09, val.ToString("0")); break;
                case 09: SetSvValue(Svid.RpmsTopPv10, val.ToString("0")); break;

                case 10: SetSvValue(Svid.RpmsBotPv01, val.ToString("0")); break;
                case 11: SetSvValue(Svid.RpmsBotPv02, val.ToString("0")); break;
                case 12: SetSvValue(Svid.RpmsBotPv03, val.ToString("0")); break;
                case 13: SetSvValue(Svid.RpmsBotPv04, val.ToString("0")); break;
                case 14: SetSvValue(Svid.RpmsBotPv05, val.ToString("0")); break;
                case 15: SetSvValue(Svid.RpmsBotPv06, val.ToString("0")); break;
                case 16: SetSvValue(Svid.RpmsBotPv07, val.ToString("0")); break;
                case 17: SetSvValue(Svid.RpmsBotPv08, val.ToString("0")); break;
                case 18: SetSvValue(Svid.RpmsBotPv09, val.ToString("0")); break;
                case 19: SetSvValue(Svid.RpmsBotPv10, val.ToString("0")); break;

                case 20: SetSvValue(Svid.RpmsCoolPv1, val.ToString("0")); break;
                case 21: SetSvValue(Svid.RpmsCoolPv2, val.ToString("0")); break;
                case 22: SetSvValue(Svid.RpmsCoolPv3, val.ToString("0")); break;
            }
        }

        private void RF_RtpmSensorChanged(object s, int id, float val)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, val });

            switch (id)
            {
                case 00: SetSvValue(Svid.RtpmPv01, val.ToString("0")); break;
                case 01: SetSvValue(Svid.RtpmPv02, val.ToString("0")); break;
                case 02: SetSvValue(Svid.RtpmPv03, val.ToString("0")); break;
                case 03: SetSvValue(Svid.RtpmPv04, val.ToString("0")); break;
                case 04: SetSvValue(Svid.RtpmPv05, val.ToString("0")); break;
                case 05: SetSvValue(Svid.RtpmPv06, val.ToString("0")); break;
                case 06: SetSvValue(Svid.RtpmPv07, val.ToString("0")); break;
                case 07: SetSvValue(Svid.RtpmPv08, val.ToString("0")); break;
                case 08: SetSvValue(Svid.RtpmPv09, val.ToString("0")); break;
                case 09: SetSvValue(Svid.RtpmPv10, val.ToString("0")); break;
                case 10: SetSvValue(Svid.RtpmPv11, val.ToString("0")); break;
                case 11: SetSvValue(Svid.RtpmPv12, val.ToString("0")); break;
                case 12: SetSvValue(Svid.RtpmPv13, val.ToString("0")); break;
                case 13: SetSvValue(Svid.RtpmPv14, val.ToString("0")); break;
                case 14: SetSvValue(Svid.RtpmPv15, val.ToString("0")); break;
                case 15: SetSvValue(Svid.RtpmPv16, val.ToString("0")); break;
                case 16: SetSvValue(Svid.RtpmPv17, val.ToString("0")); break;
                case 17: SetSvValue(Svid.RtpmPv18, val.ToString("0")); break;
                case 18: SetSvValue(Svid.RtpmPv19, val.ToString("0")); break;
                case 19: SetSvValue(Svid.RtpmPv20, val.ToString("0")); break;
            }
        }

        private void RF_RppmPvChanged(object s, int id, float val)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, val });

            switch (id)
            {
                case 00: SetSvValue(Svid.RppmPv01, val.ToString("0")); break;
                case 01: SetSvValue(Svid.RppmPv02, val.ToString("0")); break;
                case 02: SetSvValue(Svid.RppmPv03, val.ToString("0")); break;
                case 03: SetSvValue(Svid.RppmPv04, val.ToString("0")); break;
                case 04: SetSvValue(Svid.RppmPv05, val.ToString("0")); break;
                case 05: SetSvValue(Svid.RppmPv06, val.ToString("0")); break;
                case 06: SetSvValue(Svid.RppmPv07, val.ToString("0")); break;
                case 07: SetSvValue(Svid.RppmPv08, val.ToString("0")); break;
                case 08: SetSvValue(Svid.RppmPv09, val.ToString("0")); break;
                case 09: SetSvValue(Svid.RppmPv10, val.ToString("0")); break;
                case 10: SetSvValue(Svid.RppmPv11, val.ToString("0")); break;
                case 11: SetSvValue(Svid.RppmPv12, val.ToString("0")); break;
                case 12: SetSvValue(Svid.RppmPv13, val.ToString("0")); break;
                case 13: SetSvValue(Svid.RppmPv14, val.ToString("0")); break;
                case 14: SetSvValue(Svid.RppmPv15, val.ToString("0")); break;
                case 15: SetSvValue(Svid.RppmPv16, val.ToString("0")); break;
            }
        }

        private void RF_AirPvChanged(object s, float pre, float cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { pre, cur });

            SetSvValue(Svid.AirPv, cur.ToString("0"));
        }

        private void RF_CvwPvChanged(object s, int id, decimal pre, decimal cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.CvwPv1, cur.ToString("0.0")); break;
                case 1: SetSvValue(Svid.CvwPv2, cur.ToString("0.0")); break;
            }
        }

        private void RF_CvsPvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.CvsPv1, cur.ToString("0.0")); break;
                case 1: SetSvValue(Svid.CvsPv2, cur.ToString("0.0")); break;
            }
        }

        private void RF_BmsPvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.BmsPv1, cur.ToString("0")); break;
                case 1: SetSvValue(Svid.BmsPv2, cur.ToString("0")); break;
                case 2: SetSvValue(Svid.BmsPv3, cur.ToString("0")); break;
                case 3: SetSvValue(Svid.BmsPv4, cur.ToString("0")); break;
                case 4: SetSvValue(Svid.BmsPv5, cur.ToString("0")); break;
            }
        }

        private void RF_TmpPvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, pre, cur });

            switch (id)
            {
                case 00: SetSvValue(Svid.HeatTopPv01, cur.ToString("0")); break;
                case 01: SetSvValue(Svid.HeatTopPv02, cur.ToString("0")); break;
                case 02: SetSvValue(Svid.HeatTopPv03, cur.ToString("0")); break;
                case 03: SetSvValue(Svid.HeatTopPv04, cur.ToString("0")); break;
                case 04: SetSvValue(Svid.HeatTopPv05, cur.ToString("0")); break;
                case 05: SetSvValue(Svid.HeatTopPv06, cur.ToString("0")); break;
                case 06: SetSvValue(Svid.HeatTopPv07, cur.ToString("0")); break;
                case 07: SetSvValue(Svid.HeatTopPv08, cur.ToString("0")); break;
                case 08: SetSvValue(Svid.HeatTopPv09, cur.ToString("0")); break;
                case 09: SetSvValue(Svid.HeatTopPv10, cur.ToString("0")); break;

                case 10: SetSvValue(Svid.HeatBotPv01, cur.ToString("0")); break;
                case 11: SetSvValue(Svid.HeatBotPv02, cur.ToString("0")); break;
                case 12: SetSvValue(Svid.HeatBotPv03, cur.ToString("0")); break;
                case 13: SetSvValue(Svid.HeatBotPv04, cur.ToString("0")); break;
                case 14: SetSvValue(Svid.HeatBotPv05, cur.ToString("0")); break;
                case 15: SetSvValue(Svid.HeatBotPv06, cur.ToString("0")); break;
                case 16: SetSvValue(Svid.HeatBotPv07, cur.ToString("0")); break;
                case 17: SetSvValue(Svid.HeatBotPv08, cur.ToString("0")); break;
                case 18: SetSvValue(Svid.HeatBotPv09, cur.ToString("0")); break;
                case 19: SetSvValue(Svid.HeatBotPv10, cur.ToString("0")); break;

                case 20: SetSvValue(Svid.CoolPv1, cur.ToString("0")); break;
                case 21: SetSvValue(Svid.CoolPv2, cur.ToString("0")); break;
                case 22: SetSvValue(Svid.CoolPv3, cur.ToString("0")); break;

                case 23: SetSvValue(Svid.EntrancePv, cur.ToString("0")); break;
                case 24: SetSvValue(Svid.ExitPv, cur.ToString("0")); break;
            }
        }

        private void RF_AirSvChanged(object s, float pre, float cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { pre, cur });

            SetSvValue(Svid.AirSv, cur.ToString("0"));
        }

        private void RF_CvwSvChanged(object s, int id, decimal pre, decimal cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.CvwSv1, cur.ToString("0.0")); break;
                case 1: SetSvValue(Svid.CvwSv2, cur.ToString("0.0")); break;
            }
        }

        private void RF_CvsSvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.CvsSv1, cur.ToString("0.0")); break;
                case 1: SetSvValue(Svid.CvsSv2, cur.ToString("0.0")); break;
            }
        }

        private void RF_BmsSvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, pre, cur });

            switch (id)
            {
                case 0: SetSvValue(Svid.BmsSv1, cur.ToString("0")); break;
                case 1: SetSvValue(Svid.BmsSv2, cur.ToString("0")); break;
                case 2: SetSvValue(Svid.BmsSv3, cur.ToString("0")); break;
                case 3: SetSvValue(Svid.BmsSv4, cur.ToString("0")); break;
                case 4: SetSvValue(Svid.BmsSv5, cur.ToString("0")); break;
            }
        }

        private void RF_TmpSvChanged(object s, int id, float pre, float cur)
        {
            Debugs.Get.SKHICN2Data.Info(new { id, pre, cur });

            switch (id)
            {
                case 00: SetSvValue(Svid.HeatTopSv01, cur.ToString("0")); break;
                case 01: SetSvValue(Svid.HeatTopSv02, cur.ToString("0")); break;
                case 02: SetSvValue(Svid.HeatTopSv03, cur.ToString("0")); break;
                case 03: SetSvValue(Svid.HeatTopSv04, cur.ToString("0")); break;
                case 04: SetSvValue(Svid.HeatTopSv05, cur.ToString("0")); break;
                case 05: SetSvValue(Svid.HeatTopSv06, cur.ToString("0")); break;
                case 06: SetSvValue(Svid.HeatTopSv07, cur.ToString("0")); break;
                case 07: SetSvValue(Svid.HeatTopSv08, cur.ToString("0")); break;
                case 08: SetSvValue(Svid.HeatTopSv09, cur.ToString("0")); break;
                case 09: SetSvValue(Svid.HeatTopSv10, cur.ToString("0")); break;

                case 10: SetSvValue(Svid.HeatBotSv01, cur.ToString("0")); break;
                case 11: SetSvValue(Svid.HeatBotSv02, cur.ToString("0")); break;
                case 12: SetSvValue(Svid.HeatBotSv03, cur.ToString("0")); break;
                case 13: SetSvValue(Svid.HeatBotSv04, cur.ToString("0")); break;
                case 14: SetSvValue(Svid.HeatBotSv05, cur.ToString("0")); break;
                case 15: SetSvValue(Svid.HeatBotSv06, cur.ToString("0")); break;
                case 16: SetSvValue(Svid.HeatBotSv07, cur.ToString("0")); break;
                case 17: SetSvValue(Svid.HeatBotSv08, cur.ToString("0")); break;
                case 18: SetSvValue(Svid.HeatBotSv09, cur.ToString("0")); break;
                case 19: SetSvValue(Svid.HeatBotSv10, cur.ToString("0")); break;

                case 20: SetSvValue(Svid.CoolSv1, cur.ToString("0")); break;
                case 21: SetSvValue(Svid.CoolSv2, cur.ToString("0")); break;
                case 22: SetSvValue(Svid.CoolSv3, cur.ToString("0")); break;

                case 23: SetSvValue(Svid.EntranceSv, cur.ToString("0")); break;
                case 24: SetSvValue(Svid.ExitSv, cur.ToString("0")); break;
            }
        }

    }
}
