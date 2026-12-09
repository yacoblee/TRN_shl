using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using TsmTCP;
using TsmReference;
using TsmReference.Interfaces;

namespace TSM_Reflow.opt.TMS
{
    public partial class MobileLinker : IDisposable
    {
        //private NLogger<MobileLinker> MobileLinkerLogger = NLogger<MobileLinker>.GetLogger("Mobile");

        public event TEvent Sent;
        public event TEvent<TCommand.CmdMode, string> Received;
        public event TEvent<bool> Linked;
        public event TEvent<bool> ModeChanged;

        private TmsPreference _pref;
        //private TServerSocket host;
        private TcpListener _listener;
        private TcpClient _client;
        private NetworkStream _stream;
        private CancellationTokenSource _listenCancelTokenSource;
        private CancellationTokenSource _receiveCancelTokenSource;
        //private List<TcpLinkerContainer> linkers = new List<TcpLinkerContainer>();

        private bool _started;
        private bool _connected;
        private bool _isForeMode;
        private int _port = 9999;
        private string _remoteIp;
        private int _remotePort;

        private Main _Main;

        public int Port
        {
            get { return _port; }
            set
            {
                _pref.Port = _port = value;
                XmlManager2.ToFile<TmsPreference>(@"tmsPref.xml", _pref);
            }
        }
        public bool Connected
        {
            get { return _connected; }
            set { _connected = value; }
        }

        public MobileLinker(Main main)
        {
            _Main = main;

            _pref = XML.FromFile<TmsPreference>(@"tmsPref.xml");
            if(_pref == null)
                _pref = new TmsPreference();

            _port = _pref.Port;
        }
        public void Close()
        {
            if(!_started)
                return;
            _started = false;

            Send("{Close}");
            DisposeComponents();
        }
        public void Send(string data)
        {
            if(data == null)
                return;

            Task.Factory.StartNew(StartAsyncSendProcess, data);
        }
        public void Send<T>(T data) where T : class
        {
            if(data == null)
                return;

            var packet = TPacket<T>.GetPacket( data );
            Task.Factory.StartNew(StartAsyncSendProcess, packet);
        }
        public async void Listen()
        {
            if(_started)
                return;
            _started = true;

            //MobileLinkerLogger.Info("Protocol Started.");

            _listenCancelTokenSource?.Cancel();
            _listenCancelTokenSource = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, _port);

            await Task.Factory.StartNew(StartAsyncListenProcess, _listenCancelTokenSource.Token);
        }

        async void StartAsyncListenProcess()
        {
            try
            {
                _listener.Start();

                while(!_listenCancelTokenSource.Token.IsCancellationRequested)
                {
                    _client = await _listener.AcceptTcpClientAsync().ConfigureAwait(false);
                    _stream = _client.GetStream();
                    _remoteIp = _client.Client.GetRemoteIP();
                    _remotePort = _client.Client.GetRemotePort();

                    OnLinked(true);

                    _receiveCancelTokenSource?.Cancel();
                    _receiveCancelTokenSource = new CancellationTokenSource();

                    await Task.Factory.StartNew(StartAsyncReceiveProcess, _receiveCancelTokenSource.Token);
                }
            }
            catch(Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
            finally
            {
                _listenCancelTokenSource?.Cancel();
                _listenCancelTokenSource = null;

                _listener?.Stop();
                _listener = null;
            }
        }
        async void StartAsyncReceiveProcess()
        {
            try
            {
                if(_stream == null)
                    return;

                var receiver = new StringBuilder();

                while(!_receiveCancelTokenSource.Token.IsCancellationRequested)
                {
                    var buffer = new byte[1024];
                    var length = await _stream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
                    if(length > 0)
                    {
                        receiver.Append(Encoding.UTF8.GetString(buffer, 0, length));
                        var message = receiver.ToString();
                        if(message.StartsWith("{") && message.EndsWith("}"))
                        {
                            switch(message)
                            {
                                case "{Fore}":
                                    {
                                        _isForeMode = true;
                                        ModeChanged?.Invoke(this, true);
                                    }
                                    break;

                                case "{Back}":
                                    {
                                        _isForeMode = false;
                                        ModeChanged?.Invoke(this, false);
                                    }
                                    break;

                                default:
                                    {
                                        var cmd = TPacket<TCommand>.Parse( message );
                                        Received?.Invoke(this, cmd.Command, cmd.ModelName);
                                    }
                                    break;
                            }
                            receiver?.Clear();
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
            finally
            {
                _receiveCancelTokenSource?.Cancel();
                _stream?.Close();
                _client?.Close();

                _receiveCancelTokenSource = null;
                _stream = null;
                _client = null;

                OnLinked(false);
            }
        }
        async void StartAsyncSendProcess(object o)
        {
            try
            {
                var packet = o as string;
                if(string.IsNullOrEmpty(packet))
                    return;

                var buffer = Encoding.UTF8.GetBytes(packet);

                await _stream.WriteAsync(buffer, 0, buffer.Length).ConfigureAwait(false);

                Sent?.Invoke(this, _remoteIp, packet);

                //MobileLinkerLogger.Info($"[SND] {(_isForeMode ? "FORE" : "BACK")} | {_remoteIp} | {packet}");
            }
            catch(InvalidOperationException ex1)
            {
                _receiveCancelTokenSource?.Cancel();
                _receiveCancelTokenSource = null;

                Debugs.Get.MMI.Error(ex1);
            }
            catch(NullReferenceException ex2)
            {
                _receiveCancelTokenSource?.Cancel();
                _receiveCancelTokenSource = null;

                Debugs.Get.MMI.Error(ex2);
            }
            catch(Exception ex)
            {
                _receiveCancelTokenSource?.Cancel();
                _receiveCancelTokenSource = null;

                Debugs.Get.MMI.Error(ex);
            }
        }

        void OnLinked(bool linked)
        {
            if(linked)
            {
                _connected = true;
                Linked?.Invoke(this, true);
                //MobileLinkerLogger.Info($"Linked. {(_isForeMode ? "[FORE]" : "[BACK]")}{_remoteIp}:{_remotePort}");
            }
            else
            {
                _connected = false;
                Linked?.Invoke(this, false);
                //MobileLinkerLogger.Info($"Unlinked. {(_isForeMode ? "[FORE]" : "[BACK]")}{_remoteIp}:{_remotePort}");
            }
        }

        //private async void StartAsyncListenProcess(object o)
        //{
        //    try
        //    {
        //        listener = o as TcpListener;
        //        listener.Start();

        //        while(!listenCancelToken.IsCancellationRequested)
        //        {
        //            client = await listener.AcceptTcpClientAsync().ConfigureAwait(false);
        //            remoteIp = client.Client.GetRemoteIP();
        //            remotePort = client.Client.GetRemotePort();
        //            var linker = new TcpLinkerContainer(client, remoteIp, remotePort);

        //            linkers.Add(linker);

        //            OnLinked(linker, true);

        //            //receiveCancelToken?.Cancel();
        //            //receiveCancelToken = new CancellationTokenSource();
        //            linker.CancelToken = new CancellationTokenSource();

        //            Task.Factory.StartNew(StartAsyncReceiveProcess, linker, linker.CancelToken.Token);
        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        _Logger.Error(ex);
        //    }
        //    finally
        //    {
        //        listenCancelToken?.Cancel();
        //        listenCancelToken = null;

        //        listener?.Stop();
        //        listener = null;
        //    }
        //}
        //private async void StartAsyncReceiveProcess(object o)
        //{
        //    var linker = o as TcpLinkerContainer;
        //    var stream = linker?.Client?.GetStream();
        //    if(stream == null)
        //        return;
        //    try
        //    {
        //        var ipAddress = linker.IpAddress;
        //        var receiver = new StringBuilder();

        //        while(!linker.CancelToken.IsCancellationRequested)
        //        {
        //            var buffer = new byte[1024];
        //            var length = await stream.ReadAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
        //            if(length > 0)
        //            {
        //                receiver.Append(Encoding.UTF8.GetString(buffer, 0, length));
        //                var message = receiver.ToString();
        //                if(message.StartsWith("{") && message.EndsWith("}"))
        //                {
        //                    switch(message)
        //                    {
        //                        case "{Fore}":
        //                            {
        //                                linker.IsFore = true;
        //                                ModeChanged?.Invoke(this, true);
        //                            }
        //                            break;

        //                        case "{Back}":
        //                            {
        //                                linker.IsFore = false;
        //                                ModeChanged?.Invoke(this, false);
        //                            }
        //                            break;

        //                        default:
        //                            {
        //                                var cmd = TPacket<TCommand>.Parse( message );
        //                                Received?.Invoke(this, cmd.Command, cmd.ModelName);
        //                            }
        //                            break;
        //                    }
        //                    receiver?.Clear();
        //                }
        //            }
        //        }
        //    }
        //    catch(Exception ex)
        //    {
        //        _Logger.Error(ex);
        //    }
        //    finally
        //    {
        //        //receiveCancelToken?.Cancel();
        //        //receiveCancelToken = null;
        //        linker.CancelToken?.Cancel();
        //        linker.CancelToken = null;

        //        stream?.Close();
        //        stream = null;

        //        linker?.Client?.Close();
        //        linker = null;

        //        OnLinked(linker, false);
        //    }
        //}
        //private async void StartAsyncSendProcess(object o)
        //{
        //    var packet = o as string;
        //    for(int i = 0; i < linkers.Count; i++)
        //    {
        //        var linker = linkers[i];
        //        try
        //        {
        //            var stream = linker?.Client?.GetStream();
        //            if(stream == null)
        //                return;

        //            var buffer = Encoding.UTF8.GetBytes(packet);

        //            await stream.WriteAsync(buffer, 0, buffer.Length).ConfigureAwait(false);
        //            Sent?.Invoke(this, linker.IpAddress, packet);
        //            _Logger.Info($"[SND] {(linker.IsFore ? "FORE" : "BACK")} | {linker.IpAddress} | {packet}");
        //        }
        //        catch(InvalidOperationException ex1)
        //        {
        //            //receiveCancelToken?.Cancel();
        //            //receiveCancelToken = null;
        //            linker.CancelToken.Cancel();
        //            linker.CancelToken = null;
        //        }
        //        catch(NullReferenceException ex2)
        //        {
        //            //receiveCancelToken?.Cancel();
        //            //receiveCancelToken = null;
        //            linker.CancelToken.Cancel();
        //            linker.CancelToken = null;
        //        }
        //        catch(Exception ex3)
        //        {
        //            //receiveCancelToken?.Cancel();
        //            //receiveCancelToken = null;
        //            linker.CancelToken.Cancel();
        //            linker.CancelToken = null;
        //        }
        //    }
        //}
        //private void OnLinked(TcpLinkerContainer linker, bool linked)
        //{
        //    connected = linked;
        //    Linked?.Invoke(this, linked);
        //    _Logger.Info($"{(linked ? "Linked" : "Unlinked")}.{(isForeMode ? "[FORE]" : "[BACK]")}{remoteIp}:{remotePort}");
        //}

        //protected void _MobileSock_Accepted(object s, AddressEventArgs e)
        //{
        //    connected = true;
        //    Connected?.Invoke(this, true);
        //    _Logger.Info("Socket was accepted. | " + (isForeMode ? "FORE | " : "BACK | ") + e.IP + " | " + e.Port);
        //}
        //protected void _MobileSocket_Closed(object s, AddressEventArgs e)
        //{
        //    connected = false;
        //    Connected?.Invoke(this, false);
        //    _Logger.Info("Socket was closed. | " + (isForeMode ? "FORE | " : "BACK | ") + e.IP + " | " + e.Port);
        //}
        //protected void _MobileSocket_Received(object s, DataEventArgs e)
        //{
        //    switch(e.Msg)
        //    {
        //        case "{Fore}":
        //            {
        //                isForeMode = true;
        //                ModeChanged?.Invoke(this, true);
        //            }
        //            break;

        //        case "{Back}":
        //            {
        //                isForeMode = false;
        //                ModeChanged?.Invoke(this, false);
        //            }
        //            break;

        //        default:
        //            {
        //                var cmd = TPacket<TCommand>.Parse( e.Msg );
        //                Received?.Invoke(this, cmd.Command, cmd.ModelName);
        //            }
        //            break;
        //    }

        //    _Logger.Info("[RCV] " + (isForeMode ? "FORE | " : "BACK | ") + e.IP + " | " + e.Msg);
        //}
        //protected void _MobileSocket_Sent(object s, DataEventArgs e)
        //{
        //    Sent?.Invoke(this, e.IP, e.Msg);
        //    _Logger.Info("[SND] " + (isForeMode ? "FORE | " : "BACK | ") + e.IP + " | " + e.Msg);
        //}
    }
}
