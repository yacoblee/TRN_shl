using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using TsmReference;
using System.Threading;
using System.Runtime.Remoting.Messaging;

namespace TSMClientForSEG
{
    /// <summary>
    /// 열기 버튼으로 로그를 불러올 수 있다.
    /// 실시간 체크 박스를 체크하면 실시간으로 로그를 갱신하여 보여준다.
    /// </summary>
    public partial class LogVeiw : UserControl
    {
        //private NLogger6 _log;
        public event TEvent<string> NotifyMessage;

        private void OnNotifyMessage(string message)
        {
            NotifyMessage?.BeginInvoke(this, message, new AsyncCallback(NotifyMessageCallback), null);
        }
        private void NotifyMessageCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private string _currentLogFilePath;

        private Thread _realTimeMonitoringThread;

        // public 

        public LogVeiw()
        {
            InitializeComponent();

            Dock = DockStyle.Fill;

            _currentLogFilePath = Logs.Get.SEGClient.GetLogFilePath();// Path.Combine(@"Logs\SEGClient", $"SEGClient_{DateTime.Now:yyyy-MM-dd}.log");
            txtLogFilePath.Text = _currentLogFilePath;

            //_log = new NLogger6("Logs\\SEGClient", "SEGClient");
            Logs.Get.SEGClient.Info("[START]");
            
        }

        public void WriteLog(string content)
        {
            Logs.Get.SEGClient.Info(content);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            StartThread();
        }

        // private 

        private void BtnOpenLogFile_Click(object sender, EventArgs e)
        {
            var dir = "Logs\\SEGClient";
            var dlg = GetOpenFileDialog(dir);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (_currentLogFilePath != dlg.FileName)
                {
                    _currentLogFilePath = dlg.FileName;
                    txtLogFilePath.Text = dlg.FileName;
                    OnNotifyMessage($"로그 파일을 열었습니다. [{dlg.FileName}]");

                    StartThread();
                }
            }
        }

        //private string GetCurrentLogDirectory()
        //{
        //    return Path.Combine(Directory.GetCurrentDirectory(), "Logs");
        //}

        private OpenFileDialog GetOpenFileDialog(string logDir)
        {
            if (!Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
            }

            var dialog = new OpenFileDialog();
            if (!string.IsNullOrEmpty(logDir))
            {
                dialog.InitialDirectory = logDir;
            }

            dialog.CheckPathExists = true;
            dialog.ShowReadOnly = false;
            dialog.ReadOnlyChecked = true;
            dialog.CheckFileExists = false;
            dialog.Filter = "Log (*.Log)|*.Log";
            dialog.ValidateNames = false;

            return dialog;
        }

        private void StartThread()
        {
            _realTimeMonitoringThread?.Abort();
            _realTimeMonitoringThread = null;


            if (_realTimeMonitoringThread == null)
            {
                _realTimeMonitoringThread = new Thread(new ThreadStart(ReadDataRealTime));
                _realTimeMonitoringThread.IsBackground = true;
                _realTimeMonitoringThread.Start();
            }
        }

        private void ReadDataRealTime()
        {
            Invoke(new Action(() => rtbLogView?.ResetText()));

            var fileName = _currentLogFilePath;
            if (File.Exists(fileName))
            {
                using (var sr = new StreamReader(new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), Encoding.UTF8))
                {
                    //start at the end of the file
                    long lastMaxOffset = 0;

                    while (true)
                    {
                        System.Threading.Thread.Sleep(100);

                        //if the file size has not changed, idle
                        if (sr.BaseStream.Length == lastMaxOffset)
                            continue;

                        //seek to the last max offset
                        sr.BaseStream.Seek(lastMaxOffset, SeekOrigin.Begin);

                        //read out of the file until the EOF
                        string line = "";
                        while ((line = sr.ReadLine()) != null)
                        {
                            if (string.IsNullOrEmpty(line))
                                continue;
                            Invoke(new Action(() => rtbLogView?.AppendText($"{line}\r\n")));
                        }
                        Invoke(new Action(() => rtbLogView?.ScrollToCaret()));

                        //update the last max offset
                        lastMaxOffset = sr.BaseStream.Position;
                    }
                }

            }
        }

    }
}
