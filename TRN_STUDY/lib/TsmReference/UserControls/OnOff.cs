using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference.Properties;

namespace TsmReference.UserControls
{
    public partial class OnOff : UserControl
    {
        public OnOff()
        {
            InitializeComponent();

            pictureBox1.Image = Resources.OFF;
        }
        public void SetOnOff(bool on)
        {
            pictureBox1.Image = on ? Resources.ON : Resources.OFF;
        }

    }
}
