using GEM2;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;

namespace SKH_ICN_2F_N70E103M
{
    public partial class GemProtocol : Gem2
    {
        public event TEvent<Lane> RescanBarcode;

        private IRF _rf;
        private EEquipmentState _eqpStatus = EEquipmentState.Down;
        private EControlState _controlStatus = EControlState.Offline;
        private BarcodeInfo _NewBarcodeInfo;
        private BarcodeInfo _NewBarcodeInfo2;
        private PcbLoadConfirmInfo _PcbLoadConfirmInfo;
        private PcbLoadConfirmInfo _PcbLoadConfirmInfo2;
        private bool _IsPcbLoadConfirmReceived = false;
        private bool _IsPcbLoadConfirmReceived2 = false;
        private bool _isAlarmed = false;
        private DateTime _preUnloadedPCBTime = DateTime.Now;
        private bool _is1stPcbUnloaded = false;
        private bool _doPcbLoadRestart1 = false;
        private bool _doPcbLoadRestart2 = false;
        private int _pcbLoadSequenceNo1 = 0;
        private int _pcbLoadSequenceNo2 = 0;

        private bool TryGetLaneIndex(int laneNo, out int laneIndex)
        {
            // Edge PC/GEM 메시지의 LaneNo는 1/2이고, Reflow 내부 레인 배열은 0/1이다.
            // 기존 레거시 흐름은 laneNo - 1을 바로 사용했으므로 비정상 LaneNo가 들어오면 배열 예외로 이어질 수 있다.
            // 정상 1/2 처리 방식은 유지하고, 잘못된 레인만 여기에서 걸러 기존 레거시 동작 범위를 건드리지 않는다.
            laneIndex = laneNo - 1;
            if (laneIndex < 0 || laneIndex > 1)
            {
                Debugs.Get.SKHICN2.Error(new { InvalidLaneNo = laneNo });
                return false;
            }

            return true;
        }

        // Auto reply.
        // S1F3  :  (OS version).

        // [dynamic link scenario]
        // S1F13 : establish communications request.
        // S1F17 : Request online.
        // S2F31 : Date and time set request.
        // S2F37 : Disable event report.
        // S2F35 : Unlink event report.
        // S2F33 : Define report.
        // S2F35 : Link event report.
        // S2F37 : Enable event report.
        // S1F3  : eqp status req

        public GemProtocol(IRF rf) : base()
        {
            Debugs.Get.SKHICN2.Info();

            _rf = rf;

            _rf.JobFileSelected += RF_JobFileSelected;
            _rf.JobFileChangedByUser += RF_JobFileChangedByUser;
            _rf.JobFileChangedByComm += RF_JobFileChangedByComm;
            _rf.JobFileCreated += RF_JobFileCreated;
            _rf.JobFileDeleted += RF_JobFileDeletedByUser;
            _rf.AlarmStateChanged += RF_AlarmStateChanged;
            _rf.TmpSvChanged += RF_TmpSvChanged;
            _rf.BmsSvChanged += RF_BmsSvChanged;
            _rf.CvsSvChanged += RF_CvsSvChanged;
            _rf.CvwSvChanged += RF_CvwSvChanged;
            _rf.AirSvChanged += RF_AirSvChanged;
            _rf.TmpPvChanged += RF_TmpPvChanged;
            _rf.BmsPvChanged += RF_BmsPvChanged;
            _rf.CvsPvChanged += RF_CvsPvChanged;
            _rf.CvwPvChanged += RF_CvwPvChanged;
            _rf.AirPvChanged += RF_AirPvChanged;
            _rf.RppmPvChanged += RF_RppmPvChanged;
            _rf.RtpmSensorChanged += RF_RtpmSensorChanged;
            _rf.RpmsPvChanged += RF_RpmsPvChanged;
            _rf.RtpmPvPreheat_SlopeValueChanged += RF_RtpmPvPreheat_SlopeValueChanged;
            _rf.RtpmPvPreheat_PwiValueChanged += RF_RtpmPvPreheat_PwiValueChanged;
            _rf.RtpmPvSoaking_TimeValueChanged += RF_RtpmPvSoaking_TimeValueChanged;
            _rf.RtpmPvSoaking_PwiValueChanged += RF_RtpmPvSoaking_PwiValueChanged;
            _rf.RtpmPvRampUp_SlopeValueChanged += RF_RtpmPvRampUp_SlopeValueChanged;
            _rf.RtpmPvRampUp_PwiValueChanged += RF_RtpmPvRampUp_PwiValueChanged;
            _rf.RtpmPvReflow_TimeValueChanged += RF_RtpmPvReflow_TimeValueChanged;
            _rf.RtpmPvReflow_PwiValueChanged += RF_RtpmPvReflow_PwiValueChanged;
            _rf.RtpmPvPeakTmp_TempValueChanged += RF_RtpmPvPeakTmp_TempValueChanged;
            _rf.RtpmPvPeakTmp_PwiValueChanged += RF_RtpmPvPeakTmp_PwiValueChanged;
            _rf.RtpmPvCooling_SlopeValueChanged += RF_RtpmPvCooling_SlopeValueChanged;
            _rf.RtpmPvCooling_PwiValueChanged += RF_RtpmPvCooling_PwiValueChanged;
            _rf.PcbLoaded += RF_PcbLoaded;
            _rf.PcbUnloaded += RF_PcbUnloaded;
            _rf.StandbyChanged += RF_StandbyChanged;
            _rf.Ev.IO1604Changed += Ev_IO1604Changed;
            _rf.Ev.IO1605Changed += Ev_IO1605Changed;
        }

        public override void Dispose()
        {
            Debugs.Get.SKHICN2.Info();

            _rf.JobFileSelected -= RF_JobFileSelected;
            _rf.JobFileChangedByUser -= RF_JobFileChangedByUser;
            _rf.JobFileChangedByComm -= RF_JobFileChangedByComm;
            _rf.JobFileCreated -= RF_JobFileCreated;
            _rf.JobFileDeleted -= RF_JobFileDeletedByUser;
            _rf.AlarmStateChanged -= RF_AlarmStateChanged;
            _rf.TmpSvChanged -= RF_TmpSvChanged;
            _rf.BmsSvChanged -= RF_BmsSvChanged;
            _rf.CvsSvChanged -= RF_CvsSvChanged;
            _rf.CvwSvChanged -= RF_CvwSvChanged;
            _rf.AirSvChanged -= RF_AirSvChanged;
            _rf.TmpPvChanged -= RF_TmpPvChanged;
            _rf.BmsPvChanged -= RF_BmsPvChanged;
            _rf.CvsPvChanged -= RF_CvsPvChanged;
            _rf.CvwPvChanged -= RF_CvwPvChanged;
            _rf.AirPvChanged -= RF_AirPvChanged;
            _rf.RppmPvChanged -= RF_RppmPvChanged;
            _rf.RtpmSensorChanged -= RF_RtpmSensorChanged;
            _rf.RpmsPvChanged -= RF_RpmsPvChanged;
            _rf.RtpmPvPreheat_SlopeValueChanged -= RF_RtpmPvPreheat_SlopeValueChanged;
            _rf.RtpmPvPreheat_PwiValueChanged -= RF_RtpmPvPreheat_PwiValueChanged;
            _rf.RtpmPvSoaking_TimeValueChanged -= RF_RtpmPvSoaking_TimeValueChanged;
            _rf.RtpmPvSoaking_PwiValueChanged -= RF_RtpmPvSoaking_PwiValueChanged;
            _rf.RtpmPvRampUp_SlopeValueChanged -= RF_RtpmPvRampUp_SlopeValueChanged;
            _rf.RtpmPvRampUp_PwiValueChanged -= RF_RtpmPvRampUp_PwiValueChanged;
            _rf.RtpmPvReflow_TimeValueChanged -= RF_RtpmPvReflow_TimeValueChanged;
            _rf.RtpmPvReflow_PwiValueChanged -= RF_RtpmPvReflow_PwiValueChanged;
            _rf.RtpmPvPeakTmp_TempValueChanged -= RF_RtpmPvPeakTmp_TempValueChanged;
            _rf.RtpmPvPeakTmp_PwiValueChanged -= RF_RtpmPvPeakTmp_PwiValueChanged;
            _rf.RtpmPvCooling_SlopeValueChanged -= RF_RtpmPvCooling_SlopeValueChanged;
            _rf.RtpmPvCooling_PwiValueChanged -= RF_RtpmPvCooling_PwiValueChanged;
            _rf.PcbLoaded -= RF_PcbLoaded;
            _rf.PcbUnloaded -= RF_PcbUnloaded;
            _rf.StandbyChanged -= RF_StandbyChanged;
            _rf.Ev.IO1604Changed -= Ev_IO1604Changed;
            _rf.Ev.IO1605Changed -= Ev_IO1605Changed;

            base.Dispose();
        }

        public new void Start()
        {
            Debugs.Get.SKHICN2.Info();

            _isAlarmed = _rf.Pv.IsAlarmed;

            SetGemConfig();

            AddSVIDs();
            AddECIDs();
            AddCEIDs();
            AddALIDs();
            AddRCMDs();

            DisableAutoReply();

            // Set Ec Values.
            SetSvValue(Svid.ControlStatus, _controlStatus.ToIntStr());
            SetSvValue(Svid.EqpStatus, _eqpStatus.ToIntStr());
            SetSvValue(Svid.Alcd, null);
            SetSvValue(Svid.Alid, null);
            SetSvValue(Svid.Altx, null);
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev);
            SetSvValue(Svid.PcbId, null);
            SetSvValue(Svid.LaneNo, null);
            SetSvValue(Svid.RailWidth, _rf.Pv.CvwPvs[0].ToString("0.0"));
            SetSvValue(Svid.LotId, null);
            SetSvValue(Svid.TactTime, "00:00:00");
            SetSvValue(Svid.CycleTime, "00:00:00");
            SetSvValue(Svid.KicDataTime, "00:00:00");
            SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt);
            InitSvid1014PcbIdList();
            SetSvValue(Svid.PcbId2, null);
            SetSvValue(Svid.LaneNo2, null);
            SetSvValue(Svid.OperId, null);
            SetSvValue(Svid.ProdId, null);
            SetSvValue(Svid.PcbIncount1, _rf.Pv.InCountOfLanes[0].ToString());
            SetSvValue(Svid.PcbIncount2, _rf.Pv.InCountOfLanes[1].ToString());
            SetSvValue(Svid.PcbOutcount1, _rf.Pv.OutCountOfLanes[0].ToString());
            SetSvValue(Svid.PcbOutcount2, _rf.Pv.OutCountOfLanes[1].ToString());

            // Set SV Values.;

            base.Start();
        }

        protected virtual void OnExcepted(Exception ex)
        {
            Debugs.Get.SKHICN2.Error(ex);
        }

        protected override void OnControlStateChanged(ControlState controlState)
        {
            base.OnControlStateChanged(controlState);

            if (controlState == ControlState.Remote)
            {
                SendS6F11_ControlStatusChangeOnlineRemote();
            }
            else if (controlState == ControlState.Local)
            {
                SendS6F11_ControlStatusChangeOnlineLocal();
            }
            else
            {
                SendS6F11_ControlStatusChangeOffline();
            }
        }

        protected override void OnEventOccurred(EventID eventId, int msgId)
        {
            switch (eventId)
            {
                case EventID.TransactionTimeout:
                    //OnS9F9(msgId);
                    break;
            }
        }

        // 260526 jdh
        public EventHandler<Received5Complete> Received5CompleteEvent;

        public async void StartPcbLoadSequence1(BarcodeInfo barcodeInfo)
        {
            if (barcodeInfo == null)
            {
                Debugs.Get.SKHICN2.Error("StartPcbLoadSequence1 barcodeInfo is null.");
                return;
            }
            Debugs.Get.SKHICN2.Info(new { BarcodInfo = barcodeInfo.ToJson() });

            if (barcodeInfo.Equals(_NewBarcodeInfo))
            {
                return;
            }

            var laneNo = barcodeInfo.LaneNo;
            int laneIndex;
            if (!TryGetLaneIndex(laneNo, out laneIndex))
            {
                // 비정상 레인 번호는 PCB_LOAD를 진행하지 않는다.
                // 이전 보드 정보 초기화나 SMEMA 허가 흐름을 건드리지 않아 정상 레인 동작에 영향이 없도록 한다.
                return;
            }

            var sequenceNo = System.Threading.Interlocked.Increment(ref _pcbLoadSequenceNo1);
            _NewBarcodeInfo = barcodeInfo;

            var barcode = _NewBarcodeInfo.Barcode;
            var cvw = _rf.Pv.CvwPvs[laneIndex];

            _IsPcbLoadConfirmReceived = false;
            _PcbLoadConfirmInfo = null;
            // 새 PCB_LOAD 확인 전에는 이전 보드 판정이 실제 투입 PCB에 붙지 않게 비운다.
            // Confirm=T를 새로 받기 전까지는 SendRequest8 OK가 나가면 안 된다.
            _rf.SetLatestBoardInfo(laneIndex, null);
            _rf.SetLatestBarcodeInfo(laneIndex, string.Empty);
            SendS6F11_PcbLoad(laneNo, barcode, cvw);

            while (!_IsPcbLoadConfirmReceived)
            {
                if (sequenceNo != _pcbLoadSequenceNo1)
                {
                    // 더 늦게 깨어난 이전 대기 루프가 새 PCB_LOAD 결과를 자기 결과로 처리하지 않도록 종료한다.
                    Debugs.Get.SKHICN2.Info(new { PcbLoadSequenceCanceled = true, laneNo, barcode });
                    return;
                }
                Debugs.Get.SKHICN2.Info("is pcb load confirm received waiting...");
                await Task.Delay(1000);
            }

            if (sequenceNo != _pcbLoadSequenceNo1 || _PcbLoadConfirmInfo == null)
            {
                Debugs.Get.SKHICN2.Error(new { InvalidPcbLoadConfirmState = true, laneNo, barcode });
                return;
            }


            Debugs.Get.SKHICN2.Info(new { _PcbLoadConfirmInfo.ConfirmFlag });

            if (_PcbLoadConfirmInfo.ConfirmFlag == "T")
            {
                var result = new Received5Complete(laneNo, "T", _PcbLoadConfirmInfo);
                Received5CompleteEvent?.Invoke(this, result);
                if (!result.Accepted)
                {
                    // PCB IN으로 이미 종료된 요청의 늦은 Confirm=T는 보드 정보에도 남기지 않는다.
                    Debugs.Get.SKHICN2.Info(new { PcbLoadConfirmNotApplied = true, laneNo, barcode });
                }

                // 260526 jdh
                //if (laneNo == 1)
                //{
                //    _rf.WriteD1206_12_SmemaPulse(Lane.Lane1);
                //}
                //else if (laneNo == 2)
                //{
                //    _rf.WriteD1206_12_SmemaPulse(Lane.Lane2);
                //}
            }
            else if (_PcbLoadConfirmInfo.ConfirmFlag == "R")
            {
                var result = new Received5Complete(laneNo, "R");
                Received5CompleteEvent?.Invoke(this, result);
                if (!result.Accepted)
                {
                    // PCB IN 뒤 도착한 이전 요청의 R 판정으로 현재 작업의 레시피를 바꾸지 않는다.
                    Debugs.Get.SKHICN2.Info(new { PcbLoadRecipeChangeNotApplied = true, laneNo, barcode });
                    return;
                }

                SendS6F11_PPSelect(_PcbLoadConfirmInfo.RecipeName);
                _rf.ChangeJob(_PcbLoadConfirmInfo.RecipeName);

                if (laneNo == 1)
                {
                    _doPcbLoadRestart1 = true;
                }
                else if (laneNo == 2)
                {
                    _doPcbLoadRestart2 = true;
                }
            }
            else if (_PcbLoadConfirmInfo.ConfirmFlag == "F")
            {
                var result = new Received5Complete(laneNo, "F");
                Received5CompleteEvent?.Invoke(this, result);
                if (!result.Accepted)
                {
                    // 이미 무효화된 요청의 F 판정은 로그와 Request08 NG로만 정리하고 작업자 팝업을 다시 띄우지 않는다.
                    Debugs.Get.SKHICN2.Info(new { PcbLoadFailureNotDisplayed = true, laneNo, barcode });
                    return;
                }
                // 260425 jdh 해당 메세지박스가 무한으로 발생하는 문제 발생 -> MessageBox로 수정
                //MsgBox2.ShowDialog(_rf.MainForm, "S2F41 : PCB_LOAD_CONFIRM", _PcbLoadConfirmInfo.ConfirmMsg, TsmLangs.OK);
                MessageBox.Show("S2F41 : PCB_LOAD_CONFIRM", _PcbLoadConfirmInfo.ConfirmMsg, MessageBoxButtons.OK);
            }
        }

        public async void StartPcbLoadSequence2(BarcodeInfo barcodeInfo)
        {
            if (barcodeInfo == null)
            {
                Debugs.Get.SKHICN2.Error("StartPcbLoadSequence2 barcodeInfo is null.");
                return;
            }
            Debugs.Get.SKHICN2.Info(new { Barcode = barcodeInfo.ToJson() });

            if (barcodeInfo.Equals(_NewBarcodeInfo2))
            {
                return;
            }

            var laneNo = barcodeInfo.LaneNo;
            int laneIndex;
            if (!TryGetLaneIndex(laneNo, out laneIndex))
            {
                // 비정상 레인 번호는 PCB_LOAD를 진행하지 않는다.
                // 이전 보드 정보 초기화나 SMEMA 허가 흐름을 건드리지 않아 정상 레인 동작에 영향이 없도록 한다.
                return;
            }

            var sequenceNo = System.Threading.Interlocked.Increment(ref _pcbLoadSequenceNo2);
            _NewBarcodeInfo2 = barcodeInfo;

            var barcode = _NewBarcodeInfo2.Barcode;
            var cvw = _rf.Pv.CvwPvs[laneIndex];

            _IsPcbLoadConfirmReceived2 = false;
            _PcbLoadConfirmInfo2 = null;
            // 새 PCB_LOAD 확인 전에는 이전 보드 판정이 실제 투입 PCB에 붙지 않게 비운다.
            // Confirm=T를 새로 받기 전까지는 SendRequest8 OK가 나가면 안 된다.
            _rf.SetLatestBoardInfo(laneIndex, null);
            _rf.SetLatestBarcodeInfo(laneIndex, string.Empty);
            SendS6F11_PcbLoad(laneNo, barcode, cvw);

            while (!_IsPcbLoadConfirmReceived2)
            {
                if (sequenceNo != _pcbLoadSequenceNo2)
                {
                    // 더 늦게 깨어난 이전 대기 루프가 새 PCB_LOAD 결과를 자기 결과로 처리하지 않도록 종료한다.
                    Debugs.Get.SKHICN2.Info(new { PcbLoadSequenceCanceled = true, laneNo, barcode });
                    return;
                }
                Debugs.Get.SKHICN2.Info("is pcb load confirm received waiting 2...");
                await Task.Delay(1000);
            }

            if (sequenceNo != _pcbLoadSequenceNo2 || _PcbLoadConfirmInfo2 == null)
            {
                Debugs.Get.SKHICN2.Error(new { InvalidPcbLoadConfirmState = true, laneNo, barcode });
                return;
            }

            Debugs.Get.SKHICN2.Info(new { _PcbLoadConfirmInfo2.ConfirmFlag });

            if (_PcbLoadConfirmInfo2.ConfirmFlag == "T")
            {
                var result = new Received5Complete(laneNo, "T", _PcbLoadConfirmInfo2);
                Received5CompleteEvent?.Invoke(this, result);
                if (!result.Accepted)
                {
                    // PCB IN으로 이미 종료된 요청의 늦은 Confirm=T는 보드 정보에도 남기지 않는다.
                    Debugs.Get.SKHICN2.Info(new { PcbLoadConfirmNotApplied = true, laneNo, barcode });
                }
                //if (laneNo == 1)
                //{
                //    _rf.WriteD1206_12_SmemaPulse(Lane.Lane1);
                //}
                //else if (laneNo == 2)
                //{
                //    _rf.WriteD1206_12_SmemaPulse(Lane.Lane2);
                //}
            }
            else if (_PcbLoadConfirmInfo2.ConfirmFlag == "R")
            {
                var result = new Received5Complete(laneNo, "R");
                Received5CompleteEvent?.Invoke(this, result);
                if (!result.Accepted)
                {
                    // PCB IN 뒤 도착한 이전 요청의 R 판정으로 현재 작업의 레시피를 바꾸지 않는다.
                    Debugs.Get.SKHICN2.Info(new { PcbLoadRecipeChangeNotApplied = true, laneNo, barcode });
                    return;
                }

                SendS6F11_PPSelect(_PcbLoadConfirmInfo2.RecipeName);
                _rf.ChangeJob(_PcbLoadConfirmInfo2.RecipeName);


                if (laneNo == 1)
                {
                    _doPcbLoadRestart1 = true;
                }
                else if (laneNo == 2)
                {
                    _doPcbLoadRestart2 = true;
                }
            }
            else if (_PcbLoadConfirmInfo2.ConfirmFlag == "F")
            {
                var result = new Received5Complete(laneNo, "F");
                Received5CompleteEvent?.Invoke(this, result);
                if (!result.Accepted)
                {
                    // 이미 무효화된 요청의 F 판정은 로그와 Request08 NG로만 정리하고 작업자 팝업을 다시 띄우지 않는다.
                    Debugs.Get.SKHICN2.Info(new { PcbLoadFailureNotDisplayed = true, laneNo, barcode });
                    return;
                }
                // 260425 jdh 해당 메세지박스가 무한으로 발생하는 문제 발생 -> MessageBox로 수정
                //MsgBox2.ShowDialog(_rf.MainForm, "S2F41 : PCB_LOAD_CONFIRM", _PcbLoadConfirmInfo2.ConfirmMsg, TsmLangs.OK);
                MessageBox.Show("S2F41 : PCB_LOAD_CONFIRM", _PcbLoadConfirmInfo2.ConfirmMsg, MessageBoxButtons.OK);
            }
        }

        private void SetGemConfig()
        {
            Gem.SetIP(CFG.Get.IP);
            Gem.Port = (short)CFG.Get.Port;
            Gem.PassiveMode = (short)(CFG.Get.PassiveMode ? 1 : 0);
            Gem.DeviceID = (short)CFG.Get.DeviceID;
            Gem.T3 = (short)CFG.Get.T3;
            Gem.T5 = (short)CFG.Get.T5;
            Gem.T6 = (short)CFG.Get.T6;
            Gem.T7 = (short)CFG.Get.T7;
            Gem.T8 = (short)CFG.Get.T8;
            Gem.RetryCount = (short)CFG.Get.RetryCount;
            Gem.LinkTestInterval = (short)CFG.Get.LinkTestInterval;

            Gem.SetModelName(CFG.Get.ModelName);
            Gem.SetSoftRev(CFG.Get.SoftRev);

            if (CFG.Get.TimeFormat == 0)
            {
                Gem.SetTimeFormat(12);
            }
            else
            {
                Gem.SetTimeFormat(16);
            }
            Gem.SetLogRetention(30);

            Gem.SetLogFile($@"Logs\GemLog\GEM.LOG");

            // S9계열 error메세지를 거르기 위하여 미리 포멧을 정의.
            //Gem.SetFormatFile(string.Format("FORMAT.SML"));
            //// 메시지 포멧 체크 사용 설정.
            //Gem.SetFormatCheck(false);

            // 연결 횟수 설정.
            Gem.CommRequest = 3;
        }

        private void AddALIDs()
        {
            var alids = typeof(Alid).GetAllCustomAttributes<AlidAttribute>();
            for (int i = 0; i < alids?.Count; i++)
            {
                if (alids[i] != null)
                {
                    AddALID(alids[i].ID, alids[i].Altx);
                }
            }
        }

        private void AddCEIDs()
        {
            var ceids = typeof(Ceid).GetAllCustomAttributes<CeidAttribute>();
            for (int i = 0; i < ceids?.Count; i++)
            {
                if (ceids[i] != null)
                    Gem?.AddCEID(ceids[i].ID, ceids[i].Name, ceids[i].Comment);
            }
        }

        private void AddRCMDs()
        {
            var rcmds = typeof(Rcmd).GetAllCustomAttributes<StringValueAttribute>();
            for (int i = 0; i < rcmds?.Count; i++)
            {
                if (rcmds[i] != null)
                    Gem?.AddRemoteCommand(rcmds[i].StringValue);
            }
        }

        private void AddECIDs()
        {
            var ecids = typeof(Ecid).GetAllCustomAttributes<EcidAttribute>();

            for (int i = 0; i < ecids?.Count; i++)
            {
                if (ecids[i] != null)
                {
                    AddECID(ecids[i].ID, ecids[i].Name, ecids[i].Unit, ecids[i].Format, ecids[i].Value);
                }
            }
        }

        private void AddSVIDs()
        {
            var svids = typeof(Svid).GetAllCustomAttributes<SvidAttribute>();
            for (int i = 0; i < svids?.Count; i++)
            {
                if (svids[i] != null)
                {
                    Gem?.AddSVID(svids[i].ID, svids[i].Name, svids[i].Format, svids[i].Unit);
                }
            }
        }

        private void InitSvid1014PcbIdList()
        {
            int svid = (int)Svid.PcbIdList;
            AddObject(svid);
            AddLOpen(svid);
            {
                AddLOpen(svid);
                {
                    AddA(svid, "1");
                    AddLOpen(svid);
                    {

                    }
                    AddLClose(svid);
                }
                AddLClose(svid);
                AddLOpen(svid);
                {
                    AddA(svid, "2");
                    AddLOpen(svid);
                    {

                    }
                    AddLClose(svid);
                }
                AddLClose(svid);
            }
            AddLClose(svid);
        }

        private void DisableAutoReply()
        {
            Gem.DisableAutoReply(2, 15);

            Gem.DisableAutoReply(2, 33); //
            Gem.DisableAutoReply(2, 35);

            Gem.DisableAutoReply(2, 41);

            Gem.DisableAutoReply(7, 17);
            Gem.DisableAutoReply(7, 19);
            Gem.DisableAutoReply(7, 25);

            Gem.DisableAutoReply(10, 3);
            Gem.DisableAutoReply(10, 5);
        }

        private void SetSvValue(Svid vid, string value)
        {
            Debugs.Get.SKHICN2Data.Info(new { SVID = vid, SVAL = value });
            SetSVIDValue((int)vid, value);
        }

        private void SetSVValue_PcbIDList()
        {
            var pcbs1 = _rf.GetLoadedPCBList(Lane.Lane1);
            var pcbs2 = _rf.GetLoadedPCBList(Lane.Lane2);

            int svid = (int)Svid.PcbIdList;
            AddObject(svid);

            AddLOpen(svid);
            {
                AddLOpen(svid);
                {
                    AddA(svid, "1");
                    AddLOpen(svid);
                    {
                        for (int i = 0; i < pcbs1?.Count; i++)
                        {
                            if (pcbs1[i].BoardInfo is BarcodeInfo info)
                            {
                                AddA(svid, info.Barcode);
                            }
                        }
                    }
                    AddLClose(svid);
                }
                AddLClose(svid);
                //AddLOpen(svid);
                //{
                //    AddA(svid, "2");
                //    AddLOpen(svid);
                //    {
                //        AddLOpen(svid);
                //        {
                //            for (int i = 0; i < pcbs2?.Count; i++)
                //            {
                //                if (pcbs2[i].BoardInfo is BarcodeInfo info)
                //                {
                //                    AddA(svid, info.Barcode);
                //                }
                //            }
                //        }
                //        AddLClose(svid);
                //    }
                //    AddLClose(svid);
                //}
                //AddLClose(svid);
            }
            AddLClose(svid);
        }

    }

    // 260526 jdh
    public class Received5Complete
    {
        public int Ch { get; set; }
        public string Result { get; set; }
        public PcbLoadConfirmInfo BoardInfo { get; private set; }
        public bool Accepted { get; set; }

        public Received5Complete(int ch, string result, PcbLoadConfirmInfo boardInfo = null)
        {
            Ch = ch;
            Result = result;
            BoardInfo = boardInfo;
        }
    }
}
