using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using static TsmReference.THeader;

namespace TsmReference
{
    public enum LOGIN_LV
    {
        LOGOUT = 0,
        MANAGER,
        OPERATOR,
        OPERATOR_EX,
    }

    public interface IPV
    {
        bool RTSMConnected { get; }
        int D1300PcbDropErrorDelayTime { get; }
        string RTPM_FDC1_SEN { get; }
        string RTPM_FDC1_RST { get; }
        string RTPM_FDC1_SoakDwell { get; }
        string RTPM_FDC1_RST_4Line { get; }
        string RPPM_FDC1_PRF { get; }
        float[] TmpPv { get; }
        float[] BmsPv { get; }
        float[] SctPv { get; }
        float[] CvsPvConverted { get; }
        decimal[] CvwPvs { get; }
        float AirPv { get; }
        bool IsN2Calibrating { get; }
        bool IsTCCalibrating { get; }
        bool IsTCCalibStart { get; }
        bool IsTCCalibStop { get; }
        bool IsN2CalibStart { get; }
        bool IsN2CalibStop { get; }
        TOWER_LAMP Lamp { get; }
        float AccPower { get; }
        float CurPower { get; }
        float AccFlow { get; }
        float CurFlow { get; }
        LOGIN_LV LoginLv { get; }
        bool Login { get; }
        string LoginId { get; }
        int GetICnt(int lane);
        int GetOCnt(int lane);
        bool ASE_ForwardEquipReady { get; }
        decimal[] AcwPvs { get; }
        int D40_Switch { get; }
        int UpsValue { get; }
        float[] EfficiencyOfHeaters { get; }
        bool PcbExistsAll { get; }
        bool[] PcbExists { get; }

        int[] PcbExistingCounts { get; }
        int D39Writeonly { get; }
        int D1206 { get; }
        int D1207 { get; }
        bool[] BCD_TriggerState { get; }
        string OldBarcode { get; }
        string NewBarcode { get; }
        bool AIR_IsOutOfRange();
        bool BMS_IsOutOfRange(int idx);
        bool CVS_IsOutOfRange(int idx);
        bool CVW_IsOutOfRange(int idx);
        bool ACW_IsOutOfRange(int idx);
        bool[] FmsCoolingMotorErrors { get; }
        bool[] FmsCirculatingMotorErrors { get; }
        bool IsPcbInputWaitingForSamsungTowerLamp { get; }
        BcdSysType D5549_BcdSysType { get; }


        REFLOW_MODE ReflowMode { get; }


        string JobNameNoExt { get; }
        string JobFilePath { get; }
        string[] JobNames { get; }
        string[] JobNamesNoExt { get; }


        bool IsReflowStandby { get; }

        bool IsAlarmed { get; }

        bool IsAutoRun { get; }
        bool IsManuRun { get; }
        bool IsAutoStop { get; }
        bool IsStop { get; }




        float[] TmpSv { get; }
        int HeatZoneCount { get; }
        int EntrZoneCount { get; }
        int CoolZoneCount { get; }
        int ExitZoneCount { get; }
        bool UseHZTopOnly { get; }
        bool UseEZ { get; }
        bool UseCZ { get; }
        int NumHZ { get; }
        int IdxEZ { get; }
        int NumEZ { get; }
        int IdxCZ { get; }
        int NumCZ { get; }

        // conveyor speed
        string GetCvsName(int id);
        string[] CvsNames { get; }
        string CvsUnit { get; }
        float[] CvsSvConverted { get; }
        float[] CvsUcl { get; }
        float[] CvsLcl { get; }
        float CvsUpperLimit { get; }
        float CvsLowerLimit { get; }

        // conveyor width
        string GetCvwName(int id);
        string[] CvwNames { get; }
        decimal[] CvwSvs { get; }
        decimal[] CvwToleranceUcl { get; }
        decimal[] CvwToleranceLcl { get; }
        decimal D159CvwTolerance { get; }

        decimal CvwOffset { get; }

        // inverter speed
        string GetBmsName(int id);
        string[] BmsNames { get; }
        string BmsUnit { get; }
        float[] BmsSv { get; }
        float[] BmsUcl { get; }
        float[] BmsLcl { get; }

        float BmsUpperLimit { get; }
        float BmsLowerLimit { get; }

        // suctions
        float[] SctSv { get; }

        // o2 concentration
        bool N2Mode { get; }
        float AirSv { get; }
        string AirUnit { get; }
        string AirMode { get; }
        float AirUcl { get; }
        float AirLcl { get; }
        float AirUpperLimit { get; }
        float AirLowerLimit { get; }

        // anti conveyor width
        decimal[] AcwSvs { get; }
        decimal AcwOffset { get; }
        decimal AcwTolerance { get; }
        decimal[] AcwToleranceUcl { get; }
        decimal[] AcwToleranceLcl { get; }

        // memory
        BitArray D39Readonly { get; }
        bool[] D42Readonly { get; }

        // alarms
        int[] AlarmLevels { get; }

        int IndexAlarms3 { get; }
        int IndexAlarms4 { get; }

        // 261107 jdh 알람5 추가
        int IndexAlarms5 { get; }


        int IndexLevelsOfAlarms3 { get; }
        int IndexLevelsOfAlarms4 { get; }
        
        // 261107 jdh 알람5 추가
        int IndexLevelsOfAlarms5 { get; }

        // etc.
        int PcbInputWaitTime_Sec { get; }
        decimal D260SmemaInterval { get; }
        bool SubFanTurnOff { get; }
        int HeaterStopTimeWhenPcbDrop { get; }
        int D261N2BlockingTime { get; }
        int D286PcbStopErrorCheckTime { get; }

        string JobFileName { get; }

        float[] PresentSetting_PSA { get; }

        float[] TempErrorUppers { get; }
        float[] TempErrorLowers { get; }

        float[] TempWarningUppers { get; }
        float[] TempWarningLowers { get; }

        #region PCB

        int PCbInCount { get; }
        int PcbOutCount { get; }
        int[] InCountOfLanes { get; }
        int[] OutCountOfLanes { get; }

        #endregion
        Dictionary<EAlarmID, string> AlarmMessages { get; }

        CVS_UNIT CvsUnit1 { get; }

        decimal ConvertBmsUnitToHZ(decimal bmsValue);
        decimal ConvertBmsFromHZ(decimal displayValue);
        decimal ConvertCvsFromMM(decimal mmPerMin);
        decimal ConvertCvsUnitToMM(decimal dispVal);

        //lkb26.03.01
        bool is1LanePWBOK { get; }
        //lkb26.03.01
        bool is2LanePWBOK { get; }

    }
}
