using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.IO;

namespace TsmReference
{
    public partial class RealTimeLogViewer : UserControl
    {
        public bool RealTimeMonitoring { get; set; } = true;

        private string _currentLogFilePath;
        public string CurrentLogFilePath
        {
            get => _currentLogFilePath; 
            set
            {
                if(_currentLogFilePath != value)
                {
                    _currentLogFilePath = value;
                    
                    StartThread();
                }
            }
        }

        public string InitialLogDirPath { get; set; } = @"C:\TSM";

        private Thread _realTimeMonitoringThread;

        public RealTimeLogViewer()
        {
            InitializeComponent();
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
            Invoke(new Action(() => txtLogView?.ResetText()));

            var fileName = _currentLogFilePath;
            if (File.Exists(fileName))
            {
                using (var sr = new StreamReader(new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)))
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
                            Invoke(new Action(() => txtLogView?.AppendText($"{line}\r\n")));
                        }
                        Invoke(new Action(() => txtLogView?.ScrollToCaret()));

                        //update the last max offset
                        lastMaxOffset = sr.BaseStream.Position;
                    }
                }

            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            var dir = InitialLogDirPath;
            var dlg = GetOpenFileDialog(dir);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (_currentLogFilePath != dlg.FileName)
                {
                    _currentLogFilePath = dlg.FileName;

                    StartThread();

                    txtLogPath.Text = dlg.FileName;
                }
            }
        }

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
    }
}
