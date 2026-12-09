using RTSMProtocol;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

using TsmTCP.Standard;

namespace TSM_Reflow
{
    public class LocalEventServer
    {
        private PassiveSocket_1vsMany _socket;

        public event TEvent<string, bool>   ConnectedChanged;
        public event TEvent<string[]>       CommandReceived;
        public event TEvent<string>         BarcodeChanged;
        public event TEvent<bool>           BCRUsedChanged;

        public LocalEventServer(int port = 20000)
        {
            Debugs.Get.ReflowEventSender?.Info($"{port}");

            if (_socket == null)
            {
                _socket = new PassiveSocket_1vsMany()
                {
                    EncodingType = Encoding.UTF8,
                    PORT = port,
                };

                _socket.Connected += EventServer_Connected;
                _socket.MessageReceived += EventServer_MessageReceived;
                _socket.MessageSent += EventServer_MessageSent;
                _socket.ThrowException += EventServer_ThrowException;

                _socket.Start();
            }
        }
        public void Dispose()
        {
            Debugs.Get.ReflowEventSender?.Info($"");

            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }

            TEVENT.Unsubscribe(ref ConnectedChanged);
            TEVENT.Unsubscribe(ref CommandReceived);
            TEVENT.Unsubscribe(ref BarcodeChanged);
            TEVENT.Unsubscribe(ref BCRUsedChanged);
        }

        private void SendMessage(LocalPacket packet)
        {
            _socket?.SendAll(packet.ToString());
        }
        private void EventServer_Connected(object s, string ip, bool connected)
        {
            Debugs.Get.ReflowEventSender?.Info($"{ip}, {connected}");

            ConnectedChanged?.Invoke(this, ip, connected);
        }
        private void EventServer_MessageReceived(object s, string ip, string message)
        {
            Debugs.Get.ReflowEventSender?.Info($"{ip}, {message}");

            var parsed = LocalPacket.Parse(message);
            var e = parsed.Contents;
            switch (parsed.GetHeader())
            {
                case LocalPacketType.Command: 
                    CommandReceived?.Invoke(this, e); 
                    break;

                case LocalPacketType.BarcodeChanged:
                    BarcodeChanged?.Invoke(this, e[0]);
                    break;

                case LocalPacketType.BCRUsed:
                    BCRUsedChanged?.Invoke(this, e[0].ToBool());
                    break;

            }
        }
        private void EventServer_MessageSent(object s, string ip, string message)
        {
            Debugs.Get.ReflowEventSender?.Info($"{ip}, {message}");
        }
        private void EventServer_ThrowException(object s, Exception exception)
        {
            Debugs.Get.ReflowEventSender?.Error(exception);
        }

        public void SendRtsmPvChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtsmPvChanged, e1, e2));
        public void SendRtsmSvChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtsmSvChanged, e1, e2));
        public void SendRtsmRecipeChanged(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.RtsmRecipeChanged, e1));
        public void SendRppmPvChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RppmPvChanged, e1, e2));
        public void SendRtpmPvPeakTmpPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvPeakTmpPwiValueChanged, e1, e2));
        public void SendRtpmPvPeakTmpTempValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvPeakTmpTempValueChanged, e1, e2));
        public void SendRtpmPvReflowSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvReflowSlopeValueChanged, e1, e2));
        public void SendRtpmPvReflowPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvReflowPwiValueChanged, e1, e2));
        public void SendRtpmPvReflowTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvReflowTimeValueChanged, e1, e2));
        public void SendRtpmPvPreHeatSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvPreHeatSlopeValueChanged, e1, e2));
        public void SendRtpmPvPreHeatPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvPreHeatPwiValueChanged, e1, e2));
        public void SendRtpmPvPreHeatTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvPreHeatTimeValueChanged, e1, e2));
        public void SendRtpmPvCoolingSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvCoolingSlopeValueChanged, e1, e2));
        public void SendRtpmPvCoolingPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvCoolingPwiValueChanged, e1, e2));
        public void SendRtpmPvCoolingTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPvCoolingTimeValueChanged, e1, e2));
        public void SendRtpmPv2ndSoakSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPv2ndSoakSlopeValueChanged, e1, e2));
        public void SendRtpmPv2ndSoakPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPv2ndSoakPwiValueChanged, e1, e2));
        public void SendRtpmPv2ndSoakTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPv2ndSoakTimeValueChanged, e1, e2));
        public void SendRtpmPv1stSoakSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPv1stSoakSlopeValueChanged, e1, e2));
        public void SendRtpmPv1stSoakPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPv1stSoakPwiValueChanged, e1, e2));
        public void SendRtpmPv1stSoakTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmPv1stSoakTimeValueChanged, e1, e2));
        public void SendRtpmSvPeakTmpPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvPeakTmpPwiValueChanged, e1, e2));
        public void SendRtpmSvPeakTmpTempValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvPeakTmpTempValueChanged, e1, e2));
        public void SendRtpmSvReflowSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvReflowSlopeValueChanged, e1, e2));
        public void SendRtpmSvReflowPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvReflowPwiValueChanged, e1, e2));
        public void SendRtpmSvReflowTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvReflowTimeValueChanged, e1, e2));
        public void SendRtpmSvPreHeatSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvPreHeatSlopeValueChanged, e1, e2));
        public void SendRtpmSvPreHeatPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvPreHeatPwiValueChanged, e1, e2));
        public void SendRtpmSvPreHeatTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvPreHeatTimeValueChanged, e1, e2));
        public void SendRtpmSvCoolingSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvCoolingSlopeValueChanged, e1, e2));
        public void SendRtpmSvCoolingPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvCoolingPwiValueChanged, e1, e2));
        public void SendRtpmSvCoolingTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSvCoolingTimeValueChanged, e1, e2));
        public void SendRtpmSv2ndSoakSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSv2ndSoakSlopeValueChanged, e1, e2));
        public void SendRtpmSv2ndSoakPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSv2ndSoakPwiValueChanged, e1, e2));
        public void SendRtpmSv2ndSoakTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSv2ndSoakTimeValueChanged, e1, e2));
        public void SendRtpmSv1stSoakSlopeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSv1stSoakSlopeValueChanged, e1, e2));
        public void SendRtpmSv1stSoakPwiValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSv1stSoakPwiValueChanged, e1, e2));
        public void SendRtpmSv1stSoakTimeValueChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSv1stSoakTimeValueChanged, e1, e2));
        public void SendRtpmRcpPeakTmpTempValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcpPeakTmpTempValueChanged, e1, e2));
        public void SendRtpmRcpReflowTimeValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcpReflowTimeValueChanged, e1, e2));
        public void SendRtpmRcpReflowTempValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcpReflowTempValueChanged, e1, e2));
        public void SendRtpmRcpPreHeatTimeValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcpPreHeatTimeValueChanged, e1, e2));
        public void SendRtpmRcpPreHeatTempValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcpPreHeatTempValueChanged, e1, e2));
        public void SendRtpmRcpCoolingTimeValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcpCoolingTimeValueChanged, e1, e2));
        public void SendRtpmRcpCoolingSlopeValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcpCoolingSlopeValueChanged, e1, e2));
        public void SendRtpmRcpCoolingTempValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcpCoolingTempValueChanged, e1, e2));
        public void SendRtpmRcp2ndSoakTimeValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcp2ndSoakTimeValueChanged, e1, e2));
        public void SendRtpmRcp2ndSoakSlopeValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcp2ndSoakSlopeValueChanged, e1, e2));
        public void SendRtpmRcp2ndSoakTempValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcp2ndSoakTempValueChanged, e1, e2));
        public void SendRtpmRcp1stSoakTimeValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcp1stSoakTimeValueChanged, e1, e2));
        public void SendRtpmRcp1stSoakSlopeValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcp1stSoakSlopeValueChanged, e1, e2));
        public void SendRtpmRcp1stSoakTempValueChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmRcp1stSoakTempValueChanged, e1, e2));
        public void SendPsaFlowrateChanged(object s, float[] e1) => SendMessage(new LocalPacket(LocalPacketType.PsaFlowrateChanged, e1));
        public void SendTmpWarningUclChanged(object s, float[] e1) => SendMessage(new LocalPacket(LocalPacketType.TmpWarningUclChanged, e1));
        public void SendTmpWarningLclChanged(object s, float[] e1) => SendMessage(new LocalPacket(LocalPacketType.TmpWarningLclChanged, e1));
        public void SendTmpErrorUclChanged(object s, float[] e1) => SendMessage(new LocalPacket(LocalPacketType.TmpErrorUclChanged, e1));
        public void SendTmpErrorLclChanged(object s, float[] e1) => SendMessage(new LocalPacket(LocalPacketType.TmpErrorLclChanged, e1));
        public void SendRtpmSensorChanged(object s, int e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.RtpmSensorChanged, e1, e2));
        public void SendRtpmClosed(object s, bool e1) => SendMessage(new LocalPacket(LocalPacketType.RtpmClosed, e1));
        public void SendCurPowerChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.CurPowerChanged, e1, e2));
        public void SendAccPowerChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.AccPowerChanged, e1, e2));
        public void SendCurN2FluxChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.CurN2FluxChanged, e1, e2));
        public void SendAccN2FluxChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.AccN2FluxChanged, e1, e2));
        public void SendLoginStateChanged(object s, bool e1, string e2, LOGIN_LV e3) => SendMessage(new LocalPacket(LocalPacketType.LoginStateChanged, e1, e2, (int)e3));
        public void SendSubCoolMotorOffChanged(object s, bool e1) => SendMessage(new LocalPacket(LocalPacketType.SubCoolMotorOffChanged, e1));
        public void SendSmemaDelayTimeChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.SmemaDelayTimeChanged, e1));
        public void SendBmsUclChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.BmsUclChanged, e1));
        public void SendBmsLclChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.BmsLclChanged, e1));
        public void SendBmsNameChanged(object s, int e1, string e2) => SendMessage(new LocalPacket(LocalPacketType.BmsNameChanged, e1, e2));
        public void SendBmsUnitChanged(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.BmsUnitChanged, e1));
        public void SendBmsPvChanged(object s, int e1, float e2, float e3) => SendMessage(new LocalPacket(LocalPacketType.BmsPvChanged, e1, e2, e3));
        public void SendBmsSvChanged(object s, int e1, float e2, float e3) => SendMessage(new LocalPacket(LocalPacketType.BmsSvChanged, e1, e2, e3));
        public void SendCvwUclChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.CvwUclChanged, e1));
        public void SendCvwLclChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.CvwLclChanged, e1));
        public void SendCvwUnitChanged(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.CvwUnitChanged, e1));
        public void SendCvwNameChanged(object s, int e1, string e2) => SendMessage(new LocalPacket(LocalPacketType.CvwNameChanged, e1, e2));
        public void SendCvwPvChanged(object s, int e1, decimal e2, decimal e3) => SendMessage(new LocalPacket(LocalPacketType.CvwPvChanged, e1, (float)e2, (float)e3));
        public void SendCvwSvChanged(object s, int e1, decimal e2, decimal e3) => SendMessage(new LocalPacket(LocalPacketType.CvwSvChanged, e1, (float)e2, (float)e3));
        public void SendCvsUclChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.CvsUclChanged, e1));
        public void SendCvsLclChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.CvsLclChanged, e1));
        public void SendCvsNameChanged(object s, int e1, string e2) => SendMessage(new LocalPacket(LocalPacketType.CvsNameChanged, e1, e2));
        public void SendCvsUnitChanged(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.CvsUnitChanged, e1));
        public void SendCvsPvChanged(object s, int e1, float e2, float e3) => SendMessage(new LocalPacket(LocalPacketType.CvsPvChanged, e1, e2, e3));
        public void SendCvsSvChanged(object s, int e1, float e2, float e3) => SendMessage(new LocalPacket(LocalPacketType.CvsSvChanged, e1, e2, e3));
        public void SendAirBlockingTimeChanged(object s, int e1) => SendMessage(new LocalPacket(LocalPacketType.AirBlockingTimeChanged, e1));
        public void SendAirUclChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.AirUclChanged, e1));
        public void SendAirLclChanged(object s, decimal e1) => SendMessage(new LocalPacket(LocalPacketType.AirLclChanged, e1));
        public void SendAirModeChanged(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.AirModeChanged, e1));
        public void SendAirUnitChanged(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.AirUnitChanged, e1));
        public void SendAirPvChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.AirPvChanged, e1, e2));
        public void SendAirSvChanged(object s, float e1, float e2) => SendMessage(new LocalPacket(LocalPacketType.AirSvChanged, e1, e2));
        public void SendTmpPvChanged(object s, int e1, float e2, float e3) => SendMessage(new LocalPacket(LocalPacketType.TmpPvChanged, e1, e2, e3));
        public void SendTmpSvChanged(object s, int e1, float e2, float e3) => SendMessage(new LocalPacket(LocalPacketType.TmpSvChanged, e1, e2, e3));
        public void SendPcbStopCheckTimeChanged(object s, int e1) => SendMessage(new LocalPacket(LocalPacketType.PcbStopCheckTimeChanged, e1));
        public void SendExitButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.ExitButtonClicked));
        public void SendPcbCountResetButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.PcbCountResetButtonClicked));
        public void SendPcbRemoveButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.PcbRemoveButtonClicked));
        public void SendBuzzerOffButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.BuzzerOffButtonClicked));
        public void SendAlarmResetButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.AlarmResetButtonClicked));
        public void SendBypassButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.BypassButtonClicked));
        public void SendCleanButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.CleanButtonClicked));
        public void SendManualStopButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.ManualStopButtonClicked));
        public void SendManualRunButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.ManualRunButtonClicked));
        public void SendAutoStopButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.AutoStopButtonClicked));
        public void SendAutoRunButtonClicked(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.AutoRunButtonClicked));
        public void SendSmemaBwdMachineActivated(object s, int e1, bool e2) => SendMessage(new LocalPacket(LocalPacketType.SmemaBwdMachineActivated, e1, e2));
        public void SendSmemaFwdMachineActivated(object s, int e1, bool e2) => SendMessage(new LocalPacket(LocalPacketType.SmemaFwdMachineActivated, e1, e2));
        public void SendSmemaBlockChanged(object s, int e1, bool e2) => SendMessage(new LocalPacket(LocalPacketType.SmemaBlockChanged, e1, e2));
        public void SendBarcodeSystemTypeChanged(object s, BcdSysType e1) => SendMessage(new LocalPacket(LocalPacketType.BarcodeSystemTypeChanged, e1));
        public void SendBarcodeTriggerChanged(object s, int e1, bool e2) => SendMessage(new LocalPacket(LocalPacketType.BarcodeTriggerChanged, e1, e2));
        public void SendPcbUnloaded(object s, PCBInfo pcb) => SendMessage(new LocalPacket(LocalPacketType.PcbUnloaded, pcb.ToJson()));
        public void SendPcbLoaded(object s, PCBInfo pcb) => SendMessage(new LocalPacket(LocalPacketType.PcbLoaded, pcb.ToJson()));
        public void SendPcbBarcodeRead(object s, int e1, string e2) => SendMessage(new LocalPacket(LocalPacketType.PcbBarcodeRead, e1, e2));
        public void SendPcbOutcountChanged(object s, int e1) => SendMessage(new LocalPacket(LocalPacketType.PcbOutcountChanged, e1));
        public void SendPcbIncountChanged(object s, int e1) => SendMessage(new LocalPacket(LocalPacketType.PcbIncountChanged, e1));
        public void SendPcbCntExistingInReflow(object s, int e1, int e2) => SendMessage(new LocalPacket(LocalPacketType.PcbCntExistingInReflow, e1, e2));
        public void SendJobListChanged(object s, string[] e1) => SendMessage(new LocalPacket(LocalPacketType.JobListChanged, e1));
        public void SendJobFileAutoChangingCompleted(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.JobFileAutoChangingCompleted, e1));
        public void SendJobFileRevised(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.JobFileRevised, e1));
        public void SendJobFileDeleted(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.JobFileDeleted, e1));
        public void SendJobFileCreated(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.JobFileCreated, e1));
        public void SendJobFileSelected(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.JobFileSelected, e1));
        public void SendAlarmBuzzerSwitched(object s, bool e1) => SendMessage(new LocalPacket(LocalPacketType.AlarmBuzzerSwitched, e1));
        public void SendAlarmEnabledSettingChanged(object s, int e1, bool e2) => SendMessage(new LocalPacket(LocalPacketType.AlarmEnabledSettingChanged, e1, e2));
        public void SendAlarmLampSettingChanged(object s, int e1, TOWER_LAMP e2) => SendMessage(new LocalPacket(LocalPacketType.AlarmLampSettingChanged, e1, e2));
        public void SendAlarmTitleSettingChanged(object s, int e1, string e2) => SendMessage(new LocalPacket(LocalPacketType.AlarmTitleSettingChanged, e1, e2));
        public void SendAlarmLevelSettingChanged(object s, int e1, ALARM_LEVEL e2) => SendMessage(new LocalPacket(LocalPacketType.AlarmLevelSettingChanged, e1, e2));
        public void SendAlarmStateChanged(object s, int e1, bool e2, string e3) => SendMessage(new LocalPacket(LocalPacketType.AlarmStateChanged, e1, e2, e3));
        public void SendPcbExists(object s, bool e1) => SendMessage(new LocalPacket(LocalPacketType.PcbExists, e1));
        public void SendStandbyChanged(object s, bool e1) => SendMessage(new LocalPacket(LocalPacketType.StandbyChanged, e1));
        public void SendLampStateChanged(object s, TOWER_LAMP e1) => SendMessage(new LocalPacket(LocalPacketType.LampStateChanged, e1));
        public void SendAlarmedChanged(object s, bool e1) => SendMessage(new LocalPacket(LocalPacketType.AlarmedChanged, e1));
        public void SendOperationTimeChanged(object s, string e1) => SendMessage(new LocalPacket(LocalPacketType.OperationTimeChanged, e1));
        public void SendRunModeChanged(object s, REFLOW_MODE e1) => SendMessage(new LocalPacket(LocalPacketType.RunModeChanged, e1));
        public void SendMmiInitialized(object s, object[] e) => SendMessage(new LocalPacket(LocalPacketType.PlcInitialized));
        public void SendGlobalLanguageChanged(object s, System.Globalization.CultureInfo e1) => SendMessage(new LocalPacket(LocalPacketType.GlobalLanguageChanged));

        public void SendIO00Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO00Changed, io));
        public void SendIO01Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO01Changed, io));
        public void SendIO02Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO02Changed, io));
        public void SendIO03Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO03Changed, io));
        public void SendIO04Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO04Changed, io));
        public void SendIO05Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO05Changed, io));
        public void SendIO06Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO06Changed, io));
        public void SendIO07Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO07Changed, io));
        public void SendIO08Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO08Changed, io));
        public void SendIO09Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO09Changed, io));
        public void SendIO10Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO10Changed, io));
        public void SendIO11Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO11Changed, io));
        public void SendIO12Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO12Changed, io));
        public void SendIO13Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO13Changed, io));
        public void SendIO14Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO14Changed, io));
        public void SendIO15Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO15Changed, io));
        public void SendIO16Changed(int io) => SendMessage(new LocalPacket(LocalPacketType.IO16Changed, io));
    }
}
