using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.Remoting.Messaging;

namespace TsmReference
{
    //public delegate void TDelegate<T1>( T1 arg1 );
    //public delegate void TDelegate<T1, T2>( T1 arg1, T2 arg2 );
    //public delegate void TDelegate<T1, T2, T3>( T1 arg1, T2 arg2, T3 arg3 );
    //public delegate void TDelegate<T1, T2, T3, T4>( T1 arg1, T2 arg2, T3 arg3, T4 arg4 );
    //public delegate void TDelegate<T1, T2, T3, T4, T5>( T1 arg1, T2 arg2, T3 arg3, T4 arg4, T5 arg5 );

    /// <summary>
    /// Customizing Event
    /// </summary>
    /// <param name="arg1"></param>
    /// <param name="args2"></param>
    public delegate void TEvent(object s, params object[] e);
    public delegate void TEvent<T1>(object s, T1 e1);
    public delegate void TEvent<T1, T2>(object s, T1 e1, T2 e2);
    public delegate void TEvent<T1, T2, T3>(object s, T1 e1, T2 e2, T3 e3);
    public delegate void TEvent<T1, T2, T3, T4>(object s, T1 e1, T2 e2, T3 e3, T4 e4);
    public delegate void TEvent<T1, T2, T3, T4, T5>(object s, T1 e1, T2 e2, T3 e3, T4 e4, T5 e5);
    public delegate void TEvent<T1, T2, T3, T4, T5, T6>(object s, T1 e1, T2 e2, T3 e3, T4 e4, T5 e5, T6 e6);

    public static class TEVENT
    {
        public static void Unsubscribe(ref TEvent evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as TEvent;
            }
        }
        public static void Unsubscribe<T1>(ref TEvent<T1> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as TEvent<T1>;
            }
        }
        public static void Unsubscribe<T1, T2>(ref TEvent<T1, T2> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as TEvent<T1, T2>;
            }
        }
        public static void Unsubscribe<T1, T2, T3>(ref TEvent<T1, T2, T3> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as TEvent<T1, T2, T3>;
            }
        }
        public static void Unsubscribe<T1, T2, T3, T4>(ref TEvent<T1, T2, T3, T4> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as TEvent<T1, T2, T3, T4>;
            }
        }
        public static void Unsubscribe<T1, T2, T3, T4, T5>(ref TEvent<T1, T2, T3, T4, T5> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as TEvent<T1, T2, T3, T4, T5>;
            }
        }
        public static void Unsubscribe<T1, T2, T3, T4, T5, T6>(ref TEvent<T1, T2, T3, T4, T5, T6> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as TEvent<T1, T2, T3, T4, T5, T6>;
            }
        }

        public static void Unsubscribe(ref EventHandler evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as EventHandler;
            }
        }

        public static void Unsubscribe<T>(ref EventHandler<T> evt) where T : EventArgs
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as EventHandler<T>;
            }
        }

        //public static void Callback(IAsyncResult ar)
        //{
        //    var result = ar as AsyncResult;
        //    var caller = result?.AsyncDelegate as TEvent;
        //    caller?.EndInvoke(ar);
        //}

        //public static void Callback<T>(IAsyncResult ar)
        //{
        //    var result = ar as AsyncResult;
        //    var caller = result?.AsyncDelegate as TEvent<T>;
        //    caller?.EndInvoke(ar);
        //}

        //public static void Callback<T1, T2>(IAsyncResult ar)
        //{
        //    var result = ar as AsyncResult;
        //    var caller = result?.AsyncDelegate as TEvent<T1, T2>;
        //    caller?.EndInvoke(ar);
        //}

        //public static void Callback<T1, T2, T3>(IAsyncResult ar)
        //{
        //    var result = ar as AsyncResult;
        //    var caller = result?.AsyncDelegate as TEvent<T1, T2, T3>;
        //    caller?.EndInvoke(ar);
        //}

        //public static void Callback<T1, T2, T3, T4>(IAsyncResult ar)
        //{
        //    var result = ar as AsyncResult;
        //    var caller = result?.AsyncDelegate as TEvent<T1, T2, T3, T4>;
        //    caller?.EndInvoke(ar);
        //}

        //public static void Callback<T1, T2, T3, T4, T5>(IAsyncResult ar)
        //{
        //    var result = ar as AsyncResult;
        //    var caller = result?.AsyncDelegate as TEvent<T1, T2, T3, T4, T5>;
        //    caller?.EndInvoke(ar);
        //}

        //public static void Callback<T1, T2, T3, T4, T5, T6>(IAsyncResult ar)
        //{
        //    var result = ar as AsyncResult;
        //    var caller = result?.AsyncDelegate as TEvent<T1, T2, T3, T4, T5, T6>;
        //    caller?.EndInvoke(ar);
        //}
    }

    public static class ACTION
    {
        public static void Unsubscribe(ref Action evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as Action;
            }
        }
        public static void Unsubscribe<T1>(ref Action<T1> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as Action<T1>;
            }
        }
        public static void Unsubscribe<T1, T2>(ref Action<T1, T2> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as Action<T1, T2>;
            }
        }
        public static void Unsubscribe<T1, T2, T3>(ref Action<T1, T2, T3> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as Action<T1, T2, T3>;
            }
        }
        public static void Unsubscribe<T1, T2, T3, T4>(ref Action<T1, T2, T3, T4> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as Action<T1, T2, T3, T4>;
            }
        }
        public static void Unsubscribe<T1, T2, T3, T4, T5>(ref Action<T1, T2, T3, T4, T5> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as Action<T1, T2, T3, T4, T5>;
            }
        }
        public static void Unsubscribe<T1, T2, T3, T4, T5, T6>(ref Action<T1, T2, T3, T4, T5, T6> evt)
        {
            var evtList = evt?.GetInvocationList();
            for (int i = 0; i < evtList?.Length; i++)
            {
                evt -= evtList[i] as Action<T1, T2, T3, T4, T5, T6>;
            }
        }

        public static void Callback(IAsyncResult ar)
        {
            var result = ar as AsyncResult;
            var caller = result?.AsyncDelegate as Action;
            caller?.EndInvoke(ar);
        }
        public static void Callback<T>(IAsyncResult ar)
        {
            var result = ar as AsyncResult;
            var caller = result?.AsyncDelegate as Action<T>;
            caller?.EndInvoke(ar);
        }
        public static void Callback<T1, T2>(IAsyncResult ar)
        {
            var result = ar as AsyncResult;
            var caller = result?.AsyncDelegate as Action<T1, T2>;
            caller?.EndInvoke(ar);
        }
        public static void Callback<T1, T2, T3>(IAsyncResult ar)
        {
            var result = ar as AsyncResult;
            var caller = result?.AsyncDelegate as Action<T1, T2, T3>;
            caller?.EndInvoke(ar);
        }
        public static void Callback<T1, T2, T3, T4>(IAsyncResult ar)
        {
            var result = ar as AsyncResult;
            var caller = result?.AsyncDelegate as Action<T1, T2, T3, T4>;
            caller?.EndInvoke(ar);
        }
        public static void Callback<T1, T2, T3, T4, T5>(IAsyncResult ar)
        {
            var result = ar as AsyncResult;
            var caller = result?.AsyncDelegate as Action<T1, T2, T3, T4, T5>;
            caller?.EndInvoke(ar);
        }

        public static void Callback<T1, T2, T3, T4, T5, T6>(IAsyncResult ar)
        {
            var result = ar as AsyncResult;
            var caller = result?.AsyncDelegate as Action<T1, T2, T3, T4, T5, T6>;
            caller?.EndInvoke(ar);
        }
    }
}
