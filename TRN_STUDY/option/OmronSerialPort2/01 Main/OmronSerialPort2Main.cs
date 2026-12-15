using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmronSerialPort2
{
    public class OmronSerialPort2Main
    {
        private Omron.OmronSerialPort _port;

        public OmronSerialPort2Main()
        {
            _port = new Omron.OmronSerialPort();
        }
    }
}
