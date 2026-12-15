using System;
using DktSecsGem.Models;

namespace DktSecsGem.Integration
{
    /// <summary>Equipment-specific process snapshot boundary for DKT RPTID 1100-1102.</summary>
    public interface IDktProcessSnapshotSource
    {
        ProcessSnapshot CaptureProcessSnapshot(DateTime utcNow);
    }

    /// <summary>
    /// Provides the lightweight equipment context used by control-state and
    /// alarm events. This path must not depend on the P133S periodic layout.
    /// </summary>
    public interface IDktEquipmentContextSource
    {
        ProcessSnapshot CaptureEquipmentContext(DateTime utcNow);
    }

    public sealed class DelegateProcessSnapshotSource : IDktProcessSnapshotSource
    {
        private readonly Func<DateTime, ProcessSnapshot> _capture;

        public DelegateProcessSnapshotSource(Func<DateTime, ProcessSnapshot> capture)
        {
            if (capture == null)
                throw new ArgumentNullException("capture");
            _capture = capture;
        }

        public ProcessSnapshot CaptureProcessSnapshot(DateTime utcNow)
        {
            return _capture(utcNow);
        }
    }
}
