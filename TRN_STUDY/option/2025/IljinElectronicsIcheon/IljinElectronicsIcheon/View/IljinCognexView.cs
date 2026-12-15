using IljinElectronicsIcheon.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace IljinElectronicsIcheon.View
{
    public partial class IljinCognexView : Form
    {
        #region Event

        private void CognexView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }
        private void txtIp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') { e.Handled = true; }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {
            Connect();
        }

        private void _cognex_StartStateChanged(object sender, EventArgs e)
        {
            UpdateUiStarted();
        }
        private void _cognex_ConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiConnected();
        }

        #endregion

        private IljinCognexModel _cognex;

        public IljinCognexView(IljinCognexModel cognex)
        {
            InitializeComponent();
            
            // Cognex Model
            _cognex = cognex;
            _cognex.StartStateChanged += _cognex_StartStateChanged;
            _cognex.ConnectStateChanged += _cognex_ConnectStateChanged;

            InitializeUi();
        }
        private void InitializeUi()
        {
            rdoPassiveMode.Checked = _cognex.IsPassiveMode;
            rdoActiveMode.Checked = !_cognex.IsPassiveMode;
            chkUseAutoStart.Checked = _cognex.UseAutoStart;
            chkUseBarcode.Checked = _cognex.UseBarcode;
            txtIp.Text = _cognex.Ip;
            numPort.Value = _cognex.Port;
            numReconnectInterval.Value = _cognex.ReconnectInterval;
            UpdateUiStarted();
            UpdateUiConnected();
        }
        private void Save()
        {
            if (!IPAddress.TryParse(txtIp.Text, out IPAddress ip))
            {
                MessageBox.Show("Ip가 올바르지 않습니다.");
                return;
            }
            _cognex.IsPassiveMode = rdoPassiveMode.Checked;
            _cognex.UseAutoStart = chkUseAutoStart.Checked;
            _cognex.UseBarcode = chkUseBarcode.Checked;
            _cognex.Ip = txtIp.Text;
            _cognex.Port = (int)numPort.Value;
            _cognex.ReconnectInterval = (int)numReconnectInterval.Value;

            _cognex.Save();
        }
        private void Connect()
        {
            if (!IPAddress.TryParse(txtIp.Text, out IPAddress ip))
            {
                MessageBox.Show("Ip가 올바르지 않습니다.");
                return;
            }
            _cognex.IsPassiveMode = rdoPassiveMode.Checked;
            _cognex.UseAutoStart = chkUseAutoStart.Checked;
            _cognex.UseBarcode = chkUseBarcode.Checked;
            _cognex.Ip = txtIp.Text;
            _cognex.Port = (int)numPort.Value;
            _cognex.ReconnectInterval = (int)numReconnectInterval.Value;

            _cognex.Start();
        }
        public void UpdateUiStarted()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiStarted(); }));
                    return;
                }

                btnConnect.Text = _cognex.IsStarted ? "Stop" : "Connect";
                chkUseBarcode.Enabled = !_cognex.IsStarted;
                rdoPassiveMode.Enabled = !_cognex.IsStarted;
                rdoActiveMode.Enabled = !_cognex.IsStarted;
                txtIp.Enabled = !_cognex.IsStarted;
                numPort.Enabled = !_cognex.IsStarted;
                numReconnectInterval.Enabled = !_cognex.IsStarted;
                chkUseAutoStart.Enabled = !_cognex.IsStarted;
            }
            catch (Exception) { }
        }
        public void UpdateUiConnected()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiConnected(); }));
                    return;
                }

                btnConnect.Text = _cognex.IsConnected ? "Disconnect" : _cognex.IsStarted ? "Stop" : "Connect";
            }
            catch (Exception) { }
        }

    }
}
