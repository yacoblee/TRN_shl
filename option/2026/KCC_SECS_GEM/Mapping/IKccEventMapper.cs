using KccSecsGem.Models;

namespace KccSecsGem.Mapping
{
    /// <summary>
    /// Reflow의 중립 신호를 합의된 KCC Collection Event로 바꾸는 경계이다.
    /// 현재 프로젝트에는 구현체나 기본 표를 두지 않으며, 다섯 가지 미결 항목이 확정된 뒤 고객별 Mapping 구현을 추가해야 한다.
    /// </summary>
    public interface IKccEventMapper
    {
        /// <summary>
        /// 하나의 중립 신호를 0개, 1개 또는 여러 개의 KCC 이벤트로 변환한다.
        /// 결과가 미설정인지 명시적으로 억제된 것인지 구분하기 위해 null 대신 KccEventMappingResult를 반환해야 한다.
        /// </summary>
        /// <param name="signal">Reflow에서 관측한 중립 신호이다.</param>
        /// <returns>설정 여부, 변환된 이벤트 목록 및 판단 근거를 담은 결과이다.</returns>
        KccEventMappingResult Map(KccReflowSignal signal);
    }
}
