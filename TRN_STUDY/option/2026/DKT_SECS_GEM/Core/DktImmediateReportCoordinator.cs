using System;
using DktSecsGem.Integration;
using DktSecsGem.Models;

namespace DktSecsGem.Core
{
    public interface IDktImmediateReportSink
    {
        bool PublishEquipmentStateChanged(ProcessSnapshot process);
        bool PublishAlarmSetClear(ProcessSnapshot process, DktAlarmNotification alarm);
    }

    /// <summary>
    /// Captures context independently of the minute timer. Alarm details are sent
    /// through S5F1 and CEID 1004; state changes use CEID 1003.
    /// </summary>
    public sealed class DktImmediateReportCoordinator
    {
        private readonly object _stateSync = new object();
        private readonly IDktSnapshotSource _source;
        private readonly IProcessSnapshotSequencer _sequencer;
        private readonly IDktImmediateReportSink _sink;
        private DktEquipmentState? _lastReportedState;

        public DktImmediateReportCoordinator(
            IDktSnapshotSource source,
            IProcessSnapshotSequencer sequencer,
            IDktImmediateReportSink sink)
        {
            if (source == null)
                throw new ArgumentNullException("source");
            if (sequencer == null)
                throw new ArgumentNullException("sequencer");
            if (sink == null)
                throw new ArgumentNullException("sink");

            _source = source;
            _sequencer = sequencer;
            _sink = sink;
        }

        public bool ReportEquipmentStateChanged(DateTime utcNow)
        {
            var process = CaptureRawProcess(utcNow);
            lock (_stateSync)
            {
                if (_lastReportedState.HasValue && _lastReportedState.Value == process.EquipmentState)
                    return false;

                // SAMPLE_SEQ is defined by the document as the periodic process
                // snapshot sequence. Immediate reports reuse the latest value.
                process = process.WithSampleSequence(_sequencer.Current);
                if (!_sink.PublishEquipmentStateChanged(process))
                    return false;
                _lastReportedState = process.EquipmentState;
                return true;
            }
        }

        public bool ReportAlarmSetClear(DktAlarmNotification alarm, DateTime utcNow)
        {
            if (alarm == null)
                throw new ArgumentNullException("alarm");

            return _sink.PublishAlarmSetClear(
                CaptureRawProcess(utcNow).WithSampleSequence(_sequencer.Current),
                alarm);
        }

        public void ResetStateDeduplication()
        {
            lock (_stateSync)
                _lastReportedState = null;
        }

        private ProcessSnapshot CaptureRawProcess(DateTime utcNow)
        {
            var contextSource = _source as IDktEquipmentContextSource;
            var process = contextSource == null
                ? _source.CaptureProcessSnapshot(utcNow)
                : contextSource.CaptureEquipmentContext(utcNow);
            if (process == null)
                throw new InvalidOperationException("The DKT process snapshot source returned null.");
            return process;
        }
    }
}
