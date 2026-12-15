using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmTCP.Standard;
using TsmReference;
using System.Timers;
using MelsecPLC;
using TsmReference;

namespace MOBIS.Barcode
{
    public class PLCReader2
    {
        //private readonly NLogger<PLCReader2> MobisPlcReader2Logger = NLogger<PLCReader2>.GetLogger("PLCReader2");

        public event TEvent<bool> Connected;
        public event TEvent<string> Received;
        public event TEvent<string> Sent;

        public string IPAddress { get; set; }
        public int Port { get; set; }

        private Winsock melsecSocket;
        private Timer _SDTimer;
        private MitsubishiPacket _packet;

        public bool IsConnect { get; private set; }

        private bool _disposed = false;

        // ==========================================================================

        public PLCReader2(string ipAddress = "", int port = 0)
        {
            IPAddress = ipAddress;
            Port = port;

            _packet = new MitsubishiPacket();
        }

        public void Initialize()
        {
            //MobisPlcReader2Logger.Info("Initialize");
            InitializeSDTimer();
            InitializeMelsecSocket();
        }
        public void Dispose()
        {
            //MobisPlcReader2Logger.Info("Dispose");
            DisposeSDTimer();
            DisposeMelsecSocket();
            TEVENT.Unsubscribe(ref Connected);
            TEVENT.Unsubscribe(ref Received);
            TEVENT.Unsubscribe(ref Sent);
        }



        private void InitializeMelsecSocket()
        {
            try
            {
                if (melsecSocket == null)
                {
                    //_ActiveSocket = new ActiveSocket_1vs1( IPAddress, Port );
                    //_ActiveSocket.Connected += ActiveSocket_Connected;
                    //_ActiveSocket.MessageReceived += ActiveSocket_MessageReceived;
                    //_ActiveSocket.Initialize();
                    melsecSocket = new Winsock();
                    melsecSocket.LocalPort = 1027;
                    melsecSocket.RemoteIP = IPAddress;
                    melsecSocket.RemotePort = Port;
                    melsecSocket.DataArrival += MelsecSocket_MessageReceived;
                    melsecSocket.Connected += MelsecSocket_Connected;
                    melsecSocket.Connect();
                }
            }
            catch (Exception ex)
            {
                //MobisPlcReader2Logger.Error(ex);
                DisposeMelsecSocket();
            }
        }
        private void DisposeMelsecSocket()
        {
            if (melsecSocket != null)
            {
                melsecSocket.Close();
                melsecSocket.Dispose();
                melsecSocket = null;
            }
        }
        private void MelsecSocket_Connected(Winsock s)
        {
            var connected = s.GetState.ToString() == "Connected";
            if (connected)
            {
                _SDTimer?.Start();
            }
            else
            {
                _SDTimer?.Stop();
            }

            IsConnect = connected;
            Connected?.Invoke(this, connected);

            //MobisPlcReader2Logger.Info($"Connected = {connected}");
        }
        private void MelsecSocket_MessageReceived(Winsock s, int bytesTotal)
        {
            try
            {
                var message = "";
                melsecSocket.GetData(ref message);
                var barcode = _packet.Parse(message);

                Received?.Invoke(this, barcode);

                InitializeSDTimer();
                _SDTimer.Start();

                //MobisPlcReader2Logger.Info($"RD | BCD={barcode} | MSG={message}");
            }
            catch (Exception ex)
            {
                //MobisPlcReader2Logger.Error(ex);
            }
        }



        private void InitializeSDTimer()
        {
            if (_SDTimer == null)
            {
                _SDTimer = new Timer(1000);
                _SDTimer.AutoReset = false;
                _SDTimer.Elapsed += SDTimer_Elapsed;
            }
        }
        private void DisposeSDTimer()
        {
            if (_SDTimer == null)
            {
                _SDTimer.Stop();
                _SDTimer.Dispose();
                _SDTimer = null;
            }
        }
        private void SDTimer_Elapsed(object s, EventArgs e)
        {
            try
            {
                var rdPacket = _packet.GetAscii_ReadWords();

                melsecSocket?.Send(rdPacket);

                Sent?.Invoke(this, rdPacket);

                //MobisPlcReader2Logger.Info($"SD | MSG={rdPacket}");
            }
            catch (Exception ex)
            {
                //MobisPlcReader2Logger.Error(ex);
            }
        }
    }
}
