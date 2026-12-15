using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;
using System.Windows.Forms;

namespace LgitClient
{
    public class LocationCfg
    {
        private static readonly object _Locker = new object();
        private static readonly string _FilePath = @"Settings\Location.cfg";

        private static LocationCfg _LocationCfg;

        public static LocationCfg Get
        {
            get
            {
                if (_LocationCfg == null)
                {
                    lock (_Locker)
                    {
                        JSON.FrJsonFile(out _LocationCfg, _FilePath);
                    }
                }
                return _LocationCfg;
            }
        }

        public static void Set()
        {
            if (_LocationCfg != null)
            {
                JSON.ToJsonFile(_LocationCfg, _FilePath);
            }
        }

        public Point MainViewLocation { get; set; } = new Point(0, 0);
        public FormWindowState MainViewMaximized { get; set; } = FormWindowState.Normal;
        public Size MainViewSize { get; set; } = new Size(1400, 900);

        public Point BCRStateViewLocation { get; set; } = new Point(0, 0);
    }
}
