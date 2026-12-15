using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using TsmReference;

namespace RTPM
{
    /// <summary>
    /// RTPM(리플로우 프로파일 측정/분석)에서 사용하는 "커스텀 레시피(패턴)" 설정을 통째로 담는 데이터 객체.
    /// - 레시피 허용범위(온도/시간/기울기 등)
    /// - 경고 한계(Warning Limit)
    /// - 그래프 표시 옵션/색상
    /// - 센서 표준 온도(Reference/Standard) 데이터
    /// - 채널별 캘리브레이션 데이터(그래프용)
    ///
    /// [Serializable]이므로 BinaryFormatter로 파일에 저장되는 구조.
    /// </summary>
    [Serializable]
    public class RTPMsCustomPattern
    {
        /// <summary>
        /// PWI(Process Window Index) 퍼센트 한계값.
        /// - 기본 100(%)
        /// - SetPWIPercent getter에서 50~150 범위를 벗어나면 100으로 강제 리셋함.
        /// </summary>
        private int PWIPercent = 100;

        /// <summary>
        /// 컨베이어 속도(기본 단위: cm/min).
        /// </summary>
        private double CVSpeed = 32d; // Cm/min

        /// <summary>
        /// 컨베이어 폭 한계치 (기본 단위: mm).
        /// </summary>
        private int CVLimit = 10;

        /// <summary>
        /// 레시피 항목(6개)에 대해 "검사 여부(사용 여부)"를 지정.
        /// </summary>
        private bool[] isCheckReicpe = { false, true, true, false, false, false };

        /// <summary>
        /// 레시피 항목(6개)에 대해 경고 한계(WarningLimit) 검사 여부.
        /// </summary>
        private bool[] isCheckWarningLimit = { false, true, true, false, false, false };

        /// <summary>
        /// 레시피별 온도 범위(최소/최대) 테이블.
        /// [6,2] 형태로 보이며 각 행이 레시피 단계, 열 0=min, 열 1=max.
        /// 예: { {50,150}, {150,180}, ... }
        /// </summary>
        private double[,] recipeTemps = { { 50, 150 }, { 150, 180 }, { 180, 220 }, { 220, 220 }, { 220, 270 }, { 200, 140 } };

        /// <summary>
        /// 레시피별 시간/기울기 범위 테이블.
        /// 항목 의미는 단계마다 다를 수 있음.
        /// - 어떤 단계는 sec 범위(예: 예열 시간)
        /// - 어떤 단계는 ℃/S 기울기 범위(예: 승온 기울기)
        /// </summary>
        private double[,] recipeTimes = { { 1, 3 }, { 50, 100 }, { 1, 3 }, { 20, 60 }, { 0, 0 }, { -1, -3 } };

        /// <summary>
        /// 레시피별 경고 한계(Warning Limits) 테이블.
        /// int[6,2] 형태.
        /// getter(SetRecipWarningLimits)에서 [i,0] >= [i,1]이 되도록 swap 정렬.
        /// 즉 0번을 "큰 값", 1번을 "작은 값"으로 유지하려는 규칙이 있음.
        /// </summary>
        private int[,] recipeWaringLimits = { { 10, 5 }, { 10, 5 }, { 10, 5 }, { 10, 5 }, { 10, 5 }, { 10, 5 } };
        /// <summary>
        /// SPC min/max 범위
        /// </summary>
        private double[,] recipeMinMaxFromSPC = { { 1, -1 }, { 1, -1 }, { 1, -1 }, { 1, -1 }, { 1, -1 }, { 1, -1 } };

        /// <summary>
        /// UI/출력용 레시피 항목 타이틀(한글).
        /// [6,2] 형태로 각 단계에 대해 "온도" / "시간 or 기울기" 같은 2개 라벨을 가지고 있음.
        /// </summary>
        private string[,] recipeTitles = { { "1차 승온 온도", "1차 승온 온도(기울기)" },
                                          { "예열 온도", "예열 시간"},
                                          { "2차 승온 온도", "2차 승온 온도(기울기)" },
                                          { "가열 온도", "가열 시간" },
                                          { "최고 온도", ""},
                                          { "냉각 온도", "냉각 온도(기울기)" }};

        /// <summary>
        /// 캘리브레이션 데이터 시작 시점
        /// </summary>
        private double calibrationStartTime = 0d;
        /// <summary>
        /// 채널별 캘리브레이션 데이터 리스트.
        /// - Pv.CHANNEL_COUNT 길이 배열
        /// - 각 원소가 List<double> (온도 포인트들)
        /// </summary>
        private List<double>[] calibrationDatas = new List<double>[Pv.CHANNEL_COUNT];
        private List<double> sensorStandardTemps= new List<double>();
        private double samplingTime = 1;

        private bool isMaxTempMaxValue = true;
        private bool isCoolDownTemUseMaxSlope;
        private bool isRampUpUseToReflowTemp;

        [OptionalField]
        private bool useRamp1TimeCriterion;
        [OptionalField]
        private double ramp1TimeLcl = 30d;
        [OptionalField]
        private double ramp1TimeUcl = 120d;

        public bool UseRamp1TimeCriterion
        {
            get { return useRamp1TimeCriterion; }
            set { useRamp1TimeCriterion = value; }
        }

        public double Ramp1TimeLcl
        {
            get { return ramp1TimeLcl; }
            set { ramp1TimeLcl = value; }
        }

        public double Ramp1TimeUcl
        {
            get { return ramp1TimeUcl; }
            set { ramp1TimeUcl = value; }
        }

        [OnDeserializing]
        private void InitializeRamp1Criterion(StreamingContext context)
        {
            // Older recipes have no time criterion fields. Keep their slope mode.
            useRamp1TimeCriterion = false;
            ramp1TimeLcl = 30d;
            ramp1TimeUcl = 120d;
        }

        public static void ApplyRamp1TimeCriterion(double elapsedTime, double lowerLimit, double upperLimit,
            int pwiLimit, double[] results, bool[] oks)
        {
            bool valid = !double.IsNaN(elapsedTime) && !double.IsInfinity(elapsedTime) && elapsedTime > 0d
                && !double.IsNaN(lowerLimit) && !double.IsInfinity(lowerLimit) && lowerLimit > 0d
                && !double.IsNaN(upperLimit) && !double.IsInfinity(upperLimit) && upperLimit > lowerLimit;
            double halfRange = (upperLimit - lowerLimit) * 0.5d;
            double pwi = valid ? 100d * (elapsedTime - (lowerLimit + halfRange)) / halfRange : double.NaN;
            results[0] = Math.Round(elapsedTime, 3);
            results[1] = Math.Round(pwi, 3);
            // results[2] remains the measured slope, displayed for reference.
            oks[0] = valid && lowerLimit <= elapsedTime && elapsedTime <= upperLimit;
            oks[1] = valid && -pwiLimit <= pwi && pwi <= pwiLimit;
            oks[2] = oks[0];
        }

        /// <summary>
        /// 이전 레시피의 채널 값과 표시 설정을 보존하면서 현재 채널 용량으로 확장합니다.
        /// </summary>
        [OnDeserialized]
        private void InitializeChannelCapacity(StreamingContext context)
        {
            EnsureCalibrationDataCapacity();
            ViewTCChannel = EnsureChannelViews(ViewTCChannel);
            ViewCHChannel = EnsureChannelViews(ViewCHChannel);
            ColorTCChannel = EnsureChannelColors(ColorTCChannel);
            ColorCHChannel = EnsureChannelColors(ColorCHChannel);
            BoundaryTmpsCH = EnsureChannelBoundaries(BoundaryTmpsCH);
            BoundaryTimesCH = EnsureChannelBoundaries(BoundaryTimesCH);
            BoundaryTmpsTC = EnsureChannelBoundaries(BoundaryTmpsTC);
            BoundaryTimesTC = EnsureChannelBoundaries(BoundaryTimesTC);
        }

        /// <summary>
        /// 기존 구간 경곗값을 보존하면서 채널 배열의 용량을 확장합니다.
        /// </summary>
        private static double[,,] EnsureChannelBoundaries(double[,,] values)
        {
            if (values != null && values.GetLength(0) >= Pv.CHANNEL_COUNT) return values;
            int sections = values == null ? 6 : values.GetLength(1);
            int bounds = values == null ? 2 : values.GetLength(2);
            var expanded = new double[Pv.CHANNEL_COUNT, sections, bounds];
            if (values != null)
                for (int channel = 0; channel < values.GetLength(0); channel++)
                    for (int section = 0; section < sections; section++)
                        for (int bound = 0; bound < bounds; bound++)
                            expanded[channel, section, bound] = values[channel, section, bound];
            return expanded;
        }

        private bool[] ViewTCChannel;
        private string[] ColorTCChannel;
        private bool[] ViewCHChannel;
        private string[] ColorCHChannel;

        private bool[] ViewRunProfileRecipe = { true, true, true, true, true, true };

        private bool[] GraphViews = { true, false, true, true, false, true, true, true, false }; // 입구출구센서, 레시피범위, 존보기, 존온도, 존Grid, RTPM센서, RTPM온도, Standard센서, Standard온도
        private string[] GraphColors = { "Red", "Green", "DarkViolet", "Black", "ForestGreen", "DeepPink", "Blue", "Crimson", "BlueViolet" };

        private int maxViewX = 5000;
        private int maxViewY = 400;

        //viewer를 위한 정보 저장
        private int CVLength;
        private int TCChannelNo;
        private int DistanceSensor;
        private int[] DistanceTCandTCs;
        private int DistanceTCandZone;

        private int CvsUnit;
        private int zoneSize;
        private string[] zoneNames;
        private int[] zoneDistance;
        private int[] zoneTemps;
        private double MMICVSpeed;
        private List<double> sensorCurrentTemps;

        [NonSerialized]
        public static string[] RECIPENAME_SHORT_CUTS = { "SRT", "ST", "RUT", "RT", "M", "CDT" };

        public bool[] SetGraphViews
        {
            get
            {
                if (GraphViews == null)
                {
                    GraphViews = new bool[] { true, false, true, true, false, true, true, true, false }; // 입구출구센서, 레시피범위, 존보기, 존온도, 존Grid, RTPM센서, RTPM온도, Standard센서, Standard온도
                }
                return GraphViews;
            }
            set
            {
                GraphViews = value;
            }
        }

        public string[] SetGraphColors
        {
            get
            {
                if (GraphColors == null)
                {
                    GraphColors = new string[] { "Red", "Green", "DarkViolet", "Black", "ForestGreen", "DeepPink", "Blue", "Crimson", "BlueViolet" };
                }
                return GraphColors;
            }
            set
            {
                GraphColors = value;
            }
        }

        public string[] SetColorTCChannel
        {
            get
            {
                ColorTCChannel = EnsureChannelColors(ColorTCChannel);
                return ColorTCChannel;
            }
            set
            {
                ColorTCChannel = value;
            }
        }

        public string[] SetColorCHChannel
        {
            get
            {
                ColorCHChannel = EnsureChannelColors(ColorCHChannel);
                return ColorCHChannel;
            }
            set
            {
                ColorCHChannel = value;
            }
        }

        public bool[] SetViewTCChannel
        {
            get
            {
                ViewTCChannel = EnsureChannelViews(ViewTCChannel);
                return ViewTCChannel;
            }
            set
            {
                ViewTCChannel = value;
            }
        }

        public bool[] SetViewCHChannel
        {
            get
            {
                ViewCHChannel = EnsureChannelViews(ViewCHChannel);
                return ViewCHChannel;
            }
            set
            {
                ViewCHChannel = value;
            }
        }

        /// <summary>
        /// 기존 레시피의 채널 색상 배열을 보존하면서 부족한 채널 색상만 기본값으로 채운다.
        /// </summary>
        private static string[] EnsureChannelColors(string[] colors)
        {
            var defaults = GetDefaultChannelColors();
            if (colors == null)
            {
                return defaults;
            }
            if (colors.Length >= Pv.CHANNEL_COUNT)
            {
                return colors;
            }

            // 저장된 채널 색상은 유지하고 부족한 채널에만 기본 색상을 채운다.
            var expanded = new string[Pv.CHANNEL_COUNT];
            Array.Copy(colors, expanded, colors.Length);
            for (int i = colors.Length; i < expanded.Length; i++)
            {
                expanded[i] = defaults[i];
            }
            return expanded;
        }

        private static string[] GetDefaultChannelColors()
        {
            return new string[Pv.CHANNEL_COUNT]
            {
                "Fuchsia", "DarkRed", "OrangeRed", "Gold",
                "OliveDrab", "GreenYellow", "Green", "MediumSpringGreen",
                "MediumBlue", "Red", "Blue", "Black",
                "DarkOrange", "Teal", "Purple", "DeepSkyBlue"
            };
        }

        /// <summary>
        /// 기존 레시피의 채널 표시 배열을 현재 최대 채널 수에 맞춰 확장한다.
        /// </summary>
        private static bool[] EnsureChannelViews(bool[] views)
        {
            if (views == null)
            {
                return new bool[Pv.CHANNEL_COUNT];
            }
            if (views.Length >= Pv.CHANNEL_COUNT)
            {
                return views;
            }

            var expanded = new bool[Pv.CHANNEL_COUNT];
            Array.Copy(views, expanded, views.Length);
            return expanded;
        }

        public bool[] SetViewRunProfileRecipe
        {
            get
            {
                if (ViewRunProfileRecipe == null)
                {
                    ViewRunProfileRecipe = new bool[] { true, true, true, true, true, true };
                }
                return ViewRunProfileRecipe;
            }
            set
            {
                ViewRunProfileRecipe = value;
            }
        }

        public int SetPWIPercent
        {
            get
            {
                if (PWIPercent < 50 || PWIPercent > 150)
                {
                    PWIPercent = 100;
                }
                return PWIPercent;
            }
            set
            {
                PWIPercent = value;
            }
        }

        public double SetCVSpeed
        {
            get
            {
                return CVSpeed;
            }
            set
            {
                CVSpeed = value;
            }
        }

        public int SetCVLimit
        {
            get
            {
                return CVLimit;
            }
            set
            {
                CVLimit = value;
            }
        }

        public bool[] IsCheckRecipe
        {
            get
            {
                return isCheckReicpe;
            }
            set
            {
                isCheckReicpe = value;
            }
        }

        public double[,] SetRecipeTemps
        {
            get
            {
                return recipeTemps;
            }
            set
            {
                recipeTemps = value;
            }
        }

        public double[,] SetRecipeTimes
        {
            get
            {
                return recipeTimes;
            }
            set
            {
                recipeTimes = value;
            }
        }

        public int[,] SetRecipWarningLimits
        {
            get
            {
                for (int i = 0; i < recipeWaringLimits.GetLength(0); i++)
                {
                    if (recipeWaringLimits[i, 0] < recipeWaringLimits[i, 1])
                    {
                        int temp = recipeWaringLimits[i, 0];
                        recipeWaringLimits[i, 0] = recipeWaringLimits[i, 1];
                        recipeWaringLimits[i, 1] = temp;
                    }
                }
                return recipeWaringLimits;
            }
            set
            {
                recipeWaringLimits = value;
            }
        }

        public double[,] SetRecipeMinMaxFromSPC
        {
            get
            {
                if (recipeMinMaxFromSPC == null)
                {
                    recipeMinMaxFromSPC = new double[6, 2] { { 1, -1 }, { 1, -1 }, { 1, -1 }, { 1, -1 }, { 1, -1 }, { 1, -1 } };
                }
                return recipeMinMaxFromSPC;
            }
            set
            {
                recipeMinMaxFromSPC = value;
            }
        }

        public string[,] SetRecipeTitles
        {
            get
            {
                return recipeTitles;
            }
            set
            {
                recipeTitles = value;
            }
        }

        public double SetCalibrationStartTime
        {
            get
            {
                return calibrationStartTime;
            }
            set
            {
                calibrationStartTime = value;
            }
        }

        public List<double>[] GetProfileChDataAll()
        {
            EnsureCalibrationDataCapacity();
            return calibrationDatas;
        }

        public List<double> GetProfileChData(int channel)
        {
            EnsureCalibrationDataCapacity();
            return calibrationDatas[channel];
        }

        public void SetCalibrationDatas(int channel, List<double> points)
        {
            EnsureCalibrationDataCapacity();
            if (calibrationDatas[channel] == null)
            {
                calibrationDatas[channel] = new List<double>();
            }
            if (calibrationDatas[channel] != null && calibrationDatas[channel].Count > 0)
            {
                calibrationDatas[channel].Clear();
            }
            if (points != null && points.Count > 0)
            {
                calibrationDatas[channel].AddRange(points);
            }
        }

        public void AddCalibrationDatas(int channel, double temp)
        {
            EnsureCalibrationDataCapacity();
            if (calibrationDatas[channel] == null)
            {
                calibrationDatas[channel] = new List<double>();
            }
            calibrationDatas[channel].Add(temp);
        }

        public void ClearSetCalibrationDatas()
        {
            EnsureCalibrationDataCapacity();
            if (calibrationDatas != null)
            {
                for (int i = 0; i < calibrationDatas.Length; i++)
                {
                    if (calibrationDatas[i] != null)
                    {
                        calibrationDatas[i].Clear();
                    }
                }
            }
        }

        /// <summary>
        /// 기존 레시피가 12채널 보정 배열로 역직렬화되어도 현재 채널 수까지 확장한다.
        /// </summary>
        private void EnsureCalibrationDataCapacity()
        {
            if (calibrationDatas == null)
            {
                calibrationDatas = new List<double>[Pv.CHANNEL_COUNT];
                return;
            }
            if (calibrationDatas.Length >= Pv.CHANNEL_COUNT)
            {
                return;
            }

            // 기존 레시피 파일은 12채널 보정 배열로 역직렬화될 수 있다.
            var expanded = new List<double>[Pv.CHANNEL_COUNT];
            Array.Copy(calibrationDatas, expanded, calibrationDatas.Length);
            calibrationDatas = expanded;
        }

        public double SetSamplingTime
        {
            get
            {
                return samplingTime;
            }
            set
            {
                samplingTime = value;
            }
        }

        public bool[] IsCheckWarningLimit
        {
            get
            {
                return isCheckWarningLimit;
            }
            set
            {
                isCheckWarningLimit = value;
            }
        }

        public void SetSensorStandardTemps(List<double> temps)
        {
            SetSensorStandardTemps(temps, false);
        }

        /// <summary>
        /// 2026-04-25 ssy: force=true이면 값이 전부 0이어도 기준 온도를 세팅한다.
        /// 프로파일 가져오기 시 센서가 0이어도 "이 시점이 기준"이므로 세팅 필요.
        /// </summary>
        public void SetSensorStandardTemps(List<double> temps, bool force)
        {
            if (temps == null)
            {
                if (sensorStandardTemps != null)
                {
                    sensorStandardTemps.Clear();
                }
                sensorStandardTemps = null;
                return;
            }
            bool AllTempZero = true;
            int count = 0;
            for (int i = 0; i < temps.Count; i++)
            {
                if ((double)temps[i] != 0)
                {
                    count++;
                }
                if (count > 3)
                {
                    AllTempZero = false;
                    break;
                }
            }
            if (!AllTempZero || force)
            {
                if (sensorStandardTemps == null)
                {
                    sensorStandardTemps = new List<double>();
                }
                sensorStandardTemps.Clear();
                for (int i = 0; i < temps.Count; i++)
                {
                    sensorStandardTemps.Add(temps[i]);
                }
            }
        }

        public bool IsEmptySensorStandardTemps()
        {
            return sensorStandardTemps == null || sensorStandardTemps.Count == 0;
        }

        public List<double> GetRefRtpmSensorTemps()
        {
            return sensorStandardTemps;
        }

        public List<double> SetSensorCurrentTemps
        {
            get
            {
                return sensorCurrentTemps;
            }
            set
            {
                sensorCurrentTemps = value;
            }
        }

        public bool UseRamp2PeakTemp { get; set; }

        public bool UseCoolingTmpLclAsPeakTmp
        {
            get
            {
                return isMaxTempMaxValue;
            }
            set
            {
                isMaxTempMaxValue = value;
            }
        }

        public bool IsCoolDownTemUseMaxSlope
        {
            get
            {
                return isCoolDownTemUseMaxSlope;
            }
            set
            {
                isCoolDownTemUseMaxSlope = value;
            }
        }

        public bool Use2ndSoakTmpUclAsReflowTmpLcl
        {
            get
            {
                return isRampUpUseToReflowTemp;
            }
            set
            {
                isRampUpUseToReflowTemp = value;
            }
        }

        public int MaxViewX
        {
            get
            {
                return maxViewX;
            }
            set
            {
                maxViewX = value;
            }
        }

        public int MaxViewY
        {
            get
            {
                return maxViewY;
            }
            set
            {
                maxViewY = value;
            }
        }

        public int SetCVLength
        {
            get
            {
                return CVLength;
            }
            set
            {
                CVLength = value;
            }
        }

        public int SetTCChannelNo
        {
            get
            {
                return TCChannelNo;
            }
            set
            {
                TCChannelNo = value;
            }
        }

        public int SetDistanceSensor
        {
            get
            {
                return DistanceSensor;
            }
            set
            {
                DistanceSensor = value;
            }
        }

        public int[] SetDistanceTCAndTCs
        {
            get
            {
                return DistanceTCandTCs;
            }
            set
            {
                DistanceTCandTCs = value;
            }
        }

        public int GetDistanceTCFromFirstTC(int index)
        {
            int dist = 0;
            for (int i = 0; i < index; i++)
            {
                if (i >= SetDistanceTCAndTCs.Length)
                {
                    dist += SetDistanceTCAndTCs[SetDistanceTCAndTCs.Length - 1];
                }
                else
                {
                    dist += SetDistanceTCAndTCs[i];
                }
            }
            return dist;
        }

        public int SetDistanceTCandZone
        {
            get
            {
                return DistanceTCandZone;
            }
            set
            {
                DistanceTCandZone = value;
            }
        }

        public int SetZoneSize
        {
            get
            {
                return zoneSize;
            }
            set
            {
                zoneSize = value;
            }
        }

        public string[] SetZoneNames
        {
            get
            {
                return zoneNames;
            }
            set
            {
                zoneNames = value;
            }
        }

        public int[] SetZoneDistance
        {
            get
            {
                return zoneDistance;
            }
            set
            {
                zoneDistance = value;
            }
        }

        public int[] SetZoneTemps
        {
            get
            {
                return zoneTemps;
            }
            set
            {
                zoneTemps = value;
            }
        }

        public int SetCvsUnit
        {
            get
            {
                return CvsUnit;
            }
            set
            {
                CvsUnit = value;
            }
        }

        public double SetMMICVSpeed
        {
            get
            {
                return MMICVSpeed;
            }
            set
            {
                MMICVSpeed = value;
            }
        }

        private string GetToString()
        {
            try
            {
                string ret = "[Default]" + "\r\n";
                ret += "PWI Limit," + PWIPercent + "\r\n";
                ret += "CVSpeed," + CVSpeed + "\r\n";
                ret += "SamplingTime," + samplingTime + "\r\n";

                ret += "\r\n" + "[Recipes]" + "\r\n";
                ret += "No,Name,Range Min ~ Max,Unit,Use" + "\r\n";
                ret += "1," + recipeTitles[0, 0] + "," + +recipeTemps[0, 0] + "~" + recipeTemps[0, 1] + ",℃," + isCheckReicpe[0] + "\r\n";
                ret += useRamp1TimeCriterion
                    ? "1,Soak Rising Time," + ramp1TimeLcl + "~" + ramp1TimeUcl + ",sec," + isCheckReicpe[0] + "\r\n"
                    : "1," + recipeTitles[0, 1] + "," + recipeTimes[0, 0] + "~" + recipeTimes[0, 1] + ",℃/S," + isCheckReicpe[0] + "\r\n";

                ret += "2," + recipeTitles[1, 0] + "," + +recipeTemps[1, 0] + "~" + recipeTemps[1, 1] + ",℃," + isCheckReicpe[1] + "\r\n";
                ret += "2," + recipeTitles[1, 1] + "," + +recipeTimes[1, 0] + "~" + recipeTimes[1, 1] + ",sec," + isCheckReicpe[1] + "\r\n";

                if (isRampUpUseToReflowTemp)
                {
                    ret += "3," + recipeTitles[2, 0] + "," + +recipeTemps[2, 0] + ",℃," + isCheckReicpe[2] + "\r\n";
                    ret += "3," + recipeTitles[2, 1] + "," + +recipeTimes[2, 0] + "~" + recipeTimes[2, 1] + ",sec," + isCheckReicpe[2] + "\r\n";
                }
                else
                {
                    ret += "3," + recipeTitles[2, 0] + "," + +recipeTemps[2, 0] + "~" + recipeTemps[2, 1] + ",℃," + isCheckReicpe[2] + "\r\n";
                    ret += "3," + recipeTitles[2, 1] + "," + +recipeTimes[2, 0] + "~" + recipeTimes[2, 1] + ",℃/S," + isCheckReicpe[2] + "\r\n";
                }

                ret += "4," + recipeTitles[3, 0] + "," + +recipeTemps[3, 0] + ",℃," + isCheckReicpe[3] + "\r\n";
                ret += "4," + recipeTitles[3, 1] + "," + +recipeTimes[3, 0] + "~" + recipeTimes[3, 1] + ",sec," + isCheckReicpe[3] + "\r\n";

                ret += "5," + recipeTitles[4, 0] + "," + +recipeTemps[4, 0] + "~" + recipeTemps[4, 1] + ",℃," + isCheckReicpe[4] + "\r\n";

                ret += "6," + recipeTitles[5, 0] + "," + +recipeTemps[5, 0] + "~" + recipeTemps[5, 1] + ",℃," + isCheckReicpe[5] + "\r\n";
                ret += "6," + recipeTitles[5, 1] + "," + +recipeTimes[5, 0] + "~" + recipeTimes[5, 1] + ",℃/S," + isCheckReicpe[5] + "\r\n";

                ret += "UseRamp1TimeCriterion," + useRamp1TimeCriterion + "\r\n";
                ret += "Ramp1TimeLimits," + ramp1TimeLcl + "~" + ramp1TimeUcl + ",sec\r\n";
                ret += "Ramp1SlopeLimits," + recipeTimes[0, 0] + "~" + recipeTimes[0, 1] + ",℃/S\r\n";
                ret += "IsRampUpUseToReflowTemp," + recipeTitles[2, 0] + "," + isRampUpUseToReflowTemp + "\r\n";
                ret += "IsMaxTempMaxValue," + recipeTitles[5, 0] + "," + isMaxTempMaxValue + "\r\n";
                ret += "IsCoolDownTemUseMaxSlope," + recipeTitles[5, 0] + "," + isCoolDownTemUseMaxSlope + "\r\n";

                ret += "\r\n" + "[Temps]" + "\r\n";
                ret += "[TC Origin Sensor Temp]" + sensorStandardTemps?.Count + "ea\r\n";
                string ret2 = "";
                for (int i = 0; i < sensorStandardTemps?.Count; i++)
                {
                    ret += (i == 0 ? "" : ",") + "TC" + (i + 1);
                    ret2 += (i == 0 ? "" : ",") + sensorStandardTemps[i];
                }
                ret += "\r\n";
                ret += ret2;
                ret += "\r\n";
                ret += "\r\n" + "[Graph]" + "\r\n";
                int points = 0;
                int isFirstCHIndex = -1;
                for (int j = 0; j < calibrationDatas.Length; j++)
                {
                    if (calibrationDatas[j] != null && calibrationDatas[j].Count > 0)
                    {
                        if (isFirstCHIndex == -1)
                        {
                            ret += "CH" + (j + 1);
                            isFirstCHIndex = j;
                        }
                        else
                        {
                            ret += ",CH" + (j + 1);
                        }
                        if (points < calibrationDatas[j].Count)
                        {
                            points = calibrationDatas[j].Count;
                        }
                    }
                }
                ret += "\r\n";

                for (int i = 0; i < points; i++)
                {
                    for (int j = 0; j < calibrationDatas.Length; j++)
                    {
                        if (calibrationDatas[j] != null && calibrationDatas[j].Count > 0)
                        {
                            double v = 0f;
                            try
                            {
                                v = (double)calibrationDatas[j][i];
                                v = Math.Round(v, 2);
                            }
                            catch
                            {
                            }
                            if (j == isFirstCHIndex)
                            {
                                ret += v;
                            }
                            else
                            {
                                ret += "," + v;
                            }
                        }
                    }
                    ret += "\r\n";
                }
                return ret;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                return "";
            }
        }

        public void SaveAscii(string filename)
        {
            string toString = GetToString();
            if (!string.IsNullOrEmpty(toString))
            {
                try
                {
                    using (FileStream st = new FileStream(filename, FileMode.Create))
                    {
                        using (StreamWriter writer = new StreamWriter(st, Encoding.Default))
                        {

                            writer.Write(toString);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }

        #region Version 6.4.2.1
        public double[,,] BoundaryTmpsCH = new double[Pv.CHANNEL_COUNT, 6, 2];

        public double[,,] BoundaryTimesCH = new double[Pv.CHANNEL_COUNT, 6, 2];

        public double[,,] BoundaryTmpsTC = new double[Pv.CHANNEL_COUNT, 6, 2];

        public double[,,] BoundaryTimesTC = new double[Pv.CHANNEL_COUNT, 6, 2];

        public bool IsResultsRound = false;
        #endregion

        // Saved measurement identity and windows keep log analysis independent of current settings.
        [OptionalField] public bool UisysAnalysisEnabled;
        [OptionalField] public int UisysRamp1Window;
        [OptionalField] public int UisysRamp3Window;
        [OptionalField] public int UisysCoolingWindow;

        public int SelectedAnalysisType = (int)AnalysisType.Default;
    }

    public class RcpSetting
    {
        const int VERSION = 1;

        private static string ChangeExtension(string filename, string ext)
        {
            return Path.GetDirectoryName(filename) + "\\" + Path.GetFileNameWithoutExtension(filename) + "." + ext;
        }

        public static bool Save(RTPMsCustomPattern recipe, string filename)
        {
            return Save(recipe, filename, true);
        }

        public static bool Save(RTPMsCustomPattern recipe, string filename, bool saveToAscii)
        {
            try
            {
                using (Stream stream = System.IO.File.Create(filename))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(stream, VERSION);
                    bf.Serialize(stream, recipe);
                }

                if (saveToAscii)
                {
                    recipe.SaveAscii(ChangeExtension(filename, "csv"));
                }

            }
            catch
            {
                return false;
            }
            //finally
            //{
            //    if ( stream != null )
            //    {
            //        stream.Close();
            //    }
            //}
            return File.Exists(filename);
        }

        public static RTPMsCustomPattern Load(string filename, bool notExistSave)
        {
            RTPMsCustomPattern recipe = null;
            try
            {
                BinaryFormatter formatter = new BinaryFormatter();
                using (Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    if ((int)formatter.Deserialize(stream) == VERSION)
                    {
                        recipe = (RTPMsCustomPattern)formatter.Deserialize(stream);
                    }
                }

                
            }
            catch
            {
            }
            //finally
            //{
            //    if ( stream != null )
            //    {
            //        stream.Close();
            //    }
            //}

            if (recipe == null)
            {
                recipe = new RTPMsCustomPattern();
                if (notExistSave)
                    Save(recipe, filename);
            }

            return recipe;
        }
    }
}
