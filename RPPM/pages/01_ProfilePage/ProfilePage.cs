using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Collections;
using System.IO;
using RPPM.Language;
using NamkangControls;
using System.Diagnostics;
using TsmReference;


namespace RPPM
{
    public partial class ProfilePage : UserControl
    {
        #region FIELDS

        public event TEvent CloseCommandReceived;

        private bool isSecsGemEnabled;
        private bool _drawAsAddRow = true;
        private bool _isReceivedFromPLCAtFirstTime = true;
        private bool _IsReady = true;
        private bool _isSensorChanged;

        private int _prePlcCycle = 0;
        private int _preZoneOrigin = 0;

        private double XMaximum = 0d;

        private Main _main;
        private RPPMsOptionProperties pref;

        private Timer _gridUpdateTimer = new Timer();
        private Timer logSaveTimer;

        private NPcbMoveControl uiPcbPositionDisplay;
        public NPcbMoveControl UiConveyor => uiPcbPositionDisplay;

        private Bitmap bitmap;

        private ArrayList _sensorDistances = new ArrayList();
        private ArrayList _sensorValues = new ArrayList();

        private Legend legend;

        private Series uiSensorSeries;
        private Series uiZoneValueSerise;
        private Series uiZoneNameDisplaySerise;
        private Series uiUclLineSeries;
        private Series uiLclLineSeries;

        private Axis uiAxisX1;
        private Axis uiAxisX2;
        private Axis uiAxisY2;

        private static Color[] colorList = new Color[]
        {
            Color.FromArgb(20, 225, 0, 100),
            Color.FromArgb(20, 200, 10, 50),
            Color.FromArgb(20, 100, 100, 225),
            Color.FromArgb(20, 100, 225, 0),
            Color.FromArgb(20, 0, 225, 50),
            Color.FromArgb(20, 10, 50, 225)
        };

        #endregion

        public ProfilePage(Main main)
        {
            InitializeComponent();
            Dock = DockStyle.Fill;

            _main = main;
            pref = main.Pref;

            InitializeProfileGraph();
            NotifyPreferenceChanged();
            InitializePcbPositionDisplay();
            InitializeProfileData();
            InitializeAxis();

            uiProfileGrid.EnableHeadersVisualStyles = false;

            StartGridUpdateTimer();
            StartPcbMovingTimer();
            StartLogSaveTimer();
            ShowSensorSeries();

            main.SettingPage.SetHWStatus = true;

            NotifyZoneSeriseColorChanged();

            if (PREF.Get().IsWafer)
            {
                lblPcbDisplayName.Text = "WAFER";
                lblPcbDisplay.Text = "WAFER";
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (_main != null && _main.SettingPage != null && uiProfileGrid != null)
            {
                int n2SensorNo = _main.SettingPage.SensorNo;
                for (int i = 0; i < uiProfileGrid.Columns.Count; i++)
                {
                    DataGridViewColumn header = uiProfileGrid.Columns[i];
                    header.Width = uiProfileGrid.Width / n2SensorNo;
                }
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (PREF.Get().IsWafer)
            {
                lblPcbDisplayName.Text = "WAFER";
                lblPcbDisplay.Text = "WAFER";
            }
            else
            {
                lblPcbDisplayName.Text = "PCB";
                lblPcbDisplay.Text = "PCB";
            }
        }

        private void LogSaveTimer_Tick(object sender, EventArgs e)
        {
            SaveLog();
        }

        private void uiProfileChart_AxisScrollBarClicked(object sender, ScrollBarEventArgs e)
        {
            if (e.ButtonType == ScrollBarButtonType.ZoomReset)
            {
                e.IsHandled = true;
                ScrollbarButtonAction();
            }
        }

        private void uiSensorSeriesShown_CheckedChanged(object sender, EventArgs e)
        {
            ShowSensorSeries();
        }

        private void uiZoneAreaShown_CheckedChanged(object sender, EventArgs e)
        {
            NotifyZoneSeriseColorChanged();
        }

        private void splitContainer2_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            //splitContainer2.Panel2Collapsed = !splitContainer2.Panel2Collapsed;
        }

        private void uiProfileGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                //DataGridCellSelection();
            }
        }

        private void uiRangeY_Validated(object sender, EventArgs e)
        {
            if (!uiRangeY.HasError)
            {
                uiProfileChart.ChartAreas[0].AxisY.Maximum = uiRangeY.GetFloat();
            }
        }

        private void uiRangeY_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char) Keys.Enter)
            {
                if (!uiRangeY.HasError)
                {
                    uiProfileChart.ChartAreas[0].AxisY.Maximum = uiRangeY.GetFloat();
                }
            }
        }

        private void uiRangeX_Validated(object sender, EventArgs e)
        {
            NotifyRangeXChanged();
        }

        private void uiRangeX_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char) Keys.Enter)
            {
                NotifyRangeXChanged();
            }
        }

        private void uiFitViewButton_Click(object sender, EventArgs e)
        {
            ScrollbarButtonAction();
        }

        private void uiProfileChart_SelectionRangeChanged(object sender, CursorEventArgs e)
        {
            uiAxisX2.ScaleView.Position = uiAxisX1.ScaleView.Position;
            uiAxisX2.ScaleView.Size = uiAxisX1.ScaleView.Size;
            uiAxisX2.ScrollBar.ButtonStyle = ScrollBarButtonStyles.SmallScroll;
            uiAxisY2.ScaleView.Position = uiProfileChart.ChartAreas[0].AxisY.ScaleView.Position;
        }

        private void uiProfileChart_AxisViewChanged(object sender, ViewEventArgs e)
        {
            uiAxisX2.ScaleView.Position = uiAxisX1.ScaleView.Position;
            uiAxisY2.ScaleView.Position = uiProfileChart.ChartAreas[0].AxisY.ScaleView.Position;
        }

        private void GridUpdateTimer_Tick(object sender, EventArgs e)
        {
            InsertRowData();
        }

        private void uiRdo_CycleMode_CheckedChanged(object sender, EventArgs e)
        {
            ResetGridUpdateTimer();
        }

        private void uiRdo_IntervalMode_CheckedChanged(object sender, EventArgs e)
        {
            uiTxt_SetInterval.Visible = uiRdo_IntervalUpdateType.Checked;
            ResetGridUpdateTimer(true);
        }

        private void uiTxt_SetInterval_TextChanged(object sender, EventArgs e)
        {
            ResetGridUpdateTimer(true);
        }

        private void uiPrintButton_Click(object sender, EventArgs e)
        {
            if (uiRdo_PrintGraph.Checked)
            {
                PrintGraph();
            }
            else
            {
                var psd = new PageSetupDialog();
                var ppd = new PrintPreviewDialog();
                var doc = new System.Drawing.Printing.PrintDocument();

                psd.Document = doc;
                ppd.Document = doc;

                if (psd.ShowDialog() == DialogResult.OK)
                {
                    ppd.Document.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.uiProfilePage_PrintPage);
                    ppd.ShowDialog(this);
                }
            }
        }

        private void uiProfilePage_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            bitmap = new Bitmap(this.splitContainer2.Width + 100, this.splitContainer2.Height + 150);
            panel8.DrawToBitmap(bitmap, new Rectangle(new Point(this.splitContainer2.Location.X, this.splitContainer2.Location.Y), new Size(bitmap.Width, bitmap.Height)));
            Image img = bitmap.GetThumbnailImage( (int) ( e.MarginBounds.Width ), (int) ( e.MarginBounds.Height ), null, IntPtr.Zero );
            e.Graphics.DrawImage((Image) img, e.PageSettings.Margins.Left, 0);
            img.Dispose();
        }

        private void uiProfileChart_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            var chartPosition = new Rectangle();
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

        private void PcbMovingTimer_Tick(object sendor, EventArgs e)
        {
            NotifyPcbEntered(false, 1);
            pcbMovingTimer.Enabled = false;
        }

        private void uiFontTypeSelected_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = uiFontTypeSelected.Font;
            if (DialogResult.OK == fontDialog1.ShowDialog())
            {
                Font font = fontDialog1.Font;

                uiFontTypeSelected.Font = font;
                uiFontTypeSelected.Text = "F" + uiFontTypeSelected.Font.Size;

                uiSensorSeries.Font = font;

                pref.SetSensorFont = font;
            }
        }

        private void chartLineColorSensor_Paint(object sender, PaintEventArgs e)
        {
            uiSensorSeries.Color = uiSensorColorSelected.SetLineColor;
            uiUclLineSeries.Color = uiUclColorSelected.SetLineColor;
            uiLclLineSeries.Color = uiLclColorSelected.SetLineColor;
            pref.SetSensorColors(0, uiSensorColorSelected.SetLineColor);
            pref.SetUclLulColors(0, uiUclColorSelected.SetLineColor);
            pref.SetUclLulColors(1, uiLclColorSelected.SetLineColor);
        }

        private void chartLineColorFont_Paint(object sender, PaintEventArgs e)
        {
            uiSensorSeries.LabelForeColor = uiFontcolorSelected.SetLineColor;
            pref.SetSensorColors(1, uiFontcolorSelected.SetLineColor);
        }

        public void UpdatePreference()
        {
            pref.SetZoneSensor = uiSensorSeriesShown.Checked;

            pref.SetTempView = uiZoneAreaShown.Checked;

            pref.SetDataCycle = uiRdo_CycleUpdateType.Checked;

            pref.SetDataTimes = uiRdo_IntervalUpdateType.Checked;

            pref.SetDataTimeValue = uiTxt_SetInterval.GetIntValue();

            pref.SetApplyFilter = uiDataFilterEnabled.Checked;
        }

        public void SetRectangleAnnotation(bool isCallNavigator)
        {
            if (legend != null)
            {
                legend.Enabled = !isCallNavigator;
            }

            ((RectangleAnnotation) uiProfileChart.Annotations[0]).Visible = isCallNavigator;

            if (isCallNavigator)
            {
                ((RectangleAnnotation) uiProfileChart.Annotations[0]).Width = uiAxisX1.Maximum;
            }
        }

        public void SaveLog()
        {
            string path = Main.PATH_PPM_DATA;
            string data = GetProfileGridLog();

            SaveDataToFile(data, path, "Default.txt", true);
        }

        public void AddProfileChart(Chart chart)
        {
            splitContainer1.Panel1.Controls.Add(chart);
        }

        public void AddZoneDataPoints(int index, int width, int yValue)
        {
            var xValue = 0d;

            if (index == 0)
            {
                uiZoneValueSerise.Points.Clear();
                uiZoneNameDisplaySerise.Points.Clear();

                _preZoneOrigin = _main.SettingPage.ZoneOrigin + _main.SettingPage.SensorOrigin;

                // position of zone name
                xValue = _preZoneOrigin;
                if (xValue < 0) xValue = 0;
                uiZoneNameDisplaySerise.Points.AddXY(xValue, yValue * 0.5d);

                // left boundary of a zone
                xValue = _preZoneOrigin - (width * 0.5d);
                if (xValue < 0) xValue = 0;
                uiZoneValueSerise.Points.AddXY(xValue, 0);
                uiZoneValueSerise.Points.AddXY(xValue, yValue);

                // right boundary of a zone
                xValue = _preZoneOrigin + (width * 0.5d);
                if (xValue < 0) xValue = 0;
                uiZoneValueSerise.Points.AddXY(xValue, yValue);
                uiZoneValueSerise.Points.AddXY(xValue, 0);

                _preZoneOrigin = _preZoneOrigin + width / 2;
            }
            else
            {
                // position of a zone name.
                xValue = _preZoneOrigin + (width * 0.5d);
                if (xValue < 0) xValue = 0;
                uiZoneNameDisplaySerise.Points.AddXY(xValue, yValue * 0.5d);

                // left boundary of a zone
                xValue = _preZoneOrigin;
                if (xValue < 0) xValue = 0;
                uiZoneValueSerise.Points.AddXY(xValue, 0);
                uiZoneValueSerise.Points.AddXY(xValue, yValue);

                // right boundary of a zone.
                xValue = _preZoneOrigin + width;
                if (xValue < 0) xValue = 0;
                uiZoneValueSerise.Points.AddXY(xValue, yValue);
                uiZoneValueSerise.Points.AddXY(xValue, 0);

                _preZoneOrigin += width;
            }

            if (index == _main.SettingPage.ZoneNumber - 1)
            {
                NotifyZoneSeriseColorChanged();
            }
        }

        public void NotifyDataSaveTimeChanged()
        {
            if (logSaveTimer != null)
            {
                logSaveTimer.Interval = pref.SetDataSaveTime * 1000;
            }
        }

        public void NotifyGlobalLanguageChanged()
        {
            uiSensorSeriesShown.Text = Langs.RUN_PROFILE_SENSOR;
            uiZoneAreaShown.Text = Langs.RUN_PROFILE_ZONE_CURRENT_TEMP;
            uiRdo_CycleUpdateType.Text = Langs.RUN_PROFILE_GROUPBOX_CYCLE;
            uiRdo_IntervalUpdateType.Text = Langs.RUN_PROFILE_GROUPBOX_TIME;
            uiDataFilterEnabled.Text = Langs.RUN_PROFILE_APPLY_FILTER;
            uiRdo_PrintGraph.Text = Langs.RUN_PROFILE_PRINT_GRAPH;
            uiRdo_PrintScreen.Text = Langs.RUN_PROFILE_PRINT_SCREEN;
            lblPlcConnected.Text = Langs.RUN_PROFILE_N2_PLC;
            lblMmiConnected.Text = Langs.RUN_PROFILE_REFLOW_CONTROLLER_COMMUNICATION;
            lblCurPpm.Text = Langs.RUN_PROFILE_CURRENT_PPM;
            lblTotPpm.Text = Langs.RUN_PROFILE_TOTAL_PPM;
        }

        public void NotifyMmiLinkStatus(bool connected)
        {
            if (uiMmiLinkDisplay != null)
            {
                uiMmiLinkDisplay.Text = connected ? "ON-Line" : "OFF-Line";
                uiMmiLinkDisplay.BackColor = connected ? Color.Green : Color.Red;

                _main.SettingPage.SetZoneNumber(!connected);

                if (!connected)
                {
                    NotifyConveyorSpeedChanged(0);
                }
            }
        }

        private void NotifyPreferenceChanged()
        {
            uiSensorSeriesShown.Checked = pref.SetZoneSensor;

            uiZoneAreaShown.Checked = pref.SetTempView;

            uiRdo_CycleUpdateType.Checked = pref.SetDataCycle;

            uiRdo_IntervalUpdateType.Checked = pref.SetDataTimes;

            uiTxt_SetInterval.Text = pref.SetDataTimeValue.ToString();

            uiDataFilterEnabled.Checked = pref.SetApplyFilter;

        }

        private void SetSpecInOut(bool isSpecOut)
        {
            uiSpecInOutView.BackColor = _IsReady ? BACK_HIGHLIGHT_COLOR : isSpecOut ? BACK_SPECOUT_COLOR : BACK_HIGHLIGHT_COLOR;
            uiSpecInOutView.Text = _IsReady ? "READY" : isSpecOut ? "SPEC OUT" : "SPEC IN";

            if (uiProfileChart.Annotations.Count > 0)
            {
                var annotation = (RectangleAnnotation)uiProfileChart.Annotations[0];
                annotation.Text = uiSpecInOutView.Text;
                annotation.BackColor = uiSpecInOutView.BackColor;
            }

            if (!_IsReady)
            {
                _main.IsSpecOut = isSpecOut;
            }
            else
            {
                _main.IsSpecOut = false;
            }
        }

        private void NotifyConveyorSpeedChanged(float f)
        {
            uiPcbPositionDisplay.SetConveyorSpeed = (int) (f * 10);
        }

        private void NotifyPcbEntered(int railNumber)
        {
            if (railNumber == _main.SettingPage.LaneNumber)
            {
                uiPcbPositionDisplay.AddPcb();
            }
        }

        private void NotifyDensityAnalysisChannelChanged(int cycle)
        {
            if (_prePlcCycle != cycle)
            {
                _prePlcCycle = cycle;

                ClearHighlight();

                int sensorNo = _main.SettingPage.SensorNo;

                for (int i = 0; i < sensorNo; i++)
                {
                    if (cycle.IsBitOn(i))
                    {
                        uiProfileGrid.Columns[i].HeaderCell.Style.BackColor = BACK_HIGHLIGHT_COLOR;
                    }
                }

                if (uiRdo_CycleUpdateType.Checked && cycle.IsBitOn(0))
                {
                    InsertRowData();
                }
            }
        }

        private void SetRppmSerialPortState(bool disconnected)
        {
            if (disconnected)
            {
                _gridUpdateTimer.Enabled = false;
            }
            else
            {
                ResetGridUpdateTimer();
            }
        }

        private void NotifyZoneSeriseColorChanged()
        {
            var visible = uiZoneAreaShown.Checked;

            uiProfileChart.ChartAreas[0].AxisY2.Enabled = visible ? AxisEnabled.True : AxisEnabled.False;

            if (visible && uiZoneValueSerise.Points.Count > 0)
            {
                uiProfileChart.ChartAreas[0].AxisY2.Maximum = uiZoneValueSerise.Points.FindMaxByValue().YValues[0] + 100;
            }

            var c1 = colorList[0];
            var c2 = Color.FromArgb( 90, 0, 0, 0 );
            var c3 = Color.FromArgb( 0, 0, 0, 0 );

            uiZoneNameDisplaySerise.Color = visible ? c1 : Color.Transparent;

            for (int i = 0, ii = 0; i < uiZoneValueSerise?.Points.Count; i++)
            {
                if (i % 4 == 0)
                {
                    c1 = colorList[ii % 6];
                    var dp = uiZoneNameDisplaySerise.Points[ii];
                    dp.Color = !visible ? Color.Transparent : c3;
                    dp.Label = (!visible || dp.YValues[0] == 0) ? "" : _main.SettingPage.GetZoneName(ii);
                    dp.LabelForeColor = !visible ? Color.Transparent : c2;
                    ii++;
                }

                uiZoneValueSerise.Points[i].Color = !visible ? Color.Transparent : c1;
                uiZoneValueSerise.Points[i].BorderColor = !visible ? Color.Transparent : c2;
            }
        }

        public void NotifyRangeXChanged()
        {
            if (!uiRangeX.HasError)
            {
                var v = uiRangeX.GetFloat();

                XMaximum = uiAxisX1.Maximum = v;
                _main.Pref.DistanceXManimum = (int) v;

                InitializeAxis();
            }
        }

        private void NotifyPlcLinked(bool disconnected)
        {
            _main.SettingPage.SetRppmSerialPortState(disconnected);
            _main.ProfilePage.SetRppmSerialPortState(disconnected);

            if (uiRppmSerialPortStateDisplay != null)
            {
                uiRppmSerialPortStateDisplay.Text = !disconnected ? "ON-Line" : "OFF-Line";
                uiRppmSerialPortStateDisplay.BackColor = !disconnected ? Color.Green : Color.Red;

                //if( disconnected )
                //{
                //    for( int i = 0; i < _main.SettingPage.SensorNo; i++ )
                //    {
                //        NotifySensorDataChanged( i + 2, 0 );
                //    }
                //}
            }
        }

        private void NotifyPcbEntered(bool pcbOn, int railNumber)
        {
            if (lblPcbDisplay != null)
            {
                lblPcbDisplay.BackColor = pcbOn ? Color.Green : Color.Red;

                if (pcbOn)
                {
                    NotifyPcbEntered(railNumber);

                    pcbMovingTimer.Interval = GetPcbMovingInterval();
                    pcbMovingTimer.Enabled = true;
                }
            }
        }

        private void NotifySensorDataChanged(int index, int value)
        {
            if (uiSensorSeries == null)
                return;

            var cellIndex = index - 2;
            var distance = _main.SettingPage.SensorInterval;

            if (index < _sensorValues.Count)
            {
                if ((int) _sensorValues[index] != value)
                {
                    _sensorValues[index] = value;
                    _isSensorChanged = true;
                }
                if ((int) _sensorDistances[index] != index * distance)
                {
                    _sensorDistances[index] = index * distance;
                    _isSensorChanged = true;
                }
            }
            else
            {
                _sensorValues.Add(value);
                _sensorDistances.Add(index * distance);
                _isSensorChanged = true;
            }

            if (cellIndex.Inside(MAX_INDEX_TABLE))
            {
                uiProfileGrid.Rows[RECENT_DATA_ROW].Cells[cellIndex].Value = value == 10000 ? 9999 : value;
            }
        }

        private Series NewSeries(bool cal, bool zone = false, int seriesType = 0)
        {
            var series = new Series();

            series.ChartType = zone ? SeriesChartType.Area : SeriesChartType.Line;
            series.CustomProperties = "EmptyPointValue=Zero";
            series.EmptyPointStyle.IsValueShownAsLabel = false;
            series.IsVisibleInLegend = false;

            if (cal)
            {
                series.BorderDashStyle = ChartDashStyle.Dash;
                series.BorderWidth = 1;
            }

            series.Color = seriesType == DEFAULT_SERIES ? Color.Transparent :
                           seriesType == MAX_PPM_SERIES ? Color.Red :
                           Color.Blue;

            return series;
        }

        private CustomLabel NewCustomLabel(double value, GridTickTypes type, double interval)
        {
            var cl = new CustomLabel();
            cl.GridTicks = type;
            cl.Text = Math.Round(value, 1).ToString();
            cl.ToPosition = value + interval / 2d;
            cl.FromPosition = value - interval / 2d;

            return cl;
        }

        private static Bitmap NewBitmap(Bitmap sourceBMP, int width, int height)
        {
            Bitmap result = new Bitmap( width, height );

            using (Graphics g = Graphics.FromImage(result))
            {
                g.DrawImage(sourceBMP, 0, 0, width, height);
            }

            return result;
        }

        private void StartGridUpdateTimer()
        {
            _gridUpdateTimer.Tick += GridUpdateTimer_Tick;
            _gridUpdateTimer.Interval = pref.SetDataTimeValue;
            _gridUpdateTimer.Enabled = false;
        }

        private void StartPcbMovingTimer()
        {
            pcbMovingTimer = new Timer();
            pcbMovingTimer.Tick += new EventHandler(PcbMovingTimer_Tick);
        }

        private void StartLogSaveTimer()
        {
            string dir = Path.GetDirectoryName( Application.ExecutablePath ) + "\\PPM data";
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            logSaveTimer = new Timer();
            logSaveTimer.Tick += LogSaveTimer_Tick;
            logSaveTimer.Interval = pref.SetDataSaveTime * 1000;
            logSaveTimer.Start();
        }

        private void SaveDataToFile(string data, string path, string fname, bool isNewest)
        {
            if (data.Length != 0)
            {
                string dir = path;
                string fullfilename = dir + DateTime.Today.ToString( "yyyyMMdd" ) + "_" + fname;

                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                try
                {
                    using (FileStream st = new FileStream(fullfilename, FileMode.OpenOrCreate))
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
                    Console.WriteLine(ex.Message);
                }
            }
        }

        private void InitializeAxis()
        {
            if (XMaximum == 0)
            {
                XMaximum = _main.Pref.DistanceXManimum;
                uiRangeX.SetValue(XMaximum);
            }

            uiPcbPositionDisplay.SetConveyorLength = (int) _main.SettingPage.ConveyorLength;
            uiPcbPositionDisplay.SetOffsetLength = _main.SettingPage.ZoneOrigin;

            uiAxisX1.Maximum = XMaximum;
            uiAxisX1.MajorGrid.Interval = _main.SettingPage.SensorInterval;

            uiAxisX2.Maximum = XMaximum;
            uiAxisX2.MajorGrid.Interval = _main.SettingPage.SensorInterval;
            uiAxisX2.MinorGrid.Interval = _main.SettingPage.SensorInterval;

            uiProfileChart.ChartAreas[0].AxisY.MinorGrid.Enabled = false;

            uiAxisY2.MajorGrid.Enabled = false;
            uiAxisY2.LabelAutoFitMaxFontSize = 7;

            InitializeAxisX();
        }

        private void ShowSensorSeries()
        {
            uiSensorSeries.Color = uiSensorSeriesShown.Checked ? uiSensorColorSelected.SetLineColor : Color.Transparent;
            uiSensorSeries.IsValueShownAsLabel = uiSensorSeriesShown.Checked;
            uiSensorSeries.LabelBackColor = Color.Transparent;
            uiSensorSeries.LabelForeColor = uiFontcolorSelected.SetLineColor;
            uiSensorSeries.SmartLabelStyle.MovingDirection = LabelAlignmentStyles.TopLeft;
            uiSensorSeries.SmartLabelStyle.Enabled = true;
            uiSensorSeries.MarkerStyle = MarkerStyle.Diamond;
        }

        private void ClearHighlight()
        {
            for (int i = 0; i < uiProfileGrid.Columns.Count; i++)
            {
                DataGridViewHeaderCell header = uiProfileGrid.Columns[i].HeaderCell;
                header.Style.BackColor = BACK_OK_HEADER_COLOR;
            }
        }

        private void InsertRowData()
        {
            int interval = _main.SettingPage.SensorInterval;
            int distance = _main.SettingPage.SensorOrigin;

            if (_drawAsAddRow)
            {
                uiSensorSeries.Points.Clear();
                uiSensorSeries.Points.AddXY(0, 10000);
                uiSensorSeries.Points.AddXY(distance, 10000);
            }

            var sensorNo = _main.SettingPage.SensorNo;
            var totals = new int[sensorNo];
            var totalcount = 0;
            var lastRow = uiProfileGrid.Rows[RECENT_DATA_ROW];

            for (int rowcnt = RECENT_DATA_ROW - 2; rowcnt >= 0; rowcnt--)
            {
                var row = uiProfileGrid.Rows[rowcnt];
                var nextRow = uiProfileGrid.Rows[rowcnt + 1];

                for (int colcnt = 0; colcnt < sensorNo; colcnt++)
                {
                    int oldvalue = row.Cells[colcnt].Value != null ? (int)row.Cells[colcnt].Value : 0;

                    nextRow.Cells[colcnt].Value = oldvalue;
                    totals[colcnt] += oldvalue;
                    if (colcnt == 0)
                    {
                        totalcount++;
                    }
                    if (rowcnt == 0)
                    {
                        if (lastRow.Cells[colcnt].Value != null)
                        {
                            int ppmvalue = (int)lastRow.Cells[colcnt].Value;

                            if (uiDataFilterEnabled.Checked)
                            {
                                totals[colcnt] += ppmvalue;
                                if (colcnt == 0)
                                {
                                    totalcount++;
                                }
                                ppmvalue = (int) ((double) totals[colcnt] / (double) totalcount);
                            }
                            row.Cells[colcnt].Value = ppmvalue;

                            if (_drawAsAddRow)
                            {
                                distance += interval;
                                uiSensorSeries.Points.AddXY(distance, ppmvalue);
                            }
                        }
                    }
                }
            }

            if (_drawAsAddRow)
            {
                uiSensorSeries.Points.AddXY(distance + interval, 10000);
                uiSensorSeries.Points.AddXY(AXISX_MAX_VALUE, 10000);
            }
        }

        private void ResetGridUpdateTimer(bool updateIntervalChanged = false)
        {
            if (uiRdo_CycleUpdateType.Checked && _gridUpdateTimer.Enabled)
            {
                _gridUpdateTimer.Enabled = false;
            }
            else if (uiRdo_IntervalUpdateType.Checked && (!_gridUpdateTimer.Enabled || updateIntervalChanged))
            {
                _gridUpdateTimer.Interval = uiTxt_SetInterval.GetIntValue() * 1000;
                _gridUpdateTimer.Enabled = true;
            }
        }

        private void PrintGraph()
        {
            uiProfileChart.Printing.PrintDocument = new System.Drawing.Printing.PrintDocument();
            uiSensorSeries.MarkerSize = 1;
            uiProfileChart.Printing.PrintDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.uiProfileChart_PrintPage);
            uiProfileChart.Printing.PageSetup();
            uiProfileChart.Printing.PrintPreview();
            uiSensorSeries.MarkerSize = 5;
        }

        private int _PreChannelIndexInProgress = 0;
        private void AddMinMaxDataPointsAndInspectSpec(int channelIndexInProgress)
        {
            uiUclLineSeries.Points.Clear();
            uiLclLineSeries.Points.Clear();

            var minPPM = _main.SettingPage.MinDensityValues;
            var maxPPM = _main.SettingPage.MaxDensityValues;
            var distance = _main.SettingPage.SensorInterval;
            var sensorCount = _main.SettingPage.SensorNo;
            var specErrorCount = 0;

            if (minPPM != null && maxPPM != null)
            {
                int ucl = maxPPM[0] > minPPM[0] ? maxPPM[0] : minPPM[0];
                int lcl = maxPPM[0] > minPPM[0] ? minPPM[0] : maxPPM[0];

                var seriesIndex = 0;
                uiUclLineSeries.Points.AddXY(distance * seriesIndex, ucl);
                uiLclLineSeries.Points.AddXY(distance * seriesIndex, lcl);
                seriesIndex++;

                uiUclLineSeries.Points.AddXY(distance * seriesIndex, ucl);
                uiLclLineSeries.Points.AddXY(distance * seriesIndex, lcl);
                seriesIndex++;

                if (sensorCount > 0 && uiSensorSeries.Points.Count > 0)
                {
                    var isSpecOut = new bool[sensorCount];

                    for (int i = 0; i < sensorCount; i++)
                    {
                        int dist = distance * seriesIndex;

                        ucl = maxPPM[i] > minPPM[i] ? maxPPM[i] : minPPM[i];
                        lcl = maxPPM[i] > minPPM[i] ? minPPM[i] : maxPPM[i];

                        uiUclLineSeries.Points.AddXY(dist, ucl);
                        uiLclLineSeries.Points.AddXY(dist, lcl);
                        seriesIndex++;

                        if (OPT.Get.Company == ECompany.Default)
                        {
                            specErrorCount += CheckSpecOut(sensorCount, ucl, lcl, i);
                        }
                        else if (OPT.Get.Company == ECompany.SEOY5L)
                        {
                            if (_IsReady)
                            {
                                var isSpecIns = new bool[sensorCount];
                                for (int index = 0; index < sensorCount; index++)
                                {
                                    isSpecIns[index] = uiSensorSeries.Points[index + 2].YValues[0].InRange(lcl, ucl);
                                }
                                var isReady = !isSpecIns.All(x => x);
                                if (_IsReady != isReady)
                                {
                                    _IsReady = isReady;
                                    Debugs.Get.RPPM.Info($"IsReady = {_IsReady}");
                                }
                            }
                            if (!_IsReady)
                            {
                                isSpecOut[i] = uiSensorSeries.Points[i + 2].YValues[0].OutOfRange(lcl, ucl);
                            }
                        }
                    }

                    double totallength = _main.SettingPage.ConveyorLength - _main.SettingPage.SensorOrigin;

                    uiUclLineSeries.Points.AddXY(totallength, ucl);
                    uiLclLineSeries.Points.AddXY(totallength, lcl);

                    uiUclLineSeries.Points.AddXY(AXISX_MAX_VALUE, ucl);
                    uiLclLineSeries.Points.AddXY(AXISX_MAX_VALUE, lcl);

                    if (OPT.Get.Company == ECompany.Default)
                    {
                        SetSpecInOut(specErrorCount > 0);
                    }
                    else if (OPT.Get.Company == ECompany.SEOY5L)
                    {
                        // ready 상태가 풀리면,
                        if (!_IsReady)
                        {
                            // 활성화 채널이 변경되면,
                            if (_PreChannelIndexInProgress != channelIndexInProgress)
                            {
                                var preChannel = _PreChannelIndexInProgress;
                                _PreChannelIndexInProgress = channelIndexInProgress;

                                // 이전 활성화 채널이 마지막 채널이라면,
                                if (preChannel == sensorCount - 1)
                                {
                                    //한 채널이라도 spec out이면, 
                                    if (isSpecOut.Any(x => x))
                                    {
                                        // spec out count를 증가시킨다.
                                        ++PV.Get().AlarmCycle_SpecOutCount;
                                        Debugs.Get.RPPM.Info($"AlarmCycle_SpecOutCount = {PV.Get().AlarmCycle_SpecOutCount}");
                                    }
                                    // 모든 채널이 spec in이면,
                                    else
                                    {
                                        // spec out count를 초기화하낟.
                                        PV.Get().AlarmCycle_SpecOutCount = 0;
                                        Debugs.Get.RPPM.Info($"AlarmCycle_SpecOutCount = {PV.Get().AlarmCycle_SpecOutCount}");

                                        // spec in으로 상태를 변경한다.
                                        SetSpecInOut(false);
                                    }

                                    // spec out count가 설정 사이클을 넘어가서 spec out 조건이 만족하면,
                                    if (OPT.Get.AlarmDelayCycle <= PV.Get().AlarmCycle_SpecOutCount)
                                    {
                                        // spec out으로 상태를 변경한다.
                                        SetSpecInOut(true);
                                        Debugs.Get.RPPM.Info($"SPEC OUT!!!");

                                        // spec out count를 초기화한다.
                                        PV.Get().AlarmCycle_SpecOutCount = 0;
                                        Debugs.Get.RPPM.Info($"AlarmCycle_SpecOutCount = {PV.Get().AlarmCycle_SpecOutCount}");
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        private void RedrawSerise()
        {
            if (_drawAsAddRow && _isSensorChanged)
            {
                var xvalues = new List<double>();
                int sensorNo = _main.SettingPage.SensorNo;
                int interval = _main.SettingPage.SensorInterval;
                int distance = _main.SettingPage.SensorOrigin;

                if (uiSensorSeries.Points.Count == sensorNo + 4)
                {
                    int index = 0;

                    uiSensorSeries.Points[index++].XValue = 0;
                    uiSensorSeries.Points[index++].XValue = distance;
                    for (int i = 0; i < sensorNo; i++)
                    {
                        distance += interval;
                        uiSensorSeries.Points[index++].XValue = distance;
                    }
                    uiSensorSeries.Points[index++].XValue = distance + interval;
                    uiSensorSeries.Points[index++].XValue = AXISX_MAX_VALUE;
                }
            }
        }

        private string GetFileName(string s)
        {
            if (!string.IsNullOrEmpty(s))
            {
                int index = s.LastIndexOf( '\\' );
                int index1 = s.LastIndexOf( '.' );
                if (index > 0 && index1 > 0 && index1 > index)
                {
                    return s.Substring(index + 1).Split('.')[0];
                }
            }
            return "";
        }

        private int GetPcbMovingInterval()
        {
            var dist = pref.SetPcbSize / 2;
            var time = (int)(6000 * dist / _main.ConveyorSpeed); // speed = distance per minute

            return time > 500 ? time : 500;
        }

        private string GetProfileGridLog()
        {
            var log = new StringBuilder($"{DateTime.Now:yyyy.MM.dd_HH:mm:ss}\t");

            if (!string.IsNullOrEmpty(_main.ReadingBarcode))
            {
                log.Append($"{_main.ReadingBarcode}\t");
            }

            var row = uiProfileGrid.Rows[0];

            for (int i = 0; i < row.Cells.Count - 2 && row.Cells[i].Visible; i++)
            {
                log.Append($"{row.Cells[i].FormattedValue}\t");
            }

            return log.ToString() + "\r\n";
        }

        public Chart RemoveProfileChart()
        {
            splitContainer1.Panel1.Controls.Remove(uiProfileChart);
            return uiProfileChart;
        }

        private int CheckSpecOut(int sensorNo, int max, int min, int index)
        {
            var specOutCount = 0;

            // ready 상태가 풀리지 않으면 알람을 발생하지 않는다.
            if (_IsReady)
            {
                var allDataWithinRange = true;
                for (int ch = 0; ch < sensorNo; ch++)
                {
                    allDataWithinRange &= uiSensorSeries.Points[ch + 2].YValues[0].InRange(min, max);
                }
                _IsReady = !allDataWithinRange;
            }
            else
            {
                if (uiSensorSeries.Points[index + 2].YValues[0].OutOfRange(min, max))
                {
                    specOutCount++;
                }
            }

            return specOutCount;
        }
    }
}
