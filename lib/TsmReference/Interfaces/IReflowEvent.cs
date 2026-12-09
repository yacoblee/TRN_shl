using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TsmReference
{
    public interface IReflowEvent
    {
        event Action<bool> IO1600Changed;
        event Action<bool> IO1601Changed;
        event Action<bool> IO1602Changed;
        event Action<bool> IO1603Changed;
        event Action<bool> IO1604Changed;
        event Action<bool> IO1605Changed;
        event Action<bool> IO1606Changed;
        event Action<bool> IO1607Changed;
        event Action<bool> IO1608Changed;
        event Action<bool> IO1609Changed;
        event Action<bool> IO1610Changed;
        event Action<bool> IO1611Changed;
        event Action<bool> IO1612Changed;
        event Action<bool> IO1613Changed;
        event Action<bool> IO1614Changed;
        event Action<bool> IO1615Changed;
    }
}