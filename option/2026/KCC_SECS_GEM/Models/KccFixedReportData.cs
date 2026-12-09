using System;
using System.Collections.Generic;
using KccSecsGem.Contract;

namespace KccSecsGem.Models
{
    /// <summary>
    /// 최신 v0.6에서 제시된 고정 RPTID 후보와 필드 값을 담는 준비 단계 모델이다.
    /// CEID와 RPTID의 연결, Report별 VID 목록 및 필수 여부를 모델 안에서 추정하지 않아 기존 TSM 동적 Report 구성이 섞이지 않게 한다.
    /// </summary>
    public sealed class KccFixedReportData
    {
        private readonly KccFieldValue[] _fields;

        /// <summary>
        /// 후보 RPTID와 원본 필드 순서를 유지하는 고정 Report 데이터를 만든다.
        /// </summary>
        /// <param name="reportId">v0.6에서 확인된 100, 117, 307 또는 500 중 하나이다.</param>
        /// <param name="fields">향후 합의될 Report 구조 순서대로 정렬된 필드 목록이다.</param>
        public KccFixedReportData(int reportId, IEnumerable<KccFieldValue> fields)
        {
            if (!KccProtocolContract.IsCandidateFixedReportId(reportId))
                throw new ArgumentOutOfRangeException("reportId", "Report ID is not part of the KCC v0.6 candidate catalog.");
            if (fields == null)
                throw new ArgumentNullException("fields");

            var copy = new List<KccFieldValue>();
            foreach (KccFieldValue field in fields)
            {
                if (field == null)
                    throw new ArgumentException("Fixed Report fields cannot contain null.", "fields");
                copy.Add(field);
            }

            ReportId = reportId;
            _fields = copy.ToArray();
        }

        /// <summary>최신 v0.6의 고정 Report 후보 식별자를 가져온다.</summary>
        public int ReportId { get; private set; }

        /// <summary>
        /// 원본 순서를 유지한 Report 필드의 읽기 전용 복사본을 가져온다.
        /// 이 목록의 구성이 확정됐다는 의미가 아니며 CEID 연결 정보도 포함하지 않는다.
        /// </summary>
        public IList<KccFieldValue> Fields
        {
            get { return Array.AsReadOnly((KccFieldValue[])_fields.Clone()); }
        }
    }
}
