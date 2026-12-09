using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference.Interfaces
{
    public interface IObserver1
    {
        void Update(bool hide);
    }

    public interface IObserver2<T>
    {
        void Update(T data);
    }

    public interface IObserver3
    {
        void Update(ISubject3 s);
    }
}
