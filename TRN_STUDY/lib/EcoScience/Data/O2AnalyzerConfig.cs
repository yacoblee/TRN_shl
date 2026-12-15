using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using Newtonsoft.Json;
using TsmReference;

namespace EcoScience.Data
{
    public class O2AnalyzerConfig
    {
        /// <summary>
        /// <para>0(default): English</para>
        /// <para>1: Korean</para>
        /// <para>2: Chinese</para>
        /// <para>3: Vietnamese</para>
        /// </summary>
        public int LanguageIndex { get; set; } = 0;

        // PortName
        public string PortName { get; set; } = "COM1";

        // 비밀번호
        public string Password { get; set; } = "1111";

        // 센서 전압 하한 설정
        public double SensorVoltageLcl { get; set; } = 300000; //300mV

        // 로그 저장 시간
        public int LogSaveInterval { get; set; } = 10;

        // 저장 경로
        private readonly static string filePath = Path.Combine(Application.StartupPath, "Settings", "O2AnalyzerConfig.json");

        public void Save()
        {
            try
            {
                string directoryName = Path.GetDirectoryName(filePath);
                if (!Directory.Exists(directoryName)) { Directory.CreateDirectory(directoryName); }
                string json = JsonConvert.SerializeObject(this, Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch { }
        }

        public static O2AnalyzerConfig Load()
        {
            if (!File.Exists(filePath))
            {
                var config = new O2AnalyzerConfig();
                config.Save();
                return config;
            }

            string json = File.ReadAllText(filePath);

            var deserializeObj = JsonConvert.DeserializeObject<O2AnalyzerConfig>(json);
            if (deserializeObj == null) { deserializeObj = new O2AnalyzerConfig(); }
            deserializeObj.Save();

            return deserializeObj;
        }

        /// <summary>
        /// <para>0(default): English</para>
        /// <para>1: Korean</para>
        /// <para>2: Chinese</para>
        /// <para>3: Vietnamese</para>
        /// </summary>
        public CultureInfo GetCulture()
        {
            switch (LanguageIndex)
            {
                case (int)O2AnalizerLanguages.English: return new CultureInfo("en-US"); // 영어
                case (int)O2AnalizerLanguages.Korean: return new CultureInfo("ko-KR");  // 한국어
                case (int)O2AnalizerLanguages.Chinese: return new CultureInfo("zh");    // 중국어
                case (int)O2AnalizerLanguages.Vietnamese: return new CultureInfo("vi"); // 베트남어
                default: return new CultureInfo("en-US");                               // Default: 영어
            }
        }
    }

    public enum O2AnalizerLanguages
    {
        English = 0,
        Korean = 1,
        Chinese = 2,
        Vietnamese = 3
    }
}
