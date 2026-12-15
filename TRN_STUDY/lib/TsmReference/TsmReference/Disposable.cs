using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public class Disposable : IDisposable
    {
        protected bool _disposed = false;

        ~Disposable ()
		{
			Dispose( false );
		}

		public void Dispose()
		{
			Dispose( true );
			GC.SuppressFinalize( this );
		}

		protected virtual void Dispose (bool disposing)
		{
			if (_disposed) 
                return;

			_disposed = true;
		}
    }
}
