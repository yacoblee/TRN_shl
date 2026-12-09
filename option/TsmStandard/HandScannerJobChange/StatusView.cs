using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace TsmStandard.HandScannerJobChange
{
    public partial class StatusView : Form
    {
        public StatusView()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Location = HandScannerSV.Get.Location;
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);

            Location = this.GetLocationInMainMonitor();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            HandScannerSV.Get.Location = Location;
            HandScannerSV.Set();
        }

        public void SetStateOpen(bool open)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetStateOpen(open)));
                return;
            }

            lblConnect.Text = open ? "OPEN" : "CLOSE";
            lblConnect.BackColor = open ? Color.DarkGreen : Color.DarkRed;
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
