using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.opt.TMS
{
    public partial class MobileSettingDialog : Form
    {
        public event TEvent<int> Apply;
        public event TEvent Restart;

        public MobileSettingDialog( int port )
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterScreen;

            uiReflowIpAddressDisplay.Text = SocketReference.GetLocalIPAddress("SMS");
            uiPortText.Text = port.ToString();
        }

        protected override void OnShown( EventArgs e )
        {
            base.OnShown( e );
            uiPortText.Focus();
        }

        protected void OnApply( int port )
        {
            Apply?.Invoke( this, port );
        }

        private void uiApplyButton_Click( object sender, EventArgs e )
        {
            int port;
            if( int.TryParse( uiPortText.Text, out port ) )
            {
                OnApply( port );
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else
            {
                MessageBox.Show( "The port number was incorrect. Please try again.", "MMS Preference", MessageBoxButtons.OK, MessageBoxIcon.Warning );
            }
        }

        private void uiDisconnectButton_Click( object sender, EventArgs e )
        {
            Restart?.Invoke( this );
            this.Close();
        }
    }
}
