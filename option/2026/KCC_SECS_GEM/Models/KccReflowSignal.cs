using System;

namespace KccSecsGem.Models
{
    /// <summary>
    /// Reflow에서 관측할 수 있는 중립 신호의 종류를 구분한다.
    /// 값의 순서나 명칭은 KCC CEID와 일대일 대응하지 않으며, 향후 확정될 Mapping이 필요한 경우에만 하나 이상의 CEID로 변환한다.
    /// </summary>
    public enum KccReflowSignalKind
    {
        /// <summary>제품 또는 Panel이 장비 입구 측에서 관측되었음을 나타낸다.</summary>
        EntryObserved,

        /// <summary>제품 또는 Panel이 장비 출구 측에서 관측되었음을 나타낸다.</summary>
        ExitObserved,

        /// <summary>Barcode 값이 장비에서 관측되었음을 나타낸다.</summary>
        BarcodeObserved,

        /// <summary>현재 Recipe가 변경되었음을 나타낸다.</summary>
        RecipeChanged,

        /// <summary>Alarm 설정 또는 해제 상태가 변경되었음을 나타낸다.</summary>
        AlarmChanged,

        /// <summary>장비 운전 또는 제어 상태가 변경되었음을 나타낸다.</summary>
        EquipmentStateChanged
    }

    /// <summary>
    /// Reflow 내부 이벤트를 고객 프로토콜과 분리하여 전달하는 중립 신호이다.
    /// 이 형식은 CEID, RPTID, Alarm 코드 또는 장비 상태 코드를 포함하지 않으므로 사양 확정 전의 추정 연결이 실행 코드로 유입되지 않는다.
    /// </summary>
    public sealed class KccReflowSignal
    {
        /// <summary>
        /// 관측 종류, UTC 시각 및 선택적인 Panel Context로 중립 신호를 만든다.
        /// </summary>
        /// <param name="kind">Reflow에서 관측한 신호 종류이다.</param>
        /// <param name="observedAtUtc">신호를 관측한 UTC 시각이다.</param>
        /// <param name="panelContext">Panel과 관련된 신호이면 당시 Context이고, 장비 전역 신호이면 null일 수 있다.</param>
        public KccReflowSignal(
            KccReflowSignalKind kind,
            DateTime observedAtUtc,
            KccPanelContext panelContext)
        {
            if (observedAtUtc.Kind != DateTimeKind.Utc)
                throw new ArgumentException("Reflow signal timestamp must be UTC.", "observedAtUtc");

            Kind = kind;
            ObservedAtUtc = observedAtUtc;
            PanelContext = panelContext;
        }

        /// <summary>Reflow에서 관측한 중립 신호 종류를 가져온다.</summary>
        public KccReflowSignalKind Kind { get; private set; }

        /// <summary>신호를 관측한 UTC 시각을 가져온다.</summary>
        public DateTime ObservedAtUtc { get; private set; }

        /// <summary>신호와 함께 관측한 Panel Context를 가져오며 장비 전역 신호이면 null일 수 있다.</summary>
        public KccPanelContext PanelContext { get; private set; }
    }
}
