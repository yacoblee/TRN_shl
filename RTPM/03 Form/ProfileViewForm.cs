using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RTPM.ViewProfile
{
    public partial class ProfileViewForm : Form
    {
        private const string FILTER = "*_*_*" + MainForm.RECIPE_VIEWER_EXTENSION;
        private string directorys;
        private bool selected = true;

        private ProfileLogView viewer;
        private RTPMsViewerOptionProperties properties;
        private MainForm main;
        private IMainForm _analyzer;

        public ProfileViewForm( MainForm main, RTPMsCustomPattern recipe, string name, IMainForm analyzer )
        {
            InitializeComponent();

            this.main = main;
            _analyzer = analyzer;

            properties = ViewerSettings.Load( RTPMsViewerOptionProperties.FILE_NAME ); //setup load

            if( string.IsNullOrEmpty( name ) )
            {
                if( !string.IsNullOrEmpty( properties.LastFileFullName ) && new FileInfo( properties.LastFileFullName ).Exists )
                {
                    name = properties.LastFileFullName;
                    recipe = MainForm.LoadRecipeToViewer( name );
                }
            }

            viewer = new ProfileLogView( this, recipe, name, properties, analyzer);

            this.splitContainer1.Panel1.Controls.Add( viewer );

            SetCurrentFile( name, false );

            InitFileList( false );
        }
        
        private void ProfileViewer_FormClosing( object sender, FormClosingEventArgs e )
        {
            ViewerSettings.Save( properties, RTPMsViewerOptionProperties.FILE_NAME );
            if( main != null )
            {
                this.Visible = false;
                e.Cancel = true;
                main.Focus();
            }
        }

        private void btnRefreshList_Click( object sender, EventArgs e )
        {
            InitFileList( true );
        }
        
        private void btnBrowser_Click( object sender, EventArgs e )
        {
            ShowRecipeBrowser( "Viewer Lists" );
        }
        
        private void lstProfileFiles_DragDrop( object sender, DragEventArgs e )
        {
            try
            {
                string[] datas = (string[])e.Data.GetData(DataFormats.FileDrop, false);
                for( int i = 0; i < datas.Length; i++ )
                {
                    if( new DirectoryInfo( datas[i] ).Exists )
                    {
                        SetCurrentDirectory( datas[i], true );
                    }
                    else
                    {
                        FileInfo fi = new FileInfo(datas[i]);
                        SetCurrentDirectory( fi.Directory.FullName, true );
                        if( fi.Extension.ToUpper().Equals( MainForm.RECIPE_VIEWER_EXTENSION.ToUpper() ) )
                        {
                            lstProfileFiles.SelectedItem = Path.GetFileNameWithoutExtension( datas[i].ToString() );
                        }
                    }
                    break;
                }
            }
            catch( Exception )
            {
            }
        }
        
        private void lstProfileFiles_DragEnter( object sender, DragEventArgs e )
        {
            if( e.Data.GetDataPresent( DataFormats.FileDrop ) )
            {
                e.Effect = DragDropEffects.All;
            }
        }
        
        private void lstProfileFiles_SelectedIndexChanged( object sender, EventArgs e )
        {
            if( selected )
            {
                string name = lstProfileFiles.SelectedItem.ToString();
                if( !string.IsNullOrEmpty( directorys ) )
                {
                    string fullname = directorys + "\\" + name + MainForm.RECIPE_VIEWER_EXTENSION;
                    RTPMsCustomPattern rcp = MainForm.LoadRecipeToViewer(fullname);
                    if( rcp != null )
                    {
                        properties.LastFileFullName = fullname;
                        ChangeRecipe( rcp, fullname, false );
                    }
                }
            }
        }

        public MainForm GetMain()
        {
            return main;
        }
        
        private void InitFileList( bool load )
        {
            lstProfileFiles.Items.Clear();
            if( !string.IsNullOrEmpty( directorys ) )
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(directorys);
                if( directoryInfo.Exists )
                {
                    FileInfo[] fileInfoArray = directoryInfo.GetFiles(FILTER);
                    if( fileInfoArray != null && fileInfoArray.Length > 0 )
                    {
                        for( int i = fileInfoArray.Length - 1; i >= 0; i-- )
                        {
                            lstProfileFiles.Items.Add( Path.GetFileNameWithoutExtension( fileInfoArray[i].ToString() ) );
                        }
                    }
                    if( lstProfileFiles.Items.Count > 0 )
                    {
                        if( !load )
                        {
                            selected = false;
                        }
                        lstProfileFiles.SelectedIndex = 0;
                        if( !load )
                        {
                            selected = true;
                        }
                    }
                }
            }
        }
        
        public void ChangeRecipe( RTPMsCustomPattern recipe, string name )
        {
            ChangeRecipe( recipe, name, true );
        }
        
        public void ChangeRecipe( RTPMsCustomPattern recipe, string name, bool insert )
        {
            if( !string.IsNullOrEmpty( name ) )
            {
                SetCurrentFile( name, false );
                if( insert )
                {
                    lstProfileFiles.Items.Insert( 0, Path.GetFileNameWithoutExtension( name ) );
                    selected = false;
                    lstProfileFiles.SelectedIndex = 0;
                    selected = true;
                }
                viewer.ChangeRecipe( recipe, name );
            }
        }
        
        private void SetCurrentDirectory( string dir, bool reload )
        {
            if( !string.IsNullOrEmpty( dir ) && ( string.IsNullOrEmpty( directorys ) || !directorys.ToUpper().Equals( dir.ToUpper() ) ) )
            {
                directorys = dir;
                try
                {
                    labelDirectory.Text = "[" + directorys.Substring( directorys.ToUpper().IndexOf( "\\VIEWDATA" ) + 10 ) + "]";
                }
                catch
                {
                }
                InitFileList( reload );
            }
        }
        
        private void SetCurrentFile( string file, bool reload )
        {
            if( main != null )
            {
                this.Text = main.GetPrefixSide() + "RTPM Viewer - " + file;
            }
            else
            {
                this.Text = "RTPM Viewer - " + file;
            }
            if( !string.IsNullOrEmpty( file ) )
            {
                SetCurrentDirectory( Path.GetDirectoryName( file ), reload );
            }
        }
        
        private void ShowRecipeBrowser( string title )
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            folderDialog.SelectedPath = directorys;
            if( folderDialog.ShowDialog() == DialogResult.OK )
            {
                if( string.IsNullOrEmpty( directorys ) || !directorys.ToUpper().Equals( folderDialog.SelectedPath.ToUpper() ) )
                {
                    SetCurrentDirectory( folderDialog.SelectedPath, true );
                }

            }
        }
        
        public void UpdateChartReversed( bool isReversed )
        {
            viewer?.ReverseChartDistance( isReversed );
        }
    }
}
