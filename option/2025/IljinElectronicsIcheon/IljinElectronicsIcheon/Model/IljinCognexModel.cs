using IljinElectronicsIcheon.Data;
using IljinElectronicsIcheon.Lib;
using IljinElectronicsIcheon.View;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IljinElectronicsIcheon.Model
{
    public class IljinCognexModel : IDisposable
    {
        #region Config

        private IljinCognexConfig _config;

        public bool IsPassiveMode
        {
            get { return _config.IsPassiveMode; }
            set
            {
                if (_config.IsPassiveMode != value)
                {
                    _config.IsPassiveMode = value;
                }
            }
        }
        public bool UseAutoStart
        {
            get { return _config.UseAutoStart; }
            set
            {
                if (_config.UseAutoStart != value)
                {
                    _config.UseAutoStart = value;
                }
            }
        }
        public bool UseBarcode
        {
            get { return _config.UseBarcode; }
            set
            {
                if (_config.UseBarcode != value)
                {
                    _config.UseBarcode = value;
                }
            }
        }
        public string Ip
        {
            get { return _config.Ip; }
            set
            {
                if (_config.Ip != value)
                {
                    _config.Ip = value;
                }
            }
        }
        public int Port
        {
            get { return _config.Port; }
            set
            {
                if (_config.Port != value)
                {
                    _config.Port = value;
                }
            }
        }
        public int ReconnectInterval
        {
            get { return _config.ReconnectInterval; }
            set
            {
                if (_config.ReconnectInterval != value)
                {
                    _config.ReconnectInterval = value;
                }
            }
        }

        #endregion

        #region Event

        public event EventHandler<string> LogOccurred;
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> DataReceived;
        public event EventHandler<IljinAlarm> AlarmOccurred;

        #endregion

        private readonly IljinTcp _iljinTcp;

        public bool IsStarted => _iljinTcp.IsStarted;
        public bool IsConnected => _iljinTcp.IsConnected;

        private readonly object _bufferLock = new object();

        List<char> _recvBuffer;

        public IljinCognexModel(IljinCognexConfig config)
        {
            _config = config;

            _recvBuffer = new List<char>();

            _iljinTcp = new IljinTcp();
            _iljinTcp.StartStateChanged += OnStartStateChanged;
            _iljinTcp.ConnectStateChanged += OnConnectStateChanged;
            _iljinTcp.LogOccurred += OnLogOccurred;
            _iljinTcp.AlarmOccurred += OnAlarmOccurred;
            _iljinTcp.DataReceived += OnDataReceived;

            if (UseAutoStart && IPAddress.TryParse(Ip, out IPAddress ipAddress)) { Start(); }
        }
        public void Dispose()
        {
            if (_iljinTcp != null)
            {
                _iljinTcp.StartStateChanged -= OnStartStateChanged;
                _iljinTcp.ConnectStateChanged -= OnConnectStateChanged;
                _iljinTcp.LogOccurred -= OnLogOccurred;
                _iljinTcp.AlarmOccurred -= OnAlarmOccurred;
                _iljinTcp.DataReceived -= OnDataReceived;
                _iljinTcp.Dispose();
            }
        }

        private void OnStartStateChanged(object sender, EventArgs e)
        {
            StartStateChanged?.Invoke(this, e);
        }
        private void OnConnectStateChanged(object sender, EventArgs e)
        {
            ConnectStateChanged?.Invoke(this, e);
        }
        private void OnLogOccurred(object sender, string e)
        {
            LogOccurred?.Invoke(this, e);
        }
        private void OnAlarmOccurred(object sender, IljinAlarm e)
        {
            AlarmOccurred?.Invoke(this, e);
        }
        private void OnDataReceived(object sender, byte[] e)
        {
            try
            {
                string msg = Encoding.UTF8.GetString(e);
                LogOccurred?.Invoke(this, $"[Recv] {msg}");

                lock (_bufferLock)
                {
                    for (int i = 0; i < msg.Length; i++)
                    {
                        _recvBuffer.Add(msg[i]);
                        if (_recvBuffer.Count >= 1024) { _recvBuffer.RemoveAt(0); }
                    }

                    // \r\n을 포함하고 있는지 확인
                    if (!_recvBuffer.Contains('\r') || !_recvBuffer.Contains('\n')) { return; }

                    string barcode = "";
                    // NG 파싱
                    if (_recvBuffer.Count < 4) { return; }
                    if (_recvBuffer[_recvBuffer.LastIndexOf('\r') - 2] == 'N' && _recvBuffer[_recvBuffer.LastIndexOf('\r') - 1] == 'G')
                    {
                        barcode = "NG";
                        _recvBuffer.Clear();
                    }

                    if (barcode != "NG")
                    {
                        if (_recvBuffer.Count < 14) { return; }

                        // 데이터 파싱
                        List<char> tempBuffer = new List<char>();
                        for (int i = 0; i < 12; i++)
                        {
                            tempBuffer.Add(_recvBuffer[_recvBuffer.LastIndexOf('\r') - 12 + i]);
                        }
                        _recvBuffer.Clear();

                        // 데이터 조합
                        for (int i = 0; i < tempBuffer.Count; i++)
                        {
                            barcode += tempBuffer[i];
                        }
                    }

                    if (UseBarcode)
                    {
                        DataReceived?.Invoke(this, barcode);
                    }
                }
            }
            catch (Exception ex)
            {
                LogOccurred?.Invoke(this, $"[Error] {ex.Message}");
            }
        }

        public void Start()
        {
            if (IPAddress.TryParse(Ip, out IPAddress ip))
            {
                LogOccurred?.Invoke(this, $"Cognex Connect Start");
                _iljinTcp.IsPassiveMode = IsPassiveMode;
                _iljinTcp.Ip = ip;
                _iljinTcp.Port = Port;
                _iljinTcp.ReconnectInterval = ReconnectInterval;
                _iljinTcp.Start();
            }
            else
            {
                LogOccurred?.Invoke(this, $"Cognex Start Error");
            }
        }

        public void Save()
        {
            LogOccurred?.Invoke(this, $"Cognex Data Save");
            _config.Save();
        }

    }


}