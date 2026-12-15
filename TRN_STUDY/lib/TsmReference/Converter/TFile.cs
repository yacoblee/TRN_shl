using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace TsmReference
{
    public static class TFile
    {
        public static void Overwrite(Encoding encoding, string filepath, string data = "")
        {
            var dir = Path.GetDirectoryName(filepath);

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using (var fs = new FileStream(filepath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                using (var sw = new StreamWriter(fs, encoding))
                {
                    sw.Write(data);
                }
            }
        }

        public static void Append(Encoding encoding, string filepath, string data = "")
        {
            var dir = Path.GetDirectoryName(filepath);

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using (var fs = new FileStream(filepath, FileMode.Create | FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (var sw = new StreamWriter(fs, encoding))
                {
                    sw.Write(data);
                }
            }
        }

        public static void AppendLine(Encoding encoding, string filepath, string data = "")
        {
            var dir = Path.GetDirectoryName(filepath);

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using (var fs = new FileStream(filepath, FileMode.Create | FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                using (var sw = new StreamWriter(fs, encoding))
                {
                    sw.WriteLine(data);
                }
            }
        }

        public static void Read(Encoding encoding, string filepath, out string data)
        {
            using (var fs = new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (var sw = new StreamReader(fs, encoding))
                {
                    data = sw.ReadToEnd();
                }
            }
        }

        public static async Task<List<string>> ReadLinesAsync(string filePath)
        {
            var lines = new List<string>();

            using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (var sw = new StreamReader(fs, Encoding.UTF8))
                {
                    var line = "";
                    while ((line = await sw.ReadLineAsync()) != null)
                    {
                        lines.Add(line);
                    }
                }
            }

            return lines;
        }
        
        public static bool Delete(string filepath)
        {
            if (!System.IO.File.Exists(filepath))
                return false;

            System.IO.File.Delete(filepath);
            return true;
        }
    }
}
