using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using NamkangControls;
using System.Runtime.InteropServices;
using System.IO;
using RPPM.Language;
using System.Collections;
using RPPM.Controls;
using TsmReference;

namespace RPPM
{
    public partial class Main
    {
        //public NLogger<Main> RppmLogger = NLogger<Main>.GetLogger("RPPM\\Main");

        public static string PATH_PPM_DATA = Path.GetDirectoryName( Application.ExecutablePath ) + "\\PPM data\\";

        [DllImport( "user32.dll" )]
        private static extern IntPtr GetSystemMenu( IntPtr hWnd, bool bRevert );

        [DllImport( "user32.dll" )]
        private static extern int EnableMenuItem( IntPtr hMenu, int wIDEnableItem, int wEnable );

        public const string LANGUAGE_INI_VERSION = "1.0.0.2";

        private const int SC_CLOSE = 0xF060;

        private const int MF_ENABLED = 0x0;

        private const int MF_GRAYED = 0x1;

        private const int MF_DISABLED = 0x2;
    }
}
