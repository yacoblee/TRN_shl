using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;
using System.Collections;
using System.Runtime.InteropServices;
using NamkangControls;
using TSM_Reflow.Controls;
using System.Net;
using System.Net.Sockets;
using System.Globalization;
using System.Threading;
using TsmReference;

namespace TSM_Reflow
{
    public partial class ConfigurationDialog
    {
        private void ExitZone_Initialize()
        {
            try
            {
                TxtExitZoneSetMin.Controls[0].Visible = false;
                TxtExitZoneSetMax.Controls[0].Visible = false;
            }
            catch (Exception)
            {
                
            }
        }

        private void chkUseExitZone_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                InitializeTCChannels();

                HeatStep_Validated();

                var cbx = sender as CheckBox;
                TxtExitZoneSetMin.Visible = chkUseExitZone.Checked;
                TxtExitZoneSetMax.Visible = chkUseExitZone.Checked;

                UpdateVisibleTblTempOffset();
            }
            catch (Exception)
            {
            }
        }


    }
}
