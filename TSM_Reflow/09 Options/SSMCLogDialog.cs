using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Collections;

namespace TSM_Reflow.SSMC
{
    public partial class SSMCLogDialog : Form
    {
        public const string DIRECTORY_LOG = "\\SSMCLog";

        private Main main;

        private int selectedIndex = -1;
        public SSMCLogDialog(Main main)
        {
            InitializeComponent();

            this.main = main;
            NotifyToView();
        }

        public void NotifyToView()
        {
            readData(Path.GetDirectoryName(Application.ExecutablePath) + DIRECTORY_LOG);
        }

        private void readData(string dir)
        {
            FileList.Items.Clear();
            string line = string.Empty;
            if (!string.IsNullOrEmpty(dir))
            {
                DirectoryInfo dirInfo = new DirectoryInfo(dir);
                FileInfo[] fileInfo = dirInfo.GetFiles("*.txt", SearchOption.AllDirectories);
                if (fileInfo.Length > 0)
                {
                    FileList.Items.AddRange(fileInfo);
                }
            }
        }

        private void FileList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (selectedIndex != FileList.SelectedIndex)
            {
                selectedIndex = FileList.SelectedIndex;
                string filename = Path.GetDirectoryName(Application.ExecutablePath) + DIRECTORY_LOG + "\\" + FileList.SelectedItem.ToString();
                LoadLog(filename);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedIndex == -1 || FileList.SelectedIndex == -1)
            {
                FileList.SelectedIndex = FileList.Items.Count - 1;
            }
            else
            {
                string filename = Path.GetDirectoryName(Application.ExecutablePath) + DIRECTORY_LOG + "\\" + FileList.Items[selectedIndex == -1 ? 0 : selectedIndex].ToString();
                LoadLog(filename);
            }
        }

        private void LoadLog(string filename)
        {
            if (System.IO.File.Exists(filename))
            {
                string line = string.Empty;
                using (FileStream st = System.IO.File.OpenRead(filename))
                {
                    using (StreamReader rd = new StreamReader(st, Encoding.Default))
                    {
                        LogViewer.Items.Clear();
                        while ((line = rd.ReadLine()) != null)
                        {
                            LogViewer.Items.Add(line);
                        }
                    }
                }
            }
        }

        private void SSMCLogDialog_Shown(object sender, EventArgs e)
        {
            NotifyToView();
            FileList.SelectedIndex = FileList.Items.Count - 1;
        }
    }
}
