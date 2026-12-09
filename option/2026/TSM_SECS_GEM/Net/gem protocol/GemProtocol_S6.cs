using System;
using TsmStandardSecsGem.Main;
using TsmReference;

namespace TsmStandardSecsGem
{
    partial class GemProtocol
    {
        private readonly TsmStandardConnectionSessionTracker _connectionSessionTracker =
            new TsmStandardConnectionSessionTracker();

        /// <summary>
        /// Host가 장비의 S6F11 보고에 S6F12로 응답해 현재 세션 사용 가능성을 확인했다.
        /// </summary>
        internal event EventHandler<TsmStandardUsableSessionEventArgs> UsableSessionConfirmed;

        internal event EventHandler<TsmStandardConnectionSignalEventArgs> LifecycleConnectionChanged;

        protected override void OnConnectedChanged(bool connected)
        {
            var signal = _connectionSessionTracker.ObserveConnection(
                connected,
                !connected && ControlState != GEM2_STANDARD.ControlState.Offline);
            try
            {
                base.OnConnectedChanged(connected);
            }
            finally
            {
                // protocol order를 할당한 callback은 공통 event handler가 실패해도 반드시
                // lifecycle buffer에 전달해 뒤 순번이 영구적으로 막히지 않게 한다.
                var handler = LifecycleConnectionChanged;
                if (handler != null)
                    handler(this, signal);
            }
        }

        protected override void OnS6F12Received(int id, short wbit, int length)
        {
            var evidence = _connectionSessionTracker.ObserveUsableSession();
            try
            {
                base.OnS6F12Received(id, wbit, length);
            }
            finally
            {
                var handler = UsableSessionConfirmed;
                if (handler != null)
                    handler(this, evidence);
            }
        }

        internal bool IsCurrentUsableSessionEvidence(TsmStandardUsableSessionEventArgs evidence)
        {
            return _connectionSessionTracker.IsCurrent(evidence);
        }

        internal long BeginLifecycleStartObservation()
        {
            return _connectionSessionTracker.BeginStartObservation();
        }

        internal TsmStandardConnectionSignalEventArgs CaptureLatestConnectionObservation()
        {
            return _connectionSessionTracker.CaptureLatestConnectionObservation();
        }

        internal bool IsConnectionTrackerConnected
        {
            get { return _connectionSessionTracker.IsConnected; }
        }

        internal long CurrentLifecycleProtocolOrder
        {
            get { return _connectionSessionTracker.CurrentProtocolOrder; }
        }

        internal bool TryClaimAutomaticStop(long expectedProtocolOrder)
        {
            return _connectionSessionTracker.TryClaimAutomaticStop(expectedProtocolOrder);
        }

        internal void ClearAutomaticStopClaim()
        {
            _connectionSessionTracker.ClearAutomaticStopClaim();
        }

        private void SendS6F11(Ceid ceid)
        {
            if (!TsmStandardSecsGemPolicy.IsDefaultActiveCeid((int)ceid))
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { ceid, Skipped = "CEID disabled for current TsmStandardSecsGem Host scope" });
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info(new { ceid });
            SendEventReport((int)ceid);
        }

        private void SetCommonReportValues()
        {
            RefreshReportSnapshotSvids();
        }

        private bool HasPcbInsideOven()
        {
            return _rf.Pv.PcbExistsAll;
        }

        private EEquipmentState GetStandardEquipmentState()
        {
            return ResolveEquipmentStateForReport(
                HasPcbInsideOven(),
                HasDownAlarm());
        }

        /// <summary>
        /// 설정된 DOWN 알람은 Down, 그 외에는 PCB 재공 유무만으로 Run/Idle을 결정한다.
        /// </summary>
        internal static EEquipmentState ResolveEquipmentStateForReport(
            bool hasPcbInsideOven,
            bool hasDownAlarm)
        {
            if (hasDownAlarm)
                return EEquipmentState.Down;

            if (hasPcbInsideOven)
                return EEquipmentState.Running;

            return EEquipmentState.Idle;
        }

        internal static bool IsDownAlarmLevel(ALARM_LEVEL level)
        {
            return TsmStandardDownAlarmPolicy.IsDefaultDownLevel(level);
        }

        /// <summary>
        /// 현재 GEM-visible 장비 처리 상태를 계산해 변경이 있을 때만 상태 변경 이벤트를 보고한다.
        /// </summary>
        private void SendS6F11_EqpStatusChange()
        {
            Debugs.Get.TsmStandardSecsGem.Info();
            SendS6F11_EqpStatusChange(GetStandardEquipmentState());
        }

        /// <summary>
        /// Host에 제한된 장비 처리 상태 변경 이벤트를 보고한다.
        /// </summary>
        public void SendS6F11_EqpStatusChange(EEquipmentState eqpStatus)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { eqpStatus });

            if (_eqpStatus != eqpStatus)
            {
                _eqpStatus = eqpStatus;
                SetCommonReportValues();
                SendS6F11(Ceid.EqpStatusChange);
            }
        }

        /// <summary>
        /// 제어 상태가 Offline으로 변경되었음을 보고한다.
        /// </summary>
        public void SendS6F11_ControlStatusChangeOffline()
        {
            Debugs.Get.TsmStandardSecsGem.Info();
            if (_controlStatus != EControlState.Offline)
            {
                _controlStatus = EControlState.Offline;
                SetCommonReportValues();
                SendS6F11(Ceid.ControlStatusChangeOffline);
            }
        }

        /// <summary>
        /// 제어 상태가 Online Local로 변경되었음을 보고한다.
        /// </summary>
        public void SendS6F11_ControlStatusChangeOnlineLocal()
        {
            Debugs.Get.TsmStandardSecsGem.Info();
            if (_controlStatus != EControlState.Local)
            {
                _controlStatus = EControlState.Local;
                SetCommonReportValues();
                SendS6F11(Ceid.ControlStatusChangeOnlineLocal);
            }
        }

        /// <summary>
        /// 제어 상태가 Online Remote로 변경되었음을 보고한다.
        /// </summary>
        public void SendS6F11_ControlStatusChangeOnlineRemote()
        {
            Debugs.Get.TsmStandardSecsGem.Info();
            if (_controlStatus != EControlState.Remote)
            {
                _controlStatus = EControlState.Remote;
                SetCommonReportValues();
                SendS6F11(Ceid.ControlStatusChangeOnlineRemote);
            }
        }

        /// <summary>
        /// 알람 발생 또는 해제를 GEM alarm field(ALCD/ALID/ALTX) 기준으로 보고한다.
        /// </summary>
        public void SendS6F11_AlarmSet(bool alcd, int alid, string altx)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { alcd, alid, altx });

            SetCommonReportValues();
            SetSvValue(Svid.Alcd, GetAlcdForReport(alcd, alid));
            SetSvValue(Svid.Alid, alid.ToString());
            SetSvValue(Svid.Altx, TrimAscii(altx, 40));

            SendS6F11(Ceid.AlarmSetClear);
        }

        /// <summary>
        /// PCB 투입 이벤트를 보고한다.
        /// </summary>
        public void SendS6F11_PcbLoad(int laneNo, string barcode, decimal cvw, PcbLoadConfirmInfo info = null)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { laneNo, barcode, cvw });

            SendS6F11_EqpStatusChange();

            var recipeName = info != null && !string.IsNullOrEmpty(info.RecipeName)
                ? info.RecipeName
                : (_rf.Pv.JobNameNoExt ?? string.Empty);

            // Keep Host-provided MES context on the exact report snapshot.
            SetCommonReportValues();
            SetSvValue(Svid.PcbIdIn, barcode ?? string.Empty);
            SetSvValue(Svid.LaneNoIn, laneNo.ToString());
            SetSvValue(Svid.LotId, info == null ? string.Empty : (info.LotId ?? string.Empty));
            SetSvValue(Svid.OperId, info == null ? string.Empty : (info.OperId ?? string.Empty));
            SetSvValue(Svid.ProdId, info == null ? string.Empty : (info.ProdId ?? string.Empty));
            SetSvValue(Svid.RailWidth, ToA(cvw, "0.0"));
            SetSvValue(Svid.CurrentRecipeId, recipeName);
            SetSvValue(Svid.CurrentJobName, recipeName);
            SetSvValue(Svid.CvwPv1, ToF4(cvw, "0.0"));

            SendS6F11(Ceid.PcbLoad);
        }

        /// <summary>
        /// PCB 배출 이벤트와 필요 시 Trace Data Ready 이벤트를 보고한다.
        /// </summary>
        public void SendS6F11_PcbUnload(int laneNo, string barcode, string lotId, string tactTime, string cycleTime, PcbLoadConfirmInfo info = null)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { laneNo, barcode, lotId, tactTime, cycleTime });

            var effectiveLotId = info != null && !string.IsNullOrEmpty(info.LotId)
                ? info.LotId
                : (lotId ?? string.Empty);
            var recipeName = info != null && !string.IsNullOrEmpty(info.RecipeName)
                ? info.RecipeName
                : (_rf.Pv.JobNameNoExt ?? string.Empty);

            // Keep Host-provided MES context on the exact report snapshot.
            SetCommonReportValues();
            SetSvValue(Svid.PcbIdOut, barcode ?? string.Empty);
            SetSvValue(Svid.LaneNoOut, laneNo.ToString());
            SetSvValue(Svid.LotId, effectiveLotId);
            SetSvValue(Svid.OperId, info == null ? string.Empty : (info.OperId ?? string.Empty));
            SetSvValue(Svid.ProdId, info == null ? string.Empty : (info.ProdId ?? string.Empty));
            SetSvValue(Svid.TactTime, string.IsNullOrEmpty(tactTime) ? "00:00:00" : tactTime);
            SetSvValue(Svid.CycleTime, string.IsNullOrEmpty(cycleTime) ? "00:00:00" : cycleTime);
            SetSvValue(Svid.CurrentRecipeId, recipeName);
            SetSvValue(Svid.CurrentJobName, recipeName);

            SendS6F11(Ceid.PcbUnload);

            if (CFG.Get.EnableTraceDataReadyEvent)
                SendS6F11_TraceDataReady(barcode, effectiveLotId, DateTime.Now.ToString("yyyyMMddHHmmssff"));
        }

        /// <summary>
        /// 기존 호출 경로와 호환되도록 Trace Data Ready 보고로 연결한다.
        /// </summary>
        public void SendS6F11_ProcessDataSnapshot(string pcbId, string lotId)
        {
            SendS6F11_TraceDataReady(pcbId, lotId, DateTime.Now.ToString("yyyyMMddHHmmssff"));
        }

        /// <summary>
        /// 실시간 온도 프로파일 데이터가 준비되었음을 보고한다.
        /// </summary>
        public void SendS6F11_TraceDataReady(string pcbId, string lotId, string traceDataTime)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { pcbId, lotId, traceDataTime });

            SetCommonReportValues();
            SetSvValue(Svid.PcbIdOut, pcbId ?? string.Empty);
            SetSvValue(Svid.LotId, lotId ?? string.Empty);
            SetSvValue(Svid.TraceDataTime, traceDataTime);
            SetSvValue(Svid.RtpmProfileDataReady, "1");

            SendS6F11(Ceid.TraceDataReady);
        }

        /// <summary>
        /// PP_SELECT 이벤트를 보고한다.
        /// </summary>
        public void SendS6F11_PPSelect(string recipeName)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { recipeName });

            SetCommonReportValues();
            SetSvValue(Svid.CurrentRecipeId, recipeName ?? string.Empty);
            SetSvValue(Svid.CurrentJobName, recipeName ?? string.Empty);

            SendS6F11(Ceid.PpSelect);
        }

        /// <summary>
        /// 레시피 선택 이벤트를 보고한다.
        /// </summary>
        public void SendS6F11_RecipeSelect(string fileName)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { fileName });

            SetCommonReportValues();
            SetSvValue(Svid.CurrentRecipeId, fileName ?? string.Empty);
            SetSvValue(Svid.CurrentJobName, fileName ?? string.Empty);
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev ?? string.Empty);

            SendS6F11(Ceid.RecipeSelect);
        }

        /// <summary>
        /// 레시피 저장 이벤트를 보고한다.
        /// </summary>
        public void SendS6F11_RecipeSave(string fileName)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { fileName });

            SetCommonReportValues();
            SetSvValue(Svid.CurrentRecipeId, fileName ?? string.Empty);
            SetSvValue(Svid.CurrentJobName, fileName ?? string.Empty);
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev ?? string.Empty);

            SendS6F11(Ceid.RecipeSave);
        }

        /// <summary>
        /// 레시피 생성 이벤트를 보고한다.
        /// </summary>
        public void SendS6F11_RecipeCreate(string fileName)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { fileName });

            SetCommonReportValues();
            SetSvValue(Svid.CurrentRecipeId, fileName ?? string.Empty);
            SetSvValue(Svid.CurrentJobName, fileName ?? string.Empty);

            SendS6F11(Ceid.RecipeCreate);
        }

        /// <summary>
        /// 레시피 이름 변경 이벤트를 보고한다.
        /// </summary>
        public void SendS6F11_RecipeRename(string fileName)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { fileName });

            SetCommonReportValues();
            SetSvValue(Svid.CurrentRecipeId, fileName ?? string.Empty);
            SetSvValue(Svid.CurrentJobName, fileName ?? string.Empty);

            SendS6F11(Ceid.RecipeRename);
        }
    }
}
