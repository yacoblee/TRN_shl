using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using DktSecsGem.Contract;
using DktSecsGem.Core;
using DktSecsGem.Gem;
using DktSecsGem.Integration;
using DktSecsGem.Models;
using DktSecsGem.UI;
using GEM2_STANDARD;
using TsmReference;

namespace DktSecsGem.Main
{
    /// <summary>Reflow 호스트에 DKT SECS/GEM 메뉴, 상태창과 프로토콜 수명주기를 연결한다.</summary>
    public sealed class DktSecsGem
    {
        private const int MinimumMainFormWidthWithStateView = 1024;
        private const int AlarmIdOffset = 9000;
        private const int RtpmStatusRefreshIntervalMilliseconds = 1000;

        private readonly IRF _rf;
        private readonly string _initialModelName;
        private readonly string _softwareRevision;
        private readonly DktHsmsSettings _legacyDefaults;
        private readonly object _lifecycleOperationSync = new object();
        private readonly object _restartSync = new object();
        private readonly object _publishErrorSync = new object();
        private readonly DktHsmsSessionRecovery _sessionRecovery =
            new DktHsmsSessionRecovery();

        private ToolStripMenuItem _menuMain;
        private ToolStripMenuItem _menuShowSettings;
        private ToolStripMenuItem _menuShowLogs;
        private ToolStripMenuItem _menuShowSecsGemLogs;
        private StateView _stateView;
        private DktGemProtocol _protocol;
        private DktRtpmFileSource _rtpmFileSource;
        private bool _initialized;
        private bool _hostEventsSubscribed;
        private bool _restartInProgress;
        private DktGemProtocol _protocolStoppingForRestart;
        private DktGemProtocol _latestRecoverySnapshotProtocol;
        private DktProtocolRecoverySnapshot _latestRecoverySnapshot;
        private bool _shutdownRequested;
        private bool _stateViewLayoutUpdating;
        private bool _multiTaskingEnabled = true;
        private int _stateViewPreferredWidth;
        private Timer _rtpmStatusTimer;
        private string _protocolError;
        private string _periodicPublishError;
        private string _controlStatePublishError;
        private string _immediateReportPublishError;

        public DktSecsGem(
            IRF rf,
            IRtpmData rtpmData,
            string initialModelName,
            string softwareRevision,
            DktHsmsSettings legacyDefaults = null)
        {
            if (rf == null) throw new ArgumentNullException("rf");
            if (rtpmData == null) throw new ArgumentNullException("rtpmData");

            _rf = rf;
            _initialModelName = (initialModelName ?? string.Empty).Trim();
            _softwareRevision = (softwareRevision ?? string.Empty).Trim();
            _legacyDefaults = legacyDefaults;
        }

        internal DktSecsGem(IRtpmData rtpmData)
        {
            if (rtpmData == null) throw new ArgumentNullException("rtpmData");

            _rf = null;
            _initialModelName = string.Empty;
            _softwareRevision = string.Empty;
            _legacyDefaults = null;
        }

        public void Init(bool on)
        {
            if (on)
            {
                lock (_lifecycleOperationSync)
                {
                    if (_initialized)
                        return;

                    lock (_restartSync)
                        _shutdownRequested = false;
                    _initialized = true;
                    InitLanguage(true);
                    ImportLegacySettings();
                    InitMenu(true);
                    InitStateView(true);
                    StartProtocol();
                    InitRtpmStatusTimer(true);
                    UpdateRuntimeStatus();
                }
            }
            else
            {
                TryShutdown();
            }
        }

        public bool TryShutdown()
        {
            lock (_lifecycleOperationSync)
            {
                lock (_restartSync)
                    _shutdownRequested = true;

                if (!_initialized && _protocol == null && _rtpmFileSource == null && _stateView == null && _menuMain == null)
                    return true;

                if (!TryStopProtocol())
                {
                    DktGemProtocol retainedProtocol;
                    lock (_restartSync)
                    {
                        _shutdownRequested = false;
                        retainedProtocol = _protocol;
                    }
                    if (retainedProtocol != null)
                        ReconcileProtocolRecoveryAfterLifecycle(retainedProtocol, true);
                    _initialized = true;
                    InitRtpmStatusTimer(true);
                    UpdateRuntimeStatus();
                    return false;
                }

                _initialized = false;
                InitRtpmStatusTimer(false);
                InitStateView(false);
                InitMenu(false);
                InitLanguage(false);
                return true;
            }
        }

        /// <summary>기존 RTPM 메시지를 DKT의 파일 결과 확인에 전달한다.</summary>
        public void ForwardRtpmMessage(string message)
        {
            var source = System.Threading.Volatile.Read(ref _rtpmFileSource);
            if (source == null)
                return;
            try
            {
                source.AcceptLegacyMessage(message);
            }
            catch (ObjectDisposedException) { }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        /// <summary>호스트가 수동으로 장비 상태 보고를 요청할 때 사용한다.</summary>
        public void ReportEquipmentStateChanged()
        {
            try
            {
                var protocol = _protocol;
                if (protocol != null)
                    protocol.ReportEquipmentStateChanged();
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        /// <summary>호스트 alarm ID를 DKT ALID 범위로 변환해 set/clear를 보고한다.</summary>
        public void ReportAlarmSetClear(int sourceAlarmId, bool isSet)
        {
            if (sourceAlarmId < 0)
                return;

            try
            {
                var protocol = _protocol;
                if (protocol != null)
                    protocol.ReportAlarmSetClear(AlarmIdOffset + sourceAlarmId, isSet);
            }
            catch (InvalidOperationException ex)
            {
                Debugs.Get.DktSecsGem.Error("DKT alarm report failed: " + ex.Message);
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private void ImportLegacySettings()
        {
            try
            {
                if (CFG.ImportLegacyOnce(_legacyDefaults))
                    Debugs.Get.DktSecsGem.Info("Legacy HSMS settings were imported into the DKT configuration.");
                if (CFG.SetModelNameIfEmpty(_initialModelName))
                    Debugs.Get.DktSecsGem.Info("The Reflow model name was imported into the DKT configuration.");
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private void InitLanguage(bool on)
        {
            if (on)
            {
                ApplyLanguage(_rf.Culture);
                _rf.GlobalLanguageChanged -= RF_GlobalLanguageChanged;
                _rf.GlobalLanguageChanged += RF_GlobalLanguageChanged;
            }
            else
            {
                _rf.GlobalLanguageChanged -= RF_GlobalLanguageChanged;
            }
        }

        private void RF_GlobalLanguageChanged(object sender, CultureInfo culture)
        {
            InvokeOnUi(delegate { ApplyLanguage(culture); });
        }

        private void ApplyLanguage(CultureInfo culture)
        {
            var target = culture ?? _rf.Culture ?? CultureInfo.GetCultureInfo("en-US");
            Langs.Culture = target;
            TsmLangs.Culture = target;

            if (_menuMain != null) _menuMain.Text = Langs.Text("MenuTitle", "SECS/GEM");
            if (_menuShowSettings != null) _menuShowSettings.Text = Langs.Text("ShowSettings", "Show Settings");
            if (_menuShowLogs != null) _menuShowLogs.Text = Langs.Text("ShowLogs", "Show Logs");
            if (_menuShowSecsGemLogs != null) _menuShowSecsGemLogs.Text = Langs.Text("ShowSecsGemLogs", "Show SECS/GEM Logs");

            if (_stateView != null && !_stateView.IsDisposed)
            {
                _stateView.ApplyLanguage();
                _stateView.UpdateSettings();
                UpdateStateViewSnapshot();
            }
        }

        private void InitMenu(bool on)
        {
            if (on)
            {
                if (_menuMain != null)
                    return;

                _menuShowSettings = new ToolStripMenuItem();
                _menuShowLogs = new ToolStripMenuItem();
                _menuShowSecsGemLogs = new ToolStripMenuItem();
                _menuShowSettings.Click += MenuShowSettings_Click;
                _menuShowLogs.Click += MenuShowLogs_Click;
                _menuShowSecsGemLogs.Click += MenuShowSecsGemLogs_Click;

                _menuMain = new ToolStripMenuItem();
                _menuMain.DropDownItems.Add(_menuShowSettings);
                _menuMain.DropDownItems.Add(_menuShowLogs);
                _menuMain.DropDownItems.Add(_menuShowSecsGemLogs);
                ApplyLanguage(_rf.Culture);
                _rf.AddMenu(_menuMain);
            }
            else
            {
                if (_menuMain != null)
                {
                    _rf.RemoveMenu(_menuMain);
                    _menuMain.DropDownItems.Clear();
                    _menuMain.Dispose();
                    _menuMain = null;
                }

                if (_menuShowSettings != null)
                {
                    _menuShowSettings.Click -= MenuShowSettings_Click;
                    _menuShowSettings.Dispose();
                    _menuShowSettings = null;
                }
                if (_menuShowLogs != null)
                {
                    _menuShowLogs.Click -= MenuShowLogs_Click;
                    _menuShowLogs.Dispose();
                    _menuShowLogs = null;
                }
                if (_menuShowSecsGemLogs != null)
                {
                    _menuShowSecsGemLogs.Click -= MenuShowSecsGemLogs_Click;
                    _menuShowSecsGemLogs.Dispose();
                    _menuShowSecsGemLogs = null;
                }
            }
        }

        private void MenuShowSettings_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dialog = new SettingsDialog())
                {
                    var owner = _rf.MainForm;
                    var result = owner == null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
                    if (result != DialogResult.OK)
                        return;

                    if (_stateView != null)
                        _stateView.UpdateSettings();
                    RestartProtocol();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private void MenuShowLogs_Click(object sender, EventArgs e)
        {
            try
            {
                Debugs.Get.DktSecsGem.ShowLog();
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private void MenuShowSecsGemLogs_Click(object sender, EventArgs e)
        {
            try
            {
                var protocol = _protocol;
                var path = protocol == null
                    ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "GemLog", "GEM.LOG")
                    : protocol.GetCurrentGemLogFilePath();
                if (File.Exists("baretail.exe"))
                    Process.Start("baretail.exe", path);
                else if (File.Exists(path))
                    Process.Start(path);
                else
                    Debugs.Get.DktSecsGem.Error("GEM log file does not exist: " + path);
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private bool StartProtocol(bool preserveRecoveryStateOnFailure = false)
        {
            if (_protocol != null)
                return true;

            DktGemProtocol protocol = null;
            try
            {
                _protocolError = null;
                ClearPublishErrors();
                var settings = CFG.Get.CreateHsmsSettings(_softwareRevision);
                DisposeRtpmFileSource();
                var source = new DktRtpmFileSource(
                    new ReflowProcessSnapshotSource(_rf), CFG.Get.RtpmResultDirectory);
                System.Threading.Volatile.Write(ref _rtpmFileSource, source);
                var dktReportPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Settings",
                    "DKT_SECS_GEM",
                    "EZGEM.RPT");
                protocol = new DktGemProtocol(
                    source,
                    dktReportPath,
                    settings);

                _sessionRecovery.Configure(settings);
                RegisterAlarms(protocol);
                SubscribeProtocolEvents(protocol);
                SetProtocolReference(protocol);
                protocol.Start();
                SubscribeHostEvents();

                Debugs.Get.DktSecsGem.Info(new
                {
                    Started = true,
                    Contract = DktProtocolContract.ContractVersion,
                    settings.PassiveMode,
                    settings.IpAddress,
                    settings.Port,
                    settings.DeviceId,
                    settings.ModelName,
                    settings.PeriodicReportIntervalMinutes
                });
                UpdateStateViewSnapshot();
                return true;
            }
            catch (Exception ex)
            {
                if (!preserveRecoveryStateOnFailure)
                    _sessionRecovery.Reset();
                _protocolError = ex.Message;
                UnsubscribeHostEvents();
                if (protocol != null)
                {
                    var disposed = false;
                    try
                    {
                        protocol.Dispose();
                        disposed = true;
                    }
                    catch (Exception disposeException)
                    {
                        _protocolError = ex.Message + Environment.NewLine +
                            "Cleanup failed: " + disposeException.Message;
                        Debugs.Get.DktSecsGem.Error(disposeException);
                    }

                    if (disposed)
                    {
                        UnsubscribeProtocolEvents(protocol);
                        ClearProtocolReference(protocol);
                    }
                    else if (!ReferenceEquals(_protocol, protocol))
                    {
                        _protocol = protocol;
                    }
                }

                if (protocol == null || !ReferenceEquals(_protocol, protocol))
                    DisposeRtpmFileSource();
                Debugs.Get.DktSecsGem.Error("DKT start failed: " + ex);
                UpdateStateViewSnapshot();
                return false;
            }
        }

        private bool TryStopProtocol(bool preserveRecoveryState = false)
        {
            DktGemProtocol protocol;
            lock (_restartSync)
                protocol = _protocol;
            if (protocol == null)
            {
                DisposeRtpmFileSource();
                return true;
            }

            try
            {
                protocol.Dispose();
            }
            catch (Exception ex)
            {
                _protocolError = "SECS/GEM stop failed: " + ex.Message;
                Debugs.Get.DktSecsGem.Error(ex);
                UpdateStateViewSnapshot();
                return false;
            }

            UnsubscribeHostEvents();
            UnsubscribeProtocolEvents(protocol);
            ClearProtocolReference(protocol);
            DisposeRtpmFileSource();
            if (!preserveRecoveryState)
                _sessionRecovery.Reset();
            _protocolError = null;
            ClearPublishErrors();
            return true;
        }

        private void DisposeRtpmFileSource()
        {
            var source = System.Threading.Interlocked.Exchange(ref _rtpmFileSource, null);
            if (source == null)
                return;
            try
            {
                source.Dispose();
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private bool RestartProtocol(bool automaticRecovery = false)
        {
            bool restartAttempted;
            return RestartProtocol(automaticRecovery, out restartAttempted);
        }

        private bool RestartProtocol(bool automaticRecovery, out bool restartAttempted)
        {
            restartAttempted = false;
            var restartSucceeded = false;
            var failureObservedGeneration = -1L;
            lock (_lifecycleOperationSync)
            {
                lock (_restartSync)
                {
                    // ShouldRestart 판정 직후 CEID 1001 전송이 완료되어 pending이
                    // 해제된 경우에는 아직 시작하지 않은 자동 재시작을 취소한다.
                    if (automaticRecovery && !_sessionRecovery.HasPendingRestartRequest)
                        return false;
                    if (_restartInProgress || _shutdownRequested)
                        return false;
                    _restartInProgress = true;
                    _protocolStoppingForRestart = _protocol;
                }

                try
                {
                    if (_stateView != null)
                        _stateView.SetRestartEnabled(false);
                }
                catch (Exception ex)
                {
                    // 상태창 갱신 실패가 실제 프로토콜 복구를 막지 않게 한다.
                    Debugs.Get.DktSecsGem.Error(ex);
                }

                try
                {
                    if (_protocol != null)
                    {
                        restartAttempted = true;
                        if (!TryStopProtocol(automaticRecovery))
                        {
                            failureObservedGeneration =
                                _sessionRecovery.CaptureIncidentGeneration();
                            return false;
                        }
                    }

                    lock (_restartSync)
                    {
                        // 이 시점부터 생성되는 protocol은 재시작 대상(old)이 아니다.
                        _protocolStoppingForRestart = null;
                        if (_shutdownRequested)
                        {
                            failureObservedGeneration =
                                _sessionRecovery.CaptureIncidentGeneration();
                            return false;
                        }
                    }
                    restartAttempted = true;
                    // A restart failure must retain its session recovery configuration for
                    // both automatic and user-requested retries.
                    restartSucceeded = StartProtocol(true);
                    if (!restartSucceeded)
                    {
                        failureObservedGeneration =
                            _sessionRecovery.CaptureIncidentGeneration();
                    }
                    return restartSucceeded;
                }
                catch (Exception ex)
                {
                    Debugs.Get.DktSecsGem.Error(ex);
                    failureObservedGeneration =
                        _sessionRecovery.CaptureIncidentGeneration();
                    return false;
                }
                finally
                {
                    var enableRestart = false;
                    DktGemProtocol protocolToReconcile;
                    lock (_restartSync)
                    {
                        // Complete the failure while the same gate still excludes a newer
                        // success callback. The generation token prevents a stale result
                        // from rearming recovery if a verified session already won.
                        if (restartAttempted && !restartSucceeded)
                        {
                            if (failureObservedGeneration < 0)
                            {
                                failureObservedGeneration =
                                    _sessionRecovery.CaptureIncidentGeneration();
                            }
                            _sessionRecovery.TryOnRestartFailed(
                                failureObservedGeneration);
                        }
                        _restartInProgress = false;
                        _protocolStoppingForRestart = null;
                        enableRestart = !_shutdownRequested;
                        protocolToReconcile = _protocol;
                    }

                    // Replay a completion that arrived while restart callbacks were gated.
                    // A failed retained protocol remains on the retry state established above.
                    if (protocolToReconcile != null)
                        ReconcileProtocolRecoveryAfterLifecycle(protocolToReconcile, false);
                    if (enableRestart && _stateView != null)
                    {
                        try { _stateView.SetRestartEnabled(true); }
                        catch (Exception ex) { Debugs.Get.DktSecsGem.Error(ex); }
                    }
                }
            }
        }

        private void SetProtocolReference(DktGemProtocol protocol)
        {
            lock (_restartSync)
            {
                _protocol = protocol;
                _latestRecoverySnapshotProtocol = protocol;
                _latestRecoverySnapshot = null;
            }
        }

        private void ClearProtocolReference(DktGemProtocol protocol)
        {
            lock (_restartSync)
            {
                if (!ReferenceEquals(_protocol, protocol))
                    return;
                _protocol = null;
                _latestRecoverySnapshotProtocol = null;
                _latestRecoverySnapshot = null;
            }
        }

        private bool RecordRecoverySnapshotNoLock(
            DktGemProtocol protocol,
            DktProtocolRecoverySnapshot snapshot)
        {
            if (protocol == null || snapshot == null || !ReferenceEquals(protocol, _protocol))
                return false;

            if (!ReferenceEquals(_latestRecoverySnapshotProtocol, protocol))
            {
                _latestRecoverySnapshotProtocol = protocol;
                _latestRecoverySnapshot = null;
            }
            if (_latestRecoverySnapshot != null &&
                _latestRecoverySnapshot.Version > snapshot.Version)
                return false;

            _latestRecoverySnapshot = snapshot;
            return true;
        }

        private bool ReconcileProtocolRecoveryAfterLifecycle(
            DktGemProtocol protocol,
            bool forceRecoveryIfUnverified,
            bool requireSessionVerificationForForcedRecovery = false)
        {
            var snapshot = protocol.CaptureRecoverySnapshot();
            lock (_restartSync)
            {
                if (!RecordRecoverySnapshotNoLock(protocol, snapshot))
                    return false;

                if (snapshot.VerifiedOnlineLocalSession)
                {
                    var generation = _sessionRecovery.CaptureIncidentGeneration();
                    _sessionRecovery.TryVerifySession(generation);
                    return true;
                }
                else if (forceRecoveryIfUnverified &&
                    (!requireSessionVerificationForForcedRecovery ||
                     snapshot.RequiresSessionVerification))
                {
                    _sessionRecovery.ReconcileRetainedProtocol(
                        snapshot.Connected,
                        false);
                    return true;
                }
            }
            return false;
        }

        private void RegisterAlarms(DktGemProtocol protocol)
        {
            var alarms = _rf.GetAlarmSnapshots();
            if (alarms == null)
                return;

            foreach (var alarm in alarms)
            {
                if (alarm == null || alarm.ID < 0 || alarm.Level == ALARM_LEVEL.DISABLE)
                    continue;

                var text = string.IsNullOrWhiteSpace(alarm.Title)
                    ? "MMI ALARM " + alarm.ID
                    : alarm.Title.Trim();
                protocol.RegisterAlarm(new DktAlarmDefinition(AlarmIdOffset + alarm.ID, text));
            }
        }

        private void SubscribeProtocolEvents(DktGemProtocol protocol)
        {
            protocol.ConnectedChanged += Protocol_ConnectedChanged;
            protocol.CommunicatedChanged += Protocol_CommunicatedChanged;
            protocol.ControlStateChanged += Protocol_ControlStateChanged;
            protocol.PeriodicPublishFaulted += Protocol_PeriodicPublishFaulted;
            protocol.PeriodicPublishSucceeded += Protocol_PeriodicPublishSucceeded;
            protocol.ControlStatePublishFaulted += Protocol_ControlStatePublishFaulted;
            protocol.ControlStatePublishSucceeded += Protocol_ControlStatePublishSucceeded;
            protocol.ExpectedOfflineRequested += Protocol_ExpectedOfflineRequested;
            protocol.ImmediateReportPublishFaulted += Protocol_ImmediateReportPublishFaulted;
            protocol.ImmediateReportPublishSucceeded += Protocol_ImmediateReportPublishSucceeded;
        }

        private void UnsubscribeProtocolEvents(DktGemProtocol protocol)
        {
            protocol.ConnectedChanged -= Protocol_ConnectedChanged;
            protocol.CommunicatedChanged -= Protocol_CommunicatedChanged;
            protocol.ControlStateChanged -= Protocol_ControlStateChanged;
            protocol.PeriodicPublishFaulted -= Protocol_PeriodicPublishFaulted;
            protocol.PeriodicPublishSucceeded -= Protocol_PeriodicPublishSucceeded;
            protocol.ControlStatePublishFaulted -= Protocol_ControlStatePublishFaulted;
            protocol.ControlStatePublishSucceeded -= Protocol_ControlStatePublishSucceeded;
            protocol.ExpectedOfflineRequested -= Protocol_ExpectedOfflineRequested;
            protocol.ImmediateReportPublishFaulted -= Protocol_ImmediateReportPublishFaulted;
            protocol.ImmediateReportPublishSucceeded -= Protocol_ImmediateReportPublishSucceeded;
        }

        private void Protocol_ConnectedChanged(object sender, bool connected)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol == null)
                return;

            var recoverySnapshot = protocol.CaptureRecoverySnapshot();
            var trackConnection = false;
            lock (_restartSync)
            {
                var acceptedSnapshot = RecordRecoverySnapshotNoLock(protocol, recoverySnapshot);
                trackConnection = acceptedSnapshot &&
                    DktProtocolConnectionCallbackGate.ShouldTrack(
                        protocol,
                        _protocol,
                        _protocolStoppingForRestart,
                        _shutdownRequested,
                        recoverySnapshot.Connected);
                if (trackConnection)
                {
                    _sessionRecovery.OnConnectedChanged(
                        recoverySnapshot.Connected,
                        !recoverySnapshot.Connected &&
                            DktProtocolConnectionCallbackGate.RequiresSessionVerification(
                                recoverySnapshot.RequiresSessionVerification,
                                _restartInProgress,
                                _protocolStoppingForRestart));
                }
            }
            UpdateProtocolStateView(sender, delegate(StateView view)
            {
                view.SetSecsGemConnected(connected);
                view.SetControlStateChangeEnabled(protocol.CanChangeControlState);
                view.SetRestartEnabled(true);
            });
        }

        private void Protocol_CommunicatedChanged(object sender, bool established)
        {
            UpdateProtocolStateView(sender, delegate(StateView view) { view.SetSecsGemEstablished(established); });
        }

        private void Protocol_ControlStateChanged(object sender, ControlState state)
        {
            UpdateProtocolStateView(sender, delegate(StateView view) { view.SetSecsGemControlState(state); });
        }

        private void Protocol_ExpectedOfflineRequested(object sender, EventArgs e)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol != null)
            {
                var recoverySnapshot = protocol.CaptureRecoverySnapshot();
                lock (_restartSync)
                {
                    if (RecordRecoverySnapshotNoLock(protocol, recoverySnapshot) &&
                        !recoverySnapshot.RequiresSessionVerification)
                        _sessionRecovery.OnExpectedOffline();
                }
            }
        }

        private void Protocol_PeriodicPublishFaulted(object sender, DktPublisherFaultEventArgs e)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol == null || !ReferenceEquals(protocol, _protocol))
                return;

            var exception = e == null ? null : e.Exception;
            lock (_publishErrorSync)
                _periodicPublishError = exception == null ? "Periodic report failed." : exception.Message;
            Debugs.Get.DktSecsGem.Error(exception == null ? "DKT periodic report failed." : exception.ToString());
            InvokeOnUi(UpdateRuntimeStatus);
        }

        private void Protocol_PeriodicPublishSucceeded(object sender, EventArgs e)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol == null || !ReferenceEquals(protocol, _protocol))
                return;

            lock (_publishErrorSync)
                _periodicPublishError = null;
            InvokeOnUi(UpdateRuntimeStatus);
        }

        private void Protocol_ControlStatePublishFaulted(object sender, DktPublisherFaultEventArgs e)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol == null || !ReferenceEquals(protocol, _protocol))
                return;

            var exception = e == null ? null : e.Exception;
            var error = exception == null ? "Control-state report failed." : exception.Message;
            var changed = false;
            lock (_publishErrorSync)
            {
                changed = !string.Equals(_controlStatePublishError, error, StringComparison.Ordinal);
                _controlStatePublishError = error;
            }
            if (changed)
            {
                Debugs.Get.DktSecsGem.Error(exception == null ? "DKT control-state report failed." : exception.ToString());
                InvokeOnUi(UpdateRuntimeStatus);
            }
            if (exception is DktOnlineLocalCompletionTimeoutException ||
                exception is DktOnlineLocalCompletionFenceException)
            {
                if (!ReconcileProtocolRecoveryAfterLifecycle(protocol, true, true))
                    protocol.RearmTimedOutOnlineLocalRecovery();
            }
        }

        private void Protocol_ControlStatePublishSucceeded(object sender, EventArgs e)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol == null || !ReferenceEquals(protocol, _protocol))
                return;

            // CEID 1001 상태 확인 뒤 새 단절이 끼어들면 이전 검증으로 새 incident를
            // 지우지 않도록 recovery generation을 상태 확인보다 먼저 확보한다.
            var incidentGeneration = _sessionRecovery.CaptureIncidentGeneration();

            // Protocol lifecycle snapshot을 먼저 확보하고 restart lock에서는 버전과
            // source를 함께 비교하여 이전 callback이 최신 단절을 덮지 않게 한다.
            var recoverySnapshot = protocol.CaptureRecoverySnapshot();
            if (recoverySnapshot.VerifiedOnlineLocalSession)
            {
                lock (_restartSync)
                {
                    RecordRecoverySnapshotNoLock(protocol, recoverySnapshot);
                    if (!_restartInProgress && !_shutdownRequested &&
                        ReferenceEquals(protocol, _protocol))
                        _sessionRecovery.TryVerifySession(incidentGeneration);
                }
            }

            lock (_publishErrorSync)
                _controlStatePublishError = null;
            InvokeOnUi(UpdateRuntimeStatus);
        }

        private void Protocol_ImmediateReportPublishFaulted(object sender, DktPublisherFaultEventArgs e)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol == null || !ReferenceEquals(protocol, _protocol))
                return;

            var exception = e == null ? null : e.Exception;
            lock (_publishErrorSync)
                _immediateReportPublishError = exception == null ? "Immediate report failed." : exception.Message;
            Debugs.Get.DktSecsGem.Error(exception == null ? "DKT immediate report failed." : exception.ToString());
            InvokeOnUi(UpdateRuntimeStatus);
        }

        private void Protocol_ImmediateReportPublishSucceeded(object sender, EventArgs e)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol == null || !ReferenceEquals(protocol, _protocol))
                return;

            lock (_publishErrorSync)
                _immediateReportPublishError = null;
            InvokeOnUi(UpdateRuntimeStatus);
        }

        private void ClearPublishErrors()
        {
            lock (_publishErrorSync)
            {
                _periodicPublishError = null;
                _controlStatePublishError = null;
                _immediateReportPublishError = null;
            }
        }

        private string GetPublishError()
        {
            lock (_publishErrorSync)
            {
                var errors = new List<string>();
                if (!string.IsNullOrWhiteSpace(_periodicPublishError))
                    errors.Add(_periodicPublishError);
                if (!string.IsNullOrWhiteSpace(_controlStatePublishError))
                    errors.Add(_controlStatePublishError);
                if (!string.IsNullOrWhiteSpace(_immediateReportPublishError))
                    errors.Add(_immediateReportPublishError);
                return string.Join(Environment.NewLine, errors.ToArray());
            }
        }

        private void SubscribeHostEvents()
        {
            if (_hostEventsSubscribed)
                return;

            _rf.RunModeChanged += RF_RunModeChanged;
            _rf.AlarmedChanged += RF_AlarmedChanged;
            _rf.AlarmStateChanged += RF_AlarmStateChanged;
            _hostEventsSubscribed = true;
        }

        private void UnsubscribeHostEvents()
        {
            if (!_hostEventsSubscribed)
                return;

            _rf.RunModeChanged -= RF_RunModeChanged;
            _rf.AlarmedChanged -= RF_AlarmedChanged;
            _rf.AlarmStateChanged -= RF_AlarmStateChanged;
            _hostEventsSubscribed = false;
        }

        private void RF_RunModeChanged(object sender, REFLOW_MODE mode)
        {
            try
            {
                ReportEquipmentStateChanged();
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private void RF_AlarmedChanged(object sender, bool alarmed)
        {
            try
            {
                ReportEquipmentStateChanged();
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private void RF_AlarmStateChanged(object sender, int sourceAlarmId, bool isSet, string text)
        {
            try
            {
                ReportAlarmSetClear(sourceAlarmId, isSet);
            }
            catch (Exception ex)
            {
                Debugs.Get.DktSecsGem.Error(ex);
            }
        }

        private void InitRtpmStatusTimer(bool on)
        {
            if (on)
            {
                if (_rtpmStatusTimer != null)
                    return;

                _rtpmStatusTimer = new Timer();
                _rtpmStatusTimer.Interval = RtpmStatusRefreshIntervalMilliseconds;
                _rtpmStatusTimer.Tick += RtpmStatusTimer_Tick;
                _rtpmStatusTimer.Start();
            }
            else if (_rtpmStatusTimer != null)
            {
                _rtpmStatusTimer.Stop();
                _rtpmStatusTimer.Tick -= RtpmStatusTimer_Tick;
                _rtpmStatusTimer.Dispose();
                _rtpmStatusTimer = null;
            }
        }

        private void RtpmStatusTimer_Tick(object sender, EventArgs e)
        {
            var protocol = _protocol;
            if (_sessionRecovery.ShouldRestart(
                protocol != null && protocol.IsAwaitingOnlineLocalCompletion))
            {
                bool restartAttempted;
                var restarted = RestartProtocol(true, out restartAttempted);
                if (restartAttempted)
                {
                    Debugs.Get.DktSecsGem.Info(
                        "DKT HSMS session recovery attempted. Result=" + restarted);
                }
            }
            UpdateRuntimeStatus();
        }

        private void UpdateRuntimeStatus()
        {
            var view = _stateView;
            if (view == null || view.IsDisposed || view.Disposing)
                return;

            if (!string.IsNullOrWhiteSpace(_protocolError))
            {
                view.SetRuntimeStatus(
                    "StateSecsGemRuntimeError",
                    "SECS/GEM error",
                    DktRuntimeStatusKind.Error);
                return;
            }

            string equipmentError;
            if (!ReflowProcessSnapshotSource.TryValidateConfiguration(_rf.Pv, out equipmentError))
            {
                view.SetRuntimeStatus(
                    "StateEquipmentConfigurationError",
                    "Check DKT equipment settings",
                    DktRuntimeStatusKind.Error);
                return;
            }

            var protocol = _protocol;
            if (protocol == null || !protocol.Connected)
            {
                view.SetRuntimeStatus(
                    "StateHostDisconnected",
                    "Waiting for SECS/GEM host",
                    DktRuntimeStatusKind.Waiting);
                return;
            }
            if (!protocol.Communicated)
            {
                view.SetRuntimeStatus(
                    "StateCommunicationWaiting",
                    "Waiting for SECS/GEM communication",
                    DktRuntimeStatusKind.Waiting);
                return;
            }
            if (protocol.ControlState != ControlState.Local)
            {
                view.SetRuntimeStatus(
                    "StateControlOffline",
                    "Control state is Offline",
                    DktRuntimeStatusKind.Waiting);
                return;
            }

            var publishError = GetPublishError();
            if (!string.IsNullOrWhiteSpace(publishError))
            {
                view.SetRuntimeStatus(
                    "StateReportFailed",
                    "SECS/GEM send failed",
                    DktRuntimeStatusKind.Error);
                return;
            }

            var source = System.Threading.Volatile.Read(ref _rtpmFileSource);
            var ready = source != null && source.DataReady;
            var detail = source == null ? "RtpmResultFileWaiting" : source.Detail;
            view.SetRuntimeStatus(
                detail,
                Langs.Text(detail, "RTPM result unavailable"),
                ready ? DktRuntimeStatusKind.Normal : DktRuntimeStatusKind.Waiting);
        }

        private void InitStateView(bool on)
        {
            if (on)
            {
                if (_stateView != null)
                    return;

                _stateView = new StateView();
                _stateViewPreferredWidth = _stateView.Width;
                _stateView.BtnOfflineClicked += StateView_BtnOfflineClicked;
                _stateView.BtnLocalClicked += StateView_BtnLocalClicked;
                _stateView.BtnRestartSecsGemClicked += StateView_BtnRestartSecsGemClicked;

                var mainForm = _rf.MainForm;
                if (mainForm == null)
                    _stateView.Show();
                else
                    _stateView.Show(mainForm);

                if (mainForm != null)
                {
                    mainForm.LocationChanged -= MainForm_StateViewLayoutChanged;
                    mainForm.SizeChanged -= MainForm_StateViewLayoutChanged;
                    mainForm.Resize -= MainForm_StateViewLayoutChanged;
                    mainForm.LocationChanged += MainForm_StateViewLayoutChanged;
                    mainForm.SizeChanged += MainForm_StateViewLayoutChanged;
                    mainForm.Resize += MainForm_StateViewLayoutChanged;
                }

                ApplyStateViewLayout();
                UpdateStateViewSnapshot();
            }
            else if (_stateView != null)
            {
                var mainForm = _rf.MainForm;
                if (mainForm != null)
                {
                    mainForm.LocationChanged -= MainForm_StateViewLayoutChanged;
                    mainForm.SizeChanged -= MainForm_StateViewLayoutChanged;
                    mainForm.Resize -= MainForm_StateViewLayoutChanged;
                }

                _stateView.BtnOfflineClicked -= StateView_BtnOfflineClicked;
                _stateView.BtnLocalClicked -= StateView_BtnLocalClicked;
                _stateView.BtnRestartSecsGemClicked -= StateView_BtnRestartSecsGemClicked;
                _stateView.Close();
                _stateView.Dispose();
                _stateView = null;
            }
        }

        private void StateView_BtnOfflineClicked(object sender, EventArgs e)
        {
            try
            {
                var protocol = _protocol;
                if (protocol == null || !protocol.CanChangeControlState)
                {
                    _protocolError = "DKT SECS/GEM이 시작되지 않았습니다.";
                    UpdateStateViewSnapshot();
                    return;
                }

                protocol.ChangeControlState(ControlState.Offline);
            }
            catch (Exception ex)
            {
                _protocolError = ex.Message;
                Debugs.Get.DktSecsGem.Error(ex);
                UpdateStateViewSnapshot();
            }
        }

        private void StateView_BtnLocalClicked(object sender, EventArgs e)
        {
            try
            {
                var protocol = _protocol;
                if (protocol == null || !protocol.CanChangeControlState)
                {
                    _protocolError = "DKT SECS/GEM이 시작되지 않았습니다.";
                    UpdateStateViewSnapshot();
                    return;
                }

                protocol.ChangeControlState(ControlState.Local);
            }
            catch (Exception ex)
            {
                _protocolError = ex.Message;
                Debugs.Get.DktSecsGem.Error(ex);
                UpdateStateViewSnapshot();
            }
        }

        private void StateView_BtnRestartSecsGemClicked(object sender, EventArgs e)
        {
            RestartProtocol();
        }

        private void UpdateProtocolStateView(object sender, Action<StateView> update)
        {
            var protocol = sender as DktGemProtocol;
            if (protocol == null || update == null || !ReferenceEquals(protocol, _protocol))
                return;

            InvokeOnUi(delegate
            {
                if (!ReferenceEquals(protocol, _protocol))
                    return;
                var view = _stateView;
                if (view == null || view.IsDisposed || view.Disposing)
                    return;
                update(view);
                UpdateRuntimeStatus();
            });
        }

        private void UpdateStateViewSnapshot()
        {
            var view = _stateView;
            if (view == null || view.IsDisposed || view.Disposing)
                return;

            var protocol = _protocol;
            view.UpdateSettings();
            view.SetSecsGemConnected(protocol != null && protocol.Connected);
            view.SetSecsGemEstablished(protocol != null && protocol.Communicated);
            view.SetSecsGemControlState(protocol == null ? ControlState.Offline : protocol.ControlState);
            view.SetControlStateChangeEnabled(protocol != null && protocol.CanChangeControlState);
            UpdateRuntimeStatus();
        }

        private void InvokeOnUi(Action action)
        {
            if (action == null)
                return;

            Control dispatcher = _rf.MainForm;
            if ((dispatcher == null || dispatcher.IsDisposed || dispatcher.Disposing) && _stateView != null)
                dispatcher = _stateView;
            if (dispatcher != null && !dispatcher.IsDisposed && !dispatcher.Disposing && dispatcher.InvokeRequired)
            {
                try
                {
                    dispatcher.BeginInvoke(new Action(delegate
                    {
                        if (_initialized)
                            action();
                    }));
                }
                catch (ObjectDisposedException)
                {
                }
                catch (InvalidOperationException)
                {
                }
                return;
            }

            if (_initialized)
                action();
        }

        public void SetMultiTaskingLayout(bool enabled)
        {
            _multiTaskingEnabled = enabled;
            ApplyStateViewLayout();
        }

        private void MainForm_StateViewLayoutChanged(object sender, EventArgs e)
        {
            if (_stateViewLayoutUpdating)
                return;
            ApplyStateViewLayout();
        }

        private void ApplyStateViewLayout()
        {
            var mainForm = _rf.MainForm;
            if (mainForm == null || _stateView == null || _stateView.IsDisposed)
                return;
            if (HandleStateViewForMainFormMinimized(mainForm))
                return;

            if (!_multiTaskingEnabled)
            {
                HideStateView();
                return;
            }

            var navigatorMode = !mainForm.MaximizeBox && Screen.AllScreens.Length <= 1;
            _stateViewLayoutUpdating = true;
            try
            {
                if (!navigatorMode)
                {
                    var workingArea = GetWorkingArea(mainForm);
                    var stateWidth = GetStateViewTargetWidth(workingArea);
                    var mainWidth = Math.Max(MinimumMainFormWidthWithStateView, workingArea.Width - stateWidth);
                    mainWidth = Math.Min(mainWidth, workingArea.Width);
                    _rf.ChangeMainFormLocation(new Point(workingArea.Left, workingArea.Top));
                    _rf.ChangeMainFormWidth(mainWidth);
                    _rf.ChangeMainFormHeight(workingArea.Height);
                }

                AlignStateViewToMainRemainder();
            }
            finally
            {
                _stateViewLayoutUpdating = false;
            }
        }

        private void AlignStateViewToMainRemainder()
        {
            var mainForm = _rf.MainForm;
            if (mainForm == null || _stateView == null || _stateView.IsDisposed)
                return;
            if (HandleStateViewForMainFormMinimized(mainForm))
                return;

            var workingArea = GetWorkingArea(mainForm);
            var width = GetStateViewTargetWidth(workingArea);
            if (width <= 0)
            {
                HideStateView();
                return;
            }

            var stateLeft = Math.Max(workingArea.Left,
                Math.Min(mainForm.Right, workingArea.Right - width));
            if (Screen.AllScreens.Length <= 1)
            {
                stateLeft = Math.Max(mainForm.Right, workingArea.Left);
                if (stateLeft >= workingArea.Right)
                    stateLeft = Math.Max(workingArea.Left, workingArea.Right - width);
                width = Math.Max(0, workingArea.Right - stateLeft);
            }
            if (!_stateView.Visible)
                _stateView.Show(mainForm);
            _stateView.Bounds = new Rectangle(stateLeft, workingArea.Top, width, workingArea.Height);
            _stateView.BringToFront();
        }

        private bool HandleStateViewForMainFormMinimized(Form mainForm)
        {
            if (mainForm == null || mainForm.WindowState != FormWindowState.Minimized)
                return false;
            HideStateView();
            return true;
        }

        private void HideStateView()
        {
            if (_stateView != null && !_stateView.IsDisposed && _stateView.Visible)
                _stateView.Hide();
        }

        private static Rectangle GetWorkingArea(Form mainForm)
        {
            if (mainForm.Bounds.Width > 0 && mainForm.Bounds.Height > 0)
                return Screen.FromRectangle(mainForm.Bounds).WorkingArea;
            return Screen.FromControl(mainForm).WorkingArea;
        }

        private int GetStateViewTargetWidth(Rectangle workingArea)
        {
            var preferredWidth = _stateViewPreferredWidth > 0
                ? _stateViewPreferredWidth
                : _stateView == null ? 0 : _stateView.Width;
            if (preferredWidth <= 0)
                return 0;
            return Math.Min(preferredWidth, Math.Max(0, workingArea.Width - MinimumMainFormWidthWithStateView));
        }
    }
}
