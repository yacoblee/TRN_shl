using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

using TsmTCP.Standard;

namespace DaumoEcMonitorHeaters
{
    public partial class EcMonitorHeaters
    {
        //private NLogger6 _log = new NLogger6("Logs\\EcMonitor", "Heaters");

        private IRF _irf;

        private ToolStripMenuItem _MenuMain;
        private ToolStripMenuItem _MenuSetting;
        private ToolStripMenuItem _MenuLog;

        public List<Label> LblEcMonitorHeaters;

        private ActiveSocket_1vs1 _Socket;
        private System.Timers.Timer _RequestTimer;

        //public event TEvent<double[]> ElectricCurrentChanged;

        //protected virtual void OnElectricCurrentChanged(double[] values)
        //{
        //    ElectricCurrentChanged?.Invoke(this, values);
        //}


        public EcMonitorHeaters(IRF irf)
        {
            Logs.Get.EcMonitorHeater.Info("[CREATE]");

            _irf = irf;

            if (_MenuSetting == null)
            {
                _MenuSetting = new ToolStripMenuItem("Show Settings");
                _MenuSetting.Click += _MenuSetting_Click;

            }
            if (_MenuLog == null)
            {
                _MenuLog = new ToolStripMenuItem("Show Log");
                _MenuLog.Click += _MenuLog_Click;
            }
            if (_MenuMain == null)
            {
                _MenuMain = new ToolStripMenuItem("[EC Monitor Heaters]");
                _MenuMain.DropDownItems.Add(_MenuSetting);
                _MenuMain.DropDownItems.Add(_MenuLog);
            }

            _irf.AddMenu(_MenuMain);
        }

        public void Dispose()
        {
            StopSocket();

            if (_MenuMain != null)
            {
                _irf.RemoveMenu(_MenuMain);

                if (_MenuMain.DropDownItems.Contains(_MenuSetting))
                {
                    _MenuMain.DropDownItems.Remove(_MenuSetting);
                }
                if (_MenuMain.DropDownItems.Contains(_MenuLog))
                {
                    _MenuMain.DropDownItems.Remove(_MenuLog);
                }

                _MenuMain.Dispose();
                _MenuMain = null;
            }
            if (_MenuSetting != null)
            {
                _MenuSetting.Dispose();
                _MenuSetting = null;
            }
            if (_MenuLog != null)
            {
                _MenuLog.Dispose();
                _MenuLog = null;
            }

            //TEVENT.Unsubscribe(ref ElectricCurrentChanged);

            Logs.Get.EcMonitorHeater.Info("[DISPOSE]");
        }

        public void Start()
        {
            Logs.Get.EcMonitorHeater.Info("[START]");
            StartSocket(CFG.Get.IP, CFG.Get.Port);
        }

        private void _MenuLog_Click(object sender, EventArgs e)
        {
            Logs.Get.EcMonitorHeater.Info("[LOG CLICK]");
            var filePath = Logs.Get.EcMonitorHeater.GetLogFilePath();

            if (!filePath.FileExists())
            {
                MsgBox2.Show(_irf.MainForm, "TSM", "Log File is NOT exist.", "OK");
                return;
            }
            System.Diagnostics.Process.Start(@"C:\TSM\baretail.exe", $"\"{filePath}\"");
        }

        private void _MenuSetting_Click(object sender, EventArgs e)
        {
            Logs.Get.EcMonitorHeater.Info("[MENU CLICK]");
            var dlg = new SettingDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                HideLblEcMonitors();
                StartSocket(CFG.Get.IP, CFG.Get.Port);
            }
        }

        private void StartSocket(string ip, int port)
        {
            StopSocket();

            Logs.Get.EcMonitorHeater.Info("[START SOCKET]");

            _Socket = new ActiveSocket_1vs1();
            _Socket.Connected += _Socket_Connected;
            _Socket.MessageReceived += _Socket_MessageReceived;
            _Socket.MessageSent += _Socket_MessageSent;
            _Socket.ThrowException += _Socket_ThrowException;

            _Socket.IP = ip;
            _Socket.PORT = port;

            _Socket.Begin();
        }

        private void StopSocket()
        {
            StopRequestTimer();

            if (_Socket != null)
            {
                _Socket.Dispose();
                _Socket = null;
            }
            Logs.Get.EcMonitorHeater.Info("[STOP SOCKET]");
        }

        private void StartRequestTimer()
        {
            if (_RequestTimer == null)
            {
                _RequestTimer = new System.Timers.Timer();
                _RequestTimer.Interval = CFG.Get.RequestCycle * 1000;
                _RequestTimer.Elapsed += RequestTimer_Elapsed;
                _RequestTimer.Start();
            }
        }

        private void StopRequestTimer()
        {
            if (_RequestTimer != null)
            {
                _RequestTimer.Stop();
                _RequestTimer.Elapsed -= RequestTimer_Elapsed;
                _RequestTimer.Dispose();
                _RequestTimer = null;

            }
        }

        private void RequestTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            _Socket?.Send("REQ");
        }

        private void _Socket_Connected(object s, bool connected)
        {
            Logs.Get.EcMonitorHeater.Info($"Connected = {connected}");
            if (connected)
            {
                StartRequestTimer();
            }
            else
            {
                StopRequestTimer();
            }
        }

        private void _Socket_MessageReceived(object s, string data)
        {
            Logs.Get.EcMonitorHeater.Info($"[R] {data}");

            if (data.IsNullOrEmpty())
            {
                Logs.Get.EcMonitorHeater.Info("Received message is empty.");
                return;
            }

            try
            {
                var countHeater = CFG.Get.DataCount;
                var split = data.Split(' ').Select(x => x.ToDouble()).ToArray();
                if (split.Length % 2 != 0 || split.Length / 2 != countHeater)
                {
                    Logs.Get.EcMonitorHeater.Info($"Length of the received data is worng. [{split.Length}]");
                    return;
                }

                var ecs = new List<double>(CFG.Get.DataCount);
                var maxs = new List<double>(CFG.Get.DataCount);

                for (int i = 0; i < CFG.Get.DataCount; i++)
                {
                    var pv = split[2 * i];
                    var max = split[2 * i + 1];

                    if (PV.Get.ECs[i] != pv)
                    {
                        PV.Get.ECs[i] = pv;
                        UpdateData_EcMonitors(i, pv);
                    }
                    if (PV.Get.EcMaxs[i] != max)
                    {
                        PV.Get.EcMaxs[i] = max;
                    }

                    ecs.Add(pv);
                    maxs.Add(max);
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex.ToString());
            }
        }

        private void _Socket_MessageSent(object s, string data)
        {
            Logs.Get.EcMonitorHeater.Info($"[S] {data}");
        }

        private void _Socket_ThrowException(object s, Exception ex)
        {
            Logs.Get.EcMonitorHeater.Info($"[E] {ex.Message}");
        }

        public void InitialLblEcMonitors()
        {
            try
            {
                LblEcMonitorHeaters = new List<Label>(new Label[_irf.Pref2.CountAllZone]);
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void DisposeLblEcMonitors()
        {
            try
            {
                LblEcMonitorHeaters?.ForEach(x => x?.Dispose());
                LblEcMonitorHeaters = null;
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void LocateLblEcMonitors(int w11, int i)
        {
            try
            {
                LblEcMonitorHeaters[i].Location = new Point(LblEcMonitorHeaters[i].Location.X - w11, LblEcMonitorHeaters[i].Location.Y);
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void LocateEntryLblEcMonitors(Size size, Point point)
        {
            try
            {
                if (_irf.Pref2.CountEntryZone > 0 && _irf.Pref2.IndexEntryZone < LblEcMonitorHeaters?.Count)
                {
                    LblEcMonitorHeaters[_irf.Pref2.IndexEntryZone].Visible = CFG.Get.ShowUI;
                    LblEcMonitorHeaters[_irf.Pref2.IndexEntryZone].Font = new Font("맑은 고딕", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                    LblEcMonitorHeaters[_irf.Pref2.IndexEntryZone].Size = size;
                    LblEcMonitorHeaters[_irf.Pref2.IndexEntryZone].Location = point;
                    LblEcMonitorHeaters[_irf.Pref2.IndexEntryZone].Text = $"0 A";
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void LocateExitLblEcMonitors(Size size, Point point)
        {
            try
            {
                if (_irf.Pref2.CountExitZone > 0 && _irf.Pref2.IndexExitZone < LblEcMonitorHeaters?.Count)
                {
                    LblEcMonitorHeaters[_irf.Pref2.IndexExitZone].Visible = CFG.Get.ShowUI;
                    LblEcMonitorHeaters[_irf.Pref2.IndexExitZone].Font = new Font("맑은 고딕", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                    LblEcMonitorHeaters[_irf.Pref2.IndexExitZone].Size = size;
                    LblEcMonitorHeaters[_irf.Pref2.IndexExitZone].Location = point;
                    LblEcMonitorHeaters[_irf.Pref2.IndexExitZone].Text = $"0 A";
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void LocateHeatLblEcMonitors(int i, Size size, Point point)
        {
            try
            {
                var index = i / 2;
                var isTop = i % 2 == 0;

                if (i < _irf.Pref2.CountHeatZone && i < LblEcMonitorHeaters?.Count)
                {
                    if (isTop)
                    {
                        LblEcMonitorHeaters[index].Visible = CFG.Get.ShowUI;
                        LblEcMonitorHeaters[index].Font = new Font("Malgun Gothic", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                        LblEcMonitorHeaters[index].Size = size;
                        LblEcMonitorHeaters[index].Location = point;
                        LblEcMonitorHeaters[index].Text = $"0 A"; 
                    }
                    else
                    {
                        LblEcMonitorHeaters[_irf.Pref2.CountHeatTopZone + index].Visible = CFG.Get.ShowUI;
                        LblEcMonitorHeaters[_irf.Pref2.CountHeatTopZone + index].Font = new Font("Malgun Gothic", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                        LblEcMonitorHeaters[_irf.Pref2.CountHeatTopZone + index].Size = size;
                        LblEcMonitorHeaters[_irf.Pref2.CountHeatTopZone + index].Location = point;
                        LblEcMonitorHeaters[_irf.Pref2.CountHeatTopZone + index].Text = $"0 A";
                    }
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void LocateCoolLblEcMonitors(int i, Size size, Point point)
        {
            try
            {
                var k = _irf.Pref2.IndexCoolZone + i;
                if (_irf.Pref2.CountCoolZone > 0 && k < LblEcMonitorHeaters?.Count)
                {
                    LblEcMonitorHeaters[k].Visible = CFG.Get.ShowUI;
                    LblEcMonitorHeaters[k].Font = new Font("Malgun Gothic", 9f, FontStyle.Bold, GraphicsUnit.Point, 129);
                    LblEcMonitorHeaters[k].Size = size;
                    LblEcMonitorHeaters[k].Location = point;
                    LblEcMonitorHeaters[k].Text = $"0 A";
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void AddEntryLblEcMonitors()
        {
            try
            {
                if (_irf.Pref2.CountEntryZone > 0 && _irf.Pref2.IndexEntryZone < LblEcMonitorHeaters?.Count)
                {
                    LblEcMonitorHeaters[_irf.Pref2.IndexEntryZone] = new Label()
                    {
                        ForeColor = Color.Black,
                        BackColor = Color.LightSteelBlue,
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                    };
                    _irf.PnlMidBackgroundPanel.Controls.Add(LblEcMonitorHeaters[_irf.Pref2.IndexEntryZone]);
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void AddExitLblEcMonitors()
        {
            try
            {
                if (_irf.Pref2.CountExitZone > 0 && _irf.Pref2.IndexExitZone < LblEcMonitorHeaters?.Count)
                {
                    LblEcMonitorHeaters[_irf.Pref2.IndexExitZone] = new Label()
                    {
                        ForeColor = Color.Black,
                        BackColor = Color.LightSteelBlue,
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                    };
                    _irf.PnlTopHeaterMonitorPanel.Controls.Add(LblEcMonitorHeaters[_irf.Pref2.IndexExitZone]);
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void AddHeatLblEcMonitors(int i)
        {
            try
            {
                if (i < _irf.Pref2.CountHeatZone && i < LblEcMonitorHeaters?.Count)
                {
                    LblEcMonitorHeaters[i] = new Label()
                    {
                        ForeColor = Color.Black,
                        BackColor = Color.LightSteelBlue,
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                    };
                    if (i < _irf.Pref2.CountHeatTopZone)
                    {
                        _irf.PnlTopHeaterMonitorPanel.Controls.Add(LblEcMonitorHeaters[i]);
                    }
                    else
                    {
                        _irf.PnlBotHeaterMonitorPanel.Controls.Add(LblEcMonitorHeaters[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void AddCoolLblEcMonitors(int i)
        {
            try
            {
                var k = _irf.Pref2.IndexCoolZone + i;
                if (_irf.Pref2.CountCoolZone > 0 && k < LblEcMonitorHeaters?.Count)
                {
                    LblEcMonitorHeaters[k] = new Label()
                    {
                        ForeColor = Color.Black,
                        BackColor = Color.LightSteelBlue,
                        TextAlign = ContentAlignment.MiddleCenter,
                        BorderStyle = BorderStyle.FixedSingle,
                    };
                    _irf.PnlTopHeaterMonitorPanel.Controls.Add(LblEcMonitorHeaters[k]);
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }

        public void HideLblEcMonitors()
        {
            if (_irf.Pref2.UseEcMonitorHeaters)
            {
                try
                {
                    for (int i = 0; i < LblEcMonitorHeaters?.Count; i++)
                    {
                        LblEcMonitorHeaters[i].Visible = CFG.Get.ShowUI;
                    }
                }
                catch (Exception ex)
                {
                    Logs.Get.EcMonitorHeater.Error(ex);
                }
            }
        }

        public void UpdateData_EcMonitors(int idx, double value)
        {
            if (LblEcMonitorHeaters == null)
                return;

            try
            {
                if (idx < _irf.Pref2.CountHeatZone)
                {
                    LblEcMonitorHeaters[idx].Text = $"{value:0.0} A";
                }
                else if (_irf.Pref2.CountEntryZone > 0 && idx == _irf.Pref2.IndexEntryZone)
                {
                    LblEcMonitorHeaters[idx].Text = $"{value:0.0} A";
                }
                else if (_irf.Pref2.CountCoolZone > 0 && _irf.Pref2.IndexCoolZone <= idx && idx < _irf.Pref2.IndexCoolZone + _irf.Pref2.CountCoolZone)
                {
                    LblEcMonitorHeaters[idx].Text = $"{value:0.0} A";
                }
                else if (_irf.Pref2.CountExitZone > 0 && _irf.Pref2.IndexExitZone == idx)
                {
                    LblEcMonitorHeaters[idx].Text = $"{value:0.0} A";
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcMonitorHeater.Error(ex);
            }
        }
    }
}
