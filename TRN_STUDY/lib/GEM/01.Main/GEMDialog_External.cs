using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;

namespace HSMS
{
    partial class GEMDialog
    {
        [DllImport( "user32.dll" )]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);

        [DllImport( "user32.dll" )]
        private static extern int EnableMenuItem(IntPtr hMenu, int wIDEnableItem, int wEnable);

        [DllImport( "kernel32.dll" )]
        private static extern int GetPrivateProfileString(String section, String key, String def, StringBuilder retVal, int size, String filePath);
        public String GetIniValue(String Section, String Key, String iniPath) {
            StringBuilder temp = new StringBuilder( 255 );
            int i = GetPrivateProfileString( Section, Key, "", temp, 255, iniPath );
            return temp.ToString();
        }

        [DllImport( "kernel32.dll" )]
        private static extern long WritePrivateProfileString(String section, String key, String val, String filePath);
        public void SetIniValue(String Section, String Key, String Value, String iniPath) {
            WritePrivateProfileString( Section, Key, Value, iniPath );
        }

        [DllImport( "user32.dll", CharSet = CharSet.Auto )]
        public static extern IntPtr FindWindow(string strClassName, string strWindowName);

        public struct _DATA
        {
            public IntPtr dwData;
            public int cbData;
            [MarshalAs( UnmanagedType.LPStr )]
            public string lpData;
        }

        [DllImport( "user32.dll" )]
        public static extern int SendMessage(int hWnd, uint Msg, int wParam, ref _DATA lParam);

        //For use with WM_COPYDATA and COPYDATASTRUCT
        [DllImport( "User32.dll", EntryPoint = "PostMessage" )]
        public static extern int PostMessage(int hWnd, int Msg, int wParam, ref _DATA lParam);
    }
}
