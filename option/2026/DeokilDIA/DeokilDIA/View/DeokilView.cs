using DeokilDIA.Lib;
using DeokilDIA.Model;
using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DeokilDIA.View
{
    public partial class DeokilView : Form
    {
        private const int MF_BYCOMMAND = 0x00000000;
        private const int MF_GRAYED = 0x00000001;
        private const int SC_CLOSE = 0xF060;

        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);
        [DllImport("user32.dll")]
        private static extern bool EnableMenuItem(IntPtr hMenu, int uIDEnableItem, int uEnable);

        private DeokilModel _deokil;
        private System.Timers.Timer _tmrProgramTime;

        public DeokilView(DeokilModel deokil)
        {
            InitializeComponent();
            IntPtr hMenu = GetSystemMenu(Handle, false);
            EnableMenuItem(hMenu, SC_CLOSE, MF_BYCOMMAND | MF_GRAYED);

            _deokil = deokil;
            _deokil.LogOccurred += Deokil_LogOccurred;
            _deokil.AlarmOccurred += Deokil_AlarmOccurred;
            _deokil.AlarmRemoved += Deokil_AlarmRemoved;
            _deokil.WriteBarcode += Deokil_WriteBarcode;
            _deokil.ClearBarcode += Deokil_ClearBarcode;
            _deokil.ScannerStartStateChanged += Deokil_ScannerStartStateChanged;
            _deokil.ScannerConnectStateChanged += Deokil_ScannerConnectStateChanged;
            _deokil.MesStartStateChanged += Deokil_MesStartStateChanged;
            _deokil.MesConnectStateChanged += Deokil_MesConnectStateChanged;
            _deokil.MesDataReceived += Deokil_MesDataReceived;
            _deokil.Mes.LoginStateChanged += Deokil_MesLoginStateChanged;
            _deokil.Mes.EquipmentListChanged += Deokil_MesEquipmentListChanged;

            InitializeUi();

            UpdateUiDateTime();
            _tmrProgramTime = new System.Timers.Timer();
            _tmrProgramTime.Interval = 1000;
            _tmrProgramTime.Elapsed += TmrProgramTime_Elapsed;
            _tmrProgramTime.Start();
        }

        private void DeokilView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_tmrProgramTime != null && _tmrProgramTime.Enabled) { _tmrProgramTime.Stop(); }

            if (_deokil != null)
            {
                _deokil.LogOccurred -= Deokil_LogOccurred;
                _deokil.AlarmOccurred -= Deokil_AlarmOccurred;
                _deokil.AlarmRemoved -= Deokil_AlarmRemoved;
                _deokil.WriteBarcode -= Deokil_WriteBarcode;
                _deokil.ClearBarcode -= Deokil_ClearBarcode;
                _deokil.ScannerStartStateChanged -= Deokil_ScannerStartStateChanged;
                _deokil.ScannerConnectStateChanged -= Deokil_ScannerConnectStateChanged;
                _deokil.MesStartStateChanged -= Deokil_MesStartStateChanged;
                _deokil.MesConnectStateChanged -= Deokil_MesConnectStateChanged;
                _deokil.MesDataReceived -= Deokil_MesDataReceived;
                _deokil.Mes.LoginStateChanged -= Deokil_MesLoginStateChanged;
                _deokil.Mes.EquipmentListChanged -= Deokil_MesEquipmentListChanged;
            }
        }
        private void MesSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form ownedForm in OwnedForms)
            {
                if (ownedForm is DeokilMesView)
                {
                    ownedForm.Activate();
                    return;
                }
            }

            DeokilMesView mesView = new DeokilMesView(_deokil.Mes);
            mesView.StartPosition = FormStartPosition.Manual;
            // 26.06.25 ssy MES 설정창 위치
            // MMI 화면을 덮지 않도록 Deokil MES 모니터링 창 안쪽에 owned window로 띄운다.
            int x = Left + Math.Max(8, (Width - mesView.Width) / 2);
            int y = Top + 60;
            mesView.Location = new Point(x, y);
            mesView.Show(this);
        }
        private void ScannerSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form ownedForm in OwnedForms)
            {
                if (ownedForm is DeokilScannerView)
                {
                    ownedForm.Activate();
                    return;
                }
            }

            DeokilScannerView scannerView = new DeokilScannerView(_deokil.Scanner);
            scannerView.StartPosition = FormStartPosition.Manual;
            int x = Left + Math.Max(8, (Width - scannerView.Width) / 2);
            int y = Top + 60;
            scannerView.Location = new Point(x, y);
            scannerView.Show(this);
        }
        private void btntxtAlarmLogPathSet_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtAlarmLogPath.Text = fbd.SelectedPath;
                }
            }
        }
        private void btnLogPathSet_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtLogPath.Text = fbd.SelectedPath;
                }
            }
        }
        private void btnRemoveAlarm_Click(object sender, EventArgs e)
        {
            _deokil.RemoveAlarm();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void tsmLogClear_Click(object sender, EventArgs e)
        {
            UpdateUiLogClear();
        }
        private void TmrProgramTime_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            UpdateUiDateTime();
        }
        private void Deokil_AlarmRemoved(object sender, EventArgs e)
        {
            UpdateUiRemoveAlarm();
        }
        private void Deokil_WriteBarcode(object sender, string e)
        {
            UpdateUiBarcode(e);
        }
        private void Deokil_ClearBarcode(object sender, EventArgs e)
        {
            UpdateUiClearBarcode();
        }
        private void Deokil_LogOccurred(object sender, string e)
        {
            UpdateUiWriteLog(e);
        }
        private void Deokil_ScannerStartStateChanged(object sender, EventArgs e)
        {
            UpdateUiScanner();
        }
        private void Deokil_ScannerConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiScanner();
        }
        private void Deokil_AlarmOccurred(object sender, DeokilAlarm e)
        {
            UpdateUiWriteAlarm(e);
        }
        private void Deokil_MesStartStateChanged(object sender, EventArgs e)
        {
            UpdateUiMes();
        }
        private void Deokil_MesConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiMes();
        }
        private void Deokil_MesDataReceived(object sender, string e)
        {
            UpdateUiWriteLog($"MES Inspection Return: {e}");
        }
        private void Deokil_MesLoginStateChanged(object sender, DeokilMesLoginInfo e)
        {
            UpdateUiMes();
        }
        private void Deokil_MesEquipmentListChanged(object sender, EventArgs e)
        {
            UpdateUiMes();
        }

        private void InitializeUi()
        {
            if (IsDisposed) { return; }

            try
            {
                // 26.06.25 ssy 덕일 산업 MES 화면 정리
                // 작업자 화면에는 내부 TR 코드를 숨기고, host 설비조회/바코드구분/작업자/오류 메시지를 우선 표시한다.
                groupBox5.Text = "DIMES";
                label1.Text = "Equipment ID";
                label2.Text = "Barcode Type";
                label11.Text = "Operator";
                label12.Text = "Barcode Status";
                txtSide.Text = "";
                txtSubBarcode1.Text = "";
                txtSubBarcode2.Text = "";

                if (_deokil.IsAlarmState)
                {
                    UpdateUiWriteAlarm(new DeokilAlarm(DeokilAlarmInfo.None, "A saved interface alarm is active."));
                }

                txtAlarmLogPath.Text = _deokil.AlarmLogPath;
                chkUseLog.Checked = _deokil.UseLog;
                txtLogPath.Text = _deokil.LogPath;

                UpdateUiMes();
                UpdateUiScanner();
            }
            catch (Exception) { }
        }
        private void UpdateUiDateTime()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiDateTime(); }));
                    return;
                }

                txtDateTime.Text = $"{DateTime.Now:yyyyMMddHHmmss}";
            }
            catch (Exception) { }
        }
        private void UpdateUiRemoveAlarm()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiRemoveAlarm(); }));
                    return;
                }

                txtAlarm.Text = "";
                txtAlarm.BackColor = Color.DimGray;
            }
            catch (Exception) { }
        }
        private void UpdateUiWriteLog(string log)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiWriteLog(log); }));
                    return;
                }

                dgvLog.Rows.Insert(0, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}", log);
                if (dgvLog.Rows.Count > 100) { dgvLog.Rows.RemoveAt(dgvLog.Rows.Count - 1); }
            }
            catch (Exception) { }
        }
        private void UpdateUiWriteAlarm(DeokilAlarm alarm)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiWriteAlarm(alarm); }));
                    return;
                }

                txtAlarm.Text = string.IsNullOrEmpty(alarm.Message) ? $"{alarm.AlarmInfo}" : alarm.Message;
                txtAlarm.BackColor = Color.Crimson;

                dgvLog.Rows.Insert(0, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}", alarm.Message);
                if (dgvLog.Rows.Count > 100) { dgvLog.Rows.RemoveAt(dgvLog.Rows.Count - 1); }
            }
            catch (Exception) { }
        }
        private void UpdateUiMes()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiMes(); }));
                    return;
                }

                txtEquipmentId.Text = _deokil.Mes.SelectedEquipmentText;
                txtSide.Text = _deokil.Mes.SelectedBarcodeTypeText;
                txtSide.BackColor = string.IsNullOrWhiteSpace(_deokil.Mes.SelectedBarcodeType)
                    || _deokil.Mes.IsSelectedBarcodeTypeDefined
                    ? Color.DimGray
                    : Color.DarkOrange;
                txtSubBarcode1.Text = GetDeokilOperatorText();

                if (_deokil.Mes.IsConnected)
                {
                    if (_deokil.Mes.IsReady)
                    {
                        bool barcodeTypeDefined = _deokil.Mes.IsSelectedBarcodeTypeDefined;
                        txtMesStatus.BackColor = barcodeTypeDefined ? Color.DarkGreen : Color.DarkOrange;
                        txtMesStatus.Text = barcodeTypeDefined ? "Ready" : "Ready / Barcode Type Check";
                    }
                    else if (_deokil.Mes.RequiresReconnect)
                    {
                        txtMesStatus.BackColor = Color.Crimson;
                        txtMesStatus.Text = "Reconnect Required";
                    }
                    else if (_deokil.Mes.IsEquipmentSearchPending)
                    {
                        txtMesStatus.BackColor = Color.DarkOrange;
                        txtMesStatus.Text = "Equipment Searching";
                    }
                    else if (_deokil.Mes.IsLoggedIn)
                    {
                        txtMesStatus.BackColor = Color.DarkOrange;
                        txtMesStatus.Text = "Equipment Check";
                    }
                    else
                    {
                        txtMesStatus.BackColor = Color.DarkOrange;
                        txtMesStatus.Text = "Connected";
                    }
                }
                else if (_deokil.Mes.IsStarted)
                {
                    txtMesStatus.BackColor = Color.DarkOrange;
                    txtMesStatus.Text = "Waiting";
                }
                else
                {
                    txtMesStatus.BackColor = Color.Crimson;
                    txtMesStatus.Text = "Disconnected";
                }
            }
            catch (Exception) { }
        }
        private void UpdateUiScanner()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiScanner(); }));
                    return;
                }

                if (_deokil.Scanner.UsesPlcBarcode)
                {
                    txtScannerStatus.BackColor = Color.DarkOrange;
                    txtScannerStatus.Text = _deokil.Scanner.IsStarted ? "PLC Input Waiting" : "PLC Input Stopped";
                }
                else if (_deokil.Scanner.IsConnected)
                {
                    txtScannerStatus.BackColor = Color.DarkGreen;
                    txtScannerStatus.Text = "Connected";
                }
                else if (_deokil.Scanner.IsStarted)
                {
                    txtScannerStatus.BackColor = Color.DarkOrange;
                    txtScannerStatus.Text = "Waiting";
                }
                else
                {
                    txtScannerStatus.BackColor = Color.Crimson;
                    txtScannerStatus.Text = "Disconnected";
                }
            }
            catch (Exception) { }
        }
        private void UpdateUiLogClear()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiLogClear(); }));
                    return;
                }
                dgvLog.Rows.Clear();
            }
            catch (Exception) { }
        }
        private void Save()
        {
            if (txtAlarmLogPath.Text != "" && !Directory.Exists(txtAlarmLogPath.Text)) { txtAlarmLogPath.Text = ""; }
            if (txtLogPath.Text != "" && !Directory.Exists(txtLogPath.Text)) { txtLogPath.Text = ""; }

            _deokil.AlarmText = txtAlarm.Text;
            _deokil.AlarmLogPath = txtAlarmLogPath.Text;
            _deokil.UseLog = chkUseLog.Checked;
            _deokil.LogPath = txtLogPath.Text;
            _deokil.Save();
        }
        public void UpdateUiClearBarcode()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiClearBarcode(); }));
                    return;
                }

                txtMainBarcode.Text = "";
                txtSubBarcode1.Text = GetDeokilOperatorText();
                txtSubBarcode2.Text = "";
            }
            catch (Exception) { }
        }
        public void UpdateUiBarcode(string mainBarcode)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiBarcode(mainBarcode); }));
                    return;
                }

                txtMainBarcode.Text = mainBarcode;
                txtSubBarcode1.Text = GetDeokilOperatorText();
                txtSubBarcode2.Text = "Checking";
                txtSubBarcode2.BackColor = Color.DarkOrange;
            }
            catch (Exception) { }
        }
        public void UpdateUiBarcodeStatus(string mainBarcode, string status, bool isAccepted)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => { UpdateUiBarcodeStatus(mainBarcode, status, isAccepted); }));
                    return;
                }
                if (!string.Equals(txtMainBarcode.Text, mainBarcode, StringComparison.Ordinal)) { return; }

                txtSubBarcode2.Text = status ?? "";
                txtSubBarcode2.BackColor = isAccepted
                    ? Color.DarkGreen
                    : string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase)
                        ? Color.DarkOrange
                        : Color.Crimson;
            }
            catch (Exception) { }
        }
        private string GetDeokilOperatorText()
        {
            if (_deokil == null || _deokil.Mes == null || !_deokil.Mes.IsLoggedIn) { return ""; }
            return $"{_deokil.Mes.LoginEmployeeId} {_deokil.Mes.LoginEmployeeName}".Trim();
        }

    }
}


