using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace EunilInterface.Settings
{
    public static class EunilSettingsStorage
    {
        private const string FileName = "EunilCommunicationSettings.xml";

        public static string GetDefaultFilePath()
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config", FileName);
        }

        public static EunilCommunicationSettings Load()
        {
            return Load(GetDefaultFilePath());
        }

        public static EunilCommunicationSettings Load(string filePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                {
                    return new EunilCommunicationSettings();
                }

                var serializer = new XmlSerializer(typeof(EunilCommunicationSettings));

                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var settings = serializer.Deserialize(stream) as EunilCommunicationSettings;

                    return settings ??  new EunilCommunicationSettings();
                }
            }
            catch
            {
                return new EunilCommunicationSettings();
            }
        }

        public static void Save( EunilCommunicationSettings settings)
        {
            Save(settings, GetDefaultFilePath());
        }

        public static void Save( EunilCommunicationSettings settings, string filePath)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("설정 파일 경로가 비어 있습니다.", nameof(filePath));
            }

            var directory = Path.GetDirectoryName(filePath);

            if (!string.IsNullOrWhiteSpace(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var serializer = new XmlSerializer(typeof(EunilCommunicationSettings));

            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                serializer.Serialize(stream, settings);
            }
        }
    }
}
