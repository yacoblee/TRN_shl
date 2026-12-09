using System;
using System.Collections.Generic;

namespace DktSecsGem.Models
{
    public sealed class ProcessTemperature
    {
        private readonly List<double> _setPoints;
        private readonly List<double> _processValues;

        public ProcessTemperature(string position, IEnumerable<double> setPoints, IEnumerable<double> processValues)
        {
            Position = position == null ? string.Empty : position.Trim().ToUpperInvariant();
            _setPoints = setPoints == null ? new List<double>() : new List<double>(setPoints);
            _processValues = processValues == null ? new List<double>() : new List<double>(processValues);
        }

        public string Position { get; private set; }
        public IList<double> SetPoints { get { return _setPoints.AsReadOnly(); } }
        public IList<double> ProcessValues { get { return _processValues.AsReadOnly(); } }
    }

    public sealed class ProcessValuePair
    {
        public ProcessValuePair(double setPoint, double processValue)
        {
            SetPoint = setPoint;
            ProcessValue = processValue;
        }

        public double SetPoint { get; private set; }
        public double ProcessValue { get; private set; }
    }

    public sealed class BlowerGroupSnapshot
    {
        public BlowerGroupSnapshot(byte group, double setPoint, double processValue)
        {
            Group = group;
            SetPoint = setPoint;
            ProcessValue = processValue;
        }

        public byte Group { get; private set; }
        public double SetPoint { get; private set; }
        public double ProcessValue { get; private set; }
    }

    /// <summary>
    /// DKT process snapshot. Temperature order is ENTRY, H01..H13, C01..C03.
    /// </summary>
    public sealed class ProcessSnapshot
    {
        private readonly List<ProcessTemperature> _temperatures;
        private readonly List<BlowerGroupSnapshot> _blowerGroups;

        public ProcessSnapshot(
            string equipmentId,
            string jobProfile,
            DateTime sampleTimeUtc,
            uint sampleSequence,
            DktDataQuality quality,
            DktEquipmentState equipmentState,
            IEnumerable<ProcessTemperature> temperatures,
            ProcessValuePair conveyor,
            ProcessValuePair ppm,
            IEnumerable<BlowerGroupSnapshot> blowerGroups)
        {
            EquipmentId = equipmentId == null ? string.Empty : equipmentId.Trim();
            JobProfile = jobProfile == null ? string.Empty : jobProfile.Trim();
            SampleTimeUtc = NormalizeUtc(sampleTimeUtc);
            SampleSequence = sampleSequence;
            Quality = quality;
            EquipmentState = equipmentState;
            _temperatures = temperatures == null ? new List<ProcessTemperature>() : new List<ProcessTemperature>(temperatures);
            Conveyor = conveyor ?? new ProcessValuePair(0.0, 0.0);
            Ppm = ppm ?? new ProcessValuePair(0.0, 0.0);
            _blowerGroups = blowerGroups == null ? new List<BlowerGroupSnapshot>() : new List<BlowerGroupSnapshot>(blowerGroups);
        }

        public string EquipmentId { get; private set; }
        public string JobProfile { get; private set; }
        public DateTime SampleTimeUtc { get; private set; }
        public uint SampleSequence { get; private set; }
        public DktDataQuality Quality { get; private set; }
        public DktEquipmentState EquipmentState { get; private set; }
        public IList<ProcessTemperature> Temperatures { get { return _temperatures.AsReadOnly(); } }
        public ProcessValuePair Conveyor { get; private set; }
        public ProcessValuePair Ppm { get; private set; }
        public IList<BlowerGroupSnapshot> BlowerGroups { get { return _blowerGroups.AsReadOnly(); } }

        public ProcessSnapshot WithSampleSequence(uint sequence)
        {
            return new ProcessSnapshot(
                EquipmentId,
                JobProfile,
                SampleTimeUtc,
                sequence,
                Quality,
                EquipmentState,
                _temperatures,
                Conveyor,
                Ppm,
                _blowerGroups);
        }

        private static DateTime NormalizeUtc(DateTime value)
        {
            if (value.Kind == DateTimeKind.Utc)
                return value;
            if (value.Kind == DateTimeKind.Local)
                return value.ToUniversalTime();
            return DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }
    }
}
