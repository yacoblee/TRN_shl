using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.opt.RMS
{
    public partial class SmsLinkerSettingDialog : Form
    {
        public event TEvent Apply;
        public event TEvent Restart;

        public SmsLinkerSettingDialog(int port)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

            uiAddressDisplay.Text = SocketReference.GetLocalIPAddress("SMS");
            uiPortText.Text = port.ToString();

            txtServerIP.Text = PREF.Get().SMS_ServerIP;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            uiPortText.Focus();
        }

        protected void OnApply(int port)
        {
            if(Apply == null) return;
            Apply(this, port);
        }

        private void uiApplyButton_Click(object sender, EventArgs e)
        {
            int port;
            if(int.TryParse(uiPortText.Text, out port))
            {
                PREF.Get().SMS_ServerIP = txtServerIP.Text;
                PREF.Set();
                OnApply(port);
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else
            {
                MessageBox.Show("The port number was incorrect. Please try again.", "MMS Preference", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void uiRestartButton_Click(object sender, EventArgs e)
        {
            Restart?.Invoke(this);
        }

    }
}
