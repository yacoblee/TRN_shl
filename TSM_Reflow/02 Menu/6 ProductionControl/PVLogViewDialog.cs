using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;
using TSM_Reflow.Controls;
using System.Threading;
using System.Threading.Tasks;
using TsmReference;

namespace TSM_Reflow.ProductionControl
{
    public partial class PvLogViewer : Form
    {
        private Main main;
        private string FilePath = "";
        private List<ListViewItem> myCache = new List<ListViewItem>();
        private int firstItem;

        public PvLogViewer(Main main)
        {
            InitializeComponent();

            this.main = main;

            ViewLogs?.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Escape))
                {
                    ViewLogs.Clear();

                    DialogResult = DialogResult.Cancel;

                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    Main.ShowDialog_Help(6);
                }
            }
            return ret;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            MenuFile.Text = Langs.MENU_ERROR_LOG_AND_PV_LOG_FILE;
            MenuOpen.Text = Langs.MENU_ERROR_LOG_AND_PV_LOG_OPEN;
            MenuExit.Text = Langs.MENU_ERROR_LOG_AND_PV_LOG_CLOSE;

            BtnReset.Text = Langs.ERROR_LOG_AND_PV_LOG_BUTTON_RESET;
            BtnCancel.Text = Langs.BUTTON_CANCEL;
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
            dlg.Filter = Langs.MENU_PRODUCTION_CONTROL_PV_LOG + " (*.Log)|*.Log";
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
            ViewLogs.Clear();
            this.DialogResult = DialogResult.Cancel;
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            if (!FilePath.Equals(string.Empty) && new System.IO.FileInfo(FilePath).Exists)
            {
                string message = Langs.MESSAGE_DELETE_THE_DATA_SAVED_TODAY;
                if (DialogResult.OK == MessageBox.Show(message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                {
                    try
                    {
                        System.IO.File.Delete(FilePath);
                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.MMI.Error(ex);
                    }
                    if (!new System.IO.FileInfo(FilePath).Exists)
                    {
                        ViewLogs.Items.Clear();
                    }
                }
            }
        }

        private void BtnExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();
            save.CreatePrompt = true;
            save.OverwritePrompt = true;
            save.DefaultExt = "*.xls";
            save.Filter = "Excel Files (*.xls)|*.xls";
            save.InitialDirectory = Path.GetDirectoryName(System.Windows.Forms.Application.ExecutablePath);

            if (save.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                try
                {
                    object missingType = Type.Missing;
                    Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                    Microsoft.Office.Interop.Excel.Workbook excelBook = excelApp.Workbooks.Add(missingType);
                    Microsoft.Office.Interop.Excel.Worksheet excelWorksheet = (Microsoft.Office.Interop.Excel.Worksheet)excelBook.Worksheets.get_Item(1);
                    excelApp.Visible = false;

                    for (int i = 0; i < ViewLogs.Items.Count; i++)
                    {
                        for (int j = 0; j < ViewLogs.Columns.Count; j++)
                        {
                            if (i == 0)
                            {
                                excelWorksheet.Cells[1, j + 1] = this.ViewLogs.Columns[j].Text;
                            }
                            excelWorksheet.Cells[i + 2, j + 1] = this.ViewLogs.Items[i].SubItems[j].Text;
                        }
                    }
                    excelBook.SaveAs(@save.FileName, Microsoft.Office.Interop.Excel.XlFileFormat.xlWorkbookNormal, missingType, missingType, missingType, missingType, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlNoChange, missingType, missingType, missingType, missingType, missingType);
                    excelApp.Visible = true;
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

                    excelApp = null;
                    excelBook = null;
                    excelWorksheet = null;
                    GC.Collect();
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        public void UpdatePath(string filePath)
        {
            FilePath = filePath;
            LoadData(filePath);
        }

        private void LoadData(string filePath)
        {
            try
            {
                this.Cursor = Cursors.WaitCursor;

                ViewLogs_Update(filePath);

                this.Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void ViewLogs_Update(string filePath)
        {
            try
            {
                var colLength = 0;

                ViewLogs.Clear();

                if (System.IO.File.Exists(filePath))
                {
                    this.Text = Langs.MENU_PRODUCTION_CONTROL_PV_LOG + "[" + filePath + "]";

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
                                var line = sr.ReadLine().Trim();
                                var stringArray = line.Split('\t');

                                if (first)
                                {
                                    for (int i = 0; i < stringArray.Length; i++)
                                    {
                                        if( i == 0)
                                            ViewLogs.Columns.Add(stringArray[i], 160, HorizontalAlignment.Center);
                                        else
                                            ViewLogs.Columns.Add(stringArray[i], 80, HorizontalAlignment.Center);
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

                    ViewLogs.VirtualListSize = myCache.Count;
                    FilePath = filePath;
                }
                else
                {
                    this.Text = Langs.MENU_PRODUCTION_CONTROL_PV_LOG;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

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
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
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
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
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
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
    }
}
