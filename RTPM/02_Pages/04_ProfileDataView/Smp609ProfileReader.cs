using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace RTPM.RunProfile
{
    /// <summary>
    /// SMP609 원본 파일의 온도만 읽는 독립 리더. UI, 장비 통신, 피크 정렬 및 MOVE 처리를 하지 않는다.
    /// GJX/RFX 구조는 RTPM PROFILE의 SProfilerProfileFile/ProfilerDataParser 읽기 규칙을 따른다.
    /// </summary>
    internal static class Smp609ProfileReader
    {
        private const int RfxBlockBytes = 17010;
        private const char GroupSeparator = (char)0x1d;
        private const char RecordSeparator = (char)0x1e;

        internal static bool TryLoad(string filename, int capacity, out List<double>[] channels,
            out double samplingTime, out string error)
        {
            channels = null;
            samplingTime = 0d;
            error = string.Empty;
            try
            {
                if (capacity < 1 || capacity > 16)
                    throw new InvalidDataException("프로파일 채널 용량은 1~16이어야 합니다.");
                string extension = Path.GetExtension(filename ?? string.Empty).ToLowerInvariant();
                if (extension != ".gjx" && extension != ".rfx" && extension != ".csv" && extension != ".txt")
                    throw new InvalidDataException("SMP609는 CSV, TXT, GJX, RFX 파일만 가져올 수 있습니다.");
                if (!File.Exists(filename))
                    throw new FileNotFoundException("SMP609 프로파일 파일을 찾을 수 없습니다.");

                List<double>[] parsed;
                double interval;
                if (extension == ".gjx")
                    parsed = ReadGjx(filename, capacity, out interval);
                else if (extension == ".rfx")
                    parsed = ReadRfx(filename, capacity, out interval);
                else
                    parsed = ReadText(ReadLines(filename), capacity, out interval);

                if (!IsPositive(interval) || !parsed.Any(x => x != null && x.Count > 0))
                    throw new InvalidDataException("측정 데이터 또는 샘플링 간격이 올바르지 않습니다.");
                channels = parsed;
                samplingTime = interval;
                return true;
            }
            catch (Exception ex)
            {
                error = "SMP609 프로파일을 읽지 못했습니다: " + ex.Message;
                return false;
            }
        }

        private static List<double>[] ReadGjx(string filename, int capacity, out double samplingTime)
        {
            var text = new StringBuilder();
            using (var stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.Read))
            using (var reader = new BinaryReader(stream, new UTF8Encoding(false, true)))
            {
                while (stream.Position < stream.Length)
                    text.Append(reader.ReadString());
            }
            string data = text.ToString();
            int bodyStart = data.IndexOf((char)2);
            if (data.Length == 0 || data[0] != (char)1 || bodyStart <= 1)
                throw new InvalidDataException("GJX 헤더/본문 구분자가 올바르지 않습니다.");
            string[] header = data.Substring(1, bodyStart - 1).Split(RecordSeparator)[0].Split(GroupSeparator);
            if (header.Length < 10)
                throw new InvalidDataException("GJX 헤더 필드가 부족합니다.");
            int count = ReadInteger(header[3], "GJX 채널 수");
            if (count < 1 || count > capacity)
                throw new InvalidDataException("GJX 채널 수가 입력 채널 용량을 벗어납니다.");
            samplingTime = ReadNumber(header[7], "GJX 샘플링 간격") / 100d;
            if (!IsPositive(samplingTime))
                throw new InvalidDataException("GJX 샘플링 간격이 올바르지 않습니다.");
            var channels = CreateChannels(capacity, Enumerable.Range(0, count));
            string[] rows = data.Substring(bodyStart + 1).Split(RecordSeparator);
            foreach (string rawRow in rows)
            {
                string row = rawRow.Trim('\r', '\n', ' ', '\t', (char)3, (char)4);
                if (row.Length == 0) continue;
                string[] fields = row.Split(GroupSeparator);
                if (fields.Length < 8 + count)
                    throw new InvalidDataException("GJX 측정 행의 온도 열이 부족합니다.");
                ReadInteger(fields[0], "GJX 페이지 번호");
                ReadInteger(fields[1], "GJX 작업 번호");
                if (ReadInteger(fields[2], "GJX 샘플 번호") < 0)
                    throw new InvalidDataException("GJX 샘플 번호는 음수일 수 없습니다.");
                // 3~7번 열은 배터리/내부온도/GX/GZ이다. CH1은 항상 8번 열부터 시작한다.
                for (int ch = 0; ch < count; ch++)
                    channels[ch].Add(ReadNumber(fields[8 + ch], "GJX CH" + (ch + 1)));
            }
            return channels;
        }

        private static List<double>[] ReadText(string[] lines, int capacity, out double samplingTime)
        {
            int graph = Array.FindIndex(lines, x => x.Trim().Equals("[Graph]", StringComparison.OrdinalIgnoreCase));
            if (graph >= 0)
                return ReadGraph(lines, graph, capacity, out samplingTime);

            int headerIndex = -1;
            string[] header = null;
            bool easy = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string[] fields = SplitFields(lines[i]);
                bool easyHeader = fields.Length >= 3 && Equal(fields[0], "Sample") && Equal(fields[1], "Sec");
                bool sprofilerHeader = FindColumn(fields, "Sampling data", "cntWork") >= 0 &&
                    FindColumn(fields, "Tims(sec)", "Time(sec)", "Time(s)", "Sec", "timeWork") >= 0;
                if (easyHeader || sprofilerHeader)
                {
                    headerIndex = i;
                    header = fields;
                    easy = easyHeader;
                    break;
                }
            }
            if (headerIndex < 0)
                throw new InvalidDataException("Sampling data 또는 Sample/Sec/CH 헤더를 찾지 못했습니다.");
            var columns = ReadChannelColumns(header, capacity);
            int timeColumn = FindColumn(header, "Tims(sec)", "Time(sec)", "Time(s)", "Sec", "timeWork");
            int sampleColumn = FindColumn(header, "Sampling No", "Sample No", "Sample", "cntS");
            if (sampleColumn < 0 && FindColumn(header, "cntWork") >= 0)
                sampleColumn = FindColumn(header, "cntReal");
            if (timeColumn < 0 || sampleColumn < 0)
                throw new InvalidDataException("측정 시간 또는 샘플 번호 열이 없습니다.");
            var result = CreateChannels(capacity, columns.Select(x => x.Value));
            var times = new List<double>();
            for (int i = headerIndex + 1; i < lines.Length; i++)
            {
                string[] fields = SplitFields(lines[i]);
                if (fields.All(string.IsNullOrWhiteSpace)) continue;
                if (fields.Length <= Math.Max(timeColumn, sampleColumn))
                    throw new InvalidDataException("측정 행의 시간/번호 열이 부족합니다: " + (i + 1));
                if (ReadInteger(fields[sampleColumn], "샘플 번호") < 0)
                    throw new InvalidDataException("샘플 번호는 음수일 수 없습니다.");
                double seconds = ReadNumber(fields[timeColumn], "측정 시간");
                if (seconds < 0 || (times.Count > 0 && seconds <= times[times.Count - 1]))
                    throw new InvalidDataException("측정 시간은 음수가 아닌 증가 값이어야 합니다: " + (i + 1));
                AppendRow(result, columns, fields, i + 1);
                times.Add(seconds);
            }

            // EasyProfiler의 목표 샘플 수 이후 0 채움만 기존 리더와 동일하게 제거한다.
            // 실제 선언 수와 행 수가 같으면 0도 측정값이므로 보존한다.
            double? declared = ReadHeaderNumber(lines.Take(headerIndex), "Total Samples");
            if (easy && (!declared.HasValue || declared.Value != times.Count))
            {
                while (times.Count > 0 && columns.All(x => Math.Abs(result[x.Value][times.Count - 1]) < 0.000001d))
                {
                    foreach (var column in columns) result[column.Value].RemoveAt(times.Count - 1);
                    times.RemoveAt(times.Count - 1);
                }
            }
            // SMP609 CSV는 Sampling Time(sec) 메타데이터가 50이어도 실제 행은 0,0.5,1...이다.
            // 헤더 숫자를 초로 간주하거나 일괄 /100 하지 않고 실제 시간 차이를 우선한다.
            samplingTime = times.Count > 1 ? times[1] - times[0] : 0.5d;
            return result;
        }

        private static List<double>[] ReadGraph(string[] lines, int graphIndex, int capacity, out double samplingTime)
        {
            double? declared = ReadHeaderNumber(lines.Take(graphIndex), "SamplingTime");
            if (!declared.HasValue || !IsPositive(declared.Value))
                throw new InvalidDataException("[Graph] 파일에 유효한 SamplingTime이 없습니다.");
            samplingTime = declared.Value;
            int headerIndex = graphIndex + 1;
            while (headerIndex < lines.Length && string.IsNullOrWhiteSpace(lines[headerIndex])) headerIndex++;
            if (headerIndex >= lines.Length)
                throw new InvalidDataException("[Graph] CH 헤더가 없습니다.");
            var columns = ReadChannelColumns(SplitFields(lines[headerIndex]), capacity);
            var result = CreateChannels(capacity, columns.Select(x => x.Value));
            for (int i = headerIndex + 1; i < lines.Length; i++)
            {
                if (lines[i].TrimStart().StartsWith("[")) break;
                string[] fields = SplitFields(lines[i]);
                if (fields.All(string.IsNullOrWhiteSpace)) continue;
                AppendRow(result, columns, fields, i + 1);
            }
            return result;
        }

        private static List<KeyValuePair<int, int>> ReadChannelColumns(string[] header, int capacity)
        {
            var columns = new List<KeyValuePair<int, int>>();
            for (int i = 0; i < header.Length; i++)
            {
                string name = header[i].Trim().ToUpperInvariant();
                string number = name.StartsWith("CHANNEL") ? name.Substring(7) :
                    name.StartsWith("CH") || name.StartsWith("TC") ? name.Substring(2) : null;
                if (number == null) continue;
                int channel = ReadInteger(number.Trim(), "CH/TC 채널 번호");
                if (channel < 1 || channel > capacity || columns.Any(x => x.Value == channel - 1))
                    throw new InvalidDataException("채널 번호가 중복되거나 입력 용량을 벗어납니다: " + name);
                columns.Add(new KeyValuePair<int, int>(i, channel - 1));
            }
            if (columns.Count == 0) throw new InvalidDataException("온도 CH/TC 열이 없습니다.");
            return columns;
        }

        private static void AppendRow(List<double>[] channels, List<KeyValuePair<int, int>> columns,
            string[] fields, int line)
        {
            var values = new double[columns.Count];
            for (int i = 0; i < columns.Count; i++)
            {
                int index = columns[i].Key;
                if (index >= fields.Length) throw new InvalidDataException("온도 열이 부족합니다: " + line);
                values[i] = ReadNumber(fields[index], "행 " + line + " CH" + (columns[i].Value + 1));
            }
            for (int i = 0; i < columns.Count; i++) channels[columns[i].Value].Add(values[i]);
        }

        private static List<double>[] ReadRfx(string filename, int capacity, out double samplingTime)
        {
            byte[] bytes = File.ReadAllBytes(filename);
            int count = 0;
            if (bytes.Length > 0 && bytes.Length % RfxBlockBytes == 0)
                count = bytes.Length / RfxBlockBytes;
            else if (bytes.Length > 9 * RfxBlockBytes && LooksLikeRfxPrefix(bytes, 9))
                count = 9;
            if (count < 1 || count > capacity)
                throw new InvalidDataException("RFX 채널 블록 구조 또는 채널 용량이 올바르지 않습니다.");

            // RFX 자체에는 시간 메타데이터가 없다. 기존 EasyProfiler와 같이 TXT 명시값/기본 0.5초를 사용한다.
            samplingTime = 0.5d;
            string sidecar = Path.ChangeExtension(filename, ".txt");
            if (File.Exists(sidecar))
            {
                double? declared = ReadHeaderNumber(ReadLines(sidecar), "Sampling Time(sec)");
                if (declared.HasValue)
                {
                    if (!IsPositive(declared.Value)) throw new InvalidDataException("RFX TXT 샘플링 간격이 올바르지 않습니다.");
                    samplingTime = declared.Value;
                }
            }
            var channels = CreateChannels(capacity, Enumerable.Range(0, count));
            int rows = 0;
            for (int sample = 0; sample < RfxBlockBytes / 2; sample++)
            {
                var values = new double[count];
                int valid = 0;
                for (int ch = 0; ch < count; ch++)
                {
                    short raw = BitConverter.ToInt16(bytes, ch * RfxBlockBytes + sample * 2);
                    if (!IsRfxTemperature(raw)) continue;
                    values[ch] = raw / 10d;
                    valid++;
                }
                if (valid == 0)
                {
                    if (rows > 0) break;
                    continue;
                }
                if (valid < (count > 1 ? 2 : 1)) continue;
                for (int ch = 0; ch < count; ch++) channels[ch].Add(values[ch]);
                rows++;
            }
            if (rows < 3) throw new InvalidDataException("RFX에서 유효한 측정 행이 부족합니다.");
            return channels;
        }

        private static bool LooksLikeRfxPrefix(byte[] bytes, int count)
        {
            int accepted = 0;
            for (int sample = 0; sample < RfxBlockBytes / 2; sample++)
            {
                int valid = 0;
                for (int ch = 0; ch < count; ch++)
                    if (IsRfxTemperature(BitConverter.ToInt16(bytes, ch * RfxBlockBytes + sample * 2))) valid++;
                if (valid == 0 && accepted > 0) break;
                if (valid >= 2) accepted++;
            }
            return accepted >= 30;
        }

        private static bool IsRfxTemperature(short raw)
        {
            return raw != 0 && raw != 4095 && raw != 9999 && raw > -500 && raw < 4300;
        }

        private static List<double>[] CreateChannels(int capacity, IEnumerable<int> numbers)
        {
            var channels = new List<double>[capacity];
            foreach (int number in numbers) channels[number] = new List<double>();
            return channels;
        }

        private static string[] ReadLines(string filename)
        {
            return File.ReadAllText(filename, Encoding.Default).Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.None);
        }

        private static string[] SplitFields(string line)
        {
            return (line ?? string.Empty).Split(new[] { '\t', ',', ';' }, StringSplitOptions.None)
                .Select(x => x.Trim().Trim('"', '\ufeff')).ToArray();
        }

        private static int FindColumn(string[] fields, params string[] names)
        {
            return Array.FindIndex(fields, x => names.Any(name => Equal(x, name)));
        }

        private static bool Equal(string first, string second)
        {
            return string.Equals(first.Trim(), second, StringComparison.OrdinalIgnoreCase);
        }

        private static double? ReadHeaderNumber(IEnumerable<string> lines, string key)
        {
            foreach (string line in lines)
            {
                string[] fields = SplitFields(line.Replace(':', '\t'));
                int label = FindColumn(fields, key);
                if (label < 0) continue;
                for (int i = label + 1; i < fields.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(fields[i])) continue;
                    return ReadNumber(fields[i], key);
                }
                throw new InvalidDataException(key + " 값이 없습니다.");
            }
            return null;
        }

        private static int ReadInteger(string text, string label)
        {
            int value;
            if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
                throw new InvalidDataException(label + " 값이 정수가 아닙니다.");
            return value;
        }

        private static double ReadNumber(string text, string label)
        {
            double value;
            if ((!double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value) &&
                 !double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out value)) ||
                double.IsNaN(value) || double.IsInfinity(value))
                throw new InvalidDataException(label + " 값이 유효한 숫자가 아닙니다.");
            return value;
        }

        private static bool IsPositive(double value)
        {
            return value > 0d && !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
