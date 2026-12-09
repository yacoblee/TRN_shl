using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TsmReference.Interfaces
{
    public interface ISubject1
    {
        void RegisterObserver(IObserver1 o);
        void RemoveObserver(IObserver1 o);
        void NotifyObserver(bool hide);

    }

    public interface ISubject2<T>
    {
        void RegisterObserver(IObserver2<T> o);
        void RemoveObserver(IObserver2<T> o);
        void NotifyObserver(T t);
    }

    public interface ISubject3
    {
        void AddObserver(IObserver3 o);
        void DelObserver(IObserver3 o);
        void NotifyObserver();
    }
}
