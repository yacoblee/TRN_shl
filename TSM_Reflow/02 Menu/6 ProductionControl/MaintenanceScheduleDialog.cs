using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.ProductionControl
{
	public partial class MaintenanceScheduleDialog : Form
	{
		private Main main;

		public MaintenanceScheduleDialog(Main main)
		{
			InitializeComponent();

			this.main = main;
		}

		private void button11_Click(object sender, EventArgs e)
		{
			this.Close();
			this.Dispose();
		}
	}
}
