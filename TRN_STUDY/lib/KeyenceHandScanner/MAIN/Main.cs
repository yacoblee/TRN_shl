using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmSerialPort;

namespace KeyenceHandScanner
{
    public class Main : IDisposable
    {
        //private readonly NLogger<Main> KeyenceHandScannerLogger = NLogger<Main>.GetLogger("KeyenceHandScanner");
        public event TEvent<string> DataReceived;

        private bool _disposed;
        private TsmSerialPort.TSerialPort _serial;

        public Main()
        {
            Initialize();
        }

        #region Dispose
        ~Main()
        {
            Dispose( false );
        }

        protected void Dispose( bool disposing )
        {
            if( _disposed )
                return;

            if( disposing )
            {
                TEVENT.Unsubscribe( ref DataReceived );

                _serial?.Stop();
                _serial?.Dispose();
                _serial = null;
            }

            _disposed = true;
        }

        public void Dispose()
        {
            Dispose( true );
            GC.SuppressFinalize( this );
        }
        #endregion

        private void Initialize()
        {
            if( _serial == null )
            {
                _serial = new TsmSerialPort.TSerialPort( Config.Get().Header, Config.Get().Terminater );
                _serial.PortOpened += _serial_PortOpened;
                _serial.Received += _serial_Received;
            }
        }

        public void Start()
        {
            Stop();

            Initialize();

            _serial?.Start( Config.Get().Port, Config.Get().Boudrate );
        }

        public void Stop()
        {
            _serial?.Stop();
        }

        private void _serial_Received( object s, string barcodeData )
        {
            //KeyenceHandScannerLogger.Info( $"[RCV] {barcodeData}" );
            DataReceived?.Invoke( this, barcodeData );
        }

        private void _serial_PortOpened( object s, bool isOpen )
        {
            //KeyenceHandScannerLogger.Info( $"Port opened [{isOpen}]" );
        }
    }
}
