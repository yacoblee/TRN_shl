using System;
using System.Collections.Generic;
using System.Globalization;
using DktSecsGem.Models;
using TsmReference;

namespace DktSecsGem.Integration
{
    /// <summary>
    /// Reads the live Reflow IPV model and rearranges it into the DKT P133S
    /// document order. Configuration mismatches fail closed; missing channels
    /// are never padded with normal-looking zero values.
    /// </summary>
    public sealed class ReflowProcessSnapshotSource : IDktProcessSnapshotSource, IDktEquipmentContextSource
    {
        private const int RequiredHeatZones = 13;
        private const int RequiredEntryZones = 1;
        private const int RequiredCoolZones = 3;
        private const int RequiredBlowerGroups = 4;

        private readonly IRF _reflow;

        public ReflowProcessSnapshotSource(IRF reflow)
        {
            if (reflow == null)
                throw new ArgumentNullException("reflow");

            _reflow = reflow;
        }

        public ReflowProcessSnapshotSource(IRF reflow, string equipmentId)
            : this(reflow)
        {
        }

        public ProcessSnapshot CaptureProcessSnapshot(DateTime utcNow)
        {
            var pv = _reflow.Pv;
            ValidateConfiguration(pv);

            var temperatures = new List<ProcessTemperature>(17)
            {
                new ProcessTemperature(
                    "ENTRY",
                    new[] { Read(pv.TmpSv, pv.IdxEZ, "Entry SP") },
                    new[] { Read(pv.TmpPv, pv.IdxEZ, "Entry PV") })
            };

            for (int zone = 0; zone < RequiredHeatZones; zone++)
            {
                var topIndex = zone * 2;
                var bottomIndex = topIndex + 1;
                temperatures.Add(new ProcessTemperature(
                    "H" + (zone + 1).ToString("00", CultureInfo.InvariantCulture),
                    new[]
                    {
                        Read(pv.TmpSv, topIndex, "Heat Top SP"),
                        Read(pv.TmpSv, bottomIndex, "Heat Bottom SP")
                    },
                    new[]
                    {
                        Read(pv.TmpPv, topIndex, "Heat Top PV"),
                        Read(pv.TmpPv, bottomIndex, "Heat Bottom PV")
                    }));
            }

            for (int zone = 0; zone < RequiredCoolZones; zone++)
            {
                var index = pv.IdxCZ + zone;
                temperatures.Add(new ProcessTemperature(
                    "C" + (zone + 1).ToString("00", CultureInfo.InvariantCulture),
                    new[] { Read(pv.TmpSv, index, "Cooling SP") },
                    new[] { Read(pv.TmpPv, index, "Cooling PV") }));
            }

            var blowers = new List<BlowerGroupSnapshot>(RequiredBlowerGroups);
            for (int group = 0; group < RequiredBlowerGroups; group++)
            {
                blowers.Add(new BlowerGroupSnapshot(
                    (byte)(group + 1),
                    ReadBlowerHz(pv, pv.BmsSv, group, "Blower SP"),
                    ReadBlowerHz(pv, pv.BmsPv, group, "Blower PV")));
            }

            return new ProcessSnapshot(
                string.Empty,
                pv.JobNameNoExt,
                utcNow,
                0,
                DktDataQuality.Good,
                GetEquipmentState(pv),
                temperatures,
                new ProcessValuePair(
                    ReadConveyorMmPerMinute(pv, pv.CvsSvConverted, 0, "Conveyor SP"),
                    ReadConveyorMmPerMinute(pv, pv.CvsPvConverted, 0, "Conveyor PV")),
                new ProcessValuePair(pv.AirSv, pv.AirPv),
                blowers);
        }

        public ProcessSnapshot CaptureEquipmentContext(DateTime utcNow)
        {
            var pv = _reflow.Pv;
            if (pv == null)
                throw new InvalidOperationException("Reflow IPV is not available.");

            return new ProcessSnapshot(
                string.Empty,
                pv.JobNameNoExt,
                utcNow,
                0,
                DktDataQuality.Invalid,
                GetEquipmentState(pv),
                null,
                null,
                null,
                null);
        }

        private static void ValidateConfiguration(IPV pv)
        {
            string error;
            if (!TryValidateConfiguration(pv, out error))
                throw new InvalidOperationException(error);
        }

        public static bool TryValidateConfiguration(IPV pv, out string error)
        {
            if (pv == null)
            {
                error = "Reflow IPV is not available.";
                return false;
            }
            if (pv.HeatZoneCount != RequiredHeatZones ||
                pv.EntrZoneCount != RequiredEntryZones ||
                pv.CoolZoneCount != RequiredCoolZones ||
                !pv.UseEZ ||
                !pv.UseCZ ||
                pv.UseHZTopOnly)
            {
                error = "DKT requires Entry 1, Heating 13 Top/Bottom, and Cooling 3 configuration.";
                return false;
            }
            if (pv.BmsSv == null || pv.BmsPv == null ||
                pv.BmsSv.Length < RequiredBlowerGroups || pv.BmsPv.Length < RequiredBlowerGroups ||
                pv.BmsNames == null || pv.BmsNames.Length < RequiredBlowerGroups)
            {
                error = "DKT requires four mapped blower groups.";
                return false;
            }
            for (var group = 0; group < RequiredBlowerGroups; group++)
            {
                if (string.IsNullOrWhiteSpace(pv.BmsNames[group]))
                {
                    error = "DKT requires four mapped blower groups.";
                    return false;
                }
            }

            error = string.Empty;
            return true;
        }

        private static DktEquipmentState GetEquipmentState(IPV pv)
        {
            return pv.IsAlarmed
                ? DktEquipmentState.Down
                : pv.IsAutoRun
                    ? DktEquipmentState.Run
                    : DktEquipmentState.Idle;
        }

        private static double Read(float[] values, int index, string field)
        {
            if (values == null || index < 0 || index >= values.Length)
                throw new InvalidOperationException(field + " is not available at index " + index + ".");
            if (float.IsNaN(values[index]) || float.IsInfinity(values[index]))
                throw new InvalidOperationException(field + " is not finite at index " + index + ".");
            return values[index];
        }

        private static double ReadConveyorMmPerMinute(IPV pv, float[] values, int index, string field)
        {
            var displayValue = Read(values, index, field);
            return (double)pv.ConvertCvsUnitToMM((decimal)displayValue);
        }

        private static double ReadBlowerHz(IPV pv, float[] values, int index, string field)
        {
            var displayValue = Read(values, index, field);
            // Reflow's converter returns hundredths of Hz (25 Hz -> 2500).
            return (double)(pv.ConvertBmsUnitToHZ((decimal)displayValue) / 100m);
        }
    }
}
