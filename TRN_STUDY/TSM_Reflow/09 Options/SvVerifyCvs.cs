using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using TsmReference;

namespace TSM_Reflow
{
    public class SvVerifyCvs
    {
        private static object Locker = new object();
        private static string FilePath = @"Settings\SvVerifyCvs.cfg";
        private static SvVerifyCvs Data;

        public static SvVerifyCvs Get
        {
            get
            {
                if (Data == null)
                {
                    lock (Locker)
                    {
                        JSON.FrJsonFile(out Data, FilePath);
                        if (Data == null)
                            Data = new SvVerifyCvs();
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

        public Point ViewLocation { get; set; } = new Point(0, 0);
    }
}
