using System;
using System.Collections.Generic;

namespace KccSecsGem.Contract
{
    /// <summary>
    /// 구현 전에 고객 및 내부 회의에서 확정해야 하는 KCC 계약 항목을 식별한다.
    /// 각 값은 서로 다른 코드 변경 지점을 가지므로 한 항목의 합의 결과를 다른 항목에 암묵적으로 확장하지 않는다.
    /// </summary>
    public enum KccOpenDecisionKey
    {
        /// <summary>CEID 5323~5328 가운데 Reflow가 실제 보고할 subset을 결정한다.</summary>
        CollectionEventSubset,

        /// <summary>장비의 입구와 출구 관측 지점을 Unit 또는 Machine CEID에 연결하는 규칙을 결정한다.</summary>
        EntryExitEventMapping,

        /// <summary>S3F103의 사용 여부, 방향, 호출 시점 및 필수 필드를 결정한다.</summary>
        JobDataMessage,

        /// <summary>Barcode 결과를 JOBID 및 RJOBID에 반영하는 규칙과 실패 처리를 결정한다.</summary>
        BarcodeJobIdentity,

        /// <summary>Recipe 제어 방식과 고정 Report의 최종 구성을 결정한다.</summary>
        RecipeAndFixedReports
    }

    /// <summary>
    /// 미결 항목의 제목과 코드 연결 전에 필요한 완료 조건을 함께 보존한다.
    /// 회의 결과를 반영할 때 제목만 보고 구현을 시작하지 않고 CompletionCondition을 확인하도록 구성한다.
    /// </summary>
    public sealed class KccOpenDecision
    {
        /// <summary>미결 항목과 완료 조건을 만든다.</summary>
        /// <param name="key">항목을 안정적으로 식별하는 값이다.</param>
        /// <param name="title">회의와 변경 기록에 사용할 짧은 제목이다.</param>
        /// <param name="completionCondition">실행 코드 연결 전에 받아야 할 구체적인 합의 결과이다.</param>
        public KccOpenDecision(KccOpenDecisionKey key, string title, string completionCondition)
        {
            Key = key;
            Title = title ?? string.Empty;
            CompletionCondition = completionCondition ?? string.Empty;
        }

        /// <summary>미결 항목을 코드에서 식별할 수 있는 키를 가져온다.</summary>
        public KccOpenDecisionKey Key { get; private set; }

        /// <summary>미결 항목의 회의용 제목을 가져온다.</summary>
        public string Title { get; private set; }

        /// <summary>실행 경로를 연결하기 전에 충족해야 하는 완료 조건을 가져온다.</summary>
        public string CompletionCondition { get; private set; }
    }

    /// <summary>
    /// 현재 커밋의 준비 범위와 의도적으로 제외한 연결 범위를 정의한다.
    /// 프로젝트는 Solution에서 검토하고 빌드할 수 있지만 회사 선택 목록, 설정 화면, Main 분기 및 Reflow 프로젝트 참조에는 연결하지 않는다.
    /// 따라서 사양이 확정되기 전에는 사용자가 KCC 옵션을 선택하거나 프로그램이 KCC 통신을 시작할 수 없다.
    /// </summary>
    public static class KccPreparationScope
    {
        /// <summary>현재 단계에서 회사 선택 목록 또는 설정 화면 연결을 포함하지 않았음을 나타낸다.</summary>
        public const bool IncludesCompanySelection = false;

        /// <summary>현재 단계에서 Reflow Main의 생성, 시작 및 종료 분기 연결을 포함하지 않았음을 나타낸다.</summary>
        public const bool IncludesRuntimeIntegration = false;

        private static readonly KccOpenDecision[] OpenDecisions =
        {
            new KccOpenDecision(
                KccOpenDecisionKey.CollectionEventSubset,
                "5323~5328 사용 범위",
                "Unit In/Out, Machine In/Out, Machine Start/End 가운데 실제 장비가 보고할 CEID 목록을 서면으로 확정한다."),
            new KccOpenDecision(
                KccOpenDecisionKey.EntryExitEventMapping,
                "입구·출구 이벤트 연결",
                "Reflow의 실제 신호 또는 내부 이벤트 각각을 어떤 CEID에 연결할지와 중복 보고 여부를 확정한다."),
            new KccOpenDecision(
                KccOpenDecisionKey.JobDataMessage,
                "S3F103 Job Data",
                "S3F103의 사용 여부, 송수신 방향, 호출 시점, W-bit/응답 규칙 및 필수 데이터 필드를 확정한다."),
            new KccOpenDecision(
                KccOpenDecisionKey.BarcodeJobIdentity,
                "Barcode와 JOBID/RJOBID",
                "Barcode 문자열의 원본, 검증 규칙, JOBID/RJOBID 할당 방식, 재스캔 및 실패 처리를 확정한다."),
            new KccOpenDecision(
                KccOpenDecisionKey.RecipeAndFixedReports,
                "Recipe 제어와 고정 Report",
                "PP_SELECT 사용 여부, 파라미터 다운로드·검증 범위, RPTID 100/117/307/500의 최종 subset 및 VID 구성을 확정한다.")
        };

        /// <summary>
        /// 실행 코드 연결을 막고 있는 다섯 가지 합의 항목을 읽기 전용 복사본으로 반환한다.
        /// 항목 수와 의미는 최신 사양 검토 및 기존 옵션 구조 분석 결과를 함께 반영한다.
        /// </summary>
        public static IList<KccOpenDecision> GetOpenDecisions()
        {
            return Array.AsReadOnly((KccOpenDecision[])OpenDecisions.Clone());
        }
    }
}
