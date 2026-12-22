using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hermes_test
{
    public partial class Form1 : Form
    {
        // bwdstatus fwdstatus messtatus


        public Form1()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e) // BWD client
        {
            
            bwdstatus.BackColor = Color.GreenYellow;
        }

        private void button2_Click(object sender, EventArgs e) // FWD server 
        {
            fwdstatus.BackColor = Color.GreenYellow;
        }

        private void button1_Click(object sender, EventArgs e) // MES server 
        {
            messtatus.BackColor = Color.GreenYellow;
        }
    }
}
