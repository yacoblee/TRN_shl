using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace LgitClient
{
    public partial class ConfigurationPage : UserControl
    {
        public event Action<string> NotifyMessage;

        protected void OnNotifyMessage(string msg)
        {
            NotifyMessage?.Invoke(msg);
        }

        private IMain _iMain;

        public ConfigurationPage(IMain iMain)
        {
            InitializeComponent();

            _iMain = iMain;

            Visible = false;

        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            LoadConfiguration();
        }

        private void LoadConfiguration()
        {
            btnPassiveMode.Checked = Cfg.Get.PassiveMode;

            txtPsIP.IPAddress = Cfg.Get.PsIP;
            txtPsPort.Value = Cfg.Get.PsPort;

            // 260615 jdh
            txtFsIP.IPAddress = Cfg.Get.FsIP;
            txtFsPort.Value = Cfg.Get.FsPort;
            rdoFsConnection.Checked = Cfg.Get.IsFsConnection;
            rdoPsConnection.Checked = !Cfg.Get.IsFsConnection;

            // 260715 jdh
            lblNowFactoryConnection.Text = Cfg.Get.IsFsConnection ? "Now Server: FS" : "Now Server: PS";
            UpdateUiFsConnection(Cfg.Get.IsFsConnection);

            txtDeviceId.Value = Cfg.Get.DeviceID;
            // 260709 jdh
            txtEqpId.Text = Cfg.Get.EqpId;
            txtModelName.Text = Cfg.Get.ModelName;
            txtSoftRev.Text = Cfg.Get.SoftRev;

            txtT3.Value = Cfg.Get.T3;
            txtT5.Value = Cfg.Get.T5;
            txtT6.Value = Cfg.Get.T6;
            txtT7.Value = Cfg.Get.T7;
            txtT8.Value = Cfg.Get.T8;
            txtRetryCount.Value = Cfg.Get.RetryCount;
            txtLinkTestInterval.Value = Cfg.Get.LinkTestInterval;

            txtEstablishTimeout.Text = Cfg.Get.EcEstablishTimeout;
            txtHeartBeatRate.Text = Cfg.Get.EcHeartBeatRate;
            txtCommState.Text = Cfg.Get.EcCommState;
            txtControlState.Text = Cfg.Get.EcControlState;
            txtOfflineState.Text = Cfg.Get.EcOfflineState;
            txtTimeFormat.Text = Cfg.Get.EcTimeFormat;
            txtOnlineSubState.Text = Cfg.Get.EcOnlineState;
            txtConversationTimeoutCount.Text = Cfg.Get.EcConversationTimeout;

            CmbBcrType.SelectedIndex = (int)Cfg.Get.BcrType;
            CbbLine.SelectedIndex = (int)Cfg.Get.Line;
        }

        // 260730 jdh
        // PS <-> FS 서버 변환 했는지 여부
        private bool IsPsFsChanged { get; set; } = false;

        private void SaveConfiguration()
        {
            var ecChanged = false;

            Cfg.Get.PassiveMode = btnPassiveMode.Checked;
            Cfg.Get.PsIP = txtPsIP.IPAddress;
            Cfg.Get.PsPort = txtPsPort.Value.ToInt();

            // 260615 jdh
            Cfg.Get.FsIP = txtFsIP.IPAddress;
            Cfg.Get.FsPort = txtFsPort.Value.ToInt();

            // 260730 jdh
            // 값 변환을 했으면 IsPsFsChanged = true
            if (Cfg.Get.IsFsConnection != rdoFsConnection.Checked) { IsPsFsChanged = true; }

            Cfg.Get.IsFsConnection = rdoFsConnection.Checked;

            Cfg.Get.DeviceID = txtDeviceId.Value.ToInt();

            // 260709 jdh
            Cfg.Get.EqpId = txtEqpId.Text;
            Cfg.Get.ModelName = txtModelName.Text;
            Cfg.Get.SoftRev = txtSoftRev.Text;
            Cfg.Get.T3 = txtT3.Value.ToInt();
            Cfg.Get.T5 = txtT5.Value.ToInt();
            Cfg.Get.T6 = txtT6.Value.ToInt();
            Cfg.Get.T7 = txtT7.Value.ToInt();
            Cfg.Get.T8 = txtT8.Value.ToInt();
            Cfg.Get.RetryCount = txtRetryCount.Value.ToInt();
            Cfg.Get.LinkTestInterval = txtLinkTestInterval.Value.ToInt();

            if (Cfg.Get.EcEstablishTimeout != txtEstablishTimeout.Text) ecChanged |= true;
            if (Cfg.Get.EcHeartBeatRate != txtHeartBeatRate.Text) ecChanged |= true;
            if (Cfg.Get.EcCommState != txtCommState.Text) ecChanged |= true;
            if (Cfg.Get.EcControlState != txtControlState.Text) ecChanged |= true;
            if (Cfg.Get.EcOfflineState != txtOfflineState.Text) ecChanged |= true;
            if (Cfg.Get.EcTimeFormat != txtTimeFormat.Text) ecChanged |= true;
            if (Cfg.Get.EcOnlineState != txtOnlineSubState.Text) ecChanged |= true;
            if (Cfg.Get.EcConversationTimeout != txtConversationTimeoutCount.Text) ecChanged |= true;

            Cfg.Get.EcEstablishTimeout = txtEstablishTimeout.Text;
            Cfg.Get.EcHeartBeatRate = txtHeartBeatRate.Text;
            Cfg.Get.EcCommState = txtCommState.Text;
            Cfg.Get.EcControlState = txtControlState.Text;
            Cfg.Get.EcOfflineState = txtOfflineState.Text;
            Cfg.Get.EcOnlineState = txtOnlineSubState.Text;
            Cfg.Get.EcTimeFormat = txtTimeFormat.Text;
            Cfg.Get.EcConversationTimeout = txtConversationTimeoutCount.Text;
            Cfg.Get.BcrType = (BCRTYPE)CmbBcrType.SelectedIndex;
            Cfg.Get.Line = (LINE)CbbLine.SelectedIndex;
            Cfg.Set();

            if (Cfg.Get.IsFsConnection)
            {
                _iMain.SetSvValue(SvidFs.EquipmentName, Cfg.Get.ModelName);
                _iMain.SetSvValue(SvidFs.EquipmentSoftRevision, Cfg.Get.SoftRev);
                lblNowFactoryConnection.Text = "Now Server: FS";
            }
            else
            {
                _iMain.SetSvValue(SvidPs.EquipmentModelName, Cfg.Get.ModelName);
                _iMain.SetSvValue(SvidPs.EquipmentSoftRevision, Cfg.Get.SoftRev);
                lblNowFactoryConnection.Text = "Now Server: PS";
            }

            if (ecChanged)
            {
                _iMain.StartECChangedByOperator();
            }

            Debugs.Get.LgitGm.Info(new { cfg = Cfg.Get.ToJson() });

            OnNotifyMessage("설정이 저장되었습니다.");
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            var dialog = new MsgBox("TSM", Languages.Langs.WouldYouLikeToSaveThisSettings, Languages.Langs.yes, Languages.Langs.no);
            var res = dialog.ShowDialog();
            if (res == MsgBoxResult.B2)
            {
                return;
            }

            SaveConfiguration();

            // 260730 jdh
            // FS의 경우 재연결하기 전 물어보기 추가
            if (Cfg.Get.IsFsConnection)
            {
                if (MessageBox.Show("Restart Gem Socket, BCR Scanner?", "Restart", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    _iMain.RestartGemSocket();
                    _iMain.RestartBCR();
                }
                else
                {
                    // 젬 소켓을 재시작안했지만 값은 변경하였을 경우
                    if (IsPsFsChanged)
                    {
                        // 서버 표시해주는거 원복
                        Cfg.Get.IsFsConnection = !Cfg.Get.IsFsConnection;
                        Cfg.Set();

                        IsPsFsChanged = false;
                        _iMain.SetSvValue(SvidFs.EquipmentName, Cfg.Get.ModelName);
                        _iMain.SetSvValue(SvidFs.EquipmentSoftRevision, Cfg.Get.SoftRev);

                        rdoFsConnection.Checked = Cfg.Get.IsFsConnection;
                        if (Cfg.Get.IsFsConnection)
                        {
                            lblNowFactoryConnection.Text = "Now Server: FS";
                        }
                        else
                        {
                            lblNowFactoryConnection.Text = "Now Server: PS";
                        }
                        UpdateUiFsConnection(rdoFsConnection.Checked);
                    }
                }
            }
            else
            {
                _iMain.RestartGemSocket();
                _iMain.RestartBCR();
            }
        }

        private void btnActiveMode_CheckedChanged(object sender, EventArgs e)
        {
            Debugs.Get.LgitGm.Info("Active Mode button clicked");
            OnNotifyMessage("ACTIVE 버튼이 눌렸습니다.");
        }

        private void btnPassiveMode_CheckedChanged(object sender, EventArgs e)
        {
            Debugs.Get.LgitGm.Info("Passive Mode button clicked");
            OnNotifyMessage("PASSIVE 버튼이 눌렸습니다.");
        }

        public void UpdateData()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(UpdateData));
            }
            else
            {
                txtEstablishTimeout.Text = Cfg.Get.EcEstablishTimeout;
                txtHeartBeatRate.Text = Cfg.Get.EcHeartBeatRate;
                txtCommState.Text = Cfg.Get.EcCommState;
                txtControlState.Text = Cfg.Get.EcControlState;
                txtOfflineState.Text = Cfg.Get.EcOfflineState;
                txtTimeFormat.Text = Cfg.Get.EcTimeFormat;
                txtOnlineSubState.Text = Cfg.Get.EcOnlineState;
                txtConversationTimeoutCount.Text = Cfg.Get.EcConversationTimeout;
            }
        }

        private void BtnShowDialog_BcrSettings_Click(object sender, EventArgs e)
        {
            _iMain?.ShowDialog_BcrSettings((BCRTYPE)CmbBcrType.SelectedIndex);
        }

        private void rdoFsConnection_Click(object sender, EventArgs e)
        {
            UpdateUiFsConnection(rdoFsConnection.Checked);
        }

        private void rdoPsConnection_Click(object sender, EventArgs e)
        {
            UpdateUiFsConnection(rdoFsConnection.Checked);
        }

        public void UpdateUiFsConnection(bool isFsConnection)
        {
            if (isFsConnection)
            {
                rdoFsConnection.BackColor = Color.DarkGreen;
                lblFsIpAddress.BackColor = Color.DarkGreen;
                lblFsPort.BackColor = Color.DarkGreen;
                rdoPsConnection.BackColor = Color.Tomato;
                lblPsIpAddress.BackColor = Color.Tomato;
                lblPsPort.BackColor = Color.Tomato;
            }
            else
            {
                rdoPsConnection.BackColor = Color.DarkGreen;
                lblPsIpAddress.BackColor = Color.DarkGreen;
                lblPsPort.BackColor = Color.DarkGreen;
                rdoFsConnection.BackColor = Color.Tomato;
                lblFsIpAddress.BackColor = Color.Tomato;
                lblFsPort.BackColor = Color.Tomato;
            }
        }

    }
}
