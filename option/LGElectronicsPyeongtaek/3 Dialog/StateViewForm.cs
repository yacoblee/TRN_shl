using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LGEPyeongTaek._3_Dialog
{
    public partial class StateViewForm : Form
    {
        public StateViewForm()
        {
            InitializeComponent();
        }

        public void SetComState(bool connected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(()=>SetComState(connected)));
                return;
            }
            if (connected)
            {
                lblComState.Text = "연결 성공";
                lblComState.BackColor = Color.ForestGreen;
            }
            else
            {
                lblComState.Text = "연결 실패";
                lblComState.BackColor = Color.Maroon;
            }
        }

        public void SetMessage(string message, Color background)
        {
            lblMessage.Text = message;
            lblMessage.BackColor = background;
        }
    }
}
