using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using NamkangControls;
using RPPM.Controls;
using System.Runtime.InteropServices;
using System.IO;
using System.Text;

namespace RPPM
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>

        [STAThread]
        static void Main(string[] args)
        {
            try
            {
                if (Lock_Init_usb(0x8) == Constants.MEGA_ID)
                {
                    string proc = Process.GetCurrentProcess().ProcessName;
                    Process[] processes = Process.GetProcessesByName(proc);
                    if(processes.Length > 1)
                    {
                        NMessageBox.Show("RPPM Program is already running.", "Error", NMessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    bool showMMI = Process.GetProcessesByName(NSocketUtils.TSM_REFLOW_NAME).Length > 0;

                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    Application.Run(new Main(new string[] { showMMI ? "1" : "0" }));
                }
                else
                {
                    MessageBox.Show("The RPPM lock key don't exist. Please, Insert RPPM Lock Key.");
                }
            }
            catch(Exception ex)
            {
                var dirPath = $@"C:\TSM\TsmLog\{DateTime.Now:yyyy-MM-dd}\";
                if (!System.IO.Directory.Exists(dirPath))
                    System.IO.Directory.CreateDirectory(dirPath);
                var message = $"{ex.Message}\r\n{ex.Source}\r\n{ex.StackTrace}\r\n";
                System.IO.File.AppendAllText(dirPath + $"Error.log", message);

                var msg = new System.Text.StringBuilder();
                msg.AppendLine(ex.Message);
                msg.AppendLine($"\"{dirPath}\" 폴더를 CS 엔지니어에게 전달하여 점검 진행 바랍니다.");
                msg.AppendLine($"확인 버튼을 누르면 프로그램이 종료 됩니다. 재시작 바랍니다.");
                MessageBox.Show(msg.ToString(), "TSM Reflow", MessageBoxButtons.OK, MessageBoxIcon.Error);

                System.Diagnostics.Process.GetCurrentProcess().Kill();
            }
        }


        //======================================================
        [DllImport("mega.85C6.dll")]
        public static extern int lockinitusb(int op1);

        public class Constants
        {
            //public static readonly int MEGA_ID = 0x9590;
            public static readonly int MEGA_ID = 0x85C6;
        }

        public static int Lock_Init_usb(int op1)
        {
            int en_val = 1;
            int ad_val = 14;
            int Result;

            op1 = (op1 + ad_val) * en_val;
            try
            {
                Result = lockinitusb(op1);
                return (Result / en_val - ad_val);
            }
            catch(Exception ex)
            {
                return 0;
            }
        }

        //===============================================================
    }
}
