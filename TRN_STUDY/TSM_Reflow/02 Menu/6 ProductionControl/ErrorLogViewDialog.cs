using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow.Controls;

using TsmReference;

namespace TSM_Reflow.ProductionControl
{
    public partial class AlarmLogViewer : Form
    {
        private Main main;
        private string currentFileName = "";

        public AlarmLogViewer(Main main)
        {
            InitializeComponent();
            this.main = main;
        }

        public void notifyToView(string filename)
        {
            LoadData(filename);
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            if (!currentFileName.Equals(string.Empty))
            {
                dlg.InitialDirectory = System.IO.Path.GetDirectoryName(currentFileName);
            }
            dlg.CheckPathExists = true;
            dlg.ShowReadOnly = false;
            dlg.ReadOnlyChecked = true;
            dlg.CheckFileExists = false;
            dlg.Filter = Langs.MENU_PRODUCTION_CONTROL_ERROR_LOG + " (*.Err)|*.Err";
            dlg.ValidateNames = false;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                LoadData(dlg.FileName);
            }
            dlg.Dispose();
            dlg = null;
        }

        private void LoadData(string fileName)
        {
            listView1.Items.Clear();

            if (new System.IO.FileInfo(fileName).Exists)
            {
                this.Text = Langs.MENU_PRODUCTION_CONTROL_ERROR_LOG + " [" + fileName + "]";

                List<ListViewItem> items = new List<ListViewItem>();
                using (System.IO.FileStream fs = System.IO.File.OpenRead(fileName))
                {
                    using (System.IO.StreamReader sr = new System.IO.StreamReader(fs, Encoding.UTF8))
                    { // Default => UTF8
                        Color color = Color.Blue;
                        while (sr.Peek() > -1)
                        {
                            string line = sr.ReadLine().Trim();
                            //Console.WriteLine(line);
                            string[] stringArray = line.Split('\t');

                            ListViewItem item = new ListViewItem(stringArray[0]);
                            for (int i = 1; i < stringArray.Length; i++)
                            {
                                if (i == 2)
                                {
                                    color = stringArray[i].Equals("0") ? Color.Blue : Color.Red;
                                }
                                item.SubItems.Add(stringArray[i]);
                            }
                            item.ForeColor = color;
                            items.Add(item);
                        }
                    }
                }
                currentFileName = fileName;
                if (items.Count > 0)
                {
                    for (int i = items.Count - 1; i >= 0; i--)
                    {
                        listView1.Items.Add(items[i]);
                    }
                }
            }
            else
            {
                this.Text = Langs.MENU_PRODUCTION_CONTROL_ERROR_LOG;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();

            this.DialogResult = DialogResult.Cancel;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            this.DialogResult = DialogResult.Cancel;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Escape))
                {
                    listView1.Items.Clear();
                    this.DialogResult = DialogResult.Cancel;
                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    Main.ShowDialog_Help(6);
                }
            }
            return ret;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (!currentFileName.Equals(string.Empty) && new System.IO.FileInfo(currentFileName).Exists)
            {
                string message = Langs.MESSAGE_DELETE_THE_DATA_SAVED_TODAY;
                if (DialogResult.OK == MessageBox.Show(message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk))
                {
                    try
                    {
                        System.IO.File.Delete(currentFileName);

                    }
                    catch (Exception ex)
                    {
                        Debugs.Get.MMI.Error(ex);
                    }
                    if (!new System.IO.FileInfo(currentFileName).Exists)
                    {
                        listView1.Items.Clear();
                    }
                }
            }
        }

        private void ErrorLogViewDialog_Shown(object sender, EventArgs e)
        {
            this.Text = Langs.MENU_PRODUCTION_CONTROL_ERROR_LOG;

            fileToolStripMenuItem_ErrorLogView.Text = Langs.MENU_ERROR_LOG_AND_PV_LOG_FILE;
            openToolStripMenuItem_ErrorLogView.Text = Langs.MENU_ERROR_LOG_AND_PV_LOG_OPEN;
            exitToolStripMenuItem_ErrorLogView.Text = Langs.MENU_ERROR_LOG_AND_PV_LOG_CLOSE;
            columnHeader_ErrorLogView_Date.Text = Langs.ERROR_LOG_DATE;
            columnHeader_ErrorLogView_Message.Text = Langs.ERROR_LOG_MESSAGE;
            columnHeader_ErrorLogView_Status.Text = Langs.ERROR_LOG_STATUS;
            columnHeader_ErrorLogView_Filename.Text = Langs.ERROR_LOG_FILENAME;

            button1.Text = Langs.ERROR_LOG_AND_PV_LOG_BUTTON_RESET;
            buttonCancel.Text = Langs.BUTTON_CANCEL;

        }
    }
}
