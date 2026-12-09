using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmTCP.Standard;
using System.Threading.Tasks;
using System.Runtime.Remoting.Messaging;

namespace TSMClientForSEG
{
    public class MMIEventReceiver
    {
        #region events
        public event TEvent<string> Notice;
        private void OnNotice(string data)
        {
            Notice?.BeginInvoke(this, data, new AsyncCallback(NoticeCallback), null);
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

        public event TEvent<bool> ConnectedChanged;
        private void OnConnectedChanged(bool data)
        {
            if (_connected != data)
            {
                _connected = data;
                ConnectedChanged?.BeginInvoke(this, data, new AsyncCallback(ConnectedChangedCallback), null);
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

        public event TEvent<Exception> ThrowException;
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

        //public event TEvent<object> ReplyPcbOutTime;


        //public event TEvent<string[]> RecipeListChanged;
        //public event TEvent<string> RecipeChanged;
        //public event TEvent<string> JobFileAutoChangingCompleted;
        //public event TEvent<bool> PcbExistsChanged;
        //public event TEvent<bool> StandbyChanged;
        //public event TEvent<int, bool> SmemaBlocked;
        //public event TEvent<int, bool, string> AlarmStateChanged;
        //public event TEvent<TOWER_LAMP> LampStateChanged;

        #endregion

        private bool _connected;
        private ActiveSocket_1vs1 _socket;

        public MMIEventReceiver()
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
                //TEVENT.Unsubscribe(ref ReplyPcbOutTime);
            }
        }

        public void Start()
        {
            if (_socket != null)
            {
                _socket.IP = "127.0.0.1";
                _socket.PORT = 20000;
                _socket.EncodingType = Encoding.Default;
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
            OnThrowException(ex);
        }

        private void Socket_Connected(object s, bool connected)
        {
            OnConnectedChanged(connected);
        }

        private void Socket_MessageReceived(object s, string message)
        {
            OnNotice($"[RECEIVE] {message}");
            ParseMessage(message);
        }

        private void Socket_MessageSent(object s, string message)
        {
            OnNotice($"[SEND] {message}");
        }

        private void ParseMessage(string message)
        {
            try
            {
                var data = LocalPacket.Parse(message);
                if (data == null)
                    return;

                switch (data.GetHeader())
                {
                    case LocalPacketType.JobListChanged:
                        PV.Get.RecipeList = data.Contents;
                        Debugs.Get.SegClient?.Info($"MMI.RecipeList = {PV.Get.RecipeList.Join(",")}");
                        break;

                    case LocalPacketType.JobFileSelected:
                        PV.Get.NowJobName1 = System.IO.Path.GetFileNameWithoutExtension(data.Contents[0]);
                        Debugs.Get.SegClient?.Info($"MMI.RecipeName = {PV.Get.NowJobName1}");
                        PV.Get.RecipeDir = System.IO.Path.GetDirectoryName(data.Contents[0]);
                        Debugs.Get.SegClient?.Info($"MMI.RecipeDir = {PV.Get.RecipeDir}");
                        break;

                    case LocalPacketType.JobFileAutoChangingCompleted:
                        PV.Get.NowJobName1 = System.IO.Path.GetFileNameWithoutExtension(data.Contents[0]);
                        PV.Get.RecipeChangeInProgress = false;
                        Debugs.Get.SegClient?.Info($"MMI.RecipeName = {PV.Get.NowJobName1}");
                        Debugs.Get.SegClient?.Info($"MMI.RecipeChangeInProgress = {PV.Get.RecipeChangeInProgress}");
                        break;

                    case LocalPacketType.StandbyChanged:
                        PV.Get.ReflowStandby = data.Contents[0].ToBool();
                        Debugs.Get.SegClient?.Info($"MMI.ReflowStandby = {PV.Get.ReflowStandby}");
                        break;

                    //case LocalPacketType.ReplyPcbOutTime:
                    //    var content = data.Contents[0];
                    //    var split = content?.Split(",");
                    //    for (int i = 0; i < split?.Length && i < PV.Get.MWaitTime_s?.Length; i++)
                    //    {
                    //        PV.Get.MWaitTime_s[i] = split[i].ToInt();
                    //    }
                    //    ReplyPcbOutTime?.Invoke(this, null);
                    //    break;

                    case LocalPacketType.PcbCntExistingInReflow:
                        var laneIdx = data.Contents[0].ToInt();
                        var count = data.Contents[1].ToInt();
                        PV.Get.PcbCntExistingInReflow[laneIdx] = count;
                        Debugs.Get.SegClient?.Info($"PV.Get.PcbCntExistingInReflow[{laneIdx}] = {count}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.SegClient.Error(ex);
            }
        }

        //public void SendStartRecipeChange(string recipeName)
        //{
        //    if (!_connected)
        //        return;

        //    var data = new LocalPacket(LocalPacketType.Command, LocalCmd.ChangeRecipe, recipeName);

        //    _socket?.Send(data.ToJson());
        //}

        //public bool SendChangeMode(REFLOW_MODE mode)
        //{
        //    if (!_connected)
        //        return false;

        //    var data = new LocalPacket(LocalPacketType.Command, LocalCmd.ChangeRunMode, mode);

        //    _socket?.Send(data.ToJson());

        //    return true;
        //}

        //public bool SendBlockSmema(int lane, bool block)
        //{
        //    if (!_connected)
        //        return false;

        //    var data = new LocalPacket(LocalPacketType.Command, LocalCmd.BlockSmema, lane, block);

        //    _socket?.Send(data.ToJson());

        //    return true;
        //}

        //public bool SendRequestPcbOutTime()
        //{
        //    if (!_connected)
        //        return false;

        //    var data = new LocalPacket(LocalPacketType.Command, LocalCmd.RequestPcbOutTime);

        //    _socket?.Send(data.ToJson());

        //    return true;
        //}

        //public bool SendTurnOnTowerLamp(bool on)
        //{
        //    if (!_connected)
        //        return false;

        //    var data = new LocalPacket(LocalPacketType.Command, LocalCmd.TurnOnTowerLamp, on);

        //    _socket?.Send(data.ToJson());

        //    return true;
        //}
    }
}
