using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Windows.Forms;

namespace DeokilDIA.Data
{
    public static class DeokilAppConfig
    {
        private static readonly object fileLock = new object();

        private static readonly string filePath = Path.Combine(Application.StartupPath, "MES", "Deokil.json");

        public static T Load<T>(string section, string previousSection = null) where T : new()
        {
            lock (fileLock)
            {
                if (!File.Exists(filePath))
                {
                    // 파일이 없을 경우 파일 생성
                    T t = new T();
                    Save(section, t);
                    return t;
                }

                string json = File.ReadAllText(filePath);
                JObject jObj = JObject.Parse(json);

                if (jObj[section] == null && previousSection != null && jObj[previousSection] != null)
                {
                    jObj[section] = jObj[previousSection];
                    jObj.Remove(previousSection);
                    File.WriteAllText(filePath, jObj.ToString(Formatting.Indented));
                }

                if (jObj[section] == null)
                {
                    // 섹션이 없을 경우 저장
                    T t = new T();
                    Save(section, t);
                    return t;
                }

                T result = jObj[section].ToObject<T>();
                if (result == null) { return new T(); }

                return result;
            }
        }

        public static void Save<T>(string section, T data)
        {
            lock (fileLock)
            {
                JObject jObj;

                if (File.Exists(filePath))
                {
                    var json = File.ReadAllText(filePath);
                    jObj = JObject.Parse(json);
                }
                else
                {
                    jObj = new JObject();
                }

                jObj[section] = JObject.FromObject(data);

                string dir = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllText(filePath, jObj.ToString(Formatting.Indented));
            }
        }
    }






}

