using NamkangControls;
using RTPM._02_Pages._03_RtpmSensorDataView;
using RTPM.Controls;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using TsmReference;
using Excel = Microsoft.Office.Interop.Excel;

namespace RTPM.RunProfile
{
    public partial class ProfileDataView : UserControl
    {
        // 2026-09-16 ssy: KIC 기본 설정은 초당 4회(0.25초)다.
        // 파일에 기록된 실제 시간 간격이 있으면 그 값을 사용하며, 다른 프로파일러의 기본값은 바꾸지 않는다.
        private const double KicDefaultSamplingTime = 0.25d;

        private bool[] _isRamp1FoundSP = new bool[Pv.CHANNEL_COUNT];
        private bool[] _isRamp1FoundEP = new bool[Pv.CHANNEL_COUNT];

        private bool[] _isRamp2FoundSP = new bool[Pv.CHANNEL_COUNT];
        private bool[] _isRamp2FoundEP = new bool[Pv.CHANNEL_COUNT];

        private bool[] _isSoak1FoundSP = new bool[Pv.CHANNEL_COUNT];
        private bool[] _isSoak1FoundEP = new bool[Pv.CHANNEL_COUNT];

        private bool[] _isSoak2FoundSP = new bool[Pv.CHANNEL_COUNT];
        private bool[] _isSoak2FoundEP = new bool[Pv.CHANNEL_COUNT];

        private bool[] _isCoolFoundSP = new bool[Pv.CHANNEL_COUNT];
        private bool[] _isCoolFoundEP = new bool[Pv.CHANNEL_COUNT];

        private bool[] _ramp1InRange = new bool[Pv.CHANNEL_COUNT];
        private bool[] _soak1InRange = new bool[Pv.CHANNEL_COUNT];
        private bool[] _ramp2InRange = new bool[Pv.CHANNEL_COUNT];
        private bool[] _soak2InRange = new bool[Pv.CHANNEL_COUNT];
        private bool[] _coolInRange = new bool[Pv.CHANNEL_COUNT];

        /// <summary>
        /// 1차 승온 구간의 온도 목록을 전체 지원 채널 수로 준비합니다.
        /// </summary>
        private List<double>[] _foundRamp1Temperatures = Enumerable.Range(0, Pv.CHANNEL_COUNT).Select(_ => new List<double>()).ToArray();

        /// <summary>
        /// 2차 승온 구간의 온도 목록을 전체 지원 채널 수로 준비합니다.
        /// </summary>
        private List<double>[] _foundRamp2Temperatures = Enumerable.Range(0, Pv.CHANNEL_COUNT).Select(_ => new List<double>()).ToArray();
        /// <summary>
        /// 소크 구간의 온도 목록을 전체 지원 채널 수로 준비합니다.
        /// </summary>
        private List<double>[] _foundSoak1Temperatures = Enumerable.Range(0, Pv.CHANNEL_COUNT).Select(_ => new List<double>()).ToArray();
        /// <summary>
        /// 리플로 구간의 온도 목록을 전체 지원 채널 수로 준비합니다.
        /// </summary>
        private List<double>[] _foundSoak2Temperatures = Enumerable.Range(0, Pv.CHANNEL_COUNT).Select(_ => new List<double>()).ToArray();
        /// <summary>
        /// 냉각 구간의 온도 목록을 전체 지원 채널 수로 준비합니다.
        /// </summary>
        private List<double>[] _foundCoolTemperatures = Enumerable.Range(0, Pv.CHANNEL_COUNT).Select(_ => new List<double>()).ToArray();
        private UisysChannelResult[] _uisysChannelResults = new UisysChannelResult[Pv.CHANNEL_COUNT];


        public bool IsWhiteBackgroundChart
        {
            get
            {
                return isWhiteBackgroundChart;
            }
        }
        public bool IsCalibrationing
        {
            get
            {
                return _calibrationState == CALIBRATION_READY || _calibrationState == CALIBRATION_START;
            }
        }
        public bool IsViewCheckAny
        {
            get
            {
                var enabled = false;

                for (int i = 0; i < uiGrdTcChOptions?.RowCount; i++)
                {
                    if (IsChEnabled(i) || IsTcEnabled(i))
                    {
                        enabled = true;
                    }
                }

                return enabled;
            }
        }
        public bool IsVerificationShowing
        {
            get
            {
                return uiVerificationDialog?.Visible ?? false;
            }
        }
        public bool IsShowingEditDialog
        {
            get
            {
                return uiEditDialog?.Visible ?? false;
            }
        }
        public bool IsExcelEnabled
        {
            get
            {
                try
                {
                    var app = new Excel.Application();
                    if (app != null)
                    {
                        app.Quit();
                        app = null;
                    }
                    return true;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }
        public bool IsDistanceUnit
        {
            get
            {
                return uiAxisUnitSelected.SelectedIndex == UNIT_DISTANCE;
            }
        }
        public bool IsSpecError
        {
            get
            {
                return ((RectangleAnnotation)uiProfileChart.Annotations[0]).BackColor == BACK_SPECOUT_COLOR;
            }
        }

        public int PcbCount { get; set; }

        private bool _hasLiveConveyorSpeed;
        private double _liveConveyorSpeedCmMin;

        public double ConveyorSpeed
        {
            get { return _hasLiveConveyorSpeed ? _liveConveyorSpeedCmMin : 0d; }
        }

        public string ConveyorSpeedWithUnit
        {
            get
            {
                return $"{uiConveyorSpeedDisplay.Text} ({uiConveyorSpeedUnitDisplay.Text})";
            }
        }
        public string RecipeItemEnabledList
        {
            get
            {
                var combined = new StringBuilder();

                combined.Append(" ,");

                for (var i = 0; i < uiChkSectionSpecEnableds?.Length; i++)
                {
                    var stEd = GetSectionColumnIndexRange(i);
                    var hasHeader = uiChkSectionSpecEnableds[i].Checked;

                    for (var ii = stEd[0]; ii <= stEd[1]; ii++)
                    {
                        if (hasHeader)
                        {
                            combined.Append(uiGridProfileResults.Columns[ii].HeaderCell.Value);
                            if (i == Pv.SECT1 && ii == stEd[0] + 1)
                                combined.Append(_main.UiRecipePage.IsRamp1TimeCriterionEnabled() ? " (sec criterion)" : " (℃/s criterion)");
                        }
                        combined.Append(",");
                    }
                }

                combined.AppendLine();

                return combined.ToString();
            }
        }

        public RTPMsCustomPattern Recipe { get { return _main.Recipe; } }

        public MainForm MainPage { get { return _main; } }

        public Setting.ConfigurationSettingView SettingPage { get { return _main.UiSettingPage; } }

        [DllImport("gdi32.dll")] public static extern long BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);

        [DllImport("kernel32")] public static extern int SetFileAttributes(string lpFileName, int dwFileAttributes);

        private static int ZONE_ALPHA = 50;

        public static string NA = "NA";

        public static string PWI_LIMIT = "PWI Limit";

        public static Color BACK_ERROR1_COLOR = Color.Pink;

        public static Color BACK_ERROR2_COLOR = Color.Red;

        public static Color BACK_OK_COLOR = Color.White;

        public static Color BACK_OK_HEADER_COLOR = Color.FromArgb(240, 240, 240);

        public static Color BACK_HIGHLIGHT_COLOR = Color.Lime;

        public static Color BACK_SPECOUT_COLOR = Color.IndianRed;

        public static Color FORE_ERROR2_COLOR = Color.Pink;

        public static Color FORE_ERROR1_COLOR = Color.DarkRed;

        public static Color FORE_OK_COLOR = Color.Black;

        public static Color[] colors2 = new Color[]
        {
            Color.Red,
            Color.Green,
            Color.Blue,
            Color.Magenta,
            Color.Olive,
            Color.CornflowerBlue
        };

        public static Color[] colors = new Color[]
        {
            Color.FromArgb(20, colors2[0]),
            Color.FromArgb(20, colors2[1]),
            Color.FromArgb(20, colors2[2]),
            Color.FromArgb(20, colors2[3]),
            Color.FromArgb(20, colors2[4]),
            Color.FromArgb(20, colors2[5])
        };

        public const int READY = 0;

        public const int SPEC_IN = 1;

        public const int SPEC_OUT = 2;

        private const int FILE_ATTRIBUTE_HIDDEN = 2;

        private const int FDC2_MAX_PROFILER_CH_NUM = 6;

        private const int CH_START_ROW_IDX = 2;

        private const int TC_START_ROW_IDX = Pv.CHANNEL_COUNT + CH_START_ROW_IDX;

        private const int UNIT_DISTANCE = 0;

        private const int UNIT_TIME = 1;

        private const int CALIBRATION_NA = 0;

        private const int CALIBRATION_READY = 1;

        private const int CALIBRATION_START = 2;

        private const int CALIBRATION_STOP = 3;

        private const int DISTANCE_MIN = 400;

        private const int TC_DIFF_MIN = 2;

        private const int START_OFFSET = 200;

        private const int END_OFFSET = 200;

        private enum Mode { CH, TC };

        private MainForm _main;

        private Series[] uiSeriesProfileCHs = new Series[Pv.CHANNEL_COUNT];

        private Series[] uiSeriesProfileTCs = new Series[Pv.CHANNEL_COUNT];

        private Series uiSeriesRefRtpmSensorTemperatures;

        private Series uiSeriesTcSensorTemperatures;

        private Series uiSeriesZone;

        private Series uiSeriesPcbMove;

        private Axis uiSeriesAxisX1;

        private Axis uiSeriesAxisX2;

        private Axis uiSeriesAxisY1;

        private Axis uiSeriesAxisY2;

        private CheckBox[] uiChkSectionSpecEnableds = new CheckBox[Pv.SECTION_COUNT];

        private Timer tsmRealProfileTimer;

        private Timer dataLoggingTimer;

        private Timer pcbMovingTimer;

        private DateTime tsmRealStartDateTime;

        private DateTime m_PcbMoveStartDateTime = DateTime.Now;

        private CalloutAnnotation[] TCAnnotation = new CalloutAnnotation[Pv.CHANNEL_COUNT];

        private List<double> _distances_rtpmSensors = new List<double>();

        private List<double> _temperatures_rtpmSensors = new List<double>();

        private List<decimal> _profileDistances = new List<decimal>();

        private List<double> _UseChannelIndexs = new List<double>();

        private List<double> ZoneLengths = new List<double>();

        private List<double> _reflowZonePvs = new List<double>();

        private List<double> _reflowZoneSvs = new List<double>();

        private List<double> oldSensorStandardTemps = null;

        private List<int[]> _TcPositionIndexInCalibrationDistance = new List<int[]>();

        private List<double>[] _oldCalibartionDatas = null;

        // [Profile Sensor Count][Data Count]
        private List<double>[] _ProfileTcData = new List<double>[Pv.CHANNEL_COUNT];

        private ProfileEditForm uiEditDialog;

        private VerificationForm uiVerificationDialog;

        private ViewProfile.ProfileViewForm uiProfileViewer;

        private ExportExcelInformationForm uiExcelExportSettingDialog;

        private object _selected1;

        private object _selected2;

        private int _selectedCellColumn = -1;

        /// <summary>
        /// 2026-03 20 ssy
        /// 
        /// 결과 그리드에서 현재 "집중 표시(Focus View)" 중인 섹션 인덱스
        /// -1 : 전체 보기(기존 동작)
        ///  0~5 : 선택된 섹션만 차트의 Recipe 범위를 표시
        ///
        /// 주의:
        /// 하단 결과 그리드 컬럼 가시성은 이 포커스 값을 따르지 않는다.
        /// 그리드 컬럼은 항상 PWI Limit 옆 섹션 체크박스 상태로만 결정
        /// </summary>
        private int _focusedSectionIndex = -1;

        /// <summary>
        /// 기본값: 레시피 범위 선택은 가로(우측 AxisY2) 표시만 적용한다.
        /// false로 바꾸면 기존처럼 세로(X축 StripLine) 선택 표시도 함께 사용한다.
        /// </summary>
        private bool _recipeRangeSelectionHorizontalOnly = true;

        private int _calibrationState = 0;

        private int tsmRealChangeSec = 0;

        private int tsmRealSecondaryCheckCountBySec = 0;

        private int tesRealTimeTickSec = 0;

        private int comboUnitSelectedIndex = 0;
        private bool _hasManualXAxisRange;

        private int FirstTCAndFirstZoneDistance;

        private int _cellRowIndex = -1;

        private int cellrowindex1 = -1;

        private bool isTsmRealProfileStarted;

        private bool isReadyCapture;

        private bool isCaptureEnabled;

        private bool isWhiteBackgroundChart;

        private bool isExcelEnabled;

        private bool isZoneChanged;

        private bool _isSensorValueChanged;

        private bool[][] _checkagainTC_TSMReal;

        private bool[][] _recipeRangeChangesTC_TSMReal;

        private double _tsmRealCheckTime = 0d;

        private double[][,] _recipeTemps_TSMReal;

        private double[][,] _recipeTimes_TSMReal;

        // Variables of computed profile data.
        private double[,] _chTcLowerLimitDistances = new double[Pv.CHANNEL_COUNT * 2, Pv.SECTION_COUNT];

        private double[,] _chTcUpperLimitDistances = new double[Pv.CHANNEL_COUNT * 2, Pv.SECTION_COUNT];

        private double[] _tcAllCoolDownMinRanges = new double[Pv.CHANNEL_COUNT * 2];

        private double[] _tcAllCoolDownMaxRanges = new double[Pv.CHANNEL_COUNT * 2];

        private double[,] Ranges = new double[Pv.SECTION_COUNT, 2];

        private double oldSamplingTime = 0;

        private double oldCalibrationStartTime = 0;

        private double oldPositionX = double.MaxValue;

        private double oldPositionY = double.MaxValue;

        private double[] sqlVals = new double[12];

        private double ConveyorSpeedByPcbDraw;

        private double[,,] _FoundTemp = new double[Pv.CHANNEL_COUNT, Pv.SECTION_COUNT, 2];

        private double[,,] _FoundTime = new double[Pv.CHANNEL_COUNT, Pv.SECTION_COUNT, 2];

        private double[,] _temporaryFoundSectionRanges = new double[Pv.SECTION_COUNT, 2];

        private double[,] _foundSectionRanges = new double[Pv.SECTION_COUNT, 2];

        private bool[] _isSectionFoundSP = new bool[Pv.CHANNEL_COUNT];

        private bool[] _isSectionFoundEP = new bool[Pv.CHANNEL_COUNT];

        public double[] SpcLCL = new double[Pv.SECTION_COUNT];

        public double[] SpcNominal = new double[Pv.SECTION_COUNT];

        public double[] SpcUCL = new double[Pv.SECTION_COUNT];

        public double[] SpcAVG = new double[Pv.SECTION_COUNT];

        public double[] SpcStdDev = new double[Pv.SECTION_COUNT];

        private delegate void SaveSPCData();

        private IMainForm _analyzer;

        private TcSensorEditor uiDlgTcSensorEditor = new TcSensorEditor();

        // 2026-03-20 ssy 추가 - PCB 이동 마커 드로잉을 위한 변수들.
        #region pcb 이동 마커 벡터 드로잉

        //pcb.png 가져오는 부분이 주석되어 있어서 새로 추가
        bool _pcbMarkerInstalled;

        const float PCB_W = 21f;
        const float PCB_H = 4f;

        readonly PointF[] _topPts = new PointF[4];
        readonly PointF[] _sidePts = new PointF[4];
        readonly PointF[] _strip1Pts = new PointF[4];
        readonly PointF[] _strip2Pts = new PointF[4];

        readonly Brush _pcbTopBase = new SolidBrush(Color.FromArgb(0x19, 0xC7, 0x64));
        readonly Brush _pcbSide = new SolidBrush(Color.FromArgb(0x05, 0x33, 0x17));
        readonly Brush _pcbStrip1 = new SolidBrush(Color.FromArgb(0x0A, 0x7A, 0x3A));
        readonly Brush _pcbStrip2 = new SolidBrush(Color.FromArgb(0x04, 0x5A, 0x2A));

        #endregion

        // 2026-04-20 ssy 추가 - MMI Sync 관련 변수들
        #region 2026-04-20 MMI Sync 관련 변수 추가

        bool _isMmiSyncRecipeChanging = false;
        string _lastMmiSyncRequestedJobName = string.Empty;
        DateTime _lastMmiSyncRequestedTime = DateTime.MinValue;
        const int MMI_SYNC_DUPLICATE_IGNORE_MS = 1500;

        #endregion

        public ProfileDataView(MainForm main, IMainForm analyzer)
        {
            InitializeComponent();

            this._analyzer = analyzer;

            dgvGraphOptions.DoubleBuffered(true);
            _dgvInOutTemp.DoubleBuffered(true);
            uiGridProfileResults.DoubleBuffered(true);
            uiGridSensorTemperatureDifferences.DoubleBuffered(true);
            uiGrdTcChOptions.DoubleBuffered(true);

            var type = uiProfileChart.GetType();
            var propertyInfo = type.GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
            propertyInfo.SetValue(uiProfileChart, true, null);

            Dock = DockStyle.Fill;

            _main = main;

            InitializeAll();

            InitializeTsmRealProfileTimer();
            InitializeDataLoggingTimer(main);
            InitializePcbMovingTimer();

            SetChartBackgroundColor(main.Cfg.WhiteBackgroundChart);
            SetConveyorSpeedUnit(main.Cfg.SetCvsUnit);

            uiExcelReportButton.Visible = isExcelEnabled = IsExcelEnabled;
            uiRound1DigitEnabled.Checked = main.Cfg.IsResultsRound;

            uiBtnSaveProfileData.Visible = PREF.Get().UseSimulation;

            uiBtnShowTcSensorEditor.Visible = PREF.Get().UseSimulation;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            uiAxisUnitSelected.Location = new Point(splitContainer4.Panel1.ClientSize.Width - uiAxisUnitSelected.Width - 5, 5);
            uiZoomResetButton.Location = new Point(5, splitContainer4.Panel1.ClientSize.Height - uiZoomResetButton.Height - 5);
            uiRangeX.Location = new Point(splitContainer4.Panel1.ClientSize.Width - uiRangeX.Width - 5, splitContainer4.Panel1.ClientSize.Height - uiRangeX.Height - 5);
            uiBackgroundColorSwitchButton.Location = new Point(splitContainer4.Panel1.ClientSize.Width - uiBackgroundColorSwitchButton.Width - 5, uiRangeX.Location.Y - uiBackgroundColorSwitchButton.Height - 5);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            SetZoneDisplay(PREF.Get().UseZoneDisplay);
        }

        /// <summary>
        /// 2026-03-20 ssy 수정 특정 셀 클릭시 해당 셀에 맞는 프로파일 구간과 레시피 구간을 강조 표시하기 위한 이벤트로 변경
        /// 그리드 셀 클릭 시 해당 셀에 맞는 프로파일 구간과 레시피 구간을 강조 표시하기 위한 이벤트
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void uiProfileGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            BeginInvoke(new Action(() =>
            {
                if (e.RowIndex >= uiGridProfileResults.RowCount || e.ColumnIndex >= uiGridProfileResults.ColumnCount)
                {
                    return;
                }

                var clickedCell = uiGridProfileResults[e.ColumnIndex, e.RowIndex];
                if (clickedCell != null)
                {
                    uiGridProfileResults.CurrentCell = clickedCell;
                    uiGridProfileResults.ClearSelection();
                    clickedCell.Selected = true;
                }

                RefreshProfileFocusBySelectedCell(e.RowIndex, e.ColumnIndex);
                OnDgvProfileResults_CellSelected(e.RowIndex, e.ColumnIndex);
                uiProfileChart.Invalidate();
            }));
        }

        protected void uiProfileGrid_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
        {
            uiVerificationShowButton.Width = uiGridProfileResults.Columns[0].HeaderCell.Size.Width - 5;
        }

        protected void uiZoomResetButton_Click(object sender, EventArgs e)
        {
            uiSeriesAxisX1.ScaleView.Position = Double.NaN;
            uiSeriesAxisX1.ScaleView.Size = Double.NaN;

            uiSeriesAxisX2.ScaleView.Position = Double.NaN;
            uiSeriesAxisX2.ScaleView.Size = Double.NaN;

            uiSeriesAxisY1.ScaleView.Position = Double.NaN;
            uiSeriesAxisY1.ScaleView.Size = Double.NaN;

            uiSeriesAxisY2.ScaleView.Position = Double.NaN;
            uiSeriesAxisY2.ScaleView.Size = Double.NaN;
        }

        protected void uiRangeY_Validated(object sender, EventArgs e)
        {
            SetAxisYMaximum();
        }

        protected void uiRangeY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                SetAxisYMaximum();
            }
        }

        protected void uiRangeX_Validated(object sender, EventArgs e)
        {
            ApplyManualXAxisRange();
        }

        protected void uiRangeX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                ApplyManualXAxisRange();
            }
        }

        private void ApplyManualXAxisRange()
        {
            int value;
            if (!uiRangeX.HasError && int.TryParse(uiRangeX.Text, out value)
                && value >= (IsDistanceUnit ? DISTANCE_MIN : ConvertDistanceToTime(DISTANCE_MIN))
                && value <= uiRangeX.SetMax)
            {
                _hasManualXAxisRange = true;
            }
            UpdateAxisX();
        }

        protected void uiXAxisUnitSelected_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboUnitSelectedIndex != uiAxisUnitSelected.SelectedIndex)
            {
                comboUnitSelectedIndex = uiAxisUnitSelected.SelectedIndex;
                uiRangeX.SetMin = !IsDistanceUnit ? (double)ConvertDistanceToTime(DISTANCE_MIN) : DISTANCE_MIN;
                int dist = uiRangeX.GetIntValue();
                dist = (int)(IsDistanceUnit ? TimeToDist(dist) : ConvertDistanceToTime(dist));
                int min = IsDistanceUnit ? DISTANCE_MIN : (int)ConvertDistanceToTime(DISTANCE_MIN);
                dist = dist < min ? min : dist;
                uiRangeX.SetValue(dist);
                UpdateAxisX();
            }
        }

        protected void BtnStartProfile_Click(object s, EventArgs e)
        {
            StartProfile();
        }

        protected void uiCalibrationEnabled_CheckedChanged(object sender, EventArgs e)
        {
            if (uiCalibrationEnabled.Checked)
            {
                if (DialogResult.OK == NMessageBox.Show(Langs.MESSAGE_DO_YOU_WANT_TO_SAVE_THE_CURRENT_TEMPERATURE_OF_PROFILER, "RTPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question))
                {
                    SetSensorStandardTemps(_temperatures_rtpmSensors);
                    SetCalibrationDataAndEnabled(true, false);
                }
                uiCalibrationEnabled.Checked = false;
            }
        }

        protected void uiProfileChart_CursorPositionChanging(object sender, CursorEventArgs e)
        {
            if (uiVerificationDialog != null && uiVerificationDialog.Visible)
            {
                if (oldPositionX == double.MaxValue)
                {
                    if (e.Axis.Equals(uiSeriesAxisX1))
                    {
                        oldPositionX = e.NewPosition;
                    }
                }
                if (oldPositionY == double.MaxValue)
                {
                    if (e.Axis.Equals(uiProfileChart.ChartAreas[0].AxisY))
                    {
                        oldPositionY = e.NewPosition;
                    }
                }
            }
        }

        protected void uiProfileChart_CursorPositionChanged(object sender, CursorEventArgs e)
        {
            if (uiVerificationDialog != null && uiVerificationDialog.Visible)
            {
                if (e.Axis.Equals(uiSeriesAxisX1))
                {
                }
                else if (e.Axis.Equals(uiProfileChart.ChartAreas[0].AxisY))
                {

                    int v = (int)e.NewPosition;
                    int min = (int)(oldPositionY < v ? oldPositionY : v);
                    int max = (int)(oldPositionY < v ? v : oldPositionY);

                    uiVerificationDialog.SetTemps(min, max);
                    //main.getRecipe().SetTemps(0, 0, 1, min, max);


                    oldPositionX = double.MaxValue;
                    oldPositionY = double.MaxValue;
                }
            }
        }

        protected void uiVerificationShowButton_Click(object sender, EventArgs e)
        {
            if (uiVerificationDialog == null || !uiVerificationDialog.Visible)
            {
                uiVerificationDialog = new VerificationForm(_main);
            }
            if (!uiVerificationDialog.Visible)
            {
                uiSeriesAxisX1.ScaleView.Zoomable = false;
                uiSeriesAxisY1.ScaleView.Zoomable = false;
                uiProfileChart.ChartAreas[0].CursorY.Interval = 1;
                uiProfileChart.ChartAreas[0].CursorX.Interval = uiSeriesAxisX1.Maximum;
                uiVerificationDialog.Show(this);
                //        verificationDialog.Location = main.PointToScreen(new Point(splitContainer1.SplitterDistance + 20, 0));
                //verificationDialog.Size = new Size(splitContainer1.Width - splitContainer1.SplitterDistance, 300);
            }
        }

        protected void uiRecipeSyncEnabled_CheckedChanged(object sender, EventArgs e)
        {
            if (IsShowingEditDialog)
            {
                return;
            }
            _main.Cfg.SetAutoChange = uiRecipeSyncEnabled.Checked;
            if (uiRecipeSyncEnabled.Checked)
            {
                _main.Socket_SendRequestJobName();
            }

            if (_main.GetOtherMain() != null && _main.GetOtherMain().UiProfileDataView != null)
            {
                _main.GetOtherMain().UiProfileDataView.uiRecipeSyncEnabled.Checked = uiRecipeSyncEnabled.Checked;
            }
        }



        protected void uiSensorOptionGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //using (new Stopwatch())
            {
                if ((e.ColumnIndex == 0 || e.ColumnIndex == 3) && e.RowIndex >= 0)
                {
                    DataGridViewCheckBoxCell check = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    cellrowindex1 = e.RowIndex;
                    _selected2 = check.Value;

                    SendFDC2();

                    SetRTPM_SVs();
                    SetRTPM_CHs();
                    SetRTPM_TCs();
                }
            }
        }

        protected void uiSensorOptionGrid_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            //using (new Stopwatch())
            {
                if (uiGrdTcChOptions.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)
                {
                    uiGrdTcChOptions.EndEdit();
                }
                if ((e.ColumnIndex == 0 || e.ColumnIndex == 3) && e.RowIndex >= 0)
                {
                    DataGridViewCheckBoxCell check = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    if (cellrowindex1 == e.RowIndex && _selected2 == check.Value)
                    {
                        check.Value = check.Value == check.FalseValue ? check.TrueValue : check.FalseValue;
                        if (e.ColumnIndex == 3)
                        {
                            RedrawProfileSensorBasisGraph(e.RowIndex);
                        }
                        else
                        {
                            RedrawProfileSensorGraph(e.RowIndex);

                            SendFDC1_RST();
                            SendFDC1_RST_4Line();

                            SendFDC2();

                            SetRTPM_SVs();
                            SetRTPM_CHs();
                            SetRTPM_TCs();
                        }
                    }
                }
            }
        }

        protected void uiSensorOptionGrid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (uiGrdTcChOptions.IsCurrentCellDirty)
            {
                uiGrdTcChOptions.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        protected void uiSensorOptionGrid_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 || e.ColumnIndex == 5)
            {
                colorDialog.Color = uiGrdTcChOptions.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor;
                if (DialogResult.OK == colorDialog.ShowDialog(this))
                {
                    uiGrdTcChOptions.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.SelectionForeColor = colorDialog.Color;
                    uiGrdTcChOptions.Rows[e.RowIndex].Cells[e.ColumnIndex].Style.ForeColor = colorDialog.Color;

                    if (e.ColumnIndex == 5)
                    {
                        RedrawProfileSensorBasisGraph(e.RowIndex);
                    }
                    else
                    {
                        RedrawProfileSensorGraph(e.RowIndex);

                        SendFDC1_RST();
                        SendFDC1_RST_4Line();

                        SendFDC2();

                        SetRTPM_SVs();
                        SetRTPM_CHs();
                        SetRTPM_TCs();
                    }
                }
            }
        }

        protected void uiPrintButton_Click(object sender, EventArgs e)
        {
            if (uiGraphPrinted.Checked)
            {
                GraphPrint();
            }
            else
            {
                PageSetupDialog psd = new PageSetupDialog();
                PrintPreviewDialog ppd = new PrintPreviewDialog();
                System.Drawing.Printing.PrintDocument pd = new System.Drawing.Printing.PrintDocument();
                psd.Document = pd;
                psd.PageSettings.Margins = new System.Drawing.Printing.Margins(5, 5, 5, 5);
                psd.PageSettings.Landscape = true;
                ppd.Document = pd;
                ppd.UseAntiAlias = true;

                if (psd.ShowDialog() == DialogResult.OK)
                {
                    ppd.Document.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.uiProfilePage_PrintPage);
                    ppd.ShowDialog(this);

                }
            }
        }

        protected void uiProfilePage_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            /*
            bitmap = new Bitmap(this.Width + 100, this.Height + 100);
            panel.DrawToBitmap(bitmap, new Rectangle(new Point(this.splitContainer2.Location.X, this.splitContainer2.Location.Y), new Size(bitmap.Width, bitmap.Height)));
            Image img = bitmap.GetThumbnailImage((int)(e.MarginBounds.Width), (int)(e.MarginBounds.Height), null, IntPtr.Zero);
      
            e.Graphics.DrawImage((Image)img, e.PageSettings.Margins.Left, e.PageSettings.Margins.Top);
            img.Dispose();
            */

            int marginl = e.PageSettings.Margins.Left;
            int margint = e.PageSettings.Margins.Top;
            int marginb = e.PageSettings.Margins.Bottom;
            int marginr = e.PageSettings.Margins.Right;

            /*
            RectangleF rect = new RectangleF(e.PageSettings.PrintableArea.X - e.PageSettings.HardMarginX,
            e.PageSettings.PrintableArea.Y - e.PageSettings.HardMarginY,
            e.PageSettings.Landscape ? e.PageSettings.PrintableArea.Height : e.PageSettings.PrintableArea.Height,
            e.PageSettings.Landscape ? e.PageSettings.PrintableArea.Width : e.PageSettings.PrintableArea.Height);
             * */

            RectangleF rect = new RectangleF(marginl, margint,
              e.PageBounds.Width - (marginl + marginr + 2 * e.PageSettings.HardMarginX),
              e.PageBounds.Height - (margint + marginb + 2 * e.PageSettings.HardMarginY));
            //Console.WriteLine(rect + " :" + e.GetType());
            e.Graphics.DrawImage((Image)GetImage(), rect);//e.PageBounds);//e.PageSettings.Margins.Left, e.PageSettings.Margins.Top);
        }

        protected void uiProfileChart_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Rectangle chartPosition = new Rectangle();
            if (e.PageSettings.Landscape)
            {
                e.Graphics.RotateTransform(0);
                chartPosition.Location = new Point(e.MarginBounds.X, e.MarginBounds.Y);
                chartPosition.Size = new Size(e.MarginBounds.Width, e.MarginBounds.Height);
            }
            else
            {
                e.Graphics.RotateTransform(90);
                chartPosition.Location = new Point(e.MarginBounds.X, e.MarginBounds.Y - e.MarginBounds.Width - (e.PageSettings.Margins.Left + e.PageSettings.Margins.Right));
                chartPosition.Size = new Size(e.MarginBounds.Height, e.MarginBounds.Width);
            }
            uiProfileChart.Printing.PrintPaint(e.Graphics, chartPosition);
        }

        protected void uiExcelReportButton_Click(object sender, EventArgs e)
        {
            if (uiExcelExportSettingDialog == null)
            {
                uiExcelExportSettingDialog = new ExportExcelInformationForm(_main, this, _main.Cfg, true, uiGridProfileResults);
            }

            uiExcelExportSettingDialog.ShowDialog();
        }

        protected void uiBackgroundColorSwitchButton_Click(object sender, EventArgs e)
        {
            if (_main.GetOtherMain() != null)
            {
                _main.GetOtherMain().UiProfileDataView.SetChartBackgroundColor(!isWhiteBackgroundChart);
            }

            SetChartBackgroundColor(!isWhiteBackgroundChart);
        }

        protected void uiProfileChart_AxisScrollBarClicked(object sender, ScrollBarEventArgs e)
        {
            if (e.ButtonType == ScrollBarButtonType.ZoomReset)
            {
                e.IsHandled = true;

                uiSeriesAxisX1.ScaleView.ZoomReset();
                uiSeriesAxisX2.ScaleView.ZoomReset();
                uiSeriesAxisY1.ScaleView.ZoomReset();
                uiSeriesAxisY2.ScaleView.ZoomReset();
            }
        }

        protected void uiRecipeItemEnableds_CheckedChanged(object sender, EventArgs e)
        {
            SetVisibleColumnsView();
        }

        protected void uiHideOptionButton_Click(object sender, EventArgs e)
        {
            ShowOptions(!splitContainer4.Panel2Collapsed);
        }

        protected void uiRound1DigitEnabled_CheckedChanged(object sender, EventArgs e)
        {
            _main.Recipe.IsResultsRound = uiRound1DigitEnabled.Checked;

            if (_main.Cfg.IsResultsRound = uiRound1DigitEnabled.Checked)
            {
                RoundingAnalysisResults();
            }
        }

        protected void uiReportExportMenu_Click(object sender, EventArgs e)
        {
            if (uiExcelExportSettingDialog == null)
            {
                uiExcelExportSettingDialog = new ExportExcelInformationForm(_main, this, _main.Cfg, true, uiGridProfileResults);
            }

            uiExcelExportSettingDialog.ShowDialog();
        }

        protected void uiRecipeAndTcDataExportMenu_Click(object sender, EventArgs e)
        {
            ExportRecipeAndTCDatas();
        }

        protected void PcbMovingTimer_Tick(object sender, EventArgs e)
        {
            if (ConveyorSpeedByPcbDraw > 0 && _main.UiSettingPage.ConveyorLength > 0 && uiSeriesPcbMove != null && uiSeriesPcbMove.Points.Count > 0)
            {
                var now = DateTime.Now;
                var passedMSec = now.Subtract(m_PcbMoveStartDateTime).TotalMilliseconds / 100f;//시작 이후 진행된 시간의 크기
                try
                {
                    for (int i = uiSeriesPcbMove.Points.Count - 1; i >= 0; i--)
                    {
                        uiSeriesPcbMove.Points[i].XValue += passedMSec * ((ConveyorSpeedByPcbDraw / 600f));
                        if (uiSeriesPcbMove.Points[i].XValue > (double)_main.UiSettingPage.ConveyorLength)
                        {
                            uiSeriesPcbMove.Points.RemoveAt(i);
                        }
                    }
                    if (uiSeriesPcbMove.Points.Count == 0)
                    {
                        pcbMovingTimer.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    //Console.WriteLine(e1.ToString());
                }
                m_PcbMoveStartDateTime = now;
            }
        }

        protected void DataLoggingTimer_Tick(object sender, EventArgs e)
        {
            string data = "";

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                if (IsProfileSensorEnabled(i))
                {
                    data += DateTime.Now.ToString("yyy.MM.dd_HH:mm:ss") + "\t";
                    DataGridViewRow row = uiGridProfileResults.Rows[i + Pv.CHANNEL_COUNT + 2];

                    data += row.Cells[0].FormattedValue + "\t";
                    for (int j = 0; j < uiChkSectionSpecEnableds.Length; j++)
                    {
                        int[] startend = GetSectionColumnIndexRange(j);
                        for (int t = startend[0]; t <= startend[1]; t++)
                        {
                            data += uiChkSectionSpecEnableds[j].Checked ? row.Cells[t].FormattedValue + "\t" : "\t";
                        }
                    }
                    data += "\r\n";
                }
            }

            if (data.Length != 0)
            {
                string filename = MainForm.GetDataDirectory() + "\\" + DateTime.Today.ToString("yyyyMMdd") + "_" + _main.JobName + ".txt";

                try
                {

                    using (FileStream st = new FileStream(filename, FileMode.OpenOrCreate))
                    {
                        using (StreamReader r = new StreamReader(st, Encoding.Default))
                        {
                            string s = r.ReadToEnd();

                            using (StreamWriter writer = new StreamWriter(st, Encoding.Default))
                            {

                                writer.BaseStream.Seek(0, SeekOrigin.Begin);
                                writer.WriteLine(data + s);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }


        private CustomLabel GetNewCustomLabel(decimal value, GridTickTypes type, decimal interval, bool isTime)
        {
            return GetNewCustomLabel(Math.Round(value, 1).ToString(), value, type, interval, isTime);
        }

        private CustomLabel GetNewCustomLabel(string text, decimal value, GridTickTypes type, decimal interval, bool isTime)
        {
            interval = interval < 50 ? 50 : interval;

            if (isTime)
            {
                value = TimeToDist(value);
                interval = TimeToDist(interval);
            }

            var cl = new CustomLabel();
            cl.GridTicks = type;
            cl.Text = text;
            cl.ToPosition = (double)(value + interval / 2m);
            cl.FromPosition = (double)(value - interval / 2m);

            return cl;
        }

        private CustomLabel GetNewCustomLabel(string text, decimal from, decimal to, GridTickTypes type, int index, LabelMarkStyle markStyle)
        {
            var cl = new CustomLabel();

            cl.GridTicks = type;
            cl.Text = text;
            cl.ToPosition = (double)from;
            cl.FromPosition = (double)to;
            cl.RowIndex = index;
            cl.LabelMark = markStyle;

            return cl;
        }

        private Series GetNewSeries(bool IsCH)
        {
            var series = new Series();

            series.ChartType = SeriesChartType.Line;
            series.CustomProperties = "EmptyPointValue=Zero";
            series.EmptyPointStyle.IsValueShownAsLabel = false;
            series.IsVisibleInLegend = false;
            series.BorderDashStyle = IsCH ? ChartDashStyle.Dot : ChartDashStyle.Solid;
            series.BorderWidth = IsCH ? 1 : 3;
            series.Color = Color.Transparent;

            return series;
        }

        private Color GetNewColor(string s)
        {
            if (s.Length == 8)
            {
                try
                {
                    return Color.FromArgb(Convert.ToInt32(s, 16));
                }
                catch (Exception)
                {
                }
            }
            return Color.FromName(s);
        }

        private Color GetGraphOptionColor(int i)
        {
            return dgvGraphOptions.Rows[i].Cells[2].Style.ForeColor;
        }

        private Color GetColorOfProfileSensorGraph(int i)
        {
            return uiGrdTcChOptions.Rows[i].Cells[2].Style.ForeColor;
        }

        private Color GetColorOfProfileSensorBasisGraph(int i)
        {
            return uiGrdTcChOptions.Rows[i].Cells[5].Style.ForeColor;
        }

        private int GetIndexFromStartEnd(int v)
        {
            if (v >= 1 && v <= 3)
                return 0;
            if (v >= 4 && v <= 6)
                return 1;
            if (v >= 7 && v <= 9)
                return 2;
            if (v >= 10 && v <= 11)
                return 3;
            if (v >= 12 && v <= 13)
                return 4;
            if (v >= 14 && v <= 16)
                return 5;
            return -1;
        }



        public void SetRecipeMinMaxFromSPC(int index, int i, double v)
        {
            _main.Recipe.SetRecipeMinMaxFromSPC[index, i] = v;
        }

        public void SetReferenceProfileSensorEnabled(int idx, bool enabled)
        {
            //var cell = (DataGridViewCheckBoxCell)uiSensorOptionGrid.Rows[idx].Cells[3];
            if (uiGrdTcChOptions.Rows[idx].Cells[3] is DataGridViewCheckBoxCell cell)
            {
                cell.Value = enabled ? cell.TrueValue : cell.FalseValue;
                RedrawProfileSensorBasisGraph(idx);
            }
        }

        public void NotifyToView()
        {
            var recipe = _main.Recipe;
            var views = recipe.SetGraphViews;
            var colors = recipe.SetGraphColors;

            for (int i = 0; i < views.Length; i++)
            {
                SetGraphOptionEnabledAndColor(i, views[i], GetNewColor(colors[i]));
            }

            var tccolors = recipe.SetColorTCChannel;
            var tcview = recipe.SetViewTCChannel;
            var chcolors = recipe.SetColorCHChannel;
            var chview = recipe.SetViewCHChannel;

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                CheckCHTCViewOptions(i, tcview[i], GetNewColor(tccolors[i]), chview[i], GetNewColor(chcolors[i]));
                RedrawProfileSensorBasisGraph(i);
                RedrawProfileSensorGraph(i);
            }

            var viewrecipe = recipe.SetViewRunProfileRecipe;

            for (int i = 0; i < uiChkSectionSpecEnableds.Length; i++)
            {
                uiChkSectionSpecEnableds[i].Checked = viewrecipe[i];
            }

            ShowOptions(!_main.Cfg.SetHideProfileOptions);

            ReDrawZoneSerise();
            RedrawRtpmSensorGraph();
            RedrawRtpmSensorBasisGraph();

            if (!_hasManualXAxisRange)
            {
                uiAxisUnitSelected.SelectedIndex = UNIT_DISTANCE;
                uiRangeX.SetValue(recipe.MaxViewX);
            }
            uiRangeY.SetValue(recipe.MaxViewY);
            SetAxisYMaximum();

            SetCalibrationDataAndEnabled(true, true);

            uiRecipeSyncEnabled.Checked = _main.Cfg.SetAutoChange;

            isReadyCapture = true;
            SetMainErrorStatus();
        }

        public void NotifyPcbEntered(int railNumber)
        {
            UpdatePcbDrawSpeedFromRecipeSetting();

            if (_calibrationState == CALIBRATION_READY)
            {
                if (!tsmRealProfileTimer.Enabled)
                {
                    isTsmRealProfileStarted = false;
                    tsmRealStartDateTime = DateTime.Now;
                    _calibrationState = CALIBRATION_START;
                    btnStartProfile.Text = "Calibrationing...";

                    CloneCalibrationDatas();

                    _main.Recipe.ClearSetCalibrationDatas();

                    for (int i = 0; i < uiSeriesProfileCHs.Length; i++)
                    {
                        uiSeriesProfileCHs[i].Points.Clear();
                        uiSeriesProfileTCs[i].Points.Clear();
                    }

                    InitializeRanges();

                    InitializeSectionXRanges();

                    tsmRealProfileTimer.Enabled = true;

                    AddPcbIcon();
                }
            }
            else if (railNumber == _main.UiSettingPage.GetPcbSensorNumber())
            {
                AddPcbIcon();
            }
            //Console.WriteLine("check : " + railNumber + " :" + main.getSetting().GetPcbSensorNumber());

        }

        public void SetConveyorSpeedConnecting()
        {
            _hasLiveConveyorSpeed = false;
            _liveConveyorSpeedCmMin = 0d;
            uiConveyorSpeedDisplay.Text = _main.Cfg.SetLanguage == "Korean" ? "연결 중" : "Connecting";
        }

        public void SetConveyorSpeed(float f)
        {
            if (float.IsNaN(f) || float.IsInfinity(f)) return;
            _hasLiveConveyorSpeed = true;
            _liveConveyorSpeedCmMin = f;
            //cm/min
            int unit = _main.UiSettingPage.GetConveyorUnit();

            uiConveyorSpeedDisplay.Text = MainForm.NotifyCVSValue(unit, f).ToString();

            UpdatePcbDrawSpeedFromRecipeSetting();
        }

        private void UpdatePcbDrawSpeedFromRecipeSetting()
        {
            // 실시간 그래프 이동 거리는 MMI 표시 속도가 아니라 실시간 검사 조건의 지정 속도를 기준으로 계산한다.
            ConveyorSpeedByPcbDraw = _main.UiRecipePage.GetConveyorSpeed() * 10d;
        }

        public void SyncMMIFromJobName(string jobName)
        {
            if (!uiRecipeSyncEnabled.Checked)
                return;

            string normalizedJobName = NormalizeMmiSyncJobName(jobName);
            string currentJobName = NormalizeMmiSyncJobName(_main.JobName);

            Debugs.Get.RTPM.Info(
                $"Received recipe name from MMI : [{jobName}]"
                + $" / Normalized=[{normalizedJobName}]"
                + $" / Current=[{currentJobName}]");

            // 공백/대소문자 차이만 있는 동일 레시피는 다시 로드하지 않음
            if (string.Equals(currentJobName, normalizedJobName, StringComparison.OrdinalIgnoreCase))
            {
                Debugs.Get.RTPM.Info("Recipe is same.");
                return;
            }

            // 이미 MMI Sync 처리 중이면 재진입 방지
            if (_isMmiSyncRecipeChanging)
            {
                Debugs.Get.RTPM.Info(
                    "MMI Sync recipe change is already in progress. Ignore duplicated request."
                    + $" Requested=[{normalizedJobName}]");
                return;
            }

            // 같은 JobName이 짧은 시간 안에 반복 수신되면 무시
            if (string.Equals(_lastMmiSyncRequestedJobName, normalizedJobName, StringComparison.OrdinalIgnoreCase))
            {
                double elapsedMs = DateTime.Now.Subtract(_lastMmiSyncRequestedTime).TotalMilliseconds;
                if (elapsedMs >= 0 && elapsedMs < MMI_SYNC_DUPLICATE_IGNORE_MS)
                {
                    Debugs.Get.RTPM.Info(
                        "Duplicated MMI Sync request ignored."
                        + $" Requested=[{normalizedJobName}]"
                        + $" ElapsedMs=[{elapsedMs:0}]");
                    return;
                }
            }

            _lastMmiSyncRequestedJobName = normalizedJobName;
            _lastMmiSyncRequestedTime = DateTime.Now;

            if (PREF.Get().MmiSyncDelayTime_sec == 0)
            {
                Debugs.Get.RTPM.Info($"PREF.Get().MmiSyncDelayTime_sec = {PREF.Get().MmiSyncDelayTime_sec}");
                Debugs.Get.RTPM.Info($"ChangeRecipeByMmiSync : {normalizedJobName}");
                ChangeRecipeByMmiSyncSafe(normalizedJobName);
            }
            else
            {
                var mmiSyncDelayTimer = new System.Timers.Timer();
                mmiSyncDelayTimer.AutoReset = false;
                mmiSyncDelayTimer.Interval = PREF.Get().MmiSyncDelayTime_sec * 1000;
                mmiSyncDelayTimer.Elapsed += (s, e) =>
                {
                    try
                    {
                        Debugs.Get.RTPM.Info($"PREF.Get().MmiSyncDelayTime_sec = {PREF.Get().MmiSyncDelayTime_sec}");
                        Debugs.Get.RTPM.Info($"ChangeRecipeByMmiSync : {normalizedJobName}");

                        if (IsDisposed || !IsHandleCreated)
                        {
                            Debugs.Get.RTPM.Info("MMI Sync delayed request ignored because control is disposed.");
                            return;
                        }

                        if (InvokeRequired)
                        {
                            BeginInvoke(new Action<string>(ChangeRecipeByMmiSyncSafe), normalizedJobName);
                        }
                        else
                        {
                            ChangeRecipeByMmiSyncSafe(normalizedJobName);
                        }
                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.RTPM.Error(ex);
                    }
                    finally
                    {
                        mmiSyncDelayTimer.Dispose();
                    }
                };
                mmiSyncDelayTimer.Start();
            }
        }

        private string NormalizeMmiSyncJobName(string jobName)
        {
            return (jobName ?? string.Empty).Trim();
        }

        private void ChangeRecipeByMmiSyncSafe(string jobName)
        {
            if (_isMmiSyncRecipeChanging)
            {
                Debugs.Get.RTPM.Info(
                    "MMI Sync recipe change is already in progress. Ignore duplicated request."
                    + $" Requested=[{jobName}]");
                return;
            }

            _isMmiSyncRecipeChanging = true;

            try
            {
                ChangeRecipeByMmiSync(jobName);
            }
            catch (Exception ex)
            {
                Debugs.Get.RTPM.Error(ex);
            }
            finally
            {
                _isMmiSyncRecipeChanging = false;
            }
        }

        private void ChangeRecipeByMmiSync(string jobName)
        {
            // 2026-04-16 ssy : MMI에서 빈 JobName이 들어오는 경우 경고 후 현재 레시피 유지
            if (string.IsNullOrWhiteSpace(jobName))
            {
                string title = NSocketUtils.TSM_RTPMS_NAME
                    + (_main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS ? "[Front]"
                    : _main.GetProgramType() == Program.DUAL_REAR_PROGRAMS ? "[Rear]" : "");

                NMessageBox.Show("Received empty job name from MMI.", title, NMessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2026-04-16 ssy : 앞뒤 공백 제거 후 비교/검색하도록 보정
            jobName = jobName.Trim();

            // Read a sync file.
            if (_main.Cfg.SelCompany == (int)CompanyType.Samsung_Module)
            {
                // 2026-04-16 ssy : JobSync 매핑 실패 시 파일 검색을 계속하지 않고 현재 레시피 유지
                if (!SearchJobNameInListFile(ref jobName))
                {
                    MessageBox.Show(
                        "The recipe is not existed in JobSync list.\r\nThe current recipe is preserved.",
                        "Notification",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            string dir = MainForm.GetSetupDirectory();

            // 2026-04-16 ssy : Setup 경로가 비었거나 존재하지 않으면 팝업 대신 로그만 남기고 현재 레시피 유지
            if (string.IsNullOrWhiteSpace(dir) || !Directory.Exists(dir))
            {
                Debugs.Get.RTPM.Info("Recipe setup directory does not exist. Current recipe is preserved."
                    + " Path=[" + dir + "]");
                return;
            }

            // 2026-04-16 ssy : JobName에 확장자가 이미 포함된 경우 중복 확장자 추가 방지
            string filename = Path.HasExtension(jobName)
                ? jobName
                : jobName + MainForm.RECIPE_EXTENSION;

            string[] files = null;

            try
            {
                files = NFile.GetFiles(dir, filename, true);
            }
            catch (Exception ex)
            {
                // 2026-04-16 ssy : 파일 검색 중 예외 발생 시 에러 팝업 대신 로그만 남기고 현재 레시피 유지
                Debugs.Get.RTPM.Error(ex);
                Debugs.Get.RTPM.Info("Failed to search recipe file. Current recipe is preserved."
                    + " Path=[" + dir + "]"
                    + " File=[" + filename + "]");
                return;
            }

            if (files != null && files.Length > 0)
            {
                // 불러올 파일이 두개 이상이면 사용자에게 선택하라고 창을 보여준다.
                if (files.Length >= 2)
                {
                    string msg = Langs.MESSAGE_THIS_FILE_IS_NOT_ONE_PLEASE_SET_IT_MANUALLY;
                    foreach (string name in files)
                    {
                        msg += "\n" + name;
                    }

                    string title = NSocketUtils.TSM_RTPMS_NAME
                        + (_main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS ? "[Front]"
                        : _main.GetProgramType() == Program.DUAL_REAR_PROGRAMS ? "[Rear]" : "");

                    NMessageBox.Show(msg, title, NMessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowRecipeOpenDialog(filename);
                }
                else
                {
                    LoadRecipe(files[0]);
                }
            }
            else
            {
                // 2026-04-16 ssy : RTPM Setup 폴더에 레시피 파일이 없어도 에러 팝업을 띄우지 않고 현재 레시피 유지
                Debugs.Get.RTPM.Info("Recipe file not found in RTPM setup directory. Current recipe is preserved."
                    + " Path=[" + dir + "]"
                    + " File=[" + filename + "]");
                return;
            }
        }

        public void SetCalibrationDataAndEnabled(bool IsClone, bool isSettingsChanged)
        {
            var recipe = _main.Recipe;
            UpdatePcbDrawSpeedFromRecipeSetting();

            if (IsCalibrationing)
            {
                if (isSettingsChanged)
                {
                    StopTsmRealProfile();
                }
                else
                {
                    return;
                }
            }

            if (_main.TcSerialPort != null)
            {
                _main.TcSerialPort.TimerStop();
            }

            UpdateAxisX();

            if (isSettingsChanged)
            {
                _distances_rtpmSensors.Clear();
                _temperatures_rtpmSensors.Clear();
            }
            _isSensorValueChanged = true;

            SetHeaderValueAndRecipeViewCheck();

        gototo:

            if (IsClone)
            {
                InitializeRanges();
            }

            _profileDistances.Clear();
            _TcPositionIndexInCalibrationDistance.Clear();
            _UseChannelIndexs.Clear();
            _dgvInOutTemp.Rows.Clear();

            for (int channel = 0; channel < Pv.CHANNEL_COUNT; channel++)
            {
                uiSeriesProfileCHs[channel].Points.Clear();

                if (IsClone)
                {
                    uiSeriesProfileTCs[channel].Points.Clear();

                    if (_ProfileTcData[channel] != null)
                    {
                        _ProfileTcData[channel].Clear();
                    }
                }

                var temperatures = recipe.GetProfileChData(channel);

                bool use = temperatures != null && temperatures.Count > 0;
                if (use)
                {
                    _dgvInOutTemp.Rows.Add();
                    _dgvInOutTemp.Rows[channel].Resizable = DataGridViewTriState.False;
                    _dgvInOutTemp.Rows[channel].Cells[0].Value = (channel + 1);
                    _dgvInOutTemp.Rows[channel].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    _dgvInOutTemp.Rows[channel].Cells[0].Style.ForeColor = Color.Blue;
                    _dgvInOutTemp.Rows[channel].Cells[1].Value = Math.Round((double)temperatures[0], 2) + "ºC";
                    _dgvInOutTemp.Rows[channel].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    _dgvInOutTemp.Rows[channel].Cells[1].Style.ForeColor = Color.Blue;
                    _dgvInOutTemp.Rows[channel].Cells[2].Value = Math.Round((double)temperatures[temperatures.Count - 1], 2) + "ºC";
                    _dgvInOutTemp.Rows[channel].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    _dgvInOutTemp.Rows[channel].Cells[2].Style.ForeColor = Color.Blue;
                }
                else
                {
                    _dgvInOutTemp.Rows.Add();
                    _dgvInOutTemp.Rows[channel].Resizable = DataGridViewTriState.False;
                    _dgvInOutTemp.Rows[channel].Cells[0].Value = (channel + 1);
                    _dgvInOutTemp.Rows[channel].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    _dgvInOutTemp.Rows[channel].Cells[0].Style.ForeColor = Color.Black;
                    _dgvInOutTemp.Rows[channel].Cells[1].Value = "NA";
                    _dgvInOutTemp.Rows[channel].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    _dgvInOutTemp.Rows[channel].Cells[1].Style.ForeColor = Color.Black;
                    _dgvInOutTemp.Rows[channel].Cells[2].Value = "NA";
                    _dgvInOutTemp.Rows[channel].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    _dgvInOutTemp.Rows[channel].Cells[2].Style.ForeColor = Color.Black;
                }

                if (use)
                {
                    if (IsClone)
                    {
                        _ProfileTcData[channel] = temperatures.ConvertAll(x => x);
                    }

                    _UseChannelIndexs.Add(channel);

                    if (_profileDistances.Count == 0)
                    {
                        int index = 0;
                        int start = -1;
                        int oldstart = 0;
                        var nextdistance = _main.Cfg.GetDistanceTCFromFirstTC(index + 1);
                        var time = (decimal)recipe.SetCalibrationStartTime;
                        bool end = false;

                        // 캘리브레이션 데이터의 X축 좌표값 만들기
                        for (int j = 0; j < temperatures.Count; j++)
                        {
                            var dist = TimeToDist(time);
                            _profileDistances.Add(decimal.Round(dist, 2));

                            // 캘리브레이션 데이터의 X축 좌표값에서의 TC 위치 얻기.
                            if (!end)
                            {
                                if (start == -1)
                                {
                                    if (dist >= 0)
                                    {
                                        start = j;
                                    }
                                }

                                if (dist > nextdistance)
                                {
                                    index++;
                                    if (_main.UiSettingPage.SensorNumber == index)
                                    {
                                        _TcPositionIndexInCalibrationDistance.Add(new int[] { oldstart, temperatures.Count - 1 });

                                        end = true;
                                    }
                                    else
                                    {
                                        // 230428_1545 Revised. KMH
                                        nextdistance = _main.Cfg.GetDistanceTCFromFirstTC(index + 1);
                                        _TcPositionIndexInCalibrationDistance.Add(new int[] { oldstart, j - 1 });

                                        oldstart = start;
                                        start = j;
                                    }
                                }
                            }
                            time += (decimal)recipe.SetSamplingTime;
                        }

                        // 모자란 TC위치 값 채워넣기
                        if (!end && start < temperatures.Count)
                        {
                            _TcPositionIndexInCalibrationDistance.Add(new int[] { oldstart, temperatures.Count - 1 });

                            int indexcount = _TcPositionIndexInCalibrationDistance.Count;
                            if (_main.UiSettingPage.SensorNumber > indexcount && indexcount >= 2)
                            {
                                _TcPositionIndexInCalibrationDistance.Add(new int[] { ((int[])_TcPositionIndexInCalibrationDistance[indexcount - 2])[1] + 1, temperatures.Count - 1 });
                            }
                        }
                    }

                    // 그래프 적용.
                    try
                    {
                        uiSeriesProfileCHs[channel].Points.DataBindXY(_profileDistances, temperatures);
                        if (IsClone)
                        {
                            uiSeriesProfileTCs[channel].Points.DataBindXY(_profileDistances, temperatures);
                            Pv.Get.TcTempValues[channel] = temperatures;
                        }
                    }
                    catch (System.InvalidOperationException)
                    {
                        CheckCalibrationDataLength(recipe.GetProfileChDataAll());
                        goto gototo;
                    }
                    catch (System.ArgumentOutOfRangeException)
                    {
                        CheckCalibrationDataLength(recipe.GetProfileChDataAll());
                        goto gototo;
                    }

                    // 결과 분석
                    FindSections(temperatures, _profileDistances, channel);

                    // 표의 레시피 정보 업데이트.
                    ChangeRcpParams(Mode.CH, _FoundTemp, _FoundTime, _main.Recipe);

                    for (int section = 0; section < Pv.SECTION_COUNT; section++)
                    {
                        var chLl = _chTcLowerLimitDistances[channel, section] = _foundSectionRanges[section, 0];
                        var chUl = _chTcUpperLimitDistances[channel, section] = _foundSectionRanges[section, 1];
                        var chPeak = uiSeriesProfileCHs[channel].Points.FindMaxByValue().YValues[0];

                        ComputeProfileResults($"CH {channel + 1}", channel, section, chLl, chUl, chPeak);

                        if (IsChEnabled(channel) && chLl > -1 && chUl > -1)
                        {
                            Ranges[section, 0] = chLl < Ranges[section, 0] ? chLl : Ranges[section, 0];
                            Ranges[section, 1] = chUl > Ranges[section, 1] ? chUl : Ranges[section, 1];
                        }

                        if (IsClone)
                        {
                            var tcLl = _chTcLowerLimitDistances[Pv.CHANNEL_COUNT + channel, section] = _foundSectionRanges[section, 0];
                            var tcUl = _chTcUpperLimitDistances[Pv.CHANNEL_COUNT + channel, section] = _foundSectionRanges[section, 1];
                            var tcPeak = uiSeriesProfileTCs[channel].Points.FindMaxByValue().YValues[0];

                            ComputeProfileResults($"TC {channel + 1}", channel, section, tcLl, tcUl, tcPeak);

                            if (IsTcEnabled(channel) && tcLl > -1 && tcUl > -1)
                            {
                                Ranges[section, 0] = tcLl < Ranges[section, 0] ? tcLl : Ranges[section, 0];
                                Ranges[section, 1] = tcUl > Ranges[section, 1] ? tcUl : Ranges[section, 1];
                            }
                        }
                    }
                    GridCHTCViewVisible(channel, true, recipe.SetViewTCChannel[channel], recipe.SetViewCHChannel[channel]);
                }
                else
                {
                    GridCHTCViewVisible(channel, false, false, false);
                }
            }

            if (isSettingsChanged)
            {
                uiGridSensorTemperatureDifferences.Rows.Clear();

                var temperatures = recipe.GetRefRtpmSensorTemps();
                if (temperatures != null)
                {
                    SetGraphOptionName(5, Langs.RUN_PROFILE_GENERAL_RTPM_SENSOR + " [" + _main.UiSettingPage.SensorNumber + "]");
                    SetGraphOptionName(7, Langs.RUN_PROFILE_GENERAL_STANDARD_SENSOR + " [" + temperatures.Count + "]");

                    if (temperatures.Count == _main.UiSettingPage.SensorNumber)
                    {
                        uiGridSensorTemperatureDifferences.Rows.Clear();
                        for (int i = 0; i < temperatures.Count; i++)
                        {
                            uiGridSensorTemperatureDifferences.Rows.Add();
                            uiGridSensorTemperatureDifferences.Rows[i].Resizable = DataGridViewTriState.False;
                            uiGridSensorTemperatureDifferences.Rows[i].Cells[0].Value = i + 1 + "";
                            uiGridSensorTemperatureDifferences.Rows[i].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                            uiGridSensorTemperatureDifferences.Rows[i].Cells[1].Value = temperatures[i] + "º";
                            uiGridSensorTemperatureDifferences.Rows[i].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                            uiGridSensorTemperatureDifferences.Rows[i].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                            uiGridSensorTemperatureDifferences.Rows[i].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;

                            _distances_rtpmSensors.Add(_main.Cfg.GetDistanceTCFromFirstTC(i));
                            _temperatures_rtpmSensors.Add(temperatures[i]);

                            SetDifference_UiGridSensorTemperatureDifferences(i, (double)temperatures[i]);
                        }
                    }
                }
            }



            //RUN_PROFILE_ROUND_1_DIGIT
            uiRound1DigitEnabled.Text = Langs.DisplayTo2ndDecimalPlaces;

            var refRtpmSensorTemperatures = recipe.GetRefRtpmSensorTemps();

            SetGraphOptionVisible(7, refRtpmSensorTemperatures != null && refRtpmSensorTemperatures.Count > 0);
            SetGraphOptionVisible(8, refRtpmSensorTemperatures != null && refRtpmSensorTemperatures.Count > 0);

            uiSeriesRefRtpmSensorTemperatures.Points.Clear();
            for (int i = 0; i < refRtpmSensorTemperatures?.Count; i++)
            {
                uiSeriesRefRtpmSensorTemperatures.Points.AddXY(_main.Cfg.GetDistanceTCFromFirstTC(i), refRtpmSensorTemperatures[i]);
            }

            uiCalibrationEnabled.Checked = false;
            uiCalibrationEnabled.Enabled = false;
            uiCalibrationEnabled.Text = Langs.RUN_PROFILE_CALIBRATION;
            if (refRtpmSensorTemperatures?.Count == _main.UiSettingPage.SensorNumber)
            {
                uiCalibrationEnabled.Enabled = true;
            }

            uiLblRecipeSensorCount.Text = refRtpmSensorTemperatures == null ? "0" : refRtpmSensorTemperatures.Count + "";

            _main.SetEnableEditMenu(_profileDistances.Count > 0);

            if (_main.TcSerialPort != null && !_main.UiSettingPage.ExtraSensorPlcEnabeld)
            {
                _main.TcSerialPort.TimerStart();
            }

            if (_main.ExtraSensorPlcLinker != null && _main.UiSettingPage.ExtraSensorPlcEnabeld)
            {
                _main.ExtraSensorPlcLinker.TimerStart();
            }
        }

        public void SetHeaderValueAndRecipeViewCheck()
        {
            labelPWILimit.Text = PWI_LIMIT + " " + _main.UiRecipePage.PwiLimitWithPercent + "%";
            string[,] titles = _analyzer.GetSectionItemTitle();// _main.UiRecipePage.GetRecipeTitles();

            for (int i = 0; i < titles.GetLength(0); i++)
            {
                string t = titles[i, 1];
                if (t == null)
                {
                    t = titles[i, 0];
                }
                uiChkSectionSpecEnableds[i].Text = t + "(" + RTPMsCustomPattern.RECIPENAME_SHORT_CUTS[i] + ")";

                int[] index = GetSectionColumnIndexRange(i);
                DataGridViewHeaderCell header = null;
                for (int ii = index[0]; ii <= index[1]; ii++)
                {
                    header = uiGridProfileResults.Columns[ii].HeaderCell;
                    header.Style.BackColor = colors2[i];
                    header.Style.ForeColor = Color.FromArgb(220, 220, 220);// Color( Color.Gray;
                    //header.Style.BackColor = Color.Green;
                    if (ii == index[0])
                    {
                        header.Value = t;
                        header.ToolTipText = t;
                    }
                }
            }

            InitializeColumnNames_GridProfileResults();

            SetVisibleColumnsView();
        }

        public void SaveOptions()
        {
            var recipe = _main.Recipe;
            recipe.MaxViewY = uiRangeY.GetIntValue();
            recipe.MaxViewX = (int)uiSeriesAxisX1.Maximum;

            for (int i = 0; i < recipe.SetGraphViews.Length; i++)
            {
                GetCheckViewOptions(i, ref recipe.SetGraphViews[i], ref recipe.SetGraphColors[i]);
            }

            SetSensorOptionGridDataInRecipe(recipe);

            for (int i = 0; i < uiChkSectionSpecEnableds.Length; i++)
            {
                recipe.SetViewRunProfileRecipe[i] = uiChkSectionSpecEnableds[i].Checked;
            }
            recipe.SetSensorCurrentTemps = _temperatures_rtpmSensors;
        }

        public void UpdateAxisX()
        {

            if (!uiRangeX.HasError)
            {
                uiSeriesAxisX1.CustomLabels.Clear();

                decimal vv = uiRangeX.GetIntValue();
                decimal min = !IsDistanceUnit ? ConvertDistanceToTime(DISTANCE_MIN) : DISTANCE_MIN;
                vv = vv < min ? min : vv;

                uiSeriesAxisX1.Maximum = (double)(IsDistanceUnit ? vv : TimeToDist(vv));
                uiSeriesAxisX2.Maximum = uiSeriesAxisX1.Maximum;

                SetAxsiXMinimun();

                uiSeriesAxisX1.Title = uiAxisUnitSelected.SelectedItem.ToString();
                decimal totallength = (decimal)uiSeriesAxisX1.Maximum;
                decimal xLabelMaxValue = IsDistanceUnit ? totallength : ConvertDistanceToTime(totallength);

                decimal inv = IsDistanceUnit ? 100 : 10;
                for (int i = 10; i < 30; i++)
                {
                    int v = (int)(((int)xLabelMaxValue / i) / 10f) * 10;
                    if (IsDistanceUnit)
                    {
                        if (v % 50 == 0)
                        {
                            inv = v;
                            break;
                        }
                    }
                    else
                    {
                        if (v % 10 == 0)
                        {
                            inv = v;
                            break;
                        }
                    }
                }

                inv = inv < 20 ? 20 : inv;
                var value = 0m;
                for (int i = 0; i <= xLabelMaxValue - inv; i += (int)inv)
                {
                    uiSeriesAxisX1.CustomLabels.Add(GetNewCustomLabel(value, GridTickTypes.TickMark, inv, !IsDistanceUnit));
                    value += inv;
                }
                value = xLabelMaxValue;
                uiSeriesAxisX1.CustomLabels.Add(GetNewCustomLabel(value, GridTickTypes.TickMark, inv, !IsDistanceUnit));
            }
        }

        public void AddZoneSVTemps(int index, int temp)
        {
            int zoneSize = _main.UiSettingPage.GetZoneSize();
            if (index < 0 || index >= zoneSize)
            {
                return;
            }

            while (_reflowZoneSvs.Count <= index)
            {
                _reflowZoneSvs.Add(0);
                isZoneChanged = true;
            }

            if (_reflowZoneSvs[index] != temp)
            {
                _reflowZoneSvs[index] = temp;
                isZoneChanged = true;
            }

            if (isZoneChanged && index == zoneSize - 1)
            {
                ReDrawZoneSerise();
                isZoneChanged = false;
            }
        }

        public void AddZoneDataPoints(int index, int width, int temp)
        {
            int zoneSize = _main.UiSettingPage.GetZoneSize();
            if (index < 0 || index >= zoneSize)
            {
                return;
            }

            while (ZoneLengths.Count <= index)
            {
                ZoneLengths.Add(0);
                isZoneChanged = true;
            }

            while (_reflowZonePvs.Count <= index)
            {
                _reflowZonePvs.Add(0);
                isZoneChanged = true;
            }

            if ((int)_reflowZonePvs[index] != temp || (int)ZoneLengths[index] != width)
            {
                ZoneLengths[index] = width;
                _reflowZonePvs[index] = temp;
                isZoneChanged = true;
            }

            if (index == zoneSize - 1)
            {
                if (FirstTCAndFirstZoneDistance != _main.UiSettingPage.ZonePosition)
                {
                    FirstTCAndFirstZoneDistance = _main.UiSettingPage.ZonePosition;
                    isZoneChanged = true;
                }
            }

            if (isZoneChanged)
            {
                ReDrawZoneSerise();
                isZoneChanged = false;
            }
        }

        public void ReDrawZoneSerise()
        {
            uiSeriesZone.Points.Clear();
            uiSeriesAxisX2.CustomLabels.Clear();
            uiSeriesAxisX1.StripLines.Clear();

            bool zoneVisible = IsChartOptionChecked(2);
            bool zoneGridVisible = IsChartOptionChecked(4);

            // 기본값이 "가로만"인 경우에는 레시피 범위 선택 때문에 AxisX2를 유지하지 않는다.
            bool keepSelectionRange = !_recipeRangeSelectionHorizontalOnly &&
                                      (HasSelectedRecipeRangeCell() || uiSeriesAxisX2.StripLines.Count > 0);

            uiSeriesAxisX2.Enabled = (zoneGridVisible || keepSelectionRange) ? AxisEnabled.True : AxisEnabled.False;
            uiSeriesAxisX2.LabelStyle.Enabled = zoneGridVisible;
            uiSeriesAxisX2.MajorTickMark.Enabled = zoneGridVisible;

            if (zoneVisible || zoneGridVisible)
            {
                int start = FirstTCAndFirstZoneDistance;
                int to = 0;
                int from = 0;
                int w = 0;
                int temp = 0;
                int svtemp = 0;
                if (IsChartOptionChecked(2))
                {
                    uiSeriesZone.BorderColor = Color.FromArgb(ZONE_ALPHA, !isWhiteBackgroundChart ? Color.White : Color.Black);
                }

                int zoneCount = Math.Min(
                    _main.UiSettingPage.GetZoneSize(),
                    Math.Min(ZoneLengths.Count, _reflowZonePvs.Count));

                for (int i = 0; i < zoneCount; i++)
                {

                    w = (int)ZoneLengths[i];
                    temp = (int)_reflowZonePvs[i];
                    svtemp = i < _reflowZoneSvs.Count ? (int)_reflowZoneSvs[i] : 0;
                    if (i > 0)
                    {
                        start += w / 2;
                    }

                    from = start - w / 2;
                    if (IsChartOptionChecked(2))
                    {
                        DataPoint point = new DataPoint(from, 0);
                        uiSeriesZone.Points.Add(point);
                        uiSeriesZone.Points.AddXY(from, temp);


                        point = new DataPoint(start, temp);
                        if (IsChartOptionChecked(3))
                        {
                            point.IsValueShownAsLabel = true;
                            string label = temp == 0 ? " " : (!IsChartOptionChecked(4) ? (_main.UiSettingPage.GetZoneName(i) + "\n" + temp) : temp + "");
                            if (svtemp != 0)
                            {
                                label += "\nSV:" + svtemp + "";
                            }
                            point.Label = label;
                            point.MarkerStyle = MarkerStyle.Diamond;
                            point.LabelForeColor = GetGraphOptionColor(3);
                            point.MarkerColor = GetGraphOptionColor(3);
                            point.CustomProperties = "LabelStyle=Bottom";
                        }
                        point.Color = Color.FromArgb(ZONE_ALPHA, GetGraphOptionColor(2));
                        uiSeriesZone.Points.Add(point);
                    }


                    to = start + w / 2;
                    if (IsChartOptionChecked(2))
                    {
                        DataPoint point1 = new DataPoint(to, temp);
                        point1.Color = Color.FromArgb(ZONE_ALPHA, GetGraphOptionColor(2));
                        uiSeriesZone.Points.Add(point1);
                        uiSeriesZone.Points.AddXY(to, 0);
                    }
                    if (IsChartOptionChecked(4))
                    {
                        StripLine stripLine = new StripLine();
                        stripLine.BackColor = Color.Transparent;// FromArgb(ZONE_ALPHA, viewColorZoneGrid.Color);
                        stripLine.BorderColor = GetGraphOptionColor(4);// Color.Black;
                        stripLine.BorderDashStyle = ChartDashStyle.Dot;
                        stripLine.IntervalOffset = from;
                        stripLine.StripWidth = to - from;

                        uiSeriesAxisX1.StripLines.Add(stripLine);


                        uiSeriesAxisX2.CustomLabels.Add(GetNewCustomLabel("", from, GridTickTypes.Gridline, from, false));
                        uiSeriesAxisX2.CustomLabels.Add(GetNewCustomLabel(_main.UiSettingPage.GetZoneName(i), (to + from) / 2, GridTickTypes.TickMark, to - from, false));
                        uiSeriesAxisX2.CustomLabels.Add(GetNewCustomLabel("", to, GridTickTypes.Gridline, to, false));

                    }

                    start += w / 2;
                }
            }

            if (keepSelectionRange)
            {
                OnDgvProfileResults_CellSelected();
            }
        }

        public void CalculateAndApplyProfileAccordingToRtpmSensorChange(int index_RtpmSensor, double currentTemperature_CurrentRtpmSensor)
        {
            var sensorNo = _main.UiSettingPage.SensorNumber;
            var startDistance = SettingPage.SensorPosition;
            var previousDistance_RtpmSensor = _main.Cfg.GetDistanceTCFromFirstTC(index_RtpmSensor - 1);
            var currentDistance_RtpmSensor = _main.Cfg.GetDistanceTCFromFirstTC(index_RtpmSensor);
            var nextDistance_RtpmSensor = _main.Cfg.GetDistanceTCFromFirstTC(index_RtpmSensor + 1);

            if (uiSeriesTcSensorTemperatures == null)
                return;

            if (index_RtpmSensor >= sensorNo)
                return;

            if (PREF.Get().UseSimulation)
            {
                if (uiDlgTcSensorEditor != null && uiDlgTcSensorEditor.Visible)
                {
                    if (index_RtpmSensor < 16)
                    {
                        currentTemperature_CurrentRtpmSensor = (double)uiDlgTcSensorEditor.GetValue(index_RtpmSensor);
                    }
                }
                else
                {
                    if (index_RtpmSensor < 16)
                    {
                        uiDlgTcSensorEditor.SetValue(index_RtpmSensor, (decimal)currentTemperature_CurrentRtpmSensor);
                    }
                }
            }


            if (_temperatures_rtpmSensors.Count < sensorNo || (double)_temperatures_rtpmSensors[index_RtpmSensor] != currentTemperature_CurrentRtpmSensor)
            {
                if (_temperatures_rtpmSensors.Count < sensorNo)
                {
                    _distances_rtpmSensors.Add(currentDistance_RtpmSensor);
                    _temperatures_rtpmSensors.Add(currentTemperature_CurrentRtpmSensor);

                    SetDifference_UiGridSensorTemperatureDifferences(index_RtpmSensor, currentTemperature_CurrentRtpmSensor);

                    _isSensorValueChanged = true;
                }
                else
                {
                    var previousTemperature_CurrentRtpmSensor = (double)_temperatures_rtpmSensors[index_RtpmSensor];
                    var temperatureDifference = currentTemperature_CurrentRtpmSensor - previousTemperature_CurrentRtpmSensor;

                    var currentTemperature_PreviousRtpmSensor = (double)_temperatures_rtpmSensors[0];
                    var temperature_NextRtpmSensor = (double)_temperatures_rtpmSensors[_temperatures_rtpmSensors.Count - 1];

                    if (0 <= index_RtpmSensor - 1 && index_RtpmSensor - 1 < _temperatures_rtpmSensors.Count)
                    {
                        currentTemperature_PreviousRtpmSensor = (double)_temperatures_rtpmSensors[index_RtpmSensor - 1];
                    }
                    if (index_RtpmSensor + 1 < _temperatures_rtpmSensors.Count)
                    {
                        temperature_NextRtpmSensor = (double)_temperatures_rtpmSensors[index_RtpmSensor + 1];
                    }


                    _distances_rtpmSensors[index_RtpmSensor] = currentDistance_RtpmSensor;
                    _temperatures_rtpmSensors[index_RtpmSensor] = currentTemperature_CurrentRtpmSensor;

                    SetDifference_UiGridSensorTemperatureDifferences(index_RtpmSensor, currentTemperature_CurrentRtpmSensor);

                    _isSensorValueChanged = true;

                    // Do NOT TSM Real profile be progressing?
                    if (!IsCalibrationing)
                    {
                        previousDistance_RtpmSensor = index_RtpmSensor == 0 ? 0 : (previousDistance_RtpmSensor + startDistance);
                        currentDistance_RtpmSensor = currentDistance_RtpmSensor + startDistance;
                        nextDistance_RtpmSensor = (index_RtpmSensor == sensorNo - 1 ? SettingPage.ConveyorLength : nextDistance_RtpmSensor) + startDistance;

                        for (int i = 0; i < _UseChannelIndexs.Count; i++)
                        {
                            var channel = (int)_UseChannelIndexs[i];

                            if (_ProfileTcData[channel]?.Count > 0)
                            {
                                if (index_RtpmSensor < _TcPositionIndexInCalibrationDistance.Count)
                                {
                                    var samplingTime = (decimal)_main.Recipe.SetSamplingTime;

                                    var idxTcRange = _TcPositionIndexInCalibrationDistance[index_RtpmSensor];
                                    var st = idxTcRange[0];
                                    var ed = idxTcRange[1];

                                    // calculating profile according to change of rtpm sensor.

                                    for (int j = st; j <= ed && j < _ProfileTcData[channel]?.Count; j++)
                                    {
                                        var distance_MeasuredProfile = TimeToDist(samplingTime * j);
                                        var temperatureOffset = 0m;

                                        if (previousDistance_RtpmSensor <= distance_MeasuredProfile && distance_MeasuredProfile < currentDistance_RtpmSensor)
                                        {
                                            var dist1 = currentDistance_RtpmSensor - previousDistance_RtpmSensor;
                                            var dist2 = distance_MeasuredProfile - previousDistance_RtpmSensor;

                                            var difference_currentTemperature = currentTemperature_CurrentRtpmSensor - currentTemperature_PreviousRtpmSensor;
                                            var difference_previousTemperature = previousTemperature_CurrentRtpmSensor - currentTemperature_PreviousRtpmSensor;

                                            var calculated_currentTemperature = ((decimal)difference_currentTemperature / dist1) * dist2;
                                            var calculated_previousTemperature = ((decimal)difference_previousTemperature / dist1) * dist2;

                                            temperatureOffset = calculated_currentTemperature - calculated_previousTemperature;
                                        }
                                        else if (distance_MeasuredProfile == currentDistance_RtpmSensor)
                                        {
                                            temperatureOffset = (decimal)temperatureDifference;
                                        }
                                        else if (currentDistance_RtpmSensor < distance_MeasuredProfile && distance_MeasuredProfile <= nextDistance_RtpmSensor)
                                        {
                                            var dist1 = nextDistance_RtpmSensor - currentDistance_RtpmSensor;
                                            var dist2 = nextDistance_RtpmSensor - distance_MeasuredProfile;

                                            var difference_currentTemperature = currentTemperature_CurrentRtpmSensor - temperature_NextRtpmSensor;
                                            var difference_previousTemperature = previousTemperature_CurrentRtpmSensor - temperature_NextRtpmSensor;

                                            var calculated_currentTemperature = ((decimal)difference_currentTemperature / dist1) * dist2;
                                            var calculated_previousTemperature = ((decimal)difference_previousTemperature / dist1) * dist2;

                                            temperatureOffset = calculated_currentTemperature - calculated_previousTemperature;
                                        }

                                        if (double.IsInfinity((double)temperatureOffset) || double.IsNaN((double)temperatureOffset))
                                        {
                                            temperatureOffset = 0;
                                        }

                                        _ProfileTcData[channel][j] += (double)temperatureOffset;
                                    }
                                }
                            }
                        }
                    }
                }
            }

            if (_isSensorValueChanged && index_RtpmSensor == sensorNo - 1)
            {
                UpdateProfileChartSeries2(false);
            }


        }

        public void SetSpecError(bool specout)
        {
            if (IsCalibrationing)
            {
                SetSpecError(READY);
            }
            else
            {
                if (_main.UiSettingPage.ExtraSensorPlcEnabeld)
                {
                    if (!specout)
                    {
                        SetSpecError(!IsViewCheckAny ? READY : SPEC_IN);
                    }
                    else
                    {
                        SetSpecError(SPEC_OUT);
                    }
                }
                else
                {
                    //if( _main.ReflowReady )
                    //{
                    if (!specout)
                    {
                        SetSpecError(!IsViewCheckAny ? READY : SPEC_IN);
                    }
                    else
                    {
                        SetSpecError(SPEC_OUT);
                    }
                    //}
                    //else
                    //{
                    //    SetSpecError( READY );
                    //}
                }
            }
        }

        public void SaveCaptureImage()
        {
            if (_main.UiSettingPage.IsSpecOutCaptureEnabled())
            {
                string dir = Path.GetDirectoryName(Application.ExecutablePath) + "\\SpecError\\";
                string dir1 = DateTime.Now.ToString("yyyyMMdd");
                string date = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string filename = dir + dir1 + "\\" + date + "_SpecError.jpg";

                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                if (!Directory.Exists(dir + dir1))
                {
                    Directory.CreateDirectory(dir + dir1);
                }

                try
                {
                    Image image = GetSpecCaptureImage();
                    if (image != null)
                    {
                        image.Save(filename, System.Drawing.Imaging.ImageFormat.Jpeg);
                        isReadyCapture = false;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
        }

        public void UpdateProfileChartSeries2(bool isCHChanged)
        {
            uiSeriesTcSensorTemperatures.Points.DataBindXY(_distances_rtpmSensors, _temperatures_rtpmSensors);

            if (!IsCalibrationing)
            {
                for (int channel = 0; channel < Pv.CHANNEL_COUNT; channel++)
                {
                    var temperatures = _ProfileTcData[channel];
                    if (temperatures != null && temperatures.Count > 0)
                    {
                        try
                        {
                            _dgvInOutTemp.Rows[channel].Cells[1].Value = Math.Round((double)temperatures[0], 2) + "ºC";
                            _dgvInOutTemp.Rows[channel].Cells[2].Value = Math.Round((double)temperatures[temperatures.Count - 1], 2) + "ºC";
                        }
                        catch
                        {
                        }

                        uiSeriesProfileTCs[channel].Points.DataBindXY(_profileDistances, temperatures);
                        Pv.Get.TcTempValues[channel] = temperatures;

                        FindSections(temperatures, _profileDistances, channel);
                        ChangeRcpParams(Mode.TC, _FoundTemp, _FoundTime, _main.Recipe);

                        bool uisys = _main.Cfg.ProfileType == ProfileType.UISYS || _main.Cfg.ProfileType == ProfileType.UI301A6V;
                        if (isCHChanged && uisys)
                        {
                            var chTemperatures = uiSeriesProfileCHs[channel].Points.Select(point => point.YValues[0]).ToList();
                            var chDistances = uiSeriesProfileCHs[channel].Points.Select(point => (decimal)point.XValue).ToList();
                            FindSections(chTemperatures, chDistances, channel);
                            ChangeRcpParams(Mode.CH, _FoundTemp, _FoundTime, _main.Recipe);
                            double chPeak = chTemperatures == null || chTemperatures.Count == 0 ? 0d : chTemperatures.Max();
                            for (int section = 0; section < Pv.SECTION_COUNT; section++)
                            {
                                var chLL = _chTcLowerLimitDistances[channel, section] = _foundSectionRanges[section, 0];
                                var chUL = _chTcUpperLimitDistances[channel, section] = _foundSectionRanges[section, 1];
                                ComputeProfileResults($"CH {channel + 1}", channel, section, chLL, chUL, chPeak);
                            }
                            FindSections(temperatures, _profileDistances, channel);
                        }

                        for (int section = 0; section < _foundSectionRanges.GetLength(0); section++)
                        {
                            if (isCHChanged && !uisys)
                            {
                                var chLL = _chTcLowerLimitDistances[channel, section] = _foundSectionRanges[section, 0];
                                var chUL = _chTcUpperLimitDistances[channel, section] = _foundSectionRanges[section, 1];
                                var chPeak = uiSeriesProfileCHs[channel].Points.FindMaxByValue().YValues[0];

                                ComputeProfileResults($"CH {channel + 1}", channel, section, chLL, chUL, chPeak);
                            }

                            var tcLL = _chTcLowerLimitDistances[Pv.CHANNEL_COUNT + channel, section] = _foundSectionRanges[section, 0];
                            var tcUL = _chTcUpperLimitDistances[Pv.CHANNEL_COUNT + channel, section] = _foundSectionRanges[section, 1];
                            var tcPeak = uiSeriesProfileTCs[channel].Points.FindMaxByValue().YValues[0];

                            ComputeProfileResults($"TC {channel + 1}", channel, section, tcLL, tcUL, tcPeak);

                            if (IsTcEnabled(channel) && tcLL > -1 && tcUL > -1)
                            {
                                Ranges[section, 0] = tcLL < Ranges[section, 0] ? tcLL : Ranges[section, 0];
                                Ranges[section, 1] = tcUL > Ranges[section, 1] ? tcUL : Ranges[section, 1];
                            }
                        }
                    }
                }
                SetMainErrorStatus();

                SendFDC1_SEN();

                SendFDC2();

                SetRTPM_SVs();
                SetRTPM_CHs();
                SetRTPM_TCs();
            }
            _isSensorValueChanged = false;
        }

        public void OnSeriesMoved(int channel, List<double> temperatures)
        {
            OnSeriesMoved(channel, temperatures, 0m);
        }

        public void OnSeriesMoved(int channel, List<double> temperatures, decimal distanceOffset)
        {
            if (!IsCalibrationing)
            {
                if (channel >= 0 && channel < Pv.CHANNEL_COUNT && temperatures != null && temperatures.Count > 0)
                {
                    int count = Math.Min(_profileDistances.Count, temperatures.Count);
                    if (count == 0)
                    {
                        return;
                    }

                    var movedDistances = new List<decimal>(count);
                    var movedTemperatures = new List<double>(count);
                    for (int i = 0; i < count; i++)
                    {
                        movedDistances.Add(_profileDistances[i] + distanceOffset);
                        movedTemperatures.Add(temperatures[i]);
                    }

                    uiSeriesProfileCHs?.TryGet(channel)?.Points?.DataBindXY(movedDistances, movedTemperatures);

                    FindSections(movedTemperatures, movedDistances, channel);

                    ChangeRcpParams(Mode.CH, _FoundTemp, _FoundTime, _main.Recipe);



                    for (int section = 0; section < Pv.SECTION_COUNT; section++)
                    {
                        double min = _chTcLowerLimitDistances[channel, section] = _foundSectionRanges[section, 0];
                        double max = _chTcUpperLimitDistances[channel, section] = _foundSectionRanges[section, 1];
                        var chPeak = uiSeriesProfileCHs[channel].Points.FindMaxByValue().YValues[0];

                        ComputeProfileResults($"CH {channel + 1}", channel, section, min, max, chPeak);
                    }
                }
                SetMainErrorStatus();

                SendFDC1_SEN();

                SendFDC2();

                SetRTPM_SVs();
                SetRTPM_CHs();
                SetRTPM_TCs();
            }
            _isSensorValueChanged = false;
        }

        public void ReturnRecipe()
        {
            var recipe = _main.Recipe;
            if (_oldCalibartionDatas != null)
            {
                for (int i = 0; i < _oldCalibartionDatas.Length; i++)
                {
                    recipe.SetCalibrationDatas(i, _oldCalibartionDatas[i]);
                }
            }
            else
            {
                for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
                {
                    recipe.SetCalibrationDatas(i, null);
                }
            }

            Sv.Get.SamplingTime = recipe.SetSamplingTime = oldSamplingTime;
            Sv.Get.CalibrationStartTime = recipe.SetCalibrationStartTime = oldCalibrationStartTime;
            Sv.Set();

            SetSensorStandardTemps(oldSensorStandardTemps);
        }

        public void ChangeLanguage()
        {
            lblProfileCvs.Text = Langs.RUN_PROFILE_CV_SPEED;
            uiRecipeSyncEnabled.Text = Langs.RUN_PROFILE_AUTO_CHANGE;

            InitializeProfileStartButtonText();

            uiCalibrationEnabled.Text = Langs.RUN_PROFILE_CALIBRATION;
            uiRound1DigitEnabled.Text = Langs.DisplayTo2ndDecimalPlaces;

            NA = Langs.RUN_PROFILE_SPEC_OVER_RANGE;

            ChangeDataGridViewOverRange();

            uiGraphPrinted.Text = Langs.RUN_PROFILE_PRINT_GRAPH;
            uiWindowPrinted.Text = Langs.RUN_PROFILE_PRINT_SCREEN;
            uiOptionHideButton.Text = splitContainer4.Panel2Collapsed ? Langs.RUN_PROFILE_SHOW_OPTION : Langs.RUN_PROFILE_HIDE_OPTION;

            uiGeneralOptionPage.Text = Langs.RUN_PROFILE_GENERAL;
            SetHeaderName(dgvGraphOptions, 1, Langs.RUN_PROFILE_GENERAL_NAME);
            SetHeaderName(dgvGraphOptions, 2, Langs.RUN_PROFILE_GENERAL_COLOR);

            SetHeaderName(uiGrdTcChOptions, 1, Langs.RUN_PROFILE_GENERAL_NAME);
            SetHeaderName(uiGrdTcChOptions, 2, Langs.RUN_PROFILE_GENERAL_COLOR);
            SetHeaderName(uiGrdTcChOptions, 4, Langs.RUN_PROFILE_GENERAL_NAME);
            SetHeaderName(uiGrdTcChOptions, 5, Langs.RUN_PROFILE_GENERAL_COLOR);

            uiSensorMonitorPage.Text = Langs.RUN_PROFILE_SENSOR;
            SetHeaderName(uiGridSensorTemperatureDifferences, 1, Langs.RUN_PROFILE_SENSOR_OLD);
            SetHeaderName(uiGridSensorTemperatureDifferences, 2, Langs.RUN_PROFILE_SENSOR_CURRENT);
            SetHeaderName(uiGridSensorTemperatureDifferences, 3, Langs.RUN_PROFILE_SENSOR_DIFF);

            uiFrontReadSensorMonitorPage.Text = Langs.RUN_PROFILE_IN_OUT_TEMP;
            SetHeaderName(_dgvInOutTemp, 1, Langs.RUN_PROFILE_IN_OUT_TEMP_FRONT);
            SetHeaderName(_dgvInOutTemp, 2, Langs.RUN_PROFILE_IN_OUT_TEMP_REAR);

            int row = 0;
            List<double> v = _main.Recipe.GetRefRtpmSensorTemps();
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_FRONT_REAR_SENSOR_VIEW);
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_RECIPE_RANGE_VIEW);
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_ZONE);
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_ZONE_TEMP);
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_ZONE_GRID);
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_RTPM_SENSOR + " [" + _main.UiSettingPage.SensorNumber + "]");
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_RTPM_TEMP);
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_STANDARD_SENSOR + " [" + (v == null ? 0 : v.Count) + "]");
            SetGraphOptionName(row++, Langs.RUN_PROFILE_GENERAL_STANDARD_TEMP);
        }

        public void InitializeProfileStartButtonText()
        {
            if (!IsCalibrationing)
            {
                btnStartProfile.Text = _main.UiSettingPage.IsTsmRealProfile() ? Langs.RUN_PROFILE_PROFILER_START : Langs.RUN_PROFILE_PROFILER_OPEN;
            }
        }

        public void EndActionVerification()
        {
            uiSeriesAxisX1.ScaleView.Zoomable = true;
            uiProfileChart.ChartAreas[0].AxisY.ScaleView.Zoomable = true;
            uiProfileChart.ChartAreas[0].CursorX.Interval = 1;
            uiProfileChart.ChartAreas[0].CursorY.Interval = 1;
        }

        public void SetDataLoggingTimer()
        {
            if (dataLoggingTimer != null)
            {
                dataLoggingTimer.Interval = _main.Cfg.SetDataSaveTime * 1000;
            }
        }

        public void SetConveyorSpeedUnit(int unit)
        {
            uiConveyorSpeedUnitDisplay.Text = CFG.GetCvsUnitString(unit);
            uiConveyorSpeedDisplay.Text = _hasLiveConveyorSpeed
                ? MainForm.NotifyCVSValue(unit, _liveConveyorSpeedCmMin).ToString()
                : (_main.Cfg.SetLanguage == "Korean" ? "연결 중" : "Connecting");
        }

        public void SetSPCDisplay(int recipeIndex, string tcname, string dp_pwi)
        {
            if (recipeIndex >= 0)
            {
                uiMaxPwiDisplay.BackColor = colors2[recipeIndex];
                uiMaxPwiDisplay.Text = "[" + tcname + "] PWI=" + dp_pwi;
            }
            else
            {
                uiMaxPwiDisplay.BackColor = Color.Lime;
                uiMaxPwiDisplay.Text = "Ready";
            }
        }

        public void SetAnnotation(bool isCallNavigator)
        {
            ((RectangleAnnotation)uiProfileChart.Annotations[0]).Visible = isCallNavigator;
            if (isCallNavigator)
            {
                ((RectangleAnnotation)uiProfileChart.Annotations[0]).Width = uiSeriesAxisX1.Maximum;
            }
        }

        /// <summary>
        /// 외부(Front Rear 비교 탭 등)로 이동했던 Chart 컨트롤을
        /// UiProfileDataView의 "원래 위치(splitContainer4.Panel1)"로 다시 붙인다.
        /// </summary>
        /// <param name="c"></param>
        public void SetChart(Chart c)
        {
            this.splitContainer4.Panel1.Controls.Add(c);
        }

        public void SaveTCDatas(int pcbcount)
        {
            SaveTCDatas(pcbcount, true);
        }

        public void SaveTCDatas(int pcbcount, bool isSPC)
        {
            SaveTCDatas(pcbcount, isSPC, null);
        }

        public void SaveTCDatas(int pcbcount, bool isSPC, string fname)
        {

            string data = isSPC ? "" : RecipeItemEnabledList;
            string separator = isSPC ? "\t" : ",";

            int firstTCNumber = -1;
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                if (IsProfileSensorEnabled(i))
                {
                    var row = uiGridProfileResults.Rows[i + Pv.CHANNEL_COUNT + 2];

                    data += row.Cells[0].FormattedValue + separator;
                    for (int j = 0; j < uiChkSectionSpecEnableds.Length; j++)
                    {
                        int[] startend = GetSectionColumnIndexRange(j);
                        for (int t = startend[0]; t <= startend[1]; t++)
                        {
                            data += uiChkSectionSpecEnableds[j].Checked ? row.Cells[t].FormattedValue + separator : separator;
                        }
                    }
                    data += "\r\n";
                    if (firstTCNumber == -1)
                    {
                        firstTCNumber = i;
                    }
                }
            }

            if (firstTCNumber >= 0)
            {
                data += "SAMPLINGTIME" + separator + _main.Recipe.SetSamplingTime + separator + "CVSPEED" + separator + _main.Recipe.SetCVSpeed + "\r\n"; //time sec, speed cm/min
                int tccount = 0;
                for (int j = 0; j < _ProfileTcData.Length; j++)
                {
                    if (_ProfileTcData[j] != null)
                    {
                        data += "TC" + (++tccount) + separator;
                    }
                }
                data += "\r\n";

                for (int i = 0; i < _ProfileTcData[firstTCNumber].Count; i++)
                {
                    for (int j = 0; j < _ProfileTcData.Length; j++)
                    {
                        if (_ProfileTcData[j] != null && _ProfileTcData[j].Count > 0)
                        {
                            double v = 0f;
                            try
                            {
                                v = (double)_ProfileTcData[j][i];
                                v = Math.Round(v, 2);
                            }
                            catch
                            {
                            }
                            data += v + separator;
                        }
                    }
                    data += "\r\n";
                }
            }

            if (data.Length != 0)
            {
                string pcbcnt = pcbcount == -1 ? "" : pcbcount.ToString();
                string filename = isSPC && string.IsNullOrEmpty(fname) ? MainForm.GetSPCDataDirectory() + "\\" + DateTime.Now.ToString("yyyMMdd_HHmmss") + "_" + _main.JobName + "_" + pcbcnt + ".txt" :
                                                                         fname;
                try
                {
                    using (FileStream st = new FileStream(filename, FileMode.CreateNew))
                    {
                        using (StreamWriter writer = new StreamWriter(st, Encoding.Default))
                        {

                            writer.Write(data);

                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }

        public void ChangeRecipe()
        {
            SQLManager manager = _main.GetSQLManager();
            if (manager != null)
            {
                initSPCs();
                PcbCount = manager.SetInit(sqlVals);
                _main.UiLogPage.changeRecipe();
                _main.UiLogPage.chageRecipFiles(PcbCount);
                _main.UiLogPage.DisplayUiSpcTextData();
            }
        }

        public void ShowProfileViewer()
        {
            ShowProfileViewer(true, true);
        }

        public void ShowProfileViewer(bool save, bool visible)
        {
            string name = "";
            RTPMsCustomPattern recipes = null;
            if (save)
            {
                name = _main.SaveRecipeToViewer();
                recipes = Recipe;
            }
            if (visible)
            {
                if (name != null)
                {
                    if (uiProfileViewer == null)
                    {
                        uiProfileViewer = new ViewProfile.ProfileViewForm(_main, recipes, name, _analyzer);
                    }
                    else
                    {
                        uiProfileViewer.ChangeRecipe(recipes, name);
                    }

                    if (!uiProfileViewer.Visible)
                    {
                        uiProfileViewer.Show();
                    }
                }
            }
        }

        public void ShowEditDialog(bool IsCalibrationAfter, string modelName)
        {
            if (uiEditDialog == null)
            {
                uiEditDialog = new ProfileEditForm(this, IsCalibrationAfter, modelName, _main.GetRecipeDirectory());
            }
            else
            {
                uiEditDialog.UpdateUi(IsCalibrationAfter, modelName, _main.GetRecipeDirectory());
            }

            if (!uiEditDialog.Visible)
            {
                uiEditDialog.Show(this);
            }
        }

        /// <summary>
        /// 외부 컨테이너로 이동했던 프로파일 그리드(DataGridView)를
        /// UiProfileDataView의 원래 패널(splitContainer6.Panel2)에 다시 붙인다.
        /// </summary>
        public void AddDataGridView()
        {
            splitContainer6.Panel2.Controls.Add(uiGridProfileResults);
        }

        /// <summary>
        /// 외부로 이동했던 뷰 옵션 패널(splitContainer7)을
        /// UiProfileDataView의 원래 위치(splitContainer4.Panel2)에 다시 붙인다.
        /// </summary>
        public void AddViewOptionSplitContainer()
        {
            splitContainer4.Panel2.Controls.Add(splitContainer7);
        }

        public void ChangeDataGridViewOverRange()
        {
            for (int i = 0; i < uiGridProfileResults.Rows.Count; i++)
            {
                var row = uiGridProfileResults.Rows[i];
                for (int j = 0; j < row.Cells.Count; j++)
                {
                    var cell = row.Cells[j];
                    var cellValue = cell.FormattedValue.ToString();
                    if (cell.Style.BackColor.Equals(BACK_SPECOUT_COLOR) && !IsNumber(cellValue))
                    {
                        cell.Value = Langs.RUN_PROFILE_SPEC_OVER_RANGE;
                    }
                }
            }
        }

        public void ExportRecipeAndTCDatas()
        {
            SaveFileDialog save = new SaveFileDialog();
            save.DefaultExt = "*.csv";
            save.Filter = "CSV Files (*.csv)|*.csv";
            save.InitialDirectory = MainForm.GetRecipeAndTCDataDirectroy();
            save.FileName = $"{DateTime.Now.ToString("yyyMMdd_HHmmss")}_{_main.JobName}";
            if (save.ShowDialog() == DialogResult.OK)
            {
                SaveTCDatas(-1, false, save.FileName);
            }
        }

        public bool SaveRecipe()
        {
            return _main.SaveRecipe();
        }

        public bool SaveRecipe(string fullname)
        {
            return _main.SaveRecipe(fullname + MainForm.RECIPE_EXTENSION);
        }

        private bool LoadRecipe(string fullFileName)
        {
            return _main.LoadRecipe(fullFileName);
        }

        private bool SearchJobNameInListFile(ref string jobName)
        {
            if (!File.Exists(".\\JobSync"))
            {
                using (File.Create(".\\JobSync"))
                {
                    SetFileAttributes(".\\JobSync", FILE_ATTRIBUTE_HIDDEN);
                }
            }

            using (StreamReader sr = new StreamReader(".\\JobSync"))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    //2026-04-16 ssy : 빈 줄은 무시
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    var splitStr = line.Split('\t');

                    //2026-04-16 ssy : 탭 구분 형식이 잘못된 줄은 무시
                    if (splitStr.Length < 2)
                    {
                        continue;
                    }

                    //2026-04-16 ssy : 공백 제거 후 대소문자 무시 비교
                    var syncJobName = splitStr[0].Trim();
                    var syncRecipeName = splitStr[1].Trim();

                    if (string.Equals(syncJobName, jobName, StringComparison.OrdinalIgnoreCase))
                    {
                        jobName = syncRecipeName;
                        return true;
                    }
                }
            }

            return false;
        }

        public bool IsRecipeItemEnabled(int i)
        {
            return uiChkSectionSpecEnableds?[i]?.Checked ?? false;
        }

        public bool IsChartOptionChecked(int i)
        {
            var cell = (DataGridViewCheckBoxCell)dgvGraphOptions.Rows[i].Cells[0];
            return cell.Value == cell.TrueValue ? true : false;
        }

        public bool IsProfileSensorEnabled(int sensorIndex)
        {
            return uiGrdTcChOptions?.Rows?[sensorIndex]?.Visible ?? false;
        }

        public bool IsChEnabled(int i)
        {
            var cell = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[i].Cells[3];
            return cell.Value == cell.TrueValue ? true : false;
        }

        public bool IsTcEnabled(int i)
        {
            var cell = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[i].Cells[0];
            return cell.Value == cell.TrueValue ? true : false;
        }

        private bool IsNumber(string me)
        {
            if (me.IndexOf('-') >= 0)
            {
                me = me.Replace("-", "");
            }

            if (me.IndexOf('.') >= 0)
            {
                me = me.Replace(".", "");
            }

            foreach (char ch in me)
            {
                if (!Char.IsDigit(ch))
                    return false;
            }
            return true;
        }

        public int[] GetSectionColumnIndexRange(int index)
        {
            // ramp1
            if (index == 0)
                return new int[] { 1, 3 };
            // soak1
            if (index == 1)
                return new int[] { 4, 6 };
            // ramp2
            if (index == 2)
                return new int[] { 7, 9 };
            // soak2
            if (index == 3)
                return new int[] { 10, 11 };
            // peak
            if (index == 4)
                return new int[] { 12, 13 };
            // cool
            return new int[] { 14, 16 };

        }

        public decimal ConvertDistanceToTime(decimal dist)
        {
            return (6m * (decimal)dist / (decimal)_main.UiRecipePage.GetConveyorSpeed());
        }

        public decimal TimeToDist(decimal time)
        {
            return time * (decimal)_main.UiRecipePage.GetConveyorSpeed() / 6m;
        }

        public double GetRecipeMinMaxFromSPC(int index, int i)
        {
            return _main.Recipe.SetRecipeMinMaxFromSPC[index, i];
        }

        public Image GetSpecCaptureImage()
        {
            try
            {
                Bitmap img = new Bitmap(this.Width, this.Height);
                this.DrawToBitmap(img, new Rectangle(this.Location, new Size(img.Width, img.Height)));
                Color c = Color.Black;
                int index = 0;
                for (int x = 0; x < img.Width; x++)
                {
                    for (int y = 0; y < img.Height; y++)
                    {
                        Color pixelColor = img.GetPixel(x, y);
                        if (!c.Equals(pixelColor))
                        {
                            c = pixelColor;
                            index++;

                            if (index > 50)
                            {
                                break;
                            }
                        }
                    }
                }

                return index > 40 ? (Image)img : null;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public Image GetChartCaptureImage()
        {
            Bitmap img = new Bitmap(uiProfileChart.Width, uiProfileChart.Height);
            uiProfileChart.DrawToBitmap(img, new Rectangle(Point.Empty, new Size(img.Width, img.Height)));
            return img;
        }

        public Series GetReferenceProfileSeries(int i)
        {
            return uiSeriesProfileCHs[i];
        }

        /// <summary>
        /// 현재 UiProfileDataView가 소유하던 Chart 컨트롤을 "떼어서" 반환한다.
        /// - Tab 전환(Front/Rear <-> Front Rear)에서 차트를 다른 SplitContainer로 재배치할 때 사용.
        /// - WinForms 컨트롤은 부모(Parent)를 하나만 가질 수 있으므로,
        ///   다른 컨테이너에 Add 하기 전에 기존 부모에서 분리(detach)하는 의미를 가진다.
        /// </summary>
        /// <returns></returns>
        public Chart GetChart()
        {
            this.splitContainer4.Panel1.Controls.Remove(uiProfileChart);

            return uiProfileChart;
        }

        /// <summary>
        /// 프로파일 결과 그리드(DataGridView)를 반환한다.
        /// </summary>
        /// <returns></returns>
        public DataGridView GetProfileGrid()
        {
            return uiGridProfileResults;
        }

        public Bitmap GetImage()
        {
            Bitmap memoryImage = null;
            Graphics mygraphics = CreateGraphics();

            Size s = this.Size;
            memoryImage = new Bitmap(s.Width, s.Height, mygraphics);
            Graphics memoryGraphics = Graphics.FromImage(memoryImage);
            IntPtr dc1 = mygraphics.GetHdc();
            IntPtr dc2 = memoryGraphics.GetHdc();
            BitBlt(dc2, 0, 0, this.ClientRectangle.Width, this.ClientRectangle.Height, dc1, 0, 0, 13369376);
            mygraphics.ReleaseHdc(dc1);
            memoryGraphics.ReleaseHdc(dc2);

            return memoryImage;
        }

        /// <summary>
        /// 뷰 옵션 패널(splitContainer7)을 반환한다.
        /// - 비교 탭에서 옵션 패널을 별도 영역에 배치하기 위한 재배치 용도.
        /// </summary>
        /// <returns></returns>
        public SplitContainer GetViewOptionSplitContainer()
        {
            return splitContainer7;
        }

        private void StartProfile()
        {
            if (uiSeriesTcSensorTemperatures.Points == null || uiSeriesTcSensorTemperatures.Points.Count == 0 || IsShowingEditDialog)
            {
                return;
            }

            UpdatePcbDrawSpeedFromRecipeSetting();

            // TSM REAL 옵션
            if (_main.UiSettingPage.IsTsmRealProfile())
            {
                if (_calibrationState == CALIBRATION_NA)
                {
                    _calibrationState = CALIBRATION_READY;
                    btnStartProfile.Text = "READY...";
                    SetSpecError(false);
                }
                else
                {
                    StopTsmRealProfile();
                }
            }
            // TSM REAL 옵션 아님.
            else
            {
                if (_calibrationState != CALIBRATION_NA)
                {
                    StopTsmRealProfile();
                }

                var open = new OpenFileDialog();

                var dir = _main.Cfg.SetProfileDirectory;
                if (string.IsNullOrEmpty(dir))
                {
                    dir = Path.GetDirectoryName(Application.ExecutablePath) + "\\Cal";
                }
                if (!Directory.Exists(dir))
                {
                    dir = Path.GetDirectoryName(Application.ExecutablePath);
                }
                open.InitialDirectory = dir;

                switch (_main.Cfg.ProfileType)
                {
                    case ProfileType.SMP306:
                        open.Filter = "SMP306/SMP-30X (*.xls;*.xlsx;*.csv;*.txt)|*.xls;*.xlsx;*.csv;*.txt";
                        break;
                    case ProfileType.SUPER_MOLE:
                        open.Filter = "Super Mole (*.xls;*.xlsx)|*.xls;*.xlsx";
                        break;
                    case ProfileType.CIRCUIT:
                        open.Filter = "Circuit (*.*)|*.*";
                        break;
                    case ProfileType.KIC1:
                        open.Filter = "KIC1 (*.xls;*.xlsx)|*.xls;*.xlsx";
                        break;
                    case ProfileType.UISYS:
                        open.Filter = "UISYS (*.xls;*.xlsx;*.csv)|*.xls;*.xlsx;*.csv";
                        break;
                    case ProfileType.MALCOM:
                        open.Filter = "MALCOM (*.csv)|*.csv";
                        break;
                    case ProfileType.KIC2:
                        open.Filter = "KIC Profiler X5 (*.csv;*.xls;*.xlsx)|*.csv;*.xls;*.xlsx";
                        break;
                    case ProfileType.SMP612:
                        open.Filter = CFG.PROFILE_SMP612 + " (*.csv)|*.csv";
                        break;
                    case ProfileType.SMP609:
                        open.Filter = CFG.PROFILE_SMP609 + " (*.csv;*.txt;*.gjx;*.rfx)|*.csv;*.txt;*.gjx;*.rfx";
                        break;
                    case ProfileType.SMP308:
                        open.Filter = "SMP308 (*.xls)|*.xls";
                        break;
                    case ProfileType.UI301A6V:
                        {
                            open.Filter = "UI301A6V (*.xls;*.xlsx;*.csv)|*.xls;*.xlsx;*.csv";
                        }
                        break;
                    default:
                        open.Filter = "All Files(*.*) | *.*";
                        break;
                }
                open.FilterIndex = _main.UiSettingPage.IsExcelProfiler() ? 0 : 1;

                open.CheckFileExists = false;

                if (open.ShowDialog() == DialogResult.OK)
                {
                    var selectedFileName = open.FileName;
                    var isExcel = selectedFileName.ToUpper().EndsWith("XLS") || selectedFileName.ToUpper().EndsWith("XLSX");
                    var isCsv = selectedFileName.ToUpper().EndsWith("CSV")
                        || (_main.Cfg.ProfileType == ProfileType.SMP306 && selectedFileName.ToUpper().EndsWith("TXT"));

                    var lastSensorTime = ConvertDistanceToTime(_main.UiSettingPage.ConveyorLength - _main.UiSettingPage.SensorPosition + END_OFFSET); // 출구센서에서 데이터 삭제
                    var lastSensorTemp = uiSeriesTcSensorTemperatures.Points[_main.UiSettingPage.SensorNumber - 1].YValues[0] - 20;
                    var maxTempSensorTimes = ConvertDistanceToTime((decimal)uiSeriesTcSensorTemperatures.Points.FindMaxByValue().XValue);
                    var startSensorTime = -ConvertDistanceToTime(_main.UiSettingPage.SensorPosition + START_OFFSET);

                    var recipe = _main.Recipe;
                    var samplingTime = _main.Cfg.ProfileType == ProfileType.KIC2 ? KicDefaultSamplingTime : 0.5d;

                    if (_main.TcSerialPort != null)
                    {
                        _main.TcSerialPort?.TimerStop();
                    }

                    List<double>[] calibrationData;

                    if (_main.Cfg.ProfileType == ProfileType.KIC2 && isCsv)
                    {
                        LoadDataFile_KicProfilerX5Csv(selectedFileName, ref samplingTime, out calibrationData);
                    }
                    else if (_main.Cfg.ProfileType == ProfileType.KIC2 && isExcel)
                    {
                        LoadDataFile_KicProfilerX5Excel(selectedFileName, ref samplingTime, out calibrationData);
                    }
                    else
                    {
                        calibrationData = ProfileFileLoader.LoadFile_Profile(_main.Cfg.ProfileType, isExcel, selectedFileName, (double)lastSensorTime, lastSensorTemp, (double)maxTempSensorTimes, (double)startSensorTime, ref samplingTime);
                    }

                    if (calibrationData != null)
                    {
                        _main.Cfg.SetProfileDirectory = Path.GetDirectoryName(open.FileName);
                        CloneCalibrationDatas();
                        ApplyProfileData(calibrationData, samplingTime, (double)startSensorTime, selectedFileName);
                    }
                    else
                    {
                        if (!_main.UiSettingPage.ExtraSensorPlcEnabeld)
                        {
                            _main.TcSerialPort?.TimerStart();
                        }
                        if (_main.UiSettingPage.ExtraSensorPlcEnabeld)
                        {
                            _main.ExtraSensorPlcLinker?.TimerStart();
                        }
                    }
                }

            }
        }

        private void ShowRecipeOpenDialog(string title)
        {
            var openDlg = new OpenFileDialog();
            var dirPath = MainForm.GetSetupDirectory();

            if (Directory.Exists(dirPath))
            {
                openDlg.InitialDirectory = dirPath;
                openDlg.Filter = MainForm.RECIPE_FILTER;
                openDlg.CheckFileExists = false;
                openDlg.Title = Langs.RUN_PROFILE_OPEN_AND_SAVE + "[" + title + "]";

                if (openDlg.ShowDialog() == DialogResult.OK)
                {
                    LoadRecipe(openDlg.FileName);
                }
            }
        }

        private string ComputeSlopeToTime(double tempUcl, double tempLcl, double slope)
        {
            if (slope == 0)
            {
                return "Infinity";
            }
            return $"{(tempUcl - tempLcl) / slope:0.#}";
        }

        private string GetPwiValue(DataGridViewRow row, int col)
        {
            string pwi = row.Cells[col].FormattedValue.ToString();
            try
            {
                Convert.ToDouble(pwi);
            }
            catch
            {
                pwi = "Inf";
            }
            return pwi;
        }

        private string GetLegacyRamp1Pwi(DataGridViewRow row, string currentPwi, string invalidValue)
        {
            if (!_main.UiRecipePage.IsRamp1TimeCriterionEnabled())
                return currentPwi;

            // 표시용 기울기는 이미 반올림되므로 원 분석에서 보존한 기울기 PWI를 사용한다.
            var legacyPwi = row.Cells[2].Tag;
            return legacyPwi is double
                ? FormatLegacyRamp1Pwi((double)legacyPwi, _main.Cfg.IsResultsRound, invalidValue)
                : invalidValue;
        }

        internal static string FormatLegacyRamp1Pwi(double pwi, bool roundOneDecimal, string invalidValue)
        {
            if (double.IsNaN(pwi) || double.IsInfinity(pwi))
                return invalidValue;

            if (Math.Round(pwi, roundOneDecimal ? 1 : 2) == 0d)
                pwi = 0d;
            return pwi.ToString(roundOneDecimal ? "0.0" : "F2");
        }

        private void AddGraphOption(string name, int type)
        {
            int i = dgvGraphOptions.Rows.Count;

            dgvGraphOptions.Rows.Add();

            var cell = (DataGridViewCheckBoxCell)dgvGraphOptions.Rows[i].Cells[0];
            cell.Value = cell.FalseValue;

            dgvGraphOptions.Rows[i].Cells[1].Value = name;
            dgvGraphOptions.Rows[i].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            string v = type == 0 ? "━━━━━" : type == 1 ? "------" : type == 2 ? "┎━┒" : type == 3 ? "===" : type == 4 ? "∥" : type == 5 ? "ºC" : type == 6 ? "//////" : "";
            dgvGraphOptions.Rows[i].Cells[2].Value = v;
            dgvGraphOptions.Rows[i].Cells[2].Style.Font = new Font("맑은 고딕", type == 1 ? 11F : 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
        }

        private void AddProfileChannelsViewOptions(int i)
        {
            uiGrdTcChOptions.Rows.Add();

            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[i].Cells[0];
            cell.Value = cell.FalseValue;
            uiGrdTcChOptions.Rows[i].Cells[1].Value = "TC" + (i + 1);
            uiGrdTcChOptions.Rows[i].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            uiGrdTcChOptions.Rows[i].Cells[2].Value = "━━━━━";
            uiGrdTcChOptions.Rows[i].Cells[2].Style.Font = new Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte)(0)));

            DataGridViewCheckBoxCell cell1 = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[i].Cells[3];
            cell1.Value = cell1.FalseValue;
            uiGrdTcChOptions.Rows[i].Cells[4].Value = "CH" + (i + 1);
            uiGrdTcChOptions.Rows[i].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            uiGrdTcChOptions.Rows[i].Cells[5].Value = "------";
            uiGrdTcChOptions.Rows[i].Cells[5].Style.Font = uiGrdTcChOptions.Rows[i].Cells[2].Style.Font;
        }

        private void AddPcbIcon()
        {
            if (!PREF.Get().ShowPcbMoveMarker)
            {
                ApplyPcbMoveMarkerOption();
                return;
            }

            if (!pcbMovingTimer.Enabled)
            {
                pcbMovingTimer.Enabled = true;
                m_PcbMoveStartDateTime = DateTime.Now;
            }

            // Temp 축의 음수 영역을 제거했으므로 PCB 이동 마커도 0℃ 위쪽의
            // 하단 여백에 보이도록 고정한다.
            double y = Math.Max(uiSeriesAxisY1.Minimum, 0d) + 5d;
            if (uiSeriesAxisY1.Maximum <= y)
            {
                y = Math.Max(uiSeriesAxisY1.Minimum, 0d);
            }

            uiSeriesPcbMove.Points.AddXY(-_main.UiSettingPage.SensorPosition, y);
        }

        public void ApplyPcbMoveMarkerOption()
        {
            if (PREF.Get().ShowPcbMoveMarker)
                return;

            if (pcbMovingTimer != null)
            {
                pcbMovingTimer.Enabled = false;
            }

            uiSeriesPcbMove?.Points.Clear();
        }

        public void InitializeColumnNames_GridProfileResults()
        {
            var temps = _main.UiRecipePage.GetRecipeTemps();
            var times = _main.UiRecipePage.GetRecipeTimes();

            // ramp1
            var ramp1TempLcl = temps[(int)Pv.SECT1, 0];
            var ramp1TempUcl = temps[(int)Pv.SECT1, 1];
            var ramp1SlopeLcl = times[(int)Pv.SECT1, 0];
            var ramp1SlopeUcl = times[(int)Pv.SECT1, 1];
            var ramp1TimeLcl = ComputeSlopeToTime(ramp1TempUcl, ramp1TempLcl, ramp1SlopeUcl);
            var ramp1TimeUcl = ComputeSlopeToTime(ramp1TempUcl, ramp1TempLcl, ramp1SlopeLcl);

            var ramp1TempRange = $"{ramp1TempLcl:0.#}-{ramp1TempUcl:0.#}";
            var ramp1SlopeRange = $"{ramp1SlopeLcl:0.#}-{ramp1SlopeUcl:0.#}";
            var ramp1TimeRange = $"{ramp1TimeLcl:0.#}-{ramp1TimeUcl:0.#}";
            if (_main.UiRecipePage.IsRamp1TimeCriterionEnabled())
            {
                ramp1SlopeRange = "--";
                ramp1TimeRange = $"{ramp1SlopeLcl:0.#}-{ramp1SlopeUcl:0.#}";
            }

            // soak 1
            var soak1TempLcl = temps[(int)Pv.SECT2, 0];
            var soak1TempUcl = temps[(int)Pv.SECT2, 1];
            var soak1TimeLcl = times[(int)Pv.SECT2, 0];
            var soak1TimeUcl = times[(int)Pv.SECT2, 1];

            var soak1TempRange = $"{soak1TempLcl:0.#}-{soak1TempUcl:0.#}";
            var soak1TimeRange = $"{soak1TimeLcl:0.#}-{soak1TimeUcl:0.#}";

            // ramp 2 
            var ramp2TempLcl = temps[(int)Pv.SECT3, 0];
            var ramp2TempUcl = temps[(int)Pv.SECT3, 1];
            var ramp2SlopeLcl = times[(int)Pv.SECT3, 0];
            var ramp2SlopeUcl = times[(int)Pv.SECT3, 1];
            var ramp2TimeLcl = ComputeSlopeToTime(ramp2TempUcl, ramp2TempLcl, ramp2SlopeUcl);
            var ramp2TimeUcl = ComputeSlopeToTime(ramp2TempUcl, ramp2TempLcl, ramp2SlopeLcl);

            var ramp2TempRange = $"{ramp2TempLcl:0.#}-{ramp2TempUcl:0.#}";
            var ramp2SlopeRange = $"{ramp2SlopeLcl:0.#}-{ramp2SlopeUcl:0.#}";
            var ramp2TimeRange = $"{ramp2TimeLcl:0.#}-{ramp2TimeUcl:0.#}";

            if (_main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3())
            {
                ramp2TempRange = $"{ramp2TempLcl:0.#}-{temps[(int)Pv.SECT4, 0]:0.#}";
                ramp2SlopeRange = $"{ramp2SlopeLcl:0.#}-{ramp2SlopeUcl:0.#}";
                ramp2TimeRange = "--";
            }
            else if (_main.UiRecipePage.ChkRamp2UsePeakTemp())
            {
                ramp2TempRange = $"{ramp2TempLcl:0.#}-Peak";
                ramp2SlopeRange = $"{ramp2SlopeLcl:0.#}-{ramp2SlopeUcl:0.#}";
                ramp2TimeRange = $"--";
            }

            // soak2
            var soak2TempRange = temps[(int)Pv.SECT4, 0].ToString();
            var soak2TimeLcl = times[(int)Pv.SECT4, 0];
            var soak2TimeUcl = times[(int)Pv.SECT4, 1];
            var soak2TimeRange = $"{soak2TimeLcl:0.#}-{soak2TimeUcl:0.#}";

            // peak
            var peakTempLcl = temps[(int)Pv.SECT5, 0];
            var peakTempUcl = temps[(int)Pv.SECT5, 1];
            var peakTempRange = $"{peakTempLcl:0.#}-{peakTempUcl:0.#}";

            // cool
            var coolTempLcl = temps[(int)Pv.SECT6, 0];
            var coolTempUcl = temps[(int)Pv.SECT6, 1];
            var coolSlopeLcl = times[(int)Pv.SECT6, 0];
            var coolSlopeUcl = times[(int)Pv.SECT6, 1];
            var coolTimeLcl = ComputeSlopeToTime(coolTempUcl, coolTempLcl, coolSlopeUcl);
            var coolTimeUcl = ComputeSlopeToTime(coolTempUcl, coolTempLcl, coolSlopeLcl);

            var coolTempRange = $"{coolTempLcl:0.#}-{coolTempUcl:0.#}";
            var coolSlopeRange = $"{coolSlopeLcl:0.#}-{coolSlopeUcl:0.#}";
            var coolTimeRange = $"{coolTimeLcl:0.#}-{coolTimeUcl:0.#}";

            if (_main.UiRecipePage.GetUseSect5TempAsLowerBoundAtSect6())
            {
                coolTempRange = $"Peak-{coolTempUcl:0#}";
                coolSlopeRange = $"{coolSlopeLcl:0.#}-{coolSlopeUcl:0.#}";
                coolTimeRange = $"--";
            }

            var row1 = new string[]
            { "Range(℃)",
                ramp1TempRange, "--", ramp1SlopeRange,
                soak1TempRange, "--", "--",
                ramp2TempRange, "--", ramp2SlopeRange,
                soak2TempRange, "--",
                peakTempRange, "--",
                coolTempRange, "--", coolSlopeRange
            };
            var row2 = new string[]
            {
                "Range(s)",
                ramp1TimeRange, "--", "--",
                soak1TimeRange, "--", "--",
                ramp2TimeRange, "--", "--",
                soak2TimeRange, "--",
                "--", "--",
                coolTimeRange, "--", "--" };

            //uiGridProfileResults.Columns[GetSectionColumnIndexRange((int)Pv.RAMP2)[1]].HeaderText = _main.UiRecipePage.Use2ndSoakTmpUclAsReflowTmpLcl() || _main.UiRecipePage.UseRamp2PeakTemp() ? "--" : "℃/s";

            for (int i = 0; i < uiGridProfileResults.Columns.Count; i++)
            {
                uiGridProfileResults.Rows[0].Cells[i].Value = row1[i];
                uiGridProfileResults.Rows[1].Cells[i].Value = row2[i];
                uiGridProfileResults.Rows[0].Cells[i].Style.ForeColor = Color.Blue;
                uiGridProfileResults.Rows[1].Cells[i].Style.ForeColor = Color.Blue;
            }
        }

        private void SetDifference_UiGridSensorTemperatureDifferences(int index, double temp)
        {
            if (!_main.Recipe.IsEmptySensorStandardTemps())
            {
                if (uiGridSensorTemperatureDifferences.RowCount > index)
                {
                    double standardTemp = _main.Recipe.GetRefRtpmSensorTemps().Count > index ?
                        (double)_main.Recipe.GetRefRtpmSensorTemps()[index] :
                        0;
                    double diff = Math.Round(standardTemp - temp, 2);

                    uiGridSensorTemperatureDifferences.Rows[index].Cells[2].Value = temp + "ºC";
                    uiGridSensorTemperatureDifferences.Rows[index].Cells[3].Value = diff + "ºC";

                    bool error = TC_DIFF_MIN < Math.Abs(diff);

                    uiGridSensorTemperatureDifferences.Rows[index].Cells[0].Style.ForeColor = error ? Color.Red : Color.Black;
                    uiGridSensorTemperatureDifferences.Rows[index].Cells[3].Style.ForeColor = error ? Color.Red : Color.Black;

                    SetGraphOptionNameColor(7, error ? Color.Red : Color.Black);
                    SetGraphOptionNameColor(8, error ? Color.Red : Color.Black);
                }
            }
        }

        private void CheckCHTCViewOptions(int i, bool check, Color color, bool check1, Color color1)
        {
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[i].Cells[0];
            cell.Value = check ? cell.TrueValue : cell.FalseValue;
            uiGrdTcChOptions.Rows[i].Cells[2].Style.ForeColor = color;
            uiGrdTcChOptions.Rows[i].Cells[2].Style.SelectionBackColor = Color.LightGray;
            uiGrdTcChOptions.Rows[i].Cells[2].Style.SelectionForeColor = color;

            DataGridViewCheckBoxCell cell1 = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[i].Cells[3];
            cell1.Value = check1 ? cell1.TrueValue : cell1.FalseValue;
            uiGrdTcChOptions.Rows[i].Cells[5].Style.ForeColor = color1;
            uiGrdTcChOptions.Rows[i].Cells[5].Style.SelectionBackColor = Color.LightGray;
            uiGrdTcChOptions.Rows[i].Cells[5].Style.SelectionForeColor = color1;
        }

        private void GridCHTCViewVisible(int i, bool b, bool viewTCCheck, bool viewCHCheck)
        {
            uiGrdTcChOptions.Rows[i].Visible = b;

            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[i].Cells[0];
            cell.Value = b && viewTCCheck ? cell.TrueValue : cell.FalseValue;

            DataGridViewCheckBoxCell cell1 = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[i].Cells[3];
            cell1.Value = b && viewCHCheck ? cell1.TrueValue : cell1.FalseValue;

            RedrawProfileSensorGraph(i);
            RedrawProfileSensorBasisGraph(i);
        }

        private void ClearRange()
        {
            for (int i = 0; i < 6; i++)
            {
                Ranges[i, 0] = double.MaxValue;
                Ranges[i, 1] = -1;
            }
        }

        private void ShowOptions(bool show)
        {
            if (show != splitContainer4.Panel2Collapsed)
            {
                splitContainer4.Panel2Collapsed = !splitContainer4.Panel2Collapsed;
            }
            _main.Cfg.SetHideProfileOptions = !splitContainer4.Panel2Collapsed;
            uiOptionHideButton.Text = splitContainer4.Panel2Collapsed ? Langs.RUN_PROFILE_SHOW_OPTION : Langs.RUN_PROFILE_HIDE_OPTION;
        }

        private void SetSensorOptionGridDataInRecipe(RTPMsCustomPattern recipe)
        {
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                //GetProfileSensorGraphEnabled( i, ref recipe.SetViewTCChannel[i], ref recipe.SetColorTCChannel[i], ref recipe.SetViewCHChannel[i], ref recipe.SetColorCHChannel[i] );
                recipe.SetViewTCChannel[i] = GetProfileSensorBasisGraphEnabled(i);
                recipe.SetColorTCChannel[i] = GetProfileSensorBasisGraphColor(i);

                recipe.SetViewCHChannel[i] = GetProfileSensorGraphEnabled(i);
                recipe.SetColorCHChannel[i] = GetProfileSensorGraphColor(i);
            }
        }

        private bool GetProfileSensorBasisGraphEnabled(int row)
        {
            var cell = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[row].Cells[0];
            return cell.Value == cell.TrueValue ? true : false;
        }

        private string GetProfileSensorBasisGraphColor(int row)
        {
            return uiGrdTcChOptions.Rows[row].Cells[2].Style.ForeColor.Name;
        }

        private bool GetProfileSensorGraphEnabled(int row)
        {
            var cell1 = (DataGridViewCheckBoxCell)uiGrdTcChOptions.Rows[row].Cells[3];
            return cell1.Value == cell1.TrueValue ? true : false;
        }

        private string GetProfileSensorGraphColor(int row)
        {
            return uiGrdTcChOptions.Rows[row].Cells[5].Style.ForeColor.Name;
        }

        private void GetCheckViewOptions(int i, ref bool check, ref string colorname)
        {
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)dgvGraphOptions.Rows[i].Cells[0];
            check = cell.Value == cell.TrueValue ? true : false;
            colorname = dgvGraphOptions.Rows[i].Cells[2].Style.ForeColor.Name;
        }

        private void SetGraphOptionNameColor(int i, Color c)
        {
            dgvGraphOptions.Rows[i].Cells[1].Style.ForeColor = c;
        }

        private void SetGraphOptionName(int i, string name)
        {
            var row = dgvGraphOptions.Rows[i];
            if (row != null)
            {
                var cell = (DataGridViewTextBoxCell)row.Cells[1];
                if (cell != null)
                {
                    cell.Value = name;
                }
            }
        }

        private void SetHeaderName(DataGridView datagridview, int column, string name)
        {
            var header = datagridview.Columns[column].HeaderCell;
            if (header != null)
            {
                header.Value = name;
            }
        }

        private void SetGraphOptionEnabledAndColor(int i, bool check, Color color)
        {
            var cell = (DataGridViewCheckBoxCell)dgvGraphOptions.Rows[i].Cells[0];
            cell.Value = check ? cell.TrueValue : cell.FalseValue;

            dgvGraphOptions.Rows[i].Cells[2].Style.ForeColor = color;
            dgvGraphOptions.Rows[i].Cells[2].Style.SelectionBackColor = Color.LightGray;
            dgvGraphOptions.Rows[i].Cells[2].Style.SelectionForeColor = color;
        }

        private void SetGraphOptionVisible(int i, bool b)
        {
            dgvGraphOptions.Rows[i].Visible = b;
        }

        private void SetRange(int index, int row)
        {
            ClearRange();

            if (index != -1)
            {
                bool b = false;
                if (index < Pv.CHANNEL_COUNT)
                {
                    b = IsChEnabled(index);
                }
                else
                {
                    b = IsTcEnabled(index - Pv.CHANNEL_COUNT);
                }
                if (b)
                {
                    double min = _chTcLowerLimitDistances[index, row];
                    double max = _chTcUpperLimitDistances[index, row];
                    if (min > -1 && max > -1)
                    {
                        Ranges[row, 0] = min < Ranges[row, 0] ? min : Ranges[row, 0];//min;
                        Ranges[row, 1] = max > Ranges[row, 1] ? max : Ranges[row, 1];//max;
                    }
                }
                else
                {
                    ClearAnnotation();
                }
                return;
            }
            for (int i = 0; i < _chTcLowerLimitDistances.GetLength(0); i++)
            {
                for (int ii = 0; ii < _chTcLowerLimitDistances.GetLength(1); ii++)
                {
                    bool b = false;
                    if (i < Pv.CHANNEL_COUNT)
                    {
                        b = IsChEnabled(i);
                    }
                    else
                    {
                        b = IsTcEnabled(i - Pv.CHANNEL_COUNT);
                    }
                    if (b)
                    {
                        double min = _chTcLowerLimitDistances[i, ii];
                        double max = _chTcUpperLimitDistances[i, ii];
                        if (min > -1 && max > -1)
                        {
                            Ranges[ii, 0] = min < Ranges[ii, 0] ? min : Ranges[ii, 0];//min;
                            Ranges[ii, 1] = max > Ranges[ii, 1] ? max : Ranges[ii, 1];//max;
                        }
                    }
                    else
                    {
                        ClearAnnotation();
                    }
                }
            }
        }

        private void SetRangeTitle(int rowIndex)
        {
            ClearRange();

            for (int i = 0; i < _chTcLowerLimitDistances.GetLength(1); i++)
            {
                double min = _chTcLowerLimitDistances[rowIndex, i];
                double max = _chTcUpperLimitDistances[rowIndex, i];

                if (min > -1 && max > -1)
                {
                    Ranges[i, 0] = uiChkSectionSpecEnableds[i].Checked ? min : -1;
                    Ranges[i, 1] = uiChkSectionSpecEnableds[i].Checked ? max : -1;
                }
            }
        }

        /// <summary>
        /// 2026-03-20 ssy 추가
        /// 
        /// 현재 선택된 셀을 기준으로 차트용 Focus View를 다시 적용
        ///
        /// 동작 규칙
        /// - 섹션 셀 클릭       : 해당 섹션의 Recipe 범위만 표시
        /// - Title 컬럼 클릭    : 전체 섹션 Recipe 범위 표시(포커스 해제)
        /// - 선택 셀이 없을 때 : 전체 섹션 Recipe 범위 표시
        ///
        /// 주의:
        /// 하단 결과 그리드 컬럼 가시성은 여기서 바꾸지 않는다.
        /// 그리드 컬럼은 SetVisibleColumnsView()에서
        /// PWI Limit 옆 체크박스 상태로만 갱신한다.
        /// </summary>
        private void RefreshProfileFocusBySelectedCell(int rowIndex = -1, int columnIndex = -1)
        {
            UpdateFocusedSectionFromSelectedCell(rowIndex, columnIndex);
            ApplyRecipeRangeAxisY2FocusedView();
        }


        /// <summary>
        /// 2026-03-20 ssy 추가
        /// 
        /// 현재 선택된 셀이 어느 섹션(0~5)에 속하는지 판정해서
        /// 집중 표시 대상 섹션을 저장
        ///
        /// - 결과 영역 셀 클릭 : 해당 섹션 인덱스 저장
        /// - Title 컬럼 클릭    : -1(전체 보기)
        /// </summary>
        private void UpdateFocusedSectionFromSelectedCell(int rowIndex = -1, int columnIndex = -1)
        {
            _focusedSectionIndex = -1;

            var selectedCell = GetActiveProfileCell(rowIndex, columnIndex);
            if (selectedCell == null)
            {
                return;
            }

            if (selectedCell.RowIndex < 0 || selectedCell.ColumnIndex < 0)
            {
                return;
            }

            var sectionIndex = GetIndexFromStartEnd(selectedCell.ColumnIndex);
            if (IsSectionVisibleByRecipe(sectionIndex))
            {
                _focusedSectionIndex = sectionIndex;
            }
        }

        /// <summary>
        /// 2026-03-20 ssy 추가
        /// 
        /// 레시피/체크박스 기준으로 현재 섹션이 표시 가능한지 확인
        ///
        /// "집중 표시"는 실제로 사용 중인 섹션에만 허용
        /// 따라서 체크박스로 꺼진 섹션이나 레시피에서 비활성화된 섹션은
        /// 포커스 대상이 될 수 없음
        /// </summary>
        private bool IsSectionVisibleByRecipe(int sectionIdx)
        {
            return 0 <= sectionIdx
                && sectionIdx < uiChkSectionSpecEnableds.Length
                && uiChkSectionSpecEnableds[sectionIdx].Checked
                && _main.UiRecipePage.IsRecipeItemEnabled(sectionIdx);
        }

        /// <summary>
        /// 2026-03-20 ssy 추가
        /// 
        /// 현재 선택 상태가 "특정 섹션 집중 보기" 인지 여부를 반환
        /// </summary>
        private bool HasFocusedSection()
        {
            return IsSectionVisibleByRecipe(_focusedSectionIndex);
        }

        /// <summary>
        /// 2026-03-20 ssy 추가
        /// 
        /// 결과 그리드의 컬럼 가시성을 PWI Limit 옆 섹션 체크박스 기준으로만 재구성
        ///
        /// 즉, 사용자가 결과 셀을 클릭해도 하단 그리드는 변하지 않고,
        /// 체크박스를 켜거나 끌 때만 컬럼 가시성이 변동
        /// Title 컬럼은 항상 표시
        /// </summary>
        private void ApplyProfileGridColumnVisibility()
        {
            if (uiGridProfileResults == null || uiGridProfileResults.Columns == null || uiGridProfileResults.Columns.Count == 0)
            {
                return;
            }

            uiGridProfileResults.Columns[0].Visible = true;

            for (int sectionIdx = 0; sectionIdx < Pv.SECTION_COUNT; sectionIdx++)
            {
                int[] startend = GetSectionColumnIndexRange(sectionIdx);
                bool visible = IsSectionVisibleByRecipe(sectionIdx);

                for (int col = startend[0]; col <= startend[1]; col++)
                {
                    uiGridProfileResults.Columns[col].Visible = visible;
                }
            }
        }

        /// <summary>
        /// 2026-03-20 ssy 추가
        /// 
        /// 컬럼 가시성 변경 후 현재 선택 셀이 숨겨졌다면
        /// 같은 행의 Title 컬럼으로 선택을 이동
        ///
        /// 예)
        /// - 사용자가 특정 섹션을 보고 있는 상태에서
        ///   레시피 체크박스로 해당 섹션을 끈 경우
        /// - 숨겨진 셀을 계속 Selected 상태로 두면
        ///   이후 선택 강조/주석 표시가 꼬일 수 있으므로 보정
        /// </summary>
        private void EnsureProfileGridSelectedCellVisible()
        {
            if (uiGridProfileResults == null)
            {
                return;
            }

            DataGridViewCell cell = null;

            if (uiGridProfileResults.CurrentCell != null)
            {
                cell = uiGridProfileResults.CurrentCell;
            }
            else if (uiGridProfileResults.SelectedCells != null && uiGridProfileResults.SelectedCells.Count > 0)
            {
                cell = uiGridProfileResults.SelectedCells[0];
            }

            if (cell == null)
            {
                return;
            }

            if (cell.RowIndex < 0 || cell.ColumnIndex < 0)
            {
                return;
            }

            bool isVisible =
                cell.RowIndex < uiGridProfileResults.RowCount &&
                cell.ColumnIndex < uiGridProfileResults.ColumnCount &&
                uiGridProfileResults.Rows[cell.RowIndex].Visible &&
                uiGridProfileResults.Columns[cell.ColumnIndex].Visible;

            if (isVisible)
            {
                return;
            }

            int rowIndex = cell.RowIndex;

            uiGridProfileResults.ClearSelection();

            if (0 <= rowIndex &&
                rowIndex < uiGridProfileResults.RowCount &&
                uiGridProfileResults.Rows[rowIndex].Visible &&
                uiGridProfileResults.Columns[0].Visible)
            {
                var fallbackCell = uiGridProfileResults[0, rowIndex];
                if (fallbackCell != null)
                {
                    uiGridProfileResults.CurrentCell = fallbackCell;
                    fallbackCell.Selected = true;
                }
            }
        }

        /// <summary>
        /// 2026-03-20 ssy 추가
        /// 
        /// 차트 우측 AxisY2에 표시되는 "Recipe 온도 범위"를
        /// 현재 포커스 상태 기준으로 다시 그린다.
        ///
        /// 기존: Recipe Range View가 켜져 있으면 모든 섹션 범위 표시
        /// 변경: Recipe Range View가 켜져 있어도
        ///       - 포커스가 없으면 전체 표시
        ///       - 포커스가 있으면 선택된 섹션만 표시
        ///
        /// 즉, 사용자가 SRT 셀을 클릭하면 SRT 범위만,
        /// Max Temp 셀을 클릭하면 Peak 범위만 표시
        /// </summary>
        private void ApplyRecipeRangeAxisY2FocusedView()
        {
            uiSeriesAxisY2.StripLines.Clear();
            uiSeriesAxisY2.CustomLabels.Clear();

            if (!IsChartOptionChecked(1))
            {
                uiSeriesAxisY2.LabelStyle.Enabled = false;
                uiProfileChart.ChartAreas[0].InnerPlotPosition.Width = 90f;
                return;
            }

            var sectionIndexes = new List<int>();
            if (HasFocusedSection())
            {
                sectionIndexes.Add(_focusedSectionIndex);
            }
            else
            {
                for (int sectionIdx = 0; sectionIdx < Pv.SECTION_COUNT; sectionIdx++)
                {
                    if (IsSectionVisibleByRecipe(sectionIdx))
                    {
                        sectionIndexes.Add(sectionIdx);
                    }
                }
            }

            var labels = new List<double>();
            int labelRowIndex = 1;

            for (int i = 0; i < sectionIndexes.Count; i++)
            {
                AddRecipeRangeAxisY2(sectionIndexes[i], labels, ref labelRowIndex);
            }

            if (labelRowIndex > 1)
            {
                labels.Sort();

                for (int i = 0; i < labels.Count; i++)
                {
                    uiSeriesAxisY2.CustomLabels.Add(labels[i] - 20, labels[i] + 20, labels[i].ToString(), 0, LabelMarkStyle.None);
                }
            }

            uiSeriesAxisY2.LabelStyle.Enabled = labelRowIndex > 1;
            uiProfileChart.ChartAreas[0].InnerPlotPosition.Width = labelRowIndex > 1 ? 90f - labelRowIndex * 1.2f : 90f;
        }

        /// <summary>
        /// 2026-03-20 ssy 추가
        /// 
        /// 지정한 섹션 하나에 대한 Recipe 온도 범위 StripLine / 보조 라벨을 AxisY2에 추가
        /// 
        /// 주의:
        /// - RUT(2차 승온)는 옵션에 따라 상한이 Reflow Temp 하한을 따라가므로
        ///   무조건 400℃까지 채우면 안 된다.
        /// - RT(가열 시간)는 "220℃ 이상 유지 시간"처럼 단일 기준 온도를 의미하므로
        ///   전체 상단 영역을 채우는 대신 기준선만 표시한다.
        /// </summary>
        private void AddRecipeRangeAxisY2(int sectionIdx, List<double> labels, ref int labelRowIndex)
        {
            double min;
            double max;
            bool drawFilledBand;
            bool showUpperValueLabel;

            if (!TryGetRecipeRangeAxisY2Visual(sectionIdx, out min, out max, out drawFilledBand, out showUpperValueLabel))
            {
                return;
            }

            var stripLine = new StripLine();
            stripLine.BorderColor = colors2[sectionIdx];
            stripLine.BorderDashStyle = ChartDashStyle.Dash;
            stripLine.IntervalOffset = min;
            stripLine.TextLineAlignment = StringAlignment.Center;

            if (drawFilledBand && max > min)
            {
                stripLine.BackColor = Color.FromArgb(30, colors[sectionIdx]);
                stripLine.BorderWidth = 1;
                stripLine.StripWidth = max - min;
                uiSeriesAxisY2.CustomLabels.Add(min, max, RTPMsCustomPattern.RECIPENAME_SHORT_CUTS[sectionIdx], labelRowIndex, LabelMarkStyle.LineSideMark);
            }
            else
            {
                stripLine.BackColor = Color.Transparent;
                stripLine.BorderWidth = 2;
                stripLine.StripWidth = 0;
                uiSeriesAxisY2.CustomLabels.Add(min - 1, min + 1, RTPMsCustomPattern.RECIPENAME_SHORT_CUTS[sectionIdx], labelRowIndex, LabelMarkStyle.LineSideMark);
            }

            uiSeriesAxisY2.CustomLabels[labelRowIndex - 1].ForeColor = colors2[sectionIdx];
            labelRowIndex++;

            if (!labels.Contains(min))
            {
                labels.Add(min);
            }

            if (showUpperValueLabel && max > min && !labels.Contains(max))
            {
                labels.Add(max);
            }

            uiSeriesAxisY2.StripLines.Add(stripLine);
        }

        /// <summary>
        /// AxisY2에 표시할 Recipe 온도 범위의 실제 시각화 규칙을 계산한다.
        /// 
        /// 반환 규칙:
        /// - 일반 구간 : min~max 채움
        /// - RUT       : Reflow Temp 하한을 상한으로 쓰는 옵션이면 min~ReflowTemp
        /// - RT        : 단일 기준 온도선만 표시
        /// </summary>
        private bool TryGetRecipeRangeAxisY2Visual(int sectionIdx, out double min, out double max, out bool drawFilledBand, out bool showUpperValueLabel)
        {
            min = 0;
            max = 0;
            drawFilledBand = true;
            showUpperValueLabel = true;

            if (sectionIdx == (int)Pv.SECT6 && _main.UiRecipePage.GetUseSect5TempAsLowerBoundAtSect6())
            {
                return false;
            }

            var recipeTemps = _main.UiRecipePage.GetRecipeTemps();
            var temp0 = recipeTemps[sectionIdx, 0];
            var temp1 = recipeTemps[sectionIdx, 1];

            min = temp0 < temp1 ? temp0 : temp1;
            max = temp0 < temp1 ? temp1 : temp0;

            if (sectionIdx == (int)Pv.SECT3)
            {
                if (_main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3())
                {
                    max = recipeTemps[(int)Pv.SECT4, 0];
                }
                else if (_main.UiRecipePage.ChkRamp2UsePeakTemp())
                {
                    drawFilledBand = false;
                    max = min;
                    showUpperValueLabel = false;
                }
            }
            else if (sectionIdx == (int)Pv.SECT4)
            {
                min = recipeTemps[sectionIdx, 0];
                max = min;
                drawFilledBand = false;
                showUpperValueLabel = false;
            }

            if (max < min)
            {
                var temp = min;
                min = max;
                max = temp;
            }

            return true;
        }

        /// <summary>
        /// 2026-03-20 ssy 수정
        /// 
        /// 그리드 선택 포커스가 없으면 섹션 전체 표기, 있으면 선택된 섹션만 표기하도록 컬럼 표시 상태를 갱신
        /// </summary>
        private void SetVisibleColumnsView()
        {
            ApplyProfileGridColumnVisibility();
            EnsureProfileGridSelectedCellVisible();
            EnsureProfileGridCurrentCell();

            RefreshProfileFocusBySelectedCell();
            SetMainErrorStatus();

            uiProfileChart.Invalidate();
        }


        private void SetAxsiXMinimun()
        {
            decimal f = -_main.UiSettingPage.SensorPosition;
            decimal r = _main.UiSettingPage.ConveyorLength + f;

            uiSeriesAxisX1.Minimum = (double)(IsChartOptionChecked(0) ? f - START_OFFSET : 0);
            uiSeriesAxisX2.Minimum = uiSeriesAxisX1.Minimum;

            for (int i = uiSeriesAxisX1.CustomLabels.Count - 1; i >= 0; i--)
            {
                if (uiSeriesAxisX1.CustomLabels[i].RowIndex == 1)
                {
                    uiSeriesAxisX1.CustomLabels.RemoveAt(i);
                }
            }

            uiSeriesAxisX1.MajorGrid.Enabled = IsChartOptionChecked(0);
            uiSeriesAxisX1.MajorGrid.LineColor = GetGraphOptionColor(0);
            if (IsChartOptionChecked(0))
            {
                string text = "Front : " + f.ToString() + ", Rear : " + r.ToString() + ", Length : " + _main.UiSettingPage.ConveyorLength.ToString();
                if (!IsDistanceUnit)
                {
                    text = "Front : " + Math.Round(ConvertDistanceToTime(f), 1).ToString() + ", Rear : " + Math.Round(ConvertDistanceToTime(r), 1).ToString() + ", Length : " + Math.Round(ConvertDistanceToTime(_main.UiSettingPage.ConveyorLength), 1).ToString();
                    //AxisX.CustomLabels.Add(GetCustomLabel(text, GetTimeByDistance(f + 1), GetTimeByDistance(r - 1), GridTickTypes.None, 1, LabelMarkStyle.Box));
                    uiSeriesAxisX1.CustomLabels.Add(GetNewCustomLabel("", ConvertDistanceToTime(r), GridTickTypes.Gridline, 20, !IsDistanceUnit));
                    uiSeriesAxisX1.CustomLabels.Add(GetNewCustomLabel("", ConvertDistanceToTime(f), GridTickTypes.Gridline, 20, !IsDistanceUnit));
                }
                else
                {
                    uiSeriesAxisX1.CustomLabels.Add(GetNewCustomLabel("", r, GridTickTypes.Gridline, 20, !IsDistanceUnit));
                    uiSeriesAxisX1.CustomLabels.Add(GetNewCustomLabel("", f, GridTickTypes.Gridline, 20, !IsDistanceUnit));
                }
                uiSeriesAxisX1.CustomLabels.Add(GetNewCustomLabel(text, f + 1, r - 1, GridTickTypes.None, 1, LabelMarkStyle.Box));
            }
        }

        private void SetAxisYMaximum()
        {
            if (!uiRangeY.HasError)
            {
                uiSeriesAxisY1.Minimum = 0;
                uiSeriesAxisY2.Minimum = 0;
                uiSeriesAxisY1.Maximum = uiRangeY.GetFloat();
                uiSeriesAxisY2.Maximum = uiRangeY.GetFloat();
            }
        }

        private void SetSpecError(int spec)
        {
            Color c = spec == SPEC_OUT ? BACK_SPECOUT_COLOR : BACK_HIGHLIGHT_COLOR;
            isCaptureEnabled = false;
            if (!uiSpecInOutDisplay.BackColor.Equals(c))
            {
                if (_main.GetDualMain() != null)
                {
                    if (_main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS)
                    {
                        //main.GetDualMain().FrontSpecError(spec == SPEC_OUT);
                        _main.GetDualMain().IsSpecOut1 = spec == SPEC_OUT;
                    }
                    else
                    {
                        //main.GetDualMain().RearSpecError(spec == SPEC_OUT);
                        _main.GetDualMain().IsSpecOut2 = spec == SPEC_OUT;
                    }
                }
                else
                {
                    //main.SendSpecError(spec == SPEC_OUT);
                    _main.IsSpecOut = spec == SPEC_OUT;
                }
                isCaptureEnabled = true;
            }
            uiSpecInOutDisplay.BackColor = c;
            uiSpecInOutDisplay.Text = spec == READY ? "READY" : spec == SPEC_OUT ? "SPEC OUT" : "SPEC IN";
            if (_main.GetDualMain() != null)
            {
                if (_main.GetProgramType() == Program.DUAL_FRONT_PROGRAMS)
                {
                    _main.Socket_SendSpecInAndReady(spec);
                }
                else
                {
                    _main.GetOtherMain().Socket_SendSpecInAndReady(spec);
                }
            }
            else
            {
                _main.Socket_SendSpecInAndReady(spec);
            }

            ((RectangleAnnotation)uiProfileChart.Annotations[0]).BackColor = uiSpecInOutDisplay.BackColor;
            ((RectangleAnnotation)uiProfileChart.Annotations[0]).Text = uiSpecInOutDisplay.Text;

            if ((isCaptureEnabled || isReadyCapture) && spec == SPEC_OUT)
            {
                SaveCaptureImage();
            }
        }

        private void SendFDC1_SEN()
        {
            if (_main.UiTcSensorDataView != null)
            {
                if (_main.UiTcSensorDataView.SecsGemEnabled)
                {
                    string[] gemParams = new string[7];
                    /*
                    string gemRampToSoakTempPv = "0";
                    string gemRampToSoakSlopePv = "0";
                    string gemSoakTempPv = "0";
                    string gemRampToPeakTempPv = "0";
                    string gemRampToPeakSlopePv = "0";
                    string gemCoolingTempPv = "0";
                    string gemCoolingSlopePv = "0";
                     * */
                    string gemOutSensorTempPV = "0";
                    string gemReflowtime = "0";
                    string gemMaxtemp = "0";
                    string gemSoaktime = "0";
                    for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
                    {
                        if (IsProfileSensorEnabled(i))
                        {
                            DataGridViewRow row = uiGridProfileResults.Rows[i + Pv.CHANNEL_COUNT + 2];
                            try
                            {
                                gemParams[0] = row.Cells[1].FormattedValue.ToString();  // Ramp To Soak Temp
                                gemParams[1] = row.Cells[3].FormattedValue.ToString();  // Ramp to soak slope
                                gemParams[2] = row.Cells[6].FormattedValue.ToString();  // Soak temp
                                gemParams[3] = row.Cells[7].FormattedValue.ToString();  // Ramp to peak temp
                                gemParams[4] = row.Cells[9].FormattedValue.ToString();  // Ramp to peak slope
                                gemParams[5] = row.Cells[14].FormattedValue.ToString(); // Cooling temp
                                gemParams[6] = row.Cells[16].FormattedValue.ToString(); // Cooling Slope.
                                for (int j = 0; j < gemParams.Count(); j++)     // exception.
                                {
                                    if (gemParams[j] == Langs.RUN_PROFILE_SPEC_OVER_RANGE)
                                    {
                                        gemParams[j] = "0";
                                    }
                                }

                                gemSoaktime = row.Cells[4].FormattedValue.ToString();
                                gemReflowtime = row.Cells[10].FormattedValue.ToString();    // Dwell time.
                                gemMaxtemp = row.Cells[12].FormattedValue.ToString();
                                gemOutSensorTempPV = uiSeriesProfileTCs[i].Points.Last().YValues[0].ToString();
                            }
                            catch (System.InvalidOperationException)
                            {
                            }
                            break;
                        }
                    }
                    string ret = gemParams[0] + "," +
                                 gemParams[1] + "," +
                                 gemParams[2] + "," +
                                 gemParams[3] + "," +
                                 gemParams[4] + "," +
                                 gemParams[5] + "," +
                                 gemParams[6] + "," +
                                 gemOutSensorTempPV + "," +
                                 gemReflowtime + "," +
                                 gemMaxtemp + "," +
                                 gemSoaktime;
                    //Console.WriteLine(ret);

                    _main.Socket_SendMessage_ProfilerInfo(ret, _temperatures_rtpmSensors);
                    //Trace.WriteLine(ret);
                }
                _main.UiTcSensorDataView.UpdateFDC1_SEN();
                _main.UiTcSensorDataView.UpdateFDC2_SEN();
            }
            SendFDC1_RST();
            SendFDC1_RST_4Line();

            SendFDC2();

            SetRTPM_SVs();
            SetRTPM_CHs();
            SetRTPM_TCs();
        }

        private void SendFDC1_RST()
        {
            string ret = "";
            var ret1 = "";
            int count = 0;

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                if (IsTcEnabled(i))
                {
                    DataGridViewRow row = uiGridProfileResults.Rows[i + Pv.CHANNEL_COUNT + 2];
                    try
                    {
                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT1))
                        {
                            string v = row.Cells[3].FormattedValue.ToString();
                            try
                            {
                                Convert.ToDouble(v);
                            }
                            catch
                            {
                                v = "Inf";
                            }
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Max Rising Slope=" + v;
                            count++;
                        }
                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT2))
                        {
                            string v = row.Cells[4].FormattedValue.ToString();
                            try
                            {
                                Convert.ToDouble(v);
                            }
                            catch
                            {
                                v = "Inf";
                            }
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Soak Time=" + v;
                            count++;
                        }
                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT4))
                        {
                            string v = row.Cells[10].FormattedValue.ToString();
                            try
                            {
                                Convert.ToDouble(v);
                            }
                            catch
                            {
                                v = "Inf";
                            }
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Reflow Time=" + v;
                            count++;
                        }
                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT5))
                        {
                            string v = row.Cells[12].FormattedValue.ToString();
                            try
                            {
                                Convert.ToDouble(v);
                            }
                            catch
                            {
                                v = "Inf";
                            }
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Peak Temp=" + v;
                            count++;
                        }
                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT6))
                        {
                            string v = row.Cells[16].FormattedValue.ToString();
                            try
                            {
                                Convert.ToDouble(v);
                            }
                            catch
                            {
                                v = "Inf";
                            }
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Max Falling Slope=" + v;
                            count++;
                        }
                        //삼성전자 2라인 LSC 사양 업그레이드건.
                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT3))
                        {
                            string v = row.Cells[7].FormattedValue.ToString();
                            try
                            {
                                Convert.ToDouble(v);
                            }
                            catch
                            {
                                v = "Inf";
                            }
                            ret1 += $"TC{(i + 1)}_Soak_to_Dwell={v}\r\n";
                        }
                    }
                    catch (System.InvalidOperationException)
                    {
                    }
                }
            }
            //main.SendFDC1_RST(ret);
            StatusValues.Get().FDC1_RST = ret;
            StatusValues.Get().FDC1_SoakDwell = ret1;
        }

        private void SendFDC1_RST_4Line()
        {
            string ret = "";
            int count = 0;
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                if (IsTcEnabled(i))
                {
                    DataGridViewRow row = uiGridProfileResults.Rows[i + Pv.CHANNEL_COUNT + 2];
                    try
                    {
                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT1))
                        {
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Max Rising Slope=" + GetPwiValue(row, 3);
                            count++;
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Max Rising Slope PWI=" + GetLegacyRamp1Pwi(row, GetPwiValue(row, 2), "Inf");
                            count++;
                        }

                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT2))
                        {
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Soak Time=" + GetPwiValue(row, 4);
                            count++;
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Soak Time PWI=" + GetPwiValue(row, 5);
                            count++;
                        }

                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT4))
                        {
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Reflow Time=" + GetPwiValue(row, 10);
                            count++;
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Reflow Time PWI=" + GetPwiValue(row, 11);
                            count++;
                        }

                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT5))
                        {
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Peak Temp=" + GetPwiValue(row, 12);
                            count++;
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Peak Temp PWI=" + GetPwiValue(row, 13);
                            count++;
                        }

                        if (_main.UiRecipePage.IsRecipeItemEnabled((int)Pv.SECT6))
                        {
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Max Falling Slope=" + GetPwiValue(row, 16);
                            count++;
                            ret += (count != 0 ? "\r\n" : "") + "TC" + (i + 1) + " Max Falling Slope PWI=" + GetPwiValue(row, 15);
                            count++;
                        }
                    }
                    catch (System.InvalidOperationException)
                    {
                    }
                }
            }
            //main.SendFDC1_RST_4Line( ret );
            StatusValues.Get().FDC1_RST_4Line = ret;
        }

        private void SetMainErrorStatus()
        {
            bool specerror = false;
            double maxPWI = -double.MaxValue;
            string maxPWIString = "";
            int recipeindex = -1;
            int tcch = -1;
            double pwi = 0;
            int rowcount = 0;
            int pwicolumnIndex = 1;
            bool find = false;

            for (int row = 2; row < uiGridProfileResults.Rows.Count; row++)
            {
                if (uiGridProfileResults.Rows[row].Visible)
                {
                    rowcount++;

                    for (int j = 0; j < uiChkSectionSpecEnableds.Length; j++)
                    {
                        // [중요]
                        // 집중 보기(Focus View) 때문에 컬럼을 숨기더라도
                        // SPEC / PWI 판정은 "현재 화면에 보이는 컬럼" 기준이 아니라
                        // "레시피에서 활성화된 전체 섹션" 기준으로 계산해야 한다.
                        //
                        // 즉, 사용자가 SRT만 보고 있어도 다른 섹션에서 SPEC OUT이면
                        // 전체 상태는 그대로 SPEC OUT 이어야 한다.
                        if (!IsSectionVisibleByRecipe(j))
                        {
                            continue;
                        }

                        int[] startend = GetSectionColumnIndexRange(j);
                        pwicolumnIndex = startend[0] + 1;

                        if (uiGridProfileResults.Rows[row].Cells.Count > pwicolumnIndex)
                        {
                            var pwiCell = uiGridProfileResults.Rows[row].Cells[pwicolumnIndex];
                            if (pwiCell.Value != null)
                            {
                                if (!specerror && pwiCell.Style.BackColor == BACK_SPECOUT_COLOR)
                                {
                                    specerror = true;
                                }

                                string v = pwiCell.Value.ToString();
                                try
                                {
                                    pwi = Convert.ToDouble(v);
                                }
                                catch
                                {
                                    pwi = -double.MaxValue;
                                }

                                if (!find)
                                {
                                    if (pwi == -double.MaxValue)
                                    {
                                        maxPWI = -double.MaxValue;
                                        tcch = row;
                                        recipeindex = j;
                                        maxPWIString = v;
                                        find = true;
                                        if (specerror)
                                        {
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        if (maxPWI < Math.Abs(pwi))
                                        {
                                            maxPWI = Math.Abs(pwi);
                                            maxPWIString = pwi.ToString() + "%";
                                            tcch = row;
                                            recipeindex = j;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            int rowindex = tcch - 2;
            string name = "CH" + (rowindex + 1);
            if (rowindex >= Pv.CHANNEL_COUNT)
            {
                rowindex = rowindex % Pv.CHANNEL_COUNT;
                name = "TC" + (rowindex + 1);
            }

            SetSPCDisplay(recipeindex, name, maxPWIString);
            SetSpecError(specerror);

            if (rowcount == 0)
            {
                ClearAxis2();
                ClearHighLight();
            }
            else
            {
                EnsureProfileGridCurrentCell();
                //_selectedCellColumn = -1;
                OnDgvProfileResults_CellSelected();
            }
        }

        private void OnDgvProfileResults_CellSelected(int rowIndex = -1, int columnIndex = -1)
        {
            bool isShowRange = false;

            var selectedCell = GetActiveProfileCell(rowIndex, columnIndex);
            if (selectedCell == null)
            {
                ClearAnnotation();
                ClearAxis2();
                ClearHighLight();
                return;
            }

            ClearAnnotation();
            ClearAxis2();
            ClearHighLight();

            var sectionIndex = GetIndexFromStartEnd(selectedCell.ColumnIndex);

            if (sectionIndex >= 0)
            {
                var isHeaderSelection = selectedCell.RowIndex < 2;

                if (sectionIndex == (int)Pv.SECT5)
                {
                    SetHighLight(sectionIndex);

                    if (isHeaderSelection)
                    {
                        for (var t = 0; t < Pv.CHANNEL_COUNT; t++)
                        {
                            if (IsTcEnabled(t))
                            {
                                SetAnnotationMaxPointFromChart(t, uiSeriesProfileTCs[t], "TC");
                            }

                            if (IsChEnabled(t))
                            {
                                SetAnnotationMaxPointFromChart(t, uiSeriesProfileCHs[t], "CH");
                            }
                        }
                    }
                    else
                    {
                        var row = selectedCell.RowIndex - 2;

                        if (row >= Pv.CHANNEL_COUNT)
                        {
                            row = row % Pv.CHANNEL_COUNT;

                            if (IsTcEnabled(row))
                            {
                                SetAnnotationMaxPointFromChart(row, uiSeriesProfileTCs[row], "TC");
                            }
                        }
                        else
                        {
                            if (IsChEnabled(row))
                            {
                                SetAnnotationMaxPointFromChart(row, uiSeriesProfileCHs[row], "CH");
                            }
                        }
                    }
                }
                else
                {
                    SetRange(isHeaderSelection ? -1 : selectedCell.RowIndex - 2, sectionIndex);

                    var ll = Ranges[sectionIndex, 0];
                    var ul = Ranges[sectionIndex, 1];

                    if (ll >= 0 && ul > 0)
                    {
                        if (!_recipeRangeSelectionHorizontalOnly)
                        {
                            SetStripLine_SelectedSection(ll, ul, sectionIndex);
                            isShowRange = true;
                        }

                        SetHighLight(sectionIndex);
                    }
                }
            }
            else if (selectedCell.ColumnIndex == 0 && selectedCell.RowIndex > 1)
            {
                for (var sectionIdx = 0; sectionIdx < Pv.SECTION_COUNT; sectionIdx++)
                {
                    var sectionViewEnabled = uiChkSectionSpecEnableds[sectionIdx].Checked;
                    var sectionAnalyzingEnabled = _analyzer.GetSectionAnalyzingEnabled(sectionIdx);

                    if (!sectionViewEnabled || !sectionAnalyzingEnabled)
                    {
                        continue;
                    }

                    if (sectionIdx == (int)Pv.SECT5)
                    {
                        SetHighLight(sectionIdx);

                        if (selectedCell.RowIndex <= Pv.CHANNEL_COUNT + 1)
                        {
                            var seriesIndex = selectedCell.RowIndex - 2;
                            if (seriesIndex >= 0 && seriesIndex < Pv.CHANNEL_COUNT && IsChEnabled(seriesIndex))
                            {
                                SetAnnotationMaxPointFromChart(seriesIndex, uiSeriesProfileCHs[seriesIndex], "CH");
                            }
                        }
                        else
                        {
                            var seriesIndex = selectedCell.RowIndex - 11;
                            if (seriesIndex >= 0 && seriesIndex < Pv.CHANNEL_COUNT && IsTcEnabled(seriesIndex))
                            {
                                SetAnnotationMaxPointFromChart(seriesIndex, uiSeriesProfileTCs[seriesIndex], "TC");
                            }
                        }
                    }
                    else
                    {
                        SetRangeTitle(selectedCell.RowIndex - 2);

                        var ll = Ranges[sectionIdx, 0];
                        var ul = Ranges[sectionIdx, 1];

                        if (ll >= 0 && ul > 0)
                        {
                            if (!_recipeRangeSelectionHorizontalOnly)
                            {
                                SetStripLine_SelectedSection(ll, ul, sectionIdx);
                                uiSeriesAxisX2.Enabled = AxisEnabled.True;
                                isShowRange = true;
                            }

                            SetHighLight(sectionIdx);
                        }
                    }
                }
            }

            if (!isShowRange && uiSeriesAxisX2.Enabled == AxisEnabled.True)
            {
                ClearAxis2();
            }
        }


        private void SetStripLine_SelectedSection(double LL, double UL, int sectionIndex)
        {
            var title = _analyzer.GetSectionItemTitle()[sectionIndex, 1];
            var stripLine = new StripLine()
            {
                BackColor = colors[sectionIndex],
                BorderColor = colors2[sectionIndex],
                ForeColor = colors2[sectionIndex],

                IntervalOffset = LL,

                Font = new Font("맑은 고딕", 10F, FontStyle.Bold, GraphicsUnit.Point, 0),
                Text = title.Replace("(", " ").Replace(")", " "),
                TextAlignment = StringAlignment.Center,
                TextOrientation = TextOrientation.Stacked,

                StripWidth = UL - LL,
            };

            uiSeriesAxisX2.StripLines.Add(stripLine);

            SetHighLight(sectionIndex);

            uiSeriesAxisX2.Enabled = AxisEnabled.True;
            _selectedCellColumn = sectionIndex;
        }

        private void SetAnnotationMaxPointFromChart(int seriesIndex, Series series, string name)
        {

            if (series != null && series.Points.Count > 0)
            {
                DataPoint maxdp = series.Points.FindMaxByValue();
                if (!maxdp.IsEmpty && maxdp.YValues[0] > 0)
                {
                    CalloutAnnotation ann = new CalloutAnnotation();
                    name = name + " " + (seriesIndex + 1);
                    ann.Text = name + " Max Temp [" + Math.Round(maxdp.YValues[0], 2) + "℃]";
                    ann.Name = name;
                    ann.AnchorDataPoint = maxdp;
                    ann.BackColor = Color.FromArgb(50, series.Color);
                    ann.ForeColor = !isWhiteBackgroundChart ? Color.White : Color.Black;
                    ann.LineColor = !isWhiteBackgroundChart ? Color.White : Color.Black;

                    ann.Font = new System.Drawing.Font("Tahoma", 8, FontStyle.Bold);
                    //ann.AllowMoving = true;
                    ann.SmartLabelStyle.Enabled = true;
                    ann.SmartLabelStyle.IsOverlappedHidden = false;
                    ann.Visible = true;
                    //ann.Visible = series.Color != Color.Transparent;
                    bool containsAnnotation = false;
                    foreach (Annotation a in uiProfileChart.Annotations)
                    {
                        if (a.Name.Equals(ann.Name))
                        {
                            containsAnnotation = true;
                        }
                    }

                    if (!containsAnnotation)
                    {
                        uiProfileChart.Annotations.Add(ann);
                    }
                }
            }
        }

        private void ClearAxis2()
        {
            //AxisX2.CustomLabels.Clear();
            uiSeriesAxisX2.StripLines.Clear();

            var zoneGridVisible = IsChartOptionChecked(4);
            var keepVerticalSelection = !_recipeRangeSelectionHorizontalOnly && uiSeriesAxisX2.StripLines.Count > 0;

            uiSeriesAxisX2.Enabled = (zoneGridVisible || keepVerticalSelection) ? AxisEnabled.True : AxisEnabled.False;
            uiSeriesAxisX2.LabelStyle.Enabled = zoneGridVisible;
            uiSeriesAxisX2.MajorTickMark.Enabled = zoneGridVisible;
        }

        private void ClearAnnotation()
        {
            for (int i = uiProfileChart.Annotations.Count - 1; i >= 1; i--)
            {
                if (!IsTSMRealAnnotation(uiProfileChart.Annotations[i]))
                {
                    uiProfileChart.Annotations.RemoveAt(i);
                }
            }
        }

        private void SetHighLight(int index)
        {
            var rowTemp = uiGridProfileResults.Rows[0];
            var rowTime = uiGridProfileResults.Rows[1];
            var range = GetSectionColumnIndexRange(index);

            for (int i = range[0]; i <= range[1]; i++)
            {
                rowTemp.Cells[i].Style.BackColor = BACK_HIGHLIGHT_COLOR;
                rowTime.Cells[i].Style.BackColor = BACK_HIGHLIGHT_COLOR;
            }
        }

        private void ClearHighLight()
        {
            var rowTemp = uiGridProfileResults.Rows[0];
            var rowTime = uiGridProfileResults.Rows[1];

            for (int i = 0; i < rowTemp.Cells.Count; i++)
            {
                rowTemp.Cells[i].Style.BackColor = BACK_OK_COLOR;
                rowTime.Cells[i].Style.BackColor = BACK_OK_COLOR;
                //dataGridView1.Columns[i].HeaderCell.Style.BackColor = BACK_OK_HEADER_COLOR;
            }
        }

        private void RedrawRtpmSensorGraph()
        {
            bool IsViewSensor = IsChartOptionChecked(5);
            Color sensorColor = GetGraphOptionColor(5);
            bool IsViewTemp = IsChartOptionChecked(6);
            Color tempColor = GetGraphOptionColor(6);
            uiSeriesTcSensorTemperatures.Color = IsViewSensor ? sensorColor : Color.Transparent;
            uiSeriesTcSensorTemperatures.IsValueShownAsLabel = IsViewSensor;
            uiSeriesTcSensorTemperatures.LabelForeColor = IsViewTemp ? tempColor : Color.Transparent;
            uiSeriesTcSensorTemperatures.SmartLabelStyle.Enabled = IsViewTemp;
            uiSeriesTcSensorTemperatures.SmartLabelStyle.MovingDirection = LabelAlignmentStyles.TopLeft;
            uiSeriesTcSensorTemperatures.MarkerStyle = IsViewTemp ? MarkerStyle.Diamond : MarkerStyle.None;
            uiSeriesTcSensorTemperatures.MarkerColor = IsViewSensor && IsViewTemp ? tempColor : Color.Transparent;
        }

        private void RedrawRtpmSensorBasisGraph()
        {
            var IsViewSensor = IsChartOptionChecked(7);
            var sensorColor = GetGraphOptionColor(7);
            var IsViewTemp = IsChartOptionChecked(8);
            var tempColor = GetGraphOptionColor(8);

            uiSeriesRefRtpmSensorTemperatures.Color = IsViewSensor ? sensorColor : Color.Transparent;
            uiSeriesRefRtpmSensorTemperatures.IsValueShownAsLabel = IsViewSensor;
            uiSeriesRefRtpmSensorTemperatures.LabelForeColor = IsViewTemp ? tempColor : Color.Transparent;
            uiSeriesRefRtpmSensorTemperatures.SmartLabelStyle.Enabled = IsViewTemp;
            uiSeriesRefRtpmSensorTemperatures.SmartLabelStyle.MovingDirection = LabelAlignmentStyles.BottomRight;
            uiSeriesRefRtpmSensorTemperatures.MarkerStyle = IsViewTemp ? MarkerStyle.Diamond : MarkerStyle.None;
            uiSeriesRefRtpmSensorTemperatures.MarkerColor = IsViewSensor && IsViewTemp ? tempColor : Color.Transparent;
        }

        private void RedrawProfileSensorGraph(int i)
        {
            var enabled = IsTcEnabled(i);

            uiSeriesProfileTCs[i].Color = enabled ? GetColorOfProfileSensorGraph(i) : Color.Transparent;

            uiGridProfileResults.Rows[i + Pv.CHANNEL_COUNT + 2].Visible = enabled;

            SetMainErrorStatus();
        }

        private void RedrawProfileSensorBasisGraph(int i)
        {
            uiSeriesProfileCHs[i].Color = IsChEnabled(i) ?
                GetColorOfProfileSensorBasisGraph(i) :
                Color.Transparent;

            uiGridProfileResults.Rows[i + 2].Visible = IsChEnabled(i);

            SetMainErrorStatus();
        }

        private void CloneCalibrationDatas()
        {
            RTPMsCustomPattern recipe = _main.Recipe;

            oldSensorStandardTemps = recipe.GetRefRtpmSensorTemps().ConvertAll(x => x);
            oldSamplingTime = recipe.SetSamplingTime;
            oldCalibrationStartTime = recipe.SetCalibrationStartTime;

            if (_oldCalibartionDatas == null)
            {
                _oldCalibartionDatas = new List<double>[Pv.CHANNEL_COUNT];
            }

            for (int i = 0; i < _oldCalibartionDatas.Length; i++)
            {
                if (_oldCalibartionDatas[i] == null)
                {
                    _oldCalibartionDatas[i] = new List<double>();
                }
                else
                {
                    _oldCalibartionDatas[i].Clear();
                }
                if (recipe.GetProfileChData(i) != null)
                {
                    _oldCalibartionDatas[i] = recipe.GetProfileChData(i).ConvertAll(x => x);
                }
            }
        }

        private void ApplyProfileData(List<double>[] profileData, double samplingTime, double startSensorTime, string selectedFileName)
        {
            RTPMsCustomPattern recipe = _main.Recipe;

            // 2026-04-25 ssy: 프로파일 가져오기 = 이 시점이 기준
            // 센서가 0이든 뭐든 그 값이 기준 → 기준 = 센서 → 보정 = 0 → TC = CH
            var sensorCount = _main.UiSettingPage.SensorNumber;

            // 센서 개수 패딩
            while (_temperatures_rtpmSensors.Count < sensorCount)
                _temperatures_rtpmSensors.Add(0);
            while (_distances_rtpmSensors.Count < sensorCount)
                _distances_rtpmSensors.Add(_main.Cfg.GetDistanceTCFromFirstTC(_distances_rtpmSensors.Count));

            // force=true: 센서 전부 0이어도 기준으로 세팅 (체크박스 표시를 위해)
            SetSensorStandardTemps(_temperatures_rtpmSensors, true);

            if (profileData != null)
            {
                CheckCalibrationDataLength(profileData);
                for (int i = 0; i < profileData.Length; i++)
                {
                    recipe.SetCalibrationDatas(i, profileData[i]);
                    if (profileData[i] != null && profileData[i].Count > 0 && i < recipe.SetViewCHChannel.Length)
                    {
                        recipe.SetViewCHChannel[i] = true;
                    }
                }
            }

            Sv.Get.SamplingTime = recipe.SetSamplingTime = samplingTime;
            Sv.Get.CalibrationStartTime = recipe.SetCalibrationStartTime = startSensorTime;
            Sv.Set();

            if (_main.Cfg.ProfileType == ProfileType.KIC2 && profileData != null)
            {
                int sampleCount = profileData.Where(values => values != null).Select(values => values.Count).DefaultIfEmpty(0).Max();
                double duration = Math.Max(0, sampleCount - 1) * samplingTime;
                double graphSpeed = _main.UiRecipePage.GetConveyorSpeed();
                Debugs.Get.RTPM.Info(string.Format(System.Globalization.CultureInfo.InvariantCulture,
                    "[KIC 그래프 적용] 파일={0}, 레시피={1}, 샘플={2}, 간격={3:0.######} sec, "
                    + "시간 폭={4:0.######} sec, 그래프 속도={5:0.######} cm/min, 저장된 레시피 속도={6:0.######} cm/min, "
                    + "MMI 표시 속도={7:0.######} cm/min, 거리 폭={8:0.######} mm, Sync[MMI]={9}",
                    selectedFileName, _main.JobName, sampleCount, samplingTime, duration, graphSpeed,
                    recipe.SetCVSpeed, ConveyorSpeed, duration * graphSpeed / 6d, uiRecipeSyncEnabled.Checked));
            }

            SetCalibrationDataAndEnabled(true, true);

            ShowEditDialog(true, selectedFileName == null ? _main.JobName : Path.GetFileNameWithoutExtension(selectedFileName));
        }

        private void SetSensorStandardTemps(List<double> temps)
        {
            SetSensorStandardTemps(temps, false);
        }

        /// <summary>
        /// 2026-04-25 ssy: force=true이면 전부 0이어도 기준 온도 세팅
        /// </summary>
        private void SetSensorStandardTemps(List<double> temps, bool force)
        {
            _main.Recipe.SetSensorStandardTemps(temps, force);
            List<double> v = temps;
            uiGridSensorTemperatureDifferences.Rows.Clear();
            if (v != null && v.Count == _main.UiSettingPage.SensorNumber)
            {
                for (int i = 0; i < v.Count; i++)
                {
                    uiGridSensorTemperatureDifferences.Rows.Add();
                    uiGridSensorTemperatureDifferences.Rows[i].Resizable = DataGridViewTriState.False;
                    uiGridSensorTemperatureDifferences.Rows[i].Cells[0].Value = i + 1 + "";
                    uiGridSensorTemperatureDifferences.Rows[i].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    uiGridSensorTemperatureDifferences.Rows[i].Cells[1].Value = v[i] + "º";
                    uiGridSensorTemperatureDifferences.Rows[i].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    uiGridSensorTemperatureDifferences.Rows[i].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    uiGridSensorTemperatureDifferences.Rows[i].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;

                    SetDifference_UiGridSensorTemperatureDifferences(i, (double)v[i]);
                }
            }
        }

        private void addLists(List<double> list, string v)
        {
            int index = v.IndexOf("-");
            if (index >= 0)
            {
                double lcl = 0;
                double ucl = 0;
                try
                {
                    lcl = Convert.ToDouble(v.Substring(0, index));
                    ucl = Convert.ToDouble(v.Substring(index + 1, v.Length - index - 1));
                }
                catch (Exception)
                {
                }
                list.Add(ucl);
                list.Add(lcl);
            }
            else
            {
                double v1 = Convert.ToDouble(v);
                list.Add(v1);
                list.Add(v1);
            }
        }

        private void GraphPrint()
        {
            int markerSize = uiSeriesTcSensorTemperatures != null ? uiSeriesTcSensorTemperatures.MarkerSize : 1;
            int markerSize1 = uiSeriesRefRtpmSensorTemperatures != null ? uiSeriesRefRtpmSensorTemperatures.MarkerSize : 1;
            int markerSize2 = uiSeriesZone != null ? uiSeriesZone.MarkerSize : 1;
            uiProfileChart.Printing.PrintDocument = new System.Drawing.Printing.PrintDocument();
            if (uiSeriesTcSensorTemperatures != null)
            {
                uiSeriesTcSensorTemperatures.MarkerSize = 1;
            }
            if (uiSeriesRefRtpmSensorTemperatures != null)
            {
                uiSeriesRefRtpmSensorTemperatures.MarkerSize = 1;
            }
            if (uiSeriesZone != null)
            {
                uiSeriesZone.MarkerSize = 1;
            }
            uiProfileChart.Printing.PrintDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.uiProfileChart_PrintPage);
            uiProfileChart.Printing.PageSetup();
            uiProfileChart.Printing.PrintPreview();
            if (uiSeriesTcSensorTemperatures != null)
            {
                uiSeriesTcSensorTemperatures.MarkerSize = markerSize;
            }
            if (uiSeriesRefRtpmSensorTemperatures != null)
            {
                uiSeriesRefRtpmSensorTemperatures.MarkerSize = markerSize1;
            }
            if (uiSeriesZone != null)
            {
                uiSeriesZone.MarkerSize = markerSize2;
            }
            //      SensorSeries.MarkerSize = 5;
        }

        private void ApplyChartInnerGridStyle()
        {
            if (uiProfileChart == null || uiProfileChart.ChartAreas.Count == 0)
            {
                return;
            }

            var axisY = uiProfileChart.ChartAreas[0].AxisY;

            axisY.MajorGrid.Enabled = true;
            axisY.MajorGrid.LineDashStyle = ChartDashStyle.Dot;
            axisY.MajorGrid.LineWidth = 1;
            axisY.MajorGrid.LineColor = isWhiteBackgroundChart
                ? Color.Gainsboro
                : Color.FromArgb(90, 90, 90);

            axisY.MinorGrid.Enabled = false;
        }

        private void SetChartBackgroundColor(bool white)
        {
            isWhiteBackgroundChart = white;

            ChartArea ca = uiProfileChart.ChartAreas[0];
            ca.AxisX.LineColor = white ? Color.Black : Color.White;
            ca.AxisX.MajorTickMark.LineColor = white ? Color.Black : Color.White;
            ca.AxisX.MinorGrid.LineColor = white ? Color.Black : Color.White;
            ca.AxisX.MinorTickMark.LineColor = white ? Color.Black : Color.White;
            ca.AxisX2.LineColor = white ? Color.Black : Color.White;

            ca.AxisY.LineColor = white ? Color.Black : Color.White;
            ApplyChartInnerGridStyle();
            ca.AxisY.MajorTickMark.LineColor = white ? Color.Black : Color.White;
            ca.AxisY.MinorTickMark.LineColor = white ? Color.Black : Color.White;
            ca.AxisY2.LineColor = white ? Color.Black : Color.White;

            ca.AxisX.LabelStyle.ForeColor = white ? Color.Black : Color.White;
            ca.AxisY.LabelStyle.ForeColor = white ? Color.Black : Color.White;

            ca.AxisX2.LabelStyle.ForeColor = white ? Color.Black : Color.White;
            ca.AxisY2.LabelStyle.ForeColor = white ? Color.Black : Color.White;

            dgvGraphOptions.Rows[3].Cells[2].Style.ForeColor = white ? Color.Black : Color.Yellow;

            uiSeriesTcSensorTemperatures.SmartLabelStyle.CalloutLineColor = white ? Color.Black : Color.White;
            uiSeriesRefRtpmSensorTemperatures.SmartLabelStyle.CalloutLineColor = white ? Color.Black : Color.White;
            ca.BackColor = white ? SystemColors.Menu : System.Drawing.Color.Black; // System.Drawing.SystemColors.Menu;
            uiProfileChart.BackColor = white ? Color.Transparent : System.Drawing.Color.DarkGray;

            if (IsChartOptionChecked(2))
            {
                ReDrawZoneSerise();
            }
            uiBackgroundColorSwitchButton.Image = !white ?
                global::RTPM.Properties.Resources.whiteBackColor :
                global::RTPM.Properties.Resources.blackBackColor;
        }

        private static void CheckCalibrationDataLength(List<double>[] calibrationDatas)
        {
            if (calibrationDatas != null)
            {
                int min = int.MaxValue;
                bool difftotoalcount = false;

                for (int i = 0; i < calibrationDatas.Length; i++)
                {
                    if (calibrationDatas[i] != null && calibrationDatas[i].Count > 0)
                    {
                        if (min > calibrationDatas[i].Count)
                        {
                            if (calibrationDatas[i].Count != int.MaxValue)
                            {
                                difftotoalcount = true;
                            }
                            min = calibrationDatas[i].Count;
                        }
                    }
                }

                if (difftotoalcount)
                {
                    for (int i = 0; i < calibrationDatas.Length; i++)
                    {
                        if (calibrationDatas[i] != null && calibrationDatas[i].Count > 0)
                        {
                            for (int j = calibrationDatas[i].Count - 1; j >= 0; j--)
                            {
                                if (j >= min)
                                {
                                    calibrationDatas[i].RemoveAt(j);
                                }
                            }
                        }
                    }
                }
            }
        }

        public void UpdateChartReversed(bool isReversed)
        {
            if (PREF.Get().IsChartReversed)
            {
                if (uiSeriesAxisX1 != null) uiSeriesAxisX1.IsReversed = true;
                if (uiSeriesAxisX2 != null) uiSeriesAxisX2.IsReversed = true;
            }
            else
            {
                if (uiSeriesAxisX1 != null) uiSeriesAxisX1.IsReversed = false;
                if (uiSeriesAxisX2 != null) uiSeriesAxisX2.IsReversed = false;
            }

            uiProfileViewer?.UpdateChartReversed(isReversed);
        }

        private void InitializeTsmRealProfileTimer()
        {
            tsmRealProfileTimer = new Timer();
            tsmRealProfileTimer.Interval = 100;
            tsmRealProfileTimer.Enabled = false;
            tsmRealProfileTimer.Tick += new EventHandler(TsmRealProfileTimer_Tick);
        }

        private void StopTsmRealProfile()
        {
            RemoveAnnotationOfTsmRealProfile();

            if (_calibrationState == CALIBRATION_READY)
            {
                _calibrationState = CALIBRATION_NA;
                tsmRealProfileTimer.Enabled = false;
            }
            else if (_calibrationState == CALIBRATION_START)
            {
                _calibrationState = CALIBRATION_NA;
                tsmRealProfileTimer.Enabled = false;

                SetSensorOptionGridDataInRecipe(_main.Recipe);

                var profileData = new List<double>[_main.Recipe.GetProfileChDataAll().Length];

                for (int i = 0; i < profileData.Length; i++)
                {
                    profileData[i] = _main.Recipe.GetProfileChData(i) == null ?
                        new List<double>() :
                        _main.Recipe.GetProfileChData(i).ConvertAll(x => x);
                }

                ApplyProfileData(profileData, 0.5d, (double)-ConvertDistanceToTime(_main.UiSettingPage.SensorPosition), null);
            }

            InitializeProfileStartButtonText();

            SetMainErrorStatus();
        }

        private void RemoveAnnotationOfTsmRealProfile()
        {
            for (int i = uiProfileChart.Annotations.Count - 1; i >= 1; i--)
            {
                if (IsTSMRealAnnotation(uiProfileChart.Annotations[i]))
                {
                    uiProfileChart.Annotations.RemoveAt(i);
                }
            }
        }

        private bool IsTSMRealAnnotation(Annotation an)
        {
            for (int i = 0; i < TCAnnotation.Length; i++)
            {
                if (TCAnnotation[i] != null)
                {
                    if (TCAnnotation[i].Equals(an))
                    {
                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            return false;
        }

        protected void TsmRealProfileTimer_Tick(object sender, EventArgs e)
        {
            tesRealTimeTickSec = (int)DateTime.Now.Subtract(tsmRealStartDateTime).TotalMilliseconds / 100;
            if (!isTsmRealProfileStarted)
            {
                _tsmRealCheckTime = 0;

                tsmRealSecondaryCheckCountBySec = 0;

                for (int i = 0; i < _main.Cfg.SetTSMRealTCCount; i++)
                {
                    GridCHTCViewVisible(i, true, false, i <= 2);
                }
                initTCRecipeRanges();

                for (int row = 1; row < uiGridProfileResults.Rows.Count; row++)
                {
                    if (uiGridProfileResults.Rows[row].Visible)
                    {

                        for (int col = 1; col < uiGridProfileResults.Rows[row].Cells.Count; col++)
                        {
                            if (uiGridProfileResults.Rows[row].Cells[col].Visible)
                            {
                                uiGridProfileResults.Rows[row].Cells[col].Style.BackColor = BACK_OK_COLOR;
                                uiGridProfileResults.Rows[row].Cells[col].Style.ForeColor = FORE_OK_COLOR;
                            }
                        }
                    }
                }
                isTsmRealProfileStarted = true;
                tsmRealChangeSec = tesRealTimeTickSec / 10;
            }

            if (isTsmRealProfileStarted)
            {
                if (tesRealTimeTickSec % 5 == 0)
                {
                    if (tsmRealSecondaryCheckCountBySec < 2)
                    {
                        double dist = _tsmRealCheckTime * (ConveyorSpeedByPcbDraw / 60d);
                        if (!AddTsmRealProfileData(dist))
                        {
                            StopTsmRealProfile();
                        }
                        _tsmRealCheckTime += 0.5d;
                        tsmRealSecondaryCheckCountBySec++;
                    }
                }
                if (tesRealTimeTickSec / 10 != tsmRealChangeSec)
                {
                    tsmRealChangeSec = tesRealTimeTickSec / 10;
                    if (tsmRealSecondaryCheckCountBySec < 2)
                    {
                        for (int ii = tsmRealSecondaryCheckCountBySec; ii < 2; ii++)
                        {
                            double dist = _tsmRealCheckTime * ((double)ConveyorSpeedByPcbDraw / 60d);
                            if (!AddTsmRealProfileData(dist))
                            {
                                StopTsmRealProfile();
                            }
                            _tsmRealCheckTime += 0.5d;
                        }
                    }
                    tsmRealSecondaryCheckCountBySec = 0;
                }
            }
        }

        private bool AddTsmRealProfileData(double dist1)
        {
            bool added = false;

            for (int channel = 0; channel < _main.Cfg.SetTSMRealTCCount; channel++)
            {
                double dist = dist1 - _main.Cfg.SetTSMRealDistanceTCandTCs[channel];

                if (dist >= 0 && dist <= _main.UiSettingPage.ConveyorLength)
                {
                    added = true;
                    dist -= _main.UiSettingPage.SensorPosition;

                    double temp = _main.UiTcSensorDataView.GetTsmRealProfileTemp(channel);

                    _main.Recipe.AddCalibrationDatas(channel, temp);

                    uiSeriesProfileCHs[channel].Points.AddXY(dist, temp);
                    uiSeriesProfileTCs[channel].Points.AddXY(dist, temp);

                    SetTsmRealProfileAnnotation(channel, temp);

                    var graph = uiSeriesProfileCHs[channel];
                    var count = graph.Points.Count;

                    if (count > 2)
                    {
                        var checkagain = _checkagainTC_TSMReal[channel];
                        var recipeRangeChanges = _recipeRangeChangesTC_TSMReal[channel];
                        var recipeTempLimits = _recipeTemps_TSMReal[channel];
                        var recipeTimeLimits = _recipeTimes_TSMReal[channel];

                        var preTemp = graph.Points[count - 3].YValues[0];
                        var nowTemp = graph.Points[count - 2].YValues[0];
                        var newTemp = graph.Points[count - 1].YValues[0];
                        var nowTime = graph.Points[count - 2].XValue;
                        var peakTemp = graph.Points.FindMaxByValue().YValues[0];

                        SetTSMRealRangeRangeValue(checkagain, recipeTempLimits, recipeTimeLimits, recipeRangeChanges, preTemp, nowTemp, newTemp, nowTime, peakTemp);

                        for (int section = 0; section < recipeTimeLimits.GetLength(0); section++)
                        {
                            var min = _chTcLowerLimitDistances[channel, section] = recipeTimeLimits[section, 0];
                            var max = _chTcUpperLimitDistances[channel, section] = recipeTimeLimits[section, 1];
                            var chPeak = graph.Points.FindMaxByValue().YValues[0];

                            ComputeProfileResults($"CH {channel + 1}[{temp}℃]", channel, section, min, max, chPeak, true);

                            if (IsChEnabled(channel) && min > -1 && max > -1)
                            {
                                Ranges[section, 0] = min < Ranges[section, 0] ? min : Ranges[section, 0];//min
                                Ranges[section, 1] = max > Ranges[section, 1] ? max : Ranges[section, 1];//max
                            }
                        }
                    }

                }
            }
            return added;
        }

        private void SetTsmRealProfileAnnotation(int index, double temp)
        {
            if (TCAnnotation[index] == null)
            {
                TCAnnotation[index] = new CalloutAnnotation();
                TCAnnotation[index].BackColor = Color.FromArgb(50, uiSeriesProfileCHs[index].Color);
                TCAnnotation[index].Font = new Font("Tahoma", 8, FontStyle.Bold);
                TCAnnotation[index].SmartLabelStyle.Enabled = true;
                TCAnnotation[index].SmartLabelStyle.IsOverlappedHidden = false;
            }

            if (!uiProfileChart.Annotations.Contains(TCAnnotation[index]))
            {
                uiProfileChart.Annotations.Add(TCAnnotation[index]);
            }

            TCAnnotation[index].Visible = IsChEnabled(index);
            TCAnnotation[index].Text = "CH" + (index + 1) + "[" + temp + "℃]";
            TCAnnotation[index].AnchorDataPoint = uiSeriesProfileCHs[index].Points.Last();
        }

        private void SetTSMRealRangeRangeValue(bool[] checkagain, double[,] recipeTemps, double[,] recipeTimes, bool[] recipeRangeChanges, double oldTemp, double nowTemp, double newTemp, double time, double peakTemp)
        {
            var minMaxTemps = _main.UiRecipePage.GetRecipeTemps();

            for (int j = 0; j < minMaxTemps.GetLength(0); j++)
            {
                var isReflowTemp = j == Pv.SECT4 || (_main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3() && j == Pv.SECT3);
                var isCoolDown = j == Pv.SECT6;

                var min = (double)minMaxTemps[j, 0];
                var max = (double)minMaxTemps[j, 1];

                if (isCoolDown && _main.UiRecipePage.GetUseSect5TempAsLowerBoundAtSect6())
                {
                    if (peakTemp > max)
                    {
                        min = peakTemp;
                    }
                }

                bool isBoundaryFound = false;

                if (isCoolDown || !recipeRangeChanges[j])
                {
                    if (nowTemp == min)
                    {
                        isBoundaryFound = true;
                    }
                    else if (isCoolDown && (newTemp <= min && oldTemp > min))
                    {
                        isBoundaryFound = true;
                    }
                    else if (oldTemp <= min && newTemp > min)
                    {
                        isBoundaryFound = true;
                    }
                    if (isBoundaryFound)
                    {
                        recipeTemps[j, 0] = time;
                        recipeRangeChanges[j] = true;
                    }
                }

                if (!isBoundaryFound && recipeRangeChanges[j])
                {
                    isBoundaryFound = false;
                    if (nowTemp == max)
                    {
                        isBoundaryFound = true;
                    }
                    else if ((isCoolDown || isReflowTemp) && (newTemp <= max && oldTemp > max))
                    {
                        isBoundaryFound = true;
                    }
                    else if (oldTemp < max && newTemp >= max)
                    {
                        isBoundaryFound = true;
                    }
                    if (isBoundaryFound)
                    {
                        recipeTemps[j, 1] = time;
                        checkagain[j] = true;
                    }
                }
                if (!isBoundaryFound && checkagain[j])
                {

                    recipeTimes[j, 0] = recipeTemps[j, 0];
                    recipeTimes[j, 1] = recipeTemps[j, 1];
                    if (!isReflowTemp)
                    {
                        recipeRangeChanges[j] = false;
                    }
                    checkagain[j] = false;
                }
            }
        }

        public void SaveSPC()
        {
            this.BeginInvoke(new SaveSPCData(SaveSPCInvoke));
        }

        public void NotifyRamp1CriterionChanged()
        {
            // 판정 단위가 바뀌면 이전 단위의 통계와 섞이지 않도록 초기화한다.
            initSPCs();
        }

        private void initSPCs()
        {
            for (int i = 0; i < SpcLCL.Length; i++)
            {
                SpcLCL[i] = 0;
                SpcNominal[i] = 0;
                SpcUCL[i] = 0;
                SpcAVG[i] = 0;
                SpcStdDev[i] = 0;
            }
            for (int i = 0; i < sqlVals.Length; i++)
            {
                sqlVals[i] = 0;
            }
            PcbCount = 0;
        }

        public void SaveSPCInvoke()
        {
            Debugs.Get.RTPM.Info("통계 데이터를 저장합니다.");
            try
            {
                int tcindex = _main.UiLogPage.GetSelectedIndex_uiCmbSpcChannel();

                if (IsProfileSensorEnabled(tcindex))
                {
                    int row = Pv.CHANNEL_COUNT + tcindex + 2;
                    SQLManager manager = _main.GetSQLManager();
                    if (manager != null)
                    {
                        var savingSpcData = new List<double>();

                        for (int indexOfSection = 0; indexOfSection < Pv.SECTION_COUNT; indexOfSection++)
                        {
                            int[] start = GetSectionColumnIndexRange(indexOfSection);

                            // 레시피의 각 섹션의 스펙 범위를 추가한다.
                            if (indexOfSection == Pv.SECT1 || indexOfSection == Pv.SECT3 || indexOfSection == Pv.SECT6)
                            {
                                savingSpcData.Add(_main.UiRecipePage.GetRecipeTimes()[indexOfSection, 0]);
                                savingSpcData.Add(_main.UiRecipePage.GetRecipeTimes()[indexOfSection, 1]);
                            }
                            else if (indexOfSection == Pv.SECT2 || indexOfSection == Pv.SECT4)
                            {
                                addLists(savingSpcData, uiGridProfileResults.Rows[1].Cells[start[0]].Value.ToString());
                            }
                            else if (indexOfSection == Pv.SECT5)
                            {
                                addLists(savingSpcData, uiGridProfileResults.Rows[0].Cells[start[0]].Value.ToString());
                            }

                            double lcl = savingSpcData[savingSpcData.Count - 2];
                            double ucl = savingSpcData[savingSpcData.Count - 1];
                            double time = 0d;
                            double pwi = 0d;
                            double celsiusPerSecond = 0d;

                            // 레시피의 스펙의 시간과 pwi를 추가한다.
                            if ((indexOfSection == Pv.SECT1 && !_main.UiRecipePage.IsRamp1TimeCriterionEnabled()) || (indexOfSection == Pv.SECT3 && !_main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3()) || indexOfSection == Pv.SECT6)
                            {
                                time = uiGridProfileResults.Rows[row].Cells[start[1]].Value.TryToDouble();
                                savingSpcData.Add(time);

                                celsiusPerSecond = uiGridProfileResults.Rows[row - 9].Cells[start[1]].Value.TryToDouble();

                                pwi = uiGridProfileResults.Rows[row].Cells[start[1] - 1].Value.TryToDouble();
                                savingSpcData.Add(pwi);
                            }
                            else if ((indexOfSection == Pv.SECT1 && _main.UiRecipePage.IsRamp1TimeCriterionEnabled()) || indexOfSection == Pv.SECT2 || (indexOfSection == Pv.SECT3 && _main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3()) || indexOfSection == Pv.SECT4 || indexOfSection == Pv.SECT5)
                            {
                                time = uiGridProfileResults.Rows[row].Cells[start[0]].Value.TryToDouble();
                                savingSpcData.Add(time);

                                int referenceColumn = indexOfSection == Pv.SECT1 ? start[0] : start[1];
                                celsiusPerSecond = uiGridProfileResults.Rows[row - 9].Cells[referenceColumn].Value.TryToDouble();

                                pwi = uiGridProfileResults.Rows[row].Cells[start[0] + 1].Value.TryToDouble();
                                savingSpcData.Add(pwi);
                            }

                            if (indexOfSection == 0)
                            {
                                PcbCount++;
                            }

                            int pcbCount = PcbCount;

                            if (celsiusPerSecond == 0d)
                            {
                                celsiusPerSecond = lcl + (ucl - lcl) / 2d;
                            }

                            var ucl1 = celsiusPerSecond + _main.Recipe.SetRecipeMinMaxFromSPC[indexOfSection, 0];
                            var lcl1 = celsiusPerSecond + _main.Recipe.SetRecipeMinMaxFromSPC[indexOfSection, 1];

                            var index = indexOfSection * 2;

                            sqlVals[index] += time; // 시간을 누적한다. 평균을 계산할 때 사용한다.
                            sqlVals[index + 1] += Math.Pow(time, 2); // 시간의 제곱 값을 누적한다. 표준편차를 계산할 때 사용한다.

                            var av = Math.Round(sqlVals[index] / PcbCount, 3);
                            var rawSd = Math.Round(Math.Sqrt((pcbCount * sqlVals[index + 1] - sqlVals[index] * sqlVals[index]) / (pcbCount * (double)(pcbCount - 1))), 5);
                            var sd = GetStdDev(rawSd);
                            var sigma3 = sd * 3;
                            var cp = (ucl1 - lcl1) / (6 * rawSd);
                            var k = ((ucl1 + lcl1) * 0.5 - av) / ((ucl1 - lcl1) * 0.5);
                            var cpk = (1 - k) * cp;

                            cp = GetCP(cp.Round(2));
                            cpk = GetCP(cpk.Round(2));

                            savingSpcData.Add(celsiusPerSecond);
                            savingSpcData.Add(ucl1);
                            savingSpcData.Add(lcl1);
                            savingSpcData.Add(pcbCount);
                            savingSpcData.Add(sqlVals[index]);
                            savingSpcData.Add(sqlVals[index + 1]);
                            savingSpcData.Add(av);
                            savingSpcData.Add(sd);
                            savingSpcData.Add(cp);
                            savingSpcData.Add(cpk);

                            SpcLCL[indexOfSection] = lcl1;
                            SpcUCL[indexOfSection] = ucl1;
                            SpcNominal[indexOfSection] = celsiusPerSecond;
                            SpcAVG[indexOfSection] = av;
                            SpcStdDev[indexOfSection] = sd;

                            // display a spc data.
                            if (_main.UiRecipePage.IsRecipeItemEnabled(indexOfSection))
                            {
                                _main.UiLogPage.DisplaySpcData(indexOfSection, 100, -100, ucl, lcl, time, pwi, cp, cpk, PcbCount);
                                Debugs.Get.RTPM.Info(
                                    $"SPC SAVED" +
                                    $": SECTION NO. = {indexOfSection}" +
                                    $", UCL = {ucl}" +
                                    $", LCL = {lcl}" +
                                    $", time = {time}" +
                                    $", pwi = {pwi}" +
                                    $", cp = {cp}" +
                                    $", cpk = {cpk}" +
                                    $", pcb count = {PcbCount}");
                            }
                        }

                        manager.insertTable(DateTime.Now, savingSpcData);
                    }
                }
                else
                {
                    Debugs.Get.RTPM.Info("통계 로그 화면에서 설정된 TC 채널이 미사용 중이므로 통계 데이터를 저장할 수 없습니다.");
                }
                SaveTCDatas(PcbCount);
            }
            catch (Exception ex)
            {
                Debugs.Get.RTPM.Error(ex);
            }
        }

        private double GetCP(double d)
        {
            return Double.IsInfinity(d) ? 100 : Double.IsNaN(d) ? 0 : d;
        }

        private double GetStdDev(double d)
        {
            return Double.IsInfinity(d) ? 0 : Double.IsNaN(d) ? 0 : d;
        }

        private double GetPWI(double d)
        {
            return Double.IsInfinity(d) ? 105 : Double.IsNaN(d) ? -100 : d;
        }

        private void InitializeAll()
        {
            this.uiSeriesAxisX1 = uiProfileChart.ChartAreas[0].AxisX;
            this.uiSeriesAxisX2 = uiProfileChart.ChartAreas[0].AxisX2;
            this.uiSeriesAxisY1 = uiProfileChart.ChartAreas[0].AxisY;
            this.uiSeriesAxisY2 = uiProfileChart.ChartAreas[0].AxisY2;

            // 차트 내부의 수평 점선은 제거하지 않고,
            // 배경색에 맞춰 연한 색으로 유지한다.
            ApplyChartInnerGridStyle();

            this.uiSeriesZone = uiProfileChart.Series[0];
            this.uiSeriesTcSensorTemperatures = uiProfileChart.Series[1];
            this.uiSeriesRefRtpmSensorTemperatures = uiProfileChart.Series[2];
            this.uiSeriesPcbMove = uiProfileChart.Series[3];

            //해당 부분이 TRN code에서 주석 처리되어 있었음
            //2026-03-20 ssy : 일단 해당 부분 주석 해제, try-catch문으로 감싸서 이미지 로드 실패하더라도 프로그램이 실행되도록 수정
            try
            {
                Properties.Resources.pcb.Save(Path.GetDirectoryName(Application.ExecutablePath) + "\\pcb.png", System.Drawing.Imaging.ImageFormat.Png);
                this.uiSeriesPcbMove.MarkerImage = Path.GetDirectoryName(Application.ExecutablePath) + "\\pcb.png";
            }
            catch (Exception ex)
            {
                //pcb.png 이미지를 가져오지 않고, 벡터로 그리는 부분 추가
                this.uiSeriesPcbMove.MarkerStyle = MarkerStyle.None;
                this.uiSeriesPcbMove.MarkerImage = string.Empty;
                InstallVectorPcbMoveMarker21x4_AllPoints_CSharp73();
            }
            ApplyPcbMoveMarkerOption();

            uiChkSectionSpecEnableds[0] = uiSoakRisingTimeEnabled;
            uiChkSectionSpecEnableds[1] = uiSoakTimeEnabled;
            uiChkSectionSpecEnableds[2] = uiRampUpTimeEnabled;
            uiChkSectionSpecEnableds[3] = uiReflowTimeEnabled;
            uiChkSectionSpecEnableds[4] = uiMaxTempEnabled;
            uiChkSectionSpecEnableds[5] = uiCoolTimeEnabled;

            for (int i = 0; i < Pv.CHANNEL_COUNT * 2 + 2; i++)
            {
                uiGridProfileResults.Rows.Add();
                uiGridProfileResults.Rows[i].Visible = true;
            }
            uiGridProfileResults.Rows[0].Frozen = true;
            uiGridProfileResults.Rows[1].Frozen = true;
            uiGridProfileResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            foreach (DataGridViewColumn col in uiGridProfileResults.Columns)
            {
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }


            AddGraphOption("Front Rear Sensor View", 4);
            AddGraphOption("Recipe Range View", 3);
            AddGraphOption("Zone", 2);
            AddGraphOption("Zone Temp", 5);
            dgvGraphOptions.Rows[3].Cells[2].Style.BackColor = dgvGraphOptions.Rows[3].Cells[2].Style.SelectionBackColor;
            AddGraphOption("Zone Grid", 4);
            AddGraphOption("RTPM Sensor", 0);
            AddGraphOption("RTPM Temp", 5);
            AddGraphOption("Standard Sensor", 1);
            AddGraphOption("Standard Temp", 5);

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                AddProfileChannelsViewOptions(i);
                uiSeriesProfileTCs[i] = GetNewSeries(false);
                uiSeriesProfileCHs[i] = GetNewSeries(true);

                uiProfileChart.Series.Add(uiSeriesProfileTCs[i]);
                uiProfileChart.Series.Add(uiSeriesProfileCHs[i]);
            }

            for (int i = 0; i < uiChkSectionSpecEnableds.Length; i++)
            {
                uiChkSectionSpecEnableds[i].CheckedChanged += new EventHandler(uiRecipeItemEnableds_CheckedChanged);
            }

            uiProfileChart.AxisScrollBarClicked += new EventHandler<ScrollBarEventArgs>(uiProfileChart_AxisScrollBarClicked);
        }

        private void InitializePcbMovingTimer()
        {
            pcbMovingTimer = new Timer();
            pcbMovingTimer.Tick += new EventHandler(PcbMovingTimer_Tick);
        }

        private void InitializeDataLoggingTimer(MainForm main)
        {
            dataLoggingTimer = new Timer();
            dataLoggingTimer.Tick += new EventHandler(DataLoggingTimer_Tick);
            dataLoggingTimer.Interval = main.Cfg.SetDataSaveTime * 1000;
            dataLoggingTimer.Start();
        }

        private void initTCRecipeRanges()
        {
            if (_recipeTemps_TSMReal == null)
            {
                _recipeTemps_TSMReal = new double[9][,];
                _recipeTimes_TSMReal = new double[9][,];
            }

            if (_recipeRangeChangesTC_TSMReal == null)
            {
                _checkagainTC_TSMReal = new bool[9][];
                _recipeRangeChangesTC_TSMReal = new bool[9][];
            }

            for (int i = 0; i < _recipeTemps_TSMReal.Length; i++)
            {
                _recipeTemps_TSMReal[i] = new double[6, 2];
                _recipeTimes_TSMReal[i] = new double[6, 2];
                _checkagainTC_TSMReal[i] = new bool[6];
                _recipeRangeChangesTC_TSMReal[i] = new bool[6];
                for (int j = 0; j < _recipeTemps_TSMReal[i].GetLength(0); j++)
                {
                    _checkagainTC_TSMReal[i][j] = false;
                    _recipeRangeChangesTC_TSMReal[i][j] = false;

                    for (int k = 0; k < _recipeTemps_TSMReal[i].GetLength(1); k++)
                    {
                        _recipeTemps_TSMReal[i][j, k] = -1;
                        _recipeTimes_TSMReal[i][j, k] = -1;
                    }
                }
            }
        }

        private void InitializeRanges()
        {
            for (int i = 0; i < _chTcLowerLimitDistances.GetLength(0); i++)
            {
                for (int ii = 0; ii < _chTcLowerLimitDistances.GetLength(1); ii++)
                {
                    _chTcLowerLimitDistances[i, ii] = -1;
                    _chTcUpperLimitDistances[i, ii] = -1;
                }

                _tcAllCoolDownMinRanges[i] = -1;
                _tcAllCoolDownMaxRanges[i] = -1;
            }

            ClearRange();
        }

        private void InitializeSectionXRanges()
        {
            for (int i = 0; i < _temporaryFoundSectionRanges.GetLength(0); i++)
            {
                for (int j = 0; j < _temporaryFoundSectionRanges.GetLength(1); j++)
                {
                    _temporaryFoundSectionRanges[i, j] = -1;
                    _foundSectionRanges[i, j] = -1;
                }
            }

            for (int i = 0; i < _isSectionFoundSP.Length; i++)
            {
                _isSectionFoundSP[i] = false;
                _isSectionFoundEP[i] = false;
            }
        }

        private void FindSections(List<double> temps, List<decimal> distances, int ch)
        {
            _isRamp1FoundEP[ch] = false;
            _isRamp1FoundSP[ch] = false;
            _isRamp2FoundEP[ch] = false;
            _isRamp2FoundSP[ch] = false;
            _isSoak1FoundEP[ch] = false;
            _isSoak1FoundSP[ch] = false;
            _isSoak2FoundEP[ch] = false;
            _isSoak2FoundSP[ch] = false;
            _isCoolFoundSP[ch] = false;
            _isCoolFoundEP[ch] = false;
            _ramp1InRange[ch] = false;
            _ramp2InRange[ch] = false;
            _soak1InRange[ch] = false;
            _soak2InRange[ch] = false;
            _coolInRange[ch] = false;

            InitializeSectionXRanges();

            if (_main.Cfg.ProfileType == ProfileType.UISYS || _main.Cfg.ProfileType == ProfileType.UI301A6V)
            {
                FindSections_Uisys(temps, distances, ch);
                return;
            }
            _main.Recipe.UisysAnalysisEnabled = false;

            var temperatures = temps.Select(x => (decimal)x).ToList();

            var peakTemp = temperatures.Max();
            var peakDist = (decimal)distances[temperatures.LastIndexOf(peakTemp)]; // 여러 개의 최대값이 존재 시 맨 마지막 위치의 값을 사용한다.
            //int type = _main.Pref.SelectedAnalysisType;

            _foundRamp1Temperatures[ch].Clear();
            _foundSoak1Temperatures[ch].Clear();
            _foundRamp2Temperatures[ch].Clear();
            _foundSoak2Temperatures[ch].Clear();
            _foundCoolTemperatures[ch].Clear();

            for (int i = 1; i < temperatures.Count - 1; i++)
            {
                var pre = temperatures[i - 1];
                var cur = temperatures[i];
                var post = temperatures[i + 1];
                var dist = distances[i];
                FindSection_Ramp1(pre, cur, post, dist, ch);
                FindSection_Soak1(pre, cur, post, dist, ch);
                FindSection_Ramp2(pre, cur, post, dist, ch, peakTemp, peakDist);
                FindSection_Soak2(pre, cur, post, dist, peakDist, ch);
                FindSection_Cool1(pre, cur, post, dist, peakTemp, peakDist, ch, i == temperatures.Count - 2);
            }
        }

        private void FindSection_Ramp1(decimal preVal, decimal curVal, decimal nextVal, decimal distance, int ch)
        {
            var section = Pv.SECT1;
            var minLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 0];
            var maxLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 1];

            // 시작점 찾기
            if (!_isRamp1FoundSP[ch] && distance >= 0)
            {
                if (preVal < minLimit && minLimit <= curVal && minLimit <= nextVal)
                {
                    _isRamp1FoundSP[ch] = true;
                    _ramp1InRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curVal;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;
                }
                // minLimit이 0 distance 이전에 있을 경우
                else if (minLimit <= curVal)
                {
                    _isRamp1FoundSP[ch] = true;
                    _ramp1InRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curVal;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;
                }
            }

            // 기록
            if (_ramp1InRange[ch])
            {
                _foundRamp1Temperatures[ch].Add((double)curVal);
            }

            // 끝점 찾기
            if (_isRamp1FoundSP[ch] && !_isRamp1FoundEP[ch] && distance >= 0)
            {
                if (preVal <= maxLimit && curVal <= maxLimit && maxLimit < nextVal)
                {
                    _isRamp1FoundEP[ch] = true;
                    _ramp1InRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curVal;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
                else if (maxLimit <= curVal)
                {
                    _isRamp1FoundEP[ch] = true;
                    _ramp1InRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curVal;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
            }
        }

        private void FindSection_Soak1(decimal preValue, decimal curValue, decimal nextValue, decimal distance, int ch)
        {
            var section = Pv.SECT2;
            var minLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 0];
            var maxLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 1];

            if (!_isSoak1FoundSP[ch] && distance >= 0)
            {
                if (preValue < minLimit && minLimit <= curValue && minLimit <= nextValue)
                {
                    _isSoak1FoundSP[ch] = true;
                    _soak1InRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curValue;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;
                }
                else if (minLimit <= curValue)
                {
                    _isSoak1FoundSP[ch] = true;
                    _soak1InRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curValue;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;
                }
            }

            if (_soak1InRange[ch])
            {
                _foundSoak1Temperatures[ch].Add((double)curValue);
            }

            if (_isSoak1FoundSP[ch] && !_isSoak1FoundEP[ch] && distance >= 0)
            {
                if (preValue <= maxLimit && curValue <= maxLimit && maxLimit < nextValue)
                {
                    _isSoak1FoundEP[ch] = true;
                    _soak1InRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curValue;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
                else if (maxLimit <= curValue)
                {
                    _isSoak1FoundEP[ch] = true;
                    _soak1InRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curValue;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
            }
        }

        private void FindSection_Ramp2(decimal preVal, decimal curVal, decimal nextVal, decimal distance, int ch, decimal peakTemp, decimal peakDist)
        {
            var section = Pv.SECT3;
            var minLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 0];
            var maxLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 1];

            if (_main.UiRecipePage.ChkRamp2UsePeakTemp())
            {
                maxLimit = peakTemp;
            }
            if (_main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3())
            {
                maxLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[Pv.SECT4, 0];
            }

            if (!_isRamp2FoundSP[ch] && distance >= 0)
            {
                if (preVal < minLimit && minLimit <= curVal && minLimit <= nextVal)
                {
                    _isRamp2FoundSP[ch] = true;
                    _ramp2InRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curVal;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;
                }
                else if (minLimit <= curVal)
                {
                    _isRamp2FoundSP[ch] = true;
                    _ramp2InRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curVal;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;
                }
            }

            if (_ramp2InRange[ch])
            {
                _foundRamp2Temperatures[ch].Add((double)curVal);
            }

            if (_isRamp2FoundSP[ch] && !_isRamp2FoundEP[ch] && distance >= 0)
            {
                if (_main.UiRecipePage.ChkRamp2UsePeakTemp() && distance == peakDist)
                {
                    _isRamp2FoundEP[ch] = true;
                    _ramp2InRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curVal;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
                else if (preVal <= maxLimit && curVal <= maxLimit && maxLimit < nextVal)
                {
                    _isRamp2FoundEP[ch] = true;
                    _ramp2InRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curVal;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
                else if (maxLimit <= curVal)
                {
                    _isRamp2FoundEP[ch] = true;
                    _ramp2InRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curVal;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
            }
        }

        private void FindSection_Soak2(decimal preValue, decimal curValue, decimal nextValue, decimal distance, decimal peakDist, int ch)
        {
            var section = Pv.SECT4;
            var minLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 0];
            var maxLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 1];

            // up hill
            if (!_isSoak2FoundSP[ch] && distance >= 0)
            {
                if (preValue < minLimit && minLimit <= curValue && minLimit <= nextValue)
                {
                    _isSoak2FoundSP[ch] = true;
                    _soak2InRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curValue;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;
                }
                else if (minLimit <= curValue)
                {
                    _isSoak2FoundSP[ch] = true;
                    _soak2InRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curValue;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;
                }
            }

            if (_soak2InRange[ch])
            {
                _foundSoak2Temperatures[ch].Add((double)curValue);
            }

            // down hill
            if (_isSoak2FoundSP[ch] && !_isSoak2FoundEP[ch] && distance >= 0 && peakDist <= distance)
            {
                if (preValue >= maxLimit && curValue >= maxLimit && maxLimit > nextValue)
                {
                    _isSoak2FoundEP[ch] = true;
                    _soak2InRange[ch] = false;
                    //_foundSoak2Temperatures[ch].Add(nextValue);

                    _FoundTemp[ch, section, 1] = (double)curValue;// nextValue;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance/* + TimeToDist(_main.Recipe.SetSamplingTime)*/;
                }
                else if (curValue <= maxLimit)
                {
                    _isSoak2FoundEP[ch] = true;
                    _soak2InRange[ch] = false;
                    //_foundSoak2Temperatures[ch].Add(nextValue);

                    _FoundTemp[ch, section, 1] = (double)curValue;// nextValue;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance/* + TimeToDist(_main.Recipe.SetSamplingTime)*/;
                }
            }
        }

        private void FindSection_Cool1(decimal preVal, decimal curVal, decimal nextVal, decimal distance, decimal peakTemp, decimal peakDist, int ch, bool isLast = false)
        {
            var section = Pv.SECT6;
            var minLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 0];
            var maxLimit = (decimal)_main.UiRecipePage.GetRecipeTemps()[section, 1];

            if (_main.UiRecipePage.GetUseSect5TempAsLowerBoundAtSect6())
            {
                minLimit = peakTemp;
            }

            if (!_isCoolFoundSP[ch] && distance >= 0 && peakDist <= distance)
            {
                if (preVal > minLimit && minLimit >= curVal && minLimit >= nextVal)
                {
                    _isCoolFoundSP[ch] = true;
                    _coolInRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curVal;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;// - TimeToDist(_main.Recipe.SetSamplingTime);

                    //_foundCoolTemperatures[ch].Add(preVal);
                }
                // peak 온도를 min limit으로 사용할 경우.
                // 피크 온도를 넘어갔고, min limit 보다 현재 온도가 작으면
                else if (curVal <= minLimit)
                {
                    _isCoolFoundSP[ch] = true;
                    _coolInRange[ch] = true;

                    _FoundTemp[ch, section, 0] = (double)curVal;
                    _FoundTime[ch, section, 0] = _foundSectionRanges[section, 0] = (double)distance;// - TimeToDist(_main.Recipe.SetSamplingTime);

                    //_foundCoolTemperatures[ch].Add(preVal);
                }
            }

            if (_coolInRange[ch])
            {
                _foundCoolTemperatures[ch].Add((double)curVal);
            }

            if (_isCoolFoundSP[ch] && !_isCoolFoundEP[ch] && distance >= 0 && peakDist <= distance)
            {
                if (preVal >= maxLimit && curVal >= maxLimit && maxLimit > nextVal)
                {
                    _isCoolFoundEP[ch] = true;
                    _coolInRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curVal;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
                // 피크 온도를 넘어갔고, max limit 보다 현재 온도가 작으면
                else if (curVal <= maxLimit)
                {
                    _isCoolFoundEP[ch] = true;
                    _coolInRange[ch] = false;

                    _FoundTemp[ch, section, 1] = (double)curVal;
                    _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
                }
            }
            else if (isLast && !_isCoolFoundEP[ch])
            {
                _isCoolFoundEP[ch] = true;
                _coolInRange[ch] = false;

                _FoundTemp[ch, section, 1] = (double)curVal;
                _FoundTime[ch, section, 1] = _foundSectionRanges[section, 1] = (double)distance;
            }
        }

        private double GetMed(double min, double max)
        {
            return ((max - min) * 0.5) + min;
        }

        public void SendFDC2()
        {
            SendFDC2_RCP();
            SendFDC2_TC();
            SendFDC2_CH();
        }

        public void SendFDC2_RCP()
        {
            var sb = new StringBuilder();

            var times = _main.UiRecipePage.GetRecipeTimes();
            var temps = _main.UiRecipePage.GetRecipeTemps();
            try
            {
                // Slope1
                // 기존 외부 통신 항목에는 시간 모드에서도 기울기 기준을 보낸다.
                var ramp1SlopeLcl = _main.UiRecipePage.GetRamp1SlopeLcl();
                var ramp1SlopeUcl = _main.UiRecipePage.GetRamp1SlopeUcl();
                sb.Append(ramp1SlopeLcl.ToString()); //Min
                sb.Append(",");
                sb.Append(GetMed(ramp1SlopeLcl, ramp1SlopeUcl).ToString()); //Median
                sb.Append(",");
                sb.Append(ramp1SlopeUcl.ToString()); //Max
                sb.Append(",");
                // Soak Time
                sb.Append(times[1, 0].ToString()); // Min
                sb.Append(",");
                sb.Append(GetMed(times[1, 0], times[1, 1]).ToString()); // Median
                sb.Append(",");
                sb.Append(times[1, 1].ToString()); // Max
                sb.Append(",");
                // Reflow Time
                sb.Append(times[3, 0].ToString()); // Min
                sb.Append(",");
                sb.Append(GetMed(times[3, 0], times[3, 1]).ToString()); // Median
                sb.Append(",");
                sb.Append(times[3, 1].ToString()); // Max
                sb.Append(",");
                // Peak Temp
                sb.Append(temps[4, 0].ToString()); // Min
                sb.Append(",");
                sb.Append(GetMed(temps[4, 0], temps[4, 1]).ToString()); // Median
                sb.Append(",");
                sb.Append(temps[4, 1].ToString()); // Max
            }
            catch (System.InvalidOperationException ex)
            {
                //Main.rtpmLog.Error( ex );
            }

            StatusValues.Get().ProfileRecipe = sb.ToString();
            //main.SendFDC2_RCP(sb.ToString());
        }

        public void SendFDC2_CH()
        {
            var sb = new StringBuilder();

            for (int i = 1; i < FDC2_MAX_PROFILER_CH_NUM; i++)
            {
                if (IsProfileSensorEnabled(i))
                {
                    try
                    {
                        var ch = uiGridProfileResults.Rows[CH_START_ROW_IDX + i];

                        sb.Append(GetLegacyRamp1Pwi(ch, ch.Cells[2].FormattedValue.ToString(), "")); // Soak Rising slope PWI
                        sb.Append(",");
                        sb.Append(ch.Cells[5].FormattedValue.ToString()); // Soak PWI
                        sb.Append(",");
                        sb.Append(ch.Cells[11].FormattedValue.ToString());  // Reflow PWI
                        sb.Append(",");
                        sb.Append(ch.Cells[13].FormattedValue.ToString());  // Peak PWI
                        sb.Append(",");
                    }
                    catch (System.InvalidOperationException ex)
                    {
                        //Main.rtpmLog.Error( ex );
                    }
                }
                else
                {
                    sb.Append(""); // Soak Rising PWI
                    sb.Append(",");
                    sb.Append(""); // Soak PWI
                    sb.Append(",");
                    sb.Append("");  // Reflow PWI
                    sb.Append(",");
                    sb.Append("");  // Peak PWI
                    sb.Append(",");
                }
            }
            if (sb.Length < 1)
                return;
            sb.Remove(sb.Length - 1, 1);

            StatusValues.Get().ProfilePwis = sb.ToString();
        }

        public void SendFDC2_TC()
        {
            var sb = new StringBuilder();

            for (int i = 1; i < FDC2_MAX_PROFILER_CH_NUM; i++)
            {
                if (IsProfileSensorEnabled(i) && IsTcEnabled(i))
                {
                    try
                    {
                        var tc = uiGridProfileResults.Rows[TC_START_ROW_IDX + i];
                        sb.Append(tc.Cells[3].FormattedValue.ToString()); // Slope1
                        sb.Append(",");
                        sb.Append(GetLegacyRamp1Pwi(tc, tc.Cells[2].FormattedValue.ToString(), "")); // Slope1 PWI
                        sb.Append(",");
                        sb.Append(tc.Cells[4].FormattedValue.ToString()); // Soak Time
                        sb.Append(",");
                        sb.Append(tc.Cells[5].FormattedValue.ToString()); // Soak Time PWI
                        sb.Append(",");
                        sb.Append(tc.Cells[10].FormattedValue.ToString());  // Reflow Time
                        sb.Append(",");
                        sb.Append(tc.Cells[11].FormattedValue.ToString());  // Reflow Time PWI
                        sb.Append(",");
                        sb.Append(tc.Cells[12].FormattedValue.ToString());  // Peak Temp
                        sb.Append(",");
                        sb.Append(tc.Cells[13].FormattedValue.ToString());  // Peak Temp PWI
                        sb.Append(",");
                    }
                    catch (System.InvalidOperationException ex)
                    {
                        //Main.rtpmLog.Error( ex );
                    }
                }
                else
                {
                    sb.Append(""); // Slope1
                    sb.Append(",");
                    sb.Append(""); // Slope1 PWI
                    sb.Append(",");
                    sb.Append(""); // Soak Time
                    sb.Append(",");
                    sb.Append(""); // Soak Time PWI
                    sb.Append(",");
                    sb.Append("");  // Reflow Time
                    sb.Append(",");
                    sb.Append("");  // Reflow Time PWI
                    sb.Append(",");
                    sb.Append("");  // Peak Temp
                    sb.Append(",");
                    sb.Append("");  // Peak Temp PWI
                    sb.Append(",");
                }
            }
            if (sb.Length < 1)
                return;
            sb.Remove(sb.Length - 1, 1);

            StatusValues.Get().ProfileResults = sb.ToString();
        }

        public void SetRTPM_SVs()
        {
            var svDataString = "";
            var conditions1 = _main.UiRecipePage.GetRecipeTemps();
            var conditions2 = _main.UiRecipePage.GetRecipeTimes();
            var ramp1SlopeLcl = _main.UiRecipePage.GetRamp1SlopeLcl();
            var ramp1SlopeUcl = _main.UiRecipePage.GetRamp1SlopeUcl();
            try
            {
                svDataString += $"{conditions1[0, 0]},"; // 1stSoak TMP LCL
                svDataString += $"{conditions1[0, 1]},"; // 1stSoak TMP UCL
                svDataString += ramp1SlopeUcl == 0 ? "0," : $"{Math.Abs((conditions1[0, 1] - conditions1[0, 0]) / ramp1SlopeUcl)},"; // 1stSoak TIM LCL
                svDataString += ramp1SlopeLcl == 0 ? "0," : $"{Math.Abs((conditions1[0, 1] - conditions1[0, 0]) / ramp1SlopeLcl)},"; // 1stSoak TIM UCL
                svDataString += $"{ramp1SlopeLcl},"; // 1stSoak SLP LCL
                svDataString += $"{ramp1SlopeUcl},"; // 1stSoak SLP UCL

                svDataString += $"{conditions1[1, 0]},"; // PreHeat TMP LCL
                svDataString += $"{conditions1[1, 1]},"; // PreHeat TMP UCL
                svDataString += $"{conditions2[1, 0]},"; // PreHeat TIM LCL
                svDataString += $"{conditions2[1, 1]},"; // PreHeat TIM UCL

                if (_main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3())
                {
                    svDataString += $"{conditions1[2, 0]},"; // 2ndSoak TMP LCL
                    svDataString += $"{conditions1[2, 1]},"; // 2ndSoak TMP UCL
                    svDataString += conditions2[2, 1] == 0 ? "0," : $"{Math.Abs((conditions1[3, 0] - conditions1[2, 0]) / conditions2[2, 1])},"; // 2ndSoak TIM LCL
                    svDataString += conditions2[2, 0] == 0 ? "0," : $"{Math.Abs((conditions1[3, 0] - conditions1[2, 0]) / conditions2[2, 0])},"; // 2ndSoak TIM UCL
                    svDataString += $"{conditions2[2, 0]},"; // 2ndSoak SLP LCL
                    svDataString += $"{conditions2[2, 1]},"; // 2ndSoak SLP UCL
                }
                else
                {
                    svDataString += $"{conditions1[2, 0]},"; // 2ndSoak TMP LCL
                    svDataString += $"{conditions1[2, 1]},"; // 2ndSoak TMP UCL
                    svDataString += conditions2[2, 1] == 0 ? "0," : $"{Math.Abs((conditions1[2, 1] - conditions1[2, 0]) / conditions2[2, 1])},"; // 2ndSoak TIM LCL
                    svDataString += conditions2[2, 0] == 0 ? "0," : $"{Math.Abs((conditions1[2, 1] - conditions1[2, 0]) / conditions2[2, 0])},"; // 2ndSoak TIM UCL
                    svDataString += $"{conditions2[2, 0]},"; // 2ndSoak SLP LCL
                    svDataString += $"{conditions2[2, 1]},"; // 2ndSoak SLP UCL
                }

                svDataString += $"{conditions1[3, 0]},"; // Reflow TMP LCL
                svDataString += $"{conditions1[3, 1]},"; // Reflow TMP UCL
                svDataString += $"{conditions2[3, 0]},"; // Reflow TIM LCL
                svDataString += $"{conditions2[3, 1]},"; // Reflow TIM UCL

                svDataString += $"{conditions1[4, 0]},"; // Peak TMP LCL
                svDataString += $"{conditions1[4, 1]},"; // Peak TMP UCL

                if (_main.UiRecipePage.GetUseSect5TempAsLowerBoundAtSect6())
                {
                    svDataString += $"{0},"; // Cooling TMP LCL
                    svDataString += $"{conditions1[5, 1]},"; // Cooling TMP UCL
                    svDataString += $"{0},"; // Cooling TIM LCL
                    svDataString += $"{0},"; // Cooling TIM UCL
                    svDataString += $"{conditions2[5, 0]},"; // Cooling SLP LCL
                    svDataString += $"{conditions2[5, 1]},"; // Cooling SLP UCL
                }
                else
                {
                    svDataString += $"{conditions1[5, 0]},"; // Cooling TMP LCL
                    svDataString += $"{conditions1[5, 1]},"; // Cooling TMP UCL
                    svDataString += conditions2[5, 1] == 0 ? "0," : $"{Math.Abs((conditions1[5, 1] - conditions1[5, 0]) / conditions2[5, 1])},"; // Cooling TIM LCL
                    svDataString += conditions2[5, 0] == 0 ? "0," : $"{Math.Abs((conditions1[5, 1] - conditions1[5, 0]) / conditions2[5, 0])},"; // Cooling TIM UCL
                    svDataString += $"{conditions2[5, 0]},"; // Cooling SLP LCL
                    svDataString += $"{conditions2[5, 1]},"; // Cooling SLP UCL
                }
            }
            catch (System.InvalidOperationException ex)
            {
                //Main.rtpmLog.Error( ex );
            }

            //StatusValues.Get().RTPM_SVs = svDataString.RemoveLast();

            //var tmp = uiProfileGrid.Rows[0];
            //var tim = uiProfileGrid.Rows[1];

            //try
            //{
            //    svDataString += $"{tmp.Cells[01].FormattedValue},".Replace( '-', ',' ); // 1stSoak TMP;
            //    svDataString += $"{tim.Cells[01].FormattedValue},".Replace( '-', ',' ); // 1stSoak TIM;
            //    svDataString += $"{tmp.Cells[03].FormattedValue},".Replace( '-', ',' ); // 1stSoak SLP;

            //    svDataString += $"{tmp.Cells[04].FormattedValue},".Replace( '-', ',' ); // PreHeat TMP;
            //    svDataString += $"{tim.Cells[04].FormattedValue},".Replace( '-', ',' ); // PreHeat TIM;

            //    svDataString += $"{tmp.Cells[07].FormattedValue},".Replace( '-', ',' ); // 2ndSoak TMP;
            //    svDataString += $"{tim.Cells[07].FormattedValue},".Replace( '-', ',' ); // 2ndSoak TIM;
            //    svDataString += $"{tmp.Cells[09].FormattedValue},".Replace( '-', ',' ); // 2ndSoak SLP;

            //    svDataString += $"{tmp.Cells[10].FormattedValue},".Replace( '-', ',' ); // Reflow TMP;
            //    svDataString += $"{tim.Cells[10].FormattedValue},".Replace( '-', ',' ); // Reflow TIM;

            //    svDataString += $"{tim.Cells[12].FormattedValue},".Replace( '-', ',' ); // PeakTmp TMP;

            //    svDataString += $"{tmp.Cells[14].FormattedValue},".Replace( '-', ',' ); // Cooling TMP;
            //    svDataString += $"{tim.Cells[14].FormattedValue},".Replace( '-', ',' ); // Cooling TIM;
            //    svDataString += $"{tmp.Cells[16].FormattedValue},".Replace( '-', ',' ); // Cooling SLP;
            //}
            //catch( Exception ex )
            //{
            //    Main.Logger.Error( ex );
            //}

            StatusValues.Get().RTPM_SVs = svDataString.RemoveLast();
        }

        public void SetRTPM_CHs()
        {
            var chDataString = "";
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                try
                {
                    var ch = uiGridProfileResults.Rows[CH_START_ROW_IDX + i];
                    chDataString += $"{ch.Cells[01].FormattedValue},"; // 1stSoak TIM
                    chDataString += GetLegacyRamp1Pwi(ch, ch.Cells[02].FormattedValue.ToString(), "") + ","; // 1stSoak slope PWI
                    chDataString += $"{ch.Cells[03].FormattedValue},"; // 1stSoak SLP
                    chDataString += $"{ch.Cells[04].FormattedValue},"; // PreHeat TIM
                    chDataString += $"{ch.Cells[05].FormattedValue},"; // PreHeat PWI
                    chDataString += $"{ch.Cells[06].FormattedValue},"; // PreHeat SLP
                    chDataString += $"{ch.Cells[07].FormattedValue},"; // 2ndSoak TIM
                    chDataString += $"{ch.Cells[08].FormattedValue},"; // 2ndSoak PWI
                    chDataString += $"{ch.Cells[09].FormattedValue},"; // 2ndSoak SLP
                    chDataString += $"{ch.Cells[10].FormattedValue},"; // Reflow TIM
                    chDataString += $"{ch.Cells[11].FormattedValue},"; // Reflow PWI
                    chDataString += $"{ch.Cells[12].FormattedValue},"; // PeakTmp TMP
                    chDataString += $"{ch.Cells[13].FormattedValue},"; // PeakTmp PWI
                    chDataString += $"{ch.Cells[14].FormattedValue},"; // Cooling TMP
                    chDataString += $"{ch.Cells[15].FormattedValue},"; // Cooling PWI
                    chDataString += $"{ch.Cells[16].FormattedValue},"; // Cooling PWI
                }
                catch (Exception ex0)
                {
                    //Main.rtpmLog.Error( ex0 );
                }
            }
            StatusValues.Get().RTPM_CHs = chDataString.RemoveLast();
        }

        public void SetRTPM_TCs()
        {
            var tcDataString = "";
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                try
                {
                    var tc = uiGridProfileResults.Rows[TC_START_ROW_IDX + i];
                    tcDataString += $"{tc.Cells[01].FormattedValue},"; // 1stSoak TIM
                    tcDataString += GetLegacyRamp1Pwi(tc, tc.Cells[02].FormattedValue.ToString(), "") + ","; // 1stSoak slope PWI
                    tcDataString += $"{tc.Cells[03].FormattedValue},"; // 1stSoak SLP
                    tcDataString += $"{tc.Cells[04].FormattedValue},"; // PreHeat TIM
                    tcDataString += $"{tc.Cells[05].FormattedValue},"; // PreHeat PWI
                    tcDataString += $"{tc.Cells[06].FormattedValue},"; // PreHeat SLP
                    tcDataString += $"{tc.Cells[07].FormattedValue},"; // 2ndSoak TIM
                    tcDataString += $"{tc.Cells[08].FormattedValue},"; // 2ndSoak PWI
                    tcDataString += $"{tc.Cells[09].FormattedValue},"; // 2ndSoak SLP
                    tcDataString += $"{tc.Cells[10].FormattedValue},"; // Reflow TIM
                    tcDataString += $"{tc.Cells[11].FormattedValue},"; // Reflow PWI
                    tcDataString += $"{tc.Cells[12].FormattedValue},"; // PeakTmp TMP
                    tcDataString += $"{tc.Cells[13].FormattedValue},"; // PeakTmp PWI
                    tcDataString += $"{tc.Cells[14].FormattedValue},"; // Cooling TMP
                    tcDataString += $"{tc.Cells[15].FormattedValue},"; // Cooling PWI
                    tcDataString += $"{tc.Cells[16].FormattedValue},"; // Cooling PWI
                }
                catch (Exception ex0)
                {
                    //Main.rtpmLog.Error( ex0 );
                }
            }
            StatusValues.Get().RTPM_TCs = tcDataString.RemoveLast();
        }

        private void ReleaseObject(object obj)
        {
            try
            {
                if (obj != null)
                {
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(obj);
                    obj = null;
                }
            }
            catch (Exception ex)
            {
                obj = null;
                throw ex;
            }
            finally
            {
                GC.Collect();
            }
        }

        private void ComputeProfileResults(string header, int ch, int sectionIndex, double mindist, double maxdist, double peakTemp, bool viewOKSepc = false)
        {
            var rowIndex = header.StartsWith("CH") ? ch + 1 : ch + 1 + Pv.CHANNEL_COUNT;
            var results = new double[3];
            var oks = new bool[3];
            double legacyRamp1Pwi = double.NaN;

            bool hasRange = (mindist > -1 && maxdist > -1) || (peakTemp > 0d);
            if (sectionIndex == Pv.SECT1 && _main.UiRecipePage.IsRamp1TimeCriterionEnabled())
            {
                hasRange = mindist >= 0d && maxdist > mindist && _isRamp1FoundSP[ch] && _isRamp1FoundEP[ch];
            }
            if (_main.Cfg.ProfileType == ProfileType.UISYS || _main.Cfg.ProfileType == ProfileType.UI301A6V)
                hasRange = _uisysChannelResults[ch] != null && _uisysChannelResults[ch].Valid[sectionIndex];
            if (hasRange)
            {
                GetSpecInsWithLegacyRamp1Pwi(sectionIndex, mindist, maxdist, ch, peakTemp,
                    ref results, ref oks, out legacyRamp1Pwi);
            }

            // display analysis results
            var gridRow = uiGridProfileResults.Rows[rowIndex + 1];

            if (sectionIndex == 0)
            {
                gridRow.Cells[0].Value = header;
                // CH/TC별 원 PWI를 보존하고, 측정 구간이 없으면 이전 결과를 제거한다.
                gridRow.Cells[2].Tag = hasRange ? (object)legacyRamp1Pwi : null;
            }

            int[] startends = GetSectionColumnIndexRange(sectionIndex);

            for (int i = startends[0], resultsIndex = 0; i <= startends[1]; i++, resultsIndex++)
            {
                // Add in version 6.4.2.1
                if (_main.Cfg.IsResultsRound)
                {
                    // 소수점 첫자리
                    gridRow.Cells[i].Value = hasRange ? $"{results[resultsIndex]:0.0}" : NA;
                }
                else
                {
                    // 소수점 두자리
                    gridRow.Cells[i].Value = hasRange ? $"{results[resultsIndex]:F2}" : NA;
                }

                if (viewOKSepc && gridRow.Cells[i].Visible)
                {
                    if (!oks[2] && !IsSpecError)
                    {
                        SetSpecError(true);
                    }
                    else if (_main.UiRecipePage.IsResipeLimitChecks(sectionIndex))
                    {
                        if (!oks[1] && !_main.IsError(1))
                        {
                            _main.SetError(new bool[] { true, true });
                        }
                        else if (!oks[0] && !_main.IsError(0))
                        {
                            _main.SetError(new bool[] { true, false });
                        }
                    }
                }

                gridRow.Cells[i].Style.BackColor = !oks[2] ? BACK_SPECOUT_COLOR : BACK_OK_COLOR;

                if (oks[2] && _main.UiSettingPage.IsUseWarning() && _main.UiRecipePage.IsResipeLimitChecks(sectionIndex))
                {
                    gridRow.Cells[i].Style.ForeColor = !oks[0] ? FORE_ERROR1_COLOR : !oks[1] ? FORE_ERROR2_COLOR : FORE_OK_COLOR;
                }
                else
                {
                    gridRow.Cells[i].Style.ForeColor = FORE_OK_COLOR;
                }
            }
        }

        private void GetSpecIns(int sectionIndex, double mindist, double maxdist, int ch, double peakTemp, ref double[] results, ref bool[] oks)
        {
            double legacyRamp1Pwi;
            GetSpecInsWithLegacyRamp1Pwi(sectionIndex, mindist, maxdist, ch, peakTemp,
                ref results, ref oks, out legacyRamp1Pwi);
        }

        private void GetSpecInsWithLegacyRamp1Pwi(int sectionIndex, double mindist, double maxdist, int ch,
            double peakTemp, ref double[] results, ref bool[] oks, out double legacyRamp1Pwi)
        {
            if (_main.Cfg.ProfileType == ProfileType.UISYS || _main.Cfg.ProfileType == ProfileType.UI301A6V)
            {
                GetSpecIn_Uisys(ch, sectionIndex, peakTemp, ref results, ref oks);
                legacyRamp1Pwi = sectionIndex == Pv.SECT1 ? results[1] : double.NaN;
                if (sectionIndex == Pv.SECT1 && _main.UiRecipePage.IsRamp1TimeCriterionEnabled())
                {
                    double lowerLimit = _main.UiRecipePage.GetRamp1SlopeLcl();
                    double upperLimit = _main.UiRecipePage.GetRamp1SlopeUcl();
                    if (double.IsNaN(lowerLimit) || double.IsInfinity(lowerLimit)
                        || double.IsNaN(upperLimit) || double.IsInfinity(upperLimit) || upperLimit <= lowerLimit)
                        legacyRamp1Pwi = double.NaN;
                }
                ApplyRamp1TimeCriterion(sectionIndex, mindist, maxdist, results, oks);
                return;
            }
            int type = _main.Cfg.SelectedAnalysisType;
            switch (type)
            {
                case (int)AnalysisType.Seilieco:
                    {
                        GetSpecIn_Seilieco(ch, sectionIndex, (decimal)mindist, (decimal)maxdist, (decimal)peakTemp, out results, out oks);
                    }
                    break;

                case (int)AnalysisType.DeltaT:
                    {
                        GetSpecIn_DeltaT(ch, sectionIndex, mindist, maxdist, peakTemp, ref results, ref oks);
                    }
                    break;

                case (int)AnalysisType.Div:
                    {
                        GetSpecIn_Div(ch, sectionIndex, mindist, maxdist, peakTemp, ref results, ref oks);
                    }
                    break;

                default:
                    {
                        GetSpecIn_Default(ch, sectionIndex, mindist, maxdist, peakTemp, ref results, ref oks);
                    }
                    break;
            }

            if (_main.Cfg.SelectedAnalysisType == (int)AnalysisType.Kick)
            {
                if (sectionIndex == Pv.SECT1)
                {
                    double maxTemp = _main.UiRecipePage.GetSectRow1Ucl(sectionIndex);
                    double minTemp = _main.UiRecipePage.GetSectRow1Lcl(sectionIndex);
                    double maxTime = _main.UiRecipePage.GetSectRow2Ucl(sectionIndex);
                    double minTime = _main.UiRecipePage.GetSectRow2Lcl(sectionIndex);
                    if (_main.UiRecipePage.IsRamp1TimeCriterionEnabled())
                    {
                        minTime = _main.UiRecipePage.GetRamp1SlopeLcl();
                        maxTime = _main.UiRecipePage.GetRamp1SlopeUcl();
                    }

                    // slope
                    results[2] = _analyzer.ComputeKickSlope(_foundRamp1Temperatures[ch], _main.Cfg.KickSlopeInterval);

                    // pwi
                    double rcpTimeDiff = maxTime - minTime;
                    double rcpTimeDiffHalf = rcpTimeDiff * 0.5;

                    results[1] = 100d * (results[2] - (minTime + rcpTimeDiffHalf)) / rcpTimeDiffHalf;

                    // spec in/out of slope
                    oks[2] = minTime <= results[2] && results[2] <= maxTime;

                    // spec in/out of pwi
                    int pwiSv = _main.UiRecipePage.PwiLimitWithPercent;
                    oks[1] = -pwiSv <= results[1] && results[1] <= pwiSv;
                }
            }

            // 각 분석기의 기존 반올림 순서를 유지한 기울기 PWI를 시간 판정 전에 보존한다.
            legacyRamp1Pwi = sectionIndex == Pv.SECT1 ? results[1] : double.NaN;
            if (sectionIndex == Pv.SECT1 && _main.UiRecipePage.IsRamp1TimeCriterionEnabled())
            {
                double lowerLimit = _main.UiRecipePage.GetRamp1SlopeLcl();
                double upperLimit = _main.UiRecipePage.GetRamp1SlopeUcl();
                // Seilieco는 반올림하지 않은 측정 기울기로 PWI를 계산한다.
                if (type == (int)AnalysisType.Seilieco)
                    legacyRamp1Pwi = _analyzer.ComputePwi(results[2], lowerLimit, upperLimit);
                if (double.IsNaN(lowerLimit) || double.IsInfinity(lowerLimit)
                    || double.IsNaN(upperLimit) || double.IsInfinity(upperLimit) || upperLimit <= lowerLimit)
                    legacyRamp1Pwi = double.NaN;
            }
            ApplyRamp1TimeCriterion(sectionIndex, mindist, maxdist, results, oks);
        }

        private void ApplyRamp1TimeCriterion(int sectionIndex, double mindist, double maxdist, double[] results, bool[] oks)
        {
            if (sectionIndex != Pv.SECT1 || !_main.UiRecipePage.IsRamp1TimeCriterionEnabled())
                return;

            RTPMsCustomPattern.ApplyRamp1TimeCriterion(
                _analyzer.ConvertDistanceToTime(maxdist) - _analyzer.ConvertDistanceToTime(mindist),
                _main.UiRecipePage.GetSectRow2Lcl(Pv.SECT1),
                _main.UiRecipePage.GetSectRow2Ucl(Pv.SECT1),
                _main.UiRecipePage.PwiLimitWithPercent, results, oks);
        }

        private void FindSections_Uisys(List<double> temps, List<decimal> distances, int ch)
        {
            var recipe = _main.UiRecipePage;
            // Native UISYS analysis uses a 20-second Div window by default.
            // Explicit Div mode keeps the operator's configured windows.
            const int defaultWindow = 20;
            bool configuredDiv = _main.Cfg.SelectedAnalysisType == (int)AnalysisType.Div;
            var savedRecipe = _main.Recipe;
            savedRecipe.UisysAnalysisEnabled = true;
            savedRecipe.UisysRamp1Window = configuredDiv ? PREF.Get().Ramp1Unit : defaultWindow;
            savedRecipe.UisysRamp3Window = configuredDiv ? PREF.Get().Ramp2Unit : defaultWindow;
            savedRecipe.UisysCoolingWindow = configuredDiv ? PREF.Get().CoolUnit : defaultWindow;
            var result = UisysProfileAnalyzer.Analyze(temps, savedRecipe.SetSamplingTime,
                recipe.GetRecipeTemps(), recipe.ChkRamp2UsePeakTemp(),
                recipe.GetUseSect4TempAsUpperBoundAtSect3(), recipe.GetUseSect5TempAsLowerBoundAtSect6(),
                savedRecipe.UisysRamp1Window, savedRecipe.UisysRamp3Window, savedRecipe.UisysCoolingWindow);
            _uisysChannelResults[ch] = result;
            var lists = new[] { _foundRamp1Temperatures[ch], _foundSoak1Temperatures[ch],
                _foundRamp2Temperatures[ch], _foundSoak2Temperatures[ch], null, _foundCoolTemperatures[ch] };
            for (int section = 0; section < Pv.SECTION_COUNT; section++)
            {
                if (lists[section] != null) lists[section].Clear();
                _FoundTemp[ch, section, 0] = _FoundTemp[ch, section, 1] = -1;
                _FoundTime[ch, section, 0] = _FoundTime[ch, section, 1] = -1;
                int first = result.Indices[section, 0], last = result.Indices[section, 1];
                if (!result.Valid[section] || first < 0 || last >= distances.Count) continue;
                _foundSectionRanges[section, 0] = _FoundTime[ch, section, 0] = (double)distances[first];
                _foundSectionRanges[section, 1] = _FoundTime[ch, section, 1] = (double)distances[last];
                _FoundTemp[ch, section, 0] = temps[first];
                _FoundTemp[ch, section, 1] = temps[last];
                if (lists[section] != null) lists[section].AddRange(temps.GetRange(first, last - first + 1));
            }
        }

        private void GetSpecIn_Uisys(int ch, int sectionIndex, double peakTemp, ref double[] results, ref bool[] oks)
        {
            var channel = _uisysChannelResults[ch];
            if (channel == null || !channel.Valid[sectionIndex])
            {
                results = new[] { double.NaN, double.NaN, double.NaN };
                return;
            }
            var recipe = _main.UiRecipePage;
            bool slopeSection = sectionIndex == Pv.SECT1 || sectionIndex == Pv.SECT3 || sectionIndex == Pv.SECT6;
            double value = channel.Values[sectionIndex];
            double lower = sectionIndex == Pv.SECT5 ? recipe.GetSectRow1Lcl(sectionIndex) : recipe.GetSectRow2Lcl(sectionIndex);
            double upper = sectionIndex == Pv.SECT5 ? recipe.GetSectRow1Ucl(sectionIndex) : recipe.GetSectRow2Ucl(sectionIndex);
            if (sectionIndex == Pv.SECT1 && recipe.IsRamp1TimeCriterionEnabled())
            {
                lower = recipe.GetRamp1SlopeLcl();
                upper = recipe.GetRamp1SlopeUcl();
            }
            // Keep measured precision until the existing grid formats the final value.
            results[0] = slopeSection ? channel.Durations[sectionIndex] : value;
            results[1] = _analyzer.ComputePwi(value, lower, upper);
            results[2] = channel.Slopes[sectionIndex];
            oks[1] = _analyzer.IsSpecInOut(results[1], -recipe.PwiLimitWithPercent, recipe.PwiLimitWithPercent);
            bool withinSpec = _analyzer.IsSpecInOut(value, lower, upper);
            oks[0] = withinSpec;
            oks[2] = slopeSection ? withinSpec : oks[1];
            if (slopeSection)
            {
                double tempLower = recipe.GetSectRow1Lcl(sectionIndex);
                double tempUpper = recipe.GetSectRow1Ucl(sectionIndex);
                if (sectionIndex == Pv.SECT3)
                {
                    if (recipe.ChkRamp2UsePeakTemp()) tempUpper = peakTemp;
                    if (recipe.GetUseSect4TempAsUpperBoundAtSect3()) tempUpper = recipe.GetSectRow1Lcl(Pv.SECT4);
                }
                if (sectionIndex == Pv.SECT6 && recipe.GetUseSect5TempAsLowerBoundAtSect6()) tempLower = peakTemp;
                double difference = tempUpper - tempLower;
                double firstBound = Math.Abs(difference / upper), secondBound = Math.Abs(difference / lower);
                oks[0] = _analyzer.IsSpecInOut(channel.Durations[sectionIndex], Math.Min(firstBound, secondBound), Math.Max(firstBound, secondBound));
            }
        }

        private void GetSpecIn_Seilieco(int ch, int sectionIndex, decimal mindist, decimal maxdist, decimal peakTemp, out double[] results, out bool[] oks)
        {
            oks = _main.UiRecipePage.AnalyzeProfile_Seilieco(
                        sectionIndex,
                        ConvertDistanceToTime(mindist),
                        ConvertDistanceToTime(maxdist),
                        peakTemp,
                        out results,
                        _FoundTemp, ch);
        }

        private void GetSpecIn_Default(int ch, int sectionIndex, double mindist, double maxdist, double peakTemp, ref double[] results, ref bool[] oks)
        {
            try
            {
                var timeLL = _analyzer.ConvertDistanceToTime(mindist);
                var timeUL = _analyzer.ConvertDistanceToTime(maxdist);
                var spec1LL = _main.UiRecipePage.GetSectRow1Lcl(sectionIndex);
                var spec1UL = _main.UiRecipePage.GetSectRow1Ucl(sectionIndex);
                var spec2LL = _main.UiRecipePage.GetSectRow2Lcl(sectionIndex);
                var spec2UL = _main.UiRecipePage.GetSectRow2Ucl(sectionIndex);
                if (sectionIndex == Pv.SECT1 && _main.UiRecipePage.IsRamp1TimeCriterionEnabled())
                {
                    spec2LL = _main.UiRecipePage.GetRamp1SlopeLcl();
                    spec2UL = _main.UiRecipePage.GetRamp1SlopeUcl();
                }
                var pwiLimit = _main.UiRecipePage.PwiLimitWithPercent;
                var isRamp2_UsePeak = _main.UiRecipePage.ChkRamp2UsePeakTemp();
                var isRamp2_useSoak2Lcl = _main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3();
                var soak2LL = _main.UiRecipePage.GetSectRow1Lcl(Pv.SECT4);
                var isCool1_UsePeakTemp = _main.UiRecipePage.GetUseSect5TempAsLowerBoundAtSect6();

                switch (sectionIndex)
                {
                    case Pv.SECT1:
                        {
                            results[0] = timeUL - timeLL;
                            results[2] = (_foundRamp1Temperatures[ch].Last() - _foundRamp1Temperatures[ch].First()) / results[0];
                            results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                            results[0] = results[0].Round(3);
                            results[1] = results[1].Round(3);
                            results[2] = results[2].Round(3);

                            var diffTemp = spec1UL - spec1LL;
                            var minTime = diffTemp / spec2UL;
                            var maxTime = diffTemp / spec2LL;


                            oks[0] = _analyzer.IsSpecInOut(results[0], minTime, maxTime);
                            oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                            oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL);
                        }
                        break;

                    case Pv.SECT3:
                        {
                            results[0] = timeUL - timeLL;
                            results[2] = (_foundRamp2Temperatures[ch].Last() - _foundRamp2Temperatures[ch].First()) / results[0];
                            results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                            results[0] = results[0].Round(3);
                            results[1] = results[1].Round(3);
                            results[2] = results[2].Round(3);

                            var diffTemp = spec1UL - spec1LL;
                            if (isRamp2_UsePeak)
                            {
                                diffTemp = peakTemp - spec1LL;
                            }
                            if (isRamp2_useSoak2Lcl)
                            {
                                diffTemp = soak2LL - spec1LL;
                            }
                            var minTime = diffTemp / spec2UL;
                            var maxTime = diffTemp / spec2LL;

                            oks[0] = _analyzer.IsSpecInOut(results[0], minTime, maxTime);
                            oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                            oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL);
                        }
                        break;

                    case Pv.SECT6:
                        {
                            results[0] = timeUL - timeLL;
                            results[2] = (_foundCoolTemperatures[ch].Last() - _foundCoolTemperatures[ch].First()) / results[0];
                            results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                            results[0] = results[0].Round(3);
                            results[1] = results[1].Round(3);
                            results[2] = results[2].Round(3);

                            var diffTemp = spec1UL - spec1LL;
                            if (isCool1_UsePeakTemp)
                            {
                                diffTemp = spec1UL - peakTemp;
                            }
                            var minTime = Math.Abs(diffTemp / spec2UL);
                            var maxTime = Math.Abs(diffTemp / spec2LL);

                            oks[0] = _analyzer.IsSpecInOut(results[0], minTime, maxTime);
                            oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                            oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL);
                        }
                        break;

                    case Pv.SECT2:
                        {
                            results[0] = timeUL - timeLL;
                            results[1] = _analyzer.ComputePwi(results[0], spec2LL, spec2UL);
                            results[2] = (_foundSoak1Temperatures[ch].Last() - _foundSoak1Temperatures[ch].First()) / results[0];

                            results[0] = results[0].Round(3);
                            results[1] = results[1].Round(3);
                            results[2] = results[2].Round(3);

                            oks[0] = _analyzer.IsSpecInOut(results[0], spec2LL, spec2UL);
                            oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                            oks[2] = oks[1];
                        }
                        break;

                    case Pv.SECT4:
                        {
                            results[0] = timeUL - timeLL;
                            results[1] = _analyzer.ComputePwi(results[0], spec2LL, spec2UL);
                            results[2] = (_foundSoak2Temperatures[ch].Last() - _foundSoak2Temperatures[ch].First()) / results[0];

                            results[0] = results[0].Round(3);
                            results[1] = results[1].Round(3);
                            results[2] = results[2].Round(3);

                            oks[0] = _analyzer.IsSpecInOut(results[0], spec2LL, spec2UL);
                            oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                            oks[2] = oks[1];
                        }
                        break;

                    case Pv.SECT5:
                        {
                            results[0] = peakTemp;
                            results[1] = _analyzer.ComputePwi(peakTemp, spec1LL, spec1UL);

                            results[0] = results[0].Round(3);
                            results[1] = results[1].Round(3);

                            oks[0] = _analyzer.IsSpecInOut(results[0], spec1LL, spec1UL);
                            oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                            oks[2] = oks[1];
                        }
                        break;

                }
            }
            catch (Exception ex)
            {
                Debugs.Get.RTPM.Error(ex);
            }
        }

        private void GetSpecIn_Div(int ch, int sectionIndex, double mindist, double maxdist, double peakTemp, ref double[] results, ref bool[] oks)
        {
            var timeLL = _analyzer.ConvertDistanceToTime(mindist);
            var timeUL = _analyzer.ConvertDistanceToTime(maxdist);
            var spec1LL = _main.UiRecipePage.GetSectRow1Lcl(sectionIndex);
            var spec1UL = _main.UiRecipePage.GetSectRow1Ucl(sectionIndex);
            var spec2LL = _main.UiRecipePage.GetSectRow2Lcl(sectionIndex);
            var spec2UL = _main.UiRecipePage.GetSectRow2Ucl(sectionIndex);
            if (sectionIndex == Pv.SECT1 && _main.UiRecipePage.IsRamp1TimeCriterionEnabled())
            {
                spec2LL = _main.UiRecipePage.GetRamp1SlopeLcl();
                spec2UL = _main.UiRecipePage.GetRamp1SlopeUcl();
            }
            var pwiLimit = _main.UiRecipePage.PwiLimitWithPercent;
            var isRamp2_useSoak2Lcl = _main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3();
            var isRamp2_UsePeak = _main.UiRecipePage.ChkRamp2UsePeakTemp();
            var soak2LL = _main.UiRecipePage.GetSectRow1Lcl(Pv.SECT4);
            var isCool1_UsePeakTemp = _main.UiRecipePage.GetUseSect5TempAsLowerBoundAtSect6();

            switch (sectionIndex)
            {
                case Pv.SECT1:
                    {
                        results[0] = timeUL - timeLL;
                        results[2] = _analyzer.ComputeSlopeDiv(_foundRamp1Temperatures[ch], PREF.Get().Ramp1Unit);
                        results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);
                        results[2] = results[2].Round(3);

                        var diffTemp = spec1UL - spec1LL;
                        var timeLcl = (diffTemp / spec2UL).Round(3);
                        var timeUcl = (diffTemp / spec2LL).Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], timeLcl, timeUcl);   // time
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);// pwi
                        oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL); // slope
                    }
                    break;
                case Pv.SECT3:
                    {
                        results[0] = timeUL - timeLL;
                        results[2] = _analyzer.ComputeSlopeDiv(_foundRamp2Temperatures[ch], PREF.Get().Ramp2Unit);
                        results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);
                        results[2] = results[2].Round(3);

                        var diffTemp = spec1UL - spec1LL;
                        if (isRamp2_UsePeak)
                        {
                            diffTemp = peakTemp - spec1LL;
                        }
                        if (isRamp2_useSoak2Lcl)
                        {
                            diffTemp = soak2LL - spec1LL;
                        }
                        var timeLcl = (diffTemp / spec2UL).Round(3);
                        var timeUcl = (diffTemp / spec2LL).Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], timeLcl, timeUcl);    // time
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit); // pwi
                        oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL);  // slope
                    }
                    break;
                case Pv.SECT6:
                    {
                        results[0] = timeUL - timeLL;
                        results[2] = _analyzer.ComputeSlopeDiv_Cool(_foundCoolTemperatures[ch], PREF.Get().CoolUnit);
                        results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);
                        results[2] = results[2].Round(3);

                        var diffTemp = spec1UL - spec1LL;
                        if (isCool1_UsePeakTemp)
                        {
                            diffTemp = spec1UL - peakTemp;
                        }
                        var timeLcl = Math.Abs(diffTemp / spec2UL).Round(3);
                        var timeUcl = Math.Abs(diffTemp / spec2LL).Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], timeLcl, timeUcl);    // time  
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit); // pwi
                        oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL);  // slope
                    }
                    break;
                case Pv.SECT2:
                    {
                        results[0] = timeUL - timeLL;
                        results[1] = _analyzer.ComputePwi(results[0], spec2LL, spec2UL);                                  //  pwi
                        results[2] = _analyzer.ComputeSlopeDiv(_foundSoak1Temperatures[ch], PREF.Get().Ramp1Unit);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);
                        results[2] = results[2].Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], spec2LL, spec2UL);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = oks[1];
                    }
                    break;
                case Pv.SECT4:
                    {
                        results[0] = timeUL - timeLL;
                        results[1] = _analyzer.ComputePwi(results[0], spec2LL, spec2UL);                                  // pwi

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], spec2LL, spec2UL);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = oks[1];
                    }
                    break;
                case Pv.SECT5:
                    {
                        results[0] = peakTemp;
                        results[1] = _analyzer.ComputePwi(peakTemp, spec1LL, spec1UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], spec1LL, spec1UL);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = oks[1];
                    }
                    break;
            }
        }

        private void GetSpecIn_DeltaT(int ch, int sectionIndex, double mindist, double maxdist, double peakTemp, ref double[] results, ref bool[] oks)
        {
            var timeLL = _analyzer.ConvertDistanceToTime(mindist);
            var timeUL = _analyzer.ConvertDistanceToTime(maxdist);
            var spec1LL = _main.UiRecipePage.GetSectRow1Lcl(sectionIndex);
            var spec1UL = _main.UiRecipePage.GetSectRow1Ucl(sectionIndex);
            var spec2LL = _main.UiRecipePage.GetSectRow2Lcl(sectionIndex);
            var spec2UL = _main.UiRecipePage.GetSectRow2Ucl(sectionIndex);
            if (sectionIndex == Pv.SECT1 && _main.UiRecipePage.IsRamp1TimeCriterionEnabled())
            {
                spec2LL = _main.UiRecipePage.GetRamp1SlopeLcl();
                spec2UL = _main.UiRecipePage.GetRamp1SlopeUcl();
            }
            var pwiLimit = _main.UiRecipePage.PwiLimitWithPercent;
            var isRamp2_useSoak2Lcl = _main.UiRecipePage.GetUseSect4TempAsUpperBoundAtSect3();
            var isRamp2_UsePeak = _main.UiRecipePage.ChkRamp2UsePeakTemp();
            var soak2LL = _main.UiRecipePage.GetSectRow1Lcl(Pv.SECT4);
            var isCool1_UsePeakTemp = _main.UiRecipePage.GetUseSect5TempAsLowerBoundAtSect6();

            switch (sectionIndex)
            {
                case Pv.SECT1:
                    {
                        #region ramp 1
                        results[0] = timeUL - timeLL;
                        results[2] = _analyzer.ComputeSlopeDeltaT(_foundRamp1Temperatures[ch], PREF.Get().Ramp1Unit);
                        results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);
                        results[2] = results[2].Round(3);

                        var diffTemp = spec1UL - spec1LL;
                        var minTime = (diffTemp / spec2UL).Round(3);
                        var maxTime = (diffTemp / spec2LL).Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], minTime, maxTime);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL);
                        #endregion
                    }
                    break;
                case Pv.SECT3:
                    {
                        #region ramp2
                        results[0] = timeUL - timeLL;
                        results[2] = _analyzer.ComputeSlopeDeltaT(_foundRamp2Temperatures[ch], PREF.Get().Ramp2Unit);
                        results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);
                        results[2] = results[2].Round(3);

                        var diffTemp = spec1UL - spec1LL;
                        if (isRamp2_UsePeak)
                        {
                            diffTemp = peakTemp - spec1LL;
                        }
                        if (isRamp2_useSoak2Lcl)
                        {
                            diffTemp = soak2LL - spec1LL;
                        }
                        var minTime = (diffTemp / spec2UL).Round(3);
                        var maxTime = (diffTemp / spec2LL).Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], minTime, maxTime);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL);
                        #endregion
                    }
                    break;
                case Pv.SECT6:
                    {
                        #region cool
                        results[0] = timeUL - timeLL;
                        results[2] = _analyzer.ComputeSlopeDeltaT_Cool(_foundCoolTemperatures[ch], PREF.Get().CoolUnit);
                        results[1] = _analyzer.ComputePwi(results[2], spec2LL, spec2UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);
                        results[2] = results[2].Round(3);

                        var diffTemp = spec1UL - spec1LL;
                        if (isCool1_UsePeakTemp)
                        {
                            diffTemp = spec1UL - peakTemp;
                        }
                        var minTime = (Math.Abs(diffTemp / spec2UL)).Round(3);
                        var maxTime = (Math.Abs(diffTemp / spec2LL)).Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], minTime, maxTime);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = _analyzer.IsSpecInOut(results[2], spec2LL, spec2UL);
                        #endregion
                    }
                    break;

                case Pv.SECT2:
                    {
                        results[0] = timeUL - timeLL;
                        results[1] = _analyzer.ComputePwi(results[0], spec2LL, spec2UL);
                        results[2] = _analyzer.ComputeSlopeDeltaT(_foundSoak1Temperatures[ch], PREF.Get().Ramp1Unit);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);
                        results[2] = results[2].Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], spec2LL, spec2UL);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = oks[1];
                    }
                    break;
                case Pv.SECT4:
                    {
                        results[0] = timeUL - timeLL;
                        results[1] = _analyzer.ComputePwi(results[0], spec2LL, spec2UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], spec2LL, spec2UL);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = oks[1];
                    }
                    break;
                case Pv.SECT5:
                    {
                        results[0] = peakTemp;
                        results[1] = _analyzer.ComputePwi(peakTemp, spec1LL, spec1UL);

                        results[0] = results[0].Round(3);
                        results[1] = results[1].Round(3);

                        oks[0] = _analyzer.IsSpecInOut(results[0], spec1LL, spec1UL);
                        oks[1] = _analyzer.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                        oks[2] = oks[1];
                    }
                    break;
            }
        }

        private void ChangeRcpParams(Mode mode, double[,,] temps, double[,,] times, RTPMsCustomPattern rcp)
        {
            if (rcp == null)
                return;

            if (mode.Equals(Mode.CH))
            {
                rcp.BoundaryTmpsCH = temps;
                rcp.BoundaryTimesCH = times;
            }
            else if (mode.Equals(Mode.TC))
            {
                rcp.BoundaryTmpsTC = temps;
                rcp.BoundaryTimesTC = times;
            }
        }

        private void RoundingAnalysisResults()
        {
            for (int idx = 2; idx < uiGridProfileResults.Rows.Count; idx++)
            {
                var gridRow = uiGridProfileResults.Rows[idx];
                for (int ci = 0; ci < gridRow.Cells.Count; ci++)
                {
                    var cell = gridRow.Cells[ci];
                    var value = 0d;

                    if (double.TryParse((string)cell.Value, out value))
                    {
                        cell.Value = value.ToString("0.0");
                    }
                    else
                    {
                        continue;
                    }
                }
            }
        }

        /// <summary>
        /// KIC Profiler X5 CSV 파일에서 언어별 섹션 제목 대신 TC 채널 헤더를 기준으로 온도 데이터를 읽는다.
        /// </summary>
        private void LoadDataFile_KicProfilerX5Csv(string filePath, ref double samplingTime, out List<double>[] rawTemps)
        {
            rawTemps = null;

            try
            {
                var lines = File.ReadAllLines(filePath);
                char separator = GetKicProfilerX5CsvSeparator(lines);
                var rows = lines.Select(line => ParseKicProfilerX5CsvLine(line, separator)).ToList();
                string diagnostic;
                LoadKicProfilerX5RowsWithDiagnostics(rows, ref samplingTime, out rawTemps, out diagnostic);
                Debugs.Get.RTPM.Info("[KIC 파일 읽기] " + filePath + " / " + diagnostic);
            }
            catch (Exception ex)
            {
                Debugs.Get.RTPM.Error(ex);
            }
        }

        private static string[] ParseKicProfilerX5CsvLine(string line)
        {
            return ParseKicProfilerX5CsvLine(line, ',');
        }

        private static char GetKicProfilerX5CsvSeparator(string[] lines)
        {
            char selected = ',';
            int bestChannels = 0;
            foreach (char separator in new[] { ',', ';', '\t' })
            {
                foreach (string line in lines)
                {
                    int channels = ParseKicProfilerX5CsvLine(line, separator).Count(value =>
                    {
                        int channel;
                        return value.IndexOfAny(new[] { ',', ';', '\t' }) < 0
                            && TryGetKicProfilerX5ChannelNumber(value, out channel) && channel <= Pv.CHANNEL_COUNT;
                    });
                    if (channels > bestChannels)
                    {
                        bestChannels = channels;
                        selected = separator;
                    }
                }
            }
            return selected;
        }

        private static string[] ParseKicProfilerX5CsvLine(string line, char separator)
        {
            var values = new List<string>();
            var value = new StringBuilder();
            var inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                var c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        value.Append(c);
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == separator && !inQuotes)
                {
                    values.Add(value.ToString());
                    value.Clear();
                }
                else
                {
                    value.Append(c);
                }
            }

            values.Add(value.ToString());
            return values.ToArray();
        }

        /// <summary>
        /// KIC Profiler X5 Excel 파일에서 언어별 섹션 제목 대신 TC 채널 헤더를 기준으로 온도 데이터를 읽는다.
        /// </summary>
        private void LoadDataFile_KicProfilerX5Excel(string filePath, ref double samplingTime, out List<double>[] rawTemps)
        {
            Excel.Application app = null;
            Excel.Workbook book = null;
            Excel.Worksheet sheet = null;
            Excel.Range usedRng = null;
            rawTemps = null;

            try
            {
                app = new Excel.Application();
                book = app.Workbooks.Open(filePath);
                sheet = book.Worksheets.get_Item(1) as Excel.Worksheet;

                usedRng = sheet.UsedRange;
                object[,] data = usedRng.Value as object[,];
                if (data == null)
                {
                    return;
                }

                int rowCnt = data.GetLength(0);
                int colCnt = data.GetLength(1);
                var rows = new List<string[]>(rowCnt);
                for (int row = 1; row <= rowCnt; row++)
                {
                    var values = new string[colCnt];
                    for (int col = 1; col <= colCnt; col++)
                    {
                        values[col - 1] = Convert.ToString(data[row, col]);
                    }
                    rows.Add(values);
                }
                string diagnostic;
                LoadKicProfilerX5RowsWithDiagnostics(rows, ref samplingTime, out rawTemps, out diagnostic);
                Debugs.Get.RTPM.Info("[KIC 파일 읽기] " + filePath + " / " + diagnostic);
            }
            catch (Exception ex)
            {
                Debugs.Get.RTPM.Error(ex);
            }
            finally
            {
                if (book != null) book.Close(false);
                if (app != null) app.Quit();

                ReleaseObject(usedRng);
                ReleaseObject(sheet);
                ReleaseObject(book);
                ReleaseObject(app);
            }
        }

        private sealed class KicProfileBlock
        {
            public int HeaderRow;
            public int TimeColumn = -1;
            public int Priority;
            public int EndDataRow;
            public bool HasInternalTemperature;
            public readonly Dictionary<int, int> ChannelColumns = new Dictionary<int, int>();
        }

        // CSV와 Excel은 같은 원본 표 및 시간축 판별을 사용한다.
        // 시간 정보가 없는 KIC2 파일은 기존 0.25초 간격을 유지한다.
        internal static void LoadKicProfilerX5Rows(List<string[]> rows, ref double samplingTime, out List<double>[] rawTemps)
        {
            string diagnostic;
            LoadKicProfilerX5RowsWithDiagnostics(rows, ref samplingTime, out rawTemps, out diagnostic);
        }

        internal static void LoadKicProfilerX5RowsWithDiagnostics(List<string[]> rows, ref double samplingTime,
            out List<double>[] rawTemps, out string diagnostic)
        {
            samplingTime = KicDefaultSamplingTime;
            rawTemps = null;
            diagnostic = "온도 데이터 표를 찾지 못했습니다.";
            if (rows == null || rows.Count == 0)
                return;

            KicProfileBlock selected = null;
            for (int row = 0; row < rows.Count; row++)
            {
                var values = rows[row];
                for (int col = 0; col < values.Length;)
                {
                    int channel;
                    if (!TryGetKicProfilerX5ChannelNumber(values[col], out channel) || channel > Pv.CHANNEL_COUNT)
                    {
                        col++;
                        continue;
                    }

                    int firstColumn = col;
                    var block = new KicProfileBlock { HeaderRow = row };
                    // 반복 채널 번호, 시간 열, 빈 열 또는 별도 제목부터 다음 표로 구분한다.
                    while (col < values.Length && TryGetKicProfilerX5ChannelNumber(values[col], out channel)
                        && channel <= Pv.CHANNEL_COUNT && !block.ChannelColumns.ContainsKey(channel)
                        && (col == firstColumn || !IsKicProfilerX5SectionStart(rows, row, col)))
                    {
                        block.ChannelColumns.Add(channel, col++);
                    }
                    int lastColumn = col - 1;
                    int timeColumn = firstColumn - 1;
                    while (timeColumn >= 0 && string.IsNullOrWhiteSpace(values[timeColumn])
                        && (row + 1 >= rows.Count || !HasKicProfilerX5NumericValue(rows[row + 1], timeColumn))) timeColumn--;
                    int trailingColumn = col;
                    int next = col + 1;
                    while (next < values.Length && string.IsNullOrWhiteSpace(values[next])) next++;
                    bool hasTrailingTime = col < values.Length
                        && (next >= values.Length || !TryGetKicProfilerX5ChannelNumber(values[next], out channel));
                    block.EndDataRow = row + 1;
                    while (block.EndDataRow < rows.Count
                        && (HasKicProfilerX5DataRow(rows[block.EndDataRow], block.ChannelColumns)
                            || HasKicProfilerX5NumericValue(rows[block.EndDataRow], timeColumn)
                            || (hasTrailingTime && HasKicProfilerX5NumericValue(rows[block.EndDataRow], trailingColumn))))
                    {
                        int nextChannel;
                        if (block.ChannelColumns.Values.Any(c => c < rows[block.EndDataRow].Length
                            && TryGetKicProfilerX5ChannelNumber(rows[block.EndDataRow][c], out nextChannel))) break;
                        block.EndDataRow++;
                    }
                    if (block.EndDataRow == row + 1)
                        continue;

                    // 시간 값이 일부 누락되어도 원본/가공 표 선택은 바뀌지 않는다.
                    block.HasInternalTemperature = col < values.Length
                        && string.IsNullOrWhiteSpace(values[col])
                        && HasKicProfilerX5NumericColumn(rows, row + 1, block.EndDataRow, col);

                    if (timeColumn >= 0 && IsKicProfilerX5TimeColumn(rows, block, timeColumn))
                        block.TimeColumn = timeColumn;
                    else if (col < values.Length && IsKicProfilerX5TimeColumn(rows, block, col))
                    {
                        // 다음 TC 표 바로 앞의 시간은 현재 표에서 가져오지 않는다.
                        if (hasTrailingTime)
                            block.TimeColumn = col;
                    }


                    int firstLabelColumn = block.TimeColumn >= 0 ? Math.Min(firstColumn, block.TimeColumn) : Math.Max(0, firstColumn - 1);
                    block.Priority = GetKicProfilerX5BlockPriority(rows, row, firstLabelColumn,
                        Math.Max(lastColumn, block.TimeColumn));
                    if (selected == null || IsPreferredKicProfilerX5Block(block, selected))
                        selected = block;
                }
            }

            if (selected == null)
                return;

            int firstDataRow = selected.HeaderRow + 1;
            int endDataRow = selected.EndDataRow;

            string timingReason;
            samplingTime = GetKicProfilerX5SamplingTime(rows, firstDataRow, endDataRow, selected.TimeColumn, out timingReason);
            diagnostic = string.Format(System.Globalization.CultureInfo.InvariantCulture,
                "선택 구간={0}, 읽은 영역 기준 머릿글 행={1}, 시간 열={2}, 채널 수={3}, 데이터 행={4}, 간격={5:0.######} sec, 근거={6}, PC 숫자 문화권={7}",
                selected.HasInternalTemperature ? "원본 배열" : selected.Priority > 0 ? "원시 온도" : selected.Priority < 0 ? "가공 온도" : "TC 온도",
                selected.HeaderRow + 1, selected.TimeColumn < 0 ? "없음" : (selected.TimeColumn + 1).ToString(System.Globalization.CultureInfo.InvariantCulture),
                selected.ChannelColumns.Count, endDataRow - firstDataRow, samplingTime, timingReason,
                System.Globalization.CultureInfo.CurrentCulture.Name);
            rawTemps = new List<double>[Pv.CHANNEL_COUNT];
            foreach (var channelColumn in selected.ChannelColumns.OrderBy(x => x.Key))
            {
                int col = channelColumn.Value;
                int channelIndex = channelColumn.Key - 1;
                double lastTemperature;
                // 미측정 채널은 비워 두고 다른 채널의 행 수와 시간축은 그대로 유지한다.
                if (!TryGetNextKicProfilerX5Temperature(rows, firstDataRow, endDataRow, col, out lastTemperature))
                    continue;
                rawTemps[channelIndex] = new List<double>(endDataRow - firstDataRow);
                for (int row = firstDataRow; row < endDataRow; row++)
                {
                    var values = rows[row];
                    double temperature;
                    if (TryGetKicProfilerX5Temperature(col < values.Length ? values[col] : null, out temperature))
                        lastTemperature = temperature;
                    rawTemps[channelIndex].Add(lastTemperature);
                }
            }

            if (!rawTemps.Any(x => x != null && x.Count > 0))
                rawTemps = null;
        }

        private static bool IsPreferredKicProfilerX5Block(KicProfileBlock candidate, KicProfileBlock selected)
        {
            // 명시적 원본/가공 구분이 있는 기존 파일은 종전 선택을 보존한다.
            if (candidate.Priority != selected.Priority)
                return candidate.Priority > selected.Priority;
            // 제목을 읽지 못하면 시간, TC 채널, 내부 온도 배열로 원본 표를 찾는다.
            if (candidate.HasInternalTemperature != selected.HasInternalTemperature)
                return candidate.HasInternalTemperature;
            // 같은 행의 여러 표는 KIC 내보내기 순서(원본, 보간, 예측)를 따른다.
            // 채널이 비어 있다고 뒤쪽의 더 많은 채널 표로 바꾸지 않는다.
            if (candidate.HeaderRow == selected.HeaderRow)
                return false;
            return candidate.EndDataRow - candidate.HeaderRow > selected.EndDataRow - selected.HeaderRow;
        }

        private static bool HasKicProfilerX5NumericValue(string[] row, int column)
        {
            double value;
            return column >= 0 && column < row.Length && TryGetKicProfilerX5Number(row[column], out value);
        }

        private static bool HasKicProfilerX5NumericColumn(List<string[]> rows, int firstRow, int endRow, int column)
        {
            int count = 0;
            for (int row = firstRow; row < endRow; row++)
            {
                double value;
                if (column < rows[row].Length && TryGetKicProfilerX5Number(rows[row][column], out value))
                    count++;
                else if (column < rows[row].Length && !string.IsNullOrWhiteSpace(rows[row][column]))
                    return false;
            }
            return count >= 2;
        }

        private static bool IsKicProfilerX5TimeColumn(List<string[]> rows, KicProfileBlock block, int column)
        {
            string header = NormalizeKicProfilerX5Header(rows[block.HeaderRow][column]);
            if (IsKicProfilerX5SecondsHeader(header)) return true;
            int channel;
            double number;
            if (header == "ROW" || header == "INDEX" || header == "SAMPLE"
                || header == "SAMPLENO" || header == "SAMPLENUMBER"
                || TryGetKicProfilerX5ChannelNumber(header, out channel)
                || TryGetKicProfilerX5Number(header, out number)) return false;
            // 시간 제목은 번역 문자열에 의존하지 않는다. 인접한 TC 표와 같은 행 수의
            // 증가하는 등간격 숫자 열만 시간으로 인정하며 행 번호는 제외한다.
            double interval;
            if (!TryGetKicProfilerX5Interval(rows, block.HeaderRow + 1, block.EndDataRow, column, out interval))
                return false;
            double first;
            TryGetKicProfilerX5Number(rows[block.HeaderRow + 1][column], out first);
            // 제목 없이 0,1,2 또는 1,2,3만 있으면 초인지 순번인지 구분할 수 없다.
            // KIC 원본 배열의 내부 온도 열도 없는 경우에는 기존 간격을 유지한다.
            return block.HasInternalTemperature || Math.Abs(interval - 1d) > 0.000001d
                || (Math.Abs(first) > 0.000001d && Math.Abs(first - 1d) > 0.000001d);
        }

        private static bool IsKicProfilerX5SectionStart(List<string[]> rows, int headerRow, int column)
        {
            for (int row = headerRow - 1; row >= 0; row--)
            {
                if (!rows[row].Any(value => !string.IsNullOrWhiteSpace(value)))
                    continue;
                string label = column < rows[row].Length ? NormalizeKicProfilerX5Header(rows[row][column]) : "";
                return label.Contains("BLRAWTEMPERATURE") || label == "RAW" || label == "RAWTEMPERATURE"
                    || label.Contains("RESAMPLED") || label.Contains("PREDICTED");
            }
            return false;
        }

        private static int GetKicProfilerX5BlockPriority(List<string[]> rows, int headerRow, int firstColumn, int lastColumn)
        {
            for (int row = headerRow - 1; row >= 0; row--)
            {
                bool hasLabel = false;
                int priority = 0;
                for (int col = firstColumn; col <= lastColumn && col < rows[row].Length; col++)
                {
                    string label = NormalizeKicProfilerX5Header(rows[row][col]);
                    if (label.Length == 0) continue;
                    hasLabel = true;
                    if (label.Contains("BLRAWTEMPERATURE")) return 2;
                    if (label == "RAW" || label == "RAWTEMPERATURE") priority = 1;
                    else if (label.Contains("RESAMPLED") || label.Contains("PREDICTED")) priority = -1;
                }
                // 가장 가까운 제목만 적용하여 앞쪽 원본 제목이 뒤쪽 표에 영향을 주지 않게 한다.
                if (hasLabel) return priority;
            }
            return 0;
        }

        private static string NormalizeKicProfilerX5Header(string value)
        {
            return new string((value ?? "").Where(c => !char.IsWhiteSpace(c) && c != '\uFEFF').ToArray()).ToUpperInvariant();
        }

        private static bool IsKicProfilerX5SecondsHeader(string value)
        {
            string header = NormalizeKicProfilerX5Header(value);
            return header == "SECONDS" || header == "SECOND" || header == "SEC" || header == "SECS"
                || header == "TIME(SEC)" || header == "TIME(SECONDS)" || header == "TIME(S)"
                || header == "TIME[SEC]" || header == "TIME[S]" || header == "TIME(초)"
                || header == "초" || header == "시간(초)" || header == "시간[초]";
        }

        private static double GetKicProfilerX5SamplingTime(List<string[]> rows, int firstRow, int endRow, int timeColumn, out string reason)
        {
            reason = "시간 열 또는 데이터 부족: 기존 0.25 sec 적용";
            if (timeColumn < 0 || endRow - firstRow < 2)
                return KicDefaultSamplingTime;

            reason = "시간 열의 누락·비정상·불규칙 값: 기존 0.25 sec 적용";
            double interval;
            if (!TryGetKicProfilerX5Interval(rows, firstRow, endRow, timeColumn, out interval))
                return KicDefaultSamplingTime;
            reason = "파일 시간 열의 일정한 간격";
            return interval;
        }

        private static bool TryGetKicProfilerX5Interval(List<string[]> rows, int firstRow, int endRow,
            int timeColumn, out double interval)
        {
            interval = 0d;
            if (timeColumn < 0 || endRow - firstRow < 2) return false;
            double previous = 0d;
            for (int row = firstRow; row < endRow; row++)
            {
                double seconds;
                if (timeColumn >= rows[row].Length || !TryGetKicProfilerX5Seconds(rows[row][timeColumn], out seconds))
                    return false;
                if (row > firstRow)
                {
                    double difference = seconds - previous;
                    if (difference <= 0d || double.IsInfinity(difference))
                        return false;
                    if (row == firstRow + 1)
                        interval = difference;
                    else if (Math.Abs(difference - interval) > Math.Max(0.000001d, interval * 0.00001d))
                        return false;
                }
                previous = seconds;
            }
            return true;
        }

        private static bool TryGetKicProfilerX5Seconds(string value, out double seconds)
        {
            return TryGetKicProfilerX5Number(value, out seconds);
        }

        private static bool TryGetKicProfilerX5Number(string value, out double number)
        {
            var style = System.Globalization.NumberStyles.Float;
            // CSV와 Excel 문자열 셀은 작성한 PC의 소수 구분자를 유지합니다.
            // 천 단위 구분은 허용하지 않아 30.5가 305로 바뀌지 않게 합니다.
            return (double.TryParse(value, style, System.Globalization.CultureInfo.InvariantCulture, out number)
                || double.TryParse(value, style, System.Globalization.CultureInfo.CurrentCulture, out number)
                || (value != null && value.IndexOf('.') < 0 && value.IndexOf(',') >= 0
                    && double.TryParse(value.Replace(',', '.'), style,
                        System.Globalization.CultureInfo.InvariantCulture, out number)))
                && !double.IsNaN(number) && !double.IsInfinity(number);
        }

        /// <summary>
        /// TC1, TC 1, TC1(Temp) 같은 헤더 문자열에서 채널 번호만 추출한다.
        /// </summary>
        private static bool TryGetKicProfilerX5ChannelNumber(object value, out int channel)
        {
            channel = 0;

            var text = Convert.ToString(value);
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            text = text.Trim().Replace(" ", "");
            if (!text.StartsWith("TC", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var digits = new StringBuilder();
            for (int i = 2; i < text.Length; i++)
            {
                if (char.IsDigit(text[i]))
                {
                    digits.Append(text[i]);
                }
                else if (digits.Length > 0)
                {
                    break;
                }
            }

            return digits.Length > 0 && int.TryParse(digits.ToString(), out channel) && channel > 0;
        }

        /// <summary>
        /// 선택된 TC 채널 컬럼 중 하나라도 값이 있으면 KIC Profiler X5 데이터 행으로 판단한다.
        /// </summary>
        private static bool HasKicProfilerX5DataRow(string[] values, Dictionary<int, int> channelColumns)
        {
            foreach (var channelColumn in channelColumns)
            {
                if (channelColumn.Value < values.Length && !string.IsNullOrWhiteSpace(values[channelColumn.Value]))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// KIC Profiler X5 온도 값은 양수만 유효 데이터로 사용한다.
        /// </summary>
        private static bool TryGetKicProfilerX5Temperature(object value, out double temperature)
        {
            temperature = 0d;
            if (value == null)
            {
                return false;
            }

            try
            {
                return TryGetKicProfilerX5Number(Convert.ToString(value,
                    System.Globalization.CultureInfo.CurrentCulture), out temperature) && temperature > 0d;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 첫 데이터가 비어 있거나 0 이하이면 아래 행에서 다음 유효 온도를 찾아 보정한다.
        /// </summary>
        private static bool TryGetNextKicProfilerX5Temperature(List<string[]> rows, int startRow, int endRow, int col, out double temperature)
        {
            for (int row = startRow; row < endRow; row++)
            {
                var values = rows[row];
                if (col < values.Length && TryGetKicProfilerX5Temperature(values[col], out temperature))
                {
                    return true;
                }
            }

            temperature = 0d;
            return false;
        }

        private void uiBtnShowTcSensorEditor_Click(object sender, EventArgs e)
        {
            if (uiDlgTcSensorEditor == null || uiDlgTcSensorEditor.IsDisposed)
            {
                uiDlgTcSensorEditor = new TcSensorEditor();
            }

            if (!uiDlgTcSensorEditor.Visible)
            {
                uiDlgTcSensorEditor.SetZoneSvs(_main.Cfg.SetZoneSize, _reflowZoneSvs);
                uiDlgTcSensorEditor.Show(this);
            }
        }

        // 2026-03-20 ssy : C# 7.3 환경에서 기존 PCB 이동 마커 이미지 대신 벡터 드로잉으로 대체하는 방식 추가
        // 기존 pcb.png 이미지를 불러오는 부분이 주석되어 있었음
        #region pcb 이동 마커 벡터 드로잉

        /// <summary>
        /// 기존에 사용하던 이미지가 21x4 픽셀 이었기 때문에 해당 이미지 느낌이 나도록 벡터로 직접 그리는 방식으로 PCB 이동 마커를 구현
        /// </summary>
        private void InstallVectorPcbMoveMarker21x4_AllPoints_CSharp73()
        {
            // InitializeAll이 여러 번 호출되는 레거시 구조에서
            // PostPaint 이벤트가 중복 구독되면 마커가 겹쳐 그려지고 성능도 급격히 하락
            // 따라서 최초 1회만 설치되도록 가드
            if (_pcbMarkerInstalled) return;
            _pcbMarkerInstalled = true;

            // 기존 MarkerImage 기반 렌더링이 남아있으면 중복 표시가 발생
            // MarkerStyle을 None으로 끄고 MarkerImage도 제거
            if (uiSeriesPcbMove != null)
            {
                uiSeriesPcbMove.MarkerStyle = MarkerStyle.None;
                uiSeriesPcbMove.MarkerImage = string.Empty;
            }

            // PostPaint는 Chart가 그려진 뒤 호출되므로
            // 우리가 원하는 위치에 "최종 오버레이"처럼 마커를 그림.
            uiProfileChart.PostPaint += UiProfileChart_PostPaint_Pcb21x4_AllPoints_CSharp73;

            // 이벤트 해제 + 브러시 Dispose(레거시 안정성)
            this.Disposed += YourFormOrControl_Disposed_PcbVector;
        }

        private void YourFormOrControl_Disposed_PcbVector(object sender, EventArgs e)
        {
            // PostPaint 핸들러 제거
            try { uiProfileChart.PostPaint -= UiProfileChart_PostPaint_Pcb21x4_AllPoints_CSharp73; } catch { }

            // 필드 브러시 dispose
            try { _pcbTopBase.Dispose(); } catch { }
            try { _pcbSide.Dispose(); } catch { }
            try { _pcbStrip1.Dispose(); } catch { }
            try { _pcbStrip2.Dispose(); } catch { }

            // 중복 호출 방지용 핸들러 제거
            try { this.Disposed -= YourFormOrControl_Disposed_PcbVector; } catch { }
        }

        private void UiProfileChart_PostPaint_Pcb21x4_AllPoints_CSharp73(object sender, ChartPaintEventArgs e)
        {
            // C# 7.3: is not 패턴 대신 as 캐스팅
            ChartArea area = e.ChartElement as ChartArea;
            if (area == null) return;

            // 타겟 시리즈: PCB 이동 시리즈
            Series series = uiSeriesPcbMove;
            if (series == null || !series.Enabled) return;
            if (series.Points == null || series.Points.Count == 0) return;

            // Chart에 ChartArea가 여러 개 있을 수 있다.
            // 현재 그려지고 있는 area가 series가 속한 area인지 확인해서 다른 영역에 그리지 않도록 한다.
            if (!string.Equals(series.ChartArea, area.Name, StringComparison.Ordinal))
                return;

            // 3D 차트는 좌표계가 달라져 ValueToPixelPosition 기반 그리기가 어긋날 수 있다.
            // 레거시 안정성 우선으로 3D에서는 커스텀 마커를 비활성한다.
            if (area.Area3DStyle.Enable3D) return;

            Graphics g = e.ChartGraphics.Graphics;
            if (g == null) return;

            // 플롯 영역 밖(축 라벨/타이틀 영역)까지 그려지는 것을 방지하기 위해
            // InnerPlotPosition 기준으로 "플롯 사각형 픽셀 좌표"를 얻어 Clip한다.
            RectangleF plotRect = GetPlotRectPixels(uiProfileChart, area);

            // 렌더링 설정 저장 (다른 시리즈/차트 요소에 영향 주지 않기 위해 복구 필수)
            Region oldClip = null;
            SmoothingMode oldSmooth = g.SmoothingMode;
            PixelOffsetMode oldPixOff = g.PixelOffsetMode;
            InterpolationMode oldInterp = g.InterpolationMode;

            try
            {
                // 현재 클립 상태 백업 후 플롯 영역으로 제한
                oldClip = g.Clip != null ? g.Clip.Clone() : null;
                g.SetClip(plotRect);

                // 21x4 픽셀 느낌 + 성능 우선
                g.SmoothingMode = SmoothingMode.None;
                g.PixelOffsetMode = PixelOffsetMode.Half;
                g.InterpolationMode = InterpolationMode.NearestNeighbor;

                // Secondary axis 사용 여부를 반영하여 올바른 Axis를 선택한다.
                Axis ax = (series.XAxisType == AxisType.Secondary) ? area.AxisX2 : area.AxisX;
                Axis ay = (series.YAxisType == AxisType.Secondary) ? area.AxisY2 : area.AxisY;

                // DPI 스케일 반영:
                // 레거시/신규 환경(윈도우 배율, 고DPI)에서 21x4가 지나치게 작거나 커지지 않도록
                // 96DPI 기준 배율을 적용한다.
                float dpiScale = g.DpiX / 96f;

                // 원본 이미지 크기(21x4) 비율을 유지한 렌더링 크기(픽셀)
                float w = PCB_W * dpiScale;
                float h = PCB_H * dpiScale;

                // 원본 이미지 느낌을 살리기 위해 "비스듬한 슬랜트" 및 "두께"를
                // 21x4 기준 픽셀 단위로 맞춘다.
                float slant = Math.Max(1f, (float)Math.Round(2f * dpiScale));
                float thick = Math.Max(1f, (float)Math.Round(1f * dpiScale));

                float pad = Math.Max(w, h) * 1.2f;

                // 상단 하이라이트 라인용 Pen
                // C# 7.3: using 선언 대신 using(...) 블록
                using (Pen hiPen = new Pen(Color.FromArgb(110, 255, 255, 255), Math.Max(1f, dpiScale)))
                {
                    // "리플로우에 투입된 PCB 개수만큼" 차트에 흘러가는 모습을 보여줘야 하므로
                    // 마지막 1개만이 아니라 시리즈 포인트 전체를 그린다.
                    for (int i = 0; i < series.Points.Count; i++)
                    {
                        DataPoint p = series.Points[i];
                        if (p == null || p.IsEmpty) continue;
                        if (p.YValues == null || p.YValues.Length == 0) continue;

                        double yv = p.YValues[0];
                        if (double.IsNaN(yv) || double.IsInfinity(yv)) continue;

                        // 데이터 값 → 픽셀 좌표 변환
                        float cx = (float)ax.ValueToPixelPosition(p.XValue);
                        float cy = (float)ay.ValueToPixelPosition(yv);

                        // 화면 밖 포인트는 생략(성능 + 불필요 렌더링 방지)
                        if (cx < plotRect.Left - pad || cx > plotRect.Right + pad ||
                            cy < plotRect.Top - pad || cy > plotRect.Bottom + pad)
                            continue;

                        // 할당 최소화(배열 재사용) 방식으로 PCB를 그린다.
                        DrawPcb21x4_NoAlloc(g, cx, cy, w, h, slant, thick, hiPen);
                    }
                }
            }
            catch
            {
                // 안정성 우선: 페인트 예외 삼킴
            }
            finally
            {
                // 렌더링 옵션 원복 (차트의 다른 요소들 렌더링에 영향 방지)
                g.SmoothingMode = oldSmooth;
                g.PixelOffsetMode = oldPixOff;
                g.InterpolationMode = oldInterp;

                if (oldClip != null)
                {
                    g.SetClip(oldClip, CombineMode.Replace);
                    oldClip.Dispose();
                }
                else
                {
                    g.ResetClip();
                }
            }
        }

        /// <summary>
        /// 포인트마다 배열 생성 없이 그리기
        /// 
        /// MarkerImage(21x4 png)의 형태를 도형으로 근사한다.
        /// 포인트마다 new[] 배열을 생성하지 않고, 미리 만들어 둔 PointF 버퍼(_topPts/_sidePts/_stripPts)를 재사용한다.
        /// 작은 크기(21x4)에서 그라데이션 브러시는 오히려 비용/흐림이 생길 수 있어,
        /// 우측에 2단 음영 스트립(단색 폴리곤 2개)으로 "톤 변화" 느낌만 유지한다.
        /// </summary>
        /// <param name="g"></param>
        /// <param name="cx"></param>
        /// <param name="cy"></param>
        /// <param name="w"></param>
        /// <param name="h"></param>
        /// <param name="slant"></param>
        /// <param name="thick"></param>
        /// <param name="hiPen"></param>
        private void DrawPcb21x4_NoAlloc(Graphics g, float cx, float cy, float w, float h, float slant, float thick, Pen hiPen)
        {
            // MarkerImage와 유사하게 "중심 기준"으로 배치한다.
            // (기존 레거시에서 앵커가 하단 기준이었다면 y0 계산을 조정하면 된다.)
            float x0 = (float)Math.Round(cx - w / 2f);
            float y0 = (float)Math.Round(cy - h / 2f);

            // 윗면(평행사변형) 4점
            // p1----p2
            //  |    |
            // p4----p3
            float p1x = x0 + slant, p1y = y0;
            float p2x = x0 + w, p2y = y0;
            float p3x = x0 + w - slant, p3y = y0 + h - thick;
            float p4x = x0, p4y = y0 + h - thick;

            // 아랫면(두께)용 하단 점
            float p3bx = p3x, p3by = p3y + thick;
            float p4bx = p4x, p4by = p4y + thick;

            // side
            // [측면] p4 → p3 → p3b → p4b
            _sidePts[0] = new PointF(p4x, p4y);
            _sidePts[1] = new PointF(p3x, p3y);
            _sidePts[2] = new PointF(p3bx, p3by);
            _sidePts[3] = new PointF(p4bx, p4by);
            g.FillPolygon(_pcbSide, _sidePts);

            // top
            _topPts[0] = new PointF(p1x, p1y);
            _topPts[1] = new PointF(p2x, p2y);
            _topPts[2] = new PointF(p3x, p3y);
            _topPts[3] = new PointF(p4x, p4y);
            g.FillPolygon(_pcbTopBase, _topPts);

            // [우측 음영 2단]
            // 작은 픽셀에서 그라데이션 대신 2단으로 톤 변화를 준다.
            AddRightShadeStrips(p1x, p1y, p2x, p2y, p3x, p3y, p4x, p4y);
            g.FillPolygon(_pcbStrip1, _strip1Pts);
            g.FillPolygon(_pcbStrip2, _strip2Pts);

            // [하이라이트]
            // png의 상단 밝은 느낌을 모사하기 위해 상단 에지에 라인을 그린다.
            g.DrawLine(hiPen, p1x, p1y, p2x, p2y);
        }

        /// <summary>
        /// 우측 음영 폴리곤(2단 스트립)을 계산한다.
        /// - strip1: 오른쪽 30% 영역
        /// - strip2: 오른쪽 15% 영역(더 진한 영역)
        /// </summary>
        private void AddRightShadeStrips(float p1x, float p1y, float p2x, float p2y, float p3x, float p3y, float p4x, float p4y)
        {
            FillStrip(_strip1Pts, p1x, p1y, p2x, p2y, p4x, p4y, p3x, p3y, 0.70f);
            FillStrip(_strip2Pts, p1x, p1y, p2x, p2y, p4x, p4y, p3x, p3y, 0.85f);
        }

        /// <summary>
        /// 평행사변형(p1-p2-p3-p4)에서 오른쪽 영역을 잘라 "세로 스트립" 폴리곤을 만든다.
        /// t=0.70이면 오른쪽 30% 영역을 의미한다.
        /// 결과 폴리곤은 [topCut, p2, p3, bottomCut] 순서로 채워진다.
        /// </summary>
        private static void FillStrip(PointF[] buf,
            float a1x, float a1y, float a2x, float a2y,
            float b1x, float b1y, float b2x, float b2y,
            float t)
        {
            float tcx = a1x + (a2x - a1x) * t;
            float tcy = a1y + (a2y - a1y) * t;

            float bcx = b1x + (b2x - b1x) * t;
            float bcy = b1y + (b2y - b1y) * t;

            buf[0] = new PointF(tcx, tcy);
            buf[1] = new PointF(a2x, a2y);
            buf[2] = new PointF(b2x, b2y);
            buf[3] = new PointF(bcx, bcy);
        }

        /// <summary>
        /// ChartArea의 InnerPlotPosition 기준으로 "실제 플롯 영역"의 픽셀 사각형을 계산한다.
        /// - ChartArea.Position: 차트 전체 대비 %
        /// - InnerPlotPosition : ChartArea 내부 대비 %
        ///
        /// 이 사각형으로 Clip을 걸면
        /// 축 라벨/타이틀 영역까지 마커가 그려지는 문제를 막을 수 있다.
        /// </summary>
        private static RectangleF GetPlotRectPixels(Chart chart, ChartArea area)
        {
            ElementPosition pos = area.Position;
            ElementPosition inner = area.InnerPlotPosition;

            float cw = chart.ClientSize.Width;
            float ch = chart.ClientSize.Height;

            float areaX = (pos.X / 100f) * cw;
            float areaY = (pos.Y / 100f) * ch;
            float areaW = (pos.Width / 100f) * cw;
            float areaH = (pos.Height / 100f) * ch;

            float plotX = areaX + (inner.X / 100f) * areaW;
            float plotY = areaY + (inner.Y / 100f) * areaH;
            float plotW = (inner.Width / 100f) * areaW;
            float plotH = (inner.Height / 100f) * areaH;

            return new RectangleF(plotX, plotY, plotW, plotH);
        }

        #endregion




        private DataGridViewCell GetFirstVisibleProfileCell()
        {
            if (uiGridProfileResults == null || uiGridProfileResults.RowCount == 0 || uiGridProfileResults.ColumnCount == 0)
            {
                return null;
            }

            for (int row = 2; row < uiGridProfileResults.RowCount; row++)
            {
                if (!uiGridProfileResults.Rows[row].Visible)
                {
                    continue;
                }

                if (uiGridProfileResults.Columns[0].Visible)
                {
                    return uiGridProfileResults[0, row];
                }
            }

            return null;
        }

        private DataGridViewCell GetActiveProfileCell(int rowIndex = -1, int columnIndex = -1)
        {
            if (uiGridProfileResults == null || uiGridProfileResults.RowCount == 0 || uiGridProfileResults.ColumnCount == 0)
            {
                return null;
            }

            if (rowIndex >= 0 && columnIndex >= 0 &&
                rowIndex < uiGridProfileResults.RowCount &&
                columnIndex < uiGridProfileResults.ColumnCount &&
                uiGridProfileResults.Rows[rowIndex].Visible &&
                uiGridProfileResults.Columns[columnIndex].Visible)
            {
                return uiGridProfileResults[columnIndex, rowIndex];
            }

            var currentCell = uiGridProfileResults.CurrentCell;
            if (currentCell != null &&
                currentCell.RowIndex >= 0 &&
                currentCell.ColumnIndex >= 0 &&
                uiGridProfileResults.Rows[currentCell.RowIndex].Visible &&
                uiGridProfileResults.Columns[currentCell.ColumnIndex].Visible)
            {
                return currentCell;
            }

            if (uiGridProfileResults.SelectedCells != null && uiGridProfileResults.SelectedCells.Count > 0)
            {
                var selectedCell = uiGridProfileResults.SelectedCells[0];
                if (selectedCell != null &&
                    selectedCell.RowIndex >= 0 &&
                    selectedCell.ColumnIndex >= 0 &&
                    uiGridProfileResults.Rows[selectedCell.RowIndex].Visible &&
                    uiGridProfileResults.Columns[selectedCell.ColumnIndex].Visible)
                {
                    return selectedCell;
                }
            }

            return GetFirstVisibleProfileCell();
        }

        private void EnsureProfileGridCurrentCell()
        {
            if (uiGridProfileResults == null || uiGridProfileResults.RowCount == 0 || uiGridProfileResults.ColumnCount == 0)
            {
                return;
            }

            var cell = GetActiveProfileCell();
            if (cell == null)
            {
                return;
            }

            if (uiGridProfileResults.CurrentCell != cell)
            {
                uiGridProfileResults.CurrentCell = cell;
            }

            uiGridProfileResults.ClearSelection();
            cell.Selected = true;
        }

        private bool HasSelectedRecipeRangeCell()
        {
            var cell = GetActiveProfileCell();
            if (cell == null)
            {
                return false;
            }

            if (cell.RowIndex < 0 || cell.ColumnIndex < 0)
            {
                return false;
            }

            if (GetIndexFromStartEnd(cell.ColumnIndex) >= 0)
            {
                return true;
            }

            if (cell.ColumnIndex == 0 && cell.RowIndex > 1)
            {
                return true;
            }

            return false;
        }
    }
}
