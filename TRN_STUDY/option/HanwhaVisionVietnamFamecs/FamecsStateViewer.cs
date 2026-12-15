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

namespace FamecsAutoCvwChange
{
    public partial class FamecsStateViewer : Form
    {
        public FamecsStateViewer()
        {
            InitializeComponent();

            Location = CFG.Get.StateViewLocation;

            lblComm.Text = CFG.Get.ReflowSide == ReflowSide.Front ? "NET (Front)" : "NET (Rear)";
            lblCvw.Text = CFG.Get.ReflowSide == ReflowSide.Front ? $"CVW (D10000) [0.0 mm]" : $"CVW (D10001) [0.0 mm]";
            lblReq.Text = CFG.Get.ReflowSide == ReflowSide.Front ? "R702 [REQ]" : "R802 [REQ]";
            lblAck.Text = CFG.Get.ReflowSide == ReflowSide.Front ? "R703 [ACK]" : "R803 [ACK]";
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            e.Cancel = true;
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);

            Location = this.GetLocationInMainMonitor();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            CFG.Get.StateViewLocation = Location;
            CFG.Set();
        }

        public void SetIP(string ip)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(()=>SetIP(ip)));
                return;
            }

            if (ip.IsNullOrEmpty())
                return;

            lblIp.Text = $"IP [{ip}]";
        }

        public void SetPort(int port)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetPort(port)));
                return;
            }

            if (port < 1)
            {
                return;
            }

            lblPort.Text = $"PORT [{port.ToString()}]";
        }

        public void SetCvw(double cvw)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetCvw(cvw)));
                return;
            }

            if (cvw < 0)
            {
                return;
            }

            lblCvw.Text = CFG.Get.ReflowSide == ReflowSide.Front ? $"CVW (D10000) [{cvw:0.0} mm]" : $"CVW (D10001) [{cvw:0.0} mm]";
        }

        public void SetComm(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetComm(on)));
                return;
            }

            lblComm.Text = CFG.Get.ReflowSide == ReflowSide.Front ? "NET (Front)" : "NET (Rear)";
            lblComm.BackColor = on ? Color.DarkGreen : Color.DarkRed;
        }

        public void SetReq(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetReq(on)));
                return;
            }

            lblReq.Text = CFG.Get.ReflowSide == ReflowSide.Front ? "R702 [REQ]" : "R802 [REQ]";
            lblReq.BackColor = on ? Color.DarkGreen : Color.DarkRed;
        }

        public void SetAck(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetAck(on)));
                return;
            }

            lblAck.Text = CFG.Get.ReflowSide == ReflowSide.Front ? "R703 [ACK]" : "R803 [ACK]";
            lblAck.BackColor = on ? Color.DarkGreen : Color.DarkRed;
        }
    }
}
