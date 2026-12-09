using System;
using System.Collections.Generic;
using System.Globalization;
using DktSecsGem.Contract;
using DktSecsGem.Models;

namespace DktSecsGem.Serialization
{
    /// <summary>Typed OBJECT serialization for DKT RTPM Sensor, CH, and TC lists.</summary>
    public sealed class DktObjectSerializer
    {
        public void WriteRtpmObjects(IObjectWriter writer, RtpmMonitoringSnapshot snapshot)
        {
            if (writer == null) throw new ArgumentNullException("writer");
            if (snapshot == null) throw new ArgumentNullException("snapshot");
            WriteSensorList(writer, snapshot);
            WriteResultList(writer, DktProtocolContract.RtpmChResultListSvid, "CH", DktProtocolContract.RtpmChResultListLabel, snapshot.Results);
            WriteResultList(writer, DktProtocolContract.RtpmTcResultListSvid, "TC", DktProtocolContract.RtpmTcResultListLabel, snapshot.Results);
        }

        public void WriteTemperatureObjects(IObjectWriter writer, ProcessSnapshot snapshot)
        {
            if (writer == null) throw new ArgumentNullException("writer");
            if (snapshot == null) throw new ArgumentNullException("snapshot");
            if (snapshot.Temperatures.Count != 17)
                throw new InvalidOperationException("DKT P133S temperature snapshot shape is invalid.");

            WriteTemperatureList(writer, DktProtocolContract.EntrySvListSvid, snapshot, 0, 1, 0, true);
            WriteTemperatureList(writer, DktProtocolContract.EntryPvListSvid, snapshot, 0, 1, 0, false);
            WriteTemperatureList(writer, DktProtocolContract.HeatTopSvListSvid, snapshot, 1, 13, 0, true);
            WriteTemperatureList(writer, DktProtocolContract.HeatTopPvListSvid, snapshot, 1, 13, 0, false);
            WriteTemperatureList(writer, DktProtocolContract.HeatBottomSvListSvid, snapshot, 1, 13, 1, true);
            WriteTemperatureList(writer, DktProtocolContract.HeatBottomPvListSvid, snapshot, 1, 13, 1, false);
            WriteTemperatureList(writer, DktProtocolContract.CoolSvListSvid, snapshot, 14, 3, 0, true);
            WriteTemperatureList(writer, DktProtocolContract.CoolPvListSvid, snapshot, 14, 3, 0, false);
        }

        private static void WriteTemperatureList(IObjectWriter writer, int svid, ProcessSnapshot snapshot,
            int start, int count, int side, bool setPoint)
        {
            writer.BeginObject(svid);
            writer.OpenList(svid);
            writer.AddAscii(svid, DktProtocolContract.GetTemperatureListLabel(svid));
            writer.OpenList(svid);
            for (int index = start; index < start + count; index++)
            {
                var row = snapshot.Temperatures[index];
                var values = setPoint ? row.SetPoints : row.ProcessValues;
                if (values.Count <= side)
                    throw new InvalidOperationException("DKT temperature side is missing.");
                var value = values[side];
                if (double.IsNaN(value) || double.IsInfinity(value))
                    throw new InvalidOperationException("DKT temperature is not finite.");
                var rounded = Math.Round(Math.Max(0, value), MidpointRounding.AwayFromZero);
                if (rounded > uint.MaxValue)
                    throw new InvalidOperationException("DKT temperature is outside U4 range.");
                writer.AddUnsigned4(svid, (uint)rounded);
            }
            writer.CloseList(svid);
            writer.CloseList(svid);
        }

        public static string FormatSecsTime(DateTime value)
        {
            DateTime utc;
            if (value.Kind == DateTimeKind.Utc) utc = value;
            else if (value.Kind == DateTimeKind.Local) utc = value.ToUniversalTime();
            else utc = DateTime.SpecifyKind(value, DateTimeKind.Utc);
            return utc.ToString("yyyyMMddHHmmssff", CultureInfo.InvariantCulture);
        }

        private static void WriteSensorList(IObjectWriter writer, RtpmMonitoringSnapshot snapshot)
        {
            var svid = DktProtocolContract.RtpmSensorListSvid;
            if (snapshot.Sensors.Count > 20)
                throw new InvalidOperationException("DKT supports at most 20 sensors.");
            var sensorNumbers = new HashSet<byte>();
            foreach (var row in snapshot.Sensors)
                if (row == null || row.SensorNumber < 1 || row.SensorNumber > 20 || !sensorNumbers.Add(row.SensorNumber))
                    throw new InvalidOperationException("DKT sensor numbers must be unique and in the range 1..20.");
            writer.BeginObject(svid);
            writer.OpenList(svid);
            writer.AddAscii(svid, DktProtocolContract.RtpmSensorListLabel);
            writer.OpenList(svid);
            foreach (var row in snapshot.Sensors)
            {
                writer.OpenList(svid);
                writer.AddAscii(svid, "T" + row.SensorNumber.ToString(CultureInfo.InvariantCulture));
                writer.AddFloat4(svid, ToFloat4(row.Temperature));
                writer.AddUnsigned1(svid, (byte)row.Quality);
                writer.CloseList(svid);
            }
            writer.CloseList(svid);
            writer.CloseList(svid);
        }

        private static void WriteResultList(IObjectWriter writer, int svid, string source, string label, IList<RtpmResultRow> rows)
        {
            writer.BeginObject(svid);
            writer.OpenList(svid);
            writer.AddAscii(svid, label);
            writer.OpenList(svid);
            var codes = DktProtocolContract.GetRtpmResultColumnCodes();
            foreach (var row in rows)
            {
                if (!string.Equals(row.Source, source, StringComparison.Ordinal)) continue;
                writer.OpenList(svid);
                writer.AddAscii(svid, source + row.Channel.ToString(CultureInfo.InvariantCulture));
                writer.OpenList(svid);
                for (int index = 0; index < DktProtocolContract.RtpmResultValueCount; index++)
                {
                    writer.OpenList(svid);
                    writer.AddAscii(svid, codes[index]);
                    var value = row.Values[index];
                    // Keep the same A/U1/F4 shape even when a result is not available.
                    writer.AddUnsigned1(svid, value.HasValue ? DktProtocolContract.ResultValueValid : DktProtocolContract.ResultValueUnavailable);
                    writer.AddFloat4(svid, value.HasValue ? ToFloat4(value.Value) : 0f);
                    writer.CloseList(svid);
                }
                writer.CloseList(svid);
                writer.CloseList(svid);
            }
            writer.CloseList(svid);
            writer.CloseList(svid);
        }

        private static float ToFloat4(double value)
        {
            if (double.IsNaN(value) || double.IsInfinity(value) || value > float.MaxValue || value < -float.MaxValue)
                throw new InvalidOperationException("DKT SECS value is outside F4 range.");
            return (float)value;
        }
    }
}
