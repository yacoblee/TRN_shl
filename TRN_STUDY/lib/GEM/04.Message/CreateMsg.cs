using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HSMS
{
    public class CreateMsg : IDisposable
    {
        bool disposed = false;
        EZGemPlusCS.CEZGemPlusLib _gem;
        int _ID;

        public CreateMsg( out int id, EZGemPlusCS.CEZGemPlusLib gem, short stream, short func, short waitReply = 1 )
        {
            _gem = gem;
            id = _ID = _gem.CreateMsg( stream, func, waitReply );
        }

        ~CreateMsg()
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

            _gem.SendMsg( _ID );

            disposed = true;
        }
    }
}
