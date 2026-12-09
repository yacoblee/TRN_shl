using IljinElectronicsIcheon.Data;
using IljinElectronicsIcheon.Lib;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace IljinElectronicsIcheon.Model
{
    public class IljinModel
    {
        #region Config

        private IljinConfig _iljinConfig;

        public bool IsAlarmState
        {
            get
            {
                return _iljinConfig.IsAlarmState;
            }
            set
            {
                if (_iljinConfig.IsAlarmState != value)
                {
                    _iljinConfig.IsAlarmState = value;
                }
            }
        }
        public string AlarmText
        {
            get
            {
                return _iljinConfig.AlarmText;
            }
            set
            {
                if (_iljinConfig.AlarmText != value)
                {
                    _iljinConfig.AlarmText = value;
                }
            }
        }
        public string XmlFileSavePath
        {
            get
            {
                return _iljinConfig.XmlFileSavePath;
            }
            set
            {
                if (_iljinConfig.XmlFileSavePath != value)
                {
                    _iljinConfig.XmlFileSavePath = value;
                }
            }
        }
        public string AlarmLogPath
        {
            get
            {
                return _iljinConfig.AlarmLogPath;
            }
            set
            {
                if (_iljinConfig.AlarmLogPath != value)
                {
                    _iljinConfig.AlarmLogPath = value;
                }
            }
        }
        public bool UseLog
        {
            get
            {
                return _iljinConfig.UseLog;
            }
            set
            {
                if (_iljinConfig.UseLog != value)
                {
                    _iljinConfig.UseLog = value;
                }
            }
        }
        public string LogPath
        {
            get
            {
                return _iljinConfig.LogPath;
            }
            set
            {
                if (_iljinConfig.LogPath != value)
                {
                    _iljinConfig.LogPath = value;
                }
            }
        }

        #endregion

        #region Event


        // 이벤트
        public event EventHandler<string> LogOccurred;
        public event EventHandler<IljinAlarm> AlarmOccurred;
        public event EventHandler AlarmRemoved;
        public event EventHandler ClearBarcode;
        public event EventHandler<string> WriteBarcode;

        public event EventHandler CognexStartStateChanged;
        public event EventHandler CognexConnectStateChanged;
        public event EventHandler<string> CognexDataReceived;

        public event EventHandler MesStartStateChanged;
        public event EventHandler MesConnectStateChanged;
        public event EventHandler<string> MesDataReceived;

        private void Cognex_LogOccurred(object sender, string e)
        {
            WriteLog(e);
        }
        private void Cognex_StartStateChanged(object sender, EventArgs e)
        {
            CognexStartStateChanged?.Invoke(this, e);
        }
        private void Cognex_ConnectStateChanged(object sender, EventArgs e)
        {
            CognexConnectStateChanged?.Invoke(this, e);
        }

        private void Cognex_DataReceived(object sender, string e)
        {
            CognexDataReceived?.Invoke(this, e);
        }
        private void Cognex_AlarmOccurred(object sender, IljinAlarm e)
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
        private void Mes_AlarmOccurred(object sender, IljinAlarm e)
        {
            // 260330 jdh 버그 수정
            //AlarmOccurred?.Invoke(this, e);
            WriteAlarm(e);
        }

        #endregion

        public readonly IljinCognexModel Cognex;
        public readonly IljinMesModel Mes;

        public IljinModel(IljinConfig iljinConfig)
        {
            _iljinConfig = iljinConfig;

            IljinCognexConfig _cognexConfig = IljinCognexConfig.Load();
            Cognex = new IljinCognexModel(_cognexConfig);
            Cognex.LogOccurred += Cognex_LogOccurred;
            Cognex.StartStateChanged += Cognex_StartStateChanged;
            Cognex.ConnectStateChanged += Cognex_ConnectStateChanged;
            Cognex.DataReceived += Cognex_DataReceived;
            Cognex.AlarmOccurred += Cognex_AlarmOccurred;

            IljinMesConfig _mesConfig = IljinMesConfig.Load();
            Mes = new IljinMesModel(_mesConfig);
            Mes.LogOccurred += Mes_LogOccurred;
            Mes.StartStateChanged += Mes_StartStateChanged;
            Mes.ConnectStateChanged += Mes_ConnectStateChanged;
            Mes.DataReceived += Mes_DataReceived;
            Mes.AlarmOccurred += Mes_AlarmOccurred;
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

                string fileName = $"{folderPath}\\{DateTime.Now:yyyy-MM-dd}_Iljin.log";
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
        public void WriteAlarm(IljinAlarm alarm)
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

                string fileName = $"{folderPath}\\{DateTime.Now:yyyy-MM-dd}_Iljin.log";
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
            _iljinConfig.Save();
        }
        public void SaveAlarmState()
        {
            try
            {
                IljinConfig config = IljinConfig.Load();
                config.IsAlarmState = IsAlarmState;
                config.Save();
            }
            catch (Exception ex)
            {
                WriteLog($"Iljin Save Alarm Settings Error: {ex.Message}");
            }
        }
        public void RemoveAlarm()
        {
            IsAlarmState = false;
            SaveAlarmState();
            AlarmRemoved?.Invoke(this, EventArgs.Empty);
        }

        public void SendMes(string barcode, string subBarcode, bool isOK)
        {
            // 260201 jdh
            // M3/설비ID/대표바코드/서브바코드1/SIDe/시간(년월일시분초)/OK/메시지/
            // M3/설비ID/대표바코드/서브바코드2/SIDe/시간(년월일시분초)/OK/메시지/
            // M3/L1250/311294703597/311294703597/TOP/20250822101422/OK/GOOD/
            // M3/L1250/311294703597/311294703607/TOP/20250822101422/OK/GOOD/
            if (isOK) { Mes.Send($"M3/{Mes.EquipmentId}/{barcode}/{subBarcode}/{Mes.Side}/{DateTime.Now:yyyyMMddHHmmss}/OK/GOOD/"); }
            else { Mes.Send($"M3/{Mes.EquipmentId}/{barcode}/{subBarcode}/{Mes.Side}/{DateTime.Now:yyyyMMddHHmmss}/NG/Alarm/"); }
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
}
