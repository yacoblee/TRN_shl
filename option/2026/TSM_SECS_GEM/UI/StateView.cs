using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmStandardSecsGem.Main;
using TsmReference;

namespace TsmStandardSecsGem.UI
{
    public partial class StateView : Form
    {
        private const int LayoutRightMargin = 15;

        private static readonly Point SecsGemRestartWithBarcodeLocation = new Point(15, 649);
        private static readonly Point SecsGemStatusWithBarcodeLocation = new Point(12, 704);
        private static readonly Point GemControlWithBarcodeLocation = new Point(15, 954);
        private static readonly Point SecsGemRestartOnlyLocation = new Point(15, 18);
        private static readonly Point SecsGemStatusOnlyLocation = new Point(12, 73);
        private static readonly Point GemControlOnlyLocation = new Point(15, 323);

        public event TEvent BtnRescanBarcodeClicked;
        public event TEvent BtnRestartBarcodeInterfaceClicked;
        public event TEvent BtnOfflineClicked;
        public event TEvent BtnLocalClicked;
        public event TEvent BtnRemoteClicked;
        public event TEvent BtnRestartSecsGemClicked;

        public StateView()
        {
            InitializeComponent();
            ShowInTaskbar = false;

            Debugs.Get.TsmStandardSecsGem.Info();

            StartPosition = FormStartPosition.Manual;
            Location = new Point(Screen.PrimaryScreen.WorkingArea.Right - Width, Screen.PrimaryScreen.WorkingArea.Top);
            Height = Screen.PrimaryScreen.WorkingArea.Height;

            ApplyLanguage();
            ApplyResponsiveWidth();
        }
        /// <summary>
        /// KO: 상태창의 사용자 표시 문자열을 현재 TsmStandardSecsGem.Langs.Culture 기준으로 적용한다.
        /// EN: Applies state-view user-visible text using the current TsmStandardSecsGem.Langs.Culture.
        /// </summary>
        public void ApplyLanguage()
        {
            Text = L("StateViewTitle", "TSM Standard SECS/GEM");

            groupBox1.Text = L("SettingsBarcodeInterface", "Legacy Barcode Interface");
            groupBox2.Text = Langs.SecsGem;
            groupBox3.Text = L("StateControlState", "Control State");
            groupBox4.Text = L("StateLane2BarcodeInformation", "Lane 2 Barcode Information");
            groupBox5.Text = L("StateLane1BarcodeInformation", "Lane 1 Barcode Information");

            btnRescanBarcode.Text = L("StateRescanBarcode", "Rescan [Barcode]");
            btnRestartEdgePC.Text = L("StateRestartBarcodeInterface", "Restart [Barcode I/F]");
            btnRestartSecsGem.Text = L("StateRestartSecsGem", "Restart [SECS/GEM]");
            btnOffline.Text = L("StateOffline", "Offline");
            btnLocal.Text = L("StateLocal", "Local");
            btnRemote.Text = L("StateRemote", "Remote");

            label1.Text = L("StateBarcode", "Barcode");
            label2.Text = L("StateConnected", "Connected");
            label3.Text = L("StateHsmsIpPort", "HSMS IP && Port");
            label4.Text = L("StatePassiveMode", "Passive Mode");
            label5.Text = L("SettingsDeviceId", "Device ID");
            label6.Text = L("StateConnected", "Connected");
            label7.Text = L("StateEstablished", "Established");
            label8.Text = L("StateStatus", "STAT");
            label14.Text = L("StateControlState", "Control State");
            label17.Text = L("StateChannel", "Ch");
            label18.Text = L("StateTime", "Time");
            label19.Text = L("StateBarcode", "Barcode");
            label20.Text = L("StateMagazine", "Magazine");
            label25.Text = L("StateStatus", "STAT");
            label27.Text = L("StateChannel", "Ch");
            label28.Text = L("StateTime", "Time");
            label29.Text = L("StateBarcode", "Barcode");
            label30.Text = L("StateMagazine", "Magazine");
        }

        /// <summary>
        /// KO: TsmStandardSecsGem.Langs 리소스 문자열을 읽고 누락 시 fallback을 반환한다.
        /// EN: Reads a TsmStandardSecsGem.Langs resource string and returns the fallback when the key is missing.
        /// </summary>
        private static string L(string key, string fallback)
        {
            var value = Langs.ResourceManager.GetString(key, Langs.Culture);
            return string.IsNullOrEmpty(value) ? fallback : value;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Debugs.Get.TsmStandardSecsGem.Info();

            SetBarcodeInterfaceEnabled(CFG.Get.UseExternalBarcodeInterface);
            SetBarcodeInterfaceIpPort(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port);

            ctrSecsGemPassiveMode.SetOnOff(CFG.Get.PassiveMode);
            lblSecsGemIpPort.Text = $"{CFG.Get.IP}:{CFG.Get.Port}";
            lblDeviceIDValue.Text = $"{CFG.Get.DeviceID}";
        }

        public void UpdateSettings()
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            SetBarcodeInterfaceEnabled(CFG.Get.UseExternalBarcodeInterface);
            SetBarcodeInterfaceIpPort(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port);

            ctrSecsGemPassiveMode.SetOnOff(CFG.Get.PassiveMode);
            lblSecsGemIpPort.Text = $"{CFG.Get.IP}:{CFG.Get.Port}";
            lblDeviceIDValue.Text = $"{CFG.Get.DeviceID}";
        }

        /// <summary>
        /// 바코드 인터페이스 사용 여부를 상태 창에 반영한다.
        /// </summary>
        public void SetBarcodeInterfaceEnabled(bool enabled)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { enabled });

            ApplyBarcodeInterfacePanelVisibility(enabled);

            btnRestartEdgePC.Enabled = enabled;
            btnRescanBarcode.Enabled = enabled;
            lblIpPort.Text = enabled ? lblIpPort.Text : L("StateDisabled", "Disabled");

            if (!enabled)
            {
                ctrEdgePcConnected.SetOnOff(false);
            }
        }

        private void ApplyBarcodeInterfacePanelVisibility(bool enabled)
        {
            btnRestartEdgePC.Visible = enabled;
            btnRescanBarcode.Visible = enabled;
            groupBox1.Visible = enabled;
            groupBox4.Visible = enabled;
            groupBox5.Visible = enabled;

            btnRestartSecsGem.Location = enabled ? SecsGemRestartWithBarcodeLocation : SecsGemRestartOnlyLocation;
            groupBox2.Location = enabled ? SecsGemStatusWithBarcodeLocation : SecsGemStatusOnlyLocation;
            groupBox3.Location = enabled ? GemControlWithBarcodeLocation : GemControlOnlyLocation;

            ApplyResponsiveWidth();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            ApplyResponsiveWidth();
        }

        private void ApplyResponsiveWidth()
        {
            SetControlRightAlignedWidth(btnRestartEdgePC);
            SetControlRightAlignedWidth(btnRescanBarcode);
            SetControlRightAlignedWidth(groupBox1);
            SetControlRightAlignedWidth(groupBox5);
            SetControlRightAlignedWidth(groupBox4);
            SetControlRightAlignedWidth(btnRestartSecsGem);
            SetControlRightAlignedWidth(groupBox2);
            SetControlRightAlignedWidth(groupBox3);
        }

        private void SetControlRightAlignedWidth(Control control)
        {
            if (control == null)
            {
                return;
            }

            control.Width = Math.Max(1, ClientSize.Width - control.Left - LayoutRightMargin);
        }

        /// <summary>
        /// 바코드 인터페이스 접속 주소를 상태 창에 반영한다.
        /// </summary>
        public void SetBarcodeInterfaceIpPort(string ip, int port)
        {
            if (CFG.Get.UseExternalBarcodeInterface)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { ip, port });
            }
            else
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { BarcodeInterface = "Disabled", Endpoint = "Hidden" });
            }

            lblIpPort.Text = CFG.Get.UseExternalBarcodeInterface ? $"{ip}:{port}" : L("StateDisabled", "Disabled");
        }

        /// <summary>
        /// 바코드 인터페이스 연결 상태를 상태 창에 반영한다.
        /// </summary>
        public void SetBarcodeInterfaceConnected(bool connected)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { connected });

            ctrEdgePcConnected.SetOnOff(connected);
        }

        /// <summary>
        /// 바코드 인터페이스에서 수신한 Lane별 바코드 정보를 표시한다.
        /// </summary>
        public void SetBarcodeInterfaceBarcode(BarcodeInfo barcode)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetBarcodeInterfaceBarcode(barcode)));
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info(new { info = barcode.ToJson() });

            if (barcode.LaneNo == 1)
            {
                lblCh1.Text = barcode.LaneNo.ToString();
                lblTime1.Text = barcode.Time.ToString("HH:mm:ss.fff");
                lblBcd1.Text = barcode.Barcode;
                lblMgz1.Text = barcode.MagazineId;
                lblStat1.Text = barcode.IsOnline ? L("StateOnline", "ONLINE") : L("StateOfflineValue", "OFFLINE");
            }
            else
            {
                lblCh2.Text = barcode.LaneNo.ToString();
                lblTime2.Text = barcode.Time.ToString("HH:mm:ss.fff");
                lblBcd2.Text = barcode.Barcode;
                lblMgz2.Text = barcode.MagazineId;
                lblStat2.Text = barcode.IsOnline ? L("StateOnline", "ONLINE") : L("StateOfflineValue", "OFFLINE");
            }
        }

        public void SetSecsGemConnected(bool connected)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { connected });

            ctrSecsGemConnected.SetOnOff(connected);
        }

        public void SetSecsGemEstablished(bool established)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { established });

            ctrEstablished.SetOnOff(established);
        }

        public void SetSecsGemInitialized(bool initialized)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { initialized });

            ctrEstablished.SetOnOff(initialized);
        }

        public void SetSecsGemControlState(GEM2_STANDARD.ControlState state)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { state });

            switch (state)
            {
                case GEM2_STANDARD.ControlState.Offline:
                    {
                        lblControlState.Text = L("StateOffline", "Offline");
                        lblControlState.BackColor = Color.DarkRed;
                        lblControlState.ForeColor = Color.White;
                    }
                    break;

                case GEM2_STANDARD.ControlState.Local:
                    {
                        lblControlState.Text = L("StateOnlineLocal", "Online Local");
                        lblControlState.BackColor = Color.Goldenrod;
                        lblControlState.ForeColor = Color.Black;
                    }
                    break;

                case GEM2_STANDARD.ControlState.Remote:
                    {
                        lblControlState.Text = L("StateOnlineRemote", "Online Remote");
                        lblControlState.BackColor = Color.DarkGreen;
                        lblControlState.ForeColor = Color.White;
                    }
                    break;
            }
        }

        private void btnRescanBarcode_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Rescan [Barcode]", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { result });
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info();

            BtnRescanBarcodeClicked?.Invoke(this);
        }

        private void btnRestartEdgePc_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Restart [Barcode Interface]", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { result });
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info();

            BtnRestartBarcodeInterfaceClicked?.Invoke(this);
        }

        private void btnOffline_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Control State - Offline", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { result });
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info();

            BtnOfflineClicked?.Invoke(this);
        }

        private void btnLocal_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Control State - Local", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { result });
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info();

            BtnLocalClicked?.Invoke(this);
        }

        private void btnRemote_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Control State - Remote", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { result });
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info();

            BtnRemoteClicked?.Invoke(this);
        }

        private void btnRestartSecsGem_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Restart [SECS/GEM]", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.TsmStandardSecsGem.Info(new { result });
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info();

            BtnRestartSecsGemClicked?.Invoke(this);
        }
    }
}
