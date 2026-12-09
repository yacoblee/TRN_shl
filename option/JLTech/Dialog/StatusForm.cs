using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using static Microsoft.WindowsAPICodePack.Shell.PropertySystem.SystemProperties.System;

namespace JLTech.Dialog
{
    public partial class StatusForm : Form
    {
        public StatusForm()
        {
            InitializeComponent();
        }

        public void SetConnected(bool connected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetConnected(connected)));
                return;
            }

            lblConnected.BackColor = connected ? Color.DarkGreen : Color.DarkRed;
            lblConnected.Text = connected ? "CONNECTED" : "DISCONNECTED";
        }

        public void SetBarcode(string barcode)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetBarcode(barcode)));
                return;
            }

            lblBarcode.Text = barcode;
        }
    }
}
