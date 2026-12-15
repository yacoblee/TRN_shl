using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

using TsmTCP.Standard;

namespace SKH_ICN_2F_N70E103M
{
    public partial class EdgePcProtocol
    {
        private enum Request05LaneState
        {
            Idle,
            WaitingResponse,
            WaitingGemConfirm,
            Authorized,
            InvalidatedWaitingResponse,
            InvalidatedWaitingGemConfirm,
        }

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
        // 1/2레인이 같은 시점에 Request05를 보낼 수 있으므로 응답 대기 타이머와 재시도 카운트는 레인별로 분리한다.
        private readonly System.Timers.Timer[] _timeoutTimersOfRequest05 = new System.Timers.Timer[3];
        // Request05, GEM 확인, PCB IN은 서로 다른 스레드에서 들어올 수 있어 레인 상태 전환을 한 잠금으로 보호한다.
        private readonly object _request05StateLock = new object();
        // 인덱스 1/2만 사용한다. 같은 레인의 중복 트리거와 PCB IN 이후 지연 응답을 구분하기 위한 상태다.
        private readonly Request05LaneState[] _request05LaneStates = new Request05LaneState[3];
        // Edge PC 사양은 Request08 수신 전까지 같은 Response05를 반복할 수 있다.
        // 승인 중인 바코드와 정확히 같은 반복 응답에만 기존 OK를 다시 보내기 위해 레인별 접수 바코드를 보관한다.
        private readonly string[] _acceptedResponse05Barcodes = new string[3];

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
        // 인덱스 1/2만 사용한다. Edge PC의 CH=0은 앞단 장비 PC 의미라 Reflow 레인 타임아웃에 포함하지 않는다.
        private readonly int[] _timeoutCountsOfRequest05 = new int[3];

        public EdgePcProtocol(IRF rf)
        {
            Debugs.Get.SKHICN2.Info();
            RF = rf;
            RF.FrontSmemaOnOccurred += OnFrontSmemaOnOccurred;
            RF.PcbLoaded += RF_PcbLoaded;
        }

        public void Dispose()
        {
            Debugs.Get.SKHICN2.Info();

            Start(false);

            RF.FrontSmemaOnOccurred -= OnFrontSmemaOnOccurred;
            RF.PcbLoaded -= RF_PcbLoaded;
            TEVENT.Unsubscribe(ref ConnectedChanged);
            TEVENT.Unsubscribe(ref BarcodeInfoChanged);
        }

        public void Start(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

            if (on)
            {
                if (_socket == null)
                {
                    // MMI만 재시작된 경우 PLC의 직전 투입 허가 비트는 남아 있을 수 있다.
                    // 새 통신 세션에서는 이전 허가를 승계하지 않고 현재 PCB의 판정을 다시 받도록 차단 상태에서 시작한다.
                    ResetRequest05LaneStates();
                    RF.WriteD1206_SmemaScanPending(Lane.All);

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
                ResetRequest05LaneStates();

                if (_socket != null)
                {
                    _socket.Dispose();
                    _socket = null;
                }
            }
        }

        public void Restart()
        {
            Debugs.Get.SKHICN2.Info();
            Start(false);
            Start(true);
        }

        public void Rescan()
        {
            Debugs.Get.SKHICN2.Info();

            var result = MsgBox2.ShowDialog(RF.MainForm, "TSM Reflow", Langs.WouldYouRescan, Langs.All, Langs.Lane1, Langs.Lane2);

            if (result == Langs.Lane1)
            {
                ForceStartRequest5(1, "MANUAL_RESCAN");
            }
            else if (result == Langs.Lane2)
            {
                ForceStartRequest5(2, "MANUAL_RESCAN");
            }
            else
            {
                ForceStartRequest5(1, "MANUAL_RESCAN");
                ForceStartRequest5(2, "MANUAL_RESCAN");
            }
        }

        public void RescanBarcode(Lane lane)
        {
            Debugs.Get.SKHICN2.Info(new { lane });

            if (lane == Lane.Lane1)
            {
                TryStartRequest5(1, "GEM_RESCAN");
            }
            else if (lane == Lane.Lane2)
            {
                TryStartRequest5(2, "GEM_RESCAN");
            }
            else if (lane == Lane.All)
            {
                TryStartRequest5(1, "GEM_RESCAN");
                TryStartRequest5(2, "GEM_RESCAN");
            }
        }

        private void _socket_Connected(object s, bool connected)
        {
            Debugs.Get.SKHICN2.Info(new { connected });

            if (connected)
            {
                _isConnectionCompleted = false;

                _timeoutCountOfTimer10Sec = 0;
                _timeoutCountOfTimer5Sec = 0;
                ResetTimeoutCountsOfRequest05();
                ResetRequest05LaneStates();

                SendRequest1();
            }
            else
            {
                OnConnectedChanged(false);
            }
        }

        private void _socket_MessageSent(object s, string msg)
        {
            Debugs.Get.SKHICN2.Info(new { msg });
        }

        private void _socket_ThrowException(object s, Exception ex)
        {
            Debugs.Get.SKHICN2.Error(ex);
        }

        private void _socket_MessageReceived(object s, string msg)
        {
            Debugs.Get.SKHICN2.Info(new { msg });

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

        private void InitializeTimeoutTimer10Sec(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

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

        private void TimeoutTimer10sec_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.SKHICN2.Info();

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

        private void InitializeTimeoutTimer5Sec(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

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

        private void TimeoutTimer5sec_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.SKHICN2.Info();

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

        private void InitializeConnectionCheckTimer(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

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

        private void ConnectionCheckTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            Debugs.Get.SKHICN2.Info();
            SendRequest1();
        }

        private void InitializeTimeoutTimerOfRequest05(bool on)
        {
            Debugs.Get.SKHICN2.Info(new { on });

            if (on)
            {
                for (int ch = 1; ch <= 2; ch++)
                {
                    if (_timeoutTimersOfRequest05[ch] == null)
                    {
                        var requestChannel = ch;
                        _timeoutTimersOfRequest05[ch] = new System.Timers.Timer(5000);
                        _timeoutTimersOfRequest05[ch].AutoReset = false;
                        _timeoutTimersOfRequest05[ch].Elapsed += (s, e) => TimeoutTimerOfRequest05_Elapsed(requestChannel);
                    }
                }
            }
            else
            {
                for (int ch = 1; ch <= 2; ch++)
                {
                    if (_timeoutTimersOfRequest05[ch] != null)
                    {
                        _timeoutTimersOfRequest05[ch].Stop();
                        _timeoutTimersOfRequest05[ch].Dispose();
                        _timeoutTimersOfRequest05[ch] = null;
                    }
                }
            }
        }

        private void ResetTimeoutCountsOfRequest05()
        {
            _timeoutCountsOfRequest05[1] = 0;
            _timeoutCountsOfRequest05[2] = 0;
        }

        private void TimeoutTimerOfRequest05_Elapsed(int ch)
        {
            if (ch < 1 || ch > 2)
            {
                Debugs.Get.SKHICN2.Error(new { InvalidRequest05TimeoutChannel = ch });
                RF.WriteD1206_SmemaScanPending(Lane.All);
                RF.ShowAlarmMessageBox("바코드 리딩 요청 타임아웃!!!");
                return;
            }

            Lane lane;
            if (!TryGetLaneFromChannel(ch, out lane))
            {
                RF.WriteD1206_SmemaScanPending(Lane.All);
                return;
            }

            var showTimeoutAlarm = false;
            lock (_request05StateLock)
            {
                var requestState = _request05LaneStates[ch];
                if (requestState != Request05LaneState.WaitingResponse)
                {
                    // 응답 처리나 PCB IN과 타이머 콜백이 겹친 경우 이미 끝난 요청을 다시 보내지 않는다.
                    Debugs.Get.SKHICN2.Info(new { Request05TimeoutIgnored = true, ch, State = requestState });
                    return;
                }

                Debugs.Get.SKHICN2.Info(new { ch, TimeoutCountOfRequest05 = _timeoutCountsOfRequest05[ch] });

                // 응답 지연 중에는 재시도하더라도 투입 허가가 아니므로 차단 상태를 유지한다.
                // 지연 응답이 늦게 도착해도 Confirm=T 전에는 SMEMA 출력이 열리지 않아야 한다.
                RF.WriteD1206_SmemaScanPending(lane);

                if (_timeoutCountsOfRequest05[ch] < CFG.Get.TimeoutCountOfRequest05)
                {
                    ++_timeoutCountsOfRequest05[ch];
                    // 상태 잠금 안에서 재전송을 등록해 응답/PCB IN 직후 이미 끝난 요청이 다시 살아나지 않게 한다.
                    // CH=0은 앞단 장비 PC 의미가 섞일 수 있어 1/2레인 인터록 판단에 쓰면 안 된다.
                    SendRequest5(ch, false);
                    return;
                }

                // 재시도 응답이 뒤늦게 도착한 상태에서 새 요청을 시작하면 요청 식별자가 없는
                // Response05를 새 요청의 결과로 오인할 수 있다. 지연 응답 정리 또는 재연결 전까지 요청을 막는다.
                _request05LaneStates[ch] = Request05LaneState.InvalidatedWaitingResponse;
                // 바코드 응답이 끝까지 없으면 투입 허가가 아니므로 해당 레인을 다시 막고 바코드 알람을 올린다.
                RF.WriteD1207_08_BarcodeError(lane);
                showTimeoutAlarm = true;
            }

            if (showTimeoutAlarm)
            {
                RF.ShowAlarmMessageBox("바코드 리딩 요청 타임아웃!!!");
            }
        }
    }
}
