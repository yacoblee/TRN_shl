using EcoScience.Data;
using EcoScience.Languages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;

namespace EcoScience.Model
{
    public class O2Analyzer : IDisposable
    {
        public event EventHandler O2AnalyzerConnectStateChanged;
        public event EventHandler<string> O2AnalyzerAlarmOccurred;
        public event EventHandler<O2AnalyzerData> O2AnalyzerDataReceived;

        public bool IsConnected { get; private set; } = false;
        public bool IsAlarm { get; set; } = false;

        public string AlarmMessage { get; set; } = "";

        private SerialPort _serial;
        /// <summary>
        /// LKB 알람메세지 리스트화
        /// 
        /// <para = 0></para>
        /// <para = 1>O2 Analyzer Timeout Error</para>
        /// <para = 2>Data Received Error</para>
        /// <para = 3>O2 Analyzer Sequence Error</para>
        /// <para = 4>Save Log Error</para>
        /// </summary>
        public List<string> AlarmMessageList = new List<string>(); //lkb 알람메세지 리스트 추가
        
        /// <summary>
        /// lkb 연결 상태 알람 플래그 추가 
        /// </summary>
        public bool IsConnectedAlram { get; set; } = false;

        // 솔밸브 상태
        public int O2AnalyzerSolValveState { get; set; } = 0x00;

        // 목표 값
        public float FrontZoneFlowRatePv { get; set; } = 0;
        public float ExitZoneFlowRatePv { get; set; } = 0;
        public float PpmSv { get; set; } = 0;


        // Read 값들
        // 현재 산소 농도
        public float O2Concentration { get; set; } = 0.0f;
        // 센서 전압
        public float SensorVoltage { get; set; } = 0.0f;


        // 상수
        public const byte STX = 0x02;
        public const byte CMD_READ = 0x52;
        public const byte REGISTER_O2CONCENTRATION = 0x2A;
        public const byte REGISTER_SENSOR_VOLTAGE = 0x29;
        public const byte DATA_CNT = 0x01;
        public const byte ETX = 0x03;


        // Read STEP -> 산소, 전압, 캘값 돌아가면서 Read
        private int ReadStep = 0;


        // 설정 값들
        private readonly O2AnalyzerConfig _o2AnalyzerConfig;

        private static DataTable realTimeLogDT = new DataTable();
        private static DataRow realTimeLogRow;

        // 언어 설정
        public CultureInfo Culture
        {
            get
            {
                return _o2AnalyzerConfig.GetCulture();
            }
            set
            {
                int langsIndex = 0;
                switch (value.Name)
                {
                    case "en-US": langsIndex = (int)O2AnalizerLanguages.English; break;
                    case "ko-KR": langsIndex = (int)O2AnalizerLanguages.Korean; break;
                    case "zh": langsIndex = (int)O2AnalizerLanguages.Chinese; break;
                    case "vi": langsIndex = (int)O2AnalizerLanguages.Vietnamese; break;
                    default: langsIndex = (int)O2AnalizerLanguages.English; break;
                }
                if (langsIndex != _o2AnalyzerConfig.LanguageIndex)
                {
                    _o2AnalyzerConfig.LanguageIndex = langsIndex;
                }
            }
        }

        // PortName
        public string PortName
        {
            get
            {
                return _o2AnalyzerConfig.PortName;
            }
            set
            {
                if (_o2AnalyzerConfig.PortName != value)
                {
                    _o2AnalyzerConfig.PortName = value;
                }
            }
        }
        // 비밀번호
        public string Password
        {
            get
            {
                return _o2AnalyzerConfig.Password;
            }
            set
            {
                if (_o2AnalyzerConfig.Password != value)
                {
                    _o2AnalyzerConfig.Password = value;
                }
            }
        }

        // 로그 저장 경로
        public string LogFilePath { get; private set; } = $"{Application.StartupPath}\\Logs\\O2Analyzer\\{DateTime.Now:yyyy-MM-dd}_O2Analyzer.Log";

        // 로그 저장 시간
        public int LogSaveInterval
        {
            get
            {
                return _o2AnalyzerConfig.LogSaveInterval;
            }
            set
            {
                if (_o2AnalyzerConfig.LogSaveInterval != value)
                {
                    _o2AnalyzerConfig.LogSaveInterval = value;
                }
            }
        }

        // Received 버퍼
        private List<byte> _buffer;

        public System.Timers.Timer _o2AnalyzerMonitoringTimer;

        public System.Timers.Timer _o2AnalyzerLogTimer;

        public System.Timers.Timer _o2AnalyzerTimeoutTimer;

        public O2Analyzer(O2AnalyzerConfig o2AnalyzerConfig)
        {
            AlarmMessageList = new List<string>();
            AlarmMessageList.Add("O2 Analyzer Timeout Error");
            AlarmMessageList.Add("Data Received Error");
            AlarmMessageList.Add("O2 Analyzer Sequence Error");
            AlarmMessageList.Add("Save Log Error");

            _buffer = new List<byte>();

            _o2AnalyzerConfig = o2AnalyzerConfig;

            _serial = new SerialPort();
            _serial.PortName = PortName;
            _serial.BaudRate = 9600;
            _serial.Parity = Parity.None;
            _serial.StopBits = StopBits.One;
            _serial.ReadTimeout = 500;
            _serial.WriteTimeout = 500;
            _serial.DataReceived += _serial_DataReceived;

            _o2AnalyzerMonitoringTimer = new System.Timers.Timer();
            _o2AnalyzerMonitoringTimer.Interval = 1000;
            _o2AnalyzerMonitoringTimer.Elapsed += _o2AnalyzerTimer_Elapsed;
            _o2AnalyzerMonitoringTimer.Start();

            _o2AnalyzerLogTimer = new System.Timers.Timer();
            _o2AnalyzerLogTimer.Interval = LogSaveInterval * 1000;
            _o2AnalyzerLogTimer.Elapsed += _o2AnalyzerLogTimer_Elapsed;
            _o2AnalyzerLogTimer.Start();

            _o2AnalyzerTimeoutTimer = new System.Timers.Timer();
            _o2AnalyzerTimeoutTimer.Interval = 500;
            _o2AnalyzerTimeoutTimer.AutoReset = false;
            _o2AnalyzerTimeoutTimer.Elapsed += _o2AnalyzerTimeoutTimer_Elapsed;


            InitRealTimeLogTable();


        }

        private void InitRealTimeLogTable()
        {
            realTimeLogDT = new System.Data.DataTable();

            realTimeLogDT.Columns.Add("Time", typeof(string));
            realTimeLogDT.Columns.Add("Target", typeof(string));
            realTimeLogDT.Columns.Add("Status", typeof(string));
            realTimeLogDT.Columns.Add("Alarm", typeof(string));
            realTimeLogDT.Columns.Add("Alarm Me", typeof(string));
            realTimeLogDT.Columns.Add("N2 압력", typeof(string));
            realTimeLogDT.Columns.Add("FrotZ SV(L/min)", typeof(string));
            realTimeLogDT.Columns.Add("FrotZ PV(L/min)", typeof(string));
            realTimeLogDT.Columns.Add("ExitZ SV(L/min)", typeof(string));
            realTimeLogDT.Columns.Add("ExitZ PV(L/min)", typeof(string));
            realTimeLogDT.Columns.Add("O2 mV", typeof(string));
            realTimeLogDT.Columns.Add("Fort PPM PV", typeof(string));
            realTimeLogDT.Columns.Add("Exit PPM PV", typeof(string));
            realTimeLogDT.Columns.Add("Reflow PPM SV", typeof(string));
            realTimeLogDT.Columns.Add("Reflow PPM PV", typeof(string));
            realTimeLogDT.Columns.Add("Supply PPM PV", typeof(string));

            realTimeLogRow = realTimeLogDT.NewRow();

            realTimeLogRow["Time"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            realTimeLogRow["Target"] = GetO2AnalyzerSolValveState();
            realTimeLogRow["Status"] = IsConnected ? "Connected" : "Disconnected";
            realTimeLogRow["Alarm"] = IsAlarm ? "Alarm" : "None";
            realTimeLogRow["Alarm Me"] = AlarmMessage;
            realTimeLogRow["N2 압력"] = "0";
            realTimeLogRow["FrotZ SV(L/min)"] = "0";
            realTimeLogRow["FrotZ PV(L/min)"] = "0";
            realTimeLogRow["ExitZ SV(L/min)"] = "0";
            realTimeLogRow["ExitZ PV(L/min)"] = "0";
            realTimeLogRow["O2 mV"] = "0";
            realTimeLogRow["Fort PPM PV"] = "0";
            realTimeLogRow["Exit PPM PV"] = "0";
            realTimeLogRow["Reflow PPM SV"] = "0";
            realTimeLogRow["Reflow PPM PV"] = "0";
            realTimeLogRow["Supply PPM PV"] = "0";

        }
        /// <summary>
        /// 실시간 LOG 데이터 갱신 메서드
        /// </summary>
        /// <param name="time"> 저장시간 </param>
        /// <param name="target"> 벨브 상태 </param>
        /// <param name="status"> 연결 상태 </param>
        /// <param name="alarm"> 알람 유무</param>
        /// <param name="alarmMe"> 알람 메시지</param>
        /// <param name="n2Pressure"> 질소압력 </param>
        /// <param name="frotZSv"> 입구유량SV </param>
        /// <param name="frotZPv"> 출구유량SV </param>
        /// <param name="extZSv"> 출구유량SV </param>
        /// <param name="extZPv"> 출구유량PV </param>
        /// <param name="o2mV"> 산소분석기 신호 전압 </param>
        /// <param name="fortPpmPv"> 입구존 산소농도 </param>
        /// <param name="extPpmPv"> 출구존 산소농도 </param>
        /// <param name="reflowPpmPv"> 리플로우 산소농도 </param>
        /// <param name="supplyPpmSv"> 공급순도SV </param>
        /// <param name="supplyPpmPv"> 공급순도PV </param>
        public static void UpdateRealTimeLogRow(string time = null,
                                          string target = null,
                                          string status = null,
                                          string alarm = null,
                                          string alarmMe = null,
                                          string n2Pressure = null,
                                          string frotZSv = null,
                                          string frotZPv = null,
                                          string exitZSv = null,
                                          string exitZPv = null,
                                          string o2mV = null,
                                          string fortPpmPv = null,
                                          string exitPpmPv = null,
                                          string reflowPpmSv = null,
                                          string reflowPpmPv = null,
                                          string supplyPpmPv = null)
        {
            if (realTimeLogDT == null || realTimeLogRow == null)
                return;

            if (time != null) realTimeLogRow["Time"] = time ;
            if (target != null) realTimeLogRow["Target"] = target;
            if (status != null) realTimeLogRow["Status"] = status;
            if (alarm != null) realTimeLogRow["Alarm"] = alarm;
            if (alarmMe != null) realTimeLogRow["Alarm Me"] = alarmMe;
            if (n2Pressure != null) realTimeLogRow["N2 압력"] = n2Pressure;
            if (frotZSv != null) realTimeLogRow["FrotZ SV(L/min)"] = frotZSv;
            if (frotZPv != null) realTimeLogRow["FrotZ PV(L/min)"] = frotZPv;
            if (exitZSv != null) realTimeLogRow["ExitZ SV(L/min)"] = exitZSv;
            if (exitZPv != null) realTimeLogRow["ExitZ PV(L/min)"] = exitZPv;
            if (o2mV != null) realTimeLogRow["O2 mV"] = o2mV;
            if (fortPpmPv != null) realTimeLogRow["Fort PPM PV"] = fortPpmPv;
            if (exitPpmPv != null) realTimeLogRow["Exit PPM PV"] = exitPpmPv;
            if (reflowPpmSv != null) realTimeLogRow["Reflow PPM SV"] = reflowPpmSv;
            if (reflowPpmPv != null) realTimeLogRow["Reflow PPM PV"] = reflowPpmPv;
            if (supplyPpmPv != null) realTimeLogRow["Supply PPM PV"] = supplyPpmPv;
        }

        public void Dispose()
        {
            _o2AnalyzerMonitoringTimer.Stop();
            _o2AnalyzerLogTimer.Stop();
            if (IsConnected) { Disconnect(); }
        }

        private void _o2AnalyzerLogTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            SaveLog();
        }

        public void Connect()
        {
            if (IsConnected) { return; }
            try
            {
                if (!IsConnected && SerialPort.GetPortNames().Contains(PortName))
                {
                    _serial.PortName = PortName;
                    _serial.Open();
                    IsConnected = true;
                    UpdateRealTimeLogRow( status: IsConnected ? "Connected" : "Disconnected");
                    O2AnalyzerConnectStateChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception) { }
        }

        public void Disconnect()
        {
            if (!IsConnected) { return; }

            try
            {
                if (IsConnected)
                {
                    _o2AnalyzerTimeoutTimer.Stop();
                    _serial.Close();
                    IsConnected = false;
                    UpdateRealTimeLogRow(status: IsConnected ? "Connected" : "Disconnected");
                    O2AnalyzerConnectStateChanged?.Invoke(this, EventArgs.Empty);
                }
            }
            catch (Exception) { }
        }

        private void _o2AnalyzerTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            O2AnalyzerSequence();
        }

        private void O2AnalyzerSequence()
        {
            try
            {
                // 설정이 변경되었을 경우 Disconnect
                if (_serial.PortName != PortName)
                {
                    Disconnect();
                }

                // 연결이 안되어있을 경우 Connect 시도
                if (!IsConnected) { Connect(); }

                if (!IsConnected) { return; }

                byte[] data = new byte[5];
                data[0] = STX;
                data[1] = CMD_READ;
                data[3] = DATA_CNT;
                data[4] = ETX;
                switch (ReadStep)
                {
                    case 0:
                        ReadStep = 1;
                        data[2] = REGISTER_O2CONCENTRATION;
                        if (_serial.IsOpen)
                        {
                            _serial.Write(data, 0, data.Length);
                            if (!_o2AnalyzerTimeoutTimer.Enabled) { _o2AnalyzerTimeoutTimer.Start(); }
                        }
                        break;
                    case 1:
                        ReadStep = 0;
                        data[2] = REGISTER_SENSOR_VOLTAGE;
                        if (_serial.IsOpen)
                        {
                            _serial.Write(data, 0, data.Length);
                            if (!_o2AnalyzerTimeoutTimer.Enabled) { _o2AnalyzerTimeoutTimer.Start(); }
                        }
                        break;
                        //case 2:
                        //    ReadStep = 0;
                        //    data[2] = REGISTER_SPAN_CONCENTRATION;
                        //    if (_serial.IsOpen)
                        //    {
                        //        _serial.Write(data, 0, data.Length);
                        //        if (!_o2AnalyzerTimeoutTimer.Enabled) { _o2AnalyzerTimeoutTimer.Start(); }
                        //    }
                        //    break;
                }
            }
            catch (Exception)
            {
                //SetAlarm(true, $"O2 Analyzer Sequence Error");
                SetAlarm(true, 3);
            }
        }

        private void _serial_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                int len = _serial.BytesToRead;
                if (len <= 0) { return; }

                byte[] data = new byte[len];
                _serial.Read(data, 0, data.Length);

                // Read값을 버퍼에 저장
                for (int i = 0; i < data.Length; i++)
                {
                    // 버퍼 최대 크기는 1024
                    if (_buffer.Count >= 1024) { _buffer.RemoveAt(0); }
                    _buffer.Add(data[i]);
                }

                // 버퍼 길이가 최소 9는 되어야함
                if (_buffer.Count < 9) { return; }

                // ETX가 없으면 return
                if (!_buffer.Contains(ETX)) { return; }

                // ETX의 index를 찾는다
                int etxIndex = _buffer.LastIndexOf(0x03);

                // index에서 8칸을 뺀 값이 STX인지 확인한다.
                if (_buffer[etxIndex - 8] == STX)
                {
                    _o2AnalyzerTimeoutTimer.Stop();

                    // 사용할 값을 잘라 저장하고 버퍼 청소
                    byte[] subBuffer = new byte[9];
                    for (int i = 0; i < subBuffer.Length; i++)
                    {
                        subBuffer[i] = _buffer[etxIndex - 8 + i];
                    }
                    _buffer.Clear();

                    // 통신 Timeout 알람 발생중일 경우 해당 알람 Clear
                    // 추후 enum으로 수정 필요
                    if(AlarmMessage == AlarmMessageList[1]) 
                    { 
                        //SetAlarm(false, "");
                        SetAlarm(false, 0); 
                    }

                    // float 변환
                    byte[] fdata = new byte[4];
                    fdata[0] = subBuffer[subBuffer.Length - 5];
                    fdata[1] = subBuffer[subBuffer.Length - 4];
                    fdata[2] = subBuffer[subBuffer.Length - 3];
                    fdata[3] = subBuffer[subBuffer.Length - 2];
                    float fval = BitConverter.ToSingle(fdata, 0);

                    // 데이터 처리
                    switch (subBuffer[2])
                    {
                        case REGISTER_O2CONCENTRATION:
                            O2Concentration = fval;
                            O2AnalyzerDataReceived?.Invoke(this, new O2AnalyzerData(REGISTER_O2CONCENTRATION, fval));
                            break;
                        case REGISTER_SENSOR_VOLTAGE:
                            SensorVoltage = fval;
                            UpdateRealTimeLogRow(o2mV: Math.Round(SensorVoltage / 1000.0f, 2).ToString());
                            O2AnalyzerDataReceived?.Invoke(this, new O2AnalyzerData(REGISTER_SENSOR_VOLTAGE, fval));
                            break;
                    }
                }
            }
            catch (Exception)
            {
                //SetAlarm(true, $"Data Received Error");
                SetAlarm(true, 2);
            }
        }
        private void _o2AnalyzerTimeoutTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            try
            {
                //SetAlarm(true, $"O2 Analyzer Timeout Error");
                SetAlarm(true, 1); 
            }
            catch (Exception) { }
        }

        public void Save()
        {
            _o2AnalyzerConfig.Save();
        }
        /// <summary>
        /// 26.03.22 lkb 수정
        /// dataRow 값으로 로그 기록
        /// </summary>
        public void SaveLog()
        {
            try
            {
                if (_o2AnalyzerLogTimer.Interval != LogSaveInterval * 1000)
                {
                    _o2AnalyzerLogTimer.Interval = LogSaveInterval * 1000;
                }
                UpdateRealTimeLogRow(
                    time: DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    target: GetO2AnalyzerSolValveState(),
                    reflowPpmSv: PpmSv.ToString()
                );

                string directoryPath = $"{Application.StartupPath}\\Logs\\O2Analyzer";

                if (!Directory.Exists(directoryPath)) { Directory.CreateDirectory(directoryPath); }

                LogFilePath = $"{directoryPath}\\{DateTime.Now:yyyy-MM-dd}_O2Analyzer.Log";

                bool logFileExists = !File.Exists(LogFilePath);
                using (FileStream fs = new FileStream(LogFilePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
                {
                    using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
                    {
                        if (logFileExists)
                        {
                            //sw.WriteLine($"Time\tTarget\tStatus\tAlarm\tAlarm Message\tFront Zone FlowRate PV(L/min)\tExit Zone FlowRate PV(L/min)\tPPM SV\tPPM PV\tO2 mV");
                            sw.WriteLine(GetRealTimeLogHeader());
                        }
                        //string time = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                        //string target = GetO2AnalyzerSolValveState();
                        //string alarm = IsAlarm ? "Alarm" : "None";
                        //string status = IsConnected ? "Connected" : "Disconnected";
                        //sw.WriteLine($"{time}\t{target}\t{status}\t{alarm}\t{AlarmMessage}\t{Math.Round(FrontZoneFlowRatePv/40.0f)}\t{Math.Round(ExitZoneFlowRatePv / 40.0f)}\t{Math.Round(PpmSv)}\t{O2Concentration}\t{Math.Round(SensorVoltage / 1000.0f, 2)}");
                        sw.WriteLine(GetRealTimeLogLine());
                    }
                }
            }
            catch (Exception ex)
            {
                //SetAlarm(true, $"O2 Analyzer Sequence Error");
                SetAlarm(true, 4);
            }
        }


        private string GetRealTimeLogHeader()
        {
            return string.Join("\t",
                realTimeLogDT.Columns
                             .Cast<DataColumn>()
                             .Select(c => c.ColumnName));
        }

        private string GetRealTimeLogLine()
        {
            return string.Join("\t", new string[]
            {
                realTimeLogRow["Time"].ToString(),
                realTimeLogRow["Target"].ToString(),
                realTimeLogRow["Status"].ToString(),
                realTimeLogRow["Alarm"].ToString(),
                realTimeLogRow["Alarm Me"].ToString(),
                realTimeLogRow["N2 압력"].ToString(),
                realTimeLogRow["FrotZ SV(L/min)"].ToString(),
                realTimeLogRow["FrotZ PV(L/min)"].ToString(),
                realTimeLogRow["ExitZ SV(L/min)"].ToString(),
                realTimeLogRow["ExitZ PV(L/min)"].ToString(),
                realTimeLogRow["O2 mV"].ToString(),
                realTimeLogRow["Fort PPM PV"].ToString(),
                realTimeLogRow["Exit PPM PV"].ToString(),
                realTimeLogRow["Reflow PPM SV"].ToString(),
                realTimeLogRow["Reflow PPM PV"].ToString(),
                realTimeLogRow["Supply PPM PV"].ToString()
            });
        }

        private string GetO2AnalyzerSolValveState()
        {
            if (O2AnalyzerSolValveState.IsBitOn(0)) { return Langs.FrontCurtainZone; }
            if (O2AnalyzerSolValveState.IsBitOn(1)) { return Langs.ExitCurtainZone; }
            if (O2AnalyzerSolValveState.IsBitOn(2)) { return Langs.O2AnalyzerReflow; }
            if (O2AnalyzerSolValveState.IsBitOn(3)) { return Langs.O2AnalyzerSupply; }

            return "None";
        }
        /// <summary>
        /// lkb 알람메시지 stirng 에서 List<Stirng>으로 변경
        /// 
        /// </summary>
        /// <param name="isAlarm"></param>
        /// <param name="i"></param>
        public void SetAlarm(bool isAlarm, int AlarmIdx)
        {
            IsAlarm = isAlarm;
            AlarmMessage = AlarmMessageList[AlarmIdx];
            if(AlarmIdx == 0)
            {
                IsConnectedAlram = false;
            }else if(AlarmIdx == 1)
            {
                IsConnectedAlram = true;
            }

            UpdateRealTimeLogRow(alarm: IsAlarm ? "Alarm" : "None", alarmMe: AlarmMessage);

            O2AnalyzerAlarmOccurred?.Invoke(this, AlarmMessage);
        }

    }
    public class O2AnalyzerData
    {
        public byte Register { get; set; } = 0x00;

        public float Value { get; set; } = 0.0f;

        public O2AnalyzerData(byte register, float value)
        {
            Register = register;
            Value = value;
        }
    }

}
