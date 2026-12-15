using DaumoEcMonitorMotors.Dialog;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

using TsmTCP.Standard;


namespace DaumoEcMonitorMotors
{
    public class EcMonitorMotors
    {
        //private NLogger6 _log = new NLogger6("Logs\\EcMonitor", "Motors");

        private IRF _irf;

        private ToolStripMenuItem _MenuMain;
        private ToolStripMenuItem _MenuSetting;
        private ToolStripMenuItem _MenuLog;

        private ViewStatus _statusViewer;

        private ActiveSocket_1vs1 _Socket;

        private System.Timers.Timer _RequestTimer;

        public EcMonitorMotors(IRF irf)
        {
            Logs.Get.EcMonitorMotor.Info("[CREATE]");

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
                _MenuMain = new ToolStripMenuItem("[EC Monitor Motors]");
                _MenuMain.DropDownItems.Add(_MenuSetting);
                _MenuMain.DropDownItems.Add(_MenuLog);
            }

            _irf.AddMenu(_MenuMain);

            _statusViewer = new ViewStatus();
            _irf.AddEcMotorMonitor(_statusViewer);
        }
        public void Dispose()
        {
            CFG.Set();

            StopSocket();

            if (_statusViewer != null)
            {
                _irf.RemoveEcMotorMonitor(_statusViewer);

                _statusViewer.SaveItemNames();
                _statusViewer.Dispose();
                _statusViewer = null;
            }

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

            Logs.Get.EcMonitorMotor.Info("[DISPOSE]");
        }
        public void Start()
        {
            Logs.Get.EcMonitorMotor.Info("[START]");
            StartSocket(CFG.Get.IP, CFG.Get.Port);
        }


        private void _MenuLog_Click(object sender, EventArgs e)
        {
            Logs.Get.EcMonitorMotor.Info("[LOG CLICK]");
            var filePath = Logs.Get.EcMonitorMotor.GetLogFilePath();

            if (!filePath.FileExists())
            {
                MsgBox2.Show(_irf.MainForm, "TSM", "Log File is NOT exist.", "OK");
                return;
            }
            System.Diagnostics.Process.Start(@"C:\TSM\baretail.exe", $"\"{filePath}\"");
        }
        private void _MenuSetting_Click(object sender, EventArgs e)
        {
            Logs.Get.EcMonitorMotor.Info("[MENU CLICK]");
            var dlg = new SettingDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                _statusViewer?.SetDataCount(CFG.Get.CountMotor);

                StartSocket(CFG.Get.IP, CFG.Get.Port);
            }
        }
        
        
        private void StartSocket(string ip, int port)
        {
            StopSocket();


            Logs.Get.EcMonitorMotor.Info("[START SOCKET]");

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
            Logs.Get.EcMonitorMotor.Info("[STOP SOCKET]");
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
            Logs.Get.EcMonitorMotor.Info($"Connected = {connected}");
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
            Logs.Get.EcMonitorMotor.Info($"[R] {data}");

            if (data.IsNullOrEmpty())
            {
                Logs.Get.EcMonitorMotor.Info("Received message is empty.");
                return;
            }

            try
            {
                var countHeater = CFG.Get.CountMotor;
                var split = data.Split(' ').Select(x => x.ToDouble()).ToArray();
                if (split.Length % 2 != 0 || split.Length / 2 != countHeater)
                {
                    Logs.Get.EcMonitorMotor.Info($"Length of the received data is worng. [{split.Length}]");
                    return;
                }
                var ecs = new List<double>(CFG.Get.CountMotor);
                var maxs = new List<double>(CFG.Get.CountMotor);


                for (int i = 0; i < CFG.Get.CountMotor; i++)
                {
                    var pv = split[2 * i];
                    var max = split[2 * i + 1];

                    if (PV.Get.ECs[i] != pv)
                    {
                        PV.Get.ECs[i] = pv;
                        _statusViewer?.SetValue(i, pv);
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
                Logs.Get.EcMonitorMotor.Error(ex.ToString());
            }
        }
        private void _Socket_MessageSent(object s, string data)
        {
            Logs.Get.EcMonitorMotor.Info($"Message was Sent. \n{data}");
        }
        private void _Socket_ThrowException(object s, Exception ex)
        {
            Logs.Get.EcMonitorMotor.Info($"Message was received. \n{ex.Message}");
        }
    }
}
