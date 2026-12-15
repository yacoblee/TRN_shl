using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;

using TsmReference;

namespace SLSeongseoHermes
{
    public class CFG
    {
        private static object Locker = new object();
        private static string FilePath = @"Settings\SLSeongseoHermes.cfg";
        private static CFG Data;

        public static CFG Get
        {
            get
            {
                if(Data == null)
                {
                    lock (Locker)
                    {
                        JSON.FrJsonFile(out Data, FilePath);
                        if (Data == null)
                            Data = new CFG(); 
                    }
                }
                return Data;
            }
        }

        public static void Set()
        {
            if(Data != null)
            {
                JSON.ToJsonFile(Data, FilePath);
            }
        }

        public Point StateViewLocation { get; set; } = new Point(0, 0);
    }
}
