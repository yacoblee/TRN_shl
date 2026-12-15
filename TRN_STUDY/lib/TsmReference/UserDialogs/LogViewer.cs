using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;


namespace TsmReference.UI
{
    /// <summary>
    /// var dlg = new LogViewer();
    /// dlg.UpdatePath(@"test.log");
    /// dlg.ShowDialog(this);
    /// </summary>
    public partial class LogViewer : Form
    {
        private string FilePath = "";

        public System.Globalization.CultureInfo Culture { get => TsmLangs.Culture; set => TsmLangs.Culture = value; }

        public LogViewer(ColumnHeaderStyle headerStyle = ColumnHeaderStyle.Clickable)
        {
            InitializeComponent();

            lsvLog.HeaderStyle = headerStyle;
            lsvLog?.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            CenterToParent();

            MenuFile.Text = TsmLangs.File;// "File";// Langs.MENU_ERROR_LOG_AND_PV_LOG_FILE;
            MenuOpen.Text = TsmLangs.Open;// "Open";// Langs.MENU_ERROR_LOG_AND_PV_LOG_OPEN;
            MenuExit.Text = TsmLangs.Close;// "Close";// Langs.MENU_ERROR_LOG_AND_PV_LOG_CLOSE;

            BtnReset.Text = TsmLangs.Reset;// "RESET";// Langs.ERROR_LOG_AND_PV_LOG_BUTTON_RESET;
            BtnCancel.Text = TsmLangs.Cancel;// "Cancel";// Langs.BUTTON_CANCEL;
        }

        private void MenuOpen_Click(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog();
            if (!string.IsNullOrEmpty(FilePath))
            {
                dlg.InitialDirectory = Path.GetDirectoryName(FilePath);
            }

            dlg.CheckPathExists = true;
            dlg.ShowReadOnly = false;
            dlg.ReadOnlyChecked = true;
            dlg.CheckFileExists = false;
            dlg.Filter = TsmLangs.Log + " (*.Log)|*.Log";
            dlg.ValidateNames = false;

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                var dir = dlg.FileName;
                LoadData(dir);
            }

            dlg.Dispose();
            dlg = null;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            lsvLog.Clear();
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            if (!FilePath.Equals(string.Empty) && new System.IO.FileInfo(FilePath).Exists)
            {
                string message = TsmLangs.WouldYouLikeToDeleteThis;
                if (DialogResult.OK == MessageBox.Show(message, "TSM Reflow", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                {
                    try
                    {
                        System.IO.File.Delete(FilePath);
                    }
                    catch (Exception)
                    {

                    }

                    if (!new System.IO.FileInfo(FilePath).Exists)
                    {
                        lsvLog.Items.Clear();
                    }
                }
            }
        }

        // 260327 jdh Reverse기능 추가
        // Default는 오름차순(최신 데이터가 아래로)
        // isTimeDescending = true 하면 내림차순(최신 데이터가 위로)
        public void UpdatePath(string filePath, bool isTimeDescending = false)
        {
            FilePath = Path.GetFullPath(filePath);
            LoadData(FilePath, isTimeDescending);
        }

        private void LoadData(string filePath, bool isTimeDescending = false)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                ViewLogs_Update(filePath, isTimeDescending);

                this.Cursor = Cursors.Default;
            }
            catch (Exception)
            {

            }
        }

        private void ViewLogs_Update(string filePath, bool isTimeDescending = false)
        {
            try
            {
                var colLength = 0;

                lsvLog.Clear();

                if (System.IO.File.Exists(filePath))
                {
                    this.Text = TsmLangs.Log + "[" + filePath + "]";

                    if (myCache == null)
                        myCache = new List<ListViewItem>();
                    else
                        myCache.Clear();

                    using (var fs = System.IO.File.OpenRead(filePath))
                    {
                        using (var sr = new StreamReader(fs, Encoding.UTF8))
                        {
                            var first = true;

                            while (sr.Peek() > -1)
                            {
                                var line = sr.ReadLine();
                                var stringArray = line.Split('\t');

                                if (first)
                                {
                                    for (int i = 0; i < stringArray.Length; i++)
                                    {
                                        lsvLog.Columns.Add(stringArray[i], 100, HorizontalAlignment.Center);
                                    }
                                    colLength = stringArray.Length;

                                    first = false;
                                }
                                else
                                {
                                    var item = new ListViewItem(stringArray[0]);
                                    if (stringArray.Length == colLength)
                                    {
                                        for (int i = 1; i < stringArray.Length; i++)
                                        {
                                            item.SubItems.Add(stringArray[i]);
                                        }
                                        myCache.Add(item);
                                    }
                                }
                            }
                        }
                    }

                    // 260327 jdh Reverse기능 추가
                    // Default는 오름차순(최신 데이터가 아래로)
                    // isTimeDescending = true 하면 내림차순(최신 데이터가 위로)
                    if (isTimeDescending) { myCache.Reverse(); }
                    lsvLog.VirtualListSize = myCache.Count;
                    FilePath = filePath;
                }
                else
                {
                    this.Text = TsmLangs.Log;
                }
            }
            catch (Exception)
            {

            }
        }

        private List<ListViewItem> myCache = new List<ListViewItem>();

        private int firstItem;

        private void ViewLogs_RetrieveVirtualItem(object sender, RetrieveVirtualItemEventArgs e)
        {
            try
            {
                if (myCache != null && e.ItemIndex >= firstItem && e.ItemIndex < firstItem + myCache.Count)
                {
                    //A cache hit, so get the ListViewItem from the cache instead of making a new one.
                    e.Item = myCache[e.ItemIndex - firstItem];
                }
                else
                {
                    //A cache miss, so create a new ListViewItem and pass it back.
                    int x = e.ItemIndex * e.ItemIndex;
                    e.Item = new ListViewItem(x.ToString());
                }
            }
            catch (Exception)
            {

            }
        }

        private void ViewLogs_CacheVirtualItems(object sender, CacheVirtualItemsEventArgs e)
        {
            try
            {
                //We've gotten a request to refresh the cache.
                //First check if it's really neccesary.
                if (myCache != null && e.StartIndex >= firstItem && e.EndIndex <= firstItem + myCache.Count)
                {
                    //If the newly requested cache is a subset of the old cache, 
                    //no need to rebuild everything, so do nothing.
                    return;
                }

                //Now we need to rebuild the cache.
                firstItem = e.StartIndex;
                int length = e.EndIndex - e.StartIndex + 1; //indexes are inclusive
                myCache = new List<ListViewItem>();

                //Fill the cache with the appropriate ListViewItems.
                int x = 0;
                for (int i = 0; i < length; i++)
                {
                    x = (i + firstItem) * (i + firstItem);
                    myCache.Add(new ListViewItem(x.ToString()));
                }
            }
            catch (Exception)
            {

            }
        }

        private void ViewLogs_SearchForVirtualItem(object sender, SearchForVirtualItemEventArgs e)
        {
            try
            {
                //We've gotten a search request.
                //In this example, finding the item is easy since it's
                //just the square of its index.  We'll take the square root
                //and round.
                double x = 0;
                if (Double.TryParse(e.Text, out x)) //check if this is a valid search
                {
                    x = Math.Sqrt(x);
                    x = Math.Round(x);
                    e.Index = (int)x;
                }
                //If e.Index is not set, the search returns null.
                //Note that this only handles simple searches over the entire
                //list, ignoring any other settings.  Handling Direction, StartIndex,
                //and the other properties of SearchForVirtualItemEventArgs is up
                //to this handler.
            }
            catch (Exception)
            {

            }
        }
    }
}
