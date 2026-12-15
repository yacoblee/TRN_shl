using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace HanwhaPrecisionMachinery
{
    public class SV
    {
        private static readonly object _locker = new object();
        private static readonly string _filepath = @"Settings\HanwhaPrecisionMachinery.dat";
        private static SV _sv;

        public static SV Get
        {
            get
            {
                if (_sv == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _sv, _filepath);
                        if (_sv == null)
                            _sv = new SV();
                    }
                }
                return _sv;
            }
        }

        public static void Set()
        {
            if (_sv != null)
            {
                JSON.ToJsonFile(_sv, _filepath);
            }
        }

        // 사용자 설정
        public int Port { get; set; } = 45000;
        public LaneType Lane { get; set; }
        public bool IsTwin { get; set; }

        // 서버에서 수신 설정.
        public string ProtocolVersion { get; set; } = "1.0";
        
        public string SWVersion => System.Windows.Forms.Application.ProductVersion;
        
        public string ModelName { get; set; } = "TSM REFLOW";
        
        public int EqNo { get; set; }
        
        public string LotID { get; set; }
        
        public int ProjectRegNo { get; set; }

        public double BoardSizeX { get; set; }

        public double BoardSizeY { get; set; }

        public int PlanQty { get; set; }

    }

    public enum LaneType
    {
        Front = 1,
        Rear = 2,
    }

    public enum RunType
    {
        RUN,
        IDLE,
        STOP,
    }
}
