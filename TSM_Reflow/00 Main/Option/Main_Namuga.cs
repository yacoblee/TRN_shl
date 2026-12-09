using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;
using System.Reflection;
using System.IO;

using NAMUGA;
using System.Drawing;
using TSM_Reflow.Login;

namespace TSM_Reflow
{
    public partial class Main
    {
        #region Field

        /// <summary>
        /// NAMUGA Vina Barcode / MES 연동 Process.
        /// </summary>
        private NamugaProcess _namugaProcess;

        private ToolStripMenuItem _namugaMenuMain;
        private ToolStripMenuItem _namugaMenuSettings;
        private ToolStripMenuItem _namugaMenuLogin;

        private ToolStripLabel _namugaMesStateView;

        private ToolStripLabel _namugaScanner1StateView;
        private ToolStripLabel _namugaScanner2StateView;

        private ToolStripLabel _namugaLoginStateView;

        /// <summary>
        /// NAMUGA 상태 표시 갱신 Timer.
        /// </summary>
        private System.Timers.Timer _namugaStatusTimer;

        /// <summary>
        /// NAMUGA 제품 감지 및 Barcode Scan 요청 Timer.
        /// </summary>
        private System.Timers.Timer _namugaScanTimer;

        /// <summary>
        /// 이전 Scanner 위치 제품 감지 상태.
        ///
        /// Index 0 = Lane1
        /// Index 1 = Lane2
        /// </summary>
        private readonly bool[] _namugaPrevScannerDetected = {false, false};

        private readonly string[] _namugaApprovedOperatorIds =
        {
            "",
            ""
        };

        /// <summary>
        /// NAMUGA 생산 중 Panel 상태.
        /// </summary>
        private class NAMUGAPanelState
        {
            public Lane Lane { get; set; }

            public string Barcode { get; set; } = "";

            public string OperatorID { get; set; } = "";

            public string RecipeName { get; set; } = "";

            public bool IsNg { get; set; } = false;

            public string NgReason { get; set; } = "";

            public string LogFilePath { get; set; } = "";

            public DateTime EnterTime { get; set; }
        }

        /// <summary>
        /// 현재 Reflow 내부에 존재하는 NAMUGA Panel 상태.
        /// Key : PANEL_ID / Barcode
        /// </summary>
        private readonly Dictionary<string, NAMUGAPanelState> _namugaActivePanels = new Dictionary<string, NAMUGAPanelState>();

        /// <summary>
        /// NAMUGA EQUIPMENT_STATE 전송 Timer.
        /// </summary>
        private System.Timers.Timer _namugaEquipmentStateTimer;

        #endregion


        #region Initialize / Dispose

        /// <summary>
        /// NAMUGA Vina 옵션을 초기화한다.
        ///
        /// PREF2.Get.isNamuga_Vina 조건에서만 동작하며,
        /// NAMUGA 구동에 필요한 DLL을 사전 확인한 후
        /// NamugaProcess를 생성 및 시작한다.
        /// </summary>
        private void InitializeNAMUGA()
        {
            // NAMUGA Vina 옵션 장비가 아닌 경우
            // 기존 Process가 존재하면 정리한다.
            if (!PREF2.Get.isNamuga_Vina)
            {
                DisposeNAMUGA();
                return;
            }

            // 이미 초기화된 경우 중복 생성하지 않는다.
            if (_namugaProcess != null)
                return;


            // 1. 필수 DLL 존재 여부 확인
            if (!CheckRequiredFilesNAMUGA())
            {
                Debugs.Get.MMI.Error("[NAMUGA] Precheck failed: required file missing.");
                return;
            }


            // 2. KeyenceCommandEthernet.dll 로드 가능 여부 확인
            if (!PrecheckKeyenceAssemblyNAMUGA())
            {
                Debugs.Get.MMI.Error("[NAMUGA] Precheck failed: Keyence assembly blocked or load failed.");
                return;
            }

            try
            {
                Debugs.Get.MMI.Info("[NAMUGA] Creating NamugaProcess...");

                _namugaProcess = new NamugaProcess();

                // NAMUGA Event 연결
                _namugaProcess.LogOccurred += NAMUGA_LogOccurred;
                _namugaProcess.ScannerLinked += NAMUGA_ScannerLinked;
                _namugaProcess.BarcodeReceived += NAMUGA_BarcodeReceived;
                _namugaProcess.EnterPCB += NAMUGA_EnterPCB;
                _namugaProcess.NotifyAlarm += NAMUGA_NotifyAlarm;
                _namugaProcess.NotifyScannerAlarm += NAMUGA_NotifyScannerAlarm;

                Debugs.Get.MMI.Info("[NAMUGA] Created. Begin()...");

                InitializeNAMUGAMenu();
                InitializeNAMUGAToolStrip();
                InitializeNAMUGAStatusTimer();

                bool disableLane2 = PREF.Get().SetPWBMonitor == 1;

                _namugaProcess.Begin(disableLane2);

                NAMUGA_ApplySmemaBlock(_namugaProcess.MESEnabled);

                UpdateNAMUGACurrentRecipe();

                InitializeNAMUGAScanTimer();
                InitializeNAMUGAEquipmentStateTimer();
                UpdateNAMUGAStatusView();

                Debugs.Get.MMI.Info("[NAMUGA] Begin() done.");
            }
            catch (Exception ex)
            {
                var log =
                    "[NAMUGA] Initialize failed\r\n" +
                    $"Type           : {ex.GetType().FullName}\r\n" +
                    $"Message        : {ex.Message}\r\n" +
                    $"HResult        : 0x{ex.HResult:X}\r\n" +
                    $"InnerException : {ex.InnerException?.GetType().FullName} / {ex.InnerException?.Message}\r\n" +
                    $"StackTrace     : {ex.StackTrace}\r\n";

                Debugs.Get.MMI.Error(log);

                // 초기화 실패 시 생성된 Resource 정리
                // 이후 재시도가 가능하도록 Process를 초기 상태로 되돌린다.
                try
                {
                    DisposeNAMUGA();
                }
                catch
                {
                }
            }
        }


        /// <summary>
        /// NAMUGA Vina Process를 종료하고
        /// 등록된 Event 및 Resource를 해제한다.
        /// </summary>
        private void DisposeNAMUGA()
        {
            DisposeNAMUGAStatusTimer();
            DisposeNAMUGAScanTimer();
            DisposeNAMUGAEquipmentStateTimer();

            NAMUGA_ApplySmemaBlock(false);

            if (_namugaProcess == null)
                return;

            // Event 해제
            _namugaProcess.LogOccurred -= NAMUGA_LogOccurred;
            _namugaProcess.ScannerLinked -= NAMUGA_ScannerLinked;
            _namugaProcess.BarcodeReceived -= NAMUGA_BarcodeReceived;
            _namugaProcess.EnterPCB -= NAMUGA_EnterPCB;
            _namugaProcess.NotifyAlarm -= NAMUGA_NotifyAlarm;
            _namugaProcess.NotifyScannerAlarm -= NAMUGA_NotifyScannerAlarm;

            DisposeNAMUGAToolStrip();
            DisposeNAMUGAMenu();

            // Process 종료
            if (_namugaProcess != null)
            {
                _namugaProcess.Dispose();
                _namugaProcess = null;
            }

            _namugaActivePanels.Clear();

            Debugs.Get.MMI.Info("[NAMUGA] Process disposed.");
        }
        /// <summary>
        /// NAMUGA EQUIPMENT_STATE 주기 전송 Timer를 시작한다.
        /// </summary>
        private void InitializeNAMUGAEquipmentStateTimer()
        {
            DisposeNAMUGAEquipmentStateTimer();

            _namugaEquipmentStateTimer = new System.Timers.Timer();

            _namugaEquipmentStateTimer.Interval = 5 * 60 * 1000; // 5분

            _namugaEquipmentStateTimer.AutoReset = true;

            _namugaEquipmentStateTimer.Elapsed += NAMUGA_EquipmentStateTimer_Elapsed;

            _namugaEquipmentStateTimer.Start();
        }

        /// <summary>
        /// NAMUGA EQUIPMENT_STATE Timer를 종료한다.
        /// </summary>
        private void DisposeNAMUGAEquipmentStateTimer()
        {
            if (_namugaEquipmentStateTimer == null)
                return;

            _namugaEquipmentStateTimer.Stop();

            _namugaEquipmentStateTimer.Elapsed -= NAMUGA_EquipmentStateTimer_Elapsed;

            _namugaEquipmentStateTimer.Dispose();

            _namugaEquipmentStateTimer = null;
        }

        private void NAMUGA_EquipmentStateTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (_namugaProcess == null)
                return;

            if (!_namugaProcess.MESEnabled)
                return;

            if (!_namugaProcess.IsLoggedIn)
                return;

            // Reflow 내부에 제품이 존재하면 전송하지 않는다.
            if (IsPcbInReflow)
                return;

            NAMUGA_SendEquipmentState();
        }

        /// <summary>
        /// 현재 장비 상태를 NAMUGA MES로 전송한다.
        /// </summary>
        private void NAMUGA_SendEquipmentState()
        {
            if (_namugaProcess == null)
                return;

            if (!_namugaProcess.MESEnabled)
                return;

            if (!_namugaProcess.IsLoggedIn)
                return;

            if (IsPcbInReflow)
                return;

            _namugaProcess.SendEquipmentState();
        }

        /// <summary>
        /// NAMUGA MES 사용 상태에 따라
        /// Lane별 SMEMA Block 상태를 적용한다.
        /// </summary>
        private void NAMUGA_ApplySmemaBlock(bool block)
        {
            // 261123 나무가 옵션 해제시 
            // STD_TSM 또는 SamHyun 옵션 사용 시
            // NAMUGA에서 공통 PLC 신호 제어 금지
            if (PREF2.Get.IsSTD_TSM || PREF2.Get.isSamHyun)
            {
                Debugs.Get.MMI.Info(
                    "[NAMUGA] SMEMA control skipped. STD_TSM/SamHyun active.");
                return;
            }

            //
            // STD TSM READY
            //
            WriteD3602_00_STD_TSM_READY(block);

            //
            // Lane1
            //
            _plcPort?.WriteD1206_04_SmemaBlock(Lane.Lane1, block);

            //
            // Lane2
            //
            if (PREF.Get().SetPWBMonitor != 1)
            {
                _plcPort?.WriteD1206_04_SmemaBlock(Lane.Lane2, block);
            }

            Debugs.Get.MMI.Info($"[NAMUGA] SMEMA Block = {block}");
        }
        #endregion


        #region Menu

        /// <summary>
        /// Main Menu에 NAMUGA 메뉴를 추가한다.
        /// </summary>
        private void InitializeNAMUGAMenu()
        {
            if (_namugaMenuMain != null)
                return;

            _namugaMenuSettings = new ToolStripMenuItem("Settings");
            _namugaMenuSettings.Click += NAMUGA_MenuSettings_Click;

            _namugaMenuLogin = new ToolStripMenuItem("Login");
            _namugaMenuLogin.Click += NAMUGA_MenuLogin_Click;

            _namugaMenuMain = new ToolStripMenuItem("NAMUGA");
            _namugaMenuMain.DropDownItems.Add(_namugaMenuSettings);
            _namugaMenuMain.DropDownItems.Add(_namugaMenuLogin);

            AddMenu(_namugaMenuMain);
        }


        /// <summary>
        /// NAMUGA 메뉴를 제거한다.
        /// </summary>
        private void DisposeNAMUGAMenu()
        {
            if (_namugaMenuMain == null)
                return;

            RemoveMenu(_namugaMenuMain);

            if (_namugaMenuSettings != null)
            {
                _namugaMenuMain.DropDownItems.Remove(_namugaMenuSettings);
                
                _namugaMenuSettings.Click -= NAMUGA_MenuSettings_Click;
                _namugaMenuSettings.Dispose();
                _namugaMenuSettings = null;
            }

            if (_namugaMenuLogin != null)
            {
                _namugaMenuMain.DropDownItems.Remove(_namugaMenuLogin);

                _namugaMenuLogin.Click -= NAMUGA_MenuLogin_Click;
                _namugaMenuLogin.Dispose();
                
                _namugaMenuLogin = null;
            }

            _namugaMenuMain.Dispose();
            _namugaMenuMain = null;
        }


        /// <summary>
        /// NAMUGA 설정 화면을 표시한다.
        /// </summary>
        private void NAMUGA_MenuSettings_Click(object sender, EventArgs e)
        {
            if (_namugaProcess == null)
                return;

            //
            // MMI Login 상태에서만 설정 가능
            //
            if (!LoginForm.Login)
            {
                new AutoClosingPopupForm1("MMI Login is required.", 3000, this);

                return;
            }

            //
            // AutoRun 상태에서는 설정 변경 금지
            //
            if (_runState == RUN_AUTO)
            {
                new AutoClosingPopupForm1("NAMUGA settings cannot be changed during Auto Run.", 3000, this);

                return;
            }

            bool disableLane2 = PREF.Get().SetPWBMonitor == 1;
            if (!_namugaProcess.ShowSettings(this, disableLane2))
            {
                return;
            }

            NAMUGA_ApplySmemaBlock(_namugaProcess.MESEnabled);

            UpdateNAMUGAStatusView();
        }


        /// <summary>
        /// NAMUGA Login 메뉴 클릭.
        /// </summary>
        private void NAMUGA_MenuLogin_Click(object sender, EventArgs e)
        {
            if (_namugaProcess == null)
                return;

            if (_runState == RUN_AUTO)
            {
                new AutoClosingPopupForm1("MES Login cannot be changed during Auto Run.", 3000, this);

                return;
            }

            //
            // Login 상태이면 Logout
            //
            if (_namugaProcess.IsLoggedIn)
            {
                NAMUGA_Logout();

                return;
            }

            //
            // Logout 상태이면 Login
            //
            ShowNAMUGALogin();
        }

        #endregion


        #region ToolStrip

        /// <summary>
        /// Main ToolStrip에 NAMUGA 상태 표시를 추가한다.
        /// </summary>
        private void InitializeNAMUGAToolStrip()
        {
            bool disableLane2 = PREF.Get().SetPWBMonitor == 1;

            //
            // MES
            //
            if (_namugaMesStateView == null)
            {
                _namugaMesStateView =
                    new ToolStripLabel()
                    {
                        Text = "MES OFF",
                        AutoToolTip = true,
                        ToolTipText = "NAMUGA MES",
                        Alignment = ToolStripItemAlignment.Left,
                        AutoSize = false,
                        Margin = new Padding(1, 0, 1, 0),
                        Size = new Size(110, uiMainToolStrip.Size.Height),
                        Font = new Font("Arial", 12, FontStyle.Bold),
                        ForeColor = Color.Black,
                        BackColor = Color.LightCoral
                    };

                AddToolStripLabel(_namugaMesStateView);
            }


            //
            // Scanner Lane1
            //
            if (_namugaScanner1StateView == null)
            {
                _namugaScanner1StateView =
                    new ToolStripLabel()
                    {
                        Text = "SCANNER 1 OFF",
                        AutoToolTip = true,
                        ToolTipText ="SCANNER - Lane1",
                        Alignment =
                            ToolStripItemAlignment.Left,
                        AutoSize = false,
                        Margin = new Padding(1, 0, 1, 0),
                        Size = new Size(150, uiMainToolStrip.Size.Height),
                        Font =
                            new Font("Arial", 12, FontStyle.Bold),
                        ForeColor = Color.Black,
                        BackColor = Color.LightCoral
                    };

                AddToolStripLabel(_namugaScanner1StateView);
            }


            //
            // Scanner Lane2
            //
            if (!disableLane2 && _namugaScanner2StateView == null)
            {
                _namugaScanner2StateView =
                    new ToolStripLabel()
                    {
                        Text = "SCANNER 2 OFF",
                        AutoToolTip = true,
                        ToolTipText = "SCANNER - Lane2",
                        Alignment = ToolStripItemAlignment.Left,
                        AutoSize = false,
                        Margin = new Padding(1, 0, 1, 0),
                        Size = new Size(150, uiMainToolStrip.Size.Height),
                        Font = new Font("Arial", 12, FontStyle.Bold),
                        ForeColor = Color.Black, BackColor = Color.LightCoral
                    };

                AddToolStripLabel(_namugaScanner2StateView);
            }


            //
            // Login
            //
            if (_namugaLoginStateView == null)
            {
                _namugaLoginStateView =
                    new ToolStripLabel()
                    {
                        Text = "LOGIN",
                        AutoToolTip = true,
                        ToolTipText = "Click to MES Login",
                        Alignment = ToolStripItemAlignment.Left,
                        AutoSize = false,
                        Margin = new Padding(1, 0, 1, 0),
                        Size = new Size(180, uiMainToolStrip.Size.Height),
                        Font = new Font("Arial", 12, FontStyle.Bold),
                        ForeColor = Color.Black,
                        BackColor = Color.LightCoral,
                        IsLink = true
                    };

                _namugaLoginStateView.Click += NAMUGA_LoginStateView_Click;

                AddToolStripLabel(_namugaLoginStateView);
            }
        }


        /// <summary>
        /// NAMUGA ToolStrip 항목을 제거한다.
        /// </summary>
        private void DisposeNAMUGAToolStrip()
        {
            //
            // MES
            //
            if (_namugaMesStateView != null)
            {
                RemoveToolStripLabel(_namugaMesStateView);

                _namugaMesStateView.Dispose();
                _namugaMesStateView = null;
            }


            //
            // Scanner Lane1
            //
            if (_namugaScanner1StateView != null)
            {
                RemoveToolStripLabel(_namugaScanner1StateView);

                _namugaScanner1StateView.Dispose();
                _namugaScanner1StateView = null;
            }


            //
            // Scanner Lane2
            //
            if (_namugaScanner2StateView != null)
            {
                RemoveToolStripLabel(_namugaScanner2StateView);

                _namugaScanner2StateView.Dispose();
                _namugaScanner2StateView = null;
            }


            //
            // Login
            //
            if (_namugaLoginStateView != null)
            {
                _namugaLoginStateView.Click -= NAMUGA_LoginStateView_Click;

                RemoveToolStripLabel(_namugaLoginStateView);

                _namugaLoginStateView.Dispose();
                _namugaLoginStateView = null;
            }
        }

        /// <summary>
        /// Login 상태 Label 클릭 시
        /// MES Login 화면을 표시한다.
        /// </summary>
        private void NAMUGA_LoginStateView_Click(object sender, EventArgs e)
        {
            if (_namugaProcess == null)
                return;

            if (_namugaProcess.IsLoggedIn)
            {
                NAMUGA_Logout();

                return;
            }

            ShowNAMUGALogin();
        }


        /// <summary>
        /// NAMUGA MES Login 화면을 표시한다.
        ///
        /// NAMUGA 메뉴의 Login과
        /// ToolStrip의 Login Label에서 공통으로 사용한다.
        /// </summary>
        private void ShowNAMUGALogin()
        {
            if (_namugaProcess == null)
                return;

            _namugaProcess.ShowLogin(this);

            UpdateNAMUGAStatusView();
        }

        /// <summary>
        /// NAMUGA MES 수동 Logout을 수행한다.
        /// </summary>
        private void NAMUGA_Logout()
        {
            if (_namugaProcess == null)
                return;

            if (!_namugaProcess.IsLoggedIn)
                return;

            DialogResult result =
                MessageBox.Show(
                     "Do you want to logout from MES?",
                     "NAMUGA MES",
                     MessageBoxButtons.YesNo,
                     MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            _namugaProcess.Logout();

            UpdateNAMUGAStatusView();
        }

        #endregion


        #region Status Timer

        /// <summary>
        /// NAMUGA 상태 표시 갱신 Timer를 시작한다.
        ///
        /// Login 유효시간 만료 등의 상태를
        /// 주기적으로 ToolStrip에 반영한다.
        /// </summary>
        private void InitializeNAMUGAStatusTimer()
        {
            DisposeNAMUGAStatusTimer();

            _namugaStatusTimer = new System.Timers.Timer();
            _namugaStatusTimer.Interval = 1000;
            _namugaStatusTimer.Elapsed += NAMUGA_StatusTimer_Elapsed;
            _namugaStatusTimer.AutoReset = true;

            _namugaStatusTimer.Start();
        }


        /// <summary>
        /// NAMUGA 상태 표시 Timer를 종료한다.
        /// </summary>
        private void DisposeNAMUGAStatusTimer()
        {
            if (_namugaStatusTimer == null)
                return;

            _namugaStatusTimer.Stop();
            _namugaStatusTimer.Elapsed -= NAMUGA_StatusTimer_Elapsed;
            _namugaStatusTimer.Dispose();
            _namugaStatusTimer = null;
        }


        /// <summary>
        /// NAMUGA 상태를 주기적으로 갱신한다.
        ///
        /// System.Timers.Timer는 별도 Thread에서 동작하므로
        /// 실제 UI 갱신은 UpdateNAMUGAStatusView()에서
        /// Main UI Thread로 전환하여 처리한다.
        /// </summary>
        private void NAMUGA_StatusTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (_namugaProcess == null)
                return;

            _namugaProcess.CheckLoginExpiration();
            
            UpdateNAMUGAStatusView();
        }

        /// <summary>
        /// NAMUGA ToolStrip 상태를 갱신한다.
        /// </summary>
        private void UpdateNAMUGAStatusView()
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(UpdateNAMUGAStatusView));

                return;
            }

            if (_namugaProcess == null)
                return;

            //
            // Login / Logout Menu
            //
            if (_namugaMenuLogin != null)
            {
                _namugaMenuLogin.Text =
                    _namugaProcess.IsLoggedIn
                        ? "Logout"
                        : "Login";
            }

            //
            // MES 사용 상태
            //
            if (_namugaMesStateView != null)
            {
                if (_namugaProcess.MESEnabled)
                {
                    _namugaMesStateView.Text = "MES ON";
                    _namugaMesStateView.BackColor = Color.LightGreen;
                }
                else
                {
                    _namugaMesStateView.Text = "MES OFF";
                    _namugaMesStateView.BackColor = Color.LightCoral;
                }
            }


            //
            // Login 상태
            //
            if (_namugaLoginStateView != null)
            {
                if (_namugaProcess.IsLoggedIn)
                {
                    _namugaLoginStateView.Text = $"LOGIN : {_namugaProcess.OperatorID}";
                    _namugaLoginStateView.BackColor = Color.LightGreen;
                }
                else
                {
                    _namugaLoginStateView.Text = "LOGIN";
                    _namugaLoginStateView.BackColor = Color.LightCoral;
                }
            }

            if (_namugaMenuSettings != null)
            {
                _namugaMenuSettings.Enabled = LoginForm.Login && _runState != RUN_AUTO;
            }
            if (_namugaMenuLogin != null)
            {
                _namugaMenuLogin.Enabled = _runState != RUN_AUTO;
            }
        }


        #endregion


        #region Precheck

        /// <summary>
        /// NAMUGA 구동에 필요한 필수 DLL 존재 여부를 확인한다.
        ///
        /// 실제 Assembly 로드 가능 여부는
        /// PrecheckKeyenceAssemblyNAMUGA()에서 별도로 확인한다.
        /// </summary>
        private bool CheckRequiredFilesNAMUGA()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                Debugs.Get.MMI.Info($"[NAMUGA PRECHECK] BaseDirectory: {baseDir}");

                string[] requiredFiles =
                {
                    "NAMUGA.dll",
                    "KeyenceCommandEthernet.dll",
                    "TsmReference.dll"
                };

                bool allExists = true;

                foreach (string file in requiredFiles)
                {
                    string fullPath = Path.Combine(baseDir, file);
                    bool exists = System.IO.File.Exists(fullPath);

                    Debugs.Get.MMI.Info($"[NAMUGA PRECHECK] File check: {fullPath} => Exists={exists}");

                    if (!exists)
                    {
                        allExists = false;
                    }
                }
                return allExists;
            }
            catch (Exception ex)
            {
                var log =
                    "[NAMUGA PRECHECK] CheckRequiredFiles failed\r\n" +
                    $"Type           : {ex.GetType().FullName}\r\n" +
                    $"Message        : {ex.Message}\r\n" +
                    $"HResult        : 0x{ex.HResult:X}\r\n" +
                    $"InnerException : {ex.InnerException?.GetType().FullName} / {ex.InnerException?.Message}\r\n" +
                    $"StackTrace     : {ex.StackTrace}\r\n";

                Debugs.Get.MMI.Error(log);

                return false;
            }
        }


        /// <summary>
        /// KeyenceCommandEthernet.dll을 사전 로드하여
        /// 파일 누락 / 정책 차단 / Assembly 로드 실패 여부를 확인한다.
        /// </summary>
        private bool PrecheckKeyenceAssemblyNAMUGA()
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string dllPath = Path.Combine(baseDir, "KeyenceCommandEthernet.dll");

                Debugs.Get.MMI.Info($"[NAMUGA PRECHECK] Try load assembly: {dllPath}");

                var asm = Assembly.LoadFrom(dllPath);

                Debugs.Get.MMI.Info($"[NAMUGA PRECHECK] Assembly load success: {asm.FullName}");

                return true;
            }
            catch (Exception ex)
            {
                var log =
                    "[NAMUGA PRECHECK] Assembly load failed\r\n" +
                    $"Type           : {ex.GetType().FullName}\r\n" +
                    $"Message        : {ex.Message}\r\n" +
                    $"HResult        : 0x{ex.HResult:X}\r\n" +
                    $"InnerException : {ex.InnerException?.GetType().FullName} / {ex.InnerException?.Message}\r\n" +
                    $"StackTrace     : {ex.StackTrace}\r\n";

                Debugs.Get.MMI.Error(log);

                return false;
            }
        }

        #endregion


        #region NAMUGA Event

        /// <summary>
        /// NAMUGA Process에서 발생한 Log를
        /// MMI Log에 기록한다.
        /// </summary>
        private void NAMUGA_LogOccurred(string message)
        {
            Debugs.Get.MMI.Info($"[NAMUGA] {message}");
        }

        /// <summary>
        /// Barcode Scanner 연결 상태 변경 Event.
        /// Lane별 Scanner 상태를 ToolStrip에 표시한다.
        /// </summary>
        private void NAMUGA_ScannerLinked(Lane lane, bool linked)
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(
                    new Action<Lane, bool>(
                        NAMUGA_ScannerLinked),
                    lane,
                    linked);

                return;
            }

            ToolStripLabel scannerView = null;

            int laneNo;

            if (lane == Lane.Lane1)
            {
                laneNo = 1;

                scannerView = _namugaScanner1StateView;
            }
            else if (lane == Lane.Lane2)
            {
                laneNo = 2;

                scannerView = _namugaScanner2StateView;
            }
            else
            {
                return;
            }

            //
            // 싱글레인 장비에서는
            // Lane2 ToolStrip이 생성되지 않으므로 null일 수 있다.
            //
            if (scannerView != null)
            {
                scannerView.Text =
                    linked
                        ? $"SCANNER {laneNo} ON"
                        : $"SCANNER {laneNo} OFF";

                scannerView.BackColor =
                    linked
                        ? Color.LightGreen
                        : Color.LightCoral;
            }

            Debugs.Get.MMI.Info(
                $"[NAMUGA] Scanner Linked. " +
                $"Lane = {laneNo}, " +
                $"Linked = {linked}");
        }


        /// <summary>
        /// Barcode를 정상 수신했을 때 발생하는 Event.
        ///
        /// Lane별 최근 PANEL_ID를 ToolStrip에 표시하고
        /// PLC에 Scanner OK 신호를 전달한다.
        /// </summary>
        private void NAMUGA_BarcodeReceived(Lane lane, string barcode)
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(
                    new Action<Lane, string>(
                        NAMUGA_BarcodeReceived),
                    lane,
                    barcode);

                return;
            }

            if (string.IsNullOrEmpty(barcode))
                return;

            // TEST_260922
            /*Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss.fff}][MMI][BARCODE RECEIVED] " +
                $"Lane={lane}, " +
                $"Barcode={barcode}, " +
                $"D3602=0x{PV.Get.D3602:X4}");*/

            int laneNo;

            //
            // Lane1
            //
            if (lane == Lane.Lane1)
            {
                laneNo = 1;

                //
                // D3602.02
                //
                WriteD3602_02_1LSCANNEROK();
            }

            //
            // Lane2
            //
            else if (lane == Lane.Lane2)
            {
                laneNo = 2;

                //
                // D3602.06
                //
                WriteD3602_06_2LSCANNEROK();
            }
            else
            {
                return;
            }

            //
            // 최근 Barcode 화면 표시
            //
            new AutoClosingPopupForm1($"Lane{laneNo} : {barcode}", 1500, this);

            Debugs.Get.MMI.Info(
                $"[NAMUGA] Barcode Received. " +
                $"Lane = {laneNo}, " +
                $"Barcode = {barcode}");
        }

        /// <summary>
        /// REFLOW_IN MES 승인 완료 후 발생한다.
        ///
        /// 승인된 PANEL_ID를 Reflow Barcode 정보에 저장하고
        /// SMEMA Pulse를 출력하여 제품 투입을 허가한다.
        /// </summary>
        private void NAMUGA_EnterPCB(Lane lane, string barcode, string operatorId)
        {
            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<Lane, string, string>(NAMUGA_EnterPCB), lane, barcode, operatorId);

                return;
            }

            if (string.IsNullOrEmpty(barcode))
            {
                Debugs.Get.MMI.Error("[NAMUGA] Enter PCB failed. Barcode is empty.");

                return;
            }

            int laneIndex;

            if (lane == Lane.Lane1)
            {
                laneIndex = 0;
            }
            else if (lane == Lane.Lane2)
            {
                laneIndex = 1;
            }
            else
            {
                Debugs.Get.MMI.Error($"[NAMUGA] Enter PCB failed. Invalid Lane = {lane}");

                return;
            }

            // TEST_260922
            /*Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss.fff}][MMI][REFLOW_IN APPROVED] " +
                $"Lane={lane}, " +
                $"Barcode={barcode}, " +
                $"Operator={operatorId}");*/

            //
            // MES 승인된 PANEL_ID 저장
            //
            _LatestBarcodeInfos[laneIndex] = barcode;

            _namugaApprovedOperatorIds[laneIndex] = operatorId;

            // TEST_260922
            /*Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss.fff}][MMI][SMEMA PULSE] " +
                $"Lane={lane}, " +
                $"Barcode={barcode}");*/

            //
            // 해당 Lane Loader에 투입 허가 Pulse 출력
            //
            _plcPort?.WriteD1206_12_SmemaPulse(lane);

            Debugs.Get.MMI.Info(
                $"[NAMUGA] Enter PCB. " +
                $"Lane = {laneIndex + 1}, " +
                $"Barcode = {barcode}");
        }


        /// <summary>
        /// NAMUGA Barcode / MES 처리 중 발생한
        /// Error 내용을 MMI에 전달한다.
        ///
        /// 실제 Alarm 처리 방식은 추후
        /// NAMUGA 전용 Alarm 사양과 함께 적용한다.
        /// </summary>
        private void NAMUGA_NotifyAlarm(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            Debugs.Get.MMI.Error($"[NAMUGA] {message}");

            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(NAMUGA_NotifyAlarm),message);

                return;
            }

            Notice($"NAMUGA MES | {message}");
            //
            // NAMUGA MES Error Alarm
            // D1207.07 Toggle
            //
            _plcPort?.WriteD1207_ToggleAlarm(REF.ALARM_TOGGLE.B07_MesNoResponseError);
        }

        /// <summary>
        /// NAMUGA Barcode Scanner Error를
        /// Lane별 PLC Alarm으로 전달한다.
        /// </summary>
        private void NAMUGA_NotifyScannerAlarm(Lane lane, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            Debugs.Get.MMI.Error($"[NAMUGA] {message}");

            if (IsDisposed || Disposing)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action<Lane, string>(NAMUGA_NotifyScannerAlarm), lane, message);

                return;
            }

            new AutoClosingPopupForm1(message, 3000, this);

            _plcPort?.WriteD1207_12_ScannerError(lane);
        }

        #endregion

        #region Recipe

        /// <summary>
        /// 현재 MMI에서 사용 중인 Recipe 정보를
        /// NamugaProcess에 전달한다.
        /// </summary>
        private void UpdateNAMUGACurrentRecipe()
        {
            if (_namugaProcess == null)
                return;

            string recipeName = GetCurrentFileName();

            _namugaProcess.SetCurrentRecipe(recipeName);

            Debugs.Get.MMI.Info($"[NAMUGA] Current Recipe = {recipeName}");
        }

        #endregion

        #region Barcode Scan Timer

        /// <summary>
        /// NAMUGA 제품 감지 상태를 확인하기 위한 Timer를 시작한다.
        /// </summary>
        private void InitializeNAMUGAScanTimer()
        {
            DisposeNAMUGAScanTimer();

            _namugaPrevScannerDetected[0] = false;
            _namugaPrevScannerDetected[1] = false;

            _namugaScanTimer = new System.Timers.Timer();

            _namugaScanTimer.Interval = 100;
            _namugaScanTimer.Elapsed += NAMUGA_ScanTimer_Elapsed;

            _namugaScanTimer.AutoReset = true;

            _namugaScanTimer.Start();
        }


        /// <summary>
        /// NAMUGA Barcode Scan Timer를 종료하고 해제한다.
        /// </summary>
        private void DisposeNAMUGAScanTimer()
        {
            if (_namugaScanTimer == null)
                return;

            _namugaScanTimer.Stop();

            _namugaScanTimer.Elapsed -= NAMUGA_ScanTimer_Elapsed;

            _namugaScanTimer.Dispose();

            _namugaScanTimer = null;

            _namugaPrevScannerDetected[0] = false;
            _namugaPrevScannerDetected[1] = false;
        }

        private void NAMUGA_ScanTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (_namugaProcess == null)
                return;

            //
            // MES OFF
            //
            if (!_namugaProcess.MESEnabled)
            {
                _namugaPrevScannerDetected[0] = false;
                _namugaPrevScannerDetected[1] = false;

                return;
            }

            //
            // Lane1
            //
            NAMUGA_ProcessScannerLane(Lane.Lane1, 0, PV.Get.is1LanePWBOK, PV.Get.is1LaneScannerOK);

            //
            // Lane2
            //
            // SetPWBMonitor == 1이면
            // Lane2 Barcode 기능을 사용하지 않는다.
            //
            if (PREF.Get().SetPWBMonitor != 1)
            {
                NAMUGA_ProcessScannerLane(Lane.Lane2, 1, PV.Get.is2LanePWBOK, PV.Get.is2LaneScannerOK);
            }
        }

        /// <summary>
        /// 지정된 Lane의 Scanner 위치 제품 감지 상태를 확인하고
        /// Barcode Scan / Track-In 상태를 처리한다.
        /// </summary>
        private void NAMUGA_ProcessScannerLane(Lane lane, int laneIndex, bool scannerDetected, bool scannerOk)
        {
            //
            // Scanner 위치에서 제품이 빠짐
            //
            if (!scannerDetected)
            {
                if (_namugaPrevScannerDetected[laneIndex])
                {
                    _namugaProcess.ResetTrackInState(lane);

                    Debugs.Get.MMI.Info(
                        $"[NAMUGA] Scanner product released. " +
                        $"Lane = {laneIndex + 1}, " +
                        $"Track-In state reset.");
                }

                _namugaPrevScannerDetected[laneIndex] = false;

                return;
            }

            //
            // 제품 감지
            //
            _namugaPrevScannerDetected[laneIndex] = true;

            //
            // MES Login 전에는 Scan / REFLOW_IN을
            // 시작하지 않는다.
            //
            if (!_namugaProcess.IsLoggedIn)
            {
                return;
            }

            //
            // Barcode 정상 인식 완료 전까지 Scan 요청
            //
            if (!scannerOk)
            {
                // TEST_260922
                /*Console.WriteLine(
                    $"[{DateTime.Now:HH:mm:ss.fff}][MMI][SCAN REQUEST] " +
                    $"Lane={laneIndex + 1}, " +
                    $"Detected={scannerDetected}, " +
                    $"ScannerOK={scannerOk}, " +
                    $"D3602=0x{PV.Get.D3602:X4}");*/

                _namugaProcess.ScanBarcode(lane);
            }
        }

        /// <summary>
        /// NAMUGA REFLOW_IN 실패 건을 재전송한다.
        /// </summary>
        private void RetryNAMUGAReflowIn(Lane lane)
        {
            if (_namugaProcess == null)
                return;

            _namugaProcess.RetryReflowIn(lane);
        }

        /// <summary>
        /// Reflow Alarm 발생 시 NAMUGA Panel 상태를 처리한다.
        /// </summary>
        private void NAMUGA_AlarmOccurred(Alarm alarm)
        {
            if (alarm == null)
                return;

            if (!PREF2.Get.isNamuga_Vina)
                return;

            if (_namugaProcess == null)
                return;

            if (!_namugaProcess.MESEnabled)
                return;

            if (!alarm.Error)
                return;

            if (!NAMUGA_IsNgAlarm(alarm))
                return;

            // TEST_260922
            /*Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss.fff}][MMI][ALARM NG APPLY] " +
                $"Title={alarm.Title}, " +
                $"Level={alarm.Level}");*/

            NAMUGA_MarkActivePanelsNg(alarm.Title);

            Debugs.Get.MMI.Info(
               $"[NAMUGA] Critical Alarm occurred. " +
               $"ID = {alarm.ID}, " +
               $"Level = {alarm.LevelType}, " +
               $"Title = {alarm.Title}");
        }

        /// <summary>
        /// NAMUGA 제품 NG 처리 대상 Alarm인지 확인한다.
        /// Critical Warning / Critical Alarm만 NG 처리한다.
        /// </summary>
        private bool NAMUGA_IsNgAlarm(Alarm alarm)
        {
            if (alarm == null)
                return false;

            bool criticalWarning =
                REF.IsOn(alarm.Level, Main.CIRTICAL) ||
                REF.IsOn(alarm.Level, Main.NEW_CIRTICAL);

            bool criticalAlarm =
                REF.IsOn(alarm.Level, Main.CIRTICAL_A) ||
                REF.IsOn(alarm.Level, Main.NEW_CIRTICAL_A);

            return criticalWarning || criticalAlarm;
        }

        /// <summary>
        /// PCB 배출 시 NAMUGA REFLOW_OUT 처리를 수행한다.
        /// </summary>
        private void NAMUGA_PcbExited(PCBInfo pcb)
        {
            if (pcb == null)
                return;

            if (!PREF2.Get.isNamuga_Vina)
                return;

            if (_namugaProcess == null)
                return;

            if (!_namugaProcess.MESEnabled)
                return;

            if (string.IsNullOrEmpty(pcb.Barcode))
            {
                Debugs.Get.MMI.Error("[NAMUGA] REFLOW_OUT skipped. Barcode is empty.");

                return;
            }

            NAMUGAPanelState panel;

            if (!_namugaActivePanels.TryGetValue(pcb.Barcode, out panel))
            {
                Debugs.Get.MMI.Error($"[NAMUGA] REFLOW_OUT Panel state not found. Barcode = {pcb.Barcode}");

                return;
            }

            DateTime exitTime = DateTime.Now;

            //
            // TrackOut 시점에 PANEL 단위 생산 Log 생성
            //
            panel.LogFilePath = NAMUGA_SavePanelLog(panel, exitTime);

            //
            // Log 파일 생성 실패 시
            // 빈 FILE_LOCATION으로 REFLOW_OUT을 보내지 않도록 한다.
            //
            if (string.IsNullOrEmpty(panel.LogFilePath))
            {
                Debugs.Get.MMI.Error(
                    $"[NAMUGA] REFLOW_OUT skipped. " +
                    $"Panel Log create failed. " +
                    $"Barcode = {panel.Barcode}");

                return;
            }

            bool success = _namugaProcess.ReflowOut(panel.Lane, panel.Barcode, panel.OperatorID, panel.IsNg, panel.NgReason, panel.LogFilePath);

            if (!success)
            {
                Debugs.Get.MMI.Error(
                    $"[NAMUGA] REFLOW_OUT Failed. " +
                    $"Barcode = {panel.Barcode}");
            }

            _namugaActivePanels.Remove(panel.Barcode);

            Debugs.Get.MMI.Info(
                $"[NAMUGA] PCB Exited. " +
                $"Barcode = {panel.Barcode}, " +
                $"Result = {(panel.IsNg ? "NG" : "OK")}, " +
                $"Log = {panel.LogFilePath}");
        }

        /// <summary>
        /// 사용자가 PCB Remove 기능으로 생산 중 PCB를 수동 삭제할 때
        /// NAMUGA Active Panel을 종료 처리한다.
        ///
        /// 이미 Alarm으로 NG 처리된 Panel은 기존 NG Reason을 유지한다.
        /// 정상 Panel을 수동 Remove한 경우에는 MANUAL PCB REMOVE 사유로 NG 처리한다.
        ///
        /// PANEL Log는 REFLOW_OUT 직전에 TrackOut 단위로 생성하며,
        /// REFLOW_OUT 성공한 Panel만 Active Panel 목록에서 제거한다.
        /// </summary>
        private void NAMUGA_RemoveActivePanels()
        {
            if (!PREF2.Get.isNamuga_Vina)
                return;

            if (_namugaProcess == null)
                return;

            if (!_namugaProcess.MESEnabled)
                return;

            if (_namugaActivePanels.Count == 0)
                return;

            //
            // foreach 도중 Dictionary를 직접 Remove하지 않기 위해
            // 현재 Panel 목록을 별도로 복사한다.
            //
            var panels = _namugaActivePanels.Values.ToList();

            //
            // REFLOW_OUT 성공한 Panel만 마지막에 제거한다.
            //
            var completedBarcodes = new List<string>();

            foreach (NAMUGAPanelState panel in panels)
            {
                if (panel == null)
                    continue;

                if (string.IsNullOrEmpty(panel.Barcode))
                    continue;

                //
                // 기존 Alarm으로 이미 NG 처리된 경우에는
                // 최초 Alarm Reason을 그대로 유지한다.
                //
                if (!panel.IsNg)
                {
                    panel.IsNg = true;
                    panel.NgReason = "MANUAL PCB REMOVE";
                }

                DateTime exitTime = DateTime.Now;

                //
                // TrackOut 시점에 최종 Panel 상태를 기준으로
                // PANEL 단위 생산 Log를 생성한다.
                //
                panel.LogFilePath = NAMUGA_SavePanelLog(panel, exitTime);

                if (string.IsNullOrEmpty(panel.LogFilePath))
                {
                    Debugs.Get.MMI.Error(
                        $"[NAMUGA] Manual Remove Log create failed. " +
                        $"Barcode = {panel.Barcode}");

                    continue;
                }

                //
                // Manual Remove는 NG TrackOut 처리한다.
                //
                bool success = _namugaProcess.ReflowOut(panel.Lane, panel.Barcode, panel.OperatorID, panel.IsNg, panel.NgReason, panel.LogFilePath);

                if (!success)
                {
                    //
                    // REFLOW_OUT 실패 시 Panel 상태를 삭제하지 않는다.
                    // 추후 재처리를 위해 Active Panel 상태를 유지한다.
                    //
                    Debugs.Get.MMI.Error(
                        $"[NAMUGA] Manual PCB Remove REFLOW_OUT Failed. " +
                        $"Lane = {panel.Lane}, " +
                        $"Barcode = {panel.Barcode}, " +
                        $"Reason = {panel.NgReason}");

                    continue;
                }

                completedBarcodes.Add(panel.Barcode);

                Debugs.Get.MMI.Info(
                    $"[NAMUGA] Manual PCB Remove. " +
                    $"Lane = {panel.Lane}, " +
                    $"Barcode = {panel.Barcode}, " +
                    $"Result = NG, " +
                    $"Reason = {panel.NgReason}, " +
                    $"Log = {panel.LogFilePath}");
            }

            //
            // MES REFLOW_OUT 성공한 Panel만
            // Active Panel 목록에서 제거한다.
            //
            foreach (string barcode in completedBarcodes)
            {
                _namugaActivePanels.Remove(barcode);
            }
        }

        /// <summary>
        /// PCB가 Reflow에 정상 등록된 후
        /// NAMUGA Panel 정보를 확인한다.
        /// </summary>
        private void NAMUGA_PcbEntered(Lane lane, string barcode)
        {
            if (!PREF2.Get.isNamuga_Vina)
                return;

            if (_namugaProcess == null)
                return;

            if (!_namugaProcess.MESEnabled)
                return;

            if (string.IsNullOrEmpty(barcode))
                return;

            if (_namugaActivePanels.ContainsKey(barcode))
            {
                Debugs.Get.MMI.Error($"[NAMUGA] PCB Entered duplicate Barcode. Barcode = {barcode}");

                return;
            }

            int laneIndex;

            if (lane == Lane.Lane1)
            {
                laneIndex = 0;
            }
            else if (lane == Lane.Lane2)
            {
                laneIndex = 1;
            }
            else
            {
                Debugs.Get.MMI.Error($"[NAMUGA] PCB Entered failed. Invalid Lane = {lane}");

                return;
            }

            if (string.IsNullOrWhiteSpace(_namugaApprovedOperatorIds[laneIndex]))
            {
                Debugs.Get.MMI.Error(
                    $"[NAMUGA] PCB Entered failed. " +
                    $"Approved Operator ID is empty. " +
                    $"Lane = {laneIndex + 1}, " +
                    $"Barcode = {barcode}");

                return;
            }

            var panel = new NAMUGAPanelState()
            {
                Lane = lane,
                Barcode = barcode,
                OperatorID = _namugaApprovedOperatorIds[lane == Lane.Lane1 ? 0 : 1],
                RecipeName = _namugaProcess.CurrentRecipeId,
                IsNg = false,
                NgReason = "",
                EnterTime = DateTime.Now
            };

            panel.LogFilePath = "";

            _namugaActivePanels.Add(barcode, panel);

            //NAMUGA_WritePanelLog(panel, "PCB ENTER");

            Debugs.Get.MMI.Info(
               $"[NAMUGA] PCB Entered. " +
               $"Lane = {laneIndex + 1}, " +
               $"Barcode = {barcode}, " +
               $"Operator ID = {panel.OperatorID}");

            //
            // 해당 제품의 Operator ID는 Active Panel에 저장되었으므로
            // Lane 임시 저장값을 초기화한다.
            //
            _namugaApprovedOperatorIds[laneIndex] = "";
        }

        #endregion

        #region Panel Log

        /// <summary>
        /// NAMUGA Panel별 생산 Log 파일을 생성한다.
        /// </summary>
        /*
        private string NAMUGA_CreatePanelLog(NAMUGAPanelState panel)
        {
            try
            {
                string directory =
                    Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "NAMUGALog",
                        DateTime.Now.ToString("yyyyMMdd"));

                Directory.CreateDirectory(directory);

                string barcode = NAMUGA_MakeSafeFileName(panel.Barcode);

                string fileName = $"{barcode}_{DateTime.Now:HHmmssfff}.log";

                string filePath = Path.Combine(directory, fileName);

                System.IO.File.WriteAllText(filePath, $"PANEL_ID={panel.Barcode}\r\n" + $"LANE={panel.Lane}\r\n" + $"ENTER_TIME={panel.EnterTime:yyyy-MM-dd HH:mm:ss.fff}\r\n");

                return filePath;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error($"[NAMUGA] Panel Log create failed. {ex.Message}");

                return "";
            }
        }
        */

        /// <summary>
        /// Barcode를 파일명으로 사용할 수 있도록 변환한다.
        /// </summary>
        private string NAMUGA_MakeSafeFileName(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "UNKNOWN";

            foreach (char c in Path.GetInvalidFileNameChars())
            {
                value = value.Replace(c, '_');
            }

            return value;
        }

        /// <summary>
        /// NAMUGA Panel Log에 생산 이력을 추가한다.
        /// </summary>
        /*
        private void NAMUGA_WritePanelLog(NAMUGAPanelState panel, string message)
        {
            if (panel == null)
                return;

            if (string.IsNullOrEmpty(panel.LogFilePath))
                return;

            try
            {
                System.IO.File.AppendAllText(panel.LogFilePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} | {message}\r\n");
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error($"[NAMUGA] Panel Log write failed. Barcode = {panel.Barcode}, Error = {ex.Message}");
            }
        }
        */

        /// <summary>
        /// NAMUGA REFLOW_OUT 시점에
        /// PANEL 단위 생산 결과 Log 파일을 생성한다.
        ///
        /// 생성된 전체 파일 경로는
        /// REFLOW_OUT의 FILE_LOCATION으로 전달한다.
        /// </summary>
        private string NAMUGA_SavePanelLog(NAMUGAPanelState panel, DateTime exitTime)
        {
            if (panel == null)
                return "";

            try
            {
                string barcode = NAMUGA_MakeSafeFileName(panel.Barcode);

                //
                // 사용자가 설정한 NAMUGA Log Base Directory를 사용한다.
                // 설정값이 없으면 실행경로\NAMUGALog를 기본값으로 사용한다.
                //
                string baseDirectory = NAMUGA_GetLogBaseDirectory();

                //
                // FILE_LOCATION 규격
                // {BaseDirectory}\{COMPONENT_ID}\{COMPONENT_ID}.log
                //
                string panelDirectory = Path.Combine(baseDirectory,barcode);

                Directory.CreateDirectory(panelDirectory);

                string fileName = $"{barcode}.log";

                string filePath = Path.Combine(panelDirectory, fileName);

                //
                // Header / Data 생성
                //
                string header = NAMUGA_GetPanelLogHeader();

                string value = NAMUGA_GetPanelLogValues(panel, exitTime);

                //
                // 기존 Main.cs의 PV Log 저장 방식을 그대로 사용한다.
                //
                ToFile(filePath, header, value);

                return filePath;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(
                    $"[NAMUGA] Panel Log save failed. " +
                    $"Barcode = {panel.Barcode}, " +
                    $"Error = {ex.Message}");

                return "";
            }
        }

        /// <summary>
        /// NAMUGA 생산 Log 저장 기본 경로를 반환한다.
        /// 설정값이 없는 경우 실행경로\NAMUGALog를 사용한다.
        /// </summary>
        private string NAMUGA_GetLogBaseDirectory()
        {
            if (_namugaProcess != null && !string.IsNullOrWhiteSpace( _namugaProcess.LogDirectory))
            {
                return _namugaProcess.LogDirectory;
            }

            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NAMUGALog");
        }

        /// <summary>
        /// NAMUGA PANEL Log Header를 생성한다.
        /// </summary>
        private string NAMUGA_GetPanelLogHeader()
        {
            var value = new StringBuilder();

            //
            // PANEL 추적성
            //
            value.Append("TrackOut Time\t");
            value.Append("Panel ID\t");
            value.Append("Lane\t");
            value.Append("Operator ID\t");
            value.Append("Recipe\t");
            value.Append("Enter Time\t");
            value.Append("Exit Time\t");
            value.Append("Process Time(sec)\t");
            value.Append("Result\t");
            value.Append("Reason\t");

            //
            // Reflow 상태
            //
            value.Append("Mode\t");
            value.Append("Total Elec.Power(kWh)\t");
            value.Append("Instantaneous Power(kW)\t");
            value.Append("Total FlowRate\t");
            value.Append("Instantaneous FlowRate\t");
            value.Append("O2 Unit\t");
            value.Append("O2\t");
            value.Append("N2 / Air\t");
            value.Append("PWB IN\t");
            value.Append("PWB OUT\t");

            //
            // Blower
            //
            if (BMS_NAMES != null)
            {
                for (int i = 0; i < BMS_NAMES.Length; i++)
                {
                    value.Append(BMS_NAMES[i] + "\t");
                }
            }

            //
            // Conveyor Speed
            //
            if (CVS_NAMES != null)
            {
                for (int i = 0; i < CVS_NAMES.Length; i++)
                {
                    value.Append(CVS_NAMES[i] + "\t");
                }
            }

            //
            // Heat Zone SV / PV
            //
            if (GaugeHeatZone != null)
            {
                for (int i = 0; i < GaugeHeatZone.Length; i++)
                {
                    bool top = i % 2 == 0;

                    string zoneName = top? PREF.Get().SetZoneTopName : PREF.Get().SetZoneBotName;

                    int zoneNo = i / 2 + 1;

                    value.Append($"{zoneName} SV{zoneNo}\t");

                    value.Append($"{zoneName} PV{zoneNo}\t");
                }
            }

            //
            // Entry Zone
            //
            if (GaugeEntryZone != null)
            {
                value.Append($"{PREF.Get().SetZoneFrontName} SV\t");

                value.Append($"{PREF.Get().SetZoneFrontName} PV\t");
            }

            //
            // Cool Zone
            //
            if (GaugeCoolZone != null)
            {
                for (int i = 0; i < GaugeCoolZone.Length; i++)
                {
                    value.Append($"{PREF.Get().SetZoneCoolName} SV{i + 1}\t");

                    value.Append($"{PREF.Get().SetZoneCoolName} PV{i + 1}\t");
                }
            }

            //
            // 마지막 Tab 제거
            //
            if (value.Length > 0 && value[value.Length - 1] == '\t')
            {
                value.Remove(value.Length - 1, 1);
            }

            return value.ToString();
        }

        /// <summary>
        /// TrackOut 시점의 PANEL 생산 결과 및
        /// Reflow 주요 PV 값을 생성한다.
        /// </summary>
        private string NAMUGA_GetPanelLogValues(NAMUGAPanelState panel, DateTime exitTime)
        {
            var value = new StringBuilder();

            double processTime = (exitTime - panel.EnterTime).TotalSeconds;

            //
            // TrackOut Time
            //
            value.Append(exitTime.ToString("yyyy-MM-dd HH:mm:ss"));

            //
            // Panel ID
            //
            value.Append("\t");            
            value.Append(panel.Barcode);

            //
            // Lane
            //
            value.Append("\t");            
            value.Append(panel.Lane);

            //
            // Operator ID
            //
            value.Append("\t");
            value.Append(panel.OperatorID);

            //
            // Recipe
            //
            value.Append("\t");
            value.Append(panel.RecipeName);

            //
            // Enter / Exit Time
            //
            value.Append("\t");
            value.Append(panel.EnterTime.ToString("yyyy-MM-dd HH:mm:ss"));

            value.Append("\t");
            value.Append(exitTime.ToString("yyyy-MM-dd HH:mm:ss"));

            //
            // Process Time
            //
            value.Append("\t");
            value.Append(processTime.ToString("F1"));

            //
            // Result
            //
            value.Append("\t");
            value.Append(panel.IsNg? "NG" : "OK");

            //
            // Reason
            //
            value.Append("\t");
            value.Append(panel.IsNg? panel.NgReason : "");

            //
            // Mode
            //
            value.Append("\t");

            value.Append(_runState == RUN_AUTO? "AUTO" : _runState == RUN_AUTOSTOP? "AUTOSTOP" : _runState == RUN_MANUAL? "MANUAL" : _runState == RUN_CLEAN? "CLEAN": "STOP");

            //
            // Power
            //
            value.Append("\t");

            value.Append(uiConsumptionMonitor != null? uiConsumptionMonitor.GetTotalElectricEnergy().ToString() : "0");

            value.Append("\t");

            value.Append(uiConsumptionMonitor != null? uiConsumptionMonitor.GetCurrentElectricEnergy().ToString() : "0");

            //
            // Flow
            //
            value.Append("\t");

            value.Append(uiConsumptionMonitor != null? uiConsumptionMonitor.GetTotalFlux().ToString() : "0");

            value.Append("\t");

            value.Append(uiConsumptionMonitor != null? uiConsumptionMonitor.GetCurrentFlux().ToString() : "0");

            //
            // O2
            //
            value.Append("\t");
            value.Append(IsPPM()? "PPM" : "%");

            value.Append("\t");
            value.Append(PV.Get.AirPv);

            value.Append("\t");
            value.Append(IsN2()? "N2" : "Air");

            //
            // Count
            //
            value.Append("\t");

            value.Append(uiInCountDisplay != null? uiInCountDisplay.GetAllValue().ToString() : "0");

            value.Append("\t");

            value.Append(uiOutCountDisplay != null? uiOutCountDisplay.GetAllValue().ToString() : "0");

            //
            // Blower
            //
            value.Append("\t");

            value.Append(uiInverterMonitor != null? uiInverterMonitor.GetPvString("\t") : "");

            //
            // Conveyor Speed
            //
            value.Append("\t");

            value.Append(CtrConveyorInfoView != null? CtrConveyorInfoView.CVS_GetPvString("\t") : "");

            //
            // Heat Zone
            //
            if (GaugeHeatZone != null)
            {
                for (int i = 0; i < GaugeHeatZone.Length; i++)
                {
                    value.Append("\t");
                    value.Append(GaugeHeatZone[i].SV);

                    value.Append("\t");
                    value.Append(GaugeHeatZone[i].PV);
                }
            }

            //
            // Entry Zone
            //
            if (GaugeEntryZone != null)
            {
                value.Append("\t");
                value.Append(GaugeEntryZone.SV);

                value.Append("\t");
                value.Append(GaugeEntryZone.PV);
            }

            //
            // Cool Zone
            //
            if (GaugeCoolZone != null)
            {
                for (int i = 0; i < GaugeCoolZone.Length; i++)
                {
                    value.Append("\t");
                    value.Append(GaugeCoolZone[i].SV);

                    value.Append("\t");
                    value.Append(GaugeCoolZone[i].PV);
                }
            }

            return value.ToString();
        }

        /// <summary>
        /// 현재 Reflow 내부의 모든 NAMUGA Panel을 NG 처리한다.
        /// </summary>
        private void NAMUGA_MarkActivePanelsNg(string alarmName)
        {
            if (_namugaActivePanels.Count == 0)
                return;

            foreach (var item in _namugaActivePanels)
            {
                NAMUGAPanelState panel = item.Value;

                if (panel == null)
                    continue;

                // 이미 NG 처리된 Panel은
                // 최초 Alarm Reason을 유지한다.
                if (panel.IsNg)
                    continue;

                panel.IsNg = true;
                panel.NgReason = alarmName ?? "";

                // TEST_260922
                /*Console.WriteLine(
                    $"[{DateTime.Now:HH:mm:ss.fff}][MMI][PANEL NG] " +
                    $"Lane={panel.Lane}, " +
                    $"Barcode={panel.Barcode}, " +
                    $"Reason={panel.NgReason}");*/

                Debugs.Get.MMI.Info($"[NAMUGA] PCB NG. Barcode = {panel.Barcode}, Alarm = {panel.NgReason}");
            }
        }

        #endregion

        /// <summary>
        /// NAMUGA MES 사용 시 AutoRun 진입에 필요한
        /// 기본 조건을 확인한다.
        /// </summary>
        private bool NAMUGA_CheckAutoRunCondition()
        {
            if (!PREF2.Get.isNamuga_Vina)
                return true;

            if (_namugaProcess == null)
                return true;

            if (!_namugaProcess.MESEnabled)
                return true;

            if (!_namugaProcess.IsLoggedIn)
            {
                new AutoClosingPopupForm1("MES Login is required.", 3000, this);

                return false;
            }

            if (string.IsNullOrWhiteSpace(_namugaProcess.CurrentRecipeId))
            {
                new AutoClosingPopupForm1("Current Recipe is not available.", 3000, this);

                return false;
            }

            return true;
        }
    }
}