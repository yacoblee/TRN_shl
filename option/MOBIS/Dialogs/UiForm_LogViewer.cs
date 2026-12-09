using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace MOBIS.Dialogs
{
    public partial class UiForm_LogViewer : Form
    {
        private readonly int MAX_LOG_COUNT = 500;

        private bool _PLCState;
        private bool _MESState;
        private List<string> _MessageBuffer = new List<string>();
        private bool _isClosing = false;

        public UiForm_LogViewer()
        {
            InitializeComponent();
        }

        protected override void OnShown( EventArgs e )
        {
            base.OnShown( e );

            _isClosing = false;

            UpdateUI();
        }

        protected override void OnClosing( CancelEventArgs e )
        {
            base.OnClosing( e );
            _isClosing = true;
        }

        private void UpdateUI()
        {
            if( !IsHandleCreated ) return;

           this?.Invoke( new Action( () => {
                if( _MESState )
                {
                    uiLbl_MESState.Text = "Connected";
                }
                else
                {
                    uiLbl_MESState.Text = "Waiting..";
                }

                if( _PLCState )
                {
                    uiLbl_PLCState.Text = "Connected";
                }
                else
                {
                    uiLbl_PLCState.Text = "Waiting..";
                }

                if( uiTxt_LogView != null )
                {
                    uiTxt_LogView.Lines = _MessageBuffer.ToArray();
                    uiTxt_LogView.Select( uiTxt_LogView.Text.Length, 0 );
                    uiTxt_LogView.ScrollToCaret();
                }
            } ) );
        }

        public void SetMESState( bool linked )
        {
            _MESState = linked;
        }

        public void SetPLCState( bool linked )
        {
            _PLCState = linked;
        }

        public void AddLog( string log )
        {
            if( _MessageBuffer == null ) _MessageBuffer = new List<string>();

            _MessageBuffer.Add( $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}\t{log}" );
            if( _MessageBuffer.Count > MAX_LOG_COUNT )
            {
                _MessageBuffer.RemoveAt( 0 );
            }

            try
            {
                if( IsHandleCreated )
                {
                   this?.Invoke( new Action( () => {
                        if( uiTxt_LogView != null )
                        {
                            uiTxt_LogView.SuspendLayout();
                            uiTxt_LogView.Lines = _MessageBuffer.ToArray();
                            if( uiChk_LogTrace.Checked )
                            {
                                uiTxt_LogView.Select( uiTxt_LogView.Text.Length, 0 );
                                uiTxt_LogView.ScrollToCaret();
                                uiTxt_LogView.ResumeLayout();
                            }
                        }
                    } ) );
                }
            }
            catch( Exception )
            {

            }
        }
    }
}
