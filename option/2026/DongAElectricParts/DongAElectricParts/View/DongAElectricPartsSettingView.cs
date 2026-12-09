using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Threading;
using System.Windows.Forms;
using DongAElectricParts.Config;
using DongAElectricParts.Model;

namespace DongAElectricParts.View
{
    public partial class DongAElectricPartsSettingView : Form
    {
        public event EventHandler<bool> MesUsedChanged;
        public event EventHandler<bool> BarcodeUsedChanged;


        private void CognexView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void BtnConnect_Click(object sender, EventArgs e)
        {
            if (!_model.CognexModel.IsConnect) { Connect(); }
            else { Disconnect(); }
            OnMesUsedChanged(_config.UseMes);
            OnBarcodeUsedChanged(_config.UseBarcode);
        }

        private void _cognex_ConnectStateChanged(object sender, bool isConnect)
        {
            UpdateUiConnected(isConnect);
        }

        private DongAElectricPartsModel _model;
        private DongAElectricPartsConfig _config;

        public DongAElectricPartsSettingView(DongAElectricPartsModel model)
        {
            InitializeComponent();

            _config = DongAElectricPartsConfig.Get;

            // Cognex Model
            _model = model;
            _model.CognexModel.ConnectStateChanged += _cognex_ConnectStateChanged;
        }
        private void InitializeUi()
        {
            UpdateUiConnected(_model.CognexModel.IsConnect);

            ChkUseMes.Checked = _config.UseMes;
            ChkUseBarcode.Checked = _config.UseBarcode;
            CmbModelName.SelectedIndex = _config.ModelNameIndex;
            string[] portNames = SerialPort.GetPortNames();
            CmbPortName.Items.Clear();
            if (portNames.Length > 0)
            {
                CmbPortName.Items.AddRange(portNames);
                if (portNames.Contains(_config.PortName))
                {
                    CmbPortName.Text = _config.PortName;
                }
                else
                {
                    CmbPortName.Text = "";
                }
            }
            CmbBaudRate.SelectedIndex = _config.BaudRateIndex;
            CmbDataBits.SelectedIndex = _config.DataBitsIndex;
            CmbParity.SelectedIndex = _config.ParityIndex;
            CmbStopBits.SelectedIndex = _config.StopBitsIndex;
            NumModelStringLength.Value = _config.ModelStringLength;
            NumScanErrorCount.Value = _config.ScanErrorCount;
        }
        private void Save()
        {
            _config.UseMes = ChkUseMes.Checked;
            _config.UseBarcode = ChkUseBarcode.Checked;
            _config.ModelNameIndex = CmbModelName.SelectedIndex;
            _config.PortName = CmbPortName.Text;
            _config.BaudRateIndex = CmbBaudRate.SelectedIndex;
            _config.DataBitsIndex = CmbDataBits.SelectedIndex;
            _config.ParityIndex = CmbParity.SelectedIndex;
            _config.StopBitsIndex = CmbStopBits.SelectedIndex;
            _config.ModelStringLength = (int)NumModelStringLength.Value;
            _config.ScanErrorCount = (int)NumScanErrorCount.Value;
            DongAElectricPartsConfig.Set();
            OnMesUsedChanged(_config.UseMes);
            OnBarcodeUsedChanged(_config.UseBarcode);
        }
        private void OnMesUsedChanged(bool useBarcode)
        {
            MesUsedChanged?.Invoke(this, useBarcode);
        }
        private void OnBarcodeUsedChanged(bool useBarcode)
        {
            BarcodeUsedChanged?.Invoke(this, useBarcode);
        }
        private void Connect()
        {
            _config.UseMes = ChkUseMes.Checked;
            _config.UseBarcode = ChkUseBarcode.Checked;
            _config.PortName = CmbPortName.Text;
            _config.BaudRateIndex = CmbBaudRate.SelectedIndex;
            _config.DataBitsIndex = CmbDataBits.SelectedIndex;
            _config.ParityIndex = CmbParity.SelectedIndex;
            _config.StopBitsIndex = CmbStopBits.SelectedIndex;
            _config.ModelStringLength = (int)NumModelStringLength.Value;
            _config.ScanErrorCount = (int)NumScanErrorCount.Value;

            _model.CognexModel.Connect();
        }
        private void Disconnect()
        {
            _model.CognexModel.Disconnect();
        }

        public void UpdateUiConnected(bool isConnect)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiConnected(isConnect); }));
                    return;
                }

                CmbModelName.Enabled = !isConnect;
                CmbPortName.Enabled = !isConnect;
                CmbBaudRate.Enabled = !isConnect;
                CmbDataBits.Enabled = !isConnect;
                CmbParity.Enabled = !isConnect;
                CmbStopBits.Enabled = !isConnect;
                NumModelStringLength.Enabled = !isConnect;
                NumScanErrorCount.Enabled = !isConnect;
                BtnConnect.Text = isConnect ? "Disconnect" : "Connect";
            }
            catch (Exception) { }
        }

        private void DongAElectricPartsCognexView_Load(object sender, EventArgs e)
        {
            InitializeUi();
        }
    }
}
