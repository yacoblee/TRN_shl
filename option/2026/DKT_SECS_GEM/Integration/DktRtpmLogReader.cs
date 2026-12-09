using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using DktSecsGem.Models;

namespace DktSecsGem.Integration
{
    public sealed class DktRtpmLogResult
    {
        internal DktRtpmLogResult(string profileName, string error)
        {
            ProfileName = profileName ?? string.Empty;
            Error = error;
            Detail = "RtpmResultFileWaiting";
            FilePath = string.Empty;
            Identity = string.Empty;
            Rows = new List<RtpmResultRow>().AsReadOnly();
        }

        public bool Ready { get; internal set; }
        public string Error { get; internal set; }
        public string Detail { get; internal set; }
        public string FilePath { get; internal set; }
        public string ProfileName { get; private set; }
        public DateTime SavedTimeLocal { get; internal set; }
        public IList<RtpmResultRow> Rows { get; internal set; }
        public string Identity { get; internal set; }
    }

    public sealed class DktRtpmLogReader
    {
        public const int MaximumReadBytes = 128 * 1024;
        private const string TimestampFormat = "yyyy.MM.dd_HH:mm:ss";
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false, true);
        private readonly object _sync = new object();
        private string _previousSample;

        public DktRtpmLogResult Poll(string folder, string profileName, DateTime localDate)
        {
            lock (_sync)
            {
                var result = new DktRtpmLogResult(profileName, string.Empty);
                try
                {
                    if (string.IsNullOrWhiteSpace(folder) || !IsValidProfileName(profileName))
                        return Reject(result, "A data folder and an exact profile name are required.", "RtpmResultFileInvalid");

                    string fileName = localDate.ToString("yyyyMMdd", CultureInfo.InvariantCulture) + "_" + profileName + ".txt";
                    string filePath = Path.GetFullPath(Path.Combine(folder, fileName));
                    result.FilePath = filePath;
                    string sample;
                    var parsed = ReadFile(filePath, profileName, localDate, out sample);
                    return parsed.Ready ? ConfirmStable(parsed, "Exact\n" + sample) : Reject(parsed, parsed.Error);
                }
                catch (DirectoryNotFoundException) { return Reject(result, "The result folder does not exist.", "RtpmResultPathMissing"); }
                catch (IOException) { return Reject(result, "The result file cannot be read yet.", "RtpmResultBusy"); }
                catch (UnauthorizedAccessException) { return Reject(result, "The result file is not readable.", "RtpmResultFileInvalid"); }
                catch (System.Security.SecurityException) { return Reject(result, "The result file is not readable.", "RtpmResultFileInvalid"); }
                catch (ArgumentException) { return Reject(result, "The result path or text is invalid.", "RtpmResultFileInvalid"); }
                catch (NotSupportedException) { return Reject(result, "The result path is invalid.", "RtpmResultFileInvalid"); }
            }
        }

        public DktRtpmLogResult PollLatest(string folder, DateTime localNow)
        {
            lock (_sync)
            {
                var result = new DktRtpmLogResult(string.Empty, string.Empty);
                try
                {
                    if (string.IsNullOrWhiteSpace(folder)) return Reject(result, "A data folder is required.", "RtpmResultPathMissing");
                    var candidates = Discover(folder, localNow.Date);
                    string inventory = Inventory(candidates);
                    var sample = new StringBuilder("Latest\n").Append(inventory);
                    DktRtpmLogResult selected = null;
                    int index = 0;
                    while (index < candidates.Count && selected == null)
                    {
                        DateTime date = candidates[index].Date;
                        bool ambiguous = false;
                        while (index < candidates.Count && candidates[index].Date == date)
                        {
                            var candidate = candidates[index++];
                            string fileSample;
                            var parsed = ReadFile(candidate.Path, candidate.Profile, date, out fileSample);
                            if (!parsed.Ready) return Reject(parsed, parsed.Error);
                            candidate.Sample = fileSample;
                            sample.Append(fileSample).Append('\n');
                            if (parsed.SavedTimeLocal > localNow) continue;
                            if (selected == null || parsed.SavedTimeLocal > selected.SavedTimeLocal)
                            {
                                selected = parsed;
                                ambiguous = false;
                            }
                            else if (parsed.SavedTimeLocal == selected.SavedTimeLocal)
                            {
                                ambiguous = true;
                            }
                        }
                        if (ambiguous) return Reject(result, "The latest saved time belongs to more than one profile.", "RtpmResultFileInvalid");
                    }
                    if (selected == null) return Reject(result, "No saved result at or before the requested time exists.");
                    if (!string.Equals(inventory, Inventory(Discover(folder, localNow.Date)), StringComparison.Ordinal))
                        return Reject(result, "The result file list is changing.", "RtpmResultBusy");
                    foreach (var candidate in candidates)
                    {
                        if (candidate.Sample == null) continue;
                        var current = new FileInfo(candidate.Path);
                        current.Refresh();
                        if (!current.Exists || !candidate.Sample.StartsWith(candidate.Path + "\n" +
                            current.Length.ToString(CultureInfo.InvariantCulture) + "\n" +
                            current.LastWriteTimeUtc.Ticks.ToString(CultureInfo.InvariantCulture) + "\n", StringComparison.Ordinal))
                            return Reject(result, "The result file is changing.", "RtpmResultBusy");
                    }
                    sample.Append("Selected\n").Append(selected.FilePath).Append('\n').Append(selected.Identity);
                    return ConfirmStable(selected, sample.ToString());
                }
                catch (DirectoryNotFoundException) { return Reject(result, "The result folder does not exist.", "RtpmResultPathMissing"); }
                catch (IOException) { return Reject(result, "The result files cannot be read yet.", "RtpmResultBusy"); }
                catch (UnauthorizedAccessException) { return Reject(result, "The result folder or file is not readable.", "RtpmResultFileInvalid"); }
                catch (System.Security.SecurityException) { return Reject(result, "The result folder or file is not readable.", "RtpmResultFileInvalid"); }
                catch (ArgumentException) { return Reject(result, "The result path or text is invalid.", "RtpmResultFileInvalid"); }
                catch (NotSupportedException) { return Reject(result, "The result path is invalid.", "RtpmResultFileInvalid"); }
            }
        }

        private sealed class Candidate
        {
            public string Path;
            public string Profile;
            public DateTime Date;
            public string Sample;
        }

        private static List<Candidate> Discover(string folder, DateTime latestDate)
        {
            var candidates = new List<Candidate>();
            foreach (string path in Directory.EnumerateFiles(Path.GetFullPath(folder), "*.txt", SearchOption.TopDirectoryOnly))
            {
                string name = Path.GetFileName(path);
                DateTime date;
                if (name.Length < 14 || name[8] != '_' ||
                    !name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ||
                    !DateTime.TryParseExact(name.Substring(0, 8), "yyyyMMdd", CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out date) || date > latestDate) continue;
                string profile = name.Substring(9, name.Length - 13);
                if (IsValidProfileName(profile)) candidates.Add(new Candidate { Path = path, Profile = profile, Date = date });
            }
            candidates.Sort((left, right) => left.Date == right.Date ?
                StringComparer.Ordinal.Compare(left.Path, right.Path) : right.Date.CompareTo(left.Date));
            return candidates;
        }

        private static string Inventory(IEnumerable<Candidate> candidates)
        {
            var text = new StringBuilder();
            foreach (var candidate in candidates) text.Append(candidate.Path).Append('\n');
            return text.ToString();
        }

        private static DktRtpmLogResult ReadFile(string path, string profileName, DateTime date, out string sample)
        {
            sample = null;
            var result = new DktRtpmLogResult(profileName, "The result file is changing.") { FilePath = path, Detail = "RtpmResultBusy" };
            var before = new FileInfo(path);
            before.Refresh();
            if (!before.Exists)
            {
                result.Error = "The specified result file does not exist.";
                result.Detail = "RtpmResultFileWaiting";
                return result;
            }
            long length = before.Length;
            long modified = before.LastWriteTimeUtc.Ticks;
            int count = (int)Math.Min(length, MaximumReadBytes);
            var bytes = new byte[count];
            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
            {
                if (stream.Length != length) return result;
                int offset = 0;
                while (offset < count)
                {
                    int read = stream.Read(bytes, offset, count - offset);
                    if (read == 0) return result;
                    offset += read;
                }
                if (stream.Length != length) return result;
            }
            var after = new FileInfo(path);
            after.Refresh();
            if (!after.Exists || after.Length != length || after.LastWriteTimeUtc.Ticks != modified) return result;
            DktRtpmLogResult parsed;
            TryParseLatest(Utf8.GetString(bytes), profileName, date, length <= count, out parsed);
            parsed.FilePath = path;
            if (parsed.Ready)
                sample = path + "\n" + length.ToString(CultureInfo.InvariantCulture) + "\n" +
                    modified.ToString(CultureInfo.InvariantCulture) + "\n" + parsed.Identity;
            return parsed;
        }

        private DktRtpmLogResult ConfirmStable(DktRtpmLogResult parsed, string sample)
        {
            bool stable = string.Equals(_previousSample, sample, StringComparison.Ordinal);
            _previousSample = sample;
            // A complete row is not a writer completion marker; the next observation must agree.
            return stable ? parsed : new DktRtpmLogResult(parsed.ProfileName, "Waiting for a stable saved result.")
                { FilePath = parsed.FilePath, Detail = "RtpmResultBusy" };
        }

        public static bool TryParseLatest(string content, string profileName, DateTime localDate, out DktRtpmLogResult result)
        {
            return TryParseLatest(content, profileName, localDate, true, out result);
        }

        private static bool TryParseLatest(string content, string profileName, DateTime localDate, bool completeFile,
            out DktRtpmLogResult result)
        {
            result = new DktRtpmLogResult(profileName, "The latest saved result is incomplete or invalid.") { Detail = "RtpmResultFileInvalid" };
            if (string.IsNullOrEmpty(content) || !IsValidProfileName(profileName)) return false;
            if (content[0] == '\uFEFF') content = content.Substring(1);
            var rows = new List<RtpmResultRow>();
            var channels = new HashSet<byte>();
            var canonical = new StringBuilder(profileName).Append('\n');
            DateTime savedTime = default(DateTime);
            bool ended = completeFile;
            bool trailingBlanks = false;
            using (var reader = new StringReader(content))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line.Length == 0 && rows.Count > 0) { trailingBlanks = true; continue; }
                    if (trailingBlanks) return false;
                    string[] fields = line.Split(new[] { '\t' }, StringSplitOptions.None);
                    DateTime rowTime;
                    if (fields.Length < 2 || !DateTime.TryParseExact(fields[0], TimestampFormat, CultureInfo.InvariantCulture,
                        DateTimeStyles.None, out rowTime) || rowTime.Date != localDate.Date) return false;

                    if (rows.Count > 0 && rowTime != savedTime)
                    {
                        if (rowTime > savedTime) return false;
                        ended = true;
                        break;
                    }
                    if (fields.Length != 19 || fields[18].Length != 0) return false;
                    byte channel;
                    if (!fields[1].StartsWith("TC ", StringComparison.Ordinal) ||
                        !byte.TryParse(fields[1].Substring(3), NumberStyles.None, CultureInfo.InvariantCulture, out channel) ||
                        channel < 1 || channel > 12 || !channels.Add(channel)) return false;

                    var values = new double?[16];
                    for (int index = 0; index < values.Length; index++)
                    {
                        string text = fields[index + 2].Trim();
                        // Saved RTPM cells use NA, NaN or the localized OverRange label for unavailable results.
                        if (text.Length == 0 ||
                            string.Equals(text, "NA", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(text, "NaN", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(text, "OverRange", StringComparison.OrdinalIgnoreCase) ||
                            string.Equals(text, "\uBC94\uC704\uCD08\uACFC", StringComparison.Ordinal)) continue;
                        double value;
                        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ||
                            double.IsNaN(value) || double.IsInfinity(value) || Math.Abs(value) > float.MaxValue) return false;
                        values[index] = value;
                    }
                    savedTime = rowTime;
                    rows.Add(new RtpmResultRow("TC", channel, values));
                    canonical.Append(line).Append('\n');
                }
            }
            if (!ended || rows.Count == 0) return false;
            using (var sha = SHA256.Create())
                result.Identity = BitConverter.ToString(sha.ComputeHash(Utf8.GetBytes(canonical.ToString()))).Replace("-", string.Empty);
            result.SavedTimeLocal = DateTime.SpecifyKind(savedTime, DateTimeKind.Local);
            result.Rows = rows.AsReadOnly();
            result.Error = string.Empty;
            result.Detail = "RtpmResultReady";
            result.Ready = true;
            return true;
        }

        private DktRtpmLogResult Reject(DktRtpmLogResult result, string error, string detail = null)
        {
            _previousSample = null;
            result.Ready = false;
            result.Error = error;
            if (detail != null) result.Detail = detail;
            return result;
        }

        private static bool IsValidProfileName(string profileName)
        {
            return !string.IsNullOrWhiteSpace(profileName) && profileName == profileName.Trim() &&
                profileName.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
        }
    }
}
