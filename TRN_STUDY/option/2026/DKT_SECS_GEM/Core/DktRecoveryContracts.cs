using System;

namespace DktSecsGem.Core
{
    internal sealed class DktProtocolRecoverySnapshot
    {
        public DktProtocolRecoverySnapshot(
            long version,
            bool connected,
            bool requiresSessionVerification,
            bool verifiedOnlineLocalSession)
        {
            Version = version;
            Connected = connected;
            RequiresSessionVerification = requiresSessionVerification;
            VerifiedOnlineLocalSession = verifiedOnlineLocalSession;
        }

        public long Version { get; private set; }
        public bool Connected { get; private set; }
        public bool RequiresSessionVerification { get; private set; }
        public bool VerifiedOnlineLocalSession { get; private set; }
    }

    /// <summary>
    /// EventID 612 only identifies a CEID. Keep exactly one CEID 1001 native
    /// transaction in flight so a late completion can never verify a newer HSMS
    /// availability.
    /// </summary>
    internal sealed class DktNativeReportCompletionCoordinator
    {
        internal sealed class Registration
        {
            internal Registration(
                long sequence,
                long sessionEpoch,
                long availabilityEpoch)
            {
                Sequence = sequence;
                SessionEpoch = sessionEpoch;
                AvailabilityEpoch = availabilityEpoch;
            }

            public long Sequence { get; private set; }
            public long SessionEpoch { get; private set; }
            public long AvailabilityEpoch { get; private set; }
            internal bool SendAccepted { get; set; }
            internal bool CompletionObserved { get; set; }
            internal bool CompletionClaimed { get; set; }
            internal bool TimeoutReported { get; set; }
            internal bool NativeRecycleReported { get; set; }
        }

        private readonly object _sync = new object();
        private Registration _pending;

        public Registration TryRegister(long sequence, long sessionEpoch, long availabilityEpoch)
        {
            lock (_sync)
            {
                if (_pending != null)
                    return null;

                var registration = new Registration(
                    sequence,
                    sessionEpoch,
                    availabilityEpoch);
                _pending = registration;
                return registration;
            }
        }

        public void Cancel(Registration registration)
        {
            if (registration == null) return;
            lock (_sync)
            {
                if (ReferenceEquals(_pending, registration))
                    _pending = null;
            }
        }

        public void ResetAfterNativeStop()
        {
            lock (_sync)
                _pending = null;
        }

        public bool IsAwaitingCompletion
        {
            get
            {
                lock (_sync)
                    return _pending != null && !_pending.TimeoutReported;
            }
        }

        public bool RequiresNativeRecycle
        {
            get
            {
                lock (_sync)
                    return _pending != null && _pending.TimeoutReported;
            }
        }

        public bool TryClaimNativeRecycleRequest()
        {
            lock (_sync)
            {
                if (_pending == null || !_pending.TimeoutReported ||
                    _pending.NativeRecycleReported)
                    return false;

                _pending.NativeRecycleReported = true;
                return true;
            }
        }

        public void RearmNativeRecycleRequest()
        {
            lock (_sync)
            {
                if (_pending != null && _pending.TimeoutReported)
                    _pending.NativeRecycleReported = false;
            }
        }

        public Registration TryMarkPendingTimedOut(Registration registration)
        {
            if (registration == null) return null;
            lock (_sync)
            {
                if (!ReferenceEquals(_pending, registration) || registration.TimeoutReported)
                    return null;
                registration.TimeoutReported = true;
                return registration;
            }
        }

        public Registration OnSendAccepted(Registration registration)
        {
            if (registration == null) throw new ArgumentNullException("registration");
            lock (_sync)
            {
                registration.SendAccepted = true;
                return TryClaimNoLock(registration);
            }
        }

        public Registration OnNativeCompletion()
        {
            lock (_sync)
            {
                if (_pending == null)
                    return null;

                var registration = _pending;
                _pending = null;
                registration.CompletionObserved = true;
                return TryClaimNoLock(registration);
            }
        }

        private static Registration TryClaimNoLock(Registration registration)
        {
            if (!registration.SendAccepted ||
                !registration.CompletionObserved ||
                registration.CompletionClaimed)
                return null;

            registration.CompletionClaimed = true;
            return registration;
        }
    }

    internal static class DktOnlineLocalCompletionEligibility
    {
        public static bool IsCurrent(
            DktNativeReportCompletionCoordinator.Registration registration,
            long sessionEpoch,
            long availabilityEpoch,
            bool canPublishToHost)
        {
            return registration != null &&
                registration.SessionEpoch == sessionEpoch &&
                registration.AvailabilityEpoch == availabilityEpoch &&
                canPublishToHost;
        }
    }

    internal sealed class DktOnlineLocalCompletionTimeoutException : TimeoutException
    {
        public DktOnlineLocalCompletionTimeoutException(string message)
            : base(message)
        {
        }
    }

    internal sealed class DktOnlineLocalCompletionFenceException : InvalidOperationException
    {
        public DktOnlineLocalCompletionFenceException(string message)
            : base(message)
        {
        }
    }
}
