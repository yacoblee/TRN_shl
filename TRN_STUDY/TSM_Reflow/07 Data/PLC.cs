using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;

namespace TSM_Reflow
{
    public class PLC
    {
        private static PLC _Buffer;

        private static object _Lock = new object();

        public static PLC Get
        {
            get
            {
                if (_Buffer == null)
                {
                    lock (_Lock)
                    {
                        _Buffer = new PLC();
                    }
                }
                return _Buffer;
            }
        }

        private Dictionary<int, int> _Values = new Dictionary<int, int>();

        public event TEvent<int, int> ValueChanged;
        private void OnValueChanged(int idx, int val)
        {
            //ValueChanged?.BeginInvoke(this, idx, val, new AsyncCallback(ValueChangeCallback), null);
            ValueChanged?.Invoke(this, idx, val);
        }
        private void ValueChangeCallback(IAsyncResult ar)
        {
            try {
                var result = ar as System.Runtime.Remoting.Messaging.AsyncResult;
                var caller = result?.AsyncDelegate as TEvent<int, int>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex) {
                Debugs.Get.MMI.Error(ex);
            }
        }

        public int this[int idx]
        {
            get
            {
                if (_Values.ContainsKey(idx))
                    return _Values[idx];
                else
                    return 0x0;
            }
            set
            {
                if (_Values.ContainsKey(idx))
                {
                    _Values[idx] = value;
                    OnValueChanged(idx, value);
                }
                else
                {
                    _Values.Add(idx, value);
                    OnValueChanged(idx, value);
                }
            }
        }

        public int this[DM plc]
        {
            get
            {
                var idx = (int)plc;
                if (_Values.ContainsKey(idx))
                    return _Values[idx];
                else
                    return 0x0;
            }
            set
            {
                var idx = (int)plc;
                if (_Values.ContainsKey(idx))
                {
                    _Values[idx] = value;
                    OnValueChanged(idx, value);
                }
                else
                {
                    _Values.Add(idx, value);
                    OnValueChanged(idx, value);
                }
            }
        }

        public int Count
        {
            get
            {
                return _Values.Count;
            }
        }

        public int GetKey(int idx)
        {
            return _Values.ElementAt(idx).Key;
        }
        public void SeValue(int map, string val)
        {
            if (!_Values.ContainsKey(map))
            {
                _Values.Add(map, val.HexToInt());
            }
            _Values[map] = val.HexToInt();
        }
        public void SetValue(int map, int val)
        {
            if (!_Values.ContainsKey(map))
            {
                _Values.Add(map, val);
            }
            _Values[map] = val;
        }
        public int GetInt(int map)
        {
            if (_Values.ContainsKey(map))
                return _Values[map];
            return 0x0000;
        }
        public string GetHex(int map)
        {
            if (_Values.ContainsKey(map))
                return _Values[map].ToHex(4);
            return "0000";
        }
        public bool IsBitOn(int map, int bit)
        {
            if (_Values.ContainsKey(map))
                return _Values[map].IsBitOn(bit);
            return false;
        }
        public void SetBit(int map, int bit)
        {
            if (_Values.ContainsKey(map))
                _Values[map].SetBit(bit);
        }
        public void ResetBit(int map, int bit)
        {
            if (_Values.ContainsKey(map))
                _Values[map].ResetBit(bit);
        }

        public void SeValue(DM dm, string val)
        {
            var map = (int)dm;
            if (!_Values.ContainsKey(map))
            {
                _Values.Add(map, val.HexToInt());
            }
            _Values[map] = val.HexToInt();
        }
        public void SetValue(DM dm, int val)
        {
            var map = (int)dm;
            if (!_Values.ContainsKey(map))
            {
                _Values.Add(map, val);
            }
            _Values[map] = val;
        }
        public int GetInt(DM dm)
        {
            var map = (int)dm;
            if (_Values.ContainsKey(map))
                return _Values[map];
            return 0x0000;
        }
        public string GetHex(DM dm)
        {
            var map = (int)dm;
            if (_Values.ContainsKey(map))
                return _Values[map].ToHex(4);
            return "0000";
        }
        public bool IsBitOn(DM dm, int bit)
        {
            var map = (int)dm;
            if (_Values.ContainsKey(map))
                return _Values[map].IsBitOn(bit);
            return false;
        }
        public void SetBit(DM dm, int bit)
        {
            var map = (int)dm;
            if (_Values.ContainsKey(map))
                _Values[map].SetBit(bit);
        }
        public void ResetBit(DM dm, int bit)
        {
            var map = (int)dm;
            if (_Values.ContainsKey(map))
                _Values[map].ResetBit(bit);
        }
    }
}
