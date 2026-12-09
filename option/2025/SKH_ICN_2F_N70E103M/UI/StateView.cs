using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace SKH_ICN_2F_N70E103M
{
    public partial class StateView : Form
    {
        public event TEvent BtnRescanBarcodeClicked;
        public event TEvent BtnRestartEdgePcClicked;
        public event TEvent BtnOfflineClicked;
        public event TEvent BtnLocalClicked;
        public event TEvent BtnRemoteClicked;
        public event TEvent BtnRestartSecsGemClicked;

        public StateView()
        {
            InitializeComponent();

            Debugs.Get.SKHICN2.Info();

            StartPosition = FormStartPosition.Manual;
            Location = new Point(Screen.PrimaryScreen.WorkingArea.Right - Width, Screen.PrimaryScreen.WorkingArea.Top);
            Height = Screen.PrimaryScreen.WorkingArea.Height;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Debugs.Get.SKHICN2.Info();

            lblIpPort.Text = $"{CFG.Get.EdgePcAddress.IP}:{CFG.Get.EdgePcAddress.Port}";

            ctrSecsGemPassiveMode.SetOnOff(CFG.Get.PassiveMode);
            lblSecsGemIpPort.Text = $"{CFG.Get.IP}:{CFG.Get.Port}";
            lblDeviceIDValue.Text = $"{CFG.Get.DeviceID}";
        }

        public void UpdateSettings()
        {
            Debugs.Get.SKHICN2.Info();

            lblIpPort.Text = $"{CFG.Get.EdgePcAddress.IP}:{CFG.Get.EdgePcAddress.Port}";

            ctrSecsGemPassiveMode.SetOnOff(CFG.Get.PassiveMode);
            lblSecsGemIpPort.Text = $"{CFG.Get.IP}:{CFG.Get.Port}";
            lblDeviceIDValue.Text = $"{CFG.Get.DeviceID}";
        }

        public void SetEdgePcIpPort(string ip, int port)
        {
            Debugs.Get.SKHICN2.Info(new { ip, port });

            lblIpPort.Text = $"{ip}:{port}";
        }

        public void SetEdgePcConnected(bool connected)
        {
            Debugs.Get.SKHICN2.Info(new { connected });

            ctrEdgePcConnected.SetOnOff(connected);
        }

        public void SetEdgePcBarcode(BarcodeInfo barcode)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetEdgePcBarcode(barcode)));
                return;
            }

            Debugs.Get.SKHICN2.Info(new { info = barcode.ToJson() });

            if (barcode.LaneNo == 1)
            {
                lblCh1.Text = barcode.LaneNo.ToString();
                lblTime1.Text = barcode.Time.ToString("HH:mm:ss.fff");
                lblBcd1.Text = barcode.Barcode;
                lblMgz1.Text = barcode.MagazineId;
                lblStat1.Text = barcode.IsOnline ? "ONLINE" : "OFFLINE";
            }
            else
            {
                lblCh2.Text = barcode.LaneNo.ToString();
                lblTime2.Text = barcode.Time.ToString("HH:mm:ss.fff");
                lblBcd2.Text = barcode.Barcode;
                lblMgz2.Text = barcode.MagazineId;
                lblStat2.Text = barcode.IsOnline ? "ONLINE" : "OFFLINE";
            }
        }

        public void SetSecsGemConnected(bool connected)
        {
            Debugs.Get.SKHICN2.Info(new { connected });

            ctrSecsGemConnected.SetOnOff(connected);
        }

        public void SetSecsGemEstablished(bool established)
        {
            Debugs.Get.SKHICN2.Info(new { established });

            ctrEstablished.SetOnOff(established);
        }

        public void SetSecsGemInitialized(bool initialized)
        {
            Debugs.Get.SKHICN2.Info(new { initialized });

            ctrEstablished.SetOnOff(initialized);
        }

        public void SetSecsGemControlState(GEM2.ControlState state)
        {
            Debugs.Get.SKHICN2.Info(new { state });

            switch (state)
            {
                case GEM2.ControlState.Offline:
                {
                    lblControlState.Text = "Offline";
                    lblControlState.BackColor = Color.DarkRed;
                    lblControlState.ForeColor = Color.White;
                }
                break;

                case GEM2.ControlState.Local:
                {
                    lblControlState.Text = "Online Local";
                    lblControlState.BackColor = Color.Goldenrod;
                    lblControlState.ForeColor = Color.Black;
                }
                break;

                case GEM2.ControlState.Remote:
                {
                    lblControlState.Text = "Online Remote";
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
                Debugs.Get.SKHICN2.Info(new { result });
                return;
            }

            Debugs.Get.SKHICN2.Info();

            BtnRescanBarcodeClicked?.Invoke(this);
        }

        private void btnRestartEdgePc_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Restart [Edge PC]", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.SKHICN2.Info(new { result });
                return;
            }

            Debugs.Get.SKHICN2.Info();

            BtnRestartEdgePcClicked?.Invoke(this);
        }

        private void btnOffline_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Control State - Offline", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.SKHICN2.Info(new { result });
                return;
            }

            Debugs.Get.SKHICN2.Info();

            BtnOfflineClicked?.Invoke(this);
        }

        private void btnLocal_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Control State - Local", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.SKHICN2.Info(new { result });
                return;
            }

            Debugs.Get.SKHICN2.Info();

            BtnLocalClicked?.Invoke(this);
        }

        private void btnRemote_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Control State - Remote", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.SKHICN2.Info(new { result });
                return;
            }

            Debugs.Get.SKHICN2.Info();

            BtnRemoteClicked?.Invoke(this);
        }

        private void btnRestartSecsGem_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, "Restart [SECS/GEM]", TsmLangs.WouldYouLikeToContinue, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                Debugs.Get.SKHICN2.Info(new { result });
                return;
            }

            Debugs.Get.SKHICN2.Info();

            BtnRestartSecsGemClicked?.Invoke(this);
        }
    }
}
