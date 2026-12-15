using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;
using TsmReference;

namespace RPMS
{
    public partial class SettingDialog : Form
    {
        public SettingDialog(CultureInfo culture = null)
        {
            InitializeComponent();

            Langs.Langs.Culture = culture ?? new CultureInfo("en-US");

            var portNames = System.IO.Ports.SerialPort.GetPortNames();
            if (portNames != null) cbxPortName.Items.AddRange(portNames);

            cbxPortName.Text = SVAL.Get().PortName;
            cbxBaudrate.Text = SVAL.Get().BaudRate.ToString();
            txtTimeoutInterval.Int = SVAL.Get().TimeoutInterval_s;
            txtRequestInterval.Int = SVAL.Get().RequestInterval_s;
            txtStopDetectionInterval.Int = SVAL.Get().StopDetectionInterval_s;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            lblPortName.Text = Langs.Langs.portName;
            lblPortBaudrate.Text = Langs.Langs.portBaudrate;
            lblTimeoutInterval.Text = Langs.Langs.timeoutInterval;
            lblRequestInterval.Text = Langs.Langs.requestInterval;
            lblStopDetectionInterval.Text = Langs.Langs.stopDetectionInterval;
        }

        private void BtnDefault_Click(object sender, EventArgs e)
        {
            cbxPortName.Text = "";
            cbxBaudrate.Text = "19200";
            txtTimeoutInterval.Int = 3;
            txtRequestInterval.Int = 30;
            txtStopDetectionInterval.Int = 60;
        }

        private void BtnAceept_Click(object sender, EventArgs e)
        {
            SVAL.Get().PortName = cbxPortName.Text;
            SVAL.Get().BaudRate = cbxBaudrate.Text.ToInt();
            SVAL.Get().TimeoutInterval_s = txtTimeoutInterval.Int > 0 ? txtTimeoutInterval.Int : 1;
            SVAL.Get().RequestInterval_s = txtRequestInterval.Int > 0 ? txtRequestInterval.Int : 1;
            SVAL.Get().StopDetectionInterval_s = txtStopDetectionInterval.Int > 0 ? txtStopDetectionInterval.Int : 1;
            SVAL.Set();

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
