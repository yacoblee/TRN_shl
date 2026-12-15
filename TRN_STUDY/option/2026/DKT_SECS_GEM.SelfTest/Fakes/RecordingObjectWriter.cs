using System;
using System.Collections.Generic;
using System.Globalization;
using DktSecsGem.Serialization;

namespace DktSecsGem.SelfTest.Fakes
{
    internal sealed class RecordingObjectWriter : IObjectWriter
    {
        private readonly List<string> _operations = new List<string>();
        private readonly Dictionary<int, int> _depthBySvid = new Dictionary<int, int>();
        private readonly Dictionary<int, int> _rootItemCountBySvid = new Dictionary<int, int>();

        public IList<string> Operations { get { return _operations.AsReadOnly(); } }

        public void BeginObject(int svid)
        {
            if (GetDepth(svid) != 0)
                throw new InvalidOperationException("Cannot begin an OBJECT with open lists: " + svid);
            _operations.Add("BEGIN " + svid.ToString(CultureInfo.InvariantCulture));
            _rootItemCountBySvid[svid] = 0;
        }

        public void OpenList(int svid)
        {
            var depth = GetDepth(svid);
            if (depth == 1)
                IncrementRootItemCount(svid);
            _depthBySvid[svid] = depth + 1;
            _operations.Add("L+ " + svid.ToString(CultureInfo.InvariantCulture));
        }

        public void CloseList(int svid)
        {
            var depth = GetDepth(svid);
            if (depth <= 0)
                throw new InvalidOperationException("Unbalanced OBJECT list close: " + svid);
            _depthBySvid[svid] = depth - 1;
            _operations.Add("L- " + svid.ToString(CultureInfo.InvariantCulture));
        }

        public void AddAscii(int svid, string value) { Add(svid, "A", value ?? string.Empty); }
        public void AddBoolean(int svid, bool value) { Add(svid, "BOOL", value ? "1" : "0"); }
        public void AddFloat4(int svid, float value) { Add(svid, "F4", value.ToString("R", CultureInfo.InvariantCulture)); }
        public void AddUnsigned1(int svid, byte value) { Add(svid, "U1", value.ToString(CultureInfo.InvariantCulture)); }
        public void AddUnsigned2(int svid, ushort value) { Add(svid, "U2", value.ToString(CultureInfo.InvariantCulture)); }
        public void AddUnsigned4(int svid, uint value) { Add(svid, "U4", value.ToString(CultureInfo.InvariantCulture)); }

        public void AssertBalanced()
        {
            foreach (var item in _depthBySvid)
            {
                if (item.Value != 0)
                    throw new InvalidOperationException("OBJECT " + item.Key + " has list depth " + item.Value + ".");
            }
        }

        public int CountExact(string operation)
        {
            int count = 0;
            for (int i = 0; i < _operations.Count; i++)
            {
                if (string.Equals(_operations[i], operation, StringComparison.Ordinal))
                    count++;
            }
            return count;
        }

        public int GetRootItemCount(int svid)
        {
            int count;
            return _rootItemCountBySvid.TryGetValue(svid, out count) ? count : 0;
        }

        private void Add(int svid, string format, string value)
        {
            if (GetDepth(svid) <= 0)
                throw new InvalidOperationException("A typed item requires an open OBJECT list: " + svid);
            if (GetDepth(svid) == 1)
                IncrementRootItemCount(svid);
            _operations.Add(format + " " + svid.ToString(CultureInfo.InvariantCulture) + " " + value);
        }

        private void IncrementRootItemCount(int svid)
        {
            int count;
            _rootItemCountBySvid.TryGetValue(svid, out count);
            _rootItemCountBySvid[svid] = count + 1;
        }

        private int GetDepth(int svid)
        {
            int depth;
            return _depthBySvid.TryGetValue(svid, out depth) ? depth : 0;
        }
    }
}
