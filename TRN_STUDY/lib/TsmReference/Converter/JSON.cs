using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Newtonsoft.Json;

namespace TsmReference
{
    public static class JSON
    {
        public static string ToJson(this object obj, bool indented = true)
        {
            if (obj == null)
                return string.Empty;
            var formatting = indented ? Formatting.Indented : Formatting.None;
            return JsonConvert.SerializeObject(obj, formatting);
        }

        public static T FrJson<T>(this string jsonString) where T : class
        {
            object obj = JsonConvert.DeserializeObject(jsonString, typeof(T));
            return obj as T;
        }

        public static void ToJsonFile<TClass>(TClass data, string filePath, bool indented = true) where TClass : class
        {
            if (data == null)
            {
                return;
            }
            if (string.IsNullOrEmpty(filePath)) return;

            try
            {
                var dirPath = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dirPath) && !Directory.Exists(dirPath))
                {
                    Directory.CreateDirectory(dirPath);
                }

                var formatting = indented ? Formatting.Indented : Formatting.None;
                string jsonString = JsonConvert.SerializeObject(data, formatting);

                using (System.IO.StreamWriter sw = new System.IO.StreamWriter(filePath))
                {
                    sw.Write(jsonString);
                }
            }
            catch (Exception)
            {
            }
        }

        public static void FrJsonFile<TClass>(out TClass data, string filePath) where TClass : class, new()
        {
            if (!System.IO.File.Exists(filePath))
            {
                data = new TClass();
                return;
            }

            string jsonString;
            using (System.IO.StreamReader sr = new System.IO.StreamReader(filePath))
            {
                jsonString = sr.ReadToEnd();
            }
            try
            {
                var json = JsonConvert.DeserializeObject<TClass>(jsonString);
                data = json as TClass;
            }
            catch(Exception)
            {
                data = new TClass();
            }
        }
    }
}
