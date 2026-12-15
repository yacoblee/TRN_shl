using System;
using System.Collections.Generic;

namespace KccSecsGem.Contract
{
    /// <summary>
    /// KCC 준비 작업에서 문서를 어떤 용도로 사용해야 하는지 구분한다.
    /// 최신 구현 기준, 장비사 검토 응답, 과거 비교 자료를 분리하여 오래된 CEID 의미가 최신 계약에 섞이는 것을 방지한다.
    /// </summary>
    public enum KccReferenceRole
    {
        /// <summary>향후 구현 시 우선 적용해야 하는 최신 고객 기준 문서이다.</summary>
        CurrentBaseline,

        /// <summary>장비사 검토 결과와 질의 항목을 확인하기 위한 보조 문서이다.</summary>
        SupplierResponse,

        /// <summary>변경 이력을 비교하기 위한 과거 문서이며 최신 구현 근거로 사용하지 않는다.</summary>
        HistoricalComparison
    }

    /// <summary>
    /// 사양 검토에 사용한 문서의 파일명, 역할 및 구현 기준 여부를 보존한다.
    /// 파일 자체를 실행 시점에 읽지 않으므로 배포 환경에 문서가 없어도 옵션 라이브러리 동작에는 영향을 주지 않는다.
    /// </summary>
    public sealed class KccReferenceDocument
    {
        /// <summary>문서의 식별 정보와 사용 목적을 만든다.</summary>
        /// <param name="fileName">검토 당시 확인한 문서 파일명이다.</param>
        /// <param name="role">현재 기준, 응답 자료 또는 과거 비교 자료 중 하나이다.</param>
        /// <param name="authoritativeAfterVerification">원문 대조가 끝난 뒤 구현 기준으로 사용할 문서이면 true이다.</param>
        /// <param name="note">문서를 사용할 때 지켜야 할 범위와 주의 사항이다.</param>
        public KccReferenceDocument(
            string fileName,
            KccReferenceRole role,
            bool authoritativeAfterVerification,
            string note)
        {
            FileName = fileName ?? string.Empty;
            Role = role;
            IsAuthoritativeAfterVerification = authoritativeAfterVerification;
            Note = note ?? string.Empty;
        }

        /// <summary>검토한 원본 문서의 파일명을 가져온다.</summary>
        public string FileName { get; private set; }

        /// <summary>해당 문서가 준비 작업에서 담당하는 역할을 가져온다.</summary>
        public KccReferenceRole Role { get; private set; }

        /// <summary>
        /// 원문 대조가 완료된 뒤 이 문서를 구현 기준으로 사용할 예정인지 가져온다.
        /// 현재 사용 가능 여부는 KccReferenceBaseline.IsCurrentlyUsableForImplementation으로 별도 확인해야 한다.
        /// </summary>
        public bool IsAuthoritativeAfterVerification { get; private set; }

        /// <summary>문서 사용 범위와 버전 충돌 방지 지침을 가져온다.</summary>
        public string Note { get; private set; }
    }

    /// <summary>
    /// KCC SECS/GEM 준비 시 식별한 문서 기준선을 고정한다.
    /// 2026-08-07 표기의 공통 v0.6 문서 두 건을 향후 원문 대조 기준으로 두고, 장비사 보증서 응답은 검토 근거로만 사용한다.
    /// 2023년 P3 v3.2.5 문서는 변경점 비교용이며 특히 CEID 5327~5329의 과거 의미를 구현에 복사하지 않는다.
    /// 최신 v0.6 원문 파일을 직접 대조하기 전까지는 후보 값에 기반한 실행 구현을 계속 차단한다.
    /// </summary>
    public static class KccReferenceBaseline
    {
        /// <summary>현재 준비 기준으로 고정한 고객 공통 사양 개정 번호이다.</summary>
        public const string CurrentRevision = "v0.6";

        /// <summary>
        /// 최신 v0.6 원문 내용이 직접 대조 완료되었는지 나타낸다.
        /// false인 동안에는 사양 검토 단계의 후보 값만 보존하고 메시지 Parser, ACK, Report 연결 및 Runtime 동작을 확정하면 안 된다.
        /// </summary>
        public static readonly bool CurrentOriginalContentVerified = false;

        private static readonly KccReferenceDocument[] Documents =
        {
            new KccReferenceDocument(
                "KCC_COMM_장비_IF_사양서_공통_SECS(HSMS)_v0.6_260807.docx",
                KccReferenceRole.CurrentBaseline,
                true,
                "원문 확보 후 HSMS/SECS 메시지와 CEID/RPTID 어휘를 직접 대조할 최신 기준으로 사용한다."),
            new KccReferenceDocument(
                "KCC_CIM_공통_시나리오_v0.6_260807.pptx",
                KccReferenceRole.CurrentBaseline,
                true,
                "원문 확보 후 장비와 Host 사이의 공통 시나리오 순서를 직접 대조할 최신 기준으로 사용한다."),
            new KccReferenceDocument(
                "260129 설비 통신 사양 보증서_R2_TSM.xlsx",
                KccReferenceRole.SupplierResponse,
                false,
                "장비사 검토 응답과 미결 항목을 확인하되 고객 사양을 대체하지 않는다."),
            new KccReferenceDocument(
                "KCC P3_CIM_SECS장비_온라인사양서_20231206_v3.2.5.docx",
                KccReferenceRole.HistoricalComparison,
                false,
                "변경 이력 비교에만 사용하며 5327~5329의 과거 Basket 의미를 최신 계약에 적용하지 않는다.")
        };

        /// <summary>
        /// 검토 기준 문서 목록을 읽기 전용 복사본으로 반환한다.
        /// 반환 값은 추적용 메타데이터이며 문서 내용을 대체하지 않는다.
        /// </summary>
        public static IList<KccReferenceDocument> GetDocuments()
        {
            return Array.AsReadOnly((KccReferenceDocument[])Documents.Clone());
        }

        /// <summary>
        /// 지정한 파일명을 현재 구현 근거로 사용할 수 있는지 확인한다.
        /// 최신 원문 대조가 완료되고 해당 문서가 향후 기준으로 지정된 경우에만 true이며, 파일명 비교는 대소문자 차이를 허용한다.
        /// </summary>
        /// <param name="fileName">기준 여부를 확인할 문서 파일명이다.</param>
        /// <returns>원문 대조가 완료된 현재 구현 기준 문서이면 true이고, 그 전이거나 보조 자료이면 false이다.</returns>
        public static bool IsCurrentlyUsableForImplementation(string fileName)
        {
            if (!CurrentOriginalContentVerified)
                return false;

            for (int index = 0; index < Documents.Length; index++)
            {
                if (string.Equals(Documents[index].FileName, fileName, StringComparison.OrdinalIgnoreCase))
                    return Documents[index].IsAuthoritativeAfterVerification;
            }

            return false;
        }
    }
}
