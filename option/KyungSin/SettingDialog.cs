using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using TsmReference;

namespace KyungSin
{
    public partial class SettingDialog : Form
    {
        public SettingDialog()
        {
            InitializeComponent();

            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.TopMost = true;

            uiChk_BarcodeUsed.Checked = SV.Get().BarcodeUsed;
            uiChk_LogUsed.Checked = SV.Get().InputLogUsed;

            var ports = SerialPort.GetPortNames();
            for(var i = 0; i < ports?.Length; i++ )
            {
                uiCbx_ComPort.Items.Add( ports[i] );
            }
            uiCbx_ComPort.Text = SV.Get().ComPort;
        }

        public void ChangeLanguage() { }

        void uiBtn_Apply_Click(object sender, EventArgs e)
        {
            SV.Get().BarcodeUsed = uiChk_BarcodeUsed.Checked;
            SV.Get().InputLogUsed = uiChk_LogUsed.Checked;
            SV.Get().ComPort = uiCbx_ComPort.Text;
            SV.Set();

            this.DialogResult = System.Windows.Forms.DialogResult.OK;

            this.Dispose();
        }

        private void uiCbx_ComPort_Click( object sender, EventArgs e )
        {
            uiCbx_ComPort.Items.Clear();

            var ports = SerialPort.GetPortNames();
            for( var i = 0; i < ports?.Length; i++ ) {
                uiCbx_ComPort.Items.Add( ports[i] );
            }
            uiCbx_ComPort.Text = SV.Get().ComPort;
        }
    }
}
