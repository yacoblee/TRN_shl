using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using static TsmReference.MsgBox2;
using TsmReference;

namespace SkHynixIcheon
{
    public partial class EdgePcProtocol
    {
        private void SendRequest1()
        {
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
                Logs.Get.SKHIC.Error(ex);

                //SendResponse4(dat.CH.ToInt(), false);
            }
        }

        private void SendResponse4(int ch, bool ok)
        {
            var dat = new Response4()
            {
                ID = "04",
                CH = $"{ch}",
                RESULT = ok ? "OK" : "NG",
            };

            var msg = dat.ToJson();
            _socket.Send(msg);
        }

        private void SendRequest5(int ch)
        {
            var dat = new Request5()
            {
                ID = "05",
                EQP_ID = CFG.Get.EqpId,
                CH = $"{ch}", // 1, 2
                TYPE = "TRG", // SCAN, RE, TRG
            };

            var msg = dat.ToJson();
            _socket.Send(msg);

            _timeoutTimerOfRequest05?.Stop();
            _timeoutTimerOfRequest05?.Start();
        }

        private void OnResponse5Received(string msg)
        {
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
                Logs.Get.SKHIC.Error(ex);

                //SendRequest8(dat.CH.ToInt(), false);
            }
        }

        private void SendRequest8(int ch, bool ok)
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
            RF.ShowAlarmMessageBox("바코드 데이터 전송 에러!!!");
        }

        private void OnRequest11Received(string msg)
        {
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
                Logs.Get.SKHIC.Error(ex);
                SendResponse11(false);
            }
        }

        private void SendResponse11(bool ok)
        {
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
