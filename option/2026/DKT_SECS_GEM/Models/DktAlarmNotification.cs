using System;

namespace DktSecsGem.Models
{
    public static class DktAlarmEncoding
    {
        /// <summary>SEMI E30 ALCD bit 7: 0x80 set, 0x00 clear.</summary>
        public static byte ToAlcd(bool isSet)
        {
            return isSet ? (byte)0x80 : (byte)0x00;
        }
    }

    public sealed class DktAlarmDefinition
    {
        public DktAlarmDefinition(int alarmId, string alarmText)
        {
            if (alarmId <= 0)
                throw new ArgumentOutOfRangeException("alarmId");
            if (string.IsNullOrWhiteSpace(alarmText))
                throw new ArgumentException("Alarm text is required.", "alarmText");

            AlarmId = alarmId;
            AlarmText = alarmText.Trim();
        }

        public int AlarmId { get; private set; }
        public string AlarmText { get; private set; }
    }

    public sealed class DktAlarmNotification
    {
        public DktAlarmNotification(DktAlarmDefinition definition, bool isSet, DateTime eventTimeUtc)
        {
            if (definition == null)
                throw new ArgumentNullException("definition");

            Definition = definition;
            IsSet = isSet;
            EventTimeUtc = NormalizeUtc(eventTimeUtc);
        }

        public DktAlarmDefinition Definition { get; private set; }
        public bool IsSet { get; private set; }
        public DateTime EventTimeUtc { get; private set; }

        private static DateTime NormalizeUtc(DateTime value)
        {
            if (value.Kind == DateTimeKind.Utc)
                return value;
            if (value.Kind == DateTimeKind.Local)
                return value.ToUniversalTime();
            return DateTime.SpecifyKind(value, DateTimeKind.Utc);
        }
    }
}
