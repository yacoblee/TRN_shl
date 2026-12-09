using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace RTPM {
    public class EventHandles {
        private static EventHandles _events;
        static object _Locker = new object();

        public static EventHandles Get() {
            if (_events == null )
            {
                lock( _Locker )
                {
                    _events = new EventHandles();
                }
            }
            return _events;
        }

        public EventHandles() {

        }

        public TEvent JobChanged { get; set; }
    }
}
