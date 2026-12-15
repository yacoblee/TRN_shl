using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.CompilerServices;
using NLog;

namespace TsmReference
{
    public class NLogger5
    {
        public bool Enabled { get; set; } = true;

        private Logger _Logger;
        private string _dirName;
        private string _fileName;

        public NLogger5(string dirName, string fileName)
        {
            _dirName = dirName;
            _fileName = fileName;
            AddAppender(dirName, fileName);
        }
        public void Dispose()
        {
            if (_Logger != null)
            {
                _Logger?.Factory?.Flush();
                _Logger?.Factory?.Dispose();
                _Logger = null;
            }
        }
        private void AddAppender(string dirName, string fileName)
        {
            _Logger = new LogFactory().GetLogger("NLogger5");
            _Logger.Factory.Configuration.Variables.Add("dirName", dirName);
            _Logger.Factory.Configuration.Variables.Add("fileName", fileName);
            _Logger.Factory.ReconfigExistingLoggers();
        }
        public void Info(object log = null, [CallerMemberName] string name = "")
        {
            if (!Enabled)
            {
                return;
            }
            if (log == null)
            {
                _Logger?.Info($"[{name.PadRight(30)}]");
            }
            else
            {
                _Logger?.Info($"[{name.PadRight(30)}] {log}");
            }
        }
        public void Error(Exception ex, [CallerMemberName] string name = "")
        {
            _Logger?.Error($"[{name.PadRight(30)}] {ex.Message}\r\n{ex.StackTrace}");
        }
        public void Error(object msg, [CallerMemberName] string name = "")
        {
            _Logger?.Error($"[{name.PadRight(30)}] {msg}");
        }
        public string GetDirPath()
        {
            var now = DateTime.Now;
            return $"Logs\\Debugs\\{now:yyyy-MM-dd}\\{_fileName}";
        }
        public string GetFilePath()
        {
            var now = DateTime.Now;
            
            return $"Logs\\Debugs\\{now:yyyy-MM-dd}\\{_dirName}\\{_fileName}_{now:HH}.log";
        }
        public void ShowLog()
        {
            var filePath = GetFilePath();
            if (!System.IO.File.Exists(filePath))
            {
                return;
            }

            if (!System.IO.File.Exists("baretail.exe"))
            {
                System.Diagnostics.Process.Start(filePath);
                return;
            }
            System.Diagnostics.Process.Start("baretail.exe", filePath);
        }
    }
}
