using System;
using System.Collections.Generic;
using System.Threading;
using DktSecsGem.Core;
using DktSecsGem.Integration;
using DktSecsGem.Models;

namespace DktSecsGem.SelfTest.Fakes
{
    internal sealed class FakeDktBridge : IDktSnapshotSource, IDktEquipmentContextSource
    {
        private uint _resultSequence = 1;
        private double _maximumPwi = 72.5;
        private int _fullProcessCaptureCount;
        private int _equipmentContextCaptureCount;

        public int FullProcessCaptureCount { get { return Volatile.Read(ref _fullProcessCaptureCount); } }
        public int EquipmentContextCaptureCount { get { return Volatile.Read(ref _equipmentContextCaptureCount); } }

        public uint CommitSame() { return _resultSequence; }
        public uint CommitChangedSpecOut() { _maximumPwi = -131.0; return ++_resultSequence; }

        public ProcessSnapshot CaptureProcessSnapshot(DateTime utcNow)
        {
            Interlocked.Increment(ref _fullProcessCaptureCount);
            var temperatures = new List<ProcessTemperature> { new ProcessTemperature("ENTRY", new[] { 25.0 }, new[] { 26.2 }) };
            for (int i = 1; i <= 13; i++) temperatures.Add(new ProcessTemperature("H" + i.ToString("00"), new[] { 100.0 + i, 100.5 + i }, new[] { 99.5 + i, 100.1 + i }));
            for (int i = 1; i <= 3; i++) temperatures.Add(new ProcessTemperature("C" + i.ToString("00"), new[] { 35.0 }, new[] { 36.0 }));
            return new ProcessSnapshot("TN1195", "DKT_FAKE_PROFILE", utcNow, 0, DktDataQuality.Good, DktEquipmentState.Run,
                temperatures, new ProcessValuePair(850, 847), new ProcessValuePair(650, 620),
                new[] { new BlowerGroupSnapshot(1, 70, 68), new BlowerGroupSnapshot(2, 70, 70), new BlowerGroupSnapshot(3, 72, 71), new BlowerGroupSnapshot(4, 65, 65) });
        }

        public ProcessSnapshot CaptureEquipmentContext(DateTime utcNow)
        {
            Interlocked.Increment(ref _equipmentContextCaptureCount);
            return new ProcessSnapshot(
                "TN1195",
                "DKT_FAKE_PROFILE",
                utcNow,
                0,
                DktDataQuality.Invalid,
                DktEquipmentState.Run,
                null,
                null,
                null,
                null);
        }

        public RtpmMonitoringSnapshot CaptureCommittedRtpmSnapshot(DateTime utcNow)
        {
            var sensors = new List<RtpmSensorSnapshot>();
            for (byte i = 1; i <= 17; i++) sensors.Add(new RtpmSensorSnapshot(i, 20 + i, DktDataQuality.Good));
            var ch = BuildRows();
            var tc = BuildRows();
            return new RtpmMonitoringSnapshot(
                Math.Abs(_maximumPwi) > 100 ? RtpmResultStatus.SpecOut : RtpmResultStatus.SpecIn,
                _maximumPwi, true, utcNow, _resultSequence, DktDataQuality.Good, "DKT_FAKE_PROFILE", sensors, ch, tc,
                BuildResultRows());
        }

        private static IList<RtpmResultRow> BuildResultRows()
        {
            var rows = new List<RtpmResultRow>();
            foreach (byte channel in new byte[] { 1, 3, 12 }) rows.Add(BuildResultRow("CH", channel));
            foreach (byte channel in new byte[] { 2, 7 }) rows.Add(BuildResultRow("TC", channel));
            return rows.AsReadOnly();
        }

        private static RtpmResultRow BuildResultRow(string source, byte channel)
        {
            var values = new double?[16];
            for (var index = 0; index < values.Length; index++) values[index] = channel * 100 + index + 0.25;
            values[0] = 0.0;
            values[1] = null;
            values[15] = -1.25;
            return new RtpmResultRow(source, channel, values);
        }

        private static Dictionary<RtpmMetricCode, List<RtpmMetricRow>> BuildRows()
        {
            var result = new Dictionary<RtpmMetricCode, List<RtpmMetricRow>>();
            for (int metric = 1; metric <= 6; metric++)
            {
                var rows = new List<RtpmMetricRow>();
                for (byte channel = 1; channel <= 6; channel++) rows.Add(new RtpmMetricRow(channel, 10 + metric + channel, 0, 100, metric * 10 + channel, DktDataQuality.Good));
                result[(RtpmMetricCode)metric] = rows;
            }
            return result;
        }
    }

    internal sealed class FixedUtcClock : IUtcClock
    {
        public FixedUtcClock(DateTime utcNow) { UtcNow = DateTime.SpecifyKind(utcNow, DateTimeKind.Utc); }
        public DateTime UtcNow { get; set; }
    }
}
