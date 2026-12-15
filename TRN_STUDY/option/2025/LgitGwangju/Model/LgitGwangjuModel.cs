using LgitGwangju.Data;
using LgitGwangju.Lib;
using LgitGwangju.View;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LgitGwangju.Model
{
    public class LgitGwangjuModel : IDisposable
    {
        #region Config

        private LgitGwangjuConfig _config;

        public bool IsAlarmState
        {
            get
            {
                return _config.IsAlarmState;
            }
            set
            {
                if (_config.IsAlarmState != value)
                {
                    _config.IsAlarmState = value;
                }
            }
        }
        public string AlarmText
        {
            get
            {
                return _config.AlarmText;
            }
            set
            {
                if (_config.AlarmText != value)
                {
                    _config.AlarmText = value;
                }
            }
        }
        public string AlarmLogPath
        {
            get
            {
                return _config.AlarmLogPath;
            }
            set
            {
                if (_config.AlarmLogPath != value)
                {
                    _config.AlarmLogPath = value;
                }
            }
        }
        public bool UseLog
        {
            get
            {
                return _config.UseLog;
            }
            set
            {
                if (_config.UseLog != value)
                {
                    _config.UseLog = value;
                }
            }
        }
        public string LogPath
        {
            get
            {
                return _config.LogPath;
            }
            set
            {
                if (_config.LogPath != value)
                {
                    _config.LogPath = value;
                }
            }
        }

        #endregion

        #region Event

        // 이벤트
        public event EventHandler<string> LogOccurred;
        public event EventHandler<LgitGwangjuAlarm> AlarmOccurred;
        public event EventHandler AlarmRemoved;

        public event EventHandler MesStartStateChanged;
        public event EventHandler MesConnectStateChanged;
        public event EventHandler<string> MesDataReceived;

        public event EventHandler<bool> MgsDnmReceived;
        public event EventHandler<bool> Mgs111Received;
        public event EventHandler<LgitGwangjuAlarm> Mgs112Received;
        public event EventHandler<LgitMgs113> Mgs113Received;

        #endregion







        public readonly LgitGwangjuMesModel Mes;

        public LgitGwangjuModel(LgitGwangjuConfig config)
        {
            _config = config;

            LgitGwangjuMesConfig _mesConfig = LgitGwangjuMesConfig.Load();
            Mes = new LgitGwangjuMesModel(_mesConfig);
            Mes.LogOccurred += Mes_LogOccurred;
            Mes.StartStateChanged += Mes_StartStateChanged;
            Mes.ConnectStateChanged += Mes_ConnectStateChanged;
            Mes.DataReceived += Mes_DataReceived;
            Mes.AlarmOccurred += Mes_AlarmOccurred;
            Mes.MgsDnmReceived += Mes_MgsDnmReceived;
            Mes.Mgs111Received += Mes_Mgs111Received;
            Mes.Mgs112Received += Mes_Mgs112Received;
            Mes.Mgs113Received += Mes_Mgs113Received;
        }
        public void Dispose()
        {
            if (Mes != null)
            {
                Mes.LogOccurred -= Mes_LogOccurred;
                Mes.StartStateChanged -= Mes_StartStateChanged;
                Mes.ConnectStateChanged -= Mes_ConnectStateChanged;
                Mes.DataReceived -= Mes_DataReceived;
                Mes.AlarmOccurred -= Mes_AlarmOccurred;
                Mes.MgsDnmReceived -= Mes_MgsDnmReceived;
                Mes.Mgs111Received -= Mes_Mgs111Received;
                Mes.Mgs112Received -= Mes_Mgs112Received;
                Mes.Mgs113Received -= Mes_Mgs113Received;
                Mes.Dispose();
            }
        }
        
        private void Mes_MgsDnmReceived(object sender, bool isRecipeOpen)
        {
            MgsDnmReceived?.Invoke(this, isRecipeOpen);
        }
        private void Mes_Mgs111Received(object sender, bool isRecipeOpen)
        {
            Mgs111Received?.Invoke(this, isRecipeOpen);
        }
        private void Mes_Mgs112Received(object sender, LgitGwangjuAlarm e)
        {
            Mgs112Received?.Invoke(this, e);
        }

        private void Mes_Mgs113Received(object sender, LgitMgs113 lgit113)
        {
            Mgs113Received?.Invoke(this, lgit113);
        }

        private void Mes_LogOccurred(object sender, string e)
        {
            WriteLog(e);
        }
        private void Mes_StartStateChanged(object sender, EventArgs e)
        {
            MesStartStateChanged?.Invoke(this, e);
        }
        private void Mes_ConnectStateChanged(object sender, EventArgs e)
        {
            MesConnectStateChanged?.Invoke(this, e);
        }
        private void Mes_DataReceived(object sender, string e)
        {
            MesDataReceived?.Invoke(this, e);
        }
        private void Mes_AlarmOccurred(object sender, LgitGwangjuAlarm e)
        {
            WriteAlarm(e);
        }

        public void WriteLog(string msg)
        {
            LogOccurred?.Invoke(this, msg);

            if (UseLog)
            {
                string folderPath = $"{Application.StartupPath}\\MES\\Log";

                if (LogPath != null && LogPath != "")
                {
                    if (!Directory.Exists(LogPath))
                    {
                        // 설정된 경로가 사라지면 기존 경로 사용
                        folderPath = $"{Application.StartupPath}\\MES\\Log";
                        LogPath = "";
                    }
                    else
                    {
                        folderPath = $"{LogPath}";
                    }
                }
                if (!Directory.Exists(folderPath)) { Directory.CreateDirectory(folderPath); }

                string fileName = $"{folderPath}\\{DateTime.Now:yyyy-MM-dd}_LgitGwangju.log";
                bool fileExists = false;
                FileInfo fi = new FileInfo(fileName);
                if (fi.Exists) { fileExists = true; }

                using (StreamWriter sw = new StreamWriter(new FileStream(fileName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite), Encoding.UTF8))
                {
                    if (!fileExists) { sw.WriteLine($"Time\tText"); }
                    sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}\t{msg}");
                }
            }
        }
        public void WriteAlarm(LgitGwangjuAlarm alarm)
        {
            IsAlarmState = true;
            AlarmText = alarm.Message;

            SaveAlarmState();

            AlarmOccurred?.Invoke(this, alarm);

            if (UseLog)
            {
                string folderPath = $"{Application.StartupPath}\\MES\\Alarm";
                if (AlarmLogPath != null && AlarmLogPath != "")
                {
                    if (!Directory.Exists(AlarmLogPath))
                    {
                        // 설정된 경로가 사라지면 기존 경로 사용
                        folderPath = $"{Application.StartupPath}\\MES\\Alarm";
                        AlarmLogPath = "";
                    }
                    else
                    {
                        folderPath = $"{AlarmLogPath}";
                    }
                }
                if (!Directory.Exists(folderPath)) { Directory.CreateDirectory(folderPath); }

                string fileName = $"{folderPath}\\{DateTime.Now:yyyy-MM-dd}_LgitGwangju.log";
                bool fileExists = false;
                FileInfo fi = new FileInfo(fileName);
                if (fi.Exists) { fileExists = true; }

                using (StreamWriter sw = new StreamWriter(new FileStream(fileName, FileMode.Append, FileAccess.Write, FileShare.ReadWrite), Encoding.UTF8))
                {
                    if (!fileExists) { sw.WriteLine($"Time\tAlarm Info\tText"); }
                    sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}\t{alarm.AlarmInfo}\t{alarm.Message}");
                }

            }
        }
        public void RemoveAlarm()
        {
            IsAlarmState = false;
            SaveAlarmState();
            AlarmRemoved?.Invoke(this, EventArgs.Empty);
        }

        public string GroupLotIdInputShowDialog()
        {
            var groupLotIdInputView = new LgitGwangjuGroupLotIdInputView();
            groupLotIdInputView.ShowDialog();
            return groupLotIdInputView.GroupLotId;
        }
        public void SendMgrDnm0(bool isRecipeOpen)
        {
            Mes.SendMgrDnm0(isRecipeOpen);
        }
        public void SendMgrDnm1(string groupLotId, bool isRecipeOpen)
        {
            Mes.SendMgrDnm1(groupLotId, isRecipeOpen);
        }
        public void SendMgr111(bool isRecipeOpen)
        {
            Mes.SendMgr111(isRecipeOpen);
        }
        public void SendMgr112(string ppBodyCount, string ppBody, bool isRecipeOpen)
        {
            Mes.SendMgr112(ppBodyCount, ppBody, isRecipeOpen);
        }
        public void SendMgr113(bool isRecipeOpen)
        {
            Mes.SendMgr113(isRecipeOpen);
        }

        public void Save()
        {
            WriteLog($"MES Main Data Save");
            _config.Save();
        }
        public void SaveAlarmState()
        {
            try
            {
                LgitGwangjuConfig config = LgitGwangjuConfig.Load();
                config.IsAlarmState = IsAlarmState;
                config.Save();
            }
            catch (Exception ex)
            {
                WriteLog($"LgitGwangju Save Alarm Settings Error: {ex.Message}");
            }
        }

    }
}
