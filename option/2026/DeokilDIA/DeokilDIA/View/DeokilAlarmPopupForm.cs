using DeokilDIA.Lib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace DeokilDIA.View
{
    public sealed class DeokilAlarmNotification
    {
        public string ErrorCode { get; private set; }
        public string Message { get; private set; }
        public DateTime OccurredAt { get; private set; }

        internal string DuplicateKey
        {
            get
            {
                return string.Format("{0}\u001f{1}",
                    (ErrorCode ?? "").Trim().ToUpperInvariant(),
                    (Message ?? "").Trim());
            }
        }

        public DeokilAlarmNotification(string errorCode, string message, DateTime occurredAt)
        {
            ErrorCode = string.IsNullOrWhiteSpace(errorCode) ? DeokilAlarmInfo.None.ToString() : errorCode.Trim();
            Message = string.IsNullOrWhiteSpace(message) ? "No error details available." : message.Trim();
            OccurredAt = occurredAt;
        }
    }

    /// <summary>
    /// Modeless operator alarm window. Queueing, duplicate suppression, and UI-thread marshaling
    /// are handled by <see cref="DeokilAlarmPopupManager"/>.
    /// </summary>
    public sealed class DeokilAlarmPopupForm : Form
    {
        public DeokilAlarmNotification Notification { get; private set; }

        public DeokilAlarmPopupForm(DeokilAlarmNotification notification)
        {
            if (notification == null) { throw new ArgumentNullException(nameof(notification)); }
            Notification = notification;
            InitializeForm();
        }

        private void InitializeForm()
        {
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(580, 330);
            ControlBox = true;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DeokilAlarmPopupForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Deokil Interface Alarm";
            TopMost = true;

            var root = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(18),
                RowCount = 4
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            Controls.Add(root);

            root.Controls.Add(CreateTitleArea(), 0, 0);
            root.Controls.Add(CreateMetadataArea(), 0, 1);
            root.Controls.Add(CreateMessageArea(), 0, 2);
            root.Controls.Add(CreateButtonArea(), 0, 3);
        }

        private Control CreateTitleArea()
        {
            var panel = new Panel { BackColor = Color.FromArgb(178, 34, 34), Dock = DockStyle.Fill };
            var icon = new PictureBox
            {
                Image = SystemIcons.Error.ToBitmap(),
                Location = new Point(14, 13),
                Size = new Size(36, 36),
                SizeMode = PictureBoxSizeMode.CenterImage
            };
            panel.Controls.Add(icon);
            panel.Controls.Add(new Label
            {
                AutoSize = true,
                Font = new Font(Font.FontFamily, 15F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(60, 15),
                Text = "Equipment interface error"
            });
            return panel;
        }

        private Control CreateMetadataArea()
        {
            var layout = new TableLayoutPanel { ColumnCount = 4, Dock = DockStyle.Fill };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 74F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 74F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layout.Controls.Add(CreateCaption("Error Code"), 0, 0);
            layout.Controls.Add(CreateValue(Notification.ErrorCode), 1, 0);
            layout.Controls.Add(CreateCaption("Time"), 2, 0);
            layout.Controls.Add(CreateValue(Notification.OccurredAt.ToString("yyyy-MM-dd HH:mm:ss")), 3, 0);
            return layout;
        }

        private Control CreateMessageArea()
        {
            var layout = new TableLayoutPanel { ColumnCount = 1, Dock = DockStyle.Fill, RowCount = 2 };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.Controls.Add(CreateCaption("Error Message"), 0, 0);
            layout.Controls.Add(new TextBox
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Text = Notification.Message
            }, 0, 1);
            return layout;
        }

        private Control CreateButtonArea()
        {
            var layout = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Fill };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            layout.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.DimGray,
                Text = "Check the equipment, scanner and MES connection.",
                TextAlign = ContentAlignment.MiddleLeft
            }, 0, 0);

            var acknowledge = new Button
            {
                DialogResult = DialogResult.OK,
                Dock = DockStyle.Fill,
                Font = new Font(Font, FontStyle.Bold),
                Margin = new Padding(8),
                Name = "btnAcknowledge",
                Text = "OK"
            };
            acknowledge.Click += delegate { Close(); };
            AcceptButton = acknowledge;
            CancelButton = acknowledge;
            layout.Controls.Add(acknowledge, 1, 0);
            return layout;
        }

        private static Label CreateCaption(string text)
        {
            return new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 64, 64),
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private static Label CreateValue(string text)
        {
            return new Label
            {
                AutoEllipsis = true,
                Dock = DockStyle.Fill,
                Text = text ?? "",
                TextAlign = ContentAlignment.MiddleLeft
            };
        }
    }

    /// <summary>
    /// Displays unique alarms sequentially without blocking the TCP callback. All window work is
    /// marshaled onto the owner control's UI thread.
    /// </summary>
    public sealed class DeokilAlarmPopupManager : IDisposable
    {
        private readonly Control _owner;
        private readonly int _uiThreadId;
        private readonly SynchronizationContext _uiContext;
        private readonly object _lifecycleLock = new object();
        private readonly Queue<DeokilAlarmNotification> _pending = new Queue<DeokilAlarmNotification>();
        private readonly HashSet<string> _activeKeys = new HashSet<string>(StringComparer.Ordinal);
        private readonly Dictionary<string, DateTime> _lastAcknowledgedUtc =
            new Dictionary<string, DateTime>(StringComparer.Ordinal);

        private DeokilAlarmPopupForm _activePopup;
        private bool _disposeRequested;

        public TimeSpan DuplicateSuppressionInterval { get; private set; }

        public DeokilAlarmPopupManager(Control owner)
            : this(owner, TimeSpan.FromSeconds(30))
        {
        }

        public DeokilAlarmPopupManager(Control owner, TimeSpan duplicateSuppressionInterval)
        {
            if (owner == null) { throw new ArgumentNullException(nameof(owner)); }
            if (duplicateSuppressionInterval < TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(nameof(duplicateSuppressionInterval));
            }

            _owner = owner;
            _uiThreadId = Thread.CurrentThread.ManagedThreadId;
            _uiContext = SynchronizationContext.Current;
            DuplicateSuppressionInterval = duplicateSuppressionInterval;
        }

        public void ShowAlarm(DeokilAlarm alarm)
        {
            if (alarm == null) { return; }
            ShowAlarm(alarm.AlarmInfo.ToString(), alarm.Message, DateTime.Now);
        }

        public void ShowAlarm(string errorCode, string message, DateTime occurredAt)
        {
            lock (_lifecycleLock)
            {
                if (_disposeRequested) { return; }
            }

            var notification = new DeokilAlarmNotification(errorCode, message, occurredAt);
            PostToUi(delegate { EnqueueOnUi(notification); });
        }

        private void EnqueueOnUi(DeokilAlarmNotification notification)
        {
            if (IsDisposeRequested() || notification == null) { return; }

            string key = notification.DuplicateKey;
            if (_activeKeys.Contains(key)) { return; }

            DateTime lastAcknowledged;
            if (_lastAcknowledgedUtc.TryGetValue(key, out lastAcknowledged) &&
                DateTime.UtcNow - lastAcknowledged < DuplicateSuppressionInterval)
            {
                return;
            }

            _activeKeys.Add(key);
            _pending.Enqueue(notification);
            ShowNextOnUi();
        }

        private void ShowNextOnUi()
        {
            if (IsDisposeRequested() || _activePopup != null || _pending.Count == 0) { return; }

            DeokilAlarmNotification notification = _pending.Dequeue();
            var popup = new DeokilAlarmPopupForm(notification);
            _activePopup = popup;
            popup.FormClosed += ActivePopupClosed;

            Form ownerForm = _owner as Form ?? _owner.FindForm();
            if (ownerForm != null && !ownerForm.IsDisposed)
            {
                popup.Show(ownerForm);
            }
            else
            {
                popup.StartPosition = FormStartPosition.CenterScreen;
                popup.Show();
            }
            popup.Activate();
        }

        private void ActivePopupClosed(object sender, FormClosedEventArgs e)
        {
            var popup = sender as DeokilAlarmPopupForm;
            if (popup == null) { return; }

            popup.FormClosed -= ActivePopupClosed;
            string key = popup.Notification.DuplicateKey;
            _activeKeys.Remove(key);
            _lastAcknowledgedUtc[key] = DateTime.UtcNow;

            if (ReferenceEquals(_activePopup, popup))
            {
                _activePopup = null;
            }
            popup.Dispose();
            RemoveExpiredAcknowledgements();

            if (!IsDisposeRequested()) { ShowNextOnUi(); }
        }

        private void RemoveExpiredAcknowledgements()
        {
            DateTime cutoff = DateTime.UtcNow - DuplicateSuppressionInterval;
            var expired = new List<string>();
            foreach (KeyValuePair<string, DateTime> item in _lastAcknowledgedUtc)
            {
                if (item.Value <= cutoff) { expired.Add(item.Key); }
            }
            foreach (string key in expired) { _lastAcknowledgedUtc.Remove(key); }
        }

        private void PostToUi(Action action)
        {
            if (action == null || IsDisposeRequested()) { return; }

            try
            {
                if (Thread.CurrentThread.ManagedThreadId == _uiThreadId)
                {
                    action();
                }
                else if (_owner.IsHandleCreated && !_owner.IsDisposed && !_owner.Disposing)
                {
                    _owner.BeginInvoke(action);
                }
                else if (_uiContext != null)
                {
                    _uiContext.Post(delegate { action(); }, null);
                }
            }
            catch (ObjectDisposedException)
            {
                // The owner is shutting down. Alarm logging and PLC handling remain independent.
            }
            catch (InvalidOperationException)
            {
                // The owner is shutting down. Alarm logging and PLC handling remain independent.
            }
        }

        private bool IsDisposeRequested()
        {
            lock (_lifecycleLock) { return _disposeRequested; }
        }

        public void Dispose()
        {
            lock (_lifecycleLock)
            {
                if (_disposeRequested) { return; }
                _disposeRequested = true;
            }

            Action disposeOnUi = delegate
            {
                _pending.Clear();
                _activeKeys.Clear();
                _lastAcknowledgedUtc.Clear();
                if (_activePopup != null)
                {
                    DeokilAlarmPopupForm popup = _activePopup;
                    _activePopup = null;
                    popup.FormClosed -= ActivePopupClosed;
                    popup.Close();
                    popup.Dispose();
                }
            };

            try
            {
                if (Thread.CurrentThread.ManagedThreadId == _uiThreadId)
                {
                    disposeOnUi();
                }
                else if (_owner.IsHandleCreated && !_owner.IsDisposed && !_owner.Disposing)
                {
                    _owner.BeginInvoke(disposeOnUi);
                }
                else if (_uiContext != null)
                {
                    _uiContext.Post(delegate { disposeOnUi(); }, null);
                }
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
        }
    }
}
