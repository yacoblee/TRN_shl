using System;
using System.Collections.Generic;

namespace KccSecsGem.Contract
{
    /// <summary>
    /// 최신 KCC 공통 사양에서 후보로 제시한 Collection Event를 식별한다.
    /// 이 형식은 사양서의 CEID와 명칭만 보존하며 Reflow 센서, 공정 시점 또는 Report ID와의 연결을 의미하지 않는다.
    /// 실제 발생 조건은 설비 시나리오 합의 후 Mapping 계층에서 별도로 결정해야 한다.
    /// </summary>
    public sealed class KccCollectionEventDefinition
    {
        /// <summary>
        /// 사양서에 기재된 식별자와 명칭으로 이벤트 정의를 만든다.
        /// </summary>
        /// <param name="ceid">Host와 장비가 공유할 Collection Event 식별자이다.</param>
        /// <param name="name">최신 사양서에 표시된 이벤트 명칭이다.</param>
        public KccCollectionEventDefinition(int ceid, string name)
        {
            Ceid = ceid;
            Name = name ?? string.Empty;
        }

        /// <summary>최신 KCC 공통 사양에 기재된 Collection Event 식별자를 가져온다.</summary>
        public int Ceid { get; private set; }

        /// <summary>최신 KCC 공통 사양에 기재된 Collection Event 명칭을 가져온다.</summary>
        public string Name { get; private set; }
    }

    /// <summary>
    /// 현재 확보된 사양 검토 결과에서 KCC 공통 사양 v0.6 후보로 확인된 프로토콜 어휘만 제공한다.
    /// CEID 5323~5328과 5335, 후보 RPTID 100/117/307/500, S3F103 및 S6F11/S6F12가 준비 범위이다.
    /// 최신 원문 파일을 확보해 직접 대조하기 전에는 값의 사용 여부와 구조를 확정하지 않으며, 과거 P3 문서의 5327~5329 의미도 이 계약에 포함하지 않는다.
    /// </summary>
    public static class KccProtocolContract
    {
        /// <summary>사양 검토 결과에서 최신 후보로 식별한 고객 공통 사양의 개정 및 일자 표기이며, 원문 대조 완료를 뜻하지 않는다.</summary>
        public const string SourceSpecificationRevision = "v0.6-260807";

        /// <summary>Job Data 메시지 후보인 S3F103의 Stream 번호이다. 사용 여부와 시점, 필수 필드는 아직 확정하지 않는다.</summary>
        public const byte JobDataStream = 3;

        /// <summary>Job Data 메시지 후보인 S3F103의 Function 번호이다. 본 상수만으로 수신 또는 송신 방향을 가정하지 않는다.</summary>
        public const byte JobDataFunction = 103;

        /// <summary>Collection Event 보고 메시지 S6F11의 Stream 번호이다.</summary>
        public const byte EventReportStream = 6;

        /// <summary>Collection Event 보고 메시지 S6F11의 Function 번호이다.</summary>
        public const byte EventReportFunction = 11;

        /// <summary>S6F11에 대한 응답 S6F12의 Function 번호이다.</summary>
        public const byte EventReportAckFunction = 12;

        /// <summary>Unit In 후보 이벤트의 CEID이다. 실제 입구 신호와의 연결은 미확정이다.</summary>
        public const int UnitInCeid = 5323;

        /// <summary>Unit Out 후보 이벤트의 CEID이다. 실제 출구 신호와의 연결은 미확정이다.</summary>
        public const int UnitOutCeid = 5324;

        /// <summary>Machine In 후보 이벤트의 CEID이다. Unit In과의 사용 구분은 미확정이다.</summary>
        public const int MachineInCeid = 5325;

        /// <summary>Machine Out 후보 이벤트의 CEID이다. Unit Out과의 사용 구분은 미확정이다.</summary>
        public const int MachineOutCeid = 5326;

        /// <summary>Machine Start 후보 이벤트의 CEID이다. 공정 시작 판단 지점은 미확정이다.</summary>
        public const int MachineStartCeid = 5327;

        /// <summary>Machine End 후보 이벤트의 CEID이다. 공정 완료 판단 지점은 미확정이다.</summary>
        public const int MachineEndCeid = 5328;

        /// <summary>Barcode Read 후보 이벤트의 CEID이다. JOBID 또는 RJOBID 반영 규칙은 미확정이다.</summary>
        public const int BarcodeReadCeid = 5335;

        /// <summary>최신 사양에서 제시된 고정 Report 후보 식별자이다. 포함 VID와 CEID 연결은 미확정이다.</summary>
        public const int ReportId100 = 100;

        /// <summary>최신 사양에서 제시된 고정 Report 후보 식별자이다. 포함 VID와 CEID 연결은 미확정이다.</summary>
        public const int ReportId117 = 117;

        /// <summary>최신 사양에서 제시된 고정 Report 후보 식별자이다. 포함 VID와 CEID 연결은 미확정이다.</summary>
        public const int ReportId307 = 307;

        /// <summary>최신 사양에서 제시된 고정 Report 후보 식별자이다. 포함 VID와 CEID 연결은 미확정이다.</summary>
        public const int ReportId500 = 500;

        private static readonly KccCollectionEventDefinition[] CandidateCollectionEvents =
        {
            new KccCollectionEventDefinition(UnitInCeid, "Unit In"),
            new KccCollectionEventDefinition(UnitOutCeid, "Unit Out"),
            new KccCollectionEventDefinition(MachineInCeid, "Machine In"),
            new KccCollectionEventDefinition(MachineOutCeid, "Machine Out"),
            new KccCollectionEventDefinition(MachineStartCeid, "Machine Start"),
            new KccCollectionEventDefinition(MachineEndCeid, "Machine End"),
            new KccCollectionEventDefinition(BarcodeReadCeid, "BCR")
        };

        private static readonly int[] CandidateFixedReportIds =
        {
            ReportId100,
            ReportId117,
            ReportId307,
            ReportId500
        };

        /// <summary>
        /// 최신 공통 사양에서 확인된 Collection Event 후보 목록을 읽기 전용 복사본으로 반환한다.
        /// 호출자는 이 목록에서 필요한 subset을 임의로 선택하지 말고 고객과의 시나리오 합의 결과를 Mapping에 반영해야 한다.
        /// </summary>
        public static IList<KccCollectionEventDefinition> GetCandidateCollectionEvents()
        {
            return Array.AsReadOnly((KccCollectionEventDefinition[])CandidateCollectionEvents.Clone());
        }

        /// <summary>
        /// 최신 공통 사양에서 확인된 고정 Report 후보 식별자를 읽기 전용 복사본으로 반환한다.
        /// 이 목록은 Report 정의가 완료되었다는 뜻이 아니며 각 Report의 VID와 CEID 연결은 별도 합의 대상이다.
        /// </summary>
        public static IList<int> GetCandidateFixedReportIds()
        {
            return Array.AsReadOnly((int[])CandidateFixedReportIds.Clone());
        }

        /// <summary>
        /// 입력한 CEID가 최신 v0.6의 후보 목록에 있는지 확인한다.
        /// Mapping 계층은 과거 문서의 번호나 임의의 번호가 들어오는 것을 차단하기 위해 이 검사를 사용한다.
        /// </summary>
        /// <param name="ceid">검사할 Collection Event 식별자이다.</param>
        /// <returns>최신 후보 목록에 있으면 true이고, 그렇지 않으면 false이다.</returns>
        public static bool IsCandidateCollectionEventId(int ceid)
        {
            for (int index = 0; index < CandidateCollectionEvents.Length; index++)
            {
                if (CandidateCollectionEvents[index].Ceid == ceid)
                    return true;
            }

            return false;
        }

        /// <summary>
        /// 입력한 RPTID가 최신 v0.6의 고정 Report 후보 목록에 있는지 확인한다.
        /// 동적 Report 등록 방식이나 기존 회사의 Report 번호가 섞이지 않도록 준비 단계에서 사용하는 검사이다.
        /// </summary>
        /// <param name="reportId">검사할 Report 식별자이다.</param>
        /// <returns>최신 후보 목록에 있으면 true이고, 그렇지 않으면 false이다.</returns>
        public static bool IsCandidateFixedReportId(int reportId)
        {
            for (int index = 0; index < CandidateFixedReportIds.Length; index++)
            {
                if (CandidateFixedReportIds[index] == reportId)
                    return true;
            }

            return false;
        }
    }
}
