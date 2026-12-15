using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace NAMUGA.UI
{
    /// <summary>
    /// NAMUGA Vina MES 설정 화면.
    ///
    /// 주요 역할
    /// 1. MES 사용 여부 설정
    /// 2. Server URL 설정
    /// 3. Lane별 Equipment ID 설정
    /// 4. MES Message Type 설정
    /// 5. Lane별 Barcode Scanner IP / Port 설정
    ///
    /// 실제 설정값은 SV 클래스에서 관리하며,
    /// 본 Form은 설정값의 표시 및 저장만 담당한다.
    /// </summary>
    internal partial class UiForm_Settings : Form
    {
        private readonly bool _disableLane2;

        #region Constructor

        /// <summary>
        /// NAMUGA 설정 Form 생성자.
        /// </summary>
        /// <param name="disableLane2">
        /// true  : 싱글레인
        /// false : 듀얼레인
        /// </param>
        public UiForm_Settings(bool disableLane2)
        {
            InitializeComponent();

            _disableLane2 = disableLane2;
        }

        #endregion


        #region Form Event

        /// <summary>
        /// Form이 화면에 표시될 때
        /// 현재 저장되어 있는 NAMUGA 설정값을 UI에 표시한다.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            LoadSettings();
        }

        /// <summary>
        /// ESC 키 입력 시 현재 Form을 닫는다.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        #endregion


        #region Setting

        /// <summary>
        /// SV에 저장되어 있는 설정값을
        /// 각 UI Control에 표시한다.
        /// </summary>
        private void LoadSettings()
        {
            chkUseMES.Checked = SV.Get.MESEnabled;

            //
            // MES
            //
            txtServerURL.Text = SV.Get.ServerURL;
                        
            if (string.IsNullOrWhiteSpace(SV.Get.LogDirectory))
            {
                txtLogDirectory.Text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NAMUGALog");
            }
            else
            {
                txtLogDirectory.Text = SV.Get.LogDirectory;
            }

            txtEquipmentIDLane1.Text = SV.Get.EquipmentID_Lane1;
            txtEquipmentIDLane2.Text = SV.Get.EquipmentID_Lane2;

            //
            // Message Type
            //
            txtMessageTypeLogin.Text = SV.Get.MessageTypeLogin;

            txtMessageTypeEquipmentState.Text = SV.Get.MessageTypeEquipmentState;

            txtMessageTypeReflowIn.Text = SV.Get.MessageTypeReflowIn;

            txtMessageTypeReflowOut.Text = SV.Get.MessageTypeReflowOut;

            //
            // MES Login
            //
            chkUseLoginTimeout.Checked = SV.Get.UseLoginTimeout;

            SetLoginTimeoutHours(SV.Get.LoginTimeoutHours);

            chkUseScheduledLogout.Checked = SV.Get.UseScheduledLogout;

            SetAutoLogoutTime(dtpAutoLogoutTime1, SV.Get.AutoLogoutTime1, new TimeSpan(7, 30, 0));

            SetAutoLogoutTime(dtpAutoLogoutTime2, SV.Get.AutoLogoutTime2, new TimeSpan(19, 30, 0));

            //
            // Scanner - Lane1
            //
            txtScannerIPLane1.Text = SV.Get.ScannerIP_Lane1;

            SetScannerPort(numScannerPortLane1, SV.Get.ScannerPort_Lane1);

            //
            // Scanner - Lane2
            //
            txtScannerIPLane2.Text = SV.Get.ScannerIP_Lane2;

            SetScannerPort(numScannerPortLane2, SV.Get.ScannerPort_Lane2);

            ApplyLaneSetting();

            ApplyLoginSetting();
        }

        private void SetScannerPort(NumericUpDown control, int port)
        {
            if (port < control.Minimum)
            {
                port = (int)control.Minimum;
            }
            else if (port > control.Maximum)
            {
                port = (int)control.Maximum;
            }

            control.Value = port;
        }

        private void ApplyLaneSetting()
        {
            bool lane2Enabled =! _disableLane2;

            lblEquipmentIDLane2.Enabled = lane2Enabled;

            txtEquipmentIDLane2.Enabled = lane2Enabled;

            lblScannerIPLane2.Enabled = lane2Enabled;

            txtScannerIPLane2.Enabled = lane2Enabled;

            lblScannerPortLane2.Enabled = lane2Enabled;

            numScannerPortLane2.Enabled = lane2Enabled;
        }

        /// <summary>
        /// 현재 UI에 입력되어 있는 값을
        /// SV에 저장한다.
        /// </summary>
        private bool SaveSettings()
        {
            if (chkUseMES.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtServerURL.Text))
                {
                    MessageBox.Show(
                        "MES Server URL is required.",
                        "NAMUGA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtServerURL.Focus();

                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtEquipmentIDLane1.Text))
                {
                    MessageBox.Show(
                        "Equipment ID is required.",
                        "NAMUGA",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtEquipmentIDLane1.Focus();

                    return false;
                }
            }

            SV.Get.MESEnabled = chkUseMES.Checked;

            //
            // MES
            //
            SV.Get.ServerURL = txtServerURL.Text.Trim();

            string logDirectory = txtLogDirectory.Text.Trim();

            if (string.IsNullOrWhiteSpace(logDirectory))
            {
                logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NAMUGALog");
            }

            try
            {
                Directory.CreateDirectory(logDirectory);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Log Directory cannot be created.\r\n\r\n" + ex.Message, "NAMUGA",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtLogDirectory.Focus();

                return false;
            }

            SV.Get.LogDirectory = logDirectory;

            SV.Get.EquipmentID_Lane1 = txtEquipmentIDLane1.Text.Trim();

            //
            // Lane2는 듀얼레인일 때만 변경
            //
            if (!_disableLane2)
            {
                SV.Get.EquipmentID_Lane2 = txtEquipmentIDLane2.Text.Trim();
            }

            //
            // Message Type
            //
            SV.Get.MessageTypeLogin = txtMessageTypeLogin.Text.Trim();

            SV.Get.MessageTypeEquipmentState = txtMessageTypeEquipmentState.Text.Trim();

            SV.Get.MessageTypeReflowIn = txtMessageTypeReflowIn.Text.Trim();

            SV.Get.MessageTypeReflowOut = txtMessageTypeReflowOut.Text.Trim();

            //
            // Scanner - Lane1
            //
            SV.Get.ScannerIP_Lane1 = txtScannerIPLane1.Text.Trim();

            SV.Get.ScannerPort_Lane1 = (int)numScannerPortLane1.Value;

            //
            // Scanner - Lane2
            //
            if (!_disableLane2)
            {
                SV.Get.ScannerIP_Lane2 = txtScannerIPLane2.Text.Trim();

                SV.Get.ScannerPort_Lane2 = (int)numScannerPortLane2.Value;
            }

            //
            /// MES Login
            //
            SV.Get.UseLoginTimeout = chkUseLoginTimeout.Checked;

            SV.Get.LoginTimeoutHours = (int)numLoginTimeoutHours.Value;

            SV.Get.UseScheduledLogout = chkUseScheduledLogout.Checked;

            SV.Get.AutoLogoutTime1 = dtpAutoLogoutTime1.Value.ToString("HH:mm");

            SV.Get.AutoLogoutTime2 = dtpAutoLogoutTime2.Value.ToString("HH:mm");


            SV.Set();

            return true;
        }

        private void SetLoginTimeoutHours(int hours)
        {
            if (hours < numLoginTimeoutHours.Minimum)
            {
                hours = (int)numLoginTimeoutHours.Minimum;
            }
            else if (hours > numLoginTimeoutHours.Maximum)
            {
                hours = (int)numLoginTimeoutHours.Maximum;
            }

            numLoginTimeoutHours.Value = hours;
        }

        private void SetAutoLogoutTime(DateTimePicker control, string value, TimeSpan defaultTime)
        {
            TimeSpan time;

            if (!TimeSpan.TryParse(value, out time))
            {
                time = defaultTime;
            }

            control.Value = DateTime.Today.Add(time);
        }

        private void ApplyLoginSetting()
        {
            numLoginTimeoutHours.Enabled = chkUseLoginTimeout.Checked;

            dtpAutoLogoutTime1.Enabled = chkUseScheduledLogout.Checked;

            dtpAutoLogoutTime2.Enabled = chkUseScheduledLogout.Checked;
        }
        #endregion


        #region Button Event

        /// <summary>
        /// 설정값을 저장하고 Form을 닫는다.
        /// </summary>
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!SaveSettings())
                return;

            DialogResult = DialogResult.OK;

            Close();
        }

        /// <summary>
        /// 변경된 값을 저장하지 않고 Form을 닫는다.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;

            Close();
        }

        #endregion

        private void chkUseLoginTimeout_CheckedChanged(object sender, EventArgs e)
        {
            ApplyLoginSetting();
        }

        private void chkUseScheduledLogout_CheckedChanged(object sender, EventArgs e)
        {
            ApplyLoginSetting();
        }

        private void btnLogDirectory_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                dlg.Description = "Select NAMUGA Log Directory";

                if (!string.IsNullOrWhiteSpace(txtLogDirectory.Text) && Directory.Exists(txtLogDirectory.Text))
                {
                    dlg.SelectedPath = txtLogDirectory.Text;
                }

                if (dlg.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                txtLogDirectory.Text = dlg.SelectedPath;
            }
        }
    }
}
