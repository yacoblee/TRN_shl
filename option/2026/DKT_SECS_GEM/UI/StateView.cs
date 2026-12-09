using System;
using System.Drawing;
using System.Windows.Forms;
using DktSecsGem.Main;
using GEM2_STANDARD;
using TsmReference;

namespace DktSecsGem.UI
{
    public enum DktRuntimeStatusKind
    {
        Normal,
        Waiting,
        Error
    }

    public partial class StateView : Form
    {
        private const int LayoutRightMargin = 15;

        private static readonly Point SecsGemRestartOnlyLocation = new Point(15, 18);
        private static readonly Point SecsGemStatusOnlyLocation = new Point(12, 73);
        private static readonly Point GemControlOnlyLocation = new Point(15, 323);

        private string _runtimeStatusResourceKey;
        private string _runtimeStatusFallback;
        private DktRuntimeStatusKind _runtimeStatusKind;

        public StateView()
        {
            InitializeComponent();
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(Screen.PrimaryScreen.WorkingArea.Right - Width, Screen.PrimaryScreen.WorkingArea.Top);
            Height = Screen.PrimaryScreen.WorkingArea.Height;

            ApplyLanguage();
            ApplyDktLayout();
            UpdateSettings();
            SetSecsGemConnected(false);
            SetSecsGemEstablished(false);
            SetSecsGemControlState(ControlState.Offline);
            SetControlStateChangeEnabled(false);
            SetRuntimeStatus(
                "StateRtpmWaiting",
                "Waiting for RTPM result",
                DktRuntimeStatusKind.Waiting);
        }

        public event EventHandler BtnOfflineClicked;
        public event EventHandler BtnLocalClicked;
        public event EventHandler BtnRestartSecsGemClicked;

        public void ApplyLanguage()
        {
            RunOnUi(delegate
            {
                Text = Langs.Text("StateViewTitle", "DKT SECS/GEM");
                groupBox1.Text = Langs.Text("StateBarcodeInterface", "Legacy Barcode Interface");
                groupBox2.Text = Langs.Text("SecsGem", "SECS/GEM");
                groupBox3.Text = Langs.Text("StateControlState", "Control State");
                groupBox4.Text = Langs.Text("StateLane2BarcodeInformation", "Lane 2 Barcode Information");
                groupBox5.Text = Langs.Text("StateLane1BarcodeInformation", "Lane 1 Barcode Information");

                btnRescanBarcode.Text = Langs.Text("StateRescanBarcode", "Rescan [Barcode]");
                btnRestartEdgePC.Text = Langs.Text("StateRestartBarcodeInterface", "Restart [Barcode I/F]");
                btnRestartSecsGem.Text = Langs.Text("StateRestart", "Restart [SECS/GEM]");
                btnOffline.Text = Langs.Text("StateOffline", "Offline");
                btnLocal.Text = Langs.Text("StateLocal", "Local");
                btnRemote.Text = Langs.Text("StateRemote", "Remote");

                label3.Text = Langs.Text("StateIpPort", "HSMS IP && Port");
                label4.Text = Langs.Text("StatePassiveMode", "Passive Mode");
                label5.Text = Langs.Text("StateDeviceId", "Device ID");
                label6.Text = Langs.Text("StateConnected", "Connected");
                label7.Text = Langs.Text("StateEstablished", "Established");
                label14.Text = Langs.Text("StateControlState", "Control State");

                ApplyRuntimeStatusText();
                ApplyDktLayout();
            });
        }

        public void UpdateSettings()
        {
            RunOnUi(delegate
            {
                var cfg = CFG.Get;
                ctrSecsGemPassiveMode.SetOnOff(cfg.PassiveMode);
                lblSecsGemIpPort.Text = string.Format("{0}:{1}", cfg.IP, cfg.Port);
                lblDeviceIDValue.Text = cfg.DeviceID.ToString();
            });
        }

        public void SetSecsGemConnected(bool connected)
        {
            RunOnUi(delegate { ctrSecsGemConnected.SetOnOff(connected); });
        }

        public void SetSecsGemEstablished(bool established)
        {
            RunOnUi(delegate { ctrEstablished.SetOnOff(established); });
        }

        public void SetSecsGemControlState(ControlState state)
        {
            RunOnUi(delegate
            {
                switch (state)
                {
                    case ControlState.Local:
                        lblControlState.Text = Langs.Text("StateOnlineLocal", "Online Local");
                        lblControlState.BackColor = Color.Goldenrod;
                        lblControlState.ForeColor = Color.Black;
                        break;

                    default:
                        lblControlState.Text = Langs.Text("StateOffline", "Offline");
                        lblControlState.BackColor = Color.DarkRed;
                        lblControlState.ForeColor = Color.White;
                        break;
                }
            });
        }

        public void SetRestartEnabled(bool enabled)
        {
            RunOnUi(delegate { btnRestartSecsGem.Enabled = enabled; });
        }

        public void SetControlStateChangeEnabled(bool enabled)
        {
            RunOnUi(delegate
            {
                btnOffline.Enabled = enabled;
                btnLocal.Enabled = enabled;
            });
        }

        public void SetRuntimeStatus(
            string resourceKey,
            string fallback,
            DktRuntimeStatusKind kind)
        {
            RunOnUi(delegate
            {
                if (string.Equals(_runtimeStatusResourceKey, resourceKey, StringComparison.Ordinal) &&
                    string.Equals(_runtimeStatusFallback, fallback, StringComparison.Ordinal) &&
                    _runtimeStatusKind == kind)
                    return;

                _runtimeStatusResourceKey = resourceKey;
                _runtimeStatusFallback = fallback;
                _runtimeStatusKind = kind;
                ApplyRuntimeStatusText();
            });
        }

        private void ApplyRuntimeStatusText()
        {
            var title = Langs.Text("SecsGem", "SECS/GEM");
            var status = string.IsNullOrWhiteSpace(_runtimeStatusResourceKey)
                ? string.Empty
                : Langs.Text(_runtimeStatusResourceKey, _runtimeStatusFallback ?? string.Empty);
            groupBox2.Text = string.IsNullOrWhiteSpace(status) ? title : title + " - " + status;
            groupBox2.ForeColor = _runtimeStatusKind == DktRuntimeStatusKind.Error
                ? Color.DarkRed
                : _runtimeStatusKind == DktRuntimeStatusKind.Waiting
                    ? Color.DarkGoldenrod
                    : Color.DarkGreen;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ApplyResponsiveWidth();
        }

        private void ApplyDktLayout()
        {
            btnRestartEdgePC.Visible = false;
            btnRescanBarcode.Visible = false;
            groupBox1.Visible = false;
            groupBox4.Visible = false;
            groupBox5.Visible = false;

            btnRestartSecsGem.Location = SecsGemRestartOnlyLocation;
            groupBox2.Location = SecsGemStatusOnlyLocation;
            groupBox3.Location = GemControlOnlyLocation;

            btnRemote.Enabled = false;
            btnRemote.TabStop = false;
            ApplyResponsiveWidth();
        }

        private void ApplyResponsiveWidth()
        {
            SetControlRightAlignedWidth(btnRestartSecsGem);
            SetControlRightAlignedWidth(groupBox2);
            SetControlRightAlignedWidth(groupBox3);
        }

        private void SetControlRightAlignedWidth(Control control)
        {
            if (control == null)
                return;
            control.Width = Math.Max(1, ClientSize.Width - control.Left - LayoutRightMargin);
        }

        private void RunOnUi(Action action)
        {
            if (action == null || IsDisposed || Disposing)
                return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(action);
                }
                catch (ObjectDisposedException)
                {
                }
                catch (InvalidOperationException)
                {
                }
                return;
            }
            action();
        }

        private bool Confirm(string title)
        {
            var no = TsmLangs.No;
            var result = MsgBox2.ShowDialog(this, title, TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, no);
            return result != no;
        }

        private void btnOffline_Click(object sender, EventArgs e)
        {
            if (!Confirm("Control State - Offline"))
                return;
            var handler = BtnOfflineClicked;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void btnLocal_Click(object sender, EventArgs e)
        {
            if (!Confirm("Control State - Local"))
                return;
            var handler = BtnLocalClicked;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void btnRestartSecsGem_Click(object sender, EventArgs e)
        {
            if (!Confirm("Restart [SECS/GEM]"))
                return;
            var handler = BtnRestartSecsGemClicked;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }

        private void btnRemote_Click(object sender, EventArgs e)
        {
        }

        private void btnRescanBarcode_Click(object sender, EventArgs e)
        {
        }

        private void btnRestartEdgePc_Click(object sender, EventArgs e)
        {
        }
    }
}
