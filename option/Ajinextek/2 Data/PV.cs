using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace Ajinextek
{
    public class PV
    {
        private static readonly object locker = new object();

        private static PV data;

        public static PV Get
        {
            get
            {
                if (data == null)
                {
                    lock (locker)
                    {
                        data = new PV();
                    }
                }

                return data;
            }
        }

        public IPV Rf { get; set; }

        public string Barcode { get; set; }

        public REFLOW_MODE StatusMode => Rf.ReflowMode;

        public int TotalPower => (int)Rf.AccPower;// { get; set; }

        public int InstantPower => (int)Rf.CurPower;// { get; set; }

        public int TotalFlowrate => (int)Rf.AccFlow;// { get; set; }

        public int InstantFlowrate => (int)Rf.CurFlow;// { get; set; }

        public string AirUnit => Rf.AirUnit;// { get; set; }

        public int AirValue => (int)Rf.AirPv;

        public string AirType => Rf.AirMode;

        public int PcbIncount => Rf.PCbInCount;

        public int PcbOutcount => Rf.PcbOutCount;

        public int PCbStopTime => Rf.D286PcbStopErrorCheckTime;

        public int[] Bms => Rf.BmsPv.Select(x => (int)x).ToArray();// { get; set; } = new int[5];

        public int Cvs => (int)Rf.CvsPvConverted[0];// { get; set; }

        public int Cvw => (int)Rf.CvwPvs[0];// { get; set; }

        public int[] HeatersSV => Rf.TmpSv.Select(x => (int)x).ToArray();// { get; set; } = new int[32];

        public int[] HeatersPV => Rf.TmpPv.Select(x => (int)x).ToArray();// { get; set; } = new int[32];
    }
}
