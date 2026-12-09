using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;
using KeyenceCommandEthernet;
using System.Drawing;
using System.Net.NetworkInformation; // 
namespace STD_TSM
{
    /// <summary>
    /// STD_TSM 메인 클래스
    /// - Keyence 바코드리더 2대(2 lane)와 소켓 통신
    /// - 타이머 기반(폴링)으로 DoScan() 호출 → 1초(설정값)마다 바코드 읽기 시도
    /// - 바코드 메시지 수신 시 ProcessBarcode()에서 검증/레시피 매칭/스메마 펄스 출력까지 처리
    /// </summary>
    public class STD_TSM_Main
    {
        private KeyenceCommandEthernet.KeyenceCommandEthernet[] _scanners = new KeyenceCommandEthernet.KeyenceCommandEthernet[2];

        private System.Timers.Timer[] _scanTimers = new System.Timers.Timer[2];
        private IRF _rf;

        private ToolStripMenuItem menuMain;
        private ToolStripMenuItem menuSettings;
        private ToolStripMenuItem menuMatching;
        private ToolStripMenuItem menuLog;

        private StateView frmStateView;
        private BarcodViewForm frmBarcodeView1;
        private BarcodViewForm frmBarcodeView2;

        private string[] _newBarcode = new string[2];
        private string[] _changeJobNameNoExts = new string[2]; // 잡 체인지 후 바코드 정보 리셋을 자동으로 처리하기 위해 사용하는 변수이다.

        // 260224 jdh 
        public bool _isOneLane = false;

        public STD_TSM_Main(IRF irf, bool isOneLane)
        {
            _rf = irf;
            _rf.GlobalLanguageChanged += _rf_GlobalLanguageChanged;
            _rf.PcbLoaded += _rf_PcbLoaded;
            _rf.ChangeJobCompleted += _rf_ChangeJobCompleted;

            _rf.WriteD1206_04_SmemaBlock(Lane.All, true);
            _rf.WriteD3602_00_STD_TSM_READY(true);

            Langs.Culture = _rf.Culture;
            
            // 260224 jdh 
            _isOneLane = isOneLane;

            AddMenu();

            
            InitializeStateView();

            Logs.Get.STD_TSM.Info("initialize.");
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
            _rf.WriteD3602_00_STD_TSM_READY(false);

            Logs.Get.STD_TSM.Info("dispose.");
        }

        public void Begin()
        {
            End();

            // --------------------------------------------
            // 네트워크 상태 체크 로그
            // 실제 동작에는 영향을 주지 않으며
            // 문제 발생 시 원인 분석을 위한 로그만 남긴다.
            // --------------------------------------------

            LogNetworkAndPingStatus(SV.Get.IPs[0]);   // Scanner #1 IP
            LogNetworkAndPingStatus(SV.Get.IPs[1]);   // Scanner #2 IP

            InitializeScanner1();
            InitializeScanner2();

            Logs.Get.STD_TSM.Info("begin.");
        }
        /// <summary>
        /// 네트워크 상태와 Ping 결과를 로그로 기록하는 함수
        /// 실제 동작에는 영향을 주지 않으며 단순 체크 목적
        /// </summary>
        private void LogNetworkAndPingStatus(string ip)
        {
            try
            {
                // 현재 PC 네트워크 인터페이스 사용 가능 여부 확인
                bool netAvail = NetworkInterface.GetIsNetworkAvailable();

                Logs.Get.STD_TSM.Info($"[NETCHK] NetworkAvailable = {netAvail}");

                // 일부 장비는 ping을 막아놓는 경우가 있으므로
                // 실패해도 단순히 로그만 남기고 프로그램 흐름에는 영향 없음
                try
                {
                    using (var ping = new Ping())
                    {
                        // 1초 timeout
                        var reply = ping.Send(ip, 1000);

                        Logs.Get.STD_TSM.Info($"[NETCHK] Ping {ip} => {reply.Status}");
                    }
                }
                catch (Exception pex)
                {
                    // ping 자체에서 예외 발생 시 로그 기록
                    Logs.Get.STD_TSM.Error($"[NETCHK] Ping exception {ip} => {pex.GetType().Name}: {pex.Message}");
                }
            }
            catch (Exception ex)
            {
                // 네트워크 체크 과정에서 예외 발생 시 로그 기록
                Logs.Get.STD_TSM.Error($"[NETCHK] Check exception => {ex.GetType().Name}: {ex.Message}");
            }
        }

        public void End()
        {
            DisposeScanTimer1();
            DisposeScanTimer2();

            DisposeScanner1();
            DisposeScanner2();

            Logs.Get.STD_TSM.Info("end.");
        }

        #region Reflow Event

        private void _rf_GlobalLanguageChanged(object s, System.Globalization.CultureInfo culture)
        {
            Langs.Culture = culture;

            Logs.Get.STD_TSM.Info($"global language changed. culture is {culture}.");
        }

        private void _rf_PcbLoaded(object s, PCBInfo pcb)
        {
            // 261126 lkb 삼현 실제 제품 투입 확인 로그
            if (_rf.Pref2.isSamHyun)
            {
                Logs.Get.STD_TSM.Info($"[PCB LOADED] Barcode={pcb.BoardInfo}");
            }

            if (SV.Get.UseSaveInputLog)
            {
                if (_rf.Pref2.isSamHyun)
                {
                    _rf.WritePvLog(pcb.BoardInfo);
                }
                else
                {
                    _rf.WritePvLog(pcb.BoardInfo);
                }
                

                Logs.Get.STD_TSM.Info("pcb loaded. write pv log.");
            }
        }
        /// <summary>
        /// 레시피 변경 완료 이벤트
        /// - 어떤 lane에서 변경을 요청했는지 _changeJobNameNoExts[]로 역추적
        /// - 해당 lane의 barcode 표시/캐시를 reset
        /// - 각 라인만 확인 후 초기화 -> 두 라인 모두 확인 후 초기화 
        /// </summary>
        private void _rf_ChangeJobCompleted(object s, string jobNameNoExt)
        {
            if (_changeJobNameNoExts[0] == jobNameNoExt)
            {
                FrmStateView_Barcode1Reset();
                if (_changeJobNameNoExts[1] == jobNameNoExt && !_isOneLane)
                {
                    FrmStateView_Barcode2Reset();
                }
            }
            else if(_changeJobNameNoExts[1] == jobNameNoExt)
            {
                FrmStateView_Barcode2Reset();
                if (_changeJobNameNoExts[0] == jobNameNoExt)
                {
                    FrmStateView_Barcode1Reset();
                }
            }
            else
            {
                Logs.Get.STD_TSM.Error($"ChangeJobCompleted Error. {jobNameNoExt}. The completed recipe name is different from the name you want to change.");
            }
        }

        #endregion

        #region frmStateView

        private void InitializeStateView()
        {
            // 260224 jdh
            frmStateView = new StateView(_isOneLane);
            frmStateView.Barcode1Reset += FrmStateView_Barcode1Reset;
            frmStateView.Barcode2Reset += FrmStateView_Barcode2Reset;
            frmStateView.Show(_rf.MainForm);
            frmStateView.Location = new Point(Screen.PrimaryScreen.WorkingArea.Width - frmStateView.Width, Screen.PrimaryScreen.WorkingArea.Top);
            frmStateView.Height = Screen.PrimaryScreen.WorkingArea.Height;

            _rf.ChangeMainFormLocation(new Point(0, 0));
            _rf.ChangeMainFormWidth(Screen.PrimaryScreen.WorkingArea.Width - frmStateView.ClientSize.Width);
            _rf.ChangeMainFormHeight(Screen.PrimaryScreen.WorkingArea.Height);

            Logs.Get.STD_TSM.Info($"state view initialized.");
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

            Logs.Get.STD_TSM.Info($"state view disposed.");
        }
        /// <summary>
        /// Lane1 barcode reset
        /// </summary>
        private void FrmStateView_Barcode1Reset()
        {
            _newBarcode[0] = "";
            frmStateView.UpdateBarcode(Lane.Lane1, "");

            Logs.Get.STD_TSM.Info("Lane 1 : alarm reset button clicked. clear an old barcode. update empty barcode on frmStateView.");
        }
        /// <summary>
        /// Lane2 barcode reset
        /// </summary>
        private void FrmStateView_Barcode2Reset()
        {
            _newBarcode[1] = "";
            frmStateView.UpdateBarcode(Lane.Lane2, "");

            Logs.Get.STD_TSM.Info("Lane 2 : alarm reset button clicked. clear an old barcode. update empty barcode on frmStateView.");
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
        // <summary>
        /// 바코드 표시 업데이트 + 팝업 표시
        /// </summary>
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

            Logs.Get.STD_TSM.Info($"Read Barcode : {barcode}");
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

            Logs.Get.STD_TSM.Info($"Scanner #1. initialized. {SV.Get.IPs[0]}, {SV.Get.Ports[0]}");
        }

        private void DisposeScanner1()
        {
            if (_scanners[0] != null)
            {
                _scanners[0].EndSocket();
                _scanners[0].Dispose();
                _scanners[0] = null;
            }

            Logs.Get.STD_TSM.Info($"Scanner #1. disposed.");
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

            Logs.Get.STD_TSM.Info($"Scanner #1. connected = {opened}");
        }

        private void Scanner1_MessageSent(object s, string msg)
        {
            Logs.Get.STD_TSM.Info($"Scanner #1. message sent. => {msg}");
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

            Logs.Get.STD_TSM.Info($"Scanner #2. initialized.");
        }

        private void DisposeScanner2()
        {
            if (_scanners[1] != null)
            {
                _scanners[1].EndSocket();
                _scanners[1].Dispose();
                _scanners[1] = null;
            }

            Logs.Get.STD_TSM.Info($"Scanner #2. dispose.");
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

            Logs.Get.STD_TSM.Info($"Scanner #2 connected = {opened}");
        }

        private void Scanner2_MessageSent(object s, string msg)
        {
            Logs.Get.STD_TSM.Info($"Scanner #2. message sent. => {msg}");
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
        /// <summary>
        /// 바코드 처리 로직
        /// - UseAutoInputControl=false면 무조건 PassPCB(lane) → 스메마 펄스 발행
        /// - 같은 msg 반복 또는 "ERROR"는 무시
        /// - 길이 검증 실패/매칭 실패/레시피 불일치 등은 WriteAlarm() 처리
        /// - 성공 시 PassPCB() + Notice
        /// </summary>
        private void ProcessBarcode(Lane lane, string msg)
        {
            /// 261123 lkb 스캐너 바이패스 코드 위치 변경
            /// 바코드 중복검사, NG 검사후 적용에서 검사전 변경으로 수정 
            if (!SV.Get.UseAutoInputControl)
            {
                PassPCB(lane);
                return;
            }

            var id = lane == Lane.Lane1 ? 0 : 1;

            //Console.WriteLine("[" + DateTime.Now.ToString("mm:ss") + " " + " READING MESSGE :" + msg + "]");
            //Console.WriteLine("[" + DateTime.Now.ToString("mm:ss") + " " + " _newBarcode[] :" + _newBarcode[id] + "]");
            // 스캐너 판독 실패
            if (msg == "ERROR")
            {
                if (_rf.Pref2.isSamHyun)
                {
                    //WriteProductNGAlarm(lane, "Product NG");
                    Logs.Get.STD_TSM.Info($"[SCAN NG] Lane={lane}, Barcode={msg}");
                }

                return;
            }

            // 동일 바코드 검사
            if (_newBarcode[id] == msg)
            {
                if (_rf.Pref2.isSamHyun)
                {
                    //WriteDuplicateBarcodeAlarm(lane, "Duplicate Barcode");
                    Logs.Get.STD_TSM.Info($"[SCAN DUPLICATE] Lane={lane}, Barcode={msg}");
                }

                return;
            }

            _newBarcode[id] = msg;
            Logs.Get.STD_TSM.Info($"Scanner #{id + 1}. message received. => {msg}");
            //Console.WriteLine($"Scanner #{id + 1}. message received. => {msg}");
            //Console.WriteLine("[_newBarcode[id].Length = " + _newBarcode[id].Length);
            //Console.WriteLine("[SV.Get.BarcodeDigitNumber = " + SV.Get.BarcodeDigitNumber);

            // 바코드 자릿수가 맞지 않을 경우 알람을 발생시킨다.
            if (_newBarcode[id].Length != SV.Get.BarcodeDigitNumber)
            {
                WriteAlarm(lane, Langs.msg8);
                frmStateView_UpdateBarcode(lane, Langs.msg8);
                //Console.WriteLine("barcode Length is not match" + Langs.msg8);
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

            //Console.WriteLine("[CUR LANE : " + lane + "]");
            // 바코드 리딩 OK 신호
            if (lane == Lane.Lane1)
            {
                _rf.WriteD3602_02_1LSCANNEROK();
                // 261126 lkb 삼현 Scanner OK 요청 로그
                if (_rf.Pref2.isSamHyun)
                {
                    Logs.Get.STD_TSM.Info($"[SCANNER OK REQUEST] Lane={lane}, " + $"Barcode={_newBarcode[id]}");
                }
            }
            else
            {
                _rf.WriteD3602_06_2LSCANNEROK();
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
            var splitBarcode = SplitBarcode(barcode);
            matchingBarcode = splitBarcode;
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

                // 261126 lkb 삼현 제품 투입 허가 로그
                if (_rf.Pref2.isSamHyun)
                {
                    Logs.Get.STD_TSM.Info($"[SMEMA PASS REQUEST] Lane=1, " + $"Barcode={_newBarcode[0]}");
                }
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

            Logs.Get.STD_TSM.Info($"{lane} : {msg}");
        }

        // 261125 lkb 삼현 제품 NG 알람
        private void WriteProductNGAlarm(Lane lane, string msg)
        {
            if (!_rf.Pref2.isSamHyun) return;

            _rf.WriteD1207_12_ProductNG();

            _rf.ShowMsgBox2($"{lane} : {msg}", TsmLangs.OK);
            _rf.Notice($"{lane} : {msg}");

            Logs.Get.STD_TSM.Info($"{lane} : {msg}");
        }

        // 261125 lkb 삼현 중복 바코드 알람
        private void WriteDuplicateBarcodeAlarm(Lane lane, string msg)
        {
            if (!_rf.Pref2.isSamHyun) return;

            _rf.WriteD1207_13_DuplicateBarcode();

            _rf.ShowMsgBox2($"{lane} : {msg}", TsmLangs.OK);
            _rf.Notice($"{lane} : {msg}");

            Logs.Get.STD_TSM.Info($"{lane} : {msg}");
        }

        private void UpdateUI_Notice(string msg)
        {
            _rf.Notice(msg);

            Logs.Get.STD_TSM.Info($"{msg}");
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

                if (_rf.Pref2.isSamHyun)
                {
                    menuMain = new ToolStripMenuItem("SamHyun"); // 26.07.20 LKB 삼현 바코드시스템 추가
                }
                else
                {
                    menuMain = new ToolStripMenuItem("STD_ATD"); // 26.03.13 LKB 명칭변경 STD_TSM -> STD_ATD (윤희웅 차장님 : 추후에 TSM 이면 기능파악에 어렵기 때문에 변경 지시)
                }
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
            // 260224 jdh
            var dlg = new SettingsDialog(_isOneLane);
            var res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                // 261125 lkb 제품배출 허용시간 설정
                _rf.WriteD3603_ProductExitTimeout(dlg.ProductExitTimeout);

                Begin();
            }
        }

        private void MenuMatching_Click(object sender, EventArgs e)
        {
            Logs.Get.STD_TSM.Info("Matching menu clicked.");

            var dlg = new MatchingDataRegisterForm(_rf.Pv.JobNamesNoExt);
            var res = dlg.ShowDialog();
            if (res == DialogResult.OK)
            {
                Logs.Get.STD_TSM.Info("Matching data changed.");
            }
        }

        private void MenuLog_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("baretail.exe", Logs.Get.STD_TSM.GetLogFilePath());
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
            _rf.WriteD1206_04_SmemaBlock(Lane.Lane1, true);

            //Console.WriteLine("[16.02] = " + _rf.Pv.is1LanePWBOK);
            if (_rf.Pv.is1LanePWBOK)
            {
                // 261126 lkb 삼현 스캔 요청 로그
                if (_rf.Pref2.isSamHyun)
                {
                    Logs.Get.STD_TSM.Info($"[SCAN REQUEST] Lane=1, " + $"PWB_OK={_rf.Pv.is1LanePWBOK}, " + $"PreviousBarcode={_newBarcode[0]}");
                }

                _scanners[0].DoScan();
            }
            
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
            _rf.WriteD1206_04_SmemaBlock(Lane.Lane2, true);

            if (_rf.Pv.is2LanePWBOK)
            {
                _scanners[1].DoScan();
            }
        }

        #endregion

    }
}
