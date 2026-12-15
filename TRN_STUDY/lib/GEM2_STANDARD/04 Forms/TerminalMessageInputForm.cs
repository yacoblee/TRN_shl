using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GEM2_STANDARD
{
    public partial class TerminalMessageInputForm : Form
    {
        public string Message => txtMessage.Text;

        public TerminalMessageInputForm()
        {
            InitializeComponent();
        }
    }
}
