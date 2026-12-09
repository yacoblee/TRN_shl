using LgitGwangju.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LgitGwangju.View
{
    public partial class LgitGwangjuMesView : Form
    {

        #region Event

        private void txtIpAddress_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') { e.Handled = true; }
        }
        private void MesView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }
        private void CmbKeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {
            Connect();
        }

        private void _mes_StartStateChanged(object sender, EventArgs e)
        {
            UpdateUiStarted();
        }
        private void _mes_ConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiConnected();
        }

        #endregion

        private LgitGwangjuMesModel _mes;



        public LgitGwangjuMesView(LgitGwangjuMesModel mes)
        {
            InitializeComponent();

            // Mes Model
            _mes = mes;
            _mes.StartStateChanged += _mes_StartStateChanged;
            _mes.ConnectStateChanged += _mes_ConnectStateChanged;

            InitializeUi();
        }

        private void InitializeUi()
        {
            rdoPassiveMode.Checked = _mes.IsPassiveMode;
            rdoActiveMode.Checked = !_mes.IsPassiveMode;
            chkUseAutoStart.Checked = _mes.UseAutoStart;
            txtIpAddress.Text = _mes.IpAddress;
            numPort.Value = _mes.Port;
            numReconnectInterval.Value = _mes.ReconnectInterval;
            numTimeout.Value = _mes.Timeout;
            numResendCount.Value = _mes.ResendCount;
            cmbRmsLevel.SelectedIndex = _mes.RmsLevel;
            cmbLine.SelectedIndex = _mes.Line;
            cmbModelIdType.SelectedIndex = _mes.ModelIdType;
            txtPassword.Text = _mes.Password;

            UpdateUiStarted();
            UpdateUiConnected();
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

                btnConnect.Text = _mes.IsStarted ? "Stop" : "Connect";
                rdoPassiveMode.Enabled = !_mes.IsStarted;
                rdoActiveMode.Enabled = !_mes.IsStarted;
                txtIpAddress.Enabled = !_mes.IsStarted;
                numPort.Enabled = !_mes.IsStarted;
                numReconnectInterval.Enabled = !_mes.IsStarted;
                numTimeout.Enabled = !_mes.IsStarted;
                numResendCount.Enabled = !_mes.IsStarted;
                chkUseAutoStart.Enabled = !_mes.IsStarted;
                cmbLine.Enabled = !_mes.IsStarted;
                cmbRmsLevel.Enabled = !_mes.IsStarted;
                cmbModelIdType.Enabled = !_mes.IsStarted;
                txtPassword.Enabled = !_mes.IsStarted;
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

                btnConnect.Text = _mes.IsConnected ? "Disconnect" : _mes.IsStarted ? "Stop" : "Connect";
            }
            catch (Exception) { }
        }









        private void Save()
        {
            _mes.IsPassiveMode = rdoPassiveMode.Checked;
            _mes.UseAutoStart = chkUseAutoStart.Checked;
            _mes.IpAddress = txtIpAddress.Text;
            _mes.Port = (int)numPort.Value;
            _mes.ReconnectInterval = (int)numReconnectInterval.Value;
            _mes.Timeout = (int)numTimeout.Value;
            _mes.ResendCount = (int)numResendCount.Value;
            _mes.Line = cmbLine.SelectedIndex;
            _mes.RmsLevel = cmbRmsLevel.SelectedIndex;
            _mes.ModelIdType = cmbModelIdType.SelectedIndex;
            _mes.Password = txtPassword.Text;

            _mes.Save();
        }
        private void Connect()
        {
            _mes.IsPassiveMode = rdoPassiveMode.Checked;
            _mes.UseAutoStart = chkUseAutoStart.Checked;
            _mes.IpAddress = txtIpAddress.Text;
            _mes.Port = (int)numPort.Value;
            _mes.ReconnectInterval = (int)numReconnectInterval.Value;
            _mes.Timeout = (int)numTimeout.Value;
            _mes.ResendCount = (int)numResendCount.Value;
            _mes.Line = cmbLine.SelectedIndex;
            _mes.RmsLevel = cmbRmsLevel.SelectedIndex;
            _mes.ModelIdType = cmbModelIdType.SelectedIndex;
            _mes.Password = txtPassword.Text;

            _mes.Start();
        }
















    }
}
