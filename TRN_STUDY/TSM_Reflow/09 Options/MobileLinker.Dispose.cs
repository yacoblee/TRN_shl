using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Sockets;
using TsmTCP;
using TsmReference;
using TsmReference.Interfaces;

namespace TSM_Reflow.opt.TMS
{
    public partial class MobileLinker : IDisposable
    {
        private bool _disposed = false;

        ~MobileLinker()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if(_disposed)
                return;

            if(disposing)
            {
                _started = false;
                DisposeComponents();
                DisposeEvents();
            }

            // Free any unmanaged objects.

            _disposed = true;
        }

        private void DisposeComponents()
        {
            _connected = false;

            _listenCancelTokenSource?.Cancel();
            _listenCancelTokenSource = null;

            _receiveCancelTokenSource?.Cancel();
            _receiveCancelTokenSource = null;

            _listener?.Stop();
            _listener = null;

            _stream?.Close();
            _stream = null;

            _client?.Close();
            _client = null;
        }

        private void DisposeEvents()
        {
            TEVENT.Unsubscribe(ref Sent);
            TEVENT.Unsubscribe(ref Received);
            TEVENT.Unsubscribe(ref Linked);
            TEVENT.Unsubscribe(ref ModeChanged);
        }
    }
}
