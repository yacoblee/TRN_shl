using System;
using System.IO;
using DktSecsGem.Contract;
using TsmReference;

namespace DktSecsGem.Main
{
    /// <summary>DKT 전용 HSMS 및 주기 보고 설정이다.</summary>
    public sealed class CFG
    {
        private const string DefaultIpAddress = "127.0.0.1";
        private static readonly object Sync = new object();
        private static readonly string ConfigPath = @"Settings\DKT_SECS_GEM\CFG.dat";
        private static CFG _current;

        public static CFG Get
        {
            get
            {
                lock (Sync)
                {
                    if (_current == null)
                        _current = Load();
                    return _current;
                }
            }
        }

        public static string FilePath
        {
            get { return ConfigPath; }
        }

        public static void Set()
        {
            lock (Sync)
            {
                if (_current != null)
                    SaveCurrent();
            }
        }

        /// <summary>
        /// DKT 설정 파일이 아직 없을 때만 기존 연결값을 한 번 가져온다.
        /// 이미 독립 설정이 저장된 장비에서는 아무 값도 덮어쓰지 않는다.
        /// </summary>
        public static bool ImportLegacyOnce(DktHsmsSettings legacySettings)
        {
            if (legacySettings == null)
                return false;

            lock (Sync)
            {
                if (File.Exists(ConfigPath))
                    return false;

                _current = FromHsmsSettings(legacySettings);
                _current.Normalize();
                SaveCurrent();
                return true;
            }
        }

        public static bool SetModelNameIfEmpty(string modelName)
        {
            var value = (modelName ?? string.Empty).Trim();
            if (value.Length == 0)
                return false;

            lock (Sync)
            {
                if (_current == null)
                    _current = Load();
                if (!string.IsNullOrWhiteSpace(_current.ModelName))
                    return false;

                _current.ModelName = value;
                SaveCurrent();
                return true;
            }
        }

        public bool PassiveMode { get; set; } = true;
        public string IP { get; set; } = DefaultIpAddress;
        public int Port { get; set; } = 5000;
        public int DeviceID { get; set; }
        public int T3 { get; set; } = 45;
        public int T5 { get; set; } = 10;
        public int T6 { get; set; } = 5;
        public int T7 { get; set; } = 10;
        public int T8 { get; set; } = 5;
        public int RetryCount { get; set; } = 3;
        public int LinkTestInterval { get; set; } = 60;
        public int PeriodicReportIntervalMinutes { get; set; } = 1;
        public string ModelName { get; set; } = string.Empty;
        public string RtpmResultDirectory { get; set; } = string.Empty;

        public DktHsmsSettings CreateHsmsSettings(string softwareRevision)
        {
            return CreateHsmsSettings(ModelName, softwareRevision);
        }

        public DktHsmsSettings CreateHsmsSettings(string modelName, string softwareRevision)
        {
            var result = new DktHsmsSettings
            {
                PassiveMode = PassiveMode,
                IpAddress = IP,
                Port = Port,
                DeviceId = DeviceID,
                T3 = T3,
                T5 = T5,
                T6 = T6,
                T7 = T7,
                T8 = T8,
                RetryCount = RetryCount,
                LinkTestInterval = LinkTestInterval,
                PeriodicReportIntervalMinutes = PeriodicReportIntervalMinutes,
                ModelName = string.IsNullOrWhiteSpace(modelName)
                    ? (ModelName ?? string.Empty).Trim()
                    : modelName.Trim(),
                SoftwareRevision = (softwareRevision ?? string.Empty).Trim()
            };
            result.Validate();
            return result;
        }

        private static CFG Load()
        {
            CFG loaded = null;
            try
            {
                JSON.FrJsonFile(out loaded, ConfigPath);
            }
            catch
            {
                loaded = null;
            }

            if (loaded == null)
                loaded = new CFG();
            loaded.Normalize();
            return loaded;
        }

        private static CFG FromHsmsSettings(DktHsmsSettings settings)
        {
            return new CFG
            {
                PassiveMode = settings.PassiveMode,
                IP = settings.IpAddress,
                Port = settings.Port,
                DeviceID = settings.DeviceId,
                T3 = settings.T3,
                T5 = settings.T5,
                T6 = settings.T6,
                T7 = settings.T7,
                T8 = settings.T8,
                RetryCount = settings.RetryCount,
                LinkTestInterval = settings.LinkTestInterval,
                PeriodicReportIntervalMinutes = settings.PeriodicReportIntervalMinutes,
                ModelName = (settings.ModelName ?? string.Empty).Trim()
            };
        }

        private void Normalize()
        {
            System.Net.IPAddress parsedAddress;
            if (string.IsNullOrWhiteSpace(IP) ||
                !System.Net.IPAddress.TryParse(IP.Trim(), out parsedAddress) ||
                parsedAddress.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
                IP = DefaultIpAddress;
            else
                IP = IP.Trim();
            if (Port < 1 || Port > ushort.MaxValue) Port = 5000;
            if (DeviceID < 0 || DeviceID > byte.MaxValue) DeviceID = 0;
            if (T3 < 1 || T3 > byte.MaxValue) T3 = 45;
            if (T5 < 1 || T5 > byte.MaxValue) T5 = 10;
            if (T6 < 1 || T6 > byte.MaxValue) T6 = 5;
            if (T7 < 1 || T7 > byte.MaxValue) T7 = 10;
            if (T8 < 1 || T8 > byte.MaxValue) T8 = 5;
            if (RetryCount < 0 || RetryCount > byte.MaxValue) RetryCount = 3;
            if (LinkTestInterval < 0 || LinkTestInterval > byte.MaxValue) LinkTestInterval = 60;
            if (PeriodicReportIntervalMinutes < 1 || PeriodicReportIntervalMinutes > 1440)
                PeriodicReportIntervalMinutes = 1;
            ModelName = (ModelName ?? string.Empty).Trim();
            RtpmResultDirectory = (RtpmResultDirectory ?? string.Empty).Trim();
        }

        private static void SaveCurrent()
        {
            var directory = Path.GetDirectoryName(ConfigPath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                Directory.CreateDirectory(directory);
            File.WriteAllText(ConfigPath, _current.ToJson());
        }
    }
}
