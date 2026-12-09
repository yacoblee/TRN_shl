using System;
using System.Collections.Generic;
using System.Linq;
using DktSecsGem.Contract;

namespace DktSecsGem.Gem
{
    public static class DktReportDefinition
    {
        private static readonly string[] RequiredLines =
        {
            ReportLine(DktProtocolContract.ContextReportId, DktProtocolContract.GetContextReportSvids()),
            ReportLine(DktProtocolContract.TemperatureReportId, DktProtocolContract.GetTemperatureReportSvids()),
            ReportLine(DktProtocolContract.ProcessReportId, DktProtocolContract.GetProcessReportSvids()),
            ReportLine(DktProtocolContract.RtpmReportId, DktProtocolContract.GetRtpmReportSvids()),
            "EVENT[1000]=1100,",
            "EVENT[1001]=1100,",
            "EVENT[1003]=1100,",
            "EVENT[1004]=1100,",
            "EVENT[1100]=1100,1101,1102,1103,"
        };

        public static string BuildMinimal()
        {
            return string.Join(Environment.NewLine, RequiredLines) + Environment.NewLine +
                "CEID_DISABLED=" + Environment.NewLine + "ALID_DISABLED=" + Environment.NewLine +
                "SPOOLING_MSG=" + Environment.NewLine + "DATAID=0" + Environment.NewLine;
        }

        public static string Merge(string current)
        {
            if (string.IsNullOrWhiteSpace(current)) return BuildMinimal();
            var lines = new List<string>(current.Replace("\r\n", "\n").Replace("\r", "\n").Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries));
            var requiredPrefixes = RequiredLines
                .Select(required => required.Substring(0, required.IndexOf('=') + 1))
                .ToArray();
            lines.RemoveAll(line => requiredPrefixes.Any(prefix =>
                line.TrimStart().StartsWith(prefix, StringComparison.OrdinalIgnoreCase)));

            var insertionIndex = lines.FindIndex(line =>
                line.TrimStart().StartsWith("DATAID=", StringComparison.OrdinalIgnoreCase));
            if (insertionIndex < 0) insertionIndex = lines.Count;
            lines.InsertRange(insertionIndex, RequiredLines);
            return string.Join(Environment.NewLine, lines) + Environment.NewLine;
        }

        public static bool ContainsRequiredMapping(string contents)
        {
            if (string.IsNullOrWhiteSpace(contents)) return false;
            var lines = new HashSet<string>(contents.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n').Select(x => x.Trim()), StringComparer.OrdinalIgnoreCase);
            return RequiredLines.All(lines.Contains);
        }

        private static string ReportLine(int rptid, IEnumerable<int> svids)
        {
            return "REPORT[" + rptid + "]=" + string.Join(",", svids) + ",";
        }

    }
}
