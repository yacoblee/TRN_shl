using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SamsungCheonanAVP
{
    public class EcData
    {
        public string RECIPE_FILE_SAVED_FOLDER;
        
        public string O2_MODE;

        public string BLOWER_FAN_SPEED_UNIT;
        
        public string BLOWER_FAN_SPEED_SET_1;
        public string BLOWER_FAN_SPEED_SET_2;
        public string BLOWER_FAN_SPEED_SET_3;
        public string BLOWER_FAN_SPEED_SET_4;
        public string BLOWER_FAN_SPEED_SET_5;

        public string ENTRY_HEATER_TEMP_SET;

        public string TOP_HEATER_TEMP_UCL_1;
        public string TOP_HEATER_TEMP_UCL_2;
        public string TOP_HEATER_TEMP_UCL_3;
        public string TOP_HEATER_TEMP_UCL_4;
        public string TOP_HEATER_TEMP_UCL_5;
        public string TOP_HEATER_TEMP_UCL_6;
        public string TOP_HEATER_TEMP_UCL_7;
        public string TOP_HEATER_TEMP_UCL_8;
        public string TOP_HEATER_TEMP_UCL_9;
        public string TOP_HEATER_TEMP_UCL_10;
        public string TOP_HEATER_TEMP_UCL_11;
        public string TOP_HEATER_TEMP_UCL_12;
        public string TOP_HEATER_TEMP_UCL_13;
        public string TOP_HEATER_TEMP_UCL_14;
        public string TOP_HEATER_TEMP_UCL_15;
        public string TOP_HEATER_TEMP_UCL_16;
        public string BOT_HEATER_TEMP_UCL_1;
        public string BOT_HEATER_TEMP_UCL_2;
        public string BOT_HEATER_TEMP_UCL_3;
        public string BOT_HEATER_TEMP_UCL_4;
        public string BOT_HEATER_TEMP_UCL_5;
        public string BOT_HEATER_TEMP_UCL_6;
        public string BOT_HEATER_TEMP_UCL_7;
        public string BOT_HEATER_TEMP_UCL_8;
        public string BOT_HEATER_TEMP_UCL_9;
        public string BOT_HEATER_TEMP_UCL_10;
        public string BOT_HEATER_TEMP_UCL_11;
        public string BOT_HEATER_TEMP_UCL_12;
        public string BOT_HEATER_TEMP_UCL_13;
        public string BOT_HEATER_TEMP_UCL_14;
        public string BOT_HEATER_TEMP_UCL_15;
        public string BOT_HEATER_TEMP_UCL_16;
        public string ENTRY_HEATER_TEMP_UCL;
        public string COOL_HEATER_TEMP_UCL_1;
        public string COOL_HEATER_TEMP_UCL_2;
        public string COOL_HEATER_TEMP_UCL_3;
        public string COOL_HEATER_TEMP_UCL_4;
        public string COOL_HEATER_TEMP_UCL_5;

        public string TOP_HEATER_TEMP_LCL_1;
        public string TOP_HEATER_TEMP_LCL_2;
        public string TOP_HEATER_TEMP_LCL_3;
        public string TOP_HEATER_TEMP_LCL_4;
        public string TOP_HEATER_TEMP_LCL_5;
        public string TOP_HEATER_TEMP_LCL_6;
        public string TOP_HEATER_TEMP_LCL_7;
        public string TOP_HEATER_TEMP_LCL_8;
        public string TOP_HEATER_TEMP_LCL_9;
        public string TOP_HEATER_TEMP_LCL_10;
        public string TOP_HEATER_TEMP_LCL_11;
        public string TOP_HEATER_TEMP_LCL_12;
        public string TOP_HEATER_TEMP_LCL_13;
        public string TOP_HEATER_TEMP_LCL_14;
        public string TOP_HEATER_TEMP_LCL_15;
        public string TOP_HEATER_TEMP_LCL_16;
        public string BOT_HEATER_TEMP_LCL_1;
        public string BOT_HEATER_TEMP_LCL_2;
        public string BOT_HEATER_TEMP_LCL_3;
        public string BOT_HEATER_TEMP_LCL_4;
        public string BOT_HEATER_TEMP_LCL_5;
        public string BOT_HEATER_TEMP_LCL_6;
        public string BOT_HEATER_TEMP_LCL_7;
        public string BOT_HEATER_TEMP_LCL_8;
        public string BOT_HEATER_TEMP_LCL_9;
        public string BOT_HEATER_TEMP_LCL_10;
        public string BOT_HEATER_TEMP_LCL_11;
        public string BOT_HEATER_TEMP_LCL_12;
        public string BOT_HEATER_TEMP_LCL_13;
        public string BOT_HEATER_TEMP_LCL_14;
        public string BOT_HEATER_TEMP_LCL_15;
        public string BOT_HEATER_TEMP_LCL_16;
        public string ENTRY_HEATER_TEMP_LCL;
        public string COOL_HEATER_TEMP_LCL_1;
        public string COOL_HEATER_TEMP_LCL_2;
        public string COOL_HEATER_TEMP_LCL_3;
        public string COOL_HEATER_TEMP_LCL_4;
        public string COOL_HEATER_TEMP_LCL_5;

        public EcData(IRF rfData)
        {
            BLOWER_FAN_SPEED_UNIT = rfData.Pv.BmsUnit;
            RECIPE_FILE_SAVED_FOLDER = Path.GetDirectoryName(rfData.Pv.JobFileName);
            O2_MODE = $"{rfData.Pv.AirMode}";
            SetSvInverters(rfData.Pv.BmsSv);
            ENTRY_HEATER_TEMP_SET = $"{rfData.Pv.TmpSv[rfData.Pref2.IndexEntryZone]}";
            SetSvTempLcl(rfData.Pv.TempErrorLowers, rfData.Pref2.CountHeatZone, rfData.Pref2.CountEntryZone, rfData.Pref2.CountCoolZone, rfData.Pref2.CountExitZone);
            SetSvTempUcl(rfData.Pv.TempErrorUppers, rfData.Pref2.CountHeatZone, rfData.Pref2.CountEntryZone, rfData.Pref2.CountCoolZone, rfData.Pref2.CountExitZone);
        }

        public void SetSvTempUcl(float[] UpperTmpErrs, int heatCount, int entryCount, int coolCount, int exitCount)
        {
            if (UpperTmpErrs == null)
                return;

            var entryZoneIndex = heatCount;
            var coolZoneIndex = entryZoneIndex + entryCount;
            var exitZoneIndex = coolZoneIndex + coolCount;

            #region UCL
            for (int i = 0; i < 32; i++) {
                if (i < heatCount) {
                    switch (i) {
                        case 00: TOP_HEATER_TEMP_UCL_1 = $"{UpperTmpErrs[i]}"; break;
                        case 02: TOP_HEATER_TEMP_UCL_2 = $"{UpperTmpErrs[i]}"; break;
                        case 04: TOP_HEATER_TEMP_UCL_3 = $"{UpperTmpErrs[i]}"; break;
                        case 06: TOP_HEATER_TEMP_UCL_4 = $"{UpperTmpErrs[i]}"; break;
                        case 08: TOP_HEATER_TEMP_UCL_5 = $"{UpperTmpErrs[i]}"; break;
                        case 10: TOP_HEATER_TEMP_UCL_6 = $"{UpperTmpErrs[i]}"; break;
                        case 12: TOP_HEATER_TEMP_UCL_7 = $"{UpperTmpErrs[i]}"; break;
                        case 14: TOP_HEATER_TEMP_UCL_8 = $"{UpperTmpErrs[i]}"; break;
                        case 16: TOP_HEATER_TEMP_UCL_9 = $"{UpperTmpErrs[i]}"; break;
                        case 18: TOP_HEATER_TEMP_UCL_10 = $"{UpperTmpErrs[i]}"; break;
                        case 20: TOP_HEATER_TEMP_UCL_11 = $"{UpperTmpErrs[i]}"; break;
                        case 22: TOP_HEATER_TEMP_UCL_12 = $"{UpperTmpErrs[i]}"; break;
                        case 24: TOP_HEATER_TEMP_UCL_13 = $"{UpperTmpErrs[i]}"; break;
                        case 26: TOP_HEATER_TEMP_UCL_14 = $"{UpperTmpErrs[i]}"; break;
                        case 28: TOP_HEATER_TEMP_UCL_15 = $"{UpperTmpErrs[i]}"; break;
                        case 30: TOP_HEATER_TEMP_UCL_16 = $"{UpperTmpErrs[i]}"; break;

                        case 01: BOT_HEATER_TEMP_UCL_1 = $"{UpperTmpErrs[i]}"; break;
                        case 03: BOT_HEATER_TEMP_UCL_2 = $"{UpperTmpErrs[i]}"; break;
                        case 05: BOT_HEATER_TEMP_UCL_3 = $"{UpperTmpErrs[i]}"; break;
                        case 07: BOT_HEATER_TEMP_UCL_4 = $"{UpperTmpErrs[i]}"; break;
                        case 09: BOT_HEATER_TEMP_UCL_5 = $"{UpperTmpErrs[i]}"; break;
                        case 11: BOT_HEATER_TEMP_UCL_6 = $"{UpperTmpErrs[i]}"; break;
                        case 13: BOT_HEATER_TEMP_UCL_7 = $"{UpperTmpErrs[i]}"; break;
                        case 15: BOT_HEATER_TEMP_UCL_8 = $"{UpperTmpErrs[i]}"; break;
                        case 17: BOT_HEATER_TEMP_UCL_9 = $"{UpperTmpErrs[i]}"; break;
                        case 19: BOT_HEATER_TEMP_UCL_10 = $"{UpperTmpErrs[i]}"; break;
                        case 21: BOT_HEATER_TEMP_UCL_11 = $"{UpperTmpErrs[i]}"; break;
                        case 23: BOT_HEATER_TEMP_UCL_12 = $"{UpperTmpErrs[i]}"; break;
                        case 25: BOT_HEATER_TEMP_UCL_13 = $"{UpperTmpErrs[i]}"; break;
                        case 27: BOT_HEATER_TEMP_UCL_14 = $"{UpperTmpErrs[i]}"; break;
                        case 29: BOT_HEATER_TEMP_UCL_16 = $"{UpperTmpErrs[i]}"; break;
                        case 31: BOT_HEATER_TEMP_UCL_15 = $"{UpperTmpErrs[i]}"; break;
                    }
                }
                else {
                    switch (i) {
                        case 00: TOP_HEATER_TEMP_UCL_1 = ""; break;
                        case 02: TOP_HEATER_TEMP_UCL_2 = ""; break;
                        case 04: TOP_HEATER_TEMP_UCL_3 = ""; break;
                        case 06: TOP_HEATER_TEMP_UCL_4 = ""; break;
                        case 08: TOP_HEATER_TEMP_UCL_5 = ""; break;
                        case 10: TOP_HEATER_TEMP_UCL_6 = ""; break;
                        case 12: TOP_HEATER_TEMP_UCL_7 = ""; break;
                        case 14: TOP_HEATER_TEMP_UCL_8 = ""; break;
                        case 16: TOP_HEATER_TEMP_UCL_9 = ""; break;
                        case 18: TOP_HEATER_TEMP_UCL_10 = ""; break;
                        case 20: TOP_HEATER_TEMP_UCL_11 = ""; break;
                        case 22: TOP_HEATER_TEMP_UCL_12 = ""; break;
                        case 24: TOP_HEATER_TEMP_UCL_13 = ""; break;
                        case 26: TOP_HEATER_TEMP_UCL_14 = ""; break;
                        case 28: TOP_HEATER_TEMP_UCL_15 = ""; break;
                        case 30: TOP_HEATER_TEMP_UCL_16 = ""; break;

                        case 01: BOT_HEATER_TEMP_UCL_1 = ""; break;
                        case 03: BOT_HEATER_TEMP_UCL_2 = ""; break;
                        case 05: BOT_HEATER_TEMP_UCL_3 = ""; break;
                        case 07: BOT_HEATER_TEMP_UCL_4 = ""; break;
                        case 09: BOT_HEATER_TEMP_UCL_5 = ""; break;
                        case 11: BOT_HEATER_TEMP_UCL_6 = ""; break;
                        case 13: BOT_HEATER_TEMP_UCL_7 = ""; break;
                        case 15: BOT_HEATER_TEMP_UCL_8 = ""; break;
                        case 17: BOT_HEATER_TEMP_UCL_9 = ""; break;
                        case 19: BOT_HEATER_TEMP_UCL_10 = ""; break;
                        case 21: BOT_HEATER_TEMP_UCL_11 = ""; break;
                        case 23: BOT_HEATER_TEMP_UCL_12 = ""; break;
                        case 25: BOT_HEATER_TEMP_UCL_13 = ""; break;
                        case 27: BOT_HEATER_TEMP_UCL_14 = ""; break;
                        case 29: BOT_HEATER_TEMP_UCL_16 = ""; break;
                        case 31: BOT_HEATER_TEMP_UCL_15 = ""; break;
                    }
                }

            }
            if (entryCount > 0) {
                ENTRY_HEATER_TEMP_UCL = $"{UpperTmpErrs[entryZoneIndex]}";
            }
            else {
                ENTRY_HEATER_TEMP_UCL = "";
            }
            for (int i = 0; i < 5; i++) {
                if (i < coolCount) {
                    switch (i) {
                        case 0: COOL_HEATER_TEMP_UCL_1 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                        case 1: COOL_HEATER_TEMP_UCL_2 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                        case 2: COOL_HEATER_TEMP_UCL_3 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                        case 3: COOL_HEATER_TEMP_UCL_4 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                        case 4: COOL_HEATER_TEMP_UCL_5 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                    }
                }
                else {
                    switch (i) {
                        case 0: COOL_HEATER_TEMP_UCL_1 = ""; break;
                        case 1: COOL_HEATER_TEMP_UCL_2 = ""; break;
                        case 2: COOL_HEATER_TEMP_UCL_3 = ""; break;
                        case 3: COOL_HEATER_TEMP_UCL_4 = ""; break;
                        case 4: COOL_HEATER_TEMP_UCL_5 = ""; break;
                    }
                }
            }
            //if (exitCount > 0) {
            //    EXIT_HEATER_TEMP_UCL = $"{UpperTmpErrs[exitZoneIndex]}";
            //}
            //else {
            //    EXIT_HEATER_TEMP_UCL = "";
            //}
            #endregion
        }

        public void SetSvTempLcl(float[] LowerTmpErrs, int heatCount, int entryCount, int coolCount, int exitCount)
        {
            if (LowerTmpErrs == null)
                return;

            var entryZoneIndex = heatCount;
            var coolZoneIndex = entryZoneIndex + entryCount;
            var exitZoneIndex = coolZoneIndex + coolCount;

            #region LCL
            for (int i = 0; i < 32; i++) {
                if (i < heatCount) {
                    switch (i) {
                        case 00: TOP_HEATER_TEMP_LCL_1 = $"{LowerTmpErrs[i]}"; break;
                        case 02: TOP_HEATER_TEMP_LCL_2 = $"{LowerTmpErrs[i]}"; break;
                        case 04: TOP_HEATER_TEMP_LCL_3 = $"{LowerTmpErrs[i]}"; break;
                        case 06: TOP_HEATER_TEMP_LCL_4 = $"{LowerTmpErrs[i]}"; break;
                        case 08: TOP_HEATER_TEMP_LCL_5 = $"{LowerTmpErrs[i]}"; break;
                        case 10: TOP_HEATER_TEMP_LCL_6 = $"{LowerTmpErrs[i]}"; break;
                        case 12: TOP_HEATER_TEMP_LCL_7 = $"{LowerTmpErrs[i]}"; break;
                        case 14: TOP_HEATER_TEMP_LCL_8 = $"{LowerTmpErrs[i]}"; break;
                        case 16: TOP_HEATER_TEMP_LCL_9 = $"{LowerTmpErrs[i]}"; break;
                        case 18: TOP_HEATER_TEMP_LCL_10 = $"{LowerTmpErrs[i]}"; break;
                        case 20: TOP_HEATER_TEMP_LCL_11 = $"{LowerTmpErrs[i]}"; break;
                        case 22: TOP_HEATER_TEMP_LCL_12 = $"{LowerTmpErrs[i]}"; break;
                        case 24: TOP_HEATER_TEMP_LCL_13 = $"{LowerTmpErrs[i]}"; break;
                        case 26: TOP_HEATER_TEMP_LCL_14 = $"{LowerTmpErrs[i]}"; break;
                        case 28: TOP_HEATER_TEMP_LCL_15 = $"{LowerTmpErrs[i]}"; break;
                        case 30: TOP_HEATER_TEMP_LCL_16 = $"{LowerTmpErrs[i]}"; break;

                        case 01: BOT_HEATER_TEMP_LCL_1 = $"{LowerTmpErrs[i]}"; break;
                        case 03: BOT_HEATER_TEMP_LCL_2 = $"{LowerTmpErrs[i]}"; break;
                        case 05: BOT_HEATER_TEMP_LCL_3 = $"{LowerTmpErrs[i]}"; break;
                        case 07: BOT_HEATER_TEMP_LCL_4 = $"{LowerTmpErrs[i]}"; break;
                        case 09: BOT_HEATER_TEMP_LCL_5 = $"{LowerTmpErrs[i]}"; break;
                        case 11: BOT_HEATER_TEMP_LCL_6 = $"{LowerTmpErrs[i]}"; break;
                        case 13: BOT_HEATER_TEMP_LCL_7 = $"{LowerTmpErrs[i]}"; break;
                        case 15: BOT_HEATER_TEMP_LCL_8 = $"{LowerTmpErrs[i]}"; break;
                        case 17: BOT_HEATER_TEMP_LCL_9 = $"{LowerTmpErrs[i]}"; break;
                        case 19: BOT_HEATER_TEMP_LCL_10 = $"{LowerTmpErrs[i]}"; break;
                        case 21: BOT_HEATER_TEMP_LCL_11 = $"{LowerTmpErrs[i]}"; break;
                        case 23: BOT_HEATER_TEMP_LCL_12 = $"{LowerTmpErrs[i]}"; break;
                        case 25: BOT_HEATER_TEMP_LCL_13 = $"{LowerTmpErrs[i]}"; break;
                        case 27: BOT_HEATER_TEMP_LCL_14 = $"{LowerTmpErrs[i]}"; break;
                        case 29: BOT_HEATER_TEMP_LCL_16 = $"{LowerTmpErrs[i]}"; break;
                        case 31: BOT_HEATER_TEMP_LCL_15 = $"{LowerTmpErrs[i]}"; break;
                    }
                }
                else {
                    switch (i) {
                        case 00: TOP_HEATER_TEMP_LCL_1 = ""; break;
                        case 02: TOP_HEATER_TEMP_LCL_2 = ""; break;
                        case 04: TOP_HEATER_TEMP_LCL_3 = ""; break;
                        case 06: TOP_HEATER_TEMP_LCL_4 = ""; break;
                        case 08: TOP_HEATER_TEMP_LCL_5 = ""; break;
                        case 10: TOP_HEATER_TEMP_LCL_6 = ""; break;
                        case 12: TOP_HEATER_TEMP_LCL_7 = ""; break;
                        case 14: TOP_HEATER_TEMP_LCL_8 = ""; break;
                        case 16: TOP_HEATER_TEMP_LCL_9 = ""; break;
                        case 18: TOP_HEATER_TEMP_LCL_10 = ""; break;
                        case 20: TOP_HEATER_TEMP_LCL_11 = ""; break;
                        case 22: TOP_HEATER_TEMP_LCL_12 = ""; break;
                        case 24: TOP_HEATER_TEMP_LCL_13 = ""; break;
                        case 26: TOP_HEATER_TEMP_LCL_14 = ""; break;
                        case 28: TOP_HEATER_TEMP_LCL_15 = ""; break;
                        case 30: TOP_HEATER_TEMP_LCL_16 = ""; break;

                        case 01: BOT_HEATER_TEMP_LCL_1 = ""; break;
                        case 03: BOT_HEATER_TEMP_LCL_2 = ""; break;
                        case 05: BOT_HEATER_TEMP_LCL_3 = ""; break;
                        case 07: BOT_HEATER_TEMP_LCL_4 = ""; break;
                        case 09: BOT_HEATER_TEMP_LCL_5 = ""; break;
                        case 11: BOT_HEATER_TEMP_LCL_6 = ""; break;
                        case 13: BOT_HEATER_TEMP_LCL_7 = ""; break;
                        case 15: BOT_HEATER_TEMP_LCL_8 = ""; break;
                        case 17: BOT_HEATER_TEMP_LCL_9 = ""; break;
                        case 19: BOT_HEATER_TEMP_LCL_10 = ""; break;
                        case 21: BOT_HEATER_TEMP_LCL_11 = ""; break;
                        case 23: BOT_HEATER_TEMP_LCL_12 = ""; break;
                        case 25: BOT_HEATER_TEMP_LCL_13 = ""; break;
                        case 27: BOT_HEATER_TEMP_LCL_14 = ""; break;
                        case 29: BOT_HEATER_TEMP_LCL_16 = ""; break;
                        case 31: BOT_HEATER_TEMP_LCL_15 = ""; break;
                    }
                }

            }
            if (entryCount > 0) {
                ENTRY_HEATER_TEMP_LCL = $"{LowerTmpErrs[entryZoneIndex]}";
            }
            else {
                ENTRY_HEATER_TEMP_LCL = "";
            }
            for (int i = 0; i < 5; i++) {
                if (i < coolCount) {
                    switch (i) {
                        case 0: COOL_HEATER_TEMP_LCL_1 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                        case 1: COOL_HEATER_TEMP_LCL_2 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                        case 2: COOL_HEATER_TEMP_LCL_3 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                        case 3: COOL_HEATER_TEMP_LCL_4 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                        case 4: COOL_HEATER_TEMP_LCL_5 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                    }
                }
                else {
                    switch (i) {
                        case 0: COOL_HEATER_TEMP_LCL_1 = ""; break;
                        case 1: COOL_HEATER_TEMP_LCL_2 = ""; break;
                        case 2: COOL_HEATER_TEMP_LCL_3 = ""; break;
                        case 3: COOL_HEATER_TEMP_LCL_4 = ""; break;
                        case 4: COOL_HEATER_TEMP_LCL_5 = ""; break;
                    }
                }
            }
            //if (exitCount > 0) {
            //    EXIT_HEATER_TEMP_LCL = $"{LowerTmpErrs[exitZoneIndex]}";
            //}
            //else {
            //    EXIT_HEATER_TEMP_LCL = "";
            //}
            #endregion
        }

        public void SetSvInverters(float[] ivtList)
        {
            for (int i = 0; i < 5; i++) {
                if (i < ivtList.Length) {
                    switch (i) {
                        case 0: BLOWER_FAN_SPEED_SET_1 = $"{ivtList[i]}"; break;
                        case 1: BLOWER_FAN_SPEED_SET_2 = $"{ivtList[i]}"; break;
                        case 2: BLOWER_FAN_SPEED_SET_3 = $"{ivtList[i]}"; break;
                        case 3: BLOWER_FAN_SPEED_SET_4 = $"{ivtList[i]}"; break;
                        case 4: BLOWER_FAN_SPEED_SET_5 = $"{ivtList[i]}"; break;
                    }
                }
                else {
                    switch (i) {
                        case 0: BLOWER_FAN_SPEED_SET_1 = ""; break;
                        case 1: BLOWER_FAN_SPEED_SET_2 = ""; break;
                        case 2: BLOWER_FAN_SPEED_SET_3 = ""; break;
                        case 3: BLOWER_FAN_SPEED_SET_4 = ""; break;
                        case 4: BLOWER_FAN_SPEED_SET_5 = ""; break;
                    }
                }
            }
        }

    }
}
