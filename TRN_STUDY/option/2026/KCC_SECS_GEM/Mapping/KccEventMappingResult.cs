using System;
using System.Collections.Generic;
using KccSecsGem.Contract;

namespace KccSecsGem.Mapping
{
    /// <summary>
    /// 확정된 Mapping이 한 Reflow 신호에서 보고하도록 선택한 Collection Event 한 건을 나타낸다.
    /// 최신 v0.6 후보 CEID만 허용하며 Report 연결이나 전송 시점을 함께 저장하지 않는다.
    /// </summary>
    public sealed class KccMappedEvent
    {
        /// <summary>
        /// 최신 v0.6 후보 목록에 있는 CEID로 Mapping 결과를 만든다.
        /// </summary>
        /// <param name="ceid">5323~5328 또는 5335 중 합의 결과로 선택한 식별자이다.</param>
        public KccMappedEvent(int ceid)
        {
            if (!KccProtocolContract.IsCandidateCollectionEventId(ceid))
                throw new ArgumentOutOfRangeException("ceid", "CEID is not part of the KCC v0.6 candidate catalog.");

            Ceid = ceid;
        }

        /// <summary>최신 v0.6 후보 목록에서 선택된 Collection Event 식별자를 가져온다.</summary>
        public int Ceid { get; private set; }
    }

    /// <summary>
    /// Reflow 신호 Mapping의 설정 여부와 결과 이벤트를 구분하여 전달한다.
    /// 미설정 결과는 아직 합의가 없음을 뜻하고, 설정된 빈 결과는 해당 신호를 보고하지 않기로 명시적으로 결정했음을 뜻한다.
    /// </summary>
    public sealed class KccEventMappingResult
    {
        private readonly KccMappedEvent[] _events;

        private KccEventMappingResult(bool isConfigured, IEnumerable<KccMappedEvent> events, string note)
        {
            var copy = new List<KccMappedEvent>();
            var seen = new HashSet<int>();
            if (events != null)
            {
                foreach (KccMappedEvent mappedEvent in events)
                {
                    if (mappedEvent == null)
                        throw new ArgumentException("Mapped events cannot contain null.", "events");
                    if (!seen.Add(mappedEvent.Ceid))
                        throw new ArgumentException("Mapped events cannot contain a duplicate CEID.", "events");
                    copy.Add(mappedEvent);
                }
            }

            IsConfigured = isConfigured;
            _events = copy.ToArray();
            Note = note ?? string.Empty;
        }

        /// <summary>
        /// 해당 신호의 Mapping이 아직 합의되지 않았음을 명시하는 결과를 만든다.
        /// 빈 이벤트 목록만 반환하는 것과 달리 미결 상태를 호출자가 확인할 수 있으므로 임의 전송을 차단할 수 있다.
        /// </summary>
        /// <param name="note">어떤 합의가 남았는지 설명하는 기록이다.</param>
        /// <returns>IsConfigured가 false이고 이벤트가 없는 결과이다.</returns>
        public static KccEventMappingResult Unconfigured(string note)
        {
            return new KccEventMappingResult(false, null, note);
        }

        /// <summary>
        /// 회의에서 확정한 0개, 1개 또는 여러 개의 Collection Event를 Mapping 결과로 만든다.
        /// 빈 목록은 해당 신호를 보고하지 않기로 명시적으로 합의한 경우에만 사용한다.
        /// </summary>
        /// <param name="events">중복이 없고 최신 v0.6 후보에 속한 이벤트 목록이다.</param>
        /// <param name="note">결정 문서나 시나리오 근거를 추적할 수 있는 설명이다.</param>
        /// <returns>IsConfigured가 true인 읽기 전용 Mapping 결과이다.</returns>
        public static KccEventMappingResult Configured(IEnumerable<KccMappedEvent> events, string note)
        {
            if (events == null)
                throw new ArgumentNullException("events");
            return new KccEventMappingResult(true, events, note);
        }

        /// <summary>고객과의 합의에 따라 Mapping이 명시적으로 설정되었는지 가져온다.</summary>
        public bool IsConfigured { get; private set; }

        /// <summary>
        /// 합의 결과로 선택된 Collection Event의 읽기 전용 복사본을 가져온다.
        /// 미설정 상태와 명시적 미보고 상태는 IsConfigured로 구분해야 한다.
        /// </summary>
        public IList<KccMappedEvent> Events
        {
            get { return Array.AsReadOnly((KccMappedEvent[])_events.Clone()); }
        }

        /// <summary>Mapping 결정 또는 미결 상태의 근거를 설명하는 기록을 가져온다.</summary>
        public string Note { get; private set; }
    }
}
