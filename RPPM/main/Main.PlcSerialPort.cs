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
        public void RestartRppmCom()
        {
            _rppmCom?.ChangeSettings(Pref.SetSequencer, Pref.SetN2SensorNo, Pref.SetN2SensorFRQ, Pref.SetN2DataReadTime, Pref.SetN2DataReadEndTime, Pref.SetAutoRotateValue);
        }

        private void InitializeRppmCom()
        {
            if(_rppmCom == null)
            {
                _rppmCom = new RppmSerialPort();
                _rppmCom.Timeout += RppmCom_Timeout;
                _rppmCom.Receive += RppmCom_Receive;
                _rppmCom.ChangeSettings(Pref.SetSequencer, Pref.SetN2SensorNo, Pref.SetN2SensorFRQ, Pref.SetN2DataReadTime, Pref.SetN2DataReadEndTime, Pref.SetAutoRotateValue);
            }
        }

        private void DisposeRppmCom()
        {
            if(_rppmCom != null)
            {
                _rppmCom.Stop();
                _rppmCom.Timeout -= RppmCom_Timeout;
                _rppmCom.Receive -= RppmCom_Receive;
                _rppmCom.Dispose();
                _rppmCom = null;
            }
        }

        private void RppmCom_Timeout(bool timeout)
        {
            if(InvokeRequired)
            {
               this?.Invoke(new Action<bool>(RppmCom_Timeout), timeout);
            }
            else
            {
                uiProfilePage?.RppmSerialPort_ErrorReceived(timeout);
            }
        }

        private void RppmCom_Receive(int cycle, string value)
        {
            if(InvokeRequired)
            {
               this?.Invoke(new Action<int, string>(RppmCom_Receive), cycle, value);
            }
            else
            {
                uiProfilePage?.RppmSerialPort_DataReceived(cycle, value);
            }
        }
    }
}
