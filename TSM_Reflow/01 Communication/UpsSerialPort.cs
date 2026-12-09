using System;
using System.Collections.Generic;
using System.Text;
using System.IO.Ports;
using System.Windows.Forms;
using System.Threading;
using TsmReference;

namespace TSM_Reflow
{
    public partial class UpsSerialPort : SerialPort
    {
        #region variables
        private Main _main;
        public System.Windows.Forms.Timer _sendingRequestMessageTimer;

        private string _inputData = string.Empty;
        private string[] _upsInfo;
        private int _errorCount;
        private bool _isDataSent;
        #endregion

        #region Main Process
        public UpsSerialPort(Main main, string port)
        {
            Debugs.Get.UpsSerialPort.Info();

            _main = main;
            PortName = port;
            BaudRate = 9600;
            Parity = Parity.None;
            StopBits = StopBits.One;
            DataReceived += This_PortDataReceived;

            _sendingRequestMessageTimer = new System.Windows.Forms.Timer();
            _sendingRequestMessageTimer.Enabled = true;
            _sendingRequestMessageTimer.Interval = 1000;
            _sendingRequestMessageTimer.Tick += _sendingRequestMessageTimer_Tick;

            try
            {
                Open();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMIException.Error(ex);
                Debugs.Get.UpsSerialPort.Error(ex);
                main.SetUPSError = true;
            }
        }

        public void BeginCommunication()
        {
            Debugs.Get.UpsSerialPort.Info();

            SendRequestMessage();

            _sendingRequestMessageTimer.Start();
        }

        public void EndCommunication()
        {
            Debugs.Get.UpsSerialPort.Info();

            if (_sendingRequestMessageTimer != null)
            {
                _sendingRequestMessageTimer.Enabled = false;
                _sendingRequestMessageTimer.Dispose();
                _sendingRequestMessageTimer = null;
            }

            if (IsOpen)
            {
                DiscardInBuffer();
                DiscardOutBuffer();
                System.Threading.Tasks.Task.Factory.StartNew(() => Close())?.Wait();
            }
        }

        public void SendRequestMessage()
        {
            if (!IsOpen)
            {
                return;
            }

            Debugs.Get.UpsSerialPort.Info();
            try
            {
                _inputData = string.Empty;
                var sndData =  "Q1" + (char)0x0D;
                WriteLine(sndData);
                Debugs.Get.UpsSerialPort.Info($"SD : {sndData}");
            }
            catch (Exception ex)
            {
                Debugs.Get.MMIException.Error(ex);
                Debugs.Get.UpsSerialPort.Error(ex);
            }

            if (_isDataSent)
            {
                _errorCount++;
                if (_errorCount == 30)
                {
                    _main.SetUPSError = true;
                }
            }
            _isDataSent = true;
        }

        private void This_PortDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Debugs.Get.UpsSerialPort.Info();

            var inputData = "";
            try
            {
                inputData = ReadExisting();
                Debugs.Get.UpsSerialPort.Info($"RD : {inputData}");
                _isDataSent = false;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMIException.Error(ex);
                Debugs.Get.UpsSerialPort.Error(ex);
                return;
            }

            if (inputData != string.Empty)
            {
                _inputData += inputData;
                _upsInfo = _inputData.Trim().Split(' ');
                Debugs.Get.UpsSerialPort.Info($"UPS Data : {_upsInfo?.ToJson()}");

                if (_upsInfo != null && _upsInfo.Length >= 8)
                {
                    try
                    {
                        _main.SetUPSValue = (float)Convert.ToDouble(_upsInfo[5]);
                        _errorCount = 0;
                        _main.SetUPSError = false;
                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.MMIException.Error(ex);
                        Debugs.Get.UpsSerialPort.Error(ex);
                        _main.SetUPSValue = 0f;
                    }
                    _inputData = string.Empty;
                }
                else
                {
                    _errorCount++;
                    Debugs.Get.UpsSerialPort.Error($"_errorCount = {_errorCount}");
                    if (_errorCount == 30)
                    {
                        _main.SetUPSError = true;
                        _inputData = string.Empty;
                    }
                }
            }
            else
            {
                _errorCount++;
                Debugs.Get.UpsSerialPort.Error($"_errorCount = {_errorCount}");
                if (_errorCount == 30)
                {
                    _main.SetUPSError = true;
                    _inputData = string.Empty;
                }
            }
        }

        private void _sendingRequestMessageTimer_Tick(object sender, EventArgs e)
        {
            SendRequestMessage();
        } 
        #endregion

    }
}
