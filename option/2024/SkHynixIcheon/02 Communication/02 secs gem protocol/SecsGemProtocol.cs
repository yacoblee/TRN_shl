using GEM2;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;


namespace SkHynixIcheon
{
    public partial class SecsGemProtocol : Gem2
    {
        public enum EEqpStatus
        {
            Down = 1,       //장비 Fault 상태 + 적색 경광등
            Idle = 2,       //RCP 변경 상태 or Yellow 경광등  
            Run = 4,        //장비 모드 상태(Run) + 녹색 경광등 
            //Standby,  //미사용(Run으로 통합).
            //Pause,    //미사용(상황에 따라 Down / Idle / Run 으로 운영)
        }

        public enum EControlState
        {
            Offline = 1,
            Local = 4,
            Remote = 5,
        }

        public event TEvent<Lane> RescanBarcode;

        private IRF _rf;
        private EEqpStatus _eqpStatus = EEqpStatus.Down;
        private EControlState _controlStatus = EControlState.Offline;

        // for pcb load control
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

        public SecsGemProtocol(IRF rf) : base()
        {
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

        public async void StartPcbLoadSequence(BarcodeInfo barcodeInfo)
        {
            if (barcodeInfo == null)
            {
                return;
            }
            if (barcodeInfo.Equals(_NewBarcodeInfo))
            {
                return;
            }

            _NewBarcodeInfo = barcodeInfo;

            var laneNo = _NewBarcodeInfo.LaneNo;
            var barcode = _NewBarcodeInfo.Barcode;
            var cvw = _rf.Pv.CvwPvs[laneNo - 1];

            _IsPcbLoadConfirmReceived = false;
            SendS6F1_PcbLoad(laneNo, barcode, cvw);

            while (!_IsPcbLoadConfirmReceived)
            {
                Logs.Get.SKHIC.Info("is pcb load confirm received waiting...");
                await Task.Delay(1000);
            }


            Logs.Get.SKHIC.Info($"_PcbLoadConfirmInfo.ConfirmFlag == {_PcbLoadConfirmInfo.ConfirmFlag}");
            if (_PcbLoadConfirmInfo.ConfirmFlag == "T")
            {
                _rf.SetLatestBoardInfo(laneNo - 1, _PcbLoadConfirmInfo);
                if (laneNo == 1)
                {
                    _rf.WriteD1206_12_SmemaPulse(Lane.Lane1);
                }
                else if (laneNo == 2)
                {
                    _rf.WriteD1206_12_SmemaPulse(Lane.Lane2);
                }
            }
            else if (_PcbLoadConfirmInfo.ConfirmFlag == "R")
            {
                SendS6F1_PPSelect(_PcbLoadConfirmInfo.RecipeName);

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
                MsgBox2.ShowDialog(null, "S2F41 : PCB_LOAD_CONFIRM", _PcbLoadConfirmInfo.ConfirmMsg, TsmLangs.OK);
            }
        }

        public async void StartPcbLoadSequence2(BarcodeInfo barcodeInfo)
        {
            if (barcodeInfo == null)
            {
                return;
            }
            if (barcodeInfo.Equals(_NewBarcodeInfo2))
            {
                return;
            }

            _NewBarcodeInfo2 = barcodeInfo;

            var laneNo = _NewBarcodeInfo2.LaneNo;
            var barcode = _NewBarcodeInfo2.Barcode;
            var cvw = _rf.Pv.CvwPvs[laneNo - 1];

            _IsPcbLoadConfirmReceived2 = false;
            SendS6F1_PcbLoad(laneNo, barcode, cvw);

            while (!_IsPcbLoadConfirmReceived2)
            {
                Logs.Get.SKHIC.Info("is pcb load confirm received waiting 2...");
                await Task.Delay(1000);
            }

            Logs.Get.SKHIC.Info($"_PcbLoadConfirmInfo.ConfirmFlag2 == {_PcbLoadConfirmInfo2.ConfirmFlag}");
            if (_PcbLoadConfirmInfo2.ConfirmFlag == "T")
            {
                _rf.SetLatestBoardInfo(laneNo - 1, _PcbLoadConfirmInfo2);
                if (laneNo == 1)
                {
                    _rf.WriteD1206_12_SmemaPulse(Lane.Lane1);
                }
                else if (laneNo == 2)
                {
                    _rf.WriteD1206_12_SmemaPulse(Lane.Lane2);
                }
            }
            else if (_PcbLoadConfirmInfo2.ConfirmFlag == "R")
            {
                SendS6F1_PPSelect(_PcbLoadConfirmInfo2.RecipeName);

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
                MsgBox2.ShowDialog(null, "S2F41 : PCB_LOAD_CONFIRM", _PcbLoadConfirmInfo2.ConfirmMsg, TsmLangs.OK);
            }
        }

        public new void Start()
        {
            _isAlarmed = _rf.Pv.IsAlarmed;

            SetGemConfig();

            InitSVID();
            InitECID();
            InitCEID();
            InitALID();
            InitRCMD();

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
            Logs.Get.SKHIC.Error(ex);
        }

        protected override void OnControlStateChanged(ControlState controlState)
        {
            base.OnControlStateChanged(controlState);

            if (controlState == ControlState.Remote)
            {
                SendS6F1_ControlStatusChangeOnlineRemote();
            }
            else if (controlState == ControlState.Local)
            {
                SendS6F1_ControlStatusChangeOnlineLocal();
            }
            else
            {
                SendS6F1_ControlStatusChangeOffline();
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

        private void InitALID()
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

        private void InitCEID()
        {
            var ceids = typeof(Ceid).GetAllCustomAttributes<CeidAttribute>();
            for (int i = 0; i < ceids?.Count; i++)
            {
                if (ceids[i] != null)
                    Gem?.AddCEID(ceids[i].ID, ceids[i].Name, ceids[i].Comment);
            }
        }

        private void InitRCMD()
        {
            var rcmds = typeof(Rcmd).GetAllCustomAttributes<StringValueAttribute>();
            for (int i = 0; i < rcmds?.Count; i++)
            {
                if (rcmds[i] != null)
                    Gem?.AddRemoteCommand(rcmds[i].StringValue);
            }
        }

        private void InitECID()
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

        private void InitSVID()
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

        #region Set & Get Sv Ecv

        private string GetEcValue(Ecid ecid)
        {
            string value = "";
            Gem.GetECValue((int)ecid, ref value);
            return value;
        }

        private void SetEcValue(Ecid id, string value)
        {
            Gem.SetECValue((int)id, value);
        }

        private string GetSvValue(Svid svid)
        {
            return GetSVIDValue((int)svid);
        }

        private void SetSvValue(Svid vid, string value)
        {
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
                AddLOpen(svid);
                {
                    AddA(svid, "2");
                    AddLOpen(svid);
                    {
                        for (int i = 0; i < pcbs2?.Count; i++)
                        {
                            if (pcbs2[i].BoardInfo is BarcodeInfo info)
                            {
                                AddA(svid, info.Barcode);
                            }
                        }
                    }
                    AddLClose(svid);
                }
                AddLClose(svid);
            }
            AddLClose(svid);
        }

        #endregion

        #region SECS/GEM Message Handler

        #region S2

        protected override void OnS2F15Received(int id, short wbit, int length)
        {
            var setEcids = new Dictionary<int, string>();

            var count = GetLOpen(id);
            {
                for (int i = 0; i < count; i++)
                {
                    GetLOpen(id);
                    {
                        try
                        {
                            var ecidInfo = typeof(Ecid).GetAllCustomAttributes<EcidAttribute>();
                            var ecid = (int)GetU2(id);
                            //var ecv = GetU4(id).ToString();
                            string ecv = "";
                            Gem.GetItem(id, ref ecv);
                            setEcids.TrySet(ecid, ecv);
                        }
                        catch (Exception)
                        {

                        }
                    }
                    GetLClose(id);
                }
            }
            GetLClose(id);

            try
            {
                for (int i = 0; i < setEcids?.Count; i++)
                {
                    var value = setEcids.ElementAt(i);
                    SetEcValue(value.Key, value.Value);
                }
                ReplyS2F16(id, 0);
            }
            catch (Exception ex)
            {
                ReplyS2F16(id, 1);
            }
        }

        protected virtual void ReplyS2F16(int id, byte ack)
        {
            using (var reply = new ReplyMsg(Gem, id))
            {
                var rid = reply.ReplyId;
                AddB(rid, ack);
            }
        }

        protected override void OnS2F33DefineReportReceived(int id, short wbit, int length)
        {
            //var rptidVid = new Dictionary<int, List<string>>();
            //// define이 사양대로 됐는지 확인.
            //using (var l1 = new GetList(Gem, id))
            //{
            //    var dataid = GetU4(id);

            //    using (var l2 = new GetList(Gem, id))
            //    {
            //        var listCount = l2.ListCount;
            //        for (int i = 0; i < listCount; i++)
            //        {
            //            using (var l3 = new GetList(Gem, id))
            //            {
            //                var rptid = GetU4(id);
            //                var vids = new List<string>();
            //                using (var l4 = new GetList(Gem, id))
            //                {
            //                    for (int j = 0; j < l4.ListCount; j++)
            //                    {
            //                        var vid = GetA(id);
            //                        vids.Add(vid);
            //                    }
            //                }
            //                rptidVid.TrySet((int)rptid, vids);
            //            }
            //        }
            //    }
            //}



            // 다시 자동 응답으로 변경.
            ResetAutoReply(id);
        }

        protected override void OnS2F35LinkEventReceived(int id, short wbit, int length)
        {
            //var linkEvents = new Dictionary<double, List<double>>();
            //// define이 사양대로 됐는지 확인.
            //using (new GetList(Gem, id))
            //{
            //    var dataid = GetU4(id);
            //    using (var l2 = new GetList(Gem, id))
            //    {
            //        var listCount = l2.ListCount;
            //        for (int i = 0; i < listCount; i++)
            //        {
            //            using (new GetList(Gem, id))
            //            {
            //                var ceid = GetU4(id);
            //                var rptids = new List<double>();
            //                using (var l4 = new GetList(Gem, id))
            //                {
            //                    for (int j = 0; j < l4.ListCount; j++)
            //                    {
            //                        var rptid = GetU4(id);
            //                        rptids.Add(rptid);
            //                    }
            //                }
            //                linkEvents.TrySet(ceid, rptids);
            //            }
            //        }
            //    }
            //}

            //var ceidRptidPair = typeof(Ceid).GetAllCustomAttributes<CeidAttribute>().ToDictionary(x => x.ID, x=> x.ID);

            //if (ceidRptidPair.Where(x => x.Key == x.Value)
            //{

            //}



            // 다시 자동 응답으로 변경.
            ResetAutoReply(id);
        }

        protected override void OnS2F41Received(int id, short wbit, int length)
        {
            string rcmd;

            var values = new Dictionary<string, string>();

            GetLOpen(id);
            {
                rcmd = GetA(id);
                var count = GetLOpen(id);
                {
                    for (int i = 0; i < count; i++)
                    {
                        GetLOpen(id);
                        {
                            var cpname = GetA(id);
                            var value = GetA(id);
                            values.Add(cpname, value);
                        }
                        GetLClose(id);
                    }
                }
                GetLClose(id);
            }
            GetLClose(id);

            Logs.Get.SKHIC.Info($"{rcmd}");
            switch (rcmd.StringValueToEnum<Rcmd>())
            {
                case Rcmd.Start: OnS2F41Received_Start(id, values); break;

                case Rcmd.ControlMode: OnS2F41Received_ControlMode(id, values); break;

                case Rcmd.PcbLoadConfirm: OnS2F41Received_PcbLoadConfirm(id, values); break;

                case Rcmd.PpSelect: OnS2F41Received_PpSelect(id, values); break;
            }
        }

        private void OnS2F41Received_Start(int id, Dictionary<string, string> values)
        {
            var results = new Dictionary<string, CPACK>();

            if (values.ContainsKey("COMMENT") && !values["COMMENT"].IsNullOrEmpty())
            {
                results.Add("COMMENT", CPACK.Ok);
            }
            else
            {
                results.Add("COMMENT", CPACK.IllegalValueForCpval);
            }

            ReplyS2F42(id, HCACK.OK, results);

            _rf.ChangeReflowMode(REFLOW_MODE.AUTO);
        }

        private void OnS2F41Received_ControlMode(int id, Dictionary<string, string> values)
        {
            var results = new Dictionary<string, CPACK>();

            if (!values.ContainsKey("MODE"))
            {
                results.TrySet("MODE", CPACK.IllegalFormatForCpval);
                ReplyS2F42(id, HCACK.InvalidObject, results);
                return;
            }
            if (values["MODE"].IsNullOrEmpty())
            {
                results.TrySet("MODE", CPACK.IllegalValueForCpval);
            }

            results.Add("MODE", CPACK.IllegalValueForCpval);

            ReplyS2F42(id, HCACK.OK, results);

            if (values.ContainsKey("MODE") && !values["MODE"].IsNullOrEmpty())
            {
                switch (values["MODE"].ToInt())
                {
                    case 1: ChangeControlState(ControlState.Offline); break;
                    case 4: ChangeControlState(ControlState.Local); break;
                    case 5: ChangeControlState(ControlState.Remote); break;
                }
            }
        }

        private void OnS2F41Received_PcbLoadConfirm(int id, Dictionary<string, string> values)
        {
            Logs.Get.SKHIC.Info();
            try
            {
                var info = new PcbLoadConfirmInfo();
                var results = new Dictionary<string, CPACK>();

                if (values.ContainsKey("CONFIRM_FLAG"))
                {
                    info.ConfirmFlag = values["CONFIRM_FLAG"];
                    results.Add("CONFIRM_FLAG", CPACK.Ok);
                }
                if (values.ContainsKey("PCB_ID"))
                {
                    info.PcbId = values["PCB_ID"];
                    results.Add("PCB_ID", CPACK.Ok);
                }
                if (values.ContainsKey("LOT_ID"))
                {
                    info.LotId = values["LOT_ID"];
                    results.Add("LOT_ID", CPACK.Ok);
                }
                if (values.ContainsKey("OPER_ID"))
                {
                    info.OperId = values["OPER_ID"];
                    results.Add("OPER_ID", CPACK.Ok);
                }
                if (values.ContainsKey("PROD_ID"))
                {
                    info.ProdId = values["PROD_ID"];
                    results.Add("PROD_ID", CPACK.Ok);
                }
                if (values.ContainsKey("RECIPE_NAME"))
                {
                    info.RecipeName = values["RECIPE_NAME"];
                    results.Add("RECIPE_NAME", CPACK.Ok);
                }
                if (values.ContainsKey("CONFIRM_MSG"))
                {
                    info.ConfirmMsg = values["CONFIRM_MSG"];
                    results.Add("CONFIRM_MSG", CPACK.Ok);
                }

                Logs.Get.SKHIC.Info($"_NewBarcodeInfo.Barcode = {_NewBarcodeInfo.Barcode}, info.PcbId = {info.PcbId}");
                if (_NewBarcodeInfo.Barcode == info.PcbId)
                {
                    _IsPcbLoadConfirmReceived = true;
                    _PcbLoadConfirmInfo = info;
                }
                Logs.Get.SKHIC.Info($"_NewBarcodeInfo2.Barcode = {_NewBarcodeInfo2.Barcode}, info.PcbId = {info.PcbId}");
                if (_NewBarcodeInfo2.Barcode == info.PcbId)
                {
                    _IsPcbLoadConfirmReceived2 = true;
                    _PcbLoadConfirmInfo2 = info;
                }

                ReplyS2F42(id, HCACK.OK, results);
            }
            catch (Exception ex)
            {
                Logs.Get.SKHIC.Error(ex);
            }
        }

        private void OnS2F41Received_PpSelect(int id, Dictionary<string, string> values)
        {
            var results = new Dictionary<string, CPACK>();

            if (values.ContainsKey("PPID"))
            {
                if (!values["PPID"].IsNullOrEmpty())
                {
                    results.Add("PPID", CPACK.Ok);
                    ReplyS2F42(id, HCACK.OK, results);

                    _rf.ChangeJob(values["PPID"]);
                }
                else
                {
                    results.Add("PPID", CPACK.IllegalValueForCpval);
                    ReplyS2F42(id, HCACK.InvalidObject, results);
                }
            }
            else
            {
                ReplyS2F42(id, HCACK.ParameterError, results);
            }
        }

        private void ReplyS2F42(int id, HCACK hcack, Dictionary<string, CPACK> results)
        {
            //int rid = ReplyMsg(id);
            using (var reply = new ReplyMsg(Gem, id))
            {
                var rid = reply.ReplyId;

                AddLOpen(rid);
                {
                    AddB(rid, (byte)hcack);
                    //for (int i = 0; i < results?.Count; i++)
                    //{
                    AddLOpen(rid);
                    {
                        //var pair = results.ElementAt(i);
                        //AddA(rid, pair.Key);
                        //AddB(rid, (byte) pair.Value);
                    }
                    AddLClose(rid);
                    //}
                }
                AddLClose(rid);
            }
            //SendMsg(rid);
        }

        #endregion

        #region S7

        protected override void OnReceiveS7F17_DeleteRecipe(int id, short wbit, int length)
        {
            var ppids = new List<string>();

            int cnt = GetLOpen(id);
            {
                for (int i = 0; i < cnt; i++)
                {
                    ppids.Add(GetA(id));
                }
            }
            GetLClose(id);

            // Accepted,
            // PermissionNotGranted,
            // LengthError,
            // MatrixOverflow,
            // PPIDNotFound,
            // UnsupportedMode,
            // InitiatedForAsynchronousCompletion,
            // StorageLimitError,

            for (int i = 0; i < ppids?.Count; i++)
            {
                _rf.DeleteJob(ppids[i]);
            }

            ReplyS7F18(id, ACKC7.Accepted);
        }

        private void ReplyS7F18(int id, ACKC7 ack)
        {
            var rid = ReplyMsg(id);
            {
                AddB(rid, (byte)ack);
            }
            SendMsg(rid);
        }

        // Request Recipe List.
        protected override void OnReceiveS7F19_RequestRecipeList(int id, short wbit, int length)
        {
            ReplyS7F20_RecipeList(id);
        }

        private void ReplyS7F20_RecipeList(int id)
        {
            int rid = ReplyMsg(id);
            {
                var list = _rf.Pv.JobNamesNoExt;
                AddLOpen(rid);
                {
                    for (int i = 0; i < list?.Length; i++)
                    {
                        AddA(rid, list[i]);
                    }
                }
                AddLClose(rid);
            }
            SendMsg(rid);
        }

        // recipe body request.
        protected override void OnReceiveS7F25_UploadRecipe(int id, short wbit, int length)
        {
            var ppid = GetA(id);

            ReplyS7F26_PPData(id, ppid);
        }

        private void ReplyS7F26_PPData(int id, string ppid)
        {
            var jobFilePath = _rf.Pref2.GetJobFilePath(ppid);
            if (!jobFilePath.FileExists())
            {
                _rf.ShowMsgBox2("S7F26 File do not exist.", TsmLangs.OK);
                return;
            }

            var body = GetRecipeBody(jobFilePath);

            var rid = ReplyMsg(id);

            using (new AddList(Gem, rid))
            {
                AddA(rid, ppid);
                AddA(rid, CFG.Get.ModelName);
                AddA(rid, CFG.Get.SoftRev);
                using (new AddList(Gem, rid))
                {
                    for (int i = 0; i < body?.Count; i++)
                    {
                        var item = body.ElementAt(i);
                        using (new AddList(Gem, rid))
                        {
                            AddA(rid, item.Key); // CCODE
                            using (new AddList(Gem, rid))
                            {
                                AddA(rid, item.Value);
                            }
                        }
                    }
                }
            }

            SendMsg(rid);
        }

        public Dictionary<string, string> GetRecipeBody(string filePath)
        {
            var Body = new Dictionary<string, string>();
            var job = JOB.LoadJob(filePath);

            Body.Add("TopHeater01", $"{(int)job.Heaters[00]}");
            Body.Add("TopHeater02", $"{(int)job.Heaters[02]}");
            Body.Add("TopHeater03", $"{(int)job.Heaters[04]}");
            Body.Add("TopHeater04", $"{(int)job.Heaters[06]}");
            Body.Add("TopHeater05", $"{(int)job.Heaters[08]}");
            Body.Add("TopHeater06", $"{(int)job.Heaters[10]}");
            Body.Add("TopHeater07", $"{(int)job.Heaters[12]}");
            Body.Add("TopHeater08", $"{(int)job.Heaters[14]}");
            Body.Add("TopHeater09", $"{(int)job.Heaters[16]}");
            Body.Add("TopHeater10", $"{(int)job.Heaters[18]}");
            Body.Add("BotHeater01", $"{(int)job.Heaters[01]}");
            Body.Add("BotHeater02", $"{(int)job.Heaters[03]}");
            Body.Add("BotHeater03", $"{(int)job.Heaters[05]}");
            Body.Add("BotHeater04", $"{(int)job.Heaters[07]}");
            Body.Add("BotHeater05", $"{(int)job.Heaters[09]}");
            Body.Add("BotHeater06", $"{(int)job.Heaters[11]}");
            Body.Add("BotHeater07", $"{(int)job.Heaters[13]}");
            Body.Add("BotHeater08", $"{(int)job.Heaters[15]}");
            Body.Add("BotHeater09", $"{(int)job.Heaters[17]}");
            Body.Add("BotHeater10", $"{(int)job.Heaters[19]}");
            Body.Add("FrontHeater", $"{(int)job.Heaters[20]}");
            Body.Add("CoolHeater01", $"{(int)job.Heaters[21]}");
            Body.Add("CoolHeater02", $"{(int)job.Heaters[22]}");
            //Body.Add("CoolHeater03", $"{(int) job.Heaters[23]}");
            Body.Add("Bms1", $"{(int)job.Inverters[0] * 0.01}");
            Body.Add("Bms2", $"{(int)job.Inverters[1] * 0.01}");
            Body.Add("Bms3", $"{(int)job.Inverters[2] * 0.01}");
            Body.Add("Bms4", $"{(int)job.Inverters[3] * 0.01}");
            Body.Add("Bms5", $"{(int)job.Inverters[4] * 0.01}");
            Body.Add("Cvs", $"{(int)job.CvSpeeds[0]}");
            Body.Add("Cvw1", $"{(int)job.CvWidths[0]}");
            Body.Add("Cvw2", $"{(int)job.CvWidths[1]}");
            Body.Add("AirType", $"{(job.AirType == JOB.AMODE.N2 ? "N2" : "Air")}");
            Body.Add("AirUnit", $"{(job.AirUnit == JOB.AUNIT.PPM ? "ppm" : "%")}");
            Body.Add("AirValue", $"{(int)job.AirValue}");
            Body.Add("PcbStopCheckTime", $"{(int)job.PcbStopCheckTime}");
            Body.Add("SmemaInterval", $"{(int)job.SmemaInterval}");
            Body.Add("TopHeaterUcl01", $"{(int)job.UpperTmpErrs[00]}");
            Body.Add("TopHeaterUcl02", $"{(int)job.UpperTmpErrs[02]}");
            Body.Add("TopHeaterUcl03", $"{(int)job.UpperTmpErrs[04]}");
            Body.Add("TopHeaterUcl04", $"{(int)job.UpperTmpErrs[06]}");
            Body.Add("TopHeaterUcl05", $"{(int)job.UpperTmpErrs[08]}");
            Body.Add("TopHeaterUcl06", $"{(int)job.UpperTmpErrs[10]}");
            Body.Add("TopHeaterUcl07", $"{(int)job.UpperTmpErrs[12]}");
            Body.Add("TopHeaterUcl08", $"{(int)job.UpperTmpErrs[14]}");
            Body.Add("TopHeaterUcl09", $"{(int)job.UpperTmpErrs[16]}");
            Body.Add("TopHeaterUcl10", $"{(int)job.UpperTmpErrs[18]}");
            Body.Add("BotHeaterUcl01", $"{(int)job.UpperTmpErrs[01]}");
            Body.Add("BotHeaterUcl02", $"{(int)job.UpperTmpErrs[03]}");
            Body.Add("BotHeaterUcl03", $"{(int)job.UpperTmpErrs[05]}");
            Body.Add("BotHeaterUcl04", $"{(int)job.UpperTmpErrs[07]}");
            Body.Add("BotHeaterUcl05", $"{(int)job.UpperTmpErrs[09]}");
            Body.Add("BotHeaterUcl06", $"{(int)job.UpperTmpErrs[11]}");
            Body.Add("BotHeaterUcl07", $"{(int)job.UpperTmpErrs[13]}");
            Body.Add("BotHeaterUcl08", $"{(int)job.UpperTmpErrs[15]}");
            Body.Add("BotHeaterUcl09", $"{(int)job.UpperTmpErrs[17]}");
            Body.Add("BotHeaterUcl10", $"{(int)job.UpperTmpErrs[19]}");
            Body.Add("FrontHeaterUcl", $"{(int)job.UpperTmpErrs[20]}");
            Body.Add("CoolHeaterUcl1", $"{(int)job.UpperTmpErrs[21]}");
            Body.Add("CoolHeaterUcl2", $"{(int)job.UpperTmpErrs[22]}");
            //Body.Add("CoolHeaterUcl3", $"{(int) job.UpperTmpErrs[23]}");
            Body.Add("TopHeaterLcl01", $"{(int)job.LowerTmpErrs[00]}");
            Body.Add("TopHeaterLcl02", $"{(int)job.LowerTmpErrs[02]}");
            Body.Add("TopHeaterLcl03", $"{(int)job.LowerTmpErrs[04]}");
            Body.Add("TopHeaterLcl04", $"{(int)job.LowerTmpErrs[06]}");
            Body.Add("TopHeaterLcl05", $"{(int)job.LowerTmpErrs[08]}");
            Body.Add("TopHeaterLcl06", $"{(int)job.LowerTmpErrs[10]}");
            Body.Add("TopHeaterLcl07", $"{(int)job.LowerTmpErrs[12]}");
            Body.Add("TopHeaterLcl08", $"{(int)job.LowerTmpErrs[14]}");
            Body.Add("TopHeaterLcl09", $"{(int)job.LowerTmpErrs[16]}");
            Body.Add("TopHeaterLcl10", $"{(int)job.LowerTmpErrs[18]}");
            Body.Add("BotHeaterLcl01", $"{(int)job.LowerTmpErrs[01]}");
            Body.Add("BotHeaterLcl02", $"{(int)job.LowerTmpErrs[03]}");
            Body.Add("BotHeaterLcl03", $"{(int)job.LowerTmpErrs[05]}");
            Body.Add("BotHeaterLcl04", $"{(int)job.LowerTmpErrs[07]}");
            Body.Add("BotHeaterLcl05", $"{(int)job.LowerTmpErrs[09]}");
            Body.Add("BotHeaterLcl06", $"{(int)job.LowerTmpErrs[11]}");
            Body.Add("BotHeaterLcl07", $"{(int)job.LowerTmpErrs[13]}");
            Body.Add("BotHeaterLcl08", $"{(int)job.LowerTmpErrs[15]}");
            Body.Add("BotHeaterLcl09", $"{(int)job.LowerTmpErrs[17]}");
            Body.Add("BotHeaterLcl10", $"{(int)job.LowerTmpErrs[19]}");
            Body.Add("FrontHeaterLcl", $"{(int)job.LowerTmpErrs[20]}");
            Body.Add("CoolHeaterLcl1", $"{(int)job.LowerTmpErrs[21]}");
            Body.Add("CoolHeaterLcl2", $"{(int)job.LowerTmpErrs[22]}");
            //Body.Add("CoolHeaterLcl3", $"{(int) job.LowerTmpErrs[23]}");

            return Body;
        }

        #endregion

        #region S10

        protected override void OnS10F5Received(int id, short wbit, int length)
        {
            var msg = new StringBuilder();

            GetLOpen(id);
            {
                var tid = GetB(id);
                msg.AppendLine($"TID = {tid}");
                var cnt = GetLOpen(id);
                {
                    for (int i = 0; i < cnt; i++)
                    {
                        var text = GetA(id);
                        msg.AppendLine(text);
                    }
                }
                GetLClose(id);
            }
            GetLClose(id);

            MsgBox2.Show(_rf.MainForm, "S10F5 : Terminal Message", msg.ToString(), TsmLangs.OK);

            ReplyS10F6(id, ACK10.AcceptedForDisplay);
        }

        private void ReplyS10F6(int id, ACK10 ack)
        {
            var rid = ReplyMsg(id);

            AddB(rid, (byte)ack);

            SendMsg(rid);
        }

        #endregion

        #endregion

        #region RF Event Handler

        private void RF_JobFileCreated(object s, string filePath)
        {
            SendS6F1_RecipeSave(filePath.GetFileNameNoExt());

            SendS6F1_RecipeCreate(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileSelected(object s, string filePath)
        {
            //SendEvent_RecipeSelect(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileChangedByUser(object s, string filePath)
        {
            SendS6F1_RecipeSelect(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileChangedByComm(object s, string filePath)
        {
            SendS6F1_RecipeSelect(filePath.GetFileNameNoExt());
        }

        private void RF_JobFileDeletedByUser(object s, string filePath)
        {
            SendS6F1_RecipeDelete(filePath.GetFileNameNoExt());
        }

        private void RF_AlarmStateChanged(object s, int id, bool isAlarmed, string text)
        {
            if (_isAlarmed != isAlarmed)
            {
                _isAlarmed = isAlarmed;

                var alid = 9000 + id;
                SendS5F1_AlarmReport(alid, isAlarmed);

                if (isAlarmed)
                {
                    SendS6F1_AlarmSet(isAlarmed, alid, text);
                }

                SendS6F1_EqpStatusChange();
            }
        }

        private void RF_PcbLoaded(object s, PCBInfo pcb)
        {
            SetSVValue_PcbIDList();
        }

        private void RF_PcbUnloaded(object s, PCBInfo pcb)
        {
            if (pcb.BoardInfo == null)
            {
                return;
            }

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

            SendS6F1_PcbUnload(laneNo, pcbId, lotId, tactTime, cycleTime);

            var kicDataTime = DateTime.Now.ToString("HH:mm:ss");

            SendS6F1_KicUnload(pcbId, lotId, kicDataTime);
        }

        private void RF_RtpmPvCooling_SlopeValueChanged(object s, int ch, float slope)
        {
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
            SetSvValue(Svid.AirPv, cur.ToString("0"));
        }

        private void RF_CvwPvChanged(object s, int id, decimal pre, decimal cur)
        {
            switch (id)
            {
                case 0: SetSvValue(Svid.CvwPv1, cur.ToString("0.0")); break;
                case 1: SetSvValue(Svid.CvwPv2, cur.ToString("0.0")); break;
            }
        }

        private void RF_CvsPvChanged(object s, int id, float pre, float cur)
        {
            switch (id)
            {
                case 0: SetSvValue(Svid.CvsPv1, cur.ToString("0.0")); break;
                case 1: SetSvValue(Svid.CvsPv2, cur.ToString("0.0")); break;
            }
        }

        private void RF_BmsPvChanged(object s, int id, float pre, float cur)
        {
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
            SetSvValue(Svid.AirSv, cur.ToString("0"));
        }

        private void RF_CvwSvChanged(object s, int id, decimal pre, decimal cur)
        {
            switch (id)
            {
                case 0: SetSvValue(Svid.CvwSv1, cur.ToString("0.0")); break;
                case 1: SetSvValue(Svid.CvwSv2, cur.ToString("0.0")); break;
            }
        }

        private void RF_CvsSvChanged(object s, int id, float pre, float cur)
        {
            switch (id)
            {
                case 0: SetSvValue(Svid.CvsSv1, cur.ToString("0.0")); break;
                case 1: SetSvValue(Svid.CvsSv2, cur.ToString("0.0")); break;
            }
        }

        private void RF_BmsSvChanged(object s, int id, float pre, float cur)
        {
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

        private async void RF_StandbyChanged(object s, bool isStandby)
        {
            await Task.Run(() =>
            {
                SendS6F1_EqpStatusChange();

                if (_rf.Pv.IsReflowStandby)
                {
                    if (_doPcbLoadRestart1)
                    {
                        _doPcbLoadRestart1 = false;

                        RescanBarcode?.Invoke(this, Lane.Lane1);
                    }
                    if (_doPcbLoadRestart2)
                    {
                        _doPcbLoadRestart2 = false;

                        RescanBarcode?.Invoke(this, Lane.Lane2);
                    }
                }

                if (_rf.Pv.IsReflowStandby && _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(4))
                {
                    RescanBarcode?.Invoke(this, Lane.Lane1);
                }
                if (_rf.Pv.IsReflowStandby && _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(5))
                {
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
                    if (_rf.Pv.IsReflowStandby && bit)
                    {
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
                    if (_rf.Pv.IsReflowStandby && bit)
                    {
                        RescanBarcode?.Invoke(this, Lane.Lane2);
                    }
                }
            });
        }

        #endregion

    }
}
