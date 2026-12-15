using System;
using DktSecsGem.Models;

namespace DktSecsGem.Core
{
    public interface IProcessSnapshotSequencer
    {
        ProcessSnapshot AssignNext(ProcessSnapshot snapshot);
        uint Current { get; }
    }

    /// <summary>
    /// Monotonic local periodic sequence source. Immediate reports repeat Current
    /// and do not consume a sequence number.
    /// </summary>
    public sealed class ProcessSnapshotSequencer : IProcessSnapshotSequencer
    {
        private readonly object _sync = new object();
        private uint _current;

        public uint Current
        {
            get { lock (_sync) { return _current; } }
        }

        public ProcessSnapshot AssignNext(ProcessSnapshot snapshot)
        {
            if (snapshot == null)
                throw new ArgumentNullException("snapshot");

            lock (_sync)
            {
                _current = _current == uint.MaxValue ? 1U : _current + 1U;
                return snapshot.WithSampleSequence(_current);
            }
        }
    }
}
