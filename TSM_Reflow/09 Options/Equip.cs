using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace TSM_Reflow.GEM
{
    public partial class Equip : Form
    {
        //class안에 추가부분 
        public GEM m_fGem;

        public struct DATA
        {
            public IntPtr dwData;
            public int cbData;
            [MarshalAs(UnmanagedType.LPStr)]
            public string lpData;
        };

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr FindWindow(string strClassName, string strWindowName);

        [DllImport("user32.dll")]
        public static extern int SendMessage(int hWnd, uint Msg, int wParam, ref DATA lParam);

        //For use with WM_COPYDATA and COPYDATASTRUCT
        [DllImport("User32.dll", EntryPoint = "PostMessage")]
        public static extern int PostMessage(int hWnd, int Msg, int wParam, ref DATA lParam);

        public const int SVID_SET = 9999;
        public const int CEID_EVENT_REPORT = 8888;
        public const int CEID_ALARM_OCCUR = 1007;
        public const int CEID_ALARM_RESET = 1008;

        public int hwnd = 0;

        public Equip(GEM m_fGem)
        {
            int hWnd = (int)FindWindow(null, "GEM"); // "TestSub1"은 SubForm Caption
            InitializeComponent();

            this.m_fGem = m_fGem;
        }

        private void btn1_Click(object sender, EventArgs e)
        {

            // Eq화면에서 svid와 svid's value를 가져와서 main에 window message로 값을 넘긴다.
            DATA cds;
            cds.dwData = (IntPtr)100;
            cds.cbData = 0;

            hwnd = (int)FindWindow(null, "SECS/GEM"); // "SECS/GEM"은 GEM OCX가 탑제된 Caption

            if (hwnd > 0)
            {
                int nNumber = 0;
                int.TryParse(textNumber.Text, out nNumber);

                cds.cbData = nNumber;
                cds.lpData = textValue.Text;
                // cbData : message를 통해서 보낼 SVID의 ID
                // lpData : message를 통해서 보낼 SVID의 Value

                SendMessage(hwnd, SVID_SET, nNumber, ref cds);
            }
        }

        private void btnEvent_Click(object sender, EventArgs e)
        {
            // Eq화면에서 svid와 svid's value를 가져와서 main에 window message로 값을 넘긴다.
            hwnd = (int)FindWindow(null, "SECS/GEM"); // "SECS/GEM"은 GEM OCX가 탑제된 Caption
            // Eq화면에서 svid와 svid's value를 가져와서 main에 window message로 값을 넘긴다.
            DATA cds;
            cds.dwData = (IntPtr)100;
            cds.cbData = 0;

            if (hwnd > 0)
            {
                cds.cbData = 0;
                cds.lpData = "";

                int nNumber = 0;
                int.TryParse(textCEID.Text, out nNumber);
                // cbData : message를 통해서 보낼 SVID의 ID
                // lpData : message를 통해서 보낼 SVID의 Value

                SendMessage(hwnd, CEID_EVENT_REPORT, nNumber, ref cds);
  
            }
        }

        private void btnALARMOCCUR_Click(object sender, EventArgs e)
        {
            // Eq화면에서 alarm id를 가져와서 main에 window message로 값을 넘긴다.
            hwnd = (int)FindWindow(null, "SECS/GEM"); // "SECS/GEM"은 GEM OCX가 탑제된 Caption
            // Eq화면에서 svid와 svid's value를 가져와서 main에 window message로 값을 넘긴다.
            DATA cds;
            cds.dwData = (IntPtr)100;
            cds.cbData = 0;

            if (hwnd > 0)
            {
                cds.cbData = 0;
                cds.lpData = "";

                int nNumber = 0;
                int.TryParse(textALID.Text, out nNumber);
                // cbData : message를 통해서 보낼 SVID의 ID
                // lpData : message를 통해서 보낼 SVID의 Value

                SendMessage(hwnd, CEID_ALARM_OCCUR, nNumber, ref cds);

            }
        }

        private void btnAlarmReset_Click(object sender, EventArgs e)
        {
            // Eq화면에서 alarm id를 가져와서 main에 window message로 값을 넘긴다.
            hwnd = (int)FindWindow(null, "SECS/GEM"); // "SECS/GEM"은 GEM OCX가 탑제된 Caption
            // Eq화면에서 svid와 svid's value를 가져와서 main에 window message로 값을 넘긴다.
            DATA cds;
            cds.dwData = (IntPtr)100;
            cds.cbData = 0;

            if (hwnd > 0)
            {
                cds.cbData = 0;
                cds.lpData = "";

                int nNumber = 0;
                int.TryParse(textALID.Text, out nNumber);
                // cbData : message를 통해서 보낼 SVID의 ID
                // lpData : message를 통해서 보낼 SVID의 Value

                SendMessage(hwnd, CEID_ALARM_RESET, nNumber, ref cds);

            }
        }
    }
}
