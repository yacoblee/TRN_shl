namespace TsmReference
{
    /// <summary>
    /// Read-only MMI alarm information exposed to optional integrations.
    /// </summary>
    public sealed class AlarmSnapshot
    {
        public int ID { get; set; }

        public string Title { get; set; }

        public ALARM_LEVEL Level { get; set; }

        public bool IsActive { get; set; }
    }
}
