using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using NamkangControls;
using System.Runtime.InteropServices;
using System.IO;
using RPPM.Language;
using System.Collections;
using RPPM.Controls;
using TsmReference;

namespace RPPM
{
    public partial class Main : Form
    {
        //public readonly NLogger5 _log = new NLogger5("RPPM_Main");

        public RPPMsOptionProperties Pref;
        private RppmSerialPort _rppmCom;
        private SettingPage uiSettingPage;
        private ProfilePage uiProfilePage;
        private LogViewPage uiLogViewPage;
        private UiMultiTaskView uiMultiTaskWindow;
        private float cvsValue;
        private float ppmValue;
        private int deSelectedTab;
        private string readingBarcode = "";
        public int MainWindowWidth { get; set; }
        public int MainWindowHeight { get; set; }
        public int SubWindowWidth { get; set; }
        public int SubWindowHeight { get; set; }
        public bool IsSpecOut { get; set; }
        public SettingPage SettingPage => uiSettingPage;
        public ProfilePage ProfilePage => uiProfilePage;
        public string ReadingBarcode
        {
            get => readingBarcode;
            set
            {
                readingBarcode = value;

                if( !string.IsNullOrEmpty( value ) )
                    uiProfilePage?.SaveLog();
            }
        }
        public float ConveyorSpeed { get => cvsValue; set => cvsValue = value; }
        public float NitrogenDensity { get => ppmValue; set => ppmValue = value; }
        public RppmSerialPort RppmCom => _rppmCom;


        public Main( string[] args )
        {
            UseDebugLog(PREF.Get().UseDebugLog);

            InitializeComponent();

            Text = "RPPM " + Application.ProductVersion + " - TSM Co.,Ltd. x 150216";
            EnableMenuItem( GetSystemMenu( this.Handle, false ), SC_CLOSE, MF_GRAYED );

            InitializeMegaLockKey();

            Pref = Settings.Load();

            InitializeLogDirectories();
            InitializeTabPages();
            InitializeSize_MainWindow();
            InitializeGlobalLanguages( Pref.SetLanguage );
            InitializeTsmActiveSocket( args != null && args.Length > 0 && args[0].Equals( "1" ) );
            InitializeTsmActiveSocketReconnectTimer();
            InitializeRppmCom();
        }

        public void UseDebugLog(bool use)
        {
            Debugs.Get.RPPM.Enabled = use;
            _rppmCom?.UseDebugLog(use);
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            StartStatusUpdateTimer();
        }

        protected override void OnFormClosing( FormClosingEventArgs e )
        {
            base.OnFormClosing( e );
            e.Cancel = true;
        }

        public void Main_Resize( object sender, EventArgs e )
        {
            EnableMenuItem( GetSystemMenu( this.Handle, false ), SC_CLOSE, MF_GRAYED );
            InitializeSize_TabHeader();
        }

        private void InitializeSize_MainWindow()
        {
            Size screen = Screen.PrimaryScreen.WorkingArea.Size;

            MainWindowWidth = 3 * screen.Width / 4;
            MainWindowHeight = screen.Height;
            if( MainWindowWidth < 1024 )
            {
                MainWindowWidth = 1024;
            }
            Size = new Size( MainWindowWidth, MainWindowHeight );
            Location = new Point( 0, 0 );

            SubWindowWidth = screen.Width - MainWindowWidth;
            SubWindowHeight = screen.Height / 2;

            InitializeSize_TabHeader();
        }

        public void InitializeGlobalLanguage( string argsLanguage )
        {
            Langs.Culture = EX.GetCulture( argsLanguage == "Korean" ? 1 : 0 );
        }

        private string GetLanguageIniFileVersion( string str )
        {
            int index = str.ToUpper().IndexOf( "* VERSION" );
            if( index >= 0 )
            {
                string s = str.Substring( str.LastIndexOf( " " ) + 1 );
                return s;
            }
            return null;
        }

        public void InitializeGlobalLanguages( string language )
        {
            InitializeGlobalLanguage( language );

            int i = 0;
            krbTabControl1.TabPages[i++].Text = Langs.MAIN_TAB_PAGE_SETTING;
            krbTabControl1.TabPages[i++].Text = Langs.MAIN_TAB_PAGE_RUN_PROFILE;
            krbTabControl1.TabPages[i++].Text = Langs.MAIN_TAB_PAGE_VIEW_PROFILE;
            krbTabControl1.TabPages[i++].Text = Langs.MAIN_TAB_PAGE_EXIT;
        }

        private void InitializeLogDirectories()
        {
            var rootDir = Path.GetDirectoryName( Application.ExecutablePath );

            var saveDir = "\\Setup";
            if( !Directory.Exists( rootDir + saveDir ) )
            {
                Directory.CreateDirectory( rootDir + saveDir );
            }

            saveDir = "\\data";
            if( !Directory.Exists( rootDir + saveDir ) )
            {
                Directory.CreateDirectory( rootDir + saveDir );
            }
        }

        private void InitializeTabPages()
        {
            if( uiSettingPage == null )
            {
                uiSettingPage = new SettingPage( this );

                krbTabControl1.SelectedTab = (TabPageEx)krbTabControl1.TabPages[0];
            }

            if( uiProfilePage == null )
            {
                uiProfilePage = new ProfilePage( this );
                uiProfilePage.CloseCommandReceived += ( s, e ) =>
                {
                    this.Invoke( new Action( delegate
                    {
                        ProfilePage.UpdatePreference();
                        PerformClosing();
                    } ) );
                };
            }

            if( uiLogViewPage == null )
            {
                uiLogViewPage = new LogViewPage( this );
            }

            int i = 0;
            krbTabControl1.TabPages[i++].Controls.Add( uiSettingPage );
            krbTabControl1.TabPages[i++].Controls.Add( uiProfilePage );
            krbTabControl1.TabPages[i++].Controls.Add( uiLogViewPage );
        }

        private void InitializeSize_TabHeader()
        {
            int tabWidth = (this.Width / 4) - 7;
            krbTabControl1.ItemSize = new Size( tabWidth, krbTabControl1.ItemSize.Height );
        }

        private void MainTabControl_SelectedIndexChanging( object sender, NamkangControls.KRBTabControl.SelectedIndexChangingEventArgs e )
        {
            if( e.TabPage.Text == "IsSelectable?" )
            {
                e.Cancel = true;
            }
        }

        private void MainTabControl_Selected( object sender, TabControlEventArgs e )
        {
            TabPage tab = e.TabPage;
            NotifyMainTabControlSelected( tab );
        }

        private void MainTabControl_Deselected( object sender, TabControlEventArgs e )
        {
            deSelectedTab = e.TabPageIndex;
        }

        private void NotifyMainTabControlSelected( TabPage tab )
        {
            if( tab.Text.Trim().Equals( Langs.MAIN_TAB_PAGE_EXIT ) )
            {
                ProfilePage.UpdatePreference();

                if( DialogResult.OK == NMessageBox.Show( Langs.MESSAGE_EXIT, "RPPM", NMessageBoxButtons.OKCancel, MessageBoxIcon.Question ) )
                {
                    PerformClosing();
                }

                krbTabControl1.SelectTab( deSelectedTab );
            }

            if( tab.Text.Trim().Equals( Langs.MAIN_TAB_PAGE_RUN_PROFILE ) )
            {
                uiProfilePage.NotifyGlobalLanguageChanged();
                uiProfilePage.InitializeProfileData();
                uiProfilePage.UpdateChartReversed( PREF.Get().RightToLeft );

                uiSettingPage.SetZoneSerise();
            }
            else if( tab.Text.Trim().Equals( Langs.MAIN_TAB_PAGE_SETTING ) )
            {
                uiSettingPage.ChangeGlobalLanguage();
            }
            else if( tab.Text.Trim().Equals( Langs.MAIN_TAB_PAGE_VIEW_PROFILE ) )
            {
                uiLogViewPage.ChangeGlobalLanguage();
            }
        }

        public void ChangeMultiTaskWindow()
        {
            if( Screen.AllScreens.Length > 1 )
            {
                ChangeMainWindow();
                return;
            }
            if( uiMultiTaskWindow == null )
            {
                uiMultiTaskWindow = new UiMultiTaskView( this );
            }
            if( !uiMultiTaskWindow.Visible )
            {
                uiMultiTaskWindow.ShowDialog( this );
                if( Screen.AllScreens.Length <= 1 )
                    SendNaviMode();
            }
        }

        public void ChangeMainWindow()
        {
            if( uiMultiTaskWindow != null && uiMultiTaskWindow.Visible )
            {
                uiMultiTaskWindow.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            }
        }
    }
}