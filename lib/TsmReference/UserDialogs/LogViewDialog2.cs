using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace TsmReference.UserDialogs
{
    public partial class LogViewDialog2 : Form
    {
        private NLogger5 logger = new NLogger5("Error", "Error");
        private string _logFilePath;
        private string _logDirPath;
        private Thread _realTimeMonitoringThread;
        private bool cancelFlag;

        public LogViewDialog2(string currentLogFilePath)
        {
            InitializeComponent();

            if (!currentLogFilePath.IsNullOrEmpty())
            {
                _logFilePath = currentLogFilePath;
                _logDirPath = Path.GetDirectoryName(currentLogFilePath);
            }
            StartNewThread();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            DisposeThread();
        }

        private void DisposeThread()
        {
            try
            {
                if (_realTimeMonitoringThread != null)
                {
                    cancelFlag = false;
                    _realTimeMonitoringThread.Interrupt();
                    _realTimeMonitoringThread = null;
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }

        private void StartNewThread()
        {
            DisposeThread();

            if (_realTimeMonitoringThread == null)
            {
                _realTimeMonitoringThread = new Thread(new ThreadStart(ReadDataRealTime));
                _realTimeMonitoringThread.Start();
            }
        }

        private void ReadDataRealTime()
        {
            try
            {
                Invoke(new Action(() => richTextBox1?.ResetText()));

                var fileName = _logFilePath;
                if (File.Exists(fileName))
                {
                    using (var sr = new StreamReader(new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite), Encoding.Default))
                    {
                        //start at the end of the file
                        long lastMaxOffset = 0;

                        cancelFlag = true;
                        while (cancelFlag)
                        {
                            Thread.Sleep(100);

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
                                Invoke(new Action(() => richTextBox1?.AppendText($"{line} \r\n")));
                            }
                            Invoke(new Action(() => richTextBox1?.ScrollToCaret()));

                            //update the last max offset
                            lastMaxOffset = sr.BaseStream.Position;
                        }
                    }
                }
                else
                {
                    MessageBox.Show($"[{_logFilePath}] This file does not exist.");
                }
            }
            catch (Exception ex)
            {
                logger.Error(ex);
            }
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            var dir = _logDirPath;
            var dlg = GetOpenFileDialog(dir);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (_logFilePath != dlg.FileName)
                {
                    _logFilePath = dlg.FileName;
                    this.Text = dlg.FileName;

                    StartNewThread();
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
