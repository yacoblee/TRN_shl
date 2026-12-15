using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmTCP.Standard;
using TsmReference;
using System.Timers;
using TsmReference;

namespace MOBIS.Barcode
{
    public class PLCReader : IDisposable
    {
        //public readonly NLogger<PLCReader> PlcReader1Logger = NLogger<PLCReader>.GetLogger("PLCReader1");

        public event TEvent<bool> Connected;
        public event TEvent<string> Received;
        public event TEvent<string> Sent;

        public string IPAddress { get; set; }
        public int Port { get; set; }

        private ActiveSocket_1vs1 _ActiveSocket;
        private Timer _SDTimer;
        private MitsubishiPacket _packet;

        public bool IsConnect { get; private set; }

        private bool _disposed = false;

        // ==========================================================================

        public PLCReader( string ipAddress = "", int port = 0 )
        {
            IPAddress = ipAddress;
            Port = port;

            _packet = new MitsubishiPacket();
        }

        public void Initialize()
        {
            if( _SDTimer == null )
            {
                _SDTimer = new Timer( 1000 );
                //_SDTimer.AutoReset = false;
                _SDTimer.Elapsed += SDTimer_Elapsed;
            }

            if( _ActiveSocket == null )
            {
                _ActiveSocket = new ActiveSocket_1vs1( IPAddress, Port );
                _ActiveSocket.Connected += ActiveSocket_Connected;
                _ActiveSocket.MessageReceived += ActiveSocket_MessageReceived;
                _ActiveSocket.Begin();
            }
            //PlcReader1Logger.Info("Initialized");
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
            //PlcReader1Logger.Info("Disposed");
        }

        protected virtual void Dispose( bool disposing )
        {
            if( _disposed )
                return;
            if( disposing )
            {
                DisposeEvents();
                DisposeSDTimer();
                DisposeActiveSocket();
            }
            _disposed = true;
        }

        private void DisposeEvents()
        {
            TEVENT.Unsubscribe( ref Connected );
            TEVENT.Unsubscribe( ref Received );
            TEVENT.Unsubscribe( ref Sent );
        }

        private void DisposeActiveSocket()
        {
            if( _ActiveSocket != null )
            {
                _ActiveSocket.Dispose();
                _ActiveSocket = null;
            }
        }

        private void DisposeSDTimer()
        {
            if( _SDTimer == null )
            {
                _SDTimer.Stop();
                _SDTimer.Dispose();
                _SDTimer = null;
            }
        }

        private void ActiveSocket_Connected( object s, bool connected )
        {
            if (connected)
            {
                _SDTimer?.Start();
            }
            else
            {
                _SDTimer?.Stop();
            }

            IsConnect = connected;
            Connected?.Invoke( this, connected );

            //PlcReader1Logger.Info( $"Connected = {connected}" );
        }

        private void ActiveSocket_MessageReceived( object s, string message )
        {
            try
            {
                var barcode = _packet.Parse(message);

                Received?.Invoke( this, barcode );

                //PlcReader1Logger.Info( $"RD | BCD={barcode} | MSG={message}" );
            }
            catch( Exception ex )
            {
                //PlcReader1Logger.Error(ex);
            }
        }

        private void SDTimer_Elapsed( object s, EventArgs e )
        {
            try
            {
                var rdPacket = _packet.GetAscii_ReadWords();

                _ActiveSocket?.Send( rdPacket );

                Sent?.Invoke( this, rdPacket );

                //PlcReader1Logger.Info( $"SD | MSG={rdPacket}" );
            }
            catch(Exception ex )
            {
                //PlcReader1Logger.Error( ex );
            }
        }
    }
}
