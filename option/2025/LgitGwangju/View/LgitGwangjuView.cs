using LgitGwangju.Data;
using LgitGwangju.Lib;
using LgitGwangju.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;

namespace LgitGwangju.View
{
    public partial class LgitGwangjuView : Form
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

        private void LgitGwangjuView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_tmrProgramTime.Enabled) { _tmrProgramTime.Stop(); }
        }
        private void tsmMES_Click(object sender, EventArgs e)
        {
            LgitGwangjuLoginView loginView = new LgitGwangjuLoginView(_lgitGwangju.Mes);
            if (loginView.ShowDialog() == DialogResult.OK)
            {
                LgitGwangjuMesView mesView = new LgitGwangjuMesView(_lgitGwangju.Mes);
                mesView.Show();
            }
        }
        private void btnAlarmLogPathSet_Click(object sender, EventArgs e)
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
            _lgitGwangju.RemoveAlarm();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
        }
        private void tsmLogClear_Click(object sender, EventArgs e)
        {
            UpdateUiLogClear();
        }

        #endregion




        private LgitGwangjuModel _lgitGwangju;

        private System.Timers.Timer _tmrProgramTime;

        public LgitGwangjuView(LgitGwangjuModel lgitGwangju)
        {
            InitializeComponent();
            IntPtr hMenu = GetSystemMenu(this.Handle, false);
            EnableMenuItem(hMenu, SC_CLOSE, MF_BYCOMMAND | MF_GRAYED);

            _lgitGwangju = lgitGwangju;
            _lgitGwangju.LogOccurred += _lgitGwangju_LogOccurred;
            _lgitGwangju.AlarmOccurred += _lgitGwangju_AlarmOccurred;
            _lgitGwangju.AlarmRemoved += _lgitGwangju_AlarmRemoved;
            _lgitGwangju.MesStartStateChanged += _lgitGwangju_MesStartStateChanged;
            _lgitGwangju.MesConnectStateChanged += _lgitGwangju_MesConnectStateChanged;



            InitializeUi();

            UpdateUiDateTime();
            _tmrProgramTime = new System.Timers.Timer();
            _tmrProgramTime.Interval = 1000;
            _tmrProgramTime.Elapsed += _tmrProgramTime_Elapsed;
            _tmrProgramTime.Start();
        }


        private void _lgitGwangju_LogOccurred(object sender, string e)
        {
            UpdateUiWriteLog(e);
        }
        private void _lgitGwangju_AlarmOccurred(object sender, LgitGwangjuAlarm e)
        {
            UpdateUiWriteAlarm(e);
        }

        private void _lgitGwangju_MesStartStateChanged(object sender, EventArgs e)
        {
            UpdateUiMes();
        }
        private void _lgitGwangju_MesConnectStateChanged(object sender, EventArgs e)
        {
            UpdateUiMes();
        }
        private void _lgitGwangju_AlarmRemoved(object sender, EventArgs e)
        {
            UpdateUiRemoveAlarm();
        }


        private void InitializeUi()
        {
            if (IsDisposed) { return; }

            try
            {
                if (_lgitGwangju.IsAlarmState)
                {
                    if (Enum.TryParse<LgitGwangjuAlarmInfo>(_lgitGwangju.AlarmText, out var result))
                    {
                        UpdateUiWriteAlarm(new LgitGwangjuAlarm(result, "MES가 알람 상태입니다."));
                    }
                    else
                    {
                        UpdateUiWriteAlarm(new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.None, "MES가 알람 상태입니다."));
                    }
                }
                chkUseLog.Checked = _lgitGwangju.UseLog;
                txtAlarmLogPath.Text = _lgitGwangju.AlarmLogPath;
                txtLogPath.Text = _lgitGwangju.LogPath;

                UpdateUiMes();
            }
            catch (Exception) { }
        }




        private void _tmrProgramTime_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            UpdateUiDateTime();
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
        private void UpdateUiWriteAlarm(LgitGwangjuAlarm alarm)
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
        public void UpdateUiMes()
        {
            if (IsDisposed) { return; }

            try
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { UpdateUiMes(); }));
                    return;
                }

                switch (_lgitGwangju.Mes.Line)
                {
                    case (int)LineInfo.UseLineInfo:
                        txtLine.Text = "라인 정보 활용";
                        break;
                    case (int)LineInfo.UseGroupLotID:
                        txtLine.Text = "Lot ID 활용";
                        break;
                }

                switch (_lgitGwangju.Mes.RmsLevel)
                {
                    case (int)RmsLevelInfo.Lv2:
                        txtRmsLevel.Text = "Lv2";
                        break;
                    case (int)RmsLevelInfo.Lv3:
                        txtRmsLevel.Text = "Lv3";
                        break;
                    case (int)RmsLevelInfo.Lv4:
                        txtRmsLevel.Text = "Lv4";
                        break;
                    case (int)RmsLevelInfo.Lv5:
                        txtRmsLevel.Text = "Lv5";
                        break;
                }
                switch (_lgitGwangju.Mes.ModelIdType)
                {
                    case (int)ModelIdTypeInfo.PRODID:
                        txtModelIdType.Text = "제품(PRODID)";
                        break;
                    case (int)ModelIdTypeInfo.REP_PRODID:
                        txtModelIdType.Text = "대제품군(REP_PRODID)";
                        break;
                }

                if (_lgitGwangju.Mes.IsConnected)
                {
                    txtMesStatus.BackColor = Color.DarkGreen;
                    txtMesStatus.Text = "Connected";
                }
                else if (_lgitGwangju.Mes.IsStarted)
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

        private void Save()
        {
            // 설정된 경로가 사라지면 기존 경로 사용
            if (txtAlarmLogPath.Text != "" && !Directory.Exists(txtAlarmLogPath.Text)) { txtAlarmLogPath.Text = ""; }
            if (txtLogPath.Text != "" && !Directory.Exists(txtLogPath.Text)) { txtLogPath.Text = ""; }

            _lgitGwangju.AlarmText = txtAlarm.Text;
            _lgitGwangju.AlarmLogPath = txtAlarmLogPath.Text;
            _lgitGwangju.UseLog = chkUseLog.Checked;
            _lgitGwangju.LogPath = txtLogPath.Text;
            _lgitGwangju.Save();
        }

    }
}
