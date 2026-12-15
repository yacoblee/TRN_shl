using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TScanner
{
    public class TScanner
    {
        private IScanner scanner;
        private IRF rf;

        public TScanner(IRF rf)
        {
            this.rf = rf;
        }

        public void Dispose()
        {

        }

        public void StartNew()
        {

        }

        public void Stop()
        {

        }
    }
}
