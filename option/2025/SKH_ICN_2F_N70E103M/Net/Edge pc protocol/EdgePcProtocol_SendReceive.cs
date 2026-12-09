using GEM2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;
using static TsmReference.MsgBox2;

namespace SKH_ICN_2F_N70E103M
{
    public partial class EdgePcProtocol
    {
        private void SendRequest1()
        {
            Debugs.Get.SKHICN2.Info();
            var dat = new Request1()
            {
                ID = "01",
                EQP_ID = CFG.Get.EqpId,
            };

            var msg = dat.ToJson();
            _socket.Send(msg);

            if (!_isConnectionCompleted)
            {
                _timeoutTimer5Sec.Stop();
                _timeoutTimer5Sec.Start();
            }
            else
            {
                _timeoutTimer10Sec.Stop();
                _timeoutTimer10Sec.Start();
            }
        }

        private void OnResponse1Received(string msg)
        {
            Debugs.Get.SKHICN2.Info(new { msg });
            var dat = msg.FrJson<Response1>();
            if (dat.ID != "01")
            {
                RF.WriteD1206_SmemaScanPending(Lane.All);
                RF.ShowAlarmMessageBox($"ID is invalid.");
                return;
            }
            if (dat.RESULT != "OK")
            {
                RF.WriteD1206_SmemaScanPending(Lane.All);
                RF.ShowAlarmMessageBox($"RESULT is not OK.");
                return;
            }

            OnConnectedChanged(true);

            if (!_isConnectionCompleted)
            {
                // 최초 연결 완료.
                _isConnectionCompleted = true;

                // 5초 타임 아웃 타이머 정지.
                _timeoutTimer5Sec.Stop();
                _timeoutCountOfTimer5Sec = 0;
            }
            else
            {
                // 10초 타임아웃 타이머 정지.
                _timeoutTimer10Sec.Stop();
                _timeoutCountOfTimer10Sec = 0;
            }

            // 연결 확인 타이머 시작.
            _connectionCheckTimer.Stop();
            _connectionCheckTimer.Start();
        }

        private void OnRequest4Received(string msg)
        {
            Debugs.Get.SKHICN2.Info(new { msg });
            var startedRequestChannel = 0;
            try
            {
                var dat = msg.FrJson<Request4>();
                var requestChannel = dat.CH.ToInt();
                Lane lane;
                if (!TryGetLaneFromChannel(requestChannel, out lane))
                {
                    if (requestChannel == 0)
                    {
                        // Edge PC 프로토콜 문서상 CH=0은 앞단 장비 PC에서 발생한 바코드이다.
                        // 기존처럼 수신 표시와 Response04는 유지하되, Reflow 1/2레인 배열과 SMEMA 허가 흐름에는 연결하지 않는다.
                        var frontInfo = CreateBarcodeInfo(dat, requestChannel);
                        OnBarcodeInfoChanged(frontInfo);
                        SendResponse4(requestChannel, true);
                        return;
                    }

                    // Request04도 Edge PC에서 들어오는 바코드 경로이므로 문서상 채널이 아니면 GEM 레인 배열까지 전달하지 않는다.
                    // 비정상 CH는 다음 메시지 대기만 만들지 않도록 NG 응답 후 전체 차단 상태로 빠져 배열 인덱스 예외를 막는다.
                    Debugs.Get.SKHICN2.Error(new { InvalidRequest04Channel = requestChannel });
                    RF.WriteD1206_SmemaScanPending(Lane.All);
                    SendResponse4(requestChannel, false);
                    return;
                }

                var info = CreateBarcodeInfo(dat, requestChannel);
                if (string.IsNullOrWhiteSpace(info.Barcode))
                {
                    // Request04는 Edge PC가 먼저 바코드를 보내는 경로이지만 빈 값은 정상 PCB 정보가 아니다.
                    // null, 빈 문자열, 공백이 X-GEM 확인 단계로 넘어가 서로 같은 값으로 판정되지 않게 즉시 NG 처리한다.
                    Debugs.Get.SKHICN2.Error(new { EmptyRequest04Barcode = true, requestChannel });
                    RF.WriteD1206_SmemaScanPending(lane);
                    SendResponse4(requestChannel, false);
                    return;
                }

                startedRequestChannel = requestChannel;
                if (!TryStartReceivedBarcode(requestChannel, lane, "REQUEST04"))
                {
                    startedRequestChannel = 0;
                    // Request04는 Edge PC가 먼저 바코드를 보내는 기존 경로다. 진행 중인 Request05나
                    // GEM 확인과 겹친 메시지는 별도 PCB인지 구분할 수 없으므로 NG로 응답하고 새 허가로 처리하지 않는다.
                    SendResponse4(info.LaneNo, false);
                    return;
                }

                lock (_request05StateLock)
                {
                    _acceptedResponse05Barcodes[requestChannel] = info.Barcode;
                }

                OnBarcodeInfoChanged(info);

                SendResponse4(info.LaneNo, true);
            }
            catch (Exception ex)
            {
                Debugs.Get.SKHICN2.Error(ex);
                Lane lane;
                if (TryGetLaneFromChannel(startedRequestChannel, out lane))
                {
                    Request05LaneState previousState;
                    // 바코드 전달 도중 예외가 발생해도 GEM 전송 여부를 확정할 수 없으므로
                    // 새 요청을 바로 열지 않고 연결 재설정 또는 늦은 Confirm 처리까지 차단 상태를 유지한다.
                    TryChangeRequest05LaneState(
                        startedRequestChannel,
                        Request05LaneState.WaitingGemConfirm,
                        Request05LaneState.InvalidatedWaitingGemConfirm,
                        out previousState);
                    RF.WriteD1206_SmemaScanPending(lane);
                }
            }
        }

        private BarcodeInfo CreateBarcodeInfo(Request4 dat, int ch)
        {
            return new BarcodeInfo()
            {
                LaneNo = ch,
                Time = dat.TIME.ToDateTime("HH:mm:ss fff"),
                Barcode = dat.BARCODE,
                MagazineId = dat.MAGAZINE,
                IsOnline = dat.STAT == "ONLINE",
            };
        }

        private void SendResponse4(int ch, bool ok)
        {
            Debugs.Get.SKHICN2.Info(new { ch, ok });
            var dat = new Response4()
            {
                ID = "04",
                CH = $"{ch}",
                RESULT = ok ? "OK" : "NG",
            };

            var msg = dat.ToJson();
            _socket.Send(msg);
        }

        // 260120 jdh SK하이닉스 이천
        // 앞장비 스메마 ON 이벤트
        private void OnFrontSmemaOnOccurred(object sender, int ch)
        {
            if (_socket != null && _socket.IsConnected)
            {
                TryStartRequest5(ch, "FRONT_SMEMA");
                return;
            }

            Lane lane;
            if (TryGetLaneFromChannel(ch, out lane))
            {
                // 앞장비 신호가 들어와도 Edge PC와 통신할 수 없으면 정상 바코드를 받을 수 없다.
                // 기존 허가 비트가 남아 있더라도 사용하지 않도록 해당 레인을 닫은 상태로 유지한다.
                Debugs.Get.SKHICN2.Error(new { Request05SuppressedWhileDisconnected = true, ch });
                RF.WriteD1206_SmemaScanPending(lane);
            }
            else
            {
                Debugs.Get.SKHICN2.Error(new { InvalidFrontSmemaChannel = ch });
                RF.WriteD1206_SmemaScanPending(Lane.All);
            }
        }

        // 260526 jdh
        public GEM2.ControlState Gem2ControlState = ControlState.Offline;

        private bool TryGetLaneFromChannel(int ch, out Lane lane)
        {
            if (ch == 1)
            {
                lane = Lane.Lane1;
                return true;
            }
            if (ch == 2)
            {
                lane = Lane.Lane2;
                return true;
            }

            lane = Lane.All;
            return false;
        }

        /// <summary>
        /// 레인이 대기 상태일 때만 새 Request05 흐름을 시작한다.
        /// W476 앞장비 신호와 IO16.04/05가 한 번의 투입 처리 중 모두 발생할 수 있으므로,
        /// 이미 응답 대기·GEM 확인·투입 허가 중인 레인의 두 번째 트리거는 여기에서 종료한다.
        /// </summary>
        private bool TryStartRequest5(int ch, string trigger)
        {
            Lane lane;
            if (!TryGetLaneFromChannel(ch, out lane))
            {
                Debugs.Get.SKHICN2.Error(new { InvalidRequest05Channel = ch, trigger });
                RF.WriteD1206_SmemaScanPending(Lane.All);
                return false;
            }

            Request05LaneState previousState;
            lock (_request05StateLock)
            {
                previousState = _request05LaneStates[ch];
                if (previousState == Request05LaneState.Idle)
                {
                    _request05LaneStates[ch] = Request05LaneState.WaitingResponse;
                    _acceptedResponse05Barcodes[ch] = null;
                    SendRequest5(ch);
                }
            }

            if (previousState != Request05LaneState.Idle)
            {
                Debugs.Get.SKHICN2.Info(new
                {
                    Request05DuplicateSuppressed = true,
                    ch,
                    trigger,
                    State = previousState,
                });
                return false;
            }

            return true;
        }

        /// <summary>
        /// Edge PC가 먼저 바코드를 보내는 Request04의 기존 처리 흐름을 레인 상태 관리에 연결한다.
        /// Request05와 동시에 진행시키면 어느 바코드에 대한 GEM 결과인지 구분할 수 없으므로
        /// 해당 레인이 대기 상태일 때만 새 PCB_LOAD 확인을 시작한다.
        /// </summary>
        private bool TryStartReceivedBarcode(int ch, Lane lane, string trigger)
        {
            Request05LaneState previousState;
            lock (_request05StateLock)
            {
                previousState = _request05LaneStates[ch];
                if (previousState == Request05LaneState.Idle)
                {
                    _request05LaneStates[ch] = Request05LaneState.WaitingGemConfirm;
                    PrepareBarcodeLaneState(ch, lane);
                }
            }

            if (previousState != Request05LaneState.Idle)
            {
                Debugs.Get.SKHICN2.Info(new
                {
                    ReceivedBarcodeDuplicateSuppressed = true,
                    ch,
                    trigger,
                    State = previousState,
                });
                return false;
            }

            return true;
        }

        private void ForceStartRequest5(int ch, string trigger)
        {
            Lane lane;
            if (!TryGetLaneFromChannel(ch, out lane))
            {
                Debugs.Get.SKHICN2.Error(new { InvalidRequest05Channel = ch, trigger });
                RF.WriteD1206_SmemaScanPending(Lane.All);
                return;
            }

            var blockedByInvalidatedResponse = false;
            lock (_request05StateLock)
            {
                var previousState = _request05LaneStates[ch];
                if (previousState == Request05LaneState.InvalidatedWaitingResponse ||
                    previousState == Request05LaneState.InvalidatedWaitingGemConfirm)
                {
                    // 요청 번호가 없는 프로토콜에서는 남아 있는 이전 응답과 새 수동 요청의 응답을 구분할 수 없다.
                    // 정상 상태의 수동 재스캔은 유지하되, 무효화된 응답을 기다리는 동안에는 새 요청을 겹쳐 보내지 않는다.
                    blockedByInvalidatedResponse = true;
                }
                else
                {
                    _request05LaneStates[ch] = Request05LaneState.WaitingResponse;
                    _acceptedResponse05Barcodes[ch] = null;
                    Debugs.Get.SKHICN2.Info(new { Request05Forced = true, ch, trigger, PreviousState = previousState });
                    SendRequest5(ch);
                }
            }

            if (blockedByInvalidatedResponse)
            {
                Debugs.Get.SKHICN2.Error(new { ManualRequest05Suppressed = true, ch, trigger });
                RF.WriteD1206_SmemaScanPending(lane);
                RF.ShowAlarmMessageBox("이전 바코드 응답 처리 중입니다. Edge PC 연결을 재시작한 후 재스캔해 주십시오.");
            }
        }

        private bool TryChangeRequest05LaneState(
            int ch,
            Request05LaneState expected,
            Request05LaneState next,
            out Request05LaneState previous)
        {
            lock (_request05StateLock)
            {
                previous = _request05LaneStates[ch];
                if (previous != expected)
                {
                    return false;
                }

                _request05LaneStates[ch] = next;
                return true;
            }
        }

        private bool TryAuthorizeRequest05(
            int ch,
            Lane lane,
            Request05LaneState expected,
            PcbLoadConfirmInfo boardInfo,
            out Request05LaneState previous)
        {
            lock (_request05StateLock)
            {
                previous = _request05LaneStates[ch];
                if (previous != expected)
                {
                    return false;
                }

                // 판정 정보가 없는 Offline 통과는 기존 동작대로 허가만 처리한다.
                // X-GEM 승인 경로는 PCB 정보 저장을 먼저 끝낸 뒤 PLC 허가를 내서 PCB IN과의 순서 경쟁을 막는다.
                if (boardInfo != null)
                {
                    RF.SetLatestBoardInfo(ch - 1, boardInfo);
                }
                _request05LaneStates[ch] = Request05LaneState.Authorized;
                // 상태 변경과 PLC 허가 쓰기 사이에 PCB IN이 끼어 이전 PCB의 허가가 다시 살아나지 않도록 같은 잠금에서 쓴다.
                RF.WriteD1206_12_SmemaPulse(lane);
                return true;
            }
        }

        private bool IsSameAuthorizedBarcode(int ch, string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
            {
                return false;
            }

            lock (_request05StateLock)
            {
                return _request05LaneStates[ch] == Request05LaneState.Authorized &&
                    string.Equals(
                        _acceptedResponse05Barcodes[ch],
                        barcode,
                        StringComparison.Ordinal);
            }
        }

        private bool TryCompleteInvalidatedGemConfirm(int ch, out Request05LaneState previous)
        {
            lock (_request05StateLock)
            {
                previous = _request05LaneStates[ch];
                if (previous != Request05LaneState.InvalidatedWaitingGemConfirm)
                {
                    return false;
                }

                // 무효화된 요청의 늦은 GEM 결과를 소진한 뒤에만 다음 자동 요청을 받을 수 있다.
                _request05LaneStates[ch] = Request05LaneState.Idle;
                return true;
            }
        }

        private bool TryCompleteInvalidatedResponse(int ch, out Request05LaneState previous)
        {
            lock (_request05StateLock)
            {
                previous = _request05LaneStates[ch];
                if (previous != Request05LaneState.InvalidatedWaitingResponse)
                {
                    return false;
                }

                // 폐기 응답에 대한 Request08 NG 전송까지 끝난 뒤에만 다음 자동 요청을 받을 수 있다.
                _request05LaneStates[ch] = Request05LaneState.Idle;
                return true;
            }
        }

        private void ResetRequest05LaneStates()
        {
            lock (_request05StateLock)
            {
                _request05LaneStates[1] = Request05LaneState.Idle;
                _request05LaneStates[2] = Request05LaneState.Idle;
                _acceptedResponse05Barcodes[1] = null;
                _acceptedResponse05Barcodes[2] = null;
            }
        }

        private void RF_PcbLoaded(object sender, PCBInfo pcb)
        {
            if (pcb == null)
            {
                Debugs.Get.SKHICN2.Error("RF_PcbLoaded pcb is null.");
                return;
            }

            Lane lane;
            if (!TryGetLaneFromChannel(pcb.LaneNo, out lane))
            {
                Debugs.Get.SKHICN2.Error(new { InvalidPcbLoadedLane = pcb.LaneNo });
                return;
            }

            Request05LaneState previousState;
            lock (_request05StateLock)
            {
                previousState = _request05LaneStates[pcb.LaneNo];
                if (previousState == Request05LaneState.WaitingResponse)
                {
                    _request05LaneStates[pcb.LaneNo] = Request05LaneState.InvalidatedWaitingResponse;
                }
                else if (previousState == Request05LaneState.WaitingGemConfirm)
                {
                    _request05LaneStates[pcb.LaneNo] = Request05LaneState.InvalidatedWaitingGemConfirm;
                }
                else if (previousState == Request05LaneState.InvalidatedWaitingResponse ||
                         previousState == Request05LaneState.InvalidatedWaitingGemConfirm)
                {
                    // 앞선 조기 PCB IN으로 무효화된 응답을 아직 기다리는 상태는 추가 PCB IN으로 해제하지 않는다.
                    // 이 상태가 Idle로 바뀌면 늦은 응답이 다음 자동 Request05의 결과로 처리될 수 있다.
                }
                else
                {
                    _request05LaneStates[pcb.LaneNo] = Request05LaneState.Idle;
                }
                _acceptedResponse05Barcodes[pcb.LaneNo] = null;
                _timeoutTimersOfRequest05[pcb.LaneNo]?.Stop();
                _timeoutCountsOfRequest05[pcb.LaneNo] = 0;
                // PLC의 PCB IN RESET과 별개로 MMI에서도 허가 비트를 OFF로 내린다.
                // 연속 PCB에서 직전 W476.12/13이 남아 다음 보드가 따라 들어오는 경로를 여기서 닫는다.
                RF.WriteD1206_SmemaScanPending(lane);
            }

            if (previousState == Request05LaneState.WaitingResponse ||
                previousState == Request05LaneState.WaitingGemConfirm ||
                previousState == Request05LaneState.InvalidatedWaitingResponse ||
                previousState == Request05LaneState.InvalidatedWaitingGemConfirm)
            {
                // PCB IN이 먼저 발생한 요청은 이후 Response05나 Confirm=T가 도착해도 현재 PCB의 허가로 사용할 수 없다.
                // 다음 PCB까지 열리지 않도록 차단은 유지하고, 늦게 도착한 결과는 상태 검사에서 폐기한다.
                Debugs.Get.SKHICN2.Error(new
                {
                    PcbLoadedBeforeAuthorization = true,
                    Lane = pcb.LaneNo,
                    PreviousState = previousState,
                });
            }
            else if (previousState == Request05LaneState.Authorized)
            {
                Debugs.Get.SKHICN2.Info(new
                {
                    Request05CycleCompleted = true,
                    Lane = pcb.LaneNo,
                    PreviousState = previousState,
                });
            }
            else
            {
                // 정상 투입은 반드시 Authorized 상태를 거친다. Idle에서 PCB IN이 발생하면
                // MMI 허가 이외의 경로로 PCB가 들어온 것이므로 재발 원인 구분이 가능하도록 별도 기록한다.
                Debugs.Get.SKHICN2.Error(new
                {
                    PcbLoadedWithoutTrackedAuthorization = true,
                    Lane = pcb.LaneNo,
                    PreviousState = previousState,
                });
            }
        }

        private void PrepareBarcodeLaneState(int ch, Lane lane)
        {
            // Request04/05에서 CH 1/2 검증을 통과한 뒤에만 호출된다.
            // 내부 최신 보드/바코드 배열은 0/1 인덱스를 사용하므로 여기에서만 1-base 채널을 0-base로 변환한다.
            var laneIndex = ch - 1;

            // 현장 로그에서 Dummy 응답이 PCB IN 이후 늦게 도착한 케이스가 있었다.
            // 새 Request05가 시작되면 이전 Confirm=T 판정이 빈 바코드 PCB에 붙지 않도록 레인 상태를 먼저 비운다.
            RF.SetLatestBoardInfo(laneIndex, null);
            RF.SetLatestBarcodeInfo(laneIndex, string.Empty);

            // NE7119의 D1206.12/13은 출력 닫기 토글이 아니라 투입 허가 SET 비트다.
            // 새 Request05에서는 차단 비트를 세우는 동시에 이전 허가를 내려 Confirm=T 전 투입 경로를 닫는다.
            RF.WriteD1206_SmemaScanPending(lane);
        }

        private void SendRequest5(int ch, bool resetTimeoutCount = true)
        {
            Lane lane;
            if (!TryGetLaneFromChannel(ch, out lane))
            {
                Debugs.Get.SKHICN2.Error(new { InvalidRequest05Channel = ch });
                // 채널이 틀린 요청은 투입 허가로 해석되면 안 되므로 전체 SMEMA를 막는다.
                RF.WriteD1206_SmemaScanPending(Lane.All);
                return;
            }

            PrepareBarcodeLaneState(ch, lane);

            // 260526 jdh 김준영 TL 요청 Offline일때 항상 OK되게
            if (CFG.Get.PassWhenOffline && Gem2ControlState == GEM2.ControlState.Offline)
            {
                // 현장 운용 옵션: GEM Offline 상태에서 PassWhenOffline이면 기존 요구대로 바코드/GEM 확인 없이 투입 허가한다.
                Debugs.Get.SKHICN2.Info(new { PassWhenOffline = true, Gem2ControlState, ch });
                _timeoutTimersOfRequest05[ch]?.Stop();
                _timeoutCountsOfRequest05[ch] = 0;
                Request05LaneState previousState;
                if (!TryAuthorizeRequest05(
                    ch,
                    lane,
                    Request05LaneState.WaitingResponse,
                    null,
                    out previousState))
                {
                    Debugs.Get.SKHICN2.Error(new
                    {
                        PassWhenOfflineAuthorizationIgnored = true,
                        ch,
                        State = previousState,
                    });
                    RF.WriteD1206_SmemaScanPending(lane);
                }
            }
            else
            {
                Debugs.Get.SKHICN2.Info(new { ch });
                var dat = new Request5()
                {
                    ID = "05",
                    EQP_ID = CFG.Get.EqpId,
                    CH = $"{ch}", // 1, 2
                    TYPE = "TRG", // SCAN, RE, TRG
                };

                var msg = dat.ToJson();
                _socket.Send(msg);

                if (resetTimeoutCount)
                {
                    _timeoutCountsOfRequest05[ch] = 0;
                }
                _timeoutTimersOfRequest05[ch]?.Stop();
                _timeoutTimersOfRequest05[ch]?.Start();
            }
        }

        private void OnResponse5Received(string msg)
        {
            Debugs.Get.SKHICN2.Info(new { msg });
            var responseChannel = 0;
            var hasValidResponseLane = false;
            var responseLane = Lane.All;
            try
            {
                var dat = msg.FrJson<Response5>();
                responseChannel = dat.CH.ToInt();
                Lane lane;
                if (!TryGetLaneFromChannel(responseChannel, out lane))
                {
                    if (responseChannel == 0)
                    {
                        // Edge PC 프로토콜 문서상 Response05의 CH=0도 앞단 장비 PC 채널이다.
                        // 이 장비의 투입 허가는 1/2레인 Confirm 결과로만 열어야 하므로 표시만 갱신하고 레인 처리는 하지 않는다.
                        var frontInfo = CreateBarcodeInfo(dat, responseChannel);
                        OnBarcodeInfoChanged(frontInfo);
                        return;
                    }

                    Debugs.Get.SKHICN2.Error(new { InvalidResponse05Channel = responseChannel });
                    RF.WriteD1206_SmemaScanPending(Lane.All);
                    return;
                }

                hasValidResponseLane = true;
                responseLane = lane;

                Request05LaneState previousState;
                var responseWasInvalidated = false;
                string acceptedResponseBarcode;
                lock (_request05StateLock)
                {
                    previousState = _request05LaneStates[responseChannel];
                    acceptedResponseBarcode = _acceptedResponse05Barcodes[responseChannel];
                    if (previousState == Request05LaneState.WaitingResponse)
                    {
                        _request05LaneStates[responseChannel] = Request05LaneState.WaitingGemConfirm;
                        _acceptedResponse05Barcodes[responseChannel] = dat.BARCODE;
                    }
                    else if (previousState == Request05LaneState.InvalidatedWaitingResponse)
                    {
                        // PCB IN 또는 최종 타임아웃 뒤 도착한 Response05는 폐기한다. Request08 NG 전송이 끝날 때까지는
                        // 무효 상태를 유지해 새 자동 요청이 이 응답 처리 중간에 시작되지 않게 한다.
                        responseWasInvalidated = true;
                    }
                }

                if (responseWasInvalidated)
                {
                    _timeoutTimersOfRequest05[responseChannel]?.Stop();
                    _timeoutCountsOfRequest05[responseChannel] = 0;
                    Debugs.Get.SKHICN2.Error(new
                    {
                        Response05IgnoredAfterInvalidation = true,
                        responseChannel,
                        dat.BARCODE,
                    });
                    RF.WriteD1206_SmemaScanPending(lane);
                    SendRequest8(new Received5Complete(responseChannel, "F"));
                    TryCompleteInvalidatedResponse(responseChannel, out previousState);
                    return;
                }

                if (previousState != Request05LaneState.WaitingResponse)
                {
                    // PCB IN 뒤 도착한 응답 또는 타임아웃 재시도의 두 번째 응답은 현재 PCB와 결합할 근거가 없다.
                    // GEM PCB_LOAD로 전달하지 않고 차단 상태를 유지해 이전/다음 보드 판정이 섞이지 않게 한다.
                    Debugs.Get.SKHICN2.Error(new
                    {
                        Response05Ignored = true,
                        responseChannel,
                        State = previousState,
                        dat.BARCODE,
                    });
                    if (previousState == Request05LaneState.Authorized &&
                        !string.IsNullOrWhiteSpace(dat.BARCODE) &&
                        string.Equals(
                            acceptedResponseBarcode,
                            dat.BARCODE,
                            StringComparison.Ordinal))
                    {
                        // Edge PC 사양은 Request08을 받을 때까지 같은 Response05를 반복할 수 있다.
                        // 이미 승인한 동일 바코드는 GEM으로 다시 보내지 않고 기존 OK만 재전송해 반복 전송을 종료시킨다.
                        Debugs.Get.SKHICN2.Info(new
                        {
                            AuthorizedResponse05AcknowledgedAgain = true,
                            responseChannel,
                            dat.BARCODE,
                        });
                        SendRequest8Result(responseChannel, true);
                    }
                    else if (previousState != Request05LaneState.Authorized)
                    {
                        RF.WriteD1206_SmemaScanPending(lane);
                    }
                    return;
                }

                _timeoutTimersOfRequest05[responseChannel]?.Stop();
                _timeoutCountsOfRequest05[responseChannel] = 0;

                if (string.IsNullOrWhiteSpace(dat.BARCODE))
                {
                    // Edge PC 사양상 빈 바코드는 실제 PCB 없음 또는 읽기 실패 흐름이다.
                    // GEM으로 넘기지 않고 즉시 Request08 NG를 보내 이전 OK 판정 재사용과 투입 허가를 막는다.
                    Debugs.Get.SKHICN2.Error(new { EmptyResponse05Barcode = true, responseChannel });
                    // responseChannel은 위에서 CH 1/2 검증을 통과했다.
                    // 레거시 SetLatest* API는 0-base lane index를 받으므로 검증된 채널만 변환한다.
                    var responseLaneIndex = responseChannel - 1;
                    RF.SetLatestBoardInfo(responseLaneIndex, null);
                    RF.SetLatestBarcodeInfo(responseLaneIndex, string.Empty);
                    SendRequest8(new Received5Complete(responseChannel, "F"));
                    return;
                }

                var info = new BarcodeInfo()
                {
                    LaneNo = responseChannel,
                    Time = dat.TIME.ToDateTime("HH:mm:ss fff"),
                    Barcode = dat.BARCODE,
                    MagazineId = dat.MAGAZINE,
                    IsOnline = dat.STAT == "ONLINE",
                };

                OnBarcodeInfoChanged(info);

                // 260526 jdh
                //SendRequest8(info.LaneNo, true);
            }
            catch (Exception ex)
            {
                Debugs.Get.SKHICN2.Error(ex);

                if (hasValidResponseLane)
                {
                    Request05LaneState previousState;
                    if (TryChangeRequest05LaneState(
                        responseChannel,
                        Request05LaneState.WaitingGemConfirm,
                        Request05LaneState.Idle,
                        out previousState))
                    {
                        // 응답을 현재 요청으로 접수한 뒤 후속 변환이 실패하면 허가 상태로 남기지 않는다.
                        RF.WriteD1206_SmemaScanPending(responseLane);
                    }
                }

                //SendRequest8(dat.CH.ToInt(), false);
            }
        }

        private BarcodeInfo CreateBarcodeInfo(Response5 dat, int ch)
        {
            return new BarcodeInfo()
            {
                LaneNo = ch,
                Time = dat.TIME.ToDateTime("HH:mm:ss fff"),
                Barcode = dat.BARCODE,
                MagazineId = dat.MAGAZINE,
                IsOnline = dat.STAT == "ONLINE",
            };
        }

        // 260526 jdh
        //private void SendRequest8(int ch, bool ok)
        public void SendRequest8(Received5Complete data)
        {
            if (data == null)
            {
                Debugs.Get.SKHICN2.Error("SendRequest8 data is null.");
                RF.WriteD1206_SmemaScanPending(Lane.All);
                return;
            }

            Lane lane;
            var isValidLane = TryGetLaneFromChannel(data.Ch, out lane);

            if (string.IsNullOrEmpty(data.Result))
            {
                Debugs.Get.SKHICN2.Error("SendRequest8 Result Empty.");
                if (isValidLane)
                {
                    Request05LaneState previousState;
                    TryChangeRequest05LaneState(
                        data.Ch,
                        Request05LaneState.WaitingGemConfirm,
                        Request05LaneState.Idle,
                        out previousState);
                }
                RF.WriteD1206_SmemaScanPending(isValidLane ? lane : Lane.All);
                return;
            }

            var requestedOk = data.Result == "T";
            var ok = false;
            var completeInvalidatedGemConfirm = false;

            // 260526 jdh
            if (requestedOk && isValidLane)
            {
                Request05LaneState previousState;
                if (TryAuthorizeRequest05(
                    data.Ch,
                    lane,
                    Request05LaneState.WaitingGemConfirm,
                    data.BoardInfo,
                    out previousState))
                {
                    ok = true;
                    data.Accepted = true;
                }
                else if (previousState == Request05LaneState.Authorized &&
                         IsSameAuthorizedBarcode(data.Ch, data.BoardInfo?.PcbId))
                {
                    // 동일 승인 건의 S2F41 또는 Response05가 반복된 경우 실제 허가 비트를 다시 쓰지 않고
                    // Edge PC에 기존 OK만 재전송한다. 다른 PCB_ID의 늦은 T 판정은 아래 경로에서 계속 거부한다.
                    ok = true;
                    data.Accepted = true;
                    Debugs.Get.SKHICN2.Info(new
                    {
                        AuthorizedPcbLoadConfirmAcknowledgedAgain = true,
                        data.Ch,
                        data.BoardInfo.PcbId,
                    });
                }
                else
                {
                    // PCB IN이 GEM 확인보다 먼저 끝난 경우 늦은 Confirm=T로 다음 PCB 투입을 열면 안 된다.
                    Debugs.Get.SKHICN2.Error(new
                    {
                        LatePcbLoadConfirmIgnored = true,
                        data.Ch,
                        State = previousState,
                    });
                    // 현재 투입이 이미 승인된 뒤 같은 결과가 반복된 경우에는 기존 허가를 건드리지 않는다.
                    // 승인 전 또는 PCB IN으로 무효화된 결과만 차단 상태로 유지한다.
                    if (previousState != Request05LaneState.Authorized)
                    {
                        RF.WriteD1206_SmemaScanPending(lane);
                    }
                    completeInvalidatedGemConfirm =
                        previousState == Request05LaneState.InvalidatedWaitingGemConfirm;
                }
            }
            else
            {
                Request05LaneState previousState = Request05LaneState.Idle;
                var resultAccepted = isValidLane &&
                    TryChangeRequest05LaneState(
                        data.Ch,
                        Request05LaneState.WaitingGemConfirm,
                        Request05LaneState.Idle,
                        out previousState);

                if (!resultAccepted && isValidLane)
                {
                    completeInvalidatedGemConfirm =
                        previousState == Request05LaneState.InvalidatedWaitingGemConfirm;
                }

                data.Accepted = resultAccepted;

                if (!resultAccepted && isValidLane)
                {
                    Debugs.Get.SKHICN2.Info(new
                    {
                        StalePcbLoadResultIgnored = true,
                        data.Ch,
                        data.Result,
                        State = previousState,
                    });
                }
                // Request8 NG/F/R 경로는 투입 허가 펄스를 주지 않고 해당 레인을 다시 막는다.
                // 사양상 Confirm=T만 투입 허가이며, F/R은 작업자 조치나 레시피 변경 뒤 재요청 흐름으로 돌아간다.
                RF.WriteD1206_SmemaScanPending(isValidLane ? lane : Lane.All);
                if (resultAccepted && data.Result == "F")
                {
                    RF.WriteD1207_08_BarcodeError(lane);
                }
            }

            Debugs.Get.SKHICN2.Info(new { data.Ch, RequestedResult = data.Result, ok });


            SendRequest8Result(data.Ch, ok);

            if (completeInvalidatedGemConfirm)
            {
                // 늦은 GEM 결과에 대한 Request08 NG를 먼저 전송한 뒤 상태를 열어
                // 다음 Request05가 이전 요청의 정리 메시지보다 앞서 전송되지 않게 한다.
                Request05LaneState previousState;
                TryCompleteInvalidatedGemConfirm(data.Ch, out previousState);
            }
        }

        /// <summary>
        /// 현재 레인 상태나 PLC 허가를 변경하지 않고 Edge PC에 Request08 결과만 전송한다.
        /// 승인된 동일 Response05의 반복 수신처럼 이미 끝난 판정을 다시 확인해 줄 때 사용한다.
        /// </summary>
        private void SendRequest8Result(int ch, bool ok)
        {
            var dat = new Request8()
            {
                ID = "08",
                CH = $"{ch}", // 1, 2
                RESULT = ok ? "OK" : "NG", //OK, NG
            };

            var msg = dat.ToJson();
            _socket.Send(msg);
        }

        private void OnResponse6Received(string msg)
        {
            var alarm = "바코드 데이터 전송 에러!!!";
            Debugs.Get.SKHICN2.Info(new { msg, alarm });
            RF.ShowAlarmMessageBox(alarm);
        }

        private void OnRequest11Received(string msg)
        {
            Debugs.Get.SKHICN2.Info(new { msg });
            try
            {
                var dat = msg.FrJson<Request11>();

                var state = dat.STAT; // RUN, STOP

                if (state == "STOP")
                {
                    RF.ChangeReflowMode(REFLOW_MODE.MANUAL);
                }

                SendResponse11(true);
            }
            catch (Exception ex)
            {
                Debugs.Get.SKHICN2.Error(ex);
                SendResponse11(false);
            }
        }

        private void SendResponse11(bool ok)
        {
            Debugs.Get.SKHICN2.Info(new { ok });
            var dat = new Response11()
            {
                ID = "11",
                RESULT = ok ? "OK" : "FAIL",
            };

            var msg = dat.ToJson();
            _socket.Send(msg);
        }
    }
}
