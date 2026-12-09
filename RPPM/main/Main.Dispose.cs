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
        /* PERFORMING CLOSING PROCEDURE */
        void PerformClosing()
        {
            StopStatusUpdateTimer();

            Settings.Save( Pref );

            CloseAllDialog();

            this.Close();
            this.Dispose();
        }

        private void CloseAllDialog()
        {
            CloseMmiLinkSocket();

            DisposeRppmCom();

            CloseNavigator();
        }

        private void CloseNavigator()
        {
            if( uiMultiTaskWindow != null )
            {
                uiMultiTaskWindow.Close();
                uiMultiTaskWindow = null;
            }
        }


    }
}
