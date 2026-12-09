using GEM2;

using System;
using System.CodeDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;


namespace SKH_ICN_2F_N70E103M
{
    public partial class GemProtocol
    {
        // S7F1-S7F2 : Send unformatted recipe info.
        // S7F3-S7F4 : Upload unformatted recipe. => unused.
        // S7F25-S7F26 : Download unformatted recipe. => unused.

        // Delete recipe.

        protected override void OnReceiveS7F17_DeleteRecipe(int id, short wbit, int length)
        {
            var ppids = new List<string>();

            int cnt = GetLOpen(id);
            {
                for (int i = 0; i < cnt; i++)
                {
                    ppids.Add(GetA(id));
                }
            }
            GetLClose(id);

            Debugs.Get.SKHICN2.Info(new { ppids = ppids.ToJson() });

            for (int i = 0; i < ppids?.Count; i++)
            {
                _rf.DeleteJob(ppids[i]);
            }

            SendS7F18_DeleteRecipe(id, ACKC7.Accepted);
        }

        private void SendS7F18_DeleteRecipe(int id, ACKC7 ack)
        {
            var rid = ReplyMsg(id);
            {
                AddB(rid, (byte)ack);
            }
            SendMsg(rid);

            Debugs.Get.SKHICN2.Info(new { ack });
        }

        // Request Recipe List.

        protected override void OnReceiveS7F19_RequestRecipeList(int id, short wbit, int length)
        {
            Debugs.Get.SKHICN2.Info();

            SendS7F20_RequestRecipeList(id);
        }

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

            Debugs.Get.SKHICN2.Info(new { recipeList = recipeList?.ToJson() });
        }

        // Download recipe.

        private void SendS7F25_DownloadRecipe(string ppid)
        {
            int sid = CreateMsg(7, 25);
            {
                AddA(sid, ppid);
            }
            SendMsg(sid);

            Debugs.Get.SKHICN2.Info(new { ppid });
        }

        protected override void OnReceiveS7F26_DownloadRecipe(int id, short wbit, int length)
        {
            var body = new Dictionary<string, string>();
            string ppid;
            string mdln;
            string softrev;
            
            GetLOpen(id);
            {
                ppid = GetA(id);
                mdln = GetA(id);
                softrev = GetA(id);
                int count = GetLOpen(id);
                {
                    for (int i = 0; i < count; i++)
                    {
                        var ccode = "";
                        var pparm = "";
                        GetLOpen(id);
                        {
                            ccode = GetA(id);
                            GetLOpen(id);
                            {
                                pparm = GetA(id);
                            }
                            GetLClose(id);
                        }
                        GetLClose(id);
                        body.Add(ccode, pparm);
                    }
                }
                GetLClose(id);
            }
            GetLClose(id);

            Debugs.Get.SKHICN2.Info(new { ppid, mdln, softrev, body = body.ToJson() });
        }

        // Upload recipe.

        protected override void OnReceiveS7F25_UploadRecipe(int id, short wbit, int length)
        {
            var ppid = GetA(id);

            Debugs.Get.SKHICN2.Info(new { ppid });

            SendS7F26_UploadRecipe(id, ppid);
        }

        private void SendS7F26_UploadRecipe(int id, string ppid)
        {
            var jobFilePath = _rf.Pref2.GetJobFilePath(ppid);
            if (!jobFilePath.FileExists())
            {
                var errMsg = "S7F26 File do not exist.";
                _rf.ShowMsgBox2(errMsg, TsmLangs.OK);
                Debugs.Get.SKHICN2.Info(new { errMsg });
                return;
            }

            var body = GetRecipeBody(jobFilePath);

            var rid = ReplyMsg(id);
            using (new AddList(Gem, rid))
            {
                AddA(rid, ppid);
                AddA(rid, CFG.Get.ModelName);
                AddA(rid, CFG.Get.SoftRev);
                using (new AddList(Gem, rid))
                {
                    for (int i = 0; i < body?.Count; i++)
                    {
                        var item = body.ElementAt(i);
                        using (new AddList(Gem, rid))
                        {
                            AddA(rid, item.Key); // CCODE
                            using (new AddList(Gem, rid))
                            {
                                AddA(rid, item.Value);
                            }
                        }
                    }
                }
            }

            SendMsg(rid);

            Debugs.Get.SKHICN2.Info(new { ppid, body = body.ToJson() });
        }

        public Dictionary<string, string> GetRecipeBody(string filePath)
        {
            var Body = new Dictionary<string, string>();
            var job = JOB.LoadJob(filePath);

            Body.Add("TopHeater01", $"{(int)job.Heaters[00]}");
            Body.Add("TopHeater02", $"{(int)job.Heaters[02]}");
            Body.Add("TopHeater03", $"{(int)job.Heaters[04]}");
            Body.Add("TopHeater04", $"{(int)job.Heaters[06]}");
            Body.Add("TopHeater05", $"{(int)job.Heaters[08]}");
            Body.Add("TopHeater06", $"{(int)job.Heaters[10]}");
            Body.Add("TopHeater07", $"{(int)job.Heaters[12]}");
            Body.Add("TopHeater08", $"{(int)job.Heaters[14]}");
            Body.Add("TopHeater09", $"{(int)job.Heaters[16]}");
            Body.Add("TopHeater10", $"{(int)job.Heaters[18]}");
            Body.Add("BotHeater01", $"{(int)job.Heaters[01]}");
            Body.Add("BotHeater02", $"{(int)job.Heaters[03]}");
            Body.Add("BotHeater03", $"{(int)job.Heaters[05]}");
            Body.Add("BotHeater04", $"{(int)job.Heaters[07]}");
            Body.Add("BotHeater05", $"{(int)job.Heaters[09]}");
            Body.Add("BotHeater06", $"{(int)job.Heaters[11]}");
            Body.Add("BotHeater07", $"{(int)job.Heaters[13]}");
            Body.Add("BotHeater08", $"{(int)job.Heaters[15]}");
            Body.Add("BotHeater09", $"{(int)job.Heaters[17]}");
            Body.Add("BotHeater10", $"{(int)job.Heaters[19]}");
            Body.Add("FrontHeater", $"{(int)job.Heaters[20]}");
            Body.Add("CoolHeater01", $"{(int)job.Heaters[21]}");
            Body.Add("CoolHeater02", $"{(int)job.Heaters[22]}");
            //Body.Add("CoolHeater03", $"{(int) job.Heaters[23]}");
            Body.Add("Bms1", $"{(int)job.Inverters[0] * 0.01}");
            Body.Add("Bms2", $"{(int)job.Inverters[1] * 0.01}");
            Body.Add("Bms3", $"{(int)job.Inverters[2] * 0.01}");
            Body.Add("Bms4", $"{(int)job.Inverters[3] * 0.01}");
            Body.Add("Bms5", $"{(int)job.Inverters[4] * 0.01}");
            Body.Add("Cvs", $"{(int)job.CvSpeeds[0]}");
            Body.Add("Cvw1", $"{(int)job.CvWidths[0]}");
            Body.Add("Cvw2", $"{(int)job.CvWidths[1]}");
            Body.Add("AirType", $"{(job.AirType == JOB.AMODE.N2 ? "N2" : "Air")}");
            Body.Add("AirUnit", $"{(job.AirUnit == JOB.AUNIT.PPM ? "ppm" : "%")}");
            Body.Add("AirValue", $"{(int)job.AirValue}");
            Body.Add("PcbStopCheckTime", $"{(int)job.PcbStopCheckTime}");
            Body.Add("SmemaInterval", $"{(int)job.SmemaInterval}");
            Body.Add("TopHeaterUcl01", $"{(int)job.UpperTmpErrs[00]}");
            Body.Add("TopHeaterUcl02", $"{(int)job.UpperTmpErrs[02]}");
            Body.Add("TopHeaterUcl03", $"{(int)job.UpperTmpErrs[04]}");
            Body.Add("TopHeaterUcl04", $"{(int)job.UpperTmpErrs[06]}");
            Body.Add("TopHeaterUcl05", $"{(int)job.UpperTmpErrs[08]}");
            Body.Add("TopHeaterUcl06", $"{(int)job.UpperTmpErrs[10]}");
            Body.Add("TopHeaterUcl07", $"{(int)job.UpperTmpErrs[12]}");
            Body.Add("TopHeaterUcl08", $"{(int)job.UpperTmpErrs[14]}");
            Body.Add("TopHeaterUcl09", $"{(int)job.UpperTmpErrs[16]}");
            Body.Add("TopHeaterUcl10", $"{(int)job.UpperTmpErrs[18]}");
            Body.Add("BotHeaterUcl01", $"{(int)job.UpperTmpErrs[01]}");
            Body.Add("BotHeaterUcl02", $"{(int)job.UpperTmpErrs[03]}");
            Body.Add("BotHeaterUcl03", $"{(int)job.UpperTmpErrs[05]}");
            Body.Add("BotHeaterUcl04", $"{(int)job.UpperTmpErrs[07]}");
            Body.Add("BotHeaterUcl05", $"{(int)job.UpperTmpErrs[09]}");
            Body.Add("BotHeaterUcl06", $"{(int)job.UpperTmpErrs[11]}");
            Body.Add("BotHeaterUcl07", $"{(int)job.UpperTmpErrs[13]}");
            Body.Add("BotHeaterUcl08", $"{(int)job.UpperTmpErrs[15]}");
            Body.Add("BotHeaterUcl09", $"{(int)job.UpperTmpErrs[17]}");
            Body.Add("BotHeaterUcl10", $"{(int)job.UpperTmpErrs[19]}");
            Body.Add("FrontHeaterUcl", $"{(int)job.UpperTmpErrs[20]}");
            Body.Add("CoolHeaterUcl1", $"{(int)job.UpperTmpErrs[21]}");
            Body.Add("CoolHeaterUcl2", $"{(int)job.UpperTmpErrs[22]}");
            //Body.Add("CoolHeaterUcl3", $"{(int) job.UpperTmpErrs[23]}");
            Body.Add("TopHeaterLcl01", $"{(int)job.LowerTmpErrs[00]}");
            Body.Add("TopHeaterLcl02", $"{(int)job.LowerTmpErrs[02]}");
            Body.Add("TopHeaterLcl03", $"{(int)job.LowerTmpErrs[04]}");
            Body.Add("TopHeaterLcl04", $"{(int)job.LowerTmpErrs[06]}");
            Body.Add("TopHeaterLcl05", $"{(int)job.LowerTmpErrs[08]}");
            Body.Add("TopHeaterLcl06", $"{(int)job.LowerTmpErrs[10]}");
            Body.Add("TopHeaterLcl07", $"{(int)job.LowerTmpErrs[12]}");
            Body.Add("TopHeaterLcl08", $"{(int)job.LowerTmpErrs[14]}");
            Body.Add("TopHeaterLcl09", $"{(int)job.LowerTmpErrs[16]}");
            Body.Add("TopHeaterLcl10", $"{(int)job.LowerTmpErrs[18]}");
            Body.Add("BotHeaterLcl01", $"{(int)job.LowerTmpErrs[01]}");
            Body.Add("BotHeaterLcl02", $"{(int)job.LowerTmpErrs[03]}");
            Body.Add("BotHeaterLcl03", $"{(int)job.LowerTmpErrs[05]}");
            Body.Add("BotHeaterLcl04", $"{(int)job.LowerTmpErrs[07]}");
            Body.Add("BotHeaterLcl05", $"{(int)job.LowerTmpErrs[09]}");
            Body.Add("BotHeaterLcl06", $"{(int)job.LowerTmpErrs[11]}");
            Body.Add("BotHeaterLcl07", $"{(int)job.LowerTmpErrs[13]}");
            Body.Add("BotHeaterLcl08", $"{(int)job.LowerTmpErrs[15]}");
            Body.Add("BotHeaterLcl09", $"{(int)job.LowerTmpErrs[17]}");
            Body.Add("BotHeaterLcl10", $"{(int)job.LowerTmpErrs[19]}");
            Body.Add("FrontHeaterLcl", $"{(int)job.LowerTmpErrs[20]}");
            Body.Add("CoolHeaterLcl1", $"{(int)job.LowerTmpErrs[21]}");
            Body.Add("CoolHeaterLcl2", $"{(int)job.LowerTmpErrs[22]}");
            //Body.Add("CoolHeaterLcl3", $"{(int) job.LowerTmpErrs[23]}");

            return Body;
        }

    }
}
