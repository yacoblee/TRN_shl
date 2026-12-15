using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using TsmReference;

namespace TSM_Reflow.EventStack
{
    public class MsgQueHandler : IMessageStackable
    {
        public event TEvent<object> MessageDequeued;

        public MsgQueHandler()
        {
            _queue = new Queue<object>();
        }
        public void Start()
        {
            DisposeTimer();
            InitializeTimer();
        }
        public void Stop()
        {
            DisposeTimer();
        }
        public void Enqueueing(object message)
        {
            _queue.Enqueue(message);
        }

        void InitializeTimer()
        {
            if(_dequeTimer == null)
            {
                _dequeTimer = new Timer(TimerCallback);
                _dequeTimer.Change(300, 300);
            }
        }
        void DisposeTimer()
        {
            if(_dequeTimer != null)
            {
                _dequeTimer.Dispose();
                _dequeTimer = null;
            }
        }
        void TimerCallback(object state)
        {
            if(_queue?.Count < 1)
                return;

            MessageDequeued?.Invoke(this, _queue.Dequeue());
        }

        Timer _dequeTimer;
        Queue<object> _queue;
    }
}
