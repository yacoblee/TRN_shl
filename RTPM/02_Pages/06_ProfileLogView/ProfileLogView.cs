using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using NamkangControls;
using RTPM.RunProfile;
using TsmReference;

namespace RTPM.ViewProfile
{
    public partial class ProfileLogView : UserControl
    {
        private IMainForm _IMain;
        private UisysChannelResult[] _uisysChannelResults = new UisysChannelResult[Pv.CHANNEL_COUNT];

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

        private List<double>[] _foundRamp1Temperatures = new List<double>[Pv.CHANNEL_COUNT];
        private List<double>[] _foundRamp2Temperatures = new List<double>[Pv.CHANNEL_COUNT];
        private List<double>[] _foundSoak1Temperatures = new List<double>[Pv.CHANNEL_COUNT];
        private List<double>[] _foundSoak2Temperatures = new List<double>[Pv.CHANNEL_COUNT];
        private List<double>[] _foundCoolTemperatures = new List<double>[Pv.CHANNEL_COUNT];


        #region Variables
        [System.Runtime.InteropServices.DllImport("gdi32.dll")]
        public static extern long BitBlt(IntPtr hdcDest, int nXDest, int nYDest, int nWidth, int nHeight, IntPtr hdcSrc, int nXSrc, int nYSrc, int dwRop);

        public static String NA = Langs.RUN_PROFILE_SPEC_OVER_RANGE;

        public static Color BACK_ERROR1_COLOR = Color.Pink;
        public static Color BACK_ERROR2_COLOR = Color.Red;
        public static Color BACK_OK_COLOR = Color.White;
        public static Color BACK_OK_HEADER_COLOR = Color.FromArgb(240, 240, 240);
        public static Color BACK_HIGHLIGHT_COLOR = Color.Lime;
        public static Color BACK_SPECOUT_COLOR = Color.IndianRed;
        public static Color FORE_ERROR2_COLOR = Color.Pink;
        public static Color FORE_ERROR1_COLOR = Color.DarkRed;
        public static Color FORE_OK_COLOR = Color.Black;

        private const int UNIT_DISTANCE = 0;
        private const int DISTANCE_MIN = 400;
        private const int ZONE_ALPHA = 20;
        private const int TC_DIFF_MIN = 2;
        private const int START_OFFSET = 200;

        public const int READY = 0;
        public const int SPEC_IN = 1;
        public const int SPEC_OUT = 2;

        private int _CellIdx1 = -1;
        private int _CellIdx2 = -1;
        private object _Selected1;
        private object _Selected2;

        private int _SelectedIdx_Unit = 0;
        private bool _hasManualXAxisRange;
        private int _Distance_FirstTC_FirstZone;

        private bool _IsSensorChanged = false;
        private bool _IsZoneChanged = false;

        private double[] _TCAllCoolDownMinRanges = new double[Pv.CHANNEL_COUNT * 2];
        private double[] _TCAllCoolDownMaxRanges = new double[Pv.CHANNEL_COUNT * 2];

        private double[,] _chTcLowerLimitDistances = new double[Pv.CHANNEL_COUNT * 2, Pv.SECTION_COUNT];
        private double[,] _chTcUpperLimitDistances = new double[Pv.CHANNEL_COUNT * 2, Pv.SECTION_COUNT];

        private double[,] _Ranges = new double[Pv.SECTION_COUNT, 2];

        private double[,] _temporaryFoundSectionRanges = new double[Pv.SECTION_COUNT, 2];
        private double[,] _foundSectionRanges = new double[Pv.SECTION_COUNT, 2];

        private bool[] _IsRcpRangeChanged = { false, false, false, false, false, false };
        private bool[] _IsFindAgain = { false, false, false, false, false, false };

        private string[] _SortRcpNames = { "SRT", "ST", "RUT", "RT", "M", "CDT" };

        private List<double> _sensorDistances = new List<double>();
        private List<double> _sensorTemperatures = new List<double>();
        private List<double> _chProfileDistances = new List<double>();
        private List<int[]> _CalibIdxData = new List<int[]>();
        private List<double> _ZoneDistList = new List<double>();
        private List<double> _ZoneTmpList = new List<double>();
        private List<double> _UseChannelIdxList = new List<double>();
        private List<double>[] _tcProfileTemperatures = new List<double>[Pv.CHANNEL_COUNT];

        private Axis uiAxis_X1;
        private Axis uiAxis_X2;
        private Axis uiAxis_Y1;
        private Axis uiAxis_Y2;

        private Series[] uiSeriesProfileTCs = new Series[Pv.CHANNEL_COUNT];
        private Series[] uiSeriesProfileCHs = new Series[Pv.CHANNEL_COUNT];

        private Series uiSerieseZone;
        private Series uiSeriesChSensorTemperatures;
        private Series uiSeriesTcSensorTemperatures;

        private CheckBox[] uiCbxSectionViewOptions = new CheckBox[Pv.SECTION_COUNT];

        private ProfileViewForm uiFormProfileView;

        private RTPMsCustomPattern _Recipe;
        private RTPMsViewerOptionProperties _CFG;
        #endregion

        public ProfileLogView(
            ProfileViewForm profileViewer,
            RTPMsCustomPattern recipe,
            string name,
            RTPMsViewerOptionProperties properties,
            IMainForm iMain)
        {
            InitializeComponent();

            InitializeFoundSectionTemperatures();

            _IMain = iMain;

            this.Dock = DockStyle.Fill;
            uiFormProfileView = profileViewer;
            _CFG = properties;

            InitializeParameters();
            InitLanguage(properties);
            ChangeRecipe(recipe, name);
            ShowOptions(true);
            ChangeChartColor(properties.WhiteBackgroundChart);
        }

        private void InitializeParameters()
        {
            this.uiAxis_X1 = uiChart.ChartAreas[0].AxisX;
            this.uiAxis_X2 = uiChart.ChartAreas[0].AxisX2;
            this.uiAxis_Y1 = uiChart.ChartAreas[0].AxisY;
            this.uiAxis_Y2 = uiChart.ChartAreas[0].AxisY2;

            ReverseChartDistance(PREF.Get().IsChartReversed);

            this.uiSerieseZone = uiChart.Series[0];
            this.uiSeriesTcSensorTemperatures = uiChart.Series[1];
            this.uiSeriesChSensorTemperatures = uiChart.Series[2];


            uiCbxSectionViewOptions[0] = checkSoakRisingTime;
            uiCbxSectionViewOptions[1] = checkSoakTime;
            uiCbxSectionViewOptions[2] = checkRampUpTime;
            uiCbxSectionViewOptions[3] = checkReflowTime;
            uiCbxSectionViewOptions[4] = checkMaxTemp;
            uiCbxSectionViewOptions[5] = checkCoolDownTime;

            int count = Pv.CHANNEL_COUNT * 2 + 2;
            for (int i = 0; i < count; i++)
            {
                uiGridProfileResults.Rows.Add();
                uiGridProfileResults.Rows[i].Visible = i == 0 || i == 1;
            }
            uiGridProfileResults.Rows[0].Frozen = true;
            uiGridProfileResults.Rows[1].Frozen = true;

            AddViewOptions("Front Rear Sensor View", 4, true);
            AddViewOptions("Recipe Range View", 3, true);
            AddViewOptions("Zone", 2, false);
            AddViewOptions("Zone Temp", 5, false);
            AddViewOptions("Zone Grid", 4, false);
            AddViewOptions("RTPM Sensor", 0, true);
            AddViewOptions("RTPM Temp", 5, true);
            AddViewOptions("Standard Sensor", 1, true);
            AddViewOptions("Standard Temp", 5, true);

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                AddCHTCViewOptions(i);
                uiSeriesProfileCHs[i] = GetNewSerise(true);
                uiSeriesProfileTCs[i] = GetNewSerise(false);

                uiChart.Series.Add(uiSeriesProfileCHs[i]);
                uiChart.Series.Add(uiSeriesProfileTCs[i]);
            }

            for (int i = 0; i < uiCbxSectionViewOptions.Length; i++)
            {
                uiCbxSectionViewOptions[i].CheckedChanged += new EventHandler(recipeView_CheckedChanged);
            }

            uiChart.AxisScrollBarClicked += new EventHandler<ScrollBarEventArgs>(ScrollbarButtonAction);
            uiSplitContainer5.Panel2Collapsed = true;
        }

        private void InitLanguage(RTPMsViewerOptionProperties properties)
        {
            if (!string.IsNullOrEmpty(properties.Language))
            {
                uiCbx_Language.SelectedItem = properties.Language;
                ChangeLanguage(false);
            }
            this.uiCbx_Language.SelectedIndexChanged += new System.EventHandler(this.uiCbxLanguage_SelectedIndexChanged);
        }

        public void ChangeRecipe(RTPMsCustomPattern recipe, string name)
        {
            uiBtnInfo.Enabled = recipe != null;
            uiCbxUnit.Enabled = recipe != null;

            if (recipe != null)
            {
                _Recipe = recipe;
                UpdateDisplay();
            }
        }

        private void AddViewOptions(string name, int type, bool visible)
        {
            int i = uiGrid_ViewOption.Rows.Count;
            uiGrid_ViewOption.Rows.Add();
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrid_ViewOption.Rows[i].Cells[0];
            cell.Value = cell.FalseValue;
            uiGrid_ViewOption.Rows[i].Cells[1].Value = name;
            uiGrid_ViewOption.Rows[i].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            string v = type == 0 ? "━━━━━" : type == 1 ? "------" : type == 2 ? "┎━┒" : type == 3 ? "===" : type == 4 ? "∥" : type == 5 ? "ºC" : "";
            uiGrid_ViewOption.Rows[i].Cells[2].Value = v;
            uiGrid_ViewOption.Rows[i].Cells[2].Style.Font = new System.Drawing.Font("맑은 고딕", type == 1 ? 11F : 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte) (0)));
            uiGrid_ViewOption.Rows[i].Visible = visible;
        }

        private void CheckViewNameOptions(int i, string name)
        {
            uiGrid_ViewOption.Rows[i].Cells[1].Value = name;
        }

        private void CheckViewOptions(int i, bool check, Color color)
        {
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrid_ViewOption.Rows[i].Cells[0];
            cell.Value = check == true ? cell.TrueValue : cell.FalseValue;
            uiGrid_ViewOption.Rows[i].Cells[2].Style.ForeColor = color;
            uiGrid_ViewOption.Rows[i].Cells[2].Style.SelectionBackColor = Color.LightGray;
            uiGrid_ViewOption.Rows[i].Cells[2].Style.SelectionForeColor = color;
        }

        private void GridViewVisible(int i, bool b)
        {
            uiGrid_ViewOption.Rows[i].Visible = b;
        }

        private void GridViewNameColor(int i, Color c)
        {
            uiGrid_ViewOption.Rows[i].Cells[1].Style.ForeColor = c;
        }

        private void AddCHTCViewOptions(int i)
        {
            uiGrid_DataSelection.Rows.Add();
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrid_DataSelection.Rows[i].Cells[0];
            cell.Value = cell.FalseValue;
            uiGrid_DataSelection.Rows[i].Cells[1].Value = "TC" + (i + 1);
            uiGrid_DataSelection.Rows[i].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            uiGrid_DataSelection.Rows[i].Cells[2].Value = "━━━━━";
            uiGrid_DataSelection.Rows[i].Cells[2].Style.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte) (0)));

            cell = (DataGridViewCheckBoxCell) uiGrid_DataSelection.Rows[i].Cells[3];
            cell.Value = cell.FalseValue;
            uiGrid_DataSelection.Rows[i].Cells[4].Value = "CH" + (i + 1);
            uiGrid_DataSelection.Rows[i].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
            uiGrid_DataSelection.Rows[i].Cells[5].Value = "------";
            uiGrid_DataSelection.Rows[i].Cells[5].Style.Font = uiGrid_DataSelection.Rows[i].Cells[2].Style.Font;
        }

        private void CheckCHTCViewOptions(int i, bool check, Color color, bool check1, Color color1)
        {
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrid_DataSelection.Rows[i].Cells[0];
            cell.Value = check == true ? cell.TrueValue : cell.FalseValue;
            uiGrid_DataSelection.Rows[i].Cells[2].Style.ForeColor = color;
            uiGrid_DataSelection.Rows[i].Cells[2].Style.SelectionBackColor = Color.LightGray;
            uiGrid_DataSelection.Rows[i].Cells[2].Style.SelectionForeColor = color;

            cell = (DataGridViewCheckBoxCell) uiGrid_DataSelection.Rows[i].Cells[3];
            cell.Value = check1 == true ? cell.TrueValue : cell.FalseValue;
            uiGrid_DataSelection.Rows[i].Cells[5].Style.ForeColor = color1;
            uiGrid_DataSelection.Rows[i].Cells[5].Style.SelectionBackColor = Color.LightGray;
            uiGrid_DataSelection.Rows[i].Cells[5].Style.SelectionForeColor = color1;
        }

        private void GridCHTCViewVisible(int i, bool b, bool viewTCCheck, bool viewCHCheck)
        {
            uiGrid_DataSelection.Rows[i].Visible = b;
            ReDrawCHSeries(i);
            ReDrawTCSeries(i);
        }

        private void GridCHTCSetView(int i, bool viewTCCheck, bool viewCHCheck)
        {
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrid_DataSelection.Rows[i].Cells[0];
            cell.Value = viewTCCheck == true ? cell.TrueValue : cell.FalseValue;

            cell = (DataGridViewCheckBoxCell) uiGrid_DataSelection.Rows[i].Cells[3];
            cell.Value = viewCHCheck == true ? cell.TrueValue : cell.FalseValue;
        }

        private Color GetColor(int i)
        {
            return uiGrid_ViewOption.Rows[i].Cells[2].Style.ForeColor;
        }

        private Color GetColorTC(int i)
        {
            return uiGrid_DataSelection.Rows[i].Cells[2].Style.ForeColor;
        }

        private Color GetColorCH(int i)
        {
            return uiGrid_DataSelection.Rows[i].Cells[5].Style.ForeColor;
        }

        private Color GetColor(string s)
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

        private Series GetNewSerise(bool IsCH)
        {
            Series series = new Series();
            series.ChartType = SeriesChartType.Line;
            series.CustomProperties = "EmptyPointValue=Zero";
            series.EmptyPointStyle.IsValueShownAsLabel = false;
            series.IsVisibleInLegend = false;
            series.BorderDashStyle = IsCH ? ChartDashStyle.Dash : ChartDashStyle.Solid;
            series.Color = Color.Transparent;
            return series;
        }

        public void UpdateDisplay()
        {
            ChangeLanguage();

            if (uiFormProfileView.GetMain() != null)
            {
                uiCbxAutoView.Checked = uiFormProfileView.GetMain().UiSettingPage.IsAutoShowingProfileViewer;
            }
            else
            {
                uiCbxAutoView.Visible = false;
            }

            if (_Recipe == null)
            {
                return;
            }

            var views = _Recipe.SetGraphViews;
            var colors = _Recipe.SetGraphColors;

            for (int i = 0; i < views.Length; i++)
            {
                CheckViewOptions(i, views[i], GetColor(colors[i]));
            }

            var tccolors = _Recipe.SetColorTCChannel;
            var tcview = _Recipe.SetViewTCChannel;
            var chcolors = _Recipe.SetColorCHChannel;
            var chview = _Recipe.SetViewCHChannel;

            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                CheckCHTCViewOptions(i, tcview[i], GetColor(tccolors[i]), chview[i], GetColor(chcolors[i]));
            }

            var viewrecipe = _Recipe.SetViewRunProfileRecipe;

            for (int i = 0; i < uiCbxSectionViewOptions.Length; i++)
            {
                uiCbxSectionViewOptions[i].Checked = viewrecipe[i];
            }

            uiSeriese_Zone_Redraw();
            InitializeUiSeriesTcSensor();
            InitializeUiSeriesChSensor();

            if (!_hasManualXAxisRange)
            {
                uiCbxUnit.SelectedIndex = UNIT_DISTANCE;
                uiTbxDistanceRange.SetValue(_Recipe.MaxViewX);
            }
            uiTbxTempRange.SetValue(_Recipe.MaxViewY);

            SetAxisYMaximum();

            SetCalibrationDataAndEnabled();

            int unit = _Recipe.SetCvsUnit;
            uiTbxCvs.Text = MainForm.NotifyCVSValue(unit, _Recipe.SetCVSpeed).ToString() + "(" + MainForm.NotifyCVSValue(unit, _Recipe.SetMMICVSpeed).ToString() + ")";
            uiLblCvsUnit.Text = CFG.GetCvsUnitString(unit);
        }

        private void ScrollbarButtonAction(object sender, ScrollBarEventArgs e)
        {
            if (e.ButtonType == ScrollBarButtonType.ZoomReset)
            {
                e.IsHandled = true;

                uiAxis_X1.ScaleView.ZoomReset();
                uiAxis_X2.ScaleView.ZoomReset();
                uiAxis_Y1.ScaleView.ZoomReset();
                uiAxis_Y2.ScaleView.ZoomReset();
            }
        }

        private void InitRanges()
        {
            for (int i = 0; i < _chTcLowerLimitDistances.GetLength(0); i++)
            {
                for (int j = 0; j < _chTcLowerLimitDistances.GetLength(1); j++)
                {
                    _chTcLowerLimitDistances[i, j] = -1;
                    _chTcUpperLimitDistances[i, j] = -1;
                }
                _TCAllCoolDownMinRanges[i] = -1;
                _TCAllCoolDownMaxRanges[i] = -1;
            }

            ClearRange();
        }

        private void ClearRange()
        {
            for (int i = 0; i < 6; i++)
            {
                _Ranges[i, 0] = double.MaxValue;
                _Ranges[i, 1] = -1;
            }
        }

        private void SetRange(int index, int row)
        {
            ClearRange();

            if (index != -1)
            {
                bool b = false;
                if (index < Pv.CHANNEL_COUNT)
                {
                    b = IsViewCH(index);
                }
                else
                {
                    b = IsViewTC(index - Pv.CHANNEL_COUNT);
                }
                if (b)
                {
                    double min = _chTcLowerLimitDistances[index, row];
                    double max = _chTcUpperLimitDistances[index, row];
                    if (min > -1 && max > -1)
                    {
                        _Ranges[row, 0] = min < _Ranges[row, 0] ? min : _Ranges[row, 0];//min;
                        _Ranges[row, 1] = max > _Ranges[row, 1] ? max : _Ranges[row, 1];//max;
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
                        b = IsViewCH(i);
                    }
                    else
                    {
                        b = IsViewTC(i - Pv.CHANNEL_COUNT);
                    }
                    if (b)
                    {
                        double min = _chTcLowerLimitDistances[i, ii];
                        double max = _chTcUpperLimitDistances[i, ii];
                        if (min > -1 && max > -1)
                        {
                            _Ranges[ii, 0] = min < _Ranges[ii, 0] ? min : _Ranges[ii, 0];//min;
                            _Ranges[ii, 1] = max > _Ranges[ii, 1] ? max : _Ranges[ii, 1];//max;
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
                    _Ranges[i, 0] = uiCbxSectionViewOptions[i].Checked ? min : -1;
                    _Ranges[i, 1] = uiCbxSectionViewOptions[i].Checked ? max : -1;
                }
            }
        }

        public void SetCalibrationDataAndEnabled()
        {
            _sensorDistances.Clear();
            _sensorTemperatures.Clear();

            uiLbl_PwiLimit.Text = "PWI" + Langs.RECIPE_LIMIT + " " + _Recipe.SetPWIPercent + "%";

            uiAxis_X1_Init();
            uiAxis_Y2_Init();

            uiGrid_Analysis_InitTitle();
            InitializeColumnNames_GridProfileResults();

        gototo:

            InitRanges();

            _chProfileDistances.Clear();
            _CalibIdxData.Clear();
            _UseChannelIdxList.Clear();
            uiGrid_InOutTmp.Rows.Clear();

            for (int channel = 0; channel < Pv.CHANNEL_COUNT; channel++)
            {
                uiSeriesProfileCHs[channel].Points.Clear();
                uiSeriesProfileTCs[channel].Points.Clear();
                _tcProfileTemperatures[channel]?.Clear();

                // 뷰어 로그 파일에 저장되어 있는 CH 프로파일 데이터를 가져온다.
                var chTemperatures = _Recipe.GetProfileChData(channel);

                // 첫 번째 값과 마지막 값을 갱신한다.
                uiGrid_InOutTmp_Init(channel, chTemperatures, chTemperatures?.Count > 0);

                if (chTemperatures?.Count > 0)
                {
                    _tcProfileTemperatures[channel] = chTemperatures.ConvertAll(x => x);
                    _UseChannelIdxList.Add(channel);

                    // if the count of the calibration distance data was zero,
                    if (_chProfileDistances.Count == 0)
                    {
                        int index = 0, currentIndex = -1, preIndex = 0;
                        double nextDist = _Recipe.GetDistanceTCFromFirstTC(index + 1);
                        double currentTime = _Recipe.SetCalibrationStartTime;
                        bool isPointEnded = false;

                        for (int j = 0; j < chTemperatures.Count; j++)
                        {
                            double currentDist = TimeToDistance(currentTime);
                            _chProfileDistances.Add(currentDist);

                            if (!isPointEnded)
                            {
                                if (currentIndex == -1 && currentDist >= 0)
                                {
                                    currentIndex = j;
                                }

                                if (currentDist > nextDist)
                                {
                                    index++;

                                    if (_Recipe.SetTCChannelNo == index)
                                    {
                                        _CalibIdxData.Add(new int[] { preIndex, chTemperatures.Count - 1 });

                                        isPointEnded = true;
                                    }
                                    else
                                    {
                                        nextDist = _Recipe.GetDistanceTCFromFirstTC(index + 1);

                                        _CalibIdxData.Add(new int[] { preIndex, j - 1 });

                                        preIndex = currentIndex;
                                        currentIndex = j;
                                    }
                                }
                            }
                            currentTime += _Recipe.SetSamplingTime;
                        }

                        if (!isPointEnded && currentIndex < chTemperatures.Count)
                        {
                            _CalibIdxData.Add(new int[] { preIndex, chTemperatures.Count - 1 });

                            int indexcount = _CalibIdxData.Count;

                            if (_Recipe.SetTCChannelNo > indexcount && indexcount >= 2)
                            {
                                _CalibIdxData.Add(new int[] { ((int[]) _CalibIdxData[indexcount - 2])[1] + 1, chTemperatures.Count - 1 });
                            }
                        }
                    }

                    try
                    {
                        uiSeriesProfileCHs[channel].Points.DataBindXY(_chProfileDistances, _tcProfileTemperatures[channel]);
                        uiSeriesProfileTCs[channel].Points.DataBindXY(_chProfileDistances, _tcProfileTemperatures[channel]);
                    }
                    catch (InvalidOperationException)
                    {
                        CheckCalibrationDataLength(_Recipe.GetProfileChDataAll());
                        goto gototo;
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        CheckCalibrationDataLength(_Recipe.GetProfileChDataAll());
                        goto gototo;
                    }

                    // 구간 탐색
                    FindSections(_tcProfileTemperatures[channel], _chProfileDistances, channel);

                    // 구간 분석
                    for (int section = 0; section < Pv.SECTION_COUNT; section++)
                    {
                        var chLl = _chTcLowerLimitDistances[channel, section] = _foundSectionRanges[section, 0];
                        var chUl = _chTcUpperLimitDistances[channel, section] = _foundSectionRanges[section, 1];
                        var chPeak = uiSeriesProfileCHs[channel].Points.FindMaxByValue().YValues[0];

                        ComputeProfileResults($"CH {channel + 1}", channel, section, chLl, chUl, chPeak, false);

                        if (IsViewCH(channel) && chLl > -1 && chUl > -1)
                        {
                            _Ranges[section, 0] = chLl < _Ranges[section, 0] ? chLl : _Ranges[section, 0];
                            _Ranges[section, 1] = chUl > _Ranges[section, 1] ? chUl : _Ranges[section, 1];
                        }

                        var tcLl = _chTcLowerLimitDistances[Pv.CHANNEL_COUNT + channel, section] = _foundSectionRanges[section, 0];
                        var tcUl = _chTcUpperLimitDistances[Pv.CHANNEL_COUNT + channel, section] = _foundSectionRanges[section, 1];
                        var tcPeak = uiSeriesProfileTCs[channel].Points.FindMaxByValue().YValues[0];

                        ComputeProfileResults($"TC {channel + 1}", channel, section, tcLl, tcUl, tcPeak, false);

                        if (IsViewTC(channel) && tcLl > -1 && tcUl > -1)
                        {
                            _Ranges[section, 0] = tcLl < _Ranges[section, 0] ? tcLl : _Ranges[section, 0];
                            _Ranges[section, 1] = tcUl > _Ranges[section, 1] ? tcUl : _Ranges[section, 1];
                        }
                    }

                    GridCHTCViewVisible(channel, true, false, false);
                }
                else
                {
                    GridCHTCViewVisible(channel, false, false, false);
                    GridCHTCSetView(channel, false, false);
                }
            }

            UpdateUiGridSensorDiff();

            UpdateUiSeriesChSensorTemperatures();

            UpdateUiSeriesTcSensorTemperatures();
        }

        private void UpdateUiSeriesChSensorTemperatures()
        {
            uiSeriesChSensorTemperatures.Points.Clear();

            var chSensorTemperaturs = _Recipe.GetRefRtpmSensorTemps();

            GridViewVisible(7, chSensorTemperaturs?.Count > 0);
            GridViewVisible(8, chSensorTemperaturs?.Count > 0);

            for (int i = 0; i < chSensorTemperaturs?.Count; i++)
            {
                uiSeriesChSensorTemperatures.Points.AddXY(_Recipe.GetDistanceTCFromFirstTC(i), chSensorTemperaturs[i]);
            }
        }

        private void UpdateUiGridSensorDiff()
        {
            uiGridSensorDiff.Rows.Clear();

            var chSensorTemperature = _Recipe.GetRefRtpmSensorTemps();
            if (chSensorTemperature != null && chSensorTemperature.Count == _Recipe.SetTCChannelNo)
            {
                uiGridSensorDiff.Rows.Clear();
                for (int i = 0; i < chSensorTemperature.Count; i++)
                {
                    uiGridSensorDiff.Rows.Add();
                    uiGridSensorDiff.Rows[i].Resizable = DataGridViewTriState.False;
                    uiGridSensorDiff.Rows[i].Cells[0].Value = i + 1 + "";
                    uiGridSensorDiff.Rows[i].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    uiGridSensorDiff.Rows[i].Cells[1].Value = chSensorTemperature[i] + "º";
                    uiGridSensorDiff.Rows[i].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    uiGridSensorDiff.Rows[i].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    uiGridSensorDiff.Rows[i].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleRight;

                    _sensorDistances.Add(_Recipe.GetDistanceTCFromFirstTC(i));
                    _sensorTemperatures.Add(chSensorTemperature[i]);

                    UpdateUiGridSensorDiff(i, (double) chSensorTemperature[i]);
                }
            }
        }

        private void uiGrid_Analysis_InitTitle()
        {
            string[,] titles = _Recipe.SetRecipeTitles;

            for (int i = 0; i < titles.GetLength(0); i++)
            {
                string title = i == Pv.SECT1 && _Recipe.UseRamp1TimeCriterion ? "Soak Rising Time" : titles[i, 1];

                if (string.IsNullOrEmpty(title))
                {
                    title = titles[i, 0];
                }

                uiCbxSectionViewOptions[i].Text = title + "(" + _SortRcpNames[i] + ")";

                int[] index = ToStartEndPoints(i);

                for (int idx2 = index[0]; idx2 <= index[1]; idx2++)
                {
                    var header = uiGridProfileResults.Columns[idx2].HeaderCell;
                    header.Style.BackColor = ProfileDataView.colors2[i];
                    header.Style.ForeColor = Color.FromArgb(220, 220, 220);

                    if (idx2 == index[0])
                    {
                        header.Value = title;
                        header.ToolTipText = title;
                    }
                }
            }
        }

        private void uiGrid_InOutTmp_Init(int i, List<double> yData, bool use)
        {
            uiGrid_InOutTmp.Rows.Add();
            uiGrid_InOutTmp.Rows[i].Resizable = DataGridViewTriState.False;
            uiGrid_InOutTmp.Rows[i].Cells[0].Value = (i + 1);
            uiGrid_InOutTmp.Rows[i].Cells[0].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            uiGrid_InOutTmp.Rows[i].Cells[0].Style.ForeColor = use ? Color.Blue : Color.Black;
            uiGrid_InOutTmp.Rows[i].Cells[1].Value = use ? (Math.Round(yData[0], 2) + "ºC") : "NA";
            uiGrid_InOutTmp.Rows[i].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            uiGrid_InOutTmp.Rows[i].Cells[1].Style.ForeColor = use ? Color.Blue : Color.Black;
            uiGrid_InOutTmp.Rows[i].Cells[2].Value = use ? (Math.Round(yData[yData.Count - 1], 2) + "ºC") : "NA";
            uiGrid_InOutTmp.Rows[i].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            uiGrid_InOutTmp.Rows[i].Cells[2].Style.ForeColor = use ? Color.Blue : Color.Black;
        }

        public void UpdateUiSeriesTcSensorTemperatures()
        {
            for (int tcSensorIndex = 0; tcSensorIndex < _Recipe.SetSensorCurrentTemps.Count; tcSensorIndex++)
            {
                var curSensorTemp = (double)_Recipe.SetSensorCurrentTemps[tcSensorIndex];
                var startDistance = _Recipe.SetDistanceSensor;
                var preDistance = _Recipe.GetDistanceTCFromFirstTC(tcSensorIndex - 1);
                var curDistance = _Recipe.GetDistanceTCFromFirstTC(tcSensorIndex);
                var pstDistance = _Recipe.GetDistanceTCFromFirstTC(tcSensorIndex + 1);

                if (tcSensorIndex < _Recipe.SetTCChannelNo)
                {
                    if (_sensorTemperatures.Count < _Recipe.SetTCChannelNo ||
                        (double) _sensorTemperatures[tcSensorIndex] != curSensorTemp)
                    {
                        if (_sensorTemperatures.Count < _Recipe.SetTCChannelNo)
                        {
                            _sensorDistances.Add(curDistance);
                            _sensorTemperatures.Add(curSensorTemp);

                            UpdateUiGridSensorDiff(tcSensorIndex, curSensorTemp);

                            _IsSensorChanged = true;
                        }
                        else
                        {
                            var oldSensorTemp = (double)_sensorTemperatures[tcSensorIndex];
                            var temperatureDifference = curSensorTemp - oldSensorTemp;
                            var preSensorTemp = (double)_sensorTemperatures[0];
                            var pstSensorTemp = (double)_sensorTemperatures[_sensorTemperatures.Count - 1];

                            if (0 <= tcSensorIndex - 1 && tcSensorIndex - 1 < _sensorTemperatures.Count)
                            {
                                preSensorTemp = (double) _sensorTemperatures[tcSensorIndex - 1];
                            }
                            if (tcSensorIndex + 1 < _sensorTemperatures.Count)
                            {
                                pstSensorTemp = (double) _sensorTemperatures[tcSensorIndex + 1];
                            }

                            _sensorDistances[tcSensorIndex] = curDistance;
                            _sensorTemperatures[tcSensorIndex] = curSensorTemp;

                            UpdateUiGridSensorDiff(tcSensorIndex, curSensorTemp);

                            _IsSensorChanged = true;

                            preDistance = tcSensorIndex == 0 ? 0 : (preDistance + startDistance);
                            curDistance = curDistance + startDistance;
                            pstDistance = (tcSensorIndex == _Recipe.SetTCChannelNo - 1 ? _Recipe.SetCVLength : pstDistance) + startDistance;

                            for (int i = 0; i < _UseChannelIdxList.Count; i++)
                            {
                                int channel = (int)_UseChannelIdxList[i];

                                if (0 < _tcProfileTemperatures[channel]?.Count)
                                {
                                    if (tcSensorIndex < _CalibIdxData.Count)
                                    {
                                        var ses = _CalibIdxData[tcSensorIndex];

                                        for (int j = ses[0]; j <= ses[1] && j < _tcProfileTemperatures[channel]?.Count; j++)
                                        {
                                            var distance = TimeToDistance(_Recipe.SetSamplingTime * j);
                                            var temperatureOffset = 0d;

                                            if (preDistance <= distance && distance < curDistance)
                                            {
                                                var dist1 = curDistance - preDistance;
                                                var dist2 = distance - preDistance;

                                                var temp1 = curSensorTemp - preSensorTemp;
                                                var temp2 = (temp1 / (double)dist1) * dist2;

                                                var oldTemp1 = oldSensorTemp - preSensorTemp;
                                                var oldTemp2 = (oldTemp1 / (double)dist1) * dist2;

                                                temperatureOffset = temp2 - oldTemp2;
                                            }
                                            else if (distance == curDistance)
                                            {
                                                temperatureOffset = temperatureDifference;
                                            }
                                            else if (curDistance < distance && distance <= pstDistance)
                                            {
                                                var dist1 = pstDistance - curDistance;
                                                var temp1 = curSensorTemp - pstSensorTemp;

                                                var dist2 = pstDistance - distance;
                                                var temp2 = (temp1 / (double)dist1) * dist2;

                                                var oldTemp1 = oldSensorTemp - pstSensorTemp;
                                                var oldTemp2 = (oldTemp1 / (double)dist1) * dist2;

                                                temperatureOffset = temp2 - oldTemp2;
                                            }

                                            if (double.IsInfinity(temperatureOffset) || double.IsNaN(temperatureOffset))
                                            {
                                                temperatureOffset = 0;
                                            }

                                            _tcProfileTemperatures[channel][j] += temperatureOffset;
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (_IsSensorChanged && tcSensorIndex == _Recipe.SetTCChannelNo - 1)
                    {
                        uiSeriesTcSensorTemperatures?.Points?.DataBindXY(_sensorDistances, _sensorTemperatures);

                        OnUiSeriesTcSensorTemperaturesChanged(false);
                    }
                }
            }
        }

        private void InitializeColumnNames_GridProfileResults()
        {
            var temps = _Recipe.SetRecipeTemps;
            var times = _Recipe.SetRecipeTimes;

            var ramp1Temp1 = temps[Pv.SECT1, 0];
            var ramp1Temp2 = temps[Pv.SECT1, 1];
            var ramp1Slope1 = times[Pv.SECT1, 0];
            var ramp1Slope2 = times[Pv.SECT1, 1];
            var ramp1Time1 = ConvertSlopeToTime(ramp1Temp2, ramp1Temp1, ramp1Slope2);
            var ramp1Time2 = ConvertSlopeToTime(ramp1Temp2, ramp1Temp1, ramp1Slope1);

            var soak1Temp1 = temps[Pv.SECT2, 0];
            var soak1Temp2 = temps[Pv.SECT2, 1];
            var soak1Time1 = times[Pv.SECT2, 0];
            var soak1Time2 = times[Pv.SECT2, 1];

            var ramp2Temp1 = temps[Pv.SECT3, 0];
            var ramp2Temp2 = temps[Pv.SECT3, 1];
            var ramp2Slope1 = times[Pv.SECT3, 0];
            var ramp2Slope2 = times[Pv.SECT3, 1];
            var ramp2Time1 = ConvertSlopeToTime(ramp2Temp2, ramp2Temp1, ramp2Slope2);
            var ramp2Time2 = ConvertSlopeToTime(ramp2Temp2, ramp2Temp1, ramp2Slope1);

            var soak2Temp = temps[Pv.SECT4, 0];
            var soak2Time1 = times[Pv.SECT4, 0];
            var soak2Time2 = times[Pv.SECT4, 1];

            var peakTempLcl = temps[Pv.SECT5, 0];
            var peakTempUcl = temps[Pv.SECT5, 1];

            var coolTemp1 = temps[Pv.SECT6, 0];
            var coolTemp2 = temps[Pv.SECT6, 1];
            var coolSlope1 = times[Pv.SECT6, 0];
            var coolSlope2 = times[Pv.SECT6, 1];
            var coolTime1 = ConvertSlopeToTime(coolTemp2, coolTemp1, coolSlope2);
            var coolTime2 = ConvertSlopeToTime(coolTemp2, coolTemp1, coolSlope1);

            var ramp1TempRange = $"{ramp1Temp1:0.#}-{ramp1Temp2:0.#}";
            var ramp1SlopeRange = $"{ramp1Slope1:0.#}-{ramp1Slope2:0.#}";
            var ramp1TimeRange = $"{ramp1Time1}-{ramp1Time2}";
            if (_Recipe.UseRamp1TimeCriterion)
            {
                ramp1SlopeRange = "--";
                ramp1TimeRange = $"{_Recipe.Ramp1TimeLcl:0.#}-{_Recipe.Ramp1TimeUcl:0.#}";
            }

            var soak1TempRange = $"{soak1Temp1:0.#}-{soak1Temp2:0.#}";
            var soak1TimeRange = $"{soak1Time1:0.#}-{soak1Time2:0.#}";

            var ramp2TempRange = $"{ramp2Temp1:0.#}-{ramp2Temp2:0.#}";
            var ramp2SlopeRange = $"{ramp2Slope1:0.#}-{ramp2Slope2:0.#}";
            var ramp2TimeRange = $"{ramp2Time1}-{ramp2Time2}";
            if (_Recipe.Use2ndSoakTmpUclAsReflowTmpLcl)
            {
                ramp2TempRange = $"{ramp2Temp1:0.#}-{soak2Temp:0.#}";
                ramp2TimeRange = "--";
            }
            if (_Recipe.UseRamp2PeakTemp)
            {
                ramp2TempRange = $"{ramp2Temp1:0.#}-Peak";
                ramp2TimeRange = "--";
            }

            var soak2TempRange = $"{soak2Temp:0.#}";
            var soak2TimeRange = $"{soak2Time1:0.#}-{soak2Time2:0.#}";

            var peakTempRange = $"{peakTempLcl:0.#}-{peakTempUcl:0.#}";

            var coolTempRange = $"{coolTemp1:0.#}-{coolTemp2:0.#}";
            var coolSlopeRange = $"{coolSlope1:0.#}-{coolSlope2:0.#}";
            var coolTimeRange = $"{coolTime1}-{coolTime2}";
            if (_Recipe.UseCoolingTmpLclAsPeakTmp)
            {
                coolTempRange = $"Peak-{coolTemp2:0.#}";
                coolTimeRange = "--";
            }

            var tempRow = new string[]
            {
                "Range(℃)",
                ramp1TempRange, "--", ramp1SlopeRange,
                soak1TempRange, "--", "--",
                ramp2TempRange, "--", ramp2SlopeRange,
                soak2TempRange, "--",
                peakTempRange, "--",
                coolTempRange,"--", coolSlopeRange,
            };
            var timeRow = new string[]
            {
                "Range(s)",
                ramp1TimeRange, "--", "--",
                soak1TimeRange, "--", "--",
                ramp2TimeRange, "--", "--",
                soak2TimeRange, "--",
                "--", "--",
                coolTimeRange, "--", "--"
            };

            //uiGridProfileResults.Columns[ToStartEndPoints(Pv.RAMP2)[1]].HeaderText = _Recipe.Use2ndSoakTmpUclAsReflowTmpLcl ? "--" : "℃/s";

            for (int i = 0; i < uiGridProfileResults.Columns.Count; i++)
            {
                uiGridProfileResults.Rows[0].Cells[i].Value = tempRow[i];
                uiGridProfileResults.Rows[1].Cells[i].Value = timeRow[i];
                uiGridProfileResults.Rows[0].Cells[i].Style.ForeColor = Color.Blue;
                uiGridProfileResults.Rows[1].Cells[i].Style.ForeColor = Color.Blue;
            }
        }

        private string ConvertSlopeToTime(double LValue, double SValue, double TValue)
        {
            if (TValue == 0)
            {
                return "Infinity";
            }
            return $"{(LValue - SValue) / TValue:0.#}";
        }

        private void recipeView_CheckedChanged(object sender, EventArgs e)
        {
            uiAxis_Y2_Init();
        }

        private void uiAxis_Y2_Init()
        {
            uiAxis_Y2.StripLines.Clear();
            uiAxis_Y2.CustomLabels.Clear();

            var lists = new List<double>();
            var index = 1;
            var recipeTemps = _Recipe.SetRecipeTemps;

            for (int idx2 = 0; idx2 < 6; idx2++)
            {
                int[] startend = ToStartEndPoints(idx2);
                bool view = uiCbxSectionViewOptions[idx2].Checked && _Recipe.IsCheckRecipe[idx2];

                for (int i = startend[0]; i <= startend[1]; i++)
                {
                    uiGridProfileResults.Columns[i].Visible = view;

                    //if (idx2 == Pv.RAMP2 && _Recipe.Use2ndSoakTmpUclAsReflowTmpLcl && i == startend[1])
                    //{
                    //    uiGridProfileResults.Columns[i].Visible = false;
                    //}
                }
                if (IsView(1) && view)
                {
                    if (idx2 == Pv.SECT6 && _Recipe.UseCoolingTmpLclAsPeakTmp)
                    {
                        continue;
                    }

                    StripLine stripLine = new StripLine();
                    stripLine.BackColor = Color.FromArgb(30, ProfileDataView.colors2[idx2]);
                    stripLine.BorderColor = ProfileDataView.colors2[idx2];
                    stripLine.BorderWidth = 1;
                    stripLine.BorderDashStyle = ChartDashStyle.Dash;

                    var min = recipeTemps[idx2, 1] < recipeTemps[idx2, 0] ? recipeTemps[idx2, 1] : recipeTemps[idx2, 0];
                    var max = recipeTemps[idx2, 1] < recipeTemps[idx2, 0] ? recipeTemps[idx2, 0] : recipeTemps[idx2, 1];
                    if (idx2 == Pv.SECT4 || (_Recipe.Use2ndSoakTmpUclAsReflowTmpLcl && idx2 == Pv.SECT3))
                    {
                        max = 400;
                    }

                    stripLine.IntervalOffset = min;
                    stripLine.StripWidth = max - min;
                    stripLine.TextLineAlignment = StringAlignment.Center;

                    uiAxis_Y2.CustomLabels.Add(min, max, _SortRcpNames[idx2], index, LabelMarkStyle.LineSideMark);
                    uiAxis_Y2.CustomLabels[index - 1].ForeColor = ProfileDataView.colors2[idx2];
                    index++;

                    if (!lists.Contains(min))
                    {
                        lists.Add(min);
                    }
                    if (!lists.Contains(max))
                    {
                        lists.Add(max);
                    }

                    uiAxis_Y2.StripLines.Add(stripLine);
                }
            }
            SetMainErrorStatus();
            if (index > 1)
            {
                for (int i = 0; i < lists.Count; i++)
                {

                    uiAxis_Y2.CustomLabels.Add(lists[i] - 20, lists[i] + 20, lists[i].ToString(), 0, LabelMarkStyle.None);
                }
            }
            uiAxis_Y2.LabelStyle.Enabled = index > 1;
            uiChart.ChartAreas[0].InnerPlotPosition.Width = 90 - index * 1.2f;
        }

        private void uiBtnInfo_Click(object sender, EventArgs e)
        {
            ShowOptions(!splitContainer4.Panel2Collapsed);
        }

        private void uiGrid_Analysis_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridCellSelection();
            }
        }

        private void uiGrid_Analysis_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
        {
            uiBtnVerification.Width = uiGridProfileResults.Columns[0].HeaderCell.Size.Width - 5;
        }

        private void ShowOptions(bool show)
        {
            if (show != splitContainer4.Panel2Collapsed)
            {
                splitContainer4.Panel2Collapsed = !splitContainer4.Panel2Collapsed;
            }
            uiBtnInfo.Text = splitContainer4.Panel2Collapsed ? Langs.RUN_PROFILE_SHOW_OPTION : Langs.RUN_PROFILE_HIDE_OPTION;
        }

        private void uiBtnScaleFit_Click(object sender, EventArgs e)
        {
            uiAxis_X1.ScaleView.Position = Double.NaN;
            uiAxis_X1.ScaleView.Size = Double.NaN;

            uiAxis_X2.ScaleView.Position = Double.NaN;
            uiAxis_X2.ScaleView.Size = Double.NaN;

            uiAxis_Y1.ScaleView.Position = Double.NaN;
            uiAxis_Y1.ScaleView.Size = Double.NaN;

            uiAxis_Y2.ScaleView.Position = Double.NaN;
            uiAxis_Y2.ScaleView.Size = Double.NaN;
        }

        private void uiAxis_X1_SetMin()
        {
            double f = -_Recipe.SetDistanceSensor;
            double r = _Recipe.SetCVLength + f;

            uiAxis_X1.Minimum = IsView(0) ? f - START_OFFSET : 0;
            uiAxis_X2.Minimum = uiAxis_X1.Minimum;

            for (int i = uiAxis_X1.CustomLabels.Count - 1; i >= 0; i--)
            {
                if (uiAxis_X1.CustomLabels[i].RowIndex == 1)
                {
                    uiAxis_X1.CustomLabels.RemoveAt(i);
                }
            }

            uiAxis_X1.MajorGrid.Enabled = IsView(0);
            uiAxis_X1.MajorGrid.LineColor = GetColor(0);
            if (IsView(0))
            {
                string text = "Front : " + f.ToString() + ", Rear : " + r.ToString() + ", Length : " + _Recipe.SetCVLength.ToString();
                if (!IsDistanceUnit())
                {
                    text = "Front : " + Math.Round(DistanceToTime(f), 1).ToString() + ", Rear : " + Math.Round(DistanceToTime(r), 1).ToString() + ", Length : " + Math.Round(DistanceToTime(_Recipe.SetCVLength), 1).ToString();
                    uiAxis_X1.CustomLabels.Add(GetCustomLabel("", DistanceToTime(r), GridTickTypes.Gridline, 20, !IsDistanceUnit()));
                    uiAxis_X1.CustomLabels.Add(GetCustomLabel("", DistanceToTime(f), GridTickTypes.Gridline, 20, !IsDistanceUnit()));
                }
                else
                {
                    uiAxis_X1.CustomLabels.Add(GetCustomLabel("", r, GridTickTypes.Gridline, 20, !IsDistanceUnit()));
                    uiAxis_X1.CustomLabels.Add(GetCustomLabel("", f, GridTickTypes.Gridline, 20, !IsDistanceUnit()));
                }
                uiAxis_X1.CustomLabels.Add(GetCustomLabel(text, f + 1, r - 1, GridTickTypes.None, 1, LabelMarkStyle.Box));
            }
        }

        public void uiAxis_X1_Init()
        {
            if (!uiTbxDistanceRange.HasError)
            {
                uiAxis_X1.CustomLabels.Clear();

                double vv = uiTbxDistanceRange.GetIntValue();
                double min = !IsDistanceUnit() ? DistanceToTime(DISTANCE_MIN) : DISTANCE_MIN;
                vv = vv < min ? min : vv;

                uiAxis_X1.Maximum = IsDistanceUnit() ? vv : TimeToDistance(vv);
                uiAxis_X2.Maximum = uiAxis_X1.Maximum;
                uiAxis_X1_SetMin();
                uiAxis_X1.Title = uiCbxUnit.SelectedItem.ToString();

                double totallength = uiAxis_X1.Maximum;
                double xLabelMaxValue = IsDistanceUnit() ? totallength : DistanceToTime(totallength);

                double inv = IsDistanceUnit() ? 100 : 10;

                for (int i = 10; i < 30; i++)
                {
                    int v = (int)(((int)xLabelMaxValue / i) / 10f) * 10;

                    if (IsDistanceUnit())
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
                double value = 0d;

                for (int i = 0; i <= xLabelMaxValue - inv; i += (int) inv)
                {
                    uiAxis_X1.CustomLabels.Add(GetCustomLabel(value, GridTickTypes.TickMark, inv, !IsDistanceUnit()));
                    value += inv;
                }
                value = xLabelMaxValue;
                uiAxis_X1.CustomLabels.Add(GetCustomLabel(value, GridTickTypes.TickMark, inv, !IsDistanceUnit()));
            }
        }

        private CustomLabel GetCustomLabel(double value, GridTickTypes type, double interval, bool isTime)
        {
            return GetCustomLabel(Math.Round(value, 1).ToString(), value, type, interval, isTime);
        }

        private CustomLabel GetCustomLabel(String text, double value, GridTickTypes type, double interval, bool isTime)
        {
            CustomLabel cl = new CustomLabel();
            cl.GridTicks = type;
            cl.Text = text;
            interval = interval < 50 ? 50 : interval;
            if (isTime)
            {
                value = TimeToDistance(value);
                interval = TimeToDistance(interval);
            }
            cl.ToPosition = value + interval / 2d;
            cl.FromPosition = value - interval / 2d;

            return cl;
        }

        private static CustomLabel GetCustomLabel(string text, double from, double to, GridTickTypes type, int index, LabelMarkStyle markStyle)
        {
            CustomLabel cl = new CustomLabel();
            cl.GridTicks = type;
            cl.Text = text;
            cl.ToPosition = from;
            cl.FromPosition = to;
            cl.RowIndex = index;
            cl.LabelMark = markStyle;

            return cl;
        }

        private void textTempRange_Validated(object sender, EventArgs e)
        {
            SetAxisYMaximum();
        }

        private void textTempRange_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char) Keys.Enter)
            {
                SetAxisYMaximum();
            }
        }

        private void SetAxisYMaximum()
        {
            if (!uiTbxTempRange.HasError)
            {
                uiAxis_Y1.Maximum = uiTbxTempRange.GetFloat();
                uiAxis_Y2.Maximum = uiTbxTempRange.GetFloat();
            }
        }

        private void uiTbxDistanceRange_Validated(object sender, EventArgs e)
        {
            ApplyManualXAxisRange();
        }

        private void uiTbxDistanceRange_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char) Keys.Enter)
            {
                ApplyManualXAxisRange();
            }
        }

        private void ApplyManualXAxisRange()
        {
            int value;
            if (!uiTbxDistanceRange.HasError && int.TryParse(uiTbxDistanceRange.Text, out value)
                && value >= (IsDistanceUnit() ? DISTANCE_MIN : DistanceToTime(DISTANCE_MIN))
                && value <= uiTbxDistanceRange.SetMax)
            {
                _hasManualXAxisRange = true;
            }
            uiAxis_X1_Init();
        }

        private void uiCbxUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_SelectedIdx_Unit != uiCbxUnit.SelectedIndex)
            {
                _SelectedIdx_Unit = uiCbxUnit.SelectedIndex;
                uiTbxDistanceRange.SetMin = !IsDistanceUnit() ? DistanceToTime(DISTANCE_MIN) : DISTANCE_MIN;
                int dist = uiTbxDistanceRange.GetIntValue();
                dist = (int) (IsDistanceUnit() ? TimeToDistance(dist) : DistanceToTime(dist));
                int min = IsDistanceUnit() ? DISTANCE_MIN : (int)DistanceToTime(DISTANCE_MIN);
                dist = dist < min ? min : dist;
                uiTbxDistanceRange.SetValue(dist);
                uiAxis_X1_Init();
            }
        }

        private void uiSeriese_Zone_Redraw()
        {
            uiSerieseZone.Points.Clear();
            uiAxis_X2.CustomLabels.Clear();
            uiAxis_X1.StripLines.Clear();

            bool visible = IsView(2);

            if (IsView(2) || IsView(4))
            {
                int start = _Distance_FirstTC_FirstZone;
                int to = 0;
                int from = 0;
                int w = 0;
                int temp = 0;
                if (IsView(2))
                {
                    uiSerieseZone.BorderColor = Color.FromArgb(ZONE_ALPHA, Color.Black);
                }
                for (int i = 0; i < _ZoneDistList.Count; i++)
                {

                    w = (int) _ZoneDistList[i];
                    temp = (int) _ZoneTmpList[i];

                    if (i > 0)
                    {
                        start += w / 2;
                    }

                    from = start - w / 2;
                    if (IsView(2))
                    {
                        DataPoint point = new DataPoint(from, 0);
                        uiSerieseZone.Points.Add(point);
                        uiSerieseZone.Points.AddXY(from, temp);


                        point = new DataPoint(start, temp);
                        if (IsView(3))
                        {
                            point.IsValueShownAsLabel = true;
                            point.Label = temp == 0 ? " " : (!IsView(4) ? (_Recipe.SetZoneNames[i] + "\n" + temp) : temp + "");
                            point.MarkerStyle = MarkerStyle.Diamond;
                            point.LabelForeColor = Color.FromArgb(80, GetColor(3));
                            point.MarkerColor = Color.FromArgb(80, GetColor(3));
                            point.CustomProperties = "LabelStyle=Bottom";
                        }
                        point.Color = Color.FromArgb(ZONE_ALPHA, GetColor(2));
                        uiSerieseZone.Points.Add(point);
                    }


                    to = start + w / 2;
                    if (IsView(2))
                    {
                        DataPoint point1 = new DataPoint(to, temp);
                        point1.Color = Color.FromArgb(ZONE_ALPHA, GetColor(2));
                        uiSerieseZone.Points.Add(point1);
                        uiSerieseZone.Points.AddXY(to, 0);
                    }
                    if (IsView(4))
                    {
                        StripLine stripLine = new StripLine();
                        stripLine.BackColor = Color.Transparent;
                        stripLine.BorderColor = GetColor(4);
                        stripLine.BorderDashStyle = ChartDashStyle.Dot;
                        stripLine.IntervalOffset = from;
                        stripLine.StripWidth = to - from;
                        stripLine.Text = _Recipe.SetZoneNames[i];
                        stripLine.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte) (0)));
                        stripLine.TextAlignment = StringAlignment.Center;
                        stripLine.TextOrientation = TextOrientation.Stacked;
                        stripLine.TextLineAlignment = StringAlignment.Far;
                        uiAxis_X1.StripLines.Add(stripLine);
                    }

                    start += w / 2;
                }
            }
        }

        private void UpdateUiGridSensorDiff(int index, double temp)
        {
            if (!_Recipe.IsEmptySensorStandardTemps())
            {
                if (uiGridSensorDiff.RowCount > index)
                {
                    double standardTemp = _Recipe.GetRefRtpmSensorTemps().Count > index ? (double)_Recipe.GetRefRtpmSensorTemps()[index] : 0;
                    double diff = Math.Round(standardTemp - temp, 2);
                    uiGridSensorDiff.Rows[index].Cells[2].Value = temp + "ºC";

                    uiGridSensorDiff.Rows[index].Cells[3].Value = diff + "ºC";
                    bool error = TC_DIFF_MIN < Math.Abs(diff);
                    uiGridSensorDiff.Rows[index].Cells[0].Style.ForeColor = error ? Color.Red : Color.Black;
                    uiGridSensorDiff.Rows[index].Cells[3].Style.ForeColor = error ? Color.Red : Color.Black;

                    GridViewNameColor(7, error ? Color.Red : Color.Black);
                    GridViewNameColor(8, error ? Color.Red : Color.Black);
                }
            }
        }

        private void InitRecipeRanges()
        {
            for (int i = 0; i < _temporaryFoundSectionRanges.GetLength(0); i++)
            {
                for (int j = 0; j < _temporaryFoundSectionRanges.GetLength(1); j++)
                {
                    _temporaryFoundSectionRanges[i, j] = -1;
                    _foundSectionRanges[i, j] = -1;
                }
            }

            for (int i = 0; i < _IsRcpRangeChanged.Length; i++)
            {
                _IsRcpRangeChanged[i] = false;
                _IsFindAgain[i] = false;
            }
        }

        private void SetSpecError(bool specout)
        {
            if (!specout)
            {
                SetSpecError(!IsViewCheckAny() ? READY : SPEC_IN);
            }
            else
            {
                SetSpecError(SPEC_OUT);
            }
        }

        private void SetSpecError(int spec)
        {
            Label label = uiLbl_SpecInOut;
            switch (spec)
            {
                case READY:
                    label.BackColor = BACK_HIGHLIGHT_COLOR;
                    label.Text = "READY";
                    break;
                case SPEC_IN:
                    label.BackColor = BACK_HIGHLIGHT_COLOR;
                    label.Text = "SPEC IN";
                    break;
                case SPEC_OUT:
                    label.BackColor = BACK_SPECOUT_COLOR;
                    label.Text = "SPEC OUT";
                    break;
            }

            RectangleAnnotation ac = (RectangleAnnotation)uiChart.Annotations[0];
            ac.BackColor = uiLbl_SpecInOut.BackColor;
            ac.Text = uiLbl_SpecInOut.Text;
        }

        public void OnUiSeriesTcSensorTemperaturesChanged(bool changeCHData)
        {


            for (int channel = 0; channel < Pv.CHANNEL_COUNT; channel++)
            {
                var temperatures = _tcProfileTemperatures[channel];
                if (temperatures != null && temperatures.Count > 0)
                {
                    uiSeriesProfileTCs[channel].Points.DataBindXY(_chProfileDistances, temperatures);
                    try
                    {
                        uiGrid_InOutTmp.Rows[channel].Cells[1].Value = Math.Round((double) temperatures[0], 2) + "ºC";
                        uiGrid_InOutTmp.Rows[channel].Cells[2].Value = Math.Round((double) temperatures[temperatures.Count - 1], 2) + "ºC";
                    }
                    catch
                    {
                    }

                    FindSections(temperatures, _chProfileDistances, channel);

                    bool uisys = _Recipe.UisysAnalysisEnabled;
                    if (changeCHData && uisys)
                    {
                        var chTemperatures = uiSeriesProfileCHs[channel].Points.Select(point => point.YValues[0]).ToList();
                        var chDistances = uiSeriesProfileCHs[channel].Points.Select(point => point.XValue).ToList();
                        FindSections(chTemperatures, chDistances, channel);
                        double chPeak = chTemperatures == null || chTemperatures.Count == 0 ? 0d : chTemperatures.Max();
                        for (int section = 0; section < Pv.SECTION_COUNT; section++)
                        {
                            var chLl = _chTcLowerLimitDistances[channel, section] = _foundSectionRanges[section, 0];
                            var chUl = _chTcUpperLimitDistances[channel, section] = _foundSectionRanges[section, 1];
                            ComputeProfileResults($"CH {channel + 1}", channel, section, chLl, chUl, chPeak, false);
                        }
                        FindSections(temperatures, _chProfileDistances, channel);
                    }

                    for (int section = 0; section < Pv.SECTION_COUNT; section++)
                    {
                        // CH Data
                        if (changeCHData && !uisys)
                        {
                            var chLl = _chTcLowerLimitDistances[channel, section] = _foundSectionRanges[section, 0];
                            var chUl = _chTcUpperLimitDistances[channel, section] = _foundSectionRanges[section, 1];
                            var chPeak = uiSeriesProfileCHs[channel].Points.FindMaxByValue().YValues[0];

                            ComputeProfileResults($"CH {channel + 1}", channel, section, chLl, chUl, chPeak, false);
                        }

                        // TC Data
                        var tcLl = _chTcLowerLimitDistances[Pv.CHANNEL_COUNT + channel, section] = _foundSectionRanges[section, 0];
                        var tcUl = _chTcUpperLimitDistances[Pv.CHANNEL_COUNT + channel, section] = _foundSectionRanges[section, 1];
                        var tcPeak = uiSeriesProfileTCs[channel].Points.FindMaxByValue().YValues[0];

                        ComputeProfileResults($"TC {channel + 1}", channel, section, tcLl, tcUl, tcPeak, false);

                        if (IsViewTC(channel) && tcLl > -1 && tcUl > -1)
                        {
                            _Ranges[section, 0] = tcLl < _Ranges[section, 0] ? tcLl : _Ranges[section, 0];//min
                            _Ranges[section, 1] = tcUl > _Ranges[section, 1] ? tcUl : _Ranges[section, 1];//max
                        }
                    }
                }
            }
            SetMainErrorStatus();
            _IsSensorChanged = false;
        }

        private void SetMainErrorStatus()
        {
            bool[] error = { false, false };
            bool specError = false;
            int rowCnt = 0;

            for (int row = 1; row < uiGridProfileResults.Rows.Count; row++)
            {
                if (!uiGridProfileResults.Rows[row].Visible)
                    continue;

                rowCnt++;

                for (int col = 1; col < uiGridProfileResults.Rows[row].Cells.Count; col++)
                {
                    if (uiGridProfileResults.Rows[row].Cells[col].Visible)
                    {
                        if (!specError && uiGridProfileResults.Rows[row].Cells[col].Style.BackColor == BACK_SPECOUT_COLOR)
                        {
                            specError = true;
                        }

                        if (uiGridProfileResults.Rows[row].Cells[col].Style.ForeColor == FORE_ERROR1_COLOR)
                        {
                            error[0] = true;
                            error[1] = true;
                        }
                        else if (uiGridProfileResults.Rows[row].Cells[col].Style.ForeColor == FORE_ERROR2_COLOR)
                        {
                            error[0] = true;
                        }

                    }
                }
            }

            SetSpecError(specError);

            if (rowCnt == 0)
            {
                if (uiAxis_X2.Enabled == AxisEnabled.True)
                {
                    uiAxis_X2.Enabled = AxisEnabled.False;
                    uiAxis_X2.CustomLabels.Clear();
                    uiAxis_X2.StripLines.Clear();
                }
                ClearHighLight();
            }
            else
            {
                DataGridCellSelection();
            }
        }

        private void DataGridCellSelection()
        {
            bool isShowRange = false;
            ClearAnnotation();
            ClearAxis2();
            ClearHighLight();
            if (uiGridProfileResults.SelectedCells.Count > 0)
            { // 개별 선택
                DataGridViewCell cell = uiGridProfileResults.SelectedCells[0];
                int i = ToIndex(cell.ColumnIndex);
                if (i >= 0)
                { // 
                    bool isHeaderSelection = cell.RowIndex < 2;

                    if (i == Pv.SECT5)
                    {
                        SetHighLight(i);
                        if (isHeaderSelection)
                        {
                            for (int t = 0; t < Pv.CHANNEL_COUNT; t++)
                            {
                                if (IsViewTC(t))
                                {
                                    SetAnnotationMaxPointFromChart(t, uiSeriesProfileTCs[t], "TC");
                                }
                                if (IsViewCH(t))
                                {
                                    SetAnnotationMaxPointFromChart(t, uiSeriesProfileCHs[t], "CH");
                                }
                            }
                        }
                        else
                        {
                            int row = cell.RowIndex - 2;
                            if (row >= Pv.CHANNEL_COUNT)
                            {
                                row = row % Pv.CHANNEL_COUNT;
                                if (IsViewTC(row))
                                {
                                    SetAnnotationMaxPointFromChart(row, uiSeriesProfileTCs[row], "TC");
                                }
                            }
                            else
                            {
                                if (IsViewCH(row))
                                {
                                    SetAnnotationMaxPointFromChart(row, uiSeriesProfileCHs[row], "CH");
                                }
                            }
                        }
                    }
                    else
                    {
                        SetRange(isHeaderSelection ? -1 : cell.RowIndex - 2, i);
                        double min = _Ranges[i, 0];// +AxisX.ScaleView.Position != Double.NaN ? AxisX.ScaleView.Position : 0;
                        double max = _Ranges[i, 1];// +AxisX.ScaleView.Size != Double.NaN ? AxisX.ScaleView.Size : 0;
                        if (min >= 0 && max > 0)
                        {
                            SetCustomLabelAxis2(min, max, i);
                            if (!isHeaderSelection && i == Pv.SECT6 && _Recipe.IsCoolDownTemUseMaxSlope)
                            {
                                //Console.WriteLine("11" + TCAllCoolDownMinRanges[i] + " :" + TCAllCoolDownMaxRanges[i]);
                                SetCustomLabelAxis2(_TCAllCoolDownMinRanges[cell.RowIndex - 2], _TCAllCoolDownMaxRanges[cell.RowIndex - 2], i, Color.FromArgb(20, Color.DarkBlue), "");
                            }
                            SetHighLight(i);
                            isShowRange = true;
                        }
                    }
                }
                else if (cell.ColumnIndex == 0 && cell.RowIndex > 1)
                {
                    for (int ii = 0; ii < _Ranges.GetLength(0); ii++)
                    {
                        if (uiCbxSectionViewOptions[ii].Checked && _Recipe.IsCheckRecipe[ii])
                        {
                            if (ii == Pv.SECT5)
                            {
                                SetHighLight(ii);
                                if (cell.RowIndex < 10)
                                {
                                    int seriesIndex = cell.RowIndex - 2;
                                    SetAnnotationMaxPointFromChart(seriesIndex, uiSeriesProfileCHs[seriesIndex], "CH");
                                }
                                else
                                {
                                    int seriesIndex = cell.RowIndex - 11;
                                    SetAnnotationMaxPointFromChart(seriesIndex, uiSeriesProfileTCs[seriesIndex], "TC");
                                }
                            }
                            else
                            {
                                SetRangeTitle(cell.RowIndex - 2);
                                double min = _Ranges[ii, 0];
                                double max = _Ranges[ii, 1];
                                if (min >= 0 && max > 0)
                                {
                                    SetCustomLabelAxis2(min, max, ii);
                                    SetHighLight(ii);
                                    if (ii == Pv.SECT6 && _Recipe.IsCoolDownTemUseMaxSlope)
                                    {
                                        SetCustomLabelAxis2(_TCAllCoolDownMinRanges[cell.RowIndex - 2], _TCAllCoolDownMaxRanges[cell.RowIndex - 2], ii, Color.FromArgb(20, Color.DarkBlue), "");
                                    }
                                    uiAxis_X2.Enabled = AxisEnabled.True;
                                    isShowRange = true;
                                }
                            }
                        }
                    }
                }

                if (!isShowRange && uiAxis_X2.Enabled == AxisEnabled.True)
                {
                    uiAxis_X2.Enabled = AxisEnabled.False;
                    ClearAxis2();
                }
            }
        }

        private void SetCustomLabelAxis2(double min, double max, int index, Color color, string title)
        {
            StripLine stripLine = new StripLine();
            stripLine.BackColor = color;
            stripLine.BorderColor = ProfileDataView.colors2[index];
            stripLine.ForeColor = ProfileDataView.colors2[index];
            stripLine.IntervalOffset = min;//double.Parse(IntervalOffsetList.SelectedItem.Value);
            stripLine.Text = title.Replace("(", " ").Replace(")", " ");
            stripLine.TextAlignment = StringAlignment.Center;
            stripLine.TextOrientation = TextOrientation.Stacked;
            stripLine.Font = new System.Drawing.Font("맑은 고딕", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((System.Byte) (0)));
            stripLine.StripWidth = max - min;
            uiAxis_X2.StripLines.Add(stripLine);

            //AxisX2.CustomLabels.Add(GetAxisXCustomLabel("", min, GridTickTypes.Gridline, min, false));
            // AxisX2.CustomLabels.Add(GetAxisXCustomLabel(title, (max + min) / 2, GridTickTypes.TickMark, max - min, false));
            //AxisX2.CustomLabels.Add(GetAxisXCustomLabel("", max, GridTickTypes.Gridline, max, false));
            SetHighLight(index);

            uiAxis_X2.Enabled = AxisEnabled.True;
        }

        private void SetCustomLabelAxis2(double min, double max, int index)
        {
            string title = index == Pv.SECT1 && _Recipe.UseRamp1TimeCriterion ? "Soak Rising Time" : _Recipe.SetRecipeTitles[index, 1];
            if (string.IsNullOrEmpty(title))
            {
                title = _Recipe.SetRecipeTitles[index, 0];
            }
            SetCustomLabelAxis2(min, max, index, ProfileDataView.colors[index], title);
        }

        private void SetAnnotationMaxPointFromChart(int seriesIndex, Series series, string name)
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
                ann.ForeColor = !_CFG.WhiteBackgroundChart ? Color.White : Color.Black;
                ann.LineColor = !_CFG.WhiteBackgroundChart ? Color.White : Color.Black;
                ann.Font = new System.Drawing.Font("Tahoma", 8, FontStyle.Bold);
                //ann.AllowMoving = true;
                ann.SmartLabelStyle.Enabled = true;
                ann.SmartLabelStyle.IsOverlappedHidden = false;
                ann.Visible = true;
                //ann.Visible = series.Color != Color.Transparent;
                bool containsAnnotation = false;
                foreach (Annotation a in uiChart.Annotations)
                {
                    if (a.Name.Equals(ann.Name))
                    {
                        containsAnnotation = true;
                    }
                }

                if (!containsAnnotation)
                {
                    uiChart.Annotations.Add(ann);
                }
            }
        }

        private void ClearAxis2()
        {
            uiAxis_X2.CustomLabels.Clear();
            uiAxis_X2.StripLines.Clear();
        }

        private void ClearAnnotation()
        {
            for (int i = uiChart.Annotations.Count - 1; i >= 1; i--)
            {
                uiChart.Annotations.RemoveAt(i);
            }
        }

        private void SetHighLight(int index)
        {
            //dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Purple;

            DataGridViewRow rowTemp = uiGridProfileResults.Rows[0];
            DataGridViewRow rowTime = uiGridProfileResults.Rows[1];
            int[] startend = ToStartEndPoints(index);

            for (int i = startend[0]; i <= startend[1]; i++)
            {
                rowTemp.Cells[i].Style.BackColor = BACK_HIGHLIGHT_COLOR;
                rowTime.Cells[i].Style.BackColor = BACK_HIGHLIGHT_COLOR;
                //dataGridView1.Columns[i].HeaderCell.Style.BackColor = Color.Lime;
            }
        }

        private void ClearHighLight()
        {
            DataGridViewRow rowTemp = uiGridProfileResults.Rows[0];
            DataGridViewRow rowTime = uiGridProfileResults.Rows[1];
            for (int i = 0; i < rowTemp.Cells.Count; i++)
            {
                rowTemp.Cells[i].Style.BackColor = BACK_OK_COLOR;
                rowTime.Cells[i].Style.BackColor = BACK_OK_COLOR;
                //dataGridView1.Columns[i].HeaderCell.Style.BackColor = BACK_OK_HEADER_COLOR;
            }
        }

        private void InitializeUiSeriesTcSensor()
        {
            bool IsViewSensor = IsView(5);
            Color sensorColor = GetColor(5);
            bool IsViewTemp = IsView(6);
            Color tempColor = GetColor(6);
            uiSeriesTcSensorTemperatures.Color = IsViewSensor ? sensorColor : Color.Transparent;
            uiSeriesTcSensorTemperatures.IsValueShownAsLabel = IsViewSensor;
            uiSeriesTcSensorTemperatures.LabelForeColor = IsViewTemp ? tempColor : Color.Transparent;
            uiSeriesTcSensorTemperatures.SmartLabelStyle.Enabled = IsViewTemp;
            uiSeriesTcSensorTemperatures.SmartLabelStyle.MovingDirection = LabelAlignmentStyles.TopLeft;
            uiSeriesTcSensorTemperatures.MarkerStyle = IsViewTemp ? MarkerStyle.Diamond : MarkerStyle.None;
            uiSeriesTcSensorTemperatures.MarkerColor = IsViewSensor && IsViewTemp ? tempColor : Color.Transparent;
        }

        private void InitializeUiSeriesChSensor()
        {
            bool IsViewSensor = IsView(7);
            Color sensorColor = GetColor(7);
            bool IsViewTemp = IsView(8);
            Color tempColor = GetColor(8);
            uiSeriesChSensorTemperatures.Color = IsViewSensor ? sensorColor : Color.Transparent;
            uiSeriesChSensorTemperatures.IsValueShownAsLabel = IsViewSensor;
            uiSeriesChSensorTemperatures.LabelForeColor = IsViewTemp ? tempColor : Color.Transparent;
            uiSeriesChSensorTemperatures.SmartLabelStyle.Enabled = IsViewTemp;
            uiSeriesChSensorTemperatures.SmartLabelStyle.MovingDirection = LabelAlignmentStyles.BottomRight;
            uiSeriesChSensorTemperatures.MarkerStyle = IsViewTemp ? MarkerStyle.Diamond : MarkerStyle.None;
            uiSeriesChSensorTemperatures.MarkerColor = IsViewSensor && IsViewTemp ? tempColor : Color.Transparent;
        }

        private void ReDrawTCSeries(int i)
        {
            uiSeriesProfileTCs[i].Color = IsViewTC(i) ? GetColorTC(i) : Color.Transparent;
            uiGridProfileResults.Rows[i + Pv.CHANNEL_COUNT + 2].Visible = IsViewTC(i);
            SetMainErrorStatus();
        }

        private void ReDrawCHSeries(int i)
        {
            uiSeriesProfileCHs[i].Color = IsViewCH(i) ? GetColorCH(i) : Color.Transparent;
            uiGridProfileResults.Rows[i + 2].Visible = IsViewCH(i);
            SetMainErrorStatus();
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

        public void ChangeLanguage()
        {
            Langs.Culture = TsmReference.EX.GetCulture(_CFG.Language == "Korean" ? 1 : 0);
            label1.Text = Langs.RUN_PROFILE_CV_SPEED;
            //checkViewZoneTemp.Text = Langs.RUN_PROFILE_VIEW_ZONE_TEMPS;
            //checkSensor.Text = Langs.RUN_PROFILE_SENSOR;
            //groupBox1.Text = Langs.RUN_PROFILE_RTPMS_CALIBRATION_DATA;

            //groupBox2.Text = Langs.RUN_PROFILE_PROFILER_MEASURE_DATA;

            //checkProfileSensor.Text = Langs.RUN_PROFILE_PROFILE_SENSOR;
            NA = Langs.RUN_PROFILE_SPEC_OVER_RANGE;// : "NA";
            uiRdo_DispGraph.Text = Langs.RUN_PROFILE_PRINT_GRAPH;
            uiRdo_DispFullScreen.Text = Langs.RUN_PROFILE_PRINT_SCREEN;
            uiBtnInfo.Text = uiBtnInfo.Text = splitContainer4.Panel2Collapsed ? Langs.RUN_PROFILE_SHOW_OPTION : Langs.RUN_PROFILE_HIDE_OPTION;

            ChangeDataGridViewOverRange();

            tabPage1.Text = Langs.RUN_PROFILE_GENERAL;
            ChangeHeaderName(uiGrid_ViewOption, 1, Langs.RUN_PROFILE_GENERAL_NAME);
            ChangeHeaderName(uiGrid_ViewOption, 2, Langs.RUN_PROFILE_GENERAL_COLOR);

            ChangeHeaderName(uiGrid_DataSelection, 1, Langs.RUN_PROFILE_GENERAL_NAME);
            ChangeHeaderName(uiGrid_DataSelection, 2, Langs.RUN_PROFILE_GENERAL_COLOR);
            ChangeHeaderName(uiGrid_DataSelection, 4, Langs.RUN_PROFILE_GENERAL_NAME);
            ChangeHeaderName(uiGrid_DataSelection, 5, Langs.RUN_PROFILE_GENERAL_COLOR);

            tabPage2.Text = Langs.RUN_PROFILE_SENSOR;
            ChangeHeaderName(uiGridSensorDiff, 1, Langs.RUN_PROFILE_SENSOR_OLD);
            ChangeHeaderName(uiGridSensorDiff, 2, Langs.RUN_PROFILE_SENSOR_CURRENT);
            ChangeHeaderName(uiGridSensorDiff, 3, Langs.RUN_PROFILE_SENSOR_DIFF);

            tabPage3.Text = Langs.RUN_PROFILE_IN_OUT_TEMP;
            ChangeHeaderName(uiGrid_InOutTmp, 1, Langs.RUN_PROFILE_IN_OUT_TEMP_FRONT);
            ChangeHeaderName(uiGrid_InOutTmp, 2, Langs.RUN_PROFILE_IN_OUT_TEMP_REAR);

            int row = 0;
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_FRONT_REAR_SENSOR_VIEW);
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_RECIPE_RANGE_VIEW);
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_ZONE);
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_ZONE_TEMP);
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_ZONE_GRID);
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_RTPM_SENSOR);
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_RTPM_TEMP);
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_STANDARD_SENSOR);
            CheckViewNameOptions(row++, Langs.RUN_PROFILE_GENERAL_STANDARD_TEMP);
        }

        private void ChangeHeaderName(DataGridView datagridview, int column, string name)
        {
            DataGridViewHeaderCell cell = datagridview.Columns[column].HeaderCell;
            if (cell != null)
            {
                cell.Value = name;
            }
        }

        private void uiBtn_Verification_Click(object sender, EventArgs e)
        {
            /*
            if (verificationDialog == null || !verificationDialog.Visible) {
              verificationDialog = new VerificationDialog(main);
            }
            if (!verificationDialog.Visible) {
              AxisX.ScaleView.Zoomable = false;
              chart.ChartAreas[0].AxisY.ScaleView.Zoomable = false;
              chart.ChartAreas[0].CursorY.Interval = 1;
              chart.ChartAreas[0].CursorX.Interval = AxisX.Maximum;
              verificationDialog.Show(this);
              verificationDialog.Location = main.PointToScreen(new Point(splitContainer1.SplitterDistance + 20, 0));
              //verificationDialog.Size = new Size(splitContainer1.Width - splitContainer1.SplitterDistance, 300);
            }*/
        }

        private void uiCbxAutoView_CheckedChanged(object sender, EventArgs e)
        {
            if (uiFormProfileView.GetMain() != null)
            {
                uiFormProfileView.GetMain().UiSettingPage.IsAutoShowingProfileViewer = uiCbxAutoView.Checked;
            }
        }

        private void uiGrid_ViewOption_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                DataGridViewCheckBoxCell check = (DataGridViewCheckBoxCell)uiGrid_ViewOption.Rows[e.RowIndex].Cells[0];
                _CellIdx1 = e.RowIndex;
                _Selected1 = check.Value;
            }
        }

        private void uiGrid_ViewOption_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (uiGrid_ViewOption.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)
            {
                uiGrid_ViewOption.EndEdit();
            }
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                DataGridViewCheckBoxCell check = (DataGridViewCheckBoxCell)uiGrid_ViewOption.Rows[e.RowIndex].Cells[0];
                if (_CellIdx1 == e.RowIndex && _Selected1 == check.Value)
                {
                    check.Value = check.Value == check.FalseValue ? check.TrueValue : check.FalseValue;
                    if (e.RowIndex == 0)
                    {
                        uiAxis_X1_SetMin();
                    }
                    else if (e.RowIndex == 1)
                    {
                        uiAxis_Y2_Init();
                    }
                    else if (e.RowIndex >= 2 && e.RowIndex <= 4)
                    {
                        uiSeriese_Zone_Redraw();
                    }
                    else if (e.RowIndex == 5 || e.RowIndex == 6)
                    {
                        InitializeUiSeriesTcSensor();
                    }
                    else if (e.RowIndex == 7 || e.RowIndex == 8)
                    {
                        InitializeUiSeriesChSensor();
                    }
                }
            }
        }

        private void uiGrid_ViewOption_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (uiGrid_ViewOption.IsCurrentCellDirty)
            {
                uiGrid_ViewOption.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void uiGrid_ViewOption_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2)
            {
                colorDialog.Color = uiGrid_ViewOption.Rows[e.RowIndex].Cells[2].Style.ForeColor;
                if (DialogResult.OK == colorDialog.ShowDialog(this))
                {
                    uiGrid_ViewOption.Rows[e.RowIndex].Cells[2].Style.SelectionForeColor = colorDialog.Color;
                    uiGrid_ViewOption.Rows[e.RowIndex].Cells[2].Style.ForeColor = colorDialog.Color;

                    if (e.RowIndex == 0)
                    {
                        uiAxis_X1_SetMin();
                    }
                    else if (e.RowIndex == 1)
                    {
                        uiAxis_Y2_Init();
                    }
                    else if (e.RowIndex >= 2 && e.RowIndex <= 4)
                    {
                        uiSeriese_Zone_Redraw();
                    }
                    else if (e.RowIndex == 5 || e.RowIndex == 6)
                    {
                        InitializeUiSeriesTcSensor();
                    }
                    else if (e.RowIndex == 7 || e.RowIndex == 8)
                    {
                        InitializeUiSeriesChSensor();
                    }
                }
            }
        }

        private void uiGrid_DataSelection_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (uiGrid_DataSelection.Columns[e.ColumnIndex] is DataGridViewCheckBoxColumn)
            {
                uiGrid_DataSelection.EndEdit();
            }
            if ((e.ColumnIndex == 0 || e.ColumnIndex == 3) && e.RowIndex >= 0)
            {
                DataGridViewCheckBoxCell check = (DataGridViewCheckBoxCell)uiGrid_DataSelection.Rows[e.RowIndex].Cells[e.ColumnIndex];
                if (_CellIdx2 == e.RowIndex && _Selected2 == check.Value)
                {
                    check.Value = check.Value == check.FalseValue ? check.TrueValue : check.FalseValue;
                    if (e.ColumnIndex == 3)
                    {
                        ReDrawCHSeries(e.RowIndex);
                    }
                    else
                    {
                        ReDrawTCSeries(e.RowIndex);
                    }
                }
            }
        }

        private void uiGrid_DataSelection_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (uiGrid_DataSelection.IsCurrentCellDirty)
            {
                uiGrid_DataSelection.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void uiGrid_DataSelection_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if ((e.ColumnIndex == 0 || e.ColumnIndex == 3) && e.RowIndex >= 0)
            {
                DataGridViewCheckBoxCell check = (DataGridViewCheckBoxCell)uiGrid_DataSelection.Rows[e.RowIndex].Cells[e.ColumnIndex];
                _CellIdx2 = e.RowIndex;
                _Selected2 = check.Value;
            }
        }

        private void uiBtn_Print_Click(object sender, EventArgs e)
        {
            if (uiRdo_DispGraph.Checked)
            {
                PrintChart();
            }
            else
            {
                PrintScreen();
            }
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

        private void uiBtn_BackColorChange_Click(object sender, EventArgs e)
        {
            ChangeChartColor(!_CFG.WhiteBackgroundChart);
        }

        private void uiCbxLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeLanguage(true);
        }

        private void ChangeLanguage(bool refresh)
        {
            if (uiCbx_Language.SelectedItem == null)
            {
                uiCbx_Language.SelectedItem = "Korean";
            }
            if (uiCbx_Language.SelectedItem is string typeOfLanguage)
            {
                _CFG.Language = typeOfLanguage;

                if (refresh)
                {
                    UpdateDisplay();
                }
            }
        }

        private void ChangeChartColor(bool white)
        {
            _CFG.WhiteBackgroundChart = white;

            ChartArea ca = uiChart.ChartAreas[0];
            ca.AxisX.LineColor = white ? Color.Black : Color.White;
            ca.AxisY.LineColor = white ? Color.Black : Color.White;

            ca.AxisX.MajorTickMark.LineColor = white ? Color.Black : Color.White;
            ca.AxisX.MinorGrid.LineColor = white ? Color.Black : Color.White;
            ca.AxisX.MinorTickMark.LineColor = white ? Color.Black : Color.White;

            ca.AxisX2.LineColor = white ? Color.Black : Color.White;
            ca.AxisY2.LineColor = white ? Color.Black : Color.White;

            ca.AxisY.MajorGrid.LineColor = white ? Color.Black : Color.White;
            ca.AxisY.MajorTickMark.LineColor = white ? Color.Black : Color.White;
            ca.AxisY.MinorTickMark.LineColor = white ? Color.Black : Color.White;

            ca.AxisX.LabelStyle.ForeColor = white ? Color.Black : Color.White;
            ca.AxisY.LabelStyle.ForeColor = white ? Color.Black : Color.White;
            ca.AxisX2.LabelStyle.ForeColor = white ? Color.Black : Color.White;
            ca.AxisY2.LabelStyle.ForeColor = white ? Color.Black : Color.White;

            uiGrid_ViewOption.Rows[3].Cells[2].Style.ForeColor = white ? Color.Black : Color.Yellow;

            uiSeriesTcSensorTemperatures.SmartLabelStyle.CalloutLineColor = white ? Color.Black : Color.White;
            uiSeriesChSensorTemperatures.SmartLabelStyle.CalloutLineColor = white ? Color.Black : Color.White;
            ca.BackColor = white ? SystemColors.Menu : System.Drawing.Color.Black;
            uiChart.BackColor = white ? Color.Transparent : System.Drawing.Color.DarkGray;

            if (IsView(2))
            {
                uiSeriese_Zone_Redraw();
            }
            uiBtn_BackColorChange.Image = !white ? global::RTPM.Properties.Resources.whiteBackColor : global::RTPM.Properties.Resources.blackBackColor;
        }

        private void PrintScreen()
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
                ppd.Document.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.FormPrintAction);
                ppd.ShowDialog(this);
            }
        }

        private void PrintChart()
        {
            int markerSize = uiSeriesTcSensorTemperatures != null ? uiSeriesTcSensorTemperatures.MarkerSize : 1;
            int markerSize1 = uiSeriesChSensorTemperatures != null ? uiSeriesChSensorTemperatures.MarkerSize : 1;
            int markerSize2 = uiSerieseZone != null ? uiSerieseZone.MarkerSize : 1;
            uiChart.Printing.PrintDocument = new System.Drawing.Printing.PrintDocument();
            if (uiSeriesTcSensorTemperatures != null)
            {
                uiSeriesTcSensorTemperatures.MarkerSize = 1;
            }
            if (uiSeriesChSensorTemperatures != null)
            {
                uiSeriesChSensorTemperatures.MarkerSize = 1;
            }
            if (uiSerieseZone != null)
            {
                uiSerieseZone.MarkerSize = 1;
            }
            uiChart.Printing.PrintDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.GraphPrintAction);
            uiChart.Printing.PageSetup();
            uiChart.Printing.PrintPreview();
            if (uiSeriesTcSensorTemperatures != null)
            {
                uiSeriesTcSensorTemperatures.MarkerSize = markerSize;
            }
            if (uiSeriesChSensorTemperatures != null)
            {
                uiSeriesChSensorTemperatures.MarkerSize = markerSize1;
            }
            if (uiSerieseZone != null)
            {
                uiSerieseZone.MarkerSize = markerSize2;
            }
        }

        private void GraphPrintAction(object sender, System.Drawing.Printing.PrintPageEventArgs e)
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
            uiChart.Printing.PrintPaint(e.Graphics, chartPosition);
        }

        private void FormPrintAction(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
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
            e.Graphics.DrawImage((Image) GetImage(), rect);//e.PageBounds);//e.PageSettings.Margins.Left, e.PageSettings.Margins.Top);
        }

        public static bool IsNumber(string me)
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

        private bool IsView(int rowIndex)
        {
            var cell = (DataGridViewCheckBoxCell)uiGrid_ViewOption.Rows[rowIndex].Cells[0];
            return cell.Value == cell.TrueValue ? true : false;
        }

        public bool IsViewTC(int i)
        {
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrid_DataSelection.Rows[i].Cells[0];
            return cell.Value == cell.TrueValue ? true : false;
        }

        public bool IsViewCH(int i)
        {
            DataGridViewCheckBoxCell cell = (DataGridViewCheckBoxCell)uiGrid_DataSelection.Rows[i].Cells[3];
            return cell.Value == cell.TrueValue ? true : false;
        }

        private bool IsDistanceUnit()
        {
            return uiCbxUnit.SelectedIndex == UNIT_DISTANCE;
        }

        public bool IsViewCheckAny()
        {
            bool checks = false;
            for (int i = 0; i < uiGrid_DataSelection.RowCount; i++)
            {
                if (IsViewCH(i) || IsViewTC(i))
                {
                    checks = true;
                }
            }

            return checks;
        }

        private bool IsSpecError()
        {
            return ((RectangleAnnotation) uiChart.Annotations[0]).BackColor == BACK_SPECOUT_COLOR;
        }

        public double DistanceToTime(double distance)
        {
            return 6 * distance / _Recipe.SetCVSpeed;
        }

        public double TimeToDistance(double time)
        {
            return time * _Recipe.SetCVSpeed / 6;
        }

        public int[] ToStartEndPoints(int index)
        {
            if (index == 0) return new int[] { 1, 3 };
            if (index == 1) return new int[] { 4, 6 };
            if (index == 2) return new int[] { 7, 9 };
            if (index == 3) return new int[] { 10, 11 };
            if (index == 4) return new int[] { 12, 13 };

            return new int[] { 14, 16 };

        }

        public int ToIndex(int v)
        {
            if (v >= 1 && v <= 3) return 0;
            if (v >= 4 && v <= 6) return 1;
            if (v >= 7 && v <= 9) return 2;
            if (v >= 10 && v <= 11) return 3;
            if (v >= 12 && v <= 13) return 4;
            if (v >= 14 && v <= 16) return 5;

            return -1;
        }

        public void ReverseChartDistance(bool isReversed)
        {
            if (isReversed)
            {
                if (uiAxis_X1 != null) uiAxis_X1.IsReversed = true;
                if (uiAxis_X2 != null) uiAxis_X2.IsReversed = true;
            }
            else
            {
                if (uiAxis_X1 != null) uiAxis_X1.IsReversed = false;
                if (uiAxis_X2 != null) uiAxis_X2.IsReversed = false;
            }
        }


        private void ComputeProfileResults(string header, int channel, int sectionIndex, double mindist, double maxdist, double peakTemp, bool viewOKSepc)
        {
            var rowIndex = header.StartsWith("CH") ? channel + 1 : channel + 1 + Pv.CHANNEL_COUNT;
            var results = new double[3];
            var oks = new bool[3];
            var hasRange = (mindist > -1 && maxdist > -1) || (peakTemp > 0d);
            if (sectionIndex == Pv.SECT1 && _Recipe.UseRamp1TimeCriterion)
            {
                hasRange = mindist >= 0d && maxdist > mindist && _isRamp1FoundSP[channel] && _isRamp1FoundEP[channel];
            }
            if (_Recipe.UisysAnalysisEnabled)
                hasRange = _uisysChannelResults[channel] != null && _uisysChannelResults[channel].Valid[sectionIndex];

            if (hasRange)
            {
                GetSpecIns(header, channel, sectionIndex, mindist, maxdist, peakTemp, ref results, ref oks);
            }

            var gridRow = uiGridProfileResults.Rows[rowIndex + 1];
            if (sectionIndex == 0)
            {
                gridRow.Cells[0].Value = header;
            }

            var startends = ToStartEndPoints(sectionIndex);
            var cnt = 0;
            for (int cellIdx = startends[0]; cellIdx <= startends[1]; cellIdx++)
            {
                string valueStr;
                if (_Recipe.IsResultsRound)
                {
                    valueStr = $"{results[cnt++]:0.0}";
                }
                else
                {
                    valueStr = $"{results[cnt++]:F2}";
                }

                gridRow.Cells[cellIdx].Value = hasRange ? valueStr : Langs.RUN_PROFILE_SPEC_OVER_RANGE;

                if (viewOKSepc && gridRow.Cells[cellIdx].Visible)
                {
                    if (!oks[2] && !IsSpecError())
                    {
                        SetSpecError(true);
                    }
                }

                gridRow.Cells[cellIdx].Style.BackColor = !oks[2] ? BACK_SPECOUT_COLOR : BACK_OK_COLOR;
                gridRow.Cells[cellIdx].Style.ForeColor = FORE_OK_COLOR;
            }
        }

        private void GetSpecIns(string header, int channel, int sectionIndex, double mindist, double maxdist, double peakTemp, ref double[] results, ref bool[] oks)
        {
            if (_Recipe.UisysAnalysisEnabled)
            {
                GetSpecIn_Uisys(channel, sectionIndex, peakTemp, ref results, ref oks);
                if (sectionIndex == Pv.SECT1 && _Recipe.UseRamp1TimeCriterion)
                {
                    RTPMsCustomPattern.ApplyRamp1TimeCriterion(
                        DistanceToTime(maxdist) - DistanceToTime(mindist),
                        _Recipe.Ramp1TimeLcl, _Recipe.Ramp1TimeUcl, _Recipe.SetPWIPercent, results, oks);
                }
                return;
            }
            int type = _Recipe.SelectedAnalysisType;
            switch (type)
            {
                case (int) AnalysisType.Seilieco:
                {
                    GetSpedIn_Seilieco(header, channel, sectionIndex, peakTemp, ref results, ref oks);
                }
                break;
                case (int) AnalysisType.Div:
                {
                    GetSpecIn_Div(channel, sectionIndex, mindist, maxdist, peakTemp, ref results, ref oks);
                }
                break;
                case (int) AnalysisType.DeltaT:
                {
                    GetSpecIn_DeltaT(channel, sectionIndex, mindist, maxdist, peakTemp, ref results, ref oks);
                }
                break;
                default:
                {
                    GetSpecIn_Default(channel, sectionIndex, mindist, maxdist, peakTemp, ref results, ref oks);
                }
                break;
            }

            if (type == (int) AnalysisType.Kick)
            {
                if (sectionIndex == Pv.SECT1)
                {
                    double minTemp = _Recipe.SetRecipeTemps[sectionIndex, 0];
                    double maxTemp = _Recipe.SetRecipeTemps[sectionIndex, 1];
                    double minTime = _Recipe.SetRecipeTimes[sectionIndex, 0];
                    double maxTime = _Recipe.SetRecipeTimes[sectionIndex, 1];

                    // slope
                    results[2] = _IMain.ComputeKickSlope(_foundRamp1Temperatures[channel], _IMain.Cfg.KickSlopeInterval);

                    // pwi
                    double rcpTimeDiff = maxTime - minTime;
                    double rcpTimeDiffHalf = rcpTimeDiff * 0.5;

                    results[1] = 100d * (results[2] - (minTime + rcpTimeDiffHalf)) / rcpTimeDiffHalf;

                    // spec in/out of slope
                    oks[2] = minTime <= results[2] && results[2] <= maxTime;

                    // spec in/out of pwi
                    var pwi = _Recipe.SetPWIPercent;
                    oks[1] = -pwi <= results[1] && results[1] <= pwi;
                }
            }

            if (sectionIndex == Pv.SECT1 && _Recipe.UseRamp1TimeCriterion)
            {
                RTPMsCustomPattern.ApplyRamp1TimeCriterion(
                    DistanceToTime(maxdist) - DistanceToTime(mindist),
                    _Recipe.Ramp1TimeLcl, _Recipe.Ramp1TimeUcl, _Recipe.SetPWIPercent, results, oks);
            }
        }

        private void FindSections_Uisys(List<double> temperatures, List<double> distances, int ch)
        {
            var result = UisysProfileAnalyzer.Analyze(temperatures, _Recipe.SetSamplingTime,
                _Recipe.SetRecipeTemps, _Recipe.UseRamp2PeakTemp,
                _Recipe.Use2ndSoakTmpUclAsReflowTmpLcl, _Recipe.UseCoolingTmpLclAsPeakTmp,
                _Recipe.UisysRamp1Window, _Recipe.UisysRamp3Window, _Recipe.UisysCoolingWindow);
            _uisysChannelResults[ch] = result;
            var lists = new[] { _foundRamp1Temperatures[ch], _foundSoak1Temperatures[ch],
                _foundRamp2Temperatures[ch], _foundSoak2Temperatures[ch], null, _foundCoolTemperatures[ch] };
            for (int section = 0; section < Pv.SECTION_COUNT; section++)
            {
                if (lists[section] != null) lists[section].Clear();
                int first = result.Indices[section, 0], last = result.Indices[section, 1];
                if (!result.Valid[section] || first < 0 || last >= distances.Count) continue;
                _foundSectionRanges[section, 0] = distances[first];
                _foundSectionRanges[section, 1] = distances[last];
                if (lists[section] != null) lists[section].AddRange(temperatures.GetRange(first, last - first + 1));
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
            bool slopeSection = sectionIndex == Pv.SECT1 || sectionIndex == Pv.SECT3 || sectionIndex == Pv.SECT6;
            double value = channel.Values[sectionIndex];
            double lower = sectionIndex == Pv.SECT5 ? _Recipe.SetRecipeTemps[sectionIndex, 0] : _Recipe.SetRecipeTimes[sectionIndex, 0];
            double upper = sectionIndex == Pv.SECT5 ? _Recipe.SetRecipeTemps[sectionIndex, 1] : _Recipe.SetRecipeTimes[sectionIndex, 1];
            results[0] = slopeSection ? channel.Durations[sectionIndex] : value;
            results[1] = _IMain.ComputePwi(value, lower, upper);
            results[2] = channel.Slopes[sectionIndex];
            oks[1] = _IMain.IsSpecInOut(results[1], -_Recipe.SetPWIPercent, _Recipe.SetPWIPercent);
            bool withinSpec = _IMain.IsSpecInOut(value, lower, upper);
            oks[0] = withinSpec;
            oks[2] = slopeSection ? withinSpec : oks[1];
            if (slopeSection)
            {
                double tempLower = _Recipe.SetRecipeTemps[sectionIndex, 0];
                double tempUpper = _Recipe.SetRecipeTemps[sectionIndex, 1];
                if (sectionIndex == Pv.SECT3)
                {
                    if (_Recipe.UseRamp2PeakTemp) tempUpper = peakTemp;
                    if (_Recipe.Use2ndSoakTmpUclAsReflowTmpLcl) tempUpper = _Recipe.SetRecipeTemps[Pv.SECT4, 0];
                }
                if (sectionIndex == Pv.SECT6 && _Recipe.UseCoolingTmpLclAsPeakTmp) tempLower = peakTemp;
                double difference = tempUpper - tempLower;
                double firstBound = Math.Abs(difference / upper), secondBound = Math.Abs(difference / lower);
                oks[0] = _IMain.IsSpecInOut(channel.Durations[sectionIndex], Math.Min(firstBound, secondBound), Math.Max(firstBound, secondBound));
            }
        }

        private void GetSpecIn_Default(int ch, int sectionIndex, double mindist, double maxdist, double peakTemp, ref double[] results, ref bool[] oks)
        {
            var timeLL = _IMain.ConvertDistanceToTime(mindist);
            var timeUL = _IMain.ConvertDistanceToTime(maxdist);
            var spec1LL = _Recipe.SetRecipeTemps[sectionIndex, 0];
            var spec1UL = _Recipe.SetRecipeTemps[sectionIndex, 1];
            var spec2LL = _Recipe.SetRecipeTimes[sectionIndex, 0];
            var spec2UL = _Recipe.SetRecipeTimes[sectionIndex, 1];
            var pwiLimit = _Recipe.SetPWIPercent;
            var isRamp2_UsePeak = _Recipe.UseRamp2PeakTemp;
            var isRamp2_useSoak2Lcl = _Recipe.Use2ndSoakTmpUclAsReflowTmpLcl;
            var soak2LL = _Recipe.SetRecipeTemps[Pv.SECT4, 0];
            var isCool1_UsePeakTemp = _Recipe.UseCoolingTmpLclAsPeakTmp;

            switch (sectionIndex)
            {
                case Pv.SECT1:
                {
                    if (_foundRamp1Temperatures[ch].Count == 0)
                    {
                        break;
                    }
                    results[0] = timeUL - timeLL;
                    results[2] = results[0] == 0 ? double.PositiveInfinity : (_foundRamp1Temperatures[ch].Last() - _foundRamp1Temperatures[ch].First()) / results[0];
                    results[1] = _IMain.ComputePwi(results[2], spec2LL, spec2UL);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);
                    results[2] = results[2].Round(3);

                    var diffTemp = spec1UL - spec1LL;
                    var minTime = diffTemp / spec2UL;
                    var maxTime = diffTemp / spec2LL;


                    oks[0] = _IMain.IsSpecInOut(results[0], minTime, maxTime);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);
                }
                break;

                case Pv.SECT3:
                {
                    if (_foundRamp2Temperatures[ch].Count == 0)
                    {
                        break;
                    }
                    results[0] = timeUL - timeLL;
                    results[2] = results[0] == 0 ? double.PositiveInfinity : (_foundRamp2Temperatures[ch].Last() - _foundRamp2Temperatures[ch].First()) / results[0];
                    results[1] = _IMain.ComputePwi(results[2], spec2LL, spec2UL);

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

                    oks[0] = _IMain.IsSpecInOut(results[0], minTime, maxTime);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);
                }
                break;

                case Pv.SECT6:
                {
                    if (_foundCoolTemperatures[ch].Count == 0)
                    {
                        break;
                    }

                    results[0] = timeUL - timeLL;
                    results[2] = results[0] == 0 ? double.PositiveInfinity : (_foundCoolTemperatures[ch].Last() - _foundCoolTemperatures[ch].First()) / results[0];
                    results[1] = _IMain.ComputePwi(results[2], spec2UL, spec2LL);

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

                    oks[0] = _IMain.IsSpecInOut(results[0], minTime, maxTime);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);
                }
                break;

                case Pv.SECT2:
                {
                    if (_foundSoak1Temperatures[ch].Count == 0)
                    {
                        break;
                    }
                    results[0] = timeUL - timeLL;
                    results[1] = _IMain.ComputePwi(results[0], spec2LL, spec2UL);
                    results[2] = results[0] == 0 ? double.PositiveInfinity : (_foundSoak1Temperatures[ch].Last() - _foundSoak1Temperatures[ch].First()) / results[0];

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);
                    results[2] = results[2].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec2LL, spec2UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = oks[1];
                }
                break;

                case Pv.SECT4:
                {
                    if (_foundSoak2Temperatures[ch].Count == 0)
                    {
                        break;
                    }
                    results[0] = timeUL - timeLL;
                    results[1] = _IMain.ComputePwi(results[0], spec2LL, spec2UL);
                    results[2] = results[0] == 0 ? double.PositiveInfinity : (_foundSoak2Temperatures[ch].Last() - _foundSoak2Temperatures[ch].First()) / results[0];

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);
                    results[2] = results[2].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec2LL, spec2UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = oks[1];
                }
                break;

                case Pv.SECT5:
                {
                    results[0] = peakTemp;
                    results[1] = _IMain.ComputePwi(peakTemp, spec1LL, spec1UL);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec1LL, spec1UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);
                }
                break;

            }
        }

        private void GetSpedIn_Seilieco(string header, int channel, int sectionIndex, double peakTemp, ref double[] results, ref bool[] oks)
        {
            if (header.StartsWith("CH"))
            {
                oks = Recipe.RecipeSettingView.ComputeProfileResult_Seilieco(
                    sectionIndex,
                    peakTemp,
                    _Recipe.BoundaryTmpsCH[channel, sectionIndex, 0],
                    _Recipe.BoundaryTmpsCH[channel, sectionIndex, 1],
                    DistanceToTime(_Recipe.BoundaryTimesCH[channel, sectionIndex, 0]),
                    DistanceToTime(_Recipe.BoundaryTimesCH[channel, sectionIndex, 1]),
                    out results,
                    _Recipe.SetRecipeTemps[sectionIndex, 0],
                    _Recipe.SetRecipeTemps[sectionIndex, 1],
                    _Recipe.SetRecipeTimes[sectionIndex, 0],
                    _Recipe.SetRecipeTimes[sectionIndex, 1],
                    _Recipe.SetPWIPercent);
            }
            else if (header.StartsWith("TC"))
            {
                oks = Recipe.RecipeSettingView.ComputeProfileResult_Seilieco(
                    sectionIndex,
                    peakTemp,
                    _Recipe.BoundaryTmpsTC[channel, sectionIndex, 0],
                    _Recipe.BoundaryTmpsTC[channel, sectionIndex, 1],
                    DistanceToTime(_Recipe.BoundaryTimesTC[channel, sectionIndex, 0]),
                    DistanceToTime(_Recipe.BoundaryTimesTC[channel, sectionIndex, 1]),
                    out results,
                    _Recipe.SetRecipeTemps[sectionIndex, 0],
                    _Recipe.SetRecipeTemps[sectionIndex, 1],
                    _Recipe.SetRecipeTimes[sectionIndex, 0],
                    _Recipe.SetRecipeTimes[sectionIndex, 1],
                    _Recipe.SetPWIPercent);
            }
        }

        private void GetSpecIn_Div(int ch, int sectionIndex, double mindist, double maxdist, double peakTemp, ref double[] results, ref bool[] oks)
        {
            var timeLL = _IMain.ConvertDistanceToTime(mindist);
            var timeUL = _IMain.ConvertDistanceToTime(maxdist);
            var spec1LL = _Recipe.SetRecipeTemps[sectionIndex, 0];
            var spec1UL = _Recipe.SetRecipeTemps[sectionIndex, 1];
            var spec2LL = _Recipe.SetRecipeTimes[sectionIndex, 0];
            var spec2UL = _Recipe.SetRecipeTimes[sectionIndex, 1];
            var pwiLimit = _Recipe.SetPWIPercent;
            var isRamp2_useSoak2Lcl = _Recipe.Use2ndSoakTmpUclAsReflowTmpLcl;
            var soak2LL = _Recipe.SetRecipeTemps[Pv.SECT4, 0];
            var isRamp2_UsePeak = _Recipe.UseRamp2PeakTemp;
            var isCool1_UsePeakTemp = _Recipe.UseCoolingTmpLclAsPeakTmp;

            switch (sectionIndex)
            {
                case Pv.SECT1:
                {
                    results[0] = timeUL - timeLL;
                    results[2] = _IMain.ComputeSlopeDiv(_foundRamp1Temperatures[ch], PREF.Get().Ramp1Unit);
                    results[1] = _IMain.ComputePwi(results[2], spec2LL, spec2UL);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);
                    results[2] = results[2].Round(3);

                    var diffTemp = spec1UL - spec1LL;
                    var timeLcl = (diffTemp / spec2UL).Round(3);
                    var timeUcl = (diffTemp / spec2LL).Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], timeLcl, timeUcl);   // time
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);// pwi
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL); // slope
                }
                break;
                case Pv.SECT3:
                {
                    results[0] = timeUL - timeLL;
                    results[2] = _IMain.ComputeSlopeDiv(_foundRamp2Temperatures[ch], PREF.Get().Ramp2Unit);
                    results[1] = _IMain.ComputePwi(results[2], spec2LL, spec2UL);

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

                    oks[0] = _IMain.IsSpecInOut(results[0], timeLcl, timeUcl);    // time
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit); // pwi
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);  // slope
                }
                break;
                case Pv.SECT6:
                {
                    results[0] = timeUL - timeLL;
                    results[2] = _IMain.ComputeSlopeDiv_Cool(_foundCoolTemperatures[ch], PREF.Get().CoolUnit);
                    results[1] = _IMain.ComputePwi(results[2], spec2LL, spec2UL);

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

                    oks[0] = _IMain.IsSpecInOut(results[0], timeLcl, timeUcl);    // time  
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit); // pwi
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);  // slope
                }
                break;
                case Pv.SECT2:
                {
                    results[0] = timeUL - timeLL;
                    results[1] = _IMain.ComputePwi(results[0], spec2LL, spec2UL);                                  //  pwi
                    results[2] = _IMain.ComputeSlopeDiv(_foundSoak1Temperatures[ch], PREF.Get().Ramp1Unit);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);
                    results[2] = results[2].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec2LL, spec2UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = oks[1];
                }
                break;
                case Pv.SECT4:
                {
                    results[0] = timeUL - timeLL;
                    results[1] = _IMain.ComputePwi(results[0], spec2LL, spec2UL);                                  // pwi

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec2LL, spec2UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = oks[1];
                }
                break;
                case Pv.SECT5:
                {
                    results[0] = peakTemp;
                    results[1] = _IMain.ComputePwi(peakTemp, spec1LL, spec1UL);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec1LL, spec1UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = oks[1];
                }
                break;

            }
        }

        private void GetSpecIn_DeltaT(int ch, int sectionIndex, double mindist, double maxdist, double peakTemp, ref double[] results, ref bool[] oks)
        {
            var timeLL = _IMain.ConvertDistanceToTime(mindist);
            var timeUL = _IMain.ConvertDistanceToTime(maxdist);
            var spec1LL = _Recipe.SetRecipeTemps[sectionIndex, 0];
            var spec1UL = _Recipe.SetRecipeTemps[sectionIndex, 1];
            var spec2LL = _Recipe.SetRecipeTimes[sectionIndex, 0];
            var spec2UL = _Recipe.SetRecipeTimes[sectionIndex, 1];
            var pwiLimit = _Recipe.SetPWIPercent;
            var isRamp2_useSoak2Lcl = _Recipe.Use2ndSoakTmpUclAsReflowTmpLcl;
            var soak2LL = _Recipe.SetRecipeTemps[Pv.SECT4, 0];
            var isRamp2_UsePeak = _Recipe.UseRamp2PeakTemp;
            var isCool1_UsePeakTemp = _Recipe.UseCoolingTmpLclAsPeakTmp;

            switch (sectionIndex)
            {
                case Pv.SECT1:
                {
                    #region ramp 1
                    results[0] = timeUL - timeLL;
                    results[2] = _IMain.ComputeSlopeDeltaT(_foundRamp1Temperatures[ch], PREF.Get().Ramp1Unit);
                    results[1] = _IMain.ComputePwi(results[2], spec2LL, spec2UL);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);
                    results[2] = results[2].Round(3);

                    var diffTemp = spec1UL - spec1LL;
                    var minTime = (diffTemp / spec2UL).Round(3);
                    var maxTime = (diffTemp / spec2LL).Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], minTime, maxTime);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);
                    #endregion
                }
                break;
                case Pv.SECT3:
                {
                    #region ramp2
                    results[0] = timeUL - timeLL;
                    results[2] = _IMain.ComputeSlopeDeltaT(_foundRamp2Temperatures[ch], PREF.Get().Ramp2Unit);
                    results[1] = _IMain.ComputePwi(results[2], spec2LL, spec2UL);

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

                    oks[0] = _IMain.IsSpecInOut(results[0], minTime, maxTime);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);
                    #endregion
                }
                break;
                case Pv.SECT6:
                {
                    #region cool
                    results[0] = timeUL - timeLL;
                    results[2] = _IMain.ComputeSlopeDeltaT_Cool(_foundCoolTemperatures[ch], PREF.Get().CoolUnit);
                    results[1] = _IMain.ComputePwi(results[2], spec2UL, spec2LL);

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

                    oks[0] = _IMain.IsSpecInOut(results[0], minTime, maxTime);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = _IMain.IsSpecInOut(results[2], spec2LL, spec2UL);
                    #endregion
                }
                break;

                case Pv.SECT2:
                {
                    results[0] = timeUL - timeLL;
                    results[1] = _IMain.ComputePwi(results[0], spec2LL, spec2UL);
                    results[2] = _IMain.ComputeSlopeDeltaT(_foundSoak1Temperatures[ch], PREF.Get().Ramp1Unit);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);
                    results[2] = results[2].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec2LL, spec2UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = oks[1];
                }
                break;
                case Pv.SECT4:
                {
                    results[0] = timeUL - timeLL;
                    results[1] = _IMain.ComputePwi(results[0], spec2LL, spec2UL);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec2LL, spec2UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = oks[1];
                }
                break;
                case Pv.SECT5:
                {
                    results[0] = peakTemp;
                    results[1] = _IMain.ComputePwi(peakTemp, spec1LL, spec1UL);

                    results[0] = results[0].Round(3);
                    results[1] = results[1].Round(3);

                    oks[0] = _IMain.IsSpecInOut(results[0], spec1LL, spec1UL);
                    oks[1] = _IMain.IsSpecInOut(results[1], -pwiLimit, pwiLimit);
                    oks[2] = oks[1];
                }
                break;

            }
        }


        private void InitializeFoundSectionTemperatures()
        {
            for (int i = 0; i < Pv.CHANNEL_COUNT; i++)
            {
                _foundRamp1Temperatures[i] = new List<double>();
                _foundRamp2Temperatures[i] = new List<double>();
                _foundSoak1Temperatures[i] = new List<double>();
                _foundSoak2Temperatures[i] = new List<double>();
                _foundCoolTemperatures[i] = new List<double>();
            }
        }

        private void FindSections(List<double> temperatures, List<double> distances, int ch)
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

            InitRecipeRanges();

            if (_Recipe.UisysAnalysisEnabled)
            {
                FindSections_Uisys(temperatures, distances, ch);
                return;
            }

            var peakTemp = temperatures.Max();
            var peakDist = distances[temperatures.IndexOf(peakTemp)];
            int type = _Recipe.SelectedAnalysisType;

            _foundRamp1Temperatures[ch].Clear();
            _foundSoak1Temperatures[ch].Clear();
            _foundRamp2Temperatures[ch].Clear();
            _foundSoak2Temperatures[ch].Clear();
            _foundCoolTemperatures[ch].Clear();

            for (int i = 1; i < temperatures.Count - 1; i++)
            {
                var pre = (double)temperatures[i - 1];
                var cur = (double)temperatures[i];
                var post = (double)temperatures[i + 1];
                var dist = (double)distances[i];
                FindSection_Ramp1(pre, cur, post, dist, ch);
                FindSection_Soak1(pre, cur, post, dist, ch);
                FindSection_Ramp2(pre, cur, post, dist, ch, peakTemp);
                FindSection_Soak2(pre, cur, post, dist, peakDist, ch);
                FindSection_Cool(pre, cur, post, dist, peakTemp, peakDist, ch, i == temperatures.Count - 2);
            }
        }

        private void FindSection_Ramp1(double preVal, double curVal, double nextVal, double distance, int ch)
        {
            var section = Pv.SECT1;
            var minLimit = _Recipe.SetRecipeTemps[section, 0];
            var maxLimit = _Recipe.SetRecipeTemps[section, 1];

            // 시작점 찾기
            if (!_isRamp1FoundSP[ch] && distance >= 0)
            {
                if (preVal < minLimit && minLimit <= curVal && minLimit <= nextVal)
                {
                    _isRamp1FoundSP[ch] = true;
                    _ramp1InRange[ch] = true;

                    _temporaryFoundSectionRanges[section, 0] = curVal;
                    _foundSectionRanges[section, 0] = distance;
                }
                // minLimit이 0 distance 이전에 있을 경우
                else if (minLimit <= curVal)
                {
                    _isRamp1FoundSP[ch] = true;
                    _ramp1InRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
            }

            // 기록
            if (_ramp1InRange[ch])
            {
                _foundRamp1Temperatures[ch].Add(curVal);
            }

            // 끝점 찾기
            if (_isRamp1FoundSP[ch] && !_isRamp1FoundEP[ch] && distance >= 0)
            {
                if (preVal <= maxLimit && curVal <= maxLimit && maxLimit < nextVal)
                {
                    _isRamp1FoundEP[ch] = true;
                    _ramp1InRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance;
                }
                else if (maxLimit <= curVal)
                {
                    _isRamp1FoundEP[ch] = true;
                    _ramp1InRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance;
                }
            }
        }

        private void FindSection_Soak1(double preValue, double curValue, double nextValue, double distance, int ch)
        {
            var section = Pv.SECT2;
            var minLimit = _Recipe.SetRecipeTemps[section, 0];
            var maxLimit = _Recipe.SetRecipeTemps[section, 1];

            if (!_isSoak1FoundSP[ch] && distance >= 0)
            {
                if (preValue < minLimit && minLimit <= curValue && minLimit <= nextValue)
                {
                    _isSoak1FoundSP[ch] = true;
                    _soak1InRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
                else if (minLimit <= curValue)
                {
                    _isSoak1FoundSP[ch] = true;
                    _soak1InRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
            }

            if (_soak1InRange[ch])
            {
                _foundSoak1Temperatures[ch].Add(curValue);
            }

            if (_isSoak1FoundSP[ch] && !_isSoak1FoundEP[ch] && distance >= 0)
            {
                if (preValue <= maxLimit && curValue <= maxLimit && maxLimit < nextValue)
                {
                    _isSoak1FoundEP[ch] = true;
                    _soak1InRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance;
                }
                else if (maxLimit <= curValue)
                {
                    _isSoak1FoundEP[ch] = true;
                    _soak1InRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance;
                }
            }
        }

        private void FindSection_Ramp2(double preVal, double curVal, double nextVal, double distance, int ch, double peakTemp)
        {
            var section = Pv.SECT3;
            var minLimit = _Recipe.SetRecipeTemps[section, 0];
            var maxLimit = _Recipe.SetRecipeTemps[section, 1];

            if (_Recipe.UseRamp2PeakTemp)
            {
                maxLimit = peakTemp;
            }
            if (_Recipe.Use2ndSoakTmpUclAsReflowTmpLcl)
            {
                maxLimit = _Recipe.SetRecipeTemps[Pv.SECT4, 0];
            }

            if (!_isRamp2FoundSP[ch] && distance >= 0)
            {
                if (preVal < minLimit && minLimit <= curVal && minLimit <= nextVal)
                {
                    _isRamp2FoundSP[ch] = true;
                    _ramp2InRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
                else if (minLimit <= curVal)
                {
                    _isRamp2FoundSP[ch] = true;
                    _ramp2InRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
            }

            if (_ramp2InRange[ch])
            {
                _foundRamp2Temperatures[ch].Add(curVal);
            }

            if (_isRamp2FoundSP[ch] && !_isRamp2FoundEP[ch] && distance >= 0)
            {
                if (preVal <= maxLimit && curVal <= maxLimit && maxLimit < nextVal)
                {
                    _isRamp2FoundEP[ch] = true;
                    _ramp2InRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance/* + _analyzer.TimeToDist(_Recipe.SetSamplingTime)*/;
                }
                else if (maxLimit <= curVal)
                {
                    _isRamp2FoundEP[ch] = true;
                    _ramp2InRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance/* + _analyzer.TimeToDist(_Recipe.SetSamplingTime)*/;
                }
            }
        }

        private void FindSection_Soak2(double preValue, double curValue, double nextValue, double distance, double peakDist, int ch)
        {
            var section = Pv.SECT4;
            var minLimit = _Recipe.SetRecipeTemps[section, 0];
            var maxLimit = _Recipe.SetRecipeTemps[section, 1];

            // up hill
            if (!_isSoak2FoundSP[ch] && distance >= 0)
            {
                if (preValue < minLimit && minLimit <= curValue && minLimit <= nextValue)
                {
                    _isSoak2FoundSP[ch] = true;
                    _soak2InRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
                else if (minLimit <= curValue)
                {
                    _isSoak2FoundSP[ch] = true;
                    _soak2InRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
            }


            if (_soak2InRange[ch])
            {
                _foundSoak2Temperatures[ch].Add(curValue);
            }

            // down hill
            if (_isSoak2FoundSP[ch] && !_isSoak2FoundEP[ch] && distance >= 0 && peakDist <= distance)
            {
                if (preValue >= maxLimit && curValue >= maxLimit && maxLimit > nextValue)
                {
                    _isSoak2FoundEP[ch] = true;
                    _soak2InRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance/* + _analyzer.TimeToDist(_Recipe.SetSamplingTime)*/;
                }
                else if (curValue <= maxLimit)
                {
                    _isSoak2FoundEP[ch] = true;
                    _soak2InRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance/* + _analyzer.TimeToDist(_Recipe.SetSamplingTime)*/;
                }
            }
        }

        private void FindSection_Cool(double preVal, double curVal, double nextVal, double distance, double peakTemp, double peakDist, int ch, bool isLast = false)
        {
            var section = Pv.SECT6;
            var minLimit = _Recipe.SetRecipeTemps[section, 0];
            var maxLimit = _Recipe.SetRecipeTemps[section, 1];

            if (_Recipe.UseCoolingTmpLclAsPeakTmp)
            {
                minLimit = peakTemp;
            }

            if (!_isCoolFoundSP[ch] && distance >= 0 && peakDist <= distance)
            {
                if (preVal > minLimit && minLimit >= curVal && minLimit >= nextVal)
                {
                    _isCoolFoundSP[ch] = true;
                    _coolInRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
                // peak 온도를 min limit으로 사용할 경우.
                else if (minLimit == curVal)
                {
                    _isCoolFoundSP[ch] = true;
                    _coolInRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
                else if (curVal <= minLimit)
                {
                    _isCoolFoundSP[ch] = true;
                    _coolInRange[ch] = true;

                    _foundSectionRanges[section, 0] = distance;
                }
            }

            if (_coolInRange[ch])
            {
                _foundCoolTemperatures[ch].Add(curVal);
            }

            if (_isCoolFoundSP[ch] && !_isCoolFoundEP[ch] && distance >= 0 && peakDist <= distance)
            {
                if (preVal >= maxLimit && curVal >= maxLimit && maxLimit > nextVal)
                {
                    _isCoolFoundEP[ch] = true;
                    _coolInRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance/* + _analyzer.TimeToDist(_Recipe.SetSamplingTime)*/;
                }
                else if (curVal <= maxLimit)
                {
                    _isCoolFoundEP[ch] = true;
                    _coolInRange[ch] = false;

                    _foundSectionRanges[section, 1] = distance/* + _analyzer.TimeToDist(_Recipe.SetSamplingTime)*/;
                }
            }
            else if (isLast && !_isCoolFoundEP[ch])
            {
                _isCoolFoundEP[ch] = true;
                _coolInRange[ch] = false;

                _foundSectionRanges[section, 1] = distance/* + _analyzer.TimeToDist(_Recipe.SetSamplingTime)*/;
            }
        }

    }
}

