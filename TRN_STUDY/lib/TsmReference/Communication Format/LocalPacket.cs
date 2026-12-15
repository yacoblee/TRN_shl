using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public enum LocalPacketType
    {
        None,

        // Reflow Events
        GlobalLanguageChanged,
        PlcInitialized,

        RunModeChanged,
        OperationTimeChanged,
        LampStateChanged,
        StandbyChanged,

        AlarmedChanged,
        AlarmStateChanged,
        AlarmLevelSettingChanged,
        AlarmTitleSettingChanged,
        AlarmLampSettingChanged,
        AlarmEnabledSettingChanged,
        AlarmBuzzerSwitched,

        JobFileSelected,
        JobFileCreated,
        JobFileDeleted,
        JobFileRevised,
        JobFileAutoChangingCompleted,
        JobListChanged,

        PcbExists,
        PcbCntExistingInReflow,
        PcbIncountChanged,
        PcbOutcountChanged,
        PcbBarcodeRead,
        PcbLoaded,
        PcbUnloaded,
        PcbStopCheckTimeChanged,

        BarcodeTriggerChanged,
        BarcodeSystemTypeChanged,

        SmemaBlockChanged,
        SmemaFwdMachineActivated,
        SmemaBwdMachineActivated,
        SmemaDelayTimeChanged,

        AutoRunButtonClicked,
        AutoStopButtonClicked,
        ManualRunButtonClicked,
        ManualStopButtonClicked,
        CleanButtonClicked,
        BypassButtonClicked,
        AlarmResetButtonClicked,
        BuzzerOffButtonClicked,
        PcbRemoveButtonClicked,
        PcbCountResetButtonClicked,
        ExitButtonClicked,

        SV_EntrZoneCountChanged,
        SV_HeatZoneCountChanged,
        SV_CoolZoneCountChanged,
        SV_ExitZoneCountChanged,

        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        TmpSvChanged,
        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        TmpPvChanged,
        TmpErrorLclChanged,
        TmpErrorUclChanged,
        TmpWarningLclChanged,
        TmpWarningUclChanged,

        AirSvChanged,
        AirPvChanged,
        AirUnitChanged,
        AirModeChanged,
        AirLclChanged,
        AirUclChanged,
        AirBlockingTimeChanged,

        CvsSvChanged,
        CvsPvChanged,
        CvsUnitChanged,
        CvsNameChanged,
        CvsLclChanged,
        CvsUclChanged,

        CvwSvChanged,
        CvwPvChanged,
        CvwNameChanged,
        CvwUnitChanged,
        CvwLclChanged,
        CvwUclChanged,

        BmsSvChanged,
        BmsPvChanged,
        BmsUnitChanged,
        BmsNameChanged,
        BmsLclChanged,
        BmsUclChanged,
        SubCoolMotorOffChanged,

        PsaFlowrateChanged,

        PV_StateChanged,

        LoginStateChanged,

        AccN2FluxChanged,
        CurN2FluxChanged,
        AccPowerChanged,
        CurPowerChanged,

        RtpmClosed,
        RtpmSensorChanged,


        RtpmRcp1stSoakTempValueChanged,
        RtpmRcp1stSoakSlopeValueChanged,
        RtpmRcp1stSoakTimeValueChanged,

        RtpmRcp2ndSoakTempValueChanged,
        RtpmRcp2ndSoakSlopeValueChanged,
        RtpmRcp2ndSoakTimeValueChanged,

        RtpmRcpCoolingTempValueChanged,
        RtpmRcpCoolingSlopeValueChanged,
        RtpmRcpCoolingTimeValueChanged,

        RtpmRcpPreHeatTempValueChanged,
        RtpmRcpPreHeatTimeValueChanged,

        RtpmRcpReflowTempValueChanged,
        RtpmRcpReflowTimeValueChanged,

        RtpmRcpPeakTmpTempValueChanged,
        RtpmSv1stSoakTimeValueChanged,
        RtpmSv1stSoakPwiValueChanged,
        RtpmSv1stSoakSlopeValueChanged,

        RtpmSv2ndSoakTimeValueChanged,
        RtpmSv2ndSoakPwiValueChanged,
        RtpmSv2ndSoakSlopeValueChanged,

        RtpmSvCoolingTimeValueChanged,
        RtpmSvCoolingPwiValueChanged,
        RtpmSvCoolingSlopeValueChanged,

        RtpmSvPreHeatTimeValueChanged,
        RtpmSvPreHeatPwiValueChanged,

        RtpmSvPreHeatSlopeValueChanged,

        RtpmSvReflowTimeValueChanged,
        RtpmSvReflowPwiValueChanged,
        RtpmSvReflowSlopeValueChanged,

        RtpmSvPeakTmpTempValueChanged,
        RtpmSvPeakTmpPwiValueChanged,

        RtpmPv1stSoakTimeValueChanged,
        RtpmPv1stSoakPwiValueChanged,
        RtpmPv1stSoakSlopeValueChanged,

        RtpmPv2ndSoakTimeValueChanged,
        RtpmPv2ndSoakPwiValueChanged,
        RtpmPv2ndSoakSlopeValueChanged,

        RtpmPvCoolingTimeValueChanged,
        RtpmPvCoolingPwiValueChanged,
        RtpmPvCoolingSlopeValueChanged,

        RtpmPvPreHeatTimeValueChanged,
        RtpmPvPreHeatPwiValueChanged,
        RtpmPvPreHeatSlopeValueChanged,

        RtpmPvReflowTimeValueChanged,
        RtpmPvReflowPwiValueChanged,
        RtpmPvReflowSlopeValueChanged,

        RtpmPvPeakTmpTempValueChanged,
        RtpmPvPeakTmpPwiValueChanged,
        RppmPvChanged,

        RtsmRecipeChanged,
        RtsmSvChanged,
        RtsmPvChanged,

        Command,
        ReplyPcbOutTime,
        BarcodeChanged,
        BCRUsed,

        IO00Changed,
        IO01Changed,
        IO02Changed,
        IO03Changed,
        IO04Changed,
        IO05Changed,
        IO06Changed,
        IO07Changed,
        IO08Changed,
        IO09Changed,
        IO10Changed,
        IO11Changed,
        IO12Changed,
        IO13Changed,
        IO14Changed,
        IO15Changed,
        IO16Changed,
    }

    public enum LocalCmd
    {
        TurnOnBuzzer,
        TurnOnTowerLamp,
        BlockSmema,
        RequestPcbOutTime,
        ChangeRunMode,
        ChangeRecipe,
        BarcodeChanged,
    }

    public enum SEGHeader
    {
        None,
        ChangeRunMode,
        ChangeJob,
        ChangeBuzzer,
        ChangeTowerLamp,
        ChangeSmema,
        ReqPcbOutTime,
        AckPcbOutTime,
    }

    public class LocalPacket
    {
        public string Header { get; set; }

        public string[] Contents { get; set; }

        public LocalPacket()
        {
        }

        public LocalPacket(LocalPacketType type = LocalPacketType.None, params object[] contents)
        {
            Header = type.ToString();
            Contents = contents?.Select(x => x?.ToString()).ToArray();
        }

        public LocalPacket(Enum header = default, params object[] contents) 
        {
            Header = header.ToString();
            Contents = contents?.Select(x => x?.ToString()).ToArray();
        }

        new public string ToString()
        {
            return this.ToJson(false);
        }

        public LocalPacketType GetHeader()
        {
            if (Enum.TryParse(Header, out LocalPacketType type))
                return type;
            else return LocalPacketType.None;
        }

        public static LocalPacket Parse(string message)
        {
            return message.FrJson<LocalPacket>();
        }
    }
}
