using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.CompilerServices;
using NLog;
using System.IO;

namespace TsmReference
{
    public class NLogger6
    {
        private string _dirName;
        private string _fileName;
        private NLog.Logger _Logger;

        public NLogger6(string dirName, string fileName)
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
            _Logger = new LogFactory().GetLogger("NLogger6");
            _Logger.Factory.Configuration.Variables.Add("dirName", dirName);
            _Logger.Factory.Configuration.Variables.Add("fileName", fileName);
            _Logger.Factory.ReconfigExistingLoggers();
        }

        public void Info(object log)
        {
            _Logger?.Info(log + "\r\n");
        }

        public void Info([CallerMemberName] string member = "")
        {
            _Logger?.Info($"{member}");
        }

        public void Error<T>(T err)
        {
            _Logger.Error(err + "\r\n");
        }

        public string GetLogFilePath()
        {
            return $@"Logs\{_dirName}\{_fileName}_{DateTime.Now:yyyy-MM-dd}.log";
        }

        public string GetLogDirPath()
        {
            return $@"Logs\{_dirName}";
        }
    }
}
