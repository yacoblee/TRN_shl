using System;
using System.Drawing;
using System.Windows.Forms;

using N2Balance.Utils;

using System.Globalization;
using N2Balance.Languages;

//using TsmReference;

namespace N2Balance.UI
{
    /// <summary>
    /// N2 Balance 수동 조작 팝업.
    /// 
    /// 역할:
    /// 1. N2 공급 ON/OFF 상태 표시 및 Write 요청
    /// 2. N2 Pressure PV 표시
    /// 3. Front / Exit Flow Rate SV 입력 및 PV 표시
    /// 4. O2 Analyzer 측정 위치 선택 및 산소농도 표시
    /// 5. N2 Balance 데이터 로그 저장
    /// 6. 데이터 로그 화면 표시
    /// 7. 비밀번호 변경
    /// 
    /// 주의:
    /// PLC Write, 비밀번호 확인/변경, 데이터 로그 파일 저장은 직접 하지 않고
    /// IN2BalanceHost를 통해 Main에게 위임한다.
    /// </summary>
    public partial class N2BalanceOperationForm : Form
    {
        /// <summary>
        /// Reflow Main과 통신하기 위한 Host 인터페이스.
        /// Designer에서는 null 상태일 수 있으므로 readonly로 두지 않는다.
        /// </summary>
        private IN2BalanceHost _host;

        /// <summary>
        /// 화면 갱신용 Timer.
        /// WinForms Timer가 아니라 ThreadPool 기반 Timer를 사용한다.
        /// UI 갱신은 반드시 BeginInvoke로 UI Thread에서 처리한다.
        /// </summary>
        private System.Threading.Timer _refreshTimer;

        /// <summary>
        /// 데이터 로그 저장용 Timer.
        /// 화면 갱신 Timer와 분리한다.
        /// </summary>
        private System.Threading.Timer _dataLogTimer;

        /// <summary>
        /// 화면 갱신 중복 실행 방지.
        /// </summary>
        private bool _isRefreshing;

        /// <summary>
        /// 데이터 로그 중복 저장 방지.
        /// </summary>
        private bool _isWritingDataLog;

        /// <summary>
        /// 데이터 로그 저장 주기.
        /// 현재는 10초마다 저장.
        /// </summary>
        private int _dataLogIntervalMs = 10000;

        // <summary>
        /// Sol Valve 변경 후 산소농도 안정화 대기 시간.
        /// 단위는 millisecond이며 기본값은 20초이다.
        /// </summary>
        private int _o2AnalyzerWaitingTimeMs = 20000;

        /// <summary>
        /// Sol Valve 변경 후 산소농도 표시 대기 시작 시간.
        /// </summary>
        private DateTime _o2AnalyzerWaitingStartTime = DateTime.MinValue;

        /// <summary>
        /// Sol Valve 변경 후 산소농도 표시 대기 종료 시간.
        /// </summary>
        private DateTime _o2AnalyzerWaitingEndTime = DateTime.MinValue;

        /// <summary>
        /// 마지막으로 Apply 된 O2 Analyzer 위치.
        /// 같은 위치를 다시 Apply할 때 불필요한 Waiting을 방지하기 위해 사용한다.
        /// </summary>
        private string _lastAppliedO2AnalyzerPosition = string.Empty;

        /// <summary>
        /// 데이터 로그 사용 여부.
        /// 추후 메뉴에서 ON/OFF 기능을 추가할 수 있다.
        /// </summary>
        private bool _useDataLog = true;

        private decimal _lastO2Concentration = -1;
        private int _lastN2Pressure = -1;
        private int _lastFrontFlowRateSv = -1;
        private int _lastExitFlowRateSv = -1;
        private int _lastFrontFlowRatePv = -1;
        private int _lastExitFlowRatePv = -1;
        private int _lastO2AnalyzerSolValveState = -1;

        /// <summary>
        /// bool 기본값은 false라서 최초 상태 갱신 여부를 구분하기 어렵다.
        /// nullable bool을 사용해 최초 1회는 무조건 화면 갱신되도록 한다.
        /// </summary>
        private bool? _lastN2SupplyOn = null;

        private N2BalanceDataLogForm _dataLogForm;
        private N2BalanceSettingForm _settingForm;

        /// <summary>
        /// N2 OFF 시 O2 Analyzer 선택 상태를 임시 저장했다가
        /// N2 ON 시 복구하기 위한 변수.
        /// </summary>
        private bool _chkO2AnalyzerFrontZoneChecked;
        private bool _chkO2AnalyzerExitZoneChecked;
        private bool _chkO2AnalyzerReflowChecked;
        private bool _chkO2AnalyzerSupplyChecked;

        /// <summary>
        /// O2 SV 1 PPM 임시 고정 적용 상태.
        /// true이면 N2 Balance에서 D287_SV_AIR를 1 PPM으로 기록한 상태이다.
        /// </summary>
        private bool _isAirO2SvForcedTo1Ppm;
        /// <summary>
        /// O2 SV 1 PPM 임시 고정 전의 기존 D287_SV_AIR 값.
        /// 임시 고정 해제 또는 폼 종료 시 이 값으로 복귀한다.
        /// </summary>
        private int _backupAirO2Sv;


        /// <summary>
        /// Designer 전용 생성자.
        /// Visual Studio Designer는 매개변수 없는 생성자를 필요로 한다.
        /// 실제 운전에서는 사용하지 않는다.
        /// </summary>
        public N2BalanceOperationForm()
        {
            InitializeComponent();
            ApplyDesign();
            OnCultureChanged();
        }

        /// <summary>
        /// 실제 운전에서 사용하는 생성자.
        /// Main이 IN2BalanceHost를 구현하고 this를 넘겨준다.
        /// </summary>
        public N2BalanceOperationForm(IN2BalanceHost host)
        {
            InitializeComponent();

            if (host == null)
                throw new ArgumentNullException("host");

            _host = host;
            ApplyDesign();
            OnCultureChanged();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (_host == null)
                return;

            _host.InitializeN2PressureLimit();

            RefreshO2AnalyzerWaitingTime();

            InitializeDisplay();
            StartRefreshTimer();
            // 261020 lkb TRN N2 발란스 적용
            // 로그는 Main에서 상시 기록
            // StartDataLogTimer();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            RestoreAirO2SvIfForced();

            //ResetN2InnerPurity();

            MoveO2AnalyzerSolValveToReflowIfN2SupplyOn();

            FinishO2AnalyzerWaiting();

            // 261020 lkb TRN N2 발란스 적용
            // 로그는 Main에서 관리
            // StopDataLogTimer();
            StopRefreshTimer();
            CloseDataLogForm();
            CloseSettingForm();

            base.OnFormClosing(e);
        }

        private void CloseSettingForm()
        {
            if (_settingForm == null)
                return;

            try
            {
                if (!_settingForm.IsDisposed)
                {
                    _settingForm.FormClosed -= settingForm_FormClosed;
                    _settingForm.Close();
                    _settingForm.Dispose();
                }
            }
            catch
            {
            }
            finally
            {
                _settingForm = null;
            }
        }

        private void MoveO2AnalyzerSolValveToReflowIfN2SupplyOn()
        {
            if (_host == null)
                return;

            /*
             * UI 체크박스 상태가 아니라 실제 N2 Supply 출력 상태 기준으로 판단한다.
             * 사용자가 체크만 하고 Apply를 누르지 않은 상태에서 닫을 수도 있기 때문.
             */
            if (!_host.IsN2SupplyOn)
                return;

            int currentD3620 = _host.O2AnalyzerSolValveState;
            int newD3620 = currentD3620;

            /*
             * O2 Analyzer Sol Valve를 Reflow 위치로 변경.
             * bit0 = Front Zone
             * bit1 = Exit Zone
             * bit2 = Reflow
             * bit3 = Supply
             *
             * bit15 같은 옵션 비트는 건드리지 않고 유지한다.
             */
            newD3620 = ResetBit(newD3620, 0);
            newD3620 = ResetBit(newD3620, 1);
            newD3620 = SetBit(newD3620, 2);
            newD3620 = ResetBit(newD3620, 3);

            if (currentD3620 == newD3620)
                return;

            // 261020 lkb TRN N2 발란스 적용
            // Main에서 상시 로그 기록
            // WriteDataLogNow();

            _host.WriteSolValveState(newD3620);
        }

        private void CloseDataLogForm()
        {
            if (_dataLogForm == null)
                return;

            try
            {
                if (!_dataLogForm.IsDisposed)
                {
                    _dataLogForm.ForceClose();
                }
            }
            catch
            {
            }
            finally
            {
                _dataLogForm = null;
            }
        }

        private void InitializeDisplay()
        {
            RefreshAll();

            UpdateUiFrontExitFlowRateZone(chkN2In.Checked);
            UpdateUiO2AnalyzerSolValve(_host.O2AnalyzerSolValveState);
        }

        // =========================================================
        // 화면 갱신 Timer
        // =========================================================

        private void StartRefreshTimer()
        {
            if (_refreshTimer != null)
                return;

            _refreshTimer = new System.Threading.Timer(
                RefreshTimerCallback,
                null,
                0,
                500);
        }

        private void StopRefreshTimer()
        {
            var timer = _refreshTimer;
            _refreshTimer = null;

            if (timer != null)
                timer.Dispose();
        }

        private void RefreshTimerCallback(object state)
        {
            if (_host == null)
                return;

            if (_isRefreshing)
                return;

            _isRefreshing = true;

            try
            {
                if (IsDisposed || !IsHandleCreated)
                {
                    _isRefreshing = false;
                    return;
                }

                BeginInvoke(new Action(() =>
                {
                    try
                    {
                        if (!IsDisposed)
                            RefreshAll();
                    }
                    finally
                    {
                        _isRefreshing = false;
                    }
                }));
            }
            catch
            {
                _isRefreshing = false;
            }
        }

        private void RefreshAll()
        {
            RefreshO2AnalyzerWaitingStatus();

            RefreshN2Supply();
            RefreshN2Pressure();
            RefreshFlowRate();
            RefreshO2Analyzer();
            RefreshO2AnalyzerSolValveState();
        }

        /// <summary>
        /// O2 Analyzer Waiting 상태를 주기적으로 갱신한다.
        /// Waiting 중에는 시간 표시를 갱신하고,
        /// 완료되면 체크박스 잠금을 해제한다.
        /// </summary>
        private void RefreshO2AnalyzerWaitingStatus()
        {
            if (_o2AnalyzerWaitingEndTime == DateTime.MinValue)
                return;

            if (IsO2AnalyzerWaiting())
            {
                UpdateO2AnalyzerWaitingTimeDisplay();
                SetO2AnalyzerCheckBoxEnabled(false);
                return;
            }

            FinishO2AnalyzerWaiting();
        }

        private void RefreshN2Supply()
        {
            bool isOn = _host.IsN2SupplyOn;

            if (_lastN2SupplyOn.HasValue && _lastN2SupplyOn.Value == isOn)
                return;

            _lastN2SupplyOn = isOn;
            chkN2In.Checked = isOn;

            SetN2SupplyUiState(isOn);
            UpdateUiFrontExitFlowRateZone(isOn);
            UpdateUiO2AnalyzerSolValve(_host.O2AnalyzerSolValveState);
        }

        private void SetN2SupplyUiState(bool isOn)
        {
            chkFrontZoneFlowRate.Enabled = isOn;
            chkExitZoneFlowRate.Enabled = isOn;

            txtFrontZoneFlowRateSv.Enabled = isOn;
            txtExitZoneFlowRateSv.Enabled = isOn;

            SetO2AnalyzerCheckBoxEnabled(isOn && !IsO2AnalyzerWaiting());
        }

        /// <summary>
        /// 현재 화면에서 선택된 O2 Analyzer 위치명을 반환한다.
        /// </summary>
        private string GetSelectedO2AnalyzerPositionText()
        {
            if (chkO2AnalyzerSupply.Checked)
                return "Supply";

            if (chkO2AnalyzerFrontZone.Checked)
                return "Front Zone";

            if (chkO2AAnalyzerExitZone.Checked)
                return "Exit Zone";

            if (chkO2AnalyzerReflow.Checked)
                return "Reflow";

            return "None";
        }

        private void UpdateUiFrontExitFlowRateZone(bool enabled)
        {
            PanelStateChange(enabled, pnlN2Supply, pnlN2SupplyHeader);

            if (!enabled)
            {
                PanelStateChange(false, pnlFrontZoneFlowRate, pnlFrontZoneFlowRateHeader);
                PanelStateChange(false, pnlExitZoneFlowRate, pnlExitZoneFlowRateHeader);
                PanelStateChange(false, pnlN2Pressure, pnlN2PressureHeader);
                return;
            }

            PanelStateChange(chkFrontZoneFlowRate.Checked, pnlFrontZoneFlowRate, pnlFrontZoneFlowRateHeader);
            PanelStateChange(chkExitZoneFlowRate.Checked, pnlExitZoneFlowRate, pnlExitZoneFlowRateHeader);
            PanelStateChange(true, pnlN2Pressure, pnlN2PressureHeader);
        }

        // 261020 lkb TRN N2 발란스 적용
        // D3620.00~03 실제 PLC 상태에 따라 각 측정 위치 패널 표시
        // .00 Front, .01 Exit, .02 Reflow, .03 Supply
        private void UpdateUiO2AnalyzerSolValve(int o2AnalyzerSolValveState)
        {
            PanelStateChange(
                IsBitOn(o2AnalyzerSolValveState, 0),
                pnlO2AnalyzerFrontZone,
                pnlO2AnalyzerFrontZoneHeader);

            PanelStateChange(
                IsBitOn(o2AnalyzerSolValveState, 1),
                pnlO2AnalyzerExitZone,
                pnlO2AnalyzerExitZoneHeader);

            PanelStateChange(
                IsBitOn(o2AnalyzerSolValveState, 2),
                pnlO2AnalyzerReflow,
                pnlO2AnalyzerReflowHeader);

            PanelStateChange(
                IsBitOn(o2AnalyzerSolValveState, 3),
                pnlO2AnalyzerSupply,
                pnlO2AnalyzerSupplyHeader);
        }

        private void UpdateUiO2AnalyzerZoneByCheckBox()
        {
            /*
             * 아직 Apply 전이라 PLC D3620에는 반영되지 않았을 수 있으므로,
             * 사용자가 체크한 현재 화면 상태 기준으로 Header 색상을 갱신한다.
             */
            PanelStateChange(chkO2AnalyzerFrontZone.Checked, pnlO2AnalyzerFrontZone, pnlO2AnalyzerFrontZoneHeader);
            PanelStateChange(chkO2AAnalyzerExitZone.Checked, pnlO2AnalyzerExitZone, pnlO2AnalyzerExitZoneHeader);
            PanelStateChange(chkO2AnalyzerReflow.Checked, pnlO2AnalyzerReflow, pnlO2AnalyzerReflowHeader);
            PanelStateChange(chkO2AnalyzerSupply.Checked, pnlO2AnalyzerSupply, pnlO2AnalyzerSupplyHeader);
        }

        private void PanelStateChange(bool state, NamkangControls.CustomPanel pnl, NamkangControls.CustomPanel pnlHeader)
        {
            if (pnl == null || pnlHeader == null)
                return;

            Color borderColor;
            Color headerColor1;
            Color headerColor2;
            Color checkBoxBackColor;

            if (state)
            {
                borderColor = Color.Green;
                headerColor1 = Color.LimeGreen;
                headerColor2 = Color.LightGreen;
                checkBoxBackColor = Color.LimeGreen;
            }
            else
            {
                // 비활성 상태: 기존보다 연하게 조정
                borderColor = Color.DarkGray;
                headerColor1 = Color.FromArgb(205, 205, 205);
                headerColor2 = Color.FromArgb(225, 225, 225);
                checkBoxBackColor = Color.FromArgb(210, 210, 210);
            }

            pnl.BorderColor = borderColor;

            pnlHeader.BackColor = headerColor1;
            pnlHeader.BackColor2 = headerColor2;
            pnlHeader.BorderColor = borderColor;

            /*
             * Header 내부에 CheckBox가 Dock.Fill로 올라가 있으면
             * Header 배경색이 체크박스에 가려진다.
             * 따라서 Header 안의 CheckBox 배경색도 같이 바꿔준다.
             */
            ApplyHeaderCheckBoxColor(pnlHeader, checkBoxBackColor);

            pnl.Refresh();
            pnlHeader.Refresh();
        }

        private void ApplyHeaderCheckBoxColor(Control headerPanel, Color backColor)
        {
            if (headerPanel == null)
                return;

            foreach (Control control in headerPanel.Controls)
            {
                CheckBox checkBox = control as CheckBox;

                if (checkBox != null)
                {
                    checkBox.UseVisualStyleBackColor = false;
                    checkBox.BackColor = backColor;
                    checkBox.ForeColor = Color.Black;
                }

                if (control.HasChildren)
                {
                    ApplyHeaderCheckBoxColor(control, backColor);
                }
            }
        }

        private void RefreshN2Pressure()
        {
            int raw = _host.N2Pressure;

            if (_lastN2Pressure == raw)
                return;

            _lastN2Pressure = raw;

            // 261020 lkb TRN N2 발란스 적용
            // TRN PV.Get.N2Pressure는 이미 kPa 단위로 환산된 값이므로
            // 삼성무선의 Raw / 10 변환을 적용하지 않는다.
            lblN2Pressure.Text = raw.ToString("0");
        }

        private void RefreshFlowRate()
        {
            int frontSv = _host.FrontZoneFlowRateSv;
            int exitSv = _host.ExitZoneFlowRateSv;
            int frontPv = _host.FrontZoneFlowRatePv;
            int exitPv = _host.ExitZoneFlowRatePv;

            if (_lastFrontFlowRateSv != frontSv)
            {
                _lastFrontFlowRateSv = frontSv;
                txtFrontZoneFlowRateSv.Text = N2BalanceValueConverter
                    .FlowRawToDisplay(frontSv)
                    .ToString("0.##");
            }

            if (_lastExitFlowRateSv != exitSv)
            {
                _lastExitFlowRateSv = exitSv;
                txtExitZoneFlowRateSv.Text = N2BalanceValueConverter
                    .FlowRawToDisplay(exitSv)
                    .ToString("0.##");
            }

            if (_lastFrontFlowRatePv != frontPv)
            {
                _lastFrontFlowRatePv = frontPv;
                lblFrontZoneFlowRatePv.Text = N2BalanceValueConverter
                    .FlowRawToDisplay(frontPv)
                    .ToString("0.##");
            }

            if (_lastExitFlowRatePv != exitPv)
            {
                _lastExitFlowRatePv = exitPv;
                lblExitZoneFlowRatePv.Text = N2BalanceValueConverter
                    .FlowRawToDisplay(exitPv)
                    .ToString("0.##");
            }
        }

        private void RefreshO2Analyzer()
        {
            decimal o2 = _host.O2Concentration;

            if (_lastO2Concentration == o2)
                return;

            _lastO2Concentration = o2;

            UpdateO2AnalyzerDisplay();
        }

        // 261020 lkb TRN N2 발란스 적용
        // D3620.00~03 실제 PLC 솔밸브 상태를 화면에 반영
        private void RefreshO2AnalyzerSolValveState()
        {
            if (_host == null)
                return;

            int state = _host.O2AnalyzerSolValveState;

            if (_lastO2AnalyzerSolValveState == state)
                return;

            _lastO2AnalyzerSolValveState = state;

            // 261020 lkb TRN N2 발란스 적용
            // 삼성무선 Supply/Reflow 공용 처리 제거
            chkO2AnalyzerFrontZone.Checked = IsBitOn(state, 0);
            chkO2AAnalyzerExitZone.Checked = IsBitOn(state, 1);
            chkO2AnalyzerReflow.Checked = IsBitOn(state, 2);
            chkO2AnalyzerSupply.Checked = IsBitOn(state, 3);

            UpdateO2AnalyzerDisplay();
            UpdateUiO2AnalyzerSolValve(state);
        }

        private void UpdateO2AnalyzerDisplay()
        {
            if (_host == null)
                return;

            /*
             * ppm 표시는 체크박스 상태가 아니라
             * 실제 PLC에 적용된 D3620 Sol Valve 상태 기준으로 표시한다.
             *
             * 체크박스는 Apply 전 선택 예정 상태이고,
             * D3620은 실제 적용 상태이다.
             */
            int d3620 = _host.O2AnalyzerSolValveState;

            UpdateO2AnalyzerDisplayByState(d3620);
        }

        // 261020 lkb TRN N2 발란스 적용
        // 실제 D3620.00~03 상태를 기준으로 산소농도 표시
        private void UpdateO2AnalyzerDisplayByState(int d3620)
        {
            if (_host == null)
                return;

            decimal o2 = _host.O2Concentration;

            // 261020 lkb TRN N2 발란스 적용
            // 솔밸브 전환 후 안정화 대기시간 유지
            if (IsO2AnalyzerWaiting())
            {
                SetO2WaitingDisplay();
                return;
            }

            // 261020 lkb TRN N2 발란스 적용
            // Front / Exit / Reflow / Supply 각각 독립 비트 사용
            SetO2Display(
                IsBitOn(d3620, 0),
                lblO2AnalyzerFrontZone,
                lblO2AnalyzerFrontZoneUnit,
                o2);

            SetO2Display(
                IsBitOn(d3620, 1),
                lblO2AnalyzerExitZone,
                lblO2AnalyzerExitZoneUnit,
                o2);

            SetO2Display(
                IsBitOn(d3620, 2),
                lblO2AnalyzerReflow,
                lblO2AnalyzerReflowUnit,
                o2);

            SetO2Display(
                IsBitOn(d3620, 3),
                lblO2AnalyzerSupply,
                lblO2AnalyzerSupplyUnit,
                o2);
        }

        // 261020 lkb TRN N2 발란스 적용
        // O2 Analyzer Waiting 중 실제 D3620.00~03 측정 위치 표시
        private void SetO2WaitingDisplay()
        {
            if (_host == null)
                return;

            int d3620 = _host.O2AnalyzerSolValveState;

            SetO2WaitingDisplay(
                IsBitOn(d3620, 0),
                lblO2AnalyzerFrontZone,
                lblO2AnalyzerFrontZoneUnit);

            SetO2WaitingDisplay(
                IsBitOn(d3620, 1),
                lblO2AnalyzerExitZone,
                lblO2AnalyzerExitZoneUnit);

            SetO2WaitingDisplay(
                IsBitOn(d3620, 2),
                lblO2AnalyzerReflow,
                lblO2AnalyzerReflowUnit);

            SetO2WaitingDisplay(
                IsBitOn(d3620, 3),
                lblO2AnalyzerSupply,
                lblO2AnalyzerSupplyUnit);
        }

        private void SetO2WaitingDisplay(bool selected, Label valueLabel, Label unitLabel)
        {
            decimal o2 = _host.O2Concentration;

            if (!selected)
            {
                valueLabel.Text = "0";
                unitLabel.Text = "ppm";
                return;
            }

            valueLabel.Text = N2BalanceValueConverter.O2ToDisplayText(o2);
            unitLabel.Text = "Waiting";
        }

        private void SetO2Display(bool selected, Label valueLabel, Label unitLabel, decimal o2)
        {
            if (!selected)
            {
                valueLabel.Text = "0";
                unitLabel.Text = "ppm";
                return;
            }

            valueLabel.Text = N2BalanceValueConverter.O2ToDisplayText(o2);
            unitLabel.Text = N2BalanceValueConverter.O2ToDisplayUnit(o2);
        }

        // =========================================================
        // 데이터 로그 Timer
        // =========================================================

        private void StartDataLogTimer()
        {
            if (_dataLogTimer != null)
                return;

            RefreshDataLogInterval();

            _dataLogTimer = new System.Threading.Timer(
                DataLogTimerCallback,
                null,
                1000,
                _dataLogIntervalMs);
        }

        private void StopDataLogTimer()
        {
            var timer = _dataLogTimer;
            _dataLogTimer = null;

            if (timer != null)
                timer.Dispose();
        }

        private void DataLogTimerCallback(object state)
        {
            if (_host == null)
                return;

            if (!_useDataLog)
                return;

            if (_isWritingDataLog)
                return;

            _isWritingDataLog = true;

            try
            {
                string csvLine = BuildDataLogCsvLine();

                _host.WriteN2BalanceDataLog(csvLine);
            }
            catch
            {
                // 데이터 로그 실패가 운전 기능을 막으면 안 된다.
            }
            finally
            {
                _isWritingDataLog = false;
            }
        }

        /// <summary>
        /// 데이터 로그 CSV 한 줄 생성.
        /// 
        /// 최종 로그 형식:
        /// DateTime,N2Supply,N2Pressure,FrontFlowRateSV,FrontFlowRatePV,
        /// ExitFlowRateSV,ExitFlowRatePV,O2AnalyzerPosition,O2Concentration,O2Unit
        /// 
        /// D3620 원본값은 저장하지 않는다.
        /// </summary>
        private string BuildDataLogCsvLine()
        {
            bool n2Supply = _host.IsN2SupplyOn;

            // 261020 lkb TRN N2 발란스 적용
            // 기존 TRN에서 환산된 kPa 값을 CSV 로그에 사용한다.
            decimal n2Pressure = _host.N2Pressure;

            decimal frontSv = N2BalanceValueConverter
                .FlowRawToDisplay(_host.FrontZoneFlowRateSv);

            decimal frontPv = N2BalanceValueConverter
                .FlowRawToDisplay(_host.FrontZoneFlowRatePv);

            decimal exitSv = N2BalanceValueConverter
                .FlowRawToDisplay(_host.ExitZoneFlowRateSv);

            decimal exitPv = N2BalanceValueConverter
                .FlowRawToDisplay(_host.ExitZoneFlowRatePv);

            decimal o2 = _host.O2Concentration;

            string o2Text = N2BalanceValueConverter.O2ToDisplayText(o2);
            string o2Unit = N2BalanceValueConverter.O2ToDisplayUnit(o2);


            int d3620 = _host.O2AnalyzerSolValveState;
            string o2Position = GetO2AnalyzerPositionText(d3620);

            return string.Format(
                "{0:yyyy-MM-dd HH:mm:ss},{1},{2:0.0},{3:0.##},{4:0.##},{5:0.##},{6:0.##},{7},{8},{9}",
                DateTime.Now,
                n2Supply ? "ON" : "OFF",
                n2Pressure,
                frontSv,
                frontPv,
                exitSv,
                exitPv,
                o2Position,
                o2Text,
                o2Unit);
        }

        /// <summary>
        /// 현재 상태를 즉시 데이터 로그로 저장한다.
        /// 주기 로그와 별개로, 중요한 상태 변경 전/후에 사용한다.
        /// </summary>
        private void WriteDataLogNow()
        {
            if (_host == null)
                return;

            try
            {
                string csvLine = BuildDataLogCsvLine();

                _host.WriteN2BalanceDataLog(csvLine);
            }
            catch
            {
                // 데이터 로그 실패가 운전 기능을 막으면 안 된다.
            }
        }

        // 261020 lkb TRN N2 발란스 적용
        // CSV 로그 측정 위치를 D3620.00~03 실제 PLC 상태로 판정
        private string GetO2AnalyzerPositionText(int d3620)
        {
            if (IsO2AnalyzerWaiting())
                return "Waiting";

            int position = d3620 & 0x000F;

            switch (position)
            {
                case 0x0001:
                    return "Front Zone";

                case 0x0002:
                    return "Exit Zone";

                case 0x0004:
                    return "Reflow";

                case 0x0008:
                    return "Supply";

                case 0x0000:
                    return "None";

                default:
                    // 261020 lkb TRN N2 발란스 적용
                    // 솔밸브 중복 ON 상태 식별
                    return "Invalid(" + position.ToString("X4") + ")";
            }
        }

        // =========================================================
        // Bit Helper
        // =========================================================

        /// <summary>
        /// 지정 bit가 ON인지 확인한다.
        /// TsmReference 확장 메서드를 사용하지 않기 위해
        /// N2Balance 라이브러리 내부에서 직접 처리한다.
        /// </summary>
        private bool IsBitOn(int value, int bitIndex)
        {
            return (value & (1 << bitIndex)) != 0;
        }

        /// <summary>
        /// 지정 bit를 ON 한다.
        /// </summary>
        private int SetBit(int value, int bitIndex)
        {
            return value | (1 << bitIndex);
        }

        /// <summary>
        /// 지정 bit를 OFF 한다.
        /// </summary>
        private int ResetBit(int value, int bitIndex)
        {
            return value & ~(1 << bitIndex);
        }

        /// <summary>
        /// 현재 O2 Analyzer 안정화 대기 상태인지 확인한다.
        /// </summary>
        private bool IsO2AnalyzerWaiting()
        {
            return DateTime.Now < _o2AnalyzerWaitingEndTime;
        }

        /// <summary>
        /// Host에 저장된 O2 Analyzer Waiting 시간을 읽어와 내부 설정값에 반영한다.
        /// </summary>
        private void RefreshO2AnalyzerWaitingTime()
        {
            if (_host == null)
                return;

            if (_host.O2AnalyzerWaitingTimeMs <= 0)
            {
                _o2AnalyzerWaitingTimeMs = 20000;
                return;
            }

            _o2AnalyzerWaitingTimeMs = _host.O2AnalyzerWaitingTimeMs;
        }

        /// <summary>
        /// Sol Valve 변경 후 산소농도 안정화 대기 상태를 시작한다.
        /// </summary>
        private void StartO2AnalyzerWaiting()
        {
            RefreshO2AnalyzerWaitingTime();

            _o2AnalyzerWaitingStartTime = DateTime.Now;
            _o2AnalyzerWaitingEndTime = _o2AnalyzerWaitingStartTime.AddMilliseconds(_o2AnalyzerWaitingTimeMs);

            SetO2AnalyzerCheckBoxEnabled(false);
            UpdateO2AnalyzerWaitingTimeDisplay();
            UpdateO2AnalyzerDisplay();
        }

        /// <summary>
        /// O2 Analyzer 안정화 대기 상태를 종료한다.
        /// </summary>
        private void FinishO2AnalyzerWaiting()
        {
            _o2AnalyzerWaitingStartTime = DateTime.MinValue;
            _o2AnalyzerWaitingEndTime = DateTime.MinValue;

            if (lblO2AnalyzerWaitingTime != null)
            {
                lblO2AnalyzerWaitingTime.Text = "";
                lblO2AnalyzerWaitingTime.Visible = false;
            }

            SetO2AnalyzerCheckBoxEnabled(chkN2In.Checked);
            UpdateO2AnalyzerDisplay();
        }

        /// <summary>
        /// O2 Analyzer 위치 선택 체크박스 활성/비활성 처리.
        /// Waiting 중에는 위치 변경을 막는다.
        /// </summary>
        private void SetO2AnalyzerCheckBoxEnabled(bool enabled)
        {
            chkO2AnalyzerFrontZone.Enabled = enabled;
            chkO2AAnalyzerExitZone.Enabled = enabled;
            chkO2AnalyzerReflow.Enabled = enabled;
            chkO2AnalyzerSupply.Enabled = enabled;
        }

        /// <summary>
        /// O2 Analyzer 안정화 대기 경과 시간을 표시한다.
        /// </summary>
        private void UpdateO2AnalyzerWaitingTimeDisplay()
        {
            if (lblO2AnalyzerWaitingTime == null)
                return;

            if (!IsO2AnalyzerWaiting())
            {
                lblO2AnalyzerWaitingTime.Text = "";
                lblO2AnalyzerWaitingTime.Visible = false;
                return;
            }

            double elapsedSeconds =
                (DateTime.Now - _o2AnalyzerWaitingStartTime).TotalSeconds;

            double totalSeconds =
                _o2AnalyzerWaitingTimeMs / 1000.0;

            if (elapsedSeconds < 0)
                elapsedSeconds = 0;

            if (elapsedSeconds > totalSeconds)
                elapsedSeconds = totalSeconds;

            lblO2AnalyzerWaitingTime.Text =
                string.Format("Waiting {0:0}/{1:0} sec", elapsedSeconds, totalSeconds);

            lblO2AnalyzerWaitingTime.Visible = true;
        }

        // =========================================================
        // 사용자 조작
        // =========================================================

        private void ChkN2In_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                // Flow Rate
                chkFrontZoneFlowRate.Checked = false;
                chkExitZoneFlowRate.Checked = false;

                txtFrontZoneFlowRateSv.Text = "0";
                txtExitZoneFlowRateSv.Text = "0";

                // O2 Analyzer 상태 저장
                _chkO2AnalyzerFrontZoneChecked = chkO2AnalyzerFrontZone.Checked;
                _chkO2AnalyzerExitZoneChecked = chkO2AAnalyzerExitZone.Checked;
                _chkO2AnalyzerReflowChecked = chkO2AnalyzerReflow.Checked;
                _chkO2AnalyzerSupplyChecked = chkO2AnalyzerSupply.Checked;

                chkO2AnalyzerFrontZone.Checked = false;
                chkO2AAnalyzerExitZone.Checked = false;
                chkO2AnalyzerReflow.Checked = false;
                chkO2AnalyzerSupply.Checked = false;
            }
            else
            {
                // Flow Rate
                chkFrontZoneFlowRate.Checked = true;
                chkExitZoneFlowRate.Checked = true;

                if (_host != null)
                {
                    txtFrontZoneFlowRateSv.Text = N2BalanceValueConverter
                        .FlowRawToDisplay(_host.FrontZoneFlowRateSv)
                        .ToString("0.##");

                    txtExitZoneFlowRateSv.Text = N2BalanceValueConverter
                        .FlowRawToDisplay(_host.ExitZoneFlowRateSv)
                        .ToString("0.##");
                }

                // O2 Analyzer 상태 복구
                chkO2AnalyzerFrontZone.Checked = _chkO2AnalyzerFrontZoneChecked;
                chkO2AAnalyzerExitZone.Checked = _chkO2AnalyzerExitZoneChecked;
                chkO2AnalyzerReflow.Checked = _chkO2AnalyzerReflowChecked;
                chkO2AnalyzerSupply.Checked = _chkO2AnalyzerSupplyChecked;
            }

            SetN2SupplyUiState(chkN2In.Checked);
            UpdateUiFrontExitFlowRateZone(chkN2In.Checked);
            UpdateUiO2AnalyzerZoneByCheckBox();
            //UpdateO2AnalyzerDisplay();
        }

        private void chkPpmMonitoringFrontZone_Click(object sender, EventArgs e)
        {
            if (IsO2AnalyzerWaiting())
                return;

            if (!chkN2In.Checked)
            {
                chkO2AnalyzerFrontZone.Checked = false;

                MessageBox.Show(
                    "Please turn on N2 Supply first.",
                    "N2 Balance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateUiO2AnalyzerZoneByCheckBox();
                return;
            }

            SelectOnlyO2Analyzer(chkO2AnalyzerFrontZone);

            UpdateUiO2AnalyzerZoneByCheckBox();
        }

        private void chkPpmMonitoringExitZone_Click(object sender, EventArgs e)
        {
            if (IsO2AnalyzerWaiting())
                return;

            if (!chkN2In.Checked)
            {
                chkO2AAnalyzerExitZone.Checked = false;

                MessageBox.Show(
                    "Please turn on N2 Supply first.",
                    "N2 Balance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateUiO2AnalyzerZoneByCheckBox();
                return;
            }

            SelectOnlyO2Analyzer(chkO2AAnalyzerExitZone);

            UpdateUiO2AnalyzerZoneByCheckBox();
        }

        private void chkPpmMonitoringReflow_Click(object sender, EventArgs e)
        {
            if (IsO2AnalyzerWaiting())
                return;

            if (!chkN2In.Checked)
            {
                chkO2AnalyzerReflow.Checked = false;

                MessageBox.Show(
                    "Please turn on N2 Supply first.",
                    "N2 Balance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateUiO2AnalyzerZoneByCheckBox();
                return;
            }

            SelectOnlyO2Analyzer(chkO2AnalyzerReflow);

            UpdateUiO2AnalyzerZoneByCheckBox();
        }

        private void chkPpmMonitoringSupply_Click(object sender, EventArgs e)
        {
            if (IsO2AnalyzerWaiting())
                return;

            if (!chkN2In.Checked)
            {
                chkO2AnalyzerSupply.Checked = false;

                MessageBox.Show(
                    "Please turn on N2 Supply first.",
                    "N2 Balance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateUiO2AnalyzerZoneByCheckBox();
                return;
            }

            SelectOnlyO2Analyzer(chkO2AnalyzerSupply);

            UpdateUiO2AnalyzerZoneByCheckBox();
        }

        private void SelectOnlyO2Analyzer(CheckBox selected)
        {
            if (!selected.Checked)
            {
                return;
            }

            chkO2AnalyzerFrontZone.Checked = selected == chkO2AnalyzerFrontZone;
            chkO2AAnalyzerExitZone.Checked = selected == chkO2AAnalyzerExitZone;
            chkO2AnalyzerReflow.Checked = selected == chkO2AnalyzerReflow;
            chkO2AnalyzerSupply.Checked = selected == chkO2AnalyzerSupply;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            Apply();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
        /// <summary>
        /// ESC 키 입력 시 현재 Form을 닫는다.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void Apply()
        {
            if (_host == null)
                return;

            _host.WriteN2Supply(chkN2In.Checked);

            if (chkN2In.Checked)
            {
                decimal frontDisplay = GetDecimalValue(txtFrontZoneFlowRateSv);
                decimal exitDisplay = GetDecimalValue(txtExitZoneFlowRateSv);

                int frontRaw = N2BalanceValueConverter.FlowDisplayToRaw(frontDisplay);
                int exitRaw = N2BalanceValueConverter.FlowDisplayToRaw(exitDisplay);

                _host.WriteFlowRateSv(frontRaw, exitRaw, chkFrontZoneFlowRate.Checked, chkExitZoneFlowRate.Checked);
            }

            ApplyAirO2Sv1PpmOption();

            ApplyO2AnalyzerSolValve();
        }

        /// <summary>
        /// O2 SV 1 PPM 임시 고정 옵션을 적용한다.
        /// 체크 상태가 ON이면 D287_SV_AIR를 1 PPM으로 기록하고,
        /// 체크 상태가 OFF이면 기존값으로 복귀한다.
        /// </summary>
        private void ApplyAirO2Sv1PpmOption()
        {
            if (_host == null)
                return;

            if (chkForceAirO2Sv1Ppm.Checked)
            {
                if (!_isAirO2SvForcedTo1Ppm)
                {
                    _backupAirO2Sv = _host.AirO2ConcentrationSv;
                }

                _host.WriteAirO2ConcentrationSv(_host.AirO2OnePpmRaw);

                // 261021 lkb TRN N2 발란스 적용
                // PLC 전송 요청에 예외가 없었을 경우 복원 대상 유지
                _isAirO2SvForcedTo1Ppm = true;

                return;
            }

            RestoreAirO2SvIfForced();
        }

        private void ApplyO2AnalyzerSolValve()
        {
            if (_host == null)
                return;

            int currentD3620 = _host.O2AnalyzerSolValveState;

            int newD3620 = currentD3620;

            newD3620 = chkO2AnalyzerFrontZone.Checked ? SetBit(newD3620, 0) : ResetBit(newD3620, 0);
            newD3620 = chkO2AAnalyzerExitZone.Checked ? SetBit(newD3620, 1) : ResetBit(newD3620, 1);
            newD3620 = chkO2AnalyzerReflow.Checked ? SetBit(newD3620, 2) : ResetBit(newD3620, 2);
            newD3620 = chkO2AnalyzerSupply.Checked ? SetBit(newD3620, 3) : ResetBit(newD3620, 3);

            string currentPosition = GetSelectedO2AnalyzerPositionText();
            // 261020 lkb TRN N2 발란스 적용
            // 실제 D3620.00~03 변경 여부로 측정 위치 변경 판단
            bool positionChanged = (currentD3620 & 0x000F) != (newD3620 & 0x000F);

            if (currentD3620 != newD3620)
            {
                WriteDataLogNow();

                _host.WriteSolValveState(newD3620);

                _lastO2AnalyzerSolValveState = newD3620;

                // 261020 lkb TRN N2 발란스 적용
                // 실제 PLC 수신값으로 화면 상태를 갱신
                UpdateUiO2AnalyzerSolValve(_host.O2AnalyzerSolValveState);
            }

            // 261020 lkb TRN N2 발란스 적용
            // D3620.00~03 각각의 솔밸브로 측정 위치 제어.
            // 공급순도는 D3620.03 신규 솔밸브를 사용한다.
            // 측정 위치 변경 시 O2 Analyzer 안정화 Waiting을 시작한다.
            if (positionChanged)
            {
                _lastAppliedO2AnalyzerPosition = currentPosition;
                StartO2AnalyzerWaiting();
            }
            else
            {
                UpdateO2AnalyzerDisplayByState(newD3620);
            }
        }

        private decimal GetDecimalValue(TextBox textBox)
        {
            decimal value;

            if (decimal.TryParse(textBox.Text, out value))
                return value;

            return 0m;
        }

        // =========================================================
        // 메뉴
        // =========================================================

        private void menuShowDataLog_Click(object sender, EventArgs e)
        {
            ShowDataLogForm();
        }

        private void ShowDataLogForm()
        {
            if (_dataLogForm == null || _dataLogForm.IsDisposed)
            {
                _dataLogForm = new N2BalanceDataLogForm
                {
                    Owner = this,
                    Culture = this.Culture
                };

                string filePath = GetTodayN2BalanceLogFilePath();

                if (System.IO.File.Exists(filePath))
                {
                    _dataLogForm.LoadData(filePath);
                }
                else
                {
                    _dataLogForm.ClearLog();
                }
            }

            if (!_dataLogForm.Visible)
            {
                _dataLogForm.Show(this);
            }

            _dataLogForm.Activate();
        }

        private string GetTodayN2BalanceLogFilePath()
        {
            string directoryPath = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "N2Balance");

            return System.IO.Path.Combine(
                directoryPath,
                string.Format("{0:yyyyMMdd}_N2Balance.csv", DateTime.Now));
        }

        private void menuClearDataLog_Click(object sender, EventArgs e)
        {
            if (_dataLogForm == null || _dataLogForm.IsDisposed)
                return;

            _dataLogForm.ClearLog();
        }

        private void menuChangePassword_Click(object sender, EventArgs e)
        {
            ChangePassword();
        }

        private void menuClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ChangePassword()
        {
            if (_host == null)
                return;

            using (var form = CreatePasswordChangeDialog())
            {
                if (form.ShowDialog(this) != DialogResult.OK)
                    return;

                string oldPassword = form.Controls["txtOldPassword"].Text;
                string newPassword = form.Controls["txtNewPassword"].Text;
                string confirmPassword = form.Controls["txtConfirmPassword"].Text;

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show(
                        Langs.PasswordMismatch,
                        Langs.N2Balance,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                bool changed = _host.ChangeN2BalancePassword(
                    oldPassword,
                    newPassword);

                if (changed)
                {
                    MessageBox.Show(
                       Langs.PasswordChanged,
                       Langs.N2Balance,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                       Langs.CurrentPasswordIncorrect,
                        Langs.N2Balance,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        private Form CreatePasswordChangeDialog()
        {
            var form = new Form();
            form.Text = Langs.N2BalancePasswordChange;
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.ClientSize = new Size(350, 180);
            form.Font = new Font("맑은 고딕", 9F);

            var lblOld = new Label();
            lblOld.Text = Langs.CurrentPassword;
            lblOld.Location = new Point(15, 20);
            lblOld.Size = new Size(115, 23);

            var txtOld = new TextBox();
            txtOld.Name = "txtOldPassword";
            txtOld.Location = new Point(140, 20);
            txtOld.Size = new Size(170, 23);
            txtOld.UseSystemPasswordChar = true;

            var lblNew = new Label();
            lblNew.Text = Langs.NewPassword;
            lblNew.Location = new Point(15, 55);
            lblNew.Size = new Size(115, 23);

            var txtNew = new TextBox();
            txtNew.Name = "txtNewPassword";
            txtNew.Location = new Point(140, 55);
            txtNew.Size = new Size(170, 23);
            txtNew.UseSystemPasswordChar = true;

            var lblConfirm = new Label();
            lblConfirm.Text = Langs.ConfirmPassword;
            lblConfirm.Location = new Point(15, 90);
            lblConfirm.Size = new Size(115, 23);

            var txtConfirm = new TextBox();
            txtConfirm.Name = "txtConfirmPassword";
            txtConfirm.Location = new Point(140, 90);
            txtConfirm.Size = new Size(170, 23);
            txtConfirm.UseSystemPasswordChar = true;

            var btnOk = new Button();
            btnOk.Text = Langs.OK;
            btnOk.Location = new Point(140, 130);
            btnOk.Size = new Size(80, 30);
            btnOk.DialogResult = DialogResult.OK;

            var btnCancel = new Button();
            btnCancel.Text = Langs.Cancel;
            btnCancel.Location = new Point(230, 130);
            btnCancel.Size = new Size(80, 30);
            btnCancel.DialogResult = DialogResult.Cancel;

            form.Controls.Add(lblOld);
            form.Controls.Add(txtOld);
            form.Controls.Add(lblNew);
            form.Controls.Add(txtNew);
            form.Controls.Add(lblConfirm);
            form.Controls.Add(txtConfirm);
            form.Controls.Add(btnOk);
            form.Controls.Add(btnCancel);

            form.AcceptButton = btnOk;
            form.CancelButton = btnCancel;

            return form;
        }



        private void ApplyDesign()
        {
            this.BackColor = Color.FromArgb(215, 228, 242);

            ApplyMainSectionStyle(pnlN2FlowRate);
            ApplyMainSectionStyle(pnlPpmMonitoring);

            ApplySubSectionStyle(pnlN2Pressure);
            ApplySubSectionStyle(pnlFrontZoneFlowRate);
            ApplySubSectionStyle(pnlExitZoneFlowRate);

            ApplySubSectionStyle(pnlO2AnalyzerFrontZone);
            ApplySubSectionStyle(pnlO2AnalyzerExitZone);
            ApplySubSectionStyle(pnlO2AnalyzerReflow);
            ApplySubSectionStyle(pnlO2AnalyzerSupply);

            ApplyButtonDesign(btnOk);
            ApplyButtonDesign(btnCancel);

            UpdateUiFrontExitFlowRateZone(chkN2In.Checked);
            UpdateUiO2AnalyzerZoneByCheckBox();
        }

        private void ApplyMainSectionStyle(NamkangControls.CustomPanel panel)
        {
            if (panel == null)
                return;

            panel.BackColor = Color.FromArgb(225, 238, 252);
            panel.BackColor2 = Color.FromArgb(238, 247, 255);
            panel.BorderColor = Color.FromArgb(70, 130, 180);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Curvature = 5;
        }

        private void ApplySubSectionStyle(NamkangControls.CustomPanel panel)
        {
            if (panel == null)
                return;

            panel.BackColor = Color.FromArgb(250, 253, 255);
            panel.BackColor2 = Color.FromArgb(245, 250, 255);
            panel.BorderColor = Color.FromArgb(150, 180, 210);
            panel.BorderStyle = BorderStyle.FixedSingle;
            panel.Curvature = 3;
        }

        private void ApplyButtonDesign(Button button)
        {
            if (button == null)
                return;

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.BackColor = Color.FromArgb(235, 245, 255);
        }

        private void chkFrontZoneFlowRate_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                chkFrontZoneFlowRate.Checked = false;

                MessageBox.Show(
                    "Please turn on N2 Supply first.",
                    "N2 Balance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateUiFrontExitFlowRateZone(false);
                return;
            }

            UpdateUiFrontExitFlowRateZone(true);
        }

        private void chkExitZoneFlowRate_Click(object sender, EventArgs e)
        {
            if (!chkN2In.Checked)
            {
                chkExitZoneFlowRate.Checked = false;

                MessageBox.Show(
                    "Please turn on N2 Supply first.",
                    "N2 Balance",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                UpdateUiFrontExitFlowRateZone(false);
                return;
            }

            UpdateUiFrontExitFlowRateZone(true);
        }

        public CultureInfo Culture
        {
            get
            {
                return Langs.Culture;
            }
            set
            {
                if (Langs.Culture != value)
                {
                    Langs.Culture = value;

                    OnCultureChanged();
                }
            }
        }

        private void OnCultureChanged()
        {
            Text = Langs.N2Balance;

            lblN2SupplyTitle.Text = Langs.N2Supply;
            lblN2PressureHeader.Text = Langs.N2Pressure;
            lblN2FlowRateTitle.Text = Langs.N2FlowRate;
            lblO2AnalyzerTitle.Text = Langs.O2Analyzer;

            chkFrontZoneFlowRate.Text = Langs.FrontZone;
            chkExitZoneFlowRate.Text = Langs.ExitZone;

            chkO2AnalyzerFrontZone.Text = Langs.FrontZone;
            chkO2AAnalyzerExitZone.Text = Langs.ExitZone;
            chkO2AnalyzerReflow.Text = Langs.Reflow;
            chkO2AnalyzerSupply.Text = Langs.Supply;

            btnOk.Text = Langs.Apply;
            btnCancel.Text = Langs.Cancel;

            menuShowDataLog.Text = Langs.LogView;
            menuClearDataLog.Text = Langs.LogClear;
            menuChangePassword.Text = Langs.PasswordChange;
            menuClose.Text = Langs.Close;
            chkN2In.Text = Langs.N2_IN;
            menuN2Balance.Text = Langs.menu;
            menuSetting.Text = Langs.Setting;

            if (_dataLogForm != null && !_dataLogForm.IsDisposed)
            {
                _dataLogForm.Culture = this.Culture;
            }
        }

        /// <summary>
        /// O2 SV 1 PPM 임시 고정 상태이면
        /// 임시 고정 전 백업해둔 D287_SV_AIR 값으로 복귀한다.
        /// </summary>
        private void RestoreAirO2SvIfForced()
        {
            if (_host == null)
                return;

            if (!_isAirO2SvForcedTo1Ppm)
                return;

            _host.WriteAirO2ConcentrationSv(_backupAirO2Sv);

            _isAirO2SvForcedTo1Ppm = false;
        }

        /// <summary>
        /// O2 SV 1 PPM 고정 체크박스 클릭 이벤트.
        /// 체크 상태만 변경하며, PLC Write는 Apply 버튼 클릭 시 수행한다.
        /// </summary>
        /// <param name="sender">이벤트 발생 객체</param>
        /// <param name="e">이벤트 정보</param>
        private void chkForceAirO2Sv1Ppm_Click(object sender, EventArgs e)
        {

        }


        private void txtFrontZoneFlowRateSv_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox == null)
                return;

            string text = textBox.Text;

            int dotIndex = text.IndexOf('.');

            if (dotIndex < 0)
                return;

            textBox.Text = text.Substring(0, dotIndex);
            textBox.SelectionStart = textBox.Text.Length;
        }

        private void txtFrontZoneFlowRateSv_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.')
                return;

            e.Handled = true;
        }

        private void txtExitZoneFlowRateSv_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            if (e.KeyChar == '.')
                return;

            e.Handled = true;
        }

        private void txtFrontZoneFlowRateSv_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox == null)
                return;

            NormalizeFlowRateSvText(textBox);
        }

        private void txtExitZoneFlowRateSv_Leave(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;

            if (textBox == null)
                return;

            NormalizeFlowRateSvText(textBox);
        }

        /// <summary>
        /// 유량 SV 입력값을 정수 문자열로 보정한다.
        /// 소수점 이하가 있는 경우 정수부만 사용한다.
        /// </summary>
        /// <param name="textBox">보정할 TextBox</param>
        private void NormalizeFlowRateSvText(TextBox textBox)
        {
            if (textBox == null)
                return;

            string text = textBox.Text;

            if (string.IsNullOrEmpty(text))
                return;

            decimal value;

            if (!decimal.TryParse(text, out value))
            {
                textBox.Text = string.Empty;
                return;
            }

            textBox.Text = ((int)value).ToString();
            textBox.SelectionStart = textBox.Text.Length;
        }

        private void menuSetting_Click(object sender, EventArgs e)
        {
            ShowSettingForm();
        }

        /// <summary>
        /// N2 Balance Setting Form을 표시한다.
        /// </summary>
        private void ShowSettingForm()
        {
            if (_host == null)
                return;

            if (_settingForm != null && !_settingForm.IsDisposed)
            {
                _settingForm.Activate();
                return;
            }

            _settingForm = new N2BalanceSettingForm(_host);
            _settingForm.Owner = this;
            _settingForm.FormClosed += settingForm_FormClosed;
            _settingForm.Show(this);
        }

        private void settingForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _settingForm = null;

            // 261020 lkb TRN N2 발란스 적용
            // Main 로그 타이머는 설정 주기를 자체적으로 읽음
            // ApplyDataLogInterval();
            RefreshO2AnalyzerWaitingTime();
        }

        /// <summary>
        /// Host에 저장된 Data Log 저장 주기를 다시 적용한다.
        /// </summary>
        public void ApplyDataLogInterval()
        {
            RefreshDataLogInterval();

            if (_dataLogTimer != null)
            {
                _dataLogTimer.Change(
                    _dataLogIntervalMs,
                    _dataLogIntervalMs);
            }
        }

        /// <summary>
        /// Host에서 Data Log 저장 주기를 읽어와 내부 설정값에 반영한다.
        /// </summary>
        private void RefreshDataLogInterval()
        {
            if (_host == null)
                return;

            if (_host.N2BalanceDataLogIntervalMs <= 0)
            {
                _dataLogIntervalMs = 10000;
                return;
            }

            _dataLogIntervalMs = _host.N2BalanceDataLogIntervalMs;
        }


    }
}