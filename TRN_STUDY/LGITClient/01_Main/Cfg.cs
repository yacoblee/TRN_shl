using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace LgitClient
{
    public class Cfg
    {
        private readonly static string _filePath = @"Settings\Configuration.dat";
        private readonly static object _locker = new object();
        private static Cfg _cfg;

        public static Cfg Get
        {
            get
            {
                if (_cfg == null)
                {
                    lock (_locker)
                    {
                        JSON.FrJsonFile(out _cfg, _filePath);
                        if (_cfg == null)
                        {
                            _cfg = new Cfg();
                        }
                    }
                }

                return _cfg;
            }
        }
        public static void Set()
        {
            if (_cfg != null)
            {
                JSON.ToJsonFile(_cfg, _filePath);
            }
        }


        public bool PassiveMode { get; set; } = true;

        public int DeviceID { get; set; } = 0;

        public string PsIP { get; set; } = "127.0.0.1";

        public int PsPort { get; set; } = 7000;

        // 260615 jdh
        public string FsIP { get; set; } = "127.0.0.1";
        public int FsPort { get; set; } = 20001;
        public bool IsFsConnection { get; set; } = false;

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

        // 260709 jdh
        public string EqpId { get; set; } = "EQPID";

        public string ModelName { get; set; } = "Reflow";

        public string SoftRev { get; set; } = "V2.4";

        public string BackupDirPath { get; set; } = @"C:\TSM\TSM_Reflow\JobBackup";

        /// <summary>
        /// 관리되는 모든 Lot 정보 리스트.
        /// </summary>
        //public Dictionary<string, LotInfo> CurrentLotListAll { get; set; } = new Dictionary<string, LotInfo>();

        #region EC List
        /// <summary>
        /// | 초
        /// </summary>
        public string EcEstablishTimeout { get; set; } = "10";

        /// <summary>
        /// | 초
        /// </summary>
        public string EcHeartBeatRate { get; set; } = "60";

        /// <summary>
        /// | default comm state
        /// | 1 : Disabled
        /// | 3 : Enabled/Not Communicating
        /// | 5 : Enabled/Communicating
        /// </summary>
        public string EcCommState { get; set; } = "5";

        /// <summary>
        /// | default control state
        /// | 1 : Equipment Offline
        /// | 2 : Attempt Online
        /// | 3 : Host Offline
        /// | 4 : Online Local
        /// | 5 : Online Remote
        /// </summary>
        public string EcControlState { get; set; } = "5";

        // 260706 jdh
        public string EcDefaultOfflineSubstate { get; set; } = "1";

        /// <summary>
        /// | default offline state
        /// | 1 = Equipment Offline
        /// | 3 = Host Offline
        /// </summary>
        public string EcOfflineState { get; set; } = "1";

        /// <summary>
        /// | 0 : set 12 digits format
        /// | 1 : set 16 digits format
        /// </summary>
        public string EcTimeFormat { get; set; } = "1";

        /// <summary>
        /// | 4 : Local
        /// | 5 : Remote
        /// </summary>
        public string EcOnlineState { get; set; } = "5";

        /// <summary>
        /// | 초
        /// </summary>
        public string EcConversationTimeout { get; set; } = "60";

        /// <summary>
        /// | 비사용
        /// </summary>
        public string EquipmentID { get; set; } = "";

        public string EquipmentName_1 { get; set; } = "";

        #endregion

        //public Dictionary<string, string> ChangeUploadList { get; set; }

        public BCRTYPE BcrType { get; set; } = BCRTYPE.EUNIL;
        public LINE Line { get; set; } = LINE.L8_9_10;

        //public Dictionary<string, string>  PPUploadDownloadParameterListSetting;

    }


}
