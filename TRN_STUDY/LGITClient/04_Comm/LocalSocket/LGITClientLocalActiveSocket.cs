using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

using TsmTCP.Standard;

namespace LgitClient
{
    public class LocalActiveSocket
    {
        public event Action<string> MessageSent;
        public event Action<string> MessageReceived;

        private ActiveSocket_1vs1 _client;

        public LocalActiveSocket(int port = 20000)
        {
            _client = new ActiveSocket_1vs1
            {
                EncodingType = Encoding.UTF8,
                IP = "127.0.0.1",
                PORT = port,
            };
            _client.Connected += Client_Connected;
            _client.MessageReceived += Client_MessageReceived;
            _client.MessageSent += Client_MessageSent;
            _client.ThrowException += Client_ThrowException;
        }

        public void Dispose()
        {
            if (_client != null)
            {
                _client.Dispose();
                _client = null;
            }

            ACTION.Unsubscribe(ref Connected);
            ACTION.Unsubscribe(ref GlobalLanguageChanged);
            ACTION.Unsubscribe(ref PlcInitialized);
            ACTION.Unsubscribe(ref RunModeChanged);
            ACTION.Unsubscribe(ref LampStateChanged);
            ACTION.Unsubscribe(ref StandbyChanged);
            ACTION.Unsubscribe(ref OperationTimeChanged);
            ACTION.Unsubscribe(ref AlarmedChanged);
            ACTION.Unsubscribe(ref PcbExists);
            ACTION.Unsubscribe(ref AlarmStateChanged);
            ACTION.Unsubscribe(ref AlarmEnabledSettingChanged);
            ACTION.Unsubscribe(ref AlarmLevelSettingChanged);
            ACTION.Unsubscribe(ref AlarmTitleSettingChanged);
            ACTION.Unsubscribe(ref AlarmLampSettingChanged);
            ACTION.Unsubscribe(ref AlarmBuzzerSwitched);
            ACTION.Unsubscribe(ref JobFileSelected);
            ACTION.Unsubscribe(ref JobFileCreated);
            ACTION.Unsubscribe(ref JobFileDeleted);
            ACTION.Unsubscribe(ref JobFileRevised);
            ACTION.Unsubscribe(ref JobFileAutoChangingCompleted);
            ACTION.Unsubscribe(ref JobListChanged);
            ACTION.Unsubscribe(ref PcbCntExistingInReflow);
            ACTION.Unsubscribe(ref PcbIncountChanged);
            ACTION.Unsubscribe(ref PcbOutcountChanged);
            ACTION.Unsubscribe(ref PcbBarcodeRead);
            ACTION.Unsubscribe(ref PcbLoaded);
            ACTION.Unsubscribe(ref PcbUnloaded);
            ACTION.Unsubscribe(ref BarcodeTriggerChanged);
            ACTION.Unsubscribe(ref SmemaBlockChanged);
            ACTION.Unsubscribe(ref SmemaFwdMachineActivated);
            ACTION.Unsubscribe(ref SmemaBwdMachineActivated);
            ACTION.Unsubscribe(ref BarcodeSystemTypeChanged);
            ACTION.Unsubscribe(ref AutoRunButtonClicked);
            ACTION.Unsubscribe(ref ManualRunButtonClicked);
            ACTION.Unsubscribe(ref ManualStopButtonClicked);
            ACTION.Unsubscribe(ref AutoStopButtonClicked);
            ACTION.Unsubscribe(ref CleanButtonClicked);
            ACTION.Unsubscribe(ref BypassButtonClicked);
            ACTION.Unsubscribe(ref AlarmResetButtonClicked);
            ACTION.Unsubscribe(ref BuzzerOffButtonClicked);
            ACTION.Unsubscribe(ref PcbRemoveButtonClicked);
            ACTION.Unsubscribe(ref PcbCountResetButtonClicked);
            ACTION.Unsubscribe(ref ExitButtonClicked);
            ACTION.Unsubscribe(ref BmsUnitChanged);
            ACTION.Unsubscribe(ref CvsUnitChanged);
            ACTION.Unsubscribe(ref CvwUnitChanged);
            ACTION.Unsubscribe(ref AirUnitChanged);
            ACTION.Unsubscribe(ref BmsNameChanged);
            ACTION.Unsubscribe(ref CvsNameChanged);
            ACTION.Unsubscribe(ref CvwNameChanged);
            ACTION.Unsubscribe(ref SV_EntrZoneCountChanged);
            ACTION.Unsubscribe(ref SV_HeatZoneCountChanged);
            ACTION.Unsubscribe(ref SV_CoolZoneCountChanged);
            ACTION.Unsubscribe(ref SV_ExitZoneCountChanged);
            ACTION.Unsubscribe(ref TmpSvChanged);
            ACTION.Unsubscribe(ref CvsSvChanged);
            ACTION.Unsubscribe(ref CvwSvChanged);
            ACTION.Unsubscribe(ref BmsSvChanged);
            ACTION.Unsubscribe(ref AirSvChanged);
            ACTION.Unsubscribe(ref AirModeChanged);
            ACTION.Unsubscribe(ref AirBlockingTimeChanged);
            ACTION.Unsubscribe(ref SmemaDelayTimeChanged);
            ACTION.Unsubscribe(ref PcbStopCheckTimeChanged);
            ACTION.Unsubscribe(ref SubCoolMotorOffChanged);
            ACTION.Unsubscribe(ref AirLclChanged);
            ACTION.Unsubscribe(ref AirUclChanged);
            ACTION.Unsubscribe(ref CvsLclChanged);
            ACTION.Unsubscribe(ref CvsUclChanged);
            ACTION.Unsubscribe(ref CvwLclChanged);
            ACTION.Unsubscribe(ref CvwUclChanged);
            ACTION.Unsubscribe(ref BmsLclChanged);
            ACTION.Unsubscribe(ref BmsUclChanged);
            ACTION.Unsubscribe(ref LoginStateChanged);
            ACTION.Unsubscribe(ref PV_StateChanged);
            ACTION.Unsubscribe(ref TmpPvChanged);
            ACTION.Unsubscribe(ref CvsPvChanged);
            ACTION.Unsubscribe(ref CvwPvChanged);
            ACTION.Unsubscribe(ref BmsPvChanged);
            ACTION.Unsubscribe(ref AirPvChanged);
            ACTION.Unsubscribe(ref AccN2FluxChanged);
            ACTION.Unsubscribe(ref CurN2FluxChanged);
            ACTION.Unsubscribe(ref AccPowerChanged);
            ACTION.Unsubscribe(ref CurPowerChanged);
            ACTION.Unsubscribe(ref RtpmClosed);
            ACTION.Unsubscribe(ref RtpmSensorChanged);
            ACTION.Unsubscribe(ref RtpmRcp1stSoakTempValueChanged);
            ACTION.Unsubscribe(ref RtpmRcp1stSoakSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmRcp1stSoakTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmRcp2ndSoakTempValueChanged);
            ACTION.Unsubscribe(ref RtpmRcp2ndSoakSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmRcp2ndSoakTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmRcpCoolingTempValueChanged);
            ACTION.Unsubscribe(ref RtpmRcpCoolingSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmRcpCoolingTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmRcpPreHeatTempValueChanged);
            ACTION.Unsubscribe(ref RtpmRcpPreHeatTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmRcpReflowTempValueChanged);
            ACTION.Unsubscribe(ref RtpmRcpReflowTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmRcpPeakTmpTempValueChanged);
            ACTION.Unsubscribe(ref RtpmSv1stSoakTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmSv1stSoakPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmSv1stSoakSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmSv2ndSoakTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmSv2ndSoakPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmSv2ndSoakSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmSvCoolingTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmSvCoolingPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmSvCoolingSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmSvPreHeatTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmSvPreHeatPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmSvPreHeatSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmSvReflowTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmSvReflowPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmSvReflowSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmSvPeakTmpTempValueChanged);
            ACTION.Unsubscribe(ref RtpmSvPeakTmpPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmPv1stSoakTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmPv1stSoakPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmPv1stSoakSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmPv2ndSoakTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmPv2ndSoakPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmPv2ndSoakSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmPvCoolingTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmPvCoolingPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmPvCoolingSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmPvPreHeatTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmPvPreHeatPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmPvPreHeatSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmPvReflowTimeValueChanged);
            ACTION.Unsubscribe(ref RtpmPvReflowPwiValueChanged);
            ACTION.Unsubscribe(ref RtpmPvReflowSlopeValueChanged);
            ACTION.Unsubscribe(ref RtpmPvPeakTmpTempValueChanged);
            ACTION.Unsubscribe(ref RtpmPvPeakTmpPwiValueChanged);
            ACTION.Unsubscribe(ref RppmPvChanged);
            ACTION.Unsubscribe(ref RtsmRecipeChanged);
            ACTION.Unsubscribe(ref RtsmSvChanged);
            ACTION.Unsubscribe(ref RtsmPvChanged);
            ACTION.Unsubscribe(ref PsaFlowrateChanged);
            ACTION.Unsubscribe(ref TmpErrorUclChanged);
            ACTION.Unsubscribe(ref TmpErrorLclChanged);
            ACTION.Unsubscribe(ref TmpWarningUclChanged);
            ACTION.Unsubscribe(ref TmpWarningLclChanged);

            ACTION.Unsubscribe(ref IO00Changed);
            ACTION.Unsubscribe(ref IO01Changed);
            ACTION.Unsubscribe(ref IO02Changed);
            ACTION.Unsubscribe(ref IO03Changed);
            ACTION.Unsubscribe(ref IO04Changed);
            ACTION.Unsubscribe(ref IO05Changed);
            ACTION.Unsubscribe(ref IO06Changed);
            ACTION.Unsubscribe(ref IO07Changed);
            ACTION.Unsubscribe(ref IO08Changed);
            ACTION.Unsubscribe(ref IO09Changed);
            ACTION.Unsubscribe(ref IO10Changed);
            ACTION.Unsubscribe(ref IO11Changed);
            ACTION.Unsubscribe(ref IO12Changed);
            ACTION.Unsubscribe(ref IO13Changed);
            ACTION.Unsubscribe(ref IO14Changed);
            ACTION.Unsubscribe(ref IO15Changed);
            ACTION.Unsubscribe(ref IO16Changed);
        }

        public void Start()
        {
            _client?.Begin();
        }

        public void ChangeRecipe(string jobName)
        {
            var packet = new LocalPacket(LocalPacketType.Command, LocalCmd.ChangeRecipe, jobName);
            _client.Send(packet.ToString());
        }

        public void ChangeMode(REFLOW_MODE mode)
        {
            var packet = new LocalPacket(LocalPacketType.Command, LocalCmd.ChangeRunMode, mode);
            _client.Send(packet.ToString());
        }

        public void TurnOnBuzzer(bool on)
        {
            var packet = new LocalPacket(LocalPacketType.Command, LocalCmd.TurnOnBuzzer, on);
            _client.Send(packet.ToString());
        }

        public void Send(LocalPacket packet)
        {
            _client?.Send(packet.ToString());
        }

        private void Client_Connected(object s, bool e1)
        {
            Debugs.Get.ReflowEventReceiver?.Info($"CONNECTED => {e1}");

            Connected?.Invoke(e1);
        }

        private void Client_MessageReceived(object s, string e1)
        {
            Debugs.Get.ReflowEventReceiver?.Info($"IN  => {e1}");
            MessageReceived?.Invoke(e1);

            Parse(e1);
        }

        private void Client_MessageSent(object s, string e1)
        {
            Debugs.Get.ReflowEventReceiver?.Info($"OUT => {e1}");
            MessageSent?.Invoke(e1);
        }

        private void Client_ThrowException(object s, Exception e1)
        {
            Debugs.Get.ReflowEventReceiver?.Error(e1);
        }

        private void Parse(string message)
        {
            var parsed = LocalPacket.Parse(message);
            var e = parsed.Contents;
            switch (parsed.GetHeader())
            {
                case LocalPacketType.GlobalLanguageChanged:
                    //GlobalLanguageChanged?.Invoke(TsmReference.GetCulture())
                    break;
                case LocalPacketType.PlcInitialized:
                    PlcInitialized?.Invoke();
                    break;
                case LocalPacketType.RunModeChanged:
                    RunModeChanged?.Invoke((REFLOW_MODE)Enum.Parse(typeof(REFLOW_MODE), e[0]));
                    break;
                case LocalPacketType.OperationTimeChanged:
                    OperationTimeChanged?.Invoke(e[0]);
                    break;
                case LocalPacketType.LampStateChanged: break;
                case LocalPacketType.StandbyChanged:
                    StandbyChanged?.Invoke(e[0].ToBool());
                    break;
                case LocalPacketType.AlarmedChanged:
                    AlarmedChanged?.Invoke(e[0].ToBool());
                    break;
                case LocalPacketType.AlarmStateChanged:
                    AlarmStateChanged?.Invoke(e[0].ToInt(), e[1].ToBool(), e[2].ToString());
                    break;
                case LocalPacketType.AlarmLevelSettingChanged: break;
                case LocalPacketType.AlarmTitleSettingChanged: break;
                case LocalPacketType.AlarmLampSettingChanged: break;
                case LocalPacketType.AlarmEnabledSettingChanged: break;
                case LocalPacketType.AlarmBuzzerSwitched: break;
                // JOB
                case LocalPacketType.JobFileSelected:
                    JobFileSelected?.Invoke(e[0]);
                    break;
                case LocalPacketType.JobFileCreated:
                    JobFileCreated?.Invoke(e[0]);
                    break;
                case LocalPacketType.JobFileDeleted:
                    JobFileDeleted?.Invoke(e[0]);
                    break;
                case LocalPacketType.JobFileRevised:
                    JobFileRevised?.Invoke(e[0]);
                    break;
                case LocalPacketType.JobFileAutoChangingCompleted:
                    JobFileAutoChangingCompleted?.Invoke(e[0]);
                    break;
                case LocalPacketType.JobListChanged:
                    JobListChanged?.Invoke(e);
                    break;
                case LocalPacketType.PcbExists:
                    PcbExists?.Invoke(e[0].ToBool());
                    break;
                case LocalPacketType.PcbCntExistingInReflow: break;
                case LocalPacketType.PcbIncountChanged:
                    PcbIncountChanged?.Invoke(e[0].ToInt());
                    break;
                case LocalPacketType.PcbOutcountChanged:
                    PcbOutcountChanged?.Invoke(e[0].ToInt());
                    break;
                case LocalPacketType.PcbBarcodeRead: break;
                case LocalPacketType.PcbLoaded: PcbLoaded?.Invoke(e[0].FrJson<PCBInfo>()); break;
                case LocalPacketType.PcbUnloaded: PcbUnloaded?.Invoke(e[0].FrJson<PCBInfo>()); break;
                case LocalPacketType.PcbStopCheckTimeChanged: break;
                case LocalPacketType.BarcodeTriggerChanged: break;
                case LocalPacketType.BarcodeSystemTypeChanged: break;
                // SMEMA
                case LocalPacketType.SmemaBlockChanged: break;
                case LocalPacketType.SmemaFwdMachineActivated: break;
                case LocalPacketType.SmemaBwdMachineActivated: break;
                case LocalPacketType.SmemaDelayTimeChanged: break;
                // BUTTON
                case LocalPacketType.AutoRunButtonClicked:
                    AutoRunButtonClicked?.Invoke();
                    break;
                case LocalPacketType.AutoStopButtonClicked: break;
                case LocalPacketType.ManualRunButtonClicked:
                    ManualRunButtonClicked?.Invoke();
                    break;
                case LocalPacketType.ManualStopButtonClicked: break;
                case LocalPacketType.CleanButtonClicked: break;
                case LocalPacketType.BypassButtonClicked: break;
                case LocalPacketType.AlarmResetButtonClicked: break;
                case LocalPacketType.BuzzerOffButtonClicked: break;
                case LocalPacketType.PcbRemoveButtonClicked: break;
                case LocalPacketType.PcbCountResetButtonClicked: break;
                case LocalPacketType.ExitButtonClicked: break;
                // ZONE
                case LocalPacketType.SV_EntrZoneCountChanged: break;
                case LocalPacketType.SV_HeatZoneCountChanged: break;
                case LocalPacketType.SV_CoolZoneCountChanged: break;
                case LocalPacketType.SV_ExitZoneCountChanged: break;
                // TMP
                case LocalPacketType.TmpSvChanged:
                    TmpSvChanged?.Invoke(e[0].ToInt(), e[1].ToFloat(), e[2].ToFloat());
                    break;
                case LocalPacketType.TmpPvChanged:
                    TmpPvChanged?.Invoke(e[0].ToInt(), e[1].ToFloat(), e[2].ToFloat());
                    break;
                case LocalPacketType.TmpErrorLclChanged: break;
                case LocalPacketType.TmpErrorUclChanged: break;
                case LocalPacketType.TmpWarningLclChanged: break;
                case LocalPacketType.TmpWarningUclChanged: break;
                // N2
                case LocalPacketType.AirSvChanged:
                    AirSvChanged?.Invoke(e[0].ToFloat(), e[1].ToFloat());
                    break;
                case LocalPacketType.AirPvChanged:
                    AirPvChanged?.Invoke(e[0].ToFloat(), e[1].ToFloat());
                    break;
                case LocalPacketType.AirUnitChanged:
                    AirUnitChanged?.Invoke(e[0]);
                    break;
                case LocalPacketType.AirModeChanged: break;
                case LocalPacketType.AirLclChanged: break;
                case LocalPacketType.AirUclChanged: break;
                case LocalPacketType.AirBlockingTimeChanged: break;
                // CVS
                case LocalPacketType.CvsSvChanged:
                    CvsSvChanged?.Invoke(e[0].ToInt(), e[1].ToFloat(), e[2].ToFloat());
                    break;
                case LocalPacketType.CvsPvChanged:
                    CvsPvChanged?.Invoke(e[0].ToInt(), e[1].ToFloat(), e[2].ToFloat());
                    break;
                case LocalPacketType.CvsUnitChanged:
                    CvsUnitChanged?.Invoke(e[0]);
                    break;
                case LocalPacketType.CvsNameChanged: break;
                case LocalPacketType.CvsLclChanged: break;
                case LocalPacketType.CvsUclChanged: break;
                // CVW
                case LocalPacketType.CvwSvChanged:
                    CvwSvChanged?.Invoke(e[0].ToInt(), e[1].ToFloat(), e[2].ToFloat());
                    break;
                case LocalPacketType.CvwPvChanged:
                    CvwPvChanged?.Invoke(e[0].ToInt(), e[1].ToFloat(), e[2].ToFloat());
                    break;
                case LocalPacketType.CvwNameChanged: break;
                case LocalPacketType.CvwUnitChanged:
                    CvwUnitChanged?.Invoke(e[0]);
                    break;
                case LocalPacketType.CvwLclChanged: break;
                case LocalPacketType.CvwUclChanged: break;
                // BMS
                case LocalPacketType.BmsSvChanged:
                    BmsSvChanged?.Invoke(e[0].ToInt(), e[1].ToFloat(), e[2].ToFloat());
                    break;
                case LocalPacketType.BmsPvChanged:
                    BmsPvChanged?.Invoke(e[0].ToInt(), e[1].ToFloat(), e[2].ToFloat());
                    break;
                case LocalPacketType.BmsUnitChanged:
                    BmsUnitChanged?.Invoke(e[0]);
                    break;
                case LocalPacketType.BmsNameChanged: break;
                case LocalPacketType.BmsLclChanged: break;
                case LocalPacketType.BmsUclChanged: break;
                // ETC
                case LocalPacketType.SubCoolMotorOffChanged: break;
                case LocalPacketType.PsaFlowrateChanged: break;
                case LocalPacketType.PV_StateChanged: break;
                case LocalPacketType.LoginStateChanged:
                    LoginStateChanged?.Invoke(e[0].ToBool(), e[1], e[2].ToInt());
                    break;
                case LocalPacketType.AccN2FluxChanged: break;
                case LocalPacketType.CurN2FluxChanged: break;
                case LocalPacketType.AccPowerChanged: break;
                case LocalPacketType.CurPowerChanged: break;

                case LocalPacketType.RtpmClosed: break;
                case LocalPacketType.RtpmSensorChanged: break;
                case LocalPacketType.RtpmRcp1stSoakTempValueChanged: break;
                case LocalPacketType.RtpmRcp1stSoakSlopeValueChanged: break;
                case LocalPacketType.RtpmRcp1stSoakTimeValueChanged: break;
                case LocalPacketType.RtpmRcp2ndSoakTempValueChanged: break;
                case LocalPacketType.RtpmRcp2ndSoakSlopeValueChanged: break;
                case LocalPacketType.RtpmRcp2ndSoakTimeValueChanged: break;
                case LocalPacketType.RtpmRcpCoolingTempValueChanged: break;
                case LocalPacketType.RtpmRcpCoolingSlopeValueChanged: break;
                case LocalPacketType.RtpmRcpCoolingTimeValueChanged: break;
                case LocalPacketType.RtpmRcpPreHeatTempValueChanged: break;
                case LocalPacketType.RtpmRcpPreHeatTimeValueChanged: break;
                case LocalPacketType.RtpmRcpReflowTempValueChanged: break;
                case LocalPacketType.RtpmRcpReflowTimeValueChanged: break;
                case LocalPacketType.RtpmRcpPeakTmpTempValueChanged: break;
                case LocalPacketType.RtpmSv1stSoakTimeValueChanged: break;
                case LocalPacketType.RtpmSv1stSoakPwiValueChanged: break;
                case LocalPacketType.RtpmSv1stSoakSlopeValueChanged: break;
                case LocalPacketType.RtpmSv2ndSoakTimeValueChanged: break;
                case LocalPacketType.RtpmSv2ndSoakPwiValueChanged: break;
                case LocalPacketType.RtpmSv2ndSoakSlopeValueChanged: break;
                case LocalPacketType.RtpmSvCoolingTimeValueChanged: break;
                case LocalPacketType.RtpmSvCoolingPwiValueChanged: break;
                case LocalPacketType.RtpmSvCoolingSlopeValueChanged: break;
                case LocalPacketType.RtpmSvPreHeatTimeValueChanged: break;
                case LocalPacketType.RtpmSvPreHeatPwiValueChanged: break;
                case LocalPacketType.RtpmSvPreHeatSlopeValueChanged: break;
                case LocalPacketType.RtpmSvReflowTimeValueChanged: break;
                case LocalPacketType.RtpmSvReflowPwiValueChanged: break;
                case LocalPacketType.RtpmSvReflowSlopeValueChanged: break;
                case LocalPacketType.RtpmSvPeakTmpTempValueChanged: break;
                case LocalPacketType.RtpmSvPeakTmpPwiValueChanged: break;
                case LocalPacketType.RtpmPv1stSoakTimeValueChanged: break;
                case LocalPacketType.RtpmPv1stSoakPwiValueChanged: break;
                case LocalPacketType.RtpmPv1stSoakSlopeValueChanged: break;
                case LocalPacketType.RtpmPv2ndSoakTimeValueChanged: break;
                case LocalPacketType.RtpmPv2ndSoakPwiValueChanged: break;
                case LocalPacketType.RtpmPv2ndSoakSlopeValueChanged: break;
                case LocalPacketType.RtpmPvCoolingTimeValueChanged: break;
                case LocalPacketType.RtpmPvCoolingPwiValueChanged: break;
                case LocalPacketType.RtpmPvCoolingSlopeValueChanged: break;
                case LocalPacketType.RtpmPvPreHeatTimeValueChanged: break;
                case LocalPacketType.RtpmPvPreHeatPwiValueChanged: break;
                case LocalPacketType.RtpmPvPreHeatSlopeValueChanged: break;
                case LocalPacketType.RtpmPvReflowTimeValueChanged: break;
                case LocalPacketType.RtpmPvReflowPwiValueChanged: break;
                case LocalPacketType.RtpmPvReflowSlopeValueChanged: break;
                case LocalPacketType.RtpmPvPeakTmpTempValueChanged: break;
                case LocalPacketType.RtpmPvPeakTmpPwiValueChanged: break;
                case LocalPacketType.RppmPvChanged: break;
                case LocalPacketType.RtsmRecipeChanged: break;
                case LocalPacketType.RtsmSvChanged: break;
                case LocalPacketType.RtsmPvChanged: break;

                case LocalPacketType.IO00Changed: IO00Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO01Changed: IO01Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO02Changed: IO02Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO03Changed: IO03Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO04Changed: IO04Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO05Changed: IO05Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO06Changed: IO06Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO07Changed: IO07Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO08Changed: IO08Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO09Changed: IO09Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO10Changed: IO10Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO11Changed: IO11Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO12Changed: IO12Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO13Changed: IO13Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO14Changed: IO14Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO15Changed: IO15Changed?.Invoke(e[0].ToInt()); break;
                case LocalPacketType.IO16Changed: IO16Changed?.Invoke(e[0].ToInt()); break;

                default: break;
            }
        }

        public event Action<bool> Connected;
        public event Action<System.Globalization.CultureInfo> GlobalLanguageChanged;
        public event Action PlcInitialized;
        public event Action<REFLOW_MODE> RunModeChanged;
        public event Action<TOWER_LAMP> LampStateChanged;
        public event Action<bool> StandbyChanged;
        public event Action<string> OperationTimeChanged;
        public event Action<bool> AlarmedChanged;
        public event Action<bool> PcbExists;
        public event Action<int, bool, string> AlarmStateChanged;
        public event Action<int, bool> AlarmEnabledSettingChanged;
        public event Action<int, ALARM_LEVEL> AlarmLevelSettingChanged;
        public event Action<int, string> AlarmTitleSettingChanged;
        public event Action<int, TOWER_LAMP> AlarmLampSettingChanged;
        public event Action<bool> AlarmBuzzerSwitched;
        public event Action<string> JobFileSelected;
        public event Action<string> JobFileCreated;
        public event Action<string> JobFileDeleted;
        public event Action<string> JobFileRevised;
        public event Action<string> JobFileAutoChangingCompleted;
        public event Action<string[]> JobListChanged;
        public event Action<int, int> PcbCntExistingInReflow;
        public event Action<int> PcbIncountChanged;
        public event Action<int> PcbOutcountChanged;
        public event Action<int, string> PcbBarcodeRead;
        public event Action<PCBInfo> PcbLoaded;
        public event Action<PCBInfo> PcbUnloaded;
        public event Action<int, bool> BarcodeTriggerChanged;
        public event Action<int, bool> SmemaBlockChanged;
        public event Action<int, bool> SmemaFwdMachineActivated;
        public event Action<int, bool> SmemaBwdMachineActivated;
        public event Action<BcdSysType> BarcodeSystemTypeChanged;
        public event Action AutoRunButtonClicked;
        public event Action ManualRunButtonClicked;
        public event Action ManualStopButtonClicked;
        public event Action AutoStopButtonClicked;
        public event Action CleanButtonClicked;
        public event Action BypassButtonClicked;
        public event Action AlarmResetButtonClicked;
        public event Action BuzzerOffButtonClicked;
        public event Action PcbRemoveButtonClicked;
        public event Action PcbCountResetButtonClicked;
        public event Action ExitButtonClicked;
        public event Action<string> BmsUnitChanged;
        public event Action<string> CvsUnitChanged;
        public event Action<string> CvwUnitChanged;
        public event Action<string> AirUnitChanged;
        public event Action<int, string> BmsNameChanged;
        public event Action<int, string> CvsNameChanged;
        public event Action<int, string> CvwNameChanged;
        public event Action<int> SV_EntrZoneCountChanged;
        public event Action<int> SV_HeatZoneCountChanged;
        public event Action<int> SV_CoolZoneCountChanged;
        public event Action<int> SV_ExitZoneCountChanged;
        public event Action<int, float, float> TmpSvChanged;
        public event Action<int, float, float> CvsSvChanged;
        public event Action<int, float, float> CvwSvChanged;
        public event Action<int, float, float> BmsSvChanged;
        public event Action<float, float> AirSvChanged;
        public event Action<string> AirModeChanged;
        public event Action<int> AirBlockingTimeChanged;
        public event Action<int> SmemaDelayTimeChanged;
        public event Action<int> PcbStopCheckTimeChanged;
        public event Action<bool> SubCoolMotorOffChanged;
        public event Action<decimal> AirLclChanged;
        public event Action<decimal> AirUclChanged;
        public event Action<decimal> CvsLclChanged;
        public event Action<decimal> CvsUclChanged;
        public event Action<decimal> CvwLclChanged;
        public event Action<decimal> CvwUclChanged;
        public event Action<decimal> BmsLclChanged;
        public event Action<decimal> BmsUclChanged;
        public event Action<bool, string, int> LoginStateChanged;
        public event Action<int> PV_StateChanged;
        public event Action<int, float, float> TmpPvChanged;
        public event Action<int, float, float> CvsPvChanged;
        public event Action<int, float, float> CvwPvChanged;
        public event Action<int, float, float> BmsPvChanged;
        public event Action<float, float> AirPvChanged;
        public event Action<float, float> AccN2FluxChanged;
        public event Action<float, float> CurN2FluxChanged;
        public event Action<float, float> AccPowerChanged;
        public event Action<float, float> CurPowerChanged;
        public event Action<bool> RtpmClosed;
        public event Action<int, float> RtpmSensorChanged;
        public event Action<float, float> RtpmRcp1stSoakTempValueChanged;
        public event Action<float, float> RtpmRcp1stSoakSlopeValueChanged;
        public event Action<float, float> RtpmRcp1stSoakTimeValueChanged;
        public event Action<float, float> RtpmRcp2ndSoakTempValueChanged;
        public event Action<float, float> RtpmRcp2ndSoakSlopeValueChanged;
        public event Action<float, float> RtpmRcp2ndSoakTimeValueChanged;
        public event Action<float, float> RtpmRcpCoolingTempValueChanged;
        public event Action<float, float> RtpmRcpCoolingSlopeValueChanged;
        public event Action<float, float> RtpmRcpCoolingTimeValueChanged;
        public event Action<float, float> RtpmRcpPreHeatTempValueChanged;
        public event Action<float, float> RtpmRcpPreHeatTimeValueChanged;
        public event Action<float, float> RtpmRcpReflowTempValueChanged;
        public event Action<float, float> RtpmRcpReflowTimeValueChanged;
        public event Action<float, float> RtpmRcpPeakTmpTempValueChanged;
        public event Action<int, float> RtpmSv1stSoakTimeValueChanged;
        public event Action<int, float> RtpmSv1stSoakPwiValueChanged;
        public event Action<int, float> RtpmSv1stSoakSlopeValueChanged;
        public event Action<int, float> RtpmSv2ndSoakTimeValueChanged;
        public event Action<int, float> RtpmSv2ndSoakPwiValueChanged;
        public event Action<int, float> RtpmSv2ndSoakSlopeValueChanged;
        public event Action<int, float> RtpmSvCoolingTimeValueChanged;
        public event Action<int, float> RtpmSvCoolingPwiValueChanged;
        public event Action<int, float> RtpmSvCoolingSlopeValueChanged;
        public event Action<int, float> RtpmSvPreHeatTimeValueChanged;
        public event Action<int, float> RtpmSvPreHeatPwiValueChanged;
        public event Action<int, float> RtpmSvPreHeatSlopeValueChanged;
        public event Action<int, float> RtpmSvReflowTimeValueChanged;
        public event Action<int, float> RtpmSvReflowPwiValueChanged;
        public event Action<int, float> RtpmSvReflowSlopeValueChanged;
        public event Action<int, float> RtpmSvPeakTmpTempValueChanged;
        public event Action<int, float> RtpmSvPeakTmpPwiValueChanged;
        public event Action<int, float> RtpmPv1stSoakTimeValueChanged;
        public event Action<int, float> RtpmPv1stSoakPwiValueChanged;
        public event Action<int, float> RtpmPv1stSoakSlopeValueChanged;
        public event Action<int, float> RtpmPv2ndSoakTimeValueChanged;
        public event Action<int, float> RtpmPv2ndSoakPwiValueChanged;
        public event Action<int, float> RtpmPv2ndSoakSlopeValueChanged;
        public event Action<int, float> RtpmPvCoolingTimeValueChanged;
        public event Action<int, float> RtpmPvCoolingPwiValueChanged;
        public event Action<int, float> RtpmPvCoolingSlopeValueChanged;
        public event Action<int, float> RtpmPvPreHeatTimeValueChanged;
        public event Action<int, float> RtpmPvPreHeatPwiValueChanged;
        public event Action<int, float> RtpmPvPreHeatSlopeValueChanged;
        public event Action<int, float> RtpmPvReflowTimeValueChanged;
        public event Action<int, float> RtpmPvReflowPwiValueChanged;
        public event Action<int, float> RtpmPvReflowSlopeValueChanged;
        public event Action<int, float> RtpmPvPeakTmpTempValueChanged;
        public event Action<int, float> RtpmPvPeakTmpPwiValueChanged;
        public event Action<int, float> RppmPvChanged;
        public event Action<string> RtsmRecipeChanged;
        public event Action<int, float> RtsmSvChanged;
        public event Action<int, float> RtsmPvChanged;
        public event Action<float[]> PsaFlowrateChanged;
        public event Action<float[]> TmpErrorUclChanged;
        public event Action<float[]> TmpErrorLclChanged;
        public event Action<float[]> TmpWarningUclChanged;
        public event Action<float[]> TmpWarningLclChanged;

        public event Action<int> IO00Changed;
        public event Action<int> IO01Changed;
        public event Action<int> IO02Changed;
        public event Action<int> IO03Changed;
        public event Action<int> IO04Changed;
        public event Action<int> IO05Changed;
        public event Action<int> IO06Changed;
        public event Action<int> IO07Changed;
        public event Action<int> IO08Changed;
        public event Action<int> IO09Changed;
        public event Action<int> IO10Changed;
        public event Action<int> IO11Changed;
        public event Action<int> IO12Changed;
        public event Action<int> IO13Changed;
        public event Action<int> IO14Changed;
        public event Action<int> IO15Changed;
        public event Action<int> IO16Changed;
    }
}
