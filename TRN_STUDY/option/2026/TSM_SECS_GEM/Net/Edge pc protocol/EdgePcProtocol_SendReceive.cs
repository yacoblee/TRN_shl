using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static TsmReference.MsgBox2;
using TsmReference;
using TsmStandardSecsGem.Main;

namespace TsmStandardSecsGem
{
    public partial class EdgePcProtocol
    {
        /// <summary>
        /// 외부 바코드 인터페이스에 연결 확인 메시지를 전송한다.
        /// </summary>
        private void SendRequest1()
        {
            Debugs.Get.TsmStandardSecsGem.Info();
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

        /// <summary>
        /// 연결 확인 응답을 처리한다.
        /// </summary>
        private void OnResponse1Received(string msg)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { msg });
            var dat = msg.FrJson<Response1>();
            if (dat.ID != "01")
            {
                RF.ShowAlarmMessageBox($"ID is invalid.");
                return;
            }
            if (dat.RESULT != "OK")
            {
                RF.ShowAlarmMessageBox($"RESULT is not OK.");
                return;
            }

            OnConnectedChanged(true);

            if (!_isConnectionCompleted)
            {
                _isConnectionCompleted = true;

                _timeoutTimer5Sec.Stop();
                _timeoutCountOfTimer5Sec = 0;
            }
            else
            {
                _timeoutTimer10Sec.Stop();
                _timeoutCountOfTimer10Sec = 0;
            }

            _connectionCheckTimer.Stop();
            _connectionCheckTimer.Start();
        }

        /// <summary>
        /// 외부 바코드 인터페이스가 전송한 바코드 정보를 처리한다.
        /// </summary>
        private void OnRequest4Received(string msg)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { msg });
            try
            {
                var dat = msg.FrJson<Request4>();

                var info = new BarcodeInfo()
                {
                    LaneNo = dat.CH.ToInt(),
                    Time = dat.TIME.ToDateTime("HH:mm:ss fff"),
                    Barcode = dat.BARCODE,
                    MagazineId = dat.MAGAZINE,
                    IsOnline = dat.STAT == "ONLINE",
                };

                OnBarcodeInfoChanged(info);

                SendResponse4(info.LaneNo, true);
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
            }
        }

        /// <summary>
        /// 바코드 정보 수신 결과를 외부 바코드 인터페이스로 회신한다.
        /// </summary>
        private void SendResponse4(int ch, bool ok)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ch, ok });
            var dat = new Response4()
            {
                ID = "04",
                CH = $"{ch}",
                RESULT = ok ? "OK" : "NG",
            };

            var msg = dat.ToJson();
            _socket.Send(msg);
        }

        /// <summary>
        /// 앞장비 SMEMA ON 이벤트를 바코드 리딩 요청으로 연결한다.
        /// </summary>
        private void OnFrontSmemaOnOccurred(object sender, int ch)
        {
            if (_socket != null && _socket.IsConnected)
            {
                SendRequest5(ch);
            }
        }

        /// <summary>
        /// 지정 Lane의 바코드 리딩을 외부 바코드 인터페이스에 요청한다.
        /// </summary>
        private void SendRequest5(int ch)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ch });

            if (_socket == null || !_socket.IsConnected)
            {
                RF.ShowAlarmMessageBox("바코드 인터페이스가 연결되어 있지 않습니다.");
                return;
            }

            var dat = new Request5()
            {
                ID = "05",
                EQP_ID = CFG.Get.EqpId,
                CH = $"{ch}",
                TYPE = "TRG",
            };

            var msg = dat.ToJson();
            _socket.Send(msg);

            _timeoutTimerOfRequest05?.Stop();
            _timeoutTimerOfRequest05?.Start();
        }

        /// <summary>
        /// 바코드 리딩 요청 응답을 처리한다.
        /// </summary>
        private void OnResponse5Received(string msg)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { msg });
            try
            {
                _timeoutTimerOfRequest05?.Stop();

                var dat = msg.FrJson<Response5>();

                var info = new BarcodeInfo()
                {
                    LaneNo = dat.CH.ToInt(),
                    Time = dat.TIME.ToDateTime("HH:mm:ss fff"),
                    Barcode = dat.BARCODE,
                    MagazineId = dat.MAGAZINE,
                    IsOnline = dat.STAT == "ONLINE",
                };

                OnBarcodeInfoChanged(info);

                SendRequest8(info.LaneNo, true);
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
            }
        }

        /// <summary>
        /// 바코드 리딩 응답 처리 결과를 외부 바코드 인터페이스로 전송한다.
        /// </summary>
        private void SendRequest8(int ch, bool ok)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ch, ok });
            var dat = new Request8()
            {
                ID = "08",
                CH = $"{ch}",
                RESULT = ok ? "OK" : "NG",
            };

            var msg = dat.ToJson();
            _socket.Send(msg);
        }

        /// <summary>
        /// 외부 바코드 인터페이스의 데이터 전송 오류를 알람으로 표시한다.
        /// </summary>
        private void OnResponse6Received(string msg)
        {
            var alarm = "바코드 데이터 전송 에러!!!";
            Debugs.Get.TsmStandardSecsGem.Info(new { msg, alarm });
            RF.ShowAlarmMessageBox(alarm);
        }

        /// <summary>
        /// 외부 장치의 RUN/STOP 상태 요청을 처리한다.
        /// </summary>
        private void OnRequest11Received(string msg)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { msg });
            try
            {
                var dat = msg.FrJson<Request11>();

                var state = dat.STAT;

                if (state == "STOP")
                {
                    RF.ChangeReflowMode(REFLOW_MODE.MANUAL);
                }

                SendResponse11(true);
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
                SendResponse11(false);
            }
        }

        /// <summary>
        /// 외부 장치 상태 요청 처리 결과를 회신한다.
        /// </summary>
        private void SendResponse11(bool ok)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { ok });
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
