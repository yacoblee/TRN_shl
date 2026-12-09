using System;
using System.Collections.Generic;

namespace DktSecsGem.Contract
{
    public sealed class DktSvidDefinition
    {
        public DktSvidDefinition(int id, string name, string unit, string format)
        {
            Id = id;
            Name = name;
            Unit = unit;
            Format = format;
        }

        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Unit { get; private set; }
        public string Format { get; private set; }
    }

    /// <summary>DKT TRN III-P133S monitoring-only CEID/RPTID/VID contract.</summary>
    public static class DktProtocolContract
    {
        public const int ControlOfflineCeid = 1000;
        public const int ControlOnlineLocalCeid = 1001;
        public const int EquipmentStateChangedCeid = 1003;
        public const int AlarmSetClearCeid = 1004;
        public const int PeriodicCeid = 1100;

        public const int ContextReportId = 1100;
        public const int TemperatureReportId = 1101;
        public const int ProcessReportId = 1102;
        public const int RtpmReportId = 1103;

        public const int RtpmSpecStateSvid = 6020;
        public const int RtpmMaximumPwiSvid = 6021;
        public const int RtpmDataReadySvid = 6022;
        public const int RtpmResultTimeSvid = 6023;
        public const int RtpmResultSequenceSvid = 6024;
        public const int RtpmQualitySvid = 6025;
        public const int RtpmProfileNameSvid = 6026;
        public const int RtpmSensorListSvid = 6100;
        public const int RtpmChMetricBaseSvid = 6110;
        public const int RtpmTcMetricBaseSvid = 6120;
        public const int RtpmChResultListSvid = 6110;
        public const int RtpmTcResultListSvid = 6120;
        public const int RtpmResultValueCount = 16;
        public const string RtpmSensorListLabel = "RTPM_SENSOR_TEMPERATURE";
        public const string RtpmChResultListLabel = "RTPM_CH_REFERENCE_RESULT";
        public const string RtpmTcResultListLabel = "RTPM_TC_CALCULATED_RESULT";
        public const byte ResultValueUnavailable = 0;
        public const byte ResultValueValid = 1;

        public const int EntrySvListSvid = 2200;
        public const int EntryPvListSvid = 2201;
        public const int HeatTopSvListSvid = 2210;
        public const int HeatTopPvListSvid = 2211;
        public const int HeatBottomSvListSvid = 2220;
        public const int HeatBottomPvListSvid = 2221;
        public const int CoolSvListSvid = 2230;
        public const int CoolPvListSvid = 2231;

        public const byte StrictOneWayHcack = 1;
        public const string ObjectFormat = "OBJECT";
        public const string ContractVersion = "DKT-1.1";
        public static readonly TimeSpan DefaultPublishInterval = TimeSpan.FromSeconds(60);

        private static readonly int[] ContextSvids = { 1000, 1001, 1010, 1011, 1002, 1003, 1004 };
        private static readonly int[] TemperatureSvids = BuildTemperatureSvids();
        private static readonly int[] ProcessSvids = { 3000, 3001, 3020, 3021, 4000, 4001, 4002, 4003, 4100, 4101, 4102, 4103 };
        private static readonly int[] RtpmSvids = BuildRtpmSvids();
        private static readonly DktSvidDefinition[] Definitions = BuildDefinitions();
        private static readonly string[] RtpmResultColumnCodes =
        {
            "SOAK_RISING_TIME", "SOAK_RISING_PWI", "SOAK_RISING_SLOPE",
            "SOAK_TIME", "SOAK_PWI", "SOAK_SLOPE",
            "RAMP_UP_TIME", "RAMP_UP_PWI", "RAMP_UP_SLOPE",
            "REFLOW_TIME", "REFLOW_PWI", "PEAK_TEMPERATURE", "PEAK_PWI",
            "COOL_DOWN_TIME", "COOLING_PWI", "COOLING_SLOPE"
        };

        public static IList<int> GetContextReportSvids() { return ReadOnly(ContextSvids); }
        public static IList<int> GetTemperatureReportSvids() { return ReadOnly(TemperatureSvids); }
        public static IList<int> GetProcessReportSvids() { return ReadOnly(ProcessSvids); }
        public static IList<int> GetRtpmReportSvids() { return ReadOnly(RtpmSvids); }
        public static IList<DktSvidDefinition> GetSvidDefinitions() { return Array.AsReadOnly((DktSvidDefinition[])Definitions.Clone()); }
        public static IList<string> GetRtpmResultColumnCodes() { return Array.AsReadOnly((string[])RtpmResultColumnCodes.Clone()); }

        public static string GetTemperatureListLabel(int svid)
        {
            switch (svid)
            {
                case EntrySvListSvid: return "ENTRY_SV";
                case EntryPvListSvid: return "ENTRY_PV";
                case HeatTopSvListSvid: return "HEAT_TOP_SV";
                case HeatTopPvListSvid: return "HEAT_TOP_PV";
                case HeatBottomSvListSvid: return "HEAT_BOTTOM_SV";
                case HeatBottomPvListSvid: return "HEAT_BOTTOM_PV";
                case CoolSvListSvid: return "COOL_SV";
                case CoolPvListSvid: return "COOL_PV";
                default: throw new ArgumentOutOfRangeException("svid", "Unknown DKT temperature list.");
            }
        }

        private static IList<int> ReadOnly(int[] values) { return Array.AsReadOnly((int[])values.Clone()); }

        private static int[] BuildTemperatureSvids()
        {
            return new[]
            {
                EntrySvListSvid, EntryPvListSvid,
                HeatTopSvListSvid, HeatTopPvListSvid,
                HeatBottomSvListSvid, HeatBottomPvListSvid,
                CoolSvListSvid, CoolPvListSvid
            };
        }

        private static int[] BuildRtpmSvids()
        {
            return new[] { 6020, 6021, 6022, 6023, 6024, 6025, 6026, 6100, RtpmChResultListSvid, RtpmTcResultListSvid };
        }

        private static DktSvidDefinition[] BuildDefinitions()
        {
            var result = new List<DktSvidDefinition>
            {
                D(1000, "CONTROL STATUS", "", "U4"), D(1001, "EQP STATUS", "", "U4"),
                D(1002, "ALCD", "", "B"), D(1003, "ALID", "", "U4"), D(1004, "ALTX", "", "A"),
                D(1010, "CURRENT RECIPE ID", "", "A"), D(1011, "CURRENT JOB NAME", "", "A"),
                D(2000, "ENTRY ZONE TEMP SV", "degC", "U4"), D(2100, "ENTRY ZONE TEMP PV", "degC", "U4")
            };
            for (int zone = 1; zone <= 13; zone++)
            {
                string suffix = zone.ToString("00");
                result.Add(D(2009 + zone, "HEAT TOP ZONE TEMP SV " + suffix, "degC", "U4"));
                result.Add(D(2029 + zone, "HEAT BOT ZONE TEMP SV " + suffix, "degC", "U4"));
                result.Add(D(2109 + zone, "HEAT TOP ZONE TEMP PV " + suffix, "degC", "U4"));
                result.Add(D(2129 + zone, "HEAT BOT ZONE TEMP PV " + suffix, "degC", "U4"));
            }
            for (int zone = 1; zone <= 3; zone++)
            {
                string suffix = zone.ToString("00");
                result.Add(D(2049 + zone, "COOL ZONE TEMP SV " + suffix, "degC", "U4"));
                result.Add(D(2149 + zone, "COOL ZONE TEMP PV " + suffix, "degC", "U4"));
            }
            result.Add(D(EntrySvListSvid, "ENTRY ZONE TEMP SV LIST", "degC", ObjectFormat));
            result.Add(D(EntryPvListSvid, "ENTRY ZONE TEMP PV LIST", "degC", ObjectFormat));
            result.Add(D(HeatTopSvListSvid, "HEAT TOP ZONE TEMP SV LIST", "degC", ObjectFormat));
            result.Add(D(HeatTopPvListSvid, "HEAT TOP ZONE TEMP PV LIST", "degC", ObjectFormat));
            result.Add(D(HeatBottomSvListSvid, "HEAT BOT ZONE TEMP SV LIST", "degC", ObjectFormat));
            result.Add(D(HeatBottomPvListSvid, "HEAT BOT ZONE TEMP PV LIST", "degC", ObjectFormat));
            result.Add(D(CoolSvListSvid, "COOL ZONE TEMP SV LIST", "degC", ObjectFormat));
            result.Add(D(CoolPvListSvid, "COOL ZONE TEMP PV LIST", "degC", ObjectFormat));
            result.Add(D(3000, "CONVEYOR SPEED SV", "mm/min", "F4"));
            result.Add(D(3001, "CONVEYOR SPEED PV", "mm/min", "F4"));
            result.Add(D(3020, "N2 / O2 PPM SV", "ppm", "U4"));
            result.Add(D(3021, "N2 / O2 PPM PV", "ppm", "U4"));
            for (int group = 1; group <= 4; group++) result.Add(D(3999 + group, "BLOWER GROUP " + group + " SPEED SV", "Hz", "U4"));
            for (int group = 1; group <= 4; group++) result.Add(D(4099 + group, "BLOWER GROUP " + group + " SPEED PV", "Hz", "U4"));
            result.Add(D(6020, "RTPM SPEC STATE", "", "U1"));
            result.Add(D(6021, "RTPM MAX SIGNED PWI", "%", "F4"));
            result.Add(D(6022, "RTPM PROFILE DATA READY", "", "U1"));
            result.Add(D(6023, "RTPM RESULT TIME", "", "A"));
            result.Add(D(6024, "RTPM RESULT SEQ", "", "U4"));
            result.Add(D(6025, "RTPM DATA QUALITY", "", "U1"));
            result.Add(D(6026, "RTPM PROFILE NAME", "", "A"));
            result.Add(D(6100, "RTPM SENSOR LIST", "degC", ObjectFormat));
            result.Add(D(RtpmChResultListSvid, "RTPM CH RESULT LIST", "", ObjectFormat));
            result.Add(D(RtpmTcResultListSvid, "RTPM TC RESULT LIST", "", ObjectFormat));
            return result.ToArray();
        }

        private static DktSvidDefinition D(int id, string name, string unit, string format)
        {
            return new DktSvidDefinition(id, name, unit, format);
        }
    }

    public sealed class RemoteCommandRejection
    {
        public RemoteCommandRejection(string command) { Command = command ?? string.Empty; Hcack = DktProtocolContract.StrictOneWayHcack; }
        public string Command { get; private set; }
        public byte Hcack { get; private set; }
        public int ParameterAckCount { get { return 0; } }
    }

    public static class StrictOneWayRemoteCommandPolicy
    {
        public static RemoteCommandRejection Reject(string command) { return new RemoteCommandRejection(command); }
    }
}
