using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace AK_SC
{
    public partial class UiSettingDialog : Form
    {
        public event TEvent Applied;

        private string Port
        {
            get { return uiCbx_Port.Text; }
            set { uiCbx_Port.Text = value; }
        }

        private int Boudrate
        {
            get { return uiCbx_Boudrate.Text.ToInt(); }
            set { uiCbx_Boudrate.Text = value.ToString(); }
        }

        public UiSettingDialog()
        {
            InitializeComponent();

            UpdatePorts();
            UpdateBoudrate();

            Port = Config.Get().Port;
            Boudrate = Config.Get().Boudrate;
        }

        private void UpdatePorts()
        {
            var ports = System.IO.Ports.SerialPort.GetPortNames();
            uiCbx_Port.Items.Clear();
            for( var i = 0; i < ports?.Length; i++ )
            {
                uiCbx_Port.Items.Add( ports[i] );
            }
        }

        private void UpdateBoudrate()
        {
            uiCbx_Boudrate.Items.Clear();
            uiCbx_Boudrate.Items.Add( "300" );
            uiCbx_Boudrate.Items.Add( "600" );
            uiCbx_Boudrate.Items.Add( "1200" );
            uiCbx_Boudrate.Items.Add( "2400" );
            uiCbx_Boudrate.Items.Add( "4800" );
            uiCbx_Boudrate.Items.Add( "9600" );
            uiCbx_Boudrate.Items.Add( "19200" );
            uiCbx_Boudrate.Items.Add( "38400" );
            uiCbx_Boudrate.Items.Add( "57600" );
            uiCbx_Boudrate.Items.Add( "115200" );
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            Config.Get().Port = Port;
            Config.Get().Boudrate = Boudrate;
            Config.Set();
            
            Applied?.Invoke(this, Port, Boudrate);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
