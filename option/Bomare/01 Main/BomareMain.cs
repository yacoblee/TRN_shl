using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;
using KeyenceCommandEthernet;
using System.Drawing;

namespace Bomare
{
    public class BomareMain
    {
        private KeyenceCommandEthernet.KeyenceCommandEthernet[] _scanners = new KeyenceCommandEthernet.KeyenceCommandEthernet[2];

        private System.Timers.Timer[] _scanTimers = new System.Timers.Timer[2];
        private IRF _rf;

        private ToolStripMenuItem menuMain;
        private ToolStripMenuItem menuSettings;
        private ToolStripMenuItem menuMatching;
        private ToolStripMenuItem menuLog;

        public StateView frmStateView;
        private BarcodViewForm frmBarcodeView1;
        private BarcodViewForm frmBarcodeView2;

        private string[] _newBarcode = new string[2];
        private string[] _changeJobNameNoExts = new string[2]; // 잡 체인지 후 바코드 정보 리셋을 자동으로 처리하기 위해 사용하는 변수이다.


        public BomareMain(IRF irf)
        {
            _rf = irf;
            _rf.GlobalLanguageChanged += _rf_GlobalLanguageChanged;
            _rf.PcbLoaded += _rf_PcbLoaded;
            _rf.ChangeJobCompleted += _rf_ChangeJobCompleted;

            _rf.WriteD1206_04_SmemaBlock(Lane.All, true);

            Langs.Culture = _rf.Culture;

            AddMenu();

            InitializeStateView();

            Logs.Get.Bomare.Info("initialize.");
        }

        public void Dispose()
        {
            DisposeStateView();

            RemoveMenu();

            End();

            _rf.GlobalLanguageChanged -= _rf_GlobalLanguageChanged;
            _rf.PcbLoaded -= _rf_PcbLoaded;
            _rf.ChangeJobCompleted -= _rf_ChangeJobCompleted;

            _rf.WriteD1206_04_SmemaBlock(Lane.All, false);

            Logs.Get.Bomare.Info("dispose.");
        }

        public void Begin()
        {
            End();

            InitializeScanner1();
            InitializeScanner2();

            Logs.Get.Bomare.Info("begin.");
        }

        public void End()
        {
            DisposeScanTimer1();
            DisposeScanTimer2();

            DisposeScanner1();
            DisposeScanner2();

            Logs.Get.Bomare.Info("end.");
        }

        #region Reflow Event

        private void _rf_GlobalLanguageChanged(object s, System.Globalization.CultureInfo culture)
        {
            Langs.Culture = culture;

            Logs.Get.Bomare.Info($"global language changed. culture is {culture}.");
        }

        private void _rf_PcbLoaded(object s, PCBInfo pcb)
        {
            if (SV.Get.UseSaveInputLog)
            {
                _rf.WritePvLog(pcb.BoardInfo);

                Logs.Get.Bomare.Info("pcb loaded. write pv log.");
            }
        }

        private void _rf_ChangeJobCompleted(object s, string jobNameNoExt)
        {
            if (_changeJobNameNoExts[0] == jobNameNoExt)
            {
                FrmStateView_Barcode1Reset();
            }
            else if(_changeJobNameNoExts[1] == jobNameNoExt)
            {
                FrmStateView_Barcode2Reset();
            }
            else
            {
                Logs.Get.Bomare.Error($"ChangeJobCompleted Error. {jobNameNoExt}. The completed recipe name is different from the name you want to change.");
            }
        }

        #endregion

        #region frmStateView

        private void InitializeStateView()
        {
            frmStateView = new StateView();
            frmStateView.Barcode1Reset += FrmStateView_Barcode1Reset;
            frmStateView.Barcode2Reset += FrmStateView_Barcode2Reset;
            frmStateView.Show(_rf.MainForm);
            frmStateView.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - frmStateView.Width, Screen.PrimaryScreen.WorkingArea.Top);
            frmStateView.Height = Screen.PrimaryScreen.WorkingArea.Height;

            _rf.ChangeMainFormLocation(new Point(0, 0));
            _rf.ChangeMainFormWidth(Screen.PrimaryScreen.WorkingArea.Width - frmStateView.ClientSize.Width);
            _rf.ChangeMainFormHeight(Screen.PrimaryScreen.WorkingArea.Height);

            Logs.Get.Bomare.Info($"state view initialized.");
        }

        private void DisposeStateView()
        {
            if (frmStateView != null)
            {
                frmStateView.Close();
                frmStateView.Barcode1Reset -= FrmStateView_Barcode1Reset;
                frmStateView.Barcode2Reset -= FrmStateView_Barcode2Reset;
                frmStateView.Dispose();
                frmStateView = null;
            }

            _rf.ChangeMainFormWidth(Screen.PrimaryScreen.WorkingArea.Width);

            Logs.Get.Bomare.Info($"state view disposed.");
        }

        private void FrmStateView_Barcode1Reset()
        {
            _newBarcode[0] = "";
            frmStateView.UpdateBarcode(Lane.Lane1, "");

            Logs.Get.Bomare.Info("Lane 1 : alarm reset button clicked. clear an old barcode. update empty barcode on frmStateView.");
        }

        private void FrmStateView_Barcode2Reset()
        {
            _newBarcode[1] = "";
            frmStateView.UpdateBarcode(Lane.Lane2, "");

            Logs.Get.Bomare.Info("Lane 2 : alarm reset button clicked. clear an old barcode. update empty barcode on frmStateView.");
        }

        private void frmStateView_UpdateScannerOn(Lane lane, bool on)
        {
            frmStateView.UpdateScannerOn(lane, on);
        }

        private void frmStateView_UpdateMachingBarcode(Lane lane, string matchingBarcode)
        {
            frmStateView.UpdateMatchingBarcode(lane, matchingBarcode);
        }

        private void frmStateView_UpdateJobName(Lane lane, string jobNameNoExt)
        {
            frmStateView.UpdateJobName(lane, jobNameNoExt);
        }

        private void frmStateView_UpdatePcbPass(Lane lane, bool pass)
        {
            frmStateView?.UpdatePcbPass(lane, pass);
        }

        private void frmStateView_UpdateBarcode(Lane lane, string barcode)
        {
            _rf.Notice($"Read Barcode : {lane}, {barcode}");

            frmStateView?.UpdateBarcode(lane, barcode);

            var barcodeView = lane == Lane.Lane1 ?
                frmBarcodeView1 :
                frmBarcodeView2;

            if (barcodeView == null ||
                !barcodeView.Visible ||
                barcodeView.IsDisposed)
            {
                barcodeView = new BarcodViewForm(true);
                barcodeView.StartPosition = FormStartPosition.Manual;
                barcodeView.Location = new Point(300, 200);
                barcodeView.ChangeBarcode($"[{lane}] {barcode}");
                barcodeView.Show(_rf.MainForm);
            }
            else
            {
                barcodeView.ChangeBarcode(barcode);
            }

            Logs.Get.Bomare.Info($"Read Barcode : {barcode}");
        }

        #endregion

        #region Scanner1

        private void InitializeScanner1()
        {
            if (_scanners[0] == null)
            {
                _scanners[0] = new KeyenceCommandEthernet.KeyenceCommandEthernet(0, SV.Get.IPs[0], SV.Get.Ports[0].ToString());

                _scanners[0].Connected += Scanner1_PortOpened;
                _scanners[0].MessageReceived += Scanner1_MessageReceived;
                _scanners[0].MessageSent += Scanner1_MessageSent;

                _scanners[0].BeginSocket();
            }

            Logs.Get.Bomare.Info($"Scanner #1. initialized. {SV.Get.IPs[0]}, {SV.Get.Ports[0]}");
        }

        private void DisposeScanner1()
        {
            if (_scanners[0] != null)
            {
                _scanners[0].EndSocket();
                _scanners[0].Dispose();
                _scanners[0] = null;
            }

            Logs.Get.Bomare.Info($"Scanner #1. disposed.");
        }

        private void Scanner1_PortOpened(object s, bool opened)
        {
            frmStateView_UpdateScannerOn(Lane.Lane1, opened);
            if (opened)
            {
                InitializeScanTimer1();
            }
            else
            {
                DisposeScanTimer1();
            }

            Logs.Get.Bomare.Info($"Scanner #1. connected = {opened}");
        }

        private void Scanner1_MessageSent(object s, string msg)
        {
            Logs.Get.Bomare.Info($"Scanner #1. message sent. => {msg}");
        }

        private void Scanner1_MessageReceived(object s, string msg)
        {
            if (_rf.MainForm.InvokeRequired)
            {
                _rf.MainForm.Invoke(new Action(() => Scanner1_MessageReceived(s, (string)msg)));
                return;
            }

            ProcessBarcode(Lane.Lane1, msg);
        }

        #endregion

        #region Scanner2

        private void InitializeScanner2()
        {
            if (_scanners[1] == null)
            {
                _scanners[1] = new KeyenceCommandEthernet.KeyenceCommandEthernet(1, SV.Get.IPs[1], SV.Get.Ports[1].ToString());

                _scanners[1].Connected += Scanner2_PortOpened;
                _scanners[1].MessageReceived += Scanner2_MessageReceived;
                _scanners[1].MessageSent += Scanner2_MessageSent;

                _scanners[1].BeginSocket();
            }

            Logs.Get.Bomare.Info($"Scanner #2. initialized.");
        }

        private void DisposeScanner2()
        {
            if (_scanners[1] != null)
            {
                _scanners[1].EndSocket();
                _scanners[1].Dispose();
                _scanners[1] = null;
            }

            Logs.Get.Bomare.Info($"Scanner #2. dispose.");
        }

        private void Scanner2_PortOpened(object s, bool opened)
        {
            frmStateView_UpdateScannerOn(Lane.Lane2, opened);
            if (opened)
            {
                InitializeScanTimer2();
            }
            else
            {
                DisposeScanTimer2();
            }

            Logs.Get.Bomare.Info($"Scanner #2 connected = {opened}");
        }

        private void Scanner2_MessageSent(object s, string msg)
        {
            Logs.Get.Bomare.Info($"Scanner #2. message sent. => {msg}");
        }

        private void Scanner2_MessageReceived(object s, string msg)
        {
            if (_rf.MainForm.InvokeRequired)
            {
                _rf.MainForm.Invoke(new Action(() => Scanner2_MessageReceived(s, msg)));
                return;
            }

            ProcessBarcode(Lane.Lane2, msg);
        }

        #endregion

        private void ProcessBarcode(Lane lane, string msg)
        {
            if (!SV.Get.UseAutoInputControl)
            {
                PassPCB(lane);
                return;
            }

            var id = lane == Lane.Lane1 ? 0 : 1;

            // 같은 바코드거나 ERROR면 처리하지 않는다.
            if (_newBarcode[id] == msg || msg == "ERROR")
                return;

            _newBarcode[id] = msg;
            Logs.Get.Bomare.Info($"Scanner #{id + 1}. message received. => {msg}");

            // 바코드 자릿수가 맞지 않을 경우 알람을 발생시킨다.
            if (_newBarcode[id].Length != SV.Get.BarcodeDigitNumber)
            {
                WriteAlarm(lane, Langs.msg8);
                frmStateView_UpdateBarcode(lane, Langs.msg8);
                return;
            }

            frmStateView_UpdateBarcode(lane, _newBarcode[id]);

            // 매칭 바코드 확인.
            var matchingRecipeNameNoExt = GetMatchingRecipeName(_newBarcode[id], out string matchingBarcode);
            frmStateView_UpdateMachingBarcode(lane, matchingBarcode);
            if (matchingRecipeNameNoExt.IsNullOrEmpty())
            {
                WriteAlarm(lane, Langs.msg1);
                frmStateView_UpdateJobName(lane, Langs.msg1);
                return;
            }

            // 현재 레시피 확인.
            var isOk = _rf.Pv.JobNameNoExt.GetFileNameNoExt() == matchingRecipeNameNoExt;
            frmStateView_UpdateJobName(lane, matchingRecipeNameNoExt);
            frmStateView_UpdatePcbPass(lane, isOk);

            if (!isOk)
            {
                // 레시피 조회 후 레시피 변경.
                if (!SV.Get.UseAutoJobChange)
                {
                    WriteAlarm(lane, Langs.msg4);
                    frmStateView_UpdateMachingBarcode(lane, Langs.msg4);
                    return;
                }

                // 바코드 에러 발생 및 매칭 레시피가 없다고 메시지 출력.
                if (!_rf.Pv.JobNamesNoExt.Contains(matchingRecipeNameNoExt))
                {
                    WriteAlarm(lane, Langs.msg8);
                    frmStateView_UpdateMachingBarcode(lane, Langs.msg8);
                    return;
                }


                // 레시피 변경.
                _changeJobNameNoExts[id] = matchingRecipeNameNoExt;
                _rf.ChangeJob(matchingRecipeNameNoExt);
                UpdateUI_Notice(Langs.msg3 + $"[{matchingRecipeNameNoExt}]");
                return;
            }

            PassPCB(lane);
            UpdateUI_Notice(Langs.msg2);
        }

        private string GetMatchingRecipeName(string barcode, out string matchingBarcode)
        {
            Console.WriteLine("매칭 바코드");
            Console.WriteLine($"[GetMatchingRecipeName] Input Barcode : {barcode}");

            // 1. 바코드 가공
            var splitBarcode = SplitBarcode(barcode);
            matchingBarcode = splitBarcode;

            Console.WriteLine($"[GetMatchingRecipeName] Split Barcode : {splitBarcode}");

            // 2. Dictionary 매칭 확인
            if (SV.Get.MatchingData != null &&
                SV.Get.MatchingData.TryGetValue(splitBarcode, out string recipeName))
            {
                Console.WriteLine($"[GetMatchingRecipeName] MATCH SUCCESS → Recipe : {recipeName}");
                return recipeName;
            }
            else
            {
                Console.WriteLine($"[GetMatchingRecipeName] MATCH FAIL → Key Not Found");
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
                    splitBarcode += ' ';
                }
            }

            return splitBarcode.Remove(" ");
        }

        private void PassPCB(Lane lane)
        {
            if (lane == Lane.Lane1)
            {
                _rf.SetLatestBoardInfo(0, _newBarcode[0]);
                _rf.WriteD1206_12_SmemaPulse(Lane.Lane1);

            }
            else
            {
                _rf.SetLatestBoardInfo(1, _newBarcode[1]);
                _rf.WriteD1206_12_SmemaPulse(Lane.Lane2);
            }
        }

        private void WriteAlarm(Lane lane, string msg)
        {
            _rf.WriteD1207_08_BarcodeError(lane);
            _rf.ShowMsgBox2($"{lane} : {msg}", TsmLangs.OK);
            _rf.Notice($"{lane} : {msg}");

            Logs.Get.Bomare.Info($"{lane} : {msg}");
        }

        private void UpdateUI_Notice(string msg)
        {
            _rf.Notice(msg);

            Logs.Get.Bomare.Info($"{msg}");
        }


        #region Menu

        private void AddMenu()
        {
            if (menuMain == null)
            {
                menuSettings = new ToolStripMenuItem("Show Settings");
                menuSettings.Click += MenuSettings_Click;

                menuMatching = new ToolStripMenuItem("Register Matching Data");
                menuMatching.Click += MenuMatching_Click;

                menuLog = new ToolStripMenuItem("Show Log");
                menuLog.Click += MenuLog_Click;

                menuMain = new ToolStripMenuItem("Bomare");

                menuMain.DropDownItems.Add(menuSettings);
                menuMain.DropDownItems.Add(menuMatching);
                menuMain.DropDownItems.Add(menuLog);

                _rf.AddMenu(menuMain);
            }
        }

        private void RemoveMenu()
        {
            if (menuMain != null)
            {
                _rf.RemoveMenu(menuMain);

                menuMain.DropDownItems.Remove(menuSettings);
                menuMain.DropDownItems.Remove(menuMatching);
                menuMain.DropDownItems.Remove(menuLog);


                menuSettings.Click -= MenuSettings_Click;
                menuSettings.Dispose();
                menuSettings = null;

                menuMatching.Click -= MenuMatching_Click;
                menuMatching.Dispose();
                menuMatching = null;

                menuLog.Click -= MenuLog_Click;
                menuLog.Dispose();
                menuLog = null;

                menuMain.Dispose();
                menuMain = null;
            }
        }

        private void MenuSettings_Click(object sender, EventArgs e)
        {
            var dlg = new SettingsDialog();
            var res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                Begin();
            }
        }

        private void MenuMatching_Click(object sender, EventArgs e)
        {
            Logs.Get.Bomare.Info("Matching menu clicked.");

            var dlg = new MatchingDataRegisterForm(_rf.Pv.JobNamesNoExt);
            var res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                Logs.Get.Bomare.Info("Matching data changed.");
            }
        }

        private void MenuLog_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("baretail.exe", Logs.Get.Bomare.GetLogFilePath());
        }

        #endregion

        #region ScanTimer1

        private void InitializeScanTimer1()
        {
            if (_scanTimers[0] == null)
            {
                _scanTimers[0] = new System.Timers.Timer(SV.Get.ScanIntervals[0] * 1000);
                _scanTimers[0].Elapsed += ScanTimers1_Elapsed;
                _scanTimers[0].Start();
            }
        }

        private void DisposeScanTimer1()
        {
            if (_scanTimers[0] != null)
            {
                _scanTimers[0].Stop();
                _scanTimers[0].Elapsed -= ScanTimers1_Elapsed;
                _scanTimers[0].Dispose();
                _scanTimers[0] = null;
            }
        }

        private void ScanTimers1_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            _scanners[0].DoScan();
        }

        #endregion

        #region ScanTimer2

        private void InitializeScanTimer2()
        {
            if (_scanTimers[1] == null)
            {
                _scanTimers[1] = new System.Timers.Timer(SV.Get.ScanIntervals[1] * 1000);
                _scanTimers[1].Elapsed += ScanTimers2_Elapsed;
                _scanTimers[1].Start();
            }
        }

        private void DisposeScanTimer2()
        {
            if (_scanTimers[1] != null)
            {
                _scanTimers[1].Stop();
                _scanTimers[1].Elapsed -= ScanTimers2_Elapsed;
                _scanTimers[1].Dispose();
                _scanTimers[1] = null;
            }
        }

        private void ScanTimers2_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            _scanners[1].DoScan();
        }

        #endregion

    }
}
