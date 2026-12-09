using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;

using TsmReference;

using TsmTCP.Standard;

namespace TSMClientForSEG
{
    public class MMIProtocol2
    {
        public event TEvent<string> Notice;
        public event TEvent<bool> ConnectedChanged;
        public event TEvent<Exception> ThrowException;
        public event TEvent<object> ReplyPcbOutTime;

        private ActiveSocket_1vs1 _socket;

        public MMIProtocol2()
        {
            _socket = new ActiveSocket_1vs1();

            _socket.Connected += Socket_Connected;
            _socket.MessageReceived += Socket_MessageReceived;
            _socket.MessageSent += Socket_MessageSent;
            _socket.ThrowException += Socket_ThrowException;
        }

        public void Dispose()
        {
            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;

                TEVENT.Unsubscribe(ref Notice);
                TEVENT.Unsubscribe(ref ConnectedChanged);
                TEVENT.Unsubscribe(ref ThrowException);
                TEVENT.Unsubscribe(ref ReplyPcbOutTime);
            }
        }

        public void Start()
        {
            if (_socket != null)
            {
                _socket.IP = "127.0.0.1";
                _socket.PORT = 20001;
                _socket.EncodingType = Encoding.UTF8;
                _socket.STX = ((char)0x02).ToString();
                _socket.ETX = ((char)0x03).ToString();
                _socket.Begin();
            }
        }

        public void Stop()
        {
            if (_socket == null)
                return;

            _socket.Dispose();
            _socket = null;
        }

        private void Socket_ThrowException(object s, Exception ex)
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

        private void Socket_Connected(object s, bool connected)
        {
            ConnectedChanged?.BeginInvoke(this, connected, new AsyncCallback(ConnectedChangedCallback), null);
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

        private void Socket_MessageReceived(object s, string message)
        {
            Notice?.BeginInvoke(this, $"[R] {message}", new AsyncCallback(NoticeCallback), null);
            try
            {
                var data = LocalPacket.Parse(message);
                if (data == null)
                    return;

                if (data.Header.ToEnum<SEGHeader>() == SEGHeader.AckPcbOutTime)
                {
                    PV.Get.MWaitTime_s[0] = data.Contents[0].ToInt();
                    PV.Get.MWaitTime_s[1] = data.Contents[1].ToInt();

                    ReplyPcbOutTime?.Invoke(this, null);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.SegClient.Error(ex);
            }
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

        private void Socket_MessageSent(object s, string message)
        {
            Notice?.BeginInvoke(this, $"[S] {message}", new AsyncCallback(NoticeCallback), null);
        }

        public void SendStartRecipeChange(string jobName1, string jobName2)
        {
            var data = new LocalPacket(SEGHeader.ChangeJob, jobName1, jobName2);

            _socket?.Send(data.ToJson());
        }

        public bool SendChangeMode(REFLOW_MODE mode)
        {
            var data = new LocalPacket(SEGHeader.ChangeRunMode, mode);

            _socket?.Send(data.ToJson());

            return true;
        }

        public bool SendBlockSmema(int lane, bool block)
        {
            var data = new LocalPacket(SEGHeader.ChangeSmema, lane, block);

            _socket?.Send(data.ToJson());

            return true;
        }

        public bool SendRequestPcbOutTime()
        {
            var data = new LocalPacket(SEGHeader.ReqPcbOutTime);

            _socket?.Send(data.ToJson());

            return true;
        }

        public bool SendTurnOnTowerLamp(bool on)
        {
            var data = new LocalPacket(SEGHeader.ChangeTowerLamp, on);

            _socket?.Send(data.ToJson());

            return true;
        }
    }
}
