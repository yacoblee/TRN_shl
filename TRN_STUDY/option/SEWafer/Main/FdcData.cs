using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace SEWafer
{
    public class FdcData
    {
        public string RECIPE_FILE_SAVED_FOLDER;
        public string RECIPE_FILE_NAME;
        public string CONVEYOR_SPEED_UNIT;
        public string CONVEYOR_SPEED_SET;
        public string CONVEYOR_SPEED_LCL;
        public string CONVEYOR_SPEED_UCL;
        public string CONVEYOR_WIDTH_SET;
        public string CONVEYOR_WIDTH_LCL;
        public string CONVEYOR_WIDTH_UCL;
        public string PCB_STOP_ERROR_DELAY_TIME;
        public string ONLY_COOL_FAN_1;
        public string SMEMA_DELAY_TIME;
        public string N2_BLOCK_TIME;
        public string O2_MODE;
        public string O2_UNIT;
        public string O2_DENSITY_SET;
        public string O2_DENSITY_LCL;
        public string O2_DENSITY_UCL;
        public string PSA_FLOWRATE_1;
        public string PSA_FLOWRATE_2;
        public string PSA_FLOWRATE_3;
        public string PSA_O2;
        public string PSA_SWING_TIME;
        public string BLOWER_FAN_SPEED_UNIT;
        public string BLOWER_FAN_SPEED_SET_1;
        public string BLOWER_FAN_SPEED_SET_2;
        public string BLOWER_FAN_SPEED_SET_3;
        public string BLOWER_FAN_SPEED_SET_4;
        public string BLOWER_FAN_SPEED_SET_5;
        public string BLOWER_FAN_SPEED_LCL_1;
        public string BLOWER_FAN_SPEED_LCL_2;
        public string BLOWER_FAN_SPEED_LCL_3;
        public string BLOWER_FAN_SPEED_LCL_4;
        public string BLOWER_FAN_SPEED_LCL_5;
        public string BLOWER_FAN_SPEED_UCL_1;
        public string BLOWER_FAN_SPEED_UCL_2;
        public string BLOWER_FAN_SPEED_UCL_3;
        public string BLOWER_FAN_SPEED_UCL_4;
        public string BLOWER_FAN_SPEED_UCL_5;

        public string TOP_HEATER_TEMP_SET_1;
        public string TOP_HEATER_TEMP_SET_2;
        public string TOP_HEATER_TEMP_SET_3;
        public string TOP_HEATER_TEMP_SET_4;
        public string TOP_HEATER_TEMP_SET_5;
        public string TOP_HEATER_TEMP_SET_6;
        public string TOP_HEATER_TEMP_SET_7;
        public string TOP_HEATER_TEMP_SET_8;
        public string TOP_HEATER_TEMP_SET_9;
        public string TOP_HEATER_TEMP_SET_10;
        public string TOP_HEATER_TEMP_SET_11;
        public string TOP_HEATER_TEMP_SET_12;
        public string TOP_HEATER_TEMP_SET_13;
        public string TOP_HEATER_TEMP_SET_14;
        public string TOP_HEATER_TEMP_SET_15;
        public string TOP_HEATER_TEMP_SET_16;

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

        public string BOT_HEATER_TEMP_SET_1;
        public string BOT_HEATER_TEMP_SET_2;
        public string BOT_HEATER_TEMP_SET_3;
        public string BOT_HEATER_TEMP_SET_4;
        public string BOT_HEATER_TEMP_SET_5;
        public string BOT_HEATER_TEMP_SET_6;
        public string BOT_HEATER_TEMP_SET_7;
        public string BOT_HEATER_TEMP_SET_8;
        public string BOT_HEATER_TEMP_SET_9;
        public string BOT_HEATER_TEMP_SET_10;
        public string BOT_HEATER_TEMP_SET_11;
        public string BOT_HEATER_TEMP_SET_12;
        public string BOT_HEATER_TEMP_SET_13;
        public string BOT_HEATER_TEMP_SET_14;
        public string BOT_HEATER_TEMP_SET_15;
        public string BOT_HEATER_TEMP_SET_16;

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

        public string ENTRY_HEATER_TEMP_SET;
        public string ENTRY_HEATER_TEMP_LCL;
        public string ENTRY_HEATER_TEMP_UCL;

        public string COOL_HEATER_TEMP_SET_1;
        public string COOL_HEATER_TEMP_SET_2;
        public string COOL_HEATER_TEMP_SET_3;
        public string COOL_HEATER_TEMP_SET_4;
        public string COOL_HEATER_TEMP_SET_5;

        public string COOL_HEATER_TEMP_LCL_1;
        public string COOL_HEATER_TEMP_LCL_2;
        public string COOL_HEATER_TEMP_LCL_3;
        public string COOL_HEATER_TEMP_LCL_4;
        public string COOL_HEATER_TEMP_LCL_5;

        public string COOL_HEATER_TEMP_UCL_1;
        public string COOL_HEATER_TEMP_UCL_2;
        public string COOL_HEATER_TEMP_UCL_3;
        public string COOL_HEATER_TEMP_UCL_4;
        public string COOL_HEATER_TEMP_UCL_5;

        public string EXIT_HEATER_TEMP_SET;
        public string EXIT_HEATER_TEMP_LCL;
        public string EXIT_HEATER_TEMP_UCL;

        //

        public string FILE_NAME;
        public string DATE_AND_TIME;

        public string TOP_TEMP_SENSOR_1;
        public string TOP_TEMP_SENSOR_2;
        public string TOP_TEMP_SENSOR_3;
        public string TOP_TEMP_SENSOR_4;
        public string TOP_TEMP_SENSOR_5;
        public string TOP_TEMP_SENSOR_6;
        public string TOP_TEMP_SENSOR_7;
        public string TOP_TEMP_SENSOR_8;
        public string TOP_TEMP_SENSOR_9;
        public string TOP_TEMP_SENSOR_10;
        public string TOP_TEMP_SENSOR_11;
        public string TOP_TEMP_SENSOR_12;
        public string TOP_TEMP_SENSOR_13;
        public string TOP_TEMP_SENSOR_14;
        public string TOP_TEMP_SENSOR_15;
        public string TOP_TEMP_SENSOR_16;

        public string BOT_TEMP_SENSOR_1;
        public string BOT_TEMP_SENSOR_2;
        public string BOT_TEMP_SENSOR_3;
        public string BOT_TEMP_SENSOR_4;
        public string BOT_TEMP_SENSOR_5;
        public string BOT_TEMP_SENSOR_6;
        public string BOT_TEMP_SENSOR_7;
        public string BOT_TEMP_SENSOR_8;
        public string BOT_TEMP_SENSOR_9;
        public string BOT_TEMP_SENSOR_10;
        public string BOT_TEMP_SENSOR_11;
        public string BOT_TEMP_SENSOR_12;
        public string BOT_TEMP_SENSOR_13;
        public string BOT_TEMP_SENSOR_14;
        public string BOT_TEMP_SENSOR_15;
        public string BOT_TEMP_SENSOR_16;

        public string ENTRY_TEMP_SENSOR;

        public string COOL_TEMP_SENSOR_1;
        public string COOL_TEMP_SENSOR_2;
        public string COOL_TEMP_SENSOR_3;
        public string COOL_TEMP_SENSOR_4;
        public string COOL_TEMP_SENSOR_5;

        public string EXIT_TEMP_SENSOR;

        public string BELT_SPEED;
        public string O2_PPM_ACTUAL;
        public string FAN_SPEED1;
        public string FAN_SPEED2;
        public string FAN_SPEED3;
        public string FAN_SPEED4;
        public string FAN_SPEED5;

        public string ZPPM1;
        public string ZPPM2;
        public string ZPPM3;
        public string ZPPM4;
        public string ZPPM5;
        public string ZPPM6;
        public string ZPPM7;
        public string ZPPM8;
        public string ZPPM9;
        public string ZPPM10;
        public string ZPPM11;
        public string ZPPM12;
        public string ZPPM13;
        public string ZPPM14;
        public string ZPPM15;
        public string ZPPM16;

        public string RTPM_FRONT_SENSOR1;
        public string RTPM_FRONT_SENSOR2;
        public string RTPM_FRONT_SENSOR3;
        public string RTPM_FRONT_SENSOR4;
        public string RTPM_FRONT_SENSOR5;
        public string RTPM_FRONT_SENSOR6;
        public string RTPM_FRONT_SENSOR7;
        public string RTPM_FRONT_SENSOR8;
        public string RTPM_FRONT_SENSOR9;
        public string RTPM_FRONT_SENSOR10;
        public string RTPM_FRONT_SENSOR11;
        public string RTPM_FRONT_SENSOR12;
        public string RTPM_FRONT_SENSOR13;
        public string RTPM_FRONT_SENSOR14;
        public string RTPM_FRONT_SENSOR15;
        public string RTPM_FRONT_SENSOR16;
        public string RTPM_FRONT_SENSOR17;
        public string RTPM_FRONT_SENSOR18;
        public string RTPM_FRONT_SENSOR19;
        public string RTPM_FRONT_SENSOR20;
        public string RTPM_FRONT_SENSOR21;
        public string RTPM_FRONT_SENSOR22;
        public string RTPM_FRONT_SENSOR23;
        public string RTPM_FRONT_SENSOR24;
        public string RTPM_FRONT_SENSOR25;
        public string RTPM_FRONT_SENSOR26;
        public string RTPM_FRONT_SENSOR27;
        public string RTPM_FRONT_SENSOR28;
        public string RTPM_FRONT_SENSOR29;
        public string RTPM_FRONT_SENSOR30;
        public string RTPM_FRONT_SENSOR31;
        public string RTPM_FRONT_SENSOR32;

        public string RTPM_REAR_SENSOR1;
        public string RTPM_REAR_SENSOR2;
        public string RTPM_REAR_SENSOR3;
        public string RTPM_REAR_SENSOR4;
        public string RTPM_REAR_SENSOR5;
        public string RTPM_REAR_SENSOR6;
        public string RTPM_REAR_SENSOR7;
        public string RTPM_REAR_SENSOR8;
        public string RTPM_REAR_SENSOR9;
        public string RTPM_REAR_SENSOR10;
        public string RTPM_REAR_SENSOR11;
        public string RTPM_REAR_SENSOR12;
        public string RTPM_REAR_SENSOR13;
        public string RTPM_REAR_SENSOR14;
        public string RTPM_REAR_SENSOR15;
        public string RTPM_REAR_SENSOR16;
        public string RTPM_REAR_SENSOR17;
        public string RTPM_REAR_SENSOR18;
        public string RTPM_REAR_SENSOR19;
        public string RTPM_REAR_SENSOR20;
        public string RTPM_REAR_SENSOR21;
        public string RTPM_REAR_SENSOR22;
        public string RTPM_REAR_SENSOR23;
        public string RTPM_REAR_SENSOR24;
        public string RTPM_REAR_SENSOR25;
        public string RTPM_REAR_SENSOR26;
        public string RTPM_REAR_SENSOR27;
        public string RTPM_REAR_SENSOR28;
        public string RTPM_REAR_SENSOR29;
        public string RTPM_REAR_SENSOR30;
        public string RTPM_REAR_SENSOR31;
        public string RTPM_REAR_SENSOR32;

        public string SOAK_RISING_SLOPE_LCL;
        public string SOAK_RISING_SLOPE_UCL;
        public string SOAK_TIME_LCL;
        public string SOAK_TIME_UCL;
        public string MAX_RISING_SLOPE_LCL;
        public string MAX_RISING_SLOPE_UCL;
        public string REFLOW_TIME_LCL;
        public string REFLOW_TIME_UCL;
        public string PEAK_TEMP_LCL;
        public string PEAK_TEMP_UCL;
        public string MAX_FALLING_SLOPE_LCL;
        public string MAX_FALLING_SLOPE_UCL;

        public string TC1_SOAK_RISING_SLOPE;
        public string TC1_SOAK_TIME;
        public string TC1_MAX_RISING_SLOPE;
        public string TC1_REFLOW_TIME;
        public string TC1_PEAK_TEMP;
        public string TC1_MAX_FALLING_SLOPE;

        public string TC2_SOAK_RISING_SLOPE;
        public string TC2_SOAK_TIME;
        public string TC2_MAX_RISING_SLOPE;
        public string TC2_REFLOW_TIME;
        public string TC2_PEAK_TEMP;
        public string TC2_MAX_FALLING_SLOPE;

        public string TC3_SOAK_RISING_SLOPE;
        public string TC3_SOAK_TIME;
        public string TC3_MAX_RISING_SLOPE;
        public string TC3_REFLOW_TIME;
        public string TC3_PEAK_TEMP;
        public string TC3_MAX_FALLING_SLOPE;

        public string TC4_SOAK_RISING_SLOPE;
        public string TC4_SOAK_TIME;
        public string TC4_MAX_RISING_SLOPE;
        public string TC4_REFLOW_TIME;
        public string TC4_PEAK_TEMP;
        public string TC4_MAX_FALLING_SLOPE;

        public string TC5_SOAK_RISING_SLOPE;
        public string TC5_SOAK_TIME;
        public string TC5_MAX_RISING_SLOPE;
        public string TC5_REFLOW_TIME;
        public string TC5_PEAK_TEMP;
        public string TC5_MAX_FALLING_SLOPE;

        public string TC6_SOAK_RISING_SLOPE;
        public string TC6_SOAK_TIME;
        public string TC6_MAX_RISING_SLOPE;
        public string TC6_REFLOW_TIME;
        public string TC6_PEAK_TEMP;
        public string TC6_MAX_FALLING_SLOPE;

        public string TC7_SOAK_RISING_SLOPE;
        public string TC7_SOAK_TIME;
        public string TC7_MAX_RISING_SLOPE;
        public string TC7_REFLOW_TIME;
        public string TC7_PEAK_TEMP;
        public string TC7_MAX_FALLING_SLOPE;

        public string TC8_SOAK_RISING_SLOPE;
        public string TC8_SOAK_TIME;
        public string TC8_MAX_RISING_SLOPE;
        public string TC8_REFLOW_TIME;
        public string TC8_PEAK_TEMP;
        public string TC8_MAX_FALLING_SLOPE;

        public string TC9_SOAK_RISING_SLOPE;
        public string TC9_SOAK_TIME;
        public string TC9_MAX_RISING_SLOPE;
        public string TC9_REFLOW_TIME;
        public string TC9_PEAK_TEMP;
        public string TC9_MAX_FALLING_SLOPE;

        public string TC10_SOAK_RISING_SLOPE;
        public string TC10_SOAK_TIME;
        public string TC10_MAX_RISING_SLOPE;
        public string TC10_REFLOW_TIME;
        public string TC10_PEAK_TEMP;
        public string TC10_MAX_FALLING_SLOPE;

        public string TC11_SOAK_RISING_SLOPE;
        public string TC11_SOAK_TIME;
        public string TC11_MAX_RISING_SLOPE;
        public string TC11_REFLOW_TIME;
        public string TC11_PEAK_TEMP;
        public string TC11_MAX_FALLING_SLOPE;

        public string TC12_SOAK_RISING_SLOPE;
        public string TC12_SOAK_TIME;
        public string TC12_MAX_RISING_SLOPE;
        public string TC12_REFLOW_TIME;
        public string TC12_PEAK_TEMP;
        public string TC12_MAX_FALLING_SLOPE;

        public string N2_PRESSURE;
        public string FRONT_FMS_FLUX_LIMITS_1;
        public string REAR_FMS_FLUX_LIMITS_1;

        public void SetSvTemp(float[] Heaters, int heatCount, int entryCount, int coolCount, int exitCount)
        {
            if (Heaters == null)
                return;

            var entryZoneIndex = heatCount;
            var coolZoneIndex = entryZoneIndex + entryCount;
            var exitZoneIndex = coolZoneIndex + coolCount;

            for (int i = 0; i < 32; i++)
            {
                if (i < heatCount)
                {
                    switch (i)
                    {
                        case 00: TOP_HEATER_TEMP_SET_1 = $"{Heaters[i]}"; break;
                        case 02: TOP_HEATER_TEMP_SET_2 = $"{Heaters[i]}"; break;
                        case 04: TOP_HEATER_TEMP_SET_3 = $"{Heaters[i]}"; break;
                        case 06: TOP_HEATER_TEMP_SET_4 = $"{Heaters[i]}"; break;
                        case 08: TOP_HEATER_TEMP_SET_5 = $"{Heaters[i]}"; break;
                        case 10: TOP_HEATER_TEMP_SET_6 = $"{Heaters[i]}"; break;
                        case 12: TOP_HEATER_TEMP_SET_7 = $"{Heaters[i]}"; break;
                        case 14: TOP_HEATER_TEMP_SET_8 = $"{Heaters[i]}"; break;
                        case 16: TOP_HEATER_TEMP_SET_9 = $"{Heaters[i]}"; break;
                        case 18: TOP_HEATER_TEMP_SET_10 = $"{Heaters[i]}"; break;
                        case 20: TOP_HEATER_TEMP_SET_11 = $"{Heaters[i]}"; break;
                        case 22: TOP_HEATER_TEMP_SET_12 = $"{Heaters[i]}"; break;
                        case 24: TOP_HEATER_TEMP_SET_13 = $"{Heaters[i]}"; break;
                        case 26: TOP_HEATER_TEMP_SET_14 = $"{Heaters[i]}"; break;
                        case 28: TOP_HEATER_TEMP_SET_15 = $"{Heaters[i]}"; break;
                        case 30: TOP_HEATER_TEMP_SET_16 = $"{Heaters[i]}"; break;

                        case 01: BOT_HEATER_TEMP_SET_1 = $"{Heaters[i]}"; break;
                        case 03: BOT_HEATER_TEMP_SET_2 = $"{Heaters[i]}"; break;
                        case 05: BOT_HEATER_TEMP_SET_3 = $"{Heaters[i]}"; break;
                        case 07: BOT_HEATER_TEMP_SET_4 = $"{Heaters[i]}"; break;
                        case 09: BOT_HEATER_TEMP_SET_5 = $"{Heaters[i]}"; break;
                        case 11: BOT_HEATER_TEMP_SET_6 = $"{Heaters[i]}"; break;
                        case 13: BOT_HEATER_TEMP_SET_7 = $"{Heaters[i]}"; break;
                        case 15: BOT_HEATER_TEMP_SET_8 = $"{Heaters[i]}"; break;
                        case 17: BOT_HEATER_TEMP_SET_9 = $"{Heaters[i]}"; break;
                        case 19: BOT_HEATER_TEMP_SET_10 = $"{Heaters[i]}"; break;
                        case 21: BOT_HEATER_TEMP_SET_11 = $"{Heaters[i]}"; break;
                        case 23: BOT_HEATER_TEMP_SET_12 = $"{Heaters[i]}"; break;
                        case 25: BOT_HEATER_TEMP_SET_13 = $"{Heaters[i]}"; break;
                        case 27: BOT_HEATER_TEMP_SET_14 = $"{Heaters[i]}"; break;
                        case 29: BOT_HEATER_TEMP_SET_16 = $"{Heaters[i]}"; break;
                        case 31: BOT_HEATER_TEMP_SET_15 = $"{Heaters[i]}"; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 00: TOP_HEATER_TEMP_SET_1 = ""; break;
                        case 02: TOP_HEATER_TEMP_SET_2 = ""; break;
                        case 04: TOP_HEATER_TEMP_SET_3 = ""; break;
                        case 06: TOP_HEATER_TEMP_SET_4 = ""; break;
                        case 08: TOP_HEATER_TEMP_SET_5 = ""; break;
                        case 10: TOP_HEATER_TEMP_SET_6 = ""; break;
                        case 12: TOP_HEATER_TEMP_SET_7 = ""; break;
                        case 14: TOP_HEATER_TEMP_SET_8 = ""; break;
                        case 16: TOP_HEATER_TEMP_SET_9 = ""; break;
                        case 18: TOP_HEATER_TEMP_SET_10 = ""; break;
                        case 20: TOP_HEATER_TEMP_SET_11 = ""; break;
                        case 22: TOP_HEATER_TEMP_SET_12 = ""; break;
                        case 24: TOP_HEATER_TEMP_SET_13 = ""; break;
                        case 26: TOP_HEATER_TEMP_SET_14 = ""; break;
                        case 28: TOP_HEATER_TEMP_SET_15 = ""; break;
                        case 30: TOP_HEATER_TEMP_SET_16 = ""; break;

                        case 01: BOT_HEATER_TEMP_SET_1 = ""; break;
                        case 03: BOT_HEATER_TEMP_SET_2 = ""; break;
                        case 05: BOT_HEATER_TEMP_SET_3 = ""; break;
                        case 07: BOT_HEATER_TEMP_SET_4 = ""; break;
                        case 09: BOT_HEATER_TEMP_SET_5 = ""; break;
                        case 11: BOT_HEATER_TEMP_SET_6 = ""; break;
                        case 13: BOT_HEATER_TEMP_SET_7 = ""; break;
                        case 15: BOT_HEATER_TEMP_SET_8 = ""; break;
                        case 17: BOT_HEATER_TEMP_SET_9 = ""; break;
                        case 19: BOT_HEATER_TEMP_SET_10 = ""; break;
                        case 21: BOT_HEATER_TEMP_SET_11 = ""; break;
                        case 23: BOT_HEATER_TEMP_SET_12 = ""; break;
                        case 25: BOT_HEATER_TEMP_SET_13 = ""; break;
                        case 27: BOT_HEATER_TEMP_SET_14 = ""; break;
                        case 29: BOT_HEATER_TEMP_SET_16 = ""; break;
                        case 31: BOT_HEATER_TEMP_SET_15 = ""; break;
                    }
                }

            }
            if (entryCount > 0)
            {
                ENTRY_HEATER_TEMP_SET = $"{Heaters[entryZoneIndex]}";
            }
            else
            {
                ENTRY_HEATER_TEMP_SET = "";
            }
            for (int i = 0; i < 5; i++)
            {
                if (i < coolCount)
                {
                    switch (i)
                    {
                        case 0: COOL_HEATER_TEMP_SET_1 = $"{Heaters[coolZoneIndex + i]}"; break;
                        case 1: COOL_HEATER_TEMP_SET_2 = $"{Heaters[coolZoneIndex + i]}"; break;
                        case 2: COOL_HEATER_TEMP_SET_3 = $"{Heaters[coolZoneIndex + i]}"; break;
                        case 3: COOL_HEATER_TEMP_SET_4 = $"{Heaters[coolZoneIndex + i]}"; break;
                        case 4: COOL_HEATER_TEMP_SET_5 = $"{Heaters[coolZoneIndex + i]}"; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 0: COOL_HEATER_TEMP_SET_1 = ""; break;
                        case 1: COOL_HEATER_TEMP_SET_2 = ""; break;
                        case 2: COOL_HEATER_TEMP_SET_3 = ""; break;
                        case 3: COOL_HEATER_TEMP_SET_4 = ""; break;
                        case 4: COOL_HEATER_TEMP_SET_5 = ""; break;
                    }
                }
            }
            if (exitCount > 0)
            {
                EXIT_HEATER_TEMP_SET = $"{Heaters[exitZoneIndex]}";
            }
            else
            {
                EXIT_HEATER_TEMP_SET = "";
            }

        }

        public void SetSvTempUcl(float[] UpperTmpErrs, int heatCount, int entryCount, int coolCount, int exitCount)
        {
            if (UpperTmpErrs == null)
                return;

            var entryZoneIndex = heatCount;
            var coolZoneIndex = entryZoneIndex + entryCount;
            var exitZoneIndex = coolZoneIndex + coolCount;

            #region UCL
            for (int i = 0; i < 32; i++)
            {
                if (i < heatCount)
                {
                    switch (i)
                    {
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
                else
                {
                    switch (i)
                    {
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
            if (entryCount > 0)
            {
                ENTRY_HEATER_TEMP_UCL = $"{UpperTmpErrs[entryZoneIndex]}";
            }
            else
            {
                ENTRY_HEATER_TEMP_UCL = "";
            }
            for (int i = 0; i < 5; i++)
            {
                if (i < coolCount)
                {
                    switch (i)
                    {
                        case 0: COOL_HEATER_TEMP_UCL_1 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                        case 1: COOL_HEATER_TEMP_UCL_2 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                        case 2: COOL_HEATER_TEMP_UCL_3 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                        case 3: COOL_HEATER_TEMP_UCL_4 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                        case 4: COOL_HEATER_TEMP_UCL_5 = $"{UpperTmpErrs[coolZoneIndex + i]}"; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 0: COOL_HEATER_TEMP_UCL_1 = ""; break;
                        case 1: COOL_HEATER_TEMP_UCL_2 = ""; break;
                        case 2: COOL_HEATER_TEMP_UCL_3 = ""; break;
                        case 3: COOL_HEATER_TEMP_UCL_4 = ""; break;
                        case 4: COOL_HEATER_TEMP_UCL_5 = ""; break;
                    }
                }
            }
            if (exitCount > 0)
            {
                EXIT_HEATER_TEMP_UCL = $"{UpperTmpErrs[exitZoneIndex]}";
            }
            else
            {
                EXIT_HEATER_TEMP_UCL = "";
            }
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
            for (int i = 0; i < 32; i++)
            {
                if (i < heatCount)
                {
                    switch (i)
                    {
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
                else
                {
                    switch (i)
                    {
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
            if (entryCount > 0)
            {
                ENTRY_HEATER_TEMP_LCL = $"{LowerTmpErrs[entryZoneIndex]}";
            }
            else
            {
                ENTRY_HEATER_TEMP_LCL = "";
            }
            for (int i = 0; i < 5; i++)
            {
                if (i < coolCount)
                {
                    switch (i)
                    {
                        case 0: COOL_HEATER_TEMP_LCL_1 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                        case 1: COOL_HEATER_TEMP_LCL_2 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                        case 2: COOL_HEATER_TEMP_LCL_3 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                        case 3: COOL_HEATER_TEMP_LCL_4 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                        case 4: COOL_HEATER_TEMP_LCL_5 = $"{LowerTmpErrs[coolZoneIndex + i]}"; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 0: COOL_HEATER_TEMP_LCL_1 = ""; break;
                        case 1: COOL_HEATER_TEMP_LCL_2 = ""; break;
                        case 2: COOL_HEATER_TEMP_LCL_3 = ""; break;
                        case 3: COOL_HEATER_TEMP_LCL_4 = ""; break;
                        case 4: COOL_HEATER_TEMP_LCL_5 = ""; break;
                    }
                }
            }
            if (exitCount > 0)
            {
                EXIT_HEATER_TEMP_LCL = $"{LowerTmpErrs[exitZoneIndex]}";
            }
            else
            {
                EXIT_HEATER_TEMP_LCL = "";
            }
            #endregion
        }

        public void SetSvInverters(float[] ivtList)
        {
            for (int i = 0; i < 5; i++)
            {
                if (i < ivtList.Length)
                {
                    switch (i)
                    {
                        case 0: BLOWER_FAN_SPEED_SET_1 = $"{ivtList[i]}"; break;
                        case 1: BLOWER_FAN_SPEED_SET_2 = $"{ivtList[i]}"; break;
                        case 2: BLOWER_FAN_SPEED_SET_3 = $"{ivtList[i]}"; break;
                        case 3: BLOWER_FAN_SPEED_SET_4 = $"{ivtList[i]}"; break;
                        case 4: BLOWER_FAN_SPEED_SET_5 = $"{ivtList[i]}"; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 0: BLOWER_FAN_SPEED_SET_1 = ""; break;
                        case 1: BLOWER_FAN_SPEED_SET_2 = ""; break;
                        case 2: BLOWER_FAN_SPEED_SET_3 = ""; break;
                        case 3: BLOWER_FAN_SPEED_SET_4 = ""; break;
                        case 4: BLOWER_FAN_SPEED_SET_5 = ""; break;
                    }
                }
            }
        }

        public void SetPvTemperatures(float[] tempList, int heatCount, int entryCount, int coolCount, int exitCount)
        {
            if (tempList == null)
                return;

            var entryZoneIndex = heatCount;
            var coolZoneIndex = entryZoneIndex + entryCount;
            var exitZoneIndex = coolZoneIndex + coolCount;

            for (int i = 0; i < 32; i++)
            {
                if (i < heatCount)
                {
                    switch (i)
                    {
                        case 00: TOP_TEMP_SENSOR_1 = $"{tempList[i]}"; break;
                        case 02: TOP_TEMP_SENSOR_2 = $"{tempList[i]}"; break;
                        case 04: TOP_TEMP_SENSOR_3 = $"{tempList[i]}"; break;
                        case 06: TOP_TEMP_SENSOR_4 = $"{tempList[i]}"; break;
                        case 08: TOP_TEMP_SENSOR_5 = $"{tempList[i]}"; break;
                        case 10: TOP_TEMP_SENSOR_6 = $"{tempList[i]}"; break;
                        case 12: TOP_TEMP_SENSOR_7 = $"{tempList[i]}"; break;
                        case 14: TOP_TEMP_SENSOR_8 = $"{tempList[i]}"; break;
                        case 16: TOP_TEMP_SENSOR_9 = $"{tempList[i]}"; break;
                        case 18: TOP_TEMP_SENSOR_10 = $"{tempList[i]}"; break;
                        case 20: TOP_TEMP_SENSOR_11 = $"{tempList[i]}"; break;
                        case 22: TOP_TEMP_SENSOR_12 = $"{tempList[i]}"; break;
                        case 24: TOP_TEMP_SENSOR_13 = $"{tempList[i]}"; break;
                        case 26: TOP_TEMP_SENSOR_14 = $"{tempList[i]}"; break;
                        case 28: TOP_TEMP_SENSOR_15 = $"{tempList[i]}"; break;
                        case 30: TOP_TEMP_SENSOR_16 = $"{tempList[i]}"; break;

                        case 01: BOT_TEMP_SENSOR_1 = $"{tempList[i]}"; break;
                        case 03: BOT_TEMP_SENSOR_2 = $"{tempList[i]}"; break;
                        case 05: BOT_TEMP_SENSOR_3 = $"{tempList[i]}"; break;
                        case 07: BOT_TEMP_SENSOR_4 = $"{tempList[i]}"; break;
                        case 09: BOT_TEMP_SENSOR_5 = $"{tempList[i]}"; break;
                        case 11: BOT_TEMP_SENSOR_6 = $"{tempList[i]}"; break;
                        case 13: BOT_TEMP_SENSOR_7 = $"{tempList[i]}"; break;
                        case 15: BOT_TEMP_SENSOR_8 = $"{tempList[i]}"; break;
                        case 17: BOT_TEMP_SENSOR_9 = $"{tempList[i]}"; break;
                        case 19: BOT_TEMP_SENSOR_10 = $"{tempList[i]}"; break;
                        case 21: BOT_TEMP_SENSOR_11 = $"{tempList[i]}"; break;
                        case 23: BOT_TEMP_SENSOR_12 = $"{tempList[i]}"; break;
                        case 25: BOT_TEMP_SENSOR_13 = $"{tempList[i]}"; break;
                        case 27: BOT_TEMP_SENSOR_14 = $"{tempList[i]}"; break;
                        case 29: BOT_TEMP_SENSOR_15 = $"{tempList[i]}"; break;
                        case 31: BOT_TEMP_SENSOR_16 = $"{tempList[i]}"; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 00: TOP_TEMP_SENSOR_1 = ""; break;
                        case 02: TOP_TEMP_SENSOR_2 = ""; break;
                        case 04: TOP_TEMP_SENSOR_3 = ""; break;
                        case 06: TOP_TEMP_SENSOR_4 = ""; break;
                        case 08: TOP_TEMP_SENSOR_5 = ""; break;
                        case 10: TOP_TEMP_SENSOR_6 = ""; break;
                        case 12: TOP_TEMP_SENSOR_7 = ""; break;
                        case 14: TOP_TEMP_SENSOR_8 = ""; break;
                        case 16: TOP_TEMP_SENSOR_9 = ""; break;
                        case 18: TOP_TEMP_SENSOR_10 = ""; break;
                        case 20: TOP_TEMP_SENSOR_11 = ""; break;
                        case 22: TOP_TEMP_SENSOR_12 = ""; break;
                        case 24: TOP_TEMP_SENSOR_13 = ""; break;
                        case 26: TOP_TEMP_SENSOR_14 = ""; break;
                        case 28: TOP_TEMP_SENSOR_15 = ""; break;
                        case 30: TOP_TEMP_SENSOR_16 = ""; break;

                        case 01: BOT_TEMP_SENSOR_1 = ""; break;
                        case 03: BOT_TEMP_SENSOR_2 = ""; break;
                        case 05: BOT_TEMP_SENSOR_3 = ""; break;
                        case 07: BOT_TEMP_SENSOR_4 = ""; break;
                        case 09: BOT_TEMP_SENSOR_5 = ""; break;
                        case 11: BOT_TEMP_SENSOR_6 = ""; break;
                        case 13: BOT_TEMP_SENSOR_7 = ""; break;
                        case 15: BOT_TEMP_SENSOR_8 = ""; break;
                        case 17: BOT_TEMP_SENSOR_9 = ""; break;
                        case 19: BOT_TEMP_SENSOR_10 = ""; break;
                        case 21: BOT_TEMP_SENSOR_11 = ""; break;
                        case 23: BOT_TEMP_SENSOR_12 = ""; break;
                        case 25: BOT_TEMP_SENSOR_13 = ""; break;
                        case 27: BOT_TEMP_SENSOR_14 = ""; break;
                        case 29: BOT_TEMP_SENSOR_15 = ""; break;
                        case 31: BOT_TEMP_SENSOR_16 = ""; break;
                    }
                }
            }
            if (entryCount > 0)
            {
                ENTRY_TEMP_SENSOR = $"{tempList[entryZoneIndex]}";
            }
            else
            {
                ENTRY_TEMP_SENSOR = "";
            }
            for (int i = 0; i < 5; i++)
            {
                if (i < coolCount)
                {
                    switch (i)
                    {
                        case 0: COOL_TEMP_SENSOR_1 = $"{tempList[coolZoneIndex + i]}"; break;
                        case 1: COOL_TEMP_SENSOR_2 = $"{tempList[coolZoneIndex + i]}"; break;
                        case 2: COOL_TEMP_SENSOR_3 = $"{tempList[coolZoneIndex + i]}"; break;
                        case 3: COOL_TEMP_SENSOR_4 = $"{tempList[coolZoneIndex + i]}"; break;
                        case 4: COOL_TEMP_SENSOR_5 = $"{tempList[coolZoneIndex + i]}"; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 0: COOL_TEMP_SENSOR_1 = ""; break;
                        case 1: COOL_TEMP_SENSOR_2 = ""; break;
                        case 2: COOL_TEMP_SENSOR_3 = ""; break;
                        case 3: COOL_TEMP_SENSOR_4 = ""; break;
                        case 4: COOL_TEMP_SENSOR_5 = ""; break;
                    }
                }
            }
            if (exitCount > 0)
            {
                EXIT_TEMP_SENSOR = $"{tempList[exitZoneIndex]}";
            }
            else
            {
                EXIT_TEMP_SENSOR = "";
            }
        }

        public void SetPvInverters(float[] ivtList)
        {
            for (int i = 0; i < 5; i++)
            {
                if (i < ivtList.Length)
                {
                    switch (i)
                    {
                        case 0: FAN_SPEED1 = $"{ivtList[i]}"; break;
                        case 1: FAN_SPEED2 = $"{ivtList[i]}"; break;
                        case 2: FAN_SPEED3 = $"{ivtList[i]}"; break;
                        case 3: FAN_SPEED4 = $"{ivtList[i]}"; break;
                        case 4: FAN_SPEED5 = $"{ivtList[i]}"; break;
                    }
                }
                else
                {
                    switch (i)
                    {
                        case 0: FAN_SPEED1 = ""; break;
                        case 1: FAN_SPEED2 = ""; break;
                        case 2: FAN_SPEED3 = ""; break;
                        case 3: FAN_SPEED4 = ""; break;
                        case 4: FAN_SPEED5 = ""; break;
                    }
                }
            }
        }

        public void SetRppmData(float[] rppm)
        {
            for (int i = 0; i < 16; i++)
            {
                switch (i)
                {
                    case 00: ZPPM1 = $"{rppm[i]}"; break;
                    case 01: ZPPM2 = $"{rppm[i]}"; break;
                    case 02: ZPPM3 = $"{rppm[i]}"; break;
                    case 03: ZPPM4 = $"{rppm[i]}"; break;
                    case 04: ZPPM5 = $"{rppm[i]}"; break;
                    case 05: ZPPM6 = $"{rppm[i]}"; break;
                    case 06: ZPPM7 = $"{rppm[i]}"; break;
                    case 07: ZPPM8 = $"{rppm[i]}"; break;
                    case 08: ZPPM9 = $"{rppm[i]}"; break;
                    case 09: ZPPM10 = $"{rppm[i]}"; break;
                    case 10: ZPPM11 = $"{rppm[i]}"; break;
                    case 11: ZPPM12 = $"{rppm[i]}"; break;
                    case 12: ZPPM13 = $"{rppm[i]}"; break;
                    case 13: ZPPM14 = $"{rppm[i]}"; break;
                    case 14: ZPPM15 = $"{rppm[i]}"; break;
                    case 15: ZPPM16 = $"{rppm[i]}"; break;
                }
            }
        }

        public void SetRtpmData(IRtpmData data)
        {
            for (int i = 0; i < data.RealSensor?.Length; i++)
            {
                var isFront = i % 2 == 0;
                var sensorIndex = i / 2;
                if (isFront)
                {
                    switch (sensorIndex)
                    {
                        case 00: RTPM_FRONT_SENSOR1 = data.RealSensor[i].ToString("0.00"); break;
                        case 01: RTPM_FRONT_SENSOR2 = data.RealSensor[i].ToString("0.00"); break;
                        case 02: RTPM_FRONT_SENSOR3 = data.RealSensor[i].ToString("0.00"); break;
                        case 03: RTPM_FRONT_SENSOR4 = data.RealSensor[i].ToString("0.00"); break;
                        case 04: RTPM_FRONT_SENSOR5 = data.RealSensor[i].ToString("0.00"); break;
                        case 05: RTPM_FRONT_SENSOR6 = data.RealSensor[i].ToString("0.00"); break;
                        case 06: RTPM_FRONT_SENSOR7 = data.RealSensor[i].ToString("0.00"); break;
                        case 07: RTPM_FRONT_SENSOR8 = data.RealSensor[i].ToString("0.00"); break;
                        case 08: RTPM_FRONT_SENSOR9 = data.RealSensor[i].ToString("0.00"); break;
                        case 09: RTPM_FRONT_SENSOR10 = data.RealSensor[i].ToString("0.00"); break;
                        case 10: RTPM_FRONT_SENSOR11 = data.RealSensor[i].ToString("0.00"); break;
                        case 11: RTPM_FRONT_SENSOR12 = data.RealSensor[i].ToString("0.00"); break;
                        case 12: RTPM_FRONT_SENSOR13 = data.RealSensor[i].ToString("0.00"); break;
                        case 13: RTPM_FRONT_SENSOR14 = data.RealSensor[i].ToString("0.00"); break;
                        case 14: RTPM_FRONT_SENSOR15 = data.RealSensor[i].ToString("0.00"); break;
                        case 15: RTPM_FRONT_SENSOR16 = data.RealSensor[i].ToString("0.00"); break;
                        case 16: RTPM_FRONT_SENSOR17 = data.RealSensor[i].ToString("0.00"); break;
                        case 17: RTPM_FRONT_SENSOR18 = data.RealSensor[i].ToString("0.00"); break;
                        case 18: RTPM_FRONT_SENSOR19 = data.RealSensor[i].ToString("0.00"); break;
                        case 19: RTPM_FRONT_SENSOR20 = data.RealSensor[i].ToString("0.00"); break;
                    }
                }
                else
                {
                    switch (sensorIndex)
                    {
                        case 00: RTPM_REAR_SENSOR1 = data.RealSensor[i].ToString("0.00"); break;
                        case 01: RTPM_REAR_SENSOR2 = data.RealSensor[i].ToString("0.00"); break;
                        case 02: RTPM_REAR_SENSOR3 = data.RealSensor[i].ToString("0.00"); break;
                        case 03: RTPM_REAR_SENSOR4 = data.RealSensor[i].ToString("0.00"); break;
                        case 04: RTPM_REAR_SENSOR5 = data.RealSensor[i].ToString("0.00"); break;
                        case 05: RTPM_REAR_SENSOR6 = data.RealSensor[i].ToString("0.00"); break;
                        case 06: RTPM_REAR_SENSOR7 = data.RealSensor[i].ToString("0.00"); break;
                        case 07: RTPM_REAR_SENSOR8 = data.RealSensor[i].ToString("0.00"); break;
                        case 08: RTPM_REAR_SENSOR9 = data.RealSensor[i].ToString("0.00"); break;
                        case 09: RTPM_REAR_SENSOR10 = data.RealSensor[i].ToString("0.00"); break;
                        case 10: RTPM_REAR_SENSOR11 = data.RealSensor[i].ToString("0.00"); break;
                        case 11: RTPM_REAR_SENSOR12 = data.RealSensor[i].ToString("0.00"); break;
                        case 12: RTPM_REAR_SENSOR13 = data.RealSensor[i].ToString("0.00"); break;
                        case 13: RTPM_REAR_SENSOR14 = data.RealSensor[i].ToString("0.00"); break;
                        case 14: RTPM_REAR_SENSOR15 = data.RealSensor[i].ToString("0.00"); break;
                        case 15: RTPM_REAR_SENSOR16 = data.RealSensor[i].ToString("0.00"); break;
                        case 16: RTPM_REAR_SENSOR17 = data.RealSensor[i].ToString("0.00"); break;
                        case 17: RTPM_REAR_SENSOR18 = data.RealSensor[i].ToString("0.00"); break;
                        case 18: RTPM_REAR_SENSOR19 = data.RealSensor[i].ToString("0.00"); break;
                        case 19: RTPM_REAR_SENSOR20 = data.RealSensor[i].ToString("0.00"); break;
                    }
                }
            }

            SOAK_RISING_SLOPE_LCL = data.SV_1stSoak_SLP[0].ToString("0.00");
            SOAK_RISING_SLOPE_UCL = data.SV_1stSoak_SLP[1].ToString("0.00");
            MAX_RISING_SLOPE_LCL = data.SV_2ndSoak_SLP[0].ToString("0.00");
            MAX_RISING_SLOPE_UCL = data.SV_2ndSoak_SLP[1].ToString("0.00");
            SOAK_TIME_LCL = data.SV_Reflow1_TIM[0].ToString("0.00");
            SOAK_TIME_UCL = data.SV_Reflow1_TIM[1].ToString("0.00");
            REFLOW_TIME_LCL = data.SV_Reflow2_TIM[0].ToString("0.00");
            REFLOW_TIME_UCL = data.SV_Reflow2_TIM[1].ToString("0.00");
            PEAK_TEMP_LCL = data.SV_PeakTmp_TMP[0].ToString("0.00");
            PEAK_TEMP_UCL = data.SV_PeakTmp_TMP[1].ToString("0.00");
            MAX_FALLING_SLOPE_LCL = data.SV_Cooling_SLP[0].ToString("0.00");
            MAX_FALLING_SLOPE_UCL = data.SV_Cooling_SLP[1].ToString("0.00");

            for (int i = 0; i < 12; i++)
            {
                switch (i)
                {
                    case 0:
                        {
                            TC1_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC1_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC1_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC1_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC1_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC1_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 1:
                        {
                            TC2_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC2_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC2_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC2_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC2_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC2_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 2:
                        {
                            TC3_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC3_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC3_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC3_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC3_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC3_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 3:
                        {
                            TC4_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC4_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC4_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC4_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC4_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC4_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 4:
                        {
                            TC5_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC5_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC5_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC5_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC5_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC5_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 5:
                        {
                            TC6_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC6_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC6_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC6_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC6_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC6_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 6:
                        {
                            TC7_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC7_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC7_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC7_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC7_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC7_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 7:
                        {
                            TC8_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC8_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC8_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC8_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC8_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC8_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 8:
                        {
                            TC9_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC9_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC9_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC9_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC9_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC9_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 9:
                        {
                            TC10_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC10_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC10_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC10_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC10_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC10_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 10:
                        {
                            TC11_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC11_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC11_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC11_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC11_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC11_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                    case 11:
                        {
                            TC12_SOAK_RISING_SLOPE = data.TC_1stSoak_SLP[i].ToString("0.00");
                            TC12_MAX_RISING_SLOPE = data.TC_2ndSoak_SLP[i].ToString("0.00");
                            TC12_MAX_FALLING_SLOPE = data.TC_Cooling_SLP[i].ToString("0.00");
                            TC12_SOAK_TIME = data.TC_Reflow1_TIM[i].ToString("0.00");
                            TC12_REFLOW_TIME = data.TC_Reflow2_TIM[i].ToString("0.00");
                            TC12_PEAK_TEMP = data.TC_PeakTmp_TMP[i].ToString("0.00");
                        }
                        break;
                }
            }
        }
    }
}
