using DeokilDIA.Data;
using DeokilDIA.Lib;
using DeokilDIA.Model;
using DeokilDIA.View;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow
{
    public partial class Main
    {
        // 26.06.10 ssy 덕일 산업 MES 추가
        // - Scanner 스캔 결과는 PcbLoaded에서 실제 PCB 식별자와 결합한다.
        // - TR95032 검사결과등록은 공통 PCB 화면 객체가 이동을 마쳐 PcbUnloaded될 때 결합된 PCB 순서대로 1회 전송한다.
        // - O2 농도는 PLC D34 원시값과 소수점 옵션을 적용해 PPM으로 전송한다.
        // - TOP/BOT 실측 온도는 MMI 화면 GaugeHeatZone 배열 순서 그대로 분리하고 '|' 구분자로 전송한다.
        // - MMI 로그인은 TR00001 MES 회신 OK 후 완료하고, 결과 등록은 로그인 작업자 기준으로 전송한다.
        // - TR95001 설비조회 바코드구분(M/P/I)은 작업자 화면에 표시하고, PCB 바코드 보고 기준 확인용으로 유지한다.
        // - DIMES 조회 거절은 투입을 계속 차단하고 미결합 스캔을 해제해 재스캔할 수 있게 한다.
        private DeokilModel _deokil;
        private DeokilView _deokilView;
        private DeokilAlarmPopupManager _deokilAlarmPopupManager;

        private string _deokilMainBarcode = "";
        private readonly object _deokilBarcodeSync = new object();
        private readonly object _deokilInspectionDispatchSync = new object();
        private readonly SortedDictionary<long, DeokilQueuedBarcode> _deokilBarcodeQueue = new SortedDictionary<long, DeokilQueuedBarcode>();
        private readonly Dictionary<string, long> _deokilPcbBindings = new Dictionary<string, long>();
        private readonly HashSet<long> _deokilPendingBarcodeSearches = new HashSet<long>();
        private readonly Dictionary<long, DeokilInspectionResultJournalEntry> _deokilPendingInspectionResults =
            new Dictionary<long, DeokilInspectionResultJournalEntry>();
        private readonly HashSet<long> _deokilInspectionResultRetries = new HashSet<long>();
        private DeokilInspectionResultJournal _deokilInspectionResultJournal;
        private long _deokilBarcodeSequence;
        private long _deokilLatestScanPositionId;
        private long _deokilBarcodeGeneration;
        private bool _deokilBarcodeTrackingOutOfSync;
        private bool _deokilInputInterlockAlarm;
        private long _deokilLastIgnoredBoundRepeatPositionId;
        private bool _deokilDisposing;
        private bool _deokilMesManagerPrivilegeGranted;
        private int _deokilMesPreviousFormUserType;
        private int _deokilMesPreviousPrefUserType;
        private LOGIN_LV _deokilMesPreviousLoginLevel;
        private object _deokilPcbMotionViewGeneration;

        private void ApplyDeokilDIA()
        {
            if (PREF2.Get.IsDeokilDIA)
            {
                if (_deokil != null)
                {
                    // PLC 초기화 과정에서 D1206 전체가 0으로 초기화된다. 기존 모델을
                    // 재사용하는 경우에도 대기 중 조회를 무효화하고 fail-closed 상태를 복원한다.
                    BindDeokilPlcMessages();
                    ResetDeokilBarcodeInputGate("PLC Reinitialized");
                    ApplyDeokilSmemaBarcodeMode();
                    return;
                }
                InitializeDeokilDIA();
            }
            else
            {
                DisposeDeokilDIA();
            }
        }

        private void InitializeDeokilDIA()
        {
            if (_deokil != null) { return; }

            lock (_deokilBarcodeSync) { _deokilDisposing = false; }

            if (!PREF.Get().IsSetNavigatorMode)
            {
                PREF.Get().IsSetNavigatorMode = true;
            }

            if (PREF.Get().IsSetNavigatorMode)
            {
                WindowState = FormWindowState.Normal;
            }

            if (broadcastSocket != null)
            {
                broadcastSocket.NavigatorMode = PREF.Get().IsSetNavigatorMode;
            }

            uiMenu_MultiTasking.ForeColor = PREF.Get().IsSetNavigatorMode ? System.Drawing.Color.Green : System.Drawing.Color.Black;
            SetNavigatorMode();

            DeokilConfig deokilConfig = DeokilConfig.Load();
            _deokil = new DeokilModel(deokilConfig);
            _deokilAlarmPopupManager = new DeokilAlarmPopupManager(this);
            _deokil.AlarmOccurred += OnDeokilMesAlarmOccurred;
            _deokil.AlarmRemoved += OnDeokilAlarmRemoved;
            _deokil.MesDataReceived += OnDeokilMesDataReceived;
            _deokil.ScannerDataReceived += OnDeokilScannerDataReceived;
            _deokil.ScannerStartStateChanged += OnDeokilScannerStartStateChanged;
            _deokil.ScannerConnectStateChanged += OnDeokilScannerConnectStateChanged;
            _deokil.MesConnectStateChanged += OnDeokilMesConnectStateChanged;
            _deokil.Mes.LoginStateChanged += OnDeokilMesLoginStateChanged;
            _deokil.Scanner.UseBarcodeChanged += OnDeokilUseBarcodeChanged;
            _deokil.Mes.BarcodeSearchCompleted += OnDeokilBarcodeSearchCompleted;
            BindDeokilPlcMessages();
            _deokil.Mes.WorkOrderRecipeSelectionRequested += OnDeokilWorkOrderRecipeSelectionRequested;
            _deokil.Mes.InspectionResultDeliveryStatusChanged += OnDeokilInspectionResultDeliveryStatusChanged;
            GlobalLanguageChanged += OnDeokilGlobalLanguageChanged;
            _deokilPcbMotionViewGeneration = GetDeokilPrimaryPcbMotionView();
            EnsureDeokilTimerBasedPcbUnloadMode();
            LoadDeokilPendingInspectionResults();
            PcbLoaded += OnDeokilPcbLoaded;
            PcbUnloaded += OnDeokilPcbUnloaded;
            AlarmedChanged += OnDeokilEquipmentAlarmedChanged;
            PcbRemoveButtonClicked += OnDeokilPcbRemoved;

            ApplyDeokilSmemaBarcodeMode();

            _deokilView = new DeokilView(_deokil);
            _deokilView.StartPosition = FormStartPosition.Manual;
            var screen = Screen.PrimaryScreen.WorkingArea;
            var ww = Width;
            _deokilView.Width = screen.Width - ww;
            _deokilView.Height = screen.Height;
            int formWidth = _deokilView.Width;
            int offset = 1;
            int x = screen.Right - formWidth + offset;
            int y = screen.Top;
            _deokilView.Location = new System.Drawing.Point(x, y);
            _deokilView.Show();
            _deokilView.BringToFront();
            UpdateDeokilLoginAvailability();
        }

        private void UpdateDeokilLoginAvailability()
        {
            // 통신 장애 중에도 로컬 관리자가 로그인하여 장비 설정을 변경할 수 있어야 한다.
            // 작업자 MES 인증은 로그인 후 별도 경로에서 확인한다.
            RestoreDeokilLoginAvailability();
        }
        private void RestoreDeokilLoginAvailability()
        {
            if (IsDisposed) { return; }
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(RestoreDeokilLoginAvailability)); }
                catch (Exception) { }
                return;
            }
            if (uiMenu_LogIn != null) { uiMenu_LogIn.Enabled = true; }
            if (uiMainTop_Btn_Login != null) { uiMainTop_Btn_Login.Enabled = true; }
        }

        private void DeokilDIARemoveAlarm()
        {
            if (PREF2.Get.IsDeokilDIA)
            {
                if (_deokil?.IsAlarmState == true)
                {
                    _deokil.RemoveAlarm();
                }
            }
        }

        private void OnDeokilAlarmRemoved(object sender, EventArgs e)
        {
            bool wasInputInterlockAlarm;
            lock (_deokilBarcodeSync)
            {
                wasInputInterlockAlarm = _deokilInputInterlockAlarm;
                _deokilInputInterlockAlarm = false;
            }
            _deokil?.Scanner.ResetNoReadLatch();
            if (wasInputInterlockAlarm) { ResetDeokilBarcodeInputGate("Scanner Alarm Removed"); }
            DeokilNotice($"MES Alarm Removed.");
            ResetAlarm();
        }
        private void DeokilNotice(string message)
        {
            try
            {
                if (IsDisposed) { return; }
                if (InvokeRequired)
                {
                    BeginInvoke(new Action<string>(DeokilNotice), message);
                    return;
                }
                Notice(message);
            }
            catch (Exception) { }
        }
        private void OnDeokilScannerDataReceived(object sender, DeokilScannerResult result)
        {
            if (result == null) { return; }
            long generation;
            lock (_deokilBarcodeSync)
            {
                if (_deokil == null || !ReferenceEquals(sender, _deokil) ||
                    !_deokil.Scanner.IsCurrentResultGeneration(result.Generation))
                {
                    return;
                }
                generation = _deokilBarcodeGeneration;
            }
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => ProcessDeokilScannerDataReceived(sender, result.Value, generation))); }
                catch (Exception) { }
                return;
            }

            ProcessDeokilScannerDataReceived(sender, result.Value, generation);
        }

        private void ProcessDeokilScannerDataReceived(object sender, string mainBarcode, long generation)
        {
            if (IsDisposed || _deokil == null || !ReferenceEquals(sender, _deokil)) { return; }
            lock (_deokilBarcodeSync)
            {
                if (generation != _deokilBarcodeGeneration) { return; }
            }
            mainBarcode = (mainBarcode ?? "").Trim();
            if (mainBarcode == "") { return; }
            if (!_deokil.Scanner.UseBarcode) { return; }
            bool inputInterlockAlarm;
            lock (_deokilBarcodeSync) { inputInterlockAlarm = _deokilInputInterlockAlarm; }
            if (inputInterlockAlarm)
            {
                SetDeokilSmemaScanPending();
                _deokil.WriteLog($"Scanner result ignored while Deokil alarm is active: {mainBarcode}");
                return;
            }
            if (TryIgnoreRepeatedDeokilScannerResult(mainBarcode)) { return; }
            SetDeokilSmemaScanPending();
            if (!IsSingleLane())
            {
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                    "Deokil barcode tracking requires a single conveyor lane."));
                return;
            }

            if (mainBarcode == "NG")
            {
                DeokilNotice("Barcode Read NG");
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.BarcodeReadError, "Barcode Read NG"));
                return;
            }

            DeokilNotice($"Barcode Read: {mainBarcode}");
            long positionId = Interlocked.Increment(ref _deokilBarcodeSequence);
            if (mainBarcode.Length > 200)
            {
                DeokilNotice("Barcode exceeds 200 characters");
                bool queued;
                if (_deokil.Mes.UseMes)
                {
                    queued = EnqueueDeokilBarcode(mainBarcode, _deokil.Mes.EquipmentId, false,
                        "Barcode exceeds 200 characters", positionId, false, generation);
                }
                else { queued = EnqueueDeokilBarcode(mainBarcode, "", true, "", positionId, false, generation); }
                if (queued)
                {
                    ReleaseDeokilUnboundInputCycle(positionId, "Barcode exceeds 200 characters");
                    _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.BarcodeReadError,
                        "Barcode exceeds 200 characters"));
                }
                _deokilView?.UpdateUiBarcodeStatus(mainBarcode, queued ? "Rejected" : "Tracking Error", false);
                return;
            }

            _deokil.ClearBarcodeText();
            _deokil.UpdateBarcodeData(mainBarcode);

            _deokilMainBarcode = mainBarcode;

            if (!_deokil.Mes.UseMes)
            {
                bool queued = EnqueueDeokilBarcode(mainBarcode, "", true, "", positionId, false, generation);
                _deokilView?.UpdateUiBarcodeStatus(mainBarcode, queued ? "Queued" : "Tracking Error", queued);
                if (queued) { TrySetDeokilSmemaAuthorized(positionId); }
                return;
            }
            if (!_deokil.Mes.IsReady)
            {
                string message = _deokil.Mes.RequiresReconnect
                    ? "MES Reconnect Required"
                    : !_deokil.Mes.IsConnected
                        ? "MES Not Connected"
                        : !_deokil.Mes.IsLoggedIn
                            ? "MES Login Required"
                            : "Equipment Verification Required";
                DeokilNotice(message);
                _deokil.WriteLog(message);
                bool queued = EnqueueDeokilBarcode(mainBarcode, _deokil.Mes.EquipmentId, false,
                    message, positionId, false, generation);
                if (queued) { ReleaseDeokilUnboundInputCycle(positionId, message); }
                _deokilView?.UpdateUiBarcodeStatus(mainBarcode, queued ? "Rejected" : "Tracking Error", false);
                return;
            }

            long requestId = positionId;
            if (!EnqueueDeokilBarcode(mainBarcode, _deokil.Mes.EquipmentId, false,
                "MES Barcode Search Pending", requestId, true, generation))
            {
                _deokilView?.UpdateUiBarcodeStatus(mainBarcode, "Tracking Error", false);
                return;
            }
            DeokilNotice($"MES Barcode Search: {mainBarcode}");
            _deokil.Mes.SendBarcodeSearch(mainBarcode, requestId);
        }

        private bool TryIgnoreRepeatedDeokilScannerResult(string mainBarcode)
        {
            string message = "";
            bool ignored = false;
            bool keepGateClosed = false;
            lock (_deokilBarcodeSync)
            {
                long awaitingId = _deokilLatestScanPositionId;
                if (awaitingId > 0 &&
                    _deokilBarcodeQueue.TryGetValue(awaitingId, out DeokilQueuedBarcode awaiting) &&
                    !awaiting.IsBoundToPcb)
                {
                    if (string.Equals(mainBarcode, "NG", StringComparison.OrdinalIgnoreCase))
                    {
                        message = $"Repeated no-read ignored while awaiting PCB input: {awaiting.Barcode}";
                        ignored = true;
                    }
                    else if (string.Equals(awaiting.Barcode, mainBarcode, StringComparison.OrdinalIgnoreCase))
                    {
                        message = $"Repeated scanner result ignored for current PCB: {mainBarcode}";
                        ignored = true;
                    }
                }

                // Presentation/continuous 판독은 PCB가 입구 센서를 지난 직후에도 직전
                // 결과를 한 번 더 보낼 수 있다. 새 미결합 스캔이 없는 상태에서 가장
                // 최근에 bind된 PCB와 같은 값만 잔류 프레임으로 무시한다. 게이트는
                // pending 상태를 유지하므로 실제 중복 PCB가 와도 허가되지는 않는다.
                if (!ignored && awaitingId <= 0 &&
                    !string.Equals(mainBarcode, "NG", StringComparison.OrdinalIgnoreCase))
                {
                    DeokilQueuedBarcode latestBound = _deokilBarcodeQueue.Values
                        .Where(item => item != null && item.IsBoundToPcb)
                        .OrderByDescending(item => item.LoadedTime)
                        .ThenByDescending(item => item.PositionId)
                        .FirstOrDefault();
                    if (latestBound != null && string.Equals(latestBound.Barcode, mainBarcode,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        ignored = true;
                        keepGateClosed = true;
                        if (_deokilLastIgnoredBoundRepeatPositionId != latestBound.PositionId)
                        {
                            message = $"Stale scanner result ignored after PCB mapping: {mainBarcode}";
                            _deokilLastIgnoredBoundRepeatPositionId = latestBound.PositionId;
                        }
                    }
                }

                if (!ignored) { _deokilLastIgnoredBoundRepeatPositionId = 0; }
            }

            if (!ignored) { return false; }
            if (keepGateClosed) { SetDeokilSmemaScanPending(); }
            if (string.Equals(mainBarcode, "NG", StringComparison.OrdinalIgnoreCase))
            {
                // 현재 승인 PCB를 기다리는 동안의 일시적 no-read는 알람으로 만들지
                // 않으므로 모델 latch도 즉시 풀어 다음 PCB 판독을 막지 않게 한다.
                _deokil?.Scanner.ResetNoReadLatch();
            }
            if (message != "")
            {
                DeokilNotice(message);
                _deokil?.WriteLog(message);
            }
            return true;
        }

        private void OnDeokilWorkOrderRecipeSelectionRequested(object sender,
            DeokilMesWorkOrderRecipeSelectionRequest request)
        {
            if (request == null) { return; }
            request.Handled = true;
            bool recipeApplied = false;
            string appliedRecipePath = "";
            try
            {
                if (PV.Get.ReflowMode != REFLOW_MODE.MANUAL)
                {
                    request.FailureMessage = "Reflow must be in Manual mode before selecting a MES work-order recipe.";
                    return;
                }
                if (PV.Get.PcbExistsAll || IsPcbInReflow)
                {
                    request.FailureMessage = "A recipe cannot be changed while a PCB is in the Reflow.";
                    return;
                }

                // Use the same MODE_LOAD dialog and event gates as File > Open.
                // MES RecipeKey remains opaque in ManualLocalSelection mode.
                string expectedFileName = GetDeokilExpectedRecipeFileName(request);
                if (request.RecipeMatchMode != DeokilMesRecipeMatchMode.ManualLocalSelection &&
                    string.IsNullOrWhiteSpace(expectedFileName))
                {
                    request.FailureMessage = "MES RecipeKey is empty, so the configured recipe match cannot be verified.";
                    return;
                }

                var dialog = string.IsNullOrWhiteSpace(expectedFileName)
                    ? new TSM_Reflow.File.RecipeForm(this, TSM_Reflow.File.RecipeForm.MODE_LOAD)
                    : new TSM_Reflow.File.RecipeForm(this, TSM_Reflow.File.RecipeForm.MODE_LOAD, expectedFileName);
                uiPgmSettings = dialog;
                uiForm_recipeSettings_keyenceHandScanner = dialog;
                dialog.RcpChangedByUser += (s, filePath) =>
                {
                    recipeApplied = true;
                    appliedRecipePath = filePath ?? "";
                    SMS_RecipeChanged();
                };
                dialog.RcpChangedByUser += OnJobFileChangedByUser;
                dialog.RcpCreated += OnJobFileCreated;
                dialog.RcpDeleted += OnJobFileDeleted;
                dialog.RcpRevised += OnJobFileRevised;
                dialog.ShowDialog(this);

                if (!recipeApplied)
                {
                    request.FailureMessage = "TRN recipe was not selected and applied.";
                    return;
                }

                string selectedFileName = Path.GetFileName(string.IsNullOrWhiteSpace(appliedRecipePath)
                    ? PREF.Get().SetCurrentJobFileName ?? ""
                    : appliedRecipePath);
                if (!IsDeokilRecipeMatch(request, selectedFileName))
                {
                    request.FailureMessage = $"Selected recipe does not match MES RecipeKey: " +
                        $"RecipeKey={request.RecipeKey}, Selected={selectedFileName}.";
                    return;
                }

                request.IsSuccessful = true;
                request.SelectedRecipeFileName = selectedFileName;
                request.FailureMessage = "";
            }
            catch (Exception ex)
            {
                request.IsSuccessful = false;
                request.FailureMessage = "TRN recipe selection error: " + ex.Message;
            }
        }
        private static string GetDeokilExpectedRecipeFileName(DeokilMesWorkOrderRecipeSelectionRequest request)
        {
            if (request == null || request.RecipeMatchMode == DeokilMesRecipeMatchMode.ManualLocalSelection)
            {
                return "";
            }

            string fileName = Path.GetFileName((request.RecipeKey ?? "").Trim());
            if (request.RecipeMatchMode == DeokilMesRecipeMatchMode.ExactFileNameWithoutExtension &&
                !string.IsNullOrWhiteSpace(fileName) && string.IsNullOrWhiteSpace(Path.GetExtension(fileName)))
            {
                fileName += ".tsm";
            }
            return fileName;
        }
        private static bool IsDeokilRecipeMatch(DeokilMesWorkOrderRecipeSelectionRequest request,
            string selectedFileName)
        {
            if (request == null || request.RecipeMatchMode == DeokilMesRecipeMatchMode.ManualLocalSelection)
            {
                return !string.IsNullOrWhiteSpace(selectedFileName);
            }

            string expectedFileName = GetDeokilExpectedRecipeFileName(request);
            if (request.RecipeMatchMode == DeokilMesRecipeMatchMode.ExactFileNameWithoutExtension)
            {
                return string.Equals(Path.GetFileNameWithoutExtension(expectedFileName),
                    Path.GetFileNameWithoutExtension(selectedFileName), StringComparison.OrdinalIgnoreCase);
            }
            return string.Equals(expectedFileName, Path.GetFileName(selectedFileName),
                StringComparison.OrdinalIgnoreCase);
        }
        private void DeokilDIA_OnRecipeChanged(string filePath)
        {
            if (!PREF2.Get.IsDeokilDIA || _deokil == null) { return; }
            _deokil.Mes.InvalidateWorkOrderRecipeSelection(Path.GetFileName(filePath ?? ""));
        }

        private void OnDeokilBarcodeSearchCompleted(object sender, DeokilBarcodeSearchResult result)
        {
            if (result == null) { return; }
            List<DeokilBarcodeInfo> linkedBarcodes = (result.Barcodes ?? new List<DeokilBarcodeInfo>())
                .Where(item => item != null)
                .Select(item => new DeokilBarcodeInfo
                {
                    MainBarcode = item.MainBarcode ?? "",
                    ArraySequence = item.ArraySequence,
                    PcbBarcode = item.PcbBarcode ?? "",
                    XoutCodes = item.XoutCodes == null ? new List<string>() : new List<string>(item.XoutCodes)
                })
                .OrderBy(item => item.MainBarcode, StringComparer.Ordinal)
                .ThenBy(item => item.ArraySequence)
                .ThenBy(item => item.PcbBarcode, StringComparer.Ordinal)
                .ToList();
            bool isPending;
            bool wasQueued = false;
            lock (_deokilBarcodeSync)
            {
                if (_deokilDisposing) { return; }
                isPending = _deokilPendingBarcodeSearches.Remove(result.RequestId);
                if (isPending && _deokilBarcodeQueue.TryGetValue(result.RequestId, out DeokilQueuedBarcode queuedBarcode))
                {
                    queuedBarcode.EquipmentId = (result.EquipmentId ?? "").Trim();
                    queuedBarcode.BarcodeType = _deokil?.Mes.SelectedBarcodeType ?? "";
                    queuedBarcode.CanProceed = result.CanProceed;
                    queuedBarcode.RejectionReason = result.CanProceed ? "" : result.Message;
                    // Preserve a deep copy of the MES-linked rows with this physical queue item.
                    // TR95032 still uses queuedBarcode.Barcode: the one scanned representative.
                    queuedBarcode.LinkedBarcodes = linkedBarcodes;
                    wasQueued = true;
                }
            }
            if (!isPending) { return; }

            string linkedMap = FormatDeokilLinkedBarcodeMap(linkedBarcodes);
            int mainCount = linkedBarcodes.Select(item => item.MainBarcode)
                .Where(value => value != "").Distinct(StringComparer.Ordinal).Count();
            int arrayCount = linkedBarcodes.Select(item => item.ArraySequence).Distinct().Count();
            int pcbCount = linkedBarcodes.Select(item => item.PcbBarcode)
                .Where(value => value != "").Distinct(StringComparer.Ordinal).Count();
            _deokil?.WriteLog(string.Format(CultureInfo.InvariantCulture,
                "MES Linked Barcode Map: Representative={0}, Rows={1}, Main={2}, Array={3}, PCB={4}, Map=[{5}]",
                result.ScannedBarcode, linkedBarcodes.Count, mainCount, arrayCount, pcbCount, linkedMap));

            if (result.CanProceed && wasQueued)
            {
                TrySetDeokilSmemaAuthorized(result.RequestId);
                DeokilNotice($"Barcode Queued: {result.ScannedBarcode}");
                _deokilView?.UpdateUiBarcodeStatus(result.ScannedBarcode, "Queued", true);
            }
            else
            {
                if (wasQueued)
                {
                    ReleaseDeokilUnboundInputCycle(result.RequestId,
                        result.IsCancelled ? "MES barcode search cancelled" : "MES barcode rejected");
                    DeokilNotice($"Rejected barcode scan released for retry: {result.ScannedBarcode}");
                }
                DeokilNotice($"MES Barcode Rejected: {result.ScannedBarcode}, {result.Message}");
                _deokilView?.UpdateUiBarcodeStatus(result.ScannedBarcode,
                    result.IsCancelled ? "Cancelled" : "Rejected", false);
            }
        }
        private static string FormatDeokilLinkedBarcodeMap(IEnumerable<DeokilBarcodeInfo> barcodes)
        {
            return string.Join(",", barcodes.Select(item => string.Format(
                CultureInfo.InvariantCulture, "M={0}|A={1}|P={2}",
                item.MainBarcode, item.ArraySequence, item.PcbBarcode)));
        }

        private Dictionary<string, DeokilPvHistoryRow> _deokilPvHistoryRows;

        private void SaveDeokilPcbHistory(DeokilQueuedBarcode pcb, string phase)
        {
            if (!PREF2.Get.IsDeokilDIA || _deokil == null || pcb == null) { return; }
            lock (_deokilBarcodeSync)
            {
                try
                {
                    if (_deokilPvHistoryRows == null)
                    {
                        _deokilPvHistoryRows = new Dictionary<string, DeokilPvHistoryRow>();
                    }
                    bool captured = phase == "IN" ? pcb.HistoryInCaptured : pcb.HistoryOutCaptured;
                    if (!captured)
                    {
                        DateTime now = DateTime.Now;
                        string barcode = pcb.LinkedBarcodes != null && pcb.LinkedBarcodes.Count > 0
                            ? FormatDeokilLinkedBarcodeMap(pcb.LinkedBarcodes) : pcb.Barcode;
                        // 통신 로그와 같은 매핑을 기존 Barcode 열에 기록한다. 값은 실제 입출력 시점에 고정한다.
                        var row = new DeokilPvHistoryRow
                        {
                            Time = now,
                            Language = PREF.Get().Language,
                            Header = GetPvLogHeader(PREF.Get().Language, true),
                            Values = GetPvLogValues(now, false, barcode)
                        };
                        _deokilPvHistoryRows.Add(pcb.BoundPcbKey + ":" + phase, row);
                        if (phase == "IN") { pcb.HistoryInCaptured = true; }
                        else { pcb.HistoryOutCaptured = true; }
                    }
                    // 파일 장애가 있어도 MES/PLC 처리는 계속하며, 다음 입출력에 원래 시각과 값으로 재시도한다.
                    foreach (var pending in _deokilPvHistoryRows.ToArray())
                    {
                        var row = pending.Value;
                        if (SaveLog_PV(row.Language, row.Time, row.Values, true, row.Header))
                        {
                            _deokilPvHistoryRows.Remove(pending.Key);
                        }
                    }
                }
                catch (Exception ex) { ReportDeokilHistoryFailure(ex); }
            }
        }

        private void ReportDeokilHistoryFailure(Exception ex)
        {
            string message = "Deokil PCB history save failed: " + ex.Message;
            DeokilNotice(message);
            try { _deokil?.WriteLog(message); } catch (Exception) { }
        }

        private sealed class DeokilPvHistoryRow
        {
            public DateTime Time;
            public int Language;
            public string Header;
            public string Values;
        }

        // 공통 PV의 기존 열은 그대로 두고, 바코드가 없던 당일 파일에 표준 Barcode 열 하나만 보완한다.
        private bool EnsureDeokilPvLogHeader(string path, string header)
        {
            if (!System.IO.File.Exists(path) || new FileInfo(path).Length == 0) { return true; }

            string oldHeader;
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var reader = new StreamReader(fs, Encoding.UTF8))
            {
                oldHeader = reader.ReadLine();
                fs.Seek(-1, SeekOrigin.End);
                if (fs.ReadByte() != '\n') { throw new InvalidDataException("PV file has an incomplete final row."); }
            }
            if (oldHeader == header) { return false; }

            string[] columns = header.Split('\t');
            if (columns.Length <= 4 || (columns[4] != "Barcode" && columns[4] != "바코드") ||
                oldHeader != string.Join("\t", columns.Where((column, index) => index != 4)))
            {
                throw new InvalidDataException("PV file header differs from the current equipment configuration.");
            }

            byte[] original = System.IO.File.ReadAllBytes(path);
            var converted = new List<string> { header };
            using (var reader = new StreamReader(new MemoryStream(original), Encoding.UTF8))
            {
                if (reader.ReadLine() != oldHeader) { throw new IOException("PV file changed while reading."); }
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    var values = line.Split('\t').ToList();
                    if (values.Count != columns.Length - 1)
                    {
                        throw new InvalidDataException("PV file contains a row with a different column count.");
                    }
                    values.Insert(4, "");
                    converted.Add(string.Join("\t", values));
                }
            }

            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            string backup = path + ".before-barcode-" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".bak";
            try
            {
                using (var fs = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(fs, Encoding.UTF8))
                {
                    foreach (string line in converted) { writer.WriteLine(line); }
                    writer.Flush();
                    fs.Flush(true);
                }
                if (!System.IO.File.ReadAllLines(temporary, Encoding.UTF8).SequenceEqual(converted) ||
                    !System.IO.File.ReadAllBytes(path).SequenceEqual(original))
                {
                    throw new IOException("PV file verification failed before replacement.");
                }
                // 원본은 백업에 그대로 남긴다. 뷰어/수집기가 교체를 막으면 원래 파일을 건드리지 않고 재시도한다.
                System.IO.File.Replace(temporary, path, backup);
            }
            finally
            {
                if (System.IO.File.Exists(temporary)) { System.IO.File.Delete(temporary); }
            }
            return false;
        }

        private void OnDeokilPcbLoaded(object sender, PCBInfo pcb)
        {
            if (!PREF2.Get.IsDeokilDIA || _deokil == null || pcb == null) { return; }
            EnsureDeokilTimerBasedPcbUnloadMode();
            if (!_deokil.Scanner.UseBarcode) { return; }
            if (!IsSingleLane() || pcb.LaneNo != 1)
            {
                // 지원하지 않는 PCB IN도 이전 허가를 즉시 회수한다. 이 처리가 없으면
                // 직전 PCB의 D1206 허가나 늦은 TR95009 회신이 다음 PCB에 남을 수 있다.
                ResetDeokilBarcodeInputGate($"Unsupported PCB lane: {pcb.LaneNo}");
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                    $"PCB tracking is not supported for Lane={pcb.LaneNo}."));
                return;
            }

            // 다른 바코드/MES 옵션과 동일하게 PCB가 설비 안에 있는 동안의 알람을
            // PCB별 판정에 누적한다. 알람 상태에서 비정상 투입된 PCB도 OK로 보고하지 않는다.
            if (PV.Get.IsAlarmed) { pcb.Error = true; }

            string pcbKey = GetDeokilPcbKey(pcb);
            string pcbBarcode = (pcb.Barcode ?? "").Trim();
            DeokilQueuedBarcode boundBarcode = null;
            string discardedBarcode = "";

            lock (_deokilBarcodeSync)
            {
                if (_deokilDisposing) { return; }
                // 동일 물리 PCB의 중복 IN 통지는 다음 PCB의 조회/승인 상태를 소비하지 않는다.
                if (_deokilPcbBindings.TryGetValue(pcbKey, out long existingPosition) &&
                    _deokilBarcodeQueue.TryGetValue(existingPosition, out DeokilQueuedBarcode existingPcb) &&
                    existingPcb.BoundPcbKey == pcbKey)
                {
                    return;
                }
                // PCB IN 이벤트가 발생한 즉시 다음 PCB를 차단한다. 같은 lock에서 최신
                // 요청을 무효화하여 늦은 TR95009 회신이 다음 PCB를 다시 허가하지 못하게 한다.
                WriteDeokilSmemaState(true, false);
                long positionId = _deokilLatestScanPositionId;
                DeokilQueuedBarcode awaitingInput = null;
                bool pendingAtInput = positionId > 0 &&
                    _deokilPendingBarcodeSearches.Contains(positionId);
                bool matched = positionId > 0 &&
                    !pendingAtInput &&
                    !_deokilBarcodeTrackingOutOfSync &&
                    _deokilBarcodeQueue.TryGetValue(positionId, out awaitingInput) &&
                    !awaitingInput.IsBoundToPcb &&
                    awaitingInput.CanProceed &&
                    string.Equals(awaitingInput.Barcode, pcbBarcode, StringComparison.OrdinalIgnoreCase);

                _deokilLatestScanPositionId = 0;
                unchecked { _deokilBarcodeGeneration++; }

                if (matched)
                {
                    boundBarcode = awaitingInput;
                    BindDeokilBarcodeToPcb(boundBarcode, pcbKey, pcb);
                    CaptureDeokilInputSnapshot(boundBarcode);
                    _deokilPcbBindings[pcbKey] = positionId;
                    SetLatestBarcodeInfo(0, "");
                }
                else
                {
                    if (positionId > 0 && _deokilBarcodeQueue.TryGetValue(positionId, out DeokilQueuedBarcode unmatched) &&
                        !unmatched.IsBoundToPcb)
                    {
                        discardedBarcode = unmatched.Barcode;
                        _deokilBarcodeQueue.Remove(positionId);
                        _deokilPendingBarcodeSearches.Remove(positionId);
                    }
                    SetLatestBarcodeInfo(0, "");
                    _deokilBarcodeTrackingOutOfSync = true;

                    positionId = Interlocked.Increment(ref _deokilBarcodeSequence);
                    boundBarcode = new DeokilQueuedBarcode
                    {
                        PositionId = positionId,
                        Barcode = pcbBarcode,
                        EquipmentId = _deokil.Mes.EquipmentId,
                        BarcodeType = _deokil.Mes.SelectedBarcodeType,
                        CanProceed = false,
                        RejectionReason = "PCB loaded without matching barcode scan",
                        ReadTime = DateTime.Now
                    };
                    BindDeokilBarcodeToPcb(boundBarcode, pcbKey, pcb);
                    CaptureDeokilInputSnapshot(boundBarcode);
                    _deokilBarcodeQueue[positionId] = boundBarcode;
                    _deokilPcbBindings[pcbKey] = positionId;
                }
            }

            SaveDeokilPcbHistory(boundBarcode, "IN");

            if (discardedBarcode != "")
            {
                DeokilNotice($"Unmatched barcode scan discarded at PCB input: {discardedBarcode}");
            }

            if (boundBarcode.CanProceed)
            {
                DeokilNotice($"Barcode Bound To PCB: {boundBarcode.Barcode}, Lane={pcb.LaneNo}, InputCount={pcb.InputCount}");
            }
            else
            {
                DeokilNotice($"PCB Loaded Without Valid MES Barcode: Lane={pcb.LaneNo}, InputCount={pcb.InputCount}, Barcode={pcbBarcode}");
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                    $"PCB barcode tracking lost: Lane={pcb.LaneNo}, InputCount={pcb.InputCount}, Barcode={pcbBarcode}"));
            }
        }
        private void OnDeokilPcbLoadFailed(int laneNo, int inputCount, int countDelta)
        {
            if (!PREF2.Get.IsDeokilDIA || _deokil == null || !_deokil.Scanner.UseBarcode) { return; }
            if (laneNo < 1 || laneNo > PREF.Get().SetPWBMonitor) { return; }

            // 공통 PcbInOut는 카운트가 정확히 1 증가할 때만 PCB 이미지를 만든다.
            // PLC 카운트 점프(drop)가 발생해도 실제로 감지된 것은 PCB 한 장이므로,
            // 덕일 옵션에서 오류 PCB 이미지 한 장을 보완 생성한다. AddPcb가 발생시키는
            // 기존 PcbLoaded/PcbUnloaded 이벤트를 그대로 사용해야 승인 바코드 결합,
            // 타이머 이동, NG 결과 보고와 FIFO 정리가 정상 투입과 같은 경로를 탄다.
            int laneIndex = laneNo - 1;
            if (countDelta > 0 && IsSingleLane() && laneNo == 1 &&
                uiPcbMotionView != null && laneIndex < uiPcbMotionView.Length &&
                uiPcbMotionView[laneIndex] != null)
            {
                EnsureDeokilTimerBasedPcbUnloadMode();
                string barcode = _LatestBarcodeInfos != null && laneIndex < _LatestBarcodeInfos.Length
                    ? (_LatestBarcodeInfos[laneIndex] ?? "").Trim()
                    : "";
                bool hadApprovedBarcode;
                lock (_deokilBarcodeSync)
                {
                    long positionId = _deokilLatestScanPositionId;
                    DeokilQueuedBarcode awaitingInput = null;
                    if (positionId > 0 &&
                        _deokilBarcodeQueue.TryGetValue(positionId, out awaitingInput) &&
                        awaitingInput != null && !awaitingInput.IsBoundToPcb)
                    {
                        // Queue가 추적의 원본이다. 화면 재생성 등으로 공통 최신 슬롯이
                        // 비어도 이미 승인된 대표코드를 잃지 않는다.
                        barcode = (awaitingInput.Barcode ?? "").Trim();
                    }
                    hadApprovedBarcode = awaitingInput != null &&
                        !_deokilPendingBarcodeSearches.Contains(positionId) &&
                        !_deokilBarcodeTrackingOutOfSync && awaitingInput.CanProceed;
                }

                _LatestPCB = uiPcbMotionView[laneIndex].AddPcb(
                    laneNo, inputCount, true, barcode, null);
                if (_LatestPCB != null)
                {
                    bool trackedSuccessfully;
                    lock (_deokilBarcodeSync)
                    {
                        string pcbKey = GetDeokilPcbKey(_LatestPCB.PcbInfo);
                        trackedSuccessfully = _deokilPcbBindings.ContainsKey(pcbKey);
                        // 카운트 점프는 이미지 한 장으로 보수적으로 대표하지만 실제
                        // 누락 수량은 확정할 수 없다. 해당 오류 PCB가 끝단을 통과할
                        // 때까지 다음 스캔/투입 허가는 차단한다.
                        _deokilBarcodeTrackingOutOfSync = true;
                        WriteDeokilSmemaState(true, false);
                    }
                    if (trackedSuccessfully)
                    {
                        string trackedMessage = $"PCB input count jump tracked as one timed NG PCB: " +
                            $"Lane={laneNo}, InputCount={inputCount}, Delta={countDelta}, Barcode={barcode}";
                        DeokilNotice(trackedMessage);
                        _deokil.WriteLog(trackedMessage);
                        if (hadApprovedBarcode)
                        {
                            _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                                $"PCB drop detected: Lane={laneNo}, InputCount={inputCount}, " +
                                $"Delta={countDelta}. The tracked PCB will be reported as NG."));
                        }
                        return;
                    }
                    _deokil.WriteLog($"Timed NG PCB could not be bound; fail-closed fallback: " +
                        $"Lane={laneNo}, InputCount={inputCount}, Delta={countDelta}, Barcode={barcode}");
                }
            }

            string awaitingBarcode = "";
            lock (_deokilBarcodeSync)
            {
                if (_deokilDisposing) { return; }
                WriteDeokilSmemaState(true, false);
                long positionId = _deokilLatestScanPositionId;
                if (positionId > 0 && _deokilBarcodeQueue.TryGetValue(positionId, out DeokilQueuedBarcode awaitingInput) &&
                    !awaitingInput.IsBoundToPcb)
                {
                    awaitingBarcode = awaitingInput.Barcode;
                    _deokilBarcodeQueue.Remove(positionId);
                    _deokilPendingBarcodeSearches.Remove(positionId);
                }
                _deokilLatestScanPositionId = 0;
                unchecked { _deokilBarcodeGeneration++; }
                _deokilBarcodeTrackingOutOfSync = true;
                SetLatestBarcodeInfo(0, "");
            }

            string message = $"PCB input tracking failed: Lane={laneNo}, InputCount={inputCount}, Delta={countDelta}, Barcode={awaitingBarcode}";
            DeokilNotice(message);
            _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, message));
        }
        private void OnDeokilPcbInputCountReset(int laneNo, int inputCount, int countDelta)
        {
            if (!PREF2.Get.IsDeokilDIA || _deokil == null || !_deokil.Scanner.UseBarcode) { return; }
            if (laneNo < 1 || laneNo > PREF.Get().SetPWBMonitor) { return; }

            long awaitingPositionId;
            lock (_deokilBarcodeSync)
            {
                awaitingPositionId = _deokilLatestScanPositionId;
                if (awaitingPositionId <= 0 ||
                    !_deokilBarcodeQueue.TryGetValue(awaitingPositionId, out DeokilQueuedBarcode awaitingInput) ||
                    awaitingInput == null || awaitingInput.IsBoundToPcb)
                {
                    awaitingPositionId = 0;
                }
            }
            if (awaitingPositionId <= 0) { return; }

            // 카운터 감소/초기화는 실제 PCB 투입이 아니므로 오류 PCB나 영구
            // out-of-sync latch를 만들지 않는다. 대기 중 허가만 무효화하고 새
            // 스캔 사이클로 복귀한다.
            ReleaseDeokilUnboundInputCycle(awaitingPositionId,
                $"PCB input counter reset: Lane={laneNo}, InputCount={inputCount}, Delta={countDelta}");
            SetDeokilSmemaScanPending();
        }
        private void OnDeokilPcbUnloaded(object sender, PCBInfo pcb)
        {
            if (!PREF2.Get.IsDeokilDIA || _deokil == null) { return; }
            if (!_deokil.Scanner.UseBarcode) { return; }
            if (pcb == null || !IsSingleLane() || pcb.LaneNo != 1) { return; }

            string pcbKey = GetDeokilPcbKey(pcb);
            List<DeokilInspectionResultJournalEntry> completed =
                new List<DeokilInspectionResultJournalEntry>();
            List<string> discardedTrackingFailures = new List<string>();
            bool journalWriteFailed = false;
            bool matched = false;
            bool internalMismatch = false;
            bool trackingRecovered = false;
            lock (_deokilBarcodeSync)
            {
                if (_deokilDisposing) { return; }
                bool hasBinding = _deokilPcbBindings.TryGetValue(pcbKey, out long positionId);
                if (hasBinding &&
                    _deokilBarcodeQueue.TryGetValue(positionId, out DeokilQueuedBarcode queuedBarcode))
                {
                    // PCBMotionView는 PcbOut 시 PCBInfo 복사본을 전달한다. 운전 중 이미
                    // 누적된 오류를 복사본의 값으로 덮지 않고 OR 병합해 최종 NG를 보존한다.
                    if (!queuedBarcode.IsUnloaded)
                    {
                        bool accumulatedError = queuedBarcode.Pcb?.Error == true || pcb.Error;
                        queuedBarcode.Pcb = pcb;
                        queuedBarcode.Pcb.Error = accumulatedError;
                        // 전송 순서를 기다리는 동안 값과 판정이 바뀌지 않도록 실제 배출 때 고정한다.
                        queuedBarcode.UnloadedUtc = DateTime.UtcNow;
                        queuedBarcode.UnloadedResult = CreateDeokilReflowResult(queuedBarcode, !accumulatedError);
                        SaveDeokilPcbHistory(queuedBarcode, "OUT");
                        queuedBarcode.IsUnloaded = true;
                    }
                    matched = true;

                    // 공통 이동 타이머는 뒤 PCB부터 순회하므로 한 tick에 여러 PCB가
                    // 끝단을 통과하면 PcbUnloaded가 역순으로 올 수 있다. 선두부터 연속해
                    // unload가 확인된 구간만 잘라 PositionId(FIFO) 순서를 유지한다.
                    List<DeokilQueuedBarcode> tracked = _deokilBarcodeQueue.Values
                        .Where(item => item.IsBoundToPcb && item.LaneNo == 1)
                        .OrderBy(item => item.PositionId)
                        .ToList();
                    foreach (DeokilQueuedBarcode item in tracked)
                    {
                        if (!item.IsUnloaded) { break; }

                        // 투입 인터락을 우회해 유효한 스캔 없이 들어온 PCB는 대표
                        // 바코드가 없어 DIMES 결과등록 자체가 불가능하다. 투입 시점의
                        // 추적 오류는 이미 알렸으므로, 배출 시에는 감사 로그만 남기고
                        // 빈 바코드 저널/중복 팝업을 만들지 않는다.
                        if (item.CanProceed && !string.IsNullOrWhiteSpace(item.Barcode))
                        {
                            bool isOK = item.Pcb != null && !item.Pcb.Error;
                            DeokilInspectionResultJournalEntry delivery =
                                CreateDeokilInspectionResultJournalEntry(item, isOK);
                            if (!RegisterDeokilPendingInspectionResult(delivery))
                            {
                                journalWriteFailed = true;
                            }
                            completed.Add(delivery);
                        }
                        else
                        {
                            discardedTrackingFailures.Add($"Lane={item.LaneNo}, " +
                                $"InputCount={item.InputCount}, Barcode={item.Barcode}");
                        }
                        _deokilPcbBindings.Remove(item.BoundPcbKey);
                        _deokilBarcodeQueue.Remove(item.PositionId);
                        _deokilPendingBarcodeSearches.Remove(item.PositionId);
                    }

                    // 추적 오류 PCB가 실제로 끝단을 통과했고 남은 결합 PCB가 없으면
                    // 다음 PCB는 새 스캔부터 정상적으로 시작할 수 있다. 오류 latch를
                    // 영구 유지하면 타이머 배출 후에도 모든 스캔이 거절된다.
                    if (_deokilBarcodeTrackingOutOfSync &&
                        _deokilPcbBindings.Count == 0 &&
                        !_deokilBarcodeQueue.Values.Any(item => item != null && item.IsBoundToPcb))
                    {
                        _deokilBarcodeTrackingOutOfSync = false;
                        _deokilLastIgnoredBoundRepeatPositionId = 0;
                        trackingRecovered = true;
                    }
                }
                else
                {
                    internalMismatch = hasBinding || _deokilBarcodeQueue.Values.Any(item =>
                        item != null && string.Equals(item.BoundPcbKey, pcbKey, StringComparison.Ordinal));
                    if (internalMismatch)
                    {
                        _deokilBarcodeTrackingOutOfSync = true;
                        WriteDeokilSmemaState(true, false);
                    }
                }
            }

            if (!matched)
            {
                string message = $"Unmatched PCB unload ignored: Lane={pcb.LaneNo}, " +
                    $"InputCount={pcb.InputCount}, Barcode={pcb.Barcode}";
                _deokil?.WriteLog(message);
                if (internalMismatch)
                {
                    DeokilNotice(message);
                    _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                        message + "; internal PCB binding is inconsistent."));
                }
                return;
            }

            for (int i = 0; i < completed.Count; i++)
            {
                SendDeokilInspectionResult(completed[i]);
            }
            foreach (string discarded in discardedTrackingFailures)
            {
                string message = $"Unreportable PCB tracking failure cleared at unload: {discarded}";
                DeokilNotice(message);
                _deokil?.WriteLog(message);
            }
            if (trackingRecovered)
            {
                SetDeokilSmemaScanPending();
                const string message = "Barcode tracking recovered after the last invalid PCB was unloaded.";
                DeokilNotice(message);
                _deokil?.WriteLog(message);
            }
            if (journalWriteFailed)
            {
                string message = "TR95032 initial pending journal could not be written; " +
                    $"each result must persist Queued before TCP transmission: Captured={completed.Count}.";
                DeokilNotice(message);
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, message));
            }
        }
        private void OnDeokilEquipmentAlarmedChanged(object sender, bool alarmed)
        {
            if (!PREF2.Get.IsDeokilDIA || !alarmed) { return; }

            int affectedCount = 0;
            lock (_deokilBarcodeSync)
            {
                foreach (DeokilQueuedBarcode item in _deokilBarcodeQueue.Values
                    .Where(item => item != null && item.IsBoundToPcb && !item.IsUnloaded && item.Pcb != null))
                {
                    if (!item.Pcb.Error)
                    {
                        item.Pcb.Error = true;
                        affectedCount++;
                    }
                }
            }

            if (affectedCount > 0)
            {
                DeokilNotice($"Equipment alarm recorded for in-flight PCB result: Count={affectedCount}");
            }
        }
        private void SendDeokilInspectionResult(DeokilInspectionResultJournalEntry delivery)
        {
            lock (_deokilInspectionDispatchSync)
            {
                if (_deokil == null || _deokilDisposing) { return; }
                // 재접속 직후 새 PCB가 동시에 배출돼도 오래된 확정 미전송 건을 먼저
                // 모델 송신 큐에 넣어 RequestId(물리 투입 순서)를 보존한다.
                long requestId = delivery?.RequestId ?? long.MaxValue;
                RetryDeokilDefinitelyUnsentInspectionResultsCore(requestId > 0 ? requestId : long.MaxValue);
                SendDeokilInspectionResultCore(delivery);
            }
        }
        private void SendDeokilInspectionResultCore(DeokilInspectionResultJournalEntry delivery)
        {
            DeokilReflowResult result = delivery?.Result;
            string barcode = result?.MainBarcode ?? "";
            if (delivery == null || delivery.RequestId <= 0 || barcode == "")
            {
                string message = $"TR95032 not sent: PCB tracking mismatch, Lane={delivery?.LaneNo ?? 0}, InputCount={delivery?.InputCount ?? 0}";
                SetDeokilInspectionResultStatus(delivery, DeokilMesInspectionDeliveryStatus.NotSent,
                    message, null, true);
                return;
            }

            _deokilMainBarcode = barcode;
            _deokil.UpdateBarcodeData(barcode);

            DeokilNotice($"Barcode Dequeued By PCB Unload: {barcode}, Lane={delivery.LaneNo}, InputCount={delivery.InputCount}, Equipment={result.EquipmentId}, Approved={delivery.CanProceed}, Type={delivery.BarcodeType}, ReadTime={delivery.BarcodeReadTime:HH:mm:ss}");
            if (!_deokil.Mes.UseMes)
            {
                SetDeokilInspectionResultStatus(delivery, DeokilMesInspectionDeliveryStatus.NotSent,
                    $"TR95032 not sent: Barcode={barcode}, MES is disabled.", null, true);
                return;
            }

            if (!delivery.EmployeeIdentityVerified)
            {
                string identityWarning = $"TR95032 not sent because the DIMES employee identity is unverified: " +
                    $"RequestId={delivery.RequestId}, EmployeeId={result.EmployeeId}. " +
                    "A credential-echo login may test the session, but cannot register a production result.";
                DeokilNotice(identityWarning);
                _deokil?.WriteLog(identityWarning);
                SetDeokilInspectionResultStatus(delivery,
                    DeokilMesInspectionDeliveryStatus.BlockedUnverifiedEmployee,
                    identityWarning, null, true);
                return;
            }

            if (!TryPersistDeokilInspectionResultQueued(delivery, out string journalFailure))
            {
                string message = $"TR95032 not sent because the pre-send journal could not be persisted: " +
                    $"RequestId={delivery.RequestId}, Barcode={barcode}, {journalFailure}";
                DeokilNotice(message);
                _deokil?.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, message));
                return;
            }

            DeokilNotice($"MES Inspection Send: {barcode}");
            if (!_deokil.TrySendMes(result, delivery.RequestId, out string failureMessage))
            {
                SetDeokilInspectionResultStatus(delivery, DeokilMesInspectionDeliveryStatus.NotSent,
                    $"TR95032 not sent: Barcode={barcode}, {failureMessage}", null, true);
            }
        }
        private object GetDeokilPrimaryPcbMotionView()
        {
            return uiPcbMotionView != null && uiPcbMotionView.Length > 0
                ? uiPcbMotionView[0]
                : null;
        }
        private void EnsureDeokilTimerBasedPcbUnloadMode()
        {
            if (!PREF2.Get.IsDeokilDIA || !PREF.Get().Options_UseAutoRemovePcbIcon) { return; }

            // 덕일 결과는 공통 PCB 이동 타이머의 PcbUnloaded를 기준으로 확정한다.
            // D33에서도 이미지를 제거하면 타이머가 먼저 제거한 직후 다음 PCB가 조기
            // 제거될 수 있으므로, 덕일 옵션에서는 두 번째 제거 경로를 사용하지 않는다.
            PREF.Get().Options_UseAutoRemovePcbIcon = false;
            try
            {
                PREF.Set();
            }
            catch (Exception ex)
            {
                // 메모리 설정은 이미 적용됐으므로 저장 실패가 PCB 추적을 중단시키지
                // 않게 한다. 재시작 후 값이 다시 true이면 초기화에서 다시 적용한다.
                DeokilNotice($"Deokil timer-based PCB unload setting save failed: {ex.Message}");
            }
            string message = "Deokil PCB result tracking uses timer-based PCB unload; " +
                "PLC output-count PCB icon removal was disabled.";
            DeokilNotice(message);
            try { _deokil?.WriteLog(message); }
            catch (Exception ex)
            {
                // 진단 로그 I/O 실패는 핵심 PCB 바인딩/배출 추적과 분리한다.
                DeokilNotice($"Deokil timer-based PCB unload log write failed: {ex.Message}");
            }
        }
        private void OnDeokilGlobalLanguageChanged(object sender, CultureInfo cultureInfo)
        {
            if (!PREF2.Get.IsDeokilDIA || _deokil == null) { return; }

            EnsureDeokilTimerBasedPcbUnloadMode();
            object currentView = GetDeokilPrimaryPcbMotionView();
            bool viewRecreated;
            bool hasActiveInputCycle;
            bool hasBoundPcb;
            lock (_deokilBarcodeSync)
            {
                viewRecreated = !ReferenceEquals(_deokilPcbMotionViewGeneration, currentView);
                _deokilPcbMotionViewGeneration = currentView;
                hasBoundPcb = _deokilBarcodeQueue.Values.Any(item => item != null && item.IsBoundToPcb) ||
                    _deokilPcbBindings.Count > 0;
                hasActiveInputCycle = viewRecreated &&
                    (_deokilBarcodeTrackingOutOfSync ||
                     _deokilPendingBarcodeSearches.Count > 0 ||
                     _deokilLatestScanPositionId > 0 ||
                     _deokilBarcodeQueue.Count > 0 ||
                     _deokilPcbBindings.Count > 0 ||
                     (_LatestBarcodeInfos != null && _LatestBarcodeInfos.Length > 0 &&
                      !string.IsNullOrWhiteSpace(_LatestBarcodeInfos[0])));
            }
            if (!hasActiveInputCycle) { return; }

            // 시스템 설정 재적용은 PCBMotionView와 공통 최신 바코드 슬롯을 다시 만든다.
            // 조회/승인 중인 입력 사이클을 유지하면 새 화면의 빈 PCB에 이전 승인이
            // 결합될 수 있고, 사라진 화면 PCB 매핑은 결과 FIFO를 영구 대기시킨다.
            // 재생성 전 세대의 모든 입력 상태를 폐기하고 반드시 재스캔하도록 fail-close한다.
            ClearDeokilBarcodeQueue("PCB View Reinitialized");
            SetDeokilSmemaScanPending();
            string message = hasBoundPcb
                ? "PCB tracking was cleared because the PCB view was reinitialized " +
                  "while a tracked PCB was still in process."
                : "Barcode input approval was invalidated because the PCB view was reinitialized " +
                  "before PCB input. Scan the PCB again.";
            DeokilNotice(message);
            _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, message));
        }
        private void OnDeokilPcbRemoved(object sender, params object[] args)
        {
            if (!PREF2.Get.IsDeokilDIA) { return; }

            // 26.06.25 ssy 덕일 산업 PCB 제거 처리
            // 수동 PCB 제거는 PcbUnloaded를 발생시키지 않으므로 다음 PCB에 잘못
            // 매칭되지 않게 화면 PCB와 결합된 전체 추적 상태를 함께 초기화한다.
            ClearDeokilBarcodeQueue("PCB Removed");
            SetDeokilSmemaScanPending();
        }
        private void OnDeokilUseBarcodeChanged(object sender, EventArgs e)
        {
            if (IsDisposed || _deokil == null) { return; }
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(() => OnDeokilUseBarcodeChanged(sender, e))); }
                catch (Exception) { }
                return;
            }

            ClearDeokilBarcodeQueue("Use Barcode Changed");
            ApplyDeokilSmemaBarcodeMode();
            UpdateDeokilLoginAvailability();
        }

        private void OnDeokilScannerConnectStateChanged(object sender, EventArgs e)
        {
            UpdateDeokilLoginAvailability();
            if (_deokil?.Scanner.UseBarcode != true) { return; }
            if (_deokil.Scanner.ScannerProfile == DeokilScannerProfile.KeyenceExternalInput &&
                _deokil.Scanner.IsConnectionPerRead)
            {
                if (_deokil.Scanner.IsConnected)
                {
                    _deokil.WriteLog("Keyence per-read connection opened.");
                    return;
                }
                if (_deokil.Scanner.WasLastPerReadSessionComplete)
                {
                    _deokil.WriteLog("Keyence per-read connection closed after a complete result.");
                    return;
                }
            }
            ResetDeokilBarcodeInputGate(_deokil.Scanner.IsConnected
                ? "Scanner Reconnected"
                : "Scanner Disconnected");
        }

        private void OnDeokilScannerStartStateChanged(object sender, EventArgs e)
        {
            UpdateDeokilLoginAvailability();
            if (_deokil?.Scanner.UseBarcode != true) { return; }
            ResetDeokilBarcodeInputGate(_deokil.Scanner.IsStarted
                ? "Scanner Started"
                : "Scanner Stopped");
        }

        private void OnDeokilMesConnectStateChanged(object sender, EventArgs e)
        {
            UpdateDeokilLoginAvailability();
            if (_deokil?.Mes.UseMes != true) { return; }
            if (_deokil.Scanner.UseBarcode)
            {
                ResetDeokilBarcodeInputGate(_deokil.Mes.IsConnected
                    ? "MES Reconnected"
                    : "MES Disconnected");
            }
            if (_deokil.Mes.IsConnected) { RetryDeokilDefinitelyUnsentInspectionResults(); }
        }

        private void OnDeokilMesLoginStateChanged(object sender, DeokilMesLoginInfo loginInfo)
        {
            if (!ReferenceEquals(sender, _deokil?.Mes)) { return; }
            if (loginInfo?.IsLoggedIn != true) { RevokeDeokilMesManagerPrivilege(); }
            UpdateDeokilLoginAvailability();
        }

        private PLCSerialPort _deokilMessagePort;

        private void BindDeokilPlcMessages()
        {
            if (ReferenceEquals(_deokilMessagePort, _plcPort)) { return; }
            if (_deokilMessagePort != null) { _deokilMessagePort.MessageReceived -= OnDeokilPlcMessageReceived; }
            _deokilMessagePort = _plcPort;
            if (_deokilMessagePort != null) { _deokilMessagePort.MessageReceived += OnDeokilPlcMessageReceived; }
        }

        private void OnDeokilPlcMessageReceived(int address, string message)
        {
            if (IsDisposed || _deokil == null)
            {
                if (_deokilMessagePort != null) { _deokilMessagePort.MessageReceived -= OnDeokilPlcMessageReceived; }
                _deokilMessagePort = null;
                return;
            }
            if (string.IsNullOrEmpty(message) || !message.IsHex()) { return; }
            if (address == (int)DM.D5548_SV_BRCD_RESET_1 && message == "0001" && UsesDeokilPlcBarcode)
            {
                lock (_deokilBarcodeSync)
                {
                    if (!_deokilDisposing && _deokilPlcApprovalQueued > 0 &&
                        _deokilPlcApprovalQueued == _deokilLatestScanPositionId)
                    {
                        _deokilPlcBarcodeAcknowledged = true;
                        _deokilPlcApprovalQueued = 0;
                    }
                }
            }
            if (address == (int)DM.D5520_16CH_PV_BRCD_DATA1 && UsesDeokilPlcBarcode)
            {
                HandleDeokilPlcBarcode(CvtHexToBarcode_Max32(message));
            }
        }

        internal bool UsesDeokilPlcBarcode => PREF2.Get.IsDeokilDIA &&
            _deokil?.Scanner.UseBarcode == true && _deokil.Scanner.UsesPlcBarcode;
        private bool _deokilPlcBarcodeOwnsMode;
        private string _deokilPlcBarcodeValue = "";
        private long _deokilPlcApprovalPending;
        private long _deokilPlcApprovalQueued;
        private bool _deokilPlcBarcodeAcknowledged;

        // D5520는 실제 PLC 수신값만 읽는다. 판독/비교 결과를 PC에서 만들어 쓰지 않는다.
        private void HandleDeokilPlcBarcode(string barcode)
        {
            if (IsDisposed || _deokilDisposing || !UsesDeokilPlcBarcode) { return; }
            if (InvokeRequired)
            {
                Invoke(new Action<string>(HandleDeokilPlcBarcode), barcode);
                return;
            }
            lock (_deokilBarcodeSync)
            {
                if (!_deokil.Scanner.IsStarted) { return; }
                barcode = (barcode ?? "").Trim();
                bool changed = !string.Equals(_deokilPlcBarcodeValue, barcode, StringComparison.Ordinal);
                if (changed)
                {
                    // 승인 응답 전에 PLC 데이터가 사라지거나 바뀌면 이전 MES 조회를 폐기한다.
                    // 승인 직후 PLC의 정상 데이터 삭제는 투입을 기다리는 PCB 매핑을 유지한다.
                    if (_deokilPlcBarcodeValue != "" && !_deokilPlcBarcodeAcknowledged)
                    {
                        ResetDeokilBarcodeInputGate("PLC barcode changed before approval");
                    }
                    _deokilPlcBarcodeValue = barcode;
                    if (barcode != "")
                    {
                        ProcessDeokilScannerDataReceived(_deokil, barcode, _deokilBarcodeGeneration);
                    }
                    return;
                }
                // MES 회신 시점의 캐시로 승인하지 않고 다음 실제 PLC 수신에서 동일 기판을 확인한다.
                if (barcode != "" && _deokilPlcApprovalPending > 0 &&
                    _deokilPlcApprovalPending == _deokilLatestScanPositionId &&
                    !_deokilInputInterlockAlarm && !_deokilBarcodeTrackingOutOfSync &&
                    !_deokilPendingBarcodeSearches.Contains(_deokilPlcApprovalPending) &&
                    _deokilBarcodeQueue.TryGetValue(_deokilPlcApprovalPending, out DeokilQueuedBarcode item) &&
                    !item.IsBoundToPcb && item.CanProceed &&
                    string.Equals(item.Barcode, barcode, StringComparison.Ordinal))
                {
                    _deokilPlcApprovalQueued = _deokilPlcApprovalPending;
                    _plcPort?.WriteDeokilPlcBarcodeResult(1);
                    _deokilPlcApprovalPending = 0;
                    // 승인 완료는 송신 대기열 등록이 아닌 PLC 쓰기 응답으로 확인한다.
                }
            }
        }

        private void ApplyDeokilSmemaBarcodeMode()
        {
            if (UsesDeokilPlcBarcode) { _deokilPlcBarcodeOwnsMode = false; }
            if (_deokil?.Scanner.UseBarcode == true)
            {
                SetDeokilSmemaScanPending();
            }
            else
            {
                lock (_deokilBarcodeSync)
                {
                    WriteDeokilSmemaState(false, false);
                }
            }
        }

        // 덕일 옵션 전용 D1206 Lane 1 상태 전이.
        // 공통 PLCSerialPort의 다른 고객 동작을 변경하지 않고, Block(.04)과
        // Click/허가(.12)를 한 워드로 갱신해 중간 허가 상태를 만들지 않는다.
        private void WriteDeokilSmemaState(bool block, bool authorized)
        {
            if (_plcPort == null) { return; }
            if (UsesDeokilPlcBarcode)
            {
                if (!_deokilPlcBarcodeOwnsMode)
                {
                    _plcPort.WriteDeokilPlcBarcodeResult(0);
                    _plcPort.WriteD5549_SetBarcodeMode(BARCODE_MODE.MES);
                    _deokilPlcBarcodeOwnsMode = true;
                }
                _deokilPlcApprovalPending = authorized ? _deokilLatestScanPositionId : 0;
                if (!authorized)
                {
                    _deokilPlcApprovalQueued = 0;
                    // 대기 응답이다. 이미 자기유지된 W51.06의 강제 해제로 해석하지 않는다.
                    _plcPort.WriteDeokilPlcBarcodeResult(0);
                    _deokilPlcBarcodeAcknowledged = false;
                }
                return;
            }
            if (_deokilPlcBarcodeOwnsMode)
            {
                _plcPort.WriteDeokilPlcBarcodeResult(0);
                _plcPort.WriteD5549_SetBarcodeMode(BARCODE_MODE.NONE);
                _deokilPlcBarcodeOwnsMode = false;
                _deokilPlcApprovalPending = 0;
                _deokilPlcApprovalQueued = 0;
                _deokilPlcBarcodeValue = "";
                _deokilPlcBarcodeAcknowledged = false;
            }
            var value = PV.Get.D1206;
            value = value.SetBit(block, 4);
            value = value.SetBit(authorized, 12);
            PV.Get.D1206 = value;
            _plcPort.Write(DM.D1206_BarcodeSystemSwitch, value);
        }

        private void SetDeokilSmemaScanPending()
        {
            if (_deokil?.Scanner.UseBarcode != true) { return; }
            lock (_deokilBarcodeSync)
            {
                if (_deokilDisposing) { return; }
                WriteDeokilSmemaState(true, false);
            }
        }

        private bool TrySetDeokilSmemaAuthorized(long positionId)
        {
            if (_deokil?.Scanner.UseBarcode != true || positionId <= 0) { return false; }
            lock (_deokilBarcodeSync)
            {
                if (_deokilDisposing ||
                    _deokilInputInterlockAlarm ||
                    _deokilBarcodeTrackingOutOfSync ||
                    _deokilLatestScanPositionId != positionId ||
                    _deokilPendingBarcodeSearches.Contains(positionId) ||
                    !_deokilBarcodeQueue.TryGetValue(positionId, out DeokilQueuedBarcode queued) ||
                    queued.IsBoundToPcb || !queued.CanProceed)
                {
                    return false;
                }
                // 다른 바코드 투입제어 옵션과 동일하게 차단은 유지하고,
                // 허가 토글만 세워 PLC가 승인된 PCB 한 장만 투입하게 한다.
                WriteDeokilSmemaState(true, true);
                return true;
            }
        }

        private void ResetDeokilBarcodeInputGate(string reason)
        {
            int removedCount = 0;
            lock (_deokilBarcodeSync)
            {
                _deokil?.Scanner.ResetPendingResult();
                _deokilPlcBarcodeValue = "";
                _deokilPlcApprovalPending = 0;
                _deokilPlcApprovalQueued = 0;
                long[] unboundIds = _deokilBarcodeQueue.Values
                    .Where(item => item != null && !item.IsBoundToPcb)
                    .Select(item => item.PositionId)
                    .ToArray();
                foreach (long id in unboundIds)
                {
                    if (_deokilBarcodeQueue.Remove(id)) { removedCount++; }
                    _deokilPendingBarcodeSearches.Remove(id);
                }
                _deokilLatestScanPositionId = 0;
                unchecked { _deokilBarcodeGeneration++; }
                SetLatestBarcodeInfo(0, "");
                if (!_deokilDisposing && _deokil?.Scanner.UseBarcode == true)
                {
                    WriteDeokilSmemaState(true, false);
                }
            }
            if (removedCount > 0)
            {
                string message = $"Awaiting barcode approval invalidated: {reason}, Count={removedCount}";
                DeokilNotice(message);
                _deokil?.WriteLog(message);
            }
        }
        private bool EnqueueDeokilBarcode(string barcode, string equipmentId, bool canProceed = true,
            string rejectionReason = "", long positionId = 0, bool isPendingSearch = false,
            long expectedGeneration = -1)
        {
            if (string.IsNullOrWhiteSpace(barcode)) { return false; }
            if (positionId <= 0) { positionId = Interlocked.Increment(ref _deokilBarcodeSequence); }

            string trackingError = "";
            lock (_deokilBarcodeSync)
            {
                if (_deokilDisposing) { return false; }
                if (expectedGeneration >= 0 && expectedGeneration != _deokilBarcodeGeneration)
                {
                    trackingError = "Barcode scan was superseded by a PCB input or connection reset.";
                }
                else if (_deokilBarcodeTrackingOutOfSync)
                {
                    trackingError = "Barcode tracking is out of sync. Remove the tracked PCB before scanning again.";
                }
                else
                {
                    bool duplicateActiveBarcode = _deokilBarcodeQueue.Values.Any(item => item.IsBoundToPcb &&
                        string.Equals(item.Barcode, barcode.Trim(), StringComparison.OrdinalIgnoreCase));

                    long awaitingId = _deokilLatestScanPositionId;
                    if (duplicateActiveBarcode)
                    {
                        if (awaitingId > 0 && _deokilBarcodeQueue.TryGetValue(awaitingId, out DeokilQueuedBarcode duplicateAwaitingBarcode) &&
                            !duplicateAwaitingBarcode.IsBoundToPcb)
                        {
                            _deokilBarcodeQueue.Remove(awaitingId);
                            _deokilPendingBarcodeSearches.Remove(awaitingId);
                        }
                        _deokilLatestScanPositionId = 0;
                        SetLatestBarcodeInfo(0, "");
                        _deokilBarcodeTrackingOutOfSync = true;
                        trackingError = $"Duplicate active barcode scan: {barcode.Trim()}";
                    }
                    else if (awaitingId > 0 &&
                        _deokilBarcodeQueue.TryGetValue(awaitingId, out DeokilQueuedBarcode awaitingBarcode) &&
                        !awaitingBarcode.IsBoundToPcb)
                    {
                        _deokilBarcodeQueue.Remove(awaitingId);
                        _deokilPendingBarcodeSearches.Remove(awaitingId);
                        _deokilLatestScanPositionId = 0;
                        SetLatestBarcodeInfo(0, "");
                        _deokilBarcodeTrackingOutOfSync = true;
                        trackingError = $"Multiple barcode scans before PCB input: {awaitingBarcode.Barcode} -> {barcode.Trim()}";
                    }
                    else
                    {
                        _deokilBarcodeQueue[positionId] = new DeokilQueuedBarcode
                        {
                            PositionId = positionId,
                            Barcode = barcode.Trim(),
                            EquipmentId = (equipmentId ?? "").Trim(),
                            BarcodeType = _deokil?.Mes.SelectedBarcodeType ?? "",
                            CanProceed = canProceed,
                            RejectionReason = canProceed ? "" : (rejectionReason ?? ""),
                            ReadTime = DateTime.Now
                        };
                        if (isPendingSearch) { _deokilPendingBarcodeSearches.Add(positionId); }
                        _deokilLatestScanPositionId = positionId;
                        SetLatestBarcodeInfo(0, barcode.Trim());
                    }
                }
            }

            if (trackingError != "")
            {
                DeokilNotice(trackingError);
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, trackingError));
                return false;
            }

            DeokilNotice(isPendingSearch
                ? $"Barcode Awaiting MES Search: {barcode}"
                : canProceed
                ? $"Barcode Queued: {barcode}"
                : $"Rejected Barcode Position Queued: {barcode}");
            return true;
        }

        private bool ReleaseDeokilUnboundInputCycle(long positionId, string reason)
        {
            string barcode = "";
            lock (_deokilBarcodeSync)
            {
                if (positionId <= 0 ||
                    !_deokilBarcodeQueue.TryGetValue(positionId, out DeokilQueuedBarcode queued) ||
                    queued == null || queued.IsBoundToPcb)
                {
                    return false;
                }

                barcode = queued.Barcode;
                _deokilBarcodeQueue.Remove(positionId);
                _deokilPendingBarcodeSearches.Remove(positionId);
                if (_deokilLatestScanPositionId == positionId)
                {
                    _deokilLatestScanPositionId = 0;
                    SetLatestBarcodeInfo(0, "");
                }
                unchecked { _deokilBarcodeGeneration++; }
                if (!_deokilDisposing && _deokil?.Scanner.UseBarcode == true)
                {
                    WriteDeokilSmemaState(true, false);
                    if (UsesDeokilPlcBarcode) { _plcPort?.WriteDeokilPlcBarcodeResult(2); }
                }
            }

            string message = $"Barcode input cycle released: {reason}, Barcode={barcode}";
            DeokilNotice(message);
            _deokil?.WriteLog(message);
            return true;
        }
        private void ClearDeokilBarcodeQueue(string reason)
        {
            int count;
            string pendingPcbs;
            bool wasOutOfSync;
            lock (_deokilBarcodeSync)
            {
                _deokil?.Scanner.ResetPendingResult();
                count = _deokilBarcodeQueue.Count;
                pendingPcbs = string.Join(",", _deokilBarcodeQueue.Values
                    .Where(item => item.IsBoundToPcb)
                    .OrderBy(item => item.LoadedTime)
                    .Select(item => $"{item.Barcode}@L{item.LaneNo}/IN{item.InputCount}"));
                wasOutOfSync = _deokilBarcodeTrackingOutOfSync;
                _deokilBarcodeQueue.Clear();
                _deokilPcbBindings.Clear();
                _deokilPendingBarcodeSearches.Clear();
                _deokilLatestScanPositionId = 0;
                unchecked { _deokilBarcodeGeneration++; }
                _deokilBarcodeTrackingOutOfSync = false;
                _deokilLastIgnoredBoundRepeatPositionId = 0;
                SetLatestBarcodeInfo(0, "");
            }

            if (count > 0 || wasOutOfSync)
            {
                string message = $"Barcode Queue Clear: {reason}, Count={count}, OutOfSync={wasOutOfSync}, Pending={pendingPcbs}";
                DeokilNotice(message);
                _deokil?.WriteLog(message);
            }
        }
        private void LoadDeokilPendingInspectionResults()
        {
            _deokilInspectionResultJournal = new DeokilInspectionResultJournal();
            try
            {
                IList<DeokilInspectionResultJournalEntry> pending =
                    _deokilInspectionResultJournal.LoadPending();
                long maximumRequestId = 0;
                lock (_deokilBarcodeSync)
                {
                    _deokilPendingInspectionResults.Clear();
                    foreach (DeokilInspectionResultJournalEntry entry in pending
                        .Where(item => item != null && item.RequestId > 0)
                        .OrderBy(item => item.RequestId))
                    {
                        _deokilPendingInspectionResults[entry.RequestId] = entry.Clone();
                        maximumRequestId = Math.Max(maximumRequestId, entry.RequestId);
                    }
                }
                if (maximumRequestId > 0) { Interlocked.Exchange(ref _deokilBarcodeSequence, maximumRequestId); }

                int retryableCount;
                int uncertainCount;
                lock (_deokilBarcodeSync)
                {
                    retryableCount = _deokilPendingInspectionResults.Values.Count(IsDeokilInspectionResultSafeToRetry);
                    uncertainCount = _deokilPendingInspectionResults.Count - retryableCount;
                }
                if (retryableCount + uncertainCount > 0)
                {
                    string message = $"Unresolved TR95032 results loaded: Count={retryableCount + uncertainCount}, " +
                        $"AutoRetryable={retryableCount}, ReviewRequired={uncertainCount}, " +
                        $"Journal={_deokilInspectionResultJournal.FilePath}. " +
                        "Definitely unsent results retry after MES reconnect; uncertain results require review.";
                    DeokilNotice(message);
                    _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, message));
                }
                if (_deokil?.Mes.IsConnected == true) { RetryDeokilDefinitelyUnsentInspectionResults(); }
            }
            catch (Exception ex)
            {
                string message = $"TR95032 pending journal load failed: {ex.Message}";
                DeokilNotice(message);
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, message));
            }
        }
        private static bool IsDeokilInspectionResultSafeToRetry(DeokilInspectionResultJournalEntry delivery)
        {
            if (delivery == null || delivery.RequestId <= 0 || delivery.Result == null) { return false; }
            // 디스크의 Pending은 Queued 갱신/완료 삭제가 실패한 뒤 실제 TCP write가
            // 끝난 흔적일 수도 있다. 서버 idempotency key가 없으므로 재시작 후에는
            // 확정 미송신 상태만 자동 재전송하고 Pending은 수동 검토 대상으로 둔다.
            if (delivery.Status != DeokilMesInspectionDeliveryStatus.NotSent &&
                delivery.Status != DeokilMesInspectionDeliveryStatus.CancelledBeforeSend)
            {
                return false;
            }
            return !string.IsNullOrWhiteSpace(delivery.Result.MainBarcode) &&
                !string.IsNullOrWhiteSpace(delivery.Result.EquipmentId);
        }
        private void RetryDeokilDefinitelyUnsentInspectionResults()
        {
            if (_deokil == null || _deokilDisposing || !_deokil.Mes.UseMes || !_deokil.Mes.IsConnected)
            {
                return;
            }

            lock (_deokilInspectionDispatchSync)
            {
                RetryDeokilDefinitelyUnsentInspectionResultsCore(long.MaxValue);
            }
        }
        private void RetryDeokilDefinitelyUnsentInspectionResultsCore(long beforeRequestId)
        {
            if (_deokil == null || _deokilDisposing || !_deokil.Mes.UseMes || !_deokil.Mes.IsConnected)
            {
                return;
            }

            List<DeokilInspectionResultJournalEntry> retryItems;
            lock (_deokilBarcodeSync)
            {
                retryItems = _deokilPendingInspectionResults.Values
                    .Where(item => IsDeokilInspectionResultSafeToRetry(item) &&
                        item.RequestId < beforeRequestId &&
                        !_deokilInspectionResultRetries.Contains(item.RequestId))
                    .OrderBy(item => item.RequestId)
                    .Select(item => item.Clone())
                    .ToList();
                foreach (DeokilInspectionResultJournalEntry item in retryItems)
                {
                    _deokilInspectionResultRetries.Add(item.RequestId);
                }
            }

            foreach (DeokilInspectionResultJournalEntry item in retryItems)
            {
                try
                {
                    DeokilNotice($"Retry definitely unsent TR95032: RequestId={item.RequestId}, " +
                        $"Barcode={item.Result.MainBarcode}, PreviousStatus={item.Status}");
                    SendDeokilInspectionResultCore(item);
                }
                finally
                {
                    lock (_deokilBarcodeSync) { _deokilInspectionResultRetries.Remove(item.RequestId); }
                }
            }
        }
        private DeokilInspectionResultJournalEntry CreateDeokilInspectionResultJournalEntry(
            DeokilQueuedBarcode queuedBarcode, bool isOK)
        {
            CaptureDeokilInputSnapshot(queuedBarcode);
            DateTime nowUtc = queuedBarcode.UnloadedUtc == default(DateTime) ? DateTime.UtcNow : queuedBarcode.UnloadedUtc;
            return new DeokilInspectionResultJournalEntry
            {
                RequestId = queuedBarcode.PositionId,
                Status = DeokilMesInspectionDeliveryStatus.Pending,
                CreatedUtc = nowUtc,
                UpdatedUtc = nowUtc,
                LastMessage = "PCB unload captured; TR95032 not yet sent.",
                LaneNo = queuedBarcode.LaneNo,
                InputCount = queuedBarcode.InputCount,
                BarcodeType = queuedBarcode.BarcodeType ?? "",
                CanProceed = queuedBarcode.CanProceed,
                RejectionReason = queuedBarcode.RejectionReason ?? "",
                BarcodeReadTime = queuedBarcode.ReadTime,
                PcbLoadedTime = queuedBarcode.LoadedTime,
                EmployeeIdentityVerified = queuedBarcode.InputEmployeeIdentityVerified,
                Result = queuedBarcode.UnloadedResult ?? CreateDeokilReflowResult(queuedBarcode, isOK)
            };
        }
        private bool RegisterDeokilPendingInspectionResult(DeokilInspectionResultJournalEntry delivery)
        {
            if (delivery == null || delivery.RequestId <= 0) { return false; }
            // Keep the immutable delivery in memory even if the initial Pending
            // write fails. TCP transmission still requires a durable Queued record.
            _deokilPendingInspectionResults[delivery.RequestId] = delivery.Clone();
            try
            {
                if (_deokilInspectionResultJournal == null)
                {
                    _deokilInspectionResultJournal = new DeokilInspectionResultJournal();
                }
                // Write-ahead: this completes before the PCB image tracking item
                // is removed by OnDeokilPcbUnloaded.
                _deokilInspectionResultJournal.Upsert(delivery);
                return true;
            }
            catch (Exception ex)
            {
                string message = $"TR95032 pending journal write failed: RequestId={delivery.RequestId}, {ex.Message}";
                DeokilNotice(message);
                try
                {
                    _deokil?.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, message));
                }
                catch (Exception alarmEx)
                {
                    // 저널과 알람 파일이 함께 실패해도 메모리 결과는 보존한다.
                    DeokilNotice($"TR95032 journal failure alarm write failed: {alarmEx.Message}");
                }
                return false;
            }
        }
        private bool TryPersistDeokilInspectionResultQueued(
            DeokilInspectionResultJournalEntry delivery, out string failureMessage)
        {
            failureMessage = "";
            if (delivery == null || delivery.RequestId <= 0)
            {
                failureMessage = "invalid delivery";
                return false;
            }

            DeokilInspectionResultJournalEntry queued = delivery.Clone();
            queued.Status = DeokilMesInspectionDeliveryStatus.Queued;
            queued.UpdatedUtc = DateTime.UtcNow;
            queued.LastMessage = "TR95032 persisted before TCP transmission.";
            try
            {
                if (_deokilInspectionResultJournal == null)
                {
                    _deokilInspectionResultJournal = new DeokilInspectionResultJournal();
                }
                _deokilInspectionResultJournal.Upsert(queued);
                lock (_deokilBarcodeSync)
                {
                    _deokilPendingInspectionResults[queued.RequestId] = queued.Clone();
                }
                return true;
            }
            catch (Exception ex)
            {
                failureMessage = ex.Message;
                // It is definitely unsent in this process. Keep it retryable in
                // memory, but never trust a stale on-disk Pending after restart.
                DeokilInspectionResultJournalEntry unsent = delivery.Clone();
                unsent.Status = DeokilMesInspectionDeliveryStatus.NotSent;
                unsent.UpdatedUtc = DateTime.UtcNow;
                unsent.LastMessage = "Pre-send journal persistence failed; TCP write was not started.";
                lock (_deokilBarcodeSync)
                {
                    _deokilPendingInspectionResults[unsent.RequestId] = unsent;
                }
                return false;
            }
        }
        private void OnDeokilInspectionResultDeliveryStatusChanged(object sender,
            DeokilMesInspectionDeliveryStatusChanged status)
        {
            if (status == null) { return; }
            bool shouldAlarm = status.Status == DeokilMesInspectionDeliveryStatus.Rejected ||
                status.Status == DeokilMesInspectionDeliveryStatus.ResponseReceivedUnverified ||
                status.Status == DeokilMesInspectionDeliveryStatus.UnknownTimeout ||
                status.Status == DeokilMesInspectionDeliveryStatus.UnknownDisconnect ||
                status.Status == DeokilMesInspectionDeliveryStatus.CancelledBeforeSend ||
                status.Status == DeokilMesInspectionDeliveryStatus.BlockedUnverifiedEmployee;
            SetDeokilInspectionResultStatus(status.RequestId, status.Status, status.Message,
                status.Acknowledgement, shouldAlarm);
        }
        private void SetDeokilInspectionResultStatus(DeokilInspectionResultJournalEntry delivery,
            DeokilMesInspectionDeliveryStatus status, string message,
            DeokilMesInspectionResultAcknowledgement acknowledgement, bool shouldAlarm)
        {
            if (delivery == null) { return; }
            SetDeokilInspectionResultStatus(delivery.RequestId, status, message, acknowledgement, shouldAlarm);
        }
        private void SetDeokilInspectionResultStatus(long requestId,
            DeokilMesInspectionDeliveryStatus status, string message,
            DeokilMesInspectionResultAcknowledgement acknowledgement, bool shouldAlarm)
        {
            DeokilInspectionResultJournalEntry updated;
            lock (_deokilBarcodeSync)
            {
                if (!_deokilPendingInspectionResults.TryGetValue(requestId, out DeokilInspectionResultJournalEntry current))
                {
                    DeokilNotice($"TR95032 status ignored for unknown RequestId={requestId}, Status={status}");
                    return;
                }
                updated = current.Clone();
                updated.Status = status;
                updated.UpdatedUtc = DateTime.UtcNow;
                updated.LastMessage = message ?? "";
                updated.Acknowledgement = acknowledgement;
                _deokilPendingInspectionResults[requestId] = updated;
            }

            try
            {
                if (_deokilInspectionResultJournal == null)
                {
                    _deokilInspectionResultJournal = new DeokilInspectionResultJournal();
                }
                if (status == DeokilMesInspectionDeliveryStatus.Accepted ||
                    // A pre-ACK build could persist this legacy terminal value.
                    status == DeokilMesInspectionDeliveryStatus.Transmitted)
                {
                    _deokilInspectionResultJournal.RemoveCompleted(requestId);
                    lock (_deokilBarcodeSync) { _deokilPendingInspectionResults.Remove(requestId); }
                }
                else
                {
                    _deokilInspectionResultJournal.Upsert(updated);
                }
            }
            catch (Exception ex)
            {
                shouldAlarm = true;
                message = $"{message} Journal update failed: {ex.Message}".Trim();
            }

            string ackLog = acknowledgement == null ? "" :
                $", Ack(PacketId=0x{acknowledgement.PacketId:X2}, ErrGu={acknowledgement.ErrGu}, " +
                $"MsgCd={acknowledgement.MsgCd}, IsError={acknowledgement.IsError})";
            string deliveryLog = $"TR95032 Delivery: RequestId={requestId}, " +
                $"Barcode={updated.Result?.MainBarcode}, Status={status}{ackLog}, Message={message}";
            DeokilNotice(deliveryLog);
            _deokil?.WriteLog(deliveryLog);
            if (shouldAlarm && _deokil != null)
            {
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                    $"TR95032 RequestId={requestId}: {message}"));
            }
        }
        private static string GetDeokilPcbKey(PCBInfo pcb)
        {
            if (pcb == null) { return ""; }
            return $"{pcb.LaneNo}:{pcb.InputCount}:{pcb.LoadedTime.Ticks}";
        }
        private static void BindDeokilBarcodeToPcb(DeokilQueuedBarcode barcode, string pcbKey, PCBInfo pcb)
        {
            barcode.BoundPcbKey = pcbKey;
            barcode.LaneNo = pcb.LaneNo;
            barcode.InputCount = pcb.InputCount;
            barcode.LoadedTime = pcb.LoadedTime;
            barcode.Pcb = pcb;
        }
        private void CaptureDeokilInputSnapshot(DeokilQueuedBarcode barcode)
        {
            if (barcode == null || barcode.IsInputSnapshotCaptured) { return; }
            barcode.InputEquipmentId = string.IsNullOrWhiteSpace(barcode.EquipmentId)
                ? (_deokil?.Mes.EquipmentId ?? "")
                : barcode.EquipmentId.Trim();
            // TR95032의 사번은 DIMES 로그인에서 확보한 값만 사용한다. 로컬
            // TSM ID로 대체하면 다른 작업자의 생산실적으로 귀속될 수 있다.
            barcode.InputEmployeeId = _deokil != null && _deokil.Mes.IsLoggedIn
                ? _deokil.Mes.LoginEmployeeId
                : "";
            barcode.InputEmployeeIdentityVerified = _deokil != null &&
                _deokil.Mes.IsLoggedIn && _deokil.Mes.IsEmployeeIdentityVerified;
            barcode.InputMasterFileName = GetDeokilMasterFileName();
            barcode.IsInputSnapshotCaptured = true;
        }
        private void OnDeokilMesDataReceived(object sender, string e)
        {
            DeokilNotice($"MES Inspection Return: {e}");
        }
        private DeokilReflowResult CreateDeokilReflowResult(DeokilQueuedBarcode queuedBarcode, bool isOK)
        {
            // DIMES TR95032 데이터 매핑
            // 사양서 필드 순서: 스캔한 바코드, 호기코드, O2 PPM, 컨베이어 속도, 마스터 파일명,
            // TOP 실측값, BOT 실측값, 작업자 ID, 판정 결과.
            // PCB/Main/개별 바코드 구분은 TR95001 바코드구분으로 확인하며, TR95032에는 스캔 대표 바코드만 송신한다.
            return new DeokilReflowResult
            {
                MainBarcode = queuedBarcode?.Barcode ?? "",
                EquipmentId = queuedBarcode?.InputEquipmentId ?? "",
                OxygenPpm = GetDeokilOxygenPpm(),
                ConveyorSpeed = GetDeokilConveyorSpeed(),
                MasterFileName = queuedBarcode?.InputMasterFileName ?? "",
                TopMeasuredValues = GetDeokilHeatZonePvString(true),
                BotMeasuredValues = GetDeokilHeatZonePvString(false),
                EmployeeId = queuedBarcode?.InputEmployeeId ?? "",
                Result = isOK && queuedBarcode?.CanProceed == true ? "OK" : "NG"
            };
        }
        public bool DeokilDIA_UseMesLogin()
        {
            return PREF2.Get.IsDeokilDIA && _deokil != null && _deokil.Mes.UseMes;
        }
        private bool DeokilDIA_IsTsmAdminLogin()
        {
            string inputId = PREF.Get().SetUserID ?? "";
            string inputPw = PREF.Get().SetUserPassword ?? "";
            string adminId = PREF.Get().AdminID ?? "";
            string adminPw = PREF.Get().AdminPW ?? "";

            // 26.06.29 ssy 덕일 산업 로그인 분리
            // LoginForm 기본 관리자 판정식과 동일한 기준으로 기존 TSM 관리자 로그인을 DIMES 로그인과 분리한다.
            return inputId.ToUpper().Equals(adminId.ToUpper()) && inputPw.Equals(adminPw);
        }
        private bool DeokilDIA_Accessing()
        {
            if (!PREF2.Get.IsDeokilDIA) { return true; }
            if (_deokil == null)
            {
                DeokilNotice("Deokil MES Not Initialized");
                return false;
            }
            if (!_deokil.Mes.UseMes) { return true; }

            // 새 작업자 세션을 시작하기 전에 이전 세션의 미투입 승인과 조회를
            // 모두 무효화한다. 이후 실패/취소 경로도 같은 안전 wrapper를 사용한다.
            DeokilDIA_ClearLogin();

            if (!_deokil.Mes.IsConnected)
            {
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.MesNotConnected, "MES Not Connected"));
                return false;
            }

            string userId = PREF.Get().SetUserID;
            string password = PREF.Get().SetUserPassword;
            if (string.IsNullOrWhiteSpace(userId))
            {
                DeokilDIA_ClearLogin();
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError, "MES Login ID is empty."));
                return false;
            }

            // 26.06.25 ssy 덕일 산업 MES 로그인 연동
            // 기존 MMI 로그인창의 사번/비밀번호를 DIMES TR00001로 확인하고, 회신 OK일 때만 MMI 로그인을 유지한다.
            DeokilNotice($"MES Login Send: {userId}");
            string message;
            bool loginOk = _deokil.Mes.SendLoginAndWait(userId, password, out message);
            if (!loginOk)
            {
                DeokilDIA_ClearLogin();
                DeokilNotice($"MES Login Fail: {message}");
                return false;
            }

            try
            {
                using (var equipmentForm = new DeokilEquipmentSelectionForm(_deokil.Mes))
                {
                    DialogResult equipmentResult = equipmentForm.ShowDialog(this);
                    if (equipmentResult != DialogResult.OK || !_deokil.Mes.IsEquipmentVerified)
                    {
                        string failureMessage = string.IsNullOrWhiteSpace(equipmentForm.FailureMessage)
                            ? "DIMES equipment verification was not completed."
                            : equipmentForm.FailureMessage;
                        DeokilDIA_ClearLogin();
                        DeokilNotice($"MES Equipment Verification Fail: {failureMessage}");
                        return false;
                    }
                }
                if (_deokil.Mes.WorkflowState.WorkOrderRecipeSelection.IsConfigured)
                {
                    using (var workOrderForm = new DeokilWorkOrderSelectionForm(_deokil.Mes))
                    {
                        DialogResult workOrderResult = workOrderForm.ShowDialog(this);
                        if (workOrderResult != DialogResult.OK || !_deokil.Mes.IsReady)
                        {
                            string failureMessage = string.IsNullOrWhiteSpace(workOrderForm.FailureMessage)
                                ? "DIMES work-order/recipe selection was not completed."
                                : workOrderForm.FailureMessage;
                            DeokilDIA_ClearLogin();
                            DeokilNotice($"MES Work-order Verification Fail: {failureMessage}");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DeokilDIA_ClearLogin();
                _deokil.WriteAlarm(new DeokilAlarm(DeokilAlarmInfo.DimesResponseError,
                    $"MES Equipment Selection Error: {ex.Message}"));
                return false;
            }

            ScheduleDeokilMesManagerPrivilege();
            DeokilNotice(_deokil.Mes.IsEmployeeIdentityVerified
                ? $"MES Login OK: {_deokil.Mes.LoginEmployeeId} {_deokil.Mes.LoginEmployeeName}"
                : $"MES Session OK (employee identity unverified): {_deokil.Mes.LoginEmployeeId}. " +
                  "TR95032 is blocked until DIMES verifies an employee account.");
            return true;
        }
        private void ScheduleDeokilMesManagerPrivilege()
        {
            // MenuLogin_Click의 기존 Auto/Manual 결정이 끝난 다음 권한만 갱신한다.
            // 로그인 과정 자체가 저장된 라디오 선택 때문에 갑자기 Manual로 바뀌지 않게 한다.
            var scheduledMes = _deokil?.Mes;
            try
            {
                BeginInvoke(new Action(() =>
                {
                    if (!ReferenceEquals(scheduledMes, _deokil?.Mes) ||
                        !Login.LoginForm.Login || !PV.Get.Login ||
                        scheduledMes?.IsLoggedIn != true || !scheduledMes.IsEquipmentVerified)
                    {
                        return;
                    }

                    GrantDeokilMesManagerPrivilege();
                }));
            }
            catch (InvalidOperationException) { }
        }
        private void GrantDeokilMesManagerPrivilege()
        {
            // 덕일 MES 작업자는 작업 시작 전 기존 TSM 수동 전환 및 레시피 열기 기능을 사용한다.
            // 별도 작업지시/레시피 TR이나 시험 계정 하드코딩 없이, MES 로그인과 호기 검증이
            // 완료된 세션에만 기존 관리자 메뉴 권한을 부여한다.
            if (!PREF2.Get.IsDeokilDIA || _deokil?.Mes.IsLoggedIn != true ||
                !_deokil.Mes.IsEquipmentVerified || FrmLogin == null)
            {
                return;
            }

            if (!_deokilMesManagerPrivilegeGranted)
            {
                _deokilMesPreviousFormUserType = FrmLogin.UserType;
                _deokilMesPreviousPrefUserType = PREF.Get().SetUserType;
                _deokilMesPreviousLoginLevel = PV.Get.LoginLv;
            }
            _deokilMesManagerPrivilegeGranted = true;
            FrmLogin.UserType = Login.LoginForm.USERTYPE_MANAGER;
            PREF.Get().SetUserType = Login.LoginForm.USERTYPE_MANAGER;
            PV.Get.LoginLv = LOGIN_LV.MANAGER;
            NotifyLoginStatus();
        }
        private void RevokeDeokilMesManagerPrivilege()
        {
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(RevokeDeokilMesManagerPrivilege)); }
                catch (Exception) { }
                return;
            }
            if (!_deokilMesManagerPrivilegeGranted) { return; }

            _deokilMesManagerPrivilegeGranted = false;
            if (FrmLogin != null) { FrmLogin.UserType = _deokilMesPreviousFormUserType; }
            PREF.Get().SetUserType = _deokilMesPreviousPrefUserType;
            if (PV.Get.Login) { PV.Get.LoginLv = _deokilMesPreviousLoginLevel; }
            PREF.Set();
            if (Login.LoginForm.Login && PV.Get.Login) { NotifyLoginStatus(); }
            else { ActivateLoginMenu(); }
        }
        private void DeokilDIA_ClearLogin()
        {
            RevokeDeokilMesManagerPrivilege();
            if (_deokil != null)
            {
                ResetDeokilBarcodeInputGate("MES Login Cleared");
                _deokil.Mes.ClearLogin();
            }
        }
        private string GetDeokilConveyorSpeed()
        {
            try
            {
                if (CVS_NAMES != null && CVS_NAMES.Length > 0 && CtrConveyorInfoView != null)
                {
                    return CtrConveyorInfoView.GetCvsPv(0).ToString(CultureInfo.InvariantCulture);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
            return "";
        }
        private string GetDeokilOxygenPpm()
        {
            double oxygenPpm = PLC.Get[DM.D34_PV_AIR];
            if (PREF.Get().OPT_UseFloatPointForN2) { oxygenPpm *= 0.1d; }
            return oxygenPpm.ToString("0.#", CultureInfo.InvariantCulture);
        }
        private string GetDeokilMasterFileName()
        {
            string fileName = PREF.Get().SetCurrentJobFileName;
            return string.IsNullOrEmpty(fileName) ? "" : Path.GetFileName(fileName);
        }
        private string GetDeokilHeatZonePvString(bool isTop)
        {
            List<string> values = new List<string>();
            if (GaugeHeatZone != null)
            {
                for (int i = 0; i < GaugeHeatZone.Length && values.Count < 13; i++)
                {
                    bool top = i % 2 == 0;
                    if (top == isTop)
                    {
                        Thermometer gauge = GaugeHeatZone[i];
                        values.Add(gauge == null
                            ? "0"
                            : gauge.PV.ToString(CultureInfo.InvariantCulture));
                    }
                }
            }

            // DIMES defines fixed TOP/BOT 13-slot fields. Preserve the existing heater-zone
            // order and use zero only for physical slots that this Reflow does not have.
            while (values.Count < 13) { values.Add("0"); }
            return string.Join("|", values);
        }
        private void OnDeokilMesAlarmOccurred(object sender, DeokilAlarm alarm)
        {
            if (alarm?.AlarmInfo == DeokilAlarmInfo.BarcodeReadError)
            {
                lock (_deokilBarcodeSync) { _deokilInputInterlockAlarm = true; }
                SetDeokilSmemaScanPending();
                if (UsesDeokilPlcBarcode) { _plcPort?.WriteDeokilPlcBarcodeResult(2); }
            }
            DeokilAlarmOccurred();
            _deokilAlarmPopupManager?.ShowAlarm(alarm);
        }
        private void DeokilAlarmOccurred()
        {
            try
            {
                DeokilNotice($"MES Alarm Occurred.");
            }
            catch (Exception) { }
        }
        private void DisposeDeokilDIA()
        {
            RevokeDeokilMesManagerPrivilege();
            RestoreDeokilLoginAvailability();
            if (_deokilAlarmPopupManager != null)
            {
                _deokilAlarmPopupManager.Dispose();
                _deokilAlarmPopupManager = null;
            }
            if (_deokilView != null)
            {
                if (_deokilView.IsHandleCreated && !_deokilView.IsDisposed)
                {
                    _deokilView.Close();
                }
                _deokilView.Dispose();
                _deokilView = null;
            }
            if (_deokil != null)
            {
                lock (_deokilBarcodeSync) { _deokilDisposing = true; }
                lock (_deokilInspectionDispatchSync)
                {
                    // 큐/세대를 먼저 무효화한 뒤 Disabled를 최종 상태로 쓴다.
                    // 실행 중인 callback이 있어도 이 순서에서는 종료 후 허가를 복원할 수 없다.
                    ClearDeokilBarcodeQueue("Dispose");
                    lock (_deokilBarcodeSync)
                    {
                        WriteDeokilSmemaState(false, false);
                    }
                    _deokil.AlarmRemoved -= OnDeokilAlarmRemoved;
                    _deokil.MesDataReceived -= OnDeokilMesDataReceived;
                    _deokil.ScannerDataReceived -= OnDeokilScannerDataReceived;
                    _deokil.ScannerStartStateChanged -= OnDeokilScannerStartStateChanged;
                    _deokil.ScannerConnectStateChanged -= OnDeokilScannerConnectStateChanged;
                    _deokil.MesConnectStateChanged -= OnDeokilMesConnectStateChanged;
                    _deokil.Mes.LoginStateChanged -= OnDeokilMesLoginStateChanged;
                    _deokil.Scanner.UseBarcodeChanged -= OnDeokilUseBarcodeChanged;
                    _deokil.Mes.BarcodeSearchCompleted -= OnDeokilBarcodeSearchCompleted;
                    _deokil.Mes.WorkOrderRecipeSelectionRequested -= OnDeokilWorkOrderRecipeSelectionRequested;
                    GlobalLanguageChanged -= OnDeokilGlobalLanguageChanged;
                    PcbLoaded -= OnDeokilPcbLoaded;
                    PcbUnloaded -= OnDeokilPcbUnloaded;
                    AlarmedChanged -= OnDeokilEquipmentAlarmedChanged;
                    PcbRemoveButtonClicked -= OnDeokilPcbRemoved;
                    _deokil.AlarmOccurred -= OnDeokilMesAlarmOccurred;
                    // Mes.Dispose()는 송신 중인 TR95032를 UnknownDisconnect 또는
                    // CancelledBeforeSend로 확정한다. 그 상태를 저널에 반영할 때까지
                    // delivery handler를 유지한 뒤 해제해야 재시작 시 유실/중복 전송이 없다.
                    _deokil.Dispose();
                    _deokil.Mes.InspectionResultDeliveryStatusChanged -= OnDeokilInspectionResultDeliveryStatusChanged;
                    _deokil = null;
                    lock (_deokilBarcodeSync)
                    {
                        _deokilPendingInspectionResults.Clear();
                        _deokilInspectionResultRetries.Clear();
                    }
                    _deokilInspectionResultJournal = null;
                    _deokilPcbMotionViewGeneration = null;
                }
            }
        }

        private class DeokilQueuedBarcode
        {
            public long PositionId { get; set; }
            public string Barcode { get; set; } = "";
            public string EquipmentId { get; set; } = "";
            public string BarcodeType { get; set; } = "";
            public bool CanProceed { get; set; } = true;
            public string RejectionReason { get; set; } = "";
            public List<DeokilBarcodeInfo> LinkedBarcodes { get; set; } = new List<DeokilBarcodeInfo>();
            public DateTime ReadTime { get; set; }
            public string BoundPcbKey { get; set; } = "";
            public bool IsBoundToPcb => BoundPcbKey != "";
            public int LaneNo { get; set; }
            public int InputCount { get; set; }
            public DateTime LoadedTime { get; set; }
            public PCBInfo Pcb { get; set; }
            public bool IsUnloaded { get; set; }
            public DateTime UnloadedUtc { get; set; }
            public DeokilReflowResult UnloadedResult { get; set; }
            public bool HistoryInCaptured { get; set; }
            public bool HistoryOutCaptured { get; set; }
            public bool IsInputSnapshotCaptured { get; set; }
            public string InputEquipmentId { get; set; } = "";
            public string InputEmployeeId { get; set; } = "";
            public bool InputEmployeeIdentityVerified { get; set; }
            public string InputMasterFileName { get; set; } = "";
        }

    }
}
