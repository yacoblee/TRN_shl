using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference
{
    public partial class PopupForm : Form
    {
        public PopupForm(string message)
        {
            InitializeComponent();

            StartPosition = FormStartPosition.CenterParent;

            uiLbl_MessageDisplay.Text = message;

            Show();
        }

        public PopupForm(Form parent)
        {
            InitializeComponent();

            StartPosition = FormStartPosition.Manual;
            Location = parent.GetCenterLocation(this);
        }

        public void ChangeMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ChangeMessage(message)));
                return;
            }

            uiLbl_MessageDisplay.Text = message;
        }
    }
}
