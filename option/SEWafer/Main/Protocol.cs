using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

using TsmTCP.Standard;

using System.Timers;
using System.Runtime.Remoting.Messaging;

namespace SEWafer
{
    /// <summary>
    /// 응답 메신지 미수신 시 3초 마다 총 3회 재전송.
    /// </summary>
    public class Protocol
    {
        public event TEvent<bool> Connected;
        public event TEvent<string> Received;
        public event TEvent<string> Sent;
        public event TEvent<string> ChangeRecipe;
        public event TEvent RequestRecipeList;
        public event TEvent RequestFdcData;

        private void OnConnected(bool connected)
        {
            if (this.connected != connected)
            {
                this.connected = connected;
                Connected?.BeginInvoke(this, connected, new AsyncCallback(ConnectedCallback), null);
            }
        }
        private void ConnectedCallback(IAsyncResult ar)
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

        private void OnReceived(string message)
        {
            Received?.BeginInvoke(this, message, new AsyncCallback(ReceivedCallback), null);
        }
        private void ReceivedCallback(IAsyncResult ar)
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

        private void OnSent(string message)
        {
            Sent?.BeginInvoke(this, message, new AsyncCallback(SentCallback), null);
        }
        private void SentCallback(IAsyncResult ar)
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

        protected virtual void OnChangeRecipe(string recipeName)
        {
            ChangeRecipe?.BeginInvoke(this, recipeName, new AsyncCallback(ChangeRecipeCallback), null);
        }
        private void ChangeRecipeCallback(IAsyncResult ar)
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

        protected virtual void OnRequestRecipeList()
        {
            RequestRecipeList?.BeginInvoke(this, null, new AsyncCallback(RequestRecipeListCallback), null);
        }
        private void RequestRecipeListCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnRequestFdcData(DateTime dateTime)
        {
            RequestFdcData?.BeginInvoke(this, new object[] { dateTime }, new AsyncCallback(RequestFdcDataCallback), null);
        }
        private void RequestFdcDataCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private PassiveSocket_1vs1 host;
        private bool connected;
        /// <summary>
        /// 3초 이내로 응답이 없을 시 추가로 2회 재전송. (총 3회)
        /// </summary>
        private Timer timeoutTimer;
        private int timeoutCount = 1;
        private string presentMessage;

        public Protocol()
        {
            if (host == null)
            {
                host = new PassiveSocket_1vs1(Encoding.ASCII, Settings.Get.HostPort);
                host.STX = ((char)0x02).ToString();
                host.ETX = ((char)0x03).ToString();

                host.Connected += Host_Connected;
                host.MessageReceived += Host_MessageReceived;
                host.MessageSent += Host_MessageSent;
            }

            timeoutTimer = new Timer(3000);
            timeoutTimer.AutoReset = false;
            timeoutTimer.Elapsed += TimeoutTimer_Elapsed;
        }

        private void TimeoutTimer_Elapsed(object s, ElapsedEventArgs e)
        {
            if (timeoutCount < 3)
            {
                // 1. 메시지를 재전송 한다.
                host?.Send(presentMessage);
                // 2. 3초 타이머를 재시작 한다.
                timeoutCount++;
                timeoutTimer?.Start();
            }
        }

        public void Dispose()
        {
            if (timeoutTimer != null)
            {
                timeoutTimer.Stop();
                timeoutTimer.Elapsed -= TimeoutTimer_Elapsed;
                timeoutTimer.Dispose();
                timeoutTimer = null;
            }

            if (host != null)
            {
                host.Dispose();
                host = null;
            }

            TEVENT.Unsubscribe(ref Connected);
            TEVENT.Unsubscribe(ref Received);
            TEVENT.Unsubscribe(ref Sent);
            TEVENT.Unsubscribe(ref ChangeRecipe);
            TEVENT.Unsubscribe(ref RequestRecipeList);
            TEVENT.Unsubscribe(ref RequestFdcData);
        }

        private void Host_Connected(object s, bool connected)
        {
            OnConnected(connected);
        }

        private void Host_MessageReceived(object s, string msg)
        {
            OnReceived(msg);

            var data = JSON.FrJson<MessageFormat>(msg);
            if (data == null)
                return;

            switch (data.MsgName)
            {
                case "Standby":
                    if (data.MsgData.StartsWith("OK"))
                    {
                        timeoutTimer?.Stop();
                        timeoutCount = 1;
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

                default:
                    throw new Exception($"MsgName is invalid. {data.MsgName}");
            }
        }

        private void Host_MessageSent(object s, string msg)
        {
            OnSent(msg);
        }

        public void Start()
        {
            host.PORT = Settings.Get.HostPort;
            host?.Begin();
        }

        public void SendStandby()
        {
            var data = new MessageFormat()
            {
                MsgName = "Standby",
                MsgData = "OK",
            };
            var json = JSON.ToJson(data);
            presentMessage = json;
            host?.Send(json);

            timeoutCount = 1;
            timeoutTimer?.Start();
        }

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
            host?.Send(json);
        }

        public void ReplyRecipe(bool ok)
        {
            var data = new MessageFormat()
            {
                MsgName = "Recipe",
                MsgData = ok ? "OK" : "NG",
            };
            var json = JSON.ToJson(data);
            host?.Send(json);
        }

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
            host?.Send(json);
        }
    }
}
