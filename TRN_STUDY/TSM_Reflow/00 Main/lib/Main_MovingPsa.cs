using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MovingPsa.Model;
using MovingPsa.View;
using TSM_Reflow.ExternalPsa;
using TsmReference;

namespace TSM_Reflow
{
    public partial class Main
    {
        private const string MovingPsaUiName = "(M)PSA";
        private const string MovingPsaDefaultDisconnected = "(M)PSA [Disconnected]";
        private const string MovingPsaDefaultAccessPassword = "1111";

        private ToolStripMenuItem _tsiMovingPsa;
        private ToolStripProgressBar _tspMovingPsaProgress;
        private MovingPsaMainView _movingPsaMainView;
        private MovingPsaSettingView _movingPsaSettingView;
        private MovingPsaLogView _movingPsaLogView;
        private readonly List<MovingPsaLogRecord> _movingPsaLogRecords = new List<MovingPsaLogRecord>();
        private const int MovingPsaStatusRefreshIntervalMs = 5000;
        private System.Windows.Forms.Timer _movingPsaStatusRefreshTimer;
        private string _movingPsaLastStatus = "DISCONNECTED";
        private string _movingPsaLastCode = string.Empty;
        private string _movingPsaLastMessage = MovingPsaDefaultDisconnected;
        private MovingPsaStatus _movingPsaCurrentStatus = MovingPsaStatus.Disconnected;
        private string _movingPsaCurrentStatusText = MovingPsaDefaultDisconnected;
        private PsaExternalDataSnapshot _movingPsaLastDataSnapshot;
        private int _movingPsaStatusRefreshBusy;
        private DateTime _movingPsaNextPeriodicLogUtc = DateTime.MaxValue;
        private TcpListener _movingPsaIncomingListener;
        private CancellationTokenSource _movingPsaIncomingCancellation;
        private const int MovingPsaIncomingTcpPort = 28766;
        private bool _movingPsaMenuInitialized;
        private bool _movingPsaInitialReadRequested;

        private string MovingPsa_Text(string key)
        {
            string text = Langs.ResourceManager.GetString(key, PREF.GetCulture(PREF.Get().Language));
            return string.IsNullOrWhiteSpace(text) ? key : text;
        }

        private string MovingPsaTextDisconnected { get { return MovingPsa_Text("MPSA_STATUS_DISCONNECTED"); } }
        private string MovingPsaTextConnected { get { return MovingPsa_Text("MPSA_STATUS_CONNECTED"); } }
        private string MovingPsaTextSending { get { return MovingPsa_Text("MPSA_STATUS_SENDING"); } }

        public void ApplyMovingPsa()
        {
            if (PREF2.Get.UseMovingPSA)
            {
                InitializeMovingPsa();
            }
            else
            {
                DisposeMovingPsa();
                MovingPsa_UpdateTopLabelVisibility(false);
            }
        }

        private void InitializeMovingPsa()
        {
            if (!PREF2.Get.UseMovingPSA)
            {
                return;
            }

            if (string.Equals(_movingPsaCurrentStatusText, MovingPsaDefaultDisconnected, StringComparison.Ordinal))
            {
                _movingPsaCurrentStatusText = MovingPsaTextDisconnected;
                _movingPsaLastMessage = MovingPsaTextDisconnected;
            }

            if (_tsiMovingPsa == null || _tsiMovingPsa.IsDisposed)
            {
                _tsiMovingPsa = new ToolStripMenuItem();
                _tsiMovingPsa.Name = "tsiMovingPsa";
                _tsiMovingPsa.Size = new Size(150, 20);
                _tsiMovingPsa.Text = _movingPsaCurrentStatusText;
                _tsiMovingPsa.BackColor = _movingPsaCurrentStatus == MovingPsaStatus.Connected ? MovingPsaConnectedColor : MovingPsaDisconnectedColor;
                _tsiMovingPsa.AutoSize = false;
                _tsiMovingPsa.Width = 150;
                _tsiMovingPsa.Margin = new Padding(1, 0, 1, 0);
                _tsiMovingPsa.Click += tsiMovingPsa_Click;
                uiMainMenuStrip.Items.Add(_tsiMovingPsa);
            }

            // Main 메뉴에는 별도 ProgressBar를 두지 않는다.
            // 진행 상태는 메뉴 텍스트와 Moving PSA 창 내부 ProgressBar로만 표시한다.
            _movingPsaMenuInitialized = true;

            MovingPsa_UpdateMenuStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
            MovingPsa_UpdateTopLabelVisibility(true);
            MovingPsaTiming timing = BuildMovingPsaTimingFromPreferences();
            MovingPsa_UpdateTopLabels(timing.SwingTimeSec, 0);
            StartMovingPsaStatusRefreshTimer();
            StartMovingPsaIncomingStatusListener();

            // 사용 옵션이 계속 켜져 있는 상태에서 설정창 저장/재적용으로 ApplyMovingPsa가 다시 호출되더라도
            // 연결 초기화/Initial READ를 반복하지 않는다.
            if (!_movingPsaInitialReadRequested)
            {
                _movingPsaInitialReadRequested = true;
                BeginSynchronizeMovingPsaInitialValues("Moving PSA Initialize");
            }
        }

        public void DisposeMovingPsa()
        {
            try
            {
                StopMovingPsaIncomingStatusListener();
                StopMovingPsaStatusRefreshTimer();

                if (_movingPsaLogView != null)
                {
                    if (!_movingPsaLogView.IsDisposed)
                    {
                        _movingPsaLogView.Close();
                        _movingPsaLogView.Dispose();
                    }
                    _movingPsaLogView = null;
                }

                if (_movingPsaSettingView != null)
                {
                    if (!_movingPsaSettingView.IsDisposed)
                    {
                        _movingPsaSettingView.Close();
                        _movingPsaSettingView.Dispose();
                    }
                    _movingPsaSettingView = null;
                }

                if (_movingPsaMainView != null)
                {
                    if (!_movingPsaMainView.IsDisposed)
                    {
                        _movingPsaMainView.Close();
                        _movingPsaMainView.Dispose();
                    }
                    _movingPsaMainView = null;
                }

                DisposeMovingPsaMenuOnly();
                _movingPsaMenuInitialized = false;
                _movingPsaInitialReadRequested = false;
                _movingPsaCurrentStatus = MovingPsaStatus.Disconnected;
                _movingPsaCurrentStatusText = MovingPsaTextDisconnected;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void DisposeMovingPsaMenuOnly()
        {
            if (_tspMovingPsaProgress != null)
            {
                if (uiMainMenuStrip.Items.Contains(_tspMovingPsaProgress))
                {
                    uiMainMenuStrip.Items.Remove(_tspMovingPsaProgress);
                }
                _tspMovingPsaProgress.Dispose();
                _tspMovingPsaProgress = null;
            }

            if (_tsiMovingPsa != null)
            {
                if (uiMainMenuStrip.Items.Contains(_tsiMovingPsa))
                {
                    uiMainMenuStrip.Items.Remove(_tsiMovingPsa);
                }
                _tsiMovingPsa.Click -= tsiMovingPsa_Click;
                _tsiMovingPsa.Dispose();
                _tsiMovingPsa = null;
            }
        }

        private void MovingPsaMenu_Enabled(bool enable)
        {
            try
            {
                if (_tsiMovingPsa != null)
                {
                    _tsiMovingPsa.Enabled = enable && PREF2.Get.UseMovingPSA;
                    _tsiMovingPsa.Visible = PREF2.Get.UseMovingPSA;
                }

                if (_tspMovingPsaProgress != null)
                {
                    _tspMovingPsaProgress.Visible = _tspMovingPsaProgress.Visible && PREF2.Get.UseMovingPSA;
                }

                MovingPsa_UpdateTopLabelVisibility(PREF2.Get.UseMovingPSA);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void tsiMovingPsa_Click(object sender, EventArgs e)
        {
            if (!ConfirmMovingPsaAccess())
            {
                return;
            }

            ShowMovingPsaMainView();
        }

        private bool ConfirmMovingPsaAccess()
        {
            try
            {
                string password = string.IsNullOrWhiteSpace(PREF2.Get.MovingPSAAccessPassword)
                    ? MovingPsaDefaultAccessPassword
                    : PREF2.Get.MovingPSAAccessPassword;

                using (MovingPsaLoginView loginView = new MovingPsaLoginView(MovingPsa_Text))
                {
                    loginView.Password = password;
                    return loginView.ShowDialog(this) == DialogResult.OK;
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                return false;
            }
        }

        private void ShowMovingPsaMainView()
        {
            try
            {
                if (_movingPsaMainView == null || _movingPsaMainView.IsDisposed)
                {
                    _movingPsaMainView = new MovingPsaMainView(
                        BuildMovingPsaTimingFromPreferences(),
                        BuildMovingPsaEcoOptions(),
                        MovingPsa_Text);
                    _movingPsaMainView.SettingsRequested += MovingPsaMainView_SettingsRequested;
                    _movingPsaMainView.LogRequested += MovingPsaMainView_LogRequested;
                    _movingPsaMainView.SendTestRequested += MovingPsaMainView_SendTestRequested;
                    _movingPsaMainView.FormClosed += delegate { _movingPsaMainView = null; };
                    if (_movingPsaLastDataSnapshot != null && _movingPsaLastDataSnapshot.Success)
                    {
                        _movingPsaMainView.SetValveState(_movingPsaLastDataSnapshot.SolValveWord);
                    }
                    _movingPsaMainView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                    _movingPsaMainView.Show(this);
                }
                else
                {
                    _movingPsaMainView.LoadEcoOptions(BuildMovingPsaEcoOptions(), PREF2.Get.MovingPSASettingIndex);
                    _movingPsaMainView.LoadTimingToUi(BuildMovingPsaTimingFromPreferences());
                    if (_movingPsaLastDataSnapshot != null && _movingPsaLastDataSnapshot.Success)
                    {
                        _movingPsaMainView.SetValveState(_movingPsaLastDataSnapshot.SolValveWord);
                    }
                    _movingPsaMainView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                    _movingPsaMainView.Activate();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void MovingPsaMainView_SettingsRequested(object sender, EventArgs e)
        {
            ShowMovingPsaCommunicationSettingView();
        }

        private void MovingPsaMainView_LogRequested(object sender, EventArgs e)
        {
            ShowMovingPsaLogView();
        }

        private void ShowMovingPsaLogView()
        {
            try
            {
                if (_movingPsaLogView == null || _movingPsaLogView.IsDisposed)
                {
                    _movingPsaLogView = new MovingPsaLogView(
                        GetMovingPsaLogSnapshot(),
                        MovingPsa_Text,
                        Path.Combine(Application.StartupPath, "Logs", "MovingPsa"));
                    _movingPsaLogView.FormClosed += delegate { _movingPsaLogView = null; };
                    _movingPsaLogView.Show(this);
                }
                else
                {
                    _movingPsaLogView.LoadRecords(GetMovingPsaLogSnapshot());
                    _movingPsaLogView.Activate();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void ShowMovingPsaCommunicationSettingView()
        {
            try
            {
                if (_movingPsaSettingView == null || _movingPsaSettingView.IsDisposed)
                {
                    _movingPsaSettingView = new MovingPsaSettingView(
                        BuildMovingPsaSettingsFromPref2(),
                        MovingPsa_Text);
                    _movingPsaSettingView.SaveRequested += MovingPsaSettingView_SaveRequested;
                    _movingPsaSettingView.ConnectionTestRequested += MovingPsaSettingView_ConnectionTestRequested;
                    _movingPsaSettingView.FormClosed += delegate { _movingPsaSettingView = null; };
                    _movingPsaSettingView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                    _movingPsaSettingView.Show(this);
                }
                else
                {
                    _movingPsaSettingView.Activate();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void MovingPsaSettingView_SaveRequested(object sender, MovingPsaSettingEventArgs e)
        {
            SaveMovingPsaSettingArgs(e);
            AppendMovingPsaLog("Moving PSA Settings", "SAVE", string.Empty, "Moving PSA settings saved.", BuildMovingPsaTimingFromPreferences(), 0);
            RefreshMovingPsaViewsFromPreferences();
        }

        private void MovingPsaSettingView_ConnectionTestRequested(object sender, MovingPsaSettingEventArgs e)
        {
            SaveMovingPsaSettingArgs(e);
            RefreshMovingPsaViewsFromPreferences();
            MovingPsaSettingView view = sender as MovingPsaSettingView;
            if (view != null)
            {
                view.SetBusy(true, MovingPsa_Text("MPSA_CHECKING_CONNECTION"));
            }

            MovingPsaTiming timing = BuildMovingPsaTimingFromPreferences();
            SendMovingPsaTimingAsync(timing, "Moving PSA Connect", view, null);
        }

        private void MovingPsaMainView_SendTestRequested(object sender, MovingPsaSettingEventArgs e)
        {
            MovingPsaTiming timing = e == null || e.Timing == null ? BuildMovingPsaTimingFromPreferences() : e.Timing;
            SaveMovingPsaTiming(timing);
            RefreshMovingPsaViewsFromPreferences();

            MovingPsaMainView view = sender as MovingPsaMainView;
            if (view != null)
            {
                view.SetBusy(true, MovingPsa_Text("MPSA_CHECKING_STATUS"));
            }

            BeginMovingPsaConfirmApply(timing, view);
        }

        private void BeginMovingPsaConfirmApply(MovingPsaTiming timing, MovingPsaMainView view)
        {
            if (timing == null)
            {
                timing = BuildMovingPsaTimingFromPreferences();
            }
            timing.Normalize();

            Task.Run(delegate
            {
                PsaExternalTimingSnapshot snapshot = null;
                try
                {
                    snapshot = ReadMovingPsaCurrentTimingByPreferredRoute("Moving PSA Confirm Status");
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                }

                MovingPsa_RunOnUi(delegate
                {
                    if (view != null && !view.IsDisposed)
                    {
                        view.SetBusy(false);
                    }

                    if (snapshot == null || !snapshot.Success)
                    {
                        string code = snapshot == null ? "STATUS_NULL" : snapshot.Code;
                        string message = snapshot == null ? "Moving PSA status read returned null." : snapshot.Message;
                        ApplyMovingPsaDisconnectedStatus(MovingPsaTextDisconnected, code, message);
                        MessageBox.Show(
                            this,
                            MovingPsa_Text("MPSA_STATUS_READ_FAILED") +
                            "Code: " + code + "\r\n" +
                            message,
                            "(M)PSA",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    ApplyMovingPsaTimingSnapshotToUi(snapshot, "Moving PSA Confirm Status", false);

                    bool sendPsaStatusCommand;
                    if (snapshot.AutoMode && snapshot.ReflowUnderControl)
                    {
                        sendPsaStatusCommand = false;
                    }
                    else if (snapshot.AutoMode)
                    {
                        sendPsaStatusCommand = true;
                    }
                    else
                    {
                        DialogResult result = MessageBox.Show(
                            this,
                            MovingPsa_Text("MPSA_SEND_STATUS_QUESTION"),
                            "Moving PSA",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question,
                            MessageBoxDefaultButton.Button1);

                        sendPsaStatusCommand = result == DialogResult.Yes;
                    }

                    if (view != null && !view.IsDisposed)
                    {
                        view.SetBusy(true, MovingPsa_Text("MPSA_SENDING_SETTINGS"));
                    }

                    SendMovingPsaTimingAsync(timing, "Moving PSA Confirm", null, view, sendPsaStatusCommand);
                });
            });
        }

        private void SendMovingPsaTimingAsync(MovingPsaTiming timing, string trigger, MovingPsaSettingView settingView, MovingPsaMainView mainView)
        {
            SendMovingPsaTimingAsync(timing, trigger, settingView, mainView, null);
        }

        private void SendMovingPsaTimingAsync(MovingPsaTiming timing, string trigger, MovingPsaSettingView settingView, MovingPsaMainView mainView, bool? forceStatusCommand)
        {
            if (timing == null)
            {
                timing = BuildMovingPsaTimingFromPreferences();
            }
            timing.Normalize();
            MovingPsa_UpdateTopLabels(timing.SwingTimeSec, 0);
            MovingPsa_NotifyCommandStarted(trigger);
            AppendMovingPsaLog(trigger, "START", string.Empty, "Moving PSA command started.", timing, 0);

            Task.Run(delegate
            {
                PsaExternalSwingTimeResult result = null;
                try
                {
                    result = ApplyExternalPsaSwingTimeNow(
                        timing.SwingTimeSec,
                        timing.VentTimeSec,
                        timing.VentDelayTimeSec,
                        timing.EqTimeSec,
                        timing.SwingDelayTimeSec,
                        0,
                        trigger,
                        forceStatusCommand);

                    AppendMovingPsaLog(
                        trigger,
                        result != null && result.Success ? "OK" : "FAIL",
                        result == null ? string.Empty : result.Code,
                        result == null ? "Moving PSA command returned no result." : result.Message,
                        timing,
                        result == null ? 0 : (long)result.Elapsed.TotalMilliseconds);

                    MovingPsa_NotifyCommandCompleted(result);
                    MovingPsa_RunOnUi(delegate
                    {
                        MovingPsaStatus status = result != null && result.Success ? MovingPsaStatus.Connected : MovingPsaStatus.Failed;
                        string msg = _movingPsaCurrentStatusText;

                        if (settingView != null && !settingView.IsDisposed)
                        {
                            settingView.SetBusy(false);
                            settingView.SetStatus(status, msg);
                        }

                        if (mainView != null && !mainView.IsDisposed)
                        {
                            mainView.SetBusy(false);
                            mainView.SetStatus(status, msg);
                        }

                        if (string.Equals(trigger, "Moving PSA Confirm", StringComparison.OrdinalIgnoreCase))
                        {
                            if (result != null && result.Success)
                            {
                                if (mainView != null && !mainView.IsDisposed)
                                {
                                    mainView.Close();
                                }
                            }
                            else
                            {
                                MessageBox.Show(
                                    this,
                                    MovingPsa_Text("MPSA_SEND_SETTINGS_FAILED") +
                                    "Code: " + (result == null ? "RESULT_NULL" : result.Code) + "\r\n" +
                                    (result == null ? "Moving PSA command returned no result." : result.Message),
                                    "(M)PSA",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                            }
                        }
                    });
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                    AppendMovingPsaLog(trigger, "FAIL", ex.GetType().Name, ex.Message, timing, 0);
                    MovingPsa_NotifyCommandFailed(ex.Message);
                    MovingPsa_RunOnUi(delegate
                    {
                        if (settingView != null && !settingView.IsDisposed)
                        {
                            settingView.SetBusy(false);
                            settingView.SetStatus(MovingPsaStatus.Failed, _movingPsaCurrentStatusText);
                        }
                        if (mainView != null && !mainView.IsDisposed)
                        {
                            mainView.SetBusy(false);
                            mainView.SetStatus(MovingPsaStatus.Failed, _movingPsaCurrentStatusText);
                        }
                    });
                }
            });
        }

        private void SaveMovingPsaSettingArgs(MovingPsaSettingEventArgs e)
        {
            if (e == null)
            {
                return;
            }

            if (e.Settings != null)
            {
                MovingPsaSettings s = e.Settings;
                s.Normalize();
                PREF2.Get.UseMovingPSA = true;
                PREF2.Get.UseExternalPSA = true;
                PREF2.Get.ExternalPSATransferRoute = (int)s.TransferRoute;
                PREF2.Get.ExternalPSABridgeFirst = s.TransferRoute != MovingPsaTransferRoute.DirectComOnly;
                if (!string.IsNullOrWhiteSpace(s.PortName))
                {
                    PREF2.Get.ExternalPSAPortName = s.PortName.Trim();
                }
                PREF2.Get.ExternalPSAStationNo = s.StationNo;
                PREF2.Get.ExternalPSABaudRate = s.BaudRate;
                PREF2.Get.ExternalPSADataBits = s.DataBits;
                PREF2.Get.ExternalPSAParity = (int)s.Parity;
                PREF2.Get.ExternalPSAStopBits = (int)s.StopBits;
                PREF2.Get.ExternalPSATimeoutMs = s.TimeoutMs;
                PREF2.Get.ExternalPSABridgeTcpPort = s.BridgeTcpPort;
                PREF2.Get.ExternalPSABridgeTimeoutMs = s.BridgeTimeoutMs;
                PREF2.Get.ExternalPSAAutoSendOnPsaSettingChange = s.AutoSendOnPsaSettingChange;
                PREF2.Get.MovingPSAUsePeriodicLog = s.UsePeriodicLog;
                PREF2.Get.MovingPSALogSaveIntervalSec = s.LogSaveIntervalSec;
                PREF2.Get.MovingPSAAskSetupBeforeAutoRun = s.AskSetupBeforeAutoRun;
                StartMovingPsaStatusRefreshTimer();
            }

            if (e.Timing != null)
            {
                SaveMovingPsaTiming(e.Timing);
            }

            PREF2.Set();
        }

        private void SaveMovingPsaTiming(MovingPsaTiming timing)
        {
            if (timing == null)
            {
                return;
            }

            timing.Normalize();
            PREF2.Get.MovingPSASettingIndex = -1;
            PREF2.Get.MovingPSASwingTimeSec = timing.SwingTimeSec;
            PREF2.Get.MovingPSAVentTimeSec = timing.VentTimeSec;
            PREF2.Get.MovingPSAAutoCalculateVentTime = timing.AutoCalculateVentTime;
            PREF2.Get.MovingPSAVentDelayTimeSec = timing.VentDelayTimeSec;
            PREF2.Get.MovingPSAEqTimeSec = timing.EqTimeSec;
            PREF2.Get.MovingPSASwingDelayTimeSec = timing.SwingDelayTimeSec;
            PREF2.Get.MovingPSAO2Ppm = 0;

            // Built-in PSA와 Moving PSA는 별도 선택값을 가진다.
            // 여기서는 PREF.Get().PSASettingIndex 및 _D234_PSASwingTimes를 변경하지 않는다.
            MovingPsa_UpdateTopLabels(timing.SwingTimeSec, 0);
        }

        private MovingPsaSettings BuildMovingPsaSettingsFromPref2()
        {
            MovingPsaSettings settings = new MovingPsaSettings();
            settings.Enabled = PREF2.Get.UseMovingPSA;
            settings.TransferRoute = NormalizeMovingPsaRoute(PREF2.Get.ExternalPSATransferRoute);
            settings.PortName = string.IsNullOrWhiteSpace(PREF2.Get.ExternalPSAPortName) ? string.Empty : PREF2.Get.ExternalPSAPortName.Trim();
            settings.StationNo = PREF2.Get.ExternalPSAStationNo;
            settings.BaudRate = PREF2.Get.ExternalPSABaudRate;
            settings.DataBits = PREF2.Get.ExternalPSADataBits;
            settings.Parity = ToParity(PREF2.Get.ExternalPSAParity);
            settings.StopBits = ToStopBits(PREF2.Get.ExternalPSAStopBits);
            settings.TimeoutMs = PREF2.Get.ExternalPSATimeoutMs;
            settings.BridgeTcpPort = PREF2.Get.ExternalPSABridgeTcpPort;
            settings.BridgeTimeoutMs = PREF2.Get.ExternalPSABridgeTimeoutMs;
            settings.AutoSendOnPsaSettingChange = PREF2.Get.ExternalPSAAutoSendOnPsaSettingChange;
            settings.UsePeriodicLog = PREF2.Get.MovingPSAUsePeriodicLog;
            settings.LogSaveIntervalSec = PREF2.Get.MovingPSALogSaveIntervalSec <= 0 ? 60 : PREF2.Get.MovingPSALogSaveIntervalSec;
            settings.AskSetupBeforeAutoRun = PREF2.Get.MovingPSAAskSetupBeforeAutoRun;
            settings.Normalize();
            return settings;
        }

        private List<MovingPsaEcoOption> BuildMovingPsaEcoOptions()
        {
            // 안정화 버전에서는 Moving PSA에서 Eco/PPM 선택 UI를 사용하지 않는다.
            return new List<MovingPsaEcoOption>();
        }

        private MovingPsaTiming BuildMovingPsaTimingFromPreferences()
        {
            MovingPsaTiming timing = new MovingPsaTiming();
            timing.EcoPsaIndex = -1;
            timing.SwingTimeSec = PREF2.Get.MovingPSASwingTimeSec <= 0 ? 65 : PREF2.Get.MovingPSASwingTimeSec;
            timing.AutoCalculateVentTime = PREF2.Get.MovingPSAAutoCalculateVentTime;
            timing.VentTimeSec = PREF2.Get.MovingPSAVentTimeSec < 0 ? 0 : PREF2.Get.MovingPSAVentTimeSec;
            timing.VentDelayTimeSec = PREF2.Get.MovingPSAVentDelayTimeSec;
            timing.EqTimeSec = PREF2.Get.MovingPSAEqTimeSec <= 0 ? 5 : PREF2.Get.MovingPSAEqTimeSec;
            timing.SwingDelayTimeSec = PREF2.Get.MovingPSASwingDelayTimeSec <= 0 ? 1 : PREF2.Get.MovingPSASwingDelayTimeSec;
            timing.O2Ppm = 0;
            timing.Normalize();
            return timing;
        }

        /// <summary>
        /// Reflow 자동운전 진입 전에 Moving PSA 설정창이 닫혀 있으면 설정 확인 여부를 묻습니다.
        /// 예를 선택하면 설정창을 열고 자동운전 진입은 이번 한 번 중단합니다.
        /// 아니오를 선택하면 현재 저장된 설정으로 자동운전을 계속합니다.
        /// </summary>
        private bool ConfirmMovingPsaSetupBeforeAutoRunIfNeeded()
        {
            try
            {
                if (!PREF2.Get.UseMovingPSA || !PREF2.Get.MovingPSAAskSetupBeforeAutoRun)
                {
                    return true;
                }

                // 현장 안정화 후에는 설정창이 닫혀 있다는 이유만으로 매번 묻지 않습니다.
                // 실제 Moving PSA 상태가 Disconnected/Failed 일 때만 자동운전 진입 전 확인합니다.
                if (_movingPsaCurrentStatus == MovingPsaStatus.Connected)
                {
                    return true;
                }

                //DialogResult result = MessageBox.Show(
                //    this,
                //    "(M)PSA 옵션이 사용 중이지만 현재 상태가 Disconnected 입니다.\r\n" +
                //    "자동운전 진입 전에 (M)PSA 연결/설정을 확인하시겠습니까?\r\n\r\n" +
                //    "[예] (M)PSA 창 열기 / 자동운전 중단\r\n" +
                //    "[아니오] 저장된 설정으로 자동운전 계속",
                //    "(M)PSA 연결 확인",
                //    MessageBoxButtons.YesNoCancel,
                //    MessageBoxIcon.Question,
                //    MessageBoxDefaultButton.Button2);

                DialogResult result = MessageBox.Show(
                    this,
                    MovingPsa_Text("MPSA_AUTORUN_DISCONNECTED_PROMPT"),
                    MovingPsa_Text("MPSA_CONNECTION_CHECK_TITLE"),
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    ShowMovingPsaMainView();
                    ShowMovingPsaCommunicationSettingView();
                    return false;
                }

                return result == DialogResult.No;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                return true;
            }
        }

        private void RefreshMovingPsaViewsFromPreferences()
        {
            MovingPsaTiming timing = BuildMovingPsaTimingFromPreferences();
            MovingPsa_UpdateTopLabels(timing.SwingTimeSec, 0);

            MovingPsa_RunOnUi(delegate
            {
                if (_movingPsaMainView != null && !_movingPsaMainView.IsDisposed)
                {
                    _movingPsaMainView.LoadEcoOptions(BuildMovingPsaEcoOptions(), timing.EcoPsaIndex);
                    _movingPsaMainView.LoadTimingToUi(timing);
                    if (_movingPsaLastDataSnapshot != null && _movingPsaLastDataSnapshot.Success)
                    {
                        _movingPsaMainView.SetValveState(_movingPsaLastDataSnapshot.SolValveWord);
                    }
                    _movingPsaMainView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
            });
        }

        private static MovingPsaTransferRoute NormalizeMovingPsaRoute(int route)
        {
            if (route == 1) return MovingPsaTransferRoute.DirectComOnly;
            if (route == 2) return MovingPsaTransferRoute.BridgeThenCom;
            return MovingPsaTransferRoute.BridgeOnly;
        }

        private static System.IO.Ports.Parity ToParity(int value)
        {
            if (value < 0 || value > 4) return System.IO.Ports.Parity.None;
            return (System.IO.Ports.Parity)value;
        }

        private static System.IO.Ports.StopBits ToStopBits(int value)
        {
            if (value == 2) return System.IO.Ports.StopBits.Two;
            if (value == 3) return System.IO.Ports.StopBits.OnePointFive;
            return System.IO.Ports.StopBits.One;
        }

        private static Color MovingPsaDisconnectedColor
        {
            get { return Color.FromArgb(210, 210, 210); }
        }

        private static Color MovingPsaConnectedColor
        {
            get { return Color.LightSkyBlue; }
        }

        private static Color MovingPsaConnectingColor
        {
            get { return Color.FromArgb(180, 205, 225); }
        }

        private void MovingPsa_NotifyCommandStarted(string trigger)
        {
            MovingPsa_RunOnUi(delegate
            {
                _movingPsaCurrentStatus = MovingPsaStatus.Connecting;
                _movingPsaCurrentStatusText = MovingPsaTextSending;
                MovingPsa_UpdateMenuStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);

                if (_movingPsaMainView != null && !_movingPsaMainView.IsDisposed)
                {
                    _movingPsaMainView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
                if (_movingPsaSettingView != null && !_movingPsaSettingView.IsDisposed)
                {
                    _movingPsaSettingView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
            });
        }

        private void MovingPsa_NotifyCommandCompleted(PsaExternalSwingTimeResult result)
        {
            MovingPsa_RunOnUi(delegate
            {
                bool success = result != null && result.Success;
                _movingPsaCurrentStatus = success ? MovingPsaStatus.Connected : MovingPsaStatus.Failed;
                if (success && _movingPsaLastDataSnapshot != null && _movingPsaLastDataSnapshot.Success)
                {
                    _movingPsaCurrentStatusText = BuildMovingPsaStatusText(
                        _movingPsaLastDataSnapshot.AutoMode,
                        _movingPsaLastDataSnapshot.StandbyMode,
                        _movingPsaLastDataSnapshot.ReflowControl,
                        _movingPsaLastDataSnapshot.Mode,
                        true);
                }
                else
                {
                    _movingPsaCurrentStatusText = success ? MovingPsaTextConnected : MovingPsaTextDisconnected;
                }
                MovingPsa_UpdateMenuStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);

                if (_movingPsaMainView != null && !_movingPsaMainView.IsDisposed)
                {
                    _movingPsaMainView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
                if (_movingPsaSettingView != null && !_movingPsaSettingView.IsDisposed)
                {
                    _movingPsaSettingView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
            });
        }

        private void MovingPsa_NotifyCommandFailed(string message)
        {
            ApplyMovingPsaDisconnectedStatus(MovingPsaTextDisconnected, string.Empty, message);
        }

        private void ApplyMovingPsaDisconnectedStatus(string displayText, string code, string message)
        {
            MovingPsa_RunOnUi(delegate
            {
                _movingPsaCurrentStatus = MovingPsaStatus.Failed;
                _movingPsaCurrentStatusText = string.IsNullOrWhiteSpace(displayText) ? MovingPsaTextDisconnected : displayText;
                _movingPsaLastStatus = "FAIL";
                _movingPsaLastCode = code ?? string.Empty;
                _movingPsaLastMessage = message ?? string.Empty;

                MovingPsa_UpdateMenuStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);

                if (_movingPsaMainView != null && !_movingPsaMainView.IsDisposed)
                {
                    _movingPsaMainView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
                if (_movingPsaSettingView != null && !_movingPsaSettingView.IsDisposed)
                {
                    _movingPsaSettingView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
            });
        }

        private void MovingPsa_SetIdleUi(bool connected)
        {
            _movingPsaCurrentStatus = connected ? MovingPsaStatus.Connected : MovingPsaStatus.Disconnected;
            _movingPsaCurrentStatusText = connected ? MovingPsaTextConnected : MovingPsaTextDisconnected;
            MovingPsa_UpdateMenuStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
        }

        private void MovingPsa_UpdateMenuStatus(MovingPsaStatus status, string text)
        {
            if (_tsiMovingPsa == null)
            {
                return;
            }

            string displayText = string.IsNullOrWhiteSpace(text)
                ? (status == MovingPsaStatus.Connected ? MovingPsaTextConnected : MovingPsaTextDisconnected)
                : text;
            _tsiMovingPsa.Text = displayText;

            if (status == MovingPsaStatus.Connected)
            {
                _tsiMovingPsa.BackColor = MovingPsaConnectedColor;
                _tsiMovingPsa.ToolTipText = MovingPsa_Text("MPSA_TOOLTIP_CONNECTED_PREFIX") + displayText;
            }
            else if (status == MovingPsaStatus.Connecting)
            {
                _tsiMovingPsa.BackColor = MovingPsaConnectingColor;
                _tsiMovingPsa.ToolTipText = MovingPsa_Text("MPSA_TOOLTIP_SENDING_PREFIX") + displayText;
            }
            else
            {
                _tsiMovingPsa.BackColor = MovingPsaDisconnectedColor;
                _tsiMovingPsa.ToolTipText = MovingPsa_Text("MPSA_TOOLTIP_DISCONNECTED_PREFIX") + displayText;
            }
        }

        private void MovingPsa_UpdateTopLabelVisibility(bool visible)
        {
            try
            {
                if (TslMovingPSASwingTime != null)
                {
                    TslMovingPSASwingTime.Visible = visible;
                }
                if (TslMovingPSAO2Purity != null)
                {
                    TslMovingPSAO2Purity.Visible = false;
                }
            }
            catch
            {
            }
        }

        private void MovingPsa_UpdateTopLabels(int swingSec, int o2Ppm)
        {
            MovingPsa_RunOnUi(delegate
            {
                if (TslMovingPSASwingTime != null)
                {
                    TslMovingPSASwingTime.Text = "(M)PSA Swing Time(s): " + swingSec;
                    TslMovingPSASwingTime.Visible = PREF2.Get.UseMovingPSA;
                }
                if (TslMovingPSAO2Purity != null)
                {
                    TslMovingPSAO2Purity.Text = string.Empty;
                    TslMovingPSAO2Purity.Visible = false;
                }
            });
        }

        private void ApplyMovingPsaTimingSnapshotToUi(PsaExternalTimingSnapshot snapshot, string trigger, bool saveTimingValues)
        {
            if (snapshot == null || !snapshot.Success)
            {
                return;
            }

            MovingPsaTiming timing = new MovingPsaTiming();
            timing.EcoPsaIndex = -1;
            timing.SwingTimeSec = snapshot.SwingTimeSec;
            timing.VentDelayTimeSec = snapshot.VentDelayTimeSec;
            timing.EqTimeSec = snapshot.EqTimeSec;
            timing.SwingDelayTimeSec = snapshot.SwingDelayTimeSec;
            timing.O2Ppm = 0;
            timing.Normalize();

            if (saveTimingValues)
            {
                SaveMovingPsaTiming(timing);
                PREF2.Set();
            }

            MovingPsa_RunOnUi(delegate
            {
                _movingPsaCurrentStatus = MovingPsaStatus.Connected;
                _movingPsaCurrentStatusText = BuildMovingPsaStatusText(snapshot.AutoMode, snapshot.StandbyMode, snapshot.ReflowUnderControl, string.Empty, true);
                MovingPsa_UpdateMenuStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                MovingPsa_UpdateTopLabels(timing.SwingTimeSec, timing.O2Ppm);

                if (_movingPsaMainView != null && !_movingPsaMainView.IsDisposed)
                {
                    _movingPsaMainView.LoadTimingToUi(timing);
                    _movingPsaMainView.SetValveState(snapshot.ValveWord);
                    _movingPsaMainView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
                if (_movingPsaSettingView != null && !_movingPsaSettingView.IsDisposed)
                {
                    _movingPsaSettingView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
            });
        }

        private void ApplyMovingPsaDataSnapshotToUi(PsaExternalDataSnapshot data, string trigger)
        {
            if (data == null || !data.Success)
            {
                return;
            }

            _movingPsaLastDataSnapshot = data;
            MovingPsa_RunOnUi(delegate
            {
                _movingPsaCurrentStatus = MovingPsaStatus.Connected;
                _movingPsaCurrentStatusText = BuildMovingPsaStatusText(data.AutoMode, data.StandbyMode, data.ReflowControl, data.Mode, true);
                MovingPsa_UpdateMenuStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);

                if (_movingPsaMainView != null && !_movingPsaMainView.IsDisposed)
                {
                    _movingPsaMainView.SetValveState(data.SolValveWord);
                    _movingPsaMainView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
                if (_movingPsaSettingView != null && !_movingPsaSettingView.IsDisposed)
                {
                    _movingPsaSettingView.SetStatus(_movingPsaCurrentStatus, _movingPsaCurrentStatusText);
                }
            });
        }

        private string BuildMovingPsaStatusText(bool autoMode, bool standbyMode, bool reflowControl, string mode, bool connected)
        {
            if (!connected)
            {
                return MovingPsaTextDisconnected;
            }
            if (autoMode)
            {
                return MovingPsa_Text("MPSA_STATUS_AUTO");
            }
            if (standbyMode)
            {
                return MovingPsa_Text("MPSA_STATUS_STANDBY");
            }
            if (reflowControl)
            {
                return MovingPsa_Text("MPSA_STATUS_REFLOW");
            }
            if (!string.IsNullOrWhiteSpace(mode))
            {
                return "(M)PSA [" + mode.Trim() + "]";
            }
            return MovingPsaTextConnected;
        }

        private PsaExternalTimingSnapshot ReadMovingPsaCurrentTimingByPreferredRoute(string trigger)
        {
            int route = NormalizeExternalPsaTransferRoute(PREF2.Get.ExternalPSATransferRoute);
            if (route == 0 && !PREF2.Get.ExternalPSABridgeFirst)
            {
                route = 1;
            }

            if (route == 0)
            {
                return ReadMovingPsaTimingFromBridge(trigger);
            }

            if (route == 1)
            {
                return ReadMovingPsaTimingFromDirectCom(trigger);
            }

            PsaExternalTimingSnapshot bridge = ReadMovingPsaTimingFromBridge(trigger);
            if (bridge != null && bridge.Success)
            {
                return bridge;
            }
            if (bridge != null && !string.Equals(bridge.Code, ExternalPsaTcpBridgeReadClient.CodeBridgeNotRunning, StringComparison.OrdinalIgnoreCase))
            {
                return bridge;
            }
            return ReadMovingPsaTimingFromDirectCom(trigger);
        }

        private PsaExternalTimingSnapshot ReadMovingPsaTimingFromBridge(string trigger)
        {
            ExternalPsaTcpBridgeReadClient client = new ExternalPsaTcpBridgeReadClient(
                PREF2.Get.ExternalPSABridgeTcpPort,
                PREF2.Get.ExternalPSABridgeTimeoutMs);
            return client.ReadCurrentTiming();
        }

        private PsaExternalTimingSnapshot ReadMovingPsaTimingFromDirectCom(string trigger)
        {
            string portName = ResolveExternalPsaSelectedPortName();
            if (string.IsNullOrWhiteSpace(portName))
            {
                return PsaExternalTimingSnapshot.Fail("PORT_NOT_SELECTED", "Moving PSA direct COM route is selected, but no valid selected COM port was found. Auto scan is disabled for safety.", TimeSpan.Zero);
            }
            PsaExternalTimingReadController reader = new PsaExternalTimingReadController(CreateExternalPsaSettingsFromPref2(true, portName));
            return reader.ReadCurrentTiming();
        }

        private PsaExternalDataSnapshot ReadMovingPsaCurrentDataByPreferredRoute(string trigger)
        {
            int route = NormalizeExternalPsaTransferRoute(PREF2.Get.ExternalPSATransferRoute);
            if (route == 0 && !PREF2.Get.ExternalPSABridgeFirst)
            {
                route = 1;
            }

            if (route == 0)
            {
                return ReadMovingPsaDataFromBridge(trigger);
            }

            if (route == 1)
            {
                return ReadMovingPsaDataFromDirectCom(trigger);
            }

            PsaExternalDataSnapshot bridge = ReadMovingPsaDataFromBridge(trigger);
            if (bridge != null && bridge.Success)
            {
                return bridge;
            }
            if (bridge != null && !string.Equals(bridge.Code, ExternalPsaTcpBridgeDataClient.CodeBridgeNotRunning, StringComparison.OrdinalIgnoreCase))
            {
                return bridge;
            }
            return ReadMovingPsaDataFromDirectCom(trigger);
        }

        private PsaExternalDataSnapshot ReadMovingPsaDataFromBridge(string trigger)
        {
            ExternalPsaTcpBridgeDataClient client = new ExternalPsaTcpBridgeDataClient(
                PREF2.Get.ExternalPSABridgeTcpPort,
                PREF2.Get.ExternalPSABridgeTimeoutMs);
            return client.ReadData();
        }

        private PsaExternalDataSnapshot ReadMovingPsaDataFromDirectCom(string trigger)
        {
            string portName = ResolveExternalPsaSelectedPortName();
            if (string.IsNullOrWhiteSpace(portName))
            {
                return PsaExternalDataSnapshot.Fail("PORT_NOT_SELECTED", "Moving PSA direct COM route is selected, but no valid selected COM port was found. Auto scan is disabled for safety.", TimeSpan.Zero);
            }
            PsaExternalDataReadController reader = new PsaExternalDataReadController(CreateExternalPsaSettingsFromPref2(true, portName));
            return reader.ReadData();
        }

        private void RefreshMovingPsaDataAfterApply(string trigger)
        {
            try
            {
                PsaExternalDataSnapshot data = ReadMovingPsaCurrentDataByPreferredRoute(trigger);
                if (data != null && data.Success)
                {
                    ApplyMovingPsaDataSnapshotToUi(data, trigger);
                    AppendMovingPsaLog(trigger, "OK", data.Code, data.Message, BuildMovingPsaTimingFromPreferences(), (long)data.Elapsed.TotalMilliseconds, data);
                }
                else if (data != null)
                {
                    ApplyMovingPsaDisconnectedStatus(MovingPsaTextDisconnected, data.Code, data.Message);
                    AppendMovingPsaLog(trigger, "FAIL", data.Code, data.Message, BuildMovingPsaTimingFromPreferences(), (long)data.Elapsed.TotalMilliseconds, data);
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void StartMovingPsaIncomingStatusListener()
        {
            try
            {
                if (_movingPsaIncomingListener != null)
                {
                    return;
                }

                _movingPsaIncomingCancellation = new CancellationTokenSource();
                _movingPsaIncomingListener = new TcpListener(IPAddress.Loopback, MovingPsaIncomingTcpPort);
                _movingPsaIncomingListener.Start();

                TcpListener listener = _movingPsaIncomingListener;
                CancellationToken token = _movingPsaIncomingCancellation.Token;
                Task.Run(delegate { MovingPsaIncomingStatusListenLoop(listener, token); });
                Debugs.Get.MMI.Info("[Moving PSA] Incoming status listener started on 127.0.0.1:" + MovingPsaIncomingTcpPort);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
                StopMovingPsaIncomingStatusListener();
            }
        }

        private void StopMovingPsaIncomingStatusListener()
        {
            try
            {
                if (_movingPsaIncomingCancellation != null)
                {
                    _movingPsaIncomingCancellation.Cancel();
                    _movingPsaIncomingCancellation.Dispose();
                    _movingPsaIncomingCancellation = null;
                }

                if (_movingPsaIncomingListener != null)
                {
                    _movingPsaIncomingListener.Stop();
                    _movingPsaIncomingListener = null;
                }
            }
            catch
            {
                _movingPsaIncomingListener = null;
                _movingPsaIncomingCancellation = null;
            }
        }

        private void MovingPsaIncomingStatusListenLoop(TcpListener listener, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                TcpClient client = null;
                try
                {
                    client = listener.AcceptTcpClient();
                    MovingPsaHandleIncomingStatusClient(client, token);
                }
                catch (ObjectDisposedException)
                {
                    return;
                }
                catch (SocketException)
                {
                    if (token.IsCancellationRequested)
                    {
                        return;
                    }
                }
                catch (Exception ex)
                {
                    if (!token.IsCancellationRequested)
                    {
                        Debugs.Get.MMI.Error(ex);
                    }
                }
                finally
                {
                    try
                    {
                        if (client != null)
                        {
                            client.Close();
                        }
                    }
                    catch
                    {
                    }
                }
            }
        }

        private void MovingPsaHandleIncomingStatusClient(TcpClient client, CancellationToken token)
        {
            if (client == null)
            {
                return;
            }

            try
            {
                client.ReceiveTimeout = 1200;
                client.SendTimeout = 1200;
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true, NewLine = "\n" })
                {
                    string line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line))
                    {
                        writer.WriteLine("FAIL|Code=EMPTY|Message=Empty Moving PSA status line");
                        return;
                    }

                    HandleMovingPsaIncomingStatusLine(line);
                    writer.WriteLine("OK");
                }
            }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested)
                {
                    Debugs.Get.MMI.Error(ex);
                }
            }
        }

        private void HandleMovingPsaIncomingStatusLine(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length == 0)
            {
                return;
            }

            if (string.Equals(parts[0], "PUSH", StringComparison.OrdinalIgnoreCase))
            {
                MovingPsaTiming timing = ParseMovingPsaPushTiming(parts);
                SaveMovingPsaTiming(timing);
                PREF2.Set();
                RefreshMovingPsaViewsFromPreferences();
                AppendMovingPsaLog("PSA App Push", "OK", "PUSH", "ESP PSA setting push received.", timing, 0);
                return;
            }

            if (string.Equals(parts[0], "LOG", StringComparison.OrdinalIgnoreCase))
            {
                MovingPsaTiming timing = ParseMovingPsaNamedTiming(parts);
                PsaExternalDataSnapshot data = BuildMovingPsaDataSnapshotFromLogLine(parts);
                if (data != null && data.Success)
                {
                    ApplyMovingPsaDataSnapshotToUi(data, GetMovingPsaNamedValue(parts, "Event"));
                }

                AppendMovingPsaLog(
                    GetMovingPsaNamedValue(parts, "Event"),
                    GetMovingPsaNamedValue(parts, "Status"),
                    GetMovingPsaNamedValue(parts, "Code"),
                    GetMovingPsaNamedValue(parts, "Text"),
                    timing,
                    0,
                    data);
                return;
            }
        }

        private MovingPsaTiming ParseMovingPsaPushTiming(string[] parts)
        {
            MovingPsaTiming timing = BuildMovingPsaTimingFromPreferences();
            if (parts.Length > 1) timing.SwingTimeSec = ParseMovingPsaInt(parts[1], timing.SwingTimeSec);
            if (parts.Length > 2) timing.VentTimeSec = ParseMovingPsaInt(parts[2], timing.VentTimeSec);
            if (parts.Length > 3) timing.VentDelayTimeSec = ParseMovingPsaInt(parts[3], timing.VentDelayTimeSec);
            if (parts.Length > 4) timing.EqTimeSec = ParseMovingPsaInt(parts[4], timing.EqTimeSec);
            if (parts.Length > 5) timing.SwingDelayTimeSec = ParseMovingPsaInt(parts[5], timing.SwingDelayTimeSec);
            timing.O2Ppm = 0;
            timing.Normalize();
            return timing;
        }

        private MovingPsaTiming ParseMovingPsaNamedTiming(string[] parts)
        {
            MovingPsaTiming timing = BuildMovingPsaTimingFromPreferences();
            timing.SwingTimeSec = GetMovingPsaNamedInt(parts, "Swing", timing.SwingTimeSec);
            timing.VentTimeSec = GetMovingPsaNamedInt(parts, "Vent", timing.VentTimeSec);
            timing.VentDelayTimeSec = GetMovingPsaNamedInt(parts, "VentDelay", timing.VentDelayTimeSec);
            timing.EqTimeSec = GetMovingPsaNamedInt(parts, "EQ", timing.EqTimeSec);
            timing.SwingDelayTimeSec = GetMovingPsaNamedInt(parts, "SwingDelay", timing.SwingDelayTimeSec);
            timing.O2Ppm = 0;
            timing.Normalize();
            return timing;
        }

        private PsaExternalDataSnapshot BuildMovingPsaDataSnapshotFromLogLine(string[] parts)
        {
            int statusWord = GetMovingPsaNamedInt(parts, "StatusWord", 0);
            bool auto = GetMovingPsaNamedBool(parts, "Auto", (statusWord & (1 << 1)) != 0);
            bool standby = GetMovingPsaNamedBool(parts, "Standby", (statusWord & (1 << 5)) != 0);
            bool reflowCtrl = GetMovingPsaNamedBool(parts, "ReflowCtrl", (statusWord & (1 << 6)) != 0);
            string mode = auto ? "AUTO" : (standby ? "STANDBY" : (reflowCtrl ? "REFLOW" : string.Empty));

            return PsaExternalDataSnapshot.Ok(
                mode,
                string.Empty,
                DateTime.Now,
                GetMovingPsaNamedDouble(parts, "N2Pv", 0.0),
                GetMovingPsaNamedDouble(parts, "N2Sv", 0.0),
                GetMovingPsaNamedDouble(parts, "Real", 0.0),
                GetMovingPsaNamedDouble(parts, "N2Press", 0.0),
                GetMovingPsaNamedDouble(parts, "AirPress", 0.0),
                GetMovingPsaNamedDouble(parts, "N2Flow", 0.0),
                GetMovingPsaNamedDouble(parts, "SwingSv", 0.0),
                GetMovingPsaNamedDouble(parts, "SwingPv", 0.0),
                GetMovingPsaNamedInt(parts, "SolValve", 0),
                statusWord,
                auto,
                standby,
                reflowCtrl,
                TimeSpan.Zero);
        }

        private static int ParseMovingPsaInt(string text, int defaultValue)
        {
            int value;
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) ? value : defaultValue;
        }

        private static int GetMovingPsaNamedInt(string[] parts, string key, int defaultValue)
        {
            string text = GetMovingPsaNamedValue(parts, key);
            int value;
            if (!string.IsNullOrWhiteSpace(text) && text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                if (int.TryParse(text.Substring(2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out value))
                {
                    return value;
                }
            }
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) ? value : defaultValue;
        }

        private static double GetMovingPsaNamedDouble(string[] parts, string key, double defaultValue)
        {
            string text = GetMovingPsaNamedValue(parts, key);
            double value;
            return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ? value : defaultValue;
        }

        private static bool GetMovingPsaNamedBool(string[] parts, string key, bool defaultValue)
        {
            string text = GetMovingPsaNamedValue(parts, key);
            if (string.IsNullOrWhiteSpace(text)) return defaultValue;
            if (string.Equals(text, "1", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "true", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "on", StringComparison.OrdinalIgnoreCase)) return true;
            if (string.Equals(text, "0", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "false", StringComparison.OrdinalIgnoreCase) || string.Equals(text, "off", StringComparison.OrdinalIgnoreCase)) return false;
            return defaultValue;
        }

        private static string GetMovingPsaNamedValue(string[] parts, string key)
        {
            if (parts == null || string.IsNullOrWhiteSpace(key)) return string.Empty;
            string prefix = key + "=";
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i] ?? string.Empty;
                if (part.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    return part.Substring(prefix.Length);
                }
            }
            return string.Empty;
        }

        private void StartMovingPsaStatusRefreshTimer()
        {
            try
            {
                StopMovingPsaStatusRefreshTimer();

                if (!PREF2.Get.UseMovingPSA)
                {
                    return;
                }

                ResetMovingPsaNextPeriodicLogTime();
                _movingPsaStatusRefreshTimer = new System.Windows.Forms.Timer();
                _movingPsaStatusRefreshTimer.Interval = MovingPsaStatusRefreshIntervalMs;
                _movingPsaStatusRefreshTimer.Tick += MovingPsaStatusRefreshTimer_Tick;
                _movingPsaStatusRefreshTimer.Start();
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void StopMovingPsaStatusRefreshTimer()
        {
            if (_movingPsaStatusRefreshTimer != null)
            {
                _movingPsaStatusRefreshTimer.Stop();
                _movingPsaStatusRefreshTimer.Tick -= MovingPsaStatusRefreshTimer_Tick;
                _movingPsaStatusRefreshTimer.Dispose();
                _movingPsaStatusRefreshTimer = null;
            }
            _movingPsaNextPeriodicLogUtc = DateTime.MaxValue;
        }

        private int GetMovingPsaPeriodicLogIntervalSec()
        {
            int intervalSec = PREF2.Get.MovingPSALogSaveIntervalSec <= 0 ? 60 : PREF2.Get.MovingPSALogSaveIntervalSec;
            return Math.Min(3600, Math.Max(1, intervalSec));
        }

        private void ResetMovingPsaNextPeriodicLogTime()
        {
            _movingPsaNextPeriodicLogUtc = PREF2.Get.MovingPSAUsePeriodicLog
                ? DateTime.UtcNow.AddSeconds(GetMovingPsaPeriodicLogIntervalSec())
                : DateTime.MaxValue;
        }

        private bool IsMovingPsaPeriodicLogDue()
        {
            if (!PREF2.Get.MovingPSAUsePeriodicLog)
            {
                _movingPsaNextPeriodicLogUtc = DateTime.MaxValue;
                return false;
            }

            DateTime now = DateTime.UtcNow;
            if (_movingPsaNextPeriodicLogUtc == DateTime.MaxValue)
            {
                _movingPsaNextPeriodicLogUtc = now.AddSeconds(GetMovingPsaPeriodicLogIntervalSec());
                return false;
            }
            if (now < _movingPsaNextPeriodicLogUtc)
            {
                return false;
            }

            _movingPsaNextPeriodicLogUtc = now.AddSeconds(GetMovingPsaPeriodicLogIntervalSec());
            return true;
        }

        private void MovingPsaStatusRefreshTimer_Tick(object sender, EventArgs e)
        {
            if (Interlocked.Exchange(ref _movingPsaStatusRefreshBusy, 1) == 1)
            {
                return;
            }

            Task.Run(delegate
            {
                bool writePeriodicLog = false;
                try
                {
                    writePeriodicLog = IsMovingPsaPeriodicLogDue();
                    string trigger = writePeriodicLog ? "Periodic Status" : "Status Refresh";
                    PsaExternalDataSnapshot data = ReadMovingPsaCurrentDataByPreferredRoute(trigger);
                    if (data != null && data.Success)
                    {
                        ApplyMovingPsaDataSnapshotToUi(data, trigger);
                        if (writePeriodicLog)
                        {
                            AppendMovingPsaLog("Periodic Status", "OK", data.Code, data.Message, BuildMovingPsaTimingFromPreferences(), (long)data.Elapsed.TotalMilliseconds, data);
                        }
                    }
                    else
                    {
                        string code = data == null ? "DATA_NULL" : data.Code;
                        string message = data == null ? "Moving PSA DATA returned null." : data.Message;
                        ApplyMovingPsaDisconnectedStatus(MovingPsaTextDisconnected, code, message);
                        if (writePeriodicLog)
                        {
                            AppendMovingPsaLog("Periodic Status", "FAIL", code, message, BuildMovingPsaTimingFromPreferences(), data == null ? 0 : (long)data.Elapsed.TotalMilliseconds, data);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debugs.Get.MMI.Error(ex);
                    ApplyMovingPsaDisconnectedStatus(MovingPsaTextDisconnected, ex.GetType().Name, ex.Message);
                    if (writePeriodicLog)
                    {
                        AppendMovingPsaLog("Periodic Status", "FAIL", ex.GetType().Name, ex.Message, BuildMovingPsaTimingFromPreferences(), 0);
                    }
                }
                finally
                {
                    Interlocked.Exchange(ref _movingPsaStatusRefreshBusy, 0);
                }
            });
        }

        private void AppendMovingPsaLog(string trigger, string status, string code, string message, MovingPsaTiming timing, long elapsedMs)
        {
            AppendMovingPsaLog(trigger, status, code, message, timing, elapsedMs, null);
        }

        private bool ShouldAppendMovingPsaLog(string trigger)
        {
            try
            {
                if (!PREF2.Get.UseMovingPSA || !PREF2.Get.MovingPSAUsePeriodicLog)
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

            // 통신 이벤트/Push/Command 로그는 남기지 않고, 설정된 로그 인터벌의 주기 상태만 기록합니다.
            return string.Equals(trigger, "Periodic Status", StringComparison.OrdinalIgnoreCase);
        }

        private void AppendMovingPsaLog(string trigger, string status, string code, string message, MovingPsaTiming timing, long elapsedMs, PsaExternalDataSnapshot data)
        {
            try
            {
                if (!ShouldAppendMovingPsaLog(trigger))
                {
                    return;
                }

                if (timing == null)
                {
                    timing = BuildMovingPsaTimingFromPreferences();
                }
                timing.Normalize();

                MovingPsaLogRecord record = new MovingPsaLogRecord();
                record.Time = DateTime.Now;
                record.Trigger = string.IsNullOrWhiteSpace(trigger) ? "(M)PSA" : trigger;
                record.Route = GetMovingPsaRouteTextForLog();
                string normalizedStatus = string.IsNullOrWhiteSpace(status) ? string.Empty : status;
                string normalizedCode = string.IsNullOrWhiteSpace(code) ? string.Empty : code;
                string normalizedMessage = string.IsNullOrWhiteSpace(message) ? string.Empty : message;
                record.SwingTimeSec = timing.SwingTimeSec;
                record.VentTimeSec = timing.VentTimeSec;
                record.VentDelayTimeSec = timing.VentDelayTimeSec;
                record.EqTimeSec = timing.EqTimeSec;
                record.SwingDelayTimeSec = timing.SwingDelayTimeSec;

                if (data != null && data.Success)
                {
                    record.N2PvPpm = data.N2PvPpm;
                    record.N2SvPpm = data.N2SvPpm;
                    // Real PPM / Swing SV / Swing PV는 Moving PSA 작업자 로그 출력 항목에서 제외합니다.
                    record.N2PressureBar = data.N2PressureBar;
                    record.AirPressureBar = data.AirPressureBar;
                    record.N2Flow = data.N2Flow;
                }

                _movingPsaLastStatus = normalizedStatus;
                _movingPsaLastCode = normalizedCode;
                _movingPsaLastMessage = normalizedMessage;

                lock (_movingPsaLogRecords)
                {
                    _movingPsaLogRecords.Add(record);
                }

                SaveMovingPsaLogRecordToFile(record);

                MovingPsa_RunOnUi(delegate
                {
                    if (_movingPsaLogView != null && !_movingPsaLogView.IsDisposed)
                    {
                        _movingPsaLogView.AddRecord(record);
                    }
                });
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private List<MovingPsaLogRecord> GetMovingPsaLogSnapshot()
        {
            lock (_movingPsaLogRecords)
            {
                return new List<MovingPsaLogRecord>(_movingPsaLogRecords);
            }
        }

        private void SaveMovingPsaLogRecordToFile(MovingPsaLogRecord r)
        {
            try
            {
                string dir = Path.Combine(Application.StartupPath, "Logs", "MovingPsa");
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                string path = Path.Combine(dir, r.Time.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "_MovingPsa.log");
                const string header = "Time\tSwing\tVent\tVent Delay\tEQ\tSwing Delay\tN2 PV\tN2 SV\tN2 Pressure\tAIR Pressure\tN2 Flow";
                const string unitHeader = "yyyy-MM-dd HH:mm:ss\tsec\tsec\tsec\tsec\tsec\tppm\tppm\tbar\tbar\tL/min";

                bool writeHeader = !System.IO.File.Exists(path);
                if (!writeHeader)
                {
                    try
                    {
                        using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
                        {
                            string firstLine = reader.ReadLine();
                            writeHeader = string.IsNullOrEmpty(firstLine) ||
                                          !string.Equals(firstLine, header, StringComparison.OrdinalIgnoreCase);
                        }
                    }
                    catch
                    {
                        writeHeader = true;
                    }
                }

                StringBuilder sb = new StringBuilder();
                if (writeHeader)
                {
                    sb.AppendLine(header);
                    sb.AppendLine(unitHeader);
                }

                AppendLogField(sb, r.Time.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
                AppendLogField(sb, r.SwingTimeSec.ToString(CultureInfo.InvariantCulture));
                AppendLogField(sb, r.VentTimeSec.ToString(CultureInfo.InvariantCulture));
                AppendLogField(sb, r.VentDelayTimeSec.ToString(CultureInfo.InvariantCulture));
                AppendLogField(sb, r.EqTimeSec.ToString(CultureInfo.InvariantCulture));
                AppendLogField(sb, r.SwingDelayTimeSec.ToString(CultureInfo.InvariantCulture));
                AppendLogField(sb, r.N2PvPpm.ToString("0.###", CultureInfo.InvariantCulture));
                AppendLogField(sb, r.N2SvPpm.ToString("0.###", CultureInfo.InvariantCulture));
                AppendLogField(sb, r.N2PressureBar.ToString("0.###", CultureInfo.InvariantCulture));
                AppendLogField(sb, r.AirPressureBar.ToString("0.###", CultureInfo.InvariantCulture));
                sb.AppendLine(r.N2Flow.ToString("0.###", CultureInfo.InvariantCulture));

                System.IO.File.AppendAllText(path, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private static string EscapeLog(string value)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ");
        }

        private static void AppendLogField(StringBuilder sb, string value)
        {
            sb.Append(EscapeLog(value)).Append('\t');
        }

        private string GetMovingPsaRouteTextForLog()
        {
            int route = NormalizeExternalPsaTransferRoute(PREF2.Get.ExternalPSATransferRoute);
            if (route == 0) return "TCP";
            if (route == 1) return "COM";
            return "AUTO";
        }

        private string GetMovingPsaPortTextForLog()
        {
            int route = NormalizeExternalPsaTransferRoute(PREF2.Get.ExternalPSATransferRoute);
            if (route == 0)
            {
                return "127.0.0.1:" + (PREF2.Get.ExternalPSABridgeTcpPort <= 0 ? 28765 : PREF2.Get.ExternalPSABridgeTcpPort).ToString(CultureInfo.InvariantCulture);
            }

            string configuredCom = string.IsNullOrWhiteSpace(PREF2.Get.ExternalPSAPortName) ? string.Empty : PREF2.Get.ExternalPSAPortName.Trim();
            string availableCom = GetAvailableConfiguredMovingPsaPort(configuredCom);
            string comForLog = string.IsNullOrWhiteSpace(configuredCom)
                ? string.Empty
                : (string.IsNullOrWhiteSpace(availableCom) ? configuredCom + " (not available)" : configuredCom);
            if (route == 1)
            {
                return comForLog;
            }

            if (string.IsNullOrWhiteSpace(comForLog))
            {
                return "127.0.0.1:" + (PREF2.Get.ExternalPSABridgeTcpPort <= 0 ? 28765 : PREF2.Get.ExternalPSABridgeTcpPort).ToString(CultureInfo.InvariantCulture);
            }

            return "127.0.0.1:" + (PREF2.Get.ExternalPSABridgeTcpPort <= 0 ? 28765 : PREF2.Get.ExternalPSABridgeTcpPort).ToString(CultureInfo.InvariantCulture) + " / " + comForLog;
        }

        private string BuildMovingPsaConnectionStatusText()
        {
            return _movingPsaCurrentStatusText;
        }

        private static string GetAvailableConfiguredMovingPsaPort(string configured)
        {
            if (string.IsNullOrWhiteSpace(configured))
            {
                return string.Empty;
            }

            try
            {
                string[] ports = SerialPort.GetPortNames();
                for (int i = 0; i < ports.Length; i++)
                {
                    if (string.Equals(ports[i], configured, StringComparison.OrdinalIgnoreCase))
                    {
                        return ports[i];
                    }
                }
            }
            catch
            {
            }

            return string.Empty;
        }

        private void MovingPsa_RunOnUi(Action action)
        {
            if (action == null)
            {
                return;
            }

            try
            {
                if (IsDisposed || !IsHandleCreated)
                {
                    return;
                }

                if (InvokeRequired)
                {
                    BeginInvoke(action);
                }
                else
                {
                    action();
                }
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }
    }
}
