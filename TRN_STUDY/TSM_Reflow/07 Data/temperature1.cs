using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TSM_Reflow.Data
{
    public class Temperature1
    {
        private static object _Locker = new object();
        private static Temperature1 tmp;
        //private Temperature1() { }
        
        public static Temperature1 Get() {
            if (tmp == null) {
                lock(_Locker)
                    tmp = new Temperature1();
            }
            return tmp;
        }

        //--------------------------------------------------

        float[] pvs;
        int[] svs;
        int loLimit;
        int upLimit;
        int loWarning;
        int upWarning;

        public float[] PVs {
            get {
                return pvs;
            }
            set {
                pvs = value;
            }
        }
        public int[] SVs {
            get {
                return svs;
            }
            set {
                svs = value;
            }
        }
        public int LoError {
            get {
                return loLimit;
            }
            set {
                loLimit = value;
            }
        }
        public int UpError {
            get {
                return upLimit;
            }
            set {
                upLimit = value;
            }
        }
        public int UpWarning {
            get {
                return upWarning;
            }
            set {
                upWarning = value;
            }
        }
        public int LoWarning {
            get {
                return loWarning;
            }
            set {
                loWarning = value;
            }
        }
    }
}
