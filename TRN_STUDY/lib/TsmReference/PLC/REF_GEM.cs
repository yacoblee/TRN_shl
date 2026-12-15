using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public partial class REF
    {
        public static int GetALID( int index )
        {
            int alid = 0;
            if( index == 0 )
            {
                alid = (int)REF.ALID.EmergencyStop;
            }
            else if( index == 1 )
            {
                alid = (int)REF.ALID.ConveyorSpeedError;
            }
            else if( index == 2 )
            {
                alid = (int)REF.ALID.ConveyorWidthError;
            }
            else if( index == 4 )
            {
                alid = (int)REF.ALID.ThermalInverterError;
            }
            else if( index == 5 )
            {
                alid = (int)REF.ALID.PCBDropError;
            }
            else if( index == 6 )
            {
                alid = (int)REF.ALID.PCBStopError;
            }
            else if( index == 7 )
            {
                alid = (int)REF.ALID.TemperatureUpperLimitError;
            }
            else if( index == 8 )
            {
                alid = (int)REF.ALID.TemperatureLowerLimitError;
            }
            else if( index == 9 )
            {
                alid = (int)REF.ALID.CASensorError;
            }
            else if( index == 11 )
            {
                alid = (int)REF.ALID.BlowerFanOverHeat;
            }
            else if( index == 12 )
            {
                alid = (int)REF.ALID.CoverOpenError;
            }
            else if( index == 16 )
            {
                alid = (int)REF.ALID.N2PresureError;
            }
            else if( index == 18 )
            {
                alid = (int)REF.ALID.PerAndPPMError;
            }
            else if( index == 24 )
            {
                alid = (int)REF.ALID.InverterError;
            }
            else if( index == 27 )
            {
                alid = (int)REF.ALID.TemperatureUpperLimitAlarm;
            }
            else if( index == 28 )
            {
                alid = (int)REF.ALID.TemperatureLowerLimitAlarm;
            }
            else if( index == 29 )
            {
                alid = (int)REF.ALID.ChillerError;
            }
            else if( index == 30 )
            {
                alid = (int)REF.ALID.RTPMError;
            }
            return alid;
        }

        public static int STATE_UNKNOW = 0;
        public static int STATE_IDLE = 1;
        public static int STATE_READY = 2;
        public static int STATE_RUN = 3;
        public static int STATE_DOWN = 4;

        public enum ALID
        {
            EmergencyStop = 1,
            ConveyorSpeedError,
            ConveyorWidthError,
            ThermalInverterError,
            PCBDropError,
            PCBStopError,
            TemperatureUpperLimitError,
            TemperatureUpperLimitAlarm,
            TemperatureLowerLimitError,
            TemperatureLowerLimitAlarm,
            CASensorError,
            BlowerFanOverHeat,
            CoverOpenError,
            N2PresureError,
            PerAndPPMError,
            ChillerError,
            InverterError,
            RTPMError
        }

        public enum GEM_CEID
        {
            TowerLampStateChange = 800,
            ControlStateChange = 1001,
            EquipmentStateChange = 1002,
            ProcessStart = 1003,
            ProcessEnd = 1004,
            AlarmOccur = 1007,
            AlarmReset = 1008,
            MaterialReceived = 1076,
            MaterialRemoved = 1086,
            RECIPECHANGESTART = 1021,
            RECIPECHANGEEND = 1022,
            PARAMETERCHANGED = 1300,
        }

        public enum GEM_RPTID
        {
            TowerLampState = 800,
            BoardExtered = 10,
            BoardExited = 20
        }

        public enum GEM_SVID
        {
            CONTROLSTATE = 2001,
            PREVIOUSCONTROLSTATE = 2002,
            EQUIPMENTSTATE = 2003,
            PREVIOUSEQUIPMENTSTATE = 2004,

            PPID = 2010, // current job
            CLOCK = 2012,

            PcbInCount = 2021,
            PcbOutCount = 2022,

            FrontZonePV = 2101,
            Zone_1_TopPV,
            Zone_1_BottomPV,
            Zone_2_TopPV,
            Zone_2_BottomPV,
            Zone_3_TopPV,
            Zone_3_BottomPV,
            Zone_4_TopPV,
            Zone_4_BottomPV,
            Zone_5_TopPV,
            Zone_5_BottomPV,
            Zone_6_TopPV,
            Zone_6_BottomPV,
            Zone_7_TopPV,
            Zone_7_BottomPV,
            Zone_8_TopPV,
            Zone_8_BottomPV,
            Zone_9_TopPV,
            Zone_9_BottomPV,
            Zone_10_TopPV,
            Zone_10_BottomPV,
            Zone_11_TopPV,
            Zone_11_BottomPV,
            Zone_12_TopPV,
            Zone_12_BottomPV,

            CoolZone_1_PV = 2131,
            CoolZone_2_PV,
            CoolZone_3_PV,
            CoolZone_4_PV,

            BlowerFan_1_PV = 2141,
            BlowerFan_2_PV,
            BlowerFan_3_PV,
            BlowerFan_4_PV,
            BlowerFan_5_PV,

            ConveyorSpeed_1_PV = 2146,
            ConveyorWidth_1_PV = 2147,

            N2PPM_PV = 2150,

            OutSensorTempPV = 2151,
            ReflowTimePV,
            PeakTempPV,
            SoakTimePV,


            Profiler_1_Sensor = 2161,
            Profiler_2_Sensor,
            Profiler_3_Sensor,
            Profiler_4_Sensor,
            Profiler_5_Sensor,
            Profiler_6_Sensor,
            Profiler_7_Sensor,
            Profiler_8_Sensor,
            Profiler_9_Sensor,
            Profiler_10_Sensor,
            Profiler_11_Sensor,
            Profiler_12_Sensor,
            Profiler_13_Sensor,
            Profiler_14_Sensor,
            Profiler_15_Sensor,
            Profiler_16_Sensor,
            Profiler_17_Sensor,
            //Profiler_18_Sensor,
            //Profiler_19_Sensor,
            //Profiler_20_Sensor,

            N2Puriry_1_Monitory = 2181,
            N2Puriry_2_Monitory,
            N2Puriry_3_Monitory,
            N2Puriry_4_Monitory,
            N2Puriry_5_Monitory,
            N2Puriry_6_Monitory,
            N2Puriry_7_Monitory,
            N2Puriry_8_Monitory,
            N2Puriry_9_Monitory,
            N2Puriry_10_Monitory,
            N2Puriry_11_Monitory,
            N2Puriry_12_Monitory,

            FrontZoneSV = 2201,
            Zone_1_TopSV,
            Zone_1_BottomSV,
            Zone_2_TopSV,
            Zone_2_BottomSV,
            Zone_3_TopSV,
            Zone_3_BottomSV,
            Zone_4_TopSV,
            Zone_4_BottomSV,
            Zone_5_TopSV,
            Zone_5_BottomSV,
            Zone_6_TopSV,
            Zone_6_BottomSV,
            Zone_7_TopSV,
            Zone_7_BottomSV,
            Zone_8_TopSV,
            Zone_8_BottomSV,
            Zone_9_TopSV,
            Zone_9_BottomSV,
            Zone_10_TopSV,
            Zone_10_BottomSV,
            Zone_11_TopSV,
            Zone_11_BottomSV,
            Zone_12_TopSV,
            Zone_12_BottomSV,

            CoolZone_1_SV = 2231,
            CoolZone_2_SV,
            CoolZone_3_SV,
            CoolZone_4_SV,

            BlowerFan_1_SV = 2241,
            BlowerFan_2_SV,
            BlowerFan_3_SV,
            BlowerFan_4_SV,
            BlowerFan_5_SV,

            ConveyorSpeed_1_SV = 2251,
            ConveyorWidth_1_SV = 2252,

            N2AIR_SV = 2261,
            N2PPM_SV,
            N2BlockTimeSV,
            SmemaTimeSV,
            AutoStopTimeSV,
            PartialSV,
            PcbDropTimeUseSV,
            PcbDropTimeSV,
            TempLimitTimeUseSV,
            TempLimitTimeSV,
            SensorPeriodSV,
            ConveyorWidthOffsetSV,
            ConveyorWidthClearanceSV,
            ConveyorBuzzerUseSV,
            CoverBuzzerUseSV,
            AutoLogoutTime,
            LubricationTime,

            RampToSoakTempPv = 2300,
            RampToSoakSlopePv,
            SoakTempPv,
            RampToPeakTempPv,
            RampToPeakSlopePv,
            CoolingTempPv,
            CoolingSlope,

            HostPcbID = 3312,
            CurrentPCBLocation = 3313,
            LaneNumber = 3314,

            Lamp_RED = 3318, //for samsung 
            Lamp_YELLOW = 3319, //for samsung 
            Lamp_GREEN = 3320, //for samsung 
        }
    }
}
