using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MovingPsa.Model;

namespace MovingPsa.View
{
    public partial class MovingPsaMainView : Form
    {
        private MovingPsaTiming _timing;
        private List<MovingPsaEcoOption> _ecoOptions = new List<MovingPsaEcoOption>();
        private bool _loadingUi;
        private Timer _tankAnimationTimer;
        private MovingPsaWaitingForm _waitingForm;
        private readonly Func<string, string> _textProvider;
        private DateTime _tankAnimationBaseUtc = DateTime.UtcNow;
        private double _lastTankA = -1.0;
        private double _lastTankB = -1.0;

        public event EventHandler SettingsRequested;
        public event EventHandler LogRequested;
        public event EventHandler<MovingPsaSettingEventArgs> SendTestRequested;

        public MovingPsaMainView(MovingPsaTiming timing)
            : this(timing, null, null)
        {
        }

        public MovingPsaMainView(MovingPsaTiming timing, IList<MovingPsaEcoOption> ecoOptions)
            : this(timing, ecoOptions, null)
        {
        }

        public MovingPsaMainView(
            MovingPsaTiming timing,
            IList<MovingPsaEcoOption> ecoOptions,
            Func<string, string> textProvider)
        {
            _textProvider = textProvider;
            _timing = timing == null ? new MovingPsaTiming() : timing.Clone();
            _timing.Normalize();
            InitializeComponent();
            ApplyLanguage();
            TryLoadPsaTankImage();
            LoadEcoOptions(ecoOptions, _timing.EcoPsaIndex);
            LoadTimingToUi(_timing);
            SetValveState(0);
            StartTankAnimationTimer();
            SetStatus(MovingPsaStatus.Disconnected, T("MPSA_STATUS_DISCONNECTED", "(M)PSA [Disconnected]"));
        }

        private string T(string key, string fallback)
        {
            return MovingPsaText.Get(_textProvider, key, fallback);
        }

        private void ApplyLanguage()
        {
            MenuSettings.Text = T("MPSA_MENU_CONNECTION_SETTINGS", "Connection Settings");
            MenuLog.Text = T("MPSA_MENU_LOG", "Log");
            GrpTankValve.Text = T("MPSA_TANK_VALVE", "(M)PSA Tank Valve");
            GrpPsaSetup.Text = T("MPSA_SETUP", "(M)PSA Setup");
            LblSetTimeTitle.Text = T("MPSA_SET_TIME", "Set Time");
            LblSwingTime.Text = T("MPSA_SWING_TIME", "Swing Time");
            LblVentTime.Text = T("MPSA_VENT_TIME", "Vent Time");
            ChkAutoCalculateVentTime.Text = T("MPSA_AUTO_CALCULATE_VENT", "Calculate Vent Time automatically");
            LblVentDelay.Text = T("MPSA_VENT_DELAY_TIME", "Vent Delay Time");
            LblEq.Text = T("MPSA_EQ_TIME", "EQ Time");
            LblSwingDelay.Text = T("MPSA_SWING_DELAY_TIME", "Swing Delay Time");
            LblO2Ppm.Text = "O2 PPM";
            LblEcoPsa.Text = "Eco PSA";
            BtnReset.Text = T("OVEN_SETTING_DIALOG_TAB_PSA_SETTING_BUTTON_DEFAULT", "Reset");
            BtnSendTest.Text = T("BUTTON_OK", "OK");
            BtnClose.Text = T("BUTTON_CANCEL", "Cancel");
        }

        public void LoadEcoOptions(IList<MovingPsaEcoOption> ecoOptions, int selectedIndex)
        {
            // Moving PSA는 Built-in Eco 선택과 별도이며, 현재 현장 안정화 버전에서는 Eco/PPM 선택 UI를 사용하지 않습니다.
            _ecoOptions = new List<MovingPsaEcoOption>();
            if (CmbEcoPsa != null)
            {
                CmbEcoPsa.Items.Clear();
                CmbEcoPsa.SelectedIndex = -1;
            }
        }

        public void LoadTimingToUi(MovingPsaTiming timing)
        {
            _loadingUi = true;
            try
            {
                _timing = timing == null ? new MovingPsaTiming() : timing.Clone();
                _timing.Normalize();
                TxtSwingTime.Text = _timing.SwingTimeSec.ToString();
                TxtVentTime.Text = _timing.VentTimeSec.ToString();
                ChkAutoCalculateVentTime.Checked = _timing.AutoCalculateVentTime;
                TxtVentDelay.Text = _timing.VentDelayTimeSec.ToString();
                TxtEq.Text = _timing.EqTimeSec.ToString();
                TxtSwingDelay.Text = _timing.SwingDelayTimeSec.ToString();
                TxtO2Ppm.Text = "0";
                _tankAnimationBaseUtc = DateTime.UtcNow;
                UpdateVentTimeText();
                UpdateTankAnimation();
            }
            finally
            {
                _loadingUi = false;
            }
        }

        public MovingPsaTiming BuildTimingFromUi()
        {
            MovingPsaTiming timing = new MovingPsaTiming();
            timing.EcoPsaIndex = -1;
            timing.SwingTimeSec = ParseInt(TxtSwingTime.Text, _timing == null || _timing.SwingTimeSec <= 0 ? 65 : _timing.SwingTimeSec);
            timing.AutoCalculateVentTime = ChkAutoCalculateVentTime.Checked;
            timing.VentTimeSec = ParseInt(TxtVentTime.Text, _timing == null || _timing.VentTimeSec < 0 ? 59 : _timing.VentTimeSec);
            timing.VentDelayTimeSec = ParseInt(TxtVentDelay.Text, 0);
            timing.EqTimeSec = ParseInt(TxtEq.Text, 5);
            timing.SwingDelayTimeSec = ParseInt(TxtSwingDelay.Text, 1);
            timing.O2Ppm = 0;
            timing.Normalize();
            return timing;
        }

        private void TryLoadPsaTankImage()
        {
            try
            {
                // Reflow 본체의 embedded resource를 먼저 사용한다.
                // ProjectReference/Content 복사 정책이 바뀌어도 기존 Built-in PSA 이미지와 동일한 리소스를 유지하기 위함이다.
                System.Reflection.Assembly entry = System.Reflection.Assembly.GetEntryAssembly();
                if (entry != null)
                {
                    System.Type resourcesType = entry.GetType("TSM_Reflow.Properties.Resources");
                    if (resourcesType != null)
                    {
                        System.Reflection.PropertyInfo prop = resourcesType.GetProperty(
                            "PSATank",
                            System.Reflection.BindingFlags.Static |
                            System.Reflection.BindingFlags.Public |
                            System.Reflection.BindingFlags.NonPublic);

                        if (prop != null)
                        {
                            Image image = prop.GetValue(null, null) as Image;
                            if (image != null)
                            {
                                SetTankImage(image);
                                return;
                            }
                        }
                    }
                }

                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "PSATank.png");
                if (!File.Exists(path))
                {
                    path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "Resources", "PSATank.png");
                }

                if (File.Exists(path))
                {
                    SetTankImage(Image.FromFile(path));
                }
            }
            catch
            {
                // 이미지 로딩 실패 시에도 라벨/상태 마크는 유지한다.
            }
        }

        private void SetTankImage(Image image)
        {
            if (image == null)
            {
                return;
            }

            // PictureBox를 전면 컨트롤로 두면 라벨/밸브 마커를 덮을 수 있다.
            // 이미지는 Panel 배경으로 깔고, 마커와 라벨은 Panel의 자식 컨트롤로 위에 표시한다.
            PnlTankDrawing.BackgroundImage = image;
            PnlTankDrawing.BackgroundImageLayout = ImageLayout.None;

            if (PicTank != null)
            {
                PicTank.Visible = false;
                PicTank.Image = null;
                PicTank.SendToBack();
            }
        }

        private void SelectEcoComboByIndex(int ecoIndex)
        {
            if (CmbEcoPsa == null || CmbEcoPsa.Items.Count == 0)
            {
                return;
            }

            for (int i = 0; i < CmbEcoPsa.Items.Count; i++)
            {
                MovingPsaEcoOption option = CmbEcoPsa.Items[i] as MovingPsaEcoOption;
                if (option != null && option.Index == ecoIndex)
                {
                    CmbEcoPsa.SelectedIndex = i;
                    return;
                }
            }
        }

        private MovingPsaEcoOption GetSelectedEcoOption()
        {
            return CmbEcoPsa == null ? null : CmbEcoPsa.SelectedItem as MovingPsaEcoOption;
        }

        private void MenuSettings_Click(object sender, EventArgs e)
        {
            EventHandler handler = SettingsRequested;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void MenuLog_Click(object sender, EventArgs e)
        {
            EventHandler handler = LogRequested;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        private void CmbEcoPsa_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Eco/PPM UI는 사용하지 않습니다. Swing/Vent/EQ/SwingDelay는 화면 입력값 기준입니다.
        }

        private void BtnSendTest_Click(object sender, EventArgs e)
        {
            // 기존 "설정 전송" 버튼은 현장 안정화 후 "확인" 버튼으로 전환했습니다.
            // 확인을 누르는 즉시 Reflow 본체와 동일한 대기 화면을 먼저 표시하고,
            // 실제 Reflow 이벤트는 BeginInvoke로 한 박자 뒤에 실행합니다.
            MovingPsaTiming timing = BuildTimingFromUi();
            EventHandler<MovingPsaSettingEventArgs> handler = SendTestRequested;
            if (handler == null)
            {
                return;
            }

            SetBusy(true, T("MPSA_CHECKING_STATUS", "Checking (M)PSA status..."));
            MovingPsaSettingEventArgs args = new MovingPsaSettingEventArgs(timing);

            BeginInvoke(new MethodInvoker(delegate
            {
                try
                {
                    handler(this, args);
                }
                catch (Exception ex)
                {
                    SetBusy(false);
                    MessageBox.Show(this, ex.Message, "(M)PSA", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }));
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            MovingPsaTiming timing = new MovingPsaTiming();
            timing.EcoPsaIndex = -1;
            timing.SwingTimeSec = 65;
            timing.AutoCalculateVentTime = true;
            timing.VentTimeSec = 59;
            timing.VentDelayTimeSec = 0;
            timing.EqTimeSec = 5;
            timing.SwingDelayTimeSec = 1;
            timing.O2Ppm = 0;
            timing.Normalize();
            LoadTimingToUi(timing);
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TimingText_TextChanged(object sender, EventArgs e)
        {
            UpdateVentTimeText();
        }

        private void ChkAutoCalculateVentTime_CheckedChanged(object sender, EventArgs e)
        {
            UpdateVentTimeText();
        }

        private void UpdateVentTimeText()
        {
            bool autoCalculate = ChkAutoCalculateVentTime == null || ChkAutoCalculateVentTime.Checked;
            if (TxtVentTime != null)
            {
                TxtVentTime.ReadOnly = autoCalculate;
                TxtVentTime.BackColor = autoCalculate ? SystemColors.Control : SystemColors.Window;
            }

            if (autoCalculate)
            {
                int swing = ParseInt(TxtSwingTime.Text, 65);
                int ventDelay = ParseInt(TxtVentDelay.Text, 0);
                int eq = ParseInt(TxtEq.Text, 5);
                int swingDelay = ParseInt(TxtSwingDelay.Text, 1);
                int vent = swing - ventDelay - eq - swingDelay;
                if (vent < 0) vent = 0;
                TxtVentTime.Text = vent.ToString();
            }

            UpdateTankAnimation();
        }

        public void SetBusy(bool busy)
        {
            SetBusy(busy, null);
        }

        public void SetBusy(bool busy, string message)
        {
            BtnSendTest.Enabled = !busy;
            BtnReset.Enabled = !busy;
            BtnClose.Enabled = !busy;
            MenuSettings.Enabled = !busy;
            MenuLog.Enabled = !busy;
            UseWaitCursor = busy;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

            // 하단 ProgressBar 방식은 현장에서 진행 상태가 눈에 덜 띄어 사용하지 않습니다.
            // 대신 Reflow 본체의 대기 화면과 동일한 중앙 대기 창을 먼저 표시합니다.
            ProgressConnecting.Visible = false;

            if (busy)
            {
                string waitMessage = string.IsNullOrWhiteSpace(message)
                    ? T("MPSA_PROCESSING", "(M)PSA is processing...")
                    : message;
                SetStatus(MovingPsaStatus.Connecting, T("MPSA_STATUS_CONNECTING", "(M)PSA [Connecting...]"));
                ShowWaitingForm(waitMessage);
                LblStatus.Refresh();
            }
            else
            {
                CloseWaitingForm();
            }
        }

        private void ShowWaitingForm(string message)
        {
            if (_waitingForm == null || _waitingForm.IsDisposed)
            {
                _waitingForm = new MovingPsaWaitingForm(message, _textProvider);
            }
            else
            {
                _waitingForm.UpdateMessage(message);
            }

            _waitingForm.ShowFor(this);
        }

        private void CloseWaitingForm()
        {
            if (_waitingForm == null)
            {
                return;
            }

            try
            {
                if (!_waitingForm.IsDisposed)
                {
                    _waitingForm.Close();
                    _waitingForm.Dispose();
                }
            }
            catch
            {
            }
            finally
            {
                _waitingForm = null;
            }
        }

        public void SetStatus(MovingPsaStatus status, string message)
        {
            if (status == MovingPsaStatus.Connected)
            {
                LblStatus.BackColor = Color.LightSkyBlue;
            }
            else if (status == MovingPsaStatus.Connecting)
            {
                LblStatus.BackColor = Color.FromArgb(185, 205, 225);
            }
            else
            {
                LblStatus.BackColor = Color.FromArgb(215, 215, 215);
            }
            if (string.IsNullOrWhiteSpace(message))
            {
                message = status == MovingPsaStatus.Connected ? "(M)PSA [Connected]" : "(M)PSA [Disconnected]";
            }
            LblStatus.Text = NormalizeStatusText(message);
        }

        private static string NormalizeStatusText(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return "(M)PSA [Disconnected]";
            }

            string text = message.Trim();
            if (text.StartsWith("(M)PSA", StringComparison.OrdinalIgnoreCase))
            {
                return text;
            }

            if (text.StartsWith("MPSA ", StringComparison.OrdinalIgnoreCase))
            {
                string mode = text.Substring(5).Trim();
                mode = mode.Replace(" / ", "/").Replace("....", "...");
                return "(M)PSA [" + mode + "]";
            }

            if (string.Equals(text, "Moving PSA", StringComparison.OrdinalIgnoreCase))
            {
                return "(M)PSA";
            }

            if (text.StartsWith("Moving PSA ", StringComparison.OrdinalIgnoreCase))
            {
                return "(M)PSA " + text.Substring("Moving PSA ".Length);
            }

            return text;
        }

        public void SetValveState(int valveState)
        {
            SetValveMark(MarkV12, LblV12, (valveState & (1 << 12)) != 0);
            SetValveMark(MarkV34, LblV34, (valveState & (1 << 14)) != 0);
            SetValveMark(MarkV5, LblV5, (valveState & (1 << 8)) != 0);
            SetValveMark(MarkV6, LblV6, (valveState & (1 << 9)) != 0);
            SetValveMark(MarkV78, LblV78, (valveState & (1 << 10)) != 0);
            SetValveMark(MarkV910, LblV910, (valveState & (1 << 2)) != 0);
            SetValveMark(MarkV1112, LblV1112, (valveState & (1 << 4)) != 0);
            SetValveMark(MarkV1314, LblV1314, (valveState & (1 << 6)) != 0);
        }

        private static void SetValveMark(Label mark, Label text, bool on)
        {
            if (mark != null)
            {
                mark.BackColor = on ? Color.LimeGreen : Color.DarkSlateGray;
            }
            if (text != null)
            {
                text.ForeColor = on ? Color.Green : Color.Black;
            }
        }


        private void StartTankAnimationTimer()
        {
            if (_tankAnimationTimer != null)
            {
                return;
            }

            _tankAnimationTimer = new Timer();
            _tankAnimationTimer.Interval = 500;
            _tankAnimationTimer.Tick += delegate { UpdateTankAnimation(); };
            _tankAnimationTimer.Start();
            UpdateTankAnimation();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CloseWaitingForm();

            if (_tankAnimationTimer != null)
            {
                _tankAnimationTimer.Stop();
                _tankAnimationTimer.Dispose();
                _tankAnimationTimer = null;
            }
            base.OnFormClosed(e);
        }

        private void UpdateTankAnimation()
        {
            int swing = ParseInt(TxtSwingTime == null ? null : TxtSwingTime.Text, 65);
            if (swing <= 0) swing = 65;

            double elapsed = (DateTime.UtcNow - _tankAnimationBaseUtc).TotalSeconds;
            double phase = (elapsed % swing) / swing;
            bool aCharging = ((int)(elapsed / swing) % 2) == 0;

            double a = aCharging ? phase : 1.0 - phase;
            double b = aCharging ? 1.0 - phase : phase;
            SetTankFillRatios(a, b);
        }

        public void SetTankFillRatios(double aRatio, double bRatio)
        {
            SetTankFillPanel(PnlTankAFill, aRatio, 44, 82, 19, 72);
            SetTankFillPanel(PnlTankBFill, bRatio, 252, 82, 19, 72);
        }

        private static void SetTankFillPanel(Panel panel, double ratio, int x, int y, int width, int height)
        {
            if (panel == null) return;
            if (double.IsNaN(ratio) || double.IsInfinity(ratio)) ratio = 0.0;
            if (ratio < 0.0) ratio = 0.0;
            if (ratio > 1.0) ratio = 1.0;

            int fillHeight = Math.Max(1, (int)Math.Round(height * ratio, MidpointRounding.AwayFromZero));
            Rectangle bounds = new Rectangle(x, y + (height - fillHeight), width, fillHeight);
            if (panel.Bounds != bounds)
            {
                panel.Bounds = bounds;
            }
            panel.Visible = true;
        }

        private static int ParseInt(string text, int defaultValue)
        {
            int value;
            if (!int.TryParse(text, out value)) return defaultValue;
            return value;
        }
    }
}
