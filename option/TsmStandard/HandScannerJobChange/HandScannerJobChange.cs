using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

using TsmSerialPort;

namespace TsmStandard.HandScannerJobChange
{
    public class HandScannerJobChange
    {
        //private readonly NLogger6 _log = new NLogger6("Logs\\HandScannerJobChange","HandScannerJobChange");
        private readonly IRF _rf;
        private TSerialPort1 _port;
        private StatusView _view;

        public HandScannerJobChange(IRF rf)
        {
            _rf = rf;

            _view = new StatusView();
            _view.Show(_rf.MainForm);

            _port = new TSerialPort1("", "")
            {
                PortName = HandScannerSV.Get.PortName,
                BaudRate = HandScannerSV.Get.Boudrate,
                DataBits = 8,
                Parity = System.IO.Ports.Parity.Even,
                StopBits = System.IO.Ports.StopBits.None,
            };
            _port.PortOpened += _port_PortOpened;
            _port.Received += _port_Received;
            _port.Sent += _port_Sent;
            _port.Start(HandScannerSV.Get.PortName, HandScannerSV.Get.Boudrate);
            Logs.Get.HandScannerJobChange.Info($"[Port Info] {HandScannerSV.Get.PortName}, {HandScannerSV.Get.Boudrate}");
        }

        public void Dispose()
        {
            if (_port != null)
            {
                _port.Dispose();
                _port = null;
            }

            if(_view != null)
            {
                _view.Close();
                _view.Dispose();
                _view = null;
            }
        }

        private void _port_PortOpened(object s, bool opened)
        {
            _view.SetStateOpen(opened);
            Logs.Get.HandScannerJobChange.Info($"[Open] {opened}");
        }

        private void _port_Received(object s, string barcode)
        {
            Logs.Get.HandScannerJobChange.Info($"[Barcode] {barcode}");

            if (true)
            {

                _rf.ChangeJob(barcode);
                Logs.Get.HandScannerJobChange.Info($"[Job Change] {barcode}");
            }
        }

        private void _port_Sent(object s, string data)
        {
            
        }
    }
}
