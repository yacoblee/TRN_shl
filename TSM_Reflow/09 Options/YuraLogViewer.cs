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

namespace TSM_Reflow.YURA
{
    public partial class YuraLogViewer : Form
    {
        public const string DIRECTORY_LOG = "\\POPLog";
        private Main main;
        private int selectedIndex = -1;
        public YuraLogViewer ( Main main )
        {
            InitializeComponent();

            this.main = main;
            NotifyToView();
        }

        public void NotifyToView ()
        {
            readData( Path.GetDirectoryName( Application.ExecutablePath ) + DIRECTORY_LOG );
        }

        private void readData ( string dir )
        {
            FileList.Items.Clear();
            string line = string.Empty;
            if ( !string.IsNullOrEmpty( dir ) )
            {
                DirectoryInfo dirInfo = new DirectoryInfo( dir );
                FileInfo[] fileInfo = dirInfo.GetFiles( "*.txt", SearchOption.AllDirectories );
                if ( fileInfo.Length > 0 )
                {
                    for ( int i = 0; i < fileInfo.Length; i++ )
                    {
                        string name = fileInfo[i].FullName;
                        name = name.Substring( name.IndexOf( DIRECTORY_LOG ) + DIRECTORY_LOG.Length + 1 );
                        FileList.Items.Add( name );
                    }
                }
            }
        }

        private void FileList_SelectedIndexChanged ( object sender, EventArgs e )
        {
            if ( selectedIndex != FileList.SelectedIndex )
            {
                selectedIndex = FileList.SelectedIndex;
                string filename = Path.GetDirectoryName( Application.ExecutablePath ) + DIRECTORY_LOG + "\\" + FileList.SelectedItem.ToString();
                LoadLog( filename );
            }
        }

        private void button1_Click ( object sender, EventArgs e )
        {
            if ( selectedIndex == -1 || FileList.SelectedIndex == -1 )
            {
                FileList.SelectedIndex = FileList.Items.Count - 1;
            }
            else
            {
                string filename = Path.GetDirectoryName( Application.ExecutablePath ) + DIRECTORY_LOG + "\\" + FileList.Items[selectedIndex == -1 ? 0 : selectedIndex].ToString();
                LoadLog( filename );
            }
        }

        private void LoadLog ( string filename )
        {
            if ( System.IO.File.Exists( filename ) )
            {
                string line = string.Empty;
                using (FileStream st = System.IO.File.OpenRead(filename))
                {
                    using (StreamReader rd = new StreamReader(st, Encoding.Default))
                    {
                        LogViewer.Items.Clear();
                        int lineNumber = 0;
                        while ((line = rd.ReadLine()) != null)
                        {
                            lineNumber = AddLog(line, false);
                        }
                        if (lineNumber > 0)
                        {
                            LogViewer.SelectedIndex = lineNumber;
                        }
                    }
                }
            }
        }

        public int AddLog ( string value, bool selectedLine )
        {
            int line = LogViewer.Items.Add( value );
            if ( selectedLine && line > 0 )
            {
                LogViewer.SelectedIndex = line;
            }
            return line;
        }

        private void YURALogDialog_Shown ( object sender, EventArgs e )
        {
            NotifyToView();
            FileList.SelectedIndex = FileList.Items.Count - 1;

            button3.Text = Langs.BUTTON_CLOSE;
        }

        private void SendButton_Click ( object sender, EventArgs e )
        {
            if ( !string.IsNullOrEmpty( textBox1.Text ) )
            {
                main.SendYuraTest( checkBox1.Checked, textBox1.Text );
            }
        }

        private void CloseButton_Click ( object sender, EventArgs e )
        {
            this.Close();
        }
    }
}
