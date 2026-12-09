using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;

namespace TSM_Reflow.SSMC
{
    public partial class SSMCDialog : Form
    {
        private Main main;


        public SSMCDialog(Main main)
        {
            this.main = main;
            InitializeComponent();

            notifyToView();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            buttonOK.Text = main.GetModelChangeServer().IsServerOpen() ? Langs.CLOSE : Langs.START;
        }
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            notifyToView();
            buttonOK.Text = main.GetModelChangeServer().IsServerOpen() ? Langs.CLOSE : Langs.START;
            buttonSMEMADefault.Text = "SMEMA " + Langs.ALARM_LELVEL_SETUP_DEFALUT;
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    apply();
                    return true;
                }
                if (keyData == (Keys.Escape))
                {
                    this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    //Main.ShowHelp(0);
                }
            }
            return ret;
        }

        private void notifyToView()
        {
            IPHostEntry host = Dns.GetHostEntry(Dns.GetHostName());
            string hostIP = string.Empty;
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    hostIP = ip.ToString();
                }
            }

            textSSMCIPAddress.Text = hostIP;
            textSSMCPort.Text = Convert.ToString(PREF.Get().SetSSMCPort);
        }
        private void apply()
        {
            PREF.Get().SetSSMCPort = textSSMCPort.GetIntValue();
            main.SSMC_Initialize();

            if (main.GetModelChangeServer().IsServerOpen())
            {
                buttonOK.Text = Langs.CLOSE;
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
                //main.SetWaitingDialogAndShow(false);
            }
            else
            {
                buttonOK.Text = Langs.START;
                //main.SetWaitingDialogAndShow(true);
            }
        }
        private void close()
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            apply();
        }
        private void buttonSMEMADefault_Click(object sender, EventArgs e)
        {
            main.SSMC_ResetSmema();
        }
    }
}
