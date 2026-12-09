using Microsoft.VisualBasic.Logging;

using RTSMProtocol;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;

using TsmReference;

using TsmTCP.Standard;

namespace TSM_Reflow
{

    public class SEGClientSocket
    {
        //private readonly NLogger5 _logger = new NLogger5(@"SEGClientSocket");

        public event TEvent<bool> Connected;
        public event TEvent<string> Sent;
        public event TEvent<Exception> Excepted;

        public event TEvent<REFLOW_MODE> ChangeReflowMode;
        public event TEvent<string, string> ChangeRecipe;
        public event TEvent<bool> TurnOnBuzzer;
        public event TEvent<bool> TurnOnTowerLamp;
        public event TEvent<int, bool> BlockSmema;
        public event TEvent<object> RequestPcbOutTime;


        private PassiveSocket_1vs1 _socket;

        public SEGClientSocket()
        {
            if (_socket == null)
            {
                _socket = new PassiveSocket_1vs1()
                {
                    EncodingType = Encoding.UTF8,
                    PORT = 20001,
                    STX = ((char)0x02).ToString(),
                    ETX = ((char)0x03).ToString(),
                };

                _socket.Connected += Socket_Connected;
                _socket.MessageReceived += Socket_MessageReceived;
                _socket.MessageSent += Socket_MessageSent;
                _socket.ThrowException += Socket_ThrowException;

                _socket.Begin();
            }
            Debugs.Get.SegClientSocket.Info("[start]");
        }

        public void Dispose()
        {
            if (_socket != null)
            {
                _socket.Dispose();
                _socket = null;
            }
            Debugs.Get.SegClientSocket.Info("[end]");
        }

        public void SendLocalPacket(LocalPacket packet)
        {
            var msg = packet.ToString();
            _socket?.Send(msg);
            Debugs.Get.SegClientSocket?.Info($"[s1] {msg}");
        }

        private void Socket_Connected(object s, bool e1)
        {
            Connected?.BeginInvoke(this, e1, new AsyncCallback((ar) =>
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
            }), null);
            Debugs.Get.SegClientSocket.Info(e1 ? "[connected]" : "[disconnected]");
        }

        private void Socket_ThrowException(object s, Exception e1)
        {
            Excepted?.BeginInvoke(this, e1, new AsyncCallback((ar) =>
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
            }), null);
            Debugs.Get.SegClientSocket.Error(e1);
        }

        private void Socket_MessageSent(object s, string e1)
        {
            Sent?.BeginInvoke(this, e1, new AsyncCallback((ar) =>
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
            }), null);
            Debugs.Get.SegClientSocket.Info($"[s2] {e1}");
        }

        private void Socket_MessageReceived(object s, string e1)
        {
            var parsed = LocalPacket.Parse(e1);
            var e = parsed.Contents;
            switch (parsed.Header.ToEnum<SEGHeader>())
            {
                case SEGHeader.ChangeRunMode:
                    {
                        var mode = e[0].ToEnum<REFLOW_MODE>();
                        ChangeReflowMode?.BeginInvoke(this, mode, new AsyncCallback((ar) =>
                        {
                            try
                            {
                                var result = ar as AsyncResult;
                                var caller = result.AsyncDelegate as TEvent<REFLOW_MODE>;
                                caller.EndInvoke(ar);
                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                        }), null);
                    }
                    break;

                case SEGHeader.ChangeJob:
                    {
                        var job1 = e[0];
                        var job2 = e[1];
                        ChangeRecipe?.BeginInvoke(this, job1, job2, new AsyncCallback((ar) =>
                        {
                            try
                            {
                                var result = ar as AsyncResult;
                                var caller = result.AsyncDelegate as TEvent<string, string>;
                                caller.EndInvoke(ar);
                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                        }), null);
                    }
                    break;

                case SEGHeader.ChangeBuzzer:
                    {
                        var on = e[0].ToBool();
                        TurnOnBuzzer?.BeginInvoke(this, on, new AsyncCallback((ar) =>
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
                        }), null);
                    }
                    break;

                case SEGHeader.ChangeTowerLamp:
                    {
                        var on = e[0].ToBool();
                        TurnOnTowerLamp?.BeginInvoke(this, on, new AsyncCallback((ar) =>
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
                        }), null);
                    }
                    break;

                case SEGHeader.ChangeSmema:
                    {
                        var lane = e[0].ToInt();
                        var block = e[1].ToBool();
                        BlockSmema?.BeginInvoke(this, lane, block, new AsyncCallback((ar) =>
                        {
                            try
                            {
                                var result = ar as AsyncResult;
                                var caller = result.AsyncDelegate as TEvent<int, bool>;
                                caller.EndInvoke(ar);
                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                        }), null);
                    }
                    break;

                case SEGHeader.ReqPcbOutTime:
                    {
                        RequestPcbOutTime?.BeginInvoke(this, null, new AsyncCallback((ar) =>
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
                        }), null);
                    }
                    break;
            }
            Debugs.Get.SegClientSocket.Info($"[r] {e1}");
        }

    }
}
