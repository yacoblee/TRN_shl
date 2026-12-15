using JLTech.Dialog;

using KeyenceCommandEthernet;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace JLTech
{
    public class JLTech
    {
        //private NLogger6 log;

        private KeyenceCommandEthernet.KeyenceCommandEthernet scanner;
        private IRF reflow;
        private System.Timers.Timer scanTimer;
        private SettingForm settingForm;
        private StatusForm statusForm;

        private ToolStripMenuItem menuSetting;

        private string preBarcode;
        private bool preScanSignal;

        public JLTech(IRF reflow)
        {
            //log = new NLogger6(@"Logs\JLTech", @"JLTech");
            Logs.Get.JLTech.Info("[initialize]");

            this.reflow = reflow;
            this.reflow.AlarmResetButtonClicked += Reflow_AlarmResetButtonClicked;

            InitializeMenuSetting();

            ShowNewStatusForm();

            reflow.WriteD1206_04_SmemaBlock(Lane.All, true);
        }

        public void Dispose()
        {
            try
            {
                Logs.Get.JLTech.Info("[dispose]");

                reflow.WriteD1206_04_SmemaBlock(Lane.All, false);

                reflow.AlarmResetButtonClicked -= Reflow_AlarmResetButtonClicked;

                DisposeScanTimer();

                DisposeScanner();

                DisposeMenuSetting();

                DisposeStatusForm();
            }
            catch (Exception ex)
            {
                reflow?.DebugLog?.Error(ex);
            }

        }

        public void StartNew()
        {
            Logs.Get.JLTech.Info("[start new]");

            reflow.WriteD1206_04_SmemaBlock(Lane.All, true);

            StartNewScanner();

            StartNewScanTimer();
        }

        private void Reflow_AlarmResetButtonClicked(object s, params object[] e)
        {
            preBarcode = null;
            preScanSignal = false;
        }

        #region scanner
        private void StartNewScanner()
        {
            if (scanner == null)
            {
                scanner = new KeyenceCommandEthernet.KeyenceCommandEthernet(0, DAT.Get.ScannerIP, DAT.Get.ScannerPort.ToString());
                scanner.Connected += Scanner_PortOpened;
                scanner.MessageReceived += Scanner_MessageReceived;
                scanner.MessageSent += Scanner_MessageSent;

                scanner.BeginSocket();
            }
        }

        private void DisposeScanner()
        {
            if (scanner != null)
            {
                try
                {
                    scanner.Dispose();
                    scanner = null;
                }
                catch (Exception)
                {
                }
            }
        }

        private void Scanner_PortOpened(object s, bool connected)
        {
            Logs.Get.JLTech.Info($"[scanner connected] {connected}");

            statusForm.SetConnected(connected);
        }

        private void Scanner_MessageReceived(object s, string barcode)
        {
            Logs.Get.JLTech.Info($"[R] {barcode}");


            if (preBarcode != barcode)
            {
                preBarcode = barcode;

                statusForm.SetBarcode(barcode);


                if (barcode.IsNullOrEmpty() || barcode == "ERROR")
                {
                    reflow?.WriteDM(DM.D1277_MotorAndScannerAlarmButton, 0.SetBit(1));
                }
                else
                {
                    reflow?.SavePvLogFile(DAT.Get.LogDirPath, barcode);
                    reflow?.WriteD1206_12_SmemaPulse(Lane.All);
                }
            }
        }

        private void Scanner_MessageSent(object s, string message)
        {
            Logs.Get.JLTech.Info($"[S] {message}");
        }
        #endregion

        #region scan timer
        private void StartNewScanTimer()
        {
            if (scanTimer == null)
            {
                scanTimer = new System.Timers.Timer();

                scanTimer.Interval = DAT.Get.ScannerScanInterval * 1000;
                scanTimer.AutoReset = true;
                scanTimer.Elapsed += ScanTimer_Elapsed;

                scanTimer.Start();
            }
        }

        private void DisposeScanTimer()
        {
            if (scanTimer != null)
            {
                try
                {
                    scanTimer.Stop();
                    scanTimer.Elapsed -= ScanTimer_Elapsed;
                    scanTimer.Dispose();
                    scanTimer = null;
                }
                catch (Exception)
                {
                }
            }
        }

        private void ScanTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            var scanSignal = reflow?.DMemory[(int)DM.D6100_IO_00].IsBitOn(1);
            if (preScanSignal != scanSignal)
            {
                preScanSignal = (bool)scanSignal;

                if (preScanSignal)
                {
                    scanner?.DoScan();
                }
            }
        }
        #endregion

        #region dialog

        private void ShowSettingForm()
        {
            if (reflow.MainForm.InvokeRequired)
            {
                reflow.MainForm.Invoke(new Action(() => ShowSettingForm()));
                return;
            }

            if (settingForm == null)
            {
                settingForm = new SettingForm();

                var result = settingForm.ShowDialog(reflow.MainForm);
                if (result == DialogResult.OK)
                {
                    if (settingForm.IsSettingChanged)
                    {
                        DisposeScanTimer();

                        DisposeScanner();

                        if (DAT.Get.ScannerEnabled)
                        {
                            reflow.WriteD1206_04_SmemaBlock(Lane.All, true);
                            StartNewScanner();

                            StartNewScanTimer();
                        }
                        else
                        {
                            reflow.WriteD1206_04_SmemaBlock(Lane.All, false);
                        }
                    }
                }
                settingForm.Dispose();
                settingForm = null;
            }
        }
        #endregion

        #region ui
        private void InitializeMenuSetting()
        {
            if (menuSetting == null)
            {
                menuSetting = new ToolStripMenuItem();
                menuSetting.Text = "JL Tech Setting";
                menuSetting.Click += MenuSetting_Click;

                reflow.AddMenu(menuSetting);
            }
        }

        private void DisposeMenuSetting()
        {
            if (menuSetting != null)
            {
                try
                {
                    reflow.RemoveMenu(menuSetting);

                    menuSetting.Dispose();
                    menuSetting = null;
                }
                catch (Exception)
                {
                }
            }
        }

        private void MenuSetting_Click(object sender, EventArgs e)
        {
            ShowSettingForm();
        }
        #endregion

        #region status form
        private void ShowNewStatusForm()
        {
            if (statusForm == null)
            {
                statusForm = new StatusForm();
                statusForm.Location = DAT.Get.StatusFormLocation;
                statusForm.Show(reflow.MainForm);
            }
        }

        private void DisposeStatusForm()
        {
            if (statusForm != null)
            {
                try
                {
                    DAT.Get.StatusFormLocation = statusForm.Location;
                    DAT.Set();

                    statusForm.Dispose();
                    statusForm = null;
                }
                catch (Exception)
                {
                }
            }
        }
        #endregion
    }
}
