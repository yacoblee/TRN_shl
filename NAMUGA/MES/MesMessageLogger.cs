using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAMUGA.MES
{
    public static class MesMessageLogger
    {
        private static readonly object _lock = new object();

        public static void Write(string type, string message)
        {
            try
            {
                string date = DateTime.Now.ToString("yyyy-MM-dd");
                string hour = DateTime.Now.ToString("HH");

                string directory = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "Logs",
                    "Namuga",
                    date);

                Directory.CreateDirectory(directory);

                string filePath = Path.Combine(
                    directory,
                    $"NAMUGA_MES_{hour}.log");

                string log =
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{type}] {message}";

                lock (_lock)
                {
                    File.AppendAllText(
                        filePath,
                        log + Environment.NewLine,
                        Encoding.UTF8);
                }
            }
            catch
            {
                // 로그 저장 실패 때문에 MES 통신 자체가 중단되지 않도록 함
            }
        }
    }
}
