using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using NamkangControls;
using TSM_Reflow.Controls;
using System.IO;
using System.Text;
using TsmReference;

namespace TSM_Reflow
{
    static class Program
    {
        /// <summary>
        /// 해당 응용 프로그램의 주 진입점입니다.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            string proc = Process.GetCurrentProcess().ProcessName;
            Process[] processes = Process.GetProcessesByName(proc);
            if (processes.Length > 1)
            {
                MessageBox.Show("TSM Reflow Program is already running.", "Error", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool showRTPMs = Process.GetProcessesByName(NSocketUtils.TSM_RTPMS_NAME).Length > 0;
            bool showRPPMs = Process.GetProcessesByName(NSocketUtils.TSM_RPPMS_NAME).Length > 0;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Application.Run(new Main(new string[] { showRTPMs ? "1" : "0", showRPPMs ? "1" : "0" }));
            }
            catch (Exception ex)
            {
                Logs.ShowErrorMessage(ex);
                Debugs.Get.MMI.Error(ex);
                Debugs.Get.MMI.ShowLog();

                Process.GetCurrentProcess().Kill();
            }
        }
    }
}
