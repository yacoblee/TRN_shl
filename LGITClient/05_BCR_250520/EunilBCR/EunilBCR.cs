using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;
using KeyenceCommandEthernet;
using System.Drawing;

namespace LgitClient.BCR_250520
{
    public class EunilBCR : IBCR
    {
        public event TEvent<string> BarcodeChanged;
        public event TEvent<bool> ConnectedChanged;
        public event TEvent<bool> BCRUsedChanged;

        public bool BCRUSed => EunilBCRCfg.Get.UseBCR;

        public bool Connected { get; set; }
        public string Barcode { get; set; }
        public Point StateViewLocation => FrmStateView?.Location ?? new Point(0, 0);

        private KeyenceCommandEthernet.KeyenceCommandEthernet _scannerSocket;
        private EunilBcrStateViewer FrmStateView;

        private IMain _iMain;

        public EunilBCR(IMain iMain)
        {
            Debugs.Get.LgitGmBCR.Info();
            _iMain = iMain;

            if (FrmStateView == null)
            {
                FrmStateView = new EunilBcrStateViewer();
                FrmStateView.Location = LocationCfg.Get.BCRStateViewLocation;
                FrmStateView.Show(_iMain.This);
            }

            OnBCRUsedChanged(EunilBCRCfg.Get.UseBCR);
        }

        public void Dispose()
        {
            Debugs.Get.LgitGmBCR.Info();

            StopScannerSocket();

            if (FrmStateView != null)
            {
                LocationCfg.Get.BCRStateViewLocation = FrmStateView.Location;
                LocationCfg.Set();

                FrmStateView.Close();
                FrmStateView.Dispose();
                FrmStateView = null;
            }
        }

        public void Start()
        {
            Debugs.Get.LgitGmBCR.Info();
            StartScannerSocket();
        }

        public void Stop()
        {
            Debugs.Get.LgitGmBCR.Info();
            StopScannerSocket();
        }

        public void SetSMEMA(bool on)
        {
            Debugs.Get.LgitGmBCR.Info(new {on});

            FrmStateView?.SetSmema_Y601(on);
        }

        public void SetTrigger(bool on)
        {
            Debugs.Get.LgitGmBCR.Info(new {on});
            
            FrmStateView?.SetTrigger_X1400(on);

            if (on)
            {
                _scannerSocket?.DoScan();
            }
        }

        public void ShowDialog_Settings()
        {
            Debugs.Get.LgitGmBCR.Info();

            var dlg = new EunilBcrSettingDialog();
            dlg.ShowDialog(_iMain.This);
            dlg.Dispose();

            OnBCRUsedChanged(EunilBCRCfg.Get.UseBCR);
        }

        private void StartScannerSocket()
        {
            Debugs.Get.LgitGmBCR.Info(new {EunilBCRCfg.Get.IPAddress, EunilBCRCfg.Get.PortNo});

            if (_scannerSocket == null)
            {
                _scannerSocket = new KeyenceCommandEthernet.KeyenceCommandEthernet(
                    0,
                    EunilBCRCfg.Get.IPAddress,
                    EunilBCRCfg.Get.PortNo.ToString());

                _scannerSocket.Connected += _scannerSocket_Connected;
                _scannerSocket.MessageReceived += _scannerSocket_MessageReceived;
                _scannerSocket.MessageSent += _scannerSocket_MessageSent;

                _scannerSocket.BeginSocket();
            }
        }

        private void StopScannerSocket()
        {
            Debugs.Get.LgitGmBCR.Info();

            if (_scannerSocket != null)
            {
                _scannerSocket.Dispose();
                _scannerSocket = null;
            }
        }

        private void _scannerSocket_Connected(object s, bool connected)
        {
            Debugs.Get.LgitGmBCR.Info(new {connected});

            OnConnectedChanged(connected);
        }

        private void _scannerSocket_MessageReceived(object s, string bcd)
        {
            Debugs.Get.LgitGmBCR.Info(new { bcd });

            OnBarcodeChanged(bcd);
        }

        private void _scannerSocket_MessageSent(object s, string msg)
        {
            Debugs.Get.LgitGmBCR.Info(new {msg});

        }

        protected void OnConnectedChanged(bool connected)
        {
            if (Connected != connected)
            {
                Connected = connected;
                ConnectedChanged?.Invoke(this, connected);

                FrmStateView?.SetConnected(connected);
            }
        }

        protected void OnBarcodeChanged(string bcd)
        {
            if (!EunilBCRCfg.Get.UseBCR)
            {
                bcd = "BCROFF";
            }
            Barcode = bcd;
            BarcodeChanged?.Invoke(this, bcd);

            FrmStateView?.SetBCD(bcd);
        }

        protected virtual void OnBCRUsedChanged(bool used)
        {
            BCRUsedChanged?.Invoke(this, used);
        }
    }
}
