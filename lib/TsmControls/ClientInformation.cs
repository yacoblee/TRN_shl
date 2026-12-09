using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmControls
{
	public partial class ClientInformation : UserControl
	{
		public ClientInformation()
		{
			InitializeComponent();
		}

		public string GroupName { set { groupBox1.Text = value; } }
		public string Stat { set { lblStat.Text = value; } }
		public string IP 
        { 
            set { lblIp.Text = value; }
            get { return lblIp.Text; }
        }
		public string Port { set { lblPort.Text = value; } }
	}
}
