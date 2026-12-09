using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HSMS
{
    public class SetList : IDisposable
    {
        bool disposed = false;
        EZGemPlusCS.CEZGemPlusLib _gem;
        int _msgid;

        public SetList(EZGemPlusCS.CEZGemPlusLib gem, int msgid) {
            _gem = gem;
            _msgid = msgid;
            _gem.OpenListItem( _msgid );
        }

        ~SetList() {
            Dispose( false );
        }

        public void Dispose() {
            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected void Dispose(bool disposing) {
            if (disposed)
                return;

            if (disposing) {
            }

            _gem.CloseListItem( _msgid );

            disposed = true;
        }
    }
}
