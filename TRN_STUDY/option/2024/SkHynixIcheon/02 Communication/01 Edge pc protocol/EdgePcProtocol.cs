using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

using TsmTCP.Standard;

namespace SkHynixIcheon
{
    public partial class EdgePcProtocol
    {
        #region Events
        public event TEvent<bool> ConnectedChanged;
        public event TEvent<BarcodeInfo> BarcodeInfoChanged;
        public event TEvent<BarcodeInfo> Response05Received;


        protected virtual void OnConnectedChanged(bool connected)
        {
            if (_preConnected != connected)
            {
                _preConnected = connected;

                ConnectedChanged?.Invoke(this, connected);
            }
        }
        protected virtual void OnBarcodeInfoChanged(BarcodeInfo info)
        {
            BarcodeInfoChanged?.Invoke(this, info);
        }
        protected virtual void OnResponse05Received(BarcodeInfo info)
        {
            Response05Received?.Invoke(this, info);
        }
        #endregion

        private bool _preConnected = false;
        private ActiveSocket_1vs1 _socket;
        /// <summary>
        /// 최초 연결 설정 시 5초 동안 미 응답 시 재시도 3회 한다.
        /// </summary>
        private System.Timers.Timer _timeoutTimer5Sec;
        /// <summary>
        /// 초기 연결 설정 후 10초 주기로 반복하여 연결 유지를 확인한다.
        /// </summary>
        private System.Timers.Timer _timeoutTimer10Sec;
        private System.Timers.Timer _connectionCheckTimer;
        private System.Timers.Timer _timeoutTimerOfRequest05;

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
        private int _timeoutCountOfRequest05 = 0;

        public EdgePcProtocol(IRF rf)
        {
            Logs.Get.SKHIC.Info();

            RF = rf;

            
        }
        public void Dispose()
        {
            Logs.Get.SKHIC.Info();

            Stop();

            TEVENT.Unsubscribe(ref ConnectedChanged);
            TEVENT.Unsubscribe(ref BarcodeInfoChanged);
        }
        /// <summary>
        /// socket을 시작한다.
        /// </summary>
        public void Start()
        {
            Logs.Get.SKHIC.Info();

            if (_socket == null)
            {
                InitializeTimeoutTimer10Sec();
                InitializeTimeoutTimer5Sec();
                InitializeConnectionCheckTimer();
                InitializeTimeoutTimerOfRequest05();

                _socket = new ActiveSocket_1vs1(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port, "", "");

                _socket.Connected += _socket_Connected;
                _socket.MessageReceived += _socket_MessageReceived;
                _socket.MessageSent += _socket_MessageSent;
                _socket.ThrowException += _socket_ThrowException;

                _socket.Begin();
            }
        }
        public void Stop()
        {
            Logs.Get.SKHIC.Info();

            DisposeTimeoutTimer5Sec();
            DisposeTimeoutTimer10Sec();
            DisposeConnectionCheckTimer();
            DisposeTimeoutTimerOfRequest05();

            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }
        }
        public void Restart()
        {
            Stop();
            Start();
        }
        public void Rescan()
        {
            Logs.Get.SKHIC.Info();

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

        public void RescanBarcode(Lane lane)
        {
            Logs.Get.SKHIC.Info($"{lane}");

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


        private void _socket_Connected(object s, bool connected)
        {
            Logs.Get.SKHIC.Info($"{connected}");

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
        private void _socket_MessageSent(object s, string msg)
        {
            Logs.Get.SKHIC.Info(msg);
        }
        private void _socket_ThrowException(object s, Exception ex)
        {
            Logs.Get.SKHIC.Error(ex);
        }
        private void _socket_MessageReceived(object s, string msg)
        {
            Logs.Get.SKHIC.Info(msg);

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


        // Timeout Timer 10 Sec.
        private void InitializeTimeoutTimer10Sec()
        {
            if (_timeoutTimer10Sec == null)
            {
                _timeoutTimer10Sec = new System.Timers.Timer(10000);
                _timeoutTimer10Sec.AutoReset = false;
                _timeoutTimer10Sec.Elapsed += TimeoutTimer10sec_Elapsed;
            }
        }
        private void DisposeTimeoutTimer10Sec()
        {
            if (_timeoutTimer10Sec != null)
            {
                _timeoutTimer10Sec.Stop();
                _timeoutTimer10Sec.Elapsed -= TimeoutTimer10sec_Elapsed;
                _timeoutTimer10Sec.Dispose();
                _timeoutTimer10Sec = null;
            }
        }
        private void TimeoutTimer10sec_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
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


        // Timeout Timer 5 Sec.
        private void InitializeTimeoutTimer5Sec()
        {
            if (_timeoutTimer5Sec == null)
            {
                _timeoutTimer5Sec = new System.Timers.Timer(5000);
                _timeoutTimer5Sec.AutoReset = false;
                _timeoutTimer5Sec.Elapsed += TimeoutTimer5sec_Elapsed;
            }
        }
        private void DisposeTimeoutTimer5Sec()
        {
            if (_timeoutTimer5Sec != null)
            {
                _timeoutTimer5Sec.Stop();
                _timeoutTimer5Sec.Elapsed -= TimeoutTimer5sec_Elapsed;
                _timeoutTimer5Sec.Dispose();
                _timeoutTimer5Sec = null;
            }
        }
        private void TimeoutTimer5sec_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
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


        // Connection Check Timer
        private void InitializeConnectionCheckTimer()
        {
            if (_connectionCheckTimer == null)
            {
                _connectionCheckTimer = new System.Timers.Timer(10000);
                _connectionCheckTimer.AutoReset = false;
                _connectionCheckTimer.Elapsed += ConnectionCheckTimer_Elapsed;
            }
        }
        private void DisposeConnectionCheckTimer()
        {
            if (_connectionCheckTimer != null)
            {
                _connectionCheckTimer.Stop();
                _connectionCheckTimer.Elapsed -= ConnectionCheckTimer_Elapsed;
                _connectionCheckTimer.Dispose();
                _connectionCheckTimer = null;
            }
        }
        private void ConnectionCheckTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            SendRequest1();
        }


        private void InitializeTimeoutTimerOfRequest05()
        {
            if (_timeoutTimerOfRequest05 == null)
            {
                _timeoutTimerOfRequest05 = new System.Timers.Timer(5000);
                _timeoutTimerOfRequest05.AutoReset = false;
                _timeoutTimerOfRequest05.Elapsed += TimeoutTimerOfRequest05_Elapsed;
            }
        }
        private void DisposeTimeoutTimerOfRequest05()
        {
            if (_timeoutTimerOfRequest05 != null)
            {
                _timeoutTimerOfRequest05.Stop();
                _timeoutTimerOfRequest05.Elapsed -= TimeoutTimerOfRequest05_Elapsed;
                _timeoutTimerOfRequest05.Dispose();
                _timeoutTimerOfRequest05 = null;
            }
        }
        private void TimeoutTimerOfRequest05_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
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
