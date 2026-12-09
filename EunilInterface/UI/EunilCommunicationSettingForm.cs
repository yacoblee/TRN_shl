using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO.Ports;
using System.Windows.Forms;

using EunilInterface.Settings;

namespace EunilInterface.UI
{
    public partial class EunilCommunicationSettingForm : Form
    {
        #region Fields
        /// <summary>
        /// 화면에 표시하고 수정할 통신 설정 객체입니다.
        /// </summary>
        private readonly EunilCommunicationSettings _settings;
        #endregion

        #region Properties

        /// <summary>
        /// 설정이 정상적으로 저장되었는지 반환합니다.
        /// </summary>
        public bool IsSaved { get; private set; }

        /// <summary>
        /// 현재 화면에서 사용한 설정 객체를 반환합니다.
        /// </summary>
        public EunilCommunicationSettings Settings
        {
            get
            {
                return _settings;
            }
        }

        #endregion

        #region Constructor
        /// <summary>
        /// 설정 화면을 생성합니다.
        /// </summary>
        /// <param name="settings">
        /// 현재 저장된 은일 통신 설정
        /// </param>
        public EunilCommunicationSettingForm(EunilCommunicationSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            InitializeComponent();

            _settings = settings;

            InitializeCommunicationOptions();
            InitializeControlValues();
        }

        #endregion

        #region Initialization

        /// <summary>
        /// 통신 속도, 패리티 및 스톱 비트 선택 항목을 초기화합니다.
        /// </summary>
        private void InitializeCommunicationOptions()
        {
            /*
             * 일반적으로 사용하는 통신 속도 목록입니다.
             *
             * 저장된 BaudRate가 목록에 없으면
             * SelectBaudRate에서 목록에 추가합니다.
             */
            cboBaudRate.Items.Clear();

            cboBaudRate.Items.AddRange(
                new object[]
                {
                    1200,
                    2400,
                    4800,
                    9600,
                    19200,
                    38400,
                    57600,
                    115200
                });

            /*
             * SerialPort에서 지원하는 패리티 목록입니다.
             */
            cboParity.Items.Clear();

            cboParity.Items.AddRange(
                new object[]
                {
                    Parity.None,
                    Parity.Odd,
                    Parity.Even,
                    Parity.Mark,
                    Parity.Space
                });

            /*
             * StopBits.None은 SerialPort 설정값으로 사용할 수 없으므로
             * 선택 항목에서 제외합니다.
             */
            cboStopBits.Items.Clear();

            cboStopBits.Items.AddRange(
                new object[]
                {
                    StopBits.One,
                    StopBits.OnePointFive,
                    StopBits.Two
                });
        }

        /// <summary>
        /// 저장된 설정값을 화면 컨트롤에 표시합니다.
        /// </summary>
        private void InitializeControlValues()
        {
            LoadAvailablePortNames();

            chkEnabled.Checked = _settings.Enabled;

            chkAutoConnect.Checked = _settings.AutoConnect;

            SelectPortName(_settings.PortName);

            SelectBaudRate(_settings.BaudRate);

            SelectParity(_settings.Parity);

            nudDataBits.Value = ClampValue(_settings.DataBits, nudDataBits.Minimum, nudDataBits.Maximum);

            SelectStopBits(_settings.StopBits);

            nudResponseTimeout.Value = ClampValue(_settings.ResponseTimeoutMilliseconds, nudResponseTimeout.Minimum, nudResponseTimeout.Maximum);

            nudMaxRetryCount.Value = ClampValue(_settings.MaxRetryCount, nudMaxRetryCount.Minimum, nudMaxRetryCount.Maximum);

            nudReconnectInterval.Value = ClampValue(_settings.ReconnectIntervalMilliseconds, nudReconnectInterval.Minimum, nudReconnectInterval.Maximum);

            UpdateControlEnabledState();
        }

        /// <summary>
        /// 현재 PC에서 사용할 수 있는 COM 포트 목록을 표시합니다.
        /// </summary>
        private void LoadAvailablePortNames()
        {
            cboPortName.Items.Clear();

            string[] portNames = SerialPort.GetPortNames().OrderBy(portName => portName).ToArray();

            cboPortName.Items.AddRange(portNames);
        }

        /// <summary>
        /// COM 포트 이름에서 숫자 부분을 추출합니다.
        ///
        /// COM2가 COM10보다 먼저 정렬되도록 사용합니다.
        /// </summary>
        private static int GetPortNumber(string portName)
        {
            if (string.IsNullOrWhiteSpace(portName))
            {
                return int.MaxValue;
            }

            string numberText = new string(portName.Where(char.IsDigit).ToArray());

            int portNumber;

            if (int.TryParse(numberText, out portNumber))
            {
                return portNumber;
            }

            return int.MaxValue;
        }

        /// <summary>
        /// 저장된 COM 포트를 ComboBox에서 선택합니다.
        ///
        /// 현재 PC에 존재하지 않는 포트라도 저장값을 표시합니다.
        /// </summary>
        private void SelectPortName(string portName)
        {
            if (string.IsNullOrWhiteSpace(portName))
            {
                return;
            }

            if (!cboPortName.Items.Contains(portName))
            {
                cboPortName.Items.Add(portName);
            }

            cboPortName.SelectedItem = portName;
        }

        /// <summary>
        /// 저장된 통신 속도를 선택합니다.
        ///
        /// 기본 목록에 없는 속도라면 목록에 추가합니다.
        /// </summary>
        private void SelectBaudRate(int baudRate)
        {
            if (baudRate <= 0)
            {
                baudRate = 19200;
            }

            if (!cboBaudRate.Items.Contains(baudRate))
            {
                cboBaudRate.Items.Add(baudRate);
            }

            cboBaudRate.SelectedItem = baudRate;
        }

        /// <summary>
        /// 저장된 패리티를 선택합니다.
        /// </summary>
        private void SelectParity(Parity parity)
        {
            if (!cboParity.Items.Contains(parity))
            {
                parity = Parity.Odd;
            }

            cboParity.SelectedItem = parity;
        }

        /// <summary>
        /// 저장된 스톱 비트를 선택합니다.
        /// </summary>
        private void SelectStopBits(StopBits stopBits)
        {
            if (!cboStopBits.Items.Contains(stopBits))
            {
                stopBits = StopBits.One;
            }

            cboStopBits.SelectedItem = stopBits;
        }

        /// <summary>
        /// NumericUpDown 범위를 벗어난 설정값을 보정합니다.
        /// </summary>
        private decimal ClampValue(decimal value, decimal minimum, decimal maximum)
        {
            if (value < minimum)
            {
                return minimum;
            }

            if (value > maximum)
            {
                return maximum;
            }

            return value;
        }

        #endregion

             #region Control State

        /// <summary>
        /// 통신 사용 여부에 따라 관련 컨트롤을 활성화합니다.
        /// </summary>
        private void UpdateControlEnabledState()
        {
            bool enabled = chkEnabled.Checked;

            chkAutoConnect.Enabled = enabled;

            cboPortName.Enabled = enabled;
            btnRefreshPorts.Enabled = enabled;

            cboBaudRate.Enabled = enabled;
            cboParity.Enabled = enabled;
            nudDataBits.Enabled = enabled;
            cboStopBits.Enabled = enabled;

            nudResponseTimeout.Enabled = enabled;
            nudMaxRetryCount.Enabled = enabled;
            nudReconnectInterval.Enabled = enabled;
        }

        #endregion

        #region Validation
        /// <summary>
        /// 화면에 입력된 통신 설정값을 검사합니다.
        /// </summary>
        private bool ValidateControlValues()
        {
            /*
             * 통신을 사용하지 않는 경우에는
             * COM 포트 등의 입력을 필수로 검사하지 않습니다.
             */
            if (!chkEnabled.Checked)
            {
                return true;
            }

            if (cboPortName.SelectedItem == null || string.IsNullOrWhiteSpace(Convert.ToString(cboPortName.SelectedItem)))
            {
                ShowValidationMessage("COM 포트를 선택해 주세요.", cboPortName);

                return false;
            }

            if (cboBaudRate.SelectedItem == null)
            {
                ShowValidationMessage("통신 속도를 선택해 주세요.", cboBaudRate);

                return false;
            }

            if (cboParity.SelectedItem == null)
            {
                ShowValidationMessage("패리티를 선택해 주세요.", cboParity);

                return false;
            }

            if (cboStopBits.SelectedItem == null)
            {
                ShowValidationMessage("스톱 비트를 선택해 주세요.", cboStopBits);

                return false;
            }

            return true;
        }

        /// <summary>
        /// 입력값 확인 메시지를 표시하고 해당 컨트롤에 포커스를 이동합니다.
        /// </summary>
        private static void ShowValidationMessage(string message, Control control)
        {
            MessageBox.Show(message, "은일 통신 설정", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            control?.Focus();
        }

        #endregion

        #region Settings

        /// <summary>
        /// 화면의 입력값을 설정 객체에 적용합니다.
        /// </summary>
        private void ApplyControlValuesToSettings()
        {
            string selectedPortName = Convert.ToString(cboPortName.SelectedItem);

            /*
             * 통신 사용을 해제한 상태에서 저장하더라도
             * 이전 COM 설정을 유지합니다.
             */
            if (string.IsNullOrWhiteSpace(selectedPortName))
            {
                selectedPortName = _settings.PortName;
            }

            _settings.Enabled = chkEnabled.Checked;

            _settings.AutoConnect = chkAutoConnect.Checked;

            _settings.PortName = selectedPortName;

            _settings.BaudRate = Convert.ToInt32(cboBaudRate.SelectedItem);

            _settings.Parity = (Parity)cboParity.SelectedItem;

            _settings.DataBits = decimal.ToInt32(nudDataBits.Value);

            _settings.StopBits = (StopBits)cboStopBits.SelectedItem;

            _settings.ResponseTimeoutMilliseconds = decimal.ToInt32(nudResponseTimeout.Value);

            _settings.MaxRetryCount = decimal.ToInt32(nudMaxRetryCount.Value);

            _settings.ReconnectIntervalMilliseconds = decimal.ToInt32(nudReconnectInterval.Value);
        }

        #endregion

        #region Events

        /// <summary>
        /// 통신 사용 여부가 변경될 때 호출됩니다.
        /// </summary>
        private void chkEnabled_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlEnabledState();
        }

        /// <summary>
        /// 현재 PC의 COM 포트 목록을 다시 조회합니다.
        /// </summary>
        private void btnRefreshPorts_Click(object sender, EventArgs e)
        {
            string selectedPort =Convert.ToString(cboPortName.SelectedItem);

            LoadAvailablePortNames();

            /*
             * 새로고침 전에 선택했던 포트를 다시 선택합니다.
             */
            SelectPortName(selectedPort);
        }

        /// <summary>
        /// 입력값을 확인하고 설정을 XML 파일에 저장합니다.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateControlValues())
            {
                return;
            }

            try
            {
                ApplyControlValuesToSettings();

                EunilSettingsStorage.Save(_settings);

                IsSaved = true;

                DialogResult = DialogResult.OK;

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("은일 통신 설정을 저장하지 못했습니다." + "\r\n\r\n" + ex.Message, "은일 통신 설정", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 설정을 저장하지 않고 화면을 닫습니다.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            IsSaved = false;

            DialogResult = DialogResult.Cancel;

            Close();
        }

        #endregion
    }
}
