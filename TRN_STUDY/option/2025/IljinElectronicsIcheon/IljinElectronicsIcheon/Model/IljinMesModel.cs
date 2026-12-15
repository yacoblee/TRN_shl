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
    public class IljinMesModel : IDisposable
    {
        #region Config

        private IljinMesConfig _config;

        public bool IsPassiveMode
        {
            get
            {
                return _config.IsPassiveMode;
            }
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
            get
            {
                return _config.UseAutoStart;
            }
            set
            {
                if (_config.UseAutoStart != value)
                {
                    _config.UseAutoStart = value;
                }
            }
        }
        public bool UseMes
        {
            get
            {
                return _config.UseMes;
            }
            set
            {
                if (_config.UseMes != value)
                {
                    _config.UseMes = value;
                }
            }
        }
        public string Ip
        {
            get
            {
                return _config.Ip;
            }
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
            get
            {
                return _config.Port;
            }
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
            get
            {
                return _config.ReconnectInterval;
            }
            set
            {
                if (_config.ReconnectInterval != value)
                {
                    _config.ReconnectInterval = value;
                }
            }
        }
        public int Timeout
        {
            get
            {
                return _config.Timeout;
            }
            set
            {
                if (_config.Timeout != value)
                {
                    _config.Timeout = value;
                }
            }
        }
        public int ResendCount
        {
            get
            {
                return _config.ResendCount;
            }
            set
            {
                if (_config.ResendCount != value)
                {
                    _config.ResendCount = value;
                }
            }
        }
        public string EquipmentId
        {
            get
            {
                return _config.EquipmentId;
            }
            set
            {
                if (_config.EquipmentId != value)
                {
                    _config.EquipmentId = value;
                }
            }
        }
        public string Side
        {
            get
            {
                return _config.Side;
            }
            set
            {
                if (_config.Side != value)
                {
                    _config.Side = value;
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

        private readonly List<string> _tokens = new List<string>();
        private readonly object _bufferLock = new object();
        private string _currentToken = "";

        private readonly Queue<MesSendItem> _sendQueue = new Queue<MesSendItem>();
        private MesSendItem _currentItem = null;
        private readonly object _queueLock = new object();
        private System.Timers.Timer _timeoutTimer;

        public IljinMesModel(IljinMesConfig config)
        {
            _config = config;

            _iljinTcp = new IljinTcp();
            _iljinTcp.StartStateChanged += OnStartStateChanged;
            _iljinTcp.ConnectStateChanged += OnConnectStateChanged;
            _iljinTcp.LogOccurred += OnLogOccurred;
            _iljinTcp.AlarmOccurred += OnAlarmOccurred;
            _iljinTcp.DataReceived += OnDataReceived;

            _timeoutTimer = new System.Timers.Timer();
            _timeoutTimer.Interval = Timeout;
            _timeoutTimer.Elapsed += TimeoutCheck;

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
                // M3/L2250/311294703597/311294703597/BOT/20250822101422/OK/GOOD/OK/정상처리/
                // M3/설비ID/대표바코드/서브바코드1/SIDe/시간(년월일시분초)/OK/GOOD/MES처리결과/메시지/ 
                MesMessage message = null;
                lock (_bufferLock)
                {
                    string msg = Encoding.UTF8.GetString(e);
                    LogOccurred?.Invoke(this, $"[Recv] {msg}");
                    string ret = ParsingData(msg);
                    if (ret.Split('/').Length == 11)
                    {
                        string[] splitRet = ret.Remove(ret.Length - 1, 1).Split('/');
                        message = new MesMessage()
                        {
                            Command = splitRet[0],
                            EuipmentId = splitRet[1],
                            MainBarcode = splitRet[2],
                            SubBarcode = splitRet[3],
                            Side = splitRet[4],
                            Time = splitRet[5],
                            Result = splitRet[6],
                            ResultMessage = splitRet[7],
                            MesResult = splitRet[8],
                            MesResultMessage = splitRet[9]
                        };

                        if (message != null)
                        {
                            HandleReturn(message);
                        }

                        DataReceived?.Invoke(this, msg);
                    }
                }
            }
            catch (Exception)
            {
            }
        }
        private void HandleReturn(MesMessage message)
        {
            lock (_queueLock)
            {
                if (_currentItem == null) return;

                _timeoutTimer.Stop();

                _sendQueue.Dequeue();
                _currentItem = null;

                TrySendNext();
            }
        }
        private void TimeoutCheck(object sender, EventArgs e)
        {
            lock (_queueLock)
            {
                if (_currentItem == null) { return; }

                var elapsed = (DateTime.Now - _currentItem.SendTime).TotalMilliseconds;

                if (elapsed < Timeout) { return; }

                if (_currentItem.RetryCount >= ResendCount)
                {
                    _timeoutTimer.Stop();

                    AlarmOccurred?.Invoke(this,
                        new IljinAlarm(IljinAlarmInfo.TcpTimeoutError, "MES Timeout"));

                    _sendQueue.Dequeue();
                    _currentItem = null;

                    TrySendNext();
                }
                else
                {
                    _currentItem.RetryCount++;
                    _currentItem.SendTime = DateTime.Now;

                    LogOccurred?.Invoke(this, $"Retry {_currentItem.RetryCount}");

                    _iljinTcp.Send(_currentItem.Message);
                }
            }
        }

        private string ParsingData(string data)
        {
            string result = "";

            foreach (char ch in data)
            {
                if (ch == '/')
                {
                    // 토큰 하나 완성
                    _tokens.Add(_currentToken);
                    _currentToken = "";

                    // M3부터 시작하는 메시지만 인정
                    if (_tokens.Count == 1 && _tokens[0] != "M3")
                    {
                        _tokens.Clear();
                        continue;
                    }

                    // 메시지 완성 조건
                    if (_tokens.Count == 10)
                    {
                        // 1개만 처리
                        result = string.Join("/", _tokens) + "/";
                        _tokens.Clear();
                        break;
                    }
                }
                else
                {
                    _currentToken += ch;
                }
            }

            return result;
        }
        public void Start()
        {
            if (IPAddress.TryParse(Ip, out IPAddress ip))
            {
                LogOccurred?.Invoke(this, $"MES Connect Start");
                _iljinTcp.IsPassiveMode = IsPassiveMode;
                _iljinTcp.Ip = ip;
                _iljinTcp.Port = Port;
                _iljinTcp.ReconnectInterval = ReconnectInterval;
                _iljinTcp.Start();
            }
            else
            {
                LogOccurred?.Invoke(this, $"MES Start Error");
            }
        }
        public void Send(string msg)
        {
            if (!UseMes) { return; }

            LogOccurred?.Invoke(this, $"[Send] {msg}");

            var item = new MesSendItem
            {
                Message = msg,
                RetryCount = 0
            };

            lock (_queueLock)
            {
                _sendQueue.Enqueue(item);
                TrySendNext();
            }
        }
        private void TrySendNext()
        {
            if (_currentItem != null) { return; }
            if (_sendQueue.Count == 0) { return; }
            if (!_iljinTcp.IsConnected) { return; }

            _currentItem = _sendQueue.Peek();
            _currentItem.SendTime = DateTime.Now;

            _iljinTcp.Send(_currentItem.Message);

            _timeoutTimer.Interval = Timeout;
            _timeoutTimer.Start();
        }

        public void Save()
        {
            LogOccurred?.Invoke(this, $"MES Data Save");
            _config.Save();
        }




    }
    class MesSendItem
    {
        public string Message { get; set; }
        public int RetryCount { get; set; }
        public DateTime SendTime { get; set; }
    }
    public class MesMessage
    {
        public string Command { get; set; }
        public string EuipmentId { get; set; }
        public string MainBarcode { get; set; }
        public string SubBarcode { get; set; }
        public string Side { get; set; }
        public string Time { get; set; }
        public string Result { get; set; }
        public string ResultMessage { get; set; }
        public string MesResult { get; set; }
        public string MesResultMessage { get; set; }
    }

    public static class IljinMesSideType
    {
        public const string TOP = "TOP";
        public const string BOT = "BOT";
    }
}