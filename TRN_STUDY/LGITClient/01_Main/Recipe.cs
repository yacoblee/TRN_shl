using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;
using TsmReference.Data;

namespace LgitClient
{
    public class Recipe
    {
        private static Dictionary<string, string> _values;

        private static JOB _job;

        public static Dictionary<string, string> Load(string filePath)
        {
            if (filePath.IsNullOrEmpty())
                return null;

            if (!System.IO.File.Exists(filePath))
                return null;

            JSON.FrJsonFile(out _job, filePath);

            if (_job != null)
            {
                _job.SetDirectoryName(System.IO.Path.GetDirectoryName(filePath));
                _job.SetFileName(System.IO.Path.GetFileName(filePath));
            }

            _values = ConvertJobToRecipe(_job);

            return _values;
        }

        public static void Save(string filePath, Dictionary<string, string> values)
        {
            _values = values;
            _job = ConvertRecipeToJob(_values);

            if (_job == null)
                return;

            if (filePath.IsNullOrEmpty())
                return;

            JSON.ToJsonFile(_job, filePath);
        }

        private static JOB ConvertRecipeToJob(Dictionary<string, string> values)
        {
            var job = new JOB();

            job.SetDirectoryName(values.TryGet("RECIPE_FILE_SAVED_FOLDER"));
            job.SetFileName(values.TryGet("RECIPE_FILE_NAME"));

            //Pv.Get.CvsUnit = values.Get("CONVEYOR_SPEED_UNIT");
            var cvss = new float[2];
            cvss[0] = values.TryGet("CONVEYOR_SPEED_SET").ToFloat() * 10f;
            job.CvSpeeds = cvss.ToList();

            var cvws = new float[2];
            cvws[0] = values.TryGet("CONVEYOR_WIDTH_SET").ToFloat();
            job.CvWidths = cvws.ToList();

            job.PcbStopCheckTime = values.TryGet("PCB_STOP_ERROR_DELAY_TIME").ToInt();
            job.SubFanUse = values.TryGet("ONLY_COOL_FAN_1").ToBool();
            job.SmemaInterval = values.TryGet("SMEMA_DELAY_TIME").ToInt();
            job.N2BlockingTime = values.TryGet("N2_BLOCK_TIME").ToInt();

            Enum.TryParse(values.TryGet("O2_MODE"), out JOB.AMODE type);
            job.AirType = type;
            Enum.TryParse(values.TryGet("O2_UNIT").ToUpper(), out JOB.AUNIT unit);
            job.AirUnit = unit;
            job.AirValue = (float)values.TryGet("O2_DENSITY_SET").ToFloat();

            job.Flowrate[0] = values.TryGet("PSA_FLOWRATE_1").ToFloat();
            job.Flowrate[1] = values.TryGet("PSA_FLOWRATE_2").ToFloat();
            job.Flowrate[2] = values.TryGet("PSA_FLOWRATE_3").ToFloat();
            job.Flowrate[3] = values.TryGet("PSA_O2").ToFloat();
            job.Flowrate[4] = values.TryGet("PSA_SWING_TIME").ToFloat();

            //Pv.Get.BmsUnit = values.TryGet("BLOWER_FAN_SPEED_UNIT");

            var ivts = new float[5];
            ivts[0] = values.TryGet("BLOWER_FAN_SPEED_SET_1").ToFloat();
            ivts[1] = values.TryGet("BLOWER_FAN_SPEED_SET_2").ToFloat();
            ivts[2] = values.TryGet("BLOWER_FAN_SPEED_SET_3").ToFloat();
            ivts[3] = values.TryGet("BLOWER_FAN_SPEED_SET_4").ToFloat();
            ivts[4] = values.TryGet("BLOWER_FAN_SPEED_SET_5").ToFloat();
            job.Inverters = ivts.ToList();

            var heats = new float[32];
            heats[00] = values.TryGet("HEATER_TEMP_SET_1").ToFloat();
            heats[01] = values.TryGet("HEATER_TEMP_SET_2").ToFloat();
            heats[02] = values.TryGet("HEATER_TEMP_SET_3").ToFloat();
            heats[03] = values.TryGet("HEATER_TEMP_SET_4").ToFloat();
            heats[04] = values.TryGet("HEATER_TEMP_SET_5").ToFloat();
            heats[05] = values.TryGet("HEATER_TEMP_SET_6").ToFloat();
            heats[06] = values.TryGet("HEATER_TEMP_SET_7").ToFloat();
            heats[07] = values.TryGet("HEATER_TEMP_SET_8").ToFloat();
            heats[08] = values.TryGet("HEATER_TEMP_SET_9").ToFloat();
            heats[09] = values.TryGet("HEATER_TEMP_SET_10").ToFloat();
            heats[10] = values.TryGet("HEATER_TEMP_SET_11").ToFloat();
            heats[11] = values.TryGet("HEATER_TEMP_SET_12").ToFloat();
            heats[12] = values.TryGet("HEATER_TEMP_SET_13").ToFloat();
            heats[13] = values.TryGet("HEATER_TEMP_SET_14").ToFloat();
            heats[14] = values.TryGet("HEATER_TEMP_SET_15").ToFloat();
            heats[15] = values.TryGet("HEATER_TEMP_SET_16").ToFloat();
            heats[16] = values.TryGet("HEATER_TEMP_SET_17").ToFloat();
            heats[17] = values.TryGet("HEATER_TEMP_SET_18").ToFloat();
            heats[18] = values.TryGet("HEATER_TEMP_SET_19").ToFloat();
            heats[19] = values.TryGet("HEATER_TEMP_SET_20").ToFloat();
            heats[20] = values.TryGet("HEATER_TEMP_SET_21").ToFloat();
            heats[21] = values.TryGet("HEATER_TEMP_SET_22").ToFloat();
            heats[22] = values.TryGet("HEATER_TEMP_SET_23").ToFloat();
            heats[23] = values.TryGet("HEATER_TEMP_SET_24").ToFloat();
            heats[24] = values.TryGet("HEATER_TEMP_SET_25").ToFloat();
            heats[25] = values.TryGet("HEATER_TEMP_SET_26").ToFloat();
            heats[26] = values.TryGet("HEATER_TEMP_SET_27").ToFloat();
            heats[27] = values.TryGet("HEATER_TEMP_SET_28").ToFloat();
            heats[28] = values.TryGet("HEATER_TEMP_SET_29").ToFloat();
            heats[29] = values.TryGet("HEATER_TEMP_SET_30").ToFloat();
            heats[30] = values.TryGet("HEATER_TEMP_SET_31").ToFloat();
            heats[31] = values.TryGet("HEATER_TEMP_SET_32").ToFloat();
            job.Heaters = heats.ToList();

            job.LowerTmpErrs[00] = values.TryGet("HEATER_TEMP_LCL_1").ToInt();
            job.LowerTmpErrs[01] = values.TryGet("HEATER_TEMP_LCL_2").ToInt();
            job.LowerTmpErrs[02] = values.TryGet("HEATER_TEMP_LCL_3").ToInt();
            job.LowerTmpErrs[03] = values.TryGet("HEATER_TEMP_LCL_4").ToInt();
            job.LowerTmpErrs[04] = values.TryGet("HEATER_TEMP_LCL_5").ToInt();
            job.LowerTmpErrs[05] = values.TryGet("HEATER_TEMP_LCL_6").ToInt();
            job.LowerTmpErrs[06] = values.TryGet("HEATER_TEMP_LCL_7").ToInt();
            job.LowerTmpErrs[07] = values.TryGet("HEATER_TEMP_LCL_8").ToInt();
            job.LowerTmpErrs[08] = values.TryGet("HEATER_TEMP_LCL_9").ToInt();
            job.LowerTmpErrs[09] = values.TryGet("HEATER_TEMP_LCL_10").ToInt();
            job.LowerTmpErrs[10] = values.TryGet("HEATER_TEMP_LCL_11").ToInt();
            job.LowerTmpErrs[11] = values.TryGet("HEATER_TEMP_LCL_12").ToInt();
            job.LowerTmpErrs[12] = values.TryGet("HEATER_TEMP_LCL_13").ToInt();
            job.LowerTmpErrs[13] = values.TryGet("HEATER_TEMP_LCL_14").ToInt();
            job.LowerTmpErrs[14] = values.TryGet("HEATER_TEMP_LCL_15").ToInt();
            job.LowerTmpErrs[15] = values.TryGet("HEATER_TEMP_LCL_16").ToInt();
            job.LowerTmpErrs[16] = values.TryGet("HEATER_TEMP_LCL_17").ToInt();
            job.LowerTmpErrs[17] = values.TryGet("HEATER_TEMP_LCL_18").ToInt();
            job.LowerTmpErrs[18] = values.TryGet("HEATER_TEMP_LCL_19").ToInt();
            job.LowerTmpErrs[19] = values.TryGet("HEATER_TEMP_LCL_20").ToInt();
            job.LowerTmpErrs[20] = values.TryGet("HEATER_TEMP_LCL_21").ToInt();
            job.LowerTmpErrs[21] = values.TryGet("HEATER_TEMP_LCL_22").ToInt();
            job.LowerTmpErrs[22] = values.TryGet("HEATER_TEMP_LCL_23").ToInt();
            job.LowerTmpErrs[23] = values.TryGet("HEATER_TEMP_LCL_24").ToInt();
            job.LowerTmpErrs[24] = values.TryGet("HEATER_TEMP_LCL_25").ToInt();
            job.LowerTmpErrs[25] = values.TryGet("HEATER_TEMP_LCL_26").ToInt();
            job.LowerTmpErrs[26] = values.TryGet("HEATER_TEMP_LCL_27").ToInt();
            job.LowerTmpErrs[27] = values.TryGet("HEATER_TEMP_LCL_28").ToInt();
            job.LowerTmpErrs[28] = values.TryGet("HEATER_TEMP_LCL_29").ToInt();
            job.LowerTmpErrs[29] = values.TryGet("HEATER_TEMP_LCL_30").ToInt();
            job.LowerTmpErrs[30] = values.TryGet("HEATER_TEMP_LCL_31").ToInt();
            job.LowerTmpErrs[31] = values.TryGet("HEATER_TEMP_LCL_32").ToInt();

            job.UpperTmpErrs[00] = values.TryGet("HEATER_TEMP_UCL_1").ToInt();
            job.UpperTmpErrs[01] = values.TryGet("HEATER_TEMP_UCL_2").ToInt();
            job.UpperTmpErrs[02] = values.TryGet("HEATER_TEMP_UCL_3").ToInt();
            job.UpperTmpErrs[03] = values.TryGet("HEATER_TEMP_UCL_4").ToInt();
            job.UpperTmpErrs[04] = values.TryGet("HEATER_TEMP_UCL_5").ToInt();
            job.UpperTmpErrs[05] = values.TryGet("HEATER_TEMP_UCL_6").ToInt();
            job.UpperTmpErrs[06] = values.TryGet("HEATER_TEMP_UCL_7").ToInt();
            job.UpperTmpErrs[07] = values.TryGet("HEATER_TEMP_UCL_8").ToInt();
            job.UpperTmpErrs[08] = values.TryGet("HEATER_TEMP_UCL_9").ToInt();
            job.UpperTmpErrs[09] = values.TryGet("HEATER_TEMP_UCL_10").ToInt();
            job.UpperTmpErrs[10] = values.TryGet("HEATER_TEMP_UCL_11").ToInt();
            job.UpperTmpErrs[11] = values.TryGet("HEATER_TEMP_UCL_12").ToInt();
            job.UpperTmpErrs[12] = values.TryGet("HEATER_TEMP_UCL_13").ToInt();
            job.UpperTmpErrs[13] = values.TryGet("HEATER_TEMP_UCL_14").ToInt();
            job.UpperTmpErrs[14] = values.TryGet("HEATER_TEMP_UCL_15").ToInt();
            job.UpperTmpErrs[15] = values.TryGet("HEATER_TEMP_UCL_16").ToInt();
            job.UpperTmpErrs[16] = values.TryGet("HEATER_TEMP_UCL_17").ToInt();
            job.UpperTmpErrs[17] = values.TryGet("HEATER_TEMP_UCL_18").ToInt();
            job.UpperTmpErrs[18] = values.TryGet("HEATER_TEMP_UCL_19").ToInt();
            job.UpperTmpErrs[19] = values.TryGet("HEATER_TEMP_UCL_20").ToInt();
            job.UpperTmpErrs[20] = values.TryGet("HEATER_TEMP_UCL_21").ToInt();
            job.UpperTmpErrs[21] = values.TryGet("HEATER_TEMP_UCL_22").ToInt();
            job.UpperTmpErrs[22] = values.TryGet("HEATER_TEMP_UCL_23").ToInt();
            job.UpperTmpErrs[23] = values.TryGet("HEATER_TEMP_UCL_24").ToInt();
            job.UpperTmpErrs[24] = values.TryGet("HEATER_TEMP_UCL_25").ToInt();
            job.UpperTmpErrs[25] = values.TryGet("HEATER_TEMP_UCL_26").ToInt();
            job.UpperTmpErrs[26] = values.TryGet("HEATER_TEMP_UCL_27").ToInt();
            job.UpperTmpErrs[27] = values.TryGet("HEATER_TEMP_UCL_28").ToInt();
            job.UpperTmpErrs[28] = values.TryGet("HEATER_TEMP_UCL_29").ToInt();
            job.UpperTmpErrs[29] = values.TryGet("HEATER_TEMP_UCL_30").ToInt();
            job.UpperTmpErrs[30] = values.TryGet("HEATER_TEMP_UCL_31").ToInt();
            job.UpperTmpErrs[31] = values.TryGet("HEATER_TEMP_UCL_32").ToInt();

            return job;
        }

        private static Dictionary<string, string> ConvertJobToRecipe(JOB job)
        {
            var values = new Dictionary<string, string>();

            values.TrySet("RECIPE_FILE_SAVED_FOLDER", job.DirectoryName);
            values.TrySet("RECIPE_FILE_NAME", job.FileName);

            values.TrySet("CONVEYOR_SPEED_UNIT", Pv.Get.CvsUnit);
            values.TrySet("CONVEYOR_SPEED_SET", (job.CvSpeeds.TryGet(0) * 0.1f).ToString());

            values.TrySet("CONVEYOR_WIDTH_SET", job.CvWidths.TryGet(0).ToString());

            values.TrySet("PCB_STOP_ERROR_DELAY_TIME", job.PcbStopCheckTime.ToString());
            values.TrySet("ONLY_COOL_FAN_1", job.SubFanUse ? "1" : "0");
            values.TrySet("SMEMA_DELAY_TIME", job.SmemaInterval.ToString());
            values.TrySet("N2_BLOCK_TIME", job.N2BlockingTime.ToString());

            values.TrySet("O2_MODE", job.AirType.ToString());
            values.TrySet("O2_UNIT", job.AirUnit.ToString());
            values.TrySet("O2_DENSITY_SET", job.AirValue.ToString());

            values.TrySet("PSA_FLOWRATE_1", job.Flowrate[0].ToString());
            values.TrySet("PSA_FLOWRATE_2", job.Flowrate[1].ToString());
            values.TrySet("PSA_FLOWRATE_3", job.Flowrate[2].ToString());
            values.TrySet("PSA_O2",         job.Flowrate[3].ToString());
            values.TrySet("PSA_SWING_TIME", job.Flowrate[4].ToString());

            values.TrySet("BLOWER_FAN_SPEED_UNIT", Pv.Get.BmsUnit);
            var ivts = new float[5];
            for (int i = 0; i < 5; i++)
            {
                if (i < job.Inverters.Count)
                {
                    ivts[i] = job.Inverters[i];
                }
                else
                {
                    ivts[i] = 0;
                }
            }
            values.TrySet("BLOWER_FAN_SPEED_SET_1", ivts[0].ToString());
            values.TrySet("BLOWER_FAN_SPEED_SET_2", ivts[1].ToString());
            values.TrySet("BLOWER_FAN_SPEED_SET_3", ivts[2].ToString());
            values.TrySet("BLOWER_FAN_SPEED_SET_4", ivts[3].ToString());
            values.TrySet("BLOWER_FAN_SPEED_SET_5", ivts[4].ToString());

            var tmps = new float[32];
            for (int i = 0; i < 32; i++)
            {
                if (i < job.Heaters.Count)
                {
                    tmps[i] = job.Heaters[i];
                }
                else
                {
                    tmps[i] = 0;
                }
            }
            values.TrySet("HEATER_TEMP_SET_1", tmps[00].ToString());
            values.TrySet("HEATER_TEMP_SET_2", tmps[01].ToString());
            values.TrySet("HEATER_TEMP_SET_3", tmps[02].ToString());
            values.TrySet("HEATER_TEMP_SET_4", tmps[03].ToString());
            values.TrySet("HEATER_TEMP_SET_5", tmps[04].ToString());
            values.TrySet("HEATER_TEMP_SET_6", tmps[05].ToString());
            values.TrySet("HEATER_TEMP_SET_7", tmps[06].ToString());
            values.TrySet("HEATER_TEMP_SET_8", tmps[07].ToString());
            values.TrySet("HEATER_TEMP_SET_9", tmps[08].ToString());
            values.TrySet("HEATER_TEMP_SET_10", tmps[09].ToString());
            values.TrySet("HEATER_TEMP_SET_11", tmps[10].ToString());
            values.TrySet("HEATER_TEMP_SET_12", tmps[11].ToString());
            values.TrySet("HEATER_TEMP_SET_13", tmps[12].ToString());
            values.TrySet("HEATER_TEMP_SET_14", tmps[13].ToString());
            values.TrySet("HEATER_TEMP_SET_15", tmps[14].ToString());
            values.TrySet("HEATER_TEMP_SET_16", tmps[15].ToString());
            values.TrySet("HEATER_TEMP_SET_17", tmps[16].ToString());
            values.TrySet("HEATER_TEMP_SET_18", tmps[17].ToString());
            values.TrySet("HEATER_TEMP_SET_19", tmps[18].ToString());
            values.TrySet("HEATER_TEMP_SET_20", tmps[19].ToString());
            values.TrySet("HEATER_TEMP_SET_21", tmps[20].ToString());
            values.TrySet("HEATER_TEMP_SET_22", tmps[21].ToString());
            values.TrySet("HEATER_TEMP_SET_23", tmps[22].ToString());
            values.TrySet("HEATER_TEMP_SET_24", tmps[23].ToString());
            values.TrySet("HEATER_TEMP_SET_25", tmps[24].ToString());
            values.TrySet("HEATER_TEMP_SET_26", tmps[25].ToString());
            values.TrySet("HEATER_TEMP_SET_27", tmps[26].ToString());
            values.TrySet("HEATER_TEMP_SET_28", tmps[27].ToString());
            values.TrySet("HEATER_TEMP_SET_29", tmps[28].ToString());
            values.TrySet("HEATER_TEMP_SET_30", tmps[29].ToString());
            values.TrySet("HEATER_TEMP_SET_31", tmps[30].ToString());
            values.TrySet("HEATER_TEMP_SET_32", tmps[31].ToString());

            values.TrySet("HEATER_TEMP_LCL_1", job.LowerTmpErrs[00].ToString());
            values.TrySet("HEATER_TEMP_LCL_2", job.LowerTmpErrs[01].ToString());
            values.TrySet("HEATER_TEMP_LCL_3", job.LowerTmpErrs[02].ToString());
            values.TrySet("HEATER_TEMP_LCL_4", job.LowerTmpErrs[03].ToString());
            values.TrySet("HEATER_TEMP_LCL_5", job.LowerTmpErrs[04].ToString());
            values.TrySet("HEATER_TEMP_LCL_6", job.LowerTmpErrs[05].ToString());
            values.TrySet("HEATER_TEMP_LCL_7", job.LowerTmpErrs[06].ToString());
            values.TrySet("HEATER_TEMP_LCL_8", job.LowerTmpErrs[07].ToString());
            values.TrySet("HEATER_TEMP_LCL_9", job.LowerTmpErrs[08].ToString());
            values.TrySet("HEATER_TEMP_LCL_10", job.LowerTmpErrs[09].ToString());
            values.TrySet("HEATER_TEMP_LCL_11", job.LowerTmpErrs[10].ToString());
            values.TrySet("HEATER_TEMP_LCL_12", job.LowerTmpErrs[11].ToString());
            values.TrySet("HEATER_TEMP_LCL_13", job.LowerTmpErrs[12].ToString());
            values.TrySet("HEATER_TEMP_LCL_14", job.LowerTmpErrs[13].ToString());
            values.TrySet("HEATER_TEMP_LCL_15", job.LowerTmpErrs[14].ToString());
            values.TrySet("HEATER_TEMP_LCL_16", job.LowerTmpErrs[15].ToString());
            values.TrySet("HEATER_TEMP_LCL_17", job.LowerTmpErrs[16].ToString());
            values.TrySet("HEATER_TEMP_LCL_18", job.LowerTmpErrs[17].ToString());
            values.TrySet("HEATER_TEMP_LCL_19", job.LowerTmpErrs[18].ToString());
            values.TrySet("HEATER_TEMP_LCL_20", job.LowerTmpErrs[19].ToString());
            values.TrySet("HEATER_TEMP_LCL_21", job.LowerTmpErrs[20].ToString());
            values.TrySet("HEATER_TEMP_LCL_22", job.LowerTmpErrs[21].ToString());
            values.TrySet("HEATER_TEMP_LCL_23", job.LowerTmpErrs[22].ToString());
            values.TrySet("HEATER_TEMP_LCL_24", job.LowerTmpErrs[23].ToString());
            values.TrySet("HEATER_TEMP_LCL_25", job.LowerTmpErrs[24].ToString());
            values.TrySet("HEATER_TEMP_LCL_26", job.LowerTmpErrs[25].ToString());
            values.TrySet("HEATER_TEMP_LCL_27", job.LowerTmpErrs[26].ToString());
            values.TrySet("HEATER_TEMP_LCL_28", job.LowerTmpErrs[27].ToString());
            values.TrySet("HEATER_TEMP_LCL_29", job.LowerTmpErrs[28].ToString());
            values.TrySet("HEATER_TEMP_LCL_30", job.LowerTmpErrs[29].ToString());
            values.TrySet("HEATER_TEMP_LCL_31", job.LowerTmpErrs[30].ToString());
            values.TrySet("HEATER_TEMP_LCL_32", job.LowerTmpErrs[31].ToString());

            values.TrySet("HEATER_TEMP_UCL_1", job.UpperTmpErrs[00].ToString());
            values.TrySet("HEATER_TEMP_UCL_2", job.UpperTmpErrs[01].ToString());
            values.TrySet("HEATER_TEMP_UCL_3", job.UpperTmpErrs[02].ToString());
            values.TrySet("HEATER_TEMP_UCL_4", job.UpperTmpErrs[03].ToString());
            values.TrySet("HEATER_TEMP_UCL_5", job.UpperTmpErrs[04].ToString());
            values.TrySet("HEATER_TEMP_UCL_6", job.UpperTmpErrs[05].ToString());
            values.TrySet("HEATER_TEMP_UCL_7", job.UpperTmpErrs[06].ToString());
            values.TrySet("HEATER_TEMP_UCL_8", job.UpperTmpErrs[07].ToString());
            values.TrySet("HEATER_TEMP_UCL_9", job.UpperTmpErrs[08].ToString());
            values.TrySet("HEATER_TEMP_UCL_10", job.UpperTmpErrs[09].ToString());
            values.TrySet("HEATER_TEMP_UCL_11", job.UpperTmpErrs[10].ToString());
            values.TrySet("HEATER_TEMP_UCL_12", job.UpperTmpErrs[11].ToString());
            values.TrySet("HEATER_TEMP_UCL_13", job.UpperTmpErrs[12].ToString());
            values.TrySet("HEATER_TEMP_UCL_14", job.UpperTmpErrs[13].ToString());
            values.TrySet("HEATER_TEMP_UCL_15", job.UpperTmpErrs[14].ToString());
            values.TrySet("HEATER_TEMP_UCL_16", job.UpperTmpErrs[15].ToString());
            values.TrySet("HEATER_TEMP_UCL_17", job.UpperTmpErrs[16].ToString());
            values.TrySet("HEATER_TEMP_UCL_18", job.UpperTmpErrs[17].ToString());
            values.TrySet("HEATER_TEMP_UCL_19", job.UpperTmpErrs[18].ToString());
            values.TrySet("HEATER_TEMP_UCL_20", job.UpperTmpErrs[19].ToString());
            values.TrySet("HEATER_TEMP_UCL_21", job.UpperTmpErrs[20].ToString());
            values.TrySet("HEATER_TEMP_UCL_22", job.UpperTmpErrs[21].ToString());
            values.TrySet("HEATER_TEMP_UCL_23", job.UpperTmpErrs[22].ToString());
            values.TrySet("HEATER_TEMP_UCL_24", job.UpperTmpErrs[23].ToString());
            values.TrySet("HEATER_TEMP_UCL_25", job.UpperTmpErrs[24].ToString());
            values.TrySet("HEATER_TEMP_UCL_26", job.UpperTmpErrs[25].ToString());
            values.TrySet("HEATER_TEMP_UCL_27", job.UpperTmpErrs[26].ToString());
            values.TrySet("HEATER_TEMP_UCL_28", job.UpperTmpErrs[27].ToString());
            values.TrySet("HEATER_TEMP_UCL_29", job.UpperTmpErrs[28].ToString());
            values.TrySet("HEATER_TEMP_UCL_30", job.UpperTmpErrs[29].ToString());
            values.TrySet("HEATER_TEMP_UCL_31", job.UpperTmpErrs[30].ToString());
            values.TrySet("HEATER_TEMP_UCL_32", job.UpperTmpErrs[31].ToString());

            return values;
        }
    }
}
