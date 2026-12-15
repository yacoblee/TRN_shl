using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RTPM
{
    public partial class MsgForm : Form
    {
        public string Caption
        {
            set { this.Text = value; }
        }

        public string Message
        {
            set { uiLbl_Message.Text = value; }
        }

        public MsgForm()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void uiBtn_Close_Click( object sender, EventArgs e )
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
