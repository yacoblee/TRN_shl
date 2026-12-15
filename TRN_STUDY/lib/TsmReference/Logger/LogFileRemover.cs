using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public class LogFileRemover
    {
        private readonly string removeDirPath;
        private readonly int retentionDays;

        private Task removeTask;
        private System.Timers.Timer oneDayTimer;

        public LogFileRemover(string removeDirPath, int retentionDays = 30)
        {
            this.removeDirPath = removeDirPath;
            this.retentionDays = retentionDays;

            oneDayTimer = new System.Timers.Timer();

            oneDayTimer.AutoReset = true;
            oneDayTimer.Interval = 24 * 60 * 60 * 1000;
            oneDayTimer.Elapsed += OneDayTimer_Elapsed;

            oneDayTimer.Enabled = true;

            removeTask = Task.Factory.StartNew(() => RemoveLog());
        }

        public void Dispose()
        {
            if (oneDayTimer != null)
            {
                oneDayTimer.Enabled = false;

                oneDayTimer.Dispose();
                oneDayTimer = null;
            }

            if (removeTask != null)
            {
                removeTask.Dispose();
                removeTask = null;
            }
        }

        private void OneDayTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (removeTask != null)
            {
                removeTask.Dispose();
                removeTask = null;
            }

            removeTask = Task.Factory.StartNew(() => RemoveLog());
        }

        public void RemoveLog()
        {
            try
            {
                if (!Directory.Exists(removeDirPath))
                    return;

                // 파일 삭제.
                var now = DateTime.Now;
                var filePaths = Directory.GetFiles(removeDirPath, "*.*", SearchOption.AllDirectories);
                for (int i = 0; i < filePaths?.Length; i++)
                {
                    if (!File.Exists(filePaths[i]))
                        continue;

                    var createionDate = File.GetCreationTime(filePaths[i]);
                    var writeDate = File.GetLastWriteTime(filePaths[i]);

                    if ((now - createionDate).TotalDays >= retentionDays || (now - writeDate).TotalDays >= retentionDays)
                    {
                        File.Delete(filePaths[i]);
                    }
                }

                // 빈 폴더 삭제.
                var dirs = Directory.GetDirectories(removeDirPath, "*", SearchOption.AllDirectories);
                foreach (var dir in dirs)
                {
                    if (Directory.Exists(dir) && !Directory.GetFiles(dir, "*", SearchOption.AllDirectories).Any())
                    {
                        Directory.Delete(dir, true);
                    }
                }
            }
            catch (Exception ex)
            {
                TError.WriteErrorLog(ex);
            }
        }
    }
}
