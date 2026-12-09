using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TSM_Reflow.EventStack
{
    interface IMessageStackable
    {
        event TsmReference.TEvent<object> MessageDequeued;
        void Start();
        void Stop();
        void Enqueueing(object message);
    }
}
