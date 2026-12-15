using IljinElectronicsIcheon.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IljinElectronicsIcheon.View
{
    public partial class IljinMesView : Form
    {
        #region Event

        private void MesView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }
        private void txtIp_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') { e.Handled = true; }
        }
        private void cmbSide_KeyPress(object sender, KeyPressEventArgs e)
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


        private IljinMesModel _mes;

        public IljinMesView(IljinMesModel mes)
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
            chkUseMes.Checked = _mes.UseMes;
            txtIp.Text = _mes.Ip;
            numPort.Value = _mes.Port;
            numReconnectInterval.Value = _mes.ReconnectInterval;
            numTimeout.Value = _mes.Timeout;
            numResendCount.Value = _mes.ResendCount;
            txtEquipmentId.Text = _mes.EquipmentId;
            cmbSide.Text = _mes.Side;
            UpdateUiStarted();
            UpdateUiConnected();
        }
        private void Save()
        {
            _mes.IsPassiveMode = rdoPassiveMode.Checked;
            _mes.UseAutoStart = chkUseAutoStart.Checked;
            _mes.UseMes = chkUseMes.Checked;
            _mes.Ip = txtIp.Text;
            _mes.Port = (int)numPort.Value;
            _mes.ReconnectInterval = (int)numReconnectInterval.Value;
            _mes.Timeout = (int)numTimeout.Value;
            _mes.ResendCount = (int)numResendCount.Value;
            _mes.EquipmentId = txtEquipmentId.Text;
            _mes.Side = cmbSide.Text;

            _mes.Save();
        }
        private void Connect()
        {
            _mes.IsPassiveMode = rdoPassiveMode.Checked;
            _mes.UseAutoStart = chkUseAutoStart.Checked;
            _mes.UseMes = chkUseMes.Checked;
            _mes.Ip = txtIp.Text;
            _mes.Port = (int)numPort.Value;
            _mes.ReconnectInterval = (int)numReconnectInterval.Value;
            _mes.Timeout = (int)numTimeout.Value;
            _mes.ResendCount = (int)numResendCount.Value;
            _mes.EquipmentId = txtEquipmentId.Text;
            _mes.Side = cmbSide.Text;

            _mes.Start();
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
                chkUseMes.Enabled = !_mes.IsStarted;
                rdoPassiveMode.Enabled = !_mes.IsStarted;
                rdoActiveMode.Enabled = !_mes.IsStarted;
                txtIp.Enabled = !_mes.IsStarted;
                numPort.Enabled = !_mes.IsStarted;
                numReconnectInterval.Enabled = !_mes.IsStarted;
                numTimeout.Enabled = !_mes.IsStarted;
                numResendCount.Enabled = !_mes.IsStarted;
                chkUseAutoStart.Enabled = !_mes.IsStarted;
                txtEquipmentId.Enabled = !_mes.IsStarted;
                cmbSide.Enabled = !_mes.IsStarted;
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

    }
}
