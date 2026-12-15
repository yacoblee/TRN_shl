using DongAElectricParts.Config;
using DongAElectricParts.Model;
using DongAElectricParts.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DongAElectricParts
{
    public partial class DongAElectricPartsView : Form
    {
        // X키 누를 수 없게
        private const int MF_BYCOMMAND = 0x00000000;
        private const int MF_GRAYED = 0x00000001;
        private const int SC_CLOSE = 0xF060;
        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);
        [DllImport("user32.dll")]
        private static extern bool EnableMenuItem(IntPtr hMenu, int uIDEnableItem, int uEnable);

        private DongAElectricPartsModel _model;

        public DongAElectricPartsSettingView CognexView { get; set; }

        public DongAElectricPartsView(DongAElectricPartsModel model)
        {
            InitializeComponent();
            _model = model;
            _model.LogOccurred += _model_LogOccurred;
            _model.CognexModel.ModelCodeChanged += _model_ModelCodeChanged;
            _model.CognexModel.ConnectStateChanged += CognexModel_ConnectStateChanged;
        }

        private void CognexModel_ConnectStateChanged(object sender, bool isConnect)
        {
            UpdateUiScannerConnectStateChanged(isConnect);
        }

        private void _model_LogOccurred(object sender, string log)
        {
            WriteLog(log);
        }
        private void _model_ModelCodeChanged(object sender, string modelCode)
        {
            UpdateUiBarcodeChange(modelCode);
        }
        private void UpdateUiBarcodeChange(string barcode)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiBarcodeChange(barcode); }));
                    return;
                }

                LblModelCode.Text = barcode;
            }
            catch (Exception) { }
        }

        private void UpdateUiScannerConnectStateChanged(bool isConnect)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiScannerConnectStateChanged(isConnect); }));
                    return;
                }
                LblScannerConnectState.BackColor = isConnect ? Color.LightGreen : Color.LightCoral;
                LblScannerConnectState.Text = isConnect ? "SCANNER CONNECTED" : "SCANNER DISCONNECTED";
            }
            catch (Exception) { }
        }
        public void WriteLog(string log)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { WriteLog(log); }));
                    return;
                }

                dgvLog.Rows.Insert(0, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}", log);
                if (dgvLog.Rows.Count > 100) { dgvLog.Rows.RemoveAt(dgvLog.Rows.Count - 1); }
                //SaveLog(log);
            }
            catch (Exception) { }
        }

        private void DongAElectricPartsView_Load(object sender, EventArgs e)
        {
            // X키 누를 수 없게
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            EnableMenuItem(hMenu, SC_CLOSE, MF_BYCOMMAND | MF_GRAYED);

            UpdateUiMesUsedChange(DongAElectricPartsConfig.Get.UseMes);
            UpdateUiScannerUsedChange(DongAElectricPartsConfig.Get.UseBarcode);
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DongAElectricPartsSettingView settingView = new DongAElectricPartsSettingView(_model);
            settingView.MesUsedChanged += settingView_UseMesChanged;
            settingView.BarcodeUsedChanged += settingView_UseBarcodeChanged;
            settingView.Show();
        }

        private void settingView_UseMesChanged(object sender, bool useMes)
        {
            UpdateUiMesUsedChange(useMes);
        }
        private void UpdateUiMesUsedChange(bool used)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiMesUsedChange(used); }));
                    return;
                }

                LblMesUsed.BackColor = used ? Color.LightGreen : Color.LightCoral;
                LblMesUsed.Text = used ? "MES USED" : "MES NOT USED";
                WriteLog($"MES State: [{(used ? "Use" : "Not Used")}]");
                _model.UseMesStateChange(used);
            }
            catch (Exception) { }
        }
        private void settingView_UseBarcodeChanged(object sender, bool useBarcode)
        {
            UpdateUiScannerUsedChange(useBarcode);
        }
        private void UpdateUiScannerUsedChange(bool used)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiScannerUsedChange(used); }));
                    return;
                }

                LblScannerUsed.BackColor = used ? Color.LightGreen : Color.LightCoral;
                LblScannerUsed.Text = used ? "SCANNER USED" : "SCANNER NOT USED";
            }
            catch (Exception) { }
        }
        private void BtnRescan_Click(object sender, EventArgs e)
        {
            if (_model.CognexModel.IsConnect)
            {
                _model.CognexModel.Rescan();
            }
        }

        private void BtnManualBarcodeInput_Click(object sender, EventArgs e)
        {
            DongAElectricPartsManualBarcodeInputView barcodeInputView = new DongAElectricPartsManualBarcodeInputView();
            barcodeInputView.CultureInfo = _model.CultureInfo;
            barcodeInputView.ManualBarcodeEntered += BarcodeInputView_ManualBarcodeEntered;
            barcodeInputView.Show();
        }
        private void BarcodeInputView_ManualBarcodeEntered(object sender, string barcode)
        {
            _model.CognexModel.ManualBarcodeInput(barcode);
        }
    }
}
