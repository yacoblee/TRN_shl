namespace DktSecsGem.Serialization
{
    /// <summary>
    /// Minimal typed SECS item surface used by DKT OBJECT payloads. A recording
    /// implementation can test the complete contract without loading EZGem native code.
    /// </summary>
    public interface IObjectWriter
    {
        void BeginObject(int svid);
        void OpenList(int svid);
        void CloseList(int svid);
        void AddAscii(int svid, string value);
        void AddBoolean(int svid, bool value);
        void AddFloat4(int svid, float value);
        void AddUnsigned1(int svid, byte value);
        void AddUnsigned2(int svid, ushort value);
        void AddUnsigned4(int svid, uint value);
    }
}
