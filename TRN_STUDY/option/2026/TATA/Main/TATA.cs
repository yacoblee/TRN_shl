using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TATA.UI;
using TsmReference;

namespace TATA.Main
{
    /// <summary>
    /// Reflow 본체에 TATA 옵션 기능을 연결하는 진입점이다.
    /// </summary>
    public partial class TATA
    {
        /// <summary>
        /// Reflow 본체와 통신하기 위한 장비 인터페이스이다.
        /// </summary>
        private IRF RF;

        /// <summary>
        /// TATA 옵션 메뉴의 최상위 항목이다.
        /// </summary>
        private ToolStripMenuItem MenuMain;

        /// <summary>
        /// TATA 설정 창 메뉴이다.
        /// </summary>
        private ToolStripMenuItem MenuShowSettings;

        /// <summary>
        /// TATA 로그 표시 메뉴이다.
        /// </summary>
        private ToolStripMenuItem MenuShowBarcodeLogs;

        /// <summary>
        /// GEM 로그 표시 메뉴이다.
        /// </summary>
        private ToolStripMenuItem MenuShowSecsGemLogs;


        /// <summary>
        /// TATA Barcode/Scanner 입력을 전달하는 인터페이스이다.
        /// </summary>
        private IBarcodeInputProtocol _BarcodeInterface;

        /// <summary>
        /// TATA SECS/GEM 통신 객체이다.
        /// </summary>
        private GemProtocol _Gem;

        /// <summary>
        /// TATA 옵션 상태 표시 창이다.
        /// </summary>
        private StateView _StateView;

        private const int MinimumMainFormWidthWithStateView = 1024;
        private const int SecsGemRecoveryIntervalMilliseconds = 1000;

        private readonly object _SecsGemLifecycleSync = new object();
        private readonly object _SecsGemStateSync = new object();
        private readonly TataPassiveListenerRecovery _PassiveListenerRecovery =
            new TataPassiveListenerRecovery();
        private readonly TataSecsGemStartupRetry _SecsGemStartupRetry =
            new TataSecsGemStartupRetry();
        private readonly TataSecsGemRecoverySignalBuffer<GemProtocol> _SecsGemRecoverySignals =
            new TataSecsGemRecoverySignalBuffer<GemProtocol>();
        private readonly TataSecsGemRecoverySignalReplayState _SecsGemRecoverySignalState =
            new TataSecsGemRecoverySignalReplayState();

        private bool _StateViewLayoutUpdating;

        private bool _SecsGemRestartInProgress;

        private bool _SecsGemShutdownRequested;

        private int _StateViewPreferredWidth;

        private Timer _SecsGemRecoveryTimer;

        /// <summary>
        /// TATA 옵션 진입점을 생성한다.
        /// </summary>
        public TATA(IRF rf)
        {
            Debugs.Get.TATA.Info();

            RF = rf;
        }

        /// <summary>
        /// TATA 옵션 기능을 켜거나 해제한다.
        /// SECS/GEM 승인 기반 기능을 초기화하되, PLC SMEMA 출력은 설정된 매핑이 있을 때만 쓴다.
        /// Initializes SECS/GEM approval logic and writes PLC SMEMA outputs only when a mapping is configured.
        /// TATA/TN932는 기존 회사 주소인 D1206.04~.07 block과 D1206.12~.15 trigger를 기본 재활용한다.
        /// TATA/TN932 reuses the existing company addresses, D1206.04-.07 block and D1206.12-.15 trigger, by default.
        /// 원본 TN932 레더에는 D1206 소비 접점이 보이지 않으므로 PLC 작업본에서 실제 Lane 수만큼 FReady 앞에 접점을 추가해야 한다.
        /// The original TN932 ladder does not show D1206 consumer contacts, so the PLC working copy must add them before FReady for the lanes that physically exist.
        /// </summary>
        public void Init(bool on)
        {
            Debugs.Get.TATA.Info(new { on });

            lock (_SecsGemLifecycleSync)
            {
                if (on)
                {
                    lock (_SecsGemStateSync)
                        _SecsGemShutdownRequested = false;
                    _SecsGemStartupRetry.Clear();

                    InitLanguage(true);
                    ApplyPlcStartupInterlocks(true);

                    InitMenu(true);
                    InitStateView(true);
                    InitBarcodeInterface(true);
                    InitSecsGemRecoveryTimer(true);
                    CompleteSecsGemStartupAttempt(TryStartSecsGemProtocolWithReplay());
                }
                else
                {
                    lock (_SecsGemStateSync)
                        _SecsGemShutdownRequested = true;
                    _SecsGemStartupRetry.Clear();

                    InitSecsGemRecoveryTimer(false);
                    ApplyPlcStartupInterlocks(false);

                    InitBarcodeInterface(false);
                    InitSecsGemProtocol(false);
                    InitStateView(false);
                    InitMenu(false);
                    InitLanguage(false);
                }
            }
        }


        /// <summary>
        /// KO: TATA 옵션 리소스 언어를 Reflow 본체의 언어 선택과 동기화한다.
        /// EN: Synchronizes TATA option resources with the Reflow host language selection.
        /// </summary>
        private void InitLanguage(bool on)
        {
            if (on)
            {
                ApplyLanguage(RF?.Culture);

                RF.GlobalLanguageChanged -= RF_GlobalLanguageChanged;
                RF.GlobalLanguageChanged += RF_GlobalLanguageChanged;
            }
            else
            {
                RF.GlobalLanguageChanged -= RF_GlobalLanguageChanged;
            }
        }

        /// <summary>
        /// KO: Reflow 본체에서 언어가 바뀔 때 이미 표시된 TATA 메뉴와 상태창도 같은 언어로 갱신한다.
        /// EN: Refreshes already visible TATA menu and state-view text when the Reflow host language changes.
        /// </summary>
        private void RF_GlobalLanguageChanged(object sender, CultureInfo culture)
        {
            ApplyLanguage(culture);
        }

        /// <summary>
        /// KO: TATA 전용 리소스와 TsmReference 공용 리소스를 같은 culture로 맞춘다.
        /// EN: Applies the same culture to TATA-specific resources and shared TsmReference resources.
        /// </summary>
        private void ApplyLanguage(CultureInfo culture)
        {
            var targetCulture = culture ?? RF?.Culture ?? CultureInfo.GetCultureInfo("en-US");

            Langs.Culture = targetCulture;
            TsmLangs.Culture = targetCulture;

            ApplyMenuLanguage();
            _StateView?.ApplyLanguage();
        }

        /// <summary>
        /// KO: TATA 옵션 메뉴 문자열을 현재 TATA.Langs.Culture 기준으로 다시 적용한다.
        /// EN: Reapplies TATA option menu text using the current TATA.Langs.Culture.
        /// </summary>
        private void ApplyMenuLanguage()
        {
            if (MenuMain != null)
                MenuMain.Text = Langs.SecsGem;

            if (MenuShowSettings != null)
                MenuShowSettings.Text = Langs.ShowSettings;

            if (MenuShowBarcodeLogs != null)
                MenuShowBarcodeLogs.Text = Langs.ShowLogs;

            if (MenuShowSecsGemLogs != null)
                MenuShowSecsGemLogs.Text = Langs.ShowSecsGemLogs;
        }
        /// <summary>
        /// 설정된 PLC SMEMA 출력 매핑에 따라 시작/종료 시 필요한 인터록만 기록한다.
        /// Writes only the startup/shutdown interlocks required by the configured PLC SMEMA mapping.
        /// TATA/Hanwha 기본값인 None은 시작/종료 시 별도 차단 비트를 쓰지 않는다.
        /// The TATA/Hanwha default, None, does not write a separate block bit on startup/shutdown.
        /// D1206.04~.07 block은 공용 함수가 4 Lane 전체를 지원하며, TN932 작업본에서는 실제 Lane 수만큼 접점을 추가한다.
        /// D1206.04-.07 block is supported for all four lanes by the shared function; the TN932 working copy inserts contacts for the lanes that physically exist.
        /// 향후 한화/TATA 레더에 장비 준비 출력(FReady/Y713)을 차단하는 Host permit 주소가 생기면
        /// 기존 D1206 호환 모드를 바꾸지 말고 TATA 전용 모드를 추가해 여기서 초기 상태를 정리한다.
        /// If the Hanwha/TATA ladder later exposes a Host-permit address that gates FReady/Y713,
        /// add a TATA-specific mode and initialize it here instead of changing the existing D1206 compatibility modes.
        /// </summary>
        private void ApplyPlcStartupInterlocks(bool on)
        {
            var block = on && CFG.Get.RequirePcbLoadConfirm;
            switch (CFG.Get.PlcSmemaOutputMode)
            {
                case TataPlcSmemaOutputMode.D1206BlockAndToggle:
                    RF.WriteD1206_04_SmemaBlock(Lane.All, block);
                    break;

                case TataPlcSmemaOutputMode.StdTsmD3602AndD1206:
                    RF.WriteD1206_04_SmemaBlock(Lane.All, block);
                    RF.WriteD3602_00_STD_TSM_READY(on);
                    break;

                default:
                    Debugs.Get.TATA.Info(new
                    {
                        PlcStartupInterlock = "Skipped",
                        CFG.Get.PlcSmemaOutputMode,
                        on,
                        block
                    });
                    break;
            }
        }

        /// <summary>
        /// TATA 옵션 메뉴를 등록하거나 해제한다.
        /// </summary>
        private void InitMenu(bool on)
        {
            Debugs.Get.TATA.Info(new { on });

            if (on)
            {
                if (MenuShowSettings == null)
                {
                    MenuShowSettings = new ToolStripMenuItem(Langs.ShowSettings);
                    MenuShowSettings.Click += MenuShowSettings_Click;
                }
                if (MenuShowBarcodeLogs == null)
                {
                    MenuShowBarcodeLogs = new ToolStripMenuItem(Langs.ShowLogs);
                    MenuShowBarcodeLogs.Click += MenuShowLogs_Click;
                }
                if (MenuShowSecsGemLogs == null)
                {
                    MenuShowSecsGemLogs = new ToolStripMenuItem(Langs.ShowSecsGemLogs);
                    MenuShowSecsGemLogs.Click += MenuShowSecsGemLogs_Click;
                }

                if (MenuMain == null)
                {
                    MenuMain = new ToolStripMenuItem(Langs.SecsGem);
                    MenuMain.DropDownItems.Add(MenuShowSettings);
                    MenuMain.DropDownItems.Add(MenuShowBarcodeLogs);
                    MenuMain.DropDownItems.Add(MenuShowSecsGemLogs);

                    RF.AddMenu(MenuMain);
                }

                ApplyMenuLanguage();
            }
            else
            {
                if (MenuMain != null)
                {
                    RF.RemoveMenu(MenuMain);

                    MenuMain.DropDownItems.Remove(MenuShowSettings);
                    MenuMain.DropDownItems.Remove(MenuShowBarcodeLogs);
                    MenuMain.DropDownItems.Remove(MenuShowSecsGemLogs);

                    MenuMain.Dispose();
                    MenuMain = null;
                }
                if (MenuShowSettings != null)
                {
                    MenuShowSettings.Click -= MenuShowSettings_Click;
                    MenuShowSettings.Dispose();
                    MenuShowSettings = null;
                }
                if (MenuShowBarcodeLogs != null)
                {
                    MenuShowBarcodeLogs.Click -= MenuShowLogs_Click;
                    MenuShowBarcodeLogs.Dispose();
                    MenuShowBarcodeLogs = null;
                }
                if (MenuShowSecsGemLogs != null)
                {
                    MenuShowSecsGemLogs.Click -= MenuShowSecsGemLogs_Click;
                    MenuShowSecsGemLogs.Dispose();
                    MenuShowSecsGemLogs = null;
                }
            }
        }
        private void MenuShowSecsGemLogs_Click(object sender, EventArgs e)
        {
            Debugs.Get.TATA.Info();

            try
            {
                System.Diagnostics.Process.Start("baretail.exe", $@"Logs\GemLog\{DateTime.Now:yyyyMMdd}\GEM_{DateTime.Now:yyyyMMdd}_[0001].LOG");
            }
            catch (Exception ex)
            {
                Debugs.Get.TATA.Error(ex);
            }
        }
        private void MenuShowSettings_Click(object sender, EventArgs e)
        {
            Debugs.Get.TATA.Info();

            try
            {
                var previousPcbReportMode = CFG.NormalizePcbReportMode(CFG.Get.PcbReportMode);
                var previousExternalPcbId = CFG.Get.UseExternalBarcodeInterface;
                var previousHostConfirm = CFG.Get.RequirePcbLoadConfirm;
                using (var dialog = new SettingsDialog(RF, () => _Gem == null || _Gem.CanChangePcbReportMode))
                {
                    dialog.ShowInTaskbar = false;

                    var owner = RF?.MainForm;
                    var result = owner != null ? dialog.ShowDialog(owner) : dialog.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        _StateView?.UpdateSettings();

                        InitBarcodeInterface(false);

                        var currentPcbReportMode = CFG.NormalizePcbReportMode(CFG.Get.PcbReportMode);
                        var pcbContractChanged = previousPcbReportMode != currentPcbReportMode ||
                            previousExternalPcbId != CFG.Get.UseExternalBarcodeInterface ||
                            previousHostConfirm != CFG.Get.RequirePcbLoadConfirm;
                        if (pcbContractChanged)
                        {
                            RecreateSecsGemProtocol();
                        }
                        else
                        {
                            RestartSecsGemProtocol();
                        }

                        InitBarcodeInterface(true);
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.TATA.Error(ex);
            }
        }
        private void MenuShowLogs_Click(object sender, EventArgs e)
        {
            Debugs.Get.TATA.Info();

            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Debugs.Get.TATA.GetFilePath());
            }
            catch (Exception ex)
            {
                Debugs.Get.TATA.Error(ex);
            }
        }

        /// <summary>
        /// 외부 바코드 인터페이스를 시작하거나 정리한다.
        /// </summary>
        private void InitBarcodeInterface(bool on)
        {
            Debugs.Get.TATA.Info(new { on });

            if (on)
            {
                _StateView?.SetBarcodeInterfaceEnabled(CFG.Get.UseExternalBarcodeInterface);
                _StateView?.SetBarcodeInterfaceIpPort(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port);

                if (!CFG.Get.UseExternalBarcodeInterface)
                {
                    Debugs.Get.TATA.Info(new { BarcodeInterface = "Disabled" });
                    return;
                }

                if (_BarcodeInterface == null)
                {
                    _BarcodeInterface = new EdgePcProtocol(RF);
                    _BarcodeInterface.ConnectedChanged += BarcodeInterface_ConnectedChanged;
                    _BarcodeInterface.BarcodeInfoChanged += BarcodeInterface_BarcodeInfoChanged;
                    _BarcodeInterface.Start(true);
                }
            }
            else
            {
                if (_BarcodeInterface != null)
                {
                    _BarcodeInterface.Start(false);
                    _BarcodeInterface.ConnectedChanged -= BarcodeInterface_ConnectedChanged;
                    _BarcodeInterface.BarcodeInfoChanged -= BarcodeInterface_BarcodeInfoChanged;
                    _BarcodeInterface.Dispose();
                    _BarcodeInterface = null;
                }
            }
        }

        /// <summary>
        /// 바코드 인터페이스 연결 상태를 상태 창에 반영한다.
        /// </summary>
        private void BarcodeInterface_ConnectedChanged(object s, bool connected)
        {
            if (!ReferenceEquals(s, _BarcodeInterface))
                return;
            Debugs.Get.TATA.Info(new { connected });

            _StateView?.SetBarcodeInterfaceConnected(connected);
        }

        /// <summary>
        /// 수신된 바코드 정보를 상태 창과 PCB 투입 확인 시퀀스로 전달한다.
        /// </summary>
        private void BarcodeInterface_BarcodeInfoChanged(object s, BarcodeInfo info)
        {
            var gem = _Gem;
            if (!ReferenceEquals(s, _BarcodeInterface) || info == null || gem == null)
                return;
            Debugs.Get.TATA.Info(new { Barcode = info.ToJson() });

            _StateView?.SetBarcodeInterfaceBarcode(info);

            if (info.LaneNo == 1)
            {
                gem.StartPcbLoadSequence1(info);
            }
            else if (info.LaneNo == 2)
            {
                gem.StartPcbLoadSequence2(info);
            }
        }

        /// <summary>
        /// TATA SECS/GEM 통신을 시작하거나 정리한다.
        /// </summary>
        private bool InitSecsGemProtocol(bool on)
        {
            Debugs.Get.TATA.Info(new { on });

            if (on)
            {
                if (_Gem == null)
                {
                    try
                    {
                        LogSecsGemRuntimePrecheck();
                        ConfigurePassiveListenerRecovery();

                        _Gem = new GemProtocol(RF);
                        _SecsGemRecoverySignals.SetSource(_Gem);
                        _SecsGemRecoverySignalState.Reset();
                        AttachSecsGemProtocolEvents(_Gem);
                        if (!_Gem.TryStartForRestart())
                            throw new InvalidOperationException("TATA SECS/GEM native start failed.");
                    }
                    catch (Exception ex)
                    {
                        var failedGem = _Gem;
                        _Gem = null;
                        DisposeSecsGemProtocol(failedGem);
                        _SecsGemRecoverySignals.Discard();
                        _SecsGemRecoverySignalState.Reset();
                        _PassiveListenerRecovery.Reset();
                        LogSecsGemStartupException(ex);
                        SetSecsGemStartupFailureState();
                        return false;
                    }
                }

                _StateView?.SetBarcodeInterfaceIpPort(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port);
                return _Gem != null;
            }

            var gem = _Gem;
            _Gem = null;
            var disposed = DisposeSecsGemProtocol(gem);
            _SecsGemRecoverySignals.Discard();
            _SecsGemRecoverySignalState.Reset();
            _PassiveListenerRecovery.Reset();
            return disposed;
        }

        private void AttachSecsGemProtocolEvents(GemProtocol gem)
        {
            gem.ConnectedChanged += _Gem_ConnectedChanged;
            gem.CommunicatedChanged += _Gem_CommunicatedChanged;
            gem.ControlStateChanged += _Gem_ControlStateChanged;
            gem.MessageReceived += _Gem_MessageReceived;
            gem.RescanBarcode += _Gem_RescanBarcode;
            gem.RecoverySignalObserved += _Gem_RecoverySignalObserved;
        }

        private void DetachSecsGemProtocolEvents(GemProtocol gem)
        {
            gem.ConnectedChanged -= _Gem_ConnectedChanged;
            gem.CommunicatedChanged -= _Gem_CommunicatedChanged;
            gem.ControlStateChanged -= _Gem_ControlStateChanged;
            gem.MessageReceived -= _Gem_MessageReceived;
            gem.RescanBarcode -= _Gem_RescanBarcode;
            gem.RecoverySignalObserved -= _Gem_RecoverySignalObserved;
        }

        private bool DisposeSecsGemProtocol(GemProtocol gem)
        {
            if (gem == null)
                return true;

            DetachSecsGemProtocolEvents(gem);
            try
            {
                gem.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                // 객체 참조와 이벤트는 이미 분리했으므로 다음 내부 Start 재시도를 막지 않는다.
                Debugs.Get.TATA.Error(ex);
                return false;
            }
        }

        private void SetSecsGemStartupFailureState()
        {
            try
            {
                _StateView?.SetSecsGemConnected(false);
                _StateView?.SetSecsGemEstablished(false);
                _StateView?.SetSecsGemControlState(GEM2_TATA.ControlState.Offline);
            }
            catch (Exception ex)
            {
                // 실패 표시가 통신 시작 재시도 자체를 중단시키면 안 된다.
                Debugs.Get.TATA.Error(ex);
            }
        }

        private bool TryStartSecsGemProtocolWithReplay()
        {
            GemProtocol startedGem = null;
            return TataSecsGemStartupAttempt.Run(
                delegate
                {
                    var started = InitSecsGemProtocol(true);
                    startedGem = _Gem;
                    return started;
                },
                delegate { ReplayCurrentSecsGemConnection(startedGem); });
        }

        private void ReplayCurrentSecsGemConnection(GemProtocol gem)
        {
            if (gem == null || !ReferenceEquals(gem, _Gem))
                return;

            lock (_SecsGemStateSync)
            {
                if (_SecsGemRestartInProgress || _SecsGemShutdownRequested ||
                    !ReferenceEquals(gem, _Gem))
                    return;
            }

            var snapshot = gem.CaptureRecoveryConnectionSignal();
            _SecsGemRecoverySignals.Record(gem, snapshot);
            DrainPendingSecsGemRecoverySignals(gem);

            _StateView?.SetSecsGemConnected(snapshot.Connected);
        }

        private void DrainPendingSecsGemRecoverySignals(GemProtocol gem)
        {
            if (gem == null || !ReferenceEquals(gem, _Gem))
                return;

            foreach (var signal in _SecsGemRecoverySignals.TakePending(gem))
            {
                _SecsGemRecoverySignalState.Apply(
                    _PassiveListenerRecovery,
                    signal);
            }
        }

        private bool TryCancelAutomaticRestartForBufferedUsableSession(GemProtocol gem)
        {
            if (gem == null || !ReferenceEquals(gem, _Gem))
                return false;

            return TataSecsGemAutomaticRestartGuard.TryCancelForCurrentUsableSession(
                _PassiveListenerRecovery,
                _SecsGemRecoverySignals.GetPendingSnapshot(gem),
                gem.IsCurrentUsableRecoverySignal);
        }

        private void CompleteSecsGemStartupAttempt(bool succeeded)
        {
            if (succeeded)
            {
                _SecsGemStartupRetry.Clear();
                return;
            }

            _SecsGemStartupRetry.Schedule();
            Debugs.Get.TATA.Info(
                "TATA SECS/GEM startup retry was scheduled after the five-second cooldown.");
        }

        private void ConfigurePassiveListenerRecovery()
        {
            _PassiveListenerRecovery.Configure(
                CFG.Get.PassiveMode,
                CFG.Get.IP,
                CFG.Get.Port);
        }

        /// <summary>
        /// TATA GEM 객체를 유지하면서 Stop 성공 뒤에만 Start를 수행한다.
        /// 자동 복구 중 Stop이 실패하면 단절 감시는 다음 tick까지 유지된다.
        /// </summary>
        private bool RestartSecsGemProtocol(bool automaticRecovery = false)
        {
            lock (_SecsGemLifecycleSync)
            {
                lock (_SecsGemStateSync)
                {
                    DrainPendingSecsGemRecoverySignals(_Gem);
                    if (automaticRecovery)
                        TryCancelAutomaticRestartForBufferedUsableSession(_Gem);

                    // ShouldRestart 판정 직후 S6F12가 도착해 pending이 해제된 경우에는
                    // 아직 시작하지 않은 자동 재시작을 취소한다.
                    if (automaticRecovery && !_PassiveListenerRecovery.IsRestartInFlight)
                        return false;

                    if (_SecsGemShutdownRequested || _SecsGemRestartInProgress)
                    {
                        _PassiveListenerRecovery.OnRestartCompleted(false);
                        return false;
                    }

                    _SecsGemRestartInProgress = true;
                }
                if (!automaticRecovery)
                    _SecsGemStartupRetry.Clear();

                var succeeded = false;
                var canceledBeforeStop = false;
                var gem = _Gem;
                TataSecsGemAutomaticStopClaim automaticStopClaim = null;
                try
                {
                    succeeded = TataSecsGemRestartExecution.Run(
                        gem != null,
                        delegate
                        {
                            var started = InitSecsGemProtocol(true);
                            gem = _Gem;
                            return started;
                        },
                        delegate
                        {
                            if (automaticRecovery)
                            {
                                // claim 뒤 lifecycle lock 대기 중 들어온 현재 세션 S6F12를
                                // native Stop 직전에 한 번 더 적용한다. 마지막 buffer guard와
                                // native Stop 사이 신호는 tracker의 automatic Stop claim이
                                // 순서를 결정한다.
                                DrainPendingSecsGemRecoverySignals(gem);
                                TryCancelAutomaticRestartForBufferedUsableSession(gem);
                                if (!_PassiveListenerRecovery.IsRestartInFlight)
                                {
                                    canceledBeforeStop = true;
                                    return false;
                                }

                                TataSecsGemAutomaticStopClaim successfulStopClaim;
                                var stopped = TataSecsGemAutomaticStopFence.TryStop(
                                    gem.TryClaimAutomaticRecoveryStop,
                                    _PassiveListenerRecovery.OnUsableSessionConfirmed,
                                    delegate { return _PassiveListenerRecovery.IsRestartInFlight; },
                                    gem.TryStopForRestart,
                                    gem.ReleaseAutomaticRecoveryStopClaim,
                                    out successfulStopClaim);
                                automaticStopClaim = successfulStopClaim;
                                if (!stopped && !_PassiveListenerRecovery.IsRestartInFlight)
                                    canceledBeforeStop = true;
                                if (!stopped && !canceledBeforeStop)
                                {
                                    Debugs.Get.TATA.Error(
                                        "TATA SECS/GEM stop failed. Recovery remains pending.");
                                }
                                return stopped;
                            }

                            if (gem.TryStopForRestart())
                                return true;
                            if (!canceledBeforeStop)
                            {
                                Debugs.Get.TATA.Error(
                                    "TATA SECS/GEM stop failed. Recovery remains pending.");
                            }
                            return false;
                        },
                        delegate
                        {
                            // 의도적인 lifecycle Stop에서 발생한 false는 외부 단절이 아니다.
                            // Stop이 끝난 뒤부터 새 Start 세션의 신호만 replay 대상으로 둔다.
                            var startBoundary = automaticStopClaim == null
                                ? gem.CaptureRecoverySignalVersion()
                                : gem.CompleteAutomaticRecoveryStopClaimForStart(
                                    automaticStopClaim);
                            automaticStopClaim = null;
                            _SecsGemRecoverySignals.DiscardThrough(
                                gem,
                                startBoundary);
                            if (gem.TryStartForRestart())
                                return true;
                            Debugs.Get.TATA.Error(
                                "TATA SECS/GEM native start failed. Recovery remains pending.");
                            return false;
                        });
                    return succeeded;
                }
                catch (Exception ex)
                {
                    Debugs.Get.TATA.Error(ex);
                    return false;
                }
                finally
                {
                    if (automaticStopClaim != null)
                    {
                        gem.ReleaseAutomaticRecoveryStopClaim(automaticStopClaim);
                        automaticStopClaim = null;
                    }

                    var replayConnected = false;
                    try
                    {
                        _PassiveListenerRecovery.OnRestartCompleted(succeeded);
                        if (succeeded)
                            ConfigurePassiveListenerRecovery();
                        if (!automaticRecovery)
                            CompleteSecsGemStartupAttempt(succeeded);
                    }
                    finally
                    {
                        lock (_SecsGemStateSync)
                        {
                            _SecsGemRestartInProgress = false;
                            replayConnected = succeeded && !_SecsGemShutdownRequested;
                        }
                    }

                    // flag를 먼저 내린 뒤 snapshot을 확인해야 이 사이의 true callback을 잃지 않는다.
                    if (replayConnected)
                        ReplayCurrentSecsGemConnection(gem);
                }
            }
        }

        /// <summary>
        /// PCB 보고 계약이 바뀐 경우에만 기존 동작처럼 GEM 객체를 다시 만든다.
        /// Dispose/Start 중 발생하는 연결 이벤트는 자동 복구 신호로 사용하지 않는다.
        /// </summary>
        private void RecreateSecsGemProtocol()
        {
            lock (_SecsGemLifecycleSync)
            {
                lock (_SecsGemStateSync)
                {
                    if (_SecsGemShutdownRequested || _SecsGemRestartInProgress)
                        return;
                    _SecsGemRestartInProgress = true;
                }
                _SecsGemStartupRetry.Clear();

                var succeeded = false;
                GemProtocol gem = null;
                try
                {
                    InitSecsGemProtocol(false);
                    succeeded = InitSecsGemProtocol(true);
                    gem = _Gem;
                }
                finally
                {
                    var replayConnected = false;
                    CompleteSecsGemStartupAttempt(succeeded);
                    lock (_SecsGemStateSync)
                    {
                        _SecsGemRestartInProgress = false;
                        replayConnected = succeeded && !_SecsGemShutdownRequested;
                    }

                    if (replayConnected)
                        ReplayCurrentSecsGemConnection(gem);
                }
            }
        }

        private void InitSecsGemRecoveryTimer(bool on)
        {
            if (on)
            {
                if (_SecsGemRecoveryTimer != null)
                    return;

                _SecsGemRecoveryTimer = new Timer();
                _SecsGemRecoveryTimer.Interval = SecsGemRecoveryIntervalMilliseconds;
                _SecsGemRecoveryTimer.Tick += SecsGemRecoveryTimer_Tick;
                _SecsGemRecoveryTimer.Start();
            }
            else if (_SecsGemRecoveryTimer != null)
            {
                _SecsGemRecoveryTimer.Stop();
                _SecsGemRecoveryTimer.Tick -= SecsGemRecoveryTimer_Tick;
                _SecsGemRecoveryTimer.Dispose();
                _SecsGemRecoveryTimer = null;
            }
        }

        private void SecsGemRecoveryTimer_Tick(object sender, EventArgs e)
        {
            TataPassiveRecoverySynchronization.TryExecute(
                _SecsGemLifecycleSync,
                delegate
                {
                    lock (_SecsGemStateSync)
                    {
                        if (_SecsGemShutdownRequested || _SecsGemRestartInProgress)
                            return;
                    }

                    DrainPendingSecsGemRecoverySignals(_Gem);

                    if (_Gem == null && !_SecsGemStartupRetry.IsScheduled)
                    {
                        _SecsGemStartupRetry.Schedule();
                        return;
                    }

                    if (_SecsGemStartupRetry.TryConsumeDueAttempt())
                    {
                        Debugs.Get.TATA.Info(
                            "Retrying TATA SECS/GEM startup inside the existing option lifecycle.");
                        RestartSecsGemProtocol();
                        return;
                    }

                    if (_Gem == null)
                        return;

                    // ShouldRestart의 reservation과 실제 Restart 진입까지 lifecycle gate를
                    // 유지하여 정상 복구 callback이 중간에 끼어든 뒤 무시되는 경합을 막는다.
                    if (!_PassiveListenerRecovery.ShouldRestart())
                        return;

                    Debugs.Get.TATA.Info(
                        "TATA passive HSMS connection did not recover after disconnect. Restarting TATA SECS/GEM.");
                    RestartSecsGemProtocol(true);
                });
        }

        /// <summary>
        /// TATA SECS/GEM 초기화 전에 현장 PC의 필수 배포/런타임 파일 상태를 로그로 남긴다.
        /// </summary>
        private void LogSecsGemRuntimePrecheck()
        {
            try
            {
                var baseDir = AppDomain.CurrentDomain.BaseDirectory;
                var sb = new StringBuilder();

                sb.AppendLine("[SECS/GEM PreCheck]");
                sb.AppendLine($"Process64Bit={Environment.Is64BitProcess}");
                sb.AppendLine($"OS64Bit={Environment.Is64BitOperatingSystem}");
                sb.AppendLine($"BaseDirectory={baseDir}");
                sb.AppendLine($"SystemDirectory={Environment.SystemDirectory}");
                AppendFileState(sb, Path.Combine(baseDir, "EZGemPlusCS_64.dll"));
                AppendFileState(sb, Path.Combine(baseDir, "EZGEM.INI"));
                AppendFileState(sb, Path.Combine(baseDir, "EZGEM.RPT"));
                AppendFileState(sb, Path.Combine(baseDir, "FORMAT.SML"));
                AppendFileState(sb, Path.Combine(Environment.SystemDirectory, "mfc100.dll"));
                AppendFileState(sb, Path.Combine(Environment.SystemDirectory, "MSVCR100.dll"));
                AppendFileState(sb, Path.Combine(Environment.SystemDirectory, "MSVCP100.dll"));

                Debugs.Get.TATA.Info(sb.ToString());
            }
            catch (Exception ex)
            {
                Debugs.Get.TATA.Error("[SECS/GEM PreCheck Failed] " + ex);
            }
        }

        private void AppendFileState(StringBuilder sb, string path)
        {
            try
            {
                var exists = File.Exists(path);
                sb.Append($"File={path}, Exists={exists}");

                if (exists)
                {
                    var info = new FileInfo(path);
                    var version = System.Diagnostics.FileVersionInfo.GetVersionInfo(path).FileVersion;
                    sb.Append($", Size={info.Length}, Version={version}");
                }
            }
            catch (Exception ex)
            {
                sb.Append($"File={path}, CheckError={ex.GetType().Name}: {ex.Message}");
            }
            finally
            {
                sb.AppendLine();
            }
        }

        private void LogSecsGemStartupException(Exception ex)
        {
            Debugs.Get.TATA.Error("[SECS/GEM Start Failed] Original exception follows.");
            Debugs.Get.TATA.Error(ex.ToString());

            if (ex is FileNotFoundException && ex.HResult == unchecked((int)0x8007007E))
            {
                Debugs.Get.TATA.Error(
                    "[SECS/GEM Start Failed] HResult=0x8007007E. " +
                    "EZGemPlusCS_64.dll or one of its native dependencies could not be loaded. " +
                    "Check Visual C++ 2010 SP1 x64 runtime files: mfc100.dll, MSVCR100.dll, MSVCP100.dll. " +
                    "Install vcredist_x64.exe or EZNetSetup if missing.");
            }
            else if (ex is BadImageFormatException)
            {
                Debugs.Get.TATA.Error(
                    "[SECS/GEM Start Failed] BadImageFormatException. " +
                    "Check x86/x64 mismatch between MMI process and EZGemPlusCS DLL.");
            }
        }

        private void _Gem_RescanBarcode(object s, Lane lane)
        {
            Debugs.Get.TATA.Info(new { lane });

            RequestBarcodeRescan(lane);
        }
        private void _Gem_MessageReceived(object s, int[] e1)
        {
            Debugs.Get.TATA.Info(new { msg = e1?.ToJson() });
        }
        private void _Gem_RecoverySignalObserved(
            object s,
            TataSecsGemRecoverySignal signal)
        {
            var gem = s as GemProtocol;
            if (gem == null || signal == null || !ReferenceEquals(gem, _Gem) ||
                !_SecsGemRecoverySignals.Record(gem, signal))
                return;

            TataPassiveRecoverySynchronization.TryExecute(
                _SecsGemLifecycleSync,
                delegate
                {
                    lock (_SecsGemStateSync)
                    {
                        if (!ReferenceEquals(gem, _Gem) ||
                            _SecsGemRestartInProgress ||
                            _SecsGemShutdownRequested)
                            return;
                    }

                    DrainPendingSecsGemRecoverySignals(gem);
                });
        }
        private void _Gem_ControlStateChanged(object s, GEM2_TATA.ControlState controlState)
        {
            Debugs.Get.TATA.Info(new { controlState });

            _StateView?.SetSecsGemControlState(controlState);
        }
        private void _Gem_CommunicatedChanged(object s, bool established)
        {
            Debugs.Get.TATA.Info(new { established });

            _StateView?.SetSecsGemEstablished(established);
        }
        private void _Gem_ConnectedChanged(object s, bool connected)
        {
            var gem = s as GemProtocol;
            if (gem == null || !ReferenceEquals(gem, _Gem))
                return;

            Debugs.Get.TATA.Info(new { connected });

            _StateView?.SetSecsGemConnected(connected);
        }

        /// <summary>
        /// TATA 상태 표시 창을 열거나 닫는다.
        /// </summary>
        private void InitStateView(bool on)
        {
            Debugs.Get.TATA.Info(new { on });

            if (on)
            {
                if (_StateView == null)
                {
                    _StateView = new StateView();
                    _StateViewPreferredWidth = _StateView.Width;

                    _StateView.BtnRescanBarcodeClicked += _StateView_BtnRescanBarcodeClicked;
                    _StateView.BtnRestartBarcodeInterfaceClicked += _StateView_BtnRestartBarcodeInterfaceClicked;
                    _StateView.BtnOfflineClicked += _StateView_BtnOfflineClicked;
                    _StateView.BtnLocalClicked += _StateView_BtnLocalClicked;
                    _StateView.BtnRemoteClicked += _StateView_BtnRemoteClicked;
                    _StateView.BtnRestartSecsGemClicked += _StateView_BtnRestartSecsGemClicked;

                    var mainForm = RF?.MainForm;
                    if (mainForm != null)
                    {
                        _StateView.Show(mainForm);
                    }
                    else
                    {
                        _StateView.Show();
                    }

                    if (mainForm != null)
                    {
                        mainForm.LocationChanged -= MainForm_StateViewLayoutChanged;
                        mainForm.SizeChanged -= MainForm_StateViewLayoutChanged;
                        mainForm.Resize -= MainForm_StateViewLayoutChanged;
                        mainForm.LocationChanged += MainForm_StateViewLayoutChanged;
                        mainForm.SizeChanged += MainForm_StateViewLayoutChanged;
                        mainForm.Resize += MainForm_StateViewLayoutChanged;
                    }

                    ApplyStateViewLayout();
                }
            }
            else
            {
                if (_StateView != null)
                {
                    if (RF?.MainForm != null)
                    {
                        RF.MainForm.LocationChanged -= MainForm_StateViewLayoutChanged;
                        RF.MainForm.SizeChanged -= MainForm_StateViewLayoutChanged;
                        RF.MainForm.Resize -= MainForm_StateViewLayoutChanged;
                    }

                    _StateView.Close();
                    _StateView.BtnRescanBarcodeClicked -= _StateView_BtnRescanBarcodeClicked;
                    _StateView.BtnRestartBarcodeInterfaceClicked -= _StateView_BtnRestartBarcodeInterfaceClicked;
                    _StateView.BtnOfflineClicked -= _StateView_BtnOfflineClicked;
                    _StateView.BtnLocalClicked -= _StateView_BtnLocalClicked;
                    _StateView.BtnRemoteClicked -= _StateView_BtnRemoteClicked;
                    _StateView.BtnRestartSecsGemClicked -= _StateView_BtnRestartSecsGemClicked;
                    _StateView.Dispose();
                    _StateView = null;
                }
            }
        }

        private void MainForm_StateViewLayoutChanged(object sender, EventArgs e)
        {
            if (_StateViewLayoutUpdating)
            {
                return;
            }

            var mainForm = sender as Form ?? RF?.MainForm;
            if (HandleStateViewForMainFormMinimized(mainForm))
            {
                return;
            }

            ApplyStateViewLayout();
        }

        private void ApplyStateViewLayout()
        {
            var mainForm = RF?.MainForm;
            if (mainForm == null || _StateView == null)
            {
                return;
            }

            if (HandleStateViewForMainFormMinimized(mainForm))
            {
                return;
            }

            var isNavigatorMode = IsMainFormInNavigatorMode(mainForm);
            if (!isNavigatorMode && IsSingleMonitor())
            {
                HideStateView();
                return;
            }

            _StateViewLayoutUpdating = true;
            try
            {
                if (!isNavigatorMode)
                {
                    var workingArea = GetStateViewWorkingArea(mainForm);
                    var stateWidth = GetStateViewTargetWidth(workingArea);
                    var mainWidth = Math.Max(MinimumMainFormWidthWithStateView, workingArea.Width - stateWidth);
                    mainWidth = Math.Min(mainWidth, workingArea.Width);

                    RF.ChangeMainFormLocation(new Point(workingArea.Left, workingArea.Top));
                    RF.ChangeMainFormWidth(mainWidth);
                    RF.ChangeMainFormHeight(workingArea.Height);
                }

                AlignStateViewToMainRemainder();
            }
            finally
            {
                _StateViewLayoutUpdating = false;
            }
        }

        private void AlignStateViewToMainRemainder()
        {
            var mainForm = RF?.MainForm;
            if (mainForm == null || _StateView == null || _StateView.IsDisposed)
            {
                return;
            }

            if (HandleStateViewForMainFormMinimized(mainForm))
            {
                return;
            }

            EnsureStateViewVisible(mainForm);

            var workingArea = GetStateViewWorkingArea(mainForm);
            var stateLeft = Math.Max(mainForm.Right, workingArea.Left);
            if (stateLeft >= workingArea.Right)
            {
                var stateWidth = GetStateViewTargetWidth(workingArea);
                stateLeft = Math.Max(workingArea.Left, workingArea.Right - stateWidth);
            }

            var availableStateWidth = Math.Max(0, workingArea.Right - stateLeft);
            if (availableStateWidth <= 0)
            {
                _StateView.Hide();
                return;
            }

            _StateView.Bounds = new Rectangle(stateLeft, workingArea.Top, availableStateWidth, workingArea.Height);
            _StateView.BringToFront();
        }

        private bool HandleStateViewForMainFormMinimized(Form mainForm)
        {
            if (mainForm == null || mainForm.WindowState != FormWindowState.Minimized)
            {
                return false;
            }

            if (_StateView != null && !_StateView.IsDisposed && _StateView.Visible)
            {
                _StateView.Hide();
            }

            return true;
        }

        private bool IsMainFormInNavigatorMode(Form mainForm)
        {
            return mainForm != null && !mainForm.MaximizeBox;
        }

        private bool IsSingleMonitor()
        {
            return Screen.AllScreens.Length <= 1;
        }

        private void HideStateView()
        {
            if (_StateView != null && !_StateView.IsDisposed && _StateView.Visible)
            {
                _StateView.Hide();
            }
        }

        private void EnsureStateViewVisible(Form mainForm)
        {
            if (_StateView == null || _StateView.IsDisposed || _StateView.Visible)
            {
                return;
            }

            if (mainForm != null)
            {
                _StateView.Show(mainForm);
            }
            else
            {
                _StateView.Show();
            }
        }

        private Rectangle GetStateViewWorkingArea(Form mainForm)
        {
            if (mainForm == null)
            {
                return Screen.PrimaryScreen.WorkingArea;
            }

            if (mainForm.Bounds.Width > 0 && mainForm.Bounds.Height > 0)
            {
                return Screen.FromRectangle(mainForm.Bounds).WorkingArea;
            }

            return Screen.FromControl(mainForm).WorkingArea;
        }

        private int GetStateViewTargetWidth(Rectangle workingArea)
        {
            var preferredWidth = _StateViewPreferredWidth > 0 ? _StateViewPreferredWidth : _StateView?.Width ?? 0;
            if (preferredWidth <= 0)
            {
                return 0;
            }

            var availableWidth = Math.Max(0, workingArea.Width - MinimumMainFormWidthWithStateView);
            return Math.Min(preferredWidth, availableWidth);
        }

        private void _StateView_BtnRestartSecsGemClicked(object s, params object[] e)
        {
            Debugs.Get.TATA.Info();

            RestartSecsGemProtocol();
        }
        private void _StateView_BtnRemoteClicked(object s, params object[] e)
        {
            Debugs.Get.TATA.Info();

            _Gem?.ChangeControlState(GEM2_TATA.ControlState.Remote);
        }
        private void _StateView_BtnLocalClicked(object s, params object[] e)
        {
            Debugs.Get.TATA.Info();

            _Gem?.ChangeControlState(GEM2_TATA.ControlState.Local);
        }
        private void _StateView_BtnOfflineClicked(object s, params object[] e)
        {
            Debugs.Get.TATA.Info();

            _Gem?.ChangeControlState(GEM2_TATA.ControlState.Offline);
        }
        /// <summary>
        /// 상태 창에서 요청한 외부 바코드 인터페이스 재시작을 처리한다.
        /// </summary>
        private void _StateView_BtnRestartBarcodeInterfaceClicked(object s, params object[] e)
        {
            Debugs.Get.TATA.Info();

            _BarcodeInterface?.Restart();
        }

        /// <summary>
        /// 상태 창에서 요청한 바코드 재스캔을 처리한다.
        /// </summary>
        private void _StateView_BtnRescanBarcodeClicked(object s, params object[] e)
        {
            Debugs.Get.TATA.Info();

            RequestBarcodeRescan();
        }

        /// <summary>
        /// 외부 바코드 인터페이스를 통해 지정 Lane의 재스캔을 요청한다.
        /// Requests lane-scoped rescan through the external barcode interface.
        /// 공용 Reflow/PLC 라이브러리를 수정하지 않는 TATA-only 범위에서는 D1206.00 직접 쓰기를 하지 않는다.
        /// In the TATA-only scope, no direct D1206.00 write is performed because shared Reflow/PLC libraries are not changed.
        /// TATA 레더에서 재스캔 bit가 확정되면 이 메서드에서 TATA 전용 PLC adapter를 호출하도록 확장한다.
        /// When a TATA ladder rescan bit is confirmed, extend this method to call a TATA-specific PLC adapter.
        /// </summary>
        private void RequestBarcodeRescan(Lane lane)
        {
            if (_BarcodeInterface != null)
            {
                _BarcodeInterface.RescanBarcode(lane);
                return;
            }

            Debugs.Get.TATA.Info(new
            {
                BarcodeInterface = "Disabled",
                PlcScannerRetry = "Skipped",
                Reason = "TATA-only change does not write D1206.00 through shared PLC libraries.",
                CFG.Get.UseD1206ScannerRetry,
                lane
            });
        }

        /// <summary>
        /// 외부 바코드 인터페이스를 통해 전체 재스캔을 요청한다.
        /// Requests a general rescan through the external barcode interface.
        /// 공용 Reflow/PLC 라이브러리를 수정하지 않는 TATA-only 범위에서는 D1206.00 직접 쓰기를 하지 않는다.
        /// In the TATA-only scope, no direct D1206.00 write is performed because shared Reflow/PLC libraries are not changed.
        /// TATA 레더에서 전체 재스캔 bit가 확정되면 이 메서드에서 TATA 전용 PLC adapter를 호출하도록 확장한다.
        /// When a TATA ladder-wide rescan bit is confirmed, extend this method to call a TATA-specific PLC adapter.
        /// </summary>
        private void RequestBarcodeRescan()
        {
            if (_BarcodeInterface != null)
            {
                _BarcodeInterface.Rescan();
                return;
            }

            Debugs.Get.TATA.Info(new
            {
                BarcodeInterface = "Disabled",
                PlcScannerRetry = "Skipped",
                Reason = "TATA-only change does not write D1206.00 through shared PLC libraries.",
                CFG.Get.UseD1206ScannerRetry
            });
        }


    }
}
