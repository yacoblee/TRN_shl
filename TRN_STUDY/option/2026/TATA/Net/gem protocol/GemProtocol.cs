using GEM2_TATA;
using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TATA.Main;
using TsmSecsGem.PcbReporting;
using TsmReference;

namespace TATA
{
    /// <summary>
    /// TATA 장비의 SECS/GEM 통신과 장비 이벤트 보고를 담당한다.
    /// Handles SECS/GEM communication and equipment event reporting for the TATA option.
    /// </summary>
    public partial class GemProtocol : Gem2
    {
        /// <summary>
        /// 장비 투입 조건을 다시 확인해야 할 때 바코드 인터페이스에 재스캔을 요청한다.
        /// Requests barcode rescan when the equipment must re-check PCB loading conditions.
        /// </summary>
        public event TEvent<Lane> RescanBarcode;

        /// <summary>
        /// S6F12 수신으로 현재 Host 세션의 실제 메시지 왕복이 확인되었음을 알린다.
        /// </summary>
        public event TEvent UsableSessionConfirmed;

        internal event EventHandler<TataSecsGemRecoverySignal> RecoverySignalObserved;

        /// <summary>
        /// Reflow 본체와 UI/PLC 값에 접근하기 위한 장비 인터페이스이다.
        /// Equipment interface used to access the Reflow core, UI values, and PLC values.
        /// </summary>
        private IRF _rf;

        /// <summary>
        /// Host에 마지막으로 보고한 장비 처리 상태이다.
        /// Last equipment processing state reported to the Host.
        /// </summary>
        private EEquipmentState _eqpStatus = EEquipmentState.Idle;

        /// <summary>
        /// Host에 마지막으로 보고한 제어 상태이다.
        /// Last control state reported to the Host.
        /// </summary>
        private EControlState _controlStatus = EControlState.Offline;

        /// <summary>
        /// Lane별 PCB 투입 승인 대기 상태이다.
        /// Lane-scoped wait state for PCB load confirmation.
        /// </summary>
        private readonly Dictionary<int, PcbLoadLaneState> _pcbLoadStatesByLane = new Dictionary<int, PcbLoadLaneState>
        {
            { 1, new PcbLoadLaneState(1) },
            { 2, new PcbLoadLaneState(2) },
            { 3, new PcbLoadLaneState(3) },
            { 4, new PcbLoadLaneState(4) },
        };

        /// <summary>
        /// Host의 PCB 투입 확인은 로컬 PCB 센서 트리거보다 먼저 도착할 수 있다.
        /// Host board assignments can arrive before the local PCB sensor trigger.
        /// Reflow PCB 객체가 생성될 때까지 Lane별 임시 상태로 보관한다.
        /// Keeps assignments lane-scoped until the Reflow PCB object is created.
        /// </summary>
        private readonly Dictionary<int, PendingPcbLoadConfirm> _pendingPcbLoadConfirmsByLane = new Dictionary<int, PendingPcbLoadConfirm>();
        private readonly Dictionary<int, string> _publishedLatestPcbIdsByLane = new Dictionary<int, string>();

        private readonly object _pendingPcbLoadConfirmLock = new object();

        /// <summary>
        /// 현재 장비가 알람 상태로 판단되는지 여부이다.
        /// Indicates whether the equipment is currently considered alarmed.
        /// </summary>
        private bool _isAlarmed = false;

        /// <summary>
        /// 직전 PCB 배출 시각으로 Tact Time 계산에 사용한다.
        /// Last PCB unload time used to calculate tact time.
        /// </summary>
        private DateTime _preUnloadedPCBTime = DateTime.Now;

        /// <summary>
        /// 첫 PCB 배출 이후부터 Tact Time을 계산하기 위한 상태값이다.
        /// State flag used to calculate tact time after the first PCB unload.
        /// </summary>
        private bool _is1stPcbUnloaded = false;

        /// <summary>
        /// PCB IN 보고 중복을 막기 위해 마지막으로 확인한 Lane별 투입 카운트이다.
        /// Last lane input counters used to suppress duplicate PCB IN reports.
        /// </summary>
        private int[] _lastInCountByLane = new int[0];

        /// <summary>
        /// PCB OUT 보고 중복을 막기 위해 마지막으로 확인한 Lane별 배출 카운트이다.
        /// Last lane output counters used to suppress duplicate PCB OUT reports.
        /// </summary>
        private int[] _lastOutCountByLane = new int[0];

        /// <summary>
        /// PLC 카운트 증가 시 보고 본문에 넣을 최근 투입 PCB 정보이다.
        /// Latest loaded PCB data used in report bodies when PLC counters increase.
        /// </summary>

        /// <summary>
        /// PLC 카운트 증가 시 보고 본문에 넣을 최근 배출 PCB 정보이다.
        /// Latest unloaded PCB data used in report bodies when PLC counters increase.
        /// </summary>

        private readonly PcbReportMode _pcbReportMode;
        private readonly PcbEventCorrelation _pcbEventCorrelation = new PcbEventCorrelation();
        private readonly PcbCycleTimeTracker _pcbCycleTimeTracker = new PcbCycleTimeTracker();
        private readonly object _pcbReportSync = new object();
        private readonly TataSecsGemConnectionObservation _startupConnectionObservation =
            new TataSecsGemConnectionObservation();
        private readonly TataSecsGemRecoverySignalTracker _recoverySignalTracker =
            new TataSecsGemRecoverySignalTracker();
        private readonly object _pcbCorrelationInitializationSync = new object();
        private bool _pcbCorrelationInitialized;
        private bool _pcbReportingActive;
        private bool _pcbReportingStartedOnce;
        private long _pcbReportingSessionGeneration;
        private bool _nativeStarted;
        private bool _disposed;

        internal PcbReportMode ActivePcbReportMode => _pcbReportMode;
        internal bool CanChangePcbReportMode =>
            _pcbEventCorrelation.GetPendingCount() == 0 &&
            _pcbCycleTimeTracker.GetPendingCount() == 0 &&
            !HasPendingPcbLoadCorrelationSource();

        /// <summary>
        /// 장비 인터페이스와 GEM 이벤트 구독을 초기화한다.
        /// Initializes equipment interface access and GEM event subscriptions.
        /// </summary>
        public GemProtocol(IRF rf) : base()
        {
            Debugs.Get.TATA.Info();

            _rf = rf;
            _pcbReportMode = CFG.NormalizePcbReportMode(CFG.Get.PcbReportMode);

            _rf.JobFileSelected += RF_JobFileSelected;
            _rf.JobFileChangedByUser += RF_JobFileChangedByUser;
            _rf.JobFileChangedByComm += RF_JobFileChangedByComm;
            _rf.JobFileCreated += RF_JobFileCreated;
            _rf.AlarmStateChanged += RF_AlarmStateChanged;
            _rf.AlarmLevelSettingChanged += RF_AlarmLevelSettingChanged;
            _rf.RunModeChanged += RF_RunModeChanged;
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
            _rf.PcbExists += RF_PcbExists;
            _rf.PcbIncountChanged += RF_PcbIncountChanged;
            _rf.PcbOutcountChanged += RF_PcbOutcountChanged;
            _rf.PcbRemoveButtonClicked += RF_PcbRemoveButtonClicked;
            _rf.StandbyChanged += RF_StandbyChanged;
            _rf.Ev.IO1604Changed += Ev_IO1604Changed;
            _rf.Ev.IO1605Changed += Ev_IO1605Changed;
        }

        /// <summary>
        /// 장비 이벤트 구독을 해제하고 GEM 통신 객체를 정리한다.
        /// Unsubscribes equipment events and disposes the GEM communication object.
        /// </summary>
        public override void Dispose()
        {
            lock (_pcbReportSync)
            {
                if (_disposed)
                    return;
                _disposed = true;
                _pcbReportingActive = false;
                System.Threading.Interlocked.Increment(ref _pcbReportingSessionGeneration);
            }

            Debugs.Get.TATA.Info();

            _rf.JobFileSelected -= RF_JobFileSelected;
            _rf.JobFileChangedByUser -= RF_JobFileChangedByUser;
            _rf.JobFileChangedByComm -= RF_JobFileChangedByComm;
            _rf.JobFileCreated -= RF_JobFileCreated;
            _rf.AlarmStateChanged -= RF_AlarmStateChanged;
            _rf.AlarmLevelSettingChanged -= RF_AlarmLevelSettingChanged;
            _rf.RunModeChanged -= RF_RunModeChanged;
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
            _rf.PcbExists -= RF_PcbExists;
            _rf.PcbIncountChanged -= RF_PcbIncountChanged;
            _rf.PcbOutcountChanged -= RF_PcbOutcountChanged;
            _rf.PcbRemoveButtonClicked -= RF_PcbRemoveButtonClicked;
            _rf.StandbyChanged -= RF_StandbyChanged;
            _rf.Ev.IO1604Changed -= Ev_IO1604Changed;
            _rf.Ev.IO1605Changed -= Ev_IO1605Changed;

            lock (_pcbReportSync)
            {
                _pcbEventCorrelation.Clear();
                _pcbCycleTimeTracker.Clear();
                ResetPcbLoadCorrelationSources();
                ClearPublishedLatestPcbIdentities();
            }
            TEVENT.Unsubscribe(ref UsableSessionConfirmed);
            base.Dispose();
        }

        /// <summary>
        /// TATA SECS/GEM 항목을 등록하고 GEM 통신을 시작한다.
        /// Registers TATA SECS/GEM items and starts GEM communication.
        /// CFG.ApplyHsmsConnectionSettings가 true이면 설정창의 HSMS 접속값을 EZGem에 주입하고,
        /// false이면 현장 DLL 기본값 또는 이전 런타임 값을 유지한 채 표준 항목만 등록한다.
        /// When CFG.ApplyHsmsConnectionSettings is true, HSMS connection values from the settings dialog are injected into EZGem;
        /// when false, site DLL defaults or previous runtime values are kept while canonical items are still registered.
        /// </summary>
        public new void Start()
        {
            if (!TryStartForRestart())
                Debugs.Get.TATA.Error("TATA SECS/GEM start failed.");
        }

        /// <summary>
        /// native EZGem Start 반환값까지 확인하고 실제 시작 성공 여부를 반환한다.
        /// </summary>
        internal bool TryStartForRestart()
        {
            Debugs.Get.TATA.Info();

            lock (_pcbReportSync)
            {
                if (_disposed || _pcbReportingActive || _nativeStarted)
                    return false;
                _pcbReportingActive = false;
            }

            _startupConnectionObservation.Begin();

            InitializeAlarmStateCache();

            SetGemConfig();

            AddSVIDs();
            AddECIDs();
            AddCEIDs();
            AddALIDs();
            AddRCMDs();

            DisableAutoReply();

            EnsureTemperatureSnapshotGemReportFile();

            InitializeAllSvidValues();

            if (Gem == null || !IsNativeOperationSuccessful(Gem.Start()))
                return false;

            lock (_pcbReportSync)
                _nativeStarted = true;

            ChangeControlState(ControlState.Remote);

            lock (_pcbReportSync)
            {
                if (!_pcbReportingStartedOnce)
                {
                    EnsurePcbCorrelationInitialized();
                    InitializePcbCountCache();
                    _pcbReportingStartedOnce = true;
                    _pcbReportingActive = true;
                }
                else if (HasPcbCounterDecreased())
                {
                    _pcbEventCorrelation.Clear();
                    _pcbCycleTimeTracker.Clear();
                    ResetPcbLoadCorrelationSources();
                    ClearPublishedLatestPcbIdentities();
                    SeedCurrentLoadedPcbs();
                    InitializePcbCountCache();
                    _pcbReportingActive = true;
                }
                else
                {
                    _pcbReportingActive = true;
                    ObserveCurrentLoadedPcbsForCatchup();
                    RF_PcbIncountChanged(this, 0);
                    RF_PcbOutcountChanged(this, 0);
                }
            }

            return true;
        }

        public new void Stop()
        {
            if (!TryStopForRestart())
            {
                Debugs.Get.TATA.Error("TATA SECS/GEM stop failed.");
            }
        }

        /// <summary>
        /// TATA 옵션 수명주기가 Stop 성공 여부를 확인한 뒤에만 Start를 이어서 호출할 수 있게 한다.
        /// </summary>
        internal bool TryStopForRestart()
        {
            var needsNativeStop = false;
            lock (_pcbReportSync)
            {
                if (_disposed)
                    return false;
                needsNativeStop = _nativeStarted;
            }

            // 직전 재시작에서 Stop은 성공하고 Start만 실패했다면 이미 정지 상태이다.
            // 이 경우 다음 복구 시도는 Stop을 반복하지 않고 바로 Start로 진행한다.
            if (!needsNativeStop)
                return true;

            if (Gem == null || !IsNativeOperationSuccessful(Gem.Stop()))
                return false;

            lock (_pcbReportSync)
            {
                _nativeStarted = false;
                _pcbReportingActive = false;
                System.Threading.Interlocked.Increment(ref _pcbReportingSessionGeneration);
                ResetPcbLoadCorrelationSources();
            }

            OnConnectedChanged(false);
            OnCommunicatedChanged(false);
            OnControlStateChanged(ControlState.Offline);
            return true;
        }

        internal static bool IsNativeOperationSuccessful(int result)
        {
            return result == 0;
        }

        internal TataSecsGemConnectionObservationSnapshot CaptureStartupConnectionObservation()
        {
            return _startupConnectionObservation.Capture(Connected);
        }

        internal TataSecsGemRecoverySignal CaptureRecoveryConnectionSignal()
        {
            return _recoverySignalTracker.CaptureConnection(Connected);
        }

        internal long CaptureRecoverySignalVersion()
        {
            return _recoverySignalTracker.CurrentVersion;
        }

        internal bool IsCurrentUsableRecoverySignal(TataSecsGemRecoverySignal signal)
        {
            return _recoverySignalTracker.IsCurrentUsableSession(signal);
        }

        internal TataSecsGemAutomaticStopClaim TryClaimAutomaticRecoveryStop()
        {
            return _recoverySignalTracker.TryClaimAutomaticStop();
        }

        internal void ReleaseAutomaticRecoveryStopClaim(
            TataSecsGemAutomaticStopClaim claim)
        {
            if (claim == null)
                return;
            _recoverySignalTracker.ReleaseAutomaticStopClaim(claim.Version);
        }

        internal long CompleteAutomaticRecoveryStopClaimForStart(
            TataSecsGemAutomaticStopClaim claim)
        {
            if (claim == null)
                return _recoverySignalTracker.CurrentVersion;
            return _recoverySignalTracker.CompleteAutomaticStopClaimForStart(
                claim.Version);
        }

        protected override void OnConnectedChanged(bool connected)
        {
            var restartAfterDisconnect =
                !connected && ControlState != ControlState.Offline;
            _startupConnectionObservation.Observe(
                connected,
                restartAfterDisconnect);
            var recoverySignal = _recoverySignalTracker.RecordConnection(
                connected,
                restartAfterDisconnect);
            var recoveryHandler = RecoverySignalObserved;
            if (recoveryHandler != null)
                recoveryHandler(this, recoverySignal);
            base.OnConnectedChanged(connected);
        }

        protected override void OnS6F12Received(int id, short wbit, int length)
        {
            var connected = Connected;
            _startupConnectionObservation.ObserveUsableSession(connected);
            var recoverySignal = _recoverySignalTracker.RecordUsableSession(connected);
            var recoveryHandler = RecoverySignalObserved;
            if (recoveryHandler != null)
                recoveryHandler(this, recoverySignal);
            base.OnS6F12Received(id, wbit, length);
            UsableSessionConfirmed?.Invoke(this);
        }

        /// <summary>
        /// GEM 처리 중 발생한 예외를 TATA 로그에 남긴다.
        /// Writes GEM processing exceptions to the TATA log.
        /// </summary>
        protected virtual void OnExcepted(Exception ex)
        {
            Debugs.Get.TATA.Error(ex);
        }

        /// <summary>
        /// GEM 제어 상태 변경을 Host 이벤트 보고로 연결한다.
        /// Converts GEM control state changes into Host event reports.
        /// </summary>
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

        /// <summary>
        /// GEM 라이브러리 내부 이벤트를 처리한다.
        /// Handles internal events raised by the GEM library.
        /// </summary>
        protected override void OnEventOccurred(EventID eventId, int msgId)
        {
            switch (eventId)
            {
                case EventID.TransactionTimeout:
                break;
            }
        }

        /// <summary>
        /// Lane 1 바코드 투입 시퀀스를 시작한다.
        /// Starts the lane 1 barcode-based PCB load sequence.
        /// </summary>
        public void StartPcbLoadSequence1(BarcodeInfo barcodeInfo)
        {
            StartPcbLoadSequence(barcodeInfo);
        }

        /// <summary>
        /// Lane 2 바코드 투입 시퀀스를 시작한다.
        /// Starts the lane 2 barcode-based PCB load sequence.
        /// </summary>
        public void StartPcbLoadSequence2(BarcodeInfo barcodeInfo)
        {
            StartPcbLoadSequence(barcodeInfo);
        }

        /// <summary>
        /// Lane 공통 PCB 투입 승인 절차를 수행한다.
        /// Runs the common PCB load confirmation flow for a lane.
        /// </summary>
        private async void StartPcbLoadSequence(BarcodeInfo barcodeInfo)
        {
            Debugs.Get.TATA.Info(new { Barcode = barcodeInfo == null ? "null" : barcodeInfo.ToJson() });

            if (barcodeInfo == null)
                return;

            var laneNo = barcodeInfo.LaneNo;
            var state = GetPcbLoadState(laneNo);
            if (state == null)
            {
                Debugs.Get.TATA.Info(new { InvalidLane = laneNo });
                return;
            }

            long waitSequence;
            long reportingSessionGeneration;
            lock (_pcbReportSync)
            {
                if (!_pcbReportingActive)
                {
                    state.Reset();
                    return;
                }
                if (state.IsSameBarcode(barcodeInfo))
                    return;

                reportingSessionGeneration = _pcbReportingSessionGeneration;
                waitSequence = state.BeginWait(barcodeInfo, _pcbEventCorrelation.GetIdentityGeneration(laneNo));
            }
            if (!CFG.Get.RequirePcbLoadConfirm)
            {
                lock (_pcbReportSync)
                {
                    if (!_pcbReportingActive || reportingSessionGeneration != _pcbReportingSessionGeneration ||
                        !state.IsCurrent(waitSequence))
                        return;

                    var confirmInfo = CreateLocalPcbLoadConfirmInfo(barcodeInfo);
                    state.AcceptLocal(confirmInfo);
                    if (SetPcbLoadConfirmAsAccepted(laneNo, confirmInfo, state.CorrelationGeneration))
                        TryPulseSmemaLoadPermission(laneNo, "LocalAccept");
                    else if (state.IsCurrent(waitSequence))
                        state.Reset();
                }
                return;
            }

            Action pendingPostAction = null;
            var pendingHandled = false;
            lock (_pcbReportSync)
            {
                if (!_pcbReportingActive || reportingSessionGeneration != _pcbReportingSessionGeneration ||
                    !state.IsCurrent(waitSequence))
                    return;

                PcbLoadConfirmInfo pendingInfo;
                if (TryTakePendingPcbLoadConfirm(laneNo, out pendingInfo) && state.TryReceiveConfirm(pendingInfo))
                {
                    Debugs.Get.TATA.Info(new { PendingMatchedLane = laneNo, pendingInfo.PcbId, pendingInfo.RecipeName });
                    pendingPostAction = HandlePcbLoadConfirmResult(state);
                    pendingHandled = true;
                }
            }
            if (pendingHandled)
            {
                ExecutePcbLoadConfirmPostAction(pendingPostAction);
                return;
            }

            var waitStopwatch = System.Diagnostics.Stopwatch.StartNew();
            while (IsPcbReportingSessionActive(reportingSessionGeneration) &&
                state.IsCurrent(waitSequence) && !state.IsConfirmReceived &&
                waitStopwatch.ElapsedMilliseconds < TataSecsGemPolicy.PcbLoadConfirmWaitTimeoutMs)
            {
                Debugs.Get.TATA.Info(new { Waiting = "S2F41 PCB_LOAD_CONFIRM", laneNo });
                await Task.Delay(TataSecsGemPolicy.PcbLoadConfirmPollMs);
            }

            Action postAction = null;
            var timedOut = false;
            lock (_pcbReportSync)
            {
                if (!_pcbReportingActive || reportingSessionGeneration != _pcbReportingSessionGeneration ||
                    !state.IsCurrent(waitSequence))
                    return;

                if (!state.IsConfirmReceived)
                {
                    timedOut = true;
                    state.Reset();
                }
                else
                {
                    postAction = HandlePcbLoadConfirmResult(state);
                }
            }

            if (timedOut)
            {
                ShowPcbLoadConfirmNotice($"PCB_LOAD_CONFIRM timeout. Lane={laneNo}");
                return;
            }

            ExecutePcbLoadConfirmPostAction(postAction);
        }

        /// <summary>
        /// Lane 번호에 해당하는 투입 승인 상태를 가져온다.
        /// Gets the PCB load confirmation state for the specified lane number.
        /// </summary>
        private PcbLoadLaneState GetPcbLoadState(int laneNo)
        {
            PcbLoadLaneState state;
            return _pcbLoadStatesByLane.TryGetValue(laneNo, out state) ? state : null;
        }

        /// <summary>
        /// Host가 PCB 투입 승인 명령을 줄 수 있는 장비 상태인지 판단한다.
        /// Checks whether the equipment state allows Host-originated PCB load confirmation.
        /// Host 승인 필수 모드에서는 Online Remote이며 알람이 없을 때만 승인 데이터를 동작에 반영한다.
        /// In Host-confirmed mode, command data is applied only while Online Remote and not alarmed.
        /// </summary>
        internal static bool CanAcceptHostPcbLoadConfirm(EControlState controlStatus, bool isAlarmed)
        {
            return controlStatus == EControlState.Remote && !isAlarmed;
        }

        /// <summary>
        /// Checks whether a Host remote command that changes equipment operation may be performed.
        /// The alarm guard uses the MMI alarm state, not every SECS/GEM ALID or warning report.
        /// </summary>
        internal static bool CanAcceptHostOperationCommand(EControlState controlStatus, bool isMmiAlarmed)
        {
            return controlStatus == EControlState.Remote && !isMmiAlarmed;
        }

        /// <summary>
        /// SMEMA 투입 허용 펄스를 출력해도 되는 상태인지 판단한다.
        /// Checks whether a SMEMA load-permission pulse may be written.
        /// Host 승인 필수 모드에서는 Remote 상태를 요구하고, 로컬 승인 모드에서는 알람과 Lane만 확인한다.
        /// Host-confirmed mode requires Remote control; local-accept mode checks only alarm and lane validity.
        /// </summary>
        internal static bool CanPulseSmemaLoadPermission(EControlState controlStatus, bool isAlarmed, bool requireHostConfirm, int laneNo)
        {
            if (laneNo < 1 || laneNo > TataSecsGemPolicy.LaneCount)
                return false;

            if (isAlarmed)
                return false;

            if (requireHostConfirm && controlStatus != EControlState.Remote)
                return false;

            return true;
        }

        /// <summary>
        /// Lane별 PCB 투입 허용 시 C#에서 PLC로 내보내는 논리 출력 이름을 돌려준다.
        /// Returns the logical PLC outputs written by C# when PCB loading is approved for a lane.
        /// TATA/TN932 기본값은 기존 D1206 SMEMA block/trigger 주소를 재활용한다.
        /// The TATA/TN932 default reuses the existing D1206 SMEMA block/trigger addresses.
        /// 원본 TN932 PLC에는 D1206 소비 접점이 보이지 않으므로 PLC 작업본에서 FReady 앞에 접점을 추가해야 실제 차단된다.
        /// The original TN932 PLC does not show D1206 consumer contacts, so the PLC working copy must add them before FReady for physical blocking.
        /// W51.04는 PLC 내부 스캐너 PASS 접점이고, 현재 C# HostLink 쓰기 경로의 직접 제어 대상이 아니다.
        /// W51.04 is a PLC-internal scanner PASS contact and is not directly written by the current C# HostLink path.
        /// 향후 현장 레더에서 Host permit bit를 FReady/Y713 rung에 추가하면 새 출력 이름을 여기서 노출한다.
        /// If the site ladder later adds a Host-permit bit to the FReady/Y713 rung, expose that new output name here.
        /// </summary>
        internal static string[] GetPlcLoadPermissionOutputNames(int laneNo)
        {
            return GetPlcLoadPermissionOutputNames(laneNo, CFG.Get.PlcSmemaOutputMode);
        }

        /// <summary>
        /// 지정된 PLC SMEMA 출력 정책에서 Lane별 논리 출력 이름을 돌려준다.
        /// Returns lane-specific logical output names for the specified PLC SMEMA output policy.
        /// </summary>
        internal static string[] GetPlcLoadPermissionOutputNames(int laneNo, TataPlcSmemaOutputMode mode)
        {
            if (laneNo < 1 || laneNo > TataSecsGemPolicy.LaneCount)
                return new string[0];

            switch (laneNo)
            {
                case 1:
                    if (mode == TataPlcSmemaOutputMode.StdTsmD3602AndD1206)
                        return new[] { "D3602.02 1L Scanner OK", "D1206.12 1L SMEMA Toggle" };
                    if (mode == TataPlcSmemaOutputMode.D1206ToggleOnly || mode == TataPlcSmemaOutputMode.D1206BlockAndToggle)
                        return new[] { "D1206.12 1L SMEMA Toggle" };
                    return new string[0];
                case 2:
                    if (mode == TataPlcSmemaOutputMode.StdTsmD3602AndD1206)
                        return new[] { "D3602.06 2L Scanner OK", "D1206.13 2L SMEMA Toggle" };
                    if (mode == TataPlcSmemaOutputMode.D1206ToggleOnly || mode == TataPlcSmemaOutputMode.D1206BlockAndToggle)
                        return new[] { "D1206.13 2L SMEMA Toggle" };
                    return new string[0];
                case 3:
                    if (mode == TataPlcSmemaOutputMode.StdTsmD3602AndD1206 ||
                        mode == TataPlcSmemaOutputMode.D1206ToggleOnly ||
                        mode == TataPlcSmemaOutputMode.D1206BlockAndToggle)
                        return new[] { "D1206.14 3L SMEMA Toggle" };
                    return new string[0];
                default:
                    return new string[0];
            }
        }

        /// <summary>
        /// Host 승인 대기를 사용하지 않을 때 장비 자체 승인 정보를 만든다.
        /// Creates equipment-local approval data when Host confirmation is disabled.
        /// </summary>
        private PcbLoadConfirmInfo CreateLocalPcbLoadConfirmInfo(BarcodeInfo barcodeInfo)
        {
            var info = new PcbLoadConfirmInfo();
            info.ConfirmFlag = TataSecsGemPolicy.ConfirmAccept;
            info.PcbId = barcodeInfo == null ? string.Empty : (barcodeInfo.Barcode ?? string.Empty);
            info.LotId = "";
            info.OperId = TataSecsGemPolicy.LocalConfirmOperator;
            info.ProdId = "";
            info.RecipeName = _rf.Pv.JobNameNoExt ?? string.Empty;
            info.LaneNo = barcodeInfo == null ? string.Empty : barcodeInfo.LaneNo.ToString();
            info.ConfirmMsg = TataSecsGemPolicy.LocalConfirmMessage;
            return info;
        }

        /// <summary>
        /// 장비에 최신 PCB 투입 승인 정보를 저장한다.
        /// Stores the latest accepted PCB load confirmation data in the equipment interface.
        /// </summary>
        private bool SetPcbLoadConfirmAsAccepted(int laneNo, PcbLoadConfirmInfo info, long correlationGeneration)
        {
            if (info == null || laneNo <= 0)
                return false;

            info.PcbId = PcbEventCorrelation.NormalizePcbId(info.PcbId);
            if (_pcbReportMode == PcbReportMode.PcbIdRequired && info.PcbId.Length == 0)
            {
                Debugs.Get.TATA.Error($"[PCB identity rejected] Empty PCB ID, Lane={laneNo}");
                return false;
            }

            if (_pcbReportMode == PcbReportMode.PcbIdRequired)
            {
                var stagedForInput = false;
                lock (_pcbReportSync)
                {
                    if (!_pcbReportingActive)
                        return false;

                    var batch = _pcbEventCorrelation.StageIdentity(laneNo, info.PcbId, correlationGeneration);
                    ProcessPcbCorrelationBatch(batch, "PCB identity");
                    if (batch.HasCorrelationError)
                        return false;
                    if (batch.IdentityAttachedToExistingSlot)
                        return false;

                    stagedForInput = batch.IdentityStagedForInput;
                    _rf.SetLatestBoardInfo(laneNo - 1, info);
                    _rf.SetLatestBarcodeInfo(laneNo - 1, info.PcbId);
                    _publishedLatestPcbIdsByLane[laneNo] = info.PcbId;
                }

                if (stagedForInput)
                    SchedulePcbInputCommitTimeout(laneNo, info.PcbId, correlationGeneration);
                return true;
            }

            _rf.SetLatestBoardInfo(laneNo - 1, info);
            if (info.PcbId.Length > 0)
                _rf.SetLatestBarcodeInfo(laneNo - 1, info.PcbId);
            return true;
        }

        private async void SchedulePcbInputCommitTimeout(
            int laneNo,
            string pcbId,
            long correlationGeneration)
        {
            try
            {
                await Task.Delay(TataSecsGemPolicy.PcbLoadConfirmWaitTimeoutMs);

                var inputStillPending = false;
                lock (_pcbReportSync)
                {
                    inputStillPending = _pcbEventCorrelation.IsStagedIdentityPending(
                        laneNo,
                        pcbId,
                        correlationGeneration);
                }

                if (inputStillPending)
                    ShowPcbLoadConfirmNotice(
                        $"PCB input was not detected within the approval window. Verify the equipment is empty before clearing PCB tracking. Lane={laneNo}, PCB_ID={pcbId}");
            }
            catch (Exception ex)
            {
                Debugs.Get.TATA.Error(ex);
            }
        }

        /// <summary>
        /// 현재 장비/Host 상태가 허용할 때 지정 Lane에 PCB 투입 허용 신호를 PLC로 출력한다.
        /// Outputs PCB load-permission signals to the PLC when equipment and Host state allow it.
        /// 설정된 PLC SMEMA 출력 매핑이 None이면 승인 데이터만 저장하고 PLC 출력은 쓰지 않는다.
        /// If the configured PLC SMEMA output mapping is None, approval data is stored but no PLC output is written.
        /// TATA/Hanwha TN932 기본값은 기존 D1206 block/trigger 주소를 재활용해 Host 승인 후 투입 허가를 낸다.
        /// The TATA/Hanwha TN932 default reuses existing D1206 block/trigger addresses to permit loading after Host approval.
        /// D1206 trigger/block이나 D3602는 레더에서 해당 접점이 확인된 경우에만 설정창에서 선택한다.
        /// D1206 trigger/block or D3602 should be selected in the settings dialog only after the ladder contacts are confirmed.
        /// 즉, PCB_LOAD_CONFIRM은 기본적으로 Host 데이터 승인이고 물리 SMEMA 출력 제어는 별도 PLC 매핑이 있을 때만 수행한다.
        /// In other words, PCB_LOAD_CONFIRM is Host data approval by default; physical SMEMA output control runs only when a PLC mapping exists.
        /// </summary>
        private bool TryPulseSmemaLoadPermission(int laneNo, string source)
        {
            var isAlarmed = IsEquipmentAlarmed();
            var requireHostConfirm = CFG.Get.RequirePcbLoadConfirm;
            var outputMode = CFG.Get.PlcSmemaOutputMode;
            if (!CanPulseSmemaLoadPermission(_controlStatus, isAlarmed, requireHostConfirm, laneNo))
            {
                Debugs.Get.TATA.Info(new
                {
                    SmemaPulseBlocked = true,
                    Source = source,
                    LaneNo = laneNo,
                    ControlStatus = _controlStatus,
                    IsAlarmed = isAlarmed,
                    RequirePcbLoadConfirm = requireHostConfirm,
                });
                return false;
            }

            if (!WritePcbLoadPermissionToPlc(laneNo, outputMode))
            {
                return false;
            }

            Debugs.Get.TATA.Info(new
            {
                SmemaPulseWritten = true,
                Source = source,
                LaneNo = laneNo,
                PlcSmemaOutputMode = outputMode,
                Outputs = string.Join(", ", GetPlcLoadPermissionOutputNames(laneNo, outputMode)),
            });
            return true;
        }

        /// <summary>
        /// 승인된 Lane에 대해 PLC 투입 허용 신호를 실제로 기록한다.
        /// Writes the actual PLC load-permission signals for an approved lane.
        /// 한화/TATA TN932 기본값은 D1206BlockAndToggle이며, PLC 작업본에서 해당 D1206 접점을 FReady 앞에 추가해야 한다.
        /// The Hanwha/TATA TN932 default is D1206BlockAndToggle, and the PLC working copy must add those D1206 contacts before FReady.
        /// 향후 PLC 레더에서 W51.04, W61_FReady, Y713_FReady 앞에 Host permit 비트를 받도록 확정되면
        /// 공유 PLC 라이브러리를 먼저 바꾸지 말고 TATA 전용 adapter를 이 메서드에 연결한다.
        /// When the PLC ladder confirms a Host-permit bit before W51.04, W61_FReady, or Y713_FReady,
        /// connect a TATA-specific adapter here before changing shared PLC libraries.
        /// </summary>
        private bool WritePcbLoadPermissionToPlc(int laneNo, TataPlcSmemaOutputMode mode)
        {
            var outputs = GetPlcLoadPermissionOutputNames(laneNo, mode);
            if (outputs.Length == 0)
            {
                Debugs.Get.TATA.Info(new
                {
                    PlcSmemaOutputSkipped = true,
                    LaneNo = laneNo,
                    PlcSmemaOutputMode = mode
                });
                return false;
            }

            Lane smemaLane;
            if (!TryGetSmemaLane(laneNo, out smemaLane))
                return false;

            if (laneNo == 1)
            {
                if (mode == TataPlcSmemaOutputMode.StdTsmD3602AndD1206)
                    _rf.WriteD3602_02_1LSCANNEROK();
                _rf.WriteD1206_12_SmemaPulse(smemaLane);
                return true;
            }

            if (laneNo == 2)
            {
                if (mode == TataPlcSmemaOutputMode.StdTsmD3602AndD1206)
                    _rf.WriteD3602_06_2LSCANNEROK();
                _rf.WriteD1206_12_SmemaPulse(smemaLane);
                return true;
            }

            _rf.WriteD1206_12_SmemaPulse(smemaLane);
            return true;
        }

        private static bool TryGetSmemaLane(int laneNo, out Lane lane)
        {
            switch (laneNo)
            {
                case 1:
                    lane = Lane.Lane1;
                    return true;
                case 2:
                    lane = Lane.Lane2;
                    return true;
                case 3:
                    lane = Lane.Lane3;
                    return true;
                case 4:
                    lane = Lane.Lane4;
                    return true;
                default:
                    lane = 0;
                    return false;
            }
        }

        /// <summary>
        /// 현재 장비 알람 여부를 GEM 내부 상태와 Reflow PV에서 함께 확인한다.
        /// Reads alarm state from both GEM cached status and the Reflow PV.
        /// </summary>
        private bool IsEquipmentAlarmed()
        {
            return _isAlarmed || (_rf != null && _rf.Pv != null && _rf.Pv.IsAlarmed);
        }

        /// <summary>
        /// Host 또는 장비 자체 투입 승인 결과를 장비 동작으로 반영한다.
        /// Applies Host or equipment-local PCB load confirmation results to equipment behavior.
        /// </summary>
        private Action HandlePcbLoadConfirmResult(PcbLoadLaneState state)
        {
            if (state == null)
                return null;

            var laneNo = state.LaneNo;
            var info = state.ConfirmInfo;
            if (info == null)
                return null;

            if (_pcbReportMode == PcbReportMode.PcbIdRequired &&
                string.IsNullOrWhiteSpace(info.PcbId) &&
                state.BarcodeInfo != null)
                info.PcbId = PcbEventCorrelation.NormalizePcbId(state.BarcodeInfo.Barcode);

            Debugs.Get.TATA.Info(new { laneNo, info.ConfirmFlag, info.PcbId, info.RecipeName });

            if (info.ConfirmFlag == TataSecsGemPolicy.ConfirmAccept)
            {
                var results = new Dictionary<string, CPACK>(StringComparer.OrdinalIgnoreCase);
                HCACK recipeRejectAck;
                if (!ValidatePcbLoadConfirmRecipe(info, results, TataSecsGemPolicy.CpRecipeName, out recipeRejectAck))
                {
                    Debugs.Get.TATA.Info(new
                    {
                        PcbLoadConfirmResultBlocked = true,
                        Reason = "Recipe validation failed before SMEMA pulse.",
                        RejectAck = recipeRejectAck,
                        Results = results.ToJson(),
                        laneNo,
                        info.PcbId,
                        info.LotId,
                        info.RecipeName,
                    });
                    state.Reset();
                    return null;
                }

                if (SetPcbLoadConfirmAsAccepted(laneNo, info, state.CorrelationGeneration))
                    TryPulseSmemaLoadPermission(laneNo, "HostAccept");
                else
                    state.Reset();
                return null;
            }
            else if (info.ConfirmFlag == TataSecsGemPolicy.ConfirmRecipeChange)
            {
                // PCB_LOAD_CONFIRM을 통한 자동 레시피 변경은 TATA와 아직 합의된 사양이 아니다.
                // 공용 ChangeJob의 PCB 배출 대기를 호출하지 않고 실패 종료하여 무한 대기 가능성을 차단한다.
                state.Reset();
                return () => ShowPcbLoadConfirmNotice(
                    $"PCB_LOAD_CONFIRM recipe change is not enabled. Lane={laneNo}, Recipe={info.RecipeName}");
            }
            else if (info.ConfirmFlag == TataSecsGemPolicy.ConfirmReject)
            {
                var rejectMessage = string.IsNullOrWhiteSpace(info.ConfirmMsg)
                    ? $"PCB_LOAD_CONFIRM rejected. Lane={laneNo}"
                    : info.ConfirmMsg;
                state.Reset();
                return () => ShowPcbLoadConfirmNotice(rejectMessage);
            }

            return null;
        }

        private void ExecutePcbLoadConfirmPostAction(Action action)
        {
            if (action == null)
                return;

            try
            {
                action();
            }
            catch (Exception ex)
            {
                Debugs.Get.TATA.Error(ex);
            }
        }

        private void ShowPcbLoadConfirmNotice(string message)
        {
            Debugs.Get.TATA.Error(message);
            try
            {
                _rf?.ShowAlarmMessageBox(message);
            }
            catch (Exception ex)
            {
                Debugs.Get.TATA.Error(ex);
            }
        }

        /// <summary>
        /// Host의 PCB_LOAD_CONFIRM 응답을 대기 중인 Lane 상태에 반영한다.
        /// Applies Host PCB_LOAD_CONFIRM data to the waiting lane state.
        /// </summary>
        private bool ReceivePcbLoadConfirm(PcbLoadConfirmInfo info)
        {
            var callbackSessionGeneration = System.Threading.Interlocked.Read(ref _pcbReportingSessionGeneration);
            var callbackLaneNo = info == null ? 0 : ParsePcbLoadLaneNo(info.LaneNo);
            var callbackGeneration = callbackLaneNo > 0
                ? _pcbEventCorrelation.GetIdentityGeneration(callbackLaneNo)
                : 0;
            lock (_pcbReportSync)
            {
                if (!_pcbReportingActive)
                    return false;
                if (callbackSessionGeneration != _pcbReportingSessionGeneration)
                    return false;
                if (callbackLaneNo > 0 &&
                    callbackGeneration != _pcbEventCorrelation.GetIdentityGeneration(callbackLaneNo))
                    return false;

            var matchingStates = _pcbLoadStatesByLane.Values
                .Where(state => state != null &&
                    state.CorrelationGeneration == _pcbEventCorrelation.GetIdentityGeneration(state.LaneNo) &&
                    state.CanReceiveConfirm(info))
                .ToArray();
            if (matchingStates.Length > 1)
            {
                Debugs.Get.TATA.Error($"[PCB_LOAD_CONFIRM ambiguous] Candidates={matchingStates.Length}, Lane={info?.LaneNo}, PCB_ID={info?.PcbId}");
                return false;
            }
            if (matchingStates.Length == 1 && matchingStates[0].TryReceiveConfirm(info))
            {
                Debugs.Get.TATA.Info(new { MatchedLane = matchingStates[0].LaneNo, info.PcbId, info.ConfirmFlag });
                return true;
            }

            if (TryReceiveSingleWaitingPcbLoadConfirm(info))
                return true;

            if (info == null)
                return false;

            var laneNo = ParsePcbLoadLaneNo(info.LaneNo);
            if (GetPcbLoadState(laneNo) == null)
                return false;

            if (!string.Equals(info.ConfirmFlag, TataSecsGemPolicy.ConfirmAccept, StringComparison.OrdinalIgnoreCase))
                return false;
            if (string.IsNullOrWhiteSpace(info.PcbId))
            {
                Debugs.Get.TATA.Error($"[PCB_LOAD_CONFIRM pending rejected] PCB ID is required when no lane is waiting, Lane={laneNo}");
                return false;
            }

            if (!StorePendingPcbLoadConfirm(laneNo, info))
            {
                Debugs.Get.TATA.Error($"[PCB_LOAD_CONFIRM pending rejected] Lane={laneNo}, PCB_ID={info.PcbId}");
                return false;
            }

            Debugs.Get.TATA.Info(new { PendingLane = laneNo, info.PcbId, info.LotId, info.RecipeName });
            return true;
            }
        }

        private bool TryReceiveSingleWaitingPcbLoadConfirm(PcbLoadConfirmInfo info)
        {
            if (info == null)
                return false;

            if (ParsePcbLoadLaneNo(info.LaneNo) > 0 || !info.PcbId.IsNullOrEmpty())
                return false;

            var waitingStates = _pcbLoadStatesByLane.Values
                .Where(state => state != null &&
                    state.BarcodeInfo != null &&
                    !state.IsConfirmReceived &&
                    state.CorrelationGeneration == _pcbEventCorrelation.GetIdentityGeneration(state.LaneNo))
                .ToArray();

            if (waitingStates.Length != 1)
                return false;

            var stateToConfirm = waitingStates[0];
            info.LaneNo = stateToConfirm.LaneNo.ToString();
            stateToConfirm.AcceptLocal(info);

            Debugs.Get.TATA.Info(new { InferredLane = stateToConfirm.LaneNo, info.ConfirmFlag, info.ConfirmMsg });
            return true;
        }

        private bool StorePendingPcbLoadConfirm(int laneNo, PcbLoadConfirmInfo info)
        {
            lock (_pendingPcbLoadConfirmLock)
            {
                PendingPcbLoadConfirm existing;
                if (_pendingPcbLoadConfirmsByLane.TryGetValue(laneNo, out existing) &&
                    existing.IsValid(_pcbReportingSessionGeneration, System.Diagnostics.Stopwatch.GetTimestamp()))
                    return false;

                _pendingPcbLoadConfirmsByLane[laneNo] = new PendingPcbLoadConfirm(
                    info,
                    _pcbReportingSessionGeneration,
                    System.Diagnostics.Stopwatch.GetTimestamp(),
                    TataSecsGemPolicy.PcbLoadConfirmWaitTimeoutMs);
                return true;
            }
        }

        private bool TryTakePendingPcbLoadConfirm(int laneNo, out PcbLoadConfirmInfo info)
        {
            lock (_pendingPcbLoadConfirmLock)
            {
                PendingPcbLoadConfirm pending;
                if (_pendingPcbLoadConfirmsByLane.TryGetValue(laneNo, out pending))
                {
                    _pendingPcbLoadConfirmsByLane.Remove(laneNo);
                    if (pending.IsValid(_pcbReportingSessionGeneration, System.Diagnostics.Stopwatch.GetTimestamp()))
                    {
                        info = pending.Info;
                        return true;
                    }
                }
            }

            info = null;
            return false;
        }

        private void ClearPendingPcbLoadConfirm(int laneNo)
        {
            lock (_pendingPcbLoadConfirmLock)
            {
                _pendingPcbLoadConfirmsByLane.Remove(laneNo);
            }
        }

        private void ResetPcbLoadCorrelationSources()
        {
            lock (_pendingPcbLoadConfirmLock)
            {
                _pendingPcbLoadConfirmsByLane.Clear();
            }

            foreach (var state in _pcbLoadStatesByLane.Values)
            {
                if (state != null)
                    state.Reset();
            }
        }

        private void ResetPcbLoadCorrelationSourcesAfterLaneFault(int laneNo)
        {
            // The reporting-session token cancels waits on every lane. Reset every
            // source state as well so another lane cannot retain an orphaned wait.
            ResetPcbLoadCorrelationSources();

            if (_pcbReportMode == PcbReportMode.PcbIdRequired)
            {
                _publishedLatestPcbIdsByLane.Remove(laneNo);
                ClearLatestPcbIdentity(laneNo);
            }
        }

        private void ConsumePublishedLatestPcbIdentity(int laneNo, string pcbId)
        {
            string publishedId;
            if (!_publishedLatestPcbIdsByLane.TryGetValue(laneNo, out publishedId) ||
                !string.Equals(publishedId, PcbEventCorrelation.NormalizePcbId(pcbId), StringComparison.OrdinalIgnoreCase))
                return;

            _publishedLatestPcbIdsByLane.Remove(laneNo);
            ClearLatestPcbIdentity(laneNo);
        }

        private void ClearPublishedLatestPcbIdentities()
        {
            if (_pcbReportMode != PcbReportMode.PcbIdRequired)
                return;

            foreach (var laneNo in _pcbLoadStatesByLane.Keys)
                ClearLatestPcbIdentity(laneNo);
            _publishedLatestPcbIdsByLane.Clear();
        }

        private void ClearLatestPcbIdentity(int laneNo)
        {
            if (laneNo <= 0)
                return;
            _rf.SetLatestBoardInfo(laneNo - 1, null);
            _rf.SetLatestBarcodeInfo(laneNo - 1, string.Empty);
        }

        private bool HasPendingPcbLoadCorrelationSource()
        {
            lock (_pendingPcbLoadConfirmLock)
            {
                var sessionGeneration = System.Threading.Interlocked.Read(ref _pcbReportingSessionGeneration);
                var nowTimestamp = System.Diagnostics.Stopwatch.GetTimestamp();
                foreach (var laneNo in _pendingPcbLoadConfirmsByLane
                    .Where(item => !item.Value.IsValid(sessionGeneration, nowTimestamp))
                    .Select(item => item.Key)
                    .ToArray())
                    _pendingPcbLoadConfirmsByLane.Remove(laneNo);

                if (_pendingPcbLoadConfirmsByLane.Count > 0)
                    return true;
            }

            return _pcbLoadStatesByLane.Values.Any(state =>
                state != null &&
                ((state.BarcodeInfo != null && !state.IsConfirmReceived) || state.RestartRequested));
        }

        private sealed class PendingPcbLoadConfirm
        {
            internal PcbLoadConfirmInfo Info { get; private set; }
            private long SessionGeneration { get; set; }
            private long StartedTimestamp { get; set; }
            private int TimeoutMs { get; set; }

            internal PendingPcbLoadConfirm(PcbLoadConfirmInfo info, long sessionGeneration, long startedTimestamp, int timeoutMs)
            {
                Info = info;
                SessionGeneration = sessionGeneration;
                StartedTimestamp = startedTimestamp;
                TimeoutMs = timeoutMs;
            }

            internal bool IsValid(long sessionGeneration, long nowTimestamp)
            {
                var elapsedMs = (nowTimestamp - StartedTimestamp) * 1000d / System.Diagnostics.Stopwatch.Frequency;
                return Info != null && SessionGeneration == sessionGeneration && elapsedMs >= 0 && elapsedMs < TimeoutMs;
            }
        }

        private static int ParsePcbLoadLaneNo(string laneNo)
        {
            if (laneNo.IsNullOrEmpty())
                return 0;

            var text = laneNo.Trim();
            if (text.StartsWith("LANE", StringComparison.OrdinalIgnoreCase))
                text = text.Substring(4).Trim();

            if (text.StartsWith("_") || text.StartsWith("-"))
                text = text.Substring(1).Trim();

            int value;
            if (int.TryParse(text, out value))
                return value;

            var digits = new string(text.Where(char.IsDigit).ToArray());
            return int.TryParse(digits, out value) ? value : 0;
        }

        /// <summary>
        /// 설정 파일의 HSMS/GEM 통신값을 GEM 라이브러리에 반영한다.
        /// Applies HSMS/GEM communication settings from CFG.dat to the GEM library.
        /// CFG.IP와 CFG.Port는 Passive 모드에서는 장비 Listen endpoint, Active 모드에서는 Host target endpoint로 사용한다.
        /// CFG.IP and CFG.Port mean equipment listen endpoint in Passive mode and Host target endpoint in Active mode.
        /// CFG.ApplyHsmsConnectionSettings가 false이면 접속 파라미터 주입을 건너뛴다.
        /// If CFG.ApplyHsmsConnectionSettings is false, connection parameter injection is skipped.
        /// </summary>
        private void SetGemConfig()
        {
            if (CFG.Get.ApplyHsmsConnectionSettings)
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
            }
            else
            {
                Debugs.Get.TATA.Info(new
                {
                    ApplyHsmsConnectionSettings = CFG.Get.ApplyHsmsConnectionSettings,
                    Message = "HSMS connection settings were not applied to EZGem."
                });
            }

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

            Gem.CommRequest = 3;
        }

        /// <summary>
        /// ALID 정의를 GEM 라이브러리에 등록한다.
        /// Registers ALID definitions with the GEM library.
        /// </summary>
        private void AddALIDs()
        {
            var alids = typeof(Alid).GetAllCustomAttributes<AlidAttribute>();
            for (int i = 0; i < alids?.Count; i++)
            {
                if (alids[i] != null && TataSecsGemPolicy.IsDefaultActiveAlid(alids[i].ID))
                {
                    AddALID(alids[i].ID, alids[i].Altx);
                }
            }
        }

        /// <summary>
        /// CEID 정의를 GEM 라이브러리에 등록한다.
        /// Registers CEID definitions with the GEM library.
        /// </summary>
        private void AddCEIDs()
        {
            var ceids = typeof(Ceid).GetAllCustomAttributes<CeidAttribute>();
            for (int i = 0; i < ceids?.Count; i++)
            {
                if (ceids[i] != null && TataSecsGemPolicy.IsDefaultActiveCeid(ceids[i].ID))
                    Gem?.AddCEID(ceids[i].ID, ceids[i].Name, ceids[i].Comment);
            }
        }

        /// <summary>
        /// S2F41 원격 명령 목록을 GEM 라이브러리에 등록한다.
        /// Registers S2F41 remote command names with the GEM library.
        /// </summary>
        private void AddRCMDs()
        {
            var rcmds = GetRegisteredRemoteCommands();
            foreach (var rcmd in rcmds)
            {
                if (!string.IsNullOrEmpty(rcmd))
                    Gem?.AddRemoteCommand(rcmd);
            }
        }

        /// <summary>
        /// GEM 라이브러리에 실제 등록할 Appendix G 공식 원격 명령만 반환한다.
        /// Returns only the Appendix G canonical remote commands that should be registered with the GEM library.
        /// Rcmd enum에는 유지보수/호환용 별칭도 남아 있으므로 등록 목록은 반드시 이 메서드를 기준으로 확인한다.
        /// The Rcmd enum also keeps compatibility aliases, so registration must be checked through this method.
        /// </summary>
        internal static IEnumerable<string> GetRegisteredRemoteCommands()
        {
            return TataSecsGemPolicy.CanonicalRemoteCommands;
        }

        /// <summary>
        /// ECID 정의를 GEM 라이브러리에 등록한다.
        /// Registers ECID definitions with the GEM library.
        /// </summary>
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

        /// <summary>
        /// SVID 정의를 GEM 라이브러리에 등록한다.
        /// Registers SVID definitions with the GEM library.
        /// </summary>
        private void AddSVIDs()
        {
            var svids = typeof(Svid).GetAllCustomAttributes<SvidAttribute>();
            for (int i = 0; i < svids?.Count; i++)
            {
                if (svids[i] != null && TataSecsGemPolicy.IsDefaultActiveSvid(svids[i].ID))
                {
                    Gem?.AddSVID(svids[i].ID, svids[i].Name, svids[i].Format, svids[i].Unit);
                }
            }
        }

        /// <summary>
        /// 장비 알람 번호를 TATA 문서 기준 ALID로 변환한다.
        /// Maps equipment alarm numbers to the TATA field-aligned ALID values.
        /// </summary>
        private int ToDocumentAlid(int sourceAlarmId)
        {
            return TataSecsGemPolicy.MapAlarmToDocumentAlid(sourceAlarmId);
        }

        /// <summary>
        /// TATA에서 직접 검증하거나 제한해야 하는 메시지의 자동 응답을 해제한다.
        /// Disables automatic replies for messages that TATA validates or restricts directly.
        /// </summary>
        private void DisableAutoReply()
        {
            Gem.DisableAutoReply(2, 15);
            Gem.DisableAutoReply(2, 31);

            Gem.DisableAutoReply(2, 33);
            Gem.DisableAutoReply(2, 35);

            Gem.DisableAutoReply(2, 41);

            Gem.DisableAutoReply(7, 19);
        }


        /// <summary>
        /// PCB LOAD/UNLOAD 보고에 필요한 온도 Snapshot Report 정의를 보정한다.
        /// Repairs temperature snapshot report definitions required by PCB LOAD/UNLOAD reports.
        /// </summary>
        private void EnsureTemperatureSnapshotGemReportFile()
        {
            try
            {
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EZGEM.RPT");
                var contents = File.Exists(path)
                    ? RepairTemperatureSnapshotGemReportFileContents(File.ReadAllText(path, Encoding.ASCII))
                    : BuildTemperatureSnapshotGemReportFileContents();

                if (File.Exists(path))
                {
                    var current = File.ReadAllText(path, Encoding.ASCII);
                    if (string.Equals(NormalizeReportFileText(current), NormalizeReportFileText(contents), StringComparison.Ordinal))
                        return;
                }

                File.WriteAllText(path, contents, Encoding.ASCII);
                Debugs.Get.TATA.Info(new { TemperatureSnapshotGemReportFile = path });
            }
            catch (Exception ex)
            {
                Debugs.Get.TATA.Error(ex);
            }
        }

        private string NormalizeReportFileText(string value)
        {
            return (value ?? string.Empty).Replace("\r\n", "\n").Replace("\r", "\n").Trim();
        }

        private string RepairTemperatureSnapshotGemReportFileContents(string current)
        {
            if (string.IsNullOrWhiteSpace(current))
                return BuildTemperatureSnapshotGemReportFileContents();

            var lines = current.Replace("\r\n", "\n").Replace("\r", "\n")
                .Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .ToList();

            ReplaceOrAppendReportFileLine(lines, "REPORT[1005]=", BuildPcbLoadTemperatureSnapshotReportLine());
            ReplaceOrAppendReportFileLine(lines, "REPORT[1007]=", BuildPcbUnloadTemperatureSnapshotReportLine());
            ReplaceOrAppendReportFileLine(lines, "EVENT[1005]=", "EVENT[1005]=1005,");
            ReplaceOrAppendReportFileLine(lines, "EVENT[1007]=", "EVENT[1007]=1007,");
            if (TataSecsGemPolicy.EnableTraceDataReadyEvent)
            {
                ReplaceOrAppendReportFileLine(lines, "REPORT[1008]=", BuildTraceDataReadyReportLine());
                ReplaceOrAppendReportFileLine(lines, "EVENT[1008]=", "EVENT[1008]=1008,");
            }
            else
            {
                RemoveReportFileLine(lines, "REPORT[1008]=");
                RemoveReportFileLine(lines, "EVENT[1008]=");
            }

            return string.Join(Environment.NewLine, lines) + Environment.NewLine;
        }

        private void ReplaceOrAppendReportFileLine(IList<string> lines, string prefix, string replacement)
        {
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    lines[i] = replacement;
                    return;
                }
            }

            lines.Add(replacement);
        }

        private void RemoveReportFileLine(IList<string> lines, string prefix)
        {
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                if (lines[i].StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    lines.RemoveAt(i);
            }
        }

        private string BuildTemperatureSnapshotGemReportFileContents()
        {
            var lines = new List<string>
            {
                "REPORT[1000]=1000,1001,1010,",
                "REPORT[1001]=1000,1001,1010,",
                "REPORT[1002]=1000,1001,1010,",
                "REPORT[1003]=1000,1001,1010,",
                "REPORT[1004]=1002,1003,1004,1001,",
                BuildPcbLoadTemperatureSnapshotReportLine(),
                "REPORT[1006]=1010,1012,",
                BuildPcbUnloadTemperatureSnapshotReportLine(),
                "REPORT[1009]=1010,1005,",
                "REPORT[1010]=1010,1005,",
                "REPORT[1011]=1010,",
                "REPORT[1012]=1010,",
                "REPORT[1013]=1010,",
                "EVENT[1000]=1000,",
                "EVENT[1001]=1001,",
                "EVENT[1002]=1002,",
                "EVENT[1003]=1003,",
                "EVENT[1004]=1004,",
                "EVENT[1005]=1005,",
                "EVENT[1006]=1006,",
                "EVENT[1007]=1007,",
                "EVENT[1009]=1009,",
                "EVENT[1010]=1010,",
                "EVENT[1011]=1011,",
                "EVENT[1012]=1012,",
                "EVENT[1013]=1013,",
                "CEID_DISABLED=",
                "ALID_DISABLED=",
                "SPOOLING_MSG=",
                "DATAID=0"
            };

            if (TataSecsGemPolicy.EnableTraceDataReadyEvent)
            {
                lines.Insert(8, BuildTraceDataReadyReportLine());
                lines.Insert(lines.IndexOf("EVENT[1009]=1009,"), "EVENT[1008]=1008,");
            }

            return string.Join(Environment.NewLine, lines) + Environment.NewLine;
        }

        private string BuildPcbLoadTemperatureSnapshotReportLine()
        {
            return "REPORT[1005]=1100,1110,1130," + BuildConveyorWidthVidCsv() + "1010,1000,1001," + BuildBasicProcessSnapshotVidCsv() + BuildActiveTemperatureSnapshotVidCsv();
        }

        private string BuildPcbUnloadTemperatureSnapshotReportLine()
        {
            return "REPORT[1007]=1101,1111," + BuildConveyorWidthVidCsv() + "1130,1220,1221,1010," + BuildBasicProcessSnapshotVidCsv() + BuildActiveTemperatureSnapshotVidCsv();
        }

        private string BuildTraceDataReadyReportLine()
        {
            return "REPORT[1008]=1101,1130,1222,";
        }

        private string BuildVidRangeCsv(int startVid, int endVid)
        {
            return string.Join(",", Enumerable.Range(startVid, endVid - startVid + 1)) + ",";
        }

        internal static string BuildBasicProcessSnapshotVidCsv()
        {
            var vids = new List<int>
            {
                3000, 3001,
                3020, 3021, 3030,
                4000, 4001, 4002, 4003,
                4100, 4101, 4102, 4103
            };

            if (TataSecsGemPolicy.EnableConveyorWidthSvids)
                vids.Insert(2, 3011);

            return string.Join(",", vids) + ",";
        }

        private static string BuildConveyorWidthVidCsv()
        {
            return TataSecsGemPolicy.EnableConveyorWidthSvids ? "1120," : string.Empty;
        }

        internal static string BuildActiveTemperatureSnapshotVidCsv()
        {
            var sb = new StringBuilder();

            AppendInterleavedVidRangeCsv(sb, 2010, 2030, TataSecsGemPolicy.DefaultHeatZoneCount);
            AppendVidRangeCsv(sb, 2000, TataSecsGemPolicy.DefaultEntryZoneCount);
            AppendVidRangeCsv(sb, 2050, TataSecsGemPolicy.DefaultCoolZoneCount);

            AppendInterleavedVidRangeCsv(sb, 2110, 2130, TataSecsGemPolicy.DefaultHeatZoneCount);
            AppendVidRangeCsv(sb, 2100, TataSecsGemPolicy.DefaultEntryZoneCount);
            AppendVidRangeCsv(sb, 2150, TataSecsGemPolicy.DefaultCoolZoneCount);

            return sb.ToString();
        }

        private static void AppendInterleavedVidRangeCsv(StringBuilder sb, int firstStartVid, int secondStartVid, int count)
        {
            for (var i = 0; i < count; i++)
            {
                sb.Append(firstStartVid + i);
                sb.Append(',');
                sb.Append(secondStartVid + i);
                sb.Append(',');
            }
        }

        private static void AppendVidRangeCsv(StringBuilder sb, int startVid, int count)
        {
            for (var i = 0; i < count; i++)
            {
                sb.Append(startVid + i);
                sb.Append(',');
            }
        }

        private void SetSvValue(Svid vid, string value)
        {
            if (!TataSecsGemPolicy.IsDefaultActiveSvid((int)vid))
                return;

            Debugs.Get.TATAData.Info(new { SVID = vid, SVAL = value });
            SetSVIDValue((int)vid, value);
        }

        private void SetSVValue_PcbIDList()
        {
            var ids1 = _pcbReportMode == PcbReportMode.PcbIdRequired ? _pcbEventCorrelation.GetActivePcbIds(1) : new string[0];
            var ids2 = _pcbReportMode == PcbReportMode.PcbIdRequired ? _pcbEventCorrelation.GetActivePcbIds(2) : new string[0];
            var ids3 = _pcbReportMode == PcbReportMode.PcbIdRequired ? _pcbEventCorrelation.GetActivePcbIds(3) : new string[0];

            int svid = (int)Svid.PcbIdList;
            AddObject(svid);

            AddLOpen(svid);
            {
                AddPcbIdListLane(svid, "1", ids1);
                AddPcbIdListLane(svid, "2", ids2);
                AddPcbIdListLane(svid, "3", ids3);
            }
            AddLClose(svid);
        }

        private void AddPcbIdListLane(int svid, string laneNo, IList<string> pcbIds)
        {
            AddLOpen(svid);
            {
                AddA(svid, laneNo);
                AddLOpen(svid);
                {
                    if (pcbIds != null)
                    {
                        for (int i = 0; i < pcbIds.Count; i++)
                        {
                            var pcbId = pcbIds[i];
                            if (!string.IsNullOrEmpty(pcbId))
                                AddA(svid, pcbId);
                        }
                    }
                }
                AddLClose(svid);
            }
            AddLClose(svid);
        }

        private void InitializeAllSvidValues()
        {
            InitializeRegisteredScalarSvidDefaults();
            InitSvidPcbIdList();

            SetSvValue(Svid.TactTime, "00:00:00");
            SetSvValue(Svid.CycleTime, "00:00:00");
            SetSvValue(Svid.TraceDataTime, "00:00:00");
            SetSvValue(Svid.RecipeVerifyResult, "0");
            SetSvValue(Svid.RtpmProfileDataReady, "0");

            RefreshReportSnapshotSvids();
        }

        private void InitializeRegisteredScalarSvidDefaults()
        {
            var initialized = new HashSet<int>();
            var fields = typeof(Svid).GetFields(BindingFlags.Public | BindingFlags.Static);

            for (int i = 0; i < fields.Length; i++)
            {
                var field = fields[i];
                var vid = (Svid)field.GetValue(null);
                var svid = (int)vid;
                if (!TataSecsGemPolicy.IsDefaultActiveSvid(svid))
                    continue;

                if (!initialized.Add(svid))
                    continue;

                var format = GetSvidFormat(field);
                if (string.Equals(format, "OBJECT", StringComparison.OrdinalIgnoreCase))
                    continue;

                SetSvValue(vid, GetDefaultValueForSvidFormat(format));
            }
        }

        private string GetSvidFormat(FieldInfo field)
        {
            var attrs = field.GetCustomAttributes(false);
            for (int i = 0; i < attrs.Length; i++)
            {
                var attr = attrs[i];
                if (attr == null || attr.GetType().Name != "SvidAttribute")
                    continue;

                var prop = attr.GetType().GetProperty("Format");
                if (prop == null)
                    return string.Empty;

                return Convert.ToString(prop.GetValue(attr, null), CultureInfo.InvariantCulture) ?? string.Empty;
            }

            return string.Empty;
        }

        private string GetDefaultValueForSvidFormat(string format)
        {
            if (string.IsNullOrEmpty(format))
                return string.Empty;

            var f = format.Trim().ToUpperInvariant();
            if (f == "A")
                return string.Empty;
            if (f == "B" || f == "BOOL" || f == "BL")
                return "0";
            if (f == "U1" || f == "U2" || f == "U4" || f == "I1" || f == "I2" || f == "I4")
                return "0";
            if (f == "F4" || f == "F8")
                return "0.0";

            return string.Empty;
        }

        private void InitSvidPcbIdList()
        {
            int svid = (int)Svid.PcbIdList;
            AddObject(svid);
            AddLOpen(svid);
            {
                AddLOpen(svid);
                {
                    AddA(svid, "1");
                    AddLOpen(svid);
                    AddLClose(svid);
                }
                AddLClose(svid);
                AddLOpen(svid);
                {
                    AddA(svid, "2");
                    AddLOpen(svid);
                    AddLClose(svid);
                }
                AddLClose(svid);
            }
            AddLClose(svid);
        }

        /// <summary>
        /// 기존 메서드명을 유지하면서 실제 PCB ID List SVID를 초기화한다.
        /// Initializes the PCB ID List SVID while preserving the legacy method name.
        /// </summary>
        private void InitSvid1014PcbIdList()
        {
            InitSvidPcbIdList();
        }

        /// <summary>
        /// S1F4와 S6F11 보고 직전에 현재 장비값을 GEM SVID 캐시에 다시 반영한다.
        /// Refreshes GEM SVID cache values from current equipment data before S1F4 and S6F11 reports.
        /// </summary>
        private void RefreshReportSnapshotSvids()
        {
            SetSvValue(Svid.ControlStatus, ToU4((int)_controlStatus));
            SetSvValue(Svid.EqpStatus, ToU4((int)GetTataEquipmentState()));
            SetSvValue(Svid.SoftVer, CFG.Get.SoftRev ?? string.Empty);
            SetSvValue(Svid.CurrentRecipeId, _rf.Pv.JobNameNoExt ?? string.Empty);
            SetSvValue(Svid.CurrentJobName, _rf.Pv.JobNameNoExt ?? string.Empty);

            SetSVValue_PcbCounts();
            SetSVValue_PcbIDList();

            RefreshConveyorSnapshotSvids();
            RefreshTemperatureSnapshotSvids();
            RefreshBaseOptionSnapshotSvids();
        }

        private void RefreshConveyorSnapshotSvids()
        {
            object value;

            if (TryGetIndexedPropertyValue(_rf.Pv, "CvsSvs", 0, out value) || TryGetIndexedPropertyValue(_rf.Pv, "CvsSv", 0, out value) || TryGetIndexedPropertyValue(_rf.Pv, "CvsSvConverted", 0, out value))
                SetSvValue(Svid.CvsSv1, ToF4(value, "0.0"));
            if (TryGetIndexedPropertyValue(_rf.Pv, "CvsPvs", 0, out value) || TryGetIndexedPropertyValue(_rf.Pv, "CvsPv", 0, out value) || TryGetIndexedPropertyValue(_rf.Pv, "CvsPvConverted", 0, out value))
                SetSvValue(Svid.CvsPv1, ToF4(value, "0.0"));

            if (TryGetIndexedPropertyValue(_rf.Pv, "CvwSvs", 0, out value) || TryGetIndexedPropertyValue(_rf.Pv, "CvwSv", 0, out value))
                SetSvValue(Svid.CvwSv1, ToF4(value, "0.0"));
            if (TryGetIndexedPropertyValue(_rf.Pv, "CvwPvs", 0, out value) || TryGetIndexedPropertyValue(_rf.Pv, "CvwPv", 0, out value))
                SetSvValue(Svid.CvwPv1, ToF4(value, "0.0"));
        }

        private void RefreshTemperatureSnapshotSvids()
        {
            RefreshTemperatureSequence(true);
            RefreshTemperatureSequence(false);
        }

        private void RefreshTemperatureSequence(bool isSv)
        {
            var values = ReadTemperatureSequence(isSv);
            var activeChannelCount = GetSecsGemActiveTemperatureChannelCount();
            var count = activeChannelCount > 0 ? Math.Min(values.Count, activeChannelCount) : values.Count;

            for (int i = 0; i < count; i++)
            {
                var svid = ResolveTemperatureSvid(i, isSv);
                if (svid.HasValue)
                    SetSvValue(svid.Value, ToU4(values[i]));
            }
        }

        private List<object> ReadTemperatureSequence(bool isSv)
        {
            if (isSv)
            {
                return ReadFirstSequenceProperty(_rf.Pv,
                    "TmpSv", "TmpSvs", "TmpSvList", "TmpSvValues",
                    "TempSv", "TempSvs", "TempSvList", "TempSvValues",
                    "TemperatureSv", "TemperatureSvs", "TemperatureSvList", "TemperatureSvValues",
                    "TmpSet", "TmpSets", "TmpSetList", "TmpSetValues",
                    "TempSet", "TempSets", "TempSetList", "TempSetValues");
            }

            return ReadFirstSequenceProperty(_rf.Pv,
                "TmpPv", "TmpPvs", "TmpPvList", "TmpPvValues",
                "TempPv", "TempPvs", "TempPvList", "TempPvValues",
                "TemperaturePv", "TemperaturePvs", "TemperaturePvList", "TemperaturePvValues",
                "TmpCurrent", "TmpCurrents", "TmpCurrentList", "TmpCurrentValues",
                "TempCurrent", "TempCurrents", "TempCurrentList", "TempCurrentValues");
        }

        private void RefreshBaseOptionSnapshotSvids()
        {
            RefreshMappedSequence("BmsSv", true, ResolveBmsSvid, "U4");
            RefreshMappedSequence("BmsPv", false, ResolveBmsSvid, "U4");
            RefreshMappedSequence("RpmsPv", false, ResolveRpmsSvid, "U4");
            if (TataSecsGemPolicy.EnableRppmSvids)
                RefreshMappedSequence("RppmPv", false, ResolveRppmSvid, "U4");
            if (TataSecsGemPolicy.EnableRtpmDetailSvids)
            {
                RefreshMappedSequence("RtpmPv", false, ResolveRtpmSvid, "F4");
                RefreshMappedSequence("RtpmSensor", false, ResolveRtpmSvid, "F4");
            }

            object value;
            if (TryGetPropertyValue(_rf.Pv, "AirSv", out value))
                SetSvValue(Svid.AirSv, ToU4(value));
            if (TryGetPropertyValue(_rf.Pv, "AirPv", out value))
                SetSvValue(Svid.AirPv, ToU4(value));
            if (TryGetPropertyValue(_rf.Pv, "AirMode", out value))
                SetSvValue(Svid.N2AirMode, ToU1(value));

            RefreshSmemaSnapshotSvids();
        }

        private void RefreshSmemaSnapshotSvids()
        {
            try
            {
                SetSvValue(Svid.SmemaLoadEnable, _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(4) ? "1" : "0");
                SetSvValue(Svid.SmemaUnloadReady, _rf.DMemory[(int)DM.D6132_IO_16].IsBitOn(5) ? "1" : "0");
            }
            catch (Exception ex)
            {
                Debugs.Get.TATAData.Info(new { SmemaSnapshotSkipped = ex.Message });
            }
        }

        private void RefreshMappedSequence(string propertyName, bool isSv, Func<int, bool, Svid?> resolver, string format)
        {
            var values = ReadFirstSequenceProperty(_rf.Pv, propertyName, propertyName + "s", propertyName + "List", propertyName + "Values");
            for (int i = 0; i < values.Count; i++)
            {
                var svid = resolver(i, isSv);
                if (!svid.HasValue)
                    continue;

                SetSvValue(svid.Value, FormatBySecsType(values[i], format));
            }
        }

        private string FormatBySecsType(object value, string format)
        {
            var f = (format ?? string.Empty).Trim().ToUpperInvariant();
            if (f == "U1")
                return ToU1(value);
            if (f == "U4")
                return ToU4(value);
            if (f == "F4")
                return ToF4(value, "0.00");
            return ToA(value);
        }

        private Svid? ResolveBmsSvid(int id, bool isSv)
        {
            if (id == 0) return isSv ? Svid.BmsSv1 : Svid.BmsPv1;
            if (id == 1) return isSv ? Svid.BmsSv2 : Svid.BmsPv2;
            if (id == 2) return isSv ? Svid.BmsSv3 : Svid.BmsPv3;
            if (id >= 3 && id <= 12) return (Svid)((isSv ? 4010 : 4110) + (id - 3));
            return null;
        }

        private Svid? ResolveRpmsSvid(int id, bool isSv)
        {
            if (id == 0) return Svid.RpmsTopPv01;
            if (id == 10) return Svid.RpmsBotPv01;
            if (id == 20) return Svid.RpmsCoolPv1;
            if (id >= 1 && id <= 9) return (Svid)(4210 + (id - 1));
            if (id >= 11 && id <= 19) return (Svid)(4210 + (id - 11));
            if (id >= 21 && id <= 29) return (Svid)(4210 + (id - 21));
            return null;
        }

        private Svid? ResolveRppmSvid(int id, bool isSv)
        {
            if (!TataSecsGemPolicy.EnableRppmSvids)
                return null;

            if (id >= 0 && id < 16)
                return (Svid)(5000 + id);
            return null;
        }

        private Svid? ResolveRtpmSvid(int id, bool isSv)
        {
            if (!TataSecsGemPolicy.EnableRtpmDetailSvids)
                return null;

            if (id >= 0 && id < 20)
                return (Svid)(6000 + id);
            return null;
        }

        private bool TryGetPropertyValue(object source, string propertyName, out object value)
        {
            value = null;
            if (source == null || string.IsNullOrEmpty(propertyName))
                return false;

            var type = source.GetType();
            var prop = type.GetProperty(propertyName, BindingFlags.Instance | BindingFlags.Public);
            if (prop != null && prop.CanRead)
            {
                try
                {
                    value = prop.GetValue(source, null);
                    return value != null;
                }
                catch
                {
                    value = null;
                    return false;
                }
            }

            var field = type.GetField(propertyName, BindingFlags.Instance | BindingFlags.Public);
            if (field == null)
                return false;

            try
            {
                value = field.GetValue(source);
                return value != null;
            }
            catch
            {
                value = null;
                return false;
            }
        }

        private bool TryGetIndexedPropertyValue(object source, string propertyName, int index, out object value)
        {
            value = null;
            object raw;
            if (!TryGetPropertyValue(source, propertyName, out raw))
                return false;

            if (raw == null)
                return false;

            var text = raw as string;
            if (text != null)
            {
                if (index == 0)
                {
                    value = text;
                    return true;
                }
                return false;
            }

            var list = raw as IList;
            if (list != null)
            {
                if (index >= 0 && index < list.Count)
                {
                    value = list[index];
                    return true;
                }
                return false;
            }

            var enumerable = raw as IEnumerable;
            if (enumerable != null)
            {
                var i = 0;
                foreach (var item in enumerable)
                {
                    if (i == index)
                    {
                        value = item;
                        return true;
                    }
                    i++;
                }
                return false;
            }

            if (index == 0)
            {
                value = raw;
                return true;
            }

            return false;
        }

        private List<object> ReadSequenceProperty(object source, string propertyName)
        {
            var result = new List<object>();
            object raw;
            if (!TryGetPropertyValue(source, propertyName, out raw) || raw == null)
                return result;

            var text = raw as string;
            if (text != null)
            {
                result.Add(text);
                return result;
            }

            var enumerable = raw as IEnumerable;
            if (enumerable != null)
            {
                foreach (var item in enumerable)
                    result.Add(item);
                return result;
            }

            result.Add(raw);
            return result;
        }

        private List<object> ReadFirstSequenceProperty(object source, params string[] propertyNames)
        {
            if (propertyNames == null)
                return new List<object>();

            var checkedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < propertyNames.Length; i++)
            {
                var name = propertyNames[i];
                if (string.IsNullOrEmpty(name) || !checkedNames.Add(name))
                    continue;

                var values = ReadSequenceProperty(source, name);
                if (values.Count > 0)
                    return values;
            }

            return new List<object>();
        }

        private string GetAlcdForReport(bool alarmSet, int alid)
        {
            var category = GetAlarmCategoryByAlid(alid);
            var alcd = alarmSet ? (0x80 | category) : category;
            return alcd.ToString(CultureInfo.InvariantCulture);
        }

        private byte GetAlarmCategoryByAlid(int alid)
        {
            switch (alid)
            {
                case 9001:
                case 9016:
                    return 1;
                case 9011:
                case 9013:
                case 9020:
                case 9038:
                case 9040:
                    return 2;
                case 9027:
                case 9028:
                    return 3;
                case 9008:
                case 9009:
                case 9010:
                case 9019:
                    return 4;
                default:
                    return 6;
            }
        }

        private string TrimAscii(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }

        private string ToA(object value)
        {
            if (value == null)
                return string.Empty;
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        }

        private string ToA(object value, string numericFormat)
        {
            double number;
            if (TryToDouble(value, out number))
                return number.ToString(numericFormat, CultureInfo.InvariantCulture);
            return ToA(value);
        }

        private string ToU1(object value)
        {
            double number;
            if (!TryToDouble(value, out number))
                return "0";
            if (number < 0) number = 0;
            if (number > byte.MaxValue) number = byte.MaxValue;
            return Convert.ToByte(Math.Round(number, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture);
        }

        private string ToU4(object value)
        {
            double number;
            if (!TryToDouble(value, out number))
                return "0";
            if (number < 0) number = 0;
            if (number > uint.MaxValue) number = uint.MaxValue;
            return Convert.ToUInt32(Math.Round(number, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture);
        }

        private string ToF4(object value, string numericFormat)
        {
            double number;
            if (!TryToDouble(value, out number))
                return "0.0";
            return number.ToString(numericFormat, CultureInfo.InvariantCulture);
        }

        private bool TryToDouble(object value, out double number)
        {
            number = 0;
            if (value == null)
                return false;

            if (value is IConvertible)
            {
                try
                {
                    number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                    return true;
                }
                catch
                {
                    return double.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out number);
                }
            }

            return double.TryParse(value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out number);
        }
    }
}
