using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmStandardSecsGem.UI;
using TsmReference;

namespace TsmStandardSecsGem.Main
{
    /// <summary>
    /// Reflow 본체에 TsmStandardSecsGem 옵션 기능을 연결하는 진입점이다.
    /// </summary>
    public partial class TsmStandardSecsGem
    {
        /// <summary>
        /// Reflow 본체와 통신하기 위한 장비 인터페이스이다.
        /// </summary>
        private IRF RF;

        /// <summary>
        /// TsmStandardSecsGem 옵션 메뉴의 최상위 항목이다.
        /// </summary>
        private ToolStripMenuItem MenuMain;

        /// <summary>
        /// TsmStandardSecsGem 설정 창 메뉴이다.
        /// </summary>
        private ToolStripMenuItem MenuShowSettings;

        /// <summary>
        /// TsmStandardSecsGem 로그 표시 메뉴이다.
        /// </summary>
        private ToolStripMenuItem MenuShowBarcodeLogs;

        /// <summary>
        /// GEM 로그 표시 메뉴이다.
        /// </summary>
        private ToolStripMenuItem MenuShowSecsGemLogs;


        /// <summary>
        /// TsmStandardSecsGem Barcode/Scanner 입력을 전달하는 인터페이스이다.
        /// </summary>
        private IBarcodeInputProtocol _BarcodeInterface;

        /// <summary>
        /// TsmStandardSecsGem SECS/GEM 통신 객체이다.
        /// </summary>
        private GemProtocol _Gem;

        /// <summary>
        /// TsmStandardSecsGem 옵션 상태 표시 창이다.
        /// </summary>
        private StateView _StateView;

        private const int MinimumMainFormWidthWithStateView = 1024;

        private bool _StateViewLayoutUpdating;
        private bool _MultiTaskingEnabled = true;

        private int _StateViewPreferredWidth;

        private readonly TsmStandardPassiveReconnectRecovery _SecsGemReconnectRecovery =
            new TsmStandardPassiveReconnectRecovery();

        private readonly TsmStandardSecsGemStartupRetry _SecsGemStartupRetry =
            new TsmStandardSecsGemStartupRetry();

        private readonly TsmStandardConnectionSignalBuffer<GemProtocol> _SecsGemConnectionSignals =
            new TsmStandardConnectionSignalBuffer<GemProtocol>();

        private readonly object _SecsGemLifecycleSync = new object();

        private Timer _SecsGemReconnectTimer;

        private volatile bool _SecsGemLifecycleOperation;

        private volatile bool _SecsGemWasOnline;

        /// <summary>
        /// TsmStandardSecsGem 옵션 진입점을 생성한다.
        /// </summary>
        public TsmStandardSecsGem(IRF rf)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            RF = rf;
        }

        /// <summary>
        /// TSM Standard SECS/GEM 옵션 기능을 켜거나 해제한다.
        /// Initializes or disposes the TSM Standard SECS/GEM option.
        /// 표준 기본값에서는 PLC SMEMA 출력을 쓰지 않는다.
        /// The standard default does not write PLC SMEMA outputs.
        /// </summary>
        public void Init(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

            if (on)
            {
                InitLanguage(true);
                ApplyPlcStartupInterlocks(true);

                InitMenu(true);
                InitStateView(true);
                InitBarcodeInterface(true);
                InitSecsGemProtocol(true);
            }
            else
            {
                ApplyPlcStartupInterlocks(false);

                InitBarcodeInterface(false);
                InitSecsGemProtocol(false);
                InitStateView(false);
                InitMenu(false);
                InitLanguage(false);
            }
        }


        /// <summary>
        /// KO: TsmStandardSecsGem 옵션 리소스 언어를 Reflow 본체의 언어 선택과 동기화한다.
        /// EN: Synchronizes TsmStandardSecsGem option resources with the Reflow host language selection.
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
        /// KO: Reflow 본체에서 언어가 바뀔 때 이미 표시된 TsmStandardSecsGem 메뉴와 상태창도 같은 언어로 갱신한다.
        /// EN: Refreshes already visible TsmStandardSecsGem menu and state-view text when the Reflow host language changes.
        /// </summary>
        private void RF_GlobalLanguageChanged(object sender, CultureInfo culture)
        {
            ApplyLanguage(culture);
        }

        /// <summary>
        /// KO: TsmStandardSecsGem 전용 리소스와 TsmReference 공용 리소스를 같은 culture로 맞춘다.
        /// EN: Applies the same culture to TsmStandardSecsGem-specific resources and shared TsmReference resources.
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
        /// KO: TsmStandardSecsGem 옵션 메뉴 문자열을 현재 TsmStandardSecsGem.Langs.Culture 기준으로 다시 적용한다.
        /// EN: Reapplies TsmStandardSecsGem option menu text using the current TsmStandardSecsGem.Langs.Culture.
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
        /// 표준 기본값은 None이며 시작/종료 시 PLC 인터록을 기록하지 않는다.
        /// The standard default is None and writes no PLC interlock on startup or shutdown.
        /// 기존 분기들은 포크 호환을 위해 보존하지만 설정에서 선택할 수 없다.
        /// Legacy branches are retained for fork compatibility but cannot be selected by configuration.
        /// </summary>
        private void ApplyPlcStartupInterlocks(bool on)
        {
            var block = on && CFG.Get.RequirePcbLoadConfirm;
            switch (CFG.Get.PlcSmemaOutputMode)
            {
                case TsmStandardPlcSmemaOutputMode.D1206BlockAndToggle:
                    RF.WriteD1206_04_SmemaBlock(Lane.All, block);
                    break;

                case TsmStandardPlcSmemaOutputMode.StdTsmD3602AndD1206:
                    RF.WriteD1206_04_SmemaBlock(Lane.All, block);
                    RF.WriteD3602_00_STD_TSM_READY(on);
                    break;

                default:
                    Debugs.Get.TsmStandardSecsGem.Info(new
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
        /// TsmStandardSecsGem 옵션 메뉴를 등록하거나 해제한다.
        /// </summary>
        private void InitMenu(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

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
            Debugs.Get.TsmStandardSecsGem.Info();

            try
            {
                System.Diagnostics.Process.Start("baretail.exe", $@"Logs\GemLog\{DateTime.Now:yyyyMMdd}\GEM_{DateTime.Now:yyyyMMdd}_[0001].LOG");
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
            }
        }
        private void MenuShowSettings_Click(object sender, EventArgs e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            try
            {
                var previousPcbReportMode = CFG.NormalizePcbReportMode(CFG.Get.PcbReportMode);
                var previousExternalPcbId = CFG.Get.UseExternalBarcodeInterface;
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
                            previousExternalPcbId != CFG.Get.UseExternalBarcodeInterface;
                        if (pcbContractChanged)
                        {
                            RecreateSecsGemProtocol();
                        }
                        else
                        {
                            RestartSecsGemProtocol(false, false);
                        }

                        InitBarcodeInterface(true);
                    }
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
            }
        }
        private void MenuShowLogs_Click(object sender, EventArgs e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            try
            {
                System.Diagnostics.Process.Start("baretail.exe", Debugs.Get.TsmStandardSecsGem.GetFilePath());
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error(ex);
            }
        }

        /// <summary>
        /// 외부 바코드 인터페이스를 시작하거나 정리한다.
        /// </summary>
        private void InitBarcodeInterface(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

            if (on)
            {
                _StateView?.SetBarcodeInterfaceEnabled(CFG.Get.UseExternalBarcodeInterface);
                _StateView?.SetBarcodeInterfaceIpPort(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port);

                if (!CFG.Get.UseExternalBarcodeInterface)
                {
                    Debugs.Get.TsmStandardSecsGem.Info(new { BarcodeInterface = "Disabled" });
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
            Debugs.Get.TsmStandardSecsGem.Info(new { connected });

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
            Debugs.Get.TsmStandardSecsGem.Info(new { Barcode = info.ToJson() });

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
        /// TsmStandardSecsGem SECS/GEM 통신을 시작하거나 정리한다.
        /// </summary>
        private void InitSecsGemProtocol(bool on)
        {
            lock (_SecsGemLifecycleSync)
                InitSecsGemProtocolCore(on);
        }

        private void InitSecsGemProtocolCore(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

            if (on)
            {
                if (_Gem == null)
                {
                    var started = false;
                    _SecsGemLifecycleOperation = true;
                    try
                    {
                        LogSecsGemRuntimePrecheck();

                        _Gem = new GemProtocol(RF);
                        _Gem.LifecycleConnectionChanged += _Gem_ConnectedChanged;
                        _Gem.CommunicatedChanged += _Gem_CommunicatedChanged;
                        _Gem.ControlStateChanged += _Gem_ControlStateChanged;
                        _Gem.MessageReceived += _Gem_MessageReceived;
                        _Gem.RescanBarcode += _Gem_RescanBarcode;
                        _Gem.UsableSessionConfirmed += _Gem_UsableSessionConfirmed;
                        _SecsGemWasOnline = false;
                        var startBoundary = _Gem.BeginLifecycleStartObservation();
                        _SecsGemConnectionSignals.DiscardThrough(_Gem, startBoundary);
                        if (!_Gem.TryStartForLifecycle())
                            throw new InvalidOperationException("TSM Standard SECS/GEM native start failed.");
                        started = true;
                        StartSecsGemReconnectMonitor();
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            StopSecsGemReconnectMonitor();
                        }
                        catch (Exception monitorException)
                        {
                            Debugs.Get.TsmStandardSecsGem.Error(new Exception(
                                "TSM Standard SECS/GEM failed-start monitor cleanup failed.",
                                monitorException));
                        }

                        ReleaseFailedSecsGemStart(_Gem);
                        LogSecsGemStartupException(ex);
                        ScheduleSecsGemStartupRetry();
                    }
                    finally
                    {
                        _SecsGemLifecycleOperation = false;
                        if (started)
                            ReconcileSuccessfulSecsGemStart(_Gem);
                        else
                            ReplayCurrentSecsGemConnection(_Gem);
                    }
                }

                _StateView?.SetBarcodeInterfaceIpPort(CFG.Get.EdgePcAddress.IP, CFG.Get.EdgePcAddress.Port);
            }
            else
            {
                _SecsGemLifecycleOperation = true;
                try
                {
                    StopSecsGemReconnectMonitor();

                    ReleaseSecsGemProtocol(_Gem, "shutdown");
                }
                finally
                {
                    _SecsGemWasOnline = false;
                    _SecsGemLifecycleOperation = false;
                }
            }
        }

        private void ReleaseFailedSecsGemStart(GemProtocol failedGem)
        {
            ReleaseSecsGemProtocol(failedGem, "failed start");
        }

        private void ReleaseSecsGemProtocol(GemProtocol gemToRelease, string context)
        {
            TsmStandardSecsGemStartupPolicy.ReleaseFailedStart(
                ref _Gem,
                gemToRelease,
                delegate(GemProtocol gem)
                {
                    gem.LifecycleConnectionChanged -= _Gem_ConnectedChanged;
                    gem.CommunicatedChanged -= _Gem_CommunicatedChanged;
                    gem.ControlStateChanged -= _Gem_ControlStateChanged;
                    gem.MessageReceived -= _Gem_MessageReceived;
                    gem.RescanBarcode -= _Gem_RescanBarcode;
                    gem.UsableSessionConfirmed -= _Gem_UsableSessionConfirmed;
                    gem.Dispose();
                },
                delegate(Exception cleanupException)
                {
                    Debugs.Get.TsmStandardSecsGem.Error(new Exception(
                        $"TSM Standard SECS/GEM protocol cleanup failed. Context={context}",
                        cleanupException));
                });
            if (gemToRelease != null)
                _SecsGemConnectionSignals.ForgetSource(gemToRelease);
        }

        private void RecreateSecsGemProtocol()
        {
            lock (_SecsGemLifecycleSync)
            {
                InitSecsGemProtocolCore(false);
                InitSecsGemProtocolCore(true);
            }
        }

        private void StartSecsGemReconnectMonitor()
        {
            _SecsGemStartupRetry.Cancel();
            _SecsGemReconnectRecovery.StartMonitoring(CFG.Get.PassiveMode);

            if (!CFG.Get.PassiveMode)
            {
                DisposeSecsGemLifecycleTimer();
                return;
            }

            EnsureSecsGemLifecycleTimer();
        }

        private void StopSecsGemReconnectMonitor()
        {
            _SecsGemStartupRetry.Cancel();
            _SecsGemReconnectRecovery.StopMonitoring();

            DisposeSecsGemLifecycleTimer();
        }

        private void ScheduleSecsGemStartupRetry()
        {
            _SecsGemReconnectRecovery.StopMonitoring();
            _SecsGemStartupRetry.Schedule(DateTime.UtcNow);
            EnsureSecsGemLifecycleTimer();
            Debugs.Get.TsmStandardSecsGem.Info(
                "TSM Standard SECS/GEM startup retry scheduled after cooldown.");
        }

        private void EnsureSecsGemLifecycleTimer()
        {
            if (_SecsGemReconnectTimer == null)
            {
                _SecsGemReconnectTimer = new Timer
                {
                    Interval = (int)TsmStandardPassiveReconnectRecovery.ListenerProbeInterval.TotalMilliseconds,
                };
                _SecsGemReconnectTimer.Tick += SecsGemReconnectTimer_Tick;
            }

            _SecsGemReconnectTimer.Start();
        }

        private void DisposeSecsGemLifecycleTimer()
        {

            if (_SecsGemReconnectTimer == null)
                return;

            _SecsGemReconnectTimer.Stop();
            _SecsGemReconnectTimer.Tick -= SecsGemReconnectTimer_Tick;
            _SecsGemReconnectTimer.Dispose();
            _SecsGemReconnectTimer = null;
        }

        private void ReplayCurrentSecsGemConnection(GemProtocol gem)
        {
            if (_SecsGemLifecycleOperation || gem == null ||
                !ReferenceEquals(gem, _Gem) || !gem.Connected)
                return;

            _SecsGemReconnectRecovery.OnConnectedChanged(
                true,
                _SecsGemWasOnline,
                DateTime.UtcNow);
        }

        private void ReconcileSuccessfulSecsGemStart(GemProtocol gem)
        {
            if (_SecsGemLifecycleOperation || gem == null || !ReferenceEquals(gem, _Gem))
                return;

            ReplayPendingSecsGemSignals();

            var observation = gem.CaptureLatestConnectionObservation();
            if (observation != null)
            {
                TsmStandardConnectionSignalReplay.Apply(
                    _SecsGemReconnectRecovery,
                    observation);
            }
            else if (gem.Connected)
            {
                _SecsGemReconnectRecovery.OnConnectedChanged(
                    true,
                    false,
                    DateTime.UtcNow);
            }
            else if (!_SecsGemReconnectRecovery.IsPending)
            {
                _SecsGemReconnectRecovery.SeedListenerHealthIncidentAfterSuccessfulStart(DateTime.UtcNow);
            }
        }

        private void ReplayPendingSecsGemSignals()
        {
            foreach (var signal in _SecsGemConnectionSignals.TakePending())
            {
                var gem = signal.Source;
                if (!ReferenceEquals(gem, _Gem))
                    continue;

                // 더 높은 order callback이 tracker에는 이미 관측됐지만 handler Record가
                // 아직 끝나지 않았다면 현재 항목은 최신 snapshot이 아니다. 높은 order
                // snapshot이 누적 상태를 포함해 뒤이어 적용하므로 여기서는 건너뛴다.
                if (signal.ProtocolOrder != gem.CurrentLifecycleProtocolOrder)
                    continue;

                if (signal.Kind == TsmStandardBufferedSignalKind.Connection)
                {
                    TsmStandardConnectionSignalReplay.Apply(
                        _SecsGemReconnectRecovery,
                        signal);
                    continue;
                }

                TsmStandardConnectionSignalReplay.Apply(
                    _SecsGemReconnectRecovery,
                    signal.UsableSession);

                if (!gem.IsCurrentUsableSessionEvidence(signal.UsableSession))
                    continue;

                if (_SecsGemReconnectRecovery.CancelDirtyRestartForUsableSession())
                {
                    Debugs.Get.TsmStandardSecsGem.Info(
                        "TSM Standard S6F12 confirmed the current usable session. Pending dirty reconnect recovery was canceled.");
                }
            }
        }

        private bool ReconcileAutomaticRestartBeforeStop(GemProtocol gem)
        {
            if (gem == null || !ReferenceEquals(gem, _Gem))
                return false;

            return TsmStandardAutomaticRestartBoundary.ReconcileAndTryClaim(
                ReplayPendingSecsGemSignals,
                gem.CaptureLatestConnectionObservation,
                delegate(TsmStandardConnectionSignalEventArgs observation)
                {
                    TsmStandardConnectionSignalReplay.Apply(
                        _SecsGemReconnectRecovery,
                        observation);
                },
                delegate { return gem.CurrentLifecycleProtocolOrder; },
                delegate { return _SecsGemReconnectRecovery.IsRestartInProgress; },
                gem.TryClaimAutomaticStop);
        }

        private void SecsGemReconnectTimer_Tick(object sender, EventArgs e)
        {
            lock (_SecsGemLifecycleSync)
            {
                if (_SecsGemLifecycleOperation)
                    return;

                if (_SecsGemStartupRetry.TryClaim(DateTime.UtcNow))
                {
                    Debugs.Get.TsmStandardSecsGem.Info(
                        "TSM Standard SECS/GEM startup retry is running.");
                    InitSecsGemProtocolCore(true);
                    return;
                }

                ReplayPendingSecsGemSignals();

                if (_Gem == null)
                    return;
            }

            var listenerState = TsmStandardListenerProbeState.Unknown;
            if (_SecsGemReconnectRecovery.RequiresListenerProbe)
            {
                listenerState = TsmStandardPassiveListenerProbe.Check(CFG.Get.IP, CFG.Get.Port);
            }

            var onlineDisconnect = _SecsGemReconnectRecovery.IsOnlineDisconnectPending;
            if (!_SecsGemReconnectRecovery.TryBeginRestart(DateTime.UtcNow, listenerState))
                return;

            Debugs.Get.TsmStandardSecsGem.Info(new
            {
                PassiveReconnectRecovery = "Restart",
                OnlineDisconnect = onlineDisconnect,
                CFG.Get.IP,
                CFG.Get.Port,
            });

            RestartSecsGemProtocol(true, onlineDisconnect);
        }

        private bool RestartSecsGemProtocol(bool automaticRecovery, bool onlineDisconnect)
        {
            lock (_SecsGemLifecycleSync)
            {
                var gem = _Gem;
                if (gem == null || _SecsGemLifecycleOperation)
                {
                    if (automaticRecovery)
                        _SecsGemReconnectRecovery.CompleteRestart(false, DateTime.UtcNow);

                    if (automaticRecovery || _SecsGemLifecycleOperation)
                        return false;

                    if (_SecsGemStartupRetry.IsPending &&
                        !_SecsGemStartupRetry.TryClaim(DateTime.UtcNow))
                    {
                        return false;
                    }

                    InitSecsGemProtocolCore(true);
                    return _Gem != null;
                }

                // TryBeginRestart 뒤 실제 Stop 전에 S6F12가 수신되면 dirty incident가
                // 이미 취소되어 있으므로 자동 재시작을 실행하지 않는다.
                if (automaticRecovery && !_SecsGemReconnectRecovery.IsRestartInProgress)
                    return false;

                if (!automaticRecovery)
                    StopSecsGemReconnectMonitor();

                var succeeded = false;
                var stopSucceeded = false;
                var canceledBeforeStop = false;
                _SecsGemLifecycleOperation = true;
                try
                {
                    succeeded = TsmStandardSecsGemRestartPolicy.TryRestart(
                        delegate
                        {
                            if (!automaticRecovery)
                                return true;

                            if (ReconcileAutomaticRestartBeforeStop(gem))
                                return true;

                            canceledBeforeStop = true;
                            return false;
                        },
                        delegate
                        {
                            stopSucceeded = gem.TryStopForLifecycle();
                            if (stopSucceeded)
                                _SecsGemWasOnline = false;
                            return stopSucceeded;
                        },
                        delegate
                        {
                            // Stop callback은 새 Start 세션의 관측값이 아니므로 여기서 경계를 나눈다.
                            var startBoundary = gem.BeginLifecycleStartObservation();
                            _SecsGemConnectionSignals.DiscardThrough(gem, startBoundary);
                            return gem.TryStartForLifecycle();
                        });

                    if (!succeeded && !canceledBeforeStop)
                    {
                        Debugs.Get.TsmStandardSecsGem.Error(
                            $"TSM Standard SECS/GEM restart failed. Automatic={automaticRecovery}, OnlineDisconnect={onlineDisconnect}");
                    }
                    return succeeded;
                }
                catch (Exception ex)
                {
                    Debugs.Get.TsmStandardSecsGem.Error(new Exception(
                        $"TSM Standard SECS/GEM restart failed. Automatic={automaticRecovery}, OnlineDisconnect={onlineDisconnect}",
                        ex));
                    return false;
                }
                finally
                {
                    try
                    {
                        if (automaticRecovery && (canceledBeforeStop || !stopSucceeded))
                            gem.ClearAutomaticStopClaim();

                        if (automaticRecovery)
                        {
                            if (!canceledBeforeStop)
                            {
                                _SecsGemReconnectRecovery.CompleteRestart(
                                    succeeded,
                                    DateTime.UtcNow);
                            }
                        }
                        else if (TsmStandardSecsGemRestartPolicy.RequiresStartupRetryAfterManualFailure(
                            automaticRecovery,
                            stopSucceeded,
                            succeeded))
                        {
                            ReleaseSecsGemProtocol(gem, "manual restart start failure");
                            ScheduleSecsGemStartupRetry();
                        }
                        else
                        {
                            // Stop 실패 시 기존 객체를 유지한 채 현재 설정으로 감시를 복원한다.
                            StartSecsGemReconnectMonitor();
                        }
                    }
                    finally
                    {
                        _SecsGemLifecycleOperation = false;

                        if (succeeded)
                            ReconcileSuccessfulSecsGemStart(gem);
                        else
                        {
                            ReplayPendingSecsGemSignals();
                            ReplayCurrentSecsGemConnection(gem);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// TsmStandardSecsGem SECS/GEM 초기화 전에 현장 PC의 필수 배포/런타임 파일 상태를 로그로 남긴다.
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

                Debugs.Get.TsmStandardSecsGem.Info(sb.ToString());
            }
            catch (Exception ex)
            {
                Debugs.Get.TsmStandardSecsGem.Error("[SECS/GEM PreCheck Failed] " + ex);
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
            Debugs.Get.TsmStandardSecsGem.Error("[SECS/GEM Start Failed] Original exception follows.");
            Debugs.Get.TsmStandardSecsGem.Error(ex.ToString());

            if (ex is FileNotFoundException && ex.HResult == unchecked((int)0x8007007E))
            {
                Debugs.Get.TsmStandardSecsGem.Error(
                    "[SECS/GEM Start Failed] HResult=0x8007007E. " +
                    "EZGemPlusCS_64.dll or one of its native dependencies could not be loaded. " +
                    "Check Visual C++ 2010 SP1 x64 runtime files: mfc100.dll, MSVCR100.dll, MSVCP100.dll. " +
                    "Install vcredist_x64.exe or EZNetSetup if missing.");
            }
            else if (ex is BadImageFormatException)
            {
                Debugs.Get.TsmStandardSecsGem.Error(
                    "[SECS/GEM Start Failed] BadImageFormatException. " +
                    "Check x86/x64 mismatch between MMI process and EZGemPlusCS DLL.");
            }
        }

        private void _Gem_RescanBarcode(object s, Lane lane)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { lane });

            RequestBarcodeRescan(lane);
        }
        private void _Gem_MessageReceived(object s, int[] e1)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { msg = e1?.ToJson() });
        }
        private void _Gem_UsableSessionConfirmed(object s, TsmStandardUsableSessionEventArgs e)
        {
            var gem = s as GemProtocol;
            if (gem == null || e == null || !ReferenceEquals(gem, _Gem))
                return;

            if (!_SecsGemConnectionSignals.RecordUsableSession(gem, e))
                return;

            if (!ReferenceEquals(gem, _Gem))
            {
                _SecsGemConnectionSignals.ForgetSource(gem);
                return;
            }

            if (e.ProtocolOrder != gem.CurrentLifecycleProtocolOrder)
                return;

            if (_SecsGemLifecycleOperation ||
                !System.Threading.Monitor.TryEnter(_SecsGemLifecycleSync))
                return;

            try
            {
                if (!ReferenceEquals(gem, _Gem) || _SecsGemLifecycleOperation)
                    return;

                ReplayPendingSecsGemSignals();
            }
            finally
            {
                System.Threading.Monitor.Exit(_SecsGemLifecycleSync);
            }
        }
        private void _Gem_ControlStateChanged(object s, GEM2_STANDARD.ControlState controlState)
        {
            if (!ReferenceEquals(s, _Gem))
                return;

            _SecsGemWasOnline = controlState == GEM2_STANDARD.ControlState.Local ||
                controlState == GEM2_STANDARD.ControlState.Remote;

            Debugs.Get.TsmStandardSecsGem.Info(new { controlState });

            _StateView?.SetSecsGemControlState(controlState);
        }
        private void _Gem_CommunicatedChanged(object s, bool established)
        {
            if (!ReferenceEquals(s, _Gem))
                return;

            Debugs.Get.TsmStandardSecsGem.Info(new { established });

            _StateView?.SetSecsGemEstablished(established);
        }
        private void _Gem_ConnectedChanged(object s, TsmStandardConnectionSignalEventArgs signal)
        {
            var gem = s as GemProtocol;
            if (gem == null || signal == null || !ReferenceEquals(gem, _Gem))
                return;

            if (!_SecsGemConnectionSignals.RecordConnection(gem, signal))
                return;

            if (!ReferenceEquals(gem, _Gem))
            {
                _SecsGemConnectionSignals.ForgetSource(gem);
                return;
            }

            if (signal.ProtocolOrder != gem.CurrentLifecycleProtocolOrder)
                return;

            Debugs.Get.TsmStandardSecsGem.Info(new
            {
                signal.Connected,
                signal.RestartAfterDisconnect,
                signal.SessionGeneration,
            });

            _StateView?.SetSecsGemConnected(signal.Connected);

            // UI 표시는 즉시 유지하되 recovery reservation 변경은 lifecycle과 원자화한다.
            // Restart가 lock을 선점한 뒤에는 true callback이 예약을 지우지 못하고,
            // callback이 먼저 선점하면 Restart 쪽 재확인에서 안전하게 취소된다.
            if (_SecsGemLifecycleOperation ||
                !System.Threading.Monitor.TryEnter(_SecsGemLifecycleSync))
                return;

            try
            {
                if (!ReferenceEquals(gem, _Gem) || _SecsGemLifecycleOperation)
                    return;

                ReplayPendingSecsGemSignals();
            }
            finally
            {
                System.Threading.Monitor.Exit(_SecsGemLifecycleSync);
            }
        }

        /// <summary>
        /// TsmStandardSecsGem 상태 표시 창을 열거나 닫는다.
        /// </summary>
        private void InitStateView(bool on)
        {
            Debugs.Get.TsmStandardSecsGem.Info(new { on });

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

        public void SetMultiTaskingLayout(bool enabled)
        {
            _MultiTaskingEnabled = enabled;
            ApplyStateViewLayout();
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

            if (!_MultiTaskingEnabled)
            {
                HideStateView();
                return;
            }

            var isNavigatorMode = IsMainFormInNavigatorMode(mainForm);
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
            return mainForm != null && !mainForm.MaximizeBox && IsSingleMonitor();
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
            Debugs.Get.TsmStandardSecsGem.Info();

            RestartSecsGemProtocol(false, false);
        }
        private void _StateView_BtnRemoteClicked(object s, params object[] e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            _Gem?.ChangeControlState(GEM2_STANDARD.ControlState.Remote);
        }
        private void _StateView_BtnLocalClicked(object s, params object[] e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            _Gem?.ChangeControlState(GEM2_STANDARD.ControlState.Local);
        }
        private void _StateView_BtnOfflineClicked(object s, params object[] e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            _Gem?.ChangeControlState(GEM2_STANDARD.ControlState.Offline);
        }
        /// <summary>
        /// 상태 창에서 요청한 외부 바코드 인터페이스 재시작을 처리한다.
        /// </summary>
        private void _StateView_BtnRestartBarcodeInterfaceClicked(object s, params object[] e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            _BarcodeInterface?.Restart();
        }

        /// <summary>
        /// 상태 창에서 요청한 바코드 재스캔을 처리한다.
        /// </summary>
        private void _StateView_BtnRescanBarcodeClicked(object s, params object[] e)
        {
            Debugs.Get.TsmStandardSecsGem.Info();

            RequestBarcodeRescan();
        }

        /// <summary>
        /// 외부 바코드 인터페이스를 통해 지정 Lane의 재스캔을 요청한다.
        /// Requests lane-scoped rescan through the external barcode interface.
        /// 공용 Reflow/PLC 라이브러리를 수정하지 않는 TsmStandardSecsGem-only 범위에서는 D1206.00 직접 쓰기를 하지 않는다.
        /// In the TsmStandardSecsGem-only scope, no direct D1206.00 write is performed because shared Reflow/PLC libraries are not changed.
        /// TsmStandardSecsGem 레더에서 재스캔 bit가 확정되면 이 메서드에서 TsmStandardSecsGem 전용 PLC adapter를 호출하도록 확장한다.
        /// When a TsmStandardSecsGem ladder rescan bit is confirmed, extend this method to call a TsmStandardSecsGem-specific PLC adapter.
        /// </summary>
        private void RequestBarcodeRescan(Lane lane)
        {
            if (_BarcodeInterface != null)
            {
                _BarcodeInterface.RescanBarcode(lane);
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info(new
            {
                BarcodeInterface = "Disabled",
                PlcScannerRetry = "Skipped",
                Reason = "TsmStandardSecsGem-only change does not write D1206.00 through shared PLC libraries.",
                CFG.Get.UseD1206ScannerRetry,
                lane
            });
        }

        /// <summary>
        /// 외부 바코드 인터페이스를 통해 전체 재스캔을 요청한다.
        /// Requests a general rescan through the external barcode interface.
        /// 공용 Reflow/PLC 라이브러리를 수정하지 않는 TsmStandardSecsGem-only 범위에서는 D1206.00 직접 쓰기를 하지 않는다.
        /// In the TsmStandardSecsGem-only scope, no direct D1206.00 write is performed because shared Reflow/PLC libraries are not changed.
        /// TsmStandardSecsGem 레더에서 전체 재스캔 bit가 확정되면 이 메서드에서 TsmStandardSecsGem 전용 PLC adapter를 호출하도록 확장한다.
        /// When a TsmStandardSecsGem ladder-wide rescan bit is confirmed, extend this method to call a TsmStandardSecsGem-specific PLC adapter.
        /// </summary>
        private void RequestBarcodeRescan()
        {
            if (_BarcodeInterface != null)
            {
                _BarcodeInterface.Rescan();
                return;
            }

            Debugs.Get.TsmStandardSecsGem.Info(new
            {
                BarcodeInterface = "Disabled",
                PlcScannerRetry = "Skipped",
                Reason = "TsmStandardSecsGem-only change does not write D1206.00 through shared PLC libraries.",
                CFG.Get.UseD1206ScannerRetry
            });
        }


    }
}
