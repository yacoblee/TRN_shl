using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using TsmStandardSecsGem.Main;
using TsmReference;

using TsmTCP.Standard;

namespace TsmStandardSecsGem
{
    /// <summary>
    /// 현재 TsmStandardSecsGem 옵션에서 외부 TCP 바코드 인터페이스를 처리하는 구현체이다.
    /// </summary>
    public partial class EdgePcProtocol : IBarcodeInputProtocol
    {
        #region Events
        /// <summary>
        /// 외부 바코드 인터페이스 연결 상태가 변경될 때 발생한다.
        /// </summary>
        public event TEvent<bool> ConnectedChanged;

        /// <summary>
        /// 바코드 정보가 수신될 때 발생한다.
        /// </summary>
        public event TEvent<BarcodeInfo> BarcodeInfoChanged;

        /// <summary>
        /// 바코드 재리딩 응답이 수신될 때 발생한다.
        /// </summary>
        public event TEvent<BarcodeInfo> Response05Received;

        /// <summary>
        /// 연결 상태 변경 이벤트를 중복 없이 발생시킨다.
        /// </summary>
        protected virtual void OnConnectedChanged(bool connected)
        {
            if (_preConnected != connected)
            {
                _preConnected = connected;

                ConnectedChanged?.Invoke(this, connected);
            }
        }

        /// <summary>
        /// 수신된 바코드 정보를 외부로 전달한다.
        /// </summary>
        protected virtual void OnBarcodeInfoChanged(BarcodeInfo info)
        {
            BarcodeInfoChanged?.Invoke(this, info);
        }

        /// <summary>
        /// 바코드 재리딩 응답 정보를 외부로 전달한다.
        /// </summary>
        protected virtual void OnResponse05Received(BarcodeInfo info)
        {
            Response05Received?.Invoke(this, info);
        }
        #endregion

        /// <summary>
        /// 직전에 보고한 연결 상태이다.
        /// </summary>
        private bool _preConnected = false;

        /// <summary>
        /// 외부 바코드 인터페이스와 통신하는 TCP 소켓이다.
        /// </summary>
        private ActiveSocket_1vs1 _socket;

        /// <summary>
        /// 최초 연결 설정 시 5초 동안 미 응답 시 재시도 3회 한다.
        /// </summary>
        private System.Timers.Timer _timeoutTimer5Sec;

        /// <summary>
        /// 초기 연결 설정 후 10초 주기로 반복하여 연결 유지를 확인한다.
        /// </summary>
        private System.Timers.Timer _timeoutTimer10Sec;

        /// <summary>
        /// 연결 유지 확인 메시지를 주기적으로 전송하는 타이머이다.
        /// </summary>
        private System.Timers.Timer _connectionCheckTimer;

        /// <summary>
        /// 바코드 리딩 요청 응답 대기 타이머이다.
        /// </summary>
        private System.Timers.Timer _timeoutTimerOfRequest05;

        /// <summary>
        /// Reflow 본체와 통신하기 위한 장비 인터페이스이다.
        /// </summary>
        private IRF RF;

        /// <summary>
        /// 첫 번째 Response 01이 수신되면 표시 상태를 연결 완료 상태로 표시하고 10초마다 Request 01 메시지를 보낸다.
        /// </summary>
        private bool _isConnectionCompleted = false;

        /// <summary>
        /// 응답이 없으면 최대 3회까지 재시도한다.
        /// </summary>
        private int _timeoutCountOfTimer5Sec = 0;

        /// <summary>
        /// 응답이 없으면 최대 3회까지 재시도한다.
        /// </summary>
        private int _timeoutCountOfTimer10Sec = 0;

        /// <summary>
        /// 바코드 리딩 요청 응답 대기 재시도 횟수이다.
        /// </summary>
        private int _timeoutCountOfRequest05 = 0;

        /// <summary>
        /// 외부 바코드 인터페이스 구현체를 생성한다.
        /// </summary>
        public EdgePcProtocol(IRF rf)
        {
            Debugs.Get.TsmStandardSecsGem.Info();
            RF = rf;
            RF.FrontSmemaOnOccurred += OnFrontSmemaOnOccurred;
        }

        /// <summary>
        /// 외부 바코드 인터페이스에 등록된 리소스와 이벤트를 정리한다.
        /// </summary>
        public void Dispose()
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            Start(false);

            RF.FrontSmemaOnOccurred -= OnFrontSmemaOnOccurred;
            TEVENT.Unsubscribe(ref ConnectedChanged);
            TEVENT.Unsubscribe(ref BarcodeInfoChanged);
        }

        /// <summary>
        /// 외부 바코드 인터페이스 통신을 시작하거나 정지한다.
        /// </summary>
        public void Start(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

            if (on)
            {
                if (_socket == null)
                {
                    InitializeTimeoutTimer10Sec(true);
                    InitializeTimeoutTimer5Sec(true);
                    InitializeConnectionCheckTimer(true);
                    InitializeTimeoutTimerOfRequest05(true);

                    _socket = new ActiveSocket_1vs1(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port, "", "");

                    _socket.Connected += _socket_Connected;
                    _socket.MessageReceived += _socket_MessageReceived;
                    _socket.MessageSent += _socket_MessageSent;
                    _socket.ThrowException += _socket_ThrowException;

                    _socket.Begin();
                }
            }
            else
            {
                InitializeTimeoutTimer5Sec(false);
                InitializeTimeoutTimer10Sec(false);
                InitializeConnectionCheckTimer(false);
                InitializeTimeoutTimerOfRequest05(false);

                if (_socket != null)
                {
                    _socket.Dispose();
                    _socket = null;
                }
            }
        }

        /// <summary>
        /// 외부 바코드 인터페이스 통신을 재시작한다.
        /// </summary>
        public void Restart()
        {
            Debugs.Get.TsmStandardSecsGem.Info();
            Start(false);
            Start(true);
        }

        /// <summary>
        /// 작업자가 선택한 Lane의 바코드를 다시 읽도록 요청한다.
        /// </summary>
        public void Rescan()
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            var result = MsgBox2.ShowDialog(RF.MainForm, "TSM Reflow", Langs.WouldYouRescan, Langs.All, Langs.Lane1, Langs.Lane2);

            if (result == Langs.Lane1)
            {
                SendRequest5(1);
            }
            else if (result == Langs.Lane2)
            {
                SendRequest5(2);
            }
            else
            {
                SendRequest5(1);
                SendRequest5(2);
            }
        }

        /// <summary>
        /// 지정 Lane의 바코드를 다시 읽도록 요청한다.
        /// </summary>
        public void RescanBarcode(Lane lane)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { lane });

            if (lane == Lane.Lane1)
            {
                SendRequest5(1);
            }
            else if (lane == Lane.Lane2)
            {
                SendRequest5(2);
            }
            else if (lane == Lane.All)
            {
                SendRequest5(1);
                SendRequest5(2);
            }
        }

        /// <summary>
        /// TCP 소켓 연결 상태 변경을 처리한다.
        /// </summary>
        private void _socket_Connected(object s, bool connected)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { connected });

            if (connected)
            {
                _isConnectionCompleted = false;

                _timeoutCountOfTimer10Sec = 0;
                _timeoutCountOfTimer5Sec = 0;
                _timeoutCountOfRequest05 = 0;

                SendRequest1();
            }
            else
            {
                OnConnectedChanged(false);
            }
        }

        /// <summary>
        /// TCP 송신 로그를 기록한다.
        /// </summary>
        private void _socket_MessageSent(object s, string msg)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { msg });
        }

        /// <summary>
        /// TCP 통신 예외를 로그에 기록한다.
        /// </summary>
        private void _socket_ThrowException(object s, Exception ex)
        {
            Debugs.Get.TsmStandardSecsGem.Error(ex);
        }

        /// <summary>
        /// 수신 메시지 ID에 따라 바코드 인터페이스 메시지를 분기한다.
        /// </summary>
        private void _socket_MessageReceived(object s, string msg)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { msg });

            var head = msg.FrJson<Head>();
            switch (head.ID.ToInt())
            {
                case 1: OnResponse1Received(msg); break;

                case 4: OnRequest4Received(msg); break;

                case 5: OnResponse5Received(msg); break;

                case 6: OnResponse6Received(msg); break;

                case 11: OnRequest11Received(msg); break;
            }
        }

        /// <summary>
        /// 최초 연결 응답 대기 타이머를 생성하거나 정리한다.
        /// </summary>
        private void InitializeTimeoutTimer10Sec(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

            if (on)
            {
                if (_timeoutTimer10Sec == null)
                {
                    _timeoutTimer10Sec = new System.Timers.Timer(10000);
                    _timeoutTimer10Sec.AutoReset = false;
                    _timeoutTimer10Sec.Elapsed += TimeoutTimer10sec_Elapsed;
                }
            }
            else
            {
                if (_timeoutTimer10Sec != null)
                {
                    _timeoutTimer10Sec.Stop();
                    _timeoutTimer10Sec.Elapsed -= TimeoutTimer10sec_Elapsed;
                    _timeoutTimer10Sec.Dispose();
                    _timeoutTimer10Sec = null;
                }
            }
        }

        /// <summary>
        /// 연결 유지 응답 지연 시 연결 확인 메시지를 재전송한다.
        /// </summary>
        private void TimeoutTimer10sec_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            if (_timeoutCountOfTimer10Sec < 3)
            {
                ++_timeoutCountOfTimer10Sec;
                SendRequest1();
            }
            else
            {
                OnConnectedChanged(false);
            }
        }

        /// <summary>
        /// 최초 연결 응답 대기 타이머를 생성하거나 정리한다.
        /// </summary>
        private void InitializeTimeoutTimer5Sec(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

            if (on)
            {
                if (_timeoutTimer5Sec == null)
                {
                    _timeoutTimer5Sec = new System.Timers.Timer(5000);
                    _timeoutTimer5Sec.AutoReset = false;
                    _timeoutTimer5Sec.Elapsed += TimeoutTimer5sec_Elapsed;
                } 
            }
            else
            {
                if (_timeoutTimer5Sec != null)
                {
                    _timeoutTimer5Sec.Stop();
                    _timeoutTimer5Sec.Elapsed -= TimeoutTimer5sec_Elapsed;
                    _timeoutTimer5Sec.Dispose();
                    _timeoutTimer5Sec = null;
                }
            }
        }

        /// <summary>
        /// 최초 연결 응답 지연 시 연결 요청 메시지를 재전송한다.
        /// </summary>
        private void TimeoutTimer5sec_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            if (_timeoutCountOfTimer5Sec < 3)
            {
                ++_timeoutCountOfTimer5Sec;
                SendRequest1();
            }
            else
            {
                OnConnectedChanged(false);
            }
        }

        /// <summary>
        /// 연결 유지 확인 타이머를 생성하거나 정리한다.
        /// </summary>
        private void InitializeConnectionCheckTimer(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

            if (on)
            {
                if (_connectionCheckTimer == null)
                {
                    _connectionCheckTimer = new System.Timers.Timer(10000);
                    _connectionCheckTimer.AutoReset = false;
                    _connectionCheckTimer.Elapsed += ConnectionCheckTimer_Elapsed;
                } 
            }
            else
            {
                if (_connectionCheckTimer != null)
                {
                    _connectionCheckTimer.Stop();
                    _connectionCheckTimer.Elapsed -= ConnectionCheckTimer_Elapsed;
                    _connectionCheckTimer.Dispose();
                    _connectionCheckTimer = null;
                }
            }
        }

        /// <summary>
        /// 연결 유지 확인 메시지를 전송한다.
        /// </summary>
        private void ConnectionCheckTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();
            SendRequest1();
        }

        /// <summary>
        /// 바코드 리딩 요청 응답 대기 타이머를 생성하거나 정리한다.
        /// </summary>
        private void InitializeTimeoutTimerOfRequest05(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

            if (on)
            {
                if (_timeoutTimerOfRequest05 == null)
                {
                    _timeoutTimerOfRequest05 = new System.Timers.Timer(5000);
                    _timeoutTimerOfRequest05.AutoReset = false;
                    _timeoutTimerOfRequest05.Elapsed += TimeoutTimerOfRequest05_Elapsed;
                } 
            }
            else
            {
                if (_timeoutTimerOfRequest05 != null)
                {
                    _timeoutTimerOfRequest05.Stop();
                    _timeoutTimerOfRequest05.Elapsed -= TimeoutTimerOfRequest05_Elapsed;
                    _timeoutTimerOfRequest05.Dispose();
                    _timeoutTimerOfRequest05 = null;
                }
            }
        }

        /// <summary>
        /// 바코드 리딩 요청 응답 지연 시 재요청하거나 알람을 표시한다.
        /// </summary>
        private void TimeoutTimerOfRequest05_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { _timeoutCountOfRequest05 });
            if (_timeoutCountOfRequest05 < CFG.Get.TimeoutCountOfRequest05)
            {
                ++_timeoutCountOfRequest05;
                SendRequest5(0);
            }
            else
            {
                RF.ShowAlarmMessageBox("바코드 리딩 요청 타임아웃!!!");
            }
        }
    }
}
