using NamkangControls;
using RTPM._02_Pages._03_RtpmSensorDataView;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace RTPM.HWStatus
{
    public partial class TcSensorDataView : UserControl
    {
        public event TEvent CloseCommandReceived;

        public bool SecsGemEnabled;

        private delegate void ProcessTempData(int address, string message);
        private delegate void ProcessTempSingleData(string s);
        private delegate void ProcessData(string message);

        private MainForm _main;
        private CFG _pref;
        private ArrayList[] _FilteredTemperatures = new ArrayList[2];
        private Timer _pcbMovingTimer;

        private const int ALL = 0;
        private const int CHANNEL_1 = 1;
        private const int CHANNEL_2 = 2;
        private const int MAX_INDEX_COUNT_LIST_VIEW = 16;

        private bool _IsTcDouble = false;

        private int _filterCount = 0;
        private int _pcbInCount_Front = -1;
        private int _pcbInCount_Rear = -1;
        private int _pcbOutCount_Front = -1;
        private int _pcbOutCount_Rear = -1;
        private int _countTcSensors = 0;

        private string _hexsOfTsmRealTemperature = "";

        public TcSensorDataView(MainForm main)
        {
            InitializeComponent();

            Dock = DockStyle.Fill;

            _main = main;
            _pref = main.Cfg;

            MoveToCenter();

            //InitializeUiTcSensorEdit();

            InitializeConveyorSpeed(_pref.SetCvsUnit);

            InitializeTsmRealSensorDataDisplay();

            IntializeSensorDataDisplay();

            InitializePcbEnteredTimer();

            InitializeDataLoggingTimer();
        }

        private bool _hasConveyorSpeed;
        private float _conveyorSpeedCmMin;

        public void InitializeConveyorSpeed(int unit)
        {
            uiConveyorSpeedUnit.Text = CFG.GetCvsUnitString(unit);
            uiConveyorSpeed.Text = _hasConveyorSpeed
                ? MainForm.NotifyCVSValue(unit, _conveyorSpeedCmMin).ToString()
                : (_main.Cfg.SetLanguage == "Korean" ? "연결 중" : "Connecting");
        }

        public void NotifyMmiSpeedReceived(bool received)
        {
            if (_main.UiSettingPage.ExtraSensorPlcEnabeld || received) return;
            _hasConveyorSpeed = false;
            _conveyorSpeedCmMin = 0;
            _main.ConveyorSpeed = 0;
            InitializeConveyorSpeed(_main.UiSettingPage.GetConveyorUnit());
            _main.UiProfileDataView.SetConveyorSpeedConnecting();
        }

        // MainForm already marshalled and checked the originating MMI session.
        public void ProcessMmiMessage(string message)
        {
            MmiLinker_DataReceived(message);
        }
        public void IntializeSensorDataDisplay()
        {
            _dataLoggingTimer.Interval = _pref.SetDataSaveTime * 1000;
            _filterCount = _main.UiSettingPage.FilteringCount;
            _countTcSensors = _main.UiSettingPage.SensorNumber;
            _IsTcDouble = _main.UiSettingPage.SensorControllerNumber == 2;

            if (_FilteredTemperatures[0] != null)
            {
                _FilteredTemperatures[0].Clear();
            }

            if (_FilteredTemperatures[1] != null)
            {
                _FilteredTemperatures[1].Clear();
            }

            InitializeUiTcSensorDataView1();
            InitializeUiTcSensorDataView2();
            InitializeTsmRealSensorDataDisplayEnabled();
        }
        public void StopDataLoggingTimer()
        {
            _dataLoggingTimer.Enabled = false;
        }
        public void StartDataLoggingTimer()
        {
            _dataLoggingTimer.Enabled = true;
        }
        public void MoveToCenter()
        {
            int x = this.Width / 2 - (panel8.Width / 2);
            int y = this.Height / 2 - (panel8.Height / 2 - 2);
            panel8.Location = new Point(x, y);
            x = this.Width / 2 - (panel3.Width / 2);
            panel3.Location = new Point(x, panel3.Location.Y);
            x = this.Width / 2 - (panel4.Width / 2) - 18;
            panel4.Location = new Point(x, panel4.Location.Y);
            int w = uiTcSensorDataView1.Width / 17;

            for (int i = 0; i < uiTcSensorDataView1.Columns.Count; i++)
            {
                uiTcSensorDataView1.Columns[i].Width = w;
            }
            for (int i = 0; i < uiTcSensorDataView2.Columns.Count; i++)
            {
                uiTcSensorDataView2.Columns[i].Width = w;
            }
            uiDgvTsmRealSensorTemperatureView.Width = panel8.Width - 2;
        }
        public void AlertTc1CommunicationError(bool unlinked)
        {
            _main.UiSettingPage.SetLinkError(unlinked);

            if (_main.GetOtherMain() != null)
            {
                _main.GetOtherMain().UiSettingPage.SetLinkError(unlinked);
            }

            if (uiSensorCtrl1LinkDisplay != null)
            {
                uiSensorCtrl1LinkDisplay.Text = !unlinked ? "ON-Line" : "OFF-Line";
                uiSensorCtrl1LinkDisplay.BackColor = !unlinked ? Color.Green : Color.Red;
                if (uiTcSensorDataView1?.Items?.Count > 0)
                    uiTcSensorDataView1.Items[0].BackColor = !unlinked ? Color.Green : Color.Red;
                if (uiTcSensorDataView2?.Items?.Count > 0)
                    uiTcSensorDataView2.Items[0].BackColor = uiTcSensorDataView1.Items[0].BackColor;
            }
        }

        public void AlertTc2CommunicationError(bool unlinked)
        {
            if (uiSensorCtrl2LinkDisplay != null)
            {
                bool UseTempControl2 = _main.UiSettingPage.SensorControllerNumber == 2;

                uiSensorCtrl2LinkDisplay.Text = UseTempControl2 && !unlinked ? "ON-Line" : "OFF-Line";
                uiSensorCtrl2LinkDisplay.BackColor = UseTempControl2 && !unlinked ? Color.Green : Color.Red;

                if (UseTempControl2)
                {
                    try
                    {
                        uiTcSensorDataView1.Items[1].BackColor = !unlinked ? Color.Green : Color.Red;
                        uiTcSensorDataView2.Items[1].BackColor = uiTcSensorDataView1.Items[1].BackColor;
                    }
                    catch
                    {
                    }
                }
            }
        }

        public void NotifyPcbEntered(bool pcbEntered, int laneIndex)
        {
            if (uiPcbEnteredDisplay != null)
            {
                uiPcbEnteredDisplay.BackColor = pcbEntered ? Color.Green : Color.Red;
                if (pcbEntered)
                {
                    _main.UiProfileDataView.NotifyPcbEntered(laneIndex);

                    _pcbMovingTimer.Interval = GetPcbHalfLengthPassedTime();
                    _pcbMovingTimer.Enabled = true;
                }
            }
        }
        public void SetConveyorSpeed(float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) return;
            _hasConveyorSpeed = true;
            _conveyorSpeedCmMin = value;
            //cm/min
            uiConveyorSpeed.Text = MainForm.NotifyCVSValue(_main.UiSettingPage.GetConveyorUnit(), value).ToString();

            _main.ConveyorSpeed = value;
            _main.UiProfileDataView.SetConveyorSpeed(value);
        }
        public void SetDataLoggingTimerInterval()
        {
            if (_dataLoggingTimer != null)
            {
                _dataLoggingTimer.Interval = _pref.SetDataSaveTime * 1000;
            }
        }
        public void SetGlobalLanguage()
        {
            uiConveyorSpeedLabel.Text = "MMI " + Langs.HW_STATUS_CV_SPEED;
            uiSensorCtrl1LinkDisplayLabel.Text = Langs.HW_STATUS_TEMP_CONTROLLER_COMMUNICATION_1;
            uiSensorCtrl2LinkDisplayLabel.Text = Langs.HW_STATUS_TEMP_CONTROLLER_COMMUNICATION_2;
            uiMmiLinkDisplayLabel.Text = Langs.HW_STATUS_REFLOW_CONTROLLER_COMMUNICATION;

            label12.Text = Langs.HW_STATUS_INTERNAL_TEMPERATURE + " ºC";
            uiTsmRealSensorLabel.Text = Langs.TsmRealProfileSensor;

            MoveToCenter();
        }
        public void UpdateFDC1_SEN()
        {
            var chCount = _main.UiSettingPage.SensorNumber;
            var wireCount = _main.UiSettingPage.SensorControllerNumber;
            var ret = "";
            var count = 0;
            var sensorDataString = "";

            for (int channelIndex = 0; channelIndex < chCount; channelIndex++)
            {
                for (int i = 0; i < wireCount; i++)
                {
                    int index = channelIndex % MAX_INDEX_COUNT_LIST_VIEW;
                    if (channelIndex / MAX_INDEX_COUNT_LIST_VIEW == 0)
                    {
                        try
                        {
                            ret += (count != 0 ? "\r\n" : "") + "SENSOR" + (++count) + "=" + uiTcSensorDataView1.Items[i].SubItems[index + 1].Text;
                            sensorDataString += $"{uiTcSensorDataView1.Items[i].SubItems[index + 1].Text},";
                        }
                        catch
                        {
                        }
                    }
                    else
                    {
                        try
                        {
                            ret += (count != 0 ? "\r\n" : "") + "SENSOR" + (++count) + "=" + uiTcSensorDataView2.Items[i].SubItems[index + 1].Text;
                            sensorDataString += $"{uiTcSensorDataView2.Items[i].SubItems[index + 1].Text},";
                        }
                        catch
                        {
                        }
                    }
                }
            }

            StatusValues.Get().FDC1_SEN = ret;
            StatusValues.Get().RTPM_SEN = sensorDataString.RemoveLast();
        }
        public void UpdateFDC2_SEN()
        {
            var chCount = _main.UiSettingPage.SensorNumber;
            var wireCount = _main.UiSettingPage.SensorControllerNumber;
            var sb = new StringBuilder();

            for (int j = 0; j < chCount; j++)
            {
                for (int i = 0; i < wireCount; i++)
                {
                    int index = j % MAX_INDEX_COUNT_LIST_VIEW;
                    if (j / MAX_INDEX_COUNT_LIST_VIEW == 0)
                    {
                        try
                        {
                            sb.Append(uiTcSensorDataView1.Items[i].SubItems[index + 1].Text);
                            sb.Append(",");
                        }
                        catch
                        {
                        }
                    }
                    else
                    {
                        try
                        {
                            sb.Append(uiTcSensorDataView2.Items[i].SubItems[index + 1].Text);
                            sb.Append(",");
                        }
                        catch
                        {
                        }
                    }
                }
            }
            sb.Remove(sb.Length - 1, 1);

            StatusValues.Get().Sensors = sb.ToString();
        }

        //public double GetTsmRealProfileTemp(int index)
        //{
        //    try
        //    {
        //        return Math.Round((double) uiDgvTsmRealSensorTemperatureView.Rows[0].Cells[index + 1].Value, 1);
        //    }
        //    catch
        //    {
        //        return 0d;
        //    }
        //}

        public double GetTsmRealProfileTemp(int index)
        {
            try
            {
                object v = uiDgvTsmRealSensorTemperatureView.Rows[0].Cells[index + 1].Value;
                double d = ToDoubleSafe(v);
                return Math.Round(d, 1);
            }
            catch
            {
                return 0d;
            }
        }

        private static double ToDoubleSafe(object value)
        {
            if (value == null || value == DBNull.Value) return 0d;

            // 이미 double이면 그대로
            if (value is double dd) return dd;

            // decimal/int/float 등 숫자 타입들
            if (value is IConvertible)
            {
                try
                {
                    // "40.0" 같은 문자열도 처리됨
                    return Convert.ToDouble(value, CultureInfo.InvariantCulture);
                }
                catch
                {
                    // fallthrough
                }
            }

            // 마지막 방어: 문자열로 파싱(로케일 이슈 대응)
            string s = value.ToString()?.Trim() ?? "";
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var r)) return r;
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out r)) return r;

            return 0d;
        }

        public ArrayList GetSensorValuesSamsung()
        {
            var useTwoChannel = _main.UiSettingPage.SensorControllerNumber == 2;
            var ret = new ArrayList();

            for (int i = 0; i < uiTcSensorDataView1.Items.Count; i++)
            {
                if (i != 1)
                {
                    for (int j = 1; j < uiTcSensorDataView1.Items[i].SubItems.Count; j++)
                    {
                        ret.Add(uiTcSensorDataView1.Items[i].SubItems[j].Text);
                    }

                    if (uiTcSensorDataView2.Visible)
                    {
                        for (int t = 1; t < uiTcSensorDataView2.Items[i].SubItems.Count; t++)
                        {
                            ret.Add(uiTcSensorDataView2.Items[t].SubItems[t].Text);
                        }
                    }
                }
            }

            return ret;
        }
        public ArrayList GetSensorValues()
        {
            var sensorCtrl2Enabled = _main.UiSettingPage.SensorControllerNumber == 2;
            var ret = new ArrayList();

            for (int i = 0; i < uiTcSensorDataView1.Items.Count; i++)
            {
                var list = new ArrayList();

                for (int j = 1; j < uiTcSensorDataView1.Items[i].SubItems.Count; j++)
                {
                    if (sensorCtrl2Enabled)
                    {
                        if (i != 1)
                        {
                            list.Add(uiTcSensorDataView1.Items[i].SubItems[j].Text);
                        }
                    }
                    else
                    {
                        list.Add(uiTcSensorDataView1.Items[i].SubItems[j].Text);
                    }
                }

                if (list.Count > 0)
                {
                    ret.Add(list);
                }
            }

            if (sensorCtrl2Enabled || _main.UiSettingPage.SensorNumber > 16)
            {
                for (int i = 0; i < uiTcSensorDataView2.Items.Count; i++)
                {
                    var list = new ArrayList();

                    for (int j = 1; j < uiTcSensorDataView2.Items[i].SubItems.Count; j++)
                    {
                        if (i != 1)
                        {
                            list.Add(uiTcSensorDataView2.Items[i].SubItems[j].Text);
                        }
                    }
                    if (list.Count > 0)
                    {
                        ret.Add(list);
                    }
                }
            }

            return ret;
        }

        protected override void OnClientSizeChanged(EventArgs e)
        {
            MoveToCenter();

            base.OnClientSizeChanged(e);
        }
        protected void PcbEnteredTimer_Tick(object sender, EventArgs e)
        {
            NotifyPcbEntered(false, 1);
            _pcbMovingTimer.Enabled = false;
        }
        protected void DataLoggingTimer_Tick(object sender, EventArgs e)
        {
            string data = "";
            int wireCount = _main.UiSettingPage.SensorControllerNumber;
            for (int i = 0; i < wireCount; i++)
            {
                data += GetSensorValue(i);
            }

            if (data.Length != 0)
            {
                string filename = MainForm.GetTCDataDirectory() + "\\" + DateTime.Today.ToString("yyyyMMdd") + "_" + _main.JobName + ".txt";

                try
                {
                    using (FileStream st = new FileStream(filename, FileMode.OpenOrCreate))
                    {
                        using (StreamReader r = new StreamReader(st, Encoding.Default))
                        {
                            using (StreamWriter writer = new StreamWriter(st, Encoding.Default))
                            {
                                string s = r.ReadToEnd();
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
            if (_main.UiProfileDataView != null && _main.UiSettingPage != null && !_main.UiProfileDataView.IsShowingEditDialog && !_main.UiProfileDataView.IsCalibrationing)
            {
                _main.UiProfileDataView.ShowProfileViewer(true, _main.UiSettingPage.IsAutoShowingProfileViewer);
            }
        }


        private void NotifyPcbTrackOut(bool trackout)
        {
            Debugs.Get.RTPM.Info($"notify pcb track out : {trackout}");
            if (trackout)
            {
                _main.UiProfileDataView.SaveSPC();
            }
        }

        private int GetPcbHalfLengthPassedTime()
        {
            int dist = _main.UiSettingPage.GetPcbSize() / 2;
            int time = (int)(6000 * dist / _main.UiRecipePage.GetConveyorSpeed());

            return time <= 500 ? 500 : time;
        }
        private double SetTableSubItemText(bool sensorCtrl2Enabled, int sensorCtrl1Index, int index, double value)
        {
            var sensorCtrl2Index = sensorCtrl1Index == 0 ? 1 : 0;
            var valueString = value.ToString();

            if (index / MAX_INDEX_COUNT_LIST_VIEW == 0 && uiTcSensorDataView1.Items.Count > sensorCtrl1Index)
            {
                var lvsi = uiTcSensorDataView1.Items[sensorCtrl1Index].SubItems[index + 1];

                if (lvsi != null)
                {
                    if (!lvsi.Text.Equals(valueString))
                    {
                        lvsi.Text = value.ToString();
                    }

                    if (sensorCtrl2Enabled)
                    {
                        var v1 = uiTcSensorDataView1.Items[sensorCtrl2Index].SubItems[index + 1].Text.ToDouble();
                        if (v1 == 0d) return -1d;

                        value += v1;
                        value = Math.Round(value / 2d, 1);

                        uiTcSensorDataView1.Items[2].SubItems[index + 1].Text = value.ToString();

                        return value;
                    }
                }
            }
            else
            {
                try
                {
                    if (uiTcSensorDataView2.Items[sensorCtrl1Index] != null && uiTcSensorDataView2.Items.Count > sensorCtrl1Index)
                    {
                        index = (index % MAX_INDEX_COUNT_LIST_VIEW);
                        var lvsi = uiTcSensorDataView2.Items[sensorCtrl1Index].SubItems[index + 1];

                        if (lvsi != null && !lvsi.Text.Equals(valueString))
                        {
                            lvsi.Text = valueString;
                        }

                        if (sensorCtrl2Enabled)
                        {
                            var v1 = uiTcSensorDataView2.Items[sensorCtrl2Index].SubItems[index + 1].Text.ToDouble();
                            if (v1 == 0d) return -1d;

                            value += v1;
                            value = Math.Round(value / 2d, 1);

                            uiTcSensorDataView2.Items[2].SubItems[index + 1].Text = value.ToString();

                            return value;
                        }
                    }
                }
                catch
                {
                }
            }
            return value;
        }
        private string GetSensorValue(int i)
        {
            string ret = DateTime.Now.ToString("yyy.MM.dd_HH:mm:ss") + "\t[" + (i + 1) + "]\t";
            int chCount = _main.UiSettingPage.SensorNumber;
            string v = "";
            for (int j = 0; j < chCount; j++)
            {
                int index = j % MAX_INDEX_COUNT_LIST_VIEW;
                v = "";
                if (j / MAX_INDEX_COUNT_LIST_VIEW == 0)
                {
                    try
                    {
                        v = uiTcSensorDataView1.Items[i].SubItems[index + 1].Text + ((j == chCount - 1) ? "" : "\t");
                    }
                    catch
                    {
                    }
                }
                else
                {
                    try
                    {
                        v = uiTcSensorDataView2.Items[i].SubItems[index + 1].Text + ((j == chCount - 1) ? "" : "\t");
                    }
                    catch
                    {
                    }
                }
                ret += v;
            }
            return ret + "\r\n";
        }


        private void InitializeDataLoggingTimer()
        {
            _dataLoggingTimer.Interval = _pref.SetDataSaveTime * 1000;
            _dataLoggingTimer.Enabled = true;
        }
        private void InitializePcbEnteredTimer()
        {
            _pcbMovingTimer = new Timer();
            _pcbMovingTimer.Tick += new EventHandler(PcbEnteredTimer_Tick);
        }
        private void InitializeTsmRealSensorDataDisplay()
        {
            uiDgvTsmRealSensorTemperatureView.Rows.Add();
            uiDgvTsmRealSensorTemperatureView.Rows[0].Frozen = true;
            uiDgvTsmRealSensorTemperatureView.Rows[0].Cells[0].Value = "Temp. ºC";

            for (int i = 1; i < uiDgvTsmRealSensorTemperatureView.ColumnCount; i++)
            {
                uiDgvTsmRealSensorTemperatureView.Rows[0].Cells[i].Value = 0d;
            }
        }
        private void InitializeTsmRealSensorDataDisplayEnabled()
        {
            if (_main.UiSettingPage.TsmRealSensorNumber > 0)
            {
                uiDgvTsmRealSensorTemperatureView.Visible = true;
                uiTsmRealSensorLabel.Visible = true;
                for (int i = 0; i < uiDgvTsmRealSensorTemperatureView.ColumnCount; i++)
                {
                    uiDgvTsmRealSensorTemperatureView.Columns[i].Visible = _main.UiSettingPage.TsmRealSensorNumber > i - 1;
                }
            }
            else
            {
                uiDgvTsmRealSensorTemperatureView.Visible = false;
                uiTsmRealSensorLabel.Visible = false;
            }
        }
        private void InitializeUiTcSensorDataView1()
        {
            uiTcSensorDataView1.Clear();

            var item1_1 = new ListViewItem( "[1]" );
            var item1_2 = new ListViewItem( "[2]" );
            var item1_3 = new ListViewItem( "Avg" );

            uiTcSensorDataView1.Columns.Add("Type", 10, HorizontalAlignment.Center);
            uiTcSensorDataView1.Columns[0].Width = 100;

            for (int i = 0; i < _countTcSensors && i < MAX_INDEX_COUNT_LIST_VIEW; i++)
            {
                uiTcSensorDataView1.Columns.Add($"CH{i + 1}", 60, HorizontalAlignment.Center);
                item1_1.SubItems.Add("0");
                item1_2.SubItems.Add("0");
                item1_3.SubItems.Add("0");
            }

            uiTcSensorDataView1.Items.Add(item1_1);

            if (_main.UiSettingPage.SensorControllerNumber == 2)
            {
                uiTcSensorDataView1.Items.Add(item1_2);
                uiTcSensorDataView1.Items.Add(item1_3);
            }

        }
        private void InitializeUiTcSensorDataView2()
        {
            uiTcSensorDataView2.Visible = _main.UiSettingPage.SensorNumber > 16;
            uiTcSensorDataView2.Clear();

            var item2_1 = new ListViewItem( "[1]" );
            var item2_2 = new ListViewItem( "[2]" );
            var item2_3 = new ListViewItem( "Avg" );

            uiTcSensorDataView2.Columns.Add("Type", 10, HorizontalAlignment.Center);
            uiTcSensorDataView2.Columns[0].Width = 100;

            for (int i = MAX_INDEX_COUNT_LIST_VIEW; i < _countTcSensors; i++)
            {
                uiTcSensorDataView2.Columns.Add($"CH{i + 1}", 60, HorizontalAlignment.Center);
                item2_1.SubItems.Add("0");
                item2_2.SubItems.Add("0");
                item2_3.SubItems.Add("0");
            }

            uiTcSensorDataView2.Items.Add(item2_1);

            if (_main.UiSettingPage.SensorControllerNumber == 2)
            {
                uiTcSensorDataView2.Items.Add(item2_2);
                uiTcSensorDataView2.Items.Add(item2_3);
            }
        }

        public void NotifyMmiLinked(bool connected)
        {
            if (uiMmiLinkDisplay != null)
            {
                uiMmiLinkDisplay.Text = connected ? "ON-Line" : "OFF-Line";
                uiMmiLinkDisplay.BackColor = connected ? Color.Green : Color.Red;

                _main.UiSettingPage.NotifyMmiLinkChanged(!connected);

                if (!_main.UiSettingPage.ExtraSensorPlcEnabeld && !connected)
                {
                    NotifyMmiSpeedReceived(false);
                }

                //Main.//rtpmLog.Info( $"[RTPM] MMI Link Connected : {connected}" );
            }
        }

        public void MmiLinker_ClientRead(string s)
        {
            try
            {
                this.BeginInvoke(new ProcessData(MmiLinker_DataReceived), new object[] { s });
            }
            catch
            {
            }
        }
        public void ExtraSensorPlcLinker_ReceiveSingleData(string s)
        {
            this.BeginInvoke(new ProcessTempSingleData(ExtraSensorPlcLinker_SingleDataReceived), new object[] { s });
        }


        private void ExtraSensorPlcLinker_SingleDataReceived(string message)
        {
            if (_main.UiSettingPage.ExtraSensorPlcEnabeld)
            {
                MmiLinker_DataReceived(message);
            }
        }

        public void TcSensorSerialPort_ErrorReceived(bool b)
        {
            AlertTc1CommunicationError(b);
            if (_main.GetOtherMain() != null)
            {
                _main.GetOtherMain().UiTcSensorDataView.AlertTc1CommunicationError(b);
            }
            if (_main.GetProgramType() == Program.SINGLE_PROGRAMS)
            {
                AlertTc2CommunicationError(b);
            }
        }
    }
}


