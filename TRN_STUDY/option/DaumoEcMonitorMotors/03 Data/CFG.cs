using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace DaumoEcMonitorMotors
{
    public class CFG
    {
        #region static
        private static readonly object _Locker = new object();
        private static readonly string _FilePath = @"Settings\DaumoCurrentSystemProtocol.cfg";
        private static CFG _Cfg;

        public static CFG Get
        {
            get
            {
                if (_Cfg == null)
                {
                    lock (_Locker)
                    {
                        JSON.FrJsonFile(out _Cfg, _FilePath);
                        if (_Cfg == null)
                        {
                            _Cfg = new CFG();
                        }
                    }
                }
                return _Cfg;
            }
        }

        public static void Set()
        {
            if (_Cfg != null)
            {
                JSON.ToJsonFile(_Cfg, _FilePath);
            }
        }
        #endregion

        public string IP { get; set; } = "127.0.0.1";
        public int Port { get; set; } = 5882;
        public int RequestCycle { get; set; } = 2;
        public int CountMotor { get; set; } = 22;
        public string[] NameMotors { get; set; } = new string[32];
    }
}
