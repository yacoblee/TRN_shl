using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace MOBIS.UI
{
    public partial class UiForm_Settings : Form
    {
        public event TEvent<bool, bool, bool> Applied;

        public UiForm_Settings()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            uiCbx_PortName.Items.Clear();
            uiCbx_PortName.Items.AddRange(System.IO.Ports.SerialPort.GetPortNames());

            uiChk_UseMES.Checked = SV.Get().MESEnabled;

            uiChk_UseEthernet.Checked = SV.Get().UseEthernet;

            uiGrp_ScannerEthernet.Enabled = uiChk_UseMES.Checked && SV.Get().UseEthernet;
            uiGrp_ScannerSerial.Enabled = uiChk_UseMES.Checked && !SV.Get().UseEthernet;

            uiGrp_Equipment.Enabled = uiChk_UseMES.Checked;
            uiGrp_Message.Enabled = uiChk_UseMES.Checked;
            uiGrp_Network.Enabled = uiChk_UseMES.Checked;

            uiRdo_ActiveSocket.Checked = SV.Get().SocketType == SOCKET_TYPE.ACTIVE;
            uiRdo_PassiveSocket.Checked = SV.Get().SocketType == SOCKET_TYPE.PASSIVE;

            uiRdo_SingleLane.Checked = SV.Get().LaneType == LANE_TYPE.SINGLE;
            uiRdo_DualLane.Checked = SV.Get().LaneType == LANE_TYPE.DUAL;

            //uiTxt_BarcodeIPAddress.Text = SV.Get().BarcodeIPAddress;
            //uiTxt_BarcodePort.Text = SV.Get().BarcodePort;
            uiTxt_ScannerIPAddress.Text = SV.Get().BarcodeIPAddress;
            uiTxt_ScannerPort.Text = SV.Get().BarcodePort;

            uiCbx_PortName.SelectedText = SV.Get().RS232C_PortName;
            uiCbx_BaudRate.SelectedText = SV.Get().RS232C_BaudRate.ToString();

            uiTxt_IPAddress.Text = SV.Get().IPAddress;
            uiTxt_Port.Text = SV.Get().Port;
            uiTxt_T3.Text = SV.Get().T3;
            uiTxt_MsgID.Text = SV.Get().MessageID;
            uiTxt_FacID.Text = SV.Get().FactoryID;
            uiTxt_LineID.Text = SV.Get().LineID;
            uiTxt_OperID.Text = SV.Get().OperID;
            uiTxt_FrontID.Text = SV.Get().EquipmentID1;
            uiTxt_RearID.Text = SV.Get().EquipmentID2;

            uiTxt_IPAddress.Enabled = uiRdo_ActiveSocket.Checked;
            uiTxt_RearID.Enabled = uiRdo_DualLane.Checked;
        }

        private void uiRdo_ActiveSocket_CheckedChanged(object sender, EventArgs e)
        {
            uiTxt_IPAddress.Enabled = true;
        }

        private void uiRdo_PassiveSocket_CheckedChanged(object sender, EventArgs e)
        {
            uiTxt_IPAddress.Enabled = false;
        }

        private void uiRdo_SingleLane_CheckedChanged(object sender, EventArgs e)
        {
            uiTxt_RearID.Enabled = false;
        }

        private void uiRdo_DualLane_CheckedChanged(object sender, EventArgs e)
        {
            uiTxt_RearID.Enabled = true;
        }

        private void uiBtn_Apply_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you change the setting values?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            var willMESEnabledChanged = false;
            var willRestartBarcode = false;
            var willRestart = false;

            if (SV.Get().MESEnabled != uiChk_UseMES.Checked)
            {
                willMESEnabledChanged = true;
                SV.Get().MESEnabled = uiChk_UseMES.Checked;
            }

            if (SV.Get().UseEthernet != uiChk_UseEthernet.Checked)
            {
                willRestartBarcode = true;
                SV.Get().UseEthernet = uiChk_UseEthernet.Checked;
            }

            if (SV.Get().UseEthernet)
            {
                if (SV.Get().BarcodeIPAddress != uiTxt_ScannerIPAddress.Text)
                {
                    willRestartBarcode = true;
                    SV.Get().BarcodeIPAddress = uiTxt_ScannerIPAddress.Text;
                }

                if (SV.Get().BarcodePort != uiTxt_ScannerPort.Text)
                {
                    willRestartBarcode = true;
                    SV.Get().BarcodePort = uiTxt_ScannerPort.Text;
                }
            }
            else
            {
                if (SV.Get().RS232C_PortName != uiCbx_PortName.Text)
                {
                    willRestartBarcode = true;
                    SV.Get().RS232C_PortName = uiCbx_PortName.Text;
                }
                if (SV.Get().RS232C_BaudRate.ToString() != uiCbx_BaudRate.Text)
                {
                    willRestartBarcode = true;
                    SV.Get().RS232C_BaudRate = uiCbx_BaudRate.Text.ToInt();
                }
            }

            if (( SV.Get().SocketType == SOCKET_TYPE.ACTIVE ) != uiRdo_ActiveSocket.Checked)
            {
                willRestart = true;
                SV.Get().SocketType = uiRdo_ActiveSocket.Checked ? SOCKET_TYPE.ACTIVE : SOCKET_TYPE.PASSIVE;
            }
            if (SV.Get().IPAddress != uiTxt_IPAddress.Text)
            {
                willRestart = true;
                SV.Get().IPAddress = uiTxt_IPAddress.Text;
            }
            if (SV.Get().Port != uiTxt_Port.Text)
            {
                willRestart = true;
                SV.Get().Port = uiTxt_Port.Text;
            }
            if (SV.Get().T3 != uiTxt_T3.Text)
            {
                willRestart = true;
                SV.Get().T3 = uiTxt_T3.Text;
            }

            SV.Get().MessageID = uiTxt_MsgID.Text;
            SV.Get().FactoryID = uiTxt_FacID.Text;
            SV.Get().LineID = uiTxt_LineID.Text;
            SV.Get().OperID = uiTxt_OperID.Text;

            SV.Get().LaneType = uiRdo_SingleLane.Checked ? LANE_TYPE.SINGLE : LANE_TYPE.DUAL;
            SV.Get().EquipmentID1 = uiTxt_FrontID.Text;
            SV.Get().EquipmentID2 = uiTxt_RearID.Text;

            SV.Set();

            Applied?.Invoke(this, willMESEnabledChanged, willRestartBarcode, willRestart);

            this.DialogResult = DialogResult.OK;
            Close();
        }

        private void uiChk_UseMES_CheckedChanged(object sender, EventArgs e)
        {
            uiGrp_Equipment.Enabled = uiChk_UseMES.Checked;
            uiGrp_Message.Enabled = uiChk_UseMES.Checked;
            uiGrp_Network.Enabled = uiChk_UseMES.Checked;

            uiGrp_ScannerEthernet.Enabled = uiChk_UseMES.Checked && uiChk_UseEthernet.Checked;
            uiGrp_ScannerSerial.Enabled = uiChk_UseMES.Checked && !uiChk_UseEthernet.Checked;
        }

        private void uiChk_UseEthernet_CheckedChanged(object sender, EventArgs e)
        {
            uiGrp_ScannerEthernet.Enabled = uiChk_UseEthernet.Checked;
            uiGrp_ScannerSerial.Enabled = !uiChk_UseEthernet.Checked;
        }
    }
}
