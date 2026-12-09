using System;
using System.Text;
using DktSecsGem.Core;
using DktSecsGem.Models;
using DktSecsGem.Serialization;

namespace DktSecsGem.SelfTest.Fakes
{
    internal sealed class RecordingReportSink : IDktPeriodicReportSink, IDktImmediateReportSink
    {
        private readonly object _sync = new object();
        private readonly DktObjectSerializer _serializer = new DktObjectSerializer();

        public RecordingReportSink()
        {
            PublishResult = true;
        }

        public DktPeriodicReport LastReport { get; private set; }
        public string LastObjectTrace { get; private set; }
        public int PublishCount { get; private set; }
        public bool PublishResult { get; set; }
        public int EquipmentStateChangedCount { get; private set; }
        public int AlarmSetClearCount { get; private set; }
        public ProcessSnapshot LastImmediateProcess { get; private set; }
        public DktAlarmNotification LastAlarm { get; private set; }

        public bool Publish(DktPeriodicReport report)
        {
            if (report == null)
                throw new ArgumentNullException("report");

            var writer = new RecordingObjectWriter();
            _serializer.WriteRtpmObjects(writer, report.Rtpm);
            writer.AssertBalanced();

            var trace = new StringBuilder();
            for (int i = 0; i < writer.Operations.Count; i++)
                trace.AppendLine(writer.Operations[i]);

            lock (_sync)
            {
                LastReport = report;
                LastObjectTrace = trace.ToString();
                PublishCount++;
            }
            return PublishResult;
        }

        public bool PublishEquipmentStateChanged(ProcessSnapshot process)
        {
            if (process == null)
                throw new ArgumentNullException("process");
            lock (_sync)
            {
                LastImmediateProcess = process;
                EquipmentStateChangedCount++;
            }
            return true;
        }

        public bool PublishAlarmSetClear(ProcessSnapshot process, DktAlarmNotification alarm)
        {
            if (process == null)
                throw new ArgumentNullException("process");
            if (alarm == null)
                throw new ArgumentNullException("alarm");
            lock (_sync)
            {
                LastImmediateProcess = process;
                LastAlarm = alarm;
                AlarmSetClearCount++;
            }
            return true;
        }
    }
}
