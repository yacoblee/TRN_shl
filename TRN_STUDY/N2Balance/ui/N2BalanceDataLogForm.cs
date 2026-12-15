using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

using N2Balance.Utils;

using System.Globalization;
using N2Balance.Languages;

namespace N2Balance.UI
{
    public partial class N2BalanceDataLogForm : Form
    {
        private bool _allowClose;
        private string currentFileName = string.Empty;

        public CultureInfo Culture
        {
            get
            {
                return Langs.Culture;
            }
            set
            {
                if (Langs.Culture != value)
                {
                    Langs.Culture = value;

                    OnCultureChanged();
                }
            }
        }

        public N2BalanceDataLogForm()
        {
            InitializeComponent();

            InitializeListViewColumns(N2BalanceDataLogFormat.Headers);
            OnCultureChanged();
        }

        private void OnCultureChanged()
        {
            if (string.IsNullOrEmpty(currentFileName))
            {
                Text = Langs.N2BalanceDataLog;
            }
            else
            {
                Text = Langs.N2BalanceDataLog + " [" + currentFileName + "]";
            }

            fileToolStripMenuItem.Text = Langs.File;
            openToolStripMenuItem.Text = Langs.Open;
            exitToolStripMenuItem.Text = Langs.Close;

            btnClose.Text = Langs.Close;
            btnReset.Text = Langs.DeleteLogFile;
            btnExcel.Text = Langs.Excel;
        }

        public void UpdatePath(string fileName)
        {
            LoadData(fileName);
        }

        public void AddLogLine(string csvLine)
        {
            if (string.IsNullOrEmpty(csvLine))
                return;

            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action<string>(AddLogLine), csvLine);
                }
                catch
                {
                }

                return;
            }

            if (listViewDataLog.Columns.Count == 0)
            {
                InitializeListViewColumns(N2BalanceDataLogFormat.Headers);
            }

            string[] values = ParseCsvLine(csvLine);
            AddRow(values);

            LimitRowCount();
            ScrollToFirstRow();
        }

        public void LoadData(string fileName)
        {
            listViewDataLog.Clear();

            if (string.IsNullOrEmpty(fileName))
            {
                InitializeListViewColumns(N2BalanceDataLogFormat.Headers);
                return;
            }

            if (!System.IO.File.Exists(fileName))
            {
                InitializeListViewColumns(N2BalanceDataLogFormat.Headers);
                Text = Langs.N2BalanceDataLog;
                return;
            }

            Text = Langs.N2BalanceDataLog + " [" + fileName + "]";

            string[] fileLines = System.IO.File.ReadAllLines(fileName, Encoding.UTF8);

            if (fileLines == null || fileLines.Length == 0)
            {
                InitializeListViewColumns(N2BalanceDataLogFormat.Headers);
                currentFileName = fileName;
                return;
            }

            int startIndex = 0;

            if (IsHeaderLine(fileLines[0]))
            {
                string[] headers = ParseCsvLine(fileLines[0]);
                InitializeListViewColumns(headers);
                startIndex = 1;
            }
            else
            {
                InitializeListViewColumns(N2BalanceDataLogFormat.Headers);
            }

            //List<ListViewItem> items = new List<ListViewItem>();

            /*
             * 파일은 오래된 로그가 위, 최신 로그가 아래에 저장된다.
             * 화면에서는 최신 로그가 위로 보이도록 마지막 줄부터 읽는다.
             */
            for (int i = fileLines.Length - 1; i >= startIndex; i--)
            {
                if (string.IsNullOrEmpty(fileLines[i]))
                    continue;

                string[] values = ParseCsvLine(fileLines[i]);

                /*
                 * LoadData에서는 이미 역순으로 읽고 있으므로
                 * AddRow()를 쓰면 Insert(0) 때문에 다시 순서가 뒤집힌다.
                 * 따라서 파일 로드 시에는 직접 Add 한다.
                 */
                ListViewItem item = CreateListViewItem(values);
                listViewDataLog.Items.Add(item);
            }

           /*if (items.Count > 0)
            {
                listViewDataLog.Items.AddRange(items.ToArray());
            }*/

            currentFileName = fileName;

            LimitRowCount();
            ScrollToFirstRow();
        }

        public void ClearLog()
        {
            listViewDataLog.Items.Clear();

            if (listViewDataLog.Columns.Count == 0)
            {
                InitializeListViewColumns(N2BalanceDataLogFormat.Headers);
            }
        }

        private void InitializeListViewColumns(string[] headers)
        {
            listViewDataLog.Clear();

            listViewDataLog.View = View.Details;
            listViewDataLog.FullRowSelect = true;
            listViewDataLog.GridLines = true;
            listViewDataLog.HideSelection = false;

            if (headers == null || headers.Length == 0)
                headers = N2BalanceDataLogFormat.Headers;

            for (int i = 0; i < headers.Length; i++)
            {
                string header = headers[i];

                if (string.IsNullOrEmpty(header))
                    header = "Column" + (i + 1).ToString();

                int width = GetColumnWidth(header, i);

                listViewDataLog.Columns.Add(
                    header,
                    width,
                    HorizontalAlignment.Center);
            }
        }

        private int GetColumnWidth(string header, int index)
        {
            if (header == "DateTime")
                return 160;

            if (header == "O2AnalyzerPosition")
                return 150;

            if (header == "O2Concentration")
                return 130;

            return 110;
        }

        private void AddRow(string[] values)
        {
            ListViewItem item = CreateListViewItem(values);
            /*
            * 최신 로그가 위로 오도록 첫 번째 행에 추가한다.
            */
            listViewDataLog.Items.Insert(0, item);
        }

        private ListViewItem CreateListViewItem(string[] values)
        {
            if (values == null || values.Length == 0)
                return new ListViewItem(string.Empty);

            ListViewItem item = new ListViewItem(values[0]);

            for (int i = 1; i < listViewDataLog.Columns.Count; i++)
            {
                if (i < values.Length)
                    item.SubItems.Add(values[i]);
                else
                    item.SubItems.Add(string.Empty);
            }

            return item;
        }

        private string[] ParseCsvLine(string line)
        {
            if (string.IsNullOrEmpty(line))
                return new string[0];

            return line.Split(',');
        }

        private bool IsHeaderLine(string line)
        {
            if (string.IsNullOrEmpty(line))
                return false;

            return line.StartsWith("DateTime,", StringComparison.OrdinalIgnoreCase);
        }

        private void LimitRowCount()
        {
            const int maxRowCount = 1000;

            while (listViewDataLog.Items.Count > maxRowCount)
            {
                listViewDataLog.Items.RemoveAt(listViewDataLog.Items.Count - 1);
            }
        }

        private void ScrollToFirstRow()
        {
            if (listViewDataLog.Items.Count <= 0)
                return;

            listViewDataLog.SelectedItems.Clear();

            ListViewItem firstItem = listViewDataLog.Items[0];

            firstItem.Selected = true;
            firstItem.EnsureVisible();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();

            if (!currentFileName.Equals(string.Empty))
            {
                dlg.InitialDirectory = System.IO.Path.GetDirectoryName(currentFileName);
            }
            else
            {
                string logDir = GetDefaultLogDirectory();

                if (System.IO.Directory.Exists(logDir))
                    dlg.InitialDirectory = logDir;
                else
                    dlg.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            }

            dlg.CheckPathExists = true;
            dlg.CheckFileExists = true;
            dlg.Filter = "N2 Balance Log (*.csv)|*.csv|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            dlg.Multiselect = false;

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadData(dlg.FileName);
            }

            dlg.Dispose();
        }

        private string GetDefaultLogDirectory()
        {
            return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "N2Balance");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Hide();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (!currentFileName.Equals(string.Empty) &&
                System.IO.File.Exists(currentFileName))
            {
                DialogResult result = MessageBox.Show(Langs.DeleteSelectedN2BalanceLogFile, Langs.N2Balance, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                if (result == DialogResult.OK)
                {
                    try
                    {
                        System.IO.File.Delete(currentFileName);
                    }
                    catch
                    {
                    }

                    if (!System.IO.File.Exists(currentFileName))
                    {
                        listViewDataLog.Items.Clear();
                        currentFileName = string.Empty;
                        Text = "N2 Balance Data Log";
                    }
                }
            }
        }

        private void btnExcel_Click(object sender, EventArgs e)
        {
            ExportListViewToCsv();
        }

        private void ExportListViewToCsv()
        {
            if (listViewDataLog.Columns.Count == 0)
                return;

            SaveFileDialog save = new SaveFileDialog();
            save.CreatePrompt = false;
            save.OverwritePrompt = true;
            save.DefaultExt = "csv";
            save.Filter = "CSV Files (*.csv)|*.csv";
            save.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;

            if (save.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using (System.IO.StreamWriter writer =
                        new System.IO.StreamWriter(save.FileName, false, Encoding.UTF8))
                    {
                        string[] headers = new string[listViewDataLog.Columns.Count];

                        for (int i = 0; i < listViewDataLog.Columns.Count; i++)
                        {
                            headers[i] = listViewDataLog.Columns[i].Text;
                        }

                        writer.WriteLine(string.Join(",", headers));

                        for (int i = 0; i < listViewDataLog.Items.Count; i++)
                        {
                            ListViewItem item = listViewDataLog.Items[i];

                            string[] values = new string[listViewDataLog.Columns.Count];

                            for (int j = 0; j < values.Length; j++)
                            {
                                if (j < item.SubItems.Count)
                                    values[j] = item.SubItems[j].Text;
                                else
                                    values[j] = string.Empty;
                            }

                            writer.WriteLine(string.Join(",", values));
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                      Langs.CsvExportError + " : " + ex.Message, Langs.N2Balance, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            save.Dispose();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Hide();
        }

        public void ForceClose()
        {
            _allowClose = true;
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_allowClose)
            {
                e.Cancel = true;
                Hide();
                return;
            }

            base.OnFormClosing(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);

            if (!ret)
            {
                if (keyData == Keys.Escape)
                {
                    Hide();
                    return true;
                }
            }

            return ret;
        }

    }
}