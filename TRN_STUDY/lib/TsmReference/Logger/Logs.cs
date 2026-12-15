using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference
{
    public class Logs
    {
        private static readonly object _locker = new object();
        private static Logs _logs;

        public static Logs Get
        {
            get
            {
                if (_logs == null)
                {
                    lock (_locker)
                    {
                        _logs = new Logs();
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

        public NLogger6[] HermesFwds { get; set; } =
        {
            new NLogger6("Hermes", "HermesFwd1"),
            new NLogger6("Hermes", "HermesFwd2"),
        };
        
        public NLogger6[] HermesBwds { get; set; } =
        {
            new NLogger6("Hermes", "HermesBwd1"),
            new NLogger6("Hermes", "HermesBwd2"),
        };
        
        public NLogger6[] HermesFwdErrors { get; set; } =
        {
            new NLogger6("Hermes", "HermesFwdError1"),
            new NLogger6("Hermes", "HermesFwdError2"),
        };
        
        public NLogger6[] HermesBwdErrors { get; set; } =
        {
            new NLogger6("Hermes", "HermesBwdError1"),
            new NLogger6("Hermes", "HermesBwdError2"),
        };
        
        public NLogger6 HermesSupervisory { get; set; } = new NLogger6("Hermes", "HermesSupervisory");
        
        public NLogger6 LgitClientTerminalAndOpcall { get; set; } = new NLogger6("LGITClient", "TerminalAndOpcallLog");
        
        public NLogger6 SEGClient { get; set; } = new NLogger6("SEGClient", "SEGClient");
        
        public NLogger6 LGEPyeongTaek { get; set; } = new NLogger6("LGEPyeongTaek", "LGEPyeongTaek");
        
        public NLogger6 JLTech { get; set; } = new NLogger6("JLTech", "JLTech");
        
        public  NLogger6 HanwhaPM { get; set; } = new NLogger6("HanwhaPM", "HanwhaPM");
        
        public NLogger6 HandScannerJobChange { get; set; } = new NLogger6("HandScannerJobChange", "HandScannerJobChange");
        
        public NLogger6 FamecsAutoCvwChange { get; set; } = new NLogger6("FamecsAutoCvwChange", "FamecsAutoCvwChange");
        
        public NLogger6 EcMonitorMotor { get; set; } = new NLogger6("EcMonitor", "Motors");
        
        public NLogger6 EcMonitorHeater { get; set; } = new NLogger6("EcMonitor", "Heaters");
        
        public NLogger6 Ajinextek { get; set; } = new NLogger6("Ajinextek", "AjinextekLog");
        
        public NLogger6 Bomare { get; set; } = new NLogger6("Bomare", "Bomare");

        public NLogger6 STD_TSM { get; set; } = new NLogger6("STD_TSM", "STD_TSM");

        public NLogger6 OmronPort2 { get; set; } = new NLogger6("OmronPort2", "OmronPort2");
        
        public NLogger6 StdBcdSys { get; set; } = new NLogger6("StdBcdSys", "StdBcdSys");
        
        public NLogger6 EcocapMx { get; set; } = new NLogger6("EcocapMx", "EcocapMx");

        public NLogger6[] DuctPvs { get; set; } = 
        {
            new NLogger6("ExhaustDuctMonitor", "DuctPv1"),
            new NLogger6("ExhaustDuctMonitor", "DuctPv2"),
            new NLogger6("ExhaustDuctMonitor", "DuctPv3"),
            new NLogger6("ExhaustDuctMonitor", "DuctPv4"),
        };

        public NLogger6[] FlowratePvs { get; set; } =
        {
            new NLogger6("FlowrateMonitor", "FlowratePv1"),
            new NLogger6("FlowrateMonitor", "FlowratePv2"),
            new NLogger6("FlowrateMonitor", "FlowratePv3"),
            new NLogger6("FlowrateMonitor", "FlowratePv4"),
            new NLogger6("FlowrateMonitor", "FlowratePv5"),
            new NLogger6("FlowrateMonitor", "FlowratePv6"),
            new NLogger6("FlowrateMonitor", "FlowratePv7"),
            new NLogger6("FlowrateMonitor", "FlowratePv8"),
            new NLogger6("FlowrateMonitor", "FlowratePv9"),
            new NLogger6("FlowrateMonitor", "FlowratePv10"),
        };

        public NLogger6[] RegulatorPvs { get; set; } =
        {
            new NLogger6("RegulatorMonitor", "RegulatorPv1"),
            new NLogger6("RegulatorMonitor", "RegulatorPv2"),
            new NLogger6("RegulatorMonitor", "RegulatorPv3"),
            new NLogger6("RegulatorMonitor", "RegulatorPv4"),
            new NLogger6("RegulatorMonitor", "RegulatorPv5"),
        };

        public NLogger6 HanYangSC { get; set; } = new NLogger6("HanYangSC", "HanYangSC");

        public NLogger6 SeAvp { get; set; } = new NLogger6("SamsungCheonan", "PlpAvp");

        public NLogger6 SKHIC { get; set; } = new NLogger6("SKHIC", "Main");

    }
}
