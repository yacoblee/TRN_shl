using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaTechwin
{
    public class EVENT
    {
        string _ev_type;
        string _barcode;
        int _pcb_icnt;
        int _pcb_ocnt;
        int _laneID;

        /// <summary>
        /// 투입/배출 코드.
        /// </summary>
        public string EV_TYPE {
            get {
                return _ev_type;
            }

            set {
                _ev_type = value;
            }
        }

        /// <summary>
        /// 바코드 정보.
        /// </summary>
        public string BARCODE {
            get {
                return _barcode;
            }

            set {
                _barcode = value;
            }
        }

        /// <summary>
        /// PCB 투입 수량.
        /// </summary>
        public int PCB_ICNT {
            get {
                return _pcb_icnt;
            }

            set {
                _pcb_icnt = value;
            }
        }

        /// <summary>
        /// PCB 배출 수량.
        /// </summary>
        public int PCB_OCNT {
            get {
                return _pcb_ocnt;
            }

            set {
                _pcb_ocnt = value;
            }
        }

        public int LaneID {
            get { return _laneID; }
            set { _laneID = value; }
        }

        /// <summary>
        /// 초기화.
        /// </summary>
        public EVENT()
        {
            _ev_type = "I";
            _barcode = string.Empty;
            _pcb_icnt = 0;
            _pcb_ocnt = 0;
            _laneID = 0;
        }
    }
}
