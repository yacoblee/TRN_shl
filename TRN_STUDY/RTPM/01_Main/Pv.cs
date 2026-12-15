using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace RTPM
{
    public class Pv
    {
        private static object _locker = new object();

        private static Pv _pv;

        public static Pv Get
        {
            get
            {
                if(_pv == null)
                {
                    lock (_locker)
                    {
                        _pv = new Pv();
                    }
                }

                return _pv;
            }
        }
        // KIC Profiler X5는 공식 사양 기준 최대 12개 TC 채널을 지원한다.
        /// <summary>
        /// 온도 프로파일을 저장하고 표시할 수 있는 최대 채널 수입니다.
        /// </summary>
        public const int CHANNEL_COUNT = 16;
        public const int SECTION_COUNT = 6;

        public List<double>[] TcTempValues { get; set; } = new List<double>[CHANNEL_COUNT];

        public const int SECT1 = 0;
        public const int SECT2 = 1;
        public const int SECT3 = 2;
        public const int SECT4 = 3;
        public const int SECT5 = 4;
        public const int SECT6 = 5;
    }
}
