using System;
using System.Collections.Generic;

namespace KccSecsGem.Models
{
    /// <summary>
    /// S3F103 Job Data 후보 메시지를 필드 해석 없이 보존하는 준비 단계 모델이다.
    /// 사용 방향, 호출 시점, 필수 필드, 응답 규칙 및 JOBID/RJOBID 추출 방식이 확정되지 않았으므로 Parser나 업무 규칙을 포함하지 않는다.
    /// </summary>
    public sealed class KccJobDataMessage
    {
        private readonly KccFieldValue[] _fields;

        /// <summary>
        /// 원본 필드 순서와 관측 시각을 유지하는 Job Data 메시지를 만든다.
        /// </summary>
        /// <param name="fields">원본 S3F103 구조 순서대로 정렬된 필드 목록이다.</param>
        /// <param name="observedAtUtc">송수신 방향을 가정하지 않고 메시지를 관측한 UTC 시각이다.</param>
        public KccJobDataMessage(IEnumerable<KccFieldValue> fields, DateTime observedAtUtc)
        {
            if (fields == null)
                throw new ArgumentNullException("fields");
            if (observedAtUtc.Kind != DateTimeKind.Utc)
                throw new ArgumentException("Job Data timestamp must be UTC.", "observedAtUtc");

            var copy = new List<KccFieldValue>();
            foreach (KccFieldValue field in fields)
            {
                if (field == null)
                    throw new ArgumentException("Job Data fields cannot contain null.", "fields");
                copy.Add(field);
            }

            _fields = copy.ToArray();
            ObservedAtUtc = observedAtUtc;
        }

        /// <summary>
        /// 원본 순서를 유지한 Job Data 필드의 읽기 전용 복사본을 가져온다.
        /// 필수 필드 판단이나 JOBID/RJOBID 매핑은 수행하지 않는다.
        /// </summary>
        public IList<KccFieldValue> Fields
        {
            get { return Array.AsReadOnly((KccFieldValue[])_fields.Clone()); }
        }

        /// <summary>송수신 방향을 가정하지 않고 메시지를 관측한 UTC 시각을 가져온다.</summary>
        public DateTime ObservedAtUtc { get; private set; }
    }
}
