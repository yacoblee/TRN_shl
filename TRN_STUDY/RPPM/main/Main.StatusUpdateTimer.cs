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
        private System.Threading.Timer _StatusUpdateTimer;

        private void StartStatusUpdateTimer()
        {
            StopStatusUpdateTimer();

            _StatusUpdateTimer = new System.Threading.Timer(_StatusUpdateTimer_Callback);
            _StatusUpdateTimer.Change(3000, 3000);
        }

        private void StopStatusUpdateTimer()
        {
            if (_StatusUpdateTimer != null)
            {
                _StatusUpdateTimer.Dispose();
                _StatusUpdateTimer = null;
            }
        }

        private void _StatusUpdateTimer_Callback(object state)
        {
            this.Invoke(new Action(() =>
            {
                this.SendSpecError(IsSpecOut);
            }));
        }
    }
}
