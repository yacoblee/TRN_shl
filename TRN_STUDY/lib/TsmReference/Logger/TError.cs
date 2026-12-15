using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace TsmReference
{
    public static class TError
    {
        public static void WriteErrorLog(Exception ex)
        {
            var dirPath = @"C:\TSM\TsmLog\Error";
            if (!Directory.Exists(dirPath))
            {
                Directory.CreateDirectory(dirPath);
            }

            var date = $"{DateTime.Now:yyyy-MM-dd_HHmmss}";
            var fileName = Path.Combine(dirPath, $"{ex.Source}_{date}.log");
            var log = new StringBuilder();
            log?.AppendLine("----------------------------------------------------------------------");
            log?.AppendLine($"{ex.Message}");
            log?.AppendLine("======================================================================");
            log?.AppendLine($"{ex.StackTrace}");
            log?.AppendLine("----------------------------------------------------------------------");

            using (var fs = new FileStream(fileName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (var sw = new StreamWriter(fs, Encoding.UTF8))
                {
                    sw.WriteLine(log.ToString());
                }
            }
        }
    }
}
