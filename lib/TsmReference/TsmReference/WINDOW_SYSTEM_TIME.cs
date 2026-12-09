using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace TsmReference
{
    public class WINDOW_SYSTEM_TIME
    {
        [StructLayoutAttribute( LayoutKind.Sequential )]
        public struct SYSTEMTIME
        {
            public ushort wYear;
            public ushort wMonth;
            public ushort wDayOfWeek;
            public ushort wDay;
            public ushort wHour;
            public ushort wMinute;
            public ushort wSecond;
            public ushort wMilliseconds;
        }

        [DllImport( "kernel32.dll" )]
        public static extern bool SetLocalTime( ref SYSTEMTIME time );

        public static bool SetSystemDateTime( DateTime dtNew )
        {
            bool bRtv = false;

            if( dtNew != DateTime.MinValue )
            {
                SYSTEMTIME st;

                st.wYear = (ushort)dtNew.Year;
                st.wMonth = (ushort)dtNew.Month;
                st.wDayOfWeek = (ushort)dtNew.DayOfWeek;    // Set명령일 경우 이 값은 무시된다.
                st.wDay = (ushort)dtNew.Day;
                st.wHour = (ushort)dtNew.Hour;
                st.wMinute = (ushort)dtNew.Minute;
                st.wSecond = (ushort)dtNew.Second;
                st.wMilliseconds = (ushort)dtNew.Millisecond;

                bRtv = SetLocalTime( ref st ); ;    // UTC+0 시간을 설정한다.
                // bRtv = YtnWin32.SetSystemTime(ref st);  // UTC + 표준시간대(대한민궁의 경우 UTC+9)를 설정한다.
            }

            return bRtv;
        }
    }
}
