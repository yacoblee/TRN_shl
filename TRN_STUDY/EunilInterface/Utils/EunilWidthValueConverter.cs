using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EunilInterface.Utils
{
    /// <summary>
    /// 은일 설비 폭정보 통신용 값 변환 클래스
    /// </summary>
    public static class EunilWidthValueConverter
    {
        /// <summary>
        /// mm 단위 폭값을 은일 통신용 4자리 문자열로 변환합니다.
        ///
        /// 예:
        /// 50.0 mm  -> 0500
        /// 125.4 mm -> 1254
        /// </summary>
        public static string ToProtocolValue(decimal widthMm)
        {
            if (widthMm < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(widthMm),
                    "폭값은 음수일 수 없습니다.");
            }

            decimal scaledValue = decimal.Round(
                widthMm * 10m,
                0,
                MidpointRounding.AwayFromZero);

            if (scaledValue > 9999m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(widthMm),
                    "폭값은 999.9mm를 초과할 수 없습니다.");
            }

            return decimal.ToInt32(scaledValue).ToString("D4");
        }
    }
}
