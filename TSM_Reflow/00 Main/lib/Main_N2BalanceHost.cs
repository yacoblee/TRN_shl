using N2Balance;// 261020 lkb TRN N2 발란스 적용
using N2Balance.UI; // 261020 lkb TRN N2 발란스 적용

using System;
using System.Windows.Forms;
using System.Globalization;
using System.Threading;

using TsmReference;


namespace TSM_Reflow
{
    // 261020 lkb TRN N2 발란스 적용
    public partial class Main : IN2BalanceHost
    {
        // 261020 lkb TRN N2 발란스 적용
        // 기존 EcoScience 산소분석기의 측정값 사용 (ppm)
        public decimal O2Concentration
        {
            get
            {
                if (_o2Analyzer == null)
                    return 0m;

                return Convert.ToDecimal(_o2Analyzer.O2Concentration);
            }
        }

        // 261020 lkb TRN N2 발란스 적용
        // 기존 TRN에서 kPa로 환산하여 저장한 압력값
        public int N2Pressure
        {
            get { return PV.Get.N2Pressure; }
        }

        // 261020 lkb TRN N2 발란스 적용
        // 기존 TRN은 유량 SV도 PV.Get에 저장한다.
        // 단위는 PLC Raw이며 화면에서 /40 처리한다.
        public int FrontZoneFlowRateSv
        {
            get { return PV.Get.FrontZoneFlowRateSv; }
        }

        public int ExitZoneFlowRateSv
        {
            get { return PV.Get.ExitZoneFlowRateSv; }
        }

        // 261020 lkb TRN N2 발란스 적용
        // 유량 PV: PLC Raw
        public int FrontZoneFlowRatePv
        {
            get { return PV.Get.FrontZoneFlowRatePv; }
        }

        public int ExitZoneFlowRatePv
        {
            get { return PV.Get.ExitZoneFlowRatePv; }
        }

        // 261020 lkb TRN N2 발란스 적용
        // D3620 솔밸브 상태: 기존 PLC 수신값
        public int O2AnalyzerSolValveState
        {
            get { return PV.Get.O2AnalyzerSolValveState; }
        }

        // 261020 lkb TRN N2 발란스 적용
        // 유량 SV 입력값은 N2Balance 화면에서 이미 40배 환산된 Raw 값
        public void WriteFlowRateSv(
            int frontSvRaw,
            int exitSvRaw,
            bool writeFront,
            bool writeExit)
        {
            if (_plcPort == null)
                return;

            var plc = new System.Collections.Generic.Dictionary<DM, string>();

            if (writeFront)
                plc.Add(DM.D3610_FrontZoneFlowRateSv, frontSvRaw.ToHex());

            if (writeExit)
                plc.Add(DM.D3611_ExitZoneFlowRateSv, exitSvRaw.ToHex());

            if (plc.Count > 0)
                _plcPort.Write(plc);
        }

        // 261020 lkb TRN N2 발란스 적용
        // O2 Analyzer Sol Valve 제어
        // D3620.00 Front Zone
        // D3620.01 Exit Zone
        // D3620.02 Reflow
        // D3620.03 Supply (신규 공급순도 솔밸브)
        // D3620.15 SMC 유량컨트롤러 활성화
        public void WriteSolValveState(int solValveState)
        {
            if (_plcPort == null)
                return;

            int current = PV.Get.O2AnalyzerSolValveState;

            // 261020 lkb TRN N2 발란스 적용
            // 기존 비트 4~14 유지, 비트 0~3만 변경
            int value = (current & ~0x000F)
                      | (solValveState & 0x000F);

            // 261020 lkb TRN N2 발란스 적용
            // 신규 옵션 사용 시 SMC 활성화 비트 유지
            if (PREF2.Get.UseN2BalanceMode)
                value = value.SetBit(15);

            _plcPort.Write(
                DM.D3620_O2AnalyzerSolValveState,
                value.ToHex());
        }


        // 261020 lkb TRN N2 발란스 적용
        // D36.13 N2 공급 ON/OFF 제어
        public void WriteN2Supply(bool isOn)
        {
            if (_plcPort == null)
                return;

            int d36 = D36_Switch;
            int bit = (int)REF.D36.B13_AIR_POW_SWITCH;

            if (isOn)
                d36 = d36.SetBit(bit);
            else
                d36 = d36.ResetBit(bit);

            _plcPort.Write(DM.D36PowerSwitches, d36.ToHex());
        }

        // 261020 lkb TRN N2 발란스 적용
        // D36.13 현재 N2 공급 상태 확인
        public bool IsN2SupplyOn
        {
            get
            {
                int bit = (int)REF.D36.B13_AIR_POW_SWITCH;

                return (D36_Switch & (1 << bit)) != 0;
            }
        }

        // 261020 lkb TRN N2 발란스 적용
        // 비밀번호 확인 - 기존 PREF2 설정값 사용
        public bool VerifyN2BalancePassword(string password)
        {
            return !string.IsNullOrEmpty(password)
                && password == PREF2.Get.N2BaalnaceModePassword;
        }

        // 261020 lkb TRN N2 발란스 적용
        // 비밀번호 변경 및 설정 저장
        public bool ChangeN2BalancePassword(string oldPassword, string newPassword)
        {
            if (!VerifyN2BalancePassword(oldPassword))
                return false;

            if (string.IsNullOrWhiteSpace(newPassword))
                return false;

            PREF2.Get.N2BaalnaceModePassword = newPassword;
            PREF2.Set();

            return true;
        }

        // 261020 lkb TRN N2 발란스 적용
        // N2 Balance 로그 저장 주기, 기본 10초
        public int N2BalanceDataLogIntervalMs
        {
            get
            {
                int value = PREF2.Get.N2BalanceDataLogIntervalMs;
                return value > 0 ? value : 10000;
            }
        }

        public void WriteN2BalanceDataLogIntervalMs(int intervalMs)
        {
            // 261020 lkb TRN N2 발란스 적용
            PREF2.Get.N2BalanceDataLogIntervalMs =
                intervalMs > 0 ? intervalMs : 10000;

            PREF2.Set();
        }

        // 261020 lkb TRN N2 발란스 적용
        // O2 Analyzer 측정 위치 전환 후 대기시간, 기본 20초
        public int O2AnalyzerWaitingTimeMs
        {
            get
            {
                int value = PREF2.Get.O2AnalyzerWaitingTimeMs;
                return value > 0 ? value : 20000;
            }
        }

        public void WriteO2AnalyzerWaitingTimeMs(int waitingTimeMs)
        {
            // 261020 lkb TRN N2 발란스 적용
            PREF2.Get.O2AnalyzerWaitingTimeMs =
                waitingTimeMs > 0 ? waitingTimeMs : 20000;

            PREF2.Set();
        }

        // 261020 lkb TRN N2 발란스 적용
        // N2 Balance CSV 데이터 저장
        private readonly object _n2BalanceLogLock = new object();

        public void WriteN2BalanceDataLog(string csvLine)
        {
            if (string.IsNullOrEmpty(csvLine))
                return;

            try
            {
                string directory = System.IO.Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "N2Balance");

                string filePath = System.IO.Path.Combine(
                    directory,
                    DateTime.Now.ToString("yyyyMMdd") + "_N2Balance.csv");

                // 261020 lkb TRN N2 발란스 적용
                // 타이머 및 사용자 조작에서 동시 기록되는 상황 방지
                lock (_n2BalanceLogLock)
                {
                    System.IO.Directory.CreateDirectory(directory);

                    bool writeHeader =
                        !System.IO.File.Exists(filePath) ||
                        new System.IO.FileInfo(filePath).Length == 0;

                    using (var writer = new System.IO.StreamWriter(
                        filePath, true, new System.Text.UTF8Encoding(true)))
                    {
                        if (writeHeader)
                        {
                            writer.WriteLine(
                                N2Balance.Utils.N2BalanceDataLogFormat.Header);
                        }

                        writer.WriteLine(csvLine);
                    }
                }
            }
            catch (Exception ex)
            {
                // 261020 lkb TRN N2 발란스 적용
                // 데이터 로그 오류로 설비 제어가 중단되지 않도록 예외 기록
                Debugs.Get.MMI.Error(ex);
            }
        }

        // 261020 lkb TRN N2 발란스 적용
        // Main에서 상시 N2 Balance 로그 기록
        private System.Threading.Timer _n2BalanceRealtimeLogTimer;
        private readonly object _n2BalanceRealtimeLogSync = new object();
        private int _n2BalanceRealtimeLogStopping = 0;
        private int _n2BalanceRealtimeLogRunning = 0;

        // 로그 시작
        private void StartN2BalanceRealtimeLog()
        {
            if (!PREF2.Get.UseN2BalanceMode)
                return;

            lock (_n2BalanceRealtimeLogSync)
            {
                if (_n2BalanceRealtimeLogTimer != null)
                    return;

                Interlocked.Exchange(ref _n2BalanceRealtimeLogStopping, 0);

                _n2BalanceRealtimeLogTimer = new System.Threading.Timer(
                    N2BalanceRealtimeLogCallback,
                    null,
                    1000,
                    Timeout.Infinite);

                this.FormClosed += Main_N2BalanceRealtimeLogFormClosed;
            }
        }

        // 로그 종료
        private void StopN2BalanceRealtimeLog()
        {
            Interlocked.Exchange(ref _n2BalanceRealtimeLogStopping, 1);

            lock (_n2BalanceRealtimeLogSync)
            {
                this.FormClosed -= Main_N2BalanceRealtimeLogFormClosed;

                if (_n2BalanceRealtimeLogTimer != null)
                {
                    _n2BalanceRealtimeLogTimer.Dispose();
                    _n2BalanceRealtimeLogTimer = null;
                }
            }
        }

        private void Main_N2BalanceRealtimeLogFormClosed(
            object sender, FormClosedEventArgs e)
        {
            StopN2BalanceRealtimeLog();
        }

        // 주기 로그 콜백
        private void N2BalanceRealtimeLogCallback(object state)
        {
            if (Interlocked.CompareExchange(
                ref _n2BalanceRealtimeLogRunning, 1, 0) != 0)
                return;

            try
            {
                if (Interlocked.CompareExchange(
                    ref _n2BalanceRealtimeLogStopping, 0, 0) != 0)
                    return;

                if (!PREF2.Get.UseN2BalanceMode)
                    return;

                string csvLine = BuildN2BalanceRealtimeLogCsvLine();

                if (Interlocked.CompareExchange(
                    ref _n2BalanceRealtimeLogStopping, 0, 0) == 0)
                {
                    WriteN2BalanceDataLog(csvLine);
                }
            }
            catch
            {
                // 로그 오류로 설비 운전 중단 방지
            }
            finally
            {
                Interlocked.Exchange(ref _n2BalanceRealtimeLogRunning, 0);

                int intervalMs = 10000;

                try
                {
                    intervalMs = N2BalanceDataLogIntervalMs;

                    if (intervalMs < 1000)
                        intervalMs = 1000;
                }
                catch
                {
                    intervalMs = 10000;
                }

                lock (_n2BalanceRealtimeLogSync)
                {
                    if (_n2BalanceRealtimeLogTimer != null &&
                        Interlocked.CompareExchange(
                            ref _n2BalanceRealtimeLogStopping, 0, 0) == 0)
                    {
                        _n2BalanceRealtimeLogTimer.Change(
                            intervalMs, Timeout.Infinite);
                    }
                }
            }
        }

        // CSV 데이터 생성
        private string BuildN2BalanceRealtimeLogCsvLine()
        {
            CultureInfo ci = CultureInfo.InvariantCulture;

            decimal frontSv =
                N2Balance.Utils.N2BalanceValueConverter
                    .FlowRawToDisplay(FrontZoneFlowRateSv);

            decimal frontPv =
                N2Balance.Utils.N2BalanceValueConverter
                    .FlowRawToDisplay(FrontZoneFlowRatePv);

            decimal exitSv =
                N2Balance.Utils.N2BalanceValueConverter
                    .FlowRawToDisplay(ExitZoneFlowRateSv);

            decimal exitPv =
                N2Balance.Utils.N2BalanceValueConverter
                    .FlowRawToDisplay(ExitZoneFlowRatePv);

            string o2Value = "";
            string o2Unit = "";

            // 산소분석기가 연결되어 있고 알람이 없을 때만 기록
            if (_o2Analyzer != null &&
                _o2Analyzer.IsConnected &&
                !_o2Analyzer.IsAlarm)
            {
                decimal o2 = O2Concentration;

                o2Value = o2.ToString(ci);
                o2Unit = "ppm";
            }

            return string.Join(",", new string[]
            {
        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", ci),
        IsN2SupplyOn ? "ON" : "OFF",
        N2Pressure.ToString(ci),
        frontSv.ToString(ci),
        frontPv.ToString(ci),
        exitSv.ToString(ci),
        exitPv.ToString(ci),
        GetN2BalanceLogPosition(O2AnalyzerSolValveState),
        o2Value,
        o2Unit
            });
        }

        // D3620 산소분석기 측정 위치 변환
        private string GetN2BalanceLogPosition(int d3620)
        {
            switch (d3620 & 0x000F)
            {
                case 1:
                    return "Front Zone";

                case 2:
                    return "Exit Zone";

                case 4:
                    return "Reflow";

                case 8:
                    return "Supply";

                case 0:
                    return "None";

                default:
                    return "Multiple";
            }
        }

        // 261020 lkb TRN N2 발란스 적용
        // 기존 Main 알림 기능을 N2Balance 인터페이스에 연결
        void IN2BalanceHost.Notice(string message)
        {
            Notice(message);
        }

        // 261020 lkb TRN N2 발란스 적용
        // D287 AIR SV - 기존 TRN의 Raw 값 저장 방식 검증 전
        public int AirO2ConcentrationSv
        {
            get
            {
                // 261021 lkb TRN N2 발란스 적용
                return PLC.Get[DM.D287_SV_AIR];
            }
        }

        // 261021 lkb TRN N2 발란스 적용
        // O2 SV 1 PPM에 해당하는 PLC Raw 값
        public int AirO2OnePpmRaw
        {
            get
            {
                return PREF.Get().OPT_UseFloatPointForN2 ? 10 : 1;
            }
        }

        // 261021 lkb TRN N2 발란스 적용
        // D287 원본 Raw 쓰기 및 D39.03 적용 요청
        public void WriteAirO2ConcentrationSv(int svRaw)
        {
            if (!PREF2.Get.UseN2BalanceMode)
                return;

            if (_plcPort == null || !_plcPort.IsInitialized)
                throw new InvalidOperationException(
                    "PLC communication is not initialized.");

            if (svRaw < 0 || svRaw > 65535)
                throw new ArgumentOutOfRangeException("svRaw");

            int d39 = PLC.Get[DM.D39_SettingChanged];

            d39 = d39.SetBit(REF.D39.B03_AIR_ACTIVATE_SWITCH);

            var plc = new System.Collections.Generic.Dictionary<DM, string>();

            plc.Add(DM.D287_SV_AIR, svRaw.ToHex());
            plc.Add(DM.D39_SettingChanged, d39.ToHex());

            _plcPort.Write(plc);
        }

        // 261021 lkb TRN N2 발란스 적용
        // N2 압력 하한 D3635 (Raw 2500 = 250.0 kPa)
        public int N2PressureLowerLimit
        {
            get
            {
                return PLC.Get[DM.D3635_N2PressureLowerLimit];
            }
        }

        // 261021 lkb TRN N2 발란스 적용
        // N2 압력 상한 D3636 (Raw 3500 = 350.0 kPa)
        public int N2PressureUpperLimit
        {
            get
            {
                return PLC.Get[DM.D3636_N2PressureUpperLimit];
            }
        }

        // 261021 lkb TRN N2 발란스 적용
        // N2 압력 상하한 설정 PLC 전송
        public void WriteN2PressureLimit(int lowerRaw, int upperRaw)
        {
            if (!PREF2.Get.UseN2BalanceMode)
                return;

            if (_plcPort == null || !_plcPort.IsInitialized)
                throw new InvalidOperationException(
                    "PLC communication is not initialized.");

            if (lowerRaw <= 0 || upperRaw <= lowerRaw ||
                upperRaw > 65535)
                throw new ArgumentOutOfRangeException(
                    "lowerRaw", "Invalid N2 pressure limits.");

            var plc = new System.Collections.Generic.Dictionary<DM, string>();

            plc.Add(
                DM.D3635_N2PressureLowerLimit,
                lowerRaw.ToHex());

            plc.Add(
                DM.D3636_N2PressureUpperLimit,
                upperRaw.ToHex());

            _plcPort.Write(plc);
        }

        // 261020 lkb TRN N2 발란스 적용
        // 화면 진입 시 PLC 압력 설정값 자동 변경 방지
        public void InitializeN2PressureLimit()
        {
            // 261020 lkb TRN N2 발란스 적용
            // TODO: PLC 설정값 읽기 기능 구현 후 초기화 처리
        }

        // 261020 lkb TRN N2 발란스 적용
        // N2 Balance 비밀번호 확인 후 조작 화면 실행
        private void OpenN2BalanceForm()
        {
            if (!PREF2.Get.UseN2BalanceMode)
                return;

            // 261020 lkb TRN N2 발란스 적용
            // 기존 TRN 언어 설정 사용
            string title = Langs.N2Balance;

            using (var passwordForm = new Form())
            {
                passwordForm.Text = title;
                passwordForm.StartPosition = FormStartPosition.CenterParent;
                passwordForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                passwordForm.MaximizeBox = false;
                passwordForm.MinimizeBox = false;
                passwordForm.ClientSize = new System.Drawing.Size(320, 120);

                // 261021 lkb TRN N2 발란스 적용
                // 비밀번호 입력 라벨 추가
                var passwordLabel = new Label();
                passwordLabel.Text = "Password";
                passwordLabel.Location = new System.Drawing.Point(20, 15);
                passwordLabel.Size = new System.Drawing.Size(280, 20);
                passwordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

                var passwordBox = new TextBox();
                passwordBox.Location = new System.Drawing.Point(20, 40);
                passwordBox.Size = new System.Drawing.Size(280, 25);
                passwordBox.UseSystemPasswordChar = true;

                var btnOk = new Button();
                btnOk.Text = Langs.BUTTON_OK;
                btnOk.Location = new System.Drawing.Point(125, 65);
                btnOk.DialogResult = DialogResult.OK;

                var btnCancel = new Button();
                btnCancel.Text = Langs.Cancel;
                btnCancel.Location = new System.Drawing.Point(215, 65);
                btnCancel.DialogResult = DialogResult.Cancel;

                passwordForm.Controls.Add(passwordLabel);
                passwordForm.Controls.Add(passwordBox);
                passwordForm.Controls.Add(btnOk);
                passwordForm.Controls.Add(btnCancel);
                passwordForm.AcceptButton = btnOk;
                passwordForm.CancelButton = btnCancel;

                if (passwordForm.ShowDialog(this) != DialogResult.OK)
                    return;

                // 261020 lkb TRN N2 발란스 적용
                // PREF2에 저장된 N2 Balance 비밀번호 확인
                if (!VerifyN2BalancePassword(passwordBox.Text))
                {
                    MessageBox.Show(
                        Langs.CurrentPasswordIncorrect,
                        title,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            // 261020 lkb TRN N2 발란스 적용
            // 기존 TRN 언어를 신규 화면에 반영
            using (var form = new N2Balance.UI.N2BalanceOperationForm(this))
            {
                form.StartPosition = FormStartPosition.CenterParent;
                form.Culture = PREF.Get().Language == LANGUAGE_TYPE_KOREAN
                    ? new System.Globalization.CultureInfo("ko-KR")
                    : new System.Globalization.CultureInfo("en-US");

                form.ShowDialog(this);
            }
        }

        // 261020 lkb TRN N2 발란스 적용
        // 신규 N2 Balance 옵션에 따른 메인 메뉴 생성 및 제거
        private void InitializeN2BalanceMenu()
        {
            if (uiMainMenuStrip == null)
                return;

            const string menuName = "tsiN2Balance";

            // 261020 lkb TRN N2 발란스 적용
            // 옵션 OFF 시 기존 메뉴 제거
            if (!PREF2.Get.UseN2BalanceMode)
            {
                ToolStripItem existing = uiMainMenuStrip.Items[menuName];

                if (existing != null)
                {
                    uiMainMenuStrip.Items.Remove(existing);
                    existing.Dispose();
                }

                return;
            }

            // 261020 lkb TRN N2 발란스 적용
            // 옵션 ON 시 중복 생성 방지
            if (uiMainMenuStrip.Items.ContainsKey(menuName))
                return;

            ToolStripMenuItem menu = new ToolStripMenuItem();

            menu.Name = menuName;
            menu.Text = "N2 Balance";
            menu.Click += N2BalanceMenu_Click;

            uiMainMenuStrip.Items.Add(menu);
        }

        // 261020 lkb TRN N2 발란스 적용
        // 메뉴 클릭 시 N2 Balance 팝업 실행
        private void N2BalanceMenu_Click(object sender, EventArgs e)
        {
            // 261023 jdh 매뉴얼 일때만 수정가능하게
            if (PV.Get.ReflowMode == REFLOW_MODE.MANUAL)
            {
                OpenN2BalanceForm();
            }
            else
            {
                MessageBox.Show(Langs.PleaseSwitchToManualMode);
            }
        }

        // 261020 lkb TRN N2 발란스 적용
        // 기존 EcoScience 산소분석기 COM 포트 설정 연결
        public string O2AnalyzerPortName
        {
            get
            {
                return _o2Analyzer == null
                    ? string.Empty
                    : _o2Analyzer.PortName;
            }
        }

        public bool IsO2AnalyzerConnected
        {
            get
            {
                return _o2Analyzer != null &&
                       _o2Analyzer.IsConnected;
            }
        }

        public string[] GetO2AnalyzerPortNames()
        {
            return System.IO.Ports.SerialPort.GetPortNames();
        }

        public void ChangeO2AnalyzerPort(string portName)
        {
            if (_o2Analyzer == null)
                throw new InvalidOperationException(
                    "O2 Analyzer is not initialized.");

            if (string.IsNullOrWhiteSpace(portName))
                throw new ArgumentException("Invalid COM port.");

            portName = portName.Trim();

            if (_o2Analyzer.PortName.Equals(
                portName, StringComparison.OrdinalIgnoreCase))
                return;

            // 261020 lkb TRN N2 발란스 적용
            // 기존 EcoScience 객체를 재사용한다.
            _o2Analyzer.Disconnect();
            _o2Analyzer.PortName = portName;
            _o2Analyzer.Save();

            // EcoScience의 1초 감시 타이머가 새 포트로 재접속
        }

        // 261020 lkb TRN N2 발란스 적용
        // Main ToolStrip 산소분석기 통신 상태 표시
        private ToolStripLabel _n2AnalyzerConnectionLabel;
        private EcoScience.Model.O2Analyzer _n2AnalyzerSubscribed;

        // 상태 표시 초기화
        private void InitializeN2AnalyzerConnectionStatus()
        {
            if (!PREF2.Get.UseN2BalanceMode)
                return;

            if (uiMainToolStrip == null)
                return;

            if (_n2AnalyzerConnectionLabel == null)
            {
                _n2AnalyzerConnectionLabel = new ToolStripLabel
                {
                    Name = "n2AnalyzerConnectionStatus",
                    Text = "O2 Analyzer : Disconnected",
                    ForeColor = System.Drawing.Color.White,
                    BackColor = System.Drawing.Color.Crimson,
                    Alignment = ToolStripItemAlignment.Left,
                    AutoSize = true,
                    Margin = new Padding(5, 0, 10, 0)
                };

                uiMainToolStrip.Items.Add(_n2AnalyzerConnectionLabel);
            }

            // 기존 EcoScience 객체 이벤트 연결
            if (_o2Analyzer != null &&
                !object.ReferenceEquals(_n2AnalyzerSubscribed, _o2Analyzer))
            {
                if (_n2AnalyzerSubscribed != null)
                {
                    _n2AnalyzerSubscribed.O2AnalyzerConnectStateChanged -=
                        N2Analyzer_ConnectStateChanged;
                }

                _n2AnalyzerSubscribed = _o2Analyzer;

                _n2AnalyzerSubscribed.O2AnalyzerConnectStateChanged +=
                    N2Analyzer_ConnectStateChanged;
            }

            UpdateN2AnalyzerConnectionStatus();
        }

        // 산소분석기 통신 상태 변경 이벤트
        private void N2Analyzer_ConnectStateChanged(
            object sender, EventArgs e)
        {
            UpdateN2AnalyzerConnectionStatus();
        }

        // ToolStrip 통신 상태 갱신
        private void UpdateN2AnalyzerConnectionStatus()
        {
            if (IsDisposed || Disposing)
                return;

            if (!IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(
                        UpdateN2AnalyzerConnectionStatus));
                }
                catch (InvalidOperationException)
                {
                    // Main 종료 중
                }

                return;
            }

            if (_n2AnalyzerConnectionLabel == null)
                return;

            bool connected =
                _o2Analyzer != null &&
                _o2Analyzer.IsConnected;

            _n2AnalyzerConnectionLabel.Text = connected
                ? "O2 Analyzer : Connected"
                : "O2 Analyzer : Disconnected";

            _n2AnalyzerConnectionLabel.ForeColor = System.Drawing.Color.White;
            _n2AnalyzerConnectionLabel.BackColor = connected
                ? System.Drawing.Color.Green
                : System.Drawing.Color.Crimson;
        }

        // Main 종료 시 이벤트 해제
        private void CloseN2AnalyzerConnectionStatus()
        {
            if (_n2AnalyzerSubscribed != null)
            {
                _n2AnalyzerSubscribed.O2AnalyzerConnectStateChanged -=
                    N2Analyzer_ConnectStateChanged;

                _n2AnalyzerSubscribed = null;
            }
        }
    }
}