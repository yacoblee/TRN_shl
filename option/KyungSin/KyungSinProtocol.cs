using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;


namespace KyungSin
{
    public partial class KyungSinProcess : IDisposable
    {
        //private readonly NLogger<KyungSinProcess> KyungSinProcessLogger = NLogger<KyungSinProcess>.GetLogger("KyungSin");

        public event TEvent<bool> PortOpened;
        public event TEvent<bool> Connected;
        public event TEvent<string> ExecutePcbOK;
        public event TEvent<string> ExecutePcbNG;

        public bool IsConnected { get; set; } = false;
        private bool started = false;

        private IRF _RFEvents;
        private string oldBarcode;
        private List<string> _okBarcodes = new List<string>();
        private TsmSerialPort.TSerialPort _eunilSerialPort;
        private System.Windows.Forms.Timer _sendTimer;

        public KyungSinProcess(IRF events, string fileName )
        {
            _RFEvents = events;
            _RFEvents.JobFileSelected += _RFEvents_RecipeChanged;
            _RFEvents.AlarmResetButtonClicked += _RFEvents_AlarmResetButtonClicked;

            _RFEvents_RecipeChanged( null, fileName );

            _sendTimer = new System.Windows.Forms.Timer();
            _sendTimer.Interval = 1000;
            _sendTimer.Tick += ( s, e ) => {
                if( _eunilSerialPort.IsOpen ?? false )
                    Send();
            };
        }

        private void _RFEvents_AlarmResetButtonClicked( object s, params object[] e )
        {
            oldBarcode = "";
        }
        public void _RFEvents_RecipeChanged( object s, string filePath)
        {
            if( string.IsNullOrEmpty(filePath) )
                return;

            var fileName = System.IO.Path.GetFileNameWithoutExtension(filePath);
            //KyungSinProcessLogger.Info( "[KS] Job Changed." );

            var withoutExtender = System.IO.Path.GetFileNameWithoutExtension(fileName);
            var splitWords = withoutExtender.Split( '_' );

            _okBarcodes.Clear();

            for( var i = 0; i < splitWords?.Length; i++ )
            {
                if( string.IsNullOrEmpty( splitWords[i] ) )
                    continue;
                _okBarcodes.Add( splitWords[i] );
            }

            //KyungSinProcessLogger.Info( "[KS] OK barcode list registered." );
        }

        public void BeginProcess()
        {
            if(started)
                return;
            
            if( SV.Get().BarcodeUsed )
            {
                if(_eunilSerialPort == null)
                {
                    _eunilSerialPort = new TsmSerialPort.TSerialPort("%", "\r");
                    _eunilSerialPort.Received += EunilSerialPort_Received;
                    _eunilSerialPort.Sent += EunilSerialPort_Sent;
                    _eunilSerialPort.PortOpened += EunilSerialPort_PortOpend;
                    _eunilSerialPort.Start(SV.Get().ComPort, 57600);
                }

                if( _sendTimer == null )
                {
                    _sendTimer = new System.Windows.Forms.Timer();
                    _sendTimer.Interval = 1000;
                    _sendTimer.Tick += ( s, e ) => {
                        if( _eunilSerialPort.IsOpen ?? false )
                            Send();
                    };
                }
                _sendTimer.Enabled = true;
            }

            started = true;
        }
        public void EndProcess()
        {
            if(!started)
                return;

            if( _sendTimer != null )
            {
                _sendTimer.Enabled = false;
                _sendTimer.Dispose();
                _sendTimer = null;
            }

            if( _eunilSerialPort != null )
            {
                _eunilSerialPort.Stop();
                _eunilSerialPort.Dispose();
                _eunilSerialPort = null;
            }

            started = false;
        }
        public void ChangeSettings()
        {
            EndProcess();
            BeginProcess();
        }

        private void Send()
        {
            var packet = Packet.RD(11000, 11014);
            _eunilSerialPort.Send( packet );

            //KyungSinProcessLogger.Info( $"[MMI -> EUNIL] {packet}" );
        }

        private void EunilSerialPort_PortOpend( object s, bool isOpen )
        {
            //KyungSinProcessLogger.Info( $"[KS] Port Opened: {isOpen}" );
            PortOpened?.Invoke( this, isOpen );
        }
        private void EunilSerialPort_Received( object s, string message )
        {
            if( !IsConnected )
            {
                Connected?.Invoke( this, IsConnected = true );
            }

            //KyungSinProcessLogger.Info( $"[KS: MMI <- EUNIL] {message}" );
            ParseData( message );
        }
        private void EunilSerialPort_Sent( object s, string message )
        {
            //KyungSinProcessLogger.Info( $"[KS: MMI -> EUNIL] {message}" );
        }

        private void ParseData( string message )
        {
            var packet = new Packet(message);
            var ascii = packet.GetData();
            var barcode = ascii.AsciiToString().Replace("\0", "");

            if( string.IsNullOrEmpty( barcode ) || barcode == oldBarcode )
                return;

            oldBarcode = barcode;

            //if( packet.IsResponse )
            //{
            var isOK = CheckBarcode( barcode );

            if( isOK )
            {
                //KyungSinProcessLogger.Info( $"[KS] OK: {barcode}" );
                ExecutePcbOK?.Invoke( this, barcode );//, ExecutePcbOK.EndInvoke );
            }
            else
            {
                //KyungSinProcessLogger.Info( $"[KS] NG: {barcode}" );
                ExecutePcbNG?.Invoke( this, barcode );//, null, ExecutePcbNG ), ExecutePcbNG.EndInvoke );
            }
            //}
            //else if( packet.IsError )
            //{
            //    Logger.Info( $"[KS] EUNIL PLC ERROR Packet: {message}" );
            //}

            //CompleteBarcodeReading();
        }

        public bool CheckBarcode( string barcode )
        {
            if( string.IsNullOrEmpty( barcode ) )
                return false;

            var compareString = barcode.Substring(0, 2);
            for( var i = 0; i < _okBarcodes?.Count; i++ )
            {
                //KyungSinProcessLogger.Info( $"RCP: {_okBarcodes[i]}" );
                if( _okBarcodes[i] == compareString )
                {
                    return true;
                }
            }

            return false;
        }
        public void CompleteBarcodeReading()
        {
            var packet = Packet.WCS(1010, true);
            _eunilSerialPort.Send( packet );
        }

        #region Finalize & Dispose

        bool _Disposed = false;

        ~KyungSinProcess()
        {
            Dispose( false );
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected void Dispose( bool disposing )
        {
            if( _Disposed )
                return;

            if( disposing )
            {
                if( _sendTimer != null )
                {
                    _sendTimer.Enabled = false;
                    _sendTimer.Dispose();
                    _sendTimer = null;
                }

                _RFEvents.JobFileSelected -= _RFEvents_RecipeChanged;

                TEVENT.Unsubscribe( ref PortOpened );
                TEVENT.Unsubscribe( ref Connected );
                TEVENT.Unsubscribe( ref ExecutePcbOK );
                TEVENT.Unsubscribe( ref ExecutePcbNG );
            }

            _Disposed = true;
        }

        #endregion
    }
}
