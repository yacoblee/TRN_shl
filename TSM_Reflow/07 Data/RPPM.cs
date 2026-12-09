using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using System.Runtime.Remoting.Messaging;

namespace TSM_Reflow
{
    public partial class RPPM : IRppmData
    {
        public float[] PPM { get; private set; } = new float[16];

        public void SetPPM(int idx, float value)
        {
            if (PPM[idx] != value)
            {
                PPM[idx] = value;
                OnPPM_ValueChanged(idx, value);
            }
        }

        public void GetCurrentAllData()
        {
            GetCurrentPpm();
        }

        private void GetCurrentPpm()
        {
            for (int i = 0; i < PPM?.Length; i++)
            {
                OnPPM_ValueChanged(i, PPM[i]);
            }
        }

        public event TEvent<int, float> PPM_ValueChanged;
        protected virtual void OnPPM_ValueChanged(int idx, float val)
        {
            PPM_ValueChanged?.BeginInvoke(this, idx, val, new AsyncCallback(PpmValueChangedCallback), null);
        }
        private void PpmValueChangedCallback(IAsyncResult ar)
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
        }
        //private void PPM_ValueChangedCallback(IAsyncResult ar)
        //{
        //    var result = ar as AsyncResult;
        //    var caller = result.AsyncDelegate as TEvent<int, float>;

        //    caller?.EndInvoke(ar);
        //}

        private static object locker = new object();
        private static RPPM rppm;
        public static RPPM Get()
        {
            if (rppm == null)
            {
                lock (locker)
                {
                    rppm = new RPPM();
                }
            }
            return rppm;
        }
    }
}
