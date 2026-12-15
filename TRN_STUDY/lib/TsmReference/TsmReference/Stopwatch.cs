using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference
{
    public class Stopwatch : IDisposable
    {
        private System.Diagnostics.Stopwatch _stopwatch;
        private bool _disposed;

        public Stopwatch()
        {
            _stopwatch = new System.Diagnostics.Stopwatch();
            _stopwatch.Start();
        }


        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            _stopwatch.Stop();

            if (disposing)
            {
                System.Windows.Forms.MessageBox.Show($"{_stopwatch.ElapsedMilliseconds} ms");
            }

            _disposed = true;
        }

        ~Stopwatch()
        {
            Dispose(false);
        }
    }
}
