using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace LgitClient._06_BCR_250520.CoMSBCR
{
    public partial class ComsBcrStateViewer : Form
    {
        public ComsBcrStateViewer()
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

        public void SetR3760_BCD(string bcd)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetR3760_BCD(bcd)));
                return;
            }

            LblR3760Bcd.Text = bcd;
        }
        
        public void SetR3780(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetR3780(on)));
                return;
            }

            LblR3780.BackColor = on ? Color.LimeGreen : Color.LightCoral;
        }
        
        public void SetR3785(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetR3785(on)));
                return;
            }

            LblR3785.BackColor = on ? Color.LimeGreen : Color.LightCoral;
        }
        
        public void SetR3790(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetR3790(on)));
                return;
            }

            LblR3790.BackColor = on ? Color.LimeGreen : Color.LightCoral;
        }
        
        public void SetR3795(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetR3795(on)));
                return;
            }

            LblR3795.BackColor = on ? Color.LimeGreen : Color.LightCoral;
        }

        public void SetSMEMA(bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetSMEMA(on)));
                return;
            }

            LblSmema.BackColor = on ? Color.LimeGreen : Color.LightCoral;
        }
    }
}
