using DeokilDIA.Data;
using DeokilDIA.Lib;
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace DeokilDIA.Model
{
    public class DeokilModel : IDisposable
    {
        #region Config

        private DeokilConfig _deokilConfig;

        public bool IsAlarmState
        {
            get { return _deokilConfig.IsAlarmState; }
            set { if (_deokilConfig.IsAlarmState != value) { _deokilConfig.IsAlarmState = value; } }
        }
        public string AlarmText
        {
            get { return _deokilConfig.AlarmText; }
            set { if (_deokilConfig.AlarmText != value) { _deokilConfig.AlarmText = value; } }
        }
        public string AlarmLogPath
        {
            get { return _deokilConfig.AlarmLogPath; }
            set { if (_deokilConfig.AlarmLogPath != value) { _deokilConfig.AlarmLogPath = value; } }
        }
        public bool UseLog
        {
            get { return _deokilConfig.UseLog; }
            set { if (_deokilConfig.UseLog != value) { _deokilConfig.UseLog = value; } }
        }
        public string LogPath
        {
            get { return _deokilConfig.LogPath; }
            set { if (_deokilConfig.LogPath != value) { _deokilConfig.LogPath = value; } }
        }

        #endregion

        #region Event

        public event EventHandler<string> LogOccurred;
        public event EventHandler<DeokilAlarm> AlarmOccurred;
        public event EventHandler AlarmRemoved;
        public event EventHandler ClearBarcode;
        public event EventHandler<string> WriteBarcode;

        public event EventHandler ScannerStartStateChanged;
        public event EventHandler ScannerConnectStateChanged;
        public event EventHandler<DeokilScannerResult> ScannerDataReceived;

        public event EventHandler MesStartStateChanged;
        public event EventHandler MesConnectStateChanged;
        public event EventHandler<string> MesDataReceived;

        private void Scanner_LogOccurred(object sender, string e)
        {
            WriteLog(e);
        }
        private void Scanner_StartStateChanged(object sender, EventArgs e)
        {
            ScannerStartStateChanged?.Invoke(this, e);
        }
        private void Scanner_ConnectStateChanged(object sender, EventArgs e)
        {
            ScannerConnectStateChanged?.Invoke(this, e);
        }
        private void Scanner_DataReceived(object sender, DeokilScannerResult e)
        {
            ScannerDataReceived?.Invoke(this, e);
        }
        private void Scanner_AlarmOccurred(object sender, DeokilAlarm e)
        {
            WriteAlarm(e);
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
        private void Mes_AlarmOccurred(object sender, DeokilAlarm e)
        {
            WriteAlarm(e);
        }

        #endregion

        public readonly DeokilScannerModel Scanner;
        public readonly DeokilMesModel Mes;

        public DeokilModel(DeokilConfig deokilConfig)
        {
            _deokilConfig = deokilConfig;

            DeokilScannerConfig scannerConfig = DeokilScannerConfig.Load();
            Scanner = new DeokilScannerModel(scannerConfig);
            Scanner.LogOccurred += Scanner_LogOccurred;
            Scanner.StartStateChanged += Scanner_StartStateChanged;
            Scanner.ConnectStateChanged += Scanner_ConnectStateChanged;
            Scanner.DataReceived += Scanner_DataReceived;
            Scanner.AlarmOccurred += Scanner_AlarmOccurred;

            DeokilMesConfig mesConfig = DeokilMesConfig.Load();
            Mes = new DeokilMesModel(mesConfig);
            Mes.LogOccurred += Mes_LogOccurred;
            Mes.StartStateChanged += Mes_StartStateChanged;
            Mes.ConnectStateChanged += Mes_ConnectStateChanged;
            Mes.DataReceived += Mes_DataReceived;
            Mes.AlarmOccurred += Mes_AlarmOccurred;
        }
        public void Dispose()
        {
            Scanner.Dispose();
            Mes.Dispose();

            Scanner.LogOccurred -= Scanner_LogOccurred;
            Scanner.StartStateChanged -= Scanner_StartStateChanged;
            Scanner.ConnectStateChanged -= Scanner_ConnectStateChanged;
            Scanner.DataReceived -= Scanner_DataReceived;
            Scanner.AlarmOccurred -= Scanner_AlarmOccurred;

            Mes.LogOccurred -= Mes_LogOccurred;
            Mes.StartStateChanged -= Mes_StartStateChanged;
            Mes.ConnectStateChanged -= Mes_ConnectStateChanged;
            Mes.DataReceived -= Mes_DataReceived;
            Mes.AlarmOccurred -= Mes_AlarmOccurred;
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
                        folderPath = $"{Application.StartupPath}\\MES\\Log";
                        LogPath = "";
                    }
                    else
                    {
                        folderPath = $"{LogPath}";
                    }
                }
                if (!Directory.Exists(folderPath)) { Directory.CreateDirectory(folderPath); }

                string fileName = $"{folderPath}\\{DateTime.Now:yyyy-MM-dd}_Deokil.log";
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
        public void WriteAlarm(DeokilAlarm alarm)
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
                        folderPath = $"{Application.StartupPath}\\MES\\Alarm";
                        AlarmLogPath = "";
                    }
                    else
                    {
                        folderPath = $"{AlarmLogPath}";
                    }
                }
                if (!Directory.Exists(folderPath)) { Directory.CreateDirectory(folderPath); }

                string fileName = $"{folderPath}\\{DateTime.Now:yyyy-MM-dd}_Deokil.log";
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

        public void Save()
        {
            WriteLog($"MES Main Data Save");
            _deokilConfig.Save();
        }
        public void SaveAlarmState()
        {
            try
            {
                DeokilConfig config = DeokilConfig.Load();
                config.IsAlarmState = IsAlarmState;
                config.Save();
            }
            catch (Exception ex)
            {
                WriteLog($"Deokil Save Alarm Settings Error: {ex.Message}");
            }
        }
        public void RemoveAlarm()
        {
            IsAlarmState = false;
            SaveAlarmState();
            AlarmRemoved?.Invoke(this, EventArgs.Empty);
        }
        public bool TrySendMes(DeokilReflowResult result, long requestId, out string message)
        {
            return Mes.TrySendInspectionResult(result, requestId, out message);
        }
        public void ClearBarcodeText()
        {
            ClearBarcode?.Invoke(this, EventArgs.Empty);
        }
        public void UpdateBarcodeData(string mainBarcode)
        {
            WriteBarcode?.Invoke(this, mainBarcode);
        }
    }

    // 덕일 산업 MES TR95032 전송 데이터
    // Main_DeokilDIA에서 MMI 실측값을 채우고, DeokilMesModel에서 DIMES body 순서로 변환한다.
    // 이 class의 property 순서가 실제 전송 순서는 아니며 BuildInspectionResultBody의 순서가 기준이다.
    public class DeokilReflowResult
    {
        public string MainBarcode { get; set; } = "";
        public string EquipmentId { get; set; } = "";
        public string OxygenPpm { get; set; } = "";
        public string ConveyorSpeed { get; set; } = "";
        public string MasterFileName { get; set; } = "";
        public string TopMeasuredValues { get; set; } = "";
        public string BotMeasuredValues { get; set; } = "";
        public string EmployeeId { get; set; } = "";
        public string Result { get; set; } = "";
    }
}

