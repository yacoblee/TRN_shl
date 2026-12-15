using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmReference.Interfaces;
using TsmTCP;
using System.Threading.Tasks;
using System.Net.Sockets;

namespace TSM_Reflow.opt.RMS
{
    public partial class SmsLinker : IDisposable
    {
        bool _disposed = false;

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
                TEVENT.Unsubscribe(ref Connected);
                TEVENT.Unsubscribe(ref Received);
                TEVENT.Unsubscribe(ref Sent);

                m_socket?.Stop();
            }

            _disposed = true;
        }
    }
}
