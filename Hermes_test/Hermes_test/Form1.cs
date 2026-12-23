using Hermes_test.Network;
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
        private HermesServerBase _server;

        public Form1()
        {
            InitializeComponent();
            _server.OnLog += msg => AppendLog(meslog, msg);
        }



        public void AppendLog(TextBox box, string message)
        {
            if (box.InvokeRequired) {
                box.Invoke(new Action(() => AppendLog(box, message) ));
            
            }

            box.AppendText(message);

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



        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _server.Stop();
            base.OnFormClosing(e);
        }


    }
}
