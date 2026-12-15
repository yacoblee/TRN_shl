using System;
using System.Threading;
using DktSecsGem.Contract;
using DktSecsGem.Models;

namespace DktSecsGem.Core
{
    public interface IDktSnapshotSource
    {
        ProcessSnapshot CaptureProcessSnapshot(DateTime utcNow);

        RtpmMonitoringSnapshot CaptureCommittedRtpmSnapshot(DateTime utcNow);
    }

    public interface IDktPeriodicReportSink
    {
        bool Publish(DktPeriodicReport report);
    }

    public interface IUtcClock
    {
        DateTime UtcNow { get; }
    }

    public sealed class SystemUtcClock : IUtcClock
    {
        public DateTime UtcNow { get { return DateTime.UtcNow; } }
    }

    /// <summary>
    /// Owns the configurable periodic lifecycle. Start is idempotent, Stop is safe to
    /// repeat, TickOnce is synchronous for FAT/self-test, and timer overlap is skipped.
    /// </summary>
    public sealed class PeriodicSnapshotPublisher : IDisposable
    {
        private readonly object _lifecycleSync = new object();
        private readonly IDktSnapshotSource _source;
        private readonly IDktPeriodicReportSink _sink;
        private readonly IUtcClock _clock;
        private readonly IProcessSnapshotSequencer _processSequencer;
        private Timer _timer;
        private bool _disposed;
        private int _tickActive;

        public PeriodicSnapshotPublisher(IDktSnapshotSource source, IDktPeriodicReportSink sink)
            : this(source, sink, new SystemUtcClock(), DktProtocolContract.DefaultPublishInterval, new ProcessSnapshotSequencer())
        {
        }

        public PeriodicSnapshotPublisher(
            IDktSnapshotSource source,
            IDktPeriodicReportSink sink,
            IUtcClock clock,
            TimeSpan interval)
            : this(source, sink, clock, interval, new ProcessSnapshotSequencer())
        {
        }

        public PeriodicSnapshotPublisher(
            IDktSnapshotSource source,
            IDktPeriodicReportSink sink,
            IUtcClock clock,
            TimeSpan interval,
            IProcessSnapshotSequencer processSequencer)
        {
            if (source == null)
                throw new ArgumentNullException("source");
            if (sink == null)
                throw new ArgumentNullException("sink");
            if (clock == null)
                throw new ArgumentNullException("clock");
            if (interval <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException("interval");
            if (processSequencer == null)
                throw new ArgumentNullException("processSequencer");

            _source = source;
            _sink = sink;
            _clock = clock;
            _processSequencer = processSequencer;
            Interval = interval;
        }

        public event EventHandler<DktPeriodicReportEventArgs> Published;
        public event EventHandler<DktPublisherFaultEventArgs> Faulted;

        public TimeSpan Interval { get; private set; }

        public bool IsRunning
        {
            get { lock (_lifecycleSync) { return _timer != null; } }
        }

        public void Start()
        {
            lock (_lifecycleSync)
            {
                ThrowIfDisposed();
                if (_timer != null)
                    return;

                _timer = new Timer(OnTimer, null, Interval, Interval);
            }
        }

        public void Stop()
        {
            Timer timer = null;
            lock (_lifecycleSync)
            {
                if (_timer == null)
                    return;
                timer = _timer;
                _timer = null;
            }

            timer.Dispose();
        }

        public DktPeriodicReport TickOnce()
        {
            ThrowIfDisposed();
            if (Interlocked.CompareExchange(ref _tickActive, 1, 0) != 0)
                throw new InvalidOperationException("A DKT periodic publish tick is already running.");

            try
            {
                return PublishCore();
            }
            finally
            {
                Volatile.Write(ref _tickActive, 0);
            }
        }

        public void Dispose()
        {
            lock (_lifecycleSync)
            {
                if (_disposed)
                    return;
                _disposed = true;
            }
            Stop();
        }

        private void OnTimer(object state)
        {
            if (Interlocked.CompareExchange(ref _tickActive, 1, 0) != 0)
                return;

            try
            {
                PublishCore();
            }
            catch (Exception ex)
            {
                var handler = Faulted;
                if (handler != null)
                    handler(this, new DktPublisherFaultEventArgs(ex));
            }
            finally
            {
                Volatile.Write(ref _tickActive, 0);
            }
        }

        private DktPeriodicReport PublishCore()
        {
            var now = _clock.UtcNow;
            var process = _source.CaptureProcessSnapshot(now);
            if (process == null)
                throw new InvalidOperationException("The DKT process snapshot source returned null.");
            process = _processSequencer.AssignNext(process);

            var representative = _source.CaptureCommittedRtpmSnapshot(now);
            if (representative == null)
                throw new InvalidOperationException("The DKT committed RTPM snapshot source returned null.");

            var report = new DktPeriodicReport(process, representative, now);
            var published = _sink.Publish(report);

            if (published)
            {
                var handler = Published;
                if (handler != null)
                    handler(this, new DktPeriodicReportEventArgs(report));
            }
            return report;
        }

        private void ThrowIfDisposed()
        {
            lock (_lifecycleSync)
            {
                if (_disposed)
                    throw new ObjectDisposedException(GetType().FullName);
            }
        }
    }

    public sealed class DktPeriodicReportEventArgs : EventArgs
    {
        public DktPeriodicReportEventArgs(DktPeriodicReport report)
        {
            Report = report;
        }

        public DktPeriodicReport Report { get; private set; }
    }

    public sealed class DktPublisherFaultEventArgs : EventArgs
    {
        public DktPublisherFaultEventArgs(Exception exception)
        {
            Exception = exception;
        }

        public Exception Exception { get; private set; }
    }
}
