using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.SubPanel
{
    public partial class WorkingTimeMonitor : UserControl
    {
        public WorkingTimeMonitor()
        {
            InitializeComponent();
        }

        public void SetTotalTime( string s )
        {
            labelTotalTimeValue.Text = s + "h";
        }

        public string LabelText
        {
            get
            {
                return labeTotalTime.Text;
            }
            set
            {
                labeTotalTime.Text = value;
            }
        }
    }
}
