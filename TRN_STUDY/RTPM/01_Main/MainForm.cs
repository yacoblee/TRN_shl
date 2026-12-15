using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using NamkangControls;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections;
using RTPM.Controls;
using System.Diagnostics;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace RTPM
{
    public partial class MainForm : Form, IMainForm
    {
        /// <summary>
        /// ini 파일 버전
        /// </summary>
        public const string LANGUAGE_INI_VERSION = "1.0.0.2";

        /// <summary>
        /// 윈폼 기본 제공 시스템 메뉴 항목 중 "닫기(Close)"
        /// </summary>
        public const int SC_CLOSE = 0xF060;
        /// <summary>
        /// 윈폼 기본 제공 시스템 메뉴 항목 활성화
        /// </summary>
        public const int MF_ENABLED = 0x0;
        /// <summary>
        /// 윈폼 기본 제공 시스템 메뉴 항목 회색 비활성화(선택 불가)
        /// </summary>
        public const int MF_GRAYED = 0x1;
        /// <summary>
        /// 윈폼 기본 제공 시스템 메뉴 항목 기능적으로 비활성화(선택 불가)
        /// </summary>
        public const int MF_DISABLED = 0x2;

        /// <summary>
        /// 기본 레시피 이름
        /// </summary>
        public const string DEFALUT_NAME = "Untitled";
        /// <summary>
        /// 레시피 파일 확장자
        /// </summary>
        public const string RECIPE_EXTENSION = ".rscp";
        /// <summary>
        /// 레시피 뷰어 파일 확장자
        /// </summary>
        public const string RECIPE_VIEWER_EXTENSION = ".rscpv";
        /// <summary>
        /// 레시피 파일 필터
        /// </summary>
        public const string RECIPE_FILTER = "RTPM Custom Pattern (*.rscp)|*.rscp|All Files (*.*)|*.*";
        /// <summary>
        /// 레시피 뷰어 파일 필터
        /// </summary>
        public const string RECIPE_VIEWER_FILTER = "RTPM Viewer Custom Pattern (*.rscpv)|*.rscpv";
        /// <summary>
        /// 데이터 파일 필터
        /// </summary>
        public const string DATA_FILTER = "Data Files (*.txt)|*.txt|All Files (*.*)|*.*";

        /// <summary>
        /// 설정 탭 인덱스 (실시간 프로파일 관리)
        /// </summary>
        private const int SETTING_TAB_INDEX = 0;
        /// <summary>
        /// 레시피 탭 인덱스 (실시간 검사 조건)
        /// </summary>
        private const int RECIPE_TAB_INDEX = 1;
        /// <summary>
        /// HW STATUS 탭 인덱스 (시스템 정보)
        /// </summary>
        private const int SENSOR_TAB_INDEX = 2;
        /// <summary>
        /// RUN PROFILE 탭 인덱스 (실시간 모니터링)
        /// </summary>
        private const int PROFILE_TAB_INDEX = 3;
        /// <summary>
        /// VIEW PROFILE 탭 인덱스 (누적 정보)
        /// </summary>
        private const int LOG_TAB_INDEX = 4;
        /// <summary>
        /// EXIT 탭 인덱스 (나가기)
        /// </summary>
        private const int EXIT_TAB_INDEX = 5;

        //  현재 폼(this)의 "시스템 메뉴(System Menu)" 핸들을 얻는다.
        //    - 시스템 메뉴란: 창 좌상단 아이콘 클릭/Alt+Space/타이틀바 우클릭 시 나오는 메뉴
        //      (Restore, Move, Size, Minimize, Maximize, Close 등이 있음)
        //    - GetSystemMenu(hWnd, false) : 기존 시스템 메뉴를 그대로 가져온다(초기화/복구 아님).
        //      반환값은 메뉴 핸들(HMENU)이고, 이후 EnableMenuItem 같은 Win32 API로 항목 상태를 바꿀 수 있다.
        [DllImport("user32.dll")]
        public static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        // 시스템 메뉴 항목 중 "닫기(Close)" 명령(ID = SC_CLOSE, 0xF060)을 비활성화(회색 처리)한다.
        //    - EnableMenuItem(hMenu, wIDEnableItem, wEnable)
        //      * hMenu          : 수정할 메뉴 핸들(HMENU)
        //      * wIDEnableItem  : 변경할 항목의 ID (여기서는 SC_CLOSE = 닫기 명령)
        //      * wEnable        : 상태 플래그
        //          - MF_GRAYED  : 회색 비활성화(선택 불가)
        //          - MF_DISABLED: 기능적으로 비활성화(선택 불가) (보통 둘 다 비슷하게 동작)
        //          - MF_ENABLED : 다시 활성화
        //
        //    결과적으로 Alt+Space 메뉴에서 Close가 회색으로 비활성화되어 사용자가 메뉴로는 닫지 못하게 된다.
        //
        //    ※ 중요한 포인트:
        //      - 이건 "X 버튼 자체를 완전히 제거"하는 게 아니라,
        //        시스템 메뉴의 Close 명령을 막는 방식이라 X 클릭도 보통 막히는 효과가 난다.
        //        (X 클릭은 내부적으로 SC_CLOSE 명령을 보내기 때문)
        //      - 다만 OS/테마/윈도우 버전/프레임워크 처리에 따라 보이는 형태는 조금 달라질 수 있다.
        [DllImport("user32.dll")]
        public static extern int EnableMenuItem(IntPtr hMenu, int wIDEnableItem, int wEnable);

        /// <summary>
        /// DualMain은 "Front/Rear" 두 개의 MainForm 인스턴스를 동시에 관리하는 컨테이너 역할.
        /// </summary>
        private DualMain dualMain;
        /// <summary>
        /// 레시피 데이터
        /// </summary>
        private RTPMsCustomPattern recipe;
        /// <summary>
        /// MMI 소켓 클라이언트
        /// </summary>
        private RtpmMmiClient mmiLinker;
        /// <summary>
        /// RTPM PLC 시리얼 포트 연결 객체
        /// </summary>
        private RtpmSerialPort extraSensorPlcLinker;
        /// <summary>
        /// TC 센서 시리얼 포트 연결 객체
        /// </summary>
        private HanyoungSerialPort _tcSensorSerialPort;
        /// <summary>
        /// MMI 멀티태스킹 기능에 따른 네비게이터 객체
        /// </summary>
        private MultiTaskViewForm navigator;
        /// <summary>
        /// SQL 매니저 객체 (커넥션)
        /// </summary>
        private SQLManager sqlManager;
        /// <summary>
        /// ConfigurationSettingView 페이지 객체
        /// </summary>
        private Setting.ConfigurationSettingView uiSettingPage;
        /// <summary>
        /// RecipeSettingView 페이지 객체
        /// </summary>
        private Recipe.RecipeSettingView uiRecipePage;
        /// <summary>
        /// TcSensorDataView 페이지 객체
        /// </summary>
        private HWStatus.TcSensorDataView uiTcSensorDataView;
        /// <summary>
        /// ProfileDataView 페이지 객체
        /// </summary>
        private RunProfile.ProfileDataView uiProfilePage;
        /// <summary>
        /// LogView 페이지 객체
        /// </summary>
        private ViewProfile.LogView uiLogPage;
        /// <summary>
        /// 정보창 Form 객체
        /// </summary>
        private Help.AboutForm aboutDialog;
        /// <summary>
        /// MMI 링크 타이머
        /// </summary>
        private Timer mmiLinkTimer;
        /// <summary>
        /// 상태 업데이트 타이머 (UI 갱신, 변경된 상태 값 전달)
        /// </summary>
        private System.Threading.Timer _StatusUpdateTimer;
        /// <summary>
        /// MMI Sync 사용여부 (RUN PROFILE : 실시간 모니터링)
        /// </summary>
        private bool isServerConnectionRequestJobName;
        /// <summary>
        /// 락키 사용 여부
        /// </summary>
        private bool hasMegaLock;
        /// <summary>
        /// RTPM Real Profiler 사용 여부 이전 값
        /// </summary>
        private bool Setting_OldInTsmRealProfiler = false;
        /// <summary>
        /// RTPM Use Spec Out Captuer 사용 유무가 아님
        /// 실제로는 경고 제한 사용 옵션 이전 값을 저장함
        /// </summary>
        private bool Setting_OldUseSpecOut = false;
        /// <summary>
        /// 실시간 검사 조건 냉각 온도 Peak 온도로 설정 조건 이전 값
        /// (RECIPE - Set Max Temp)
        /// </summary>
        private bool Recipe_OldUseCoolingMaxTemp = false;
        /// <summary>
        /// 실시간 검사 조건  2차 승온 온도 Use to Reflow Temp 설정 조건 이전 값
        /// (RECIPE - Use to Reflow Temp)
        /// </summary>
        private bool Recipe_OldUseRampUpToReflowTemp = false;
        /// <summary>
        /// 실시간 검사 조건 조건 사용 여부 배열
        /// [1차 승온, 예열 온도, 2차 승온, 가열 온도, 최고 온도, 냉각 온도) 이전 값
        /// </summary>
        private bool[] Recipe_OldCheckReicpes = new bool[6];
        /// <summary>
        /// 질소 PPM 항목
        /// </summary>
        private int nitrogenDensity;
        /// <summary>
        /// 이전 선택 탭 인덱스
        /// </summary>
        private int previousSelectedTabIndex;
        /// <summary>
        /// 메인 Windows 너비
        /// </summary>
        private int mainsizew;
        /// <summary>
        /// 메인 Window 높이
        /// </summary>
        private int mainsizeh;
        /// <summary>
        /// 서브 Window 너비
        /// </summary>
        private int subsizew;
        /// <summary>
        /// 서브 Window 높이
        /// </summary>
        private int subsizeh;
        /// <summary>
        /// TC 채널 수 이전 값
        /// </summary>
        private int Setting_OldTCChannelNo;
        /// <summary>
        /// 필터 적용 수 이전 값
        /// </summary>
        private int Setting_OldFilteringCount;
        /// <summary>
        /// 컨베이어 벨트 폭 이전 값
        /// </summary>
        private int Setting_OldConveyorWidth;
        /// <summary>
        /// PCB 감지 센서로 부터 첫번째 존까지의 거리 이전값
        /// </summary>
        private int Setting_OldSensorFromFirstTCWidth;
        /// <summary>
        /// PWI(Process Window Index) 퍼센트 한계 이전 값
        /// </summary>
        private int Recipe_PWIPercent;
        /// <summary>
        /// 프로그램 타입 구분
        /// DUAL_FRONT, DUAL_REAR, SINGLE
        /// </summary>
        private int ProgramType;
        /// <summary>
        /// TC 간 거리 설정 값 배열 이전 값
        /// </summary>
        private int[] Setting_OldTCAndTCWidths;
        /// <summary>
        /// 실시간 검사 조건(레시피) 온도 이전 값 배열
        /// </summary>
        private double[,] Recipe_OldTemps = new double[6, 2];
        /// <summary>
        /// 실시간 검사 조건(레시피) 시간 이전 값 배열
        /// </summary>
        private double[,] Recipe_OldTimes = new double[6, 2];
        private bool Recipe_OldRamp1TimeCriterion;
        /// <summary>
        /// 컨베이어 속도
        /// </summary>
        private float conveyorSpeed;
        /// <summary>
        /// 실시간 검사 조건(레시피) 컨베이어 속도 이전 값
        /// </summary>
        private double Recipe_OldCVSpeed;
        /// <summary>
        /// 실시간 검사 조건(레시피) 명칭 이전 값 배열
        /// </summary>
        private string[,] Recipe_OldTitles = new string[6, 2];

        public CFG Cfg { get; set; }
        /// <summary>
        /// TC 센서 시리얼 포트 연결 객체
        /// </summary>
        public HanyoungSerialPort TcSerialPort
        {
            get { return _tcSensorSerialPort; }
            set { _tcSensorSerialPort = value; }
        }
        /// <summary>
        /// RTPM PLC 시리얼 포트 연결 객체
        /// </summary>
        public RtpmSerialPort ExtraSensorPlcLinker
        {
            get { return extraSensorPlcLinker; }
            set { extraSensorPlcLinker = value; }
        }
        /// <summary>
        /// ConfigurationSettingView 페이지 객체
        /// </summary>
        public Setting.ConfigurationSettingView UiSettingPage
        {
            get { return uiSettingPage; }
        }
        /// <summary>
        /// RecipeSettingView 페이지 객체
        /// </summary>
        public Recipe.RecipeSettingView UiRecipePage
        {
            get { return uiRecipePage; }
        }
        /// <summary>
        /// TcSensorDataView 페이지 객체
        /// </summary>
        public HWStatus.TcSensorDataView UiTcSensorDataView
        {
            get { return uiTcSensorDataView; }
        }
        /// <summary>
        /// ProfileDataView 페이지 객체
        /// </summary>
        public RunProfile.ProfileDataView UiProfileDataView
        {
            get { return uiProfilePage; }
        }
        /// <summary>
        /// LogView 페이지 객체
        /// </summary>
        public ViewProfile.LogView UiLogPage
        {
            get { return uiLogPage; }
        }
        /// <summary>
        /// Spec Out 여부 판단 객체
        /// </summary>
        public bool IsSpecOut { get; set; }
        /// <summary>
        /// 질소 PPM 항목
        /// </summary>
        public int NitrogenDensity
        {
            get { return nitrogenDensity; }
            set { nitrogenDensity = value; }
        }
        public int MainWindowWidth
        {
            get
            {
                return mainsizew;
            }

            set
            {
                mainsizew = value;
            }
        }
        public int MainWindowHeight
        {
            get
            {
                return mainsizeh;
            }

            set
            {
                mainsizeh = value;
            }
        }
        public int SubWindowWidth
        {
            get
            {
                return subsizew;
            }

            set
            {
                subsizew = value;
            }
        }
        public int SubWindowHeight
        {
            get
            {
                return subsizeh;
            }

            set
            {
                subsizeh = value;
            }
        }
        public float ConveyorSpeed
        {
            get { return conveyorSpeed; }
            set { conveyorSpeed = value; }
        }
        public string JobName
        {
            get { return uiJobNameDisplay.Text; }
            set { uiJobNameDisplay.Text = value; }
        }
        /// <summary>
        /// 레시피 데이터
        /// </summary>
        public RTPMsCustomPattern Recipe
        {
            get
            {
                return recipe;
            }
        }
        public bool IsClosed { get; set; }

        /// <summary>
        /// MainForm 생성자 초기 생성시 dualMain, ProgramType 을 인자로 받아서
        /// 해당 form이 듀얼 구성의 Front/Rear 중 어느 쪽인지 구분할 수 있도록 함
        /// </summary>
        /// <param name="args"></param>
        /// <param name="dualMain"></param>
        /// <param name="ProgramType"></param>
        public MainForm(string[] args, DualMain dualMain, int ProgramType)
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                Debugs.Get.RTPM.Error(ex);
                Logs.ShowErrorMessage(ex);
                Debugs.Get.RTPM.ShowLog();
            }

            UseDebugLog(PREF.Get().UseDebugLog);

            this.dualMain = dualMain;
            this.ProgramType = ProgramType;

            // 화면 해상도 기반으로 메인/서브 윈도우 크기 설정
            Size screen = Screen.PrimaryScreen.WorkingArea.Size;

            MainWindowWidth = 3 * screen.Width / 4;
            MainWindowHeight = screen.Height;
            if (MainWindowWidth < 1024)
            {
                MainWindowWidth = 1024;
            }
            SubWindowWidth = screen.Width - MainWindowWidth;
            SubWindowHeight = screen.Height / 2;

            bool showingMMI = args != null && args.Length > 0 && args[0].Equals("1");

            //윈도우 창의 “시스템 메뉴(좌상단 아이콘 메뉴 / 타이틀바 우클릭 메뉴)”에서 ‘닫기(X)’ 항목을 비활성화
            EnableMenuItem(GetSystemMenu(this.Handle, false), SC_CLOSE, MF_GRAYED);

            LoadConfiguration();

            Socket_StartCommunications(showingMMI); // serial start, socket start

            Size = new Size(MainWindowWidth, MainWindowHeight);
            Location = new Point(0, 0);

            NotifyJobChanged();

            EventHandles.Get().JobChanged += (s, e) =>
            {
                Socket_SendFDC2_JobName(JobName);
            };
        }

        public void UseDebugLog(bool use)
        {
            Debugs.Get.RTPM.Enabled = use;
        }

        protected override void OnLoad(EventArgs e)
        {
            //rtpmLog.Info( "OnLoad" );
            _StatusUpdateTimer_Start();

            base.OnLoad(e);
        }

        protected override void OnResize(EventArgs e)
        {
            //윈도우 창의 “시스템 메뉴(좌상단 아이콘 메뉴 / 타이틀바 우클릭 메뉴)”에서 ‘닫기(X)’ 항목을 비활성화
            EnableMenuItem(GetSystemMenu(this.Handle, false), SC_CLOSE, MF_GRAYED);
            int tabWidth = (this.Width / 6) - 5;
            Resized(tabWidth);

            base.OnResize(e);
        }

        protected override void OnShown(EventArgs e)
        {
            IsClosed = false;

            base.OnShown(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            IsClosed = true;

            e.Cancel = true;

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.L | Keys.Control:
                    System.Diagnostics.Process.Start("Notepad.exe", ".\\JobSync");
                    break;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void TabMain_Deselected(object sender, TabControlEventArgs e)
        {
            previousSelectedTabIndex = e.TabPageIndex;
        }

        private void TabMain_Selected(object sender, TabControlEventArgs e)
        {
            TabSelectAction(e.TabPageIndex);
            TabSelect(e.TabPageIndex);
        }

        private void uiOpenButton_Click(object sender, EventArgs e)
        {
            if (uiProfilePage.IsCalibrationing || uiProfilePage.IsShowingEditDialog)
            {
                return;
            }
            OpenFileDialog open = new OpenFileDialog();

            string dir = GetRecipeDirectory();

            if (Directory.Exists(dir))
            {
                open.InitialDirectory = dir;
                open.Filter = MainForm.RECIPE_FILTER;
                open.CheckFileExists = true;
                open.Title = GetPrefixSide() + "OPEN";
                if (open.ShowDialog() == DialogResult.OK)
                {
                    LoadRecipe(open.FileName);
                }
            }
        }

        private void uiSaveButton_Click(object sender, EventArgs e)
        {
            if (uiProfilePage.IsCalibrationing || uiProfilePage.IsShowingEditDialog)
            {
                return;
            }
            // 2026-09-16 ssy: 상단 저장도 검사 조건의 적용 버튼과 동일하게 그래프에 즉시 반영한다.
            var oldCvSpeed = Recipe.SetCVSpeed;
            if (SaveRecipe())
                uiRecipePage.RefreshAppliedSettings(oldCvSpeed);
            if (GetOtherMain() != null)
            {
                var other = GetOtherMain();
                var otherOldCvSpeed = other.Recipe.SetCVSpeed;
                if (other.SaveRecipe())
                    other.UiRecipePage.RefreshAppliedSettings(otherOldCvSpeed);
            }
        }

        private void uiSaveAsButton_Click(object sender, EventArgs e)
        {
            if (uiProfilePage.IsCalibrationing || uiProfilePage.IsShowingEditDialog)
            {
                return;
            }
            SaveFileDialog save = new SaveFileDialog();
            string dir = GetRecipeDirectory();
            if (Directory.Exists(dir))
            {
                save.InitialDirectory = dir;
                save.Filter = MainForm.RECIPE_FILTER;
                save.CheckFileExists = false;
                save.Title = GetPrefixSide() + "SAVE";
                if (save.ShowDialog() == DialogResult.OK)
                {
                    // 2026-09-16 ssy: 다른 이름으로 저장한 조건도 현재 그래프와 판정에 바로 적용한다.
                    var oldCvSpeed = Recipe.SetCVSpeed;
                    if (SaveRecipe(save.FileName, false))
                        uiRecipePage.RefreshAppliedSettings(oldCvSpeed);
                }
            }
        }

        private void uiGraphEditButton_Click(object sender, EventArgs e)
        {
            if (uiProfilePage != null)
            {
                uiProfilePage.ShowEditDialog(false, JobName);
            }
        }

        private void uiProfileViewerShowButton_Click(object sender, EventArgs e)
        {
            if (uiProfilePage != null)
            {
                uiProfilePage.ShowProfileViewer();
            }
        }

        private void uiAboutDialogShowButton_Click(object sender, EventArgs e)
        {
            if (aboutDialog == null || aboutDialog.IsDisposed)
            {
                aboutDialog = new Help.AboutForm(this);
            }
            aboutDialog.ShowDialog(this);
        }

        public static RTPMsCustomPattern LoadRecipeToViewer(string fullFileName)
        {
            if (File.Exists(fullFileName))
            {
                RTPMsCustomPattern rc1 = RcpSetting.Load(fullFileName, false);
                if (rc1 != null)
                {
                    return rc1;
                }
            }
            return null;
        }

        public SQLManager GetSQLManager()
        {
            String currentJobName = JobName;
            if (currentJobName == null)
            {
                currentJobName = DEFALUT_NAME;
            }
            if (sqlManager == null)
            {
                sqlManager = new SQLManager(currentJobName);
            }
            sqlManager.SetJobName = currentJobName;
            return sqlManager;
        }

        public string GetPrefixSide()
        {
            if (ProgramType == Program.DUAL_FRONT_PROGRAMS)
            {
                return "[Front] ";
            }
            else if (ProgramType == Program.DUAL_REAR_PROGRAMS)
            {
                return "[Rear] ";
            }
            return "";
        }

        public DualMain GetDualMain()
        {
            return dualMain;
        }

        public MainForm GetRearMain()
        {
            if (dualMain != null)
            {
                return dualMain.GetRearMain();
            }
            return null;
        }

        /// <summary>
        /// 듀얼 구성일 때
        /// 현재 ProgramType 타입에 따라 반대 MainFrom을 반환
        /// </summary>
        /// <returns></returns>
        public MainForm GetOtherMain()
        {
            if (dualMain != null)
            {
                if (ProgramType == Program.DUAL_FRONT_PROGRAMS)
                {
                    return dualMain.GetRearMain();
                }
                return dualMain.GetFrontMain();
            }
            return null;
        }

        public int GetProgramType()
        {
            return ProgramType;
        }

        public static string GetSetupDirectory()
        {
            return GetSetupFileName("");
        }

        public static string GetSetupFileName(string name)
        {
            string setupdir = Path.GetDirectoryName(Application.ExecutablePath) + "\\Setup";
            if (!Directory.Exists(setupdir))
            {
                Directory.CreateDirectory(setupdir);
            }
            return setupdir + "\\" + name;
        }

        public static string GetViewDataFileName(string modelname, string dates, string name)
        {
            string setupdir = Path.GetDirectoryName(Application.ExecutablePath) + "\\ViewData\\" + modelname + "\\" + dates;
            if (!Directory.Exists(setupdir))
            {
                Directory.CreateDirectory(setupdir);
            }
            return setupdir + "\\" + name;
        }

        public static string GetDataDirectory()
        {
            string datadir = Path.GetDirectoryName(Application.ExecutablePath) + "\\Data";
            if (!Directory.Exists(datadir))
            {
                Directory.CreateDirectory(datadir);
            }
            return datadir;
        }

        public static string GetTCDataDirectory()
        {
            string datadir = Path.GetDirectoryName(Application.ExecutablePath) + "\\TC data";
            if (!Directory.Exists(datadir))
            {
                Directory.CreateDirectory(datadir);
            }
            return datadir;
        }

        public static string GetSPCDirectory()
        {
            string datadir = Path.GetDirectoryName(Application.ExecutablePath) + "\\SPC";
            if (!Directory.Exists(datadir))
            {
                Directory.CreateDirectory(datadir);
            }
            return datadir;
        }

        public static string GetSPCDataDirectory()
        {
            string datadir = Path.GetDirectoryName(Application.ExecutablePath) + "\\SPC\\TC";
            if (!Directory.Exists(datadir))
            {
                Directory.CreateDirectory(datadir);
            }
            return datadir;
        }

        public static string GetRecipeAndTCDataDirectroy()
        {
            string datadir = Path.GetDirectoryName(Application.ExecutablePath) + "\\RecipeData";
            if (!Directory.Exists(datadir))
            {
                Directory.CreateDirectory(datadir);
            }
            return datadir;
        }

        public static double NotifyCVSValue(int unit, double value) // value's unit == cm/min
        {
            double ret = value;
            if (unit == CFG.CVS_M)
            {
                ret = Math.Round(value * 0.01f, 2);
                return ret;
            }
            else if (unit == CFG.CVS_INCH)
            {
                ret = Math.Round(value * 0.393701f, 1);
                return ret;
            }
            return Math.Round(ret, 1);
        }

        public static double ConvertToCmPerMin(int unit, double value) // value's unit == cm/min
        {
            double ret = value;
            if (unit == CFG.CVS_M)
            {
                ret = Math.Round(value * 100f, 2);
                return ret;
            }
            else if (unit == CFG.CVS_INCH)
            {
                ret = Math.Round(value * 2.54f, 1);
                return ret;
            }
            return Math.Round(ret, 1);
        }

        public string SaveRecipeToViewer()
        {
            return SaveViewDataLog(null);
        }

        public string SaveViewDataLog(string CurrentBarcode)
        {
            if (!Cfg.ViewDataLogEnabled)
                return null;

            string dates = DateTime.Now.ToString("yyyMMdd");
            string name = DateTime.Now.ToString("yyyMMdd_HHmmss_") + JobName;
            string filename = name + (!string.IsNullOrEmpty(CurrentBarcode) ? $"[{CurrentBarcode}]" : "") + RECIPE_VIEWER_EXTENSION;
            string fullName = GetViewDataFileName(JobName, dates, filename);

            uiRecipePage.UpdateData();
            uiProfilePage.SaveOptions();
            MappingOptionsToRecipe();

            //JSON.ToJsonFile(new { TcData = Pv.Get.TcTempValues }, $@"Log\TC Graph\{DateTime.Now:yyyy-MM-dd}\{DateTime.Now:yyyy-MM-dd_HH}\{DateTime.Now:yyyy-MM-dd_HHmmss}.tcgraph");
            SaveTcGraphLog(Pv.Get.TcTempValues, $@"Log\TC Graph\{DateTime.Now:yyyy-MM-dd}\{DateTime.Now:yyyy-MM-dd_HH}\{DateTime.Now:yyyy-MM-dd_HHmmss}.csv");

            if (RcpSetting.Save(recipe, fullName))
            {
                return fullName;
            }

            return null;
        }

        private void SaveTcGraphLog(List<double>[] data, string filePath)
        {
            if (data == null || filePath.IsNullOrEmpty())
            {
                return;
            }

            try
            {
                var samplingIntervalTime = Recipe.SetSamplingTime;
                var data2 = new double[data.Length][];
                var sb = new StringBuilder();

                var names = new List<string>();
                names.Add("Sec");
                for (int chIdx = 0; chIdx < data?.Length; chIdx++)
                {
                    if (data[chIdx] != null)
                    {
                        names.Add($"Ch{chIdx + 1}");
                    }
                }
                sb.AppendLine(names.Join(","));

                var dataLength = data[0]?.Count ?? 0;
                for (int dataIdx = 0; dataIdx < dataLength; dataIdx++)
                {
                    var values = new List<string>();
                    values.Add($"{samplingIntervalTime * dataIdx}");
                    for (int chIdx = 0; chIdx < data?.Length; chIdx++)
                    {
                        if (data[chIdx] != null)
                        {
                            values.Add($"{data[chIdx][dataIdx]:0.0}");
                        }
                    }
                    sb.AppendLine(values.Join(","));
                }

                TFile.AppendLine(Encoding.UTF8, filePath, sb.ToString());
            }
            catch (Exception ex)
            {
                Debugs.Get.RTPM?.Info($"[ERROR] {ex.Message}");
            }
        }

        public string GetRecipeDirectory()
        {
            string dir = GetSetupDirectory();
            if (!string.IsNullOrEmpty(Cfg.SetLastSaveRecipeFullFileName))
            {
                try
                {
                    string dir1 = Path.GetDirectoryName(Cfg.SetLastSaveRecipeFullFileName);
                    if (Directory.Exists(dir1))
                    {
                        dir = dir1;
                    }
                }
                catch
                {
                }
            }
            return dir;
        }

        public string GetDirectoryNameOfResultData()
        {
            string datadir = this.Cfg.PathOfDataSaveDirectory;
            if (!Directory.Exists(datadir))
            {
                Directory.CreateDirectory(datadir);
            }
            return datadir;
        }

        public bool LoadRecipe(string fullFileName)
        {
            if (File.Exists(fullFileName))
            {
                RTPMsCustomPattern rc1 = RcpSetting.Load(fullFileName, false);
                if (rc1 != null)
                {
                    this.recipe = rc1;

                    SetCurrentRecipeName(fullFileName);
                    NotifyJobChanged();
                }
            }
            EventHandles.Get().JobChanged?.Invoke(this);
            return true;
        }

        public bool SaveRecipe()
        {
            return SaveRecipe(Cfg.SetLastSaveRecipeFullFileName);
        }

        public bool SaveRecipe(string fullFileName)
        {
            return SaveRecipe(fullFileName, true);
        }

        public bool SaveRecipe(string fullFileName, bool showMessage)
        {
            if (!uiRecipePage.ValidateRamp1TimeCriterion())
                return false;
            if (!Cfg.SetLastSaveRecipeFullFileName.ToUpper().Equals(fullFileName.ToUpper()) && File.Exists(fullFileName))
            {
                string message = Langs.MESSAGE_THERE_IS_SAME_FILE_NAME + "\n" + Langs.MESSAGE_DO_YOU_WANT_TO_OVERWRITE_IT + " File [" + fullFileName + "]";
                if (showMessage && DialogResult.OK != NMessageBox.Show(message, "RTPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                {
                    return false;
                }
            }

            uiRecipePage.UpdateData();
            uiProfilePage.SaveOptions();
            MappingOptionsToRecipe();

            bool saved = RcpSetting.Save(recipe, fullFileName);
            if (saved)
            {
                if (!string.IsNullOrEmpty(Cfg.SetProfileSubDirectory) && Directory.Exists(Cfg.SetProfileSubDirectory))
                {
                    FileInfo fi = new FileInfo(fullFileName);
                    string subfullfileName = Cfg.SetProfileSubDirectory + "\\" + fi.Name;
                    RcpSetting.Save(recipe, subfullfileName, false);
                }
                SetCurrentRecipeName(fullFileName);
            }
            EventHandles.Get().JobChanged?.Invoke(this);
            return saved;
        }

        public bool IsError(int i)
        {
            if (i == 0)
            {
                return label3.BackColor == RunProfile.ProfileDataView.FORE_ERROR2_COLOR;
            }
            else
            {
                return label4.BackColor == RunProfile.ProfileDataView.FORE_ERROR1_COLOR;
            }
        }

        public void SetCurrentBarcode(string s)
        {
            SaveViewDataLog(s);
        }

        public void SetError(bool[] b)
        {
            bool IsViewCheckAny = uiProfilePage != null ? uiProfilePage.IsViewCheckAny : false;

            label3.BackColor = b[0] ? RunProfile.ProfileDataView.FORE_ERROR2_COLOR : RunProfile.ProfileDataView.BACK_HIGHLIGHT_COLOR;
            label3.Text = b[0] ? Langs.MAIN_LABEL_1ST_FAILED : IsViewCheckAny ? Langs.MAIN_LABEL_1ST_OK : "READY";

            label4.BackColor = b[1] ? RunProfile.ProfileDataView.FORE_ERROR1_COLOR : RunProfile.ProfileDataView.BACK_HIGHLIGHT_COLOR;
            label4.Text = b[1] ? Langs.MAIN_LABEL_2ND_FAILED : IsViewCheckAny ? Langs.MAIN_LABEL_2ND_OK : "READY";
        }

        /// <summary>
        /// 설정 페이지 이전 값 설정
        /// </summary>
        public void SetSettingOldValues()
        {
            Setting_OldTCChannelNo = uiSettingPage.SensorNumber;
            Setting_OldFilteringCount = uiSettingPage.FilteringCount;
            Setting_OldConveyorWidth = uiSettingPage.ConveyorLength;
            Setting_OldSensorFromFirstTCWidth = uiSettingPage.SensorPosition;
            Setting_OldTCAndTCWidths = (int[])Cfg.SetDistanceTCAndTCs.Clone();
            Setting_OldUseSpecOut = uiSettingPage.IsUseWarning();
            Setting_OldInTsmRealProfiler = uiSettingPage.IsTsmRealProfile();
        }

        /// <summary>
        /// 레시피 페이지 이전 값 설정
        /// </summary>
        public void SetRecipeOldValues()
        {
            Recipe_OldCVSpeed = uiRecipePage.GetConveyorSpeed();
            Recipe_PWIPercent = uiRecipePage.PwiLimitWithPercent;
            Recipe_OldTemps = (double[,])uiRecipePage.GetRecipeTemps().Clone();
            Recipe_OldTimes = (double[,])uiRecipePage.GetRecipeTimes().Clone();
            Recipe_OldRamp1TimeCriterion = uiRecipePage.IsRamp1TimeCriterionEnabled();
            Recipe_OldCheckReicpes = (bool[])uiRecipePage.IsRecipeCheckBools().Clone();
            Recipe_OldTitles = (string[,])uiRecipePage.GetRecipeSectionTitles().Clone();
            Recipe_OldUseRampUpToReflowTemp = uiRecipePage.GetUseSect4TempAsUpperBoundAtSect3();
            //Recipe_OldUseMaxSlope = uiRecipePage.IsCheckUseMaxSlope();
            Recipe_OldUseCoolingMaxTemp = uiRecipePage.GetUseSect5TempAsLowerBoundAtSect6();
        }

        public void CheckSettingChangedActionIfDiff()
        {
            bool changeTCChannel = false;
            bool changeFilterCount = false;
            bool changeCVWidth = false;
            bool changeSensorFromFileTCWidth = false;
            bool changeTCAndTCWidth = false;
            if (Setting_OldTCChannelNo != uiSettingPage.SensorNumber)
            {
                Setting_OldTCChannelNo = uiSettingPage.SensorNumber;
                changeTCChannel = true;
            }
            if (Setting_OldFilteringCount != uiSettingPage.FilteringCount)
            {
                Setting_OldFilteringCount = uiSettingPage.FilteringCount;
                changeFilterCount = true;
            }
            if (Setting_OldConveyorWidth != uiSettingPage.ConveyorLength)
            {
                Setting_OldConveyorWidth = uiSettingPage.ConveyorLength;
                changeCVWidth = true;
            }
            if (Setting_OldSensorFromFirstTCWidth != uiSettingPage.SensorPosition)
            {
                Setting_OldSensorFromFirstTCWidth = uiSettingPage.SensorPosition;
                changeSensorFromFileTCWidth = true;
            }
            for (int i = 0; i < Setting_OldTCAndTCWidths.Length; i++)
            {
                if (Setting_OldTCAndTCWidths[i] != Cfg.SetDistanceTCAndTCs[i])
                {
                    Setting_OldTCAndTCWidths[i] = Cfg.SetDistanceTCAndTCs[i];
                    changeTCAndTCWidth = true;
                }
            }

            bool isRunProfilePageReset = false;

            if (changeTCChannel)
            {
                uiTcSensorDataView.IntializeSensorDataDisplay();
                if (GetOtherMain() != null)
                {
                    GetOtherMain().UiTcSensorDataView.IntializeSensorDataDisplay();
                }
                uiProfilePage.SetCalibrationDataAndEnabled(true, true);
                isRunProfilePageReset = true;
            }
            else if (changeTCAndTCWidth)
            {
                uiProfilePage.SetCalibrationDataAndEnabled(true, true);
                isRunProfilePageReset = true;
            }
            else if (changeFilterCount)
            {
                uiTcSensorDataView.IntializeSensorDataDisplay();
                if (GetOtherMain() != null)
                {
                    GetOtherMain().UiTcSensorDataView.IntializeSensorDataDisplay();
                }
            }
            else if (changeCVWidth || changeSensorFromFileTCWidth)
            {
                uiProfilePage.UpdateAxisX();
                //        runProfilePage.SetAxisXInit();
                //runProfilePage.ViewUnitChanged();
            }
            else if (Recipe_OldCVSpeed != uiRecipePage.GetConveyorSpeed())
            {
                uiProfilePage.SetCalibrationDataAndEnabled(true, true);
                isRunProfilePageReset = true;
            }
            if (Setting_OldInTsmRealProfiler != uiSettingPage.IsTsmRealProfile())
            {
                Setting_OldInTsmRealProfiler = uiSettingPage.IsTsmRealProfile();
                //if (!changeTCChannel && !changeFilterCount) {
                uiSettingPage.SetTCChannelAndSerialInformation();
                //}
            }

            bool isChangeTables = false;
            if (Recipe_OldRamp1TimeCriterion != uiRecipePage.IsRamp1TimeCriterionEnabled())
            {
                Recipe_OldRamp1TimeCriterion = uiRecipePage.IsRamp1TimeCriterionEnabled();
                isChangeTables = true;
            }
            bool isChangeRecipeViewChecks = false;
            var currentTemps = uiRecipePage.GetRecipeTemps();
            var currentTimes = uiRecipePage.GetRecipeTimes();
            string[,] currentTitles = uiRecipePage.GetRecipeSectionTitles();
            bool[] currentChecks = uiRecipePage.IsRecipeCheckBools();
            for (int i = 0; i < Recipe_OldTimes.GetLength(0); i++)
            {
                for (int j = 0; j < Recipe_OldTimes.GetLength(1); j++)
                {
                    if (Recipe_OldTemps[i, j] != currentTemps[i, j])
                    {
                        Recipe_OldTemps[i, j] = currentTemps[i, j];
                        isChangeTables = true;
                    }
                    if (Recipe_OldTimes[i, j] != currentTimes[i, j])
                    {
                        Recipe_OldTimes[i, j] = currentTimes[i, j];
                        isChangeTables = true;
                    }
                    if (Recipe_OldTitles[i, j] != null && currentTitles[i, j] != null)
                    {
                        if (!Recipe_OldTitles[i, j].Equals(currentTitles[i, j]))
                        {
                            Recipe_OldTitles[i, j] = currentTitles[i, j];
                            isChangeTables = true;
                        }
                    }
                }
                if (Recipe_OldCheckReicpes[i] != currentChecks[i])
                {
                    Recipe_OldCheckReicpes[i] = currentChecks[i];
                    isChangeTables = true;
                    isChangeRecipeViewChecks = true;
                }
            }

            if (Recipe_PWIPercent != uiRecipePage.PwiLimitWithPercent)
            {
                Recipe_PWIPercent = uiRecipePage.PwiLimitWithPercent;
                isChangeTables = true;
            }
            if (Setting_OldUseSpecOut != uiSettingPage.IsUseWarning())
            {
                Setting_OldUseSpecOut = uiSettingPage.IsUseWarning();
                isChangeTables = true;
            }
            if (Recipe_OldUseRampUpToReflowTemp != uiRecipePage.GetUseSect4TempAsUpperBoundAtSect3())
            {
                Recipe_OldUseRampUpToReflowTemp = uiRecipePage.GetUseSect4TempAsUpperBoundAtSect3();
                isChangeTables = true;
            }
            //if( Recipe_OldUseMaxSlope != uiRecipePage.IsCheckUseMaxSlope() )
            //{
            //Recipe_OldUseMaxSlope = uiRecipePage.IsCheckUseMaxSlope();
            //    isChangeTables = true;
            //}
            if (Recipe_OldUseCoolingMaxTemp != uiRecipePage.GetUseSect5TempAsLowerBoundAtSect6())
            {
                Recipe_OldUseCoolingMaxTemp = uiRecipePage.GetUseSect5TempAsLowerBoundAtSect6();
                isChangeTables = true;
            }
            if (!isRunProfilePageReset && isChangeTables)
            {
                uiProfilePage.SetHeaderValueAndRecipeViewCheck();
                //profilePage.SetSensorChanged( true );
                uiProfilePage.UpdateProfileChartSeries2(true); // 2015-07-23, revised by kmh.
                uiLogPage.changeRecipe();
            }
            if (!isChangeTables && isChangeRecipeViewChecks)
            {
                uiLogPage.changeRecipe();
            }
        }

        public void SetVisibleWarningLimits(bool b)
        {
            label3.Visible = b;
            label4.Visible = b;
        }

        public void TempUpperError(bool b)
        {
            if (b)
            {
                //labelTempError.Location = !label3.Visible ? new Point(label3.Location.X - 100, labelTempError.Location.Y) : new Point(label3.Location.X - label3.Width - 100, labelTempError.Location.Y);
            }
            labelTempError.Visible = b;
        }

        public void ShowNavigator()
        {
            if (Screen.AllScreens.Length > 1)
            {
                ShowMain();
                return;
            }
            if (navigator == null)
            {
                navigator = new MultiTaskViewForm(this);
            }
            if (!navigator.Visible)
            {
                navigator.ShowDialog(this);
                if (navigator.DialogResult == System.Windows.Forms.DialogResult.OK && mmiLinker != null && Screen.AllScreens.Length <= 1)
                {
                    mmiLinker.SendNavigator();
                    //rtpmLog.Info( $"[RTPM -> MMI] {NSocketUtils.SHOW_NAVIGATOR}" );
                }
            }
        }

        public void SetEnableEditMenu(bool b)
        {
            toolStripGraphEdit.Enabled = b;
        }

        public void ShowMain()
        {
            if (navigator != null && navigator.Visible)
            {
                navigator.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            }
        }

        public void ChangeLanguage(string language)
        {
            //int lang = LocalLanguage.getLanguage( language );
            //loadLanguage( Pref, lang );
            Langs.Culture = EX.GetCulture(language == "Korean" ? 1 : 0);

            label3.Text = Langs.MAIN_LABEL_1ST_OK;
            label4.Text = Langs.MAIN_LABEL_2ND_OK;

            krbTabControl1.TabPages[SETTING_TAB_INDEX].Text = Langs.MAIN_TAB_PAGE_SETTING;
            krbTabControl1.TabPages[RECIPE_TAB_INDEX].Text = Langs.MAIN_TAB_PAGE_RECIPE;
            krbTabControl1.TabPages[SENSOR_TAB_INDEX].Text = Langs.MAIN_TAB_PAGE_HWSTATUS;
            krbTabControl1.TabPages[PROFILE_TAB_INDEX].Text = Langs.MAIN_TAB_PAGE_RUN_PROFILE;
            krbTabControl1.TabPages[LOG_TAB_INDEX].Text = Langs.MAIN_TAB_PAGE_VIEW_PROFILE;

            if (ProgramType == Program.SINGLE_PROGRAMS)
            {
                krbTabControl1.TabPages[EXIT_TAB_INDEX].Text = Langs.MAIN_TAB_PAGE_EXIT;
            }
            else
            {
                krbTabControl1.Controls.Remove(this.tabPageEx6);
            }

            if (uiSettingPage != null)
            {
                uiSettingPage.SetGlobalLanguage();
            }
            if (uiTcSensorDataView != null)
            {
                uiTcSensorDataView.SetGlobalLanguage();
            }
            if (uiRecipePage != null)
            {
                uiRecipePage.SetGlobalLanguage();
            }
            if (uiProfilePage != null)
            {
                uiProfilePage.ChangeLanguage();
            }
            if (uiLogPage != null)
            {
                uiLogPage.SetLanguage();
            }
        }

        public void Resized(int tabWidth)
        {
            int height = GetProgramType() == Program.SINGLE_PROGRAMS ? 70 : 35;
            krbTabControl1.ItemSize = new Size(tabWidth, height);
            uiJobNameDisplay.Width = label3.Location.X - uiJobNameDisplay.Location.X - 10;
        }

        public void CloseAllDialog()
        {
            DisposeMmiLinker();

            if (sqlManager != null)
            {
                sqlManager.closeDB();
                sqlManager = null;
            }
            if (_tcSensorSerialPort != null)
            {
                if (_tcSensorSerialPort.IsOpen)
                {
                    _tcSensorSerialPort.DiscardInBuffer();
                    _tcSensorSerialPort.DiscardOutBuffer();
                    System.Threading.Tasks.Task.Factory.StartNew(() => _tcSensorSerialPort?.Close())?.Wait();
                }
                _tcSensorSerialPort = null;
            }
            if (navigator != null)
            {
                navigator.Close();
                navigator = null;
            }
        }

        public void TabSelect(int index)
        {
            if (GetOtherMain() != null)
            {
                GetOtherMain().krbTabControl1.SelectTab(index);
            }
        }

        public void FormClose()
        {
            _StatusUpdateTimer_Stop();

            /* SAVING CURRENT SETTING VALUE */
            uiSettingPage.UpdateData(false);
            uiProfilePage.SaveRecipe();

            /* PERFORMING CLOSE */
            CloseAllDialog();

            this.Close();
            this.Dispose();
        }

        //IMainForm.cs 인터페이스로 지정되어 있음
        public void NotifyChanged_UseZoneDisplay(bool useZoneDisplay)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => NotifyChanged_UseZoneDisplay(useZoneDisplay)));
                return;
            }

            UiProfileDataView.SetZoneDisplay(useZoneDisplay);
        }

        //IMainForm.cs 인터페이스로 지정되어 있음
        public void NotifyChanged_UseSimulation(bool useSimulation)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => NotifyChanged_UseSimulation(useSimulation)));
                return;
            }

            UiProfileDataView.SetSimulation(useSimulation);
        }

        private string GetINIVersion(string str)
        {
            int index = str.ToUpper().IndexOf("* VERSION");
            if (index >= 0)
            {
                string s = str.Substring(str.LastIndexOf(" ") + 1);
                return s;
            }
            return null;
        }

        private void _StatusUpdateTimer_Start()
        {
            //rtpmLog.Info( "[FDC TIMER] START." );
            _StatusUpdateTimer_Stop();
            _StatusUpdateTimer = new System.Threading.Timer(_StatusUpdateTimer_Callback);
            _StatusUpdateTimer.Change(3000, 3000);
        }

        private void _StatusUpdateTimer_Stop()
        {
            //rtpmLog.Info( "[FDC TIMER] STOP." );
            if (_StatusUpdateTimer != null)
            {
                _StatusUpdateTimer.Dispose();
                _StatusUpdateTimer = null;
            }
        }

        private void _StatusUpdateTimer_Callback(object state)
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new TDelegate<Object>(_StatusUpdateTimer_Callback), state);
                    return;
                }
                catch (Exception ex)
                {

                }
            }
            //rtpmLog.Info( "[FDC TIMER] CALLBACK." );

            this.Socket_SendSpecError(IsSpecOut);
            this.Socket_SendFDC1_SEN(StatusValues.Get().FDC1_SEN);
            this.Socket_SendFDC1_RST(StatusValues.Get().FDC1_RST);
            this.Socket_SendFDC1_SoakDwell(StatusValues.Get().FDC1_SoakDwell);
            this.Socket_SendFDC1_RST_4Line(StatusValues.Get().FDC1_RST_4Line);

            // For FDC2 in SSE version. Only Single Condition.
            this.Socket_SendFDC2_JobName(JobName);
            this.Socket_SendFDC2_RCP(StatusValues.Get().ProfileRecipe);
            this.Socket_SendFDC2_RST(StatusValues.Get().ProfileResults);
            this.Socket_SendFDC2_SEN(StatusValues.Get().Sensors);
            this.Socket_SendFDC2_CH_PWI(StatusValues.Get().ProfilePwis);

            // For standard.
            Socket_SendRTPM_SEN(StatusValues.Get().RTPM_SEN);
            Socket_SendRTPM_SVs(StatusValues.Get().RTPM_SVs);
            Socket_SendRTPM_CHs(StatusValues.Get().RTPM_CHs);
            Socket_SendRTPM_TCs(StatusValues.Get().RTPM_TCs);
        }

        private void LoadConfiguration()
        {
            Cfg = CFG.Get(ProgramType != Program.DUAL_REAR_PROGRAMS);

            var fullName = Cfg.SetLastSaveRecipeFullFileName;
            if (string.IsNullOrEmpty(fullName))
            {
                fullName = GetSetupFileName((ProgramType == Program.DUAL_REAR_PROGRAMS ? "R_Untitled" : "Untitled") + RECIPE_EXTENSION);
            }
            this.recipe = RcpSetting.Load(fullName, false);

            SetCurrentRecipeName(fullName);

            InitTabPagesAndSetLanguage();
        }

        private void NotifyJobChanged()
        {
            if (recipe != null)
            {
                uiRecipePage?.UpdateUI();
            }

            if (uiProfilePage != null)
            {
                uiProfilePage?.NotifyToView();
            }

            if (uiLogPage != null)
            {
                uiLogPage?.NotifyToViewSPC();
            }
        }

        /// <summary>
        /// 현재 레시피 이름을 설정한다.
        /// </summary>
        /// <param name="fullname"></param>
        private void SetCurrentRecipeName(string fullname)
        {
            Cfg.SetLastSaveRecipeFullFileName = fullname;
            string fileName = Path.GetFileNameWithoutExtension(Cfg.SetLastSaveRecipeFullFileName);
            JobName = fileName;
            if (GetDualMain() != null)
            {
                if (ProgramType == Program.DUAL_FRONT_PROGRAMS)
                {
                    GetDualMain().SetFrontTitle(GetPrefixSide() + Cfg.SetLastSaveRecipeFullFileName);
                }
                else if (ProgramType == Program.DUAL_REAR_PROGRAMS)
                {
                    GetDualMain().SetRearTitle(GetPrefixSide() + Cfg.SetLastSaveRecipeFullFileName);
                }
            }
            else
            {
                this.Text = Program.TITLE + Cfg.SetLastSaveRecipeFullFileName;
            }
        }

        private void MappingOptionsToRecipe()
        {
            recipe.SetCVLength = Cfg.SetCVLength;
            recipe.SetTCChannelNo = Cfg.SetTCChannelNo;
            recipe.SetDistanceSensor = Cfg.SetDistanceSensor;
            recipe.SetDistanceTCAndTCs = Cfg.SetDistanceTCAndTCs;
            recipe.SetDistanceTCandZone = Cfg.SetDistanceTCandZone;

            recipe.SetCvsUnit = Cfg.SetCvsUnit;
            recipe.SetZoneSize = Cfg.SetZoneSize;
            recipe.SetZoneNames = Cfg.SetZoneNames;
            recipe.SetZoneDistance = Cfg.SetZoneDistance;
            recipe.SetZoneTemps = Cfg.SetZoneTemps;
            if (uiProfilePage != null)
            {
                recipe.SetMMICVSpeed = uiProfilePage.ConveyorSpeed;
            }
        }

        /// <summary>
        /// 시작할 때 탭 페이지들을 초기화하고 언어를 설정한다.
        /// </summary>
        private void InitTabPagesAndSetLanguage()
        {
            if (uiSettingPage == null)
            {
                //rtpmLog.Info( "1" );
                uiSettingPage = new Setting.ConfigurationSettingView(this);
                uiSettingPage.Applied += OnSettingPage_Applied;
            }
            if (uiTcSensorDataView == null)
            {
                //rtpmLog.Info( "2" );
                uiTcSensorDataView = new HWStatus.TcSensorDataView(this);
                uiTcSensorDataView.CloseCommandReceived += (s, e) => { this?.Invoke(new Action(FormClose)); };
            }
            if (uiRecipePage == null)
            {
                //rtpmLog.Info( "3" );
                uiRecipePage = new Recipe.RecipeSettingView(this);
            }
            if (uiProfilePage == null)
            {
                //rtpmLog.Info( "4" );
                uiProfilePage = new RunProfile.ProfileDataView(this, this);
            }
            if (uiLogPage == null)
            {
                //rtpmLog.Info( "5" );
                uiLogPage = new ViewProfile.LogView(this);
            }

            krbTabControl1.TabPages[SETTING_TAB_INDEX].Controls.Add(uiSettingPage);
            krbTabControl1.TabPages[RECIPE_TAB_INDEX].Controls.Add(uiRecipePage);
            krbTabControl1.TabPages[SENSOR_TAB_INDEX].Controls.Add(uiTcSensorDataView);
            krbTabControl1.TabPages[PROFILE_TAB_INDEX].Controls.Add(uiProfilePage);
            krbTabControl1.TabPages[LOG_TAB_INDEX].Controls.Add(uiLogPage);

            krbTabControl1.SelectedIndex = recipe.IsEmptySensorStandardTemps() ?
                SETTING_TAB_INDEX :
                PROFILE_TAB_INDEX;

            //_localLanguage = new LocalLanguage();

            uiSettingPage.NotifyLanguageChanged();

            SetSettingOldValues();

            SetRecipeOldValues();

            TabSelectAction(PROFILE_TAB_INDEX);
        }

        private void TabSelectAction(int tabIndex)
        {
            if (uiProfilePage.IsCalibrationing || uiProfilePage.IsShowingEditDialog)
            {
                krbTabControl1.SelectTab(previousSelectedTabIndex);
                return;
            }
            if (tabIndex != EXIT_TAB_INDEX)
            {
                if (uiProfilePage.IsVerificationShowing)
                {
                    krbTabControl1.SelectTab(previousSelectedTabIndex);
                    return;
                }
                if (previousSelectedTabIndex == SETTING_TAB_INDEX ||
                   previousSelectedTabIndex == RECIPE_TAB_INDEX)
                {
                    CheckSettingChangedActionIfDiff();
                }
            }

            if (tabIndex == SETTING_TAB_INDEX)
            {
                SetSettingOldValues();
            }
            else if (tabIndex == RECIPE_TAB_INDEX)
            {
                SetRecipeOldValues();
            }
            else if (tabIndex == SENSOR_TAB_INDEX)
            {
            }
            else if (tabIndex == PROFILE_TAB_INDEX)
            {
                uiSettingPage.SetZoneValues();
                if (isServerConnectionRequestJobName)
                {
                    Socket_SendRequestJobName();
                    // 2026-09-16 ssy : 연결 전 요청은 보류한다. 실제 송신 완료 여부는 요청 함수에서 처리한다.
                }
                uiProfilePage?.UpdateChartReversed(PREF.Get().IsChartReversed);
            }
            else if (tabIndex == LOG_TAB_INDEX)
            {

            }
            else if (tabIndex == EXIT_TAB_INDEX)
            {
                if (!uiProfilePage.IsCalibrationing && DialogResult.OK == NMessageBox.Show(Langs.MESSAGE_MACHINE_IS_WORKING_DO_YOU_WANT_TO_END_WORK, "RTPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                {
                    FormClose();
                }
                krbTabControl1.SelectTab(previousSelectedTabIndex);
            }
        }

        private void OnSettingPage_Applied(object s, object[] e)
        {
            uiProfilePage?.UpdateChartReversed(PREF.Get().IsChartReversed);

            Debugs.Get.RTPM.Enabled = PREF.Get().UseDebugLog;
        }

        #region Socket Communication

        private void Socket_StartCommunications(bool showMMI)
        {
            InitializeMmiLinker(showMMI);

            isServerConnectionRequestJobName = Cfg.SetAutoChange;
            if (ProgramType != Program.DUAL_REAR_PROGRAMS)
            {
                mmiLinkTimer = new Timer();
                // 2026-09-16 ssy : 기존 2초 재시도를 1초로 줄여 자동 실행 순서에 따른 추가 대기를 줄인다.
                mmiLinkTimer.Interval = 1000;
                mmiLinkTimer.Tick += new EventHandler(MmiLinkTimer_Tick);
                mmiLinkTimer.Enabled = true;
            }
            //IsConnected();

            RS232C_SetSerial();

            bool tsmRealProfiler = Cfg.SetProfilerModel != null && Cfg.SetProfilerModel.Equals(CFG.PROFILE_TSM_REAL);
            string port = Cfg.SetSequencer;
            int tccount = Cfg.SetTCChannelNo;
            int tccountother = Cfg.SetTCChannelNo;
            int channelcount = Cfg.SetTemperatureControlNo;
            int startaddress = Cfg.SetFirstTemperatureControlAddr;
            if (tsmRealProfiler)
            {
                if (Cfg.SetTSMRealUseOneLineChannel)
                {
                    tccountother = Cfg.SetTSMRealTCCount;
                    channelcount = 2;
                }
                else
                {
                    tccount = Cfg.SetTCChannelNo + Cfg.SetTSMRealTCCount;
                }
            }


            if (ProgramType != Program.DUAL_REAR_PROGRAMS)
            {
                if (uiSettingPage != null)
                {
                    uiSettingPage.StartLinker(port, tccount, tccountother, channelcount, startaddress);
                }
            }
        }

        public void RS232C_SetSerial()
        {
            if (ProgramType != Program.DUAL_REAR_PROGRAMS)
            {
                if (extraSensorPlcLinker == null)
                {
                    extraSensorPlcLinker = new RtpmSerialPort();
                }

                if (_tcSensorSerialPort == null)
                {
                    _tcSensorSerialPort = new HanyoungSerialPort();
                }

                if (UiSettingPage != null)
                {
                    if (UiSettingPage.ExtraSensorPlcEnabeld)
                    {
                        if (_tcSensorSerialPort != null && !_tcSensorSerialPort.IsOpen)
                        {
                            _tcSensorSerialPort.Error -= new HanyoungSerialPort.CommunicationHandler(uiTcSensorDataView.TcSensorSerialPort_ErrorReceived);
                            _tcSensorSerialPort.Receive -= new HanyoungSerialPort.ChangeAddressHandler(uiTcSensorDataView.TcSensorSerialPort_SensorPvReceive);
                        }

                        if (!UiSettingPage._Is1stZoneEnabled)
                        {
                            extraSensorPlcLinker.Error += new RtpmSerialPort.CommunicationHandler(uiTcSensorDataView.TcSensorSerialPort_ErrorReceived);
                            extraSensorPlcLinker.Receive += new RtpmSerialPort.ChangeAddressHandler(uiTcSensorDataView.TcSensorSerialPort_SensorPvReceive);
                            extraSensorPlcLinker.ReceiveSingleData += new RtpmSerialPort.ChangeSingleDataHandler(uiTcSensorDataView.ExtraSensorPlcLinker_ReceiveSingleData);
                        }
                    }
                    else
                    {
                        if (extraSensorPlcLinker != null && !extraSensorPlcLinker.IsOpen)
                        {
                            extraSensorPlcLinker.Error -= new RtpmSerialPort.CommunicationHandler(uiTcSensorDataView.TcSensorSerialPort_ErrorReceived);
                            extraSensorPlcLinker.Receive -= new RtpmSerialPort.ChangeAddressHandler(uiTcSensorDataView.TcSensorSerialPort_SensorPvReceive);
                            extraSensorPlcLinker.ReceiveSingleData -= new RtpmSerialPort.ChangeSingleDataHandler(uiTcSensorDataView.ExtraSensorPlcLinker_ReceiveSingleData);
                        }

                        if (!UiSettingPage._Is1stZoneEnabled)
                        {
                            _tcSensorSerialPort.Error += new HanyoungSerialPort.CommunicationHandler(uiTcSensorDataView.TcSensorSerialPort_ErrorReceived);
                            _tcSensorSerialPort.Receive += new HanyoungSerialPort.ChangeAddressHandler(uiTcSensorDataView.TcSensorSerialPort_SensorPvReceive);
                        }
                    }
                }
            }
        }



        #endregion

        #region Profile Data Analyzer

        public double ConvertDistanceToTime(double distance)
        {
            // 거리(mm) / 속도(1 cm/min = 1/6 mm/sec) = sec
            return 6d * distance / UiRecipePage.GetConveyorSpeed();
        }

        public double TimeToDist(double time)
        {
            return time * UiRecipePage.GetConveyorSpeed() / 6d;
        }

        public double ComputeSlopeDiv(List<double> temperatures, int unit = 0)
        {
            if (temperatures == null || temperatures.Count == 0)
            {
                return 0;
            }

            var intervalSec = unit;
            var samplingTimeSec = Recipe.SetSamplingTime;
            var maxSlope = 0d;
            var minLength = (int)Math.Floor(intervalSec / samplingTimeSec);
            var divider = samplingTimeSec * minLength;

            if (minLength <= temperatures.Count && unit > 0)
            {
                var count = temperatures.Count / minLength;
                for (int i = 0; i < count; i++)
                {
                    var sti = minLength * i;
                    var tempSlope = (temperatures[sti + minLength - 1] - temperatures[sti]) / divider;

                    // 최대 기울기 찾기
                    if (maxSlope < tempSlope)
                    {
                        maxSlope = tempSlope;
                    }
                }
                //var remainder = temperatures.Count % minLength;
                //if (remainder != 0)
                //{
                //    double tempSlope = (temperatures.Last() - temperatures[temperatures.Count - minLength]) / divider;

                //    // 최대 기울기 찾기
                //    if (maxSlope < tempSlope)
                //    {
                //        maxSlope = tempSlope;
                //    }
                //}
            }
            else
            {
                maxSlope = (temperatures.Last() - temperatures.First()) / (temperatures.Count * samplingTimeSec);
            }

            return maxSlope;
        }

        public double ComputeSlopeDiv_Cool(List<double> temperatures, int unit = 0)
        {
            if (temperatures == null || temperatures.Count == 0)
            {
                return 0;
            }

            var intervalSec = unit;
            var samplingTimeSec = Recipe.SetSamplingTime;
            var minSlope = 0d;
            var minLength = (int)Math.Floor(intervalSec / samplingTimeSec);
            var divider = samplingTimeSec * minLength;

            if (minLength <= temperatures.Count && unit > 0)
            {
                var count = temperatures.Count / minLength;
                for (int i = 0; i < count; i++)
                {
                    var sti = minLength * i;
                    var tempSlope = (temperatures[sti + minLength - 1] - temperatures[sti]) / divider;

                    // 최소 기울기 찾기
                    if (minSlope > tempSlope)
                    {
                        minSlope = tempSlope;
                    }
                }
                //var remainder = temperatures.Count % minLength;
                //if (remainder != 0)
                //{
                //    double tempSlope = (temperatures.Last() - temperatures[temperatures.Count - minLength]) / divider;

                //    // 최소 기울기 찾기
                //    if (minSlope > tempSlope)
                //    {
                //        minSlope = tempSlope;
                //    }
                //}
            }
            else
            {
                minSlope = (temperatures.Last() - temperatures.First()) / (temperatures.Count * samplingTimeSec);
            }

            return minSlope;
        }

        public double ComputeSlopeDeltaT(List<double> temperatures, int unit = 0)
        {
            if (temperatures == null || temperatures.Count == 0)
            {
                return 0;
            }

            var intervalSec = unit;
            var samplingTimeSec = Recipe.SetSamplingTime;
            var maxSlope = 0.0d;
            var minLength = (int)Math.Floor(intervalSec / samplingTimeSec);

            if (minLength <= temperatures.Count && unit > 0)
            {
                for (int i = 0; i <= temperatures.Count - minLength; i++)
                {
                    double tempSlope = (temperatures[i + minLength - 1] - temperatures[i]) / intervalSec;

                    // 최대 기울기 찾기
                    if (maxSlope < tempSlope)
                    {
                        maxSlope = tempSlope;
                    }
                }
            }
            else
            {
                maxSlope = (temperatures.Last() - temperatures.First()) / (temperatures.Count * samplingTimeSec);
            }

            return maxSlope;
        }

        public double ComputeSlopeDeltaT_Cool(List<double> temperatures, int unit = 0)
        {
            if (temperatures == null || temperatures.Count == 0)
            {
                return 0;
            }

            var intervalSec = unit;
            var samplingTimeSec = Recipe.SetSamplingTime;
            var minSlope = 0.0d;
            var minLength = (int)Math.Floor(intervalSec / samplingTimeSec);

            if (minLength <= temperatures.Count && unit > 0)
            {
                for (int i = 0; i <= temperatures.Count - minLength; i++)
                {
                    double tempSlope = (temperatures[i + minLength - 1] - temperatures[i]) / intervalSec;

                    // 최소 기울기 찾기
                    if (minSlope > tempSlope)
                    {
                        minSlope = tempSlope;
                    }
                }
            }
            else
            {
                minSlope = (temperatures.Last() - temperatures.First()) / (temperatures.Count * samplingTimeSec);
            }

            return minSlope;
        }

        public double ComputePwi(double value, double lowerLimit, double upperLimit)
        {
            double rcpTimeDiff = upperLimit - lowerLimit;
            double rcpTimeDiffHalf = rcpTimeDiff * 0.5;

            return 100d * (value - (lowerLimit + rcpTimeDiffHalf)) / rcpTimeDiffHalf;
        }

        public bool IsSpecInOut(double value, double lowerLimit, double upperLimit)
        {
            return lowerLimit <= value && value <= upperLimit;
        }

        public string[,] GetSectionItemTitle()
        {
            return UiRecipePage.GetRecipeSectionTitles();
        }

        public bool GetSectionAnalyzingEnabled(int sectionIndex)
        {
            return UiRecipePage.IsRecipeItemEnabled(sectionIndex);
        }

        public double ComputeKickSlope(List<double> temps, double kickSetupTime)
        {
            var slope = 0.0d;
            // KIC2의 표시명이 바뀌어도 동일한 프로파일 타입이면 기존 샘플링 배율을 적용한다.
            var length = (int)(kickSetupTime * (Cfg.ProfileType == ProfileType.KIC2 ? 4d : 2d));

            if (temps.Count >= length)
            {
                for (int i = 0; i < temps.Count - length; i++)
                {
                    double tempSlope = (temps[i + length] - temps[i]) / kickSetupTime;
                    slope = (slope <= tempSlope) ? tempSlope : slope;
                }
            }
            else
            {
                slope = (temps.Last() - temps.First()) / kickSetupTime;
            }

            return slope;
        }

        #endregion

        #region Mega Lock

        [DllImport("mega.8590.dll")]
        private static extern int lockinitusb(int op1);

        public static int Lock_Init_usb(int op1)
        {
            int en_val = 9;
            int ad_val = 20;
            int Result;

            op1 = (op1 + ad_val) * en_val;
            try
            {
                Result = lockinitusb(op1);
                return (Result / en_val - ad_val);
            }
            catch
            {
                return 0;
            }
        }

        public const int MEGA_ID = 0x8590;
        private const int LOCK_FIND_SEC = 60;
        private bool locking = false;

        public Timer lockFindTimer;

        public bool HasMegaLock
        {
            set
            {
                hasMegaLock = value;
            }
        }


        protected override void WndProc(ref Message m)
        {
            UInt32 WM_DEVICECHANGE = 0x0219;
            if ((m.Msg == WM_DEVICECHANGE))
            {
                if (hasMegaLock)
                {
                    bool NotFoundLock = MainForm.Lock_Init_usb(0x8) != MEGA_ID;
                    if (NotFoundLock && !locking)
                    {
                        locking = true;
                        NMessageBox.Show("Lock not Found", "RTPM", NMessageBoxButtons.OK, MessageBoxIcon.Error);
                        NotFoundLock = MainForm.Lock_Init_usb(0x8) != MEGA_ID;
                        if (NotFoundLock)
                        {
                            if (GetDualMain() != null)
                            {
                                GetDualMain().FormClose();
                            }
                            else
                            {
                                FormClose();
                            }
                        }
                        locking = false;
                    }
                }
            }

            base.WndProc(ref m);
        }

        #endregion



    }
}
