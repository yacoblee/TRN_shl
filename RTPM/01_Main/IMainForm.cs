using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RTPM
{
    /// <summary>
    /// RTPM MainForm이 프로파일 분석/표시 로직에 제공하는 기능 계약.
    /// 
    /// - MainForm을 직접 참조하지 않고도(결합 최소화),
    ///   계산/검증/표시 전환에 필요한 기능만 호출할 수 있도록 분리한 인터페이스다.
    /// - 듀얼(Front/Rear) 구성에서도 동일 계약으로 공통 로직을 재사용한다.
    /// </summary>
    public interface IMainForm
    {
        /// <summary>
        /// RTPM 계산/표시에 필요한 설정(CFG)을 제공한다.
        /// - 예: 프로파일러 모델, 속도/단위, 구간/옵션, 한계값 등
        /// - ComputeKickSlope 등 일부 계산은 Cfg 값을 직접 사용한다.
        /// </summary>
        CFG Cfg { get; }

        /// <summary>
        /// 컨베이어 이동 거리(mm)를 시간(sec)으로 변환한다.
        ///
        /// 단위 전제:
        /// - dist: mm
        /// - UiRecipePage.GetConveyorSpeed(): cm/min  (레시피/장비 설정의 컨베이어 속도)
        /// - 반환값: sec
        ///
        /// 변환 유도:
        /// - 1 cm = 10 mm
        /// - 1 min = 60 sec
        /// - speed(cm/min) = (10 * speed) mm/min = (10 * speed / 60) mm/sec = (speed / 6) mm/sec
        /// - time(sec) = distance(mm) / (speed/6)(mm/sec) = 6 * distance / speed
        ///
        /// 따라서:
        /// - time(sec) = 6 * distance(mm) / speed(cm/min)
        /// </summary>
        double ConvertDistanceToTime(double dist);

        /// <summary>
        /// 시간(sec)을 컨베이어 이동 거리(mm)로 변환한다.
        ///
        /// 단위 전제:
        /// - time: sec
        /// - UiRecipePage.GetConveyorSpeed(): cm/min
        /// - 반환값: mm
        ///
        /// 변환 유도:
        /// - speed(cm/min) -> mm/sec:
        ///   1 cm = 10 mm, 1 min = 60 sec
        ///   speed(cm/min) = (10 * speed) mm/min = (10 * speed / 60) mm/sec = (speed / 6) mm/sec
        ///
        /// 따라서:
        /// - dist(mm) = time(sec) * (speed/6)(mm/sec) = time * speed / 6
        /// </summary>
        double TimeToDist(double time);

        /// <summary>
        /// 온도 프로파일에서 상승 기울기(ΔT/Δt)의 최대값을 계산한다. (Div/블록 방식)
        /// - unit(초)을 샘플 개수로 환산한 뒤, 고정 블록 단위로 slope를 계산하여 최대값을 반환한다.
        /// - 반환 단위: (temperature unit)/sec
        ///
        /// 입력 전제:
        /// - temperatures: 시간 순서대로 정렬된 온도 샘플 리스트
        /// - Recipe.SetSamplingTime: 샘플 간격(초)
        /// - unit: "기울기 계산에 사용할 시간 구간(초)".
        ///         예) unit=10 이면 10초 구간 단위로 ΔT/Δt 를 계산해 그 중 최대를 반환한다.
        ///         
        /// 동작 방식:
        /// - unit(초)을 samplingTime 기준 샘플 개수로 환산하여 블록 단위로 ΔT/Δt를 계산한다.
        /// - 계산된 slope 중 최대값을 반환한다.
        /// </summary>
        double ComputeSlopeDiv(List<double> temperatures, int unit = 0);

        /// <summary>
        /// 온도 프로파일에서 냉각 기울기(ΔT/Δt)의 최소값(가장 음수)을 계산한다. (Div/블록 방식)
        /// 
        /// 반환 단위:
        /// - (temperature unit) / sec  (예: °C/sec)
        ///   냉각 구간에서는 보통 음수 값(온도 하강률)이 나온다.
        /// 
        /// 입력 전제:
        /// - temperatures: 시간 순서대로 정렬된 온도 샘플 리스트
        /// - Recipe.SetSamplingTime: 샘플 간격(초)
        /// - unit: "기울기 계산에 사용할 시간 구간(초)"
        ///         예) unit=10이면 약 10초 단위로 ΔT/Δt를 계산하고 그 중 가장 작은(가장 음수) slope를 반환한다.
        ///         
        /// 동작 방식:
        /// - unit(초)을 samplingTime 기준 샘플 개수로 환산하여 블록 단위로 ΔT/Δt를 계산한다.
        /// - 계산된 slope 중 최소값(가장 음수)을 반환한다.
        /// </summary>
        double ComputeSlopeDiv_Cool(List<double> temperatures, int unit = 0);

        /// <summary>
        /// 온도 프로파일에서 "상승 기울기(heating slope)"의 최대값을 계산한다. (DeltaT 방식)
        ///
        /// 반환 단위:
        /// - (temperature unit) / sec  (예: °C/sec)
        ///
        /// 입력 전제:
        /// - temperatures: 시간 순서대로 정렬된 온도 샘플 리스트
        /// - Recipe.SetSamplingTime: 샘플 간격(초)
        /// - unit: slope 계산에 사용할 기준 시간(초, intervalSec)
        ///         예) unit=10이면 "약 10초 구간"의 ΔT / 10sec 값을 최대값 기준으로 산출한다.
        ///         
        /// Div 방식(ComputeSlopeDiv)과의 주요 차이:
        /// - 이 함수는 블록 단위가 아니라 "슬라이딩 윈도우"로 모든 시작 인덱스를 평가한다.
        ///   -> i=0..(Count-minLength)까지 이동하며 최대 slope를 찾는다.
        /// - 분모로 divider(실제 윈도우 시간)가 아니라 intervalSec(unit)를 그대로 사용한다.
        ///   -> minLength = floor(intervalSec / samplingTimeSec)로 샘플 개수를 정하지만,
        /// - window 길이는 samplingTime 기반(minLength)으로 결정하고, 분모는 intervalSec(unit)를 사용한다.
        ///         
        /// 동작 방식:
        /// 1) unit > 0 인 경우:
        ///    - intervalSec = unit(초)
        ///    - minLength = floor(intervalSec / samplingTimeSec)
        ///    - 모든 i에 대해:
        ///      tempSlope = (temperatures[i + minLength - 1] - temperatures[i]) / intervalSec
        ///    - tempSlope 중 최대값(maxSlope)을 반환
        /// </summary>
        double ComputeSlopeDeltaT(List<double> temperatures, int unit = 0);

        /// <summary>
        /// 온도 프로파일에서 "냉각 기울기(cooling slope)"의 최소값(가장 음수)을 계산한다. (DeltaT/슬라이딩 방식)
        /// - unit(초)을 기준으로 슬라이딩 윈도우로 slope를 계산하여 최소값(가장 음수)을 반환한다.
        /// - 반환 단위: (temperature unit)/sec
        ///
        /// 입력 전제:
        /// - temperatures: 시간 순서대로 정렬된 온도 샘플 리스트
        /// - Recipe.SetSamplingTime: 샘플 간격(초)
        /// - unit: slope 계산에 사용할 기준 시간(초, intervalSec)
        ///         예) unit=10이면 "약 10초 구간"에서의 ΔT/10sec 값 중
        ///         가장 작은(가장 음수) slope를 반환한다.
        ///         
        /// Div 방식(ComputeSlopeDiv_Cool)과의 주요 차이:
        ///  - 이 함수는 "블록 단위"가 아니라 "슬라이딩 윈도우"로 모든 시작 인덱스를 평가한다.
        ///   -> i=0..(Count-minLength)까지 이동하며 최소 slope를 찾는다.
        ///  - 분모로 divider(실제 윈도우 시간)가 아니라 intervalSec(unit)를 그대로 사용한다.
        ///   -> minLength = floor(intervalSec / samplingTimeSec)로 샘플 개수를 정하지만,
        ///     실제 샘플 간격 기반 시간과 intervalSec가 정확히 일치하지 않을 수 있다(근사/정규화).
        ///     
        /// 동작 방식:
        /// 1) unit > 0 인 경우:
        ///    - intervalSec = unit(초)
        ///    - minLength = floor(intervalSec / samplingTimeSec)
        ///    - 모든 i에 대해:
        ///     tempSlope = (temperatures[i + minLength - 1] - temperatures[i]) / intervalSec
        ///   - tempSlope 중 최소값(minSlope = 가장 음수)을 반환
        /// </summary>
        double ComputeSlopeDeltaT_Cool(List<double> temperatures, int unit = 0);

        /// <summary>
        /// PWI(Process Window Index)로 사용되는 "중앙 기준 정규화 편차" 값을 계산한다.
        ///
        /// 정의:
        /// - lowerLimit ~ upperLimit의 중앙(midpoint)에서 value가 얼마나 벗어났는지를,
        ///   반구간(half-range)에 대해 백분율(%)로 환산한다.
        ///
        /// 수식:
        /// - mid  = (lowerLimit + upperLimit) / 2
        /// - half = (upperLimit - lowerLimit) / 2
        /// - PWI  = 100 * (value - mid) / half
        ///
        /// 해석:
        /// - value == mid         -> 0
        /// - value == upperLimit  -> +100
        /// - value == lowerLimit  -> -100
        /// - 스펙 범위를 벗어나면 |PWI| > 100 (벗어난 정도를 비율로 표현)
        /// </summary>
        double ComputePwi(double value, double lowerLimit, double upperLimit);

        /// <summary>
        /// value가 스펙 범위(lowerLimit ~ upperLimit) 안에 있는지 판정한다.
        ///
        /// 판정 규칙(경계 포함):
        /// - true  : lowerLimit <= value <= upperLimit  (Spec In)
        /// - false : 그 외 (Spec Out)
        /// </summary>
        bool IsSpecInOut(double value, double lowerLimit, double upperLimit);

        /// <summary>
        /// 섹션/검증 항목별 UI 표시용 타이틀(헤더/라벨) 문자열을 반환한다.
        /// - 실시간 모니터링 결과표/그래프 옵션 표시 등에서 항목명을 구성할 때 사용된다.
        /// - 항목 인덱스 순서는 Pv.SECTION_COUNT 및 섹션 활성화 체크(uiRecipeItemEnableds)와 동일한 기준을 따른다.
        /// </summary>
        string[,] GetSectionItemTitle();

        /// <summary>
        /// 지정한 섹션/검증 항목(sectionIndex)이 활성화(표시/분석 대상)인지 반환한다.
        ///
        /// 이 프로젝트에서는 "섹션/검증 항목 활성화 여부"가
        /// RecipeSettingView(레시피 설정 화면)에 있는 체크박스(uiRecipeItemEnableds)와 1:1로 연결되어 있다.
        ///
        /// 즉, 이 값은 단순 설정 조회가 아니라:
        /// - (1) 해당 항목의 분석/검증 계산을 수행할지 여부
        /// - (2) 실시간 모니터링 화면에서 해당 항목을 표시할지 여부(차트/표/컬럼/텍스트 등)
        /// 를 동시에 결정하는 UI 스위치로 동작한다.
        ///
        /// sectionIndex:
        /// - Pv.SECTION_COUNT 기준의 섹션/검증 항목 인덱스(0 ~ SECTION_COUNT-1)
        /// - 레시피 화면 체크박스(uiRecipeItemEnableds)와 동일한 순서를 사용한다.
        /// </summary>
        bool GetSectionAnalyzingEnabled(int sectionIndex);

        /// <summary>
        /// "Kick 구간"에서의 최대 상승 기울기(최대 상승률)를 계산한다.
        ///
        /// 반환 단위:
        /// - (temperature unit) / sec  (예: °C/sec)
        ///
        /// 입력:
        /// - temps: 시간 순서대로 정렬된 온도 샘플 리스트(프로파일)
        /// - kickSetupTime: 기울기 계산 기준 시간(초)
        ///
        /// 계산 개요:
        /// - kickSetupTime 동안의 ΔT / kickSetupTime 값을 슬라이딩 윈도우로 계산하여
        ///   그 중 최대값(가장 큰 상승률)을 반환한다.
        /// </summary>
        double ComputeKickSlope(List<double> temps, double kickSetupTime);

        /// <summary>
        /// "Zone 표시" 사용 여부 변경을 UI에 반영한다.
        ///
        /// - 이 메서드는 IMainForm 계약의 알림 함수로 사용되며,
        ///   외부(설정 페이지, 타이머, 다른 스레드 등)에서 Zone Display 변경 요청이 들어왔을 때
        ///   실제 UI(ProfileDataView)에 전달하는 역할을 한다.
        ///
        /// - 호출 스레드가 UI 스레드가 아닐 수 있어 Invoke를 통해 UI 스레드에서 처리한다.
        /// - 내부적으로 UiProfileDataView.SetZoneDisplay(useZoneDisplay)를 호출한다.
        ///
        /// Zone Display가 false가 되면:
        /// - Zone 관련 그래프 옵션(그리드 row 2~4)을 강제로 꺼서(체크 해제)
        ///   Zone 오버레이/격자/라벨이 차트에 남지 않도록 한다.
        /// </summary>
        void NotifyChanged_UseZoneDisplay(bool useZoneDisplay);

        /// <summary>
        /// 시뮬레이션 모드(useSimulation) 변경을 UI(ProfileDataView)에 반영한다.
        ///
        /// - 호출 스레드가 UI 스레드가 아닐 수 있어 Invoke를 통해 UI 스레드에서 처리한다.
        /// - 내부적으로 UiProfileDataView.SetSimulation(useSimulation)를 호출한다.
        ///
        /// 현재 구현 기준:
        /// - "시뮬레이션 모드"는 데이터 소스 전환까지는 여기서 직접 처리하지 않고,
        ///   시뮬레이션 관련 UI 버튼 노출/숨김 같은 화면 요소 제어로 사용된다.
        /// </summary>
        void NotifyChanged_UseSimulation(bool useSimulation);
    }
}
