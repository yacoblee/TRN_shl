using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N2FlowrateControl
{
    public interface IFlowrateControl
    {
        void WriteSv(int id, decimal value);
        void WriteUcl(int id, decimal value);
        void WriteLcl(int id, decimal value);
    }
}
