using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using DktSecsGem.Contract;
using DktSecsGem.Core;
using DktSecsGem.Integration;
using DktSecsGem.Models;
using DktSecsGem.Serialization;
using GEM2_STANDARD;

namespace DktSecsGem.Gem
{
    /// <summary>DKT monitoring-only adapter using standard scalar process VIDs and compact RTPM lists.</summary>
    public sealed class DktGemProtocol : Gem2, IDktPeriodicReportSink, IDktImmediateReportSink
    {
        private const int ControlStateReportRetryDelayMilliseconds = 1000;
        private const int ControlStateCallbackDrainDelayMilliseconds = 1;
        private const int NativeReportCompletedEventId = 612;

        private readonly object _lifecycleSync = new object();
        private readonly object _nativePublishSync = new object();
        private readonly object _nativeReportCompletionSync = new object();
        private readonly object _onlineLocalCompletionTimerSync = new object();
        private readonly PeriodicSnapshotPublisher _publisher;
        private readonly DktImmediateReportCoordinator _immediateReports;
        private readonly IProcessSnapshotSequencer _processSequencer;
        private readonly IDktSnapshotSource _source;
        private readonly DktObjectSerializer _serializer = new DktObjectSerializer();
        private IObjectWriter _objectWriter;
        private readonly DktHsmsSettings _hsmsSettings;
        private readonly System.Threading.Timer _controlStateReportRetryTimer;
        private OnlineLocalCompletionTimeoutState _onlineLocalCompletionTimerState;
        private readonly Dictionary<int, DktAlarmDefinition> _alarmDefinitions = new Dictionary<int, DktAlarmDefinition>();
        private readonly Queue<ControlStateReportRequest> _controlStateReports = new Queue<ControlStateReportRequest>();
        private readonly Dictionary<int, long> _nativeReportCompletionCounts = new Dictionary<int, long>();
        private readonly DktNativeReportCompletionCoordinator _onlineLocalCompletions =
            new DktNativeReportCompletionCoordinator();
        private bool _started;
        private bool _nativeCleanupRequired;
        private bool _stopping;
        private bool _disposing;
        private bool _disposed;
        private bool _nativeOfflineTransitionPending;
        private bool _controlStateReportDraining;
        private bool _publishOnlineLocalSynchronously;
        private bool _offlineRequested;
        private long _sessionEpoch;
        private long _availabilityEpoch;
        private long _controlStateReportSequence;
        private long _onlineLocalScheduledEpoch = -1;
        private long _onlineLocalReportedEpoch = -1;
        private long _onlineLocalCompletedEpoch = -1;
        private long _recoverySnapshotSequence;

        private sealed class ControlStateReportRequest
        {
            public ControlStateReportRequest(long sequence, long sessionEpoch, long availabilityEpoch, int ceid, ControlState controlState)
            {
                Sequence = sequence;
                SessionEpoch = sessionEpoch;
                AvailabilityEpoch = availabilityEpoch;
                Ceid = ceid;
                ControlState = controlState;
            }

            public long Sequence { get; private set; }
            public long SessionEpoch { get; private set; }
            public long AvailabilityEpoch { get; private set; }
            public int Ceid { get; private set; }
            public ControlState ControlState { get; private set; }
            public DktNativeReportCompletionCoordinator.Registration NativeCompletionRegistration { get; set; }
        }

        private sealed class OnlineLocalCompletionTimeoutState
        {
            public OnlineLocalCompletionTimeoutState(
                DktNativeReportCompletionCoordinator.Registration registration)
            {
                Registration = registration;
            }

            public DktNativeReportCompletionCoordinator.Registration Registration { get; private set; }
            public System.Threading.Timer Timer { get; set; }
        }

        public DktGemProtocol(IDktSnapshotSource source)
            : this(
                source,
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Settings",
                    "DKT_SECS_GEM",
                    "EZGEM.RPT"),
                null) { }

        public DktGemProtocol(IDktSnapshotSource source, string reportFilePath)
            : this(source, reportFilePath, null) { }

        public DktGemProtocol(IDktSnapshotSource source, string reportFilePath, DktHsmsSettings hsmsSettings)
        {
            if (source == null) throw new ArgumentNullException("source");
            if (string.IsNullOrWhiteSpace(reportFilePath)) throw new ArgumentException("A DKT EZGEM.RPT path is required.", "reportFilePath");
            ReportFilePath = Path.GetFullPath(reportFilePath);
            var reportDirectory = Path.GetDirectoryName(ReportFilePath);
            if (!string.IsNullOrWhiteSpace(reportDirectory))
                Directory.CreateDirectory(reportDirectory);
            _hsmsSettings = hsmsSettings;
            if (_hsmsSettings != null)
                _hsmsSettings.Validate();
            _source = source;
            _processSequencer = new ProcessSnapshotSequencer();
            _objectWriter = new Gem2StandardObjectWriter(Gem);
            var publishInterval = _hsmsSettings == null
                ? DktProtocolContract.DefaultPublishInterval
                : _hsmsSettings.GetPeriodicReportInterval();
            _publisher = new PeriodicSnapshotPublisher(source, this, new SystemUtcClock(), publishInterval, _processSequencer);
            _immediateReports = new DktImmediateReportCoordinator(source, _processSequencer, this);
            _controlStateReportRetryTimer = new System.Threading.Timer(
                ControlStateReportRetryTimerCallback,
                null,
                System.Threading.Timeout.Infinite,
                System.Threading.Timeout.Infinite);
            _publisher.Published += OnPeriodicPublished;
            _publisher.Faulted += OnPeriodicPublishFaulted;
        }

        public string ReportFilePath { get; private set; }
        public bool IsPeriodicPublisherRunning { get { return _publisher.IsRunning; } }
        public TimeSpan PeriodicReportInterval { get { return _publisher.Interval; } }
        public bool CanChangeControlState
        {
            get
            {
                lock (_lifecycleSync)
                    return _started && !_stopping && !_disposing && !_disposed &&
                        !_nativeOfflineTransitionPending;
            }
        }
        internal bool RequiresSessionVerificationAfterDisconnect
        {
            get
            {
                lock (_lifecycleSync)
                    return _started && !_offlineRequested;
            }
        }
        internal bool IsAwaitingOnlineLocalCompletion
        {
            get { return _onlineLocalCompletions.IsAwaitingCompletion; }
        }

        internal bool HasVerifiedOnlineLocalSession
        {
            get
            {
                lock (_lifecycleSync)
                    return _started && !_stopping && !_disposing && !_disposed &&
                        Connected && Communicated && ControlState == ControlState.Local &&
                        _onlineLocalCompletedEpoch == _availabilityEpoch;
            }
        }

        internal DktProtocolRecoverySnapshot CaptureRecoverySnapshot()
        {
            lock (_lifecycleSync)
            {
                return new DktProtocolRecoverySnapshot(
                    ++_recoverySnapshotSequence,
                    Connected,
                    _started && !_offlineRequested,
                    _started && !_stopping && !_disposing && !_disposed &&
                        Connected && Communicated && ControlState == ControlState.Local &&
                        _onlineLocalCompletedEpoch == _availabilityEpoch);
            }
        }

        internal void RearmTimedOutOnlineLocalRecovery()
        {
            _onlineLocalCompletions.RearmNativeRecycleRequest();
        }
        public event EventHandler<DktPublisherFaultEventArgs> PeriodicPublishFaulted;
        public event EventHandler PeriodicPublishSucceeded;
        public event EventHandler<DktPublisherFaultEventArgs> ControlStatePublishFaulted;
        public event EventHandler ControlStatePublishSucceeded;
        public event EventHandler ExpectedOfflineRequested;
        public event EventHandler<DktPublisherFaultEventArgs> ImmediateReportPublishFaulted;
        public event EventHandler ImmediateReportPublishSucceeded;

        public string GetCurrentGemLogFilePath()
        {
            var path = string.Empty;
            Gem.GetCurLogFile(ref path);
            return string.IsNullOrWhiteSpace(path) ? GetDefaultGemLogFilePath() : path;
        }

        public override void Start()
        {
            var updatePublisherState = false;
            try
            {
                lock (_lifecycleSync)
                {
                    ThrowIfDisposed();
                    if (_started) return;
                    if (_stopping || _disposing)
                        throw new InvalidOperationException("DKT SECS/GEM is stopping.");

                    lock (_nativePublishSync)
                    {
                        Gem.SetReportFilePath(ReportFilePath);
                        RegisterDktContract();
                        EnsureDktReportDefinition();
                        ApplyHsmsSettings();
                        CheckNativeResult(Gem.DisableAutoReply(1, 15), "disable S1F15 auto reply");
                        CheckNativeResult(Gem.DisableAutoReply(1, 17), "disable S1F17 auto reply");
                        CheckNativeResult(Gem.DisableAutoReply(2, 15), "disable S2F15 auto reply");
                        CheckNativeResult(Gem.DisableAutoReply(2, 41), "disable S2F41 auto reply");
                        WriteInitialValues();
                        _nativeCleanupRequired = true;
                        var nativeStartResult = Gem.Start();
                        if (nativeStartResult != 0)
                            throw new InvalidOperationException(
                                "EZGEM start failed with code " + nativeStartResult.ToString(CultureInfo.InvariantCulture) + ".");
                        _started = true;
                        InvalidateSessionNoLock();
                        ChangeControlState(ControlState.Local);
                        updatePublisherState = true;
                    }
                }
            }
            catch (Exception startException)
            {
                _publisher.Stop();
                lock (_lifecycleSync)
                {
                    InvalidateSessionNoLock();
                    _stopping = _nativeCleanupRequired;
                }

                Exception cleanupException = null;
                if (_nativeCleanupRequired)
                {
                    try
                    {
                        int nativeStopResult;
                        lock (_nativePublishSync)
                            nativeStopResult = Gem == null ? 0 : Gem.Stop();
                        if (nativeStopResult != 0)
                            throw new InvalidOperationException(
                                "EZGEM cleanup failed with code " + nativeStopResult.ToString(CultureInfo.InvariantCulture) + ".");
                    }
                    catch (Exception ex)
                    {
                        cleanupException = ex;
                    }
                }

                lock (_lifecycleSync)
                {
                    if (cleanupException == null)
                    {
                        _nativeCleanupRequired = false;
                        _started = false;
                        base.OnConnectedChanged(false);
                        base.OnCommunicatedChanged(false);
                        base.OnControlStateChanged(ControlState.Offline);
                    }
                    _stopping = false;
                    System.Threading.Monitor.PulseAll(_lifecycleSync);
                }

                if (cleanupException != null)
                    throw new AggregateException("DKT SECS/GEM start and cleanup both failed.", startException, cleanupException);
                throw;
            }

            if (updatePublisherState)
                UpdatePublisherState(true);
        }

        public override void ChangeControlState(ControlState controlState)
        {
            long offlineCompletionBaseline = -1;
            long offlineSessionEpoch = -1;
            lock (_lifecycleSync)
            {
                ThrowIfDisposed();
                if (!_started || _stopping || _disposing)
                    throw new InvalidOperationException("DKT SECS/GEM is not available for a control-state change.");
                if (_nativeOfflineTransitionPending)
                    throw new InvalidOperationException("DKT SECS/GEM is completing the Offline transition.");

                if (controlState != ControlState.Offline)
                {
                    _offlineRequested = false;
                    base.ChangeControlState(controlState);
                    return;
                }

                _offlineRequested = true;
                _onlineLocalCompletions.RearmNativeRecycleRequest();
                RaiseExpectedOfflineRequested();
                if (ControlState == ControlState.Offline)
                    return;

                // EZGem's GoOffline tears down HSMS immediately. Publish CEID 1000 first,
                // then defer GoOffline until the native S6F12 transaction callback has
                // completed so the vendor message handle cannot be freed mid-callback.
                offlineCompletionBaseline = CaptureNativeReportCompletionCount(
                    DktProtocolContract.ControlOfflineCeid);
                offlineSessionEpoch = _sessionEpoch;
                _nativeOfflineTransitionPending = true;
                try
                {
                    OnControlStateChanged(ControlState.Offline);
                }
                catch
                {
                    _nativeOfflineTransitionPending = false;
                    throw;
                }
            }

            QueueNativeOfflineTransition(offlineSessionEpoch, offlineCompletionBaseline);
        }

        public override void Stop()
        {
            lock (_lifecycleSync)
            {
                while (_stopping)
                    System.Threading.Monitor.Wait(_lifecycleSync);
                if (!_started && !_nativeCleanupRequired)
                    return;

                _stopping = true;
                _nativeOfflineTransitionPending = false;
                _publisher.Stop();
                InvalidateSessionNoLock();
            }

            Exception stopException = null;
            try
            {
                int nativeStopResult;
                lock (_nativePublishSync)
                    nativeStopResult = Gem == null ? 0 : Gem.Stop();
                if (nativeStopResult != 0)
                    throw new InvalidOperationException(
                        "EZGEM stop failed with code " + nativeStopResult.ToString(CultureInfo.InvariantCulture) + ".");
            }
            catch (Exception ex)
            {
                stopException = ex;
            }

            lock (_lifecycleSync)
            {
                if (stopException == null)
                {
                    _nativeCleanupRequired = false;
                    _started = false;
                    StopOnlineLocalCompletionTimer(null);
                    _onlineLocalCompletions.ResetAfterNativeStop();
                    InvalidateSessionNoLock();
                    base.OnConnectedChanged(false);
                    base.OnCommunicatedChanged(false);
                    base.OnControlStateChanged(ControlState.Offline);
                }
                _stopping = false;
                System.Threading.Monitor.PulseAll(_lifecycleSync);
            }

            if (stopException != null)
                throw stopException;
        }

        public override void Dispose()
        {
            lock (_lifecycleSync)
            {
                while (_disposing)
                    System.Threading.Monitor.Wait(_lifecycleSync);
                if (_disposed) return;
                _disposing = true;
            }

            var disposed = false;
            try
            {
                Stop();
                _publisher.Published -= OnPeriodicPublished;
                _publisher.Faulted -= OnPeriodicPublishFaulted;
                _publisher.Dispose();
                _controlStateReportRetryTimer.Dispose();
                StopOnlineLocalCompletionTimer(null);
                lock (_nativePublishSync)
                {
                    var objectWriter = _objectWriter as IDisposable;
                    _objectWriter = null;
                    if (objectWriter != null)
                        objectWriter.Dispose();

                    // CEZGemPlusLib.Stop already frees its callback GCHandles. Calling its
                    // IDisposable afterwards frees them a second time; keep the established
                    // GEM2_STANDARD pattern of detaching managed events and clearing Gem only.
                    base.Dispose();
                    disposed = true;
                }
            }
            finally
            {
                lock (_lifecycleSync)
                {
                    if (disposed)
                        _disposed = true;
                    _disposing = false;
                    System.Threading.Monitor.PulseAll(_lifecycleSync);
                }
            }
        }

        public DktPeriodicReport TickOnce() { return _publisher.TickOnce(); }

        public void RegisterAlarm(DktAlarmDefinition definition)
        {
            if (definition == null) throw new ArgumentNullException("definition");
            lock (_lifecycleSync)
            {
                ThrowIfDisposed();
                if (_started) throw new InvalidOperationException("DKT alarms must be registered before GEM Start.");
                _alarmDefinitions[definition.AlarmId] = definition;
            }
        }

        public bool ReportEquipmentStateChanged()
        {
            if (!CanPublishToHost())
                return false;

            try
            {
                var published = _immediateReports.ReportEquipmentStateChanged(DateTime.UtcNow);
                if (published)
                    OnImmediateReportPublishSucceeded();
                return published;
            }
            catch (Exception ex)
            {
                OnImmediateReportPublishFaulted(ex);
                throw;
            }
        }

        public bool ReportAlarmSetClear(int alarmId, bool isSet)
        {
            if (!CanPublishToHost())
                return false;

            try
            {
                DktAlarmDefinition definition;
                lock (_lifecycleSync)
                {
                    if (!_alarmDefinitions.TryGetValue(alarmId, out definition))
                        throw new InvalidOperationException("DKT ALID " + alarmId + " was not registered before Start.");
                }

                var published = _immediateReports.ReportAlarmSetClear(
                    new DktAlarmNotification(definition, isSet, DateTime.UtcNow),
                    DateTime.UtcNow);
                if (published)
                    OnImmediateReportPublishSucceeded();
                return published;
            }
            catch (Exception ex)
            {
                OnImmediateReportPublishFaulted(ex);
                throw;
            }
        }

        public bool Publish(DktPeriodicReport report)
        {
            if (report == null) throw new ArgumentNullException("report");
            UpdatePublisherState(true);
            lock (_lifecycleSync)
            {
                lock (_nativePublishSync)
                {
                    if (!CanPublishToHostNoLock()) return false;
                    if (_onlineLocalReportedEpoch != _availabilityEpoch) return false;
                    UpdateContext(report.Process, null);
                    UpdateProcessValues(report.Process);
                    UpdateRtpmValues(report.Rtpm);
                    SendDktEventReport(DktProtocolContract.PeriodicCeid);
                    return true;
                }
            }
        }

        public bool PublishEquipmentStateChanged(ProcessSnapshot process)
        {
            if (process == null) throw new ArgumentNullException("process");
            lock (_lifecycleSync)
            {
                lock (_nativePublishSync)
                {
                    if (!CanPublishToHostNoLock()) return false;
                    UpdateContext(process, null);
                    SendDktEventReport(DktProtocolContract.EquipmentStateChangedCeid);
                    return true;
                }
            }
        }

        public bool PublishAlarmSetClear(ProcessSnapshot process, DktAlarmNotification alarm)
        {
            if (process == null) throw new ArgumentNullException("process");
            if (alarm == null) throw new ArgumentNullException("alarm");
            lock (_lifecycleSync)
            {
                lock (_nativePublishSync)
                {
                    if (!CanPublishToHostNoLock()) return false;
                    UpdateContext(process, alarm);
                    SendDktS5F1AlarmReport(alarm.Definition.AlarmId, alarm.IsSet);
                    SendDktEventReport(DktProtocolContract.AlarmSetClearCeid);
                    return true;
                }
            }
        }

        protected override void OnS2F41Received(int id, short wbit, int length)
        {
            try
            {
                lock (_nativePublishSync)
                {
                    ThrowIfDisposed();
                    var replyId = CreateDktReply(id, "S2F42");
                    CheckNativeResult(Gem.OpenListItem(replyId), "open S2F42 root list");
                    CheckNativeResult(Gem.AddBinaryItem(replyId, DktProtocolContract.StrictOneWayHcack), "write S2F42 HCACK");
                    CheckNativeResult(Gem.OpenListItem(replyId), "open S2F42 CPACK list");
                    CheckNativeResult(Gem.CloseListItem(replyId), "close S2F42 CPACK list");
                    CheckNativeResult(Gem.CloseListItem(replyId), "close S2F42 root list");
                    CheckNativeResult(Gem.SendMsg(replyId), "send S2F42");
                }
            }
            catch (Exception ex)
            {
                OnImmediateReportPublishFaulted(ex);
            }
        }

        private void RegisterDktContract()
        {
            ResetSVID();
            foreach (var item in DktProtocolContract.GetSvidDefinitions())
            {
                AddSVID(item.Id, item.Name, item.Unit, item.Format);
                CheckNativeResult(Gem.AddSVID(item.Id, item.Name, item.Format, item.Unit), "register SVID " + item.Id);
            }

            RegisterDktEcids();

            ResetCEID();
            RegisterDktCeid(1000, "CONTROL_STATUS_CHANGE_OFFLINE", "Control changed to Offline");
            RegisterDktCeid(1001, "CONTROL_STATUS_CHANGE_ONLINE_LOCAL", "Control changed to Online Local");
            RegisterDktCeid(1003, "EQUIPMENT_STATE_CHANGE", "Equipment state changed");
            RegisterDktCeid(1004, "ALARM_SET_CLEAR", "Alarm set or clear");
            RegisterDktCeid(1100, "PERIODIC_PROCESS_RTPM", "Periodic process and RTPM monitoring snapshot");

            ResetALID();
            foreach (var definition in _alarmDefinitions.Values)
            {
                Alids[definition.AlarmId] = new ALID(definition.AlarmId, definition.AlarmText);
                CheckNativeResult(Gem.AddALID(definition.AlarmId, definition.AlarmText, string.Empty),
                    "register ALID " + definition.AlarmId);
            }
        }

        private void RegisterDktCeid(int id, string name, string comment)
        {
            AddCEID(id, name, comment);
            CheckNativeResult(Gem.AddCEID(id, name, comment), "register CEID " + id);
        }

        private void RegisterDktEcids()
        {
            var settings = _hsmsSettings ?? new DktHsmsSettings();
            ResetECID();
            RegisterDktEcid(3001, "TCP Port", "", "U2", settings.Port);
            RegisterDktEcid(3002, "Device ID", "", "U1", settings.DeviceId);
            RegisterDktEcid(3003, "T3 Timeout", "sec", "U1", settings.T3);
            RegisterDktEcid(3005, "T5 Timeout", "sec", "U1", settings.T5);
            RegisterDktEcid(3006, "T6 Timeout", "sec", "U1", settings.T6);
            RegisterDktEcid(3007, "T7 Timeout", "sec", "U1", settings.T7);
            RegisterDktEcid(3008, "T8 Timeout", "sec", "U1", settings.T8);
            RegisterDktEcid(3009, "LinkTestInterval", "sec", "U1", settings.LinkTestInterval);
            RegisterDktEcid(3010, "RetryLimit", "", "U1", settings.RetryCount);
            RegisterDktEcid(3011, "IP Address", "", "A", settings.IpAddress);
            RegisterDktEcid(3012, "Connection Mode", "", "A", settings.PassiveMode ? "Passive" : "Active");
            RegisterDktEcid(3103, "ConveyorSpeedUnit", "", "A", "mm/min");
        }

        private void RegisterDktEcid(int id, string name, string unit, string format, object value)
        {
            Ecids[id] = new ECID(id, name, unit, format, value);
            CheckNativeResult(Gem.AddECID(id, name, unit, format), "register ECID " + id);
            CheckNativeResult(Gem.SetECValue(id, Convert.ToString(value, CultureInfo.InvariantCulture)),
                "write ECID " + id);
        }

        private void ApplyHsmsSettings()
        {
            if (_hsmsSettings == null)
                return;

            _hsmsSettings.Validate();
            Gem.SetIP(_hsmsSettings.IpAddress);
            Gem.Port = unchecked((short)_hsmsSettings.Port);
            Gem.PassiveMode = (short)(_hsmsSettings.PassiveMode ? 1 : 0);
            Gem.DeviceID = checked((short)_hsmsSettings.DeviceId);
            Gem.T3 = checked((short)_hsmsSettings.T3);
            Gem.T5 = checked((short)_hsmsSettings.T5);
            Gem.T6 = checked((short)_hsmsSettings.T6);
            Gem.T7 = checked((short)_hsmsSettings.T7);
            Gem.T8 = checked((short)_hsmsSettings.T8);
            Gem.RetryCount = checked((short)_hsmsSettings.RetryCount);
            Gem.LinkTestInterval = checked((short)_hsmsSettings.LinkTestInterval);
            Gem.SetModelName(_hsmsSettings.ModelName ?? string.Empty);
            Gem.SetSoftRev(_hsmsSettings.SoftwareRevision ?? string.Empty);
            CheckNativeResult(Gem.SetTimeFormat(16), "set time format");
            Gem.SetLogRetention(30);
            Gem.SetMaxLogFileSize(10);
            var gemLogFilePath = GetDefaultGemLogFilePath();
            var gemLogDirectory = Path.GetDirectoryName(gemLogFilePath);
            if (!Directory.Exists(gemLogDirectory)) Directory.CreateDirectory(gemLogDirectory);
            Gem.SetLogFile(gemLogFilePath);
            Gem.EnableLog();
            Gem.CommRequest = 3;
        }

        private static string GetDefaultGemLogFilePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "GemLog", "GEM.LOG");
        }

        private void EnsureDktReportDefinition()
        {
            var directory = Path.GetDirectoryName(ReportFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory)) Directory.CreateDirectory(directory);
            var current = File.Exists(ReportFilePath) ? File.ReadAllText(ReportFilePath, Encoding.ASCII) : string.Empty;
            var merged = DktReportDefinition.Merge(current);
            if (!string.Equals(Normalize(current), Normalize(merged), StringComparison.Ordinal)) File.WriteAllText(ReportFilePath, merged, Encoding.ASCII);
            if (!DktReportDefinition.ContainsRequiredMapping(merged)) throw new InvalidOperationException("DKT CEID/RPTID mapping could not be prepared.");
        }

        private void WriteInitialValues()
        {
            var now = DateTime.UtcNow;
            var temperatures = new List<ProcessTemperature> { new ProcessTemperature("ENTRY", new[] { 0.0 }, new[] { 0.0 }) };
            for (int i = 1; i <= 13; i++) temperatures.Add(new ProcessTemperature("H" + i.ToString("00"), new[] { 0.0, 0.0 }, new[] { 0.0, 0.0 }));
            for (int i = 1; i <= 3; i++) temperatures.Add(new ProcessTemperature("C" + i.ToString("00"), new[] { 0.0 }, new[] { 0.0 }));
            var process = new ProcessSnapshot("UNKNOWN", string.Empty, now, 0, DktDataQuality.Invalid, DktEquipmentState.Down,
                temperatures, new ProcessValuePair(0, 0), new ProcessValuePair(0, 0),
                new[] { new BlowerGroupSnapshot(1, 0, 0), new BlowerGroupSnapshot(2, 0, 0), new BlowerGroupSnapshot(3, 0, 0), new BlowerGroupSnapshot(4, 0, 0) });
            UpdateContext(process, null);
            UpdateProcessValues(process);
            UpdateRtpmValues(RtpmMonitoringSnapshot.CreateUnavailable(now));
        }

        private void UpdateContext(ProcessSnapshot process, DktAlarmNotification alarm)
        {
            UpdateContext(process, alarm, ControlState);
        }

        private void UpdateContext(ProcessSnapshot process, DktAlarmNotification alarm, ControlState controlState)
        {
            Set(1000, controlState == ControlState.Local ? 4 : 1);
            Set(1001, (byte)process.EquipmentState);
            SetDktSvidValue(1010, process.JobProfile ?? string.Empty);
            SetDktSvidValue(1011, process.JobProfile ?? string.Empty);
            if (alarm == null)
            {
                Set(1002, 0); Set(1003, 0); SetDktSvidValue(1004, string.Empty);
            }
            else
            {
                Set(1002, alarm.IsSet ? 128 : 0);
                Set(1003, alarm.Definition.AlarmId);
                SetDktSvidValue(1004, alarm.Definition.AlarmText ?? string.Empty);
            }
        }

        private void UpdateProcessValues(ProcessSnapshot process)
        {
            if (process.Temperatures.Count != 17 || process.BlowerGroups.Count != 4) throw new InvalidOperationException("DKT P133S snapshot shape is invalid.");
            Set(2000, process.Temperatures[0].SetPoints[0]); Set(2100, process.Temperatures[0].ProcessValues[0]);
            for (int i = 0; i < 13; i++)
            {
                var row = process.Temperatures[i + 1];
                Set(2010 + i, row.SetPoints[0]); Set(2030 + i, row.SetPoints[1]);
                Set(2110 + i, row.ProcessValues[0]); Set(2130 + i, row.ProcessValues[1]);
            }
            for (int i = 0; i < 3; i++)
            {
                var row = process.Temperatures[i + 14];
                Set(2050 + i, row.SetPoints[0]); Set(2150 + i, row.ProcessValues[0]);
            }
            _serializer.WriteTemperatureObjects(_objectWriter, process);
            SetF4(3000, process.Conveyor.SetPoint); SetF4(3001, process.Conveyor.ProcessValue);
            Set(3020, process.Ppm.SetPoint); Set(3021, process.Ppm.ProcessValue);
            for (int i = 0; i < 4; i++) { Set(4000 + i, process.BlowerGroups[i].SetPoint); Set(4100 + i, process.BlowerGroups[i].ProcessValue); }
        }

        private void UpdateRtpmValues(RtpmMonitoringSnapshot rtpm)
        {
            Set(6020, (byte)rtpm.Status); SetF4(6021, rtpm.MaximumSignedPwi); Set(6022, rtpm.DataReady ? 1 : 0);
            SetDktSvidValue(6023, rtpm.DataReady ? DktObjectSerializer.FormatSecsTime(rtpm.ResultTimeUtc) : string.Empty);
            Set(6024, rtpm.ResultSequence); Set(6025, (byte)rtpm.Quality); SetDktSvidValue(6026, rtpm.ProfileName ?? string.Empty);
            _serializer.WriteRtpmObjects(_objectWriter, rtpm);
        }

        private void Set(int svid, double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new InvalidOperationException("DKT numeric value is invalid for SVID " + svid + ".");
            var rounded = Math.Round(Math.Max(0, value), MidpointRounding.AwayFromZero);
            SetDktSvidValue(svid, rounded.ToString(CultureInfo.InvariantCulture));
        }

        private void SetF4(int svid, double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) throw new InvalidOperationException("DKT F4 value is invalid for SVID " + svid + ".");
            SetDktSvidValue(svid, ((float)value).ToString("R", CultureInfo.InvariantCulture));
        }

        private void SetDktSvidValue(int svid, string value)
        {
            CheckNativeResult(Gem == null ? -1 : Gem.SetSVIDValue(svid, value ?? string.Empty),
                "write SVID " + svid);
        }

        private static string Normalize(string value) { return (value ?? string.Empty).Replace("\r\n", "\n").Replace("\r", "\n").Trim(); }
        private void ThrowIfDisposed() { if (_disposed) throw new ObjectDisposedException(GetType().FullName); }

        protected override void OnEventOccurred(EventID eventId, int msgId)
        {
            base.OnEventOccurred(eventId, msgId);
            if ((int)eventId != NativeReportCompletedEventId)
                return;

            lock (_nativeReportCompletionSync)
            {
                long count;
                _nativeReportCompletionCounts.TryGetValue(msgId, out count);
                _nativeReportCompletionCounts[msgId] = count + 1;
                System.Threading.Monitor.PulseAll(_nativeReportCompletionSync);
            }

            if (msgId == DktProtocolContract.ControlOnlineLocalCeid)
            {
                var completed = _onlineLocalCompletions.OnNativeCompletion();
                if (completed != null)
                    CompleteOnlineLocalNativeReport(completed);
            }
        }

        private long CaptureNativeReportCompletionCount(int ceid)
        {
            lock (_nativeReportCompletionSync)
            {
                long count;
                return _nativeReportCompletionCounts.TryGetValue(ceid, out count) ? count : 0;
            }
        }

        private void QueueNativeOfflineTransition(long sessionEpoch, long completionBaseline)
        {
            System.Threading.ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    var completed = WaitForNativeReportCompletion(
                        DktProtocolContract.ControlOfflineCeid,
                        completionBaseline,
                        GetNativeReportCompletionTimeout());
                    if (!completed)
                    {
                        OnControlStatePublishFaulted(new TimeoutException(
                            "DKT CEID 1000 did not receive S6F12 before the native offline timeout."));
                    }

                    lock (_lifecycleSync)
                    {
                        if (_stopping || _disposing || _disposed || !_started ||
                            _sessionEpoch != sessionEpoch)
                            return;

                        // OnControlStateChanged already set the managed state to Offline.
                        // Calling the base method now updates GEM2's requested-state memory
                        // without publishing another CEID or invoking GoOffline twice.
                        base.ChangeControlState(ControlState.Offline);
                    }

                    lock (_nativePublishSync)
                    {
                        if (_stopping || _disposing || _disposed || !_started ||
                            System.Threading.Interlocked.Read(ref _sessionEpoch) != sessionEpoch)
                            return;
                        Gem.GoOffline();
                    }
                }
                finally
                {
                    lock (_lifecycleSync)
                    {
                        _nativeOfflineTransitionPending = false;
                        System.Threading.Monitor.PulseAll(_lifecycleSync);
                    }
                }
            });
        }

        private TimeSpan GetNativeReportCompletionTimeout()
        {
            var timeoutSeconds = _hsmsSettings == null ? 45 : _hsmsSettings.T3;
            return TimeSpan.FromSeconds(Math.Max(1, timeoutSeconds) + 1);
        }

        private bool WaitForNativeReportCompletion(int ceid, long baseline, TimeSpan timeout)
        {
            var deadline = DateTime.UtcNow + timeout;
            lock (_nativeReportCompletionSync)
            {
                while (true)
                {
                    long count;
                    _nativeReportCompletionCounts.TryGetValue(ceid, out count);
                    if (count > baseline)
                        return true;
                    if (_stopping || _disposing || _disposed || !_started ||
                        !_nativeOfflineTransitionPending)
                        return false;

                    var remaining = deadline - DateTime.UtcNow;
                    if (remaining <= TimeSpan.Zero ||
                        !System.Threading.Monitor.Wait(_nativeReportCompletionSync, remaining))
                        return false;
                }
            }
        }

        protected override void OnConnectedChanged(bool connected)
        {
            lock (_lifecycleSync)
            {
                if (Connected != connected)
                    InvalidateSessionNoLock();

                base.OnConnectedChanged(connected);
                UpdatePublisherStateNoLock(false);
            }
        }

        protected override void OnCommunicatedChanged(bool communicated)
        {
            lock (_lifecycleSync)
            {
                if (Communicated != communicated)
                    InvalidateSessionNoLock();

                base.OnCommunicatedChanged(communicated);
                UpdatePublisherStateNoLock(false);
            }
        }

        protected override void OnControlStateChanged(ControlState controlState)
        {
            var drainControlStateReports = false;
            var drainSynchronously = false;
            lock (_lifecycleSync)
            {
                if (_stopping || _disposing || _disposed)
                {
                    base.OnControlStateChanged(controlState);
                    _publisher.Stop();
                    return;
                }

                var changed = ControlState != controlState;
                if (changed)
                    AdvanceAvailabilityNoLock();

                if (controlState == ControlState.Local)
                {
                    drainControlStateReports = EnqueueControlStateReportNoLock(
                        DktProtocolContract.ControlOnlineLocalCeid,
                        ControlState.Local);
                }
                else if (changed && controlState == ControlState.Offline)
                {
                    drainControlStateReports = EnqueueControlStateReportNoLock(
                        DktProtocolContract.ControlOfflineCeid,
                        ControlState.Offline);
                }

                base.OnControlStateChanged(controlState);
                UpdatePublisherStateNoLock(false);
                if (!drainControlStateReports)
                    drainControlStateReports = TryBeginControlStateDrainNoLock();
                drainSynchronously = controlState == ControlState.Offline ||
                    (controlState == ControlState.Local && _publishOnlineLocalSynchronously);
            }

            if (drainControlStateReports)
            {
                if (drainSynchronously)
                {
                    // Host-requested control transitions must keep the secondary reply before
                    // the event while completing the event before the native state call returns.
                    DrainControlStateReports();
                }
                else
                {
                    DeferControlStateReportDrain();
                }
            }
        }

        private void OnPeriodicPublishFaulted(object sender, DktPublisherFaultEventArgs e)
        {
            var handler = PeriodicPublishFaulted;
            if (handler != null) handler(this, e);
        }

        private void OnPeriodicPublished(object sender, DktPeriodicReportEventArgs e)
        {
            var handler = PeriodicPublishSucceeded;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void OnControlStatePublishFaulted(Exception exception)
        {
            var handler = ControlStatePublishFaulted;
            if (handler == null) return;
            try { handler(this, new DktPublisherFaultEventArgs(exception)); }
            catch { }
        }

        private void OnImmediateReportPublishFaulted(Exception exception)
        {
            var handler = ImmediateReportPublishFaulted;
            if (handler == null) return;
            try { handler(this, new DktPublisherFaultEventArgs(exception)); }
            catch { }
        }

        private void OnImmediateReportPublishSucceeded()
        {
            var handler = ImmediateReportPublishSucceeded;
            if (handler == null) return;
            try { handler(this, EventArgs.Empty); }
            catch { }
        }

        protected override void OnS1F15Received(int id, short wbit, int length)
        {
            try
            {
                lock (_lifecycleSync)
                {
                    var reject = !_started || _stopping || _disposing || _disposed ||
                        _nativeOfflineTransitionPending || !Connected || !Communicated;
                    lock (_nativePublishSync)
                    {
                        var replyId = CreateDktReply(id, "S1F16");
                        CheckNativeResult(
                            Gem.AddBinaryItem(replyId, reject ? (byte)1 : (byte)0),
                            "write S1F16 OFLACK");
                        CheckNativeResult(Gem.SendMsg(replyId), "send S1F16");
                    }

                    if (reject)
                        return;

                    // Keep the common GEM transition order: the reply is sent first, then
                    // CEID 1000 is published while EZGem is still Online, and only then
                    // is the native control state moved to Offline.
                    ChangeControlState(ControlState.Offline);
                }
            }
            catch (Exception ex)
            {
                OnControlStatePublishFaulted(ex);
            }
        }

        protected override void OnS1F17Received(int id, short wbit, int length)
        {
            try
            {
                lock (_lifecycleSync)
                {
                    var reject = !_started || _stopping || _disposing || _disposed ||
                        _nativeOfflineTransitionPending || !Connected || !Communicated;
                    var alreadyOnline = ControlState != ControlState.Offline;
                    lock (_nativePublishSync)
                    {
                        var replyId = CreateDktReply(id, "S1F18");
                        CheckNativeResult(
                            Gem.AddBinaryItem(replyId, reject ? (byte)1 : alreadyOnline ? (byte)2 : (byte)0),
                            "write S1F18 ONLACK");
                        CheckNativeResult(Gem.SendMsg(replyId), "send S1F18");
                    }

                    if (reject || alreadyOnline)
                        return;

                    _publishOnlineLocalSynchronously = true;
                    try
                    {
                        ChangeControlState(ControlState.Local);
                    }
                    finally
                    {
                        _publishOnlineLocalSynchronously = false;
                    }
                }
            }
            catch (Exception ex)
            {
                OnControlStatePublishFaulted(ex);
            }
        }

        protected override void OnS2F15Received(int id, short wbit, int length)
        {
            try
            {
                lock (_nativePublishSync)
                {
                    ThrowIfDisposed();
                    var replyId = CreateDktReply(id, "S2F16");
                    CheckNativeResult(Gem.AddBinaryItem(replyId, (byte)1), "write S2F16 EAC");
                    CheckNativeResult(Gem.SendMsg(replyId), "send S2F16");
                }
            }
            catch (Exception ex)
            {
                OnImmediateReportPublishFaulted(ex);
            }
        }

        private int CreateDktReply(int receivedMessageId, string replyName)
        {
            var replyId = Gem == null ? -1 : Gem.CreateReplyMsg(receivedMessageId);
            if (replyId < 0)
                throw new InvalidOperationException(
                    "DKT EZGEM create " + replyName + " failed with code " +
                    replyId.ToString(CultureInfo.InvariantCulture) + ".");
            return replyId;
        }

        private void UpdatePublisherState(bool publishOnlineLocalReport)
        {
            bool drainControlStateReports;
            lock (_lifecycleSync)
                drainControlStateReports = UpdatePublisherStateNoLock(publishOnlineLocalReport);

            if (drainControlStateReports)
                DrainControlStateReports();
        }

        private bool UpdatePublisherStateNoLock(bool publishOnlineLocalReport)
        {
            if (!CanPublishToHostNoLock())
            {
                _publisher.Stop();
                return false;
            }

            if (_onlineLocalReportedEpoch == _availabilityEpoch)
                _publisher.Start();
            else
                _publisher.Stop();
            var enqueued = publishOnlineLocalReport
                && EnqueueControlStateReportNoLock(
                    DktProtocolContract.ControlOnlineLocalCeid,
                    ControlState.Local);
            return enqueued || TryBeginControlStateDrainNoLock();
        }

        private bool EnqueueControlStateReportNoLock(int ceid, ControlState controlState)
        {
            if (!_started || _stopping || _disposing || _disposed || !Connected || !Communicated)
                return false;

            if (ceid == DktProtocolContract.ControlOnlineLocalCeid)
            {
                if (_onlineLocalReportedEpoch == _availabilityEpoch
                    || _onlineLocalScheduledEpoch == _availabilityEpoch)
                    return false;

                _onlineLocalScheduledEpoch = _availabilityEpoch;
            }

            _controlStateReports.Enqueue(new ControlStateReportRequest(
                ++_controlStateReportSequence,
                _sessionEpoch,
                _availabilityEpoch,
                ceid,
                controlState));

            return TryBeginControlStateDrainNoLock();
        }

        private bool TryBeginControlStateDrainNoLock()
        {
            if (_controlStateReportDraining ||
                _controlStateReports.Count == 0 ||
                !_started || _stopping || _disposing || _disposed || !Connected || !Communicated)
                return false;

            _controlStateReportDraining = true;
            return true;
        }

        private void DrainControlStateReports()
        {
            while (true)
            {
                ControlStateReportRequest request;
                lock (_lifecycleSync)
                {
                    if (_controlStateReports.Count == 0)
                    {
                        _controlStateReportDraining = false;
                        return;
                    }

                    request = _controlStateReports.Dequeue();
                }

                var published = false;
                try
                {
                    published = PublishControlStateReport(request);
                }
                catch (Exception ex)
                {
                    OnControlStatePublishFaulted(ex);
                    var resumeDrain = false;
                    lock (_lifecycleSync)
                    {
                        // CEID 1000 is accepted only during EZGem's Offline callback. Retrying
                        // after that callback always returns -301 and can duplicate the event.
                        if (request.Ceid != DktProtocolContract.ControlOfflineCeid &&
                            CanPublishControlStateReportNoLock(request))
                        {
                            _controlStateReports.Enqueue(request);
                            ScheduleControlStateReportRetryNoLock();
                        }
                        _controlStateReportDraining = false;
                        if (!CanPublishControlStateReportNoLock(request))
                            resumeDrain = TryBeginControlStateDrainNoLock();
                    }
                    if (resumeDrain)
                        continue;
                    return;
                }

                if (!published && request.Ceid == DktProtocolContract.ControlOnlineLocalCeid)
                {
                    lock (_lifecycleSync)
                    {
                        if (CanPublishControlStateReportNoLock(request))
                        {
                            _controlStateReports.Enqueue(request);
                            ScheduleControlStateReportRetryNoLock();
                            _controlStateReportDraining = false;
                            return;
                        }
                    }
                }

                CompleteControlStateReport(request, published);
            }
        }

        private void DeferControlStateReportDrain()
        {
            lock (_lifecycleSync)
            {
                if (_stopping || _disposing || _disposed)
                    return;

                // OnControlStateChanged can run inside the vendor callback. Return to native
                // code before using SendEventReport for the queued control-state notification.
                _controlStateReportDraining = false;
                _controlStateReportRetryTimer.Change(
                    ControlStateCallbackDrainDelayMilliseconds,
                    System.Threading.Timeout.Infinite);
            }
        }

        private bool PublishControlStateReport(ControlStateReportRequest request)
        {
            lock (_lifecycleSync)
                if (!CanPublishControlStateReportNoLock(request)) return false;

            var process = CaptureEquipmentContext(DateTime.UtcNow);
            if (process == null)
                throw new InvalidOperationException("The DKT equipment context source returned null.");
            process = process.WithSampleSequence(_processSequencer.Current);

            lock (_lifecycleSync)
            {
                if (!CanPublishControlStateReportNoLock(request)) return false;
                lock (_nativePublishSync)
                {
                    if (!CanPublishControlStateReportNoLock(request)) return false;
                    UpdateContext(process, null, request.ControlState);
                    if (request.Ceid == DktProtocolContract.ControlOnlineLocalCeid)
                    {
                        request.NativeCompletionRegistration = _onlineLocalCompletions.TryRegister(
                            request.Sequence,
                            request.SessionEpoch,
                            request.AvailabilityEpoch);
                        if (request.NativeCompletionRegistration == null)
                        {
                            if (_onlineLocalCompletions.TryClaimNativeRecycleRequest())
                            {
                                throw new DktOnlineLocalCompletionFenceException(
                                    "DKT CEID 1001 is fenced by a timed-out native completion and requires a DKT-only restart.");
                            }
                            return false;
                        }
                    }
                    try
                    {
                        SendDktEventReport(request.Ceid);
                    }
                    catch
                    {
                        if (request.Ceid == DktProtocolContract.ControlOnlineLocalCeid)
                            _onlineLocalCompletions.Cancel(request.NativeCompletionRegistration);
                        throw;
                    }
                    return true;
                }
            }
        }

        private ProcessSnapshot CaptureEquipmentContext(DateTime utcNow)
        {
            var contextSource = _source as IDktEquipmentContextSource;
            return contextSource == null
                ? _source.CaptureProcessSnapshot(utcNow)
                : contextSource.CaptureEquipmentContext(utcNow);
        }

        private void CompleteControlStateReport(ControlStateReportRequest request, bool published)
        {
            DktNativeReportCompletionCoordinator.Registration completedOnlineLocal = null;
            if (request.Ceid == DktProtocolContract.ControlOnlineLocalCeid)
            {
                if (published && request.NativeCompletionRegistration != null)
                {
                    completedOnlineLocal = _onlineLocalCompletions.OnSendAccepted(
                        request.NativeCompletionRegistration);
                    if (completedOnlineLocal == null)
                    {
                        ScheduleOnlineLocalCompletionTimer(request.NativeCompletionRegistration);
                    }
                }
            }

            if (completedOnlineLocal != null)
                CompleteOnlineLocalNativeReport(completedOnlineLocal);

            // CEID 1001 is successful for recovery only after its corresponding native
            // EventID 612. Other control-state reports keep their existing send semantics.
            if (published && request.Ceid != DktProtocolContract.ControlOnlineLocalCeid)
                RaiseControlStatePublishSucceeded();
        }

        private void CompleteOnlineLocalNativeReport(
            DktNativeReportCompletionCoordinator.Registration registration)
        {
            var completedCurrentAvailability = false;
            lock (_lifecycleSync)
            {
                if (registration.SessionEpoch == _sessionEpoch &&
                    registration.AvailabilityEpoch == _availabilityEpoch &&
                    CanPublishToHostNoLock())
                {
                    if (_onlineLocalScheduledEpoch == registration.AvailabilityEpoch)
                        _onlineLocalScheduledEpoch = -1;
                    _onlineLocalReportedEpoch = registration.AvailabilityEpoch;
                    _onlineLocalCompletedEpoch = registration.AvailabilityEpoch;
                    _publisher.Start();
                    completedCurrentAvailability = true;
                }
            }

            if (completedCurrentAvailability)
            {
                StopOnlineLocalCompletionTimer(registration);
                RaiseControlStatePublishSucceeded();
            }
        }

        private void RaiseControlStatePublishSucceeded()
        {
            var handler = ControlStatePublishSucceeded;
            if (handler != null)
            {
                try { handler(this, EventArgs.Empty); }
                catch { }
            }
        }

        private void RaiseExpectedOfflineRequested()
        {
            var handler = ExpectedOfflineRequested;
            if (handler != null)
            {
                try { handler(this, EventArgs.Empty); }
                catch { }
            }
        }

        private void OnlineLocalCompletionTimerCallback(object state)
        {
            var timeoutState = state as OnlineLocalCompletionTimeoutState;
            if (timeoutState == null)
                return;

            lock (_onlineLocalCompletionTimerSync)
            {
                if (ReferenceEquals(_onlineLocalCompletionTimerState, timeoutState))
                    _onlineLocalCompletionTimerState = null;
            }
            if (timeoutState.Timer != null)
                timeoutState.Timer.Dispose();

            lock (_lifecycleSync)
                if (!_started || _stopping || _disposing || _disposed) return;

            var timedOut = _onlineLocalCompletions.TryMarkPendingTimedOut(
                timeoutState.Registration);
            if (timedOut == null)
                return;

            lock (_lifecycleSync)
            {
                if (!DktOnlineLocalCompletionEligibility.IsCurrent(
                        timedOut,
                        _sessionEpoch,
                        _availabilityEpoch,
                        CanPublishToHostNoLock()))
                    return;
            }

            if (!_onlineLocalCompletions.TryClaimNativeRecycleRequest())
                return;

            OnControlStatePublishFaulted(new DktOnlineLocalCompletionTimeoutException(
                "DKT CEID 1001 did not receive S6F12 before the native completion timeout."));
        }

        private void ScheduleOnlineLocalCompletionTimer(
            DktNativeReportCompletionCoordinator.Registration registration)
        {
            if (registration == null)
                return;

            var timeoutState = new OnlineLocalCompletionTimeoutState(registration);
            timeoutState.Timer = new System.Threading.Timer(
                OnlineLocalCompletionTimerCallback,
                timeoutState,
                System.Threading.Timeout.Infinite,
                System.Threading.Timeout.Infinite);

            OnlineLocalCompletionTimeoutState previous;
            lock (_lifecycleSync)
            {
                if (!_started || _stopping || _disposing || _disposed)
                {
                    timeoutState.Timer.Dispose();
                    return;
                }

                lock (_onlineLocalCompletionTimerSync)
                {
                    previous = _onlineLocalCompletionTimerState;
                    _onlineLocalCompletionTimerState = timeoutState;
                }
            }
            if (previous != null && previous.Timer != null)
                previous.Timer.Dispose();

            try
            {
                timeoutState.Timer.Change(
                    GetNativeReportCompletionTimeout(),
                    System.Threading.Timeout.InfiniteTimeSpan);
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private void StopOnlineLocalCompletionTimer(
            DktNativeReportCompletionCoordinator.Registration registration)
        {
            OnlineLocalCompletionTimeoutState timeoutState;
            lock (_onlineLocalCompletionTimerSync)
            {
                timeoutState = _onlineLocalCompletionTimerState;
                if (timeoutState == null ||
                    (registration != null &&
                     !ReferenceEquals(timeoutState.Registration, registration)))
                    return;
                _onlineLocalCompletionTimerState = null;
            }

            if (timeoutState.Timer != null)
                timeoutState.Timer.Dispose();
        }

        private bool CanPublishControlStateReportNoLock(ControlStateReportRequest request)
        {
            return request != null
                && request.SessionEpoch == _sessionEpoch
                && request.AvailabilityEpoch == _availabilityEpoch
                && request.ControlState == ControlState
                && _started
                && !_stopping
                && !_disposing
                && !_disposed
                && Connected
                && Communicated;
        }

        private void ScheduleControlStateReportRetryNoLock()
        {
            if (_stopping || _disposing || _disposed || _controlStateReports.Count == 0)
                return;

            _controlStateReportRetryTimer.Change(
                ControlStateReportRetryDelayMilliseconds,
                System.Threading.Timeout.Infinite);
        }

        private void ControlStateReportRetryTimerCallback(object state)
        {
            var drainControlStateReports = false;
            lock (_lifecycleSync)
            {
                if (_stopping || _disposing || _disposed)
                    return;
                drainControlStateReports = TryBeginControlStateDrainNoLock();
            }

            if (drainControlStateReports)
                DrainControlStateReports();
        }

        private void InvalidateSessionNoLock()
        {
            _sessionEpoch++;
            _availabilityEpoch++;
            _controlStateReports.Clear();
            _onlineLocalScheduledEpoch = -1;
            _onlineLocalReportedEpoch = -1;
            _onlineLocalCompletedEpoch = -1;
            if (_nativeOfflineTransitionPending)
            {
                _nativeOfflineTransitionPending = false;
                lock (_nativeReportCompletionSync)
                    System.Threading.Monitor.PulseAll(_nativeReportCompletionSync);
            }
        }

        private void AdvanceAvailabilityNoLock()
        {
            _availabilityEpoch++;
        }

        private bool CanPublishToHost()
        {
            lock (_lifecycleSync) return CanPublishToHostNoLock();
        }

        private bool CanPublishToHostNoLock()
        {
            return _started && !_stopping && !_disposing && !_disposed &&
                Connected && Communicated && ControlState == ControlState.Local;
        }

        private void SendDktS5F1AlarmReport(int alarmId, bool isSet)
        {
            if (!Alids.ContainsKey(alarmId)) throw new InvalidOperationException("DKT ALID " + alarmId + " is not registered.");
            Alids[alarmId].Alcd = isSet;
            var result = Gem == null
                ? -1
                : Gem.SendAlarmReport(alarmId, (short)DktAlarmEncoding.ToAlcd(isSet));
            if (result != 0)
                throw new InvalidOperationException(
                    "DKT S5F1 alarm report failed with code " + result.ToString(CultureInfo.InvariantCulture) + ".");
        }

        private void SendDktEventReport(int ceid)
        {
            var result = Gem == null ? -1 : Gem.SendEventReport(ceid);
            if (result != 0)
                throw new InvalidOperationException(
                    "DKT CEID " + ceid.ToString(CultureInfo.InvariantCulture) +
                    " report failed with code " + result.ToString(CultureInfo.InvariantCulture) + ".");
        }

        private static void CheckNativeResult(int result, string operation)
        {
            if (result != 0)
                throw new InvalidOperationException(
                    "DKT EZGEM " + operation + " failed with code " + result.ToString(CultureInfo.InvariantCulture) + ".");
        }
    }
}
