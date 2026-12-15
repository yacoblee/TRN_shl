using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace TsmStandard.BarcodeSystem
{
    /// <summary>
    /// 바코드와 레시피 이름을 비교하여 자동 제품 투입(옵션) 및 자동 레시피 변경 기능(옵션)
    /// 바코드 리딩(옵션) + 자동 제품 투입(옵션) + 자동 레시피 변경(옵션).
    /// 투입/배출 이벤트 로그 추가. (옵션)
    /// </summary>
    public class BarcodeSystem
    {
        #region Events
        public event TEvent<string> PassPCB;
        public event TEvent ScannerAlarmed;
        public event TEvent<bool> BlockPCB;
        public event TEvent<string> ChangeJob;
        public event TEvent<bool> InputEventLogEnabledChanged;
        public event TEvent<bool> OutputEventLogEnabledChanged;
        #endregion

        #region Variables
        public string JobName { get; set; }

        public SettingsDialog dlgSettings { get; set; }
        private AutoClosingPopupForm1 dlgBarcodePopup;

        public ToolStripLabel lblBarcodeDisplay { get; set; }

        public ToolStripMenuItem menuMain { get; set; }
        public ToolStripMenuItem menuSettings { get; set; }
        public ToolStripMenuItem menuLog { get; set; }

        private KeyenceCommandEthernet.KeyenceCommandEthernet _keyenceSocket;
        private System.Timers.Timer _keyenceScanTimer;

        private IRF _rf;
        private string _oldBarcode;
        #endregion

        public BarcodeSystem(IRF rf, string recipeName)
        {
            Logs.Get.StdBcdSys.Info($"[BarcodeSystem]");

            _rf = rf;
            _rf.AlarmResetButtonClicked += _rf_AlarmResetButtonClicked;
            _rf.MmiInitialized += _rf_MmiInitialized;

            JobName = recipeName;

            InitializeUI();

            Logs.Get.StdBcdSys.Info("Initialized");
        }

        private void _rf_MmiInitialized(object s, params object[] e)
        {
            OnBlockPCB(CFG.Get().UseAutoPcbControl);
        }

        private void _rf_AlarmResetButtonClicked(object s, params object[] e)
        {
            _oldBarcode = "";
            OnUpdateBarcode("");
        }

        public void Dispose()
        {
            OnBlockPCB(false);

            _rf.AlarmResetButtonClicked -= _rf_AlarmResetButtonClicked;
            _rf.MmiInitialized -= _rf_MmiInitialized;
            
            DisposeUI();

            Logs.Get.StdBcdSys.Info("Disposed");
        }

        public void BeginSocket()
        {
            if (CFG.Get().UseScanner)
            {
                InitializeKeyenceScannerSocket();
                InitializeKeyenceScanTimer();
            }

            Logs.Get.StdBcdSys.Info("Began Socket");
        }

        public void EndSocket()
        {
            DisposeKeyenceScanTimer();
            DisposeKeyenceScannerSocket();

            Logs.Get.StdBcdSys.Info("Ended Socket");
        }

        private void InitializeUI()
        {
            if (dlgBarcodePopup == null)
            {
                dlgBarcodePopup = new AutoClosingPopupForm1("", 3000);
            }

            if (menuMain == null)
            {
                menuMain = new ToolStripMenuItem("[Barcode System]");

                _rf.AddMenu(menuMain);
            }
            if (menuSettings == null)
            {
                menuSettings = new ToolStripMenuItem("Barcode System");
                menuSettings.Click += menuSettings_Click;

                menuMain.DropDownItems.Add(menuSettings);
            }
            if (menuLog == null)
            {
                menuLog = new ToolStripMenuItem("Log");
                menuLog.Click += menuLog_Click;

                menuMain.DropDownItems.Add(menuLog);
            }

            if (lblBarcodeDisplay == null)
            {
                lblBarcodeDisplay = new ToolStripLabel("BARCODE");
                lblBarcodeDisplay.Font = new System.Drawing.Font("맑은 고딕", 15, System.Drawing.FontStyle.Bold);
                lblBarcodeDisplay.BackColor = System.Drawing.Color.DarkRed;
            }
        }

        private void DisposeUI()
        {
            if (dlgBarcodePopup != null)
            {
                dlgBarcodePopup.Dispose();
                dlgBarcodePopup = null;
            }

            if (menuMain != null)
            {
                _rf.RemoveMenu(menuMain);

                menuMain.DropDownItems.Remove(menuSettings);
                menuMain.DropDownItems.Remove(menuLog);
                menuMain.Dispose();
                menuMain = null;
            }
            if (menuSettings != null)
            {
                menuSettings.Dispose();
                menuSettings.Click -= menuSettings_Click;
                menuSettings = null;
            }
            if (menuLog != null)
            {
                menuLog.Click -= menuLog_Click;
                menuLog.Dispose();
                menuLog = null;
            }

            if (lblBarcodeDisplay != null)
            {
                lblBarcodeDisplay.Dispose();
                lblBarcodeDisplay = null;
            }

        }

        private bool IsPcbOk(string barcode)
        {
            try
            {
                var bcdSubString = barcode.Substring( CFG.Get().BcdStartIndex, CFG.Get().BcdLength );

                return JobName.Contains(bcdSubString);
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private void menuSettings_Click(object sender, EventArgs e)
        {
            Logs.Get.StdBcdSys.Info("Show the settings dialog.");

            dlgSettings = new SettingsDialog();
            dlgSettings.Applied += dlgSettings_Applied;
            dlgSettings?.Show();
        }

        private void menuLog_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Logs.Get.StdBcdSys.GetLogFilePath());
            }
            catch (Exception ex)
            {
                Logs.Get.StdBcdSys.Error(ex);
            }
        }

        private void dlgSettings_Applied(object s, params object[] e)
        {
            Logs.Get.StdBcdSys.Info("Settings applied");

            OnBlockPCB(CFG.Get().UseAutoPcbControl);

            EndSocket();
            BeginSocket();

            OnUseInputEventLog(CFG.Get().UseInputEventLog);
            OnUseOutputEventLog(CFG.Get().UseOutputEventLog);
        }

        #region _keyenceScanTimer

        private void InitializeKeyenceScanTimer()
        {
            if (_keyenceScanTimer == null)
            {
                _keyenceScanTimer = new System.Timers.Timer(CFG.Get().ScanIntervalSec * 1000);
                _keyenceScanTimer.Elapsed += _keyenceScanTimer_Elapsed;
                _keyenceScanTimer.Start();
            }
        }

        private void DisposeKeyenceScanTimer()
        {
            if (_keyenceScanTimer != null)
            {
                _keyenceScanTimer.Stop();
                _keyenceScanTimer.Elapsed -= _keyenceScanTimer_Elapsed;
                _keyenceScanTimer.Dispose();
                _keyenceScanTimer = null;
            }
        }

        private void _keyenceScanTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            _keyenceSocket?.DoScan();
        }

        #endregion

        #region KeyenceSocket Event Handlers

        private void InitializeKeyenceScannerSocket()
        {
            if (_keyenceSocket == null)
            {
                //keyenceSocket = new KeyenceIOEthernet.KeyenceIOEthernet(0, SV.Get().ScannerIP, SV.Get().ScannerPort);
                //keyenceSocket.Connected += KeyenceSocket_Connected;
                //keyenceSocket.DataReceived += KeyenceSocket_DataReceived;
                //keyenceSocket.ErrorReceived += KeyenceSocket_ErrorReceived;
                //keyenceSocket.InitializeAndStart();

                _keyenceSocket = new KeyenceCommandEthernet.KeyenceCommandEthernet(0, CFG.Get().ScannerIP, CFG.Get().ScannerPort.ToString());
                _keyenceSocket.Connected += KeyenceSocket_Connected;
                _keyenceSocket.MessageReceived += KeyenceSocket_DataReceived;
                _keyenceSocket.BeginSocket();
            }
        }

        private void DisposeKeyenceScannerSocket()
        {
            if (_keyenceSocket != null)
            {
                //keyenceSocket.Dispose();
                //keyenceSocket.Connected -= KeyenceSocket_Connected;
                //keyenceSocket.DataReceived -= KeyenceSocket_DataReceived;
                //keyenceSocket.ErrorReceived -= KeyenceSocket_ErrorReceived;
                //keyenceSocket = null;

                _keyenceSocket. EndSocket();
                _keyenceSocket.Dispose();
                _keyenceSocket = null;
            }
        }

        private void KeyenceSocket_Connected(object s, bool connected)
        {
            if (_rf.MainForm.InvokeRequired)
            {
                _rf.MainForm.Invoke(new Action(() => KeyenceSocket_Connected(s, connected)));
                return;
            }
            Logs.Get.StdBcdSys.Info($"Scanner connected : {connected}");
            if (connected)
            {
                lblBarcodeDisplay.BackColor = System.Drawing.Color.ForestGreen;

                OnUseInputEventLog(CFG.Get().UseInputEventLog);
                OnUseOutputEventLog(CFG.Get().UseOutputEventLog);
            }
            else
            {
                lblBarcodeDisplay.BackColor = System.Drawing.Color.DarkRed;
            }
        }

        private void KeyenceSocket_DataReceived(object s, string barcode)
        {
            Logs.Get.StdBcdSys.Info($"Barcode Received : {barcode}");
            if (_oldBarcode == barcode)
            {
                return;
            }

            if (!string.IsNullOrEmpty(barcode))
            {
                _oldBarcode = barcode;
                OnUpdateBarcode(barcode);

                if (barcode == "ERROR")
                {
                    return;
                }

                var ok = IsPcbOk(barcode);
                if (ok)
                {
                    OnPassPCB(barcode);
                }
                else
                {
                    OnScannerAlarmed();
                    if (CFG.Get().UseAutoJobChange)
                    {
                        var barcodeSubString = barcode.Substring(CFG.Get().BcdStartIndex, CFG.Get().BcdLength);
                        var recipeList = _rf.Pv.JobNames;
                        var changeRecipe = "";
                        foreach (var recipe in recipeList)
                        {
                            if (recipe.ToUpper().StartsWith(barcodeSubString.ToUpper()))
                            {
                                changeRecipe = recipe;
                                break;
                            }
                        }
                        if (changeRecipe.IsNullOrEmpty())
                        {
                            //MsgBox2.ShowDialog("TSM Reflow", "Recipe does NOT exist.", "OK");
                        }
                        else
                        {
                            OnChangeJob(changeRecipe);
                        }
                    }
                }
            }
        }

        #endregion

        #region Events

        protected virtual void OnPassPCB(string barcode)
        {
            Logs.Get.StdBcdSys.Info($"Pass PCB : {barcode}");
            PassPCB?.Invoke(this, barcode);
        }

        protected virtual void OnScannerAlarmed()
        {
            ScannerAlarmed?.Invoke(this);
        }

        protected virtual void OnBlockPCB(bool block)
        {
            Logs.Get.StdBcdSys.Info($"Block PCB : {block}");
            BlockPCB?.Invoke(this, block);
        }

        protected virtual void OnChangeJob(string job)
        {
            Logs.Get.StdBcdSys.Info($"Job Change : {job}");
            if (CFG.Get().UseAutoJobChange)
            {
                ChangeJob?.Invoke(this, job);
            }
        }

        protected virtual void OnUpdateBarcode(string barcode)
        {
            if (_rf.MainForm.InvokeRequired)
            {
                _rf.MainForm.Invoke(new Action(() => OnUpdateBarcode(barcode)));
                return;
            }
            if (string.IsNullOrEmpty(barcode))
                return;
            lblBarcodeDisplay.Text = barcode;
        }

        protected virtual void OnUseInputEventLog(bool use)
        {
            Logs.Get.StdBcdSys.Info($"Setting Changed - Use input event log : {use}");
            InputEventLogEnabledChanged?.Invoke(this, use);
        }

        protected virtual void OnUseOutputEventLog(bool use)
        {
            Logs.Get.StdBcdSys.Info($"Setting Changed - Use output event log : {use}");
            OutputEventLogEnabledChanged?.Invoke(this, use);
        }

        #endregion
    }
}
