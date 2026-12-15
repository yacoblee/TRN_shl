using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace TSM_Reflow
{
    public class JsonManager
    {
        private string _path;

        public JsonManager(string path)
        {
            _path = path;
        }

        public void ToFile<TClass>(TClass data) where TClass : class
        {
            string jsonString = JsonConvert.SerializeObject(data, Formatting.Indented);

            using (StreamWriter sw = new StreamWriter(_path))
            {
                sw.Write(jsonString);
            }
        }

        public TClass FromFile<TClass>() where TClass : class
        {
            if (!System.IO.File.Exists(_path)) return null;

            string jsonString;
            using (StreamReader sr = new StreamReader(_path))
            {
                jsonString = sr.ReadToEnd();
            }

            object json = JsonConvert.DeserializeObject(jsonString, typeof(TClass));

            return json as TClass;
        }

    }
}
