using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MovingPsa.Model;

namespace MovingPsa.View
{
    public partial class MovingPsaLogView : Form
    {
        private const int ColumnCount = 11;

        private readonly List<ListViewItem> _items = new List<ListViewItem>();
        private readonly Func<string, string> _textProvider;
        private readonly string _defaultLogDirectory;
        private string _filePath = string.Empty;
        private bool _viewingFile;

        public MovingPsaLogView(IEnumerable<MovingPsaLogRecord> records)
            : this(records, null, null)
        {
        }

        public MovingPsaLogView(
            IEnumerable<MovingPsaLogRecord> records,
            Func<string, string> textProvider,
            string defaultLogDirectory)
        {
            _textProvider = textProvider;
            _defaultLogDirectory = defaultLogDirectory ?? string.Empty;
            InitializeComponent();
            ApplyLanguage();
            InitializeLogColumns();
            LoadRecords(records);
        }

        private string T(string key, string fallback)
        {
            return MovingPsaText.Get(_textProvider, key, fallback);
        }

        private void ApplyLanguage()
        {
            Text = T("MPSA_LOG_TITLE", "(M)PSA Log");
            MenuFile.Text = T("MPSA_MENU_FILE", "File(&F)");
            MenuOpen.Text = T("MPSA_MENU_OPEN", "Open...(&O)");
            MenuExit.Text = T("MPSA_MENU_CLOSE", "Close(&C)");
            BtnClose.Text = T("BUTTON_CLOSE", "Close");
        }

        private void InitializeLogColumns()
        {
            ViewLogs.Columns.Clear();
            AddColumn(T("MPSA_COLUMN_TIME", "Time"), 160);
            AddColumn(T("MPSA_COLUMN_SWING", "Swing"), 80);
            AddColumn(T("MPSA_COLUMN_VENT", "Vent"), 80);
            AddColumn(T("MPSA_COLUMN_VENT_DELAY", "Vent Delay"), 95);
            AddColumn(T("MPSA_COLUMN_EQ", "EQ"), 80);
            AddColumn(T("MPSA_COLUMN_SWING_DELAY", "Swing Delay"), 100);
            AddColumn("N2 PV", 85);
            AddColumn("N2 SV", 85);
            AddColumn(T("MPSA_COLUMN_N2_PRESSURE", "N2 Pressure"), 105);
            AddColumn(T("MPSA_COLUMN_AIR_PRESSURE", "AIR Pressure"), 105);
            AddColumn(T("MPSA_COLUMN_N2_FLOW", "N2 Flow"), 90);

            SetColumnUnit(1, "sec", 95);
            SetColumnUnit(2, "sec", 95);
            SetColumnUnit(3, "sec", 120);
            SetColumnUnit(4, "sec", 90);
            SetColumnUnit(5, "sec", 120);
            SetColumnUnit(6, "ppm", 105);
            SetColumnUnit(7, "ppm", 105);
            SetColumnUnit(8, "bar", 125);
            SetColumnUnit(9, "bar", 125);
            SetColumnUnit(10, "L/min", 115);
        }

        private void AddColumn(string text, int width)
        {
            ViewLogs.Columns.Add(text, width, HorizontalAlignment.Center);
        }

        private void SetColumnUnit(int index, string unit, int width)
        {
            ViewLogs.Columns[index].Text = string.Format("{0} ({1})", ViewLogs.Columns[index].Text, unit);
            ViewLogs.Columns[index].Width = width;
        }

        public void LoadRecords(IEnumerable<MovingPsaLogRecord> records)
        {
            _viewingFile = false;
            _filePath = string.Empty;
            _items.Clear();

            if (records != null)
            {
                foreach (MovingPsaLogRecord record in records)
                {
                    if (record != null)
                    {
                        _items.Add(CreateItem(record));
                    }
                }
            }

            _items.Reverse();
            UpdateVirtualList();
            Text = T("MPSA_LOG_TITLE", "(M)PSA Log");
        }

        public void AddRecord(MovingPsaLogRecord record)
        {
            if (record == null || _viewingFile)
            {
                return;
            }

            _items.Insert(0, CreateItem(record));
            UpdateVirtualList();

            if (_items.Count > 0 && IsHandleCreated)
            {
                ViewLogs.EnsureVisible(0);
            }
        }

        private ListViewItem CreateItem(MovingPsaLogRecord record)
        {
            string[] fields =
            {
                record.Time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                record.SwingTimeSec.ToString(CultureInfo.InvariantCulture),
                record.VentTimeSec.ToString(CultureInfo.InvariantCulture),
                record.VentDelayTimeSec.ToString(CultureInfo.InvariantCulture),
                record.EqTimeSec.ToString(CultureInfo.InvariantCulture),
                record.SwingDelayTimeSec.ToString(CultureInfo.InvariantCulture),
                FormatDouble(record.N2PvPpm),
                FormatDouble(record.N2SvPpm),
                FormatDouble(record.N2PressureBar),
                FormatDouble(record.AirPressureBar),
                FormatDouble(record.N2Flow)
            };
            return CreateItem(fields);
        }

        private static ListViewItem CreateItem(string[] fields)
        {
            ListViewItem item = new ListViewItem(fields[0]);
            for (int i = 1; i < ColumnCount; i++)
            {
                item.SubItems.Add(fields[i]);
            }
            return item;
        }

        private static string FormatDouble(double value)
        {
            return value.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private void UpdateVirtualList()
        {
            ViewLogs.VirtualListSize = _items.Count;
            ViewLogs.Invalidate();
        }

        private void MenuOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                string initialDirectory = GetInitialDirectory();
                if (!string.IsNullOrWhiteSpace(initialDirectory) && Directory.Exists(initialDirectory))
                {
                    dialog.InitialDirectory = initialDirectory;
                }

                dialog.CheckPathExists = true;
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;
                dialog.DefaultExt = "log";
                dialog.Filter = T("MPSA_LOG_FILTER", "(M)PSA log files (*.log)|*.log|All files (*.*)|*.*");

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    LoadFile(dialog.FileName);
                }
            }
        }

        private string GetInitialDirectory()
        {
            if (!string.IsNullOrWhiteSpace(_filePath))
            {
                string directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    return directory;
                }
            }
            return _defaultLogDirectory;
        }

        public bool LoadFile(string filePath)
        {
            try
            {
                Cursor previousCursor = Cursor;
                Cursor = Cursors.WaitCursor;
                try
                {
                    List<ListViewItem> loadedItems = ReadLogItems(filePath);
                    _items.Clear();
                    _items.AddRange(loadedItems);
                    _filePath = filePath;
                    _viewingFile = true;
                    UpdateVirtualList();
                    Text = T("MPSA_LOG_TITLE", "(M)PSA Log")
                        + " [" + filePath + "]";
                }
                finally
                {
                    Cursor = previousCursor;
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    T("MPSA_LOG_OPEN_ERROR", "The log file could not be opened.")
                        + Environment.NewLine + ex.Message,
                    "(M)PSA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private static List<ListViewItem> ReadLogItems(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("A log file path is required.", "filePath");
            }
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("The log file was not found.", filePath);
            }

            List<ListViewItem> items = new List<ListViewItem>();
            using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8, true))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        continue;
                    }

                    string[] fields = line.TrimEnd().Split('\t');
                    if (fields.Length < ColumnCount ||
                        IsHeaderRow(fields[0]) ||
                        IsUnitRow(fields[0]))
                    {
                        continue;
                    }

                    string[] normalized = new string[ColumnCount];
                    Array.Copy(fields, normalized, ColumnCount);
                    items.Add(CreateItem(normalized));
                }
            }
            items.Reverse();
            return items;
        }

        private static bool IsHeaderRow(string firstField)
        {
            return string.Equals(firstField, "Time", StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsUnitRow(string firstField)
        {
            return string.Equals(firstField, "yyyy-MM-dd HH:mm:ss", StringComparison.OrdinalIgnoreCase);
        }

        private void ViewLogs_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            if (e.ItemIndex >= 0 && e.ItemIndex < _items.Count)
            {
                e.Item = _items[e.ItemIndex];
            }
            else
            {
                e.Item = new ListViewItem(string.Empty);
            }
        }

        private void MenuExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
