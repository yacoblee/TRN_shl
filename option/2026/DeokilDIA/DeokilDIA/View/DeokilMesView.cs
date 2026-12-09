using DeokilDIA.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DeokilDIA.View
{
    public partial class DeokilMesView : Form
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
        private void cmbSide_SelectedIndexChanged(object sender, EventArgs e)
        {
            DeokilMesEquipmentInfo equipment = cmbSide.SelectedItem as DeokilMesEquipmentInfo;
            if (equipment != null) { txtEquipmentId.Text = equipment.EquipmentId; }
        }
        private void txtEquipmentId_TextChanged(object sender, EventArgs e)
        {
            if (_mes != null) { _mes.EquipmentId = (txtEquipmentId.Text ?? "").Trim(); }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void btnConnect_Click(object sender, EventArgs e)
        {
            Connect();
        }
        private void btnEquipmentSearch_Click(object sender, EventArgs e)
        {
            ApplyEquipmentSelection();
            _mes.SendEquipmentSearch();
        }
        private void _mes_StartStateChanged(object sender, EventArgs e)
        {
            UpdateUiStarted();
        }
        private void _mes_ConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiConnected();
        }
        private void _mes_LoginStateChanged(object sender, DeokilMesLoginInfo e)
        {
            UpdateUiConnected();
        }
        private void _mes_EquipmentListChanged(object sender, EventArgs e)
        {
            UpdateUiEquipmentList();
        }

        #endregion


        private DeokilMesModel _mes;

        public DeokilMesView(DeokilMesModel mes)
        {
            InitializeComponent();

            // Mes Model
            _mes = mes;
            _mes.StartStateChanged += _mes_StartStateChanged;
            _mes.ConnectStateChanged += _mes_ConnectStateChanged;
            _mes.LoginStateChanged += _mes_LoginStateChanged;
            _mes.EquipmentListChanged += _mes_EquipmentListChanged;

            InitializeUi();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_mes != null)
            {
                _mes.StartStateChanged -= _mes_StartStateChanged;
                _mes.ConnectStateChanged -= _mes_ConnectStateChanged;
                _mes.LoginStateChanged -= _mes_LoginStateChanged;
                _mes.EquipmentListChanged -= _mes_EquipmentListChanged;
            }

            base.OnFormClosed(e);
        }


        private void InitializeUi()
        {
            chkUseAutoStart.Checked = _mes.UseAutoStart;
            chkUseMes.Checked = _mes.UseMes;
            txtIp.Text = _mes.Ip;
            numPort.Value = _mes.Port;
            numReconnectInterval.Value = _mes.ReconnectInterval;
            numTimeout.Value = _mes.Timeout;
            numResendCount.Value = _mes.ResendCount;
            txtEquipmentId.Text = _mes.EquipmentId;
            grpMesSetting.Text = "DIMES Middleware (Client Only)";
            label11.Text = "DIMES Server IP";
            label9.Text = "DIMES Server Port";
            chkUseAutoStart.BringToFront();
            chkUseMes.BringToFront();
            // 26.06.25 ssy 작업자/설정자 화면 정리
            // TR 코드는 내부 고정값으로만 사용하고, 화면에는 host에서 받은 설비 선택값을 노출한다.
            label5.Text = "Equipment ID";
            btnEquipmentSearch.Text = "Equipment Search";
            btnEquipmentSearch.Visible = true;
            cmbSide.DropDownStyle = ComboBoxStyle.DropDownList;
            UpdateUiEquipmentList();
            UpdateUiStarted();
            UpdateUiConnected();
        }
        private void Save()
        {
            ApplyEquipmentSelection();
            _mes.UseAutoStart = chkUseAutoStart.Checked;
            _mes.UseMes = chkUseMes.Checked;
            _mes.Ip = txtIp.Text;
            _mes.Port = (int)numPort.Value;
            _mes.ReconnectInterval = (int)numReconnectInterval.Value;
            _mes.Timeout = (int)numTimeout.Value;
            _mes.ResendCount = (int)numResendCount.Value;
            _mes.Save();
        }
        private void Connect()
        {
            _mes.UseAutoStart = chkUseAutoStart.Checked;
            _mes.UseMes = chkUseMes.Checked;
            _mes.Ip = txtIp.Text;
            _mes.Port = (int)numPort.Value;
            _mes.ReconnectInterval = (int)numReconnectInterval.Value;
            _mes.Timeout = (int)numTimeout.Value;
            _mes.ResendCount = (int)numResendCount.Value;
            ApplyEquipmentSelection();

            _mes.Start();
        }
        private void ApplyEquipmentSelection()
        {
            _mes.EquipmentId = (txtEquipmentId.Text ?? "").Trim();
        }
        private void UpdateUiEquipmentList()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiEquipmentList(); }));
                    return;
                }

                string currentEquipmentId = _mes.EquipmentId;
                cmbSide.Items.Clear();

                foreach (DeokilMesEquipmentInfo equipment in _mes.EquipmentList)
                {
                    cmbSide.Items.Add(equipment);
                    if (equipment.EquipmentId == currentEquipmentId)
                    {
                        cmbSide.SelectedItem = equipment;
                    }
                }

                if (currentEquipmentId == "")
                {
                    cmbSide.SelectedIndex = -1;
                    txtEquipmentId.Text = "";
                }

                if (cmbSide.Items.Count == 0 && currentEquipmentId != "")
                {
                    cmbSide.Items.Add(new DeokilMesEquipmentInfo { EquipmentId = currentEquipmentId });
                    cmbSide.SelectedIndex = 0;
                }
                else if (cmbSide.SelectedIndex < 0) { cmbSide.SelectedIndex = -1; }

                UpdateUiEquipmentSearch();
            }
            catch (Exception) { }
        }
        public void UpdateUiStarted()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiStarted(); }));
                    return;
                }

                btnConnect.Text = _mes.IsStarted ? "Stop" : "Connect";
                chkUseMes.Enabled = !_mes.IsStarted;
                txtIp.Enabled = !_mes.IsStarted;
                numPort.Enabled = !_mes.IsStarted;
                numReconnectInterval.Enabled = !_mes.IsStarted;
                numTimeout.Enabled = !_mes.IsStarted;
                numResendCount.Enabled = !_mes.IsStarted;
                chkUseAutoStart.Enabled = !_mes.IsStarted;
                txtEquipmentId.Enabled = !_mes.IsStarted;
                cmbSide.Enabled = !_mes.IsStarted && _mes.EquipmentList.Count > 0;
                UpdateUiEquipmentSearch();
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
                    BeginInvoke(new Action(() => { UpdateUiConnected(); }));
                    return;
                }

                btnConnect.Text = _mes.IsConnected ? "Disconnect" : _mes.IsStarted ? "Stop" : "Connect";
                UpdateUiEquipmentSearch();
            }
            catch (Exception) { }
        }
        private void UpdateUiEquipmentSearch()
        {
            btnEquipmentSearch.Enabled = _mes.IsConnected && _mes.IsLoggedIn &&
                !_mes.IsEquipmentSearchPending && !_mes.RequiresReconnect;
            btnEquipmentSearch.Text = _mes.RequiresReconnect
                ? "Reconnect Required"
                : _mes.IsEquipmentSearchPending
                    ? "Equipment Searching"
                    : _mes.IsEquipmentVerified ? "Equipment Verified" : "Equipment Search";
            btnEquipmentSearch.BackColor = _mes.IsEquipmentVerified && !_mes.RequiresReconnect
                ? Color.LightGreen
                : _mes.RequiresReconnect ? Color.LightSalmon : Color.White;
        }

    }
}




