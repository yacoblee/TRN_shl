using DeokilDIA.Model;
using System;
using DeokilDIA.Data;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace DeokilDIA.View
{
    public partial class DeokilScannerView : Form
    {
        #region Event

        private void ScannerView_KeyDown(object sender, KeyEventArgs e)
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
        private void cboScannerProfile_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateProfileUi();
        }
        private void rdoPassiveMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdateProfileUi();
        }

        private void _scanner_StartStateChanged(object sender, EventArgs e)
        {
            UpdateUiStarted();
        }
        private void _scanner_ConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiConnected();
        }

        #endregion

        private DeokilScannerModel _scanner;
        private static readonly DeokilScannerProfile[] ScannerProfiles =
        {
            DeokilScannerProfile.KeyenceExternalInput,
            DeokilScannerProfile.PlcBarcode
        };
        private DeokilScannerProfile SelectedScannerProfile =>
            cboScannerProfile.SelectedIndex >= 0 && cboScannerProfile.SelectedIndex < ScannerProfiles.Length
                ? ScannerProfiles[cboScannerProfile.SelectedIndex] : (DeokilScannerProfile)(-1);

        public DeokilScannerView(DeokilScannerModel scanner)
        {
            InitializeComponent();
            
            _scanner = scanner;
            _scanner.StartStateChanged += _scanner_StartStateChanged;
            _scanner.ConnectStateChanged += _scanner_ConnectStateChanged;

            InitializeUi();
        }
        private void InitializeUi()
        {
            cboScannerProfile.Items.Clear();
            cboScannerProfile.Items.Add("PC Direct Input (TCP)");
            cboScannerProfile.Items.Add("PLC Input");
            cboScannerProfile.SelectedIndex = Array.IndexOf(ScannerProfiles, _scanner.ScannerProfile);
            rdoPassiveMode.Checked = _scanner.IsPassiveMode;
            rdoActiveMode.Checked = !_scanner.IsPassiveMode;
            chkUseAutoStart.Checked = _scanner.UseAutoStart;
            chkUseBarcode.Checked = _scanner.UseBarcode;
            chkConnectionPerRead.Checked = _scanner.IsConnectionPerRead;
            txtIp.Text = _scanner.Ip;
            numPort.Value = Clamp(_scanner.Port, numPort.Minimum, numPort.Maximum);
            numReconnectInterval.Value = Clamp(_scanner.ReconnectInterval,
                numReconnectInterval.Minimum, numReconnectInterval.Maximum);
            UpdateUiStarted();
            UpdateUiConnected();
            UpdateProfileUi();
        }
        private void Save()
        {
            if (!TryApplySettings()) { return; }
            _scanner.Save();
        }
        private void Connect()
        {
            // Stop은 실행 중인 설정값을 다시 적용하지 않는다. 비활성화된 UI 값으로
            // connection-per-read 설정이 덮이는 것을 방지한다.
            if (_scanner.IsStarted)
            {
                _scanner.Start();
                return;
            }
            if (!TryApplySettings()) { return; }
            _scanner.Start();
        }
        public void UpdateUiStarted()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(UpdateUiStarted));
                    return;
                }

                btnConnect.Text = _scanner.IsStarted ? "Stop" : _scanner.UsesPlcBarcode ? "Start" : "Connect";
                chkUseBarcode.Enabled = !_scanner.IsStarted;
                rdoPassiveMode.Enabled = !_scanner.IsStarted;
                rdoActiveMode.Enabled = !_scanner.IsStarted;
                cboScannerProfile.Enabled = !_scanner.IsStarted;
                txtIp.Enabled = !_scanner.IsStarted;
                numPort.Enabled = !_scanner.IsStarted;
                numReconnectInterval.Enabled = !_scanner.IsStarted;
                chkUseAutoStart.Enabled = !_scanner.IsStarted;
                UpdateProfileUi();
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
                    BeginInvoke(new Action(UpdateUiConnected));
                    return;
                }

                btnConnect.Text = _scanner.IsConnected ? "Disconnect" : _scanner.IsStarted ? "Stop" :
                    _scanner.UsesPlcBarcode ? "Start" : "Connect";
            }
            catch (Exception) { }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_scanner != null)
            {
                _scanner.StartStateChanged -= _scanner_StartStateChanged;
                _scanner.ConnectStateChanged -= _scanner_ConnectStateChanged;
            }
            base.OnFormClosed(e);
        }

        private bool TryApplySettings()
        {
            if (SelectedScannerProfile != DeokilScannerProfile.PlcBarcode &&
                !IPAddress.TryParse(txtIp.Text, out IPAddress ip))
            {
                MessageBox.Show("Invalid IP address.");
                return false;
            }
            if (cboScannerProfile.SelectedIndex < 0)
            {
                MessageBox.Show("Select a scanner profile.");
                return false;
            }

            DeokilScannerProfile profile = SelectedScannerProfile;
            if (chkConnectionPerRead.Checked &&
                (profile != DeokilScannerProfile.KeyenceExternalInput || !rdoPassiveMode.Checked))
            {
                MessageBox.Show("Connection per read requires Keyence External Input and PC Server (Passive).");
                return false;
            }

            _scanner.ScannerProfile = profile;
            _scanner.IsPassiveMode = rdoPassiveMode.Checked;
            _scanner.UseAutoStart = chkUseAutoStart.Checked;
            _scanner.UseBarcode = chkUseBarcode.Checked;
            _scanner.IsConnectionPerRead = chkConnectionPerRead.Checked;
            _scanner.Ip = txtIp.Text;
            _scanner.Port = (int)numPort.Value;
            _scanner.ReconnectInterval = (int)numReconnectInterval.Value;
            return true;
        }

        private void UpdateProfileUi()
        {
            bool stopped = _scanner == null || !_scanner.IsStarted;
            DeokilScannerProfile profile = cboScannerProfile.SelectedIndex >= 0
                ? SelectedScannerProfile
                : DeokilScannerProfile.KeyenceExternalInput;

            rdoPassiveMode.Enabled = stopped;
            rdoActiveMode.Enabled = stopped;
            bool supportsPerRead = profile == DeokilScannerProfile.KeyenceExternalInput &&
                rdoPassiveMode.Checked;
            chkConnectionPerRead.Enabled = stopped && supportsPerRead;
            if (stopped && !supportsPerRead) { chkConnectionPerRead.Checked = false; }
            bool plc = profile == DeokilScannerProfile.PlcBarcode;
            txtIp.Enabled = stopped && !plc;
            numPort.Enabled = stopped && !plc;
            numReconnectInterval.Enabled = stopped && !plc;
            rdoActiveMode.Enabled = stopped && !plc;
            rdoPassiveMode.Enabled = stopped && !plc;

            switch (profile)
            {
                case DeokilScannerProfile.KeyenceExternalInput:
                    lblProfileRequirement.Text =
                        "SR-X100W: Raw TCP, CR/CRLF\r\nAuto read or external trigger\r\nEntry control requires D1206 PLC logic.";
                    break;
                case DeokilScannerProfile.PlcBarcode:
                    lblProfileRequirement.Text =
                        "Deokil TN1176/TN1177\r\nBarcode: D5520, MES mode: D5549=1\r\nApproval: D5548=1\r\nPC cannot reset latched PLC approval.";
                    break;
                default:
                    lblProfileRequirement.Text = "Unsupported scanner profile";
                    break;
            }
        }

        private static decimal Clamp(int value, decimal minimum, decimal maximum)
        {
            decimal decimalValue = value;
            if (decimalValue < minimum) { return minimum; }
            if (decimalValue > maximum) { return maximum; }
            return decimalValue;
        }

    }
}

