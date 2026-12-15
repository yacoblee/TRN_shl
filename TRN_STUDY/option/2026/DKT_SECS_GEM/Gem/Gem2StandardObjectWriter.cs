using System;
using DktSecsGem.Serialization;
using EZGemPlusCS;

namespace DktSecsGem.Gem
{
    /// <summary>Thin adapter over the native OBJECT builder exposed by GEM2_STANDARD.</summary>
    public sealed class Gem2StandardObjectWriter : IObjectWriter, IDisposable
    {
        private CEZGemPlusLib _gem;

        public Gem2StandardObjectWriter(CEZGemPlusLib gem)
        {
            if (gem == null)
                throw new ArgumentNullException("gem");
            _gem = gem;
        }

        public void BeginObject(int svid) { Check(_gem.CloseMsg(svid), "begin OBJECT", svid); }
        public void OpenList(int svid) { Check(_gem.OpenListItem(svid), "open OBJECT list", svid); }
        public void CloseList(int svid) { Check(_gem.CloseListItem(svid), "close OBJECT list", svid); }
        public void AddAscii(int svid, string value) { Check(_gem.AddAsciiItem(svid, value ?? string.Empty), "write A OBJECT item", svid); }
        public void AddBoolean(int svid, bool value) { Check(_gem.AddBoolItem(svid, value), "write BOOLEAN OBJECT item", svid); }
        public void AddFloat4(int svid, float value) { Check(_gem.AddF4Item(svid, value), "write F4 OBJECT item", svid); }
        public void AddUnsigned1(int svid, byte value) { Check(_gem.AddU1Item(svid, value), "write U1 OBJECT item", svid); }
        public void AddUnsigned2(int svid, ushort value) { Check(_gem.AddU2Item(svid, value), "write U2 OBJECT item", svid); }
        public void AddUnsigned4(int svid, uint value) { Check(_gem.AddU4Item(svid, value), "write U4 OBJECT item", svid); }

        public void Dispose()
        {
            _gem = null;
        }

        private static void Check(int result, string operation, int svid)
        {
            if (result != 0)
                throw new InvalidOperationException(
                    "DKT SVID " + svid + " " + operation + " failed with code " + result + ".");
        }
    }
}
