using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace SEMThailand
{
    public partial class UiForm_Setting : Form
    {
        public event TEvent Applied;

        public string NetworkAdapterName { get; set; }
        public bool UseMES { get; set; }
        public string IP { get; set; }
        public int PORT { get; set; }

        public UiForm_Setting()
        {
            InitializeComponent();
            TopMost = true;
        }

        protected override void OnShown( EventArgs e )
        {
            base.OnShown( e );

            uiNetworkAdapterName.Text = NetworkAdapterName;
            uiChk_UseMES.Checked = UseMES;
            uiTxt_IP.Text = IP;
            uiTxt_Port.Text = PORT.ToString();
        }

        private void uiBtns_OkCancel_Button1Clicked_1( object sender, EventArgs e )
        {
            NetworkAdapterName = uiNetworkAdapterName.Text;
            UseMES = uiChk_UseMES.Checked;
            IP = uiTxt_IP.Text;
            PORT = uiTxt_Port.Text.ToInt();

            Applied?.BeginInvoke( this, new object[] { NetworkAdapterName, UseMES, IP, PORT }, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void uiBtns_OkCancel_Button2Clicked( object sender, EventArgs e )
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void uiNetConn_Click( object sender, EventArgs e )
        {
            WinCmd.RunNetworkAdapterWindow();
        }
    }
}
