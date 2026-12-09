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
    public partial class Main
    {
        private Timer mmiLinkingTimer;

        private NSocketClient mmiLinker;

        private void InitializeTsmActiveSocket( bool showingMMI )
        {
            mmiLinker = new NSocketClient( NSocketUtils.TSM_RPPMS_NAME, showingMMI );
            mmiLinker.ClientRead += new NSocketClient.ClientReadHandler( uiProfilePage.MmiSocket_DataReceived );
            mmiLinker.ClientConnection += new NSocketClient.ClientConnectionHandler( uiProfilePage.NotifyMmiLinkStatus );
            mmiLinker.Start();
        }

        public void SendRequestJobName()
        {
            if( mmiLinker != null )
            {
                mmiLinker.Send( NSocketUtils.JOB_NAME );
                //RppmLogger.Info( $"[RPPM -> MMI] {NSocketUtils.JOB_NAME}" );
            }
        }

        public void SendSensorData( string sensorValues )
        {
            if( mmiLinker != null && sensorValues != null && sensorValues.Length > 0 )
            {
                mmiLinker.Send( NSocketUtils.RPPM_SensorData + sensorValues );
                //RppmLogger.Info( $"[RPPM -> MMI] {NSocketUtils.RPPM_SensorData + sensorValues}" );
            }
        }

        public void SendSpecError( bool error )
        {
            if( mmiLinker != null )
            {
                mmiLinker.SendRPPMSpecError( error );
                //RppmLogger.Info( $"[RPPM -> MMI] {NSocketUtils.RPPM_SPEC_ERROR + (error ? "1" : "0")}" );
            }
        }

        private void SendNaviMode()
        {
            if( mmiLinker != null && uiMultiTaskWindow.DialogResult == DialogResult.OK )
            {
                mmiLinker.SendNavigator();
                //RppmLogger.Info( $"[RPPM -> MMI] {NSocketUtils.SHOW_NAVIGATOR}" );
            }
        }

        private void InitializeTsmActiveSocketReconnectTimer()
        {
            if( mmiLinkingTimer == null )
            {
                mmiLinkingTimer = new Timer();
                mmiLinkingTimer.Interval = 2000;
                mmiLinkingTimer.Tick += new EventHandler( mmiLinkingTimer_Tick );
                mmiLinkingTimer.Enabled = true;
            }
        }

        private void mmiLinkingTimer_Tick( object sender, EventArgs e )
        {
            if( mmiLinker != null )
            {
                if( !mmiLinker.IsConnected() )
                {
                    mmiLinker.Start();
                }
                uiProfilePage.NotifyMmiLinkStatus( mmiLinker.IsConnected() );
            }
        }

        private void CloseMmiLinkSocket()
        {
            if( mmiLinker != null )
            {
                mmiLinker.SendRPPMSpecError( false );
                mmiLinker.SendClose();
                mmiLinker = null;

                //RppmLogger.Info( $"[MMI LINK S] {NSocketUtils.RPPM_SPEC_ERROR + "0"}" );
                //RppmLogger.Info( $"[MMI LINK S] {NSocketUtils.CLIENT_BYE}" );
            }
        }

    }
}
