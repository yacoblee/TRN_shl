using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference
{
    public partial class UiForm_AutoLoggingPopup1 : Form
    {
        private readonly NLogger<UiForm_AutoLoggingPopup1> logger;
        private bool _isAutoHideUsed = false;
        private int _hideTime = 3000;
        private System.Timers.Timer _hideTimer;

        public UiForm_AutoLoggingPopup1( string loggingDirPath, bool isAutoHideUsed = false, int hideTime = 3000 )
        {
            InitializeComponent();

            logger = NLogger<UiForm_AutoLoggingPopup1>.GetLogger( loggingDirPath );

            _isAutoHideUsed = isAutoHideUsed;
            _hideTime = hideTime;

            Initialize();
        }

        protected override void OnClosing( CancelEventArgs e )
        {
            _hideTimer?.Stop();
            base.OnClosing( e );
        }

        private void Initialize()
        {
            if( _isAutoHideUsed )
            {
                if( _hideTimer == null )
                {
                    _hideTimer = new System.Timers.Timer();
                    _hideTimer.Interval = _hideTime;
                    _hideTimer.AutoReset = false;
                    _hideTimer.Elapsed += _hideTimer_Elapsed;
                }
            }
        }

        private void _hideTimer_Elapsed( object sender, System.Timers.ElapsedEventArgs e )
        {
            this.Invoke( new Action( () =>
            {
                Hide();
            } ) );
        }

        public void ShowMessage( string message )
        {
            BeginInvoke( new Action( () =>
            {
                uiLbl_MessageDisplay.Text = message;
                logger.Info( message );
                Show();
                Select();
            } ) );
        }

        new public void Show()
        {
            base.Show();

            if( _isAutoHideUsed )
            {
                _hideTimer?.Start();
            }
        }
    }
}
