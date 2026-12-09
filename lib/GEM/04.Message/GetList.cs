using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HSMS
{
    public class GetList : IDisposable
    {
        bool disposed = false;
        EZGemPlusCS.CEZGemPlusLib _gem;
        int _msgid;

        public GetList(EZGemPlusCS.CEZGemPlusLib gem, int msgid, out int cnt)
        {
            _gem = gem;
            _msgid = msgid;
            cnt = _gem.GetListItemOpen(_msgid);
        }

        public GetList(EZGemPlusCS.CEZGemPlusLib gem, int msgid)
        {
            _gem = gem;
            _msgid = msgid;
            _gem.GetListItemOpen(_msgid);
        }

        ~GetList()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected void Dispose(bool disposing)
        {
            if (disposed)
                return;

            if (disposing)
            {
            }

            _gem.GetListItemClose(_msgid);

            disposed = true;
        }
    }
}
