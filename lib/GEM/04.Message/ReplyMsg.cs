using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HSMS
{
    public class Reply : IDisposable
    {
        bool disposed = false;
        EZGemPlusCS.CEZGemPlusLib _gem;
        int RID;

        public Reply( out int rid, EZGemPlusCS.CEZGemPlusLib gem, int msgid )
        {
            _gem = gem;
            rid = RID = _gem.CreateReplyMsg( msgid );
        }

        ~Reply()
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
            if( disposed )
                return;

            if( disposing ) {
            }

            _gem.SendMsg( RID );

            disposed = true;
        }
    }
}
