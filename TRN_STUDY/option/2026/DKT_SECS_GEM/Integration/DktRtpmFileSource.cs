using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using DktSecsGem.Core;
using DktSecsGem.Models;

namespace DktSecsGem.Integration
{
    /// <summary>Uses the existing RTPM reference messages and reads saved TC results in the MMI.</summary>
    public sealed class DktRtpmFileSource : IDktSnapshotSource, IDktEquipmentContextSource, IDisposable
    {
        private readonly object _sync = new object();
        private readonly IDktProcessSnapshotSource _process;
        private readonly string _directory;
        private readonly DktRtpmLogReader _reader = new DktRtpmLogReader();
        private readonly Timer _timer;
        private int _refreshing;
        private bool _disposed;
        private string _profile = string.Empty;
        private string _cycleProfile;
        private int _cycleStep;
        private List<RtpmSensorSnapshot> _stagedSensors;
        private List<RtpmResultRow> _stagedChannels;
        private List<RtpmSensorSnapshot> _sensors = new List<RtpmSensorSnapshot>();
        private List<RtpmResultRow> _channels = new List<RtpmResultRow>();
        private DateTime _sensorTimeUtc;
        private DateTime _referenceChangedUtc;
        private string _channelPayload;
        private string _stagedChannelPayload;
        private string _lastIdentity;
        private uint _sequence;
        private RtpmMonitoringSnapshot _snapshot = RtpmMonitoringSnapshot.CreateUnavailable(DateTime.UtcNow);
        private string _detail = "RtpmResultFileWaiting";
        private string _lastError = string.Empty;

        public DktRtpmFileSource(IDktProcessSnapshotSource processSource, string resultDirectory)
            : this(processSource, resultDirectory, true) { }

        public DktRtpmFileSource(IDktProcessSnapshotSource processSource, string resultDirectory, bool startTimer)
        {
            if (processSource == null) throw new ArgumentNullException("processSource");
            _process = processSource;
            _directory = (resultDirectory ?? string.Empty).Trim();
            if (_directory.Length == 0) _detail = "RtpmResultPathNotConfigured";
            if (startTimer) _timer = new Timer(_ => Refresh(DateTime.Now), null, 0, 1000);
        }

        public bool DataReady { get { lock (_sync) return !_disposed && _snapshot.DataReady; } }
        public string Detail { get { lock (_sync) return _detail; } }
        public string LastError { get { lock (_sync) return _lastError; } }

        public ProcessSnapshot CaptureProcessSnapshot(DateTime utcNow) { return _process.CaptureProcessSnapshot(utcNow); }
        public ProcessSnapshot CaptureEquipmentContext(DateTime utcNow)
        {
            var context = _process as IDktEquipmentContextSource;
            return context == null ? _process.CaptureProcessSnapshot(utcNow) : context.CaptureEquipmentContext(utcNow);
        }

        public RtpmMonitoringSnapshot CaptureCommittedRtpmSnapshot(DateTime utcNow)
        {
            lock (_sync)
            {
                if (_disposed)
                    return RtpmMonitoringSnapshot.CreateUnavailable(utcNow);
                if (_snapshot.Sensors.Count != 0 && (utcNow - _sensorTimeUtc).TotalSeconds > 12)
                    return CopyWithSensors(_snapshot, null);
                return _snapshot;
            }
        }

        public void AcceptLegacyMessage(string message) { AcceptLegacyMessage(message, DateTime.UtcNow); }

        public void AcceptLegacyMessage(string message, DateTime utcNow)
        {
            if (string.IsNullOrEmpty(message)) return;
            lock (_sync)
            {
                if (_disposed) return;
                if (message.StartsWith("FDC2_JOB_NAME/", StringComparison.Ordinal))
                {
                    var profile = message.Substring("FDC2_JOB_NAME/".Length).Trim();
                    if (!string.Equals(profile, _profile, StringComparison.Ordinal))
                    {
                        _profile = profile;
                        _channels.Clear();
                        _sensors.Clear();
                        _channelPayload = null;
                        _referenceChangedUtc = default(DateTime);
                    }
                    _cycleProfile = profile;
                    _cycleStep = 0;
                }
                else if (message.StartsWith("RTPM_SEN/", StringComparison.Ordinal))
                {
                    _cycleStep = 0;
                    if (string.IsNullOrWhiteSpace(_cycleProfile) || !TryReadSensors(message.Substring(9), out _stagedSensors)) return;
                    _cycleStep = 1;
                }
                else if (message.StartsWith("RTPM_SVs/", StringComparison.Ordinal))
                {
                    _cycleStep = _cycleStep == 1 ? 2 : 0;
                }
                else if (message.StartsWith("RTPM_CHs/", StringComparison.Ordinal))
                {
                    _stagedChannelPayload = message.Substring(9);
                    if (_cycleStep != 2 || !TryReadChannels(_stagedChannelPayload, out _stagedChannels))
                    {
                        _cycleStep = 0;
                        return;
                    }
                    _cycleStep = 3;
                }
                else if (message.StartsWith("RTPM_TCs/", StringComparison.Ordinal))
                {
                    // This existing message closes the reference cycle; its live TC values are not reported.
                    if (_cycleStep == 3 && string.Equals(_cycleProfile, _profile, StringComparison.Ordinal))
                    {
                        if (_channelPayload != null &&
                            !string.Equals(_channelPayload, _stagedChannelPayload, StringComparison.Ordinal))
                        {
                            _referenceChangedUtc = utcNow;
                        }
                        _channelPayload = _stagedChannelPayload;
                        _channels = _stagedChannels;
                        _sensors = _stagedSensors;
                        _sensorTimeUtc = utcNow;
                    }
                    _cycleStep = 0;
                    _cycleProfile = null;
                }
            }
        }

        public void Refresh(DateTime localNow)
        {
            if (Interlocked.Exchange(ref _refreshing, 1) != 0) return;
            try
            {
                lock (_sync)
                {
                    if (_disposed) return;
                    if (_directory.Length == 0) { Invalidate("RtpmResultPathNotConfigured", string.Empty, localNow.ToUniversalTime()); return; }
                }
                var saved = _reader.PollLatest(_directory, localNow);
                lock (_sync)
                {
                    if (_disposed) return;
                    if (!saved.Ready)
                    {
                        Invalidate(saved.Detail, saved.Error, localNow.ToUniversalTime());
                        return;
                    }
                    if (!string.Equals(saved.Identity, _lastIdentity, StringComparison.Ordinal))
                    {
                        _sequence = _sequence == uint.MaxValue ? 1U : _sequence + 1U;
                        _lastIdentity = saved.Identity;
                    }
                    var rows = new List<RtpmResultRow>();
                    var active = new HashSet<byte>();
                    foreach (var row in saved.Rows) active.Add(row.Channel);
                    bool matchingReference = _channelPayload != null &&
                        string.Equals(saved.ProfileName, _profile, StringComparison.Ordinal) &&
                        (_referenceChangedUtc == default(DateTime) || saved.SavedTimeLocal.ToUniversalTime() > _referenceChangedUtc);
                    if (matchingReference)
                        foreach (var row in _channels) if (active.Contains(row.Channel)) rows.Add(row);
                    rows.AddRange(saved.Rows);
                    bool hasPwi = false;
                    double worst = 0;
                    int[] pwiColumns = { 1, 4, 7, 10, 12, 14 };
                    foreach (var row in saved.Rows)
                        foreach (var column in pwiColumns)
                            if (row.Values[column].HasValue && (!hasPwi || Math.Abs(row.Values[column].Value) > Math.Abs(worst)))
                            { hasPwi = true; worst = row.Values[column].Value; }
                    var freshSensors = matchingReference && (localNow.ToUniversalTime() - _sensorTimeUtc).TotalSeconds <= 12 ? _sensors : null;
                    _snapshot = new RtpmMonitoringSnapshot(
                        !hasPwi ? RtpmResultStatus.Ready : Math.Abs(worst) > 100 ? RtpmResultStatus.SpecOut : RtpmResultStatus.SpecIn,
                        worst, true, saved.SavedTimeLocal.ToUniversalTime(), _sequence,
                        hasPwi ? DktDataQuality.Good : DktDataQuality.Partial,
                        saved.ProfileName, freshSensors, null, null, rows);
                    _detail = "RtpmResultReady";
                    _lastError = string.Empty;
                }
            }
            catch (Exception ex)
            {
                lock (_sync) if (!_disposed) Invalidate("RtpmResultFileInvalid", ex.Message, localNow.ToUniversalTime());
            }
            finally { Interlocked.Exchange(ref _refreshing, 0); }
        }

        private void Invalidate(string detail, string error, DateTime utcNow)
        {
            _snapshot = RtpmMonitoringSnapshot.CreateUnavailable(utcNow);
            _detail = detail;
            _lastError = error ?? string.Empty;
        }

        private static RtpmMonitoringSnapshot CopyWithSensors(RtpmMonitoringSnapshot snapshot, IEnumerable<RtpmSensorSnapshot> sensors)
        {
            return new RtpmMonitoringSnapshot(snapshot.Status, snapshot.MaximumSignedPwi, snapshot.DataReady,
                snapshot.ResultTimeUtc, snapshot.ResultSequence, snapshot.Quality, snapshot.ProfileName,
                sensors, null, null, snapshot.Results);
        }

        private static bool TryReadSensors(string text, out List<RtpmSensorSnapshot> sensors)
        {
            sensors = new List<RtpmSensorSnapshot>();
            var fields = text.Split(',');
            if (fields.Length < 1 || fields.Length > 20) return false;
            for (var i = 0; i < fields.Length; i++)
            {
                double value;
                if (!TryNumber(fields[i], out value)) return false;
                sensors.Add(new RtpmSensorSnapshot((byte)(i + 1), value, DktDataQuality.Good));
            }
            return true;
        }

        private static bool TryReadChannels(string text, out List<RtpmResultRow> rows)
        {
            rows = new List<RtpmResultRow>();
            var fields = text.Split(',');
            if (fields.Length == 0 || fields.Length > 192 || fields.Length % 16 != 0) return false;
            for (var start = 0; start < fields.Length; start += 16)
            {
                var values = new double?[16];
                for (var column = 0; column < 16; column++)
                {
                    var field = fields[start + column].Trim();
                    if (field.Length == 0 || field == "--" || field == "NA" || field == "N/A") continue;
                    double value;
                    if (!TryNumber(field, out value)) return false;
                    values[column] = value;
                }
                rows.Add(new RtpmResultRow("CH", (byte)(start / 16 + 1), values));
            }
            return true;
        }

        private static bool TryNumber(string text, out double value)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) &&
                !double.IsNaN(value) && !double.IsInfinity(value) && Math.Abs(value) <= float.MaxValue;
        }

        public void Dispose()
        {
            lock (_sync) { _disposed = true; Invalidate("RtpmResultFileWaiting", string.Empty, DateTime.UtcNow); }
            if (_timer != null) _timer.Dispose();
        }
    }
}
