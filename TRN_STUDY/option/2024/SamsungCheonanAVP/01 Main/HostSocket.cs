using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

using TsmReference;

using TsmTCP.Standard;

namespace SamsungCheonanAVP
{
    /// <summary>
    /// 응답 메신지 미수신 시 3초 마다 총 3회 재전송.
    /// </summary>
    public class HostSocket
    {
        #region Event


        public event TEvent<bool> Connected;
        protected virtual void OnConnected(bool connected)
        {
            if (this.connected != connected)
            {
                this.connected = connected;
                Connected?.Invoke(this, connected);
            }
        }

        public event TEvent<string> Received;
        protected virtual void OnReceived(string message)
        {
            Received?.Invoke(this, message);
        }

        public event TEvent<string> Sent;
        protected virtual void OnSent(string message)
        {
            Sent?.Invoke(this, message);
        }

        public event TEvent<string> ChangeRecipe;
        protected virtual void OnChangeRecipe(string recipeName)
        {
            ChangeRecipe?.Invoke(this, recipeName);
        }

        public event TEvent RequestRecipeList;
        protected virtual void OnRequestRecipeList()
        {
            RequestRecipeList?.Invoke(this);
        }

        public event TEvent RequestFdcData;
        protected virtual void OnRequestFdcData(DateTime dateTime)
        {
            RequestFdcData?.Invoke(this, new object[] { dateTime });
        }

        public event TEvent CurRecipeNameReceived;
        protected virtual void OnCurRecipeNameReceived()
        {
            CurRecipeNameReceived?.Invoke(this, null);
        }

        public event TEvent<string> RecipeParaValueListReceived;
        protected virtual void OnRecipeParaValueListReceived(string recipeNameNoExt)
        {
            RecipeParaValueListReceived?.Invoke(this, recipeNameNoExt);
        }

        public event TEvent<bool> RecipeCreateAckReceived;
        protected virtual void OnRecipeCreateAckReceived(bool isAck)
        {
            RecipeCreateAckReceived?.Invoke(this, isAck);
        }

        public event TEvent<bool> RecipeModifyAckReceived;
        protected virtual void OnRecipeModifyAckReceived(bool isAck)
        {
            RecipeModifyAckReceived?.Invoke(this, isAck);
        }

        public event TEvent<bool> RecipeDeleteAckReceived;
        protected virtual void OnRecipeDeleteAckReceived(bool isAck)
        {
            RecipeDeleteAckReceived?.Invoke(this, isAck);
        }

        public event TEvent EcParaValueListReceived;
        protected virtual void OnEcParaValueListReceived()
        {
            EcParaValueListReceived?.Invoke(this);
        }

        public event TEvent<string> RetryMessageFailed;
        protected virtual void OnRetryMessageFailed(string msgName)
        {
            RetryMessageFailed?.Invoke(this, msgName);
        }

        #endregion

        private Form MainForm;

        public HostSocket(Form mainForm)
        {
            Debugs.Get.SeAvpCom.Info();

            MainForm = mainForm;

            InitializeHostSocket();

            InitializeTimerRetryMessage();
        }

        public void Dispose()
        {
            Debugs.Get.SeAvpCom.Info();

            DisposeTimerRetryMessage();

            DisposeHostSocket();

            TEVENT.Unsubscribe(ref Connected);
            TEVENT.Unsubscribe(ref Received);
            TEVENT.Unsubscribe(ref Sent);
            TEVENT.Unsubscribe(ref ChangeRecipe);
            TEVENT.Unsubscribe(ref RequestRecipeList);
            TEVENT.Unsubscribe(ref RequestFdcData);
            TEVENT.Unsubscribe(ref CurRecipeNameReceived);
            TEVENT.Unsubscribe(ref RecipeParaValueListReceived);
            TEVENT.Unsubscribe(ref RecipeCreateAckReceived);
            TEVENT.Unsubscribe(ref RecipeModifyAckReceived);
            TEVENT.Unsubscribe(ref RecipeDeleteAckReceived);
            TEVENT.Unsubscribe(ref EcParaValueListReceived);
            TEVENT.Unsubscribe(ref RetryMessageFailed);
        }

        #region 송신 후 3초 이내로 응답이 없을 경우 총 3회까지 재시도한다.

        /// <summary>
        /// 3초 이내로 응답이 없을 시 추가로 2회 재전송. (총 3회)
        /// </summary>
        private System.Timers.Timer TimerRetryMessage;
        private int CountRetryMessage = 1;

        private void InitializeTimerRetryMessage()
        {
            if (TimerRetryMessage == null)
            {
                Debugs.Get.SeAvpCom.Info();

                TimerRetryMessage = new System.Timers.Timer(3000);
                TimerRetryMessage.AutoReset = false;
                TimerRetryMessage.Elapsed += TimerRetryMessage_Elapsed;
            }
        }

        private void DisposeTimerRetryMessage()
        {
            if (TimerRetryMessage != null)
            {
                Debugs.Get.SeAvpCom.Info();

                TimerRetryMessage.Stop();
                TimerRetryMessage.Elapsed -= TimerRetryMessage_Elapsed;
                TimerRetryMessage.Dispose();
                TimerRetryMessage = null;
            }
        }

        private void TimerRetryMessage_Elapsed(object s, ElapsedEventArgs e)
        {
            if (CountRetryMessage < 2)
            {
                Debugs.Get.SeAvpCom.Info(PresentMessage.Replace("\\r\\n", "\r\n"));

                // 메시지를 재전송 한다.
                PassiveSocket?.Send(PresentMessage);
                // 3초 타이머를 재시작 한다. 3회까지만 전송.
                CountRetryMessage++;
                TimerRetryMessage?.Start();
            }
            else
            {
                Debugs.Get.SeAvpCom.Info("The retry message was failed.");
                //CountRetryMessage = 1;
                var msg = JSON.FrJson<MessageFormat>(PresentMessage);
                OnRetryMessageFailed(msg.MsgName);
            }
        }

        private void StartTimerRetryMessage(string json)
        {
            Debugs.Get.SeAvpCom.Info();

            PresentMessage = json;
            CountRetryMessage = 0;
            TimerRetryMessage?.Start();
        }

        private void StopTimerRetryMessage()
        {
            Debugs.Get.SeAvpCom.Info();

            TimerRetryMessage?.Stop();
            //CountRetryMessage = 1;
        }


        #endregion

        #region 코리아테크노 로더와의 통신.

        private PassiveSocket_1vs1 PassiveSocket;
        private bool connected;
        private string PresentMessage;

        private void InitializeHostSocket()
        {
            if (PassiveSocket == null)
            {
                Debugs.Get.SeAvpCom.Info();

                PassiveSocket = new PassiveSocket_1vs1(Encoding.ASCII, Settings.Get.HostPort);
                PassiveSocket.STX = ((char)0x02).ToString();
                PassiveSocket.ETX = ((char)0x03).ToString();

                PassiveSocket.Connected += HostSocket_Connected;
                PassiveSocket.MessageReceived += HostSocket_MessageReceived;
                PassiveSocket.MessageSent += HostSocket_MessageSent;
                PassiveSocket.ThrowException += PassiveSocket_ThrowException;
            }
        }

        private void PassiveSocket_ThrowException(object s, Exception ex)
        {
            //MsgBox2.Show(MainForm, "통신 소켓", ex.Message + ex.StackTrace, TsmLangs.OK);
            Debugs.Get.SeAvpCom.Error(ex);
        }

        private void DisposeHostSocket()
        {
            if (PassiveSocket != null)
            {
                Debugs.Get.SeAvpCom.Info();

                PassiveSocket.Dispose();
                PassiveSocket = null;
            }
        }

        private void HostSocket_Connected(object s, bool connected)
        {
            Debugs.Get.SeAvpCom.Info($"{connected}");

            OnConnected(connected);
        }

        private void HostSocket_MessageReceived(object s, string msg)
        {
            Debugs.Get.SeAvpCom.Info(msg.Replace("\\r\\n", "\r\n"));
            OnReceived(msg);

            var data = JSON.FrJson<MessageFormat>(msg);
            if (data == null)
                return;

            switch (data.MsgName)
            {
                case "Standby":
                    if (data.MsgData.StartsWith("OK"))
                    {
                        StopTimerRetryMessage();
                    }
                    break;

                case "FdcReq":
                    OnRequestFdcData(DateTime.Now);
                    break;

                case "Recipe":
                    OnChangeRecipe(data.MsgData);
                    break;

                case "RecipeList":
                    OnRequestRecipeList();
                    break;

                case "CurRecipeName":
                    OnCurRecipeNameReceived();
                    break;

                case "RecipeParaValueList":
                    OnRecipeParaValueListReceived(data.MsgData);
                    break;

                case "RecipeCreateReq":
                    if (data.MsgData.StartsWith("OK"))
                    {
                        StopTimerRetryMessage();
                    }
                    break;

                case "RecipeCreateAck":
                    OnRecipeCreateAckReceived(data.MsgData.Trim().ToUpper().StartsWith("ACK"));
                    break;

                case "RecipeModifyReq":
                    if (data.MsgData.StartsWith("OK"))
                    {
                        StopTimerRetryMessage();
                    }
                    break;

                case "RecipeModifyAck":
                    OnRecipeModifyAckReceived(data.MsgData.Trim().ToUpper().StartsWith("ACK"));
                    break;

                case "RecipeDeleteReq":
                    if (data.MsgData.StartsWith("OK"))
                    {
                        StopTimerRetryMessage();
                    }
                    break;

                case "RecipeDeleteAck":
                    OnRecipeDeleteAckReceived(data.MsgData.Trim().ToUpper().StartsWith("ACK"));
                    break;

                case "EcParaValueList":
                    OnEcParaValueListReceived();
                    break;

                case "EcModifyRequest":
                    if (data.MsgData.StartsWith("OK"))
                    {
                        StopTimerRetryMessage();
                    }
                    break;

                default:
                    throw new Exception($"MsgName is invalid. {data.MsgName}");
            }
        }

        private void HostSocket_MessageSent(object s, string msg)
        {
            Debugs.Get.SeAvpCom.Info(msg.Replace("\\r\\n", "\r\n"));
            OnSent(msg);
        }

        // 코리아테크노 로더와 통신을 시작한다.
        public void Start()
        {
            Debugs.Get.SeAvpCom.Info();

            PassiveSocket.PORT = Settings.Get.HostPort;
            PassiveSocket?.Begin();
        }

        // 리플로우가 장비 안정화가 되면 보낸다.
        public void SendStandby()
        {
            var data = new MessageFormat()
            {
                MsgName = "Standby",
                MsgData = "OK",
            };
            var json = JSON.ToJson(data);
            PassiveSocket?.Send(json);

            StartTimerRetryMessage(json);
        }

        // FDC 요청에 대해 응답한다.
        public void ReplyFdcReq(FdcData fdcData)
        {
            var fdcJsonData = JSON.ToJson(fdcData);
            if (fdcJsonData == null)
                throw new Exception("fdcJsonData == null");

            var data = new MessageFormat()
            {
                MsgName = "FdcReq",
                MsgData = fdcJsonData,
            };
            var json = JSON.ToJson(data);
            PassiveSocket?.Send(json);
        }

        // 레시피 변경 요청에 대해 응답한다.
        public void ReplyRecipe(bool ok)
        {
            var data = new MessageFormat()
            {
                MsgName = "Recipe",
                MsgData = ok ? "OK" : "NG",
            };
            var json = JSON.ToJson(data);
            PassiveSocket?.Send(json);
        }

        // 레시피 리스트 요청에 대해 응답한다.
        public void ReplyRecipeList(string[] recipeList)
        {
            if (recipeList == null)
                throw new Exception("recipeList == null");
            if (recipeList.Length < 1)
                throw new Exception("recipeList.Count < 1");

            var aggregated = recipeList?.Aggregate((x1, x2) => $"{x1},{x2}");
            if (aggregated == null)
                throw new Exception("aggregated == null");

            var data = new MessageFormat()
            {
                MsgName = "RecipeList",
                MsgData = aggregated,
            };
            var json = JSON.ToJson(data);
            PassiveSocket?.Send(json);
        }

        // 현재 리플로우 레시피 요청.
        public void ReplyCurRecipeName(string recipeNameNoExt)
        {
            if (recipeNameNoExt.IsNullOrEmpty())
            {
                throw new Exception("Recipe Name is null or empty.");
            }

            var data = new MessageFormat()
            {
                MsgName = "CurRecipeName",
                MsgData = recipeNameNoExt,
            };
            var json = JSON.ToJson(data);
            PassiveSocket?.Send(json);
        }

        // 리플로우 레시피 파라미터 요청.
        public void ReplyRecipeParaValueList(RecipeData recipeData)
        {
            var recipeDataJson = JSON.ToJson(recipeData);
            if (recipeDataJson == null)
            {
                throw new Exception("Recipe data is null.");
            }

            var data = new MessageFormat()
            {
                MsgName = "RecipeParaValueList",
                MsgData = recipeDataJson,
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);
        }

        // 리플로우 레시피 생성 요청.
        public void SendRecipeCreateReq(RecipeData recipeData)
        {
            var recipeDataJson = JSON.ToJson(recipeData);
            if (recipeDataJson == null)
            {
                throw new Exception("Recipe data is null.");
            }

            var data = new MessageFormat()
            {
                MsgName = "RecipeCreateReq",
                MsgData = recipeDataJson,
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);

            StartTimerRetryMessage(jsonMsg);
        }

        // 레시피 생성 요청 확인.
        public void ReplyRecipeCreateAck()
        {
            var data = new MessageFormat()
            {
                MsgName = "RecipeCreateAck",
                MsgData = "OK",
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);
        }

        // 레시피 수정 요청.
        public void SendRecipeModifyReq(RecipeData recipeData)
        {
            var recipeDataJson = JSON.ToJson(recipeData);
            if (recipeDataJson == null)
            {
                throw new Exception("Recipe data is null.");
            }

            var data = new MessageFormat()
            {
                MsgName = "RecipeModifyReq",
                MsgData = recipeDataJson,
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);

            StartTimerRetryMessage(jsonMsg);
        }

        // 레시피 수정 확인.
        public void ReplyRecipeModifyAck()
        {
            var data = new MessageFormat()
            {
                MsgName = "RecipeModifyAck",
                MsgData = "OK",
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);
        }

        // 레시피 삭제 요청.
        public void SendRecipeDeleteReq(RecipeData recipeData)
        {
            var recipeDataJson = JSON.ToJson(recipeData);
            if (recipeDataJson == null)
            {
                throw new Exception("Recipe data is null.");
            }

            var data = new MessageFormat()
            {
                MsgName = "RecipeDeleteReq",
                MsgData = recipeDataJson,
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);

            StartTimerRetryMessage(jsonMsg);
        }

        // 레시피 삭제 요청 확인.
        public void ReplyRecipeDeleteAck()
        {
            var data = new MessageFormat()
            {
                MsgName = "RecipeDeleteAck",
                MsgData = "OK",
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);
        }

        // EC 파라미터 요청.
        public void ReplyEcParaValueList(EcData ecData)
        {
            var ecDataJson = JSON.ToJson(ecData);
            if (ecDataJson == null)
            {
                throw new Exception("EC data is null.");
            }

            var data = new MessageFormat()
            {
                MsgName = "EcParaValueList",
                MsgData = ecDataJson,
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);
        }

        // EC 수정 요청.
        public void SendEcModifyRequest(EcData ecData)
        {
            var ecDataJson = JSON.ToJson(ecData);
            if (ecDataJson == null)
            {
                throw new Exception("EC data is null.");
            }

            var data = new MessageFormat()
            {
                MsgName = "EcModifyRequest",
                MsgData = ecDataJson,
            };

            var jsonMsg = JSON.ToJson(data);
            PassiveSocket?.Send(jsonMsg);

            StartTimerRetryMessage(jsonMsg);
        }

        #endregion
    }
}
