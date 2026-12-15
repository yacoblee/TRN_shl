using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TScanner
{
    public class CFG
    {
        #region static
        private static readonly object locker = new object();
        private static readonly string filepath = @"Settings\TScanner.cfg";
        private static CFG ini;

        public static CFG Get
        {
            get
            {
                if (ini == null)
                {
                    lock (locker)
                    {
                        JSON.FrJsonFile(out ini, filepath);
                        if (ini == null)
                        {
                            ini = new CFG();
                        }
                    }
                }
                return ini;
            }
        }
        public static void Set()
        {
            if (ini != null)
            {
                JSON.ToJsonFile(ini, filepath);
            }
        }
        #endregion

    }
}
