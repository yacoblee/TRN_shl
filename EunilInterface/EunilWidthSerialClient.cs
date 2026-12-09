using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using EunilInterface.Settings;
using EunilInterface.Utils;
using System.Timers;

namespace EunilInterface
{
    /// <summary>
    /// 은일 설비와 RS232C 통신을 담당하는 클래스입니다.
    ///
    /// 통신 사양:
    /// - 통신속도: 19200
    /// - 패리티: Odd
    /// - 데이터 비트: 8
    /// - 스톱 비트: 1
    /// - 종단 문자: CR(0x0D)
    ///
    /// 이 클래스의 현재 역할:
    /// - 통신 설정값 적용
    /// - SerialPort 생성
    /// - 포트 Open / Close
    /// - 프로그램 시작 시 자동 연결
    /// - 포트 상태 변경 이벤트 전달
    /// - 통신 오류 로그 전달
    /// </summary>
    public class EunilWidthSerialClient : IDisposable
    {
        #region Events

        /// <summary>
        /// 시리얼 포트 연결 상태가 변경될 때 발생합니다.
        ///
        /// true  : 포트 연결 성공
        /// false : 포트 닫힘 또는 연결 실패
        /// </summary>
        public event Action<bool> PortStateChanged;

        /// <summary>
        /// 통신 관련 로그가 발생할 때 호출됩니다.
        ///
        /// Eunil 라이브러리는 Reflow 프로젝트의 로그 클래스를
        /// 직접 참조하지 않고 이벤트를 통해 로그 문자열만 전달합니다.
        /// </summary>
        public event Action<string> LogOccurred;

        /// <summary>
        /// 폭정보가 정상적으로 송신되었을 때 발생합니다.
        ///
        /// 매개변수:
        /// decimal : 송신한 실제 폭값(mm)
        /// string  : 프로토콜 문자열(예: 0500)
        /// </summary>
        public event Action<decimal, string> WidthSent;

        /// <summary>
        /// 은일 설비로부터 OK 응답을 정상 수신했을 때 발생합니다.
        /// </summary>
        public event Action<decimal> OkReceived;

        /// <summary>
        /// OK 이외의 문자열을 수신했을 때 발생합니다.
        /// </summary>
        public event Action<string> UnexpectedResponseReceived;

        /// <summary>
        /// OK 응답이 없어 폭정보를 재전송할 때 발생합니다.
        ///
        /// 첫 번째 값: 현재 재시도 횟수
        /// 두 번째 값: 최대 재시도 횟수
        /// </summary>
        public event Action<int, int> Retried;

        /// <summary>
        /// 최대 재시도 횟수를 초과해 통신 요청이 실패했을 때 발생합니다.
        ///
        /// 매개변수: 마지막으로 송신한 폭값(mm)
        /// </summary>
        public event Action<decimal> CommunicationFailed;

        #endregion

        #region Fields

        /// <summary>
        /// 실제 RS232C 통신에 사용하는 SerialPort 객체입니다.
        /// </summary>
        private SerialPort _serialPort;

        /// <summary>
        /// 외부에서 전달받은 은일 통신 설정값입니다.
        /// </summary>
        private EunilCommunicationSettings _settings;

        /// <summary>
        /// Dispose가 이미 실행되었는지 확인합니다.
        /// </summary>
        private bool _disposed;

        /// <summary>
        /// 수신 데이터가 여러 번 나뉘어 들어오는 상황을 처리하기 위한 버퍼입니다.
        ///
        /// 예:
        /// 1차 수신: "O"
        /// 2차 수신: "K\r"
        /// 최종 처리: "OK"
        /// </summary>
        private readonly List<byte> _receiveBuffer =
            new List<byte>();

        /// <summary>
        /// 수신 문자열 종료 문자 CR(0x0D)입니다.
        /// </summary>
        private const byte CR = 0x0D;

        /// <summary>
        /// 은일 설비 정상 수신 응답 문자열입니다.
        /// </summary>
        private const string ResponseOk = "OK";

        /// <summary>
        /// 마지막으로 송신한 폭값입니다.
        /// </summary>
        public decimal? LastSentWidth { get; private set; }

        /// <summary>
        /// 마지막으로 송신한 프로토콜 문자열입니다.
        ///
        /// 예: 50.0 mm를 송신한 경우 "0500"
        /// </summary>
        public string LastSentMessage { get; private set; }

        /// <summary>
        /// 마지막으로 수신한 문자열입니다.
        /// </summary>
        public string LastReceivedMessage { get; private set; }

        /// <summary>
        /// 마지막 송신 시각입니다.
        /// </summary>
        public DateTime? LastSendTime { get; private set; }

        /// <summary>
        /// 마지막 수신 시각입니다.
        /// </summary>
        public DateTime? LastReceiveTime { get; private set; }

        /// <summary>
        /// OK 응답 대기 및 재전송을 위한 타이머입니다.
        /// </summary>
        private System.Timers.Timer _responseTimer;

        /// <summary>
        /// 송신·수신·타이머 이벤트가 동시에 상태값을 수정하지 않도록 보호합니다.
        /// </summary>
        private readonly object _communicationLock = new object();

        /// <summary>
        /// 현재 OK 응답을 기다리고 있는지 나타냅니다.
        /// </summary>
        private bool _waitingForOk;

        /// <summary>
        /// 현재 응답을 기다리는 폭값입니다.
        /// </summary>
        private decimal _pendingWidth;

        /// <summary>
        /// 현재 응답을 기다리는 4자리 프로토콜 문자열입니다.
        ///
        /// 예: 50.0 mm → 0500
        /// </summary>
        private string _pendingProtocolValue;

        /// <summary>
        /// 현재 재전송 횟수입니다.
        ///
        /// 최초 송신은 포함하지 않습니다.
        /// </summary>
        public int CurrentRetryCount { get; private set; }

        /// <summary>
        /// COM 포트 연결 실패 후 자동 재연결을 수행하는 타이머입니다.
        /// </summary>
        private System.Timers.Timer _reconnectTimer;

        /// <summary>
        /// 사용자가 Stop을 호출했거나 통신 옵션이 비활성화된 상태인지 나타냅니다.
        ///
        /// true인 경우 자동 재연결을 수행하지 않습니다.
        /// </summary>
        private bool _manualStop;

        #endregion

        #region Properties

        /// <summary>
        /// 현재 적용 중인 은일 통신 설정값입니다.
        /// </summary>
        public EunilCommunicationSettings Settings
        {
            get
            {
                return _settings;
            }
        }

        /// <summary>
        /// 시리얼 포트가 현재 열려 있는지 반환합니다.
        /// </summary>
        public bool IsOpen
        {
            get
            {
                return _serialPort != null && _serialPort.IsOpen;
            }
        }

        /// <summary>
        /// 현재 설정된 COM 포트 이름을 반환합니다.
        /// </summary>
        public string PortName
        {
            get
            {
                return _settings?.PortName;
            }
        }

        /// <summary>
        /// 현재 OK 응답 대기 상태인지 반환합니다.
        /// </summary>
        public bool IsWaitingForOk
        {
            get
            {
                lock (_communicationLock)
                {
                    return _waitingForOk;
                }
            }
        }
        #endregion

        #region Constructor

        /// <summary>
        /// 은일 통신 설정값을 받아 통신 클라이언트를 생성합니다.
        /// </summary>
        /// <param name="settings">
        /// 저장 파일에서 불러온 은일 통신 설정값
        /// </param>
        public EunilWidthSerialClient(EunilCommunicationSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            _settings = settings;

            InitializeSerialPort();

            InitializeResponseTimer();

            InitializeReconnectTimer();
        }

        #endregion

        #region Initialization

        /// <summary>
        /// SerialPort 객체를 생성하고 기본 이벤트를 등록합니다.
        /// </summary>
        private void InitializeSerialPort()
        {
            _serialPort = new SerialPort();

            _serialPort.Encoding = Encoding.ASCII;

            _serialPort.NewLine = "\r";

            _serialPort.ErrorReceived += SerialPort_ErrorReceived;

            _serialPort.DataReceived += SerialPort_DataReceived;
        }

        /// <summary>
        /// OK 응답 대기 타이머를 생성합니다.
        ///
        /// AutoReset=false이므로 한 번 시간 초과가 발생한 뒤
        /// 재전송에 성공하면 다시 타이머를 시작합니다.
        /// </summary>
        private void InitializeResponseTimer()
        {
            _responseTimer = new System.Timers.Timer
            {
                AutoReset = false
            };

            _responseTimer.Elapsed += ResponseTimer_Elapsed;
        }

        /// <summary>
        /// 자동 재연결 타이머를 생성합니다.
        ///
        /// AutoReset=false이므로 매번 연결 실패 후
        /// 필요할 때 다시 시작합니다.
        /// </summary>
        private void InitializeReconnectTimer()
        {
            _reconnectTimer = new System.Timers.Timer
            {
                AutoReset = false
            };

            _reconnectTimer.Elapsed += ReconnectTimer_Elapsed;
        }

        #endregion

        #region Start / Stop

        /// <summary>
        /// 프로그램 시작 시 호출하는 메서드입니다.
        ///
        /// Enabled가 false이면 통신을 사용하지 않습니다.
        /// AutoConnect가 true이면 저장된 COM 포트로 자동 연결합니다.
        /// </summary>
        /// <returns>
        /// true  : 연결 성공
        /// false : 옵션 비활성화, 자동 연결 비활성화 또는 연결 실패
        /// </returns>
        public bool Start()
        {
            ThrowIfDisposed();

            _manualStop = false;

            if (!_settings.Enabled)
            {
                WriteLog("[EUNIL] Communication option is disabled.");

                return false;
            }

            if (!_settings.AutoConnect)
            {
                WriteLog("[EUNIL] Auto connection is disabled.");

                return false;
            }

            return Open();
        }

        /// <summary>
        /// 은일 통신을 종료합니다.
        /// </summary>
        public void Stop()
        {
            _manualStop = true;

            StopReconnectTimer();

            Close();
        }

        #endregion

        #region Open / Close

        /// <summary>
        /// 저장된 통신 설정값으로 시리얼 포트를 엽니다.
        /// </summary>
        /// <returns>
        /// true  : 포트 Open 성공
        /// false : 포트 Open 실패
        /// </returns>
        public bool Open()
        {
            ThrowIfDisposed();

            try
            {
                /*
                 * 이미 포트가 열려 있다면 중복 Open하지 않고
                 * 정상 상태로 처리합니다.
                 */
                if (IsOpen)
                {
                    WriteLog("[EUNIL] Serial port is already open.");

                    return true;
                }

                /*
                 * 설정 객체의 값을 SerialPort에 적용합니다.
                 */
                ApplySettingsToSerialPort();

                /*
                 * 실제 COM 포트를 엽니다.
                 */
                _serialPort.Open();

                StopReconnectTimer();

                WriteLog(
                    string.Format("[EUNIL] Serial port opened. " +
                        "Port={0}, BaudRate={1}, Parity={2}, " +
                        "DataBits={3}, StopBits={4}",
                        _serialPort.PortName,
                        _serialPort.BaudRate,
                        _serialPort.Parity,
                        _serialPort.DataBits,
                        _serialPort.StopBits));

                /*
                 * 외부 프로젝트에 연결 성공 상태를 전달합니다.
                 */
                PortStateChanged?.Invoke(true);

                return true;
            }
            catch (Exception ex)
            {
                /*
                 * COM 포트가 없거나 다른 프로그램이 사용 중이어도
                 * 예외를 외부로 던지지 않고 false를 반환합니다.
                 *
                 * 따라서 Reflow MMI 프로그램 전체는 계속 실행됩니다.
                 */
                WriteLog(string.Format("[EUNIL] Serial port open failed. " +
                        "Port={0}, Error={1}", _settings?.PortName, ex.Message));

                PortStateChanged?.Invoke(false);

                StartReconnectTimer();

                return false;
            }
        }

        /// <summary>
        /// 현재 열려 있는 시리얼 포트를 닫습니다.
        /// </summary>
        public void Close()
        {
            StopResponseTimer();

            lock (_communicationLock)
            {
                _waitingForOk = false;
                _pendingProtocolValue = null;
                CurrentRetryCount = 0;
            }


            /*
             * Dispose 처리 중에도 Close가 호출될 수 있으므로
             * 여기서는 ThrowIfDisposed를 호출하지 않습니다.
             */
            try
            {
                if (_serialPort == null)
                {
                    return;
                }

                if (_serialPort.IsOpen)
                {
                    /*
                     * 포트를 닫기 전에 남아 있는 송수신 버퍼를 제거합니다.
                     */
                    _serialPort.DiscardInBuffer();
                    _serialPort.DiscardOutBuffer();

                    _serialPort.Close();

                    WriteLog("[EUNIL] Serial port closed.");
                }
            }
            catch (Exception ex)
            {
                WriteLog(string.Format("[EUNIL] Serial port close failed. " + "Error={0}", ex.Message));
            }
            finally
            {
                lock (_receiveBuffer)
                {
                    _receiveBuffer.Clear();
                }

                PortStateChanged?.Invoke(false);
            }
        }

        #endregion

        #region Settings

        /// <summary>
        /// 설정 객체의 값을 SerialPort 객체에 적용합니다.
        /// </summary>
        private void ApplySettingsToSerialPort()
        {
            if (_serialPort == null)
            {
                throw new InvalidOperationException("SerialPort is not initialized.");
            }

            if (_settings == null)
            {
                throw new InvalidOperationException("Communication settings are not initialized.");
            }

            if (string.IsNullOrWhiteSpace(_settings.PortName))
            {
                throw new InvalidOperationException("COM port name is empty.");
            }

            _serialPort.PortName = _settings.PortName;

            _serialPort.BaudRate = _settings.BaudRate;

            _serialPort.Parity = _settings.Parity;

            _serialPort.DataBits = _settings.DataBits;

            _serialPort.StopBits = _settings.StopBits;

            _serialPort.ReadTimeout = _settings.ResponseTimeoutMilliseconds;

            _serialPort.WriteTimeout = _settings.ResponseTimeoutMilliseconds;
        }

        /// <summary>
        /// 설정값을 변경하고 다시 연결합니다.
        ///
        /// 설정 화면에서 COM 포트가 변경된 경우 사용할 수 있습니다.
        /// 설정 파일 저장은 이 클래스가 아니라 외부에서 수행합니다.
        /// </summary>
        /// <param name="settings">
        /// 새롭게 적용할 통신 설정값
        /// </param>
        /// <returns>
        /// true  : 재연결 성공
        /// false : 옵션 비활성 또는 재연결 실패
        /// </returns>
        public bool ApplySettings(EunilCommunicationSettings settings)
        {
            ThrowIfDisposed();

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            StopReconnectTimer();
            /*
             * 기존 연결을 먼저 종료합니다.
             */
            Close();

            /*
             * 새 설정 객체로 교체합니다.
             */
            _settings = settings;

            /*
             * 통신 옵션이 비활성화된 경우
             * 포트를 다시 열지 않습니다.
             */
            if (!_settings.Enabled)
            {
                _manualStop = true;

                WriteLog("[EUNIL] New settings applied. " +  "Communication option is disabled.");

                return false;
            }

            _manualStop = false;

            /*
             * AutoConnect 여부와 상관없이 설정 화면에서
             * 즉시 적용을 눌렀다고 가정하고 Open을 시도합니다.
             */
            return Open();
        }

        #endregion

        #region SerialPort Events

        /// <summary>
        /// SerialPort에서 통신 오류가 발생했을 때 호출됩니다.
        /// </summary>
        private void SerialPort_ErrorReceived( object sender, SerialErrorReceivedEventArgs e)
        {
            WriteLog(string.Format("[EUNIL] Serial port error. " + "Type={0}", e.EventType));
        }
        
        #endregion

        #region Log

        /// <summary>
        /// 로그 이벤트를 호출합니다.
        /// </summary>
        private void WriteLog(string message)
        {
            LogOccurred?.Invoke(message);
        }

        #endregion

        #region Dispose

        /// <summary>
        /// Dispose 이후 객체를 다시 사용하지 못하도록 검사합니다.
        /// </summary>
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(EunilWidthSerialClient));
            }
        }

        /// <summary>
        /// SerialPort 및 이벤트를 해제합니다.
        /// </summary>
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _manualStop = true;
            StopReconnectTimer();
            /*
             * 먼저 포트를 닫습니다.
             */
            Close();

            if (_responseTimer != null)
            {
                _responseTimer.Elapsed -= ResponseTimer_Elapsed;

                _responseTimer.Dispose();
                _responseTimer = null;
            }

            if (_reconnectTimer != null)
            {
                _reconnectTimer.Elapsed -= ReconnectTimer_Elapsed;
                _reconnectTimer.Dispose();
                _reconnectTimer = null;
            }

            if (_serialPort != null)
            {
                _serialPort.ErrorReceived -= SerialPort_ErrorReceived;
                _serialPort.DataReceived -=  SerialPort_DataReceived;

                _serialPort.Dispose();
                _serialPort = null;
            }

            /*
             * 외부 객체 참조를 해제합니다.
             */
            PortStateChanged = null;
            LogOccurred = null;
            WidthSent = null;
            OkReceived = null;
            UnexpectedResponseReceived = null;
            Retried = null;
            CommunicationFailed = null;
            _settings = null;
            _disposed = true;

           
        }

        #endregion

        #region Send

        /// <summary>
        /// 은일 설비에 컨베이어 폭값을 송신하고
        /// OK 응답 대기 상태를 시작합니다.
        ///
        /// 새 요청이 들어오면 기존 응답 대기 요청은 취소하고
        /// 가장 최근 폭값으로 교체합니다.
        /// </summary>
        /// <param name="widthMm">
        /// mm 단위 컨베이어 폭값
        /// </param>
        /// <returns>
        /// true  : 최초 송신 성공
        /// false : 포트가 닫혀 있거나 송신 실패
        /// </returns>
        public bool SendWidth(decimal widthMm)
        {
            ThrowIfDisposed();

            if (!IsOpen)
            {
                WriteLog("[EUNIL] Width transmission failed. " + "Serial port is not open.");

                return false;
            }

            string protocolValue;

            try
            {
                protocolValue = EunilWidthValueConverter.ToProtocolValue(widthMm);
            }
            catch (Exception ex)
            {
                WriteLog( string.Format("[EUNIL] Invalid width value. " + "Width={0}, Error={1}", widthMm, ex.Message));

                return false;
            }

            lock (_communicationLock)
            {
                /*
                 * 기존 요청이 대기 중이어도 최신 폭 요청으로 교체합니다.
                 */
                _pendingWidth = widthMm;
                _pendingProtocolValue = protocolValue;
                CurrentRetryCount = 0;
                _waitingForOk = true;
            }

            /*
             * 기존 요청의 타이머가 동작 중일 수 있으므로
             * 먼저 중지한 후 새 요청을 송신합니다.
             */
            StopResponseTimer();

            bool sent = SendPendingWidth(false);

            if (!sent)
            {
                lock (_communicationLock)
                {
                    _waitingForOk = false;
                }
            }

            return sent;
        }

        /// <summary>
        /// 현재 대기 중인 폭값을 실제 시리얼 포트로 송신합니다.
        /// </summary>
        /// <param name="isRetry">
        /// false: 최초 송신
        /// true : 재전송
        /// </param>
        private bool SendPendingWidth(bool isRetry)
        {
            decimal width;
            string protocolValue;
            int retryCount;

            lock (_communicationLock)
            {
                if (!_waitingForOk || string.IsNullOrWhiteSpace(_pendingProtocolValue))
                {
                    return false;
                }

                width = _pendingWidth;
                protocolValue = _pendingProtocolValue;
                retryCount = CurrentRetryCount;
            }

            if (!IsOpen)
            {
                WriteLog("[EUNIL] Width transmission failed. " + "Serial port is not open.");

                return false;
            }

            try
            {
                string sendMessage = protocolValue + "\r";

                byte[] sendBytes = Encoding.ASCII.GetBytes(sendMessage);

                _serialPort.Write(sendBytes, 0, sendBytes.Length);

                LastSentWidth = width;
                LastSentMessage = protocolValue;
                LastSendTime = DateTime.Now;

                if (isRetry)
                {
                    WriteLog(string.Format("[EUNIL] RETRY TX. " + "Retry={0}/{1}, " + "Width={2:0.0}mm, Data={3}<CR>", retryCount, _settings.MaxRetryCount, width, protocolValue));
                }
                else
                {
                    WriteLog(
                        string.Format("[EUNIL] TX. " + "Width={0:0.0}mm, Data={1}<CR>", width, protocolValue));
                }

                WidthSent?.Invoke(width, protocolValue);

                /*
                 * 송신 성공 후 OK 응답 대기 타이머를 시작합니다.
                 */
                StartResponseTimer();

                return true;
            }
            catch (Exception ex)
            {
                WriteLog( string.Format( "[EUNIL] Width transmission failed. " + "Width={0:0.0}, Error={1}", width, ex.Message));

                return false;
            }
        }

        /// <summary>
        /// 설정된 응답 대기시간으로 타이머를 시작합니다.
        /// </summary>
        private void StartResponseTimer()
        {
            if (_responseTimer == null)
            {
                return;
            }

            int timeout = _settings.ResponseTimeoutMilliseconds;

            if (timeout <= 0)
            {
                timeout = 2000;
            }

            _responseTimer.Stop();
            _responseTimer.Interval = timeout;
            _responseTimer.Start();
        }

        /// <summary>
        /// OK 응답 대기 타이머를 중지합니다.
        /// </summary>
        private void StopResponseTimer()
        {
            if (_responseTimer == null)
            {
                return;
            }

            _responseTimer.Stop();
        }

        /// <summary>
        /// 설정된 시간 안에 OK가 수신되지 않았을 때 호출됩니다.
        ///
        /// 최대 재시도 횟수 이내이면 동일 폭값을 재전송하고,
        /// 초과하면 요청을 실패 처리합니다.
        /// </summary>
        private void ResponseTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            decimal failedWidth = 0m;
            bool retryRequired = false;
            bool failed = false;
            int retryCount = 0;

            lock (_communicationLock)
            {
                /*
                 * 이미 OK를 받았거나 요청이 취소된 경우
                 * 아무 작업도 하지 않습니다.
                 */
                if (!_waitingForOk)
                {
                    return;
                }

                int maxRetryCount = _settings.MaxRetryCount;

                if (maxRetryCount < 0)
                {
                    maxRetryCount = 0;
                }

                /*
                 * 재전송 가능 횟수가 남아 있는 경우입니다.
                 */
                if (CurrentRetryCount < maxRetryCount)
                {
                    CurrentRetryCount++;

                    retryCount = CurrentRetryCount;
                    retryRequired = true;
                }
                else
                {
                    /*
                     * 최대 재전송 횟수를 모두 사용한 경우
                     * 요청을 실패 상태로 종료합니다.
                     */
                    failedWidth = _pendingWidth;

                    _waitingForOk = false;
                    _pendingProtocolValue = null;
                    CurrentRetryCount = 0;

                    failed = true;
                }
            }

            if (retryRequired)
            {
                Retried?.Invoke(retryCount, _settings.MaxRetryCount);

                bool sent = SendPendingWidth(true);

                /*
                 * 재전송 자체가 실패한 경우에도
                 * 다음 타이머를 무한히 돌리지 않고 실패 처리합니다.
                 */
                if (!sent)
                {
                    FailPendingRequest( "Retry transmission failed.");
                }

                return;
            }

            if (failed)
            {
                WriteLog(
                    string.Format("[EUNIL] Communication failed. " + "Maximum retry count exceeded. " + "Width={0:0.0}mm", failedWidth));

                CommunicationFailed?.Invoke(failedWidth);
            }
        }

        /// <summary>
        /// 재연결 대기시간이 경과했을 때 COM 포트 연결을 다시 시도합니다.
        /// </summary>
        private void ReconnectTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_disposed || _manualStop || IsOpen)
            {
                return;
            }

            WriteLog(string.Format("[EUNIL] Attempting reconnection. Port={0}", _settings?.PortName));

            /*
             * Open 실패 시 Open 내부에서
             * 다음 재연결 타이머를 다시 시작합니다.
             */
            Open();
        }

        /// <summary>
        /// 설정된 재연결 대기시간으로 자동 재연결 타이머를 시작합니다.
        /// </summary>
        private void StartReconnectTimer()
        {
            if (_reconnectTimer == null || _disposed || _manualStop)
            {
                return;
            }

            if (_settings == null || !_settings.Enabled || !_settings.AutoConnect)
            {
                return;
            }

            int interval = _settings.ReconnectIntervalMilliseconds;

            if (interval <= 0)
            {
                interval = 5000;
            }

            _reconnectTimer.Stop();
            _reconnectTimer.Interval = interval;
            _reconnectTimer.Start();

            WriteLog(string.Format("[EUNIL] Reconnection scheduled. " + "Interval={0}ms", interval));
        }

        /// <summary>
        /// 자동 재연결 타이머를 중지합니다.
        /// </summary>
        private void StopReconnectTimer()
        {
            if (_reconnectTimer == null)
            {
                return;
            }

            _reconnectTimer.Stop();
        }

        /// <summary>
        /// 현재 진행 중인 요청을 실패 상태로 종료합니다.
        /// </summary>
        private void FailPendingRequest(string reason)
        {
            decimal width;

            lock (_communicationLock)
            {
                if (!_waitingForOk)
                {
                    return;
                }

                width = _pendingWidth;

                _waitingForOk = false;
                _pendingProtocolValue = null;
                CurrentRetryCount = 0;
            }

            StopResponseTimer();

            WriteLog(string.Format("[EUNIL] Communication failed. " + "Width={0:0.0}mm, Reason={1}", width, reason));

            CommunicationFailed?.Invoke(width);
        }

        #endregion

        #region Receive

        /// <summary>
        /// 시리얼 포트로 데이터가 들어올 때 호출됩니다.
        ///
        /// DataReceived 이벤트는 하나의 메시지를 보장하지 않습니다.
        ///
        /// 예:
        /// 첫 이벤트: "O"
        /// 두 번째 이벤트: "K\r"
        ///
        /// 따라서 수신 버퍼에 데이터를 누적한 뒤
        /// CR(0x0D)을 기준으로 완전한 메시지를 분리합니다.
        /// </summary>
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                var port = sender as SerialPort;

                if (port == null || !port.IsOpen || port.BytesToRead <= 0)
                {
                    return;
                }

                /*
                 * 현재 수신된 바이트 수만큼 배열을 생성합니다.
                 */
                byte[] receivedBytes = new byte[port.BytesToRead];

                int readCount = port.Read(receivedBytes, 0, receivedBytes.Length);

                lock (_receiveBuffer)
                {
                    /*
                     * 실제로 읽은 데이터만 수신 버퍼에 추가합니다.
                     */
                    for (int i = 0; i < readCount; i++)
                    {
                        _receiveBuffer.Add(receivedBytes[i]);
                    }

                    ProcessReceiveBuffer();
                }
            }
            catch (Exception ex)
            {
                WriteLog(
                    string.Format("[EUNIL] Receive failed. Error={0}", ex.Message));
            }
        }

        /// <summary>
        /// 수신 버퍼에서 CR(0x0D)을 찾아
        /// 완전한 문자열 단위로 처리합니다.
        /// </summary>
        private void ProcessReceiveBuffer()
        {
            while (true)
            {
                /*
                 * 수신 버퍼에서 첫 번째 CR 위치를 검색합니다.
                 */
                int crIndex = _receiveBuffer.IndexOf(CR);

                /*
                 * 아직 CR이 수신되지 않았다면
                 * 다음 데이터 수신까지 대기합니다.
                 */
                if (crIndex < 0)
                {
                    return;
                }

                /*
                 * CR 앞까지의 데이터를 하나의 메시지로 추출합니다.
                 */
                byte[] messageBytes = _receiveBuffer.GetRange(0, crIndex).ToArray();

                /*
                 * 처리한 문자열과 CR을 수신 버퍼에서 제거합니다.
                 */
                _receiveBuffer.RemoveRange(0, crIndex + 1);

                string message = Encoding.ASCII.GetString(messageBytes).Trim();

                LastReceivedMessage = message;
                LastReceiveTime = DateTime.Now;

                WriteLog(string.Format( "[EUNIL] RX. Data={0}<CR>", message));

                ProcessResponse(message);
            }
        }

        /// <summary>
        /// 수신 문자열이 OK인지 판정합니다.
        /// </summary>
        private void ProcessResponse(string response)
        {
            if (!string.Equals(response, ResponseOk, StringComparison.OrdinalIgnoreCase))
            {
                WriteLog(string.Format("[EUNIL] Unexpected response received. " + "Data={0}", response));

                UnexpectedResponseReceived?.Invoke(response);

                return;
            }

            decimal completedWidth;

            lock (_communicationLock)
            {
                /*
                 * 현재 요청이 없는 상태에서 들어온 OK는
                 * 과거 요청의 지연 응답일 수 있으므로 무시합니다.
                 */
                if (!_waitingForOk)
                {
                    WriteLog("[EUNIL] Unexpected OK received. " + "There is no active width request.");
                    
                    return;
                }

                completedWidth = _pendingWidth;

                _waitingForOk = false;
                _pendingProtocolValue = null;
                CurrentRetryCount = 0;
            }

            StopResponseTimer();

            WriteLog(string.Format("[EUNIL] OK response received. " + "Width={0:0.0}mm", completedWidth));

            OkReceived?.Invoke(completedWidth);
        }

        #endregion
    }
}
