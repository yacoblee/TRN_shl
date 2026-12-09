using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using DktSecsGem.Contract;
using DktSecsGem.Core;
using DktSecsGem.Models;
using DktSecsGem.SelfTest.Fakes;
using DktSecsGem.SelfTest.Tests;

namespace DktSecsGem.SelfTest
{
    internal sealed class SelfTestForm : Form
    {
        private readonly FakeDktBridge _bridge;
        private readonly RecordingReportSink _sink;
        private readonly PeriodicSnapshotPublisher _publisher;
        private readonly Label _statusValue;
        private readonly Label _sequenceValue;
        private readonly Label _pwiValue;
        private readonly Label _sourceValue;
        private readonly Label _timeValue;
        private readonly Label _timerValue;
        private readonly RichTextBox _log;

        public SelfTestForm()
        {
            Text = "DKT SECS/GEM Monitoring Contract Self-Test";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(960, 680);
            Size = new Size(1120, 760);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            _bridge = new FakeDktBridge();
            _sink = new RecordingReportSink();
            _publisher = new PeriodicSnapshotPublisher(_bridge, _sink);
            _publisher.Published += Publisher_Published;
            _publisher.Faulted += Publisher_Faulted;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12)
            };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(root);

            var title = new Label
            {
                AutoSize = true,
                Font = new Font(Font.FontFamily, 15F, FontStyle.Bold),
                Text = "DKT periodic contract - CEID 1100 / RPTID 1100-1103",
                Margin = new Padding(3, 3, 3, 10)
            };
            root.Controls.Add(title, 0, 0);

            var buttons = new FlowLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Top,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };
            buttons.Controls.Add(CreateButton("Run Contract Tests", RunTests));
            buttons.Controls.Add(CreateButton("Tick Once", delegate { TickOnce("manual tick"); }));
            buttons.Controls.Add(CreateButton("Same Result + Tick", CommitSameAndTick));
            buttons.Controls.Add(CreateButton("Changed Result + Tick", CommitChangedAndTick));
            buttons.Controls.Add(CreateButton("Start 60s Timer", StartTimer));
            buttons.Controls.Add(CreateButton("Stop Timer", StopTimer));
            root.Controls.Add(buttons, 0, 1);

            var state = new TableLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Top,
                ColumnCount = 6,
                RowCount = 2,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
                Margin = new Padding(0, 0, 0, 10)
            };
            for (int i = 0; i < 6; i++)
                state.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16.666F));

            AddHeader(state, "STATUS", 0);
            AddHeader(state, "RESULT_SEQ", 1);
            AddHeader(state, "WORST / MAX |PWI|", 2);
            AddHeader(state, "SOURCE", 3);
            AddHeader(state, "RESULT TIME (UTC)", 4);
            AddHeader(state, "TIMER", 5);

            _statusValue = AddValue(state, 0);
            _sequenceValue = AddValue(state, 1);
            _pwiValue = AddValue(state, 2);
            _sourceValue = AddValue(state, 3);
            _timeValue = AddValue(state, 4);
            _timerValue = AddValue(state, 5);
            root.Controls.Add(state, 0, 2);

            _log = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(25, 28, 32),
                ForeColor = Color.Gainsboro,
                Font = new Font("Consolas", 9F),
                WordWrap = false
            };
            root.Controls.Add(_log, 0, 3);

            Shown += delegate
            {
                RunTests(null, EventArgs.Empty);
                TickOnce("initial fake-data tick");
            };
            FormClosed += delegate { _publisher.Dispose(); };
            UpdateTimerLabel();
        }

        private Button CreateButton(string text, EventHandler click)
        {
            var button = new Button
            {
                AutoSize = true,
                Text = text,
                Padding = new Padding(8, 3, 8, 3),
                Margin = new Padding(0, 0, 8, 6)
            };
            button.Click += click;
            return button;
        }

        private static void AddHeader(TableLayoutPanel panel, string text, int column)
        {
            panel.Controls.Add(new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                Text = text,
                BackColor = Color.FromArgb(224, 230, 237),
                Padding = new Padding(4),
                Margin = Padding.Empty
            }, column, 0);
        }

        private static Label AddValue(TableLayoutPanel panel, int column)
        {
            var label = new Label
            {
                AutoSize = false,
                Dock = DockStyle.Fill,
                Height = 52,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Padding(4),
                Margin = Padding.Empty
            };
            panel.Controls.Add(label, column, 1);
            return label;
        }

        private void RunTests(object sender, EventArgs e)
        {
            var result = ContractTestSuite.RunAll();
            AppendLog(result.Passed ? "ALL CONTRACT TESTS PASSED" : "CONTRACT TEST FAILURE");
            for (int i = 0; i < result.Lines.Count; i++)
                AppendLog(result.Lines[i]);
        }

        private void CommitSameAndTick(object sender, EventArgs e)
        {
            var before = _sink.LastReport == null ? 1U : _sink.LastReport.Rtpm.ResultSequence;
            var after = _bridge.CommitSame();
            AppendLog(string.Format(
                CultureInfo.InvariantCulture,
                "same result committed: seq {0} -> {1} ({2})",
                before,
                after,
                before == after ? "STABLE" : "UNEXPECTED CHANGE"));
            TickOnce("same-result tick");
        }

        private void CommitChangedAndTick(object sender, EventArgs e)
        {
            var before = _sink.LastReport == null ? 1U : _sink.LastReport.Rtpm.ResultSequence;
            var after = _bridge.CommitChangedSpecOut();
            AppendLog(string.Format(
                CultureInfo.InvariantCulture,
                "changed result committed: seq {0} -> {1} ({2})",
                before,
                after,
                after != before ? "INCREMENTED" : "UNEXPECTED STABLE"));
            TickOnce("changed-result tick");
        }

        private void StartTimer(object sender, EventArgs e)
        {
            _publisher.Start();
            UpdateTimerLabel();
            AppendLog("60-second timer started (first automatic report after 60 seconds)");
        }

        private void StopTimer(object sender, EventArgs e)
        {
            _publisher.Stop();
            UpdateTimerLabel();
            AppendLog("60-second timer stopped");
        }

        private void TickOnce(string reason)
        {
            try
            {
                var report = _publisher.TickOnce();
                AppendLog(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0}: CEID 1100, 17 zones, seq={1}, status={2}, publishCount={3}",
                    reason,
                    report.Rtpm.ResultSequence,
                    StatusText(report.Rtpm.Status),
                    _sink.PublishCount));
            }
            catch (Exception ex)
            {
                AppendLog("tick failed: " + ex);
            }
        }

        private void Publisher_Published(object sender, DktPeriodicReportEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<object, DktPeriodicReportEventArgs>(Publisher_Published), sender, e);
                return;
            }

            Display(e.Report.Rtpm);
        }

        private void Publisher_Faulted(object sender, DktPublisherFaultEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<object, DktPublisherFaultEventArgs>(Publisher_Faulted), sender, e);
                return;
            }
            AppendLog("timer fault: " + e.Exception);
        }

        private void Display(RtpmMonitoringSnapshot result)
        {
            _statusValue.Text = StatusText(result.Status);
            _sequenceValue.Text = result.ResultSequence.ToString(CultureInfo.InvariantCulture);
            _pwiValue.Text = string.Format(CultureInfo.InvariantCulture, "{0:0.00} / |{1:0.00}|", result.MaximumSignedPwi, Math.Abs(result.MaximumSignedPwi));
            _sourceValue.Text = string.Format(CultureInfo.InvariantCulture, "Sensor {0} / CH {1} / TC {2}", result.Sensors.Count, result.GetChRows(RtpmMetricCode.PreheatSlope).Count, result.GetTcRows(RtpmMetricCode.PreheatSlope).Count);
            _timeValue.Text = result.ResultTimeUtc.ToString("yyyy-MM-dd\nHH:mm:ss.fff", CultureInfo.InvariantCulture);

            if (result.Status == RtpmResultStatus.SpecOut)
            {
                _statusValue.BackColor = Color.Firebrick;
                _statusValue.ForeColor = Color.White;
            }
            else if (result.Status == RtpmResultStatus.SpecIn)
            {
                _statusValue.BackColor = Color.SeaGreen;
                _statusValue.ForeColor = Color.White;
            }
            else
            {
                _statusValue.BackColor = Color.Goldenrod;
                _statusValue.ForeColor = Color.Black;
            }
        }

        private void UpdateTimerLabel()
        {
            _timerValue.Text = _publisher.IsRunning ? "RUNNING / 60s" : "STOPPED / 60s";
            _timerValue.BackColor = _publisher.IsRunning ? Color.LightGreen : SystemColors.Control;
        }

        private void AppendLog(string value)
        {
            _log.AppendText(DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + "  " + value + Environment.NewLine);
            _log.SelectionStart = _log.TextLength;
            _log.ScrollToCaret();
        }

        private static string StatusText(RtpmResultStatus status)
        {
            switch (status)
            {
                case RtpmResultStatus.SpecIn: return "SPEC_IN (1)";
                case RtpmResultStatus.SpecOut: return "SPEC_OUT (2)";
                default: return "READY (0)";
            }
        }
    }
}
