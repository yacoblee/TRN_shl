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
    public class PLCReader3 : IDisposable
    {
        //private readonly NLogger<PLCReader3> MobisPlcReader3Logger = NLogger<PLCReader3>.GetLogger("PLCReader3");

        public event TEvent<bool> Connected;
        public event TEvent<string> Received;
        public event TEvent<string> Sent;

        public string IPAddress { get; set; }
        public int Port { get; set; }

        private MitsubishSocket _ActiveSocket;
        private Timer _SDTimer;
        //private MitsubishiPacket _packet;

        public bool IsConnect { get; private set; }

        private string barcode;

        // ==========================================================================

        public PLCReader3( string ipAddress = "", int port = 0 )
        {
            IPAddress = ipAddress;
            Port = port;

            //_packet = new MitsubishiPacket();
        }

        public void Initialize()
        {
            //MobisPlcReader3Logger.Info("Initialize");
            if( _SDTimer == null )
            {
                _SDTimer = new Timer( 1000 );
                //_SDTimer.AutoReset = false;
                _SDTimer.Elapsed += SDTimer_Elapsed;
            }

            if( _ActiveSocket == null )
            {
                _ActiveSocket = new MitsubishSocket(MitsubishSocket.Type.Binary, IPAddress, Port );
                _ActiveSocket.Connected += ActiveSocket_Connected;
                _ActiveSocket.DataReceived += ActiveSocket_MessageReceived;
                _ActiveSocket.DataSent += ActiveSocket_DataSent;
                _ActiveSocket.Initialize();
            }
        }

        private void ActiveSocket_DataSent(object s, string data)
        {
            Sent?.Invoke(this, data);
        }

        public void Dispose()
        {
            //MobisPlcReader3Logger.Info("Dispose");
            DisposeEvents();
            DisposeSDTimer();
            DisposeActiveSocket();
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

            //MobisPlcReader3Logger.Info( $"Connected = {connected}" );
        }

        private void ActiveSocket_MessageReceived( object s, string barcode )
        {
            try
            {
                barcode = barcode.Replace("\0", "");

                if (this.barcode != barcode)
                {
                    this.barcode = barcode;
                    if (!string.IsNullOrEmpty(barcode))
                        Received?.Invoke(this, barcode);
                }

                //MobisPlcReader3Logger.Info( $"RD | BCD={barcode} | MSG={barcode}" );
            }
            catch( Exception ex )
            {
                //MobisPlcReader3Logger.Error(ex);
            }
        }

        private void SDTimer_Elapsed( object s, EventArgs e )
        {
            try
            {
                _ActiveSocket?.Send( 0, 15 );

                //Sent?.Invoke( this, rdPacket );

                //Logger.Info( $"SD | MSG={rdPacket}" );
            }
            catch(Exception ex )
            {
                //MobisPlcReader3Logger.Error( ex );
            }
        }
    }
}
