using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace LgitClient
{
    public class LotInfoListSv
    {
        private static readonly object _Locker = new object();
        private static readonly string _FilePath = @"Settings\LotInfoList.sv";
        private static LotInfoListSv _sv;

        public static LotInfoListSv Get
        {
            get
            {
                if (_sv == null)
                {
                    lock (_Locker)
                    {
                        JSON.FrJsonFile(out _sv, _FilePath);
                    }
                }
                return _sv;
            }
        }

        public static void Set()
        {
            if (_sv != null)
            {
                lock (_Locker)
                {
                    JSON.ToJsonFile(_sv, _FilePath);
                }
            }
        }

        /// <summary>
        /// 관리되는 모든 Lot 정보 리스트.
        /// </summary>
        public Dictionary<string, LotInfo> LotList { get; set; } = new Dictionary<string, LotInfo>();
    }
}
