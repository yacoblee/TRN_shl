namespace DktSecsGem.Models
{
    public enum DktDataQuality : byte
    {
        Good = 0,
        Partial = 1,
        Stale = 2,
        Invalid = 3
    }

    public enum DktEquipmentState : byte
    {
        Down = 1,
        Idle = 2,
        Run = 4
    }
}
