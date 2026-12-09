using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegulatorPressureMonitor
{
    public interface IRegulatorMonitor
    {
        void WriteUcl(int id, decimal value);
        void WriteLcl(int id, decimal value);
    }
}
