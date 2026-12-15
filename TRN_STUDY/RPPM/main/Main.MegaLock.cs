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
        bool _hasMegaLock = false;

        bool _isProgramLocking = false;

        protected override void WndProc(ref Message m)
        {
            UInt32 WM_DEVICECHANGE = 0x0219;

            // 락키를 제거하면 이 함수가 호출된다.
            if ((m.Msg == WM_DEVICECHANGE))
            {
                if (_hasMegaLock)
                {
                    bool isLockIDMatched = Program.Lock_Init_usb(0x8) != Program.Constants.MEGA_ID;

                    if (isLockIDMatched && !_isProgramLocking)
                    {
                        _isProgramLocking = true;

                        NMessageBox.Show("Lock not Found", "RPPM", NMessageBoxButtons.OK, MessageBoxIcon.Error);

                        isLockIDMatched = Program.Lock_Init_usb(0x8) != Program.Constants.MEGA_ID;

                        if (isLockIDMatched)
                        {
                            this.CloseAllDialog();
                            this.Close();
                            this.Dispose();
                        }
                        _isProgramLocking = false;
                    }
                }
            }

            base.WndProc(ref m);
        }

        private void InitializeMegaLockKey()
        {
            if (Program.Lock_Init_usb(0x8) == Program.Constants.MEGA_ID)
            {
                _hasMegaLock = true;
            }
            else
            {
                _hasMegaLock = false;
            }
        }
    }
}
