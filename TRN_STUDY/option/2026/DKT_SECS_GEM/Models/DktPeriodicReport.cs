using System;

namespace DktSecsGem.Models
{
    public sealed class DktPeriodicReport
    {
        public DktPeriodicReport(ProcessSnapshot process, RtpmMonitoringSnapshot rtpm, DateTime publishedTimeUtc)
        {
            if (process == null)
                throw new ArgumentNullException("process");
            if (rtpm == null)
                throw new ArgumentNullException("rtpm");

            Process = process;
            Rtpm = rtpm;
            PublishedTimeUtc = DateTime.SpecifyKind(publishedTimeUtc, DateTimeKind.Utc);
        }

        public ProcessSnapshot Process { get; private set; }
        public RtpmMonitoringSnapshot Rtpm { get; private set; }
        public DateTime PublishedTimeUtc { get; private set; }
    }
}
