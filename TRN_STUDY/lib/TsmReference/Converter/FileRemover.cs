using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Timers;
using System.IO;
using System.Threading.Tasks;

namespace TsmReference
{
    public class FileRemover
    {
        private Timer _timer;

        public int CheckCycleTime { get; set; } = 60000;

        public TimeSpan FileRetentionPeriod { get; set; } = TimeSpan.FromDays(90);

        public string RemovedDirectoryPath { get; set; }

        public FileRemover()
        {
            _timer = new Timer();
            _timer.Elapsed += Timer_Elapsed;
        }

        public void Dispose()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Elapsed -= Timer_Elapsed;
                _timer.Dispose();
                _timer = null;
            }

        }

        public void Start()
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Interval = CheckCycleTime;
                _timer.Start();
            }
        }

        public void Stop()
        {
            if (_timer != null)
            {
                _timer.Stop();
            }
        }

        private async void Timer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (string.IsNullOrEmpty(RemovedDirectoryPath))
                return;
            if (!Directory.Exists(RemovedDirectoryPath))
                return;

            await CheckDirectoryAndRemoveFiles();
        }

        private async Task CheckDirectoryAndRemoveFiles()
        {
            await Task.Factory.StartNew(() =>
            {
                try
                {
                    var now = DateTime.Now;
                    var directoryInfo = new DirectoryInfo(RemovedDirectoryPath);
                    var fileInfos = directoryInfo.GetFiles("*.*", SearchOption.AllDirectories);

                    // check the directory.
                    for (int i = 0; i < fileInfos?.Length; i++)
                    {
                        var diffTime = now - fileInfos[i].LastWriteTime;
                        // remove the file older than 90 days.
                        if (FileRetentionPeriod < diffTime)
                        {
                            if (fileInfos[i].Exists)
                            {
                                File.Delete(fileInfos[i].FullName);
                            }
                        }
                    }
                }
                catch (Exception)
                {

                }
            });
        }
    }
}
