using System;
using System.IO.Ports;
using System.Windows.Forms;
using MovingPsa.Model;

namespace MovingPsa.View
{
    public partial class MovingPsaSettingView : Form
    {
        private readonly MovingPsaSettings _settings;
        private readonly Func<string, string> _textProvider;
        private MovingPsaWaitingForm _waitingForm;
        private const int RouteIndexDirectCom = 0;
        private const int RouteIndexTcpBridge = 1;

        public event EventHandler<MovingPsaSettingEventArgs> SaveRequested;
        public event EventHandler<MovingPsaSettingEventArgs> ConnectionTestRequested;

        public MovingPsaSettingView(MovingPsaSettings settings)
            : this(settings, null)
        {
        }

        public MovingPsaSettingView(MovingPsaSettings settings, Func<string, string> textProvider)
        {
            _textProvider = textProvider;
            _settings = settings ?? new MovingPsaSettings();
            _settings.Normalize();
            InitializeComponent();
            ApplyLanguage();
            LoadSettingsToUi();
            RefreshPortList();
            UpdateRouteDependentUi();
            UpdateLogIntervalEnabled();
        }

        private string T(string key, string fallback)
        {
            return MovingPsaText.Get(_textProvider, key, fallback);
        }

        private void ApplyLanguage()
        {
            string title = T("MPSA_CONNECTION_SETTINGS_TITLE", "(M)PSA Connection Settings");
            Text = title;
            LblTitle.Text = title;
            GrpCommunication.Text = T("MPSA_CONNECTION_LOG_INTERVAL", "Connection / Log Interval");
            LblRoute.Text = T("MPSA_CONNECTION", "Connection");
            LblPort.Text = T("MPSA_PORT_NAME", "Port Name");
            BtnRefreshPort.Text = T("MPSA_REFRESH", "Refresh");
            BtnConnect.Text = T("MPSA_CONNECT", "Connect");
            ChkPeriodicLog.Text = T("MPSA_ENABLE_LOG", "Enable log recording");
            ChkAskSetupBeforeAutoRun.Text = T("MPSA_AUTORUN_PROMPT", "Show the (M)PSA setup prompt before Auto Run");
            LblLogInterval.Text = T("MPSA_LOG_INTERVAL", "Log interval");
            LblLogIntervalUnit.Text = T("MPSA_SECONDS", "sec");
            BtnSave.Text = T("BUTTON_OK", "OK");
            BtnClose.Text = T("BUTTON_CANCEL", "Cancel");

            CmbRoute.Items.Clear();
            CmbRoute.Items.Add(T("MPSA_DIRECT_COM", "Direct COM port connection"));
            CmbRoute.Items.Add(T("MPSA_TCP_CONVERTER", "TCP connection (via C# converter)"));
        }

        private void LoadSettingsToUi()
        {
            CmbRoute.SelectedIndex = _settings.TransferRoute == MovingPsaTransferRoute.DirectComOnly
                ? RouteIndexDirectCom
                : RouteIndexTcpBridge;

            ChkPeriodicLog.Checked = _settings.UsePeriodicLog;
            ChkAskSetupBeforeAutoRun.Checked = _settings.AskSetupBeforeAutoRun;
            NumLogInterval.Value = ClampDecimal(_settings.LogSaveIntervalSec, 1, 3600);

            SetStatus(MovingPsaStatus.Disconnected, "(M)PSA");
        }

        private void RefreshPortList()
        {
            string current = _settings.PortName;
            CmbPort.Items.Clear();

            string[] ports = SerialPort.GetPortNames();
            Array.Sort(ports);
            for (int i = 0; i < ports.Length; i++)
            {
                CmbPort.Items.Add(ports[i]);
            }

            if (!string.IsNullOrWhiteSpace(current))
            {
                if (!CmbPort.Items.Contains(current))
                {
                    CmbPort.Items.Add(current);
                }
                CmbPort.SelectedItem = current;
            }
            else
            {
                // 관리자 적용 화면에는 다른 장비 COM 포트가 함께 존재할 수 있으므로
                // 저장된 Moving PSA 포트가 없을 때 임의의 첫 번째 COM 포트를 자동 선택하지 않습니다.
                CmbPort.SelectedIndex = -1;
            }

            if (CmbPort.Items.Count == 0)
            {
                LblStatus.Text = T("MPSA_NO_COM", "No COM port is connected. Use TCP, or connect a port and select Refresh.");
            }
            else if (!string.IsNullOrWhiteSpace(current) && Array.IndexOf(ports, current) < 0)
            {
                LblStatus.Text = T("MPSA_SAVED_COM_RETAINED", "The saved COM port is retained. If it is not visible, connect it and select Refresh.");
            }
        }

        private MovingPsaSettings BuildSettingsFromUi()
        {
            MovingPsaSettings settings = new MovingPsaSettings();
            settings.Enabled = true;
            settings.TransferRoute = CmbRoute.SelectedIndex == RouteIndexDirectCom
                ? MovingPsaTransferRoute.DirectComOnly
                : MovingPsaTransferRoute.BridgeOnly;

            settings.PortName = CmbPort.SelectedItem != null
                ? CmbPort.SelectedItem.ToString()
                : (_settings.PortName ?? string.Empty);

            // 작업자 화면에서는 숨기는 기본 통신 파라미터.
            settings.StationNo = _settings.StationNo <= 0 ? 2 : _settings.StationNo;
            settings.BaudRate = _settings.BaudRate <= 0 ? 19200 : _settings.BaudRate;
            settings.DataBits = (_settings.DataBits == 7 || _settings.DataBits == 8) ? _settings.DataBits : 8;
            settings.Parity = _settings.Parity;
            settings.StopBits = _settings.StopBits;
            settings.TimeoutMs = _settings.TimeoutMs <= 0 ? 1500 : _settings.TimeoutMs;
            settings.BridgeTcpPort = _settings.BridgeTcpPort <= 0 ? 28765 : _settings.BridgeTcpPort;
            settings.BridgeTimeoutMs = _settings.BridgeTimeoutMs <= 0 ? 800 : _settings.BridgeTimeoutMs;
            settings.AutoSendOnPsaSettingChange = _settings.AutoSendOnPsaSettingChange;
            settings.AskSetupBeforeAutoRun = ChkAskSetupBeforeAutoRun.Checked;
            settings.UsePeriodicLog = ChkPeriodicLog.Checked;
            settings.LogSaveIntervalSec = (int)NumLogInterval.Value;
            settings.Normalize();
            return settings;
        }

        private void BtnRefreshPort_Click(object sender, EventArgs e)
        {
            RefreshPortList();
        }

        private void CmbRoute_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRouteDependentUi();
        }

        private void ChkPeriodicLog_CheckedChanged(object sender, EventArgs e)
        {
            UpdateLogIntervalEnabled();
        }

        private void UpdateRouteDependentUi()
        {
            bool directCom = CmbRoute.SelectedIndex == RouteIndexDirectCom;
            CmbPort.Enabled = directCom;
            BtnRefreshPort.Enabled = directCom;
            LblDescription.Text = directCom
                ? T("MPSA_DIRECT_COM_DESCRIPTION", "Direct COM: uses the saved port first, then switches to TCP if the port is busy.")
                : T("MPSA_TCP_DESCRIPTION", "TCP: uses the C# converter first, then switches to the saved COM port if TCP disconnects.");
        }

        private void UpdateLogIntervalEnabled()
        {
            bool enabled = ChkPeriodicLog.Checked;
            LblLogInterval.Enabled = enabled;
            NumLogInterval.Enabled = enabled;
            LblLogIntervalUnit.Enabled = enabled;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            EventHandler<MovingPsaSettingEventArgs> handler = SaveRequested;
            if (handler != null)
            {
                handler(this, new MovingPsaSettingEventArgs(BuildSettingsFromUi()));
            }
            Close();
        }

        private void BtnConnect_Click(object sender, EventArgs e)
        {
            EventHandler<MovingPsaSettingEventArgs> handler = ConnectionTestRequested;
            if (handler == null)
            {
                return;
            }

            SetBusy(true, T("MPSA_CHECKING_CONNECTION", "Checking the (M)PSA connection..."));
            MovingPsaSettingEventArgs args = new MovingPsaSettingEventArgs(BuildSettingsFromUi());
            BeginInvoke(new MethodInvoker(delegate
            {
                try
                {
                    handler(this, args);
                }
                catch (Exception ex)
                {
                    SetBusy(false);
                    MessageBox.Show(this, ex.Message, "(M)PSA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }));
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void SetBusy(bool busy)
        {
            SetBusy(busy, null);
        }

        public void SetBusy(bool busy, string message)
        {
            BtnSave.Enabled = !busy;
            BtnConnect.Enabled = !busy;
            BtnClose.Enabled = !busy;
            BtnRefreshPort.Enabled = !busy && CmbRoute.SelectedIndex == RouteIndexDirectCom;
            CmbRoute.Enabled = !busy;
            CmbPort.Enabled = !busy && CmbRoute.SelectedIndex == RouteIndexDirectCom;
            ChkPeriodicLog.Enabled = !busy;
            ChkAskSetupBeforeAutoRun.Enabled = !busy;
            NumLogInterval.Enabled = !busy && ChkPeriodicLog.Checked;
            UseWaitCursor = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            // 하단 ProgressBar 대신 Reflow 본체와 같은 중앙 대기 화면을 사용합니다.
            ProgressConnecting.Visible = false;

            if (busy)
            {
                LblStatus.BackColor = System.Drawing.Color.FromArgb(185, 205, 225);
                LblStatus.Text = T("MPSA_STATUS_CONNECTING", "(M)PSA [Connecting...]");
                ShowWaitingForm(string.IsNullOrWhiteSpace(message)
                    ? T("MPSA_CHECKING_CONNECTION", "Checking the (M)PSA connection...")
                    : message);
                LblStatus.Refresh();
            }
            else
            {
                CloseWaitingForm();
            }
        }

        private void ShowWaitingForm(string message)
        {
            if (_waitingForm == null || _waitingForm.IsDisposed)
            {
                _waitingForm = new MovingPsaWaitingForm(message, _textProvider);
            }
            else
            {
                _waitingForm.UpdateMessage(message);
            }

            _waitingForm.ShowFor(this);
        }

        private void CloseWaitingForm()
        {
            if (_waitingForm == null)
            {
                return;
            }

            try
            {
                if (!_waitingForm.IsDisposed)
                {
                    _waitingForm.Close();
                    _waitingForm.Dispose();
                }
            }
            catch
            {
            }
            finally
            {
                _waitingForm = null;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CloseWaitingForm();
            base.OnFormClosed(e);
        }

        public void SetStatus(MovingPsaStatus status, string message)
        {
            LblStatus.BackColor = status == MovingPsaStatus.Connected
                ? System.Drawing.Color.LightSkyBlue
                : System.Drawing.Color.FromArgb(215, 215, 215);
            LblStatus.Text = NormalizeStatusText(string.IsNullOrWhiteSpace(message)
                ? (status == MovingPsaStatus.Connecting
                    ? T("MPSA_STATUS_SENDING", "(M)PSA [Sending...]")
                    : "(M)PSA")
                : message);
        }

        private static string NormalizeStatusText(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return "(M)PSA";
            }

            string text = message.Trim();
            if (text.StartsWith("(M)PSA", StringComparison.OrdinalIgnoreCase))
            {
                return text;
            }

            if (text.StartsWith("MPSA ", StringComparison.OrdinalIgnoreCase))
            {
                string mode = text.Substring(5).Trim();
                mode = mode.Replace(" / ", "/").Replace("....", "...");
                return "(M)PSA [" + mode + "]";
            }

            if (string.Equals(text, "Moving PSA", StringComparison.OrdinalIgnoreCase))
            {
                return "(M)PSA";
            }

            if (text.StartsWith("Moving PSA ", StringComparison.OrdinalIgnoreCase))
            {
                return "(M)PSA " + text.Substring("Moving PSA ".Length);
            }

            return text;
        }

        private static decimal ClampDecimal(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
