using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections;
using System.Windows.Forms.DataVisualization.Charting;
using NamkangControls;
using Access = Microsoft.Office.Interop.Access;
using TsmReference;

namespace RTPM.ViewProfile
{
    public partial class LogView : UserControl
    {
        private const int MAX_PROFILER_CHANNEL_NUMBER = 12;

        private MainForm main;
        private Recipe.RecipeSettingView recipePage;
        private CFG properties;
        private RTPMsCustomPattern recipe;

        private Hashtable lines = new Hashtable();

        private Axis AxisX;
        private Axis AxisX2;
        private double XMaximum = 0d;

        private ArrayList SensorDistances = new ArrayList();
        private ArrayList SensorTemps = new ArrayList();

        private Series[] CHSeries = new Series[MAX_PROFILER_CHANNEL_NUMBER];
        private ChartLineColorControl[] ucChartLineColorControls = new ChartLineColorControl[MAX_PROFILER_CHANNEL_NUMBER];

        private ArrayList CalibrationDistance = new ArrayList();
        private ArrayList CalibrationStartEndIndexsBySensorIndex = new ArrayList();

        private double cvspeed = 80d;

        private bool firstSet = false;
        private bool isOpenCalFile = false;

        private Chart[] uiCrtSpcGraphs = new Chart[Pv.SECTION_COUNT];

        private bool _isAccessInstalled = false; // Version 6.4.1

        private int[] arrays = { 0, 1, 2, 3, 4, 5 };

        private Hashtable ranges = new Hashtable();

        private string[] _recipeItemNames =
        {
            "Channel",
            "Soak Rising Time", "PWI", "℃/sec",
            "Soak Time", "PWI", "℃/sec",
            "Ramp Up Time", "PWI", "℃/sec",
            "Reflow Time", "PWI",
            "Max Temp", "PWI",
            "Cool Down Time", "PWI", "℃/sec",
        };

        private int[] _recipeItemNamesWidth =
        {
            60,
            120, 50, 60,
            90, 50, 60,
            110, 50, 60,
            90, 50,
            80, 50,
            120, 50, 60,
        };

        private string[] _tcDataItemNames =
        {
            "Date", "Type", "CH"
        };

        private int[] _tcDataItemNamesWidth =
        {
            120, 80, 50
        };

        public LogView(MainForm main)
        {
            InitializeComponent();

            Initialize(); // Ver. 6.4.1

            this.main = main;
            this.recipePage = main.UiRecipePage;
            this.properties = main.Cfg;
            this.recipe = main.Recipe;

            MappingControlWithMembers();

            this.Dock = DockStyle.Fill;

            cbbXAxisType.SelectedItem = "Distance(mm)";
            this.AxisX = ctProfileGraph.ChartAreas[0].AxisX;
            this.AxisX2 = ctProfileGraph.ChartAreas[0].AxisX2;

            ctProfileGraph.ChartAreas[0].AxisY.Maximum = 400;
            txtYAxis.SetValue(400);
            SetAxisXInit();
            ViewUnitChanged();

            txtViewCount.SetValue(properties.SetSPCBoardViewCount);
            uiCmbSpcChannel.SelectedIndex = properties.SetSPCTCChannelIndex;

            InitializeSpcAutoAdd();

            //SetCalibrationDataAndEnabled(true);

            ctProfileGraph.AxisScrollBarClicked += new EventHandler<ScrollBarEventArgs>(ScrollbarButtonAction);
        }

        private void InitializeSpcAutoAdd()
        {
            _spcAutoAddTimer = new Timer();
            _spcAutoAddTimer.Tick += SpcAutoAddTimer_Tick;
            ApplySpcAutoAddInterval();
            UpdateSpcAutoAddToggleButtonText();
        }

        private int GetSpcAutoAddSeconds()
        {
            if (uiNumSpcAutoAddSeconds == null)
            {
                return 60;
            }

            int seconds = Convert.ToInt32(uiNumSpcAutoAddSeconds.Value);
            return seconds < 1 ? 1 : seconds;
        }

        private void ApplySpcAutoAddInterval()
        {
            if (_spcAutoAddTimer == null)
            {
                return;
            }

            _spcAutoAddTimer.Interval = GetSpcAutoAddSeconds() * 1000;
        }

        private void UpdateSpcAutoAddToggleButtonText()
        {
            if (btnSpcAutoAddToggle == null)
            {
                return;
            }

            btnSpcAutoAddToggle.Text = _spcAutoAddTimer != null && _spcAutoAddTimer.Enabled ? "중지" : "활성화";
        }

        private void StartSpcAutoAdd()
        {
            ApplySpcAutoAddInterval();

            if (!_isSpcAutoAddRunning)
            {
                try
                {
                    _isSpcAutoAddRunning = true;
                    ExecuteSpcAdd(true);
                }
                finally
                {
                    _isSpcAutoAddRunning = false;
                }
            }

            _spcAutoAddTimer.Start();
            UpdateSpcAutoAddToggleButtonText();
        }

        private void StopSpcAutoAdd()
        {
            if (_spcAutoAddTimer == null)
            {
                return;
            }

            _spcAutoAddTimer.Stop();
            UpdateSpcAutoAddToggleButtonText();
        }

        private void ExecuteSpcAdd(bool isAuto)
        {
            if (isAuto)
            {
                Debugs.Get.RTPM.Info("로그 뷰의 SPC 자동 추가가 실행되었습니다.");
            }
            else
            {
                Debugs.Get.RTPM.Info("사용자가 로그 뷰의 SPC 탭에서 ADD 버튼을 클릭했습니다.");
            }

            main.UiProfileDataView.SaveSPC();
        }

        private void SpcAutoAddTimer_Tick(object sender, EventArgs e)
        {
            if (_isSpcAutoAddRunning)
            {
                return;
            }

            try
            {
                _isSpcAutoAddRunning = true;
                ExecuteSpcAdd(true);
            }
            finally
            {
                _isSpcAutoAddRunning = false;
            }
        }

        private void ucChartLineColorControls_Click(object sender, EventArgs e)
        {
            var control = sender as ChartLineColorControl;
            if (control == null)
                return;

            for (int i = 0; i < MAX_PROFILER_CHANNEL_NUMBER; i++)
            {
                if (ucChartLineColorControls[i].Equals(control))
                {
                    CHSeries[i].Color = ucChartLineColorControls[i].SetLineColor;
                    return;
                }
            }
        }

        private void btnOpenResultData_Click(object sender, EventArgs e)
        {
            var open = new OpenFileDialog();
            var dir = main.GetDirectoryNameOfResultData();
            if (!Directory.Exists(dir))
                return;

            open.InitialDirectory = dir;
            open.Filter = MainForm.DATA_FILTER;
            open.CheckFileExists = false;

            if (open.ShowDialog() == DialogResult.OK)
            {
                string filename = open.FileName;
                LoadProfileResultsLog(filename);
            }
        }

        private void btnOpenProfileData_Click(object sender, EventArgs e)
        {
            var open = new OpenFileDialog();
            var dir = MainForm.GetSetupDirectory();

            if (Directory.Exists(dir))
            {
                open.InitialDirectory = dir;
                open.Filter = MainForm.RECIPE_FILTER;
                open.CheckFileExists = false;

                if (open.ShowDialog() == DialogResult.OK)
                {
                    var filename = open.FileName;
                    if (File.Exists(filename))
                    {
                        var rc1 = RcpSetting.Load(filename, false);
                        if (rc1 != null)
                        {
                            this.recipe = rc1;
                            isOpenCalFile = true;
                            SetCalibrationDataAndEnabled(true);
                        }
                    }
                }
            }
        }

        private void btnOpenTcData_Click(object sender, EventArgs e)
        {
            var open = new OpenFileDialog();
            var dir = MainForm.GetTCDataDirectory();

            if (!Directory.Exists(dir))
                return;

            open.InitialDirectory = dir;
            open.Filter = MainForm.DATA_FILTER;
            open.CheckFileExists = false;

            if (open.ShowDialog() != DialogResult.OK)
                return;

            var filename = open.FileName;
            LoadSensorDataLog(filename);
        }

        private void uiLbx_LogList_SelectedIndexChanged(object sender, EventArgs e)
        {
            string key = lsbLogList.SelectedItem.ToString();
            if (lines.ContainsKey(key))
            {
                ArrayList ar = lines[key] as ArrayList;
                setValueToListView(ar);
            }
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ViewUnitChanged();// setChartAxisX();
        }

        private void updownCVS_ValueChanged(object sender, EventArgs e)
        {
            if (firstSet && isOpenCalFile)
            {
                ViewUnitChanged();
                SetCalibrationDataAndEnabled(false);
            }
        }

        private void ScrollbarButtonAction(object sender, ScrollBarEventArgs e)
        {
            if (e.ButtonType == ScrollBarButtonType.ZoomReset)
            {
                e.IsHandled = true;
                chartZoomReset();
            }
        }

        private void btnAutoFit_Click(object sender, EventArgs e)
        {
            chartZoomReset();
        }

        private void checkPWI_CheckedChanged(object sender, EventArgs e)
        {
            chartView(true, false);
        }

        private void checkVal_CheckedChanged(object sender, EventArgs e)
        {
            chartView(true, false);
        }

        private void checkCPAndCPK_CheckedChanged(object sender, EventArgs e)
        {
            chartView(false, true);
        }

        private void checkCpk_CheckedChanged(object sender, EventArgs e)
        {
            chartView(false, true);
        }

        private void txtViewCount_Validated(object sender, EventArgs e)
        {
            textViewCountChanged();
        }

        private void txtViewCount_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textViewCountChanged();
            }
        }

        private void checkValueViewPWI_CheckedChanged(object sender, EventArgs e)
        {
            if (chkPWI.Checked)
            {
                AllAXISxLabelView(-1);
            }
        }

        private void checkValueViewVAL_CheckedChanged(object sender, EventArgs e)
        {
            if (checkVal.Checked)
            {
                AllAXISxLabelView(-1);
            }
        }

        private void checkValueViewCP_CheckedChanged(object sender, EventArgs e)
        {
            if (checkCP.Checked)
            {
                AllAXISxLabelView(-1);
            }
        }

        private void checkValueViewCPK_CheckedChanged(object sender, EventArgs e)
        {
            if (checkCpk.Checked)
            {
                AllAXISxLabelView(-1);
            }
        }

        private void cbbSPCChannel_SelectedIndexChanged(object sender, EventArgs e)
        {
            properties.SetSPCTCChannelIndex = uiCmbSpcChannel.SelectedIndex;
        }

        private void uiNumSpcAutoAddSeconds_ValueChanged(object sender, EventArgs e)
        {
            ApplySpcAutoAddInterval();
        }

        private void btnSpcAutoAddToggle_Click(object sender, EventArgs e)
        {
            if (_spcAutoAddTimer == null)
            {
                return;
            }

            if (_spcAutoAddTimer.Enabled)
            {
                StopSpcAutoAdd();
            }
            else
            {
                StartSpcAutoAdd();
            }
        }

        private void uiBtnDeleteSpcDataOfCurrentRecipe_Click(object sender, EventArgs e)
        {
            SQLManager manager = main.GetSQLManager();
            if (manager != null)
            {
                if (manager.removeDataBase())
                {
                    for (int i = 0; i < Pv.SECTION_COUNT; i++)
                    {
                        if (uiCrtSpcGraphs[i] != null)
                        {
                            uiCrtSpcGraphs[i].Series[0].Points.Clear();
                            uiCrtSpcGraphs[i].Series[1].Points.Clear();
                            uiCrtSpcGraphs[i].Series[2].Points.Clear();
                            uiCrtSpcGraphs[i].Series[3].Points.Clear();
                            uiCrtSpcGraphs[i].Series[4].Points.Clear();
                            uiCrtSpcGraphs[i].Series[5].Points.Clear();
                        }
                    }
                    main.UiProfileDataView.ChangeRecipe();
                }
            }
        }

        private void uiBtnSpcAdd_Click(object sender, EventArgs e)
        {
            ExecuteSpcAdd(false);
        }

        private void uiTabControl2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isAccessInstalled) // ver 6.4.1 Access
            {
                DisplayUiSpcTextData();
            }
        }

        private void uiNumSpcUcl_ValueChanged(object sender, EventArgs e)
        {
            if (tabControl2 != null)
            {
                int index = tabControl2.SelectedIndex;
                if (index >= 0)
                {
                    index = arrays[index];
                    if (index >= 0)
                    {
                        main.UiProfileDataView.SetRecipeMinMaxFromSPC(index, 0, Convert.ToDouble(uiNumSpcUcl.Value));
                    }
                }
            }
        }

        private void uiNumSpcLcl_ValueChanged(object sender, EventArgs e)
        {
            if (tabControl2 != null)
            {
                int index = tabControl2.SelectedIndex;
                if (index >= 0)
                {
                    index = arrays[index];
                    if (index >= 0)
                    {
                        main.UiProfileDataView.SetRecipeMinMaxFromSPC(index, 1, Convert.ToDouble(uiNumSpcLcl.Value));
                    }
                }
            }
        }

        public void NotifyToViewSPC()
        {
            main.UiProfileDataView.ChangeRecipe();
            chartView(true, true);
        }

        public void changeRecipe()
        {
            int removedcount = tabControl2.Controls.Count;
            for (int i = removedcount - 1; i >= 0; i--)
            {
                tabControl2.Controls.RemoveAt(i);
            }
            int ii = 0;
            for (int i = 0; i < Pv.SECTION_COUNT; i++)
            {
                if (recipePage.IsRecipeItemEnabled(i))
                {
                    string name = recipePage.GetRecipeSectionTitles()[i, 1];
                    if (name == null)
                    {
                        name = recipePage.GetRecipeSectionTitles()[i, 0];
                    }
                    if (uiCrtSpcGraphs[i] == null)
                    {
                        uiCrtSpcGraphs[i] = initChart(name, GetXAixsTitle(i));
                    }
                    addTabPage(name, uiCrtSpcGraphs[i]);
                    arrays[ii++] = i;
                }
            }
            tabControl2.ItemSize = new Size(150, 18);
            SetLanguage();
        }

        public void ViewUnitChanged()
        {
            AxisX.CustomLabels.Clear();

            bool isShowTimeLabel = cbbXAxisType.SelectedItem.Equals("Time(s)");
            double cvwidth = main.UiSettingPage.ConveyorLength - main.UiSettingPage.SensorPosition;//properties.SetCVLength - properties.SetDistanceSensor
            double totallength = XMaximum;// main.getSetting().getCVLength - main.getSetting().getSensorAndTCDistance;//properties.SetCVLength - properties.SetDistanceSensor;
            double xLabelMaxValue = isShowTimeLabel ? getTimeByDistance(totallength) : totallength;

            double inv = isShowTimeLabel ? 10 : 100;
            for (int i = 10; i < 30; i++)
            {
                int v = (int)(((int)xLabelMaxValue / i) / 10f) * 10;
                if ((isShowTimeLabel && v % 10 == 0) ||
                    (!isShowTimeLabel && v % 50 == 0))
                {
                    inv = v;
                    break;
                }
            }

            double value = 0f;
            for (int i = 0; i <= xLabelMaxValue - inv; i += (int)inv)
            {
                CustomLabel cl = GetAxisXCustomLabel(value, GridTickTypes.TickMark, inv, isShowTimeLabel);
                AxisX.CustomLabels.Add(cl);
                value += inv;
            }
            AxisX.CustomLabels.Add(GetAxisXCustomLabel(totallength, GridTickTypes.TickMark, inv, isShowTimeLabel));

            txtXAxis.SetMin = isShowTimeLabel ? 100 : 1000;
            cvwidth += 10;
            txtXAxis.SetMax = 10000;


            txtXAxis.SetValue(isShowTimeLabel ? getTimeByDistance(XMaximum) : XMaximum);
        }

        public void SetCalibrationDataAndEnabled(bool IsChangedSetting)
        {
            ChangeCVSpeed(recipe.SetCVSpeed);
            SetAxisXInit();
            ViewUnitChanged();

            if (IsChangedSetting)
            {
                SensorDistances.Clear();
                SensorTemps.Clear();
            }

            CalibrationDistance.Clear();
            CalibrationStartEndIndexsBySensorIndex.Clear();

            for (int i = 0; i < MAX_PROFILER_CHANNEL_NUMBER; i++)
            {
                CHSeries[i].Points.Clear();
                var dps = recipe.GetProfileChData(i);

                bool use = dps != null && dps.Count > 0;

                if (use)
                {
                    if (CalibrationDistance.Count == 0)
                    {
                        int index = 0;
                        int start = 0;
                        int oldstart = 0;
                        double distance = main.UiSettingPage.SensorInterval;
                        double time = 0;
                        for (int j = 0; j < dps.Count; j++)
                        {
                            double dist = getDistanceByTime(time);
                            CalibrationDistance.Add(dist);
                            if (dist > (index + 1) * distance)
                            {
                                CalibrationStartEndIndexsBySensorIndex.Add(new int[] { oldstart, j - 1 });
                                //Console.WriteLine(index + " : " + start + " :" + (j - 1));
                                index++;
                                oldstart = start;
                                start = j;
                            }
                            time += recipe.SetSamplingTime;
                        }
                        if (start < dps.Count)
                        {
                            CalibrationStartEndIndexsBySensorIndex.Add(new int[] { oldstart, dps.Count - 1 });
                        }
                    }
                    CHSeries[i].Points.DataBindXY(CalibrationDistance, dps);
                }
            }

            if (IsChangedSetting)
            {

                var v = recipe.GetRefRtpmSensorTemps();
                if (v != null && v.Count == main.UiSettingPage.SensorNumber)
                {

                    double distance = main.UiSettingPage.SensorInterval;
                    for (int i = 0; i < v.Count; i++)
                    {
                        SensorDistances.Add(i * distance);
                        SensorTemps.Add(v[i]);
                    }
                }
            }
        }

        public void ChangeCVSUnit(int unit)
        {
            int oldUnit = CFG.GetCvsUnit(lblCvsUnit.Text);
            double v = MainForm.ConvertToCmPerMin(oldUnit, Convert.ToDouble(nudCvs.Value));
            lblCvsUnit.Text = CFG.GetCvsUnitString(unit);
            nudCvs.Value = Convert.ToDecimal(MainForm.NotifyCVSValue(unit, v));
        }

        public void DisplaySpcData(int index, double uclp, double lclp, double uclv, double lclv, double val, double pwi, double cp, double cpk, int count)
        {
            if (uiCrtSpcGraphs[index] == null)
            {
                string name = recipePage.GetRecipeSectionTitles()[index, 1];
                if (name == null)
                {
                    name = recipePage.GetRecipeSectionTitles()[index, 0];
                }

                uiCrtSpcGraphs[index] = initChart(name, GetXAixsTitle(index));
            }

            Chart uiCrtSpcGraph = uiCrtSpcGraphs[index];

            if (uiCrtSpcGraph.Series[0].Points.Count > getViewCount())
            {
                int c = uiCrtSpcGraph.Series[0].Points.Count;

                for (int i = c - getViewCount() - 1; i >= 0; i--)
                {
                    uiCrtSpcGraph.Series[0].Points.RemoveAt(i);
                    uiCrtSpcGraph.Series[1].Points.RemoveAt(i);
                    uiCrtSpcGraph.Series[2].Points.RemoveAt(i);
                    uiCrtSpcGraph.Series[3].Points.RemoveAt(i);
                    uiCrtSpcGraph.Series[4].Points.RemoveAt(i);
                    uiCrtSpcGraph.Series[5].Points.RemoveAt(i);
                }

                DataPoint p = uiCrtSpcGraph.Series[0].Points[0];
                uiCrtSpcGraph.ChartAreas[0].AxisX.Minimum = p.XValue;
            }

            uiCrtSpcGraph.Series[0].Points.AddXY(count, pwi);
            uiCrtSpcGraph.Series[1].Points.AddXY(count, val);
            uiCrtSpcGraph.Series[2].Points.AddXY(count, uclp, lclp);
            uiCrtSpcGraph.Series[3].Points.AddXY(count, uclv, lclv);
            uiCrtSpcGraph.Series[4].Points.AddXY(count, cp);
            uiCrtSpcGraph.Series[5].Points.AddXY(count, cpk);

            SetChartAreaAxisYInterval(uiCrtSpcGraph, index);
            SetChartAreaAxisY2Interval(uiCrtSpcGraph);

            AXISxLabelView(index, count);

            DisplayUiSpcTextData();
        }

        private bool TryGetSeriesExtremaValue(Series series, bool isMin, int yValueIndex, out double value)
        {
            value = 0d;

            if (series == null || series.Points == null || series.Points.Count == 0)
                return false;

            DataPoint point = isMin ? series.Points.FindMinByValue() : series.Points.FindMaxByValue();
            if (point == null || point.YValues == null || point.YValues.Length <= yValueIndex)
                return false;

            value = point.YValues[yValueIndex];
            if (double.IsNaN(value) || double.IsInfinity(value))
                return false;

            return true;
        }

        public void SetChartAreaAxisYInterval(Chart chart, int index)
        {
            try
            {
                if (chart == null || !(chkPWI.Checked || checkVal.Checked))
                    return;

                double min = double.MaxValue;
                double max = -double.MaxValue;
                double value = 0d;
                bool hasMin = false;
                bool hasMax = false;

                if (chkPWI.Checked)
                {
                    if (TryGetSeriesExtremaValue(chart.Series[0], true, 0, out value) && min > value)
                    {
                        min = value;
                        hasMin = true;
                    }
                    if (TryGetSeriesExtremaValue(chart.Series[2], true, 1, out value) && min > value)
                    {
                        min = value;
                        hasMin = true;
                    }
                    if (TryGetSeriesExtremaValue(chart.Series[0], false, 0, out value) && max < value)
                    {
                        max = value;
                        hasMax = true;
                    }
                    if (TryGetSeriesExtremaValue(chart.Series[2], false, 0, out value) && max < value)
                    {
                        max = value;
                        hasMax = true;
                    }
                }

                if (checkVal.Checked)
                {
                    if (TryGetSeriesExtremaValue(chart.Series[1], true, 0, out value) && min > value)
                    {
                        min = value;
                        hasMin = true;
                    }
                    if (TryGetSeriesExtremaValue(chart.Series[3], true, 1, out value) && min > value)
                    {
                        min = value;
                        hasMin = true;
                    }
                    if (TryGetSeriesExtremaValue(chart.Series[1], false, 0, out value) && max < value)
                    {
                        max = value;
                        hasMax = true;
                    }
                    if (TryGetSeriesExtremaValue(chart.Series[3], false, 0, out value) && max < value)
                    {
                        max = value;
                        hasMax = true;
                    }
                }

                if (!hasMin || !hasMax)
                    return;

                int offset = !chkPWI.Checked &&
                               (index == Pv.SECT1 ||
                                index == Pv.SECT3 ||
                                index == Pv.SECT6) ? 1 : 50;
                if (index == Pv.SECT5 && !chkPWI.Checked)
                {
                    offset = 15;
                }

                chart.ChartAreas[0].AxisY.Minimum = min - offset;
                chart.ChartAreas[0].AxisY.Maximum = max + offset;
            }
            catch { }
        }

        public void SetChartAreaAxisY2Interval(Chart chart)
        {
            try
            {
                if (chart == null || !(checkCP.Checked || checkCpk.Checked))
                    return;

                double min = double.MaxValue;
                double max = -double.MaxValue;
                double value = 0d;
                bool hasMin = false;
                bool hasMax = false;

                if (checkCP.Checked)
                {
                    if (TryGetSeriesExtremaValue(chart.Series[4], true, 0, out value) && min > value)
                    {
                        min = value;
                        hasMin = true;
                    }
                    if (TryGetSeriesExtremaValue(chart.Series[4], false, 0, out value) && max < value)
                    {
                        max = value;
                        hasMax = true;
                    }
                }
                if (checkCpk.Checked)
                {
                    if (TryGetSeriesExtremaValue(chart.Series[5], true, 0, out value) && min > value)
                    {
                        min = value;
                        hasMin = true;
                    }
                    if (TryGetSeriesExtremaValue(chart.Series[5], false, 0, out value) && max < value)
                    {
                        max = value;
                        hasMax = true;
                    }
                }

                if (!hasMin || !hasMax)
                    return;

                chart.ChartAreas[0].AxisY2.Minimum = min - 1;
                chart.ChartAreas[0].AxisY2.Maximum = max + 1;
            }
            catch { }
        }

        public void chageRecipFiles(int pcbcount)
        {
            SQLManager manager = main.GetSQLManager();
            if (manager != null)
            {
                manager.SetSeries(getViewCount(), pcbcount, uiCrtSpcGraphs);
                //double dp_pwi = 0d;
                //double dp_cp = 0d;
                //int recipeIndex = -1;
                for (int i = 0; i < Pv.SECTION_COUNT; i++)
                {
                    if (recipePage.IsRecipeItemEnabled(i))
                    {
                        SetChartAreaAxisYInterval(uiCrtSpcGraphs[i], i);
                        SetChartAreaAxisY2Interval(uiCrtSpcGraphs[i]);

                        if (displayPWICpKValue(uiCrtSpcGraphs[i]))
                        {
                            /*
                            int lastIndex = chartSPCs[i].Series[0].Points.Count - 1;
                            int lastIndex1 = chartSPCs[i].Series[5].Points.Count - 1;
                            double pwi = chartSPCs[i].Series[0].Points[lastIndex].YValues[0];
                            double cp = chartSPCs[i].Series[5].Points[lastIndex1].YValues[0];
                            if (Math.Abs(dp_pwi) < Math.Abs(pwi)) {
                              recipeIndex = i;
                              dp_pwi = pwi;
                              dp_cp = cp;
                            }*/
                        }

                        /*
                        if (i == Recipe.Recipe.MAX_TEMP) {
                          main.getProfiles().SetSPCDisplay(MaxTempPWIAndCKP);
                        }*/
                    }
                }
                /*
                if (dp_pwi != 0 && recipeIndex>=0) {
                  main.getProfiles().SetSPCDisplay(recipeIndex, "TC" + (getComboSPCChannel()+1), dp_pwi, dp_cp);
                }*/
            }
        }

        public void SetLanguage()
        {
            string[,] titles = recipePage.GetRecipeSectionTitles();

            for (int i = 0; i < titles.GetLength(0); i++)
            {
                string t = titles[i, 1];
                if (t == null)
                {
                    t = titles[i, 0];
                }
                int[] index = main.UiProfileDataView.GetSectionColumnIndexRange(i);
                lsvLogDisplay.Columns[index[0]].Text = t;

                if (uiCrtSpcGraphs != null && uiCrtSpcGraphs[i] != null)
                {
                    uiCrtSpcGraphs[i].Titles[0].Text = t;
                }
            }

            label.Text = Langs.PROFILE_BOARD_VIEW_NUM;
            tabPage3.Text = Langs.MAIN_TAB_PAGE_VIEW_PROFILE;
            btnSpcAdd.Text = Langs.SPC_ADD;
            btnSpcDelete.Text = Langs.SPC_DELETE;
            lblSpcAutoAddSeconds.Text = "자동추가(s)";
            UpdateSpcAutoAddToggleButtonText();
            lblCvsName.Text = Langs.RUN_PROFILE_CV_SPEED;

            btnOpenResultData.Text = Langs.VIEW_PROFILE_OPEN_DATA_FILE;
            btnOpenProfileFile.Text = Langs.VIEW_PROFILE_OPEN_PROFILE_FILE;
            btnOpenTcDataFile.Text = Langs.VIEW_PROFILE_OPEN_TC_DATA_FILE;
        }

        public void DisplayUiSpcTextData()
        {
            int index_Section = tabControl2.SelectedIndex;

            if (index_Section >= 0)
            {
                index_Section = arrays[index_Section];

                if (index_Section >= 0)
                {
                    string recipeSectionTitle = recipePage.GetRecipeSectionTitles()[index_Section, 1];

                    if (recipeSectionTitle == null)
                    {
                        recipeSectionTitle = recipePage.GetRecipeSectionTitles()[index_Section, 0];
                    }
                    uiLblSpcName.Text = recipeSectionTitle;
                    uiNumSpcUcl.Value = Convert.ToDecimal(main.UiProfileDataView.GetRecipeMinMaxFromSPC(index_Section, 0));
                    uiNumSpcLcl.Value = Convert.ToDecimal(main.UiProfileDataView.GetRecipeMinMaxFromSPC(index_Section, 1));

                    if (main.UiProfileDataView.SpcNominal[index_Section] == 0)
                    {
                        label13.Text = "";
                    }
                    else
                    {
                        label13.Text =
                            "Nominal : " + main.UiProfileDataView.SpcNominal[index_Section] +
                            "    UCL : " + main.UiProfileDataView.SpcUCL[index_Section] +
                            "    LCL : " + main.UiProfileDataView.SpcLCL[index_Section] +
                            "    AVG : " + main.UiProfileDataView.SpcAVG[index_Section] +
                            "    STDDEV : " + main.UiProfileDataView.SpcStdDev[index_Section] +
                            "    COUNT : " + main.UiProfileDataView.PcbCount;
                    }
                }
            }
        }

        public Chart[] GetUiCrtSpcGraphs()
        {
            return uiCrtSpcGraphs;
        }

        public double getCVSValue()
        {
            int oldUnit = CFG.GetCvsUnit(lblCvsUnit.Text);
            return MainForm.ConvertToCmPerMin(oldUnit, Convert.ToDouble(nudCvs.Value));
        }

        public int GetSelectedIndex_uiCmbSpcChannel()
        {
            if (uiCmbSpcChannel.SelectedIndex < 0)
            {
                uiCmbSpcChannel.SelectedIndex = 0;
            }
            return uiCmbSpcChannel.SelectedIndex;
        }

        public int getViewCount()
        {
            int ret = txtViewCount.GetIntValue();
            if (txtViewCount.HasError)
            {
                ret = (int)txtViewCount.SetMax;
            }
            properties.SetSPCBoardViewCount = ret;
            return ret;
        }

        private void addTabPage(String name, Chart chart)
        {
            Panel sp = new Panel();
            sp.Dock = System.Windows.Forms.DockStyle.Fill;
            sp.Location = new System.Drawing.Point(3, 3);
            sp.Size = new System.Drawing.Size(970, 393);

            TabPage tp = new TabPage();
            tp.Controls.Add(sp);
            tp.Location = new System.Drawing.Point(4, 22);
            tp.Text = name;
            tp.Padding = new System.Windows.Forms.Padding(3);
            tp.Size = new System.Drawing.Size(976, 399);
            tp.TabIndex = 0;
            tp.UseVisualStyleBackColor = true;

            tabControl2.Controls.Add(tp);
            sp.Controls.Add(chart);
        }

        private void MappingControlWithMembers()
        {
            int unit = main.UiSettingPage.GetConveyorUnit();
            lblCvsUnit.Text = CFG.GetCvsUnitString(unit);
            nudCvs.Value = Convert.ToDecimal(MainForm.NotifyCVSValue(unit, cvspeed));
            firstSet = true;

            ucChartLineColorControls[00] = chartLineColorControl1;
            ucChartLineColorControls[01] = chartLineColorControl2;
            ucChartLineColorControls[02] = chartLineColorControl3;
            ucChartLineColorControls[03] = chartLineColorControl4;
            ucChartLineColorControls[04] = chartLineColorControl5;
            ucChartLineColorControls[05] = chartLineColorControl6;
            ucChartLineColorControls[06] = chartLineColorControl7;
            ucChartLineColorControls[07] = chartLineColorControl8;
            ucChartLineColorControls[08] = chartLineColorControl9;
            ucChartLineColorControls[09] = chartLineColorControl10;
            ucChartLineColorControls[10] = chartLineColorControl11;
            ucChartLineColorControls[11] = chartLineColorControl12;


            for (int i = 0; i < MAX_PROFILER_CHANNEL_NUMBER; i++)
            {
                if (CHSeries[i] == null)
                {
                    CHSeries[i] = GetSerise();
                    ctProfileGraph.Series.Add(CHSeries[i]);
                }
                ucChartLineColorControls[i].Paint += ucChartLineColorControls_Click;
            }
        }

        private void LoadProfileResultsLog(string filename)
        {
            lsvLogDisplay.Items.Clear();
            lsbLogList.Items.Clear();
            lines.Clear();
            var line = string.Empty;


            if (filename.Length < 1 || !File.Exists(filename))
                return;

            try
            {
                using (var st = File.OpenRead(filename))
                {
                    using (var rd = new StreamReader(st, Encoding.Default))
                    {
                        var header = string.Empty;
                        ArrayList arry = null;
                        var firstLineLoaded = true;

                        while ((line = rd.ReadLine()) != null)
                        {
                            var token = line.Split('\t');

                            if (token != null && token.Length > 3)
                            {
                                if (firstLineLoaded)
                                {
                                    firstLineLoaded = false;
                                    for (int i = 0; i < _recipeItemNames.Length; i++)
                                    {
                                        lsvLogDisplay.Columns[i].Text = _recipeItemNames[i];
                                        lsvLogDisplay.Columns[i].Width = _recipeItemNamesWidth[i];
                                    }
                                    for (int i = _recipeItemNames.Length; i < lsvLogDisplay.Columns.Count; i++)
                                    {
                                        lsvLogDisplay.Columns[i].Text = string.Empty;
                                        lsvLogDisplay.Columns[i].Width = 0;
                                    }
                                }

                                var values = new string[token.Length - 2];
                                Array.Copy(token, 1, values, 0, token.Length - 2);

                                if (!header.Equals(token[0]))
                                {
                                    header = token[0];

                                    arry = new ArrayList();
                                    arry.Add(values);

                                    lsbLogList.Items.Add(header);
                                    lines.Add(header, arry);
                                }
                                else
                                {
                                    if (arry != null)
                                    {
                                        arry.Add(values);
                                    }
                                }
                            }
                        }

                    }
                }
                if (lsbLogList.Items.Count > 0) lsbLogList.SelectedIndex = 0;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private void LoadSensorDataLog(string filename)
        {
            lsvLogDisplay.Items.Clear();
            lsbLogList.Items.Clear();
            lines.Clear();
            string line = string.Empty;

            if (filename.Length < 1)
                return;
            if (!File.Exists(filename))
                return;

            try
            {
                using (var st = File.OpenRead(filename))
                {
                    using (var rd = new StreamReader(st, Encoding.Default))
                    {
                        var header = string.Empty;

                        for (int i = 0; i < MAX_PROFILER_CHANNEL_NUMBER; i++)
                        {
                            CHSeries[i].Points.Clear();
                        }

                        var samplingInterval = 0.5f;
                        var time = 0d;
                        var tcData = false;
                        var firstLineLoaded = true;

                        while ((line = rd.ReadLine()) != null)
                        {
                            var token = line.Split('\t');
                            if (line.StartsWith("SAMPLINGTIME"))
                            {
                                tcData = true;
                                if (token != null && token.Length > 1)
                                {
                                    try
                                    {
                                        samplingInterval = (float)Convert.ToDouble(token[1]);
                                        bool findCvspeed = false;
                                        for (int i = 2; i < token.Length; i++)
                                        {
                                            if (!findCvspeed && token[i].Equals("CVSPEED"))
                                            {
                                                findCvspeed = true;
                                            }
                                            else
                                            {
                                                ChangeCVSpeed(Convert.ToDouble(token[i]));
                                                break;
                                            }
                                        }

                                    }
                                    catch
                                    {
                                    }
                                }
                            }
                            if (token != null && token.Length > 0)
                            {
                                if (firstLineLoaded)
                                {
                                    firstLineLoaded = false;
                                    lsvLogDisplay.Columns[0].Text = _tcDataItemNames[0];
                                    lsvLogDisplay.Columns[0].Width = _tcDataItemNamesWidth[0];
                                    lsvLogDisplay.Columns[1].Text = _tcDataItemNames[1];
                                    lsvLogDisplay.Columns[1].Width = _tcDataItemNamesWidth[1];
                                    for (int i = 2, j = 1; i < lsvLogDisplay.Columns.Count; i++, j++)
                                    {
                                        lsvLogDisplay.Columns[i].Text = _tcDataItemNames[2] + j;
                                        lsvLogDisplay.Columns[i].Width = _tcDataItemNamesWidth[2];
                                    }
                                }
                                if (!tcData)
                                {
                                    lsvLogDisplay.Items.Add(new ListViewItem(token));
                                }
                                else
                                {
                                    double dist = getDistanceByTime(time);
                                    for (int i = 0; i < token.Length; i++)
                                    {
                                        double v = 0f;
                                        try
                                        {
                                            v = (float)Convert.ToDouble(token[i]);
                                        }
                                        catch
                                        {
                                        }
                                        if (CHSeries.Length > i)
                                        {
                                            CHSeries[i].Points.AddXY(dist, v);
                                        }
                                    }
                                    time += samplingInterval;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        private void setValueToListView(ArrayList lines)
        {
            lsvLogDisplay.Items.Clear();
            for (int i = 0; i < lines.Count; i++)
            {
                string[] values = lines[i] as string[];
                lsvLogDisplay.Items.Add(new ListViewItem(values));
            }
        }

        private void SetAxisXInit()
        {
            double totallength = main.UiSettingPage.ConveyorLength - main.UiSettingPage.SensorPosition;//properties.SetCVLength - properties.SetDistanceSensor + 2;

            if (txtXAxis.GetFloat() == 0f)
            {
                txtXAxis.SetValue(totallength);
                XMaximum = totallength;
            }

            AxisX.Maximum = totallength;//properties.SetTCChannelNo * properties.SetDistanceTCandTC + 1;      
            AxisX.MajorGrid.Interval = main.UiSettingPage.SensorInterval;//properties.SetDistanceTCandTC;
            AxisX2.Maximum = totallength;//properties.SetTCChannelNo * properties.SetDistanceTCandTC + 1;

            AxisX2.MajorGrid.Interval = main.UiSettingPage.SensorInterval;
            AxisX2.MinorGrid.Interval = main.UiSettingPage.SensorInterval;
        }

        private void ChangeCVSpeed(double speed)
        {
            int unit = CFG.GetCvsUnit(lblCvsUnit.Text);
            nudCvs.Value = Convert.ToDecimal(MainForm.NotifyCVSValue(unit, speed));
        }

        private void chartZoomReset()
        {
            AxisX.ScaleView.ZoomReset();
            AxisX2.ScaleView.ZoomReset();
            ctProfileGraph.ChartAreas[0].AxisY.ScaleView.ZoomReset();
        }

        private void textViewCountChanged()
        {
            for (int index = 0; index < Pv.SECTION_COUNT; index++)
            {
                Chart chart = uiCrtSpcGraphs[index];
                if (chart != null)
                {
                    if (chart.Series[0].Points.Count > getViewCount())
                    {
                        int c = chart.Series[0].Points.Count;
                        for (int i = c - getViewCount() - 1; i >= 0; i--)
                        {
                            chart.Series[0].Points.RemoveAt(i);
                            chart.Series[1].Points.RemoveAt(i);
                            chart.Series[2].Points.RemoveAt(i);
                            chart.Series[3].Points.RemoveAt(i);
                            chart.Series[4].Points.RemoveAt(i);
                            chart.Series[5].Points.RemoveAt(i);
                        }
                        DataPoint p = chart.Series[0].Points[0];
                        chart.ChartAreas[0].AxisX.Minimum = p.XValue;
                        SetChartAreaAxisYInterval(chart, index);
                        SetChartAreaAxisY2Interval(chart);


                        if (chart.Series[0].Points.Count > 0)
                        {
                            AXISxLabelView(index, (int)chart.Series[0].Points[chart.Series[0].Points.Count - 1].XValue);
                        }
                    }
                }
            }
        }

        private void AllAXISxLabelView(int max)
        {
            for (int i = 0; i < Pv.SECTION_COUNT; i++)
            {
                if (uiCrtSpcGraphs[i] != null)
                {
                    int lastIndex = uiCrtSpcGraphs[i].Series[0].Points.Count;
                    if (max == -1 && lastIndex > 0)
                    {
                        max = (int)uiCrtSpcGraphs[i].Series[0].Points[lastIndex - 1].XValue;
                    }
                    AXISxLabelView(i, max);
                }
            }
        }

        private void SetIsValueShownAsLabel(Chart chart, int i, bool view)
        {
            chart.Series[0].Points[i].IsValueShownAsLabel = checkValueViewPWI.Checked && view;
            chart.Series[1].Points[i].IsValueShownAsLabel = checkValueViewVAL.Checked && view;
            chart.Series[4].Points[i].IsValueShownAsLabel = checkValueViewCP.Checked && view;
            chart.Series[5].Points[i].IsValueShownAsLabel = checkValueViewCPK.Checked && view;
        }

        private void AXISxLabelView(int index, int max)
        {
            Chart chart = uiCrtSpcGraphs[index];
            try
            {

                if (chart == null)
                {
                    return;
                }
                chart.ChartAreas[0].AxisX.Minimum = (int)chart.Series[0].Points[0].XValue;
                chart.ChartAreas[0].AxisX.Maximum = max;
                chart.ChartAreas[0].AxisX.CustomLabels.Clear();
                double first = chart.Series[0].Points[0].XValue;
                int totalcount = chart.Series[0].Points.Count;

                if (totalcount <= 13)
                {
                    for (int i = 0; i < totalcount; i++)
                    {
                        int c = (int)chart.Series[0].Points[i].XValue;
                        SetIsValueShownAsLabel(chart, i, true);
                        chart.ChartAreas[0].AxisX.CustomLabels.Add(GetAxisXCustomLabel(c + "", c, GridTickTypes.All, 50));
                    }
                }
                else
                {
                    for (int i = 0; i < totalcount; i++)
                    {
                        SetIsValueShownAsLabel(chart, i, false);
                    }
                    chart.ChartAreas[0].AxisX.CustomLabels.Add(GetAxisXCustomLabel(first + "", first, GridTickTypes.All, 50));
                    chart.ChartAreas[0].AxisX.CustomLabels.Add(GetAxisXCustomLabel(max + "", max, GridTickTypes.All, 50));
                    totalcount = chart.Series[0].Points.Count;
                    ArrayList culs = new ArrayList();
                    int mod = 0;
                    int ii = 0;
                    for (int i = 1; i <= 7; i++)
                    {
                        ii = totalcount / 7 * i;
                        mod = totalcount % 7;
                        if (totalcount > ii)
                        {
                            int c = (int)chart.Series[0].Points[ii].XValue;
                            if (!culs.Contains(c))
                            {
                                SetIsValueShownAsLabel(chart, ii, true);
                                culs.Add(c);
                            }
                        }
                    }
                    if (mod >= 5)
                    {
                        ii = ii + mod / 2;
                        if (totalcount > ii)
                        {

                            if (max - ii > 10)
                            {
                                int c = (int)chart.Series[0].Points[ii].XValue;

                                if (!culs.Contains(c))
                                {
                                    SetIsValueShownAsLabel(chart, ii, true);
                                    culs.Add(c);
                                }
                            }
                        }
                    }

                    for (int i = 0; i < culs.Count; i++)
                    {
                        int v = (int)culs[i];
                        CustomLabel l = GetAxisXCustomLabel(v + "", v, GridTickTypes.All, 20);
                        chart.ChartAreas[0].AxisX.CustomLabels.Add(l);
                    }
                }
            }
            catch
            {
            }
            displayPWICpKValue(chart);
        }

        private void chartView(bool y, bool y2)
        {
            for (int i = 0; i < Pv.SECTION_COUNT; i++)
            {
                if (uiCrtSpcGraphs[i] != null)
                {
                    uiCrtSpcGraphs[i].Series[0].Enabled = chkPWI.Checked;
                    uiCrtSpcGraphs[i].Series[1].Enabled = checkVal.Checked;
                    uiCrtSpcGraphs[i].Series[2].Enabled = chkPWI.Checked;
                    uiCrtSpcGraphs[i].Series[3].Enabled = checkVal.Checked;
                    uiCrtSpcGraphs[i].Series[4].Enabled = checkCP.Checked;
                    uiCrtSpcGraphs[i].Series[5].Enabled = checkCpk.Checked;

                    uiCrtSpcGraphs[i].ChartAreas[0].AxisY.Enabled = chkPWI.Checked || checkVal.Checked ? AxisEnabled.True : AxisEnabled.False;
                    uiCrtSpcGraphs[i].ChartAreas[0].AxisY2.Enabled = checkCP.Checked || checkCpk.Checked ? AxisEnabled.True : AxisEnabled.False;

                    if (y)
                    {
                        SetChartAreaAxisYInterval(uiCrtSpcGraphs[i], i);
                    }
                    if (y2)
                    {
                        SetChartAreaAxisY2Interval(uiCrtSpcGraphs[i]);
                    }
                }
            }
        }

        private void Initialize()
        {
            if (tabControl1 == null || tabPage2 == null) return;

            _isAccessInstalled = IsAccessApplication();

            // SPC 탭 삭제
            if (!_isAccessInstalled)
                tabControl1.TabPages.Remove(tabPage2);
        }

        private Series GetSerise()
        {
            Series series = new Series();
            series.ChartType = SeriesChartType.Line;
            series.CustomProperties = "EmptyPointValue=Zero";
            series.EmptyPointStyle.IsValueShownAsLabel = false;
            series.IsVisibleInLegend = false;
            series.Color = Color.Transparent;

            return series;
        }

        private Chart initChart(String name, string xTitle)
        {
            Chart chart = new Chart();
            ChartArea chartArea1 = new ChartArea();
            Legend legend1 = new Legend();
            Series series1 = new Series();
            Series series2 = new Series();
            Series series3 = new Series();
            Series series4 = new Series();
            Series series5 = new Series();
            Series series6 = new Series();
            Title title1 = new Title();
            Title title2 = new Title();
            Title title3 = new Title();

            ((System.ComponentModel.ISupportInitialize)(chart)).BeginInit();

            chart.BackColor = System.Drawing.Color.Transparent;
            chart.BackImageAlignment = System.Windows.Forms.DataVisualization.Charting.ChartImageAlignmentStyle.Right;
            chart.BorderlineColor = System.Drawing.SystemColors.ControlDark;
            chart.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chart.BorderlineWidth = 2;
            chart.BorderSkin.BackColor = System.Drawing.SystemColors.ActiveCaption;
            chart.BorderSkin.BorderWidth = 23;
            chart.BorderSkin.SkinStyle = System.Windows.Forms.DataVisualization.Charting.BorderSkinStyle.Raised;
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.IsMarginVisible = false;
            //chartArea1.AxisX.LabelStyle.Angle = -45;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX.LabelStyle.ForeColor = System.Drawing.Color.BlueViolet;
            chartArea1.AxisX.MajorGrid.Enabled = false;
            chartArea1.AxisX.MajorGrid.Interval = 0D;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.DimGray;
            chartArea1.AxisX.MajorTickMark.Interval = 0D;
            chartArea1.AxisX.MajorTickMark.TickMarkStyle = System.Windows.Forms.DataVisualization.Charting.TickMarkStyle.AcrossAxis;
            chartArea1.AxisX.Title = "Board Count";
            chartArea1.AxisX.TitleFont = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            chartArea1.AxisX.TitleForeColor = System.Drawing.Color.DarkBlue;
            chartArea1.AxisX2.Enabled = System.Windows.Forms.DataVisualization.Charting.AxisEnabled.False;
            chartArea1.AxisX2.InterlacedColor = System.Drawing.Color.RoyalBlue;
            chartArea1.AxisX2.Interval = 1D;
            chartArea1.AxisX2.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX2.IsLabelAutoFit = false;
            chartArea1.AxisX2.IsMarginVisible = false;
            chartArea1.AxisX2.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX2.LabelStyle.ForeColor = System.Drawing.Color.BlueViolet;
            chartArea1.AxisX2.LabelStyle.Interval = 1D;
            chartArea1.AxisX2.LabelStyle.IntervalOffset = 0D;
            chartArea1.AxisX2.LabelStyle.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Auto;
            chartArea1.AxisX2.LabelStyle.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Auto;
            chartArea1.AxisX2.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.DashDotDot;
            chartArea1.AxisX2.MajorGrid.Enabled = false;
            chartArea1.AxisX2.MajorGrid.Interval = 1D;
            chartArea1.AxisX2.MajorGrid.IntervalOffset = 0D;
            chartArea1.AxisX2.MajorGrid.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Auto;
            chartArea1.AxisX2.MajorGrid.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Auto;
            chartArea1.AxisX2.MajorGrid.LineColor = System.Drawing.Color.MediumBlue;
            chartArea1.AxisX2.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.DashDot;
            chartArea1.AxisX2.MajorTickMark.Enabled = false;
            chartArea1.AxisX2.MajorTickMark.Interval = 1D;
            chartArea1.AxisX2.MajorTickMark.IntervalOffset = 0D;
            chartArea1.AxisX2.MajorTickMark.IntervalOffsetType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Auto;
            chartArea1.AxisX2.MajorTickMark.IntervalType = System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Auto;
            chartArea1.AxisX2.MajorTickMark.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            chartArea1.AxisX2.MajorTickMark.TickMarkStyle = System.Windows.Forms.DataVisualization.Charting.TickMarkStyle.AcrossAxis;
            chartArea1.AxisX2.MinorGrid.LineColor = System.Drawing.Color.Maroon;
            chartArea1.AxisX2.MinorTickMark.LineColor = System.Drawing.Color.Goldenrod;
            chartArea1.AxisX2.Title = "tttt";
            chartArea1.AxisY.IsLabelAutoFit = false;
            chartArea1.AxisY.LabelStyle.Angle = 45;
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.MajorGrid.Enabled = false;
            chartArea1.AxisY.MajorGrid.Interval = 0D;
            chartArea1.AxisY.MinorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisY.MinorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            chartArea1.AxisY.TitleForeColor = System.Drawing.Color.Maroon;
            chartArea1.AxisY2.IsLabelAutoFit = false;
            chartArea1.AxisY2.LabelStyle.Angle = 45;
            chartArea1.AxisY2.MajorGrid.Enabled = false;
            chartArea1.AxisY2.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.DashDot;
            chartArea1.BackColor = System.Drawing.Color.White;
            chartArea1.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.LeftRight;
            chartArea1.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
            chartArea1.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea1.CursorX.IsUserEnabled = true;
            chartArea1.CursorX.IsUserSelectionEnabled = true;
            chartArea1.CursorX.LineColor = System.Drawing.Color.Teal;
            chartArea1.CursorX.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            chartArea1.CursorY.IsUserEnabled = true;
            chartArea1.CursorY.IsUserSelectionEnabled = true;
            chartArea1.CursorY.LineColor = System.Drawing.Color.Teal;
            chartArea1.CursorY.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            chartArea1.InnerPlotPosition.Auto = false;
            chartArea1.InnerPlotPosition.Height = 75F;
            chartArea1.InnerPlotPosition.Width = 80F;
            chartArea1.InnerPlotPosition.X = 6F;
            chartArea1.InnerPlotPosition.Y = 5F;
            chartArea1.Name = "ChartArea1";
            chartArea1.Position.Auto = false;
            chartArea1.Position.Height = 95F;
            chartArea1.Position.Width = 90F;
            chartArea1.Position.X = 5F;
            chartArea1.Position.Y = 5F;
            chartArea1.ShadowColor = System.Drawing.Color.DimGray;
            chartArea1.ShadowOffset = 3;
            chart.ChartAreas.Add(chartArea1);
            chart.Dock = System.Windows.Forms.DockStyle.Fill;
            chart.IsSoftShadows = false;
            legend1.BackColor = System.Drawing.Color.LightGray;
            legend1.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.DiagonalLeft;
            //legend1.BackHatchStyle = System.Windows.Forms.DataVisualization.Charting.ChartHatchStyle.DiagonalBrick;
            legend1.BorderColor = System.Drawing.Color.MidnightBlue;
            legend1.BorderWidth = 2;
            legend1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            legend1.ForeColor = Color.DarkBlue;// System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            legend1.IsTextAutoFit = false;
            legend1.Name = "Legend1";
            legend1.Position.Auto = false;
            legend1.Position.Height = 50F;
            legend1.Position.Width = 10F;
            legend1.Position.X = 89F;
            legend1.Position.Y = 10F;
            legend1.TitleBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            chart.Legends.Add(legend1);
            chart.Location = new System.Drawing.Point(0, 0);
            chart.Margin = new System.Windows.Forms.Padding(0);
            chart.Name = "chart";
            chart.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Fire;

            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series1.Color = System.Drawing.Color.Lime;
            series1.IsValueShownAsLabel = false;
            series1.LabelAngle = 10;
            series1.Legend = "Legend1";
            series1.MarkerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            series1.MarkerColor = System.Drawing.Color.Red;
            series1.MarkerSize = 7;
            series1.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Square;
            series1.Name = "PWI";
            series1.YValuesPerPoint = 6;

            series2.BorderColor = System.Drawing.Color.Lime;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Enabled = false;
            series2.Legend = "Legend1";
            series2.MarkerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            series2.MarkerColor = System.Drawing.Color.Red;
            series2.MarkerSize = 7;
            series2.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Square;
            series2.Name = "VAL";

            series3.ChartArea = "ChartArea1";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Range;
            series3.Color = Color.FromArgb(20, System.Drawing.Color.Blue);
            series3.BackHatchStyle = ChartHatchStyle.LargeCheckerBoard;
            series3.LabelAngle = 20;
            series3.Legend = "Legend1";
            series3.Name = "PWI Range";

            series4.ChartArea = "ChartArea1";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Range;
            series4.BackHatchStyle = ChartHatchStyle.DiagonalBrick;
            series4.Color = Color.FromArgb(20, System.Drawing.Color.Red);
            series4.LabelAngle = 30;
            series4.Legend = "Legend1";
            series4.Name = "VAL Range";

            series5.BorderColor = System.Drawing.Color.DarkOrange;
            series5.ChartArea = "ChartArea1";
            series5.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series5.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            series5.LabelAngle = 40;
            series5.Legend = "Legend1";
            series5.MarkerBorderColor = System.Drawing.Color.Blue;
            series5.MarkerColor = System.Drawing.Color.CornflowerBlue;
            series5.MarkerSize = 6;
            series5.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Triangle;
            series5.Name = "Cp";
            series5.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
            series5.YValuesPerPoint = 3;
            series6.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            series6.BorderColor = System.Drawing.Color.Maroon;
            series6.ChartArea = "ChartArea1";
            series6.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series6.Color = System.Drawing.Color.Cyan;
            series6.IsValueShownAsLabel = false;
            series6.LabelAngle = 45;
            series6.Legend = "Legend1";
            series6.MarkerColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            series6.MarkerSize = 7;
            series6.MarkerStyle = System.Windows.Forms.DataVisualization.Charting.MarkerStyle.Circle;
            series6.Name = "Cpk";
            //series6.XAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
            series6.YAxisType = System.Windows.Forms.DataVisualization.Charting.AxisType.Secondary;
            series6.YValuesPerPoint = 3;
            chart.Series.Add(series1);
            chart.Series.Add(series2);
            chart.Series.Add(series3);
            chart.Series.Add(series4);
            chart.Series.Add(series5);
            chart.Series.Add(series6);
            chart.Size = new System.Drawing.Size(885, 262);
            chart.TabIndex = 8;
            title1.BackColor = System.Drawing.Color.Transparent;
            title1.BackImageTransparentColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            title1.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            title1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            title1.Position.Auto = false;
            title1.Position.Height = 12.16288F;
            title1.Position.Width = 70.86369F;
            title1.Position.X = 0F;
            title1.Text = name;
            title1.TextStyle = System.Windows.Forms.DataVisualization.Charting.TextStyle.Shadow;

            title3.BackColor = System.Drawing.Color.Transparent;
            title3.ForeColor = Color.DarkGreen;
            title3.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
            title3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            title3.Position.Auto = false;
            title3.Position.Height = 12.16288F;
            title3.Position.Width = 70.86369F;
            title3.Position.X = 30F;
            title3.TextStyle = System.Windows.Forms.DataVisualization.Charting.TextStyle.Shadow;
            title3.Text = "";

            title2.Position.Auto = false;
            title2.Position.Height = 50F;
            title2.Position.Width = 6F;
            title2.Position.Y = 20F;
            title2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            title2.Text = xTitle;
            title2.TextOrientation = TextOrientation.Rotated270;
            title2.Alignment = ContentAlignment.BottomCenter;
            title2.ForeColor = System.Drawing.Color.DarkBlue;
            //title2.TextStyle = System.Windows.Forms.DataVisualization.Charting.TextStyle.Shadow;
            chart.Titles.Add(title1);
            chart.Titles.Add(title2);
            chart.Titles.Add(title3);

            return chart;
        }

        private CustomLabel GetAxisXCustomLabel(double value, GridTickTypes type, double interval, bool isTime)
        {
            return GetAxisXCustomLabel(Math.Round(value, 1).ToString(), value, type, interval, isTime);
        }

        private CustomLabel GetAxisXCustomLabel(String text, double value, GridTickTypes type, double interval, bool isTime)
        {
            CustomLabel cl = new CustomLabel();
            cl.GridTicks = type;
            cl.Text = text;
            if (isTime)
            {
                value = getDistanceByTime(value);
                interval = getDistanceByTime(interval);
            }
            cl.ToPosition = value + interval / 2d;
            cl.FromPosition = value - interval / 2d;

            return cl;
        }

        private CustomLabel GetAxisXCustomLabel(String text, double value, GridTickTypes type, double interval)
        {
            CustomLabel cl = new CustomLabel();
            cl.GridTicks = type;
            cl.Text = text;
            cl.ToPosition = value + interval / 2d;
            cl.FromPosition = value - interval / 2d;

            return cl;
        }

        private string GetXAixsTitle(int index)
        {
            if (index == Pv.SECT1 ||
                index == Pv.SECT3 ||
                index == Pv.SECT6)
            {
                return "% -- Degrees/Second";
            }
            if (index == Pv.SECT5)
            {
                return "% -- Celsius";
            }
            return "% -- Seconds";
        }

        private string MaxTempPWIAndCKP = "";
        private Timer _spcAutoAddTimer;
        private bool _isSpcAutoAddRunning = false;

        private double getTimeByDistance(double dist, double speed)
        { // speed
            return 6 * dist / speed;
        }

        private double getTimeByDistance(double dist)
        {
            return 6 * dist / getCVSValue();
        }

        private double getDistanceByTime(double time)
        {
            return time * getCVSValue() / 6;
        }

        private bool displayPWICpKValue(Chart chart)
        {
            if (chart.Series[0].Points.Count > 0 && chart.Series[5].Points.Count > 0)
            {
                int lastIndex = chart.Series[0].Points.Count - 1;
                int lastIndex1 = chart.Series[5].Points.Count - 1;
                //MaxTempPWIAndCKP = "PWI=" + chart.Series[0].Points[lastIndex].YValues[0] + "%    CpK=" + chart.Series[5].Points[lastIndex1].YValues[0];
                chart.Titles[2].Text = "PWI=" + chart.Series[0].Points[lastIndex].YValues[0] + "%    Cp=" + chart.Series[4].Points[lastIndex1].YValues[0] + "   CpK=" + chart.Series[5].Points[lastIndex1].YValues[0];
                return true;
            }
            return false;
        }

        private bool IsAccessApplication()
        {
            try
            {
                var application = new Access.Application();
                if (application != null)
                {
                    application.Quit();
                    application = null;
                }
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }
    }
}
