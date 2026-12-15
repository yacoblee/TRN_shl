using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace RTPM
{
    /// <summary>
    /// RTPM 설정 클래스
    /// </summary>
    public class CFG
    {
        #region static

        /// <summary>
        /// RTPM1 설정 데이터 파일의 파일 경로를 나타냅니다.
        /// </summary>
        private static readonly string _filePath1 = "Settings\\RTPM1.dat";
        /// <summary>
        /// RTPM2 설정 데이터 파일의 파일 경로를 나타냅니다.
        /// </summary>
        private static readonly string _filePath2 = "Settings\\RTPM2.dat";

        /// <summary>
        /// RPTM 설정파일을 Json 형식으로 가져옵니다.
        /// </summary>
        /// <param name="isFront">해당 설정이 프론트 설정인지 아닌지 판단</param>
        /// <returns>읽어온 CFG 객체</returns>
        public static CFG Get(bool isFront)
        {
            if (isFront)
            {
                JSON.FrJsonFile(out CFG dat, _filePath1);
                return dat;
            }
            else
            {
                JSON.FrJsonFile(out CFG dat, _filePath2);
                return dat;
            }
        }

        /// <summary>
        /// 설정을 JSON 형식으로 RTPM 설정파일에 저장합니다.
        /// </summary>
        /// <param name="cfg"></param>
        /// <param name="isFront"></param>
        public static void Set(CFG cfg, bool isFront)
        {
            if (isFront)
            {
                JSON.ToJsonFile(cfg, _filePath1);
            }
            else
            {
                JSON.ToJsonFile(cfg, _filePath2);
            }
        }

        #endregion

        /// <summary>
        /// MMI 최대 Zone 개수
        /// </summary>
        public static int MMI_ZONE_MAX_COUNT = 19;
        /// <summary>
        /// 컨베이어 속도에 대한 측정 단위 목록을 나타내며, 센티미터/분(cm/min), 미터/분(m/min),
        /// 인치/분(in/min)을 포함합니다.
        /// </summary>
        public static string[] CVS_ITEMS = { "Cm/min", "M/min", "Inch/min" };
        /// <summary>
        /// Cm/min 에 대한 상수 값 0을 지정합니다.
        /// </summary>
        public const int CVS_CM = 0;
        /// <summary>
        /// M/min 에 대한 상수 값 0을 지정합니다.
        /// </summary>
        public const int CVS_M = 1;
        /// <summary>
        /// Inch/min 에 대한 상수 값 0을 지정합니다.
        /// </summary>
        public const int CVS_INCH = 2;

        public const string PROFILE_TSM = "T-PROFILER";
        public const string PROFILE_SMP_306 = "SMP306";
        public const string PROFILE_SMP_30X_LEGACY = "SMP-30X";
        public const string ProfileSMP308 = "SMP308";
        public const string PROFILE_CIRCUIT = "CIRCUIT";
        public const string PROFILE_SUPER_MOLE = "SUPERMOLE";
        public const string PROFILE_KICK = "KICK";
        public const string PROFILE_TSM_REAL = "TSM REAL";
        public const string PROFILE_UISYS = "UISYS";
        public const string PROFILE_SMP612 = "SMP612";
        public const string PROFILE_SMP609 = "SMP609";
        public const string PROFILE_EXCEL = PROFILE_SMP_306 + "/" + ProfileSMP308 + "/" + PROFILE_SUPER_MOLE + "/" + PROFILE_KICK + "/" + PROFILE_UISYS + " (*.xls;*.xlsx)|*.xls;*.xlsx";
        public const string PROFILE_FILTER = PROFILE_TSM + "/" + PROFILE_CIRCUIT + "/" + PROFILE_KICK + "/" + PROFILE_UISYS + " (*.csv)|*.csv";

        //private const string FILE_NAME = "Settings\\RTPMs.dat";
        //private const string REAR_FILE_NAME = "Settings\\RTPMs_Rear.dat";

        public const string PROFILE_MALCOM = "MALCOM";  // 말콤 추가.
        // 기존 설정 파일에는 KIC2로 저장되어 있을 수 있어 레거시 이름을 별도로 유지한다.
        public const string PROFILE_KIC2_LEGACY = "KIC2";
        public const string PROFILE_XPROFILER_LEGACY = "Xprofiler";
        public const string PROFILE_KIC2 = "KIC Profiler X5";
        public const string PROFILE_UI301A6V = "UI301A6V";

        private static readonly ProfilerModelDefinition[] ProfilerModelDefinitions =
        {
            new ProfilerModelDefinition(PROFILE_TSM_REAL, ProfileType.TSM_REAL),
            new ProfilerModelDefinition(PROFILE_SMP_306, ProfileType.SMP306),
            new ProfilerModelDefinition(PROFILE_SMP_30X_LEGACY, ProfileType.SMP306, "SMP30X", "SMP 30X", "SMP-306", "SMP306X"),
            new ProfilerModelDefinition(PROFILE_SUPER_MOLE, ProfileType.SUPER_MOLE),
            new ProfilerModelDefinition(PROFILE_CIRCUIT, ProfileType.CIRCUIT),
            new ProfilerModelDefinition(PROFILE_KICK, ProfileType.KIC1),
            new ProfilerModelDefinition(PROFILE_UISYS, ProfileType.UISYS),
            new ProfilerModelDefinition(PROFILE_MALCOM, ProfileType.MALCOM),
            // 기존 설정 파일의 KIC2/Xprofiler 값은 같은 모델의 레거시 별칭으로만 관리한다.
            new ProfilerModelDefinition(PROFILE_KIC2, ProfileType.KIC2, PROFILE_KIC2_LEGACY, PROFILE_XPROFILER_LEGACY, "X Profiler", "X-PROFILER"),
            new ProfilerModelDefinition(PROFILE_SMP612, ProfileType.SMP612),
            new ProfilerModelDefinition(PROFILE_SMP609, ProfileType.SMP609, "SMP-609", "SMP 609", "SMP609RFC", "SMP-609RFC"),
            new ProfilerModelDefinition(ProfileSMP308, ProfileType.SMP308),
            new ProfilerModelDefinition(PROFILE_UI301A6V, ProfileType.UI301A6V),
        };

        private sealed class ProfilerModelDefinition
        {
            public ProfilerModelDefinition(string displayName, ProfileType profileType, params string[] aliases)
            {
                DisplayName = displayName;
                ProfileType = profileType;
                Aliases = aliases ?? new string[0];
            }

            public string DisplayName { get; }

            public ProfileType ProfileType { get; }

            private string[] Aliases { get; }

            public bool Matches(string profilerModel)
            {
                if (string.Equals(DisplayName, profilerModel, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                for (int i = 0; i < Aliases.Length; i++)
                {
                    if (string.Equals(Aliases[i], profilerModel, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        private static ProfilerModelDefinition GetProfilerModelDefinition(string profilerModel)
        {
            if (string.IsNullOrEmpty(profilerModel))
            {
                return null;
            }

            for (int i = 0; i < ProfilerModelDefinitions.Length; i++)
            {
                if (ProfilerModelDefinitions[i].Matches(profilerModel))
                {
                    return ProfilerModelDefinitions[i];
                }
            }

            return null;
        }

        public static string[] GetProfilerModelDisplayNames()
        {
            var names = new string[ProfilerModelDefinitions.Length];
            for (int i = 0; i < ProfilerModelDefinitions.Length; i++)
            {
                names[i] = ProfilerModelDefinitions[i].DisplayName;
            }

            return names;
        }

        public static string GetProfilerModelDisplayName(string profilerModel)
        {
            var definition = GetProfilerModelDefinition(profilerModel);
            return definition == null ? profilerModel : definition.DisplayName;
        }

        public static ProfileType GetProfilerType(string profilerModel)
        {
            var definition = GetProfilerModelDefinition(profilerModel);
            return definition == null ? ProfileType.SMP306 : definition.ProfileType;
        }

        public string SetSequencer { get; set; } = "MMI ZONE";

        public string SetProfilerModel { get; set; } = PROFILE_SMP_306;

        /// <summary>
        /// 프로파일 타입 분류
        /// </summary>
        public ProfileType ProfileType
        {
            get
            {
                return GetProfilerType(SetProfilerModel);
            }
        }

        /// <summary>
        /// TC 채널 수
        /// </summary>
        public int SetTCChannelNo { get; set; } = 10;

        /// <summary>
        /// 온도 컨트롤 수
        /// </summary>
        public int SetTemperatureControlNo { get; set; } = 1;

        /// <summary>
        /// 첫번째 온도 컨트롤 주소
        /// </summary>
        public int SetFirstTemperatureControlAddr { get; set; } = 1;

        /// <summary>
        /// PCB 입구 센서
        /// </summary>
        public int SetPcbSensorNo { get; set; } = 1;

        /// <summary>
        /// TC 데이터 필터 적용 수
        /// </summary>
        public int SetFilteringCount { get; set; } = 1;

        /// <summary>
        /// PCB 크기 mm 단위
        /// </summary>
        public int SetPcbSize { get; set; } = 100;

        /// <summary>
        /// 컨베이어 밸트 길이 mm 단위
        /// </summary>
        public int SetCVLength { get; set; } = 3000;

        /// <summary>
        /// FTP Host IP
        /// </summary>
        public string SetIpAddress { get; set; } = "0.0.0.0";

        /// <summary>
        /// FTP Port
        /// </summary>
        public int SetPort { get; set; }

        /// <summary>
        /// FPT User Name
        /// </summary>
        public string SetUserName { get; set; }

        /// <summary>
        /// FPT Password
        /// </summary>
        public string SetPassword { get; set; }

        /// <summary>
        /// 장비명
        /// </summary>
        public string SetEquipment { get; set; }

        /// <summary>
        /// 설정 언어
        /// </summary>
        public string SetLanguage { get; set; } = "Korean";

        /// <summary>
        /// 데이터 저장 시간 (초)
        /// </summary>
        public int SetDataSaveTime { get; set; } = 30;

        /// <summary>
        /// 자동보기 사용여부
        /// </summary>
        public bool SetAutoViewer { get; set; }

        /// <summary>
        /// FTP RF 임시파일 저장 안함
        /// </summary>
        public bool IsNotSaveRfTemp { get; set; }

        /// <summary>
        /// FTP 백업 전체 사용 안함
        /// </summary>
        public bool IsNotBackUpAll { get; set; }

        /// <summary>
        /// PCB 감지 센서에서 첫번쨰 TC까지의 거리
        /// </summary>
        public int SetDistanceSensor { get; set; } = 100;

        /// <summary>
        /// 프로파일러 모델 : TSM REAL 선택시 우측 (센서 수량) 표시
        /// 최대 9
        /// </summary>
        public int SetTSMRealTCCount { get; set; } = 3;

        /// <summary>
        /// 프로파일러 모델 : TSM REAL 선택, 우측 설정창에서 1채널 사용 여부
        /// </summary>
        public bool SetTSMRealUseOneLineChannel { get; set; }

        /// <summary>
        /// 프로파일러 모델 : TSM REAL 선택, 우측 설정창에서 표시되는 TC 사이 거리
        /// </summary>
        public int[] SetTSMRealDistanceTCandTCs { get; set; } = new int[9] { 0, 10, 20, 30, 40, 50, 60, 70, 80 };

        /// <summary>
        /// TC 간 거리 설정 값 배열
        /// </summary>
        public int[] SetDistanceTCAndTCs { get; set; } = new int[32] { 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, };

        /// <summary>
        /// TC와 TC 간 거리 설정 값
        /// </summary>
        public int SetDistanceTCandTC { get; set; } = 100;

        /// <summary>
        /// TC와 첫번째 존 사이의 거리 설정 값
        /// </summary>
        public int SetDistanceTCandZone { get; set; } = 100;

        /// <summary>
        /// Use Zone Display 설정시
        /// 정보 (존) 개수 설정 값
        /// </summary>
        public int SetZoneSize { get; set; } = 1;

        /// <summary>
        /// Use Zone Display 설정시
        /// 확장되는 Zone 이름 설정 값
        /// </summary>
        public string[] SetZoneNames { get; set; } = { "EZ", "1Z", "2Z", "3Z", "4Z", "5Z", "6Z", "7Z", "8Z", "9Z", "10Z", "11Z", "12Z", "13Z", "14Z", "15Z", "16Z", "CZ1", "CZ2" };

        /// <summary>
        /// Use Zone Display 설정시
        /// 확장되는 거리 (mm)
        /// </summary>
        public int[] SetZoneDistance { get; set; } = { 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100, 100 };

        /// <summary>
        /// Use Zone Display 설정시
        /// 확장되는 온도
        /// </summary>
        public int[] SetZoneTemps { get; set; } = { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

        /// <summary>
        /// Use Zone Display 설정시
        /// 확장되는 MMI 온도 사용 여부
        /// </summary>
        public bool[] SetZoneUseMMITemps { get; set; } = { true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true, true };

        /// <summary>
        /// 컨베이어 밸트 속도 설정값
        /// </summary>
        public int SetCVSpeed { get; set; } = 32;

        /// <summary>
        /// 컨베이어 폭 허용 오차 설정 값
        /// </summary>
        public int SetCVLimit { get; set; } = 10;

        /// <summary>
        /// MMI 동기화 사용 여부 설정 값
        /// </summary>
        public bool SetAutoChange { get; set; }

        /// <summary>
        /// 경고 제한 사용 여부 설정 값
        /// </summary>
        public bool IsUseWarningLimits => false;

        /// <summary>
        /// 컨베이어 속도 단위 설정 값
        /// </summary>
        public int SetCvsUnit { get; set; } = 0; //0->Cm, 1->M, 2->Inch

        /// <summary>
        /// SPC Board 보기 개수 설정 값
        /// </summary>
        public int SetSPCBoardViewCount { get; set; } = 20;

        /// <summary>
        /// SPC TC Channel Index 설정 값
        /// </summary>
        public int SetSPCTCChannelIndex { get; set; } = 0;

        /// <summary>
        /// SPEC Out 캡쳐 사용 여부
        /// </summary>
        public bool SetUseSpecOutCapture { get; set; }

        /// <summary>
        /// 실시간 모너터링에서 프로파일 옵션 숨김 여부 설정
        /// </summary>
        public bool SetHideProfileOptions { get; set; } = false;

        /// <summary>
        /// 마지막 저장 레시피 파일 전체 이름
        /// </summary>
        public string SetLastSaveRecipeFullFileName { get; set; }

        public string[] SetExcelReportSettings { get; set; } = new string[] { "OVEN NAME", "PRODUCT NAME", "USER NAME", "A", "B", "C", "D", "E", "C:\\" };

        public string SetProfileDirectory { get; set; }

        public string SetProfileSubDirectory { get; set; }

        public string SetLeedMark { get; set; } = "C:\\";

        /// <summary>
        /// PLC 사용 여부 설정 값
        /// </summary>
        public bool SetUsePLC { get; set; }

        /// <summary>
        /// TSM REAL 첫번째 온도 컨트롤 사용 여부 설정 값
        /// </summary>
        public bool SetUseFirstTemp { get; set; }

        /// <summary>
        /// TSM REAL 첫번째 온도 사용 설정 값
        /// </summary>
        public int SetFirstTemp { get; set; }

        /// <summary>
        /// 실시간 모니터링 배경 흰색 여부
        /// </summary>
        public bool WhiteBackgroundChart { get; set; }

        /// <summary>
        /// 데이터 저장 디렉토리 경로
        /// </summary>
        public string PathOfDataSaveDirectory { get; set; } = "";

        /// <summary>
        /// 프로파일러 종류 설정 값
        /// </summary>
        public int SelectedAnalysisType { get; set; } = (int)AnalysisType.Default;

        /// <summary>
        /// 실시간 모니터링에서 소수점 한자리 반올림 사용 여부 설정 값
        /// </summary>
        public bool IsResultsRound { get; set; } = false;

        /// <summary>
        /// Kick Slope Interval 설정 값
        /// </summary>
        public int KickSlopeInterval { get; set; } = 90;

        /// <summary>
        /// 회사 선택 설정값
        /// </summary>
        public int SelCompany { get; set; } = 0;

        /// <summary>
        /// VIEW 데이터 로그 사용 설정 값
        /// </summary>
        public bool ViewDataLogEnabled { get; set; } = true;

        /// <summary>
        /// 섹잼 사용 설정 값
        /// </summary>
        public bool UseSecsGem { get; set; } = false;

        //public static string GetOptionFileName(int type)
        //{
        //    if (type == Program.DUAL_REAR_PROGRAMS)
        //    {
        //        return REAR_FILE_NAME;
        //    }
        //    return FILE_NAME;
        //}

        /// <summary>
        /// 첫번째부터 특정 TC 까지 거리 값
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 컨베이어 속도 단위 변환
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static int GetCvsUnit(String s)
        {
            for (int i = 0; i < CVS_ITEMS.Length; i++)
            {
                if (s.Equals(CVS_ITEMS[i]))
                {
                    return i;
                }
            }
            return CVS_CM;
        }

        /// <summary>
        /// 컨베이어 속도 단위 변환 텍스트
        /// </summary>
        /// <param name="unit"></param>
        /// <returns></returns>
        public static string GetCvsUnitString(int unit)
        {
            if (unit == CVS_CM)
                return CVS_ITEMS[0];
            if (unit == CVS_M)
                return CVS_ITEMS[1];
            if (unit == CVS_INCH)
                return CVS_ITEMS[2];
            return "NA";
        }

    }
}
