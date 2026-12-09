//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;

//namespace TSM_Reflow.Data
//{
//    public class Temperature2
//    {
//        private static object _Locker = new object();
//        private static Temperature2 tmp2;

//        public static Temperature2 Get()
//        {
//            if( tmp2 == null ) {
//                lock( _Locker )
//                    tmp2 = new Temperature2();
//            }

//            return tmp2;
//        }

//        Temperature1 tmp1 = Data.Temperature1.Get();
//        int[] loLimit;
//        int[] upLimit;
//        int[] loWarning;
//        int[] upWarning;

//        //private Temperature2() { }


//        public float[] PVs
//        {
//            get {
//                return tmp1.PVs;
//            }
//            set {
//                tmp1.PVs = value;
//            }
//        }
//        public int[] SVs
//        {
//            get {
//                return tmp1.SVs;
//            }
//            set {
//                tmp1.SVs = value;
//            }
//        }
//        public int[] LoLimit
//        {
//            get {
//                return loLimit;
//            }
//            set {
//                loLimit = value;
//            }
//        }
//        public int[] UpLimit
//        {
//            get {
//                return upLimit;
//            }
//            set {
//                upLimit = value;
//            }
//        }
//        public int[] UpWarning
//        {
//            get {
//                return upWarning;
//            }
//            set {
//                upWarning = value;
//            }
//        }
//        public int[] LoWarning
//        {
//            get {
//                return loWarning;
//            }
//            set {
//                loWarning = value;
//            }
//        }
//    }
//}
