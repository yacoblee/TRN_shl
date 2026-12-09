using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace HermesLib
{
    public partial class NotificationForm : Form
    {
        public string TimeStamp { set => lblTimeStamp.Text = value; }
        public string NotificationCode { set => lblNotificationCode.Text = value; }
        public string Severity { set => lblSeverity.Text = value; }
        public string Description { set => lblDescription.Text = value; }

        public NotificationForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
