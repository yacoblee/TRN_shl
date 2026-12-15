using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference
{
    public class Debugs
    {
        private static readonly object _locker = new object();
        private static Debugs _logs;

        public static Debugs Get
        {
            get
            {
                if (_logs == null)
                {
                    lock (_locker)
                    {
                        _logs = new Debugs();
                    }
                }
                return _logs;
            }
        }

        public static void ShowErrorMessage(Exception ex)
        {
            MessageBox.Show($"{ex.Message}\n\n{ex.StackTrace}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void ShowLogFile(string logFilePath)
        {
            try
            {
                Process.Start("baretail.exe", logFilePath);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        // Debug Log
        public NLogger5 MMI { get; set; } = new NLogger5("MMI", "MMI");
        public NLogger5 MMIException { get; set; } = new NLogger5("MMI", "Exception");
        public NLogger5 MMINotice { get; set; } = new NLogger5("MMI", "Notice");
        public NLogger5 OmronPLC1 { get; set; } = new NLogger5("MMI", "OmronPLC1");
        public NLogger5 TLocalSocket { get; set; } = new NLogger5("MMI", "TLocalSocket");
        public NLogger5 ReflowEventSender { get; set; } = new NLogger5("MMI", "ReflowEventSender");
        public NLogger5 ReflowEventReceiver { get; set; } = new NLogger5("MMI", "ReflowEventReceiver");
        public NLogger5 UpsSerialPort { get; set; } = new NLogger5("MMI", "UpsSerialPort");

        public NLogger5 RPMS { get; set; } = new NLogger5("RPMS", "RPMS");
        public NLogger5 RTPM { get; set; } = new NLogger5("RTPM", "RTPM");
        public NLogger5 RPPM { get; set; } = new NLogger5("RPPM", "RPPM");
        public NLogger5 RTSMSocket { get; set; } = new NLogger5("RTSM", "RTSMSocket");
        public NLogger5 SEWafer { get; set; } = new NLogger5("SEWafer", "SEWafer");
        public NLogger5 SeAvpCom { get; set; } = new NLogger5("SEAVP", "Communication");
        public NLogger5 PJ { get; set; } = new NLogger5("PJ", "PJ");
        public NLogger5 PJTrackInOut { get; set; } = new NLogger5("PJ", "PJTrackInOut");
        public NLogger5 SegClient { get; set; } = new NLogger5("SegClient", "SegClient");
        public NLogger5 SegClientSocket { get; set; } = new NLogger5("SegClient", "SegClientSocket");
        
        public NLogger5[] Duct { get; set; } =
        {
            new NLogger5("ExhaustDuctMonitor", "Duct1"),
            new NLogger5("ExhaustDuctMonitor", "Duct2"),
            new NLogger5("ExhaustDuctMonitor", "Duct3"),
            new NLogger5("ExhaustDuctMonitor", "Duct4"),
        };
        public NLogger5[] Flowrate { get; set; } =
        {
            new NLogger5("FlowrateMonitor", "Flowrate1"),
            new NLogger5("FlowrateMonitor", "Flowrate2"),
            new NLogger5("FlowrateMonitor", "Flowrate3"),
            new NLogger5("FlowrateMonitor", "Flowrate4"),
            new NLogger5("FlowrateMonitor", "Flowrate5"),
            new NLogger5("FlowrateMonitor", "Flowrate6"),
            new NLogger5("FlowrateMonitor", "Flowrate7"),
            new NLogger5("FlowrateMonitor", "Flowrate8"),
            new NLogger5("FlowrateMonitor", "Flowrate9"),
            new NLogger5("FlowrateMonitor", "Flowrate10"),
        };
        public NLogger5[] Regulator { get; set; } =
        {
            new NLogger5("RegulatorMonitor", "Regulator1"),
            new NLogger5("RegulatorMonitor", "Regulator2"),
            new NLogger5("RegulatorMonitor", "Regulator3"),
            new NLogger5("RegulatorMonitor", "Regulator4"),
            new NLogger5("RegulatorMonitor", "Regulator5"),
        };
        public NLogger5 LGEP { get; set; } = new NLogger5("LGEP", "LGEP");

        public NLogger5 LgitGm { get; set; } = new NLogger5("LGITGm_Main", "LGITGm_Main");
        public NLogger5 LgitGmLocal { get; set; } = new NLogger5("LGITGm_Local", "LGITGm_Local");
        public NLogger5 LgitGmBCR { get; set; } = new NLogger5("LGITGm_BCR", "LGITGm_BCR");
        public NLogger5 MCProtocol { get; set; } = new NLogger5("MitsubishiProtocol", "MCProtocol");

        public NLogger5 LGITGJ { get; set; } = new NLogger5("LGITGJ", "Main");

        public NLogger5 SKHICN2 { get; set; } = new NLogger5("SKH_ICN_2F_N70E103M", "Main");
        public NLogger5 SKHICN2Data { get; set; } = new NLogger5("SKH_ICN_2F_N70E103M", "Data");

        public NLogger5 TATA { get; set; } = new NLogger5("TATA", "Main");
        public NLogger5 TATAData { get; set; } = new NLogger5("TATA", "Data");

        public NLogger5 TsmStandardSecsGem { get; set; } = new NLogger5("TSM_SECS_GEM", "Main");
        public NLogger5 TsmStandardSecsGemData { get; set; } = new NLogger5("TSM_SECS_GEM", "Data");
        public NLogger5 DktSecsGem { get; set; } = new NLogger5("DKT_SECS_GEM", "Main");
    }
}
