using System.Collections.Generic;

using TsmStandardSecsGem.Main;
using TsmReference;

namespace TsmStandardSecsGem
{
    public partial class GemProtocol
    {
        /// <summary>
        /// Host의 현재 레시피 목록 요청을 처리한다.
        /// </summary>
        protected override void OnReceiveS7F19_RequestRecipeList(int id, short wbit, int length)
        {
            Debugs.Get.TsmStandardSecsGem.Info();
            SendS7F20_RequestRecipeList(id);
        }

        /// <summary>
        /// 장비에 저장된 레시피 목록을 S7F20으로 응답한다.
        /// </summary>
        private void SendS7F20_RequestRecipeList(int id)
        {
            var recipeList = _rf.Pv.JobNamesNoExt;

            int rid = ReplyMsg(id);
            {
                AddLOpen(rid);
                {
                    for (int i = 0; i < recipeList?.Length; i++)
                    {
                        AddA(rid, recipeList[i]);
                    }
                }
                AddLClose(rid);
            }
            SendMsg(rid);

            Debugs.Get.TsmStandardSecsGem.Info(new { recipeList = recipeList?.ToJson() });
        }

        /// <summary>
        /// 레시피 파일에서 Host 보고용 주요 설정값을 기존 S7 본문 키 형식으로 추출한다.
        /// </summary>
        public Dictionary<string, string> GetRecipeBody(string filePath)
        {
            var body = new Dictionary<string, string>();
            var job = JOB.LoadJob(filePath);

            AddRecipeTemperatureSetpoints(body, job);
            AddRecipeBmsAndConveyorValues(body, job);
            AddRecipeAirAndTimingValues(body, job);
            AddRecipeTemperatureLimits(body, "Ucl", job.UpperTmpErrs);
            AddRecipeTemperatureLimits(body, "Lcl", job.LowerTmpErrs);

            return body;
        }

        /// <summary>
        /// 레시피의 온도 설정값을 Host 보고 키에 맞춰 추가한다.
        /// </summary>
        private void AddRecipeTemperatureSetpoints(Dictionary<string, string> body, JOB job)
        {
            for (int zone = 0; zone < TsmStandardSecsGemPolicy.RecipeBodyHeatZoneCount; zone++)
            {
                body.Add($"TopHeater{zone + 1:00}", ToIntegerText(job.Heaters[zone * 2]));
                body.Add($"BotHeater{zone + 1:00}", ToIntegerText(job.Heaters[zone * 2 + 1]));
            }

            body.Add("FrontHeater", ToIntegerText(job.Heaters[20]));

            for (int zone = 0; zone < TsmStandardSecsGemPolicy.RecipeBodyCoolZoneCount; zone++)
            {
                body.Add($"CoolHeater{zone + 1:00}", ToIntegerText(job.Heaters[21 + zone]));
            }
        }

        /// <summary>
        /// 레시피의 BMS와 컨베이어 설정값을 Host 보고 키에 맞춰 추가한다.
        /// </summary>
        private void AddRecipeBmsAndConveyorValues(Dictionary<string, string> body, JOB job)
        {
            for (int i = 0; i < TsmStandardSecsGemPolicy.RecipeBodyBmsCount; i++)
            {
                body.Add($"Bms{i + 1}", $"{(int)job.Inverters[i] * 0.01}");
            }

            body.Add("Cvs", ToIntegerText(job.CvSpeeds[0]));
            body.Add("Cvw1", ToIntegerText(job.CvWidths[0]));
            body.Add("Cvw2", ToIntegerText(job.CvWidths[1]));
        }

        /// <summary>
        /// 레시피의 분위기와 투입 관련 시간 설정값을 Host 보고 키에 맞춰 추가한다.
        /// </summary>
        private void AddRecipeAirAndTimingValues(Dictionary<string, string> body, JOB job)
        {
            body.Add("AirType", job.AirType == JOB.AMODE.N2 ? "N2" : "Air");
            body.Add("AirUnit", job.AirUnit == JOB.AUNIT.PPM ? "ppm" : "%");
            body.Add("AirValue", $"{(int)job.AirValue}");
        }

        /// <summary>
        /// 레시피의 온도 상하한값을 Host 보고 키에 맞춰 추가한다.
        /// </summary>
        private void AddRecipeTemperatureLimits(Dictionary<string, string> body, string suffix, int[] values)
        {
            for (int zone = 0; zone < TsmStandardSecsGemPolicy.RecipeBodyHeatZoneCount; zone++)
            {
                body.Add($"TopHeater{suffix}{zone + 1:00}", $"{values[zone * 2]}");
                body.Add($"BotHeater{suffix}{zone + 1:00}", $"{values[zone * 2 + 1]}");
            }

            body.Add($"FrontHeater{suffix}", $"{values[20]}");

            for (int zone = 0; zone < TsmStandardSecsGemPolicy.RecipeBodyCoolZoneCount; zone++)
            {
                body.Add($"CoolHeater{suffix}{zone + 1}", $"{values[21 + zone]}");
            }
        }

        /// <summary>
        /// 레시피의 실수 값을 기존 보고 형식에 맞춰 정수 문자열로 변환한다.
        /// </summary>
        private string ToIntegerText(float value)
        {
            return $"{(int)value}";
        }
    }
}
