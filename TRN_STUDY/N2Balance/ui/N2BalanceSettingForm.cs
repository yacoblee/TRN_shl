using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using N2Balance.Utils;


namespace N2Balance.UI
{
    public partial class N2BalanceSettingForm : Form
    {
        private readonly IN2BalanceHost _host;

        // 261020 lkb TRN N2 발란스 적용
        private System.Threading.Timer _analyzerStatusTimer;
        private int _analyzerStatusPollingStopped;

        public N2BalanceSettingForm(IN2BalanceHost host)
        {
            if (host == null)
                throw new ArgumentNullException("host");

            _host = host;

            InitializeComponent();

            // 261020 lkb TRN N2 발란스 적용
            LoadSettingValue();

            // 261020 lkb TRN N2 발란스 적용
            // Designer에서 생성한 O2 Analyzer 연결 상태를 1초마다 표시
            _analyzerStatusPollingStopped = 0;
            _analyzerStatusTimer = new System.Threading.Timer(
                AnalyzerStatusTimer_Callback, null, 1000, 1000);
        }

        // 261020 lkb TRN N2 발란스 적용
        private void AnalyzerStatusTimer_Callback(object state)
        {
            if (System.Threading.Volatile.Read(ref _analyzerStatusPollingStopped) != 0)
                return;

            try
            {
                if (IsDisposed || Disposing || !IsHandleCreated)
                    return;

                // 261020 lkb TRN N2 발란스 적용
                // UI 변경만 UI 스레드에 전달 (타이머는 ThreadPool에서 실행)
                BeginInvoke(new Action(() =>
                {
                    if (System.Threading.Volatile.Read(ref _analyzerStatusPollingStopped) == 0 &&
                        !IsDisposed && !Disposing)
                        RefreshO2AnalyzerConnectionStatus();
                }));
            }
            // 261020 lkb TRN N2 발란스 적용
            catch 
            {
            }
        }

        private void O2AnalyzerPort_DropDown(object sender, EventArgs e)
        {
            RefreshO2AnalyzerPortList();
        }

        private void RefreshO2AnalyzerPortList()
        {
            string current = _host.O2AnalyzerPortName;
            string selected = _cmbAnalyzerPort.SelectedItem as string;
            _cmbAnalyzerPort.Items.Clear();
            _cmbAnalyzerPort.Items.AddRange(_host.GetO2AnalyzerPortNames());

            if (!string.IsNullOrEmpty(current) &&
                !_cmbAnalyzerPort.Items.Contains(current))
                _cmbAnalyzerPort.Items.Add(current);

            if (!string.IsNullOrEmpty(selected) &&
                _cmbAnalyzerPort.Items.Contains(selected))
                _cmbAnalyzerPort.SelectedItem = selected;
            else if (!string.IsNullOrEmpty(current))
                _cmbAnalyzerPort.SelectedItem = current;
        }

        private void RefreshO2AnalyzerConnectionStatus()
        {
            bool connected = _host.IsO2AnalyzerConnected;
            _lblAnalyzerConnection.Text = connected ? "Connected" : "Disconnected";
            _lblAnalyzerConnection.BackColor = connected ? Color.Green : Color.Crimson;
            _lblAnalyzerConnection.ForeColor = Color.White;
        }

        private void ApplyO2AnalyzerPort_Click(object sender, EventArgs e)
        {
            string portName = _cmbAnalyzerPort.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(portName)) return;

            try
            {
                _host.ChangeO2AnalyzerPort(portName);
                RefreshO2AnalyzerConnectionStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "O2 Analyzer",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            System.Threading.Interlocked.Exchange(ref _analyzerStatusPollingStopped, 1);
            var timer = _analyzerStatusTimer;
            _analyzerStatusTimer = null;
            if (timer != null)
                timer.Dispose();
            base.OnFormClosed(e);
        }

        /// <summary>
        /// 현재 설정값을 화면에 표시한다.
        /// </summary>
        private void LoadSettingValue()
        {
            if (_host == null)
                return;

            txtPressureLowerLimit.Text =
                N2BalanceValueConverter
                    .PressureRawToDisplay(_host.N2PressureLowerLimit)
                    .ToString("0.0");

            txtPressureUpperLimit.Text =
                N2BalanceValueConverter
                    .PressureRawToDisplay(_host.N2PressureUpperLimit)
                    .ToString("0.0");

            txtDataLogIntervalSec.Text =
                (_host.N2BalanceDataLogIntervalMs / 1000).ToString();

            txtO2WaitingTimeSec.Text =
                (_host.O2AnalyzerWaitingTimeMs / 1000).ToString();

            // 261020 lkb TRN N2 발란스 적용
            RefreshO2AnalyzerPortList();
            RefreshO2AnalyzerConnectionStatus();
        }

        /// <summary>
        /// 설정값을 적용한다.
        /// </summary>
        private void ApplySettingValue()
        {
            if (_host == null)
                return;

            decimal lowerDisplay;
            decimal upperDisplay;
            int intervalSec;
            int o2WaitingTimeSec;

            if (!decimal.TryParse(txtPressureLowerLimit.Text, out lowerDisplay))
            {
                MessageBox.Show("Pressure lower limit is invalid.", "N2 Balance");
                txtPressureLowerLimit.Focus();
                return;
            }

            if (!decimal.TryParse(txtPressureUpperLimit.Text, out upperDisplay))
            {
                MessageBox.Show("Pressure upper limit is invalid.", "N2 Balance");
                txtPressureUpperLimit.Focus();
                return;
            }

            if (!int.TryParse(txtDataLogIntervalSec.Text, out intervalSec))
            {
                MessageBox.Show("Data log interval is invalid.", "N2 Balance");
                txtDataLogIntervalSec.Focus();
                return;
            }

            if (!int.TryParse(txtO2WaitingTimeSec.Text, out o2WaitingTimeSec))
            {
                MessageBox.Show("O2 waiting time is invalid.", "N2 Balance");
                txtO2WaitingTimeSec.Focus();
                return;
            }

            if (lowerDisplay <= 0)
            {
                MessageBox.Show("Pressure lower limit is invalid.", "N2 Balance");
                txtPressureLowerLimit.Focus();
                return;
            }

            if (upperDisplay <= 0)
            {
                MessageBox.Show("Pressure upper limit is invalid.", "N2 Balance");
                txtPressureUpperLimit.Focus();
                return;
            }

            if (lowerDisplay >= upperDisplay)
            {
                MessageBox.Show("Pressure lower limit must be less than upper limit.", "N2 Balance");
                txtPressureLowerLimit.Focus();
                return;
            }

            if (intervalSec <= 0)
            {
                MessageBox.Show("Data log interval must be greater than 0.", "N2 Balance");
                txtDataLogIntervalSec.Focus();
                return;
            }

            if (o2WaitingTimeSec <= 0)
            {
                MessageBox.Show("O2 waiting time must be greater than 0.", "N2 Balance");
                txtO2WaitingTimeSec.Focus();
                return;
            }

            int lowerRaw = N2BalanceValueConverter.PressureDisplayToRaw(lowerDisplay);
            int upperRaw = N2BalanceValueConverter.PressureDisplayToRaw(upperDisplay);
            int intervalMs = intervalSec * 1000;
            int o2WaitingTimeMs = o2WaitingTimeSec * 1000;

            _host.WriteN2PressureLimit(lowerRaw, upperRaw);
            _host.WriteN2BalanceDataLogIntervalMs(intervalMs);
            _host.WriteO2AnalyzerWaitingTimeMs(o2WaitingTimeMs);

            MessageBox.Show(
                "N2 Balance setting has been applied.",
                "N2 Balance",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        /// <summary>
        /// 소수점 숫자 입력만 허용한다.
        /// </summary>
        private void DecimalTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            TextBox textBox = sender as TextBox;

            if (e.KeyChar == '.' &&
                textBox != null &&
                !textBox.Text.Contains("."))
                return;

            e.Handled = true;
        }

        /// <summary>
        /// 정수 입력만 허용한다.
        /// </summary>
        private void IntegerTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsDigit(e.KeyChar))
                return;

            e.Handled = true;
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            ApplySettingValue();
        }

        private void btnClose_Click(object sender, EventArgs e)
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

    }
}
