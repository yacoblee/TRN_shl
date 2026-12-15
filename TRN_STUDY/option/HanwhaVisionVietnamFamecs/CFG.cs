using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace FamecsAutoCvwChange
{
    public class CFG
    {
        private static object Locker = new object();
        private static string FilePath = @"Settings\FamecsAutoCvwChange.cfg";
        private static CFG Data;

        public static CFG Get
        {
            get
            {
                if (Data == null)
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
            if (Data != null)
            {
                JSON.ToJsonFile(Data, FilePath);
            }
        }
        public int ID { get; set; } = 1;

        public KeyValuePair<string, int> IP { get; set; } = new KeyValuePair<string, int>("192.1.1.70", 60003);

        public Point StateViewLocation { get; set; } = new Point(0, 0);

        public ReflowSide ReflowSide { get; set; } = ReflowSide.Front;
    }

    public enum ReflowSide
    {
        Front,
        Rear,
    }
}
