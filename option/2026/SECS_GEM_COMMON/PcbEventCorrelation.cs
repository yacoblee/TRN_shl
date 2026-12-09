using System;
using System.Collections.Generic;
using System.Linq;
using TsmReference;

namespace TsmSecsGem.PcbReporting
{
    public enum PcbReportMode
    {
        CountOnly = 0,
        PcbIdRequired = 1,
    }

    internal sealed class PcbEventCorrelation
    {
        private const int RecentCompletedLimit = 512;

        private readonly object _sync = new object();
        private readonly Dictionary<int, LaneState> _lanes = new Dictionary<int, LaneState>();
        private readonly HashSet<string> _recentCompletedKeys = new HashSet<string>(StringComparer.Ordinal);
        private readonly Queue<string> _recentCompletedOrder = new Queue<string>();
        private DateTime _ignorePcbCallbacksBefore = DateTime.MinValue;
        private long _nextIdentityGeneration;

        internal long GetIdentityGeneration(int laneNo)
        {
            lock (_sync)
                return GetLane(laneNo).IdentityGeneration;
        }

        internal PcbCorrelationBatch ObserveLoaded(PCBInfo pcb, string pcbId)
        {
            return ObservePcb(pcb, pcbId, false);
        }

        internal PcbCorrelationBatch ObserveUnloaded(PCBInfo pcb, string pcbId)
        {
            return ObservePcb(pcb, pcbId, true);
        }

        internal PcbCorrelationBatch StageIdentity(int laneNo, string pcbId)
        {
            return StageIdentity(laneNo, pcbId, GetIdentityGeneration(laneNo));
        }

        internal PcbCorrelationBatch StageIdentity(int laneNo, string pcbId, long generation)
        {
            var batch = new PcbCorrelationBatch();
            var normalizedId = NormalizePcbId(pcbId);
            if (laneNo <= 0 || normalizedId.Length == 0)
            {
                batch.UnmatchedCount = 1;
                return batch;
            }

            lock (_sync)
            {
                var lane = GetLane(laneNo);
                if (generation != lane.IdentityGeneration)
                {
                    batch.DiscardedCount = 1;
                    return batch;
                }

                if (ContainsActiveOrStagedIdentity(normalizedId))
                {
                    batch.DuplicateIdentityCount = 1;
                    return batch;
                }

                var awaiting = lane.Slots
                    .Where(x => !x.HasIdentityConflict &&
                        x.PcbId.Length == 0 &&
                        x.Epoch == lane.Epoch)
                    .ToList();
                if (awaiting.Count == 1)
                {
                    awaiting[0].PcbId = normalizedId;
                    batch.IdentityAttachedToExistingSlot = true;
                    DrainReady(lane, batch);
                }
                else if (awaiting.Count == 0)
                {
                    // The equipment interface exposes one "latest PCB" slot per lane.
                    // Accepting a second identity before the first input count would
                    // overwrite that slot and attach the newer ID to the older PCB.
                    if (lane.StagedIdentities.Count == 0)
                    {
                        lane.StagedIdentities.Enqueue(normalizedId);
                        batch.IdentityStagedForInput = true;
                    }
                    else
                        batch.AmbiguousIdentityCount = lane.StagedIdentities.Count + 1;
                }
                else
                {
                    batch.AmbiguousIdentityCount = awaiting.Count;
                }
            }
            return batch;
        }

        internal PcbCorrelationBatch ApplyInputCount(int laneNo, int previousCount, int currentCount, DateTime detectedTime)
        {
            var batch = new PcbCorrelationBatch();
            if (laneNo <= 0 || currentCount == previousCount)
                return batch;

            lock (_sync)
            {
                var lane = GetLane(laneNo);
                if (currentCount < previousCount)
                {
                    lane.Epoch++;
                    lane.EpochStartedAt = detectedTime;
                    lane.IdentityGeneration = ++_nextIdentityGeneration;
                    batch.DiscardedCount = lane.ObservedLoads.Count + lane.StagedIdentities.Count;
                    lane.ObservedLoads.Clear();
                    lane.StagedIdentities.Clear();
                    return batch;
                }

                for (var inputCount = previousCount + 1; inputCount <= currentCount; inputCount++)
                {
                    var slot = new PcbSlot(laneNo, lane.Epoch, inputCount, detectedTime);
                    ObservedPcb observed;
                    if (lane.ObservedLoads.TryGetValue(inputCount, out observed))
                    {
                        lane.ObservedLoads.Remove(inputCount);
                        slot.Pcb = observed.Pcb == null ? null : observed.Pcb.ToCopy();
                        slot.PcbKey = observed.Pcb == null ? string.Empty : GetPcbKey(observed.Pcb);
                        slot.PcbId = observed.PcbId;
                        slot.HasIdentityConflict = observed.HasConflict;
                    }

                    if (lane.StagedIdentities.Count > 0)
                    {
                        var stagedId = lane.StagedIdentities.Peek();
                        if (slot.PcbId.Length == 0)
                        {
                            slot.PcbId = lane.StagedIdentities.Dequeue();
                        }
                        else if (string.Equals(slot.PcbId, stagedId, StringComparison.OrdinalIgnoreCase))
                        {
                            lane.StagedIdentities.Dequeue();
                        }
                        else
                        {
                            slot.HasIdentityConflict = true;
                            batch.ConflictingIdentityCount++;
                            lane.StagedIdentities.Clear();
                        }
                    }

                    if (slot.PcbId.Length > 0 && ContainsActiveIdentity(slot.PcbId, null))
                    {
                        slot.HasIdentityConflict = true;
                        batch.DuplicateIdentityCount++;
                    }

                    lane.Slots.Add(slot);
                }

                DrainReady(lane, batch);
                if (batch.HasCorrelationError)
                    lane.IdentityGeneration = ++_nextIdentityGeneration;
            }
            return batch;
        }

        internal PcbCorrelationBatch ApplyOutputCount(int laneNo, int previousCount, int currentCount, DateTime detectedTime)
        {
            var batch = new PcbCorrelationBatch();
            if (laneNo <= 0 || currentCount == previousCount)
                return batch;

            lock (_sync)
            {
                var lane = GetLane(laneNo);
                if (currentCount < previousCount)
                    return batch;

                var remaining = currentCount - previousCount;
                for (var i = 0; i < lane.Slots.Count && remaining > 0; i++)
                {
                    var slot = lane.Slots[i];
                    if (slot.OutCountConfirmed)
                        continue;

                    slot.OutCountConfirmed = true;
                    slot.OutputDetectedTime = detectedTime;
                    remaining--;
                }

                if (remaining > 0)
                {
                    lane.UnmatchedOutputCount += remaining;
                    batch.UnmatchedCount = remaining;
                }

                DrainReady(lane, batch);
            }
            return batch;
        }

        internal void SeedLoaded(PCBInfo pcb, string pcbId)
        {
            if (pcb == null || pcb.LaneNo <= 0)
                return;

            lock (_sync)
            {
                var key = GetPcbKey(pcb);
                if (_recentCompletedKeys.Contains(key) || FindExactSlot(key) != null)
                    return;

                var lane = GetLane(pcb.LaneNo);
                var normalizedId = NormalizePcbId(pcbId);
                var slot = new PcbSlot(pcb.LaneNo, lane.Epoch, pcb.InputCount, pcb.LoadedTime)
                {
                    Pcb = pcb.ToCopy(),
                    PcbKey = key,
                    PcbId = normalizedId,
                    LoadReported = true,
                };
                if (normalizedId.Length > 0 && ContainsActiveIdentity(normalizedId, null))
                    slot.HasIdentityConflict = true;
                lane.Slots.Add(slot);
            }
        }

        internal int Clear()
        {
            lock (_sync)
            {
                var count = _lanes.Values.Sum(x =>
                    x.Slots.Count + x.ObservedLoads.Count + x.StagedIdentities.Count + x.UnmatchedOutputCount);
                _lanes.Clear();
                _recentCompletedKeys.Clear();
                _recentCompletedOrder.Clear();
                _ignorePcbCallbacksBefore = DateTime.Now;
                _nextIdentityGeneration++;
                return count;
            }
        }

        internal bool IsStagedIdentityPending(int laneNo, string pcbId, long generation)
        {
            var normalizedId = NormalizePcbId(pcbId);
            if (laneNo <= 0 || normalizedId.Length == 0)
                return false;

            lock (_sync)
            {
                LaneState lane;
                if (!_lanes.TryGetValue(laneNo, out lane) ||
                    lane.IdentityGeneration != generation ||
                    lane.StagedIdentities.Count == 0 ||
                    !string.Equals(lane.StagedIdentities.Peek(), normalizedId, StringComparison.OrdinalIgnoreCase))
                    return false;

                return true;
            }
        }

        internal int GetPendingCount()
        {
            lock (_sync)
            {
                return _lanes.Values.Sum(x =>
                    x.Slots.Count + x.ObservedLoads.Count + x.StagedIdentities.Count + x.UnmatchedOutputCount);
            }
        }

        internal int GetPendingUnloadCount(int laneNo)
        {
            lock (_sync)
            {
                LaneState lane;
                return _lanes.TryGetValue(laneNo, out lane)
                    ? lane.Slots.Count + lane.UnmatchedOutputCount
                    : 0;
            }
        }

        internal IList<string> GetActivePcbIds(int laneNo)
        {
            lock (_sync)
            {
                LaneState lane;
                if (!_lanes.TryGetValue(laneNo, out lane))
                    return new string[0];

                return lane.Slots
                    .Where(x => !x.HasIdentityConflict && x.PcbId.Length > 0)
                    .Select(x => x.PcbId)
                    .ToArray();
            }
        }

        internal static string GetPcbKey(PCBInfo pcb)
        {
            return pcb == null
                ? string.Empty
                : string.Concat(pcb.LaneNo, ":", pcb.InputCount, ":", pcb.LoadedTime.Ticks);
        }

        internal static string NormalizePcbId(string pcbId)
        {
            return string.IsNullOrWhiteSpace(pcbId) ? string.Empty : pcbId.Trim();
        }

        private PcbCorrelationBatch ObservePcb(PCBInfo pcb, string pcbId, bool isUnloaded)
        {
            var batch = new PcbCorrelationBatch();
            if (pcb == null || pcb.LaneNo <= 0)
            {
                batch.UnmatchedCount = 1;
                return batch;
            }

            lock (_sync)
            {
                var lane = GetLane(pcb.LaneNo);
                var key = GetPcbKey(pcb);
                var exactSlot = FindExactSlot(key);
                if (pcb.LoadedTime <= _ignorePcbCallbacksBefore ||
                    (exactSlot == null && pcb.LoadedTime < lane.EpochStartedAt))
                {
                    batch.DiscardedCount = 1;
                    return batch;
                }

                if (_recentCompletedKeys.Contains(key) ||
                    (exactSlot == null && IsCurrentLogicalKeyCompleted(lane, pcb)))
                    return batch;

                var slot = exactSlot ?? FindCurrentInputSlot(lane, pcb.InputCount);
                if (slot == null)
                {
                    if (isUnloaded)
                    {
                        batch.UnmatchedCount = 1;
                        return batch;
                    }

                    ObservedPcb existing;
                    if (lane.ObservedLoads.TryGetValue(pcb.InputCount, out existing))
                    {
                        if (!string.Equals(GetPcbKey(existing.Pcb), key, StringComparison.Ordinal))
                        {
                            existing.HasConflict = true;
                            batch.ConflictingIdentityCount++;
                        }
                        else
                        {
                            var normalized = NormalizePcbId(pcbId);
                            if (existing.PcbId.Length == 0)
                                existing.PcbId = normalized;
                            else if (normalized.Length > 0 && !string.Equals(existing.PcbId, normalized, StringComparison.OrdinalIgnoreCase))
                            {
                                existing.HasConflict = true;
                                batch.ConflictingIdentityCount++;
                            }
                        }
                        return batch;
                    }

                    lane.ObservedLoads[pcb.InputCount] = new ObservedPcb(pcb.ToCopy(), NormalizePcbId(pcbId));
                    return batch;
                }

                AttachPcb(lane, slot, pcb, pcbId, batch);
                DrainReady(lane, batch);
            }
            return batch;
        }

        private void DrainReady(LaneState lane, PcbCorrelationBatch batch)
        {
            for (var i = 0; i < lane.Slots.Count; i++)
            {
                var slot = lane.Slots[i];
                if (slot.LoadReported || slot.HasIdentityConflict || slot.PcbId.Length == 0)
                    continue;

                slot.LoadReported = true;
                batch.Loads.Add(slot.ToReportItem(slot.InputDetectedTime));
            }

            for (var i = lane.Slots.Count - 1; i >= 0; i--)
            {
                var slot = lane.Slots[i];
                if (!slot.LoadReported || !slot.OutCountConfirmed || slot.HasIdentityConflict || slot.PcbId.Length == 0)
                    continue;

                lane.Slots.RemoveAt(i);
                batch.Unloads.Insert(0, slot.ToReportItem(slot.OutputDetectedTime));
                RememberCompleted(slot);
            }
        }

        private void AttachPcb(LaneState lane, PcbSlot slot, PCBInfo pcb, string pcbId, PcbCorrelationBatch batch)
        {
            var normalizedId = NormalizePcbId(pcbId);
            if (normalizedId.Length > 0)
            {
                if (slot.PcbId.Length > 0 && !string.Equals(slot.PcbId, normalizedId, StringComparison.OrdinalIgnoreCase))
                {
                    slot.HasIdentityConflict = true;
                    batch.ConflictingIdentityCount++;
                    return;
                }

                if (slot.PcbId.Length == 0 && ContainsActiveIdentity(normalizedId, slot))
                {
                    slot.HasIdentityConflict = true;
                    batch.DuplicateIdentityCount++;
                    return;
                }

                slot.PcbId = normalizedId;
                ConsumeMatchingStagedIdentity(lane, normalizedId);
            }

            slot.Pcb = pcb.ToCopy();
            slot.PcbKey = GetPcbKey(pcb);
        }

        private PcbSlot FindExactSlot(string key)
        {
            if (key.Length == 0)
                return null;

            foreach (var lane in _lanes.Values)
            {
                for (var i = 0; i < lane.Slots.Count; i++)
                {
                    if (string.Equals(lane.Slots[i].PcbKey, key, StringComparison.Ordinal))
                        return lane.Slots[i];
                }
            }
            return null;
        }

        private static PcbSlot FindCurrentInputSlot(LaneState lane, int inputCount)
        {
            for (var i = 0; i < lane.Slots.Count; i++)
            {
                var slot = lane.Slots[i];
                if (slot.Epoch == lane.Epoch && slot.InputCount == inputCount)
                    return slot;
            }
            return null;
        }

        private bool ContainsActiveOrStagedIdentity(string pcbId)
        {
            return ContainsActiveIdentity(pcbId, null) ||
                _lanes.Values.Any(lane => lane.StagedIdentities.Any(
                    x => string.Equals(x, pcbId, StringComparison.OrdinalIgnoreCase)));
        }

        private bool ContainsActiveIdentity(string pcbId, PcbSlot except)
        {
            foreach (var lane in _lanes.Values)
            {
                for (var i = 0; i < lane.Slots.Count; i++)
                {
                    var slot = lane.Slots[i];
                    if (!ReferenceEquals(slot, except) &&
                        slot.PcbId.Length > 0 &&
                        string.Equals(slot.PcbId, pcbId, StringComparison.OrdinalIgnoreCase))
                        return true;
                }
            }
            return false;
        }

        private static void ConsumeMatchingStagedIdentity(LaneState lane, string pcbId)
        {
            if (lane.StagedIdentities.Count == 0 ||
                !string.Equals(lane.StagedIdentities.Peek(), pcbId, StringComparison.OrdinalIgnoreCase))
                return;
            lane.StagedIdentities.Dequeue();
        }

        private bool IsCurrentLogicalKeyCompleted(LaneState lane, PCBInfo pcb)
        {
            return pcb.LoadedTime >= lane.EpochStartedAt &&
                _recentCompletedKeys.Contains(GetLogicalKey(pcb.LaneNo, lane.Epoch, pcb.InputCount));
        }

        private LaneState GetLane(int laneNo)
        {
            LaneState lane;
            if (!_lanes.TryGetValue(laneNo, out lane))
            {
                lane = new LaneState();
                lane.IdentityGeneration = ++_nextIdentityGeneration;
                _lanes[laneNo] = lane;
            }
            return lane;
        }

        private void RememberCompleted(PcbSlot slot)
        {
            RememberCompletedKey(slot.PcbKey);
            RememberCompletedKey(GetLogicalKey(slot.LaneNo, slot.Epoch, slot.InputCount));
        }

        private void RememberCompletedKey(string key)
        {
            if (key.Length == 0 || !_recentCompletedKeys.Add(key))
                return;

            _recentCompletedOrder.Enqueue(key);
            while (_recentCompletedOrder.Count > RecentCompletedLimit)
                _recentCompletedKeys.Remove(_recentCompletedOrder.Dequeue());
        }

        private static string GetLogicalKey(int laneNo, int epoch, int inputCount)
        {
            return string.Concat("L:", laneNo, ":", epoch, ":", inputCount);
        }

        private sealed class LaneState
        {
            internal int Epoch { get; set; }
            internal DateTime EpochStartedAt { get; set; } = DateTime.MinValue;
            internal long IdentityGeneration { get; set; }
            internal List<PcbSlot> Slots { get; } = new List<PcbSlot>();
            internal Dictionary<int, ObservedPcb> ObservedLoads { get; } = new Dictionary<int, ObservedPcb>();
            internal Queue<string> StagedIdentities { get; } = new Queue<string>();
            internal int UnmatchedOutputCount { get; set; }
        }

        private sealed class ObservedPcb
        {
            internal ObservedPcb(PCBInfo pcb, string pcbId)
            {
                Pcb = pcb;
                PcbId = NormalizePcbId(pcbId);
            }

            internal PCBInfo Pcb { get; private set; }
            internal string PcbId { get; set; }
            internal bool HasConflict { get; set; }
        }

        private sealed class PcbSlot
        {
            internal PcbSlot(int laneNo, int epoch, int inputCount, DateTime inputDetectedTime)
            {
                LaneNo = laneNo;
                Epoch = epoch;
                InputCount = inputCount;
                InputDetectedTime = inputDetectedTime;
                PcbKey = string.Empty;
                PcbId = string.Empty;
            }

            internal int LaneNo { get; private set; }
            internal int Epoch { get; private set; }
            internal int InputCount { get; private set; }
            internal DateTime InputDetectedTime { get; private set; }
            internal DateTime OutputDetectedTime { get; set; }
            internal PCBInfo Pcb { get; set; }
            internal string PcbKey { get; set; }
            internal string PcbId { get; set; }
            internal bool LoadReported { get; set; }
            internal bool OutCountConfirmed { get; set; }
            internal bool HasIdentityConflict { get; set; }

            internal PcbCorrelationItem ToReportItem(DateTime detectedTime)
            {
                var loadedTime = Pcb == null || Pcb.LoadedTime == default(DateTime)
                    ? InputDetectedTime
                    : Pcb.LoadedTime;
                return new PcbCorrelationItem(
                    LaneNo,
                    InputCount,
                    Pcb == null ? null : Pcb.ToCopy(),
                    PcbId,
                    loadedTime,
                    detectedTime);
            }
        }
    }

    internal sealed class PcbCycleTimeTracker
    {
        private readonly object _sync = new object();
        private readonly Dictionary<int, CycleLaneState> _lanes = new Dictionary<int, CycleLaneState>();

        internal void SeedLoaded(PCBInfo pcb)
        {
            if (pcb == null || pcb.LaneNo <= 0)
                return;
            AddInputs(pcb.LaneNo, 1, pcb.LoadedTime);
        }

        internal void AddInputs(int laneNo, int count, DateTime detectedTime)
        {
            if (laneNo <= 0 || count <= 0)
                return;

            lock (_sync)
            {
                var lane = GetLane(laneNo);
                for (var i = 0; i < count; i++)
                {
                    if (lane.UnmatchedOutputs > 0)
                        lane.UnmatchedOutputs--;
                    else
                        lane.LoadedTimes.Enqueue(detectedTime);
                }
            }
        }

        internal IList<DateTime> TakeOutputs(int laneNo, int count)
        {
            var result = new List<DateTime>();
            if (laneNo <= 0 || count <= 0)
                return result;

            lock (_sync)
            {
                var lane = GetLane(laneNo);
                for (var i = 0; i < count; i++)
                {
                    if (lane.LoadedTimes.Count > 0)
                    {
                        result.Add(lane.LoadedTimes.Dequeue());
                    }
                    else
                    {
                        lane.UnmatchedOutputs++;
                        result.Add(DateTime.MinValue);
                    }
                }
            }
            return result;
        }

        internal int Clear()
        {
            lock (_sync)
            {
                var count = _lanes.Values.Sum(x => x.LoadedTimes.Count + x.UnmatchedOutputs);
                _lanes.Clear();
                return count;
            }
        }

        internal int GetPendingCount()
        {
            lock (_sync)
                return _lanes.Values.Sum(x => x.LoadedTimes.Count + x.UnmatchedOutputs);
        }

        private CycleLaneState GetLane(int laneNo)
        {
            CycleLaneState lane;
            if (!_lanes.TryGetValue(laneNo, out lane))
            {
                lane = new CycleLaneState();
                _lanes[laneNo] = lane;
            }
            return lane;
        }

        private sealed class CycleLaneState
        {
            internal Queue<DateTime> LoadedTimes { get; } = new Queue<DateTime>();
            internal int UnmatchedOutputs { get; set; }
        }
    }

    internal sealed class PcbCorrelationBatch
    {
        internal IList<PcbCorrelationItem> Loads { get; } = new List<PcbCorrelationItem>();
        internal IList<PcbCorrelationItem> Unloads { get; } = new List<PcbCorrelationItem>();
        internal int UnmatchedCount { get; set; }
        internal int DiscardedCount { get; set; }
        internal int AmbiguousIdentityCount { get; set; }
        internal int ConflictingIdentityCount { get; set; }
        internal int DuplicateIdentityCount { get; set; }
        internal bool IdentityAttachedToExistingSlot { get; set; }
        internal bool IdentityStagedForInput { get; set; }

        internal bool HasCorrelationError
        {
            get
            {
                return UnmatchedCount > 0 ||
                    DiscardedCount > 0 ||
                    AmbiguousIdentityCount > 0 ||
                    ConflictingIdentityCount > 0 ||
                    DuplicateIdentityCount > 0;
            }
        }
    }

    internal sealed class PcbCorrelationItem
    {
        internal PcbCorrelationItem(
            int laneNo,
            int inputCount,
            PCBInfo pcb,
            string pcbId,
            DateTime loadedTime,
            DateTime detectedTime)
        {
            LaneNo = laneNo;
            InputCount = inputCount;
            Pcb = pcb;
            PcbId = PcbEventCorrelation.NormalizePcbId(pcbId);
            LoadedTime = loadedTime;
            DetectedTime = detectedTime;
        }

        internal int LaneNo { get; private set; }
        internal int InputCount { get; private set; }
        internal PCBInfo Pcb { get; private set; }
        internal string PcbId { get; private set; }
        internal DateTime LoadedTime { get; private set; }
        internal DateTime DetectedTime { get; private set; }
    }
}
