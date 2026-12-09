using SEMThailand.MESSAGE;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace TSM_Reflow
{
    public class TempOffset
    {
        private static readonly object _locker = new object();
        private static readonly string _filepath = @"Settings\TempOffset.dat";

        private static TempOffset _tempOffset;

        public static TempOffset Get
        {
            get
            {
                if (_tempOffset == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _tempOffset, _filepath);
                        if (_tempOffset == null)
                        {
                            _tempOffset = new TempOffset();
                        }
                    }
                }
                return _tempOffset;
            }
        }

        public static void Set()
        {
            if (_tempOffset != null)
            {
                JSON.ToJsonFile(_tempOffset, _filepath);
            }
        }

        public decimal[] RatioHeatTops { get; set; } = new decimal[16] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
        public decimal[] RatioHeatBots { get; set; } = new decimal[16] { 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1 };
        public decimal[] RatioCools { get; set; } = new decimal[5] { 1, 1, 1, 1, 1 };
        public decimal RatioEntry { get; set; } = 1;
        public decimal RatioExit { get; set; } = 1;

        private decimal GetRatio(int index)
        {
            if (index < PREF2.Get.CountHeatZone)
            {
                if (index % 2 == 0)
                {
                    return RatioHeatTops[index / 2];
                }
                else
                {
                    return RatioHeatBots[index / 2];
                }
            }
            else if (index == PREF2.Get.IndexEntryZone)
            {
                return RatioEntry;
            }
            else if (PREF2.Get.IndexCoolZone <= index && index < PREF2.Get.IndexCoolZone + PREF2.Get.CountCoolZone)
            {
                return RatioCools[index - PREF2.Get.IndexCoolZone];
            }
            else if (index == PREF2.Get.IndexExitZone)
            {
                return RatioExit;
            }
            else
            {
                // 존 수량 범위를 벗어나면 '0'으로 처리한다.
                return 0;
            }
        }

        private decimal GetUcl(int index)
        {
            if (index < PREF2.Get.CountHeatZone)
            {
                var isTop = index % 2 == 0;
                if (isTop)
                {
                    return PREF.Get().SetTempUpperTopLimit[index / 2];
                }
                else
                {
                    return PREF.Get().SetTempUpperBottomLimit[index / 2];
                }
            }
            else if (PREF2.Get.IndexCoolZone <= index && index < PREF2.Get.IndexCoolZone + PREF2.Get.CountCoolZone)
            {
                return PREF.Get().CoolingSettingLimits[index - PREF2.Get.IndexCoolZone];
            }
            else if (index == PREF2.Get.IndexEntryZone)
            {
                return PREF.Get().EntrySettingLimits[0];
            }
            else if (index == PREF2.Get.IndexExitZone)
            {
                return PREF.Get().EntrySettingLimits[1];
            }
            else
            {
                // 존 수량 범위를 벗어나면 '0'으로 처리한다.
                return 350;
            }
        }

        public decimal ConvertValueDisplayToReal(int index, decimal value)
        {
            var converted = value * GetRatio(index);

            //if (converted > GetUcl(index))
            //    converted = GetUcl(index);

            return Math.Round(converted);
        }

        public decimal ConvertValueRealToDisplay(int index, decimal sv)
        {
            var converted = sv / GetRatio(index);

            return Math.Round(converted);
        }
    }
}
