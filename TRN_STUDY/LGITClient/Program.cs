using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace LgitClient
{
    static class Program
    {
        /// <summary>
        /// 해당 애플리케이션의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                var processes = Process.GetProcessesByName("LgitClient");

                for (int i = 0; i < processes?.Length - 1; i++)
                {
                    processes[i].Kill();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"프로세스 강제 종료 중 오류 발생: {ex.Message}");
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Application.Run(new Main());
            }
            catch (Exception ex)
            {
                var dirPath = $@"C:\Log\{DateTime.Now:yyyy-MM-dd}\";
                if (!System.IO.Directory.Exists(dirPath))
                    System.IO.Directory.CreateDirectory(dirPath);
                var message = $"{ex.Message}\r\n{ex.Source}\r\n{ex.StackTrace}\r\n";
                System.IO.File.AppendAllText(dirPath + $"Error.log", message);

                var msg = new System.Text.StringBuilder();
                msg.AppendLine(ex.Message);
                msg.AppendLine($"\"{dirPath}\" 폴더를 CS 엔지니어에게 전달하여 점검 진행 바랍니다.");
                msg.AppendLine($"확인 버튼을 누르면 프로그램이 종료 됩니다. 재시작 바랍니다.");
                MessageBox.Show(msg.ToString(), "TSM Reflow", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Process.GetCurrentProcess().Kill();
            }
        }
    }
}
