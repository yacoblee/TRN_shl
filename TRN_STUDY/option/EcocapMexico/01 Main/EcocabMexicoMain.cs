using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TsmReference;
using KeyenceCommandEthernet;
using System.Windows.Forms;
using System.Diagnostics;
using System.Timers;
using System.Drawing;
using EcocabMexico._02_Dialog;
using System.Runtime.CompilerServices;

namespace EcocabMexico
{
    public class EcocabMexicoMain
    {
        private IRF _rf;
        private System.Timers.Timer _scanTimer;

        private ToolStripMenuItem menuMain;
        private ToolStripMenuItem menuSetting;
        private ToolStripMenuItem menuMatching;
        private ToolStripMenuItem menuLog;

        private StateForm frmStateView;

        private KeyenceCommandEthernet.KeyenceCommandEthernet _keyenceSocket;
        private string _oldBarcode;

        public EcocabMexicoMain(IRF rf)
        {
            _rf = rf;
            _rf.GlobalLanguageChanged += RF_GlobalLanguageChanged;
            _rf.AlarmResetButtonClicked += RF_AlarmResetButtonClicked;

            Langs.Culture = _rf.Culture;

            InitializeMenus();
            InitializeScanTimer();
            InitializeFrmStateView();

            Logs.Get.EcocapMx.Info("Initialized");
        }
        public void Dispose()
        {
            if (_rf != null)
            {
                _rf.GlobalLanguageChanged -= RF_GlobalLanguageChanged;
                _rf.AlarmResetButtonClicked -= RF_AlarmResetButtonClicked;

                _rf.WriteD1206_04_SmemaBlock(Lane.All, false);
            }

            DisposeFrmStateView();
            DisposeScanTimer();
            DisposeMenus();

            Logs.Get.EcocapMx.Info("disposed");
        }
        public void Begin()
        {
            try
            {
                InitializeKeyenceSocket();

                Logs.Get.EcocapMx.Info("began");
            }
            catch (Exception ex)
            {
                Logs.Get.EcocapMx.Error(ex);
                throw ex;
            }
        }
        public void End()
        {
            DisposeKeyenceSocket();
            Logs.Get.EcocapMx.Info("ended");
        }

        private void RF_AlarmResetButtonClicked(object s, params object[] e)
        {
            _oldBarcode = "";
            frmStateView?.UpdateBarcode("");

            Logs.Get.EcocapMx.Info("alarm reset button clicked");
        }
        private void RF_GlobalLanguageChanged(object s, System.Globalization.CultureInfo culture)
        {
            TsmLangs.Culture = culture;
            Langs.Culture = culture;

            Logs.Get.EcocapMx.Info("global language changed");
        }

        private void InitializeFrmStateView()
        {
            if (frmStateView == null)
            {
                frmStateView = new StateForm();
                frmStateView.UpdateRecipe(_rf.Pv.JobFileName);
                frmStateView.Show(_rf.MainForm);

                frmStateView.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - frmStateView.Width, Screen.PrimaryScreen.WorkingArea.Top);
                frmStateView.Height = Screen.PrimaryScreen.WorkingArea.Height;

                _rf.ChangeMainFormLocation(new Point(0, 0));
                _rf.ChangeMainFormWidth(Screen.PrimaryScreen.WorkingArea.Width - frmStateView.ClientSize.Width);
                _rf.ChangeMainFormHeight(Screen.PrimaryScreen.WorkingArea.Height);
            }
        }
        private void DisposeFrmStateView()
        {
            if (frmStateView != null)
            {
                frmStateView.Close();
                frmStateView.Dispose();
                frmStateView = null;

                _rf.ChangeMainFormWidth(Screen.PrimaryScreen.WorkingArea.Width);
            }
        }

        private void InitializeScanTimer()
        {
            if (_scanTimer == null)
            {
                _scanTimer = new System.Timers.Timer();
                _scanTimer.AutoReset = true;
                _scanTimer.Interval = (double)SV.Get.ScanInterval * 1000d;
                _scanTimer.Elapsed += ScanTimer_Elapsed;
            }
        }
        private void DisposeScanTimer()
        {
            if (_scanTimer != null)
            {
                _scanTimer.Stop();
                _scanTimer.Elapsed -= ScanTimer_Elapsed;
                _scanTimer.Dispose();
                _scanTimer = null;
            }
        }
        private void ScanTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            _keyenceSocket?.DoScan();
        }



        private void InitializeMenus()
        {
            if (menuMain == null)
            {
                menuSetting = new ToolStripMenuItem("Setting");
                menuSetting.Click += MenuSetting_Click;

                menuMatching = new ToolStripMenuItem("Matching Barcode");
                menuMatching.Click += MenuMatching_Click;

                menuLog = new ToolStripMenuItem("Log");
                menuLog.Click += MenuLog_Click;

                menuMain = new ToolStripMenuItem("[Ecocap]");
                menuMain.DropDownItems.Add(menuSetting);
                menuMain.DropDownItems.Add(menuMatching);
                menuMain.DropDownItems.Add(menuLog);

                _rf.AddMenu(menuMain);
            }
        }
        private void DisposeMenus()
        {
            if (menuMain != null)
            {
                _rf.RemoveMenu(menuMain);

                menuMain.DropDownItems.Remove(menuSetting);
                menuMain.DropDownItems.Remove(menuMatching);
                menuMain.DropDownItems.Remove(menuLog);
                menuMain.Dispose();
                menuMain = null;
            }

            if (menuSetting != null)
            {
                menuSetting.Click -= MenuSetting_Click;
                menuSetting.Dispose();
                menuSetting = null;
            }
            if (menuMatching != null)
            {
                menuMatching.Click -= MenuMatching_Click;
                menuMatching.Dispose();
                menuMatching = null;
            }

            if (menuLog != null)
            {
                menuLog.Click -= MenuLog_Click;
                menuLog.Dispose();
                menuLog = null;
            }
        }
        private void MenuSetting_Click(object sender, EventArgs e)
        {
            Logs.Get.EcocapMx.Info("Setting Menu clicked.");

            var dlg = new SettingForm();

            var result = dlg.ShowDialog();

            if (result == DialogResult.OK)
            {
                End();
                Begin();

                frmStateView?.UpdateUI();

                _rf?.WriteD1206_04_SmemaBlock(Lane.All, SV.Get.IsAutoPcbControlEnabled);

                Logs.Get.EcocapMx.Info("Setting Changed.");
            }
        }
        private void MenuMatching_Click(object sender, EventArgs e)
        {
            Logs.Get.EcocapMx.Info("Matching menu clicked.");
            var dlg = new MatchingDataRegisterForm(_rf.Pv.JobNamesNoExt);
            var res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                Logs.Get.EcocapMx.Info("Matching Data Changed.");
            }
        }
        private void MenuLog_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("baretail.exe", Logs.Get.EcocapMx.GetLogFilePath());

            Logs.Get.EcocapMx.Info("menu log clicked");
        }

        private void InitializeKeyenceSocket()
        {
            if (_keyenceSocket == null)
            {
                _keyenceSocket = new KeyenceCommandEthernet.KeyenceCommandEthernet(0, SV.Get.IP, SV.Get.Port.ToString());

                _keyenceSocket.Connected += KeyenceSocket_Connected;
                _keyenceSocket.MessageReceived += KeyenceSocket_MessageReceived;
                _keyenceSocket.MessageSent += KeyenceSocket_MessageSent;

                _keyenceSocket.BeginSocket();
            }
        }
        private void DisposeKeyenceSocket()
        {
            if (_keyenceSocket != null)
            {
                _keyenceSocket.EndSocket();
                _keyenceSocket.Dispose();
                _keyenceSocket = null;
            }
        }
        private void KeyenceSocket_Connected(object s, bool connected)
        {
            Logs.Get.EcocapMx.Info($"is connected : {connected}");
            frmStateView?.UpdateScannerState(connected);

            if (connected)
            {
                if (_scanTimer != null)
                {
                    _scanTimer.Interval = (double)SV.Get.ScanInterval * 1000d;
                    _scanTimer.Start();
                }
            }
            else
            {
                _scanTimer?.Stop();
            }
        }
        private void KeyenceSocket_MessageSent(object s, string message)
        {
        }
        private void KeyenceSocket_MessageReceived(object s, string message)
        {
            try
            {
                if (message != "ERROR")
                {
                    var barcode = message;
                    if (_oldBarcode != barcode)
                    {
                        _oldBarcode = barcode;
                        if (barcode.Length != 18)
                        {
                            _rf.WriteD1207_08_BarcodeError(Lane.All);
                            UpdateUI_Error(Langs.msg8);
                            return;
                        }
                        UpdateUI_Barcode(barcode);

                        var matchingRecipeNameNoExt = GetMatchingRecipeName(barcode);
                        if (matchingRecipeNameNoExt.IsNullOrEmpty())
                        {
                            _rf.WriteD1207_08_BarcodeError(Lane.All);
                            UpdateUI_Error(Langs.msg1);
                            return;
                        }

                        var isOk = _rf.Pv.JobFileName.GetFileNameNoExt() == matchingRecipeNameNoExt;
                        frmStateView?.UpdateRecipe(matchingRecipeNameNoExt);
                        frmStateView?.UpdatePass(isOk);
                        if (isOk)
                        {
                            // 제품 투입.
                            _rf.SetLatestBoardInfo(0, barcode);
                            _rf.WriteD1206_12_SmemaPulse(Lane.All);

                            UpdateUI_Notice(Langs.msg2);
                            return;
                        }
                        else
                        {
                            // 레시피 조회 후 레시피 변경.
                            if (SV.Get.IsAutoRecipeChangeEnabled)
                            {
                                if (_rf.Pv.JobNamesNoExt.Contains(matchingRecipeNameNoExt))
                                {
                                    _rf.ChangeJob(matchingRecipeNameNoExt);
                                    UpdateUI_Notice(Langs.msg3 + $"[{matchingRecipeNameNoExt}]");
                                    return;
                                }
                                else
                                {
                                    // 바코드 에러 발생 및 매칭 레시피가 없다고 메시지 출력.
                                    _rf.WriteD1207_08_BarcodeError(Lane.All);
                                    UpdateUI_Error(Langs.ThereAreNoMatchingRecipe);
                                    return;
                                }
                            }
                            else
                            {
                                // 바코드 에러 발생.
                                _rf.WriteD1207_08_BarcodeError(Lane.All);
                                UpdateUI_Error(Langs.msg4);
                                return;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logs.Get.EcocapMx.Error(ex);
            }
        }
        private string GetMatchingRecipeName(string barcode)
        {
            var splitBarcode = SplitBarcode(barcode);
            if (SV.Get.MatchingData.TryGetValue(splitBarcode, out string recipeName))
            {
                return recipeName;
            }
            else
            {
                return null;
            }
        }
        private string SplitBarcode(string barcode)
        {
            var splitBarcode = "";
            for (int i = 0; i < SV.Get.BarcodeDigits.Length; i++)
            {
                if (SV.Get.BarcodeDigits[i])
                {
                    splitBarcode += barcode[i];
                }
                else
                {
                    splitBarcode += ',';
                }
            }

            return splitBarcode.Remove(",");
        }

        private void UpdateUI_Barcode(string barcode)
        {
            if (_rf.MainForm.InvokeRequired)
            {
                _rf.MainForm.Invoke(new Action(() => UpdateUI_Barcode(barcode)));
                return;
            }

            Logs.Get.EcocapMx.Info($"Read Barcode : {barcode}");
            _rf.Notice($"Read Barcode : {barcode}");

            frmStateView?.UpdateBarcode(barcode);

            new AutoClosingPopupForm1(barcode, 3000, _rf.MainForm);
        }
        private void UpdateUI_Error(string msg)
        {
            if (_rf.MainForm.InvokeRequired)
            {
                _rf.MainForm.Invoke(new Action(() => UpdateUI_Error(msg)));
                return;
            }

            Logs.Get.EcocapMx.Info($"{msg}");
            _rf.Notice(msg);

            var dlg = new MsgBox2("TSM", msg, TsmLangs.OK);
            dlg.ShowDialog2(_rf.MainForm);
        }
        private void UpdateUI_Notice(string msg)
        {
            if (_rf.MainForm.InvokeRequired)
            {
                _rf.MainForm.Invoke(new Action(() => UpdateUI_Notice(msg)));
                return;
            }

            Logs.Get.EcocapMx.Info($"{msg}");
            _rf.Notice(msg);
        }
    }
}
