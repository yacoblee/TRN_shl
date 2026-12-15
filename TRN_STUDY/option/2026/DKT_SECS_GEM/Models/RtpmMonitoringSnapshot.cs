using System;
using System.Collections.Generic;

namespace DktSecsGem.Models
{
    public enum RtpmResultStatus : byte
    {
        Ready = 0,
        SpecIn = 1,
        SpecOut = 2
    }

    public enum RtpmMetricCode : byte
    {
        Unknown = 0,
        PreheatSlope = 1,
        SoakTime = 2,
        RampUpSlope = 3,
        ReflowTime = 4,
        PeakTemperature = 5,
        CoolingSlope = 6
    }

    public sealed class RtpmSensorSnapshot
    {
        public RtpmSensorSnapshot(byte sensorNumber, double temperature, DktDataQuality quality)
        {
            SensorNumber = sensorNumber;
            Temperature = temperature;
            Quality = quality;
        }

        public byte SensorNumber { get; private set; }
        public double Temperature { get; private set; }
        public DktDataQuality Quality { get; private set; }
    }

    public sealed class RtpmMetricRow
    {
        public RtpmMetricRow(byte channel, double actual, double lcl, double ucl, double signedPwi, DktDataQuality quality)
        {
            Channel = channel;
            Actual = actual;
            Lcl = lcl;
            Ucl = ucl;
            SignedPwi = signedPwi;
            Quality = quality;
        }

        public byte Channel { get; private set; }
        public double Actual { get; private set; }
        public double Lcl { get; private set; }
        public double Ucl { get; private set; }
        public double SignedPwi { get; private set; }
        public DktDataQuality Quality { get; private set; }
    }

    public sealed class RtpmResultRow
    {
        private readonly IList<double?> _values;

        public RtpmResultRow(string source, byte channel, IEnumerable<double?> values)
        {
            if (source != "CH" && source != "TC") throw new ArgumentException("Source must be CH or TC.", "source");
            if (channel < 1 || channel > 12) throw new ArgumentOutOfRangeException("channel");
            if (values == null) throw new ArgumentNullException("values");
            var copy = new List<double?>();
            foreach (var value in values)
            {
                if (copy.Count == 16) throw new ArgumentException("Exactly 16 result values are required.", "values");
                if (value.HasValue && (double.IsNaN(value.Value) || double.IsInfinity(value.Value) || Math.Abs(value.Value) > float.MaxValue))
                    throw new ArgumentException("A result must be null or a finite F4 value.", "values");
                copy.Add(value);
            }
            if (copy.Count != 16) throw new ArgumentException("Exactly 16 result values are required.", "values");
            Source = source;
            Channel = channel;
            _values = copy.AsReadOnly();
        }

        public string Source { get; private set; }
        public byte Channel { get; private set; }
        public IList<double?> Values { get { return _values; } }
    }

    public sealed class RtpmMonitoringSnapshot
    {
        private readonly List<RtpmSensorSnapshot> _sensors;
        private readonly Dictionary<RtpmMetricCode, List<RtpmMetricRow>> _chMetrics;
        private readonly Dictionary<RtpmMetricCode, List<RtpmMetricRow>> _tcMetrics;
        private readonly IList<RtpmResultRow> _results;

        public RtpmMonitoringSnapshot(
            RtpmResultStatus status,
            double maximumSignedPwi,
            bool dataReady,
            DateTime resultTimeUtc,
            uint resultSequence,
            DktDataQuality quality,
            string profileName,
            IEnumerable<RtpmSensorSnapshot> sensors,
            IDictionary<RtpmMetricCode, List<RtpmMetricRow>> chMetrics,
            IDictionary<RtpmMetricCode, List<RtpmMetricRow>> tcMetrics)
            : this(status, maximumSignedPwi, dataReady, resultTimeUtc, resultSequence, quality,
                profileName, sensors, chMetrics, tcMetrics, null)
        {
        }

        public RtpmMonitoringSnapshot(
            RtpmResultStatus status, double maximumSignedPwi, bool dataReady,
            DateTime resultTimeUtc, uint resultSequence, DktDataQuality quality, string profileName,
            IEnumerable<RtpmSensorSnapshot> sensors,
            IDictionary<RtpmMetricCode, List<RtpmMetricRow>> chMetrics,
            IDictionary<RtpmMetricCode, List<RtpmMetricRow>> tcMetrics,
            IEnumerable<RtpmResultRow> results)
        {
            Status = status;
            MaximumSignedPwi = maximumSignedPwi;
            DataReady = dataReady;
            ResultTimeUtc = NormalizeUtc(resultTimeUtc);
            ResultSequence = resultSequence;
            Quality = quality;
            ProfileName = profileName == null ? string.Empty : profileName.Trim();
            _sensors = sensors == null ? new List<RtpmSensorSnapshot>() : new List<RtpmSensorSnapshot>(sensors);
            _chMetrics = Copy(chMetrics);
            _tcMetrics = Copy(tcMetrics);
            var rows = new List<RtpmResultRow>();
            var keys = new HashSet<string>(StringComparer.Ordinal);
            if (results != null)
                foreach (var row in results)
                {
                    if (row == null || !keys.Add(row.Source + row.Channel))
                        throw new ArgumentException("Result rows must have unique source/channel keys.", "results");
                    rows.Add(row);
                }
            _results = rows.AsReadOnly();
        }

        public RtpmResultStatus Status { get; private set; }
        public double MaximumSignedPwi { get; private set; }
        public bool DataReady { get; private set; }
        public DateTime ResultTimeUtc { get; private set; }
        public uint ResultSequence { get; private set; }
        public DktDataQuality Quality { get; private set; }
        public string ProfileName { get; private set; }
        public IList<RtpmSensorSnapshot> Sensors { get { return _sensors.AsReadOnly(); } }
        public IList<RtpmResultRow> Results { get { return _results; } }
        public IList<RtpmMetricRow> GetChRows(RtpmMetricCode metric) { return GetRows(_chMetrics, metric); }
        public IList<RtpmMetricRow> GetTcRows(RtpmMetricCode metric) { return GetRows(_tcMetrics, metric); }

        public static RtpmMonitoringSnapshot CreateUnavailable(DateTime utcNow)
        {
            return new RtpmMonitoringSnapshot(RtpmResultStatus.Ready, 0, false, utcNow, 0, DktDataQuality.Invalid, string.Empty, null, null, null);
        }

        private static Dictionary<RtpmMetricCode, List<RtpmMetricRow>> Copy(IDictionary<RtpmMetricCode, List<RtpmMetricRow>> source)
        {
            var target = new Dictionary<RtpmMetricCode, List<RtpmMetricRow>>();
            if (source == null) return target;
            foreach (var pair in source) target[pair.Key] = pair.Value == null ? new List<RtpmMetricRow>() : new List<RtpmMetricRow>(pair.Value);
            return target;
        }

        private static IList<RtpmMetricRow> GetRows(IDictionary<RtpmMetricCode, List<RtpmMetricRow>> source, RtpmMetricCode metric)
        {
            List<RtpmMetricRow> rows;
            return source.TryGetValue(metric, out rows) ? rows.AsReadOnly() : new List<RtpmMetricRow>().AsReadOnly();
        }

        private static DateTime NormalizeUtc(DateTime value)
        {
            if (value.Kind == DateTimeKind.Utc) return value;
            if (value.Kind == DateTimeKind.Local) return value.ToUniversalTime();
            return DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }
    }
}
