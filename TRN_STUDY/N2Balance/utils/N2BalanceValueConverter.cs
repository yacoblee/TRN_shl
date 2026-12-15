using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N2Balance.Utils
{
    /// <summary>
    /// N2 Balance 화면 표시값과 PLC Raw 값 변환 전용 클래스.
    /// 
    /// 이 클래스는 PLC 통신, Main, Form을 직접 알지 않는다.
    /// 오직 값 변환만 담당한다.
    /// </summary>
    public static class N2BalanceValueConverter
    {
        /// <summary>
        /// Flow Rate PLC Raw 값을 화면 표시값으로 변환한다.
        /// PLC 기준: L/min * 40
        /// 예: 400 → 10.0
        /// </summary>
        public static decimal FlowRawToDisplay(int raw)
        {
            return Math.Round(raw / 40.0m, 2);
        }

        /// <summary>
        /// 화면 Flow Rate 값을 PLC Raw 값으로 변환한다.
        /// PLC 기준: L/min * 40
        /// 예: 10.0 → 400
        /// </summary>
        public static int FlowDisplayToRaw(decimal displayValue)
        {
            return (int)Math.Round(displayValue * 40.0m);
        }

        /// <summary>
        /// N2 Pressure PLC Raw 값을 화면 표시값으로 변환한다.
        /// PLC 기준: value / 10.0
        /// 예: 123 → 12.3
        /// </summary>
        public static decimal PressureRawToDisplay(int raw)
        {
            return Math.Round(raw / 10.0m, 1);
        }

        /// <summary>
        /// 250.0 kPa는 PLC에서 2500으로 사용된다.
        /// </summary>
        /// <param name="displayValue">화면 표시 기준 압력값</param>
        /// <returns>PLC 비교용 압력값</returns>
        public static int PressureDisplayToRaw(decimal displayValue)
        {
            return (int)Math.Round(displayValue * 10.0m, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// 산소농도 값을 화면 표시용 문자열로 변환한다.
        /// 10000 미만: ppm
        /// 10000 이상: %
        /// 예: 8500 → "8500"
        /// 예: 15000 → "1.50"
        /// </summary>
        public static string O2ToDisplayText(decimal ppm)
        {
            if (ppm >= 10000m)
            {
                return Math.Round(ppm / 10000m, 2).ToString("0.00");
            }

            return Math.Round(ppm, 0).ToString("0");
        }

        /// <summary>
        /// 산소농도 단위 문자열을 반환한다.
        /// 10000 미만: ppm
        /// 10000 이상: %
        /// </summary>
        public static string O2ToDisplayUnit(decimal ppm)
        {
            return ppm >= 10000m ? "%" : "ppm";
        }
    }
}
