using IljinElectronicsIcheon.Data;
using IljinElectronicsIcheon.Lib;
using IljinElectronicsIcheon.Model;
using IljinElectronicsIcheon.View;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IljinElectronicsIcheon.View
{
    public partial class IljinView : Form
    {
        // 폼 안닫히게 X키 Lock
        private const int MF_BYCOMMAND = 0x00000000;
        private const int MF_GRAYED = 0x00000001;
        private const int SC_CLOSE = 0xF060;
        [DllImport("user32.dll")]
        private static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);
        [DllImport("user32.dll")]
        private static extern bool EnableMenuItem(IntPtr hMenu, int uIDEnableItem, int uEnable);

        #region Event
        private void IljinView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_tmrProgramTime.Enabled) { _tmrProgramTime.Stop(); }
        }
        private void MesSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IljinMesView iljinMesView = new IljinMesView(_iljin.Mes);
            iljinMesView.Show();
        }
        private void CognexSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            IljinCognexView iljinCognexView = new IljinCognexView(_iljin.Cognex);
            iljinCognexView.Show();
        }
        private void btnXmlFileSavePath_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    txtXmlFileSavePath.Text = fbd.SelectedPath;
                }
            }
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
            _iljin.RemoveAlarm();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void tsmLogClear_Click(object sender, EventArgs e)
        {
            UpdateUiLogClear();
        }
        private void _tmrProgramTime_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            UpdateUiDateTime();
        }
        private void _iljin_AlarmRemoved(object sender, EventArgs e)
        {
            UpdateUiRemoveAlarm();
        }
        private void _iljin_WriteBarcode(object sender, string e)
        {
            UpdateUiBarcode(e);
        }
        private void _iljin_ClearBarcode(object sender, EventArgs e)
        {
            UpdateUiClearBarcode();
        }

        private void _iljin_LogOccurred(object sender, string e)
        {
            UpdateUiWriteLog(e);
        }
        private void _iljin_CognexStartStateChanged(object sender, EventArgs e)
        {
            UpdateUiCognex();
        }
        private void _iljin_CognexConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiCognex();
        }
        private void _iljin_CognexDataReceived(object sender, string e)
        {
        }
        private void _iljin_AlarmOccurred(object sender, IljinAlarm e)
        {
            UpdateUiWriteAlarm(e);
        }
        private void _iljin_MesStartStateChanged(object sender, EventArgs e)
        {
            UpdateUiMes();
        }
        private void _iljin_MesConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiMes();
        }
        private void _iljin_MesDataReceived(object sender, string e)
        {
        }

        #endregion


        private IljinModel _iljin;

        private System.Timers.Timer _tmrProgramTime;



        public IljinView(IljinModel iljin)
        {
            InitializeComponent();
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            EnableMenuItem(hMenu, SC_CLOSE, MF_BYCOMMAND | MF_GRAYED);

            _iljin = iljin;
            _iljin.LogOccurred += _iljin_LogOccurred;
            _iljin.AlarmOccurred += _iljin_AlarmOccurred;
            _iljin.AlarmRemoved += _iljin_AlarmRemoved;
            _iljin.WriteBarcode += _iljin_WriteBarcode;
            _iljin.ClearBarcode += _iljin_ClearBarcode;
            _iljin.CognexStartStateChanged += _iljin_CognexStartStateChanged;
            _iljin.CognexConnectStateChanged += _iljin_CognexConnectStateChanged;
            //_iljin.CognexDataReceived += _iljin_CognexDataReceived;
            _iljin.MesStartStateChanged += _iljin_MesStartStateChanged;
            _iljin.MesConnectStateChanged += _iljin_MesConnectStateChanged;
            //_iljin.MesDataReceived += _iljin_MesDataReceived;

            InitializeUi();

            UpdateUiDateTime();
            _tmrProgramTime = new System.Timers.Timer();
            _tmrProgramTime.Interval = 1000;
            _tmrProgramTime.Elapsed += _tmrProgramTime_Elapsed;
            _tmrProgramTime.Start();
        }
        private void InitializeUi()
        {
            if (IsDisposed) { return; }

            try
            {
                if (_iljin.IsAlarmState)
                {
                    if (Enum.TryParse<IljinAlarmInfo>(_iljin.AlarmText, out var result))
                    {
                        UpdateUiWriteAlarm(new IljinAlarm(result, "MES가 알람 상태입니다."));
                    }
                    else
                    {
                        UpdateUiWriteAlarm(new IljinAlarm(IljinAlarmInfo.None, "MES가 알람 상태입니다."));
                    }
                }
                txtXmlFileSavePath.Text = _iljin.XmlFileSavePath;
                txtAlarmLogPath.Text = _iljin.AlarmLogPath;
                chkUseLog.Checked = _iljin.UseLog;
                txtLogPath.Text = _iljin.LogPath;

                UpdateUiMes();
                UpdateUiCognex();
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
                    Invoke(new Action(() => { UpdateUiDateTime(); }));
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
                    Invoke(new Action(() => { UpdateUiRemoveAlarm(); }));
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
                    Invoke(new Action(() => { UpdateUiWriteLog(log); }));
                    return;
                }

                dgvLog.Rows.Insert(0, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}", log);
                if (dgvLog.Rows.Count > 100) { dgvLog.Rows.RemoveAt(dgvLog.Rows.Count - 1); }
            }
            catch (Exception) { }
        }
        private void UpdateUiWriteAlarm(IljinAlarm alarm)
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiWriteAlarm(alarm); }));
                    return;
                }

                txtAlarm.Text = $"{alarm.AlarmInfo}";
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
                    Invoke(new Action(() => { UpdateUiMes(); }));
                    return;
                }

                txtEquipmentId.Text = _iljin.Mes.EquipmentId;
                txtSide.Text = _iljin.Mes.Side;

                if (_iljin.Mes.IsConnected)
                {
                    txtMesStatus.BackColor = Color.DarkGreen;
                    txtMesStatus.Text = "Connected";
                }
                else if (_iljin.Mes.IsStarted)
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
        private void UpdateUiCognex()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiCognex(); }));
                    return;
                }

                if (_iljin.Cognex.IsConnected)
                {
                    txtScannerStatus.BackColor = Color.DarkGreen;
                    txtScannerStatus.Text = "Connected";
                }
                else if (_iljin.Cognex.IsStarted)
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
                    Invoke(new Action(() => { UpdateUiLogClear(); }));
                    return;
                }
                dgvLog.Rows.Clear();
            }
            catch (Exception) { }
        }
        private void Save()
        {
            // 설정된 경로가 사라지면 기존 경로 사용
            if (txtAlarmLogPath.Text != "" && !Directory.Exists(txtAlarmLogPath.Text)) { txtAlarmLogPath.Text = ""; }
            if (txtXmlFileSavePath.Text != "" && !Directory.Exists(txtXmlFileSavePath.Text)) { txtXmlFileSavePath.Text = ""; }
            if (txtLogPath.Text != "" && !Directory.Exists(txtLogPath.Text)) { txtLogPath.Text = ""; }

            _iljin.AlarmText = txtAlarm.Text;
            _iljin.XmlFileSavePath = txtXmlFileSavePath.Text;
            _iljin.AlarmLogPath = txtAlarmLogPath.Text;
            _iljin.UseLog = chkUseLog.Checked;
            _iljin.LogPath = txtLogPath.Text;
            _iljin.Save();
        }
        public void UpdateUiClearBarcode()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiClearBarcode(); }));
                    return;
                }

                txtMainBarcode.Text = "";
                txtSubBarcode1.Text = "";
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
                    Invoke(new Action(() => { UpdateUiBarcode(mainBarcode); }));
                    return;
                }

                if (int.TryParse(mainBarcode.Substring(7, 4), out int cnt))
                {
                    cnt++;
                    string subBarcode1 = mainBarcode;
                    string subBarcode2 = mainBarcode.Replace(mainBarcode.Substring(7, 4), cnt.ToString("0000"));
                    txtMainBarcode.Text = mainBarcode;
                    txtSubBarcode1.Text = subBarcode1;
                    txtSubBarcode2.Text = subBarcode2;
                }
            }
            catch (Exception) { }
        }


















































    }
}
