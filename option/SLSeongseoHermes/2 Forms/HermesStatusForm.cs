using HermesLib;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace SLSeongseoHermes
{
    public partial class HermesStatusForm : Form
    {
        public HermesStatusForm()
        {
            InitializeComponent();

            Location = CFG.Get.StateViewLocation;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            e.Cancel = true;
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);

            Location = this.GetLocationInMainMonitor();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            CFG.Get.StateViewLocation = Location;
            CFG.Set();
        }

        public void UpdateConnection(bool isFront, bool isFwd, bool isConnected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateConnection(isFront, isFwd, isConnected)));
                return;
            }

            if (isFront)
            {
                if (isFwd)
                {
                    picFwd1Connected.BackgroundImage = isConnected ?
                        Properties.Resources.HermesOn :
                        Properties.Resources.HermesOff;
                }
                else
                {
                    picBwd1Connected.BackgroundImage = isConnected ?
                        Properties.Resources.HermesOn :
                        Properties.Resources.HermesOff;
                }
            }
            else
            {
                if (isFwd)
                {
                    picFwd2Connected.BackgroundImage = isConnected ?
                        Properties.Resources.HermesOn :
                        Properties.Resources.HermesOff;
                }
                else
                {
                    picBwd2Connected.BackgroundImage = isConnected ?
                        Properties.Resources.HermesOn :
                        Properties.Resources.HermesOff;
                }
            }
        }

        public void UpdateMachineReady(bool isFront, bool isFwd, bool isMachineReady)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateMachineReady(isFront, isFwd, isMachineReady)));
                return;
            }

            if (isFront)
            {
                if (isFwd)
                {
                    picFwd1MachineReady.BackgroundImage = isMachineReady ? 
                        Properties.Resources.MachineReadyOn : 
                        Properties.Resources.MachineReadyOff;
                }
                else
                {
                    picBwd1MachineReady.BackgroundImage = isMachineReady ?
                        Properties.Resources.MachineReadyOn :
                        Properties.Resources.MachineReadyOff;
                }
            }
            else
            {
                if (isFwd)
                {
                    picFwd2MachineReady.BackgroundImage = isMachineReady ?
                        Properties.Resources.MachineReadyOn :
                        Properties.Resources.MachineReadyOff;
                }
                else
                {
                    picBwd2MachineReady.BackgroundImage = isMachineReady ?
                        Properties.Resources.MachineReadyOn :
                        Properties.Resources.MachineReadyOff;
                }
            }
        }
    }
}
