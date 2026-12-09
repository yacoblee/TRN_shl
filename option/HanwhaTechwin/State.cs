using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HanwhaTechwin
{
    public class STATE
    {
        string _user_lv;
        string _user_id;
        string _job_name;
        string _barcode;
        string _eq_mode;
        bool _eq_state;
        float _cur_power;
        float _acc_power;
        float _cur_flow;
        float _acc_flow;
        string _air_type;
        string _air_unit;
        int _air_pv;
        int _air_sv;
        int _pcb_icnt;
        int _pcb_ocnt;
        int _lamp;

        string _bms_unit;
        string _cvs_unit;

        int _entrNo;
        int _heatNo;
        int _coolNo;

        string[] _bms_name = new string[5];
        string[] _cvs_name = new string[2];
        string[] _cvw_name = new string[2];

        List<float> _tmp_sv = new List<float>(32);
        List<float> _tmp_pv = new List<float>(32);
        List<float> _bms_sv = new List<float>(5);
        List<float> _bms_pv = new List<float>(5);
        List<float> _cvs_sv = new List<float>(2);
        List<float> _cvs_pv = new List<float>(2);
        List<float> _cvw_sv = new List<float>(2);
        List<float> _cvw_pv = new List<float>(2);

        int _laneId = 0;

        bool _savingMode = false;

        public string UserLv
        {
            get
            {
                return _user_lv;
            }

            set
            {
                _user_lv = value;
            }
        }

        public string UserID
        {
            get
            {
                return _user_id;
            }

            set
            {
                _user_id = value;
            }
        }

        public string JobName
        {
            get
            {
                return _job_name;
            }

            set
            {
                _job_name = value;
            }
        }

        public string Barcode
        {
            get
            {
                return _barcode;
            }

            set
            {
                _barcode = value;
            }
        }

        public string EqMode
        {
            get
            {
                return _eq_mode;
            }

            set
            {
                _eq_mode = value;
            }
        }

        public float CurPower
        {
            get
            {
                return _cur_power;
            }

            set
            {
                _cur_power = value;
            }
        }

        public float AccPower
        {
            get
            {
                return _acc_power;
            }

            set
            {
                _acc_power = value;
            }
        }

        public float CurFlow
        {
            get
            {
                return _cur_flow;
            }

            set
            {
                _cur_flow = value;
            }
        }

        public float AccFlow
        {
            get
            {
                return _acc_flow;
            }

            set
            {
                _acc_flow = value;
            }
        }

        public string AirType
        {
            get
            {
                return _air_type;
            }

            set
            {
                _air_type = value;
            }
        }

        public string AirUnit
        {
            get
            {
                return _air_unit;
            }

            set
            {
                _air_unit = value;
            }
        }

        public int AirPV
        {
            get
            {
                return _air_pv;
            }

            set
            {
                _air_pv = value;
            }
        }

        public int AirSV
        {
            get
            {
                return _air_sv;
            }

            set
            {
                _air_sv = value;
            }
        }

        public int Pcb_ICNT
        {
            get
            {
                return _pcb_icnt;
            }

            set
            {
                _pcb_icnt = value;
            }
        }

        public int Pcb_OCNT
        {
            get
            {
                return _pcb_ocnt;
            }

            set
            {
                _pcb_ocnt = value;
            }
        }

        public bool EqState
        {
            get
            {
                return _eq_state;
            }

            set
            {
                _eq_state = value;
            }
        }

        public int Lamp
        {
            get
            {
                return _lamp;
            }

            set
            {
                _lamp = value;
            }
        }

        public string BmsUnit
        {
            get
            {
                return _bms_unit;
            }

            set
            {
                _bms_unit = value;
            }
        }

        public string CvsUnit
        {
            get
            {
                return _cvs_unit;
            }

            set
            {
                _cvs_unit = value;
            }
        }

        public int EntrNo
        {
            get
            {
                return _entrNo;
            }
            set
            {
                _entrNo = value;
            }
        }

        public int HeatNo
        {
            get
            {
                return _heatNo;
            }
            set
            {
                _heatNo = value;
            }
        }

        public int CoolNo
        {
            get
            {
                return _coolNo;
            }
            set
            {
                _coolNo = value;
            }
        }

        public string[] BmsName
        {
            get
            {
                return _bms_name;
            }
            set
            {
                _bms_name = value;
            }
        }

        public string[] CvsName
        {
            get { return _cvs_name; }
            set { _cvs_name = value; }
        }

        public string[] CvwName
        {
            get { return _cvw_name; }
            set { _cvw_name = value; }
        }

        public List<float> TmpSV
        {
            get
            {
                return _tmp_sv;
            }

            set
            {
                _tmp_sv = value;
            }
        }

        public List<float> BmsSV
        {
            get
            {
                return _bms_sv;
            }

            set
            {
                _bms_sv = value;
            }
        }

        public List<float> CvsSV
        {
            get
            {
                return _cvs_sv;
            }

            set
            {
                _cvs_sv = value;
            }
        }

        public List<float> CvwSV
        {
            get
            {
                return _cvw_sv;
            }

            set
            {
                _cvw_sv = value;
            }
        }

        public List<float> TmpPV
        {
            get
            {
                return _tmp_pv;
            }

            set
            {
                _tmp_pv = value;
            }
        }

        public List<float> BmsPV
        {
            get
            {
                return _bms_pv;
            }

            set
            {
                _bms_pv = value;
            }
        }

        public List<float> CvsPV
        {
            get
            {
                return _cvs_pv;
            }

            set
            {
                _cvs_pv = value;
            }
        }

        public List<float> CvwPV
        {
            get
            {
                return _cvw_pv;
            }

            set
            {
                _cvw_pv = value;
            }
        }

        public int LANEID
        {
            get { return _laneId; }
            set { _laneId = value; }
        }

        public bool SavingMode
        {
            get { return _savingMode; }
            set { _savingMode = value; }
        }

    }
}
