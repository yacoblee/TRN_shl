using System.Collections.Generic;
using System.Linq;
using TsmStandardSecsGem.Main;
using TsmReference;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// Maps the current MMI alarm list to the limited TsmStandardSecsGem equipment DOWN state.
    /// </summary>
    internal static class TsmStandardDownAlarmPolicy
    {
        internal static bool IsDefaultDownLevel(ALARM_LEVEL level)
        {
            return level == ALARM_LEVEL.LV3 || level == ALARM_LEVEL.LV4;
        }

        internal static bool IsDownAlarm(int alarmId, ALARM_LEVEL level, CFG settings)
        {
            var includeLevel1 = settings != null && settings.IncludeLevel1ForDown;
            var includeLevel2 = settings != null && settings.IncludeLevel2ForDown;
            var additionalIds = settings == null ? null : settings.AdditionalDownAlarmIds;

            return IsDownAlarm(alarmId, level, includeLevel1, includeLevel2, additionalIds);
        }

        internal static bool IsDownAlarm(
            int alarmId,
            ALARM_LEVEL level,
            bool includeLevel1,
            bool includeLevel2,
            IEnumerable<int> additionalIds)
        {
            if (IsDefaultDownLevel(level))
                return true;

            if (includeLevel1 && level == ALARM_LEVEL.LV1)
                return true;

            if (includeLevel2 && level == ALARM_LEVEL.LV2)
                return true;

            return additionalIds != null && additionalIds.Contains(alarmId);
        }

        internal static int[] NormalizeAdditionalAlarmIds(IEnumerable<int> alarmIds)
        {
            if (alarmIds == null)
                return new int[0];

            return alarmIds
                .Where(id => id >= 0)
                .Distinct()
                .OrderBy(id => id)
                .ToArray();
        }
    }
}
