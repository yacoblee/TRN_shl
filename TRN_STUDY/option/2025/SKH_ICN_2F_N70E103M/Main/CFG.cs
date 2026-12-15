using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace SKH_ICN_2F_N70E103M
{
    public class CFG
    {
        private static readonly object _locker = new object();
        private static readonly string _filePath = @"Settings\SKH_ICN_2F_N70E103M\CFG.dat";
        private static CFG _dat;

        public static CFG Get
        {
            get
            {
                if (_dat == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _dat, _filePath);
                        if (_dat == null)
                        {
                            _dat = new CFG();
                        }
                    }
                }
                return _dat;
            }
        }
        public static void Set()
        {
            if (_dat != null)
            {
                JSON.ToJsonFile(_dat, _filePath);
            }
        }

        public IpPort EdgePcAddress { get; set; } = new IpPort()
        {
            IP = "192.168.10.2",
            Port = 44444,
        };

        public string EqpId { get; set; } = "Reflow";

        public int TimeoutCountOfRequest05 { get; set; } = 20;

        public bool PassWhenOffline { get; set; } = false;

        public bool PassiveMode { get; set; } = true;

        public int DeviceID { get; set; } = 0;

        public string IP { get; set; } = "127.0.0.1";

        public int Port { get; set; } = 5000;

        /// <summary>
        /// message reply timeout
        /// </summary>
        public int T3 { get; set; } = 45;

        /// <summary>
        /// separate timeout. 연결 실패나 끊김이 발생한 경우 재접속을 시도하기에 앞서 대기하는 시간.
        /// </summary>
        public int T5 { get; set; } = 10;

        /// <summary>
        /// control timeout. select.req혹은 linktest.req 등이 있는데, 이에 대한 응답의 타임아웃 시간.
        /// </summary>
        public int T6 { get; set; } = 5;

        /// <summary>
        /// not selected timeout. Tcp socket connection 후 selected 상태로 되기까지 허용된 시간.
        /// </summary>
        public int T7 { get; set; } = 10;

        /// <summary>
        /// SECS-I의 T1과 대응되는 것으로 char 간의 전송 허용 시간 입니다.
        /// </summary>
        public int T8 { get; set; } = 5;

        /// <summary>
        /// 짝수 응답이 없을 시 재시도하는 횟수.
        /// </summary>
        public int RetryCount { get; set; } = 3;

        // linktest.req와 linktest.res가 오고 가는 주기.
        public int LinkTestInterval { get; set; } = 60;

        public string ModelName { get; set; } = "Reflow";

        public string SoftRev { get; set; } = "V2.4";

        public string BackupDirPath { get; set; } = @"C:\TSM\TSM_Reflow\JobBackup";

        /// <summary>
        /// | 0 : set 12 digits format. yyMMddHHmmss
        /// | 1 : set 16 digits format. yyyyMMddHHmmssff
        /// </summary>
        public int TimeFormat { get; set; } = 1;

    }
}
