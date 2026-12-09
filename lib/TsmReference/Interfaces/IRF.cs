using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using System.Collections;
using System.Collections.Generic;

namespace TsmReference
{
    public interface IRF
    {
        #region Methods
        void WritePvLog(string barcode);
        void AddExhaustDuctControl(UserControl view);
        void RemoveExhaustDuctControl(UserControl view);
        void AddRegulatorPressureMonitor(UserControl view);
        void RemoveRegulatorPressureMonitor(UserControl view);
        void AddN2FluxControlView(UserControl view);
        void RemoveN2FluxControlView(UserControl view);
        void AddEcMotorMonitor(Control control);
        void RemoveEcMotorMonitor(Control control);

        void SetLatestBarcodeInfo(int laneIdx, string barcode);
        void SetLatestBoardInfo(int laneIndex, dynamic boardInfo);
        void ShowAlarmMessageBox(params string[] message);
        void TriggerAlarm(params string[] alarms);
        int[] GetActiveAlarmIds();
        ALARM_LEVEL GetAlarmLevel(int alarmId);
        AlarmSnapshot[] GetAlarmSnapshots();


        bool IsJobFileExists(string jobName);

        bool ChangeReflowMode(REFLOW_MODE mode);
        void ChangeJob(string jobNameNoExt);
        void DeleteJob(string jobNameNoExt);
        
        void WriteDM(DM plc, int value);
        void WriteAlarm3(int bit);
        void WriteAlarm4(int bit);
        
        /// <summary>
        /// 새 바코드 확인을 시작하기 전에 해당 레인의 투입을 차단하고 이전 투입 허가를 해제한다.
        /// </summary>
        void WriteD1206_SmemaScanPending(Lane lane);
        void WriteD1206_04_SmemaBlock(Lane lane, bool block);
        void WriteD1206_12_SmemaPulse(Lane lane);
        void WriteD1246_00_Buzzer(bool on);
        void WriteD1207_12_ScannerError(Lane lane);
        void WriteD1207_08_BarcodeError(Lane lane);

        // 261125 lkb 삼현 바코드 알람
        void WriteD1207_12_ProductNG();
        void WriteD1207_13_DuplicateBarcode();

        void WriteD1258_04_Error(bool isOn); //260722 lkb 은일 폭 송수신 에러

        void WriteD3602_00_STD_TSM_READY(bool isReady);
        void WriteD3602_02_1LSCANNEROK();
        void WriteD3602_06_2LSCANNEROK();
        void WriteD3603_ProductExitTimeout(int value);
        void SavePvLogFile(string dirPath, string barcode);

        void AddMenu(ToolStripMenuItem menu);
        void RemoveMenu(ToolStripMenuItem menu);
        void AddToolStripButton(ToolStripButton button);
        void RemoveToolStripButton(ToolStripButton button);
        void AddToolStripLabel(ToolStripLabel label);
        void RemoveToolStripLabel(ToolStripLabel label);
        
        void Notice(string notice);
        
        void ChangeMainFormWidth(int width);
        void ChangeMainFormHeight(int height);
        void ChangeMainFormLocation(Point point);
        void WriteCommandToPlc2(DM2 address, decimal value);

        void ShowMsgBox2(string msg, params string[] btnTexts);

        List<PCBInfo> GetLoadedPCBList(Lane lane);

        void WritePLC_PSASettings();

        #endregion

        #region Properties

        Panel PnlMidBackgroundPanel { get; }
        Panel PnlTopHeaterMonitorPanel { get; }
        Panel PnlBotHeaterMonitorPanel { get; }

        NLogger5 DebugLog { get; }
        Form MainForm { get; }
        IPV Pv { get; }
        IPREF2 Pref2 { get; }
        IReflowEvent Ev { get; }
        int[] DMemory { get; }

        int CountTmp { get; }
        int CountBms { get; }
        int CountCvs { get; }
        int CountCvw { get; }
        CultureInfo Culture { get; }
    

        #endregion


        // 260120 jdh SK하이닉스 이천
        // 앞장비 스메마 ON 이벤트
        event EventHandler<int> FrontSmemaOnOccurred;

        event TEvent<CultureInfo> GlobalLanguageChanged;
        event TEvent<REFLOW_MODE> RunModeChanged;
        event TEvent<TOWER_LAMP> LampStateChanged;
        event TEvent<bool> StandbyChanged;
        event TEvent<string> OperationTimeChanged;
        event TEvent<bool> AlarmedChanged;
        event TEvent<bool> PcbExists;
        event TEvent<int, bool, string> AlarmStateChanged;
        event TEvent<int, bool> AlarmEnabledSettingChanged;
        event TEvent<int, ALARM_LEVEL> AlarmLevelSettingChanged;
        event TEvent<int, string> AlarmTitleSettingChanged;
        event TEvent<int, TOWER_LAMP> AlarmLampSettingChanged;
        event TEvent<bool> AlarmBuzzerSwitched;

        /// <summary>
        /// PV의 Job Name이 바뀌면 호출한다.
        /// </summary>
        event TEvent<string> JobFileSelected;
        /// <summary>
        /// 사용자가 잡 파일 변경 완료.
        /// </summary>
        event TEvent<string> JobFileChangedByUser;
        /// <summary>
        /// 파일 메뉴에서 변경했을 때 발생.
        /// </summary>
        event TEvent<string> JobFileCreated;
        /// <summary>
        /// 파일 메뉴에서 변경했을 때 발생.
        /// </summary>
        event TEvent<string> JobFileDeleted;
        /// <summary>
        /// 파일 메뉴에서 변경했을 때 발생.
        /// </summary>
        event TEvent<string> JobFileRevised;
        /// <summary>
        /// 자동으로  잡 변경 시 발생
        /// </summary>
        event TEvent<string> JobFileChangedByComm;
        event TEvent<string[]> JobListChanged;

        /// <summary>
        /// laneIndex, pcbCount
        /// </summary>
        event TEvent<int, int> PcbCntExistingInReflow;
        /// <summary>
        /// inCount
        /// </summary>
        event TEvent<int> PcbIncountChanged;
        /// <summary>
        /// outCount
        /// </summary>
        event TEvent<int> PcbOutcountChanged;
        /// <summary>
        /// index, barcode
        /// </summary>
        event TEvent<int, string> PcbBarcodeRead;
        event TEvent<PCBInfo> PcbLoaded;
        event TEvent<PCBInfo> PcbUnloaded;

        event TEvent<int, bool> BarcodeTriggerChanged;
        event TEvent<int, bool> SmemaBlockChanged;
        event TEvent<int, bool> SmemaFwdMachineActivated;
        event TEvent<int, bool> SmemaBwdMachineActivated;

        event TEvent<BcdSysType> BarcodeSystemTypeChanged;

        event TEvent AutoRunButtonClicked;
        event TEvent ManualRunButtonClicked;
        event TEvent ManualStopButtonClicked;
        event TEvent AutoStopButtonClicked;
        event TEvent CleanButtonClicked;
        event TEvent BypassButtonClicked;
        event TEvent AlarmResetButtonClicked;
        event TEvent BuzzerOffButtonClicked;
        event TEvent PcbRemoveButtonClicked;
        event TEvent PcbCountResetButtonClicked;
        event TEvent ExitButtonClicked;

        event TEvent<string> BmsUnitChanged;
        event TEvent<string> CvsUnitChanged;
        event TEvent<string> CvwUnitChanged;
        event TEvent<string> AirUnitChanged;

        /// <summary>
        /// index, name
        /// </summary>
        event TEvent<int, string> BmsNameChanged;
        /// <summary>
        /// index, name
        /// </summary>
        event TEvent<int, string> CvsNameChanged;
        /// <summary>
        /// index, name
        /// </summary>
        event TEvent<int, string> CvwNameChanged;

        event TEvent<int> SV_EntrZoneCountChanged;
        event TEvent<int> SV_HeatZoneCountChanged;
        event TEvent<int> SV_CoolZoneCountChanged;
        event TEvent<int> SV_ExitZoneCountChanged;

        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        event TEvent<int, float, float> TmpSvChanged;
        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        event TEvent<int, float, float> CvsSvChanged;
        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        event TEvent<int, decimal, decimal> CvwSvChanged;
        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        event TEvent<int, float, float> BmsSvChanged;
        /// <summary>
        /// preValue, curValue
        /// </summary>
        event TEvent<float, float> AirSvChanged;

        /// <summary>
        /// AIR/N2
        /// </summary>
        event TEvent<string> AirModeChanged;

        event TEvent<int> AirBlockingTimeChanged;
        event TEvent<decimal> SmemaDelayTimeChanged;
        event TEvent<int> PcbStopCheckTimeChanged;
        event TEvent<bool> SubCoolMotorOffChanged;



        event TEvent<decimal> AirLclChanged;
        event TEvent<decimal> AirUclChanged;
        event TEvent<decimal> CvsLclChanged;
        event TEvent<decimal> CvsUclChanged;
        event TEvent<decimal> CvwLclChanged;
        event TEvent<decimal> CvwUclChanged;
        event TEvent<decimal> BmsLclChanged;
        event TEvent<decimal> BmsUclChanged;

        /// <summary>
        /// logined, loginId, loginType (NA = 0, MANAGER = 1, OPERATOR = 2, OPERATOR_EX = 3)
        /// </summary>
        event TEvent<bool, string, LOGIN_LV> LoginStateChanged;
        event TEvent<int> HanwhaTechwin_EqStateStateChanged;

        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        event TEvent<int, float, float> TmpPvChanged;
        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        event TEvent<int, float, float> CvsPvChanged;
        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        event TEvent<int, decimal, decimal> CvwPvChanged;
        /// <summary>
        /// index, preValue, curValue
        /// </summary>
        event TEvent<int, float, float> BmsPvChanged;
        /// <summary>
        /// preValue, curValue
        /// </summary>
        event TEvent<float, float> AirPvChanged;

        /// <summary>
        /// preValue, curValue
        /// </summary>
        event TEvent<float, float> AccN2FluxChanged;
        /// <summary>
        /// preValue, curValue
        /// </summary>
        event TEvent<float, float> CurN2FluxChanged;
        /// <summary>
        /// preValue, curValue
        /// </summary>
        event TEvent<float, float> AccPowerChanged;
        /// <summary>
        /// preValue, curValue
        /// </summary>
        event TEvent<float, float> CurPowerChanged;

        #region RTPM
        event TEvent<bool> RtpmClosed;
        event TEvent<int, float> RtpmSensorChanged;

        #region SV Events
        event TEvent<float, float> RtpmRcp1stSoakTempValueChanged;
        event TEvent<float, float> RtpmRcp1stSoakSlopeValueChanged;
        event TEvent<float, float> RtpmRcp1stSoakTimeValueChanged;

        event TEvent<float, float> RtpmRcp2ndSoakTempValueChanged;
        event TEvent<float, float> RtpmRcp2ndSoakSlopeValueChanged;
        event TEvent<float, float> RtpmRcp2ndSoakTimeValueChanged;

        event TEvent<float, float> RtpmRcpCoolingTempValueChanged;
        event TEvent<float, float> RtpmRcpCoolingSlopeValueChanged;
        event TEvent<float, float> RtpmRcpCoolingTimeValueChanged;

        event TEvent<float, float> RtpmRcpPreHeatTempValueChanged;
        event TEvent<float, float> RtpmRcpPreHeatTimeValueChanged;

        event TEvent<float, float> RtpmRcpReflowTempValueChanged;
        event TEvent<float, float> RtpmRcpReflowTimeValueChanged;

        event TEvent<float, float> RtpmRcpPeakTmpTempValueChanged;
        #endregion

        #region CH Events
        event TEvent<int, float> RtpmSvRising1TimeValueChanged;
        event TEvent<int, float> RtpmSvRising1PwiValueChanged;
        event TEvent<int, float> RtpmSvRising1SlopeValueChanged;

        event TEvent<int, float> RtpmSvRising2TimeValueChanged;
        event TEvent<int, float> RtpmSvRising2PwiValueChanged;
        event TEvent<int, float> RtpmSvRising2SlopeValueChanged;

        event TEvent<int, float> RtpmSvCoolingTimeValueChanged;
        event TEvent<int, float> RtpmSvCoolingPwiValueChanged;
        event TEvent<int, float> RtpmSvCoolingSlopeValueChanged;

        event TEvent<int, float> RtpmSvPreHeatTimeValueChanged;
        event TEvent<int, float> RtpmSvPreHeatPwiValueChanged;
        event TEvent<int, float> RtpmSvPreHeatSlopeValueChanged;

        event TEvent<int, float> RtpmSvReflowTimeValueChanged;
        event TEvent<int, float> RtpmSvReflowPwiValueChanged;
        event TEvent<int, float> RtpmSvReflowSlopeValueChanged;

        event TEvent<int, float> RtpmSvPeakTmpTempValueChanged;
        event TEvent<int, float> RtpmSvPeakTmpPwiValueChanged;
        #endregion

        #region TC Events
        event TEvent<int, float> RtpmPvPreheat_TimeValueChanged;
        event TEvent<int, float> RtpmPvPreheat_PwiValueChanged;
        event TEvent<int, float> RtpmPvPreheat_SlopeValueChanged;

        event TEvent<int, float> RtpmPvSoaking_TimeValueChanged;
        event TEvent<int, float> RtpmPvSoaking_PwiValueChanged;
        event TEvent<int, float> RtpmPvSoaking_SlopeValueChanged;

        event TEvent<int, float> RtpmPvRampUp_TimeValueChanged;
        event TEvent<int, float> RtpmPvRampUp_PwiValueChanged;
        event TEvent<int, float> RtpmPvRampUp_SlopeValueChanged;

        event TEvent<int, float> RtpmPvReflow_TimeValueChanged;
        event TEvent<int, float> RtpmPvReflow_PwiValueChanged;
        event TEvent<int, float> RtpmPvReflow_SlopeValueChanged;

        event TEvent<int, float> RtpmPvPeakTmp_TempValueChanged;
        event TEvent<int, float> RtpmPvPeakTmp_PwiValueChanged;

        event TEvent<int, float> RtpmPvCooling_TimeValueChanged;
        event TEvent<int, float> RtpmPvCooling_PwiValueChanged;
        event TEvent<int, float> RtpmPvCooling_SlopeValueChanged;
        #endregion

        #endregion

        /// <summary>
        /// index, value
        /// </summary>
        event TEvent<int, float> RppmPvChanged;

        /// <summary>
        /// recipeName
        /// </summary>
        event TEvent<string> RtsmRecipeChanged;

        /// <summary>
        /// index, value
        /// </summary>
        event TEvent<int, float> RtsmSvChanged;

        /// <summary>
        /// index, value
        /// </summary>
        event TEvent<int, float> RtsmPvChanged;


        event TEvent<float[]> PsaFlowrateChanged;
        event TEvent<float[]> TmpErrorUclChanged;
        event TEvent<float[]> TmpErrorLclChanged;
        event TEvent<float[]> TmpWarningUclChanged;
        event TEvent<float[]> TmpWarningLclChanged;

        event TEvent MmiInitialized;
        event TEvent MmiDisposing;
        event TEvent<string> ChangeJobCompleted;
        event TEvent<int, decimal> RpmsPvChanged;

        event Action<int> IO00Changed;
        event Action<int> IO01Changed;
        event Action<int> IO02Changed;
        event Action<int> IO03Changed;
        event Action<int> IO04Changed;
        event Action<int> IO05Changed;
        event Action<int> IO06Changed;
        event Action<int> IO07Changed;
        event Action<int> IO08Changed;
        event Action<int> IO09Changed;
        event Action<int> IO10Changed;
        event Action<int> IO11Changed;
        event Action<int> IO12Changed;
        event Action<int> IO13Changed;
        event Action<int> IO14Changed;
        event Action<int> IO15Changed;
    }
}
