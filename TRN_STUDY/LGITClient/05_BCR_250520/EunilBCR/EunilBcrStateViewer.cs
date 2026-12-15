using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LgitClient
{
    public partial class EunilBcrStateViewer : Form
    {
        public EunilBcrStateViewer()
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

            LblConnected.BackColor = connected ? Color.LimeGreen : Color.LightCoral;
        }

        public void SetTrigger_X1400(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetTrigger_X1400(on)));
                return;
            }

            LblTrigger.BackColor = on ? Color.LimeGreen : Color.LightCoral;
        }

        public void SetSmema_Y601(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetSmema_Y601(on)));
                return;
            }

            LblSmema.BackColor = on ? Color.LimeGreen : Color.LightCoral;
        }

        public void SetBCD(string bcd)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetBCD(bcd)));
                return;
            }

            LblBcd.Text = bcd;
        }
    }
}
