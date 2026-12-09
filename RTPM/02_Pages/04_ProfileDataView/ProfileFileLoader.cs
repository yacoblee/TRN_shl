using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections;
using System.Globalization;
using RTPM.Controls;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

using TsmReference;
using System.Windows.Forms.DataVisualization.Charting;
using System.Runtime.CompilerServices;

namespace RTPM.RunProfile
{
    public class ProfileFileLoader
    {
        //2026-03-21 ssy 수정 이전 메서드
        //public static List<double>[] LoadFile_Profile(ProfileType profileType, bool isExcel, string filename, double lastSensorTime, double lastSensorTemp, double maxTempSensorTimes, double frontSensorTime, ref double recipeSamplingTime)
        //{
        //    List<double>[] profileDataOfEachChannels = null;
        //    var result = MessageBox.Show( "Will you use the peak to peak matching?", "Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Question );
        //    var isPeakToPeakMatching = result == DialogResult.Yes;

        //    if (isExcel)
        //    {
        //        profileDataOfEachChannels = LoadFile_ProfileXsl(profileType, isPeakToPeakMatching, filename, lastSensorTime, lastSensorTemp, maxTempSensorTimes, frontSensorTime, ref recipeSamplingTime);
        //    }
        //    else
        //    {
        //        profileDataOfEachChannels = LoadFile_ProfileCsv(profileType, isPeakToPeakMatching, filename, lastSensorTime, lastSensorTemp, maxTempSensorTimes, frontSensorTime, ref recipeSamplingTime);
        //    }

        //    return profileDataOfEachChannels;
        //}

        //2026-03-21 ssy, 피크 투 피크 매칭을 강제로 할지 여부를 선택하는 메시지 박스를 띄우는 LoadFile_Profile 함수입니다.
        public static List<double>[] LoadFile_Profile(ProfileType profileType, bool isExcel, string filename, double lastSensorTime, double lastSensorTemp, double maxTempSensorTimes, double frontSensorTime, ref double recipeSamplingTime, bool? forcePeakToPeakMatching = null)
        {
            if (profileType == ProfileType.SMP609)
            {
                List<double>[] channels;
                double samplingTime;
                string error;
                if (!Smp609ProfileReader.TryLoad(filename, Pv.CHANNEL_COUNT, out channels, out samplingTime, out error))
                {
                    MessageBox.Show(error, CFG.PROFILE_SMP609, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                recipeSamplingTime = samplingTime;
                return channels;
            }

            List<double>[] profileDataOfEachChannels = null;
            var isPeakToPeakMatching = forcePeakToPeakMatching
                ?? (MessageBox.Show("Will you use the peak to peak matching?", "Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);

            if (isExcel)
            {
                profileDataOfEachChannels = LoadFile_ProfileXsl(profileType, isPeakToPeakMatching, filename, lastSensorTime, lastSensorTemp, maxTempSensorTimes, frontSensorTime, ref recipeSamplingTime);
            }
            else
            {
                profileDataOfEachChannels = LoadFile_ProfileCsv(profileType, isPeakToPeakMatching, filename, lastSensorTime, lastSensorTemp, maxTempSensorTimes, frontSensorTime, ref recipeSamplingTime);
            }

            return profileDataOfEachChannels;
        }

        private static List<double>[] LoadFile_ProfileXsl(ProfileType profileType, bool isPeakToPeakMatching, string filename, double lastSensorTime, double lastSensorTemp, double maxTempSensorTimes, double frontSensorTime, ref double recipeSamplingTime)
        {
            bool isUisys = profileType == ProfileType.UISYS || profileType == ProfileType.UI301A6V;
            List<double>[] rawTemps = null;
            double samplingTime = 0.5d;
            bool IsSetSamplingTime = false;
            Excel.Application app = new Excel.Application();
            Excel.Workbook book = null;
            Excel.Range range = null;

            try
            {
                app.Visible = false;
                app.ScreenUpdating = false;
                app.DisplayAlerts = false;

                object[,] legacyValues;
                if (isUisys && UisysLegacyXlsReader.TryRead(filename, out legacyValues))
                {
                    // The profiler's raw BIFF export is blocked by current Excel file security.
                    // Populate an unsaved workbook from validated cells without changing that security.
                    book = app.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);
                    var legacySheet = (Excel.Worksheet)book.Worksheets[1];
                    var legacyRange = legacySheet.get_Range("A1", ((char)('A' + legacyValues.GetLength(1) - 1)).ToString() + legacyValues.GetLength(0));
                    try
                    {
                        legacyRange.Value2 = legacyValues;
                    }
                    finally
                    {
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(legacyRange);
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(legacySheet);
                    }
                }
                else
                {
                    book = app.Workbooks.Open(filename, Type.Missing, true);
                }

                #region Load excel file and update raw profile data.
                foreach (Excel.Worksheet sheet in book.Worksheets)
                {
                    range = sheet.UsedRange;
                    if (range?.Value2 is object[,] worksheetValues
                        && TryLoadRtpmGraphWorksheet(worksheetValues, ref recipeSamplingTime, out var rtpmGraphProfileTemps))
                    {
                        rawTemps = rtpmGraphProfileTemps;
                        break;
                    }

                    #region Parse pre information
                    range = sheet.get_Range("A1:A100", Type.Missing);

                    int startNumber = 21;
                    bool findstart = false;
                    object[,] value1 = (object[,])range.Value;
                    string v = null;

                    for (int i = 1; i <= value1.GetLength(0); i++)
                    {
                        for (int j = 1; j <= value1.GetLength(1); j++)
                        {
                            if (value1[i, j] != null)
                            {
                                v = value1[i, j].ToString();
                                if (isUisys) v = UisysLegacyXlsReader.NormalizeHeader(v);
                                if (v.Equals("Sample No") || v.StartsWith("Sensor") || v.Equals("Seconds") || v.Equals("Sec"))
                                {
                                    startNumber = i;
                                    findstart = true;
                                    break;
                                }
                                else if (v.StartsWith("Sampling Time") || v.StartsWith("SamplingTime"))
                                {
                                    range = sheet.get_Range("C" + i, Type.Missing);
                                    try
                                    {
                                        samplingTime = Convert.ToDouble(range.Value);
                                        IsSetSamplingTime = true;
                                    }
                                    catch (Exception)
                                    {
                                    }
                                }
                            }
                        }
                        if (findstart)
                        {
                            break;
                        }
                    }

                    if (!findstart)
                    {
                        continue;
                    }
                    #endregion

                    #region Load main data
                    if (isUisys)
                    {
                        range = GetUisysProfileRange(sheet, startNumber);
                    }
                    else
                    {
                        // get a range to work with
                        range = sheet.get_Range("A" + startNumber, Type.Missing);

                        // get the end of values to the right (will stop at the first empty cell)
                        Excel.Range r1 = range.get_End( Excel.XlDirection.xlDown );

                        string downAAddress = r1.get_Address( false, false, Excel.XlReferenceStyle.xlA1, Type.Missing, Type.Missing );

                        range = range.get_End(Excel.XlDirection.xlToRight);
                        // get the end of values toward the bottom, looking in the last column (will stop at first empty cell)
                        range = range.get_End(Excel.XlDirection.xlDown);

                        string downAddress = range.get_Address( false, false, Excel.XlReferenceStyle.xlA1, Type.Missing, Type.Missing );

                        string prefix = null;
                        string postInteger = GetPostfixInteger( downAAddress, ref prefix );

                        if (!string.IsNullOrEmpty(postInteger))
                        {
                            GetPostfixInteger(downAddress, ref prefix);
                            range = sheet.get_Range("A" + startNumber, prefix + postInteger);
                        }
                        else
                        {
                            range = sheet.get_Range("A" + startNumber, downAddress);
                        }
                    }
                    #endregion

                    object[,] values = (object[,])range.Value2;
                    double[] maxTemps = null;//-double.MaxValue;
                    double[] maxSecs = null;//-1;
                    double[] minTemps = null;
                    int channelcount = -1;
                    int secIndex = -1; // PROFILE_SUPER_MOLE is -1;
                    int channelstartIndex = -1;
                    int channelendIndex = -1;
                    double timer = 0;

                    #region Search max & min temps and max times.
                    for (int i = 1; i <= values.GetLength(0); i++)
                    {
                        for (int j = 1; j <= values.GetLength(1); j++)
                        {
                            if (i == 1)
                            {
                                if (values[i, j] != null)
                                {
                                    v = values[i, j].ToString();
                                    if (isUisys) v = UisysLegacyXlsReader.NormalizeHeader(v);
                                    if (v.StartsWith("Ch") || v.StartsWith("Sensor") || v.StartsWith("TC"))
                                    {
                                        if (channelstartIndex == -1)
                                        {
                                            channelstartIndex = j;
                                        }
                                        channelendIndex = j;
                                    }
                                    else if (v.StartsWith("Time(sec)") || v.Equals("Seconds") || v.Equals("Sec"))
                                    {
                                        if (v.StartsWith("Time(sec)"))
                                        {
                                            secIndex = j;
                                        }
                                        // uisys 데이터에서 첫번째 줄이 샘플링 누적 시간인데 그 부분은 인덱스를 정해줘야 데이터를 Ch1부터 로딩한다.
                                        if (v.StartsWith("Sec"))
                                        {
                                            secIndex = j;
                                        }
                                        if (!IsSetSamplingTime)
                                        {
                                            try
                                            {
                                                samplingTime = Convert.ToDouble(values[i + 2, j].ToString());
                                                IsSetSamplingTime = true;
                                            }
                                            catch (System.InvalidCastException)
                                            {
                                            }
                                        }
                                    }

                                    if (j == values.GetLength(1))
                                    {
                                        if (isUisys)
                                        {
                                            if (channelendIndex - channelstartIndex + 1 > Pv.CHANNEL_COUNT)
                                                throw new System.IO.InvalidDataException("UISYS channel count exceeds the RTPM model capacity.");
                                            samplingTime = UisysLegacyXlsReader.GetSamplingTime(values, secIndex, channelstartIndex, channelendIndex);
                                            if (isPeakToPeakMatching) ValidateUisysMatchingSize(lastSensorTime, frontSensorTime, samplingTime);
                                        }
                                        channelcount = channelendIndex - channelstartIndex + 1;
                                        if (channelcount > 0)
                                        {
                                            maxTemps = new double[channelcount];
                                            maxSecs = new double[channelcount];
                                            minTemps = new double[channelcount];
                                            for (int x = 0; x < channelcount; x++)
                                            {
                                                maxTemps[x] = -double.MaxValue;
                                                minTemps[x] = 0;
                                                maxSecs[x] = -1;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (channelstartIndex <= j && j <= channelendIndex)
                                {
                                    try
                                    {
                                        double temp = Convert.ToDouble( values[i, j] );
                                        int channelIndex = j - channelstartIndex;
                                        if (channelcount > channelIndex)
                                        {
                                            if (maxTemps[channelIndex] < temp)
                                            {
                                                maxTemps[channelIndex] = temp;
                                                if (secIndex == -1)
                                                {
                                                    maxSecs[channelIndex] = timer;
                                                }
                                                else
                                                {
                                                    maxSecs[channelIndex] = Convert.ToDouble(values[i, secIndex]);
                                                }
                                            }
                                            if (minTemps[channelIndex] == 0)
                                            {
                                                minTemps[channelIndex] = temp;
                                            }
                                        }
                                    }
                                    catch (Exception)
                                    {
                                    }
                                }

                            }
                        }
                        if (i >= 3)
                        {
                            timer += samplingTime;
                        }
                    }
                    #endregion

                    if (0 < channelcount)
                    {
                        if (isPeakToPeakMatching)
                        {
                            #region Update raw profile data.
                            // 프로파일러별 채널 수 확장에 맞춰 고정 12채널 대신 공용 채널 수를 사용한다.
                            rawTemps = new List<double>[Pv.CHANNEL_COUNT];
                            recipeSamplingTime = samplingTime;

                            for (int x = 0; x < minTemps.Length; x++)
                            {
                                if (maxTemps[x] <= 0)
                                {
                                    continue;
                                }

                                double startSamplingTime = maxSecs[x] - maxTempSensorTimes + frontSensorTime;
                                bool isOverLastSensorTimes = false;
                                double time = frontSensorTime;

                                if (startSamplingTime < frontSensorTime)
                                {
                                    for (double i = startSamplingTime; i <= 0; i += samplingTime)
                                    {
                                        if (x < rawTemps.Length)
                                        {
                                            AddList(ref rawTemps[x], minTemps[x]);
                                        }

                                        time += samplingTime;
                                        if (time >= lastSensorTime)
                                        {
                                            isOverLastSensorTimes = true;
                                            break;
                                        }
                                    }
                                    startSamplingTime = frontSensorTime;
                                }
                                if (isOverLastSensorTimes)
                                {
                                    continue;
                                }
                                int j = channelstartIndex + x;
                                timer = 0;
                                double temp = 0d;

                                for (int i = secIndex == -1 ? 3 : 2; i <= values.GetLength(0); i++)
                                {
                                    double sec = secIndex == -1 ? timer : Convert.ToDouble( values[i, secIndex] );
                                    if (sec >= startSamplingTime)
                                    {
                                        if (j >= channelstartIndex && j <= channelendIndex)
                                        {
                                            temp = Convert.ToDouble(values[i, j]);

                                            if (x < rawTemps.Length)
                                            {
                                                AddList(ref rawTemps[x], temp);
                                            }
                                        }
                                        time += samplingTime;
                                        if (time >= lastSensorTime)
                                        {
                                            isOverLastSensorTimes = true;
                                            break;
                                        }
                                    }
                                    timer += samplingTime;
                                }
                                if (!isOverLastSensorTimes)
                                {
                                    int offset = (int)((lastSensorTime - time) / samplingTime);
                                    double oneTemp = 1d;

                                    if (lastSensorTemp > 0 && temp > lastSensorTemp)
                                    {
                                        oneTemp = ((temp - lastSensorTemp) / offset);
                                    }

                                    int ii = 1;
                                    double temps1 = 0.5d;
                                    int count = 0;

                                    for (double i = time; i < lastSensorTime; i += samplingTime)
                                    {
                                        temps1 = (temp - oneTemp * ii);
                                        if (++count % 2 == 0)
                                        {
                                            ii++;
                                        }
                                        if (temps1 < minTemps[x])
                                        {
                                            temps1 = minTemps[x];
                                        }
                                        if (x < rawTemps.Length)
                                        {
                                            AddList(ref rawTemps[x], temps1);
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            #region Add profile data.
                            // 프로파일러별 채널 수 확장에 맞춰 고정 12채널 대신 공용 채널 수를 사용한다.
                            rawTemps = new List<double>[Pv.CHANNEL_COUNT];
                            recipeSamplingTime = samplingTime;

                            int rowCnt = values.GetLength( 0 );
                            int colCnt = values.GetLength( 1 );

                            if (channelcount > Pv.CHANNEL_COUNT)
                                throw new System.IO.InvalidDataException("Profile channel count exceeds the RTPM model capacity.");
                            for (int col = channelstartIndex; col <= channelendIndex; col++)
                            {
                                for (int row = 2; row <= rowCnt; row++)
                                {
                                    AddList(ref rawTemps[col - channelstartIndex], Convert.ToDouble(values[row, col]));
                                }
                            }
                            #endregion
                        }
                        break;
                    }
                }
                #endregion
            }
            catch (Exception ex)
            {
                Logs.ShowErrorMessage(ex);
                Debugs.Get.RTPM.Error(ex);
            }
            finally
            {
                range = null;

                if (book != null)
                    book.Close(false, Type.Missing, Type.Missing);
                book = null;

                if (app != null)
                    app.Quit();
                app = null;
            }

            return rawTemps;
        }

        private static bool TryLoadRtpmGraphWorksheet(object[,] values, ref double profileSamplingTime, out List<double>[] profileTemps)
        {
            profileTemps = null;
            if (values == null)
            {
                return false;
            }

            int rowCount = values.GetLength(0);
            int columnCount = values.GetLength(1);
            int graphRow = -1;
            double samplingTime = 0.5d;

            for (int row = 1; row <= rowCount; row++)
            {
                string firstValue = Convert.ToString(values[row, 1])?.Trim();
                if (string.Equals(firstValue, "[Graph]", StringComparison.OrdinalIgnoreCase))
                {
                    graphRow = row;
                }
                else if ((string.Equals(firstValue, "SamplingTime", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(firstValue, "Sampling Time", StringComparison.OrdinalIgnoreCase))
                    && columnCount >= 2
                    && TryParseDouble(Convert.ToString(values[row, 2]), out var parsedSamplingTime)
                    && parsedSamplingTime > 0)
                {
                    samplingTime = parsedSamplingTime;
                }
            }

            if (graphRow < 0)
            {
                return false;
            }

            int headerRow = -1;
            for (int row = graphRow + 1; row <= rowCount; row++)
            {
                bool hasValue = false;
                for (int column = 1; column <= columnCount; column++)
                {
                    if (!string.IsNullOrWhiteSpace(Convert.ToString(values[row, column])))
                    {
                        hasValue = true;
                        break;
                    }
                }

                if (hasValue)
                {
                    headerRow = row;
                    break;
                }
            }

            if (headerRow < 0)
            {
                return false;
            }

            var channelColumns = new List<KeyValuePair<int, int>>();
            for (int column = 1; column <= columnCount; column++)
            {
                string header = Convert.ToString(values[headerRow, column])?.Trim();
                if (TryGetChannelNumber(header, out var channelNumber)
                    && channelNumber >= 1
                    && channelNumber <= Pv.CHANNEL_COUNT
                    && !channelColumns.Any(x => x.Value == channelNumber - 1))
                {
                    channelColumns.Add(new KeyValuePair<int, int>(column, channelNumber - 1));
                }
            }

            if (channelColumns.Count == 0)
            {
                return false;
            }

            profileTemps = new List<double>[Pv.CHANNEL_COUNT];
            foreach (var channelColumn in channelColumns)
            {
                profileTemps[channelColumn.Value] = new List<double>();
            }

            for (int row = headerRow + 1; row <= rowCount; row++)
            {
                string firstValue = Convert.ToString(values[row, 1])?.Trim();
                if (!string.IsNullOrEmpty(firstValue) && firstValue.StartsWith("["))
                {
                    break;
                }

                var rowValues = new double[channelColumns.Count];
                bool validRow = true;
                for (int channel = 0; channel < channelColumns.Count; channel++)
                {
                    string value = Convert.ToString(values[row, channelColumns[channel].Key]);
                    if (!TryParseDouble(value, out rowValues[channel]))
                    {
                        validRow = false;
                        break;
                    }
                }

                if (!validRow)
                {
                    break;
                }

                for (int channel = 0; channel < channelColumns.Count; channel++)
                {
                    profileTemps[channelColumns[channel].Value].Add(rowValues[channel]);
                }
            }

            if (!profileTemps.Any(x => x != null && x.Count > 0))
            {
                profileTemps = null;
                return false;
            }

            profileSamplingTime = samplingTime;
            return true;
        }

        private static List<double>[] LoadFile_ProfileCsv(ProfileType profileType, bool isPeakToPeakMatching, string filename, double lastSensorTime, double lastSensorTemp, double positionOfSensorAtMaxTemp, double positionOfEntrySensor, ref double profileSamplingTime)
        {
            List<double>[] profileTemps = null;

            try
            {
                using (var fileStream = new System.IO.StreamReader(filename))
                {
                    #region Variable

                    var strFileLine = string.Empty;
                    int rowIndex = 0;
                    double[] maxTemps = null;//-Double.MaxValue;
                    double[] positionsOfMaxTempForEachChannel = null;//-1;
                    double[] minTemps = null;
                    List<double>[] temps = null;
                    int xStartIndex = 0;
                    int channelCount = -1;
                    int channelStartIndex = -1;
                    int channelEndIndex = -1;
                    bool isStartlineFound = false;
                    int lineCount = 0;
                    bool hasSamplingTime = false;
                    double samplingTime = 0.5d;
                    Hashtable channelNumberByIndex = new Hashtable();
                    //var isStartPositionOfProfileData = false;

                    //var isSuperMole = profileType == ProfileType.SUPER_MOLE; // 엑셀
                    var isSmp306 = profileType == ProfileType.SMP306;
                    //var isKic2 = profileType == ProfileType.KIC2; // 엑셀
                    var isTsmReal = profileType == ProfileType.TSM_REAL;
                    var isCircuit = profileType == ProfileType.CIRCUIT;
                    var isMalcom = profileType == ProfileType.MALCOM;
                    var isKic1 = profileType == ProfileType.KIC1;
                    var isUisys = profileType == ProfileType.UISYS || profileType == ProfileType.UI301A6V;
                    var isSMP612 = profileType == ProfileType.SMP612;

                    #endregion

                    var readLines = fileStream.ReadToEnd().SplitLine(StringSplitOptions.None);

                    samplingTime = FindSamplingTime(profileType, readLines);
                    // Preserve the existing RTPM graph-section import before UISYS raw CSV validation.
                    if (TryLoadRtpmGraphSection(readLines, samplingTime, ref profileSamplingTime, out var rtpmGraphProfileTemps))
                    {
                        return rtpmGraphProfileTemps;
                    }
                    if (isUisys) samplingTime = FindUisysCsvSamplingTime(readLines);
                    if (samplingTime <= 0 || double.IsNaN(samplingTime) || double.IsInfinity(samplingTime))
                    {
                        MsgBox2.ShowDialog(null, "RTPM", "A sampling time is invalid. Please check the format of the profile file!", "OK");
                        return null;
                    }
                    if (isUisys && isPeakToPeakMatching) ValidateUisysMatchingSize(lastSensorTime, positionOfEntrySensor, samplingTime);

                    for (int k = 0; k < readLines?.Length; k++)
                    {
                        if (readLines[k].IsNullOrEmpty())
                            continue;

                        string[] splitedColumn = readLines[k].ToUpper().Split( new char[] { '\t', ',' }, isUisys ? StringSplitOptions.None : StringSplitOptions.RemoveEmptyEntries ).Select(x => x.Trim()).ToArray();

                        if (isUisys)
                        {
                            while (splitedColumn.Length > 0 && string.IsNullOrWhiteSpace(splitedColumn[splitedColumn.Length - 1]))
                                Array.Resize(ref splitedColumn, splitedColumn.Length - 1);
                            if (splitedColumn.Length == 0) continue;
                            if (isStartlineFound && splitedColumn.Length != channelEndIndex + 1)
                                throw new System.IO.InvalidDataException("UISYS profile row has missing temperature cells.");
                        }

                        for (int i = 0; i < splitedColumn.Length; i++)
                        {
                            if (!isStartlineFound)
                            {
                                #region Find position of profile data.
                                var is1stLineAtSmp306 = IsSmp306Header(splitedColumn);
                                var is1stLineAtSecondsTc = IsSecondsTcHeader(splitedColumn);

                                //var is1stLineAtProfiler1 = splitedColumn[0].Equals("ZONE NAME") && splitedColumn[2].StartsWith("CHANNEL");
                                //var is1stLineAtProfiler3 = splitedColumn[0].StartsWith("SAMPLE NO") && splitedColumn[1].StartsWith("TIME");

                                var is1stLineAtTsmRecipe = StartsWithAt(splitedColumn, 0, "CH1") && StartsWithAt(splitedColumn, 1, "CH2");
                                var is1stLineAtTsmReal = StartsWithAt(splitedColumn, 0, "CH1") && StartsWithAt(splitedColumn, 1, "CH2");
                                var is1stLineAtKic1 = StartsWithAt(splitedColumn, 0, "CH1") && StartsWithAt(splitedColumn, 1, "CH2");
                                var is1stLineAtMalcom = StartsWithAt(splitedColumn, 0, "TIME(S)") && StartsWithAt(splitedColumn, 1, "ACH");
                                var is1stLineAtUisys = StartsWithAt(splitedColumn, 0, "SEC") && StartsWithAt(splitedColumn, 1, "CH");
                                var is1stLineAtSmp612 = StartsWithAt(splitedColumn, 0, "SAMPLING DATA") && StartsWithAt(splitedColumn, 1, "SAMPLING NO");

                                //else if (is1stLineAtProfiler1)
                                //{
                                //    InitializeProfiler1(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount,
                                //        ref channelStartIndex, ref channelEndIndex, ref isStartlineFound, channelNumberByIndex, splitedColumn);
                                //    break;
                                //}
                                //else if (is1stLineAtKic2)
                                //{
                                //    InitializeProfile2(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount,
                                //        ref channelStartIndex, ref channelEndIndex, ref isStartlineFound, ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                //    break;
                                //}
                                //else if (is1stLineAtProfiler3)
                                //{
                                //    InitializeProfile3(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount,
                                //        ref channelStartIndex, ref channelEndIndex, ref isStartlineFound, ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                //    break;
                                //}
                                if (is1stLineAtSmp306 || is1stLineAtSecondsTc) {
                                    InitializeSmp306(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount,
                                        ref channelStartIndex, ref channelEndIndex, ref isStartlineFound, ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                    break;
                                }
                                else if (is1stLineAtTsmRecipe)
                                {
                                    InitializeKic(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount,
                                        ref channelStartIndex, ref channelEndIndex, ref isStartlineFound, ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                    break;
                                }
                                else if (is1stLineAtTsmReal)
                                {
                                    InitializeKic(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount,
                                        ref channelStartIndex, ref channelEndIndex, ref isStartlineFound, ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                    break;
                                }
                                else if (is1stLineAtKic1)
                                {
                                    InitializeKic(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount,
                                        ref channelStartIndex, ref channelEndIndex, ref isStartlineFound, ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                    break;
                                }
                                else if (is1stLineAtUisys)
                                {
                                    if (isUisys) ValidateUisysCsvChannelHeaders(splitedColumn);
                                    InitializeUisys(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount,
                                        ref channelStartIndex, ref channelEndIndex, ref isStartlineFound, ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                    break;
                                }
                                else if (is1stLineAtMalcom)
                                {
                                    InitializeMalcom(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps, ref channelCount, ref channelStartIndex,
                                        ref channelEndIndex, ref isStartlineFound, ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                    break;
                                }
                                else if (isSMP612 && is1stLineAtSmp612)
                                {
                                    InitializeSmp612(ref maxTemps, ref positionsOfMaxTempForEachChannel, ref minTemps, ref temps,
                                        ref channelCount, ref channelStartIndex, ref channelEndIndex, ref isStartlineFound,
                                        ref hasSamplingTime, channelNumberByIndex, splitedColumn);
                                    break;
                                }
                                else if (k == readLines.Length - 1)
                                {
                                    MsgBox2.ShowDialog(null, "RTPM", "The format of the profile file is invalid. Please check your the format of the profile file!", "OK");
                                    return null;
                                }
                                #endregion
                            }
                            else
                            {
                                #region Set sampling time.
                                //if (lineCount == 0 && hasSamplingtime)
                                //if (!isSamplingTimeFound && lineCount == 0 && hasSamplingTime)
                                //{
                                //    if (isSMP612 && lineCount == 0)
                                //    {
                                //        samplingTime = splitedColumn[2].ToDouble();
                                //        isSamplingTimeFound = true;
                                //    }
                                //    else
                                //    {
                                //        samplingTime = splitedColumn[channelStartIndex - 1].ToDouble();
                                //    }
                                //}
                                //if (isUisys && lineCount == 1)
                                //{
                                //    samplingTime = splitedColumn[0].ToDouble();
                                //}
                                #endregion

                                #region add profile temp
                                if (channelStartIndex <= i && i <= channelEndIndex)
                                {
                                    // 마지막 열이면 다음 줄로 넘어간다.
                                    if (i == channelEndIndex)
                                    {
                                        lineCount++;
                                    }
                                    // 시작 row index가 초기값이면 rowIndex를 대입한다.
                                    if (xStartIndex == 0)
                                    {
                                        xStartIndex = rowIndex;
                                    }

                                    if (!TryParseDouble(splitedColumn[i], out var temp) || (isUisys && (double.IsNaN(temp) || double.IsInfinity(temp))))
                                    {
                                        if (isUisys) throw new System.IO.InvalidDataException("Invalid UISYS temperature sample.");
                                        if (i == channelStartIndex)
                                        {
                                            break;
                                        }

                                        continue;
                                    }

                                    int channelIndex = i - channelStartIndex;
                                    if (channelIndex < channelCount)
                                    {
                                        // add temps
                                        AddList(ref temps[channelIndex], temp);

                                        // find max temps
                                        if (maxTemps[channelIndex] < temp)
                                        {
                                            maxTemps[channelIndex] = temp;
                                            positionsOfMaxTempForEachChannel[channelIndex] = (rowIndex - xStartIndex) * samplingTime;
                                        }

                                        // find min temps
                                        if (minTemps[channelIndex] == 0)
                                        {
                                            minTemps[channelIndex] = temp;
                                        }
                                    }
                                }
                                #endregion
                            }
                        }

                        rowIndex++;
                    }

                    // 프로파일 데이터가 있다면?
                    if (0 < channelCount)
                    {
                        if (isPeakToPeakMatching)
                        {
                            #region Peak to peak matching
                            // 프로파일러별 채널 수 확장에 맞춰 고정 12채널 대신 공용 채널 수를 사용한다.
                            profileTemps = new List<double>[Pv.CHANNEL_COUNT];

                            if (samplingTime == 0)
                            {
                                samplingTime = 0.5d;
                            }
                            profileSamplingTime = samplingTime;

                            for (int ch = 0; ch < minTemps.Length && ch < profileTemps.Length; ch++)
                            {
                                if (maxTemps[ch] <= 0)
                                    continue;

                                // positionsOfMaxTempForEachChannel = 각 채널의 최고 온도가 측정된 위치(시간; 시간을 위치로 환산할 수 있다).
                                // positionOfSensorAtMaxTemp = 최고 온도인 센서의 위치(시간)
                                // positionOfEntrySensor = 첫 번째(입구) 센서의 위치(시간)
                                var startOffsetPosition = positionOfEntrySensor + (positionsOfMaxTempForEachChannel[ch] - positionOfSensorAtMaxTemp);
                                var isOverPositionOfLastSensor = false;
                                var position = positionOfEntrySensor;

                                // 첫번째 센서 시간 보다 작은 경우는 최소 온도를 대입한다. startSamplingTime은 frontSensorTime(위치)가 된다.
                                if (startOffsetPosition < positionOfEntrySensor)
                                {
                                    for (var i = startOffsetPosition; i <= 0; i += samplingTime)
                                    {
                                        //if (ch < profileTemps.Length)
                                        AddList(ref profileTemps[ch], minTemps[ch]);
                                        position += samplingTime;

                                        // 마지막 센서 위치를 넘어가면 루프를 멈춘다. 혹시라도 마지막 센서 위치를 넘어갈 경우 멈춘다.
                                        if (lastSensorTime <= position)
                                        {
                                            isOverPositionOfLastSensor = true;
                                            break;
                                        }
                                    }

                                    startOffsetPosition = positionOfEntrySensor;
                                }

                                if (isOverPositionOfLastSensor)
                                    continue;

                                var timer = 0d;
                                var temp = 0d;

                                for (var i = 0; i < temps[ch].Count; i++)
                                {
                                    if (startOffsetPosition <= timer)
                                    {
                                        temp = temps[ch][i];
                                        //if (ch < profileTemps.Length)
                                        AddList(ref profileTemps[ch], temp);
                                        position += samplingTime;
                                    }

                                    // 마지막 센서 위치를 넘어가면 루프를 멈춘다. 혹시라도 마지막 센서 위치를 넘어갈 경우 멈춘다.
                                    if (lastSensorTime <= position)
                                    {
                                        isOverPositionOfLastSensor = true;
                                        break;
                                    }

                                    timer += samplingTime;
                                }

                                // 아직 마지막 센서 위치를 넘어가지 않았다면, 나머지 부분을 채운다.
                                if (!isOverPositionOfLastSensor)
                                {
                                    int offset = (int)((lastSensorTime - position) / samplingTime);
                                    var oneTemp = 1d;

                                    if (0 < lastSensorTemp && lastSensorTemp < temp)
                                    {
                                        oneTemp = ((temp - lastSensorTemp) / offset);
                                    }

                                    var ii = 1;
                                    var temp1 = 0.5d;
                                    var count = 0;
                                    for (double i = position; i < lastSensorTime; i += samplingTime)
                                    {
                                        temp1 = (temp - oneTemp * ii);

                                        // count가 짝수이면  ii를 1 증가시킨다.
                                        if (++count % 2 == 0)
                                        {
                                            ii++;
                                        }

                                        // 최소값보다 작으면 최소값으로 치환.
                                        if (temp1 < minTemps[ch])
                                        {
                                            temp1 = minTemps[ch];
                                        }

                                        // 최종 프로파일 온도 정보에 추가한다.
                                        if (ch < profileTemps.Length)
                                        {
                                            AddList(ref profileTemps[ch], temp1);
                                        }
                                    }
                                }
                            }
                            #endregion
                        }
                        else
                        {
                            #region Add profile temps.
                            // 프로파일러별 채널 수 확장에 맞춰 고정 12채널 대신 공용 채널 수를 사용한다.
                            profileTemps = new List<double>[Pv.CHANNEL_COUNT];
                            profileSamplingTime = samplingTime;

                            for (int ch = 0; ch < temps.Length && ch < profileTemps.Length; ch++)
                            {
                                for (int i = 0; i < temps[ch].Count; i++)
                                {
                                    AddList(ref profileTemps[ch], temps[ch][i]);
                                }
                            }
                            #endregion
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logs.ShowErrorMessage(ex);
                Debugs.Get.RTPM.Error(ex);
            }

            return profileTemps;
        }

        /// <summary>
        /// 중간에 빈 셀이 있어도 전체 UISYS 입력 범위를 찾습니다.
        /// 온도 채널 수와 원시 표본 수를 확인한 뒤 읽을 범위를 반환합니다.
        /// </summary>
        private static Excel.Range GetUisysProfileRange(Excel.Worksheet sheet, int startNumber)
        {
            Excel.Range cells = null;
            Excel.Range lastRow = null;
            Excel.Range lastColumn = null;
            try
            {
                cells = sheet.Cells;
                // End stops at an internal blank. Find all populated cells so
                // strict validation can see missing headers and elapsed samples.
                lastRow = cells.Find("*", Type.Missing, Excel.XlFindLookIn.xlValues,
                    Excel.XlLookAt.xlPart, Excel.XlSearchOrder.xlByRows,
                    Excel.XlSearchDirection.xlPrevious, false, Type.Missing, false);
                lastColumn = cells.Find("*", Type.Missing, Excel.XlFindLookIn.xlValues,
                    Excel.XlLookAt.xlPart, Excel.XlSearchOrder.xlByColumns,
                    Excel.XlSearchDirection.xlPrevious, false, Type.Missing, false);
                if (lastRow == null || lastColumn == null || lastRow.Row <= startNumber)
                    throw new System.IO.InvalidDataException("UISYS profile has no complete temperature samples.");
                // Bound the raw worksheet allocation before reading Value2.
                // This is an input cell budget, separate from peak resampling.
                const int maximumRawSamplesPerChannel = 100000;
                if (lastColumn.Column > Pv.CHANNEL_COUNT + 1 ||
                    lastRow.Row - startNumber > maximumRawSamplesPerChannel)
                    throw new System.IO.InvalidDataException("UISYS occupied data range exceeds the supported channel or raw sample capacity.");
                string columnPrefix = null;
                GetPostfixInteger(lastColumn.get_Address(false, false,
                    Excel.XlReferenceStyle.xlA1, Type.Missing, Type.Missing), ref columnPrefix);
                return sheet.get_Range("A" + startNumber, columnPrefix + lastRow.Row);
            }
            finally
            {
                if (lastColumn != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(lastColumn);
                if (lastRow != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(lastRow);
                if (cells != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(cells);
            }
        }

        /// <summary>
        /// 피크 정렬에 필요한 표본 수가 허용 범위인지 확인합니다.
        /// </summary>
        private static void ValidateUisysMatchingSize(double lastTime, double firstTime, double interval)
        {
            // Bound the resampled profile before matching loops or chart buffers allocate it.
            const int maximumSamplesPerChannel = 100000;
            double duration = lastTime - firstTime;
            double sampleCount = Math.Ceiling(duration / interval) + 2;
            if (double.IsNaN(duration) || double.IsInfinity(duration) || duration < 0 ||
                double.IsNaN(interval) || double.IsInfinity(interval) || interval <= 0 ||
                double.IsNaN(sampleCount) || double.IsInfinity(sampleCount) || sampleCount > maximumSamplesPerChannel ||
                firstTime + interval == firstTime || lastTime + interval == lastTime)
                throw new System.IO.InvalidDataException("UISYS peak matching exceeds the supported profile sample count.");
        }

        /// <summary>
        /// 온도 채널 번호의 순서와 최대 지원 채널 수를 확인합니다.
        /// </summary>
        private static void ValidateUisysCsvChannelHeaders(string[] columns)
        {
            if (columns.Length < 2 || columns.Length - 1 > Pv.CHANNEL_COUNT)
                throw new System.IO.InvalidDataException("UISYS channel count exceeds the RTPM model capacity.");
            for (int column = 1; column < columns.Length; column++)
                if (!string.Equals(columns[column].Trim(), "Ch" + column, StringComparison.OrdinalIgnoreCase))
                    throw new System.IO.InvalidDataException("UISYS channels must have consecutive numbered headers.");
        }

        /// <summary>
        /// CSV 기록 시간의 증가 간격을 검증하여 샘플 간격을 구합니다.
        /// </summary>
        private static double FindUisysCsvSamplingTime(string[] lines)
        {
            bool started = false;
            double? previous = null;
            double interval = 0;
            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] columns = line.Split(new char[] { ',', '\t' });
                if (!started)
                {
                    started = columns[0].Trim().StartsWith("Sec", StringComparison.OrdinalIgnoreCase);
                    continue;
                }
                double time = Convert.ToDouble(columns[0]);
                if (double.IsNaN(time) || double.IsInfinity(time)) throw new System.IO.InvalidDataException("Invalid UISYS elapsed time.");
                if (previous.HasValue)
                {
                    double delta = time - previous.Value;
                    if (double.IsNaN(delta) || double.IsInfinity(delta) || delta <= 0 || (interval > 0 && Math.Abs(delta - interval) > 0.000001))
                        throw new System.IO.InvalidDataException("UISYS elapsed times must increase at a constant interval.");
                    if (interval == 0) interval = delta;
                }
                previous = time;
            }
            return interval;
        }

        private static double FindSamplingTime(ProfileType profileType, string[] readLines)
        {
            if (readLines == null || readLines.Length == 0)
            {
                return 0;
            }

            var namedSamplingTime = FindNamedSamplingTime(readLines);
            if (namedSamplingTime > 0)
            {
                return namedSamplingTime;
            }

            if (profileType == ProfileType.CIRCUIT)
            {
                return 0.5;
            }

            if (profileType == ProfileType.SMP306)
            {
                return FindSmpSamplingTime(readLines);
            }

            if (profileType == ProfileType.SMP612)
            {
                var smp612SamplingTime = FindSmp612SamplingTime(readLines);
                if (smp612SamplingTime > 0)
                {
                    return smp612SamplingTime;
                }
            }

            if (profileType == ProfileType.UI301A6V)
            {
                return FindSamplingDeltaFromFirstColumn(readLines);
            }

            var deltaSamplingTime = FindSamplingDeltaFromAnyKnownHeader(readLines);
            return deltaSamplingTime;
        }

        private static double FindNamedSamplingTime(string[] readLines)
        {
            if (readLines == null)
            {
                return 0;
            }

            for (int i = 0; i < readLines.Length; i++)
            {
                var splits = SplitProfileLine(readLines[i]);
                for (int j = 0; j < splits.Length; j++)
                {
                    var key = NormalizeHeader(splits[j]);
                    if (!IsSamplingTimeKey(key))
                    {
                        continue;
                    }

                    if (TryParseValueAfterDelimiter(splits[j], out var valueFromSameToken))
                    {
                        return valueFromSameToken;
                    }

                    if (j + 1 < splits.Length && TryParseDouble(splits[j + 1], out var valueFromNextToken))
                    {
                        return valueFromNextToken;
                    }
                }
            }

            return 0;
        }

        private static double FindSmp612SamplingTime(string[] readLines)
        {
            if (readLines == null)
            {
                return 0;
            }

            for (int i = 0; i < readLines.Length - 1; i++)
            {
                var header = SplitProfileLine(readLines[i]);
                for (int j = 0; j < header.Length; j++)
                {
                    var key = NormalizeHeader(header[j]);
                    if (!key.StartsWith("TIMS(SEC)") && !key.StartsWith("TIME(SEC)") && !key.StartsWith("TIMESEC"))
                    {
                        continue;
                    }

                    var nextRow = SplitProfileLine(readLines[i + 1]);
                    if (nextRow.Length > j && TryParseDouble(nextRow[j], out var samplingTime))
                    {
                        return samplingTime;
                    }
                }
            }

            return 0;
        }

        private static double FindSamplingDeltaFromAnyKnownHeader(string[] readLines)
        {
            var samplingTime = FindSamplingDeltaFromHeader(readLines, IsSmp306Header);
            if (samplingTime > 0)
            {
                return samplingTime;
            }

            samplingTime = FindSamplingDeltaFromHeader(readLines, IsSecondsTcHeader);
            if (samplingTime > 0)
            {
                return samplingTime;
            }

            samplingTime = FindSamplingDeltaFromHeader(readLines, IsUisysHeader);
            if (samplingTime > 0)
            {
                return samplingTime;
            }

            samplingTime = FindSamplingDeltaFromHeader(readLines, IsMalcomHeader);
            if (samplingTime > 0)
            {
                return samplingTime;
            }

            return FindSamplingDeltaFromHeader(readLines, IsSmp612Header);
        }

        private static double FindSamplingDeltaFromHeader(string[] readLines, Func<string[], bool> headerMatcher)
        {
            if (readLines == null || headerMatcher == null)
            {
                return 0;
            }

            for (int i = 0; i < readLines.Length; i++)
            {
                var header = SplitProfileLine(readLines[i]).Select(x => x.ToUpper()).ToArray();
                if (!headerMatcher(header))
                {
                    continue;
                }

                var timeIndex = FindTimeColumnIndex(header);
                if (timeIndex < 0)
                {
                    continue;
                }

                return FindSamplingDeltaAfterRow(readLines, i + 1, timeIndex);
            }

            return 0;
        }

        private static double FindSamplingDeltaFromFirstColumn(string[] readLines)
        {
            return FindSamplingDeltaAfterRow(readLines, 0, 0);
        }

        private static double FindSamplingDeltaAfterRow(string[] readLines, int startIndex, int timeIndex)
        {
            double? firstTime = null;

            for (int i = startIndex; i < readLines.Length; i++)
            {
                var row = SplitProfileLine(readLines[i]);
                if (row.Length <= timeIndex || !TryParseDouble(row[timeIndex], out var time))
                {
                    continue;
                }

                if (!firstTime.HasValue)
                {
                    firstTime = time;
                    continue;
                }

                if (time > firstTime.Value)
                {
                    return time - firstTime.Value;
                }
            }

            return 0;
        }

        private static double FindSmpSamplingTime(string[] readLines)
        {
            if (readLines == null)
            {
                return 0;
            }

            for (int i = 0; i < readLines.Length; i++)
            {
                var splits = SplitProfileLine(readLines[i]);
                for (int j = 0; j < splits.Length; j++)
                {
                    var key = NormalizeHeader(splits[j]);
                    if (IsSamplingTimeKey(key))
                    {
                        if (TryParseValueAfterDelimiter(splits[j], out var valueFromSameToken))
                        {
                            return valueFromSameToken;
                        }

                        if (j + 1 < splits.Length && TryParseDouble(splits[j + 1], out var valueFromNextToken))
                        {
                            return valueFromNextToken;
                        }
                    }
                }
            }

            for (int i = 0; i < readLines.Length; i++)
            {
                var header = SplitProfileLine(readLines[i]).Select(x => x.ToUpper()).ToArray();
                if (!IsSmp306Header(header))
                {
                    continue;
                }

                var timeIndex = FindTimeColumnIndex(header);
                if (timeIndex < 0)
                {
                    continue;
                }

                double? firstTime = null;
                for (int j = i + 1; j < readLines.Length; j++)
                {
                    var row = SplitProfileLine(readLines[j]);
                    if (row.Length <= timeIndex || !TryParseDouble(row[timeIndex], out var time))
                    {
                        continue;
                    }

                    if (!firstTime.HasValue)
                    {
                        firstTime = time;
                        continue;
                    }

                    if (time > firstTime.Value)
                    {
                        return time - firstTime.Value;
                    }
                }
            }

            if (readLines.Length > 9)
            {
                var fallback = SplitProfileLine(readLines[9]);
                if (fallback.Length > 1 && TryParseDouble(fallback[1], out var fallbackSamplingTime))
                {
                    return fallbackSamplingTime;
                }
            }

            return 0;
        }

        private static bool TryLoadRtpmGraphSection(string[] readLines, double samplingTime, ref double profileSamplingTime, out List<double>[] profileTemps)
        {
            profileTemps = null;
            if (readLines == null)
            {
                return false;
            }

            for (int i = 0; i < readLines.Length; i++)
            {
                var line = (readLines[i] ?? string.Empty).Trim();
                if (!line.Equals("[Graph]", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var headerIndex = -1;
                string[] header = null;
                for (int j = i + 1; j < readLines.Length; j++)
                {
                    header = SplitProfileColumns(readLines[j]).Select(x => x.ToUpper()).ToArray();
                    if (header.Any(x => !string.IsNullOrWhiteSpace(x)))
                    {
                        headerIndex = j;
                        break;
                    }
                }

                if (headerIndex < 0 || header == null)
                {
                    return false;
                }

                var channelColumns = new List<KeyValuePair<int, int>>();
                for (int j = 0; j < header.Length; j++)
                {
                    if ((StartsWithAt(header, j, "CH") || StartsWithAt(header, j, "TC"))
                        && TryGetChannelNumber(header[j], out var channelNumber)
                        && channelNumber >= 1
                        && channelNumber <= Pv.CHANNEL_COUNT
                        && !channelColumns.Any(x => x.Value == channelNumber - 1))
                    {
                        channelColumns.Add(new KeyValuePair<int, int>(j, channelNumber - 1));
                    }
                }

                if (channelColumns.Count == 0)
                {
                    return false;
                }

                profileTemps = new List<double>[Pv.CHANNEL_COUNT];
                for (int j = 0; j < channelColumns.Count; j++)
                {
                    profileTemps[channelColumns[j].Value] = new List<double>();
                }

                for (int j = headerIndex + 1; j < readLines.Length; j++)
                {
                    var dataLine = (readLines[j] ?? string.Empty).Trim();
                    if (dataLine.Length == 0)
                    {
                        continue;
                    }
                    if (dataLine.StartsWith("["))
                    {
                        break;
                    }

                    var row = SplitProfileColumns(dataLine);
                    var rowValues = new double[channelColumns.Count];
                    var validRow = true;
                    for (int ch = 0; ch < channelColumns.Count; ch++)
                    {
                        var rowIndex = channelColumns[ch].Key;
                        if (row.Length <= rowIndex || !TryParseDouble(row[rowIndex], out var temp))
                        {
                            validRow = false;
                            break;
                        }

                        rowValues[ch] = temp;
                    }

                    if (!validRow)
                    {
                        break;
                    }

                    for (int ch = 0; ch < channelColumns.Count; ch++)
                    {
                        profileTemps[channelColumns[ch].Value].Add(rowValues[ch]);
                    }
                }

                var hasData = profileTemps.Any(x => x != null && x.Count > 0);
                if (!hasData)
                {
                    profileTemps = null;
                    return false;
                }

                profileSamplingTime = samplingTime > 0 ? samplingTime : 0.5d;
                return true;
            }

            return false;
        }

        private static string[] SplitProfileLine(string line)
        {
            return (line ?? string.Empty)
                .Split(new[] { '\t', ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToArray();
        }

        private static string[] SplitProfileColumns(string line)
        {
            return (line ?? string.Empty)
                .Split(new[] { '\t', ',' }, StringSplitOptions.None)
                .Select(x => x.Trim())
                .ToArray();
        }

        private static bool StartsWithAt(string[] values, int index, string prefix)
        {
            return values != null && values.Length > index && values[index].StartsWith(prefix);
        }

        private static bool IsSmp306Header(string[] token)
        {
            return StartsWithAt(token, 0, "SAMPLE") && (StartsWithAt(token, 1, "SEC") || StartsWithAt(token, 1, "TIME"));
        }

        private static bool IsSecondsTcHeader(string[] token)
        {
            return (StartsWithAt(token, 0, "SEC") || StartsWithAt(token, 0, "SECONDS"))
                && StartsWithAt(token, 1, "TC");
        }

        private static bool IsUisysHeader(string[] token)
        {
            return StartsWithAt(token, 0, "SEC") && StartsWithAt(token, 1, "CH");
        }

        private static bool IsMalcomHeader(string[] token)
        {
            return StartsWithAt(token, 0, "TIME(S)") && StartsWithAt(token, 1, "ACH");
        }

        private static bool IsSmp612Header(string[] token)
        {
            return StartsWithAt(token, 0, "SAMPLING DATA") && StartsWithAt(token, 1, "SAMPLING NO");
        }

        private static int FindTimeColumnIndex(string[] header)
        {
            if (header == null)
            {
                return -1;
            }

            for (int i = 0; i < header.Length; i++)
            {
                var key = NormalizeHeader(header[i]);
                if (key.StartsWith("SEC") || key.StartsWith("SECONDS") || key.StartsWith("TIME") || key.StartsWith("TIMS"))
                {
                    return i;
                }
            }

            return -1;
        }

        private static string NormalizeHeader(string value)
        {
            return (value ?? string.Empty).Replace(" ", string.Empty).ToUpper();
        }

        private static bool IsSamplingTimeKey(string key)
        {
            return key.StartsWith("SAMPLINGTIME")
                || key.StartsWith("SAMPLINGINTERVAL")
                || key.StartsWith("SAMPLEINTERVAL");
        }

        private static bool TryParseValueAfterDelimiter(string value, out double result)
        {
            result = 0;
            var text = value ?? string.Empty;
            var delimiterIndex = text.IndexOf(':');
            if (delimiterIndex < 0)
            {
                delimiterIndex = text.IndexOf('=');
            }

            return delimiterIndex >= 0 && TryParseDouble(text.Substring(delimiterIndex + 1), out result);
        }

        private static bool TryParseDouble(string value, out double result)
        {
            var text = (value ?? string.Empty).Trim();
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out result)
                || double.TryParse(text, out result);
        }

        private static bool TryGetChannelNumber(string value, out int number)
        {
            number = 0;
            var text = value ?? string.Empty;
            var digits = new string(text.SkipWhile(x => !char.IsDigit(x)).TakeWhile(char.IsDigit).ToArray());
            return int.TryParse(digits, out number);
        }

        private static void AddList<T>(ref List<T> list, T value)
        {
            if (list == null)
            {
                list = new List<T>();
            }
            list.Add(value);
        }

        private static void InitializeMalcom(ref double[] maxTemps, ref double[] maxTempLineCounts, ref double[] minTemps, ref List<double>[] temps,
            ref int channelcount, ref int channelstartIndex, ref int channelendIndex, ref bool findstartline, ref bool hassamplingtime,
            Hashtable channelNumberByIndex, string[] token)
        {
            int startindex = 1;

            for (int j = startindex; j < token.Length; j++)
            {
                if (token[j].EndsWith("C)"))
                {
                    channelNumberByIndex.Add(j, j);
                    if (channelstartIndex == -1)
                    {
                        channelstartIndex = j;
                    }
                    channelendIndex = j;
                }

                if (channelstartIndex != -1 && j == token.Length - 1)
                {
                    channelcount = channelendIndex - channelstartIndex + 1;

                    if (channelcount > 0)
                    {
                        // Create Array
                        temps = new List<double>[channelcount];
                        maxTemps = new double[channelcount];
                        maxTempLineCounts = new double[channelcount];
                        minTemps = new double[channelcount];

                        // Initialize Array
                        for (int x = 0; x < channelcount; x++)
                        {
                            maxTemps[x] = -double.MaxValue;
                            minTemps[x] = 0;
                            maxTempLineCounts[x] = -1;
                        }
                        // Set Flag.
                        findstartline = true;
                        hassamplingtime = true;
                    }
                }
            }
        }

        private static void InitializeSmp306(ref double[] maxTemps, ref double[] maxTempLineCounts, ref double[] minTemps, ref List<double>[] temps,
            ref int channelcount, ref int channelstartIndex, ref int channelendIndex, ref bool findstartline, ref bool hassamplingtime,
            Hashtable channelNumberByIndex, string[] token)
        {
            int startindex = (StartsWithAt(token, 0, "CH1") && StartsWithAt(token, 1, "CH2")) ? 0 : 1;

            for (int ii = startindex; ii < token.Length; ii++)
            {
                if (token[ii].StartsWith("TC") || token[ii].StartsWith("CH"))
                {
                    if (!TryGetChannelNumber(token[ii], out var channelNumber))
                    {
                        continue;
                    }

                    channelNumberByIndex.Add(ii, channelNumber);
                    if (channelstartIndex == -1)
                    {
                        channelstartIndex = ii;
                    }
                    channelendIndex = ii;
                }

                if (channelstartIndex != -1 && ii == token.Length - 1)
                {
                    channelcount = channelendIndex - channelstartIndex + 1;
                    if (channelcount > 0)
                    {
                        temps = new List<double>[channelcount];
                        maxTemps = new double[channelcount];
                        maxTempLineCounts = new double[channelcount];
                        minTemps = new double[channelcount];
                        for (int x = 0; x < channelcount; x++)
                        {
                            maxTemps[x] = -double.MaxValue;
                            minTemps[x] = 0;
                            maxTempLineCounts[x] = -1;
                        }
                        findstartline = true;
                        hassamplingtime = true;
                    }
                }
            }
        }

        private static void InitializeProfile2(ref double[] maxTemps, ref double[] maxTempLineCounts, ref double[] minTemps, ref List<double>[] temps,
            ref int channelcount, ref int channelstartIndex, ref int channelendIndex, ref bool findstartline, ref bool hassamplingtime,
            Hashtable channelNumberByIndex, string[] token)
        {
            int startindex = (StartsWithAt(token, 0, "CH1") && StartsWithAt(token, 1, "CH2")) ? 0 : 1;

            for (int ii = startindex; ii < token.Length; ii++)
            {
                if (token[ii].StartsWith("TC") || token[ii].StartsWith("CH"))
                {
                    if (!TryGetChannelNumber(token[ii], out var channelNumber))
                    {
                        continue;
                    }

                    channelNumberByIndex.Add(ii, channelNumber);
                    if (channelstartIndex == -1)
                    {
                        channelstartIndex = ii;
                    }
                    channelendIndex = ii;
                }

                if (channelstartIndex != -1 && ii == token.Length - 1)
                {
                    channelcount = channelendIndex - channelstartIndex + 1;
                    if (channelcount > 0)
                    {
                        temps = new List<double>[channelcount];
                        maxTemps = new double[channelcount];
                        maxTempLineCounts = new double[channelcount];
                        minTemps = new double[channelcount];
                        for (int x = 0; x < channelcount; x++)
                        {
                            maxTemps[x] = -double.MaxValue;
                            minTemps[x] = 0;
                            maxTempLineCounts[x] = -1;
                        }
                        findstartline = true;
                        hassamplingtime = true;
                    }
                }
            }
        }

        private static void InitializeProfile3(ref double[] maxTemps, ref double[] maxTempLineCounts, ref double[] minTemps, ref List<double>[] temps,
            ref int channelcount, ref int channelstartIndex, ref int channelendIndex, ref bool findstartline, ref bool hassamplingtime,
            Hashtable channelNumberByIndex, string[] token)
        {
            int startindex = (StartsWithAt(token, 0, "CH1") && StartsWithAt(token, 1, "CH2")) ? 0 : 1;

            for (int ii = startindex; ii < token.Length; ii++)
            {
                if (token[ii].StartsWith("TC") || token[ii].StartsWith("CH"))
                {
                    if (!TryGetChannelNumber(token[ii], out var channelNumber))
                    {
                        continue;
                    }

                    channelNumberByIndex.Add(ii, channelNumber);
                    if (channelstartIndex == -1)
                    {
                        channelstartIndex = ii;
                    }
                    channelendIndex = ii;
                }

                if (channelstartIndex != -1 && ii == token.Length - 1)
                {
                    channelcount = channelendIndex - channelstartIndex + 1;
                    if (channelcount > 0)
                    {
                        temps = new List<double>[channelcount];
                        maxTemps = new double[channelcount];
                        maxTempLineCounts = new double[channelcount];
                        minTemps = new double[channelcount];
                        for (int x = 0; x < channelcount; x++)
                        {
                            maxTemps[x] = -double.MaxValue;
                            minTemps[x] = 0;
                            maxTempLineCounts[x] = -1;
                        }
                        findstartline = true;
                        hassamplingtime = true;
                    }
                }
            }
        }

        private static void InitializeUisys(ref double[] maxTemps, ref double[] maxTempLineCounts, ref double[] minTemps, ref List<double>[] temps,
            ref int channelcount, ref int channelstartIndex, ref int channelendIndex, ref bool findstartline, ref bool hassamplingtime,
            Hashtable channelNumberByIndex, string[] token)
        {
            int startindex = (StartsWithAt(token, 0, "CH1") && StartsWithAt(token, 1, "CH2")) ? 0 : 1;

            for (int ii = startindex; ii < token.Length; ii++)
            {
                if (token[ii].StartsWith("TC") || token[ii].StartsWith("CH"))
                {
                    if (!TryGetChannelNumber(token[ii], out var channelNumber))
                    {
                        continue;
                    }

                    channelNumberByIndex.Add(ii, channelNumber);
                    if (channelstartIndex == -1)
                    {
                        channelstartIndex = ii;
                    }
                    channelendIndex = ii;
                }

                if (channelstartIndex != -1 && ii == token.Length - 1)
                {
                    channelcount = channelendIndex - channelstartIndex + 1;
                    if (channelcount > 0)
                    {
                        temps = new List<double>[channelcount];
                        maxTemps = new double[channelcount];
                        maxTempLineCounts = new double[channelcount];
                        minTemps = new double[channelcount];
                        for (int x = 0; x < channelcount; x++)
                        {
                            maxTemps[x] = -double.MaxValue;
                            minTemps[x] = 0;
                            maxTempLineCounts[x] = -1;
                        }
                        findstartline = true;
                        hassamplingtime = true;
                    }
                }
            }
        }

        private static void InitializeKic(ref double[] maxTemps, ref double[] maxTempLineCounts, ref double[] minTemps, ref List<double>[] temps,
            ref int channelcount, ref int channelstartIndex, ref int channelendIndex, ref bool findstartline, ref bool hassamplingtime,
            Hashtable channelNumberByIndex, string[] token)
        {
            int startindex = (StartsWithAt(token, 0, "CH1") && StartsWithAt(token, 1, "CH2")) ? 0 : 1;

            for (int ii = startindex; ii < token.Length; ii++)
            {
                if (token[ii].StartsWith("TC") || token[ii].StartsWith("CH"))
                {
                    if (!TryGetChannelNumber(token[ii], out var channelNumber))
                    {
                        continue;
                    }

                    channelNumberByIndex.Add(ii, channelNumber);
                    if (channelstartIndex == -1)
                    {
                        channelstartIndex = ii;
                    }
                    channelendIndex = ii;
                }

                if (channelstartIndex != -1 && ii == token.Length - 1)
                {
                    channelcount = channelendIndex - channelstartIndex + 1;
                    if (channelcount > 0)
                    {
                        temps = new List<double>[channelcount];
                        maxTemps = new double[channelcount];
                        maxTempLineCounts = new double[channelcount];
                        minTemps = new double[channelcount];
                        for (int x = 0; x < channelcount; x++)
                        {
                            maxTemps[x] = -double.MaxValue;
                            minTemps[x] = 0;
                            maxTempLineCounts[x] = -1;
                        }
                        findstartline = true;
                        hassamplingtime = true;
                    }
                }
            }
        }

        private static void InitializeSmp612(
            ref double[] maxTemps,
            ref double[] maxTempLineCounts,
            ref double[] minTemps,
            ref List<double>[] temps,
            ref int sensorChannelCount,
            ref int sensorChannelStartIndex,
            ref int sensorChannelEndIndex,
            ref bool findstartline,
            ref bool hassamplingtime,
            Hashtable channelNumberByIndex,
            string[] splitedLine)
        {
            for (int i = 0; i < splitedLine.Length; i++)
            {
                // 센서 정보 열이면?
                if (splitedLine[i].StartsWith("CH"))
                {
                    if (!TryGetChannelNumber(splitedLine[i], out var channelNumber))
                    {
                        continue;
                    }

                    channelNumberByIndex.Add(i, channelNumber);

                    if (sensorChannelStartIndex == -1)
                    {
                        sensorChannelStartIndex = i;
                    }
                    sensorChannelEndIndex = i;
                }

                // 마지막 열이면?
                if (sensorChannelStartIndex != -1 && i == splitedLine.Length - 1)
                {
                    sensorChannelCount = sensorChannelEndIndex - sensorChannelStartIndex + 1;

                    // 센서 채널 수가 정해지면 정보 배열들을 초기화한다.
                    if (sensorChannelCount > 0)
                    {
                        temps = new List<double>[sensorChannelCount];
                        maxTemps = new double[sensorChannelCount];
                        maxTempLineCounts = new double[sensorChannelCount];
                        minTemps = new double[sensorChannelCount];

                        for (int x = 0; x < sensorChannelCount; x++)
                        {
                            maxTemps[x] = -double.MaxValue;
                            minTemps[x] = 0;
                            maxTempLineCounts[x] = -1;
                        }

                        findstartline = true;
                        hassamplingtime = true;
                    }
                }
            }
        }

        private static void InitializeProfiler1(ref double[] maxTemps, ref double[] maxTempLineCounts, ref double[] minTemps, ref List<double>[] temps, ref int channelcount, ref int channelstartIndex, ref int channelendIndex, ref bool findstartline, Hashtable channelNumberByIndex, string[] token)
        {
            for (int ii = 2; ii < token.Length; ii++)
            {
                if (token[ii].StartsWith("CHANNEL"))
                {
                    channelNumberByIndex.Add(ii, Convert.ToInt32(token[ii].Substring(7)));
                    if (channelstartIndex == -1)
                    {
                        channelstartIndex = ii;
                    }
                    channelendIndex = ii;

                    if (ii == token.Length - 1)
                    {
                        channelcount = channelendIndex - channelstartIndex + 1;
                        if (channelcount > 0)
                        {
                            temps = new List<double>[channelcount];
                            maxTemps = new double[channelcount];
                            maxTempLineCounts = new double[channelcount];
                            minTemps = new double[channelcount];
                            for (int x = 0; x < channelcount; x++)
                            {
                                maxTemps[x] = -double.MaxValue;
                                minTemps[x] = 0;
                                maxTempLineCounts[x] = -1;
                            }
                            findstartline = true;
                        }
                    }
                }
            }
        }

        public static string GetPostfixInteger(string str, ref string prefix)
        {
            if (!string.IsNullOrEmpty(str))
            {
                int end = str.Length - 1;
                if (char.IsDigit(str[end]))
                {
                    for (int i = end; i >= 0; i--)
                    {
                        if (!char.IsDigit(str[i]))
                        {
                            prefix = str.Substring(0, i + 1);
                            return str.Substring(i + 1);
                        }
                    }
                    return str;
                }
            }
            return null;
        }

    }
}
