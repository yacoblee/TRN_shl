using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using TsmReference;

namespace TSM_Reflow
{
    public partial class SCT
    {
        private string _rcp;
        public string RCP
        {
            get => _rcp; set
            {
                if( _rcp != value )
                {
                    _rcp = value;
                    OnRCP_ValueChanged(value);
                }
            }
        }

        public float[] SVs { get; private set; } = new float[16];
        public float[] PVs { get; private set; } = new float[16];
    }
    public partial class SCT
    {
        public void GetCurrentData()
        {
            OnRCP_ValueChanged(_rcp);

            for(int idx = 0; idx < SVs?.Length; idx++)
            {
                OnSV_ValueChanged(idx, SVs[idx]);
                OnPV_ValueChanged(idx, PVs[idx]);
            }
        }

        public void SetSV( int idx, float value )
        {
            if( SVs[idx] != value )
            {
                SVs[idx] = value;
                OnSV_ValueChanged(idx, value);
            }
        }
        public void SetPV( int idx, float value )
        {
            if( PVs[idx] != value )
            {
                PVs[idx] = value;
                OnPV_ValueChanged(idx, value);
            }
        }
    }
    public partial class SCT
    {
        public event TEvent<string> RCP_ValueChanged;
        public event TEvent<int, float> SV_ValueChanged;
        public event TEvent<int, float> PV_ValueChanged;

        protected virtual void OnRCP_ValueChanged(string value)
        {
            RCP_ValueChanged?.BeginInvoke(this, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<string>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnSV_ValueChanged(int idx, float value)
        {
            SV_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
        protected virtual void OnPV_ValueChanged(int idx, float value)
        {
            PV_ValueChanged?.BeginInvoke(this, idx, value, new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as TEvent<int, float>;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }
    }
    public partial class SCT
    {
        private static object locker = new object();
        private static SCT sct;
        public static SCT Get()
        {
            if( sct == null )
            {
                lock( locker )
                {
                    sct = new SCT();
                }
            }
            return sct;
        }
    }
}
