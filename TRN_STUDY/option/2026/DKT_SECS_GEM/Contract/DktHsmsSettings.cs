using System;
using System.Net;

namespace DktSecsGem.Contract
{
    /// <summary>Explicit HSMS-SS settings applied to EZGem before Start.</summary>
    public sealed class DktHsmsSettings
    {
        private const int MaximumIdentityLength = 20;

        public DktHsmsSettings()
        {
            IpAddress = "127.0.0.1";
            Port = 5000;
            PassiveMode = true;
            DeviceId = 0;
            T3 = 45;
            T5 = 10;
            T6 = 5;
            T7 = 10;
            T8 = 5;
            RetryCount = 3;
            LinkTestInterval = 60;
            PeriodicReportIntervalMinutes = 1;
            ModelName = string.Empty;
            SoftwareRevision = string.Empty;
        }

        public string IpAddress { get; set; }
        public int Port { get; set; }
        public bool PassiveMode { get; set; }
        public int DeviceId { get; set; }
        public int T3 { get; set; }
        public int T5 { get; set; }
        public int T6 { get; set; }
        public int T7 { get; set; }
        public int T8 { get; set; }
        public int RetryCount { get; set; }
        public int LinkTestInterval { get; set; }
        public int PeriodicReportIntervalMinutes { get; set; }
        public string ModelName { get; set; }
        public string SoftwareRevision { get; set; }

        public void Validate()
        {
            if (string.IsNullOrWhiteSpace(IpAddress)) throw new InvalidOperationException("DKT HSMS IP address is required.");
            IPAddress address;
            if (!IPAddress.TryParse(IpAddress, out address)) throw new InvalidOperationException("DKT HSMS IP address is invalid.");
            if (address.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork) throw new InvalidOperationException("DKT HSMS IP address must be IPv4.");
            ValidateIdentity(ModelName, "Model Name");
            ValidateIdentity(SoftwareRevision, "Software Revision");
            if (Port < 1 || Port > 65535) throw new InvalidOperationException("DKT HSMS port is outside 1..65535.");
            if (DeviceId < 0 || DeviceId > byte.MaxValue) throw new InvalidOperationException("DKT Device ID is outside 0..255.");
            ValidatePositive(T3, "T3"); ValidatePositive(T5, "T5"); ValidatePositive(T6, "T6");
            ValidatePositive(T7, "T7"); ValidatePositive(T8, "T8");
            if (RetryCount < 0 || RetryCount > byte.MaxValue) throw new InvalidOperationException("DKT RetryCount is invalid.");
            if (LinkTestInterval < 0 || LinkTestInterval > byte.MaxValue) throw new InvalidOperationException("DKT LinkTestInterval is invalid.");
            ValidatePeriodicReportInterval();
        }

        public TimeSpan GetPeriodicReportInterval()
        {
            ValidatePeriodicReportInterval();
            return TimeSpan.FromMinutes(PeriodicReportIntervalMinutes);
        }

        private void ValidatePeriodicReportInterval()
        {
            if (PeriodicReportIntervalMinutes < 1 || PeriodicReportIntervalMinutes > 1440)
                throw new InvalidOperationException("DKT periodic report interval is outside 1..1440 minutes.");
        }

        private static void ValidatePositive(int value, string name)
        {
            if (value < 1 || value > byte.MaxValue) throw new InvalidOperationException("DKT " + name + " is invalid.");
        }

        private static void ValidateIdentity(string value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException("DKT " + name + " is required.");
            if (value.Trim().Length > MaximumIdentityLength)
                throw new InvalidOperationException("DKT " + name + " exceeds 20 characters.");
        }
    }
}
