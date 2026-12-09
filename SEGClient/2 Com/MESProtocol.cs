using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

using TsmTCP.Standard;
using System.Threading.Tasks;
using static TsmReference.MsgBox2;
using System.Diagnostics;
using System.Threading;
using System.Runtime.Remoting.Messaging;

namespace TSMClientForSEG
{
    public class MESProtocol
    {
        //private NLogger5 _log = Logs.Get.SEGClient;

        #region Events
        public event TEvent<string> Notice;
        public event TEvent<bool> ConnectedChanged;
        public event TEvent<object> ChangeAutoRun;
        public event TEvent<object> ChangeManualRun;
        public event TEvent<string, string> ChangeRecipe;
        public event TEvent<int, bool> BlockSmema;
        public event TEvent<bool> TurnOnTowerLamp;
        public event TEvent<object> RequestPcbOutTime;
        public event TEvent<Exception> ThrowException;


        private void OnBlockSmema(string lane, bool block)
        {
            if (lane == "T")
            {
                BlockSmema?.Invoke(this, 0, block);
            }
            else if (lane == "F")
            {
                BlockSmema?.Invoke(this, 1, block);
            }
            else
            {
                BlockSmema?.Invoke(this, 2, block);
            }

        }

        private void OnRequestPcbOutTime()
        {
            RequestPcbOutTime?.BeginInvoke(this, null, new AsyncCallback(RequestPcbOutTimeCallback), null);
        }
        private void RequestPcbOutTimeCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<object>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void OnThrowException(Exception ex)
        {
            ThrowException?.BeginInvoke(this, ex, new AsyncCallback(ThrowExceptionCallback), null);
        }
        private void ThrowExceptionCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<Exception>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void OnNotice(string message)
        {
            Notice?.BeginInvoke(this, message, new AsyncCallback(NoticeCallback), null);
        }
        private void NoticeCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void OnConnectedChanged(bool connected)
        {
            if (IsConnected != connected)
            {
                IsConnected = connected;
                ConnectedChanged?.BeginInvoke(this, connected, new AsyncCallback(ConnectedChangedCallback), null);
            }
        }
        private void ConnectedChangedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<bool>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        #endregion

        public bool IsConnected { get; set; } = false;

        private PassiveSocket_1vs1 _socket;
        private string _presentMessage;
        private int _retryCount;
        private System.Timers.Timer _retryTimer;

        public enum STATE { OK = 0, NG, WAIT }

        public MESProtocol()
        {
            _retryCount = 0;
            _retryTimer = new System.Timers.Timer
            {
                AutoReset = false,
                Interval = SV.Get.RetryInterval,
            };
            _retryTimer.Elapsed += RetryTimer_Elapsed;

            _socket = new PassiveSocket_1vs1();
            _socket.Connected += Socket_Connected;
            _socket.MessageReceived += Socket_MessageReceived;
            _socket.MessageSent += Socket_MessageSent;
            _socket.ThrowException += Socket_ThrowException;
        }

        private void StartRetryTimer()
        {
            //if (_retryTimer != null)
            //{
            //    _retryTimer.AutoReset = false;
            //    _retryTimer.Interval = SV.Get.RetryInterval;
            //    _retryTimer.Start();
            //}
        }

        private void StopRetryTimer()
        {
            //if (_retryTimer != null)
            //{
            //    _retryTimer.Stop();
            //    _retryCount = 0;
            //}
        }

        private void RetryTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (_retryCount < SV.Get.RetryNumber)
            {
                _socket?.Send(_presentMessage);
                _retryCount++;
                StartRetryTimer();
            }
            else
            {
                _retryCount = 0;
            }
        }

        public void Dispose()
        {
            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;

                OnNotice("MES 통신을 중지합니다.");

                TEVENT.Unsubscribe(ref Notice);
                TEVENT.Unsubscribe(ref ConnectedChanged);
                TEVENT.Unsubscribe(ref ChangeAutoRun);
                TEVENT.Unsubscribe(ref ChangeManualRun);
                TEVENT.Unsubscribe(ref ChangeRecipe);
                TEVENT.Unsubscribe(ref BlockSmema);
                TEVENT.Unsubscribe(ref RequestPcbOutTime);

                //TEVENT.Unsubscribe(ref CheckModelChangeState);
                //TEVENT.Unsubscribe(ref CheckModelChangeExecutable);
                //TEVENT.Unsubscribe(ref CheckModelExists);
                TEVENT.Unsubscribe(ref ThrowException);

            }
        }

        public void Start()
        {
            if (_socket == null)
                return;

            //_socket.IP = SV.Get.IP;
            _socket.PORT = SV.Get.Port;
            _socket.EncodingType = Encoding.Default;

            _socket.Begin();

            OnNotice("MES 통신을 시작합니다.");
        }

        public void Stop()
        {
            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }

            OnNotice("MES 통신을 중지합니다.");
        }

        private void Socket_ThrowException(object s, Exception ex)
        {
            Debugs.Get.SegClient?.Error(ex);
        }

        private void Socket_MessageSent(object s, string message)
        {
            OnNotice($"[S] {message}");
        }

        private async void Socket_MessageReceived(object s, string message)
        {
            OnNotice($"[R] {message}");
            await Task.Factory.StartNew(() => ParseMessage(message));
        }

        private void Socket_Connected(object s, bool connected)
        {
            OnConnectedChanged(connected);
            OnNotice($"{(connected ? "통신 연결" : "통신 두절")}");
        }

        private void SendMessage(string[] message)
        {
            var joined = message?.Join("^");
            _socket?.Send(joined);
            _presentMessage = joined;
            //Main.Logger.Info($"[S] {joined}");
            //OnNotice($"[S] {joined}");
        }

        // SEND MESSAGES

        //public void ReplyModelRegistered(string recipe, bool exists)
        //{
        //    var data = new string[]
        //    {
        //        SV.Get.EquipmentName,
        //        "RESULT",
        //        "REGISTER",
        //        recipe,
        //        exists ? "OK" : "NG"
        //    };

        //    SendMessage(data);
        //}

        //public void ReplyModelChangeExecutable(bool enabled)
        //{
        //    var data = new string[]
        //    {
        //        SV.Get.EquipmentName,
        //        "RESULT",
        //        "STATUS",
        //        "CHNGSTART",
        //        enabled ? "OK" : "NG",
        //    };

        //    SendMessage(data);
        //}

        //// state => 0 = OK, 1 = NG, 2 = WAIT
        //public void ReplyModelChangeState(STATE state, string modelName = null, string errorCode = null, string errorMsg = null)
        //{
        //    var data = new List<string>();

        //    data.Add(SV.Get.EquipmentName);
        //    data.Add("RESULT");
        //    data.Add("CHNGEND");

        //    switch (state)
        //    {
        //        case STATE.OK:
        //            {
        //                data.Add("OK");
        //                data.Add(modelName);
        //            }
        //            break;

        //        case STATE.NG:
        //            data.Add("NG");
        //            data.Add(errorCode);
        //            data.Add(errorMsg);
        //            break;

        //        case STATE.WAIT:
        //            data.Add("WAIT");
        //            break;
        //    }


        //    SendMessage(data.ToArray());
        //}

        //public void SendState(string gyr, string alarmCode, string alarmComment)
        //{
        //    var data = new string[]
        //    {
        //        SV.Get.EquipmentName,
        //        "REPORT",
        //        "STATUS",
        //        "ALARM",
        //        gyr,
        //        alarmCode,
        //        alarmComment,
        //    };
        //    SendMessage(data);
        //    StartRetryTimer();
        //}

        #region Send
        public void SendMInfo(string lane)
        {
            var data = new string[]
            {
                "MInfo",
                SV.Get.EquipmentName,
                lane,
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMVer(string lane, string version)
        {
            var data = new string[]
            {
                "MVer",
                lane,
                version,
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMModel(string lane, string sp, string model)
        {
            var data = new string[]
            {
                "MModel",
                lane,
                sp,
                model,
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMSize(string lane, string sp, string model, string xsize, string ySize)
        {
            var data = new string[]
            {
                "MSize",
                lane,
                sp,
                model,
                $"{xsize},{ySize}"
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMWait(string lane, string sp, string status, string time)
        {
            var data = new string[]
            {
                "MWait",
                lane,
                sp,
                status,
                time
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMChange(string lane, string sp, string result)
        {
            var data = new string[]
            {
                "MChange",
                lane,
                sp,
                result
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMStatus(string lane, string sp, string result)
        {
            var data = new string[]
            {
                "MStatus",
                lane,
                sp,
                result
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMStop(string lane, string sp, string result)
        {
            var data = new string[]
            {
                "MStop",
                lane,
                sp,
                result
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMRun(string lane, string sp, string result)
        {
            var data = new string[]
            {
                "MRun",
                lane,
                sp,
                result
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMMatch(string lane, string sp, string count, string info)
        {
            var data = new string[]
            {
                "MMatch",
                lane,
                sp,
                count,
                info
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMMode(string lane, string sp, string mode, string result)
        {
            var data = new string[]
            {
                "MMode",
                lane,
                sp,
                mode,
                result
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMLock(string lane, string sp, string result)
        {
            var data = new string[]
            {
                "MLock",
                lane,
                sp,
                result
            };
            SendMessage(data);
            StartRetryTimer();
        }
        public void SendMUnlock(string lane, string sp, string result)
        {
            var data = new string[]
            {
                "MUnlock",
                lane,
                sp,
                result
            };
            SendMessage(data);
            StartRetryTimer();
        }

        private void SendNModel(string lane, string sp, string result)
        {
            var data = new string[]
            {
                "NModel",
                lane,
                sp,
                result,
            };
            SendMessage(data);
        }

        #endregion

        // RECEIVE MESSAGES

        private void ParseMessage(string message)
        {
            try
            {
                //OnNotice($"R >>> {message}");

                var splited = message.Split('^');
                //if (splited == null || splited.Length == 0)
                //    _log.Info("splited == 0");
                //else
                //    _log.Info($"{string.Join(", ", splited)}");

                switch (splited[0])
                {
                    case "MInfo":
                        SendMInfo("2"); // 1: 싱글, 2: 듀얼
                        break;

                    case "MVer":
                        SendMVer(splited[1], "2.6.3");
                        break;

                    case "MModel":
                        ReplyMModel(splited);
                        break;

                    case "MSize":
                        SendMSize(splited[1], splited[2], splited[3], "0.0", "0.0");
                        break;

                    case "MWait": // 스메마 차단
                        ReplyMWait(splited);
                        break;

                    case "MChange":
                        ReplyMChange(splited);
                        break;

                    case "MStatus":
                        SendMStatus(splited[1], splited[2], PV.Get.GetMStatusResult(splited[2]));
                        break;

                    case "MStop":
                        ReplyMStop(splited);
                        break;

                    case "MRun":
                        ReplyMRun(splited);
                        break;

                    case "MMatch":
                        ReplyMMatch(splited);
                        break;

                    case "NModel":
                        ReplyNModel(splited);
                        break;

                    #region 비사용
                    case "MMode": // 무조건 성공으로 응답. 
                        SendMMode(splited[1], splited[2], splited[3], "1");
                        break;

                    case "MLock":// 무조건 성공으로 응답. 
                        SendMLock(splited[1], splited[2], "1");
                        break;

                    case "MUnlock":// 무조건 성공으로 응답. 
                        SendMUnlock(splited[1], splited[2], "1");
                        break;
                        #endregion
                }
            }
            catch (Exception ex)
            {
                OnNotice($"수신된 메시지에 오류가 있습니다. {message}, {ex.Message}");
                Debugs.Get.SegClient.Error(ex);
            }
        }

        /// <summary>
        /// 자동 모드 + 경광등 ON
        /// </summary>
        private void ReplyMRun(string[] splited)
        {
            ChangeAutoRun?.Invoke(this, null);
            TurnOnTowerLamp?.Invoke(this, true);
            SendMRun(splited[1], splited[2], "1");
            StartTimerChangeSmema(splited[2], SV.Get.SameJobDelayTime);
        }

        /// <summary>
        /// 수동 모드 + 경광등 OFF
        /// </summary>
        private void ReplyMStop(string[] splited)
        {
            ChangeManualRun?.Invoke(this, null);
            TurnOnTowerLamp?.Invoke(this, false);
            SendMStop(splited[1], splited[2], "1");

        }

        /// <summary> 현재 레시피 확인 </summary>
        private void ReplyMMatch(string[] splited)
        {
            if (PV.Get.RecipeList == null || PV.Get.RecipeList.Length == 0)
            {
                SendMMatch(splited[1], splited[2], "0", "");
                OnNotice("레시피 리스트가 없습니다.");
            }
            else
            {
                SendMMatch(splited[1], splited[2], $"{PV.Get.RecipeList.Length}", string.Join(",", PV.Get.RecipeList.Select(x => x.Replace(".tsm", "")).ToArray()));
            }
        }

        /// <summary>
        /// 동종/이종 요청
        /// </summary>
        private void ReplyNModel(string[] splited)
        {
            var lane = splited[1];
            var sp = splited[2];
            var model = splited[3];
            try
            {
                if (sp == "T")
                {
                    var models = model.Split(",");

                    var nowJobPath1 = GetJobFilePath(PV.Get.NowJobName1);
                    var newJobPath1 = GetJobFilePath(PV.Get.NewJobName1 = models[0]);

                    var nowJobPath2 = GetJobFilePath(PV.Get.NowJobName2);
                    var newJobPath2 = GetJobFilePath(PV.Get.NewJobName2 = models[1]);

                    PV.Get.NowJob1 = JOB.LoadJob(nowJobPath1);
                    PV.Get.NowJob2 = JOB.LoadJob(nowJobPath2);

                    PV.Get.NewJob1 = JOB.LoadJob(newJobPath1);
                    PV.Get.NewJob2 = JOB.LoadJob(newJobPath2);

                    if(PV.Get.NewJob1 == null || PV.Get.NewJob2 == null)
                    {
                        SendNModel(lane, sp, "3");
                        return;
                    }
                    if (PV.Get.NowJob1 == null || PV.Get.NowJob2 == null)
                    {
                        SendNModel(lane, sp, "2");
                        return;
                    }

                    PV.Get.IsJob1Equal = CompareRecipe(PV.Get.NowJob1, PV.Get.NewJob1, true);
                    PV.Get.IsJob2Equal = CompareRecipe(PV.Get.NowJob2, PV.Get.NewJob2, false);

                    if (PV.Get.IsJob1Equal && PV.Get.IsJob2Equal)
                    {
                        // 동종
                        SendNModel(lane, sp, "1");
                    }
                    else
                    {
                        // 이종
                        SendNModel(lane, sp, "2");
                    }
                }
                else if (sp == "F")
                {
                    var nowJobName1 = GetJobFilePath(PV.Get.NowJobName1);
                    var nexJobName1 = GetJobFilePath(PV.Get.NewJobName1 = model);

                    PV.Get.NowJob1 = JOB.LoadJob(nowJobName1);
                    PV.Get.NewJob1 = JOB.LoadJob(nexJobName1);

                    if (PV.Get.NewJob1 == null)
                    {
                        SendNModel(lane, sp, "3");
                        return;
                    }
                    if (PV.Get.NowJob1 == null)
                    {
                        SendNModel(lane, sp, "2");
                        return;
                    }

                    PV.Get.IsJob1Equal = CompareRecipe(PV.Get.NowJob1, PV.Get.NewJob1, true);
                    if (PV.Get.IsJob1Equal)
                    {
                        // 동종
                        SendNModel(lane, sp, "1");
                    }
                    else
                    {
                        // 이종
                        SendNModel(lane, sp, "2");
                    }
                }
                else // "R"
                {
                    var nowJobPath2 = GetJobFilePath(PV.Get.NowJobName2);
                    var newJobPath2 = GetJobFilePath(PV.Get.NewJobName2 = model);

                    PV.Get.NowJob2 = JOB.LoadJob(nowJobPath2);
                    PV.Get.NewJob2 = JOB.LoadJob(newJobPath2);

                    if (PV.Get.NewJob2 == null)
                    {
                        SendNModel(lane, sp, "3");
                        return;
                    }
                    if (PV.Get.NowJob2 == null)
                    {
                        SendNModel(lane, sp, "2");
                        return;
                    }

                    PV.Get.IsJob2Equal = CompareRecipe(PV.Get.NowJob2, PV.Get.NewJob2, false);
                    if (PV.Get.IsJob2Equal)
                    {
                        // 동종
                        SendNModel(lane, sp, "1");
                    }
                    else
                    {
                        // 이종
                        SendNModel(lane, sp, "2");
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.SegClient.Error(ex);
                SendNModel(lane, sp, "4");
            }
        }

        /// <summary>
        /// 기종 변경 가능 상태 확인
        /// </summary>
        private void ReplyMWait(string[] splited)
        {
            PV.Get.MWaitParams[0] = splited[1]; // lane
            PV.Get.MWaitParams[1] = splited[2]; // sp
            PV.Get.MWaitTime_s[0] = 0;
            PV.Get.MWaitTime_s[1] = 0;

            OnBlockSmema(splited[2], true);

            OnRequestPcbOutTime(); // MMI에 남은 시간 요청 후 수신되면 응답한다.
        }

        /// <summary>
        /// 현재 모델 요청
        /// </summary>
        private void ReplyMModel(string[] splited)
        {
            var sp = splited[2];

            if (sp == "T")
            {
                SendMModel(splited[1], splited[2], $"{PV.Get.NowJobName1},{PV.Get.NowJobName2}");
            }
            else if (sp == "F")
            {
                SendMModel(splited[1], splited[2], PV.Get.NowJobName1);
            }
            else
            {
                SendMModel(splited[1], splited[2], PV.Get.NowJobName2);
            }
        }

        /// <summary>
        /// 기종 변경
        /// </summary>
        private void ReplyMChange(string[] splited)
        {
            var lane = splited[1];
            var sp = splited[2];
            var model = splited[3];

            if (sp == "T")
            {
                var models = model.Split(",");
                var isExist1 = System.IO.File.Exists(System.IO.Path.Combine(PV.Get.RecipeDir, $"{models[0]}.tsm"));
                var isExist2 = System.IO.File.Exists(System.IO.Path.Combine(PV.Get.RecipeDir, $"{models[1]}.tsm"));
                if (!isExist1 || !isExist2)
                {
                    SendMChange(lane, sp, "2");
                    return;
                }

                if (PV.Get.IsJob1Equal && PV.Get.IsJob2Equal)
                {
                    StartTimerChangeSmema(sp, SV.Get.SameJobDelayTime);
                }
                else
                {
                    ChangeRecipe?.Invoke(this, models[0], models[1]);
                    StartTimerChangeSmema(sp, 5);
                }
            }
            else if (sp == "F")
            {
                var isExist1 = System.IO.File.Exists(System.IO.Path.Combine(PV.Get.RecipeDir, $"{model}.tsm"));
                if (!isExist1)
                {
                    SendMChange(lane, sp, "2");
                    return;
                }
                
                if (PV.Get.IsJob1Equal)
                {
                    StartTimerChangeSmema(sp, SV.Get.SameJobDelayTime);
                }
                else
                {
                    ChangeRecipe?.Invoke(this, model, null);
                    StartTimerChangeSmema(sp, 5);
                }
            }
            else
            {
                var isExist1 = System.IO.File.Exists(System.IO.Path.Combine(PV.Get.RecipeDir, $"{model}.tsm"));
                if (!isExist1)
                {
                    SendMChange(lane, sp, "2");
                    return;
                }

                if (PV.Get.IsJob2Equal)
                {
                    StartTimerChangeSmema(sp, SV.Get.SameJobDelayTime);
                }
                else
                {
                    ChangeRecipe?.Invoke(this, null, model);
                    StartTimerChangeSmema(sp, 5);
                }
            }

            SendMChange(lane, sp, "1");
        }

        private void StartTimerChangeSmema(string sp, int seconds)
        {
            Debugs.Get.SegClient?.Info($"{sp}, {seconds}");

            var timer = new System.Timers.Timer();
            timer.AutoReset = false;
            timer.Interval = seconds * 1000;
            timer.Elapsed += (s, e) =>
            {
                OnNotice($"Block SMEMA = FASLE");
                OnBlockSmema(sp, false);
            };
            timer.Start();
        }

        private bool CompareRecipe(JOB job1, JOB job2, bool isFront)
        {
            var isTmpEqual = job1.Heaters.SequenceEqual(job2.Heaters);
            var isInvEqual = job1.Inverters.SequenceEqual(job2.Inverters);
            var isAirEqual = job1.AirType == job2.AirType;
            var isPpmEqual = job1.AirValue == job2.AirValue;
            var isCvsEqual = job1.CvSpeeds.SequenceEqual(job2.CvSpeeds);

            bool isCvwEqual;
            if (isFront)
            {
                isCvwEqual = job1.CvWidths[0] == job2.CvWidths[0];
            }
            else
            {
                isCvwEqual = job1.CvWidths[1] == job2.CvWidths[1];
            }

            return isTmpEqual && isInvEqual && isAirEqual && isPpmEqual && isCvsEqual && isCvwEqual;
        }

        private string GetJobFilePath(string jobName)
        {
            return System.IO.Path.Combine(PV.Get.RecipeDir, $"{jobName}.tsm");
        }
    }
}
