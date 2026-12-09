using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

using TsmReference;

using IOFile = System.IO.File;

namespace TSM_Reflow._07_Data
{
    /// <summary>
    /// 언어별 알람 원인 및 조치 XML 파일을 관리한다.
    ///
    /// 알람 ID는 기존 Alarm.ID를 그대로 사용하며
    /// XML의 데이터 순서가 변경되어도 ID를 기준으로 내용을 조회한다.
    /// </summary>
    public static class AlarmGuideXmlManager
    {
        /// <summary>
        /// 알람 가이드 XML 파일을 저장하는 폴더
        /// </summary>
        private static readonly string XmlDirectory =
            Path.Combine(Application.StartupPath, "Settings", "AlarmGuide");

        /// <summary>
        /// 언어 코드에 해당하는 XML 파일 경로를 반환한다.
        /// </summary>
        /// <param name="languageCode">ko, en, zh, vi</param>
        /// <returns>알람 가이드 XML 파일 경로</returns>
        public static string GetXmlPath(string languageCode)
        {
            string normalizedLanguageCode = NormalizeLanguageCode(languageCode);

            return Path.Combine(
                XmlDirectory,
                string.Format("AlarmGuide_{0}.xml", normalizedLanguageCode));
        }

        /// <summary>
        /// 언어별 XML 파일이 없으면 빈 알람 ID 기본틀을 생성한다.
        ///
        /// 기존 XML 파일이 있으면 수정하거나 덮어쓰지 않는다.
        /// 출하 및 업데이트 시의 XML 교체는 배포 과정에서 수행한다.
        /// </summary>
        public static bool EnsureXmlFile( string languageCode)
        {
            string code = NormalizeLanguageCode(languageCode);

            string xmlPath = GetXmlPath(code);

            try
            {
                if (!Directory.Exists(XmlDirectory))
                {
                    Directory.CreateDirectory(XmlDirectory);
                }

                // 기존 XML이 있으면 그대로 사용한다.
                if (IOFile.Exists(xmlPath))
                {
                    return true;
                }

                // XML이 없는 경우에만 빈 알람 ID 기본틀을 생성한다.
                return Save(code, CreateEmptyGuides());
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);

                return false;
            }
        }

        /// <summary>
        /// 지원되는 언어 코드인지 확인하고 올바른 언어 코드를 반환한다.
        /// </summary>
        private static string NormalizeLanguageCode(string languageCode)
        {
            string code = (languageCode ?? "").Trim().ToLowerInvariant();

            if (code == "ko") return "ko";
            if (code == "en") return "en";
            if (code == "zh") return "zh";
            if (code == "vi") return "vi";

            return "en";
        }

        /// <summary>
        /// 현재 MMI 언어 설정에 해당하는 알람 가이드 언어 코드를 반환한다.
        ///
        /// PREF.Language 값
        /// 0: 영어
        /// 1: 한국어
        /// 2: 중국어
        /// 3: 베트남어
        /// </summary>
        public static string GetCurrentLanguageCode()
        {
            switch (PREF.Get().Language)
            {
                case 1:
                    return "ko";

                case 2:
                    return "zh";

                case 3:
                    return "vi";

                default:
                    return "en";
            }
        }

        /// <summary>
        /// 지정한 언어의 XML 파일이 존재하는지 확인한다.
        /// </summary>
        public static bool Exists(string languageCode)
        {
            return IOFile.Exists(GetXmlPath(languageCode));
        }

        /// <summary>
        /// 지정한 언어의 알람 가이드 전체 목록을 불러온다.
        ///
        /// XML 파일이 없으면 알람 ID 기본틀을 생성하여 저장한다.
        /// </summary>
        /// <param name="languageCode">ko, en, zh, vi</param>
        /// <returns>알람 가이드 목록</returns>
        public static List<AlarmGuideInfo> Load(string languageCode)
        {
            string code = NormalizeLanguageCode(languageCode);
            string xmlPath = GetXmlPath(code);

            try
            {
                // 최초 조회 시 지원하는 모든 언어 XML을 준비한다.
                if (!EnsureLanguageFiles())
                {
                    Debugs.Get.MMI.Error(new Exception("Failed to prepare alarm guide XML files."));
                }

                // 현재 언어 XML이 정상적으로 생성되었는지 다시 확인한다.
                if (!IOFile.Exists(xmlPath))
                {
                    return CreateEmptyGuides();
                }

                XDocument document = XDocument.Load(xmlPath, LoadOptions.PreserveWhitespace);

                XElement root = document.Root;

                if (root == null || root.Name.LocalName != "AlarmGuides")
                {
                    Debugs.Get.MMI.Error(
                        new Exception("Invalid alarm guide XML root: " + xmlPath));

                    return CreateEmptyGuides();
                }

                List<AlarmGuideInfo> guides = new List<AlarmGuideInfo>();

                foreach (XElement alarmElement in root.Elements("Alarm"))
                {
                    XAttribute idAttribute = alarmElement.Attribute("Id");

                    int alarmId;

                    if (idAttribute == null ||
                        !int.TryParse(idAttribute.Value, out alarmId))
                    {
                        continue;
                    }

                    XElement causeElement = alarmElement.Element("Cause");
                    XElement actionElement = alarmElement.Element("Action");

                    string cause = causeElement?.Value ?? "";
                    string action = actionElement?.Value ?? "";

                    // 같은 알람 ID가 중복된 경우 첫 번째 항목만 사용한다.
                    if (FindGuide(guides, alarmId) != null) continue;

                    guides.Add(new AlarmGuideInfo(
                        alarmId,
                        cause,
                        action));
                }

                AddMissingAlarmIds(guides);

                return guides.OrderBy(guide => guide.AlarmId).ToList();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);

                // XML 손상 또는 읽기 실패 시 기존 파일을 덮어쓰지 않는다.
                return CreateEmptyGuides();
            }
        }

        /// <summary>
        /// 지정한 언어의 특정 알람 가이드를 조회한다.
        /// </summary>
        public static AlarmGuideInfo GetAlarmGuide(
            string languageCode,
            int alarmId)
        {
            List<AlarmGuideInfo> guides = Load(languageCode);
            AlarmGuideInfo guide = FindGuide(guides, alarmId);

            if (guide != null)
            {
                return new AlarmGuideInfo(
                    guide.AlarmId,
                    guide.Cause,
                    guide.Action);
            }

            return new AlarmGuideInfo(alarmId, "", "");
        }

        /// <summary>
        /// 지정한 언어의 특정 알람 원인 및 조치를 저장한다.
        ///
        /// 해당 언어의 XML 파일만 수정하며
        /// 다른 언어의 XML 파일에는 영향을 주지 않는다.
        /// </summary>
        public static bool SetAlarmGuide(
            string languageCode,
            int alarmId,
            string cause,
            string action)
        {
            List<AlarmGuideInfo> guides = Load(languageCode);
            AlarmGuideInfo guide = FindGuide(guides, alarmId);

            if (guide == null)
            {
                guide = new AlarmGuideInfo(alarmId, "", "");
                guides.Add(guide);
            }

            guide.Cause = cause ?? "";
            guide.Action = action ?? "";

            return Save(languageCode, guides);
        }

        /// <summary>
        /// 지정한 언어의 알람 가이드 전체 목록을 XML에 저장한다.
        /// </summary>
        public static bool Save(
            string languageCode,
            List<AlarmGuideInfo> guides)
        {
            string code = NormalizeLanguageCode(languageCode);
            string xmlPath = GetXmlPath(code);
            string temporaryPath = xmlPath + ".tmp";

            try
            {
                if (!Directory.Exists(XmlDirectory))
                {
                    Directory.CreateDirectory(XmlDirectory);
                }

                List<AlarmGuideInfo> saveGuides =
                    guides ?? new List<AlarmGuideInfo>();

                AddMissingAlarmIds(saveGuides);

                XElement root = new XElement(
                    "AlarmGuides",
                    new XAttribute("Language", code),
                    new XAttribute("Version", "1.0.0"));

                foreach (AlarmGuideInfo guide in
                    saveGuides
                        .Where(item => item != null)
                        .GroupBy(item => item.AlarmId)
                        .Select(group => group.First())
                        .OrderBy(item => item.AlarmId))
                {
                    root.Add(
                        new XElement(
                            "Alarm",
                            new XAttribute("Id", guide.AlarmId),
                            new XElement("Cause", guide.Cause ?? ""),
                            new XElement("Action", guide.Action ?? "")));
                }

                XDocument document = new XDocument(
                    new XDeclaration("1.0", "utf-8", null),
                    root);

                document.Save(temporaryPath);

                // 임시 파일 저장이 완료된 후 실제 XML 파일로 교체한다.
                if (IOFile.Exists(xmlPath))
                {
                    string backupPath = xmlPath + ".bak";

                    if (IOFile.Exists(backupPath))
                    {
                        IOFile.Delete(backupPath);
                    }

                    IOFile.Replace(temporaryPath, xmlPath, backupPath);
                }
                else
                {
                    IOFile.Move(temporaryPath, xmlPath);
                }

                return true;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);

                try
                {
                    if (IOFile.Exists(temporaryPath))
                    {
                        IOFile.Delete(temporaryPath);
                    }
                }
                catch (Exception deleteException)
                {
                    Debugs.Get.MMI.Error(deleteException);
                }

                return false;
            }
        }

        /// <summary>
        /// 지원하는 언어의 XML 기본 파일을 생성한다.
        ///
        /// 이미 존재하는 XML 파일은 수정하거나 덮어쓰지 않는다.
        /// </summary>
        public static bool EnsureLanguageFiles()
        {
            string[] languageCodes =
            {
                "ko",
                "en",
                "zh",
                "vi"
            };

            bool success = true;

            for (int i = 0; i < languageCodes.Length; i++)
            {
                if (EnsureXmlFile(languageCodes[i])) continue;

                success = false;
            }

            return success;
        }

        /// <summary>
        /// 현재 등록된 모든 알람 ID를 사용하여 빈 가이드 목록을 생성한다.
        /// </summary>
        private static List<AlarmGuideInfo> CreateEmptyGuides()
        {
            List<AlarmGuideInfo> guides = new List<AlarmGuideInfo>();

            for (int i = 0; i < Alarms.Get().Count; i++)
            {
                Alarm alarm = Alarms.Get()[i];

                if (alarm == null) continue;
                if (FindGuide(guides, alarm.ID) != null) continue;

                guides.Add(new AlarmGuideInfo(alarm.ID, "", ""));
            }

            return guides.OrderBy(guide => guide.AlarmId).ToList();
        }

        /// <summary>
        /// 현재 알람 목록에는 있지만 XML 목록에는 없는 알람 ID를 추가한다.
        ///
        /// 기존 XML에 저장된 원인 및 조치 내용은 변경하지 않는다.
        /// </summary>
        private static void AddMissingAlarmIds(
            List<AlarmGuideInfo> guides)
        {
            if (guides == null) return;

            for (int i = 0; i < Alarms.Get().Count; i++)
            {
                Alarm alarm = Alarms.Get()[i];

                if (alarm == null) continue;
                if (FindGuide(guides, alarm.ID) != null) continue;

                guides.Add(new AlarmGuideInfo(alarm.ID, "", ""));
            }
        }

        /// <summary>
        /// 목록에서 알람 ID에 해당하는 가이드를 찾는다.
        /// </summary>
        private static AlarmGuideInfo FindGuide(
            List<AlarmGuideInfo> guides,
            int alarmId)
        {
            if (guides == null) return null;

            for (int i = 0; i < guides.Count; i++)
            {
                AlarmGuideInfo guide = guides[i];

                if (guide != null && guide.AlarmId == alarmId)
                {
                    return guide;
                }
            }

            return null;
        }
    }
}