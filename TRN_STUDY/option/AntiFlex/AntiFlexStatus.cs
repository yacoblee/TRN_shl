using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Option.AntiFlex {
    public class AntiFlexStatus {
        private static AntiFlexStatus _Status;
        static object _Locker = new object();

        public static AntiFlexStatus Get() {
            if (_Status == null )
            {
                lock( _Locker )
                {
                    _Status = new AntiFlexStatus();
                }
            }

            return _Status;
        }

        // ==================================================

        public int D6018 { get; set; }

        public int D6012 { get; set; }

        public int D6016 { get; set; }

        public int D6180 { get; set; }

        public int D6188 { get; set; }

        public int D6196 { get; set; }

        public int D6010 { get; set; }

        public int D6014 { get; set; }

    }
}
