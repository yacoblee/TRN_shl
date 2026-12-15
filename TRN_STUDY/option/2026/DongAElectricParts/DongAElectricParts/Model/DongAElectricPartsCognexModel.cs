using DongAElectricParts.Config;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;

namespace DongAElectricParts.Model
{
    public class DongAElectricPartsCognexModel : IDisposable
    {
        #region Event

        public event EventHandler<string> LogOccurred;
        public event EventHandler<bool> ConnectStateChanged;
        public event EventHandler<string> ModelCodeChanged;
        public event EventHandler NgOccurred;

        #endregion

        private int _ngCount = 0;

        private readonly object _bufferLock = new object();

        public bool IsConnect { get; private set; } = false;

        private List<char> _recvBuffer;

        private SerialPort _serial;
        private DongAElectricPartsConfig _cognexConfig;

        // 261019 jdh 연결시 Retry 추가
        private int _connectRetryCount = 3;

        public DongAElectricPartsCognexModel()
        {
            _recvBuffer = new List<char>();

            _cognexConfig = DongAElectricPartsConfig.Get;

            string[] portNames = SerialPort.GetPortNames();

            _serial = new SerialPort();
            if (portNames.Length > 0)
            {
                if (portNames.Contains(_cognexConfig.PortName))
                {
                    _serial.PortName = _cognexConfig.PortName;
                }
                else
                {
                    _serial.PortName = "COM1";
                }
            }
            else
            {
                _serial.PortName = "COM1";
            }
            _serial.BaudRate = _cognexConfig.GetBaudRate();
            _serial.DataBits = _cognexConfig.GetDataBits();
            _serial.Parity = _cognexConfig.GetParity();
            _serial.StopBits = _cognexConfig.GetStopBits();
            _serial.WriteTimeout = 1000;
            _serial.ReadTimeout = 1000;
        }

        public void Dispose()
        {
            Disconnect();
            _serial?.Dispose();
            _serial = null;
        }

        public void Connect()
        {
            LogOccurred?.Invoke(this, $"Cognex Connect");

            Disconnect();

            _serial.BaudRate = _cognexConfig.GetBaudRate();
            _serial.DataBits = _cognexConfig.GetDataBits();
            _serial.Parity = _cognexConfig.GetParity();
            _serial.StopBits = _cognexConfig.GetStopBits();

            string[] portNames = SerialPort.GetPortNames();
            if (portNames.Length > 0)
            {
                if (portNames.Contains(_cognexConfig.PortName))
                {
                    try
                    {
                        // 자동연결은 구현하지 않았음
                        _serial.PortName = _cognexConfig.PortName;
                        if (!_serial.IsOpen)
                        {
                            _serial.Open();
                            for (int i = 0; i < _connectRetryCount; i++)
                            {
                                try
                                {
                                    WriteScanner("GET DEVICE.TYPE");
                                    string data = _serial.ReadLine();
                                    if (data.Contains("\r")) { data = data.Replace("\r", ""); }
                                    if (data.Contains(_cognexConfig.GetModelName()))
                                    {
                                        _serial.DataReceived += _serial_DataReceived;
                                        IsConnect = true;
                                        OnConnectStateChanged(IsConnect);
                                        LogOccurred?.Invoke(this, $"Cognex Scanner Connected.");
                                        break;
                                    }
                                }
                                catch (Exception ex1)
                                {
                                    LogOccurred?.Invoke(this, $"Cognex Connect Error {ex1.Message}");
                                }
                            }
                            if (!IsConnect)
                            {
                                Disconnect();
                                LogOccurred?.Invoke(this, $"Cognex Connect Error (COM Port Error)");
                            }
                        }
                    }
                    catch (Exception ex2)
                    {
                        Disconnect();
                        LogOccurred?.Invoke(this, $"Cognex Connect Error {ex2.Message}");
                    }
                }
                else
                {
                    LogOccurred?.Invoke(this, $"Cognex Connect Error (COM Port Error)");
                    return;
                }
            }
            else
            {
                LogOccurred?.Invoke(this, $"Cognex Connect Error (COM Port Error)");
                return;
            }
        }
        private void OnConnectStateChanged(bool isConnect)
        {
            ConnectStateChanged?.Invoke(this, isConnect);
        }

        public void Disconnect()
        {
            try
            {
                LogOccurred?.Invoke(this, $"Cognex Disconnect");

                if (_serial != null)
                {
                    _serial.DataReceived -= _serial_DataReceived;

                    if (_serial.IsOpen) { _serial.Close(); }
                }
            }
            catch (Exception ex)
            {
                LogOccurred?.Invoke(this, $"Cognex Disconnect Error: {ex.Message}");
            }
            finally
            {
                lock (_bufferLock)
                {
                    _recvBuffer.Clear();
                }

                IsConnect = false;
                OnConnectStateChanged(IsConnect);
            }
        }
        private void WriteScanner(string msg)
        {
            if (!_serial.IsOpen) { return; }
            _serial.Write($"||>{msg}\r\n");
        }

        private void _serial_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (!_serial.IsOpen) { return; }

                if (!_cognexConfig.UseBarcode) { return; }

                lock (_bufferLock)
                {
                    //string msg = Encoding.UTF8.GetString(e);
                    string msg = _serial.ReadExisting();
                    LogOccurred?.Invoke(this, $"[Recv] {msg}");

                    for (int i = 0; i < msg.Length; i++)
                    {
                        _recvBuffer.Add(msg[i]);
                        if (_recvBuffer.Count >= 1024) { _recvBuffer.RemoveAt(0); }
                    }

                    // \r\n을 포함하고 있는지 확인
                    if (!_recvBuffer.Contains('\r') || !_recvBuffer.Contains('\n')) { return; }

                    // \r\n으로 끝나는지 확인
                    int newLineIndex = _recvBuffer.IndexOf('\n');
                    if (newLineIndex <= 0)
                    {
                        _recvBuffer.Clear();
                        return;
                    }
                    if (_recvBuffer[newLineIndex - 1] != '\r' || _recvBuffer[newLineIndex] != '\n') { return; }
                    int recvLen = _recvBuffer.Count - 1;
                    if (recvLen > newLineIndex)
                    {
                        _recvBuffer.RemoveRange(newLineIndex, recvLen - newLineIndex);
                    }

                    // 버퍼를 문자열로 만들기
                    string tempBarcode = "";
                    for (int i = 0; i < _recvBuffer.Count; i++) { tempBarcode += _recvBuffer[i]; }
                    string[] tempBarcodeArray = tempBarcode.Split('\n');

                    string modelCode = "";
                    for (int i = 0; i < tempBarcodeArray.Length; i++)
                    {
                        // 모델 코드 검사
                        if (!tempBarcodeArray[i].Contains('\r')) { continue; }

                        tempBarcodeArray[i] = tempBarcodeArray[i].Replace("\r", "");

                        // NG 검사: NG일 경우 break;
                        if (tempBarcodeArray[i] == "NG")
                        {
                            modelCode = "NG";
                            _recvBuffer.Clear();
                            break;
                        }

                        // 공백이 있는지 검사
                        if (tempBarcodeArray[i].Contains(' '))
                        {
                            // 공백으로 split
                            string[] spliteTempBarcodeArray = tempBarcodeArray[i].Split(' ');
                            string sTemp = spliteTempBarcodeArray[0];
                            // 모델명 글자수가 맞는지 확인
                            if (sTemp.Length == _cognexConfig.ModelStringLength)
                            {
                                // 들어온 모델 코드를 첫번째로 설정
                                modelCode = sTemp;
                                break;
                            }
                        }
                    }

                    // NG가 아니지만 모델 코드를 못찾았을 경우 (정상적인 바코드가 아닐 경우 혹은 모델명 글자수가 안맞아서 못찾은 경우)
                    if (modelCode == "")
                    {
                        _recvBuffer.Clear();
                        LogOccurred?.Invoke(this, $"[Error] Not Found Model Code: {tempBarcode}");
                    }
                    else if (modelCode == "NG")
                    {
                        if (_ngCount < _cognexConfig.ScanErrorCount)
                        {
                            _ngCount++;
                            LogOccurred?.Invoke(this, $"Barcode NG Occurred [{_ngCount}/{_cognexConfig.ScanErrorCount}]");
                            Rescan();
                        }
                        else
                        {
                            _ngCount = 0;
                            // asd
                            OnNgOccurred();
                        }
                    }
                    else
                    {
                        _ngCount = 0;
                        _recvBuffer.Clear();
                        OnModelCodeChanged(modelCode);
                    }
                }
            }
            catch (Exception ex)
            {
                LogOccurred?.Invoke(this, $"[Error] {ex.Message}");
            }
        }

        private void OnNgOccurred()
        {
            NgOccurred?.Invoke(this, EventArgs.Empty);
        }
        private void OnModelCodeChanged(string barcode)
        {
            ModelCodeChanged?.Invoke(this, barcode);
        }

        public void Rescan()
        {
            LogOccurred?.Invoke(this, $"Rescan");
            WriteScanner("TRIGGER ON");
        }

        public void ManualBarcodeInput(string barcode)
        {
            if (_cognexConfig.UseMes)
            {
                if (barcode == null || barcode == "") { return; }

                OnModelCodeChanged(barcode);
            }
        }

    }

}