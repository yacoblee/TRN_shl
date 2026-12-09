using LgitGwangju.Data;
using LgitGwangju.Lib;
using LgitGwangju.View;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TsmReference;

namespace LgitGwangju.Model
{
    public class LgitGwangjuMesModel : IDisposable
    {
        #region Config

        private LgitGwangjuMesConfig _config;

        public bool IsPassiveMode
        {
            get
            {
                return _config.IsPassiveMode;
            }
            set
            {
                if (_config.IsPassiveMode != value)
                {
                    _config.IsPassiveMode = value;
                }
            }
        }
        public bool UseAutoStart
        {
            get
            {
                return _config.UseAutoStart;
            }
            set
            {
                if (_config.UseAutoStart != value)
                {
                    _config.UseAutoStart = value;
                }
            }
        }
        public string IpAddress
        {
            get
            {
                return _config.IpAddress;
            }
            set
            {
                if (_config.IpAddress != value)
                {
                    _config.IpAddress = value;
                }
            }
        }
        public int Port
        {
            get
            {
                return _config.Port;
            }
            set
            {
                if (_config.Port != value)
                {
                    _config.Port = value;
                }
            }
        }
        public int ReconnectInterval
        {
            get
            {
                return _config.ReconnectInterval;
            }
            set
            {
                if (_config.ReconnectInterval != value)
                {
                    _config.ReconnectInterval = value;
                }
            }
        }
        public int Timeout
        {
            get
            {
                return _config.Timeout;
            }
            set
            {
                if (_config.Timeout != value)
                {
                    _config.Timeout = value;
                }
            }
        }
        public int ResendCount
        {
            get
            {
                return _config.ResendCount;
            }
            set
            {
                if (_config.ResendCount != value)
                {
                    _config.ResendCount = value;
                }
            }
        }
        public int Line
        {
            get
            {
                return _config.Line;
            }
            set
            {
                if (_config.Line != value)
                {
                    _config.Line = value;
                }
            }
        }
        public int RmsLevel
        {
            get
            {
                return _config.RmsLevel;
            }
            set
            {
                if (_config.RmsLevel != value)
                {
                    _config.RmsLevel = value;
                }
            }
        }
        public int ModelIdType
        {
            get
            {
                return _config.ModelIdType;
            }
            set
            {
                if (_config.ModelIdType != value)
                {
                    _config.ModelIdType = value;
                }
            }
        }

        public string Password
        {
            get
            {
                return _config.Password;
            }
            set
            {
                if (_config.Password != value)
                {
                    _config.Password = value;
                }
            }
        }

        #endregion

        #region Event

        public event EventHandler<string> LogOccurred;
        public event EventHandler StartStateChanged;
        public event EventHandler ConnectStateChanged;
        public event EventHandler<string> DataReceived;
        public event EventHandler<LgitGwangjuAlarm> AlarmOccurred;

        // Message Event
        public event EventHandler<bool> MgsDnmReceived;
        public event EventHandler<bool> Mgs111Received;
        public event EventHandler<LgitGwangjuAlarm> Mgs112Received;
        public event EventHandler<LgitMgs113> Mgs113Received;

        #endregion

        List<char> _buffer;

        private readonly LgitGwangjuTcp _tcp;
        public bool IsStarted => _tcp.IsStarted;
        public bool IsConnected => _tcp.IsConnected;
        public string GroupLotId { get; set; } = "";
        public string ModelId { get; set; } = "";
        public string PpId { get; set; } = "";
        public string PpBodyCount { get; set; } = "";
        public string PpBody { get; set; } = "";





        private System.Timers.Timer _timeoutTimer;
        private LgitGwangjuMesSendItem _currentItem = null;

        private readonly object _sendLock = new object();
        private readonly object _recvLock = new object();



        public LgitGwangjuMesModel(LgitGwangjuMesConfig config)
        {
            _config = config;

            _buffer = new List<char>();

            _tcp = new LgitGwangjuTcp();
            _tcp.StartStateChanged += OnStartStateChanged;
            _tcp.ConnectStateChanged += OnConnectStateChanged;
            _tcp.LogOccurred += OnLogOccurred;
            _tcp.AlarmOccurred += OnAlarmOccurred;
            _tcp.DataReceived += OnDataReceived;

            _timeoutTimer = new System.Timers.Timer();
            _timeoutTimer.AutoReset = false;
            _timeoutTimer.Interval = Timeout;
            _timeoutTimer.Elapsed += TimeoutCheck;

            if (UseAutoStart && IPAddress.TryParse(IpAddress, out IPAddress ipAddress)) { Start(); }
        }
        public void Dispose()
        {
            if (_tcp != null)
            {
                _tcp.StartStateChanged -= OnStartStateChanged;
                _tcp.ConnectStateChanged -= OnConnectStateChanged;
                _tcp.LogOccurred -= OnLogOccurred;
                _tcp.AlarmOccurred -= OnAlarmOccurred;
                _tcp.DataReceived -= OnDataReceived;
                _tcp.Dispose();
            }
        }
        private void OnStartStateChanged(object sender, EventArgs e)
        {
            StartStateChanged?.Invoke(this, e);
        }
        private void OnConnectStateChanged(object sender, EventArgs e)
        {
            ConnectStateChanged?.Invoke(this, e);
        }
        private void OnLogOccurred(object sender, string e)
        {
            LogOccurred?.Invoke(this, e);
        }
        private void OnAlarmOccurred(object sender, LgitGwangjuAlarm e)
        {
            AlarmOccurred?.Invoke(this, e);
        }


        private void OnDataReceived(object sender, byte[] e)
        {
            try
            {
                lock (_recvLock)
                {
                    string msg = Encoding.UTF8.GetString(e);
                    LogOccurred?.Invoke(this, $"[Recv] {msg}");

                    // 버퍼 크기는 1024
                    for (int i = 0; i < msg.Length; i++)
                    {
                        _buffer.Add(msg[i]);
                        if (_buffer.Count >= 1024) { _buffer.RemoveAt(0); }
                    }

                    // 길이가 0은 아닌지 검사
                    if (_buffer.Count <= 0) { return; }
                    // ']'가 있는지 검사
                    if (!_buffer.Contains(']')) { return; }
                    // '['가 있는지 검사
                    if (!_buffer.Contains('[')) { return; }
                    // '|'가 있는지 검사
                    if (!_buffer.Contains('|')) { return; }

                    // 끝부터 '[' 위치 찾기
                    int startidx = _buffer.LastIndexOf('[');
                    // ']'까지 자르고 나머지 데이터 버림
                    int endidx = _buffer.LastIndexOf(']');

                    // 데이터 1차 완성
                    string data = "";
                    for (int i = startidx; i <= endidx; i++) { data += _buffer[i]; }
                    string[] splitMsg = data.Split('|');

                    // 1차로 완성한 데이터의 split 개수가 20개 이하인지 검사
                    if (splitMsg.Length < 20) { return; }

                    // 내가 보낸 명령어가 null이 되었는지 검사
                    if (_currentItem == null || _currentItem.Message == null) { return; }

                    string[] splitCmd = _currentItem.Message.Split('|');

                    bool isRecipeOpen = _currentItem.IsRecipeOpen;

                    // 타임 아웃 초기화
                    _timeoutTimer.Stop();
                    // 보낸 명령어 백업후 현재 버퍼 초기화
                    _currentItem = null;
                    // 버퍼 청소
                    _buffer.Clear();

                    // 데이터 처리
                    ResponseCheck(splitCmd, splitMsg, isRecipeOpen);
                }
            }
            catch (Exception)
            {
            }
        }

        private void ResponseCheck(string[] splitCmd, string[] splitMsg, bool isRecipeOpen)
        {
            if (ActionIdCheck(splitCmd[0], splitMsg[0])) { LogOccurred?.Invoke(this, $"Action ID 확인: {splitMsg[0]}"); }
            else
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesActionIdCheckFail, "Action ID 확인 실패"));
                return;
            }

            if (splitCmd[1].Replace("R", "S") == splitMsg[1])
            {
                //ActiveCmdList.RemoveAt(0);
                LogOccurred?.Invoke(this, $"Message ID 확인: {splitMsg[1]}");
                switch (splitMsg[1])
                {
                    case "MGSDNM":
                        if (splitCmd[11] == "CUS_SEL_WORKINFO_BY_EQPT_AC")
                        {
                            // bizRule Nmae 확인
                            if (splitMsg[11] == "CUS_SEL_WORKINFO_BY_EQPT_AC")
                            {
                                LogOccurred?.Invoke(this, $"bizRule 확인: {splitMsg[11]}");
                                var parsingData = splitMsg[13].Split(';').FirstOrDefault(x => x.StartsWith("INFO="))?.Substring("INFO=".Length).Split(',');
                                ModelId = parsingData[0];
                                GroupLotId = parsingData[3];
                                LogOccurred?.Invoke(this, $"Model ID: {ModelId}, GroupLot ID: {GroupLotId}");
                                MgsDnmReceived?.Invoke(this, isRecipeOpen);
                            }
                            else
                            {
                                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesBizRuleCheckFail, "biz Rule 확인 실패"));
                                return;
                            }
                        }
                        else
                        {
                            // bizRule Nmae 확인
                            if (splitMsg[11] == "CUS_SEL_PROD_BY_GROUPLOT_AC")
                            {
                                LogOccurred?.Invoke(this, $"bizRule 확인: {splitMsg[11]}");
                                var parsingData = splitMsg[12].Split(';').FirstOrDefault(x => x.StartsWith("GROUPLOT=")).Substring("GROUPLOT=".Length);
                                // GroupLot 동일 여부
                                if (GroupLotId == parsingData) { LogOccurred?.Invoke(this, $"GroupLot ID 확인: {parsingData}"); }
                                else
                                {
                                    AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesGroupLotIdCheckFail, "GroupLot ID 확인 실패"));
                                    return;
                                }

                                // PRODID, REP_PRODID 확인
                                if (ModelIdType == (int)ModelIdTypeInfo.PRODID)
                                {
                                    ModelId = splitMsg[13].Split(';').FirstOrDefault(x => x.StartsWith("(OUTDATA)PRODID=")).Substring("(OUTDATA)PRODID=".Length);
                                    LogOccurred?.Invoke(this, $"PRODID 사용: {ModelId}");
                                }
                                else
                                {
                                    ModelId = splitMsg[13].Split(';').FirstOrDefault(x => x.StartsWith("REP_PRODID=")).Substring("REP_PRODID=".Length);
                                    LogOccurred?.Invoke(this, $"REP_PRODID 사용: {ModelId}");
                                }
                                if (ModelId != "NG") { MgsDnmReceived?.Invoke(this, isRecipeOpen); }
                                else
                                {
                                    AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesModelIdIsNg, $"Model ID가 NG입니다."));
                                    return;
                                }
                            }
                            else
                            {
                                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesBizRuleCheckFail, "biz Rule 확인 실패"));
                                return;
                            }
                        }
                        break;
                    case "MGS111":
                        if (ModelId == splitMsg[10])
                        {
                            LogOccurred?.Invoke(this, $"Model ID 확인: {splitMsg[10]}");
                            if (splitMsg[12] == "0")
                            {
                                LogOccurred?.Invoke(this, $"SIDE 확인: {splitMsg[12]}");
                                // Recipe ID 획득
                                PpId = splitMsg[13];
                                if (splitMsg[14] == "0")
                                {
                                    LogOccurred?.Invoke(this, $"이슈코드 확인: {splitMsg[10]}");
                                    Mgs111Received?.Invoke(this, isRecipeOpen);
                                }
                                else
                                {
                                    // 이슈 있음 - 작업 불가능 에러
                                    AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesIssueCodeCheckFail, $"{splitMsg[15]}"));
                                    return;
                                }
                            }
                            else
                            {
                                // Side(작업위치) 에러
                                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesSideCheckFail, "SIDE 확인 실패"));
                                return;
                            }
                        }
                        else
                        {
                            AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesModelIdCheckFail, "Model ID 확인 실패"));
                            return;
                        }
                        break;
                    case "MGS112":
                        if (ModelId == splitMsg[10])
                        {
                            LogOccurred?.Invoke(this, $"Model ID 확인: {splitMsg[10]}");
                            if (splitMsg[12] == "0")
                            {
                                LogOccurred?.Invoke(this, $"SIDE 확인: {splitMsg[12]}");

                                if (PpId == splitMsg[13])
                                {
                                    LogOccurred?.Invoke(this, $"Recipe ID 확인: {splitMsg[13]}");

                                    if (splitMsg[14] == "0")
                                    {
                                        LogOccurred?.Invoke(this, $"이슈코드 확인: {splitMsg[10]}");
                                        Mgs112Received?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.None, $"", isRecipeOpen));
                                    }
                                    else
                                    {
                                        // 이슈 있음 - 작업 불가능 에러
                                        Mgs112Received?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesIssueCodeCheckFail, $"{splitMsg[15]}", isRecipeOpen));
                                        return;
                                    }
                                }
                                else
                                {
                                    // Recipe ID가 다를 경우 에러
                                    Mgs112Received?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesRecipeIdCheckFail, "Recipe ID 확인 실패", isRecipeOpen));
                                    return;
                                }
                            }
                            else
                            {
                                // Side(작업위치) 에러
                                Mgs112Received?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesSideCheckFail, "SIDE 확인 실패", isRecipeOpen));
                                return;
                            }
                        }
                        else
                        {
                            Mgs112Received?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesModelIdCheckFail, "Model ID 확인 실패", isRecipeOpen));
                            return;
                        }
                        break;
                    case "MGS113":
                        if (ModelId == splitMsg[10])
                        {
                            LogOccurred?.Invoke(this, $"Model ID 확인: {splitMsg[10]}");
                            if (splitMsg[12] == "0")
                            {
                                LogOccurred?.Invoke(this, $"SIDE 확인: {splitMsg[12]}");

                                if (PpId == splitMsg[13])
                                {
                                    LogOccurred?.Invoke(this, $"Recipe ID 확인: {splitMsg[13]}");

                                    PpBodyCount = splitMsg[14];
                                    PpBody = splitMsg[15];

                                    Mgs113Received?.Invoke(this, new LgitMgs113(PpBodyCount, PpBody, isRecipeOpen));
                                }
                                else
                                {
                                    // Recipe ID가 다를 경우 에러
                                    AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesRecipeIdCheckFail, "Recipe ID 확인 실패", isRecipeOpen));
                                    return;
                                }
                            }
                            else
                            {
                                // Side(작업위치) 에러
                                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesSideCheckFail, "SIDE 확인 실패", isRecipeOpen));
                                return;
                            }
                        }
                        else
                        {
                            AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesModelIdCheckFail, "Model ID 확인 실패", isRecipeOpen));
                            return;
                        }
                        break;
                }
            }
            else
            {
                AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.MesMessageIdCheckFail, "Message ID 확인 실패"));
                return;
            }
        }
        private bool ActionIdCheck(string cmd, string msg)
        {
            bool actionIdCheck = false;
            switch (cmd)
            {
                case "[DNMRE":
                    if (msg == "[DNMSE") { actionIdCheck = true; }
                    break;
                case "[RMSRE":
                    if (msg == "[RMSSE") { actionIdCheck = true; }
                    break;
                case "[LOTRE":
                    if (msg == "[LOTSE") { actionIdCheck = true; }
                    break;
                case "[SNRE":
                    if (msg == "[SNSE") { actionIdCheck = true; }
                    break;
            }
            return actionIdCheck;
        }

        private void TimeoutCheck(object sender, EventArgs e)
        {
            lock (_sendLock)
            {
                if (_currentItem == null) { return; }

                if (_currentItem.RetryCount >= ResendCount)
                {
                    _currentItem = null;
                    AlarmOccurred?.Invoke(this, new LgitGwangjuAlarm(LgitGwangjuAlarmInfo.TcpTimeoutError, "Tcp Time Out Error"));
                }
                else
                {
                    _currentItem.RetryCount++;
                    _timeoutTimer.Start();
                }
            }
        }
        public void Send(string msg, bool isRecipeOpen = false)
        {
            LogOccurred?.Invoke(this, $"[Send] {msg}");

            var item = new LgitGwangjuMesSendItem
            {
                Message = msg,
                RetryCount = 0,
                IsRecipeOpen = isRecipeOpen
            };

            if (!_timeoutTimer.Enabled) { _timeoutTimer.Start(); }

            lock (_sendLock)
            {
                _currentItem = item;
                _tcp.Send(_currentItem.Message);
            }
        }

        public void Start()
        {
            if (IPAddress.TryParse(IpAddress, out IPAddress ip))
            {
                LogOccurred?.Invoke(this, $"MES Connect Start");
                _tcp.IsPassiveMode = IsPassiveMode;
                _tcp.Ip = ip;
                _tcp.Port = Port;
                _tcp.ReconnectInterval = ReconnectInterval;
                _tcp.Start();
            }
            else
            {
                LogOccurred?.Invoke(this, $"MES Start Error");
            }
        }
        public void Save()
        {
            LogOccurred?.Invoke(this, $"MES Data Save");
            _config.Save();
        }

        public void SendMgrDnm0(bool isRecipeOpen)
        {
            if (RmsLevel >= (int)RmsLevelInfo.Lv3)
            {
                LogOccurred?.Invoke(this, "Send MGRDNM");
                string msg = new LgitGwangjuMesMessage().ToStringMgrDnm0();
                Send(msg, isRecipeOpen);
            }
        }
        public void SendMgrDnm1(string groupLotId, bool isRecipeOpen)
        {
            if (RmsLevel >= (int)RmsLevelInfo.Lv3)
            {
                LogOccurred?.Invoke(this, "Send MGRDNM");
                string msg = new LgitGwangjuMesMessage().ToStringMgrDnm1(groupLotId);
                GroupLotId = groupLotId;
                Send(msg, isRecipeOpen);
            }
        }
        public void SendMgr111(bool isRecipeOpen)
        {
            if (RmsLevel >= (int)RmsLevelInfo.Lv3)
            {
                LogOccurred?.Invoke(this, "Send MGR111");
                string msg = new LgitGwangjuMesMessage().ToStringMgr111(ModelId);
                Send(msg, isRecipeOpen);
            }
        }
        public void SendMgr112(string ppBodyCount, string ppBody, bool isRecipeOpen)
        {
            if (RmsLevel >= (int)RmsLevelInfo.Lv4)
            {
                LogOccurred?.Invoke(this, "Send MGR112");
                string msg = new LgitGwangjuMesMessage().ToStringMgr112(ModelId, PpId, ppBodyCount, ppBody);
                Send(msg, isRecipeOpen);
            }
        }
        public void SendMgr113(bool isRecipeOpen)
        {
            if (RmsLevel >= (int)RmsLevelInfo.Lv5)
            {
                LogOccurred?.Invoke(this, "Send MGR113");
                string msg = new LgitGwangjuMesMessage().ToStringMgr113(ModelId, PpId);
                Send(msg, isRecipeOpen);
            }
        }
    }

    public class LgitGwangjuMesSendItem
    {
        public string Message { get; set; }
        public int RetryCount { get; set; }
        public bool IsRecipeOpen { get; set; }
    }



    public class LgitGwangjuMesMessage
    {
        // 고정 항목
        /// <summary>
        /// Action ID
        /// </summary>
        public string ActionId { get; set; } = "";
        /// <summary>
        /// Message ID
        /// </summary>
        public string MessageId { get; set; } = "";
        /// <summary>
        /// On/Off Mode
        /// </summary>
        public string OnOffMode { get; set; } = "ON";
        /// <summary>
        /// Event 시각
        /// </summary>
        public string EventTime { get; set; } = "";
        /// <summary>
        /// 공정 코드
        /// </summary>
        public string ProcessCode { get; set; } = "";
        /// <summary>
        /// 설비 Segment
        /// </summary>
        public string EquipmentSegment { get; set; } = "";
        /// <summary>
        /// 설비 코드
        /// </summary>
        public string EquipmentCode { get; set; } = "";
        /// <summary>
        /// Port
        /// </summary>
        public string Port { get; set; } = "";
        /// <summary>
        /// ID TYPE
        /// </summary>
        public string IdType { get; set; } = "";
        /// <summary>
        /// ID
        /// </summary>
        public string Id { get; set; } = "";
        /// <summary>
        /// 모델 ID
        /// </summary>
        public string ModelId { get; set; } = "";

        /// <summary>
        /// ATTRIBUTE01
        /// </summary>
        public string Attribute01 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE02
        /// </summary>
        public string Attribute02 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE03
        /// </summary>
        public string Attribute03 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE04
        /// </summary>
        public string Attribute04 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE05
        /// </summary>
        public string Attribute05 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE06
        /// </summary>
        public string Attribute06 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE07
        /// </summary>
        public string Attribute07 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE08
        /// </summary>
        public string Attribute08 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE09
        /// </summary>
        public string Attribute09 { get; set; } = "";
        /// <summary>
        /// ATTRIBUTE10
        /// </summary>
        public string Attribute10 { get; set; } = "";

        // 변동 항목
        // MGRDNM
        /// <summary>
        /// bizRule Name
        /// </summary>
        public string BizRuleName { get; set; } = "";
        /// <summary>
        /// Input Parameter
        /// </summary>
        public string InputParameter { get; set; } = "";
        /// <summary>
        /// Output DataSet명
        /// </summary>
        public string OutputDataSetName { get; set; } = "";

        // MGR111, MGR112, MGR113
        /// <summary>
        /// 차수
        /// </summary>
        public string SequenceNo { get; set; } = "";
        /// <summary>
        /// 사이드
        /// </summary>
        public string Side { get; set; } = "";

        // MGR112, MGR113
        /// <summary>
        /// PPID
        /// </summary>
        public string PpId { get; set; } = "";

        // MGR112
        /// <summary>
        /// PPBODY_COUNT
        /// </summary>
        public string PpBodyCount { get; set; } = "";
        /// <summary>
        /// PPBODY
        /// </summary>
        public string PpBody { get; set; } = "";

        // MGR001
        /// <summary>
        /// Quantity
        /// </summary>
        public string Quantity { get; set; } = "";
        /// <summary>
        /// Unit
        /// </summary>
        public string Unit { get; set; } = "";
        /// <summary>
        /// 자공정 측정 차수 요청
        /// </summary>
        public string SubProcessMeasurementOrder { get; set; } = "";
        /// <summary>
        /// 공정 착,완공 적용 여부
        /// </summary>
        public string ApplyProcessComplete { get; set; } = "";

        public string ToStringMgrDnm0()
        {
            ActionId = "DNMRE";
            MessageId = "MGRDNM";
            EventTime = DateTime.Now.ToString("yyyyMMddHHmmss.fff");
            ProcessCode = "EIF";
            EquipmentCode = "EIF";
            BizRuleName = "CUS_SEL_WORKINFO_BY_EQPT_AC";
            InputParameter = "(RQSTDT)EQPTID=@EQPTID";
            OutputDataSetName = "OUTDATA";

            return Build(
                ActionId,
                MessageId,
                OnOffMode,
                EventTime,
                ProcessCode,
                EquipmentSegment,
                EquipmentCode,
                Port,
                IdType,
                Id,
                ModelId,
                BizRuleName,
                InputParameter,
                OutputDataSetName,
                Attribute01,
                Attribute02,
                Attribute03,
                Attribute04,
                Attribute05,
                Attribute06,
                Attribute07,
                Attribute08,
                Attribute09,
                Attribute10);
        }
        public string ToStringMgrDnm1(string groupLotId)
        {
            ActionId = "DNMRE";
            MessageId = "MGRDNM";
            EventTime = DateTime.Now.ToString("yyyyMMddHHmmss.fff");
            ProcessCode = "EIF";
            EquipmentCode = "EIF";
            BizRuleName = "CUS_SEL_PROD_BY_GROUPLOT_AC";
            InputParameter = $"(RQSTDT)MODLID=QC;GROUPLOT={groupLotId};PROCID=@PROCID";
            OutputDataSetName = "OUTDATA";

            return Build(
                ActionId,
                MessageId,
                OnOffMode,
                EventTime,
                ProcessCode,
                EquipmentSegment,
                EquipmentCode,
                Port,
                IdType,
                Id,
                ModelId,
                BizRuleName,
                InputParameter,
                OutputDataSetName,
                Attribute01,
                Attribute02,
                Attribute03,
                Attribute04,
                Attribute05,
                Attribute06,
                Attribute07,
                Attribute08,
                Attribute09,
                Attribute10);
        }
        public string ToStringMgr111(string modelId)
        {
            ActionId = "RMSRE";
            MessageId = "MGR111";
            // YYYYMMDDHHMISS.FFF
            EventTime = DateTime.Now.ToString("yyyyMMddHHmmss.fff");
            ProcessCode = "EIF";
            EquipmentCode = "EIF";
            // Packet: Combobox에 따라서 PRODID 또는 REP_PRODID 사용
            // 비고: GroupLot ID를 이용해서 수신한 모델명
            ModelId = modelId;
            Side = "0";

            return Build(
                ActionId,
                MessageId,
                OnOffMode,
                EventTime,
                ProcessCode,
                EquipmentSegment,
                EquipmentCode,
                Port,
                IdType,
                Id,
                ModelId,
                SequenceNo,
                Side,
                Attribute01,
                Attribute02,
                Attribute03,
                Attribute04,
                Attribute05,
                Attribute06,
                Attribute07,
                Attribute08,
                Attribute09,
                Attribute10);
        }
        public string ToStringMgr112(string modelId, string recipeId, string ppBodyCount, string ppBody)
        {
            ActionId = "RMSRE";
            MessageId = "MGR112";
            // YYYYMMDDHHMISS.FFF
            EventTime = DateTime.Now.ToString("yyyyMMddHHmmss.fff");
            ProcessCode = "EIF";
            EquipmentCode = "EIF";
            // Packet: Combobox에 따라서 PRODID 또는 REP_PRODID 사용
            // 비고: GroupLot ID를 이용해서 수신한 모델명
            ModelId = modelId;
            Side = "0";
            // 비고: MGR111로부터 받은 Recipe ID 기입
            PpId = recipeId;
            PpBodyCount = ppBodyCount;
            PpBody = ppBody;

            return Build(
                ActionId,
                MessageId,
                OnOffMode,
                EventTime,
                ProcessCode,
                EquipmentSegment,
                EquipmentCode,
                Port,
                IdType,
                Id,
                ModelId,
                SequenceNo,
                Side,
                PpId,
                PpBodyCount,
                PpBody,
                Attribute01,
                Attribute02,
                Attribute03,
                Attribute04,
                Attribute05,
                Attribute06,
                Attribute07,
                Attribute08,
                Attribute09,
                Attribute10);
        }
        public string ToStringMgr113(string modelId, string recipeId)
        {
            ActionId = "RMSRE";
            MessageId = "MGR113";
            // YYYYMMDDHHMISS.FFF
            EventTime = DateTime.Now.ToString("yyyyMMddHHmmss.fff");
            ProcessCode = "EIF";
            EquipmentCode = "EIF";
            // Packet: Combobox에 따라서 PRODID 또는 REP_PRODID 사용
            // 비고: GroupLot ID를 이용해서 수신한 모델명
            ModelId = modelId;
            Side = "0";
            // 비고: MGR111로부터 받은 Recipe ID 기입
            PpId = recipeId;

            return Build(
                ActionId,
                MessageId,
                OnOffMode,
                EventTime,
                ProcessCode,
                EquipmentSegment,
                EquipmentCode,
                Port,
                IdType,
                Id,
                ModelId,
                SequenceNo,
                Side,
                PpId,
                Attribute01,
                Attribute02,
                Attribute03,
                Attribute04,
                Attribute05,
                Attribute06,
                Attribute07,
                Attribute08,
                Attribute09,
                Attribute10);
        }
        public string ToStringMgr001(bool isGlobalBarcode, string id)
        {
            ActionId = "LOTRE";
            MessageId = "MGR001";
            // YYYYMMDDHHMISS.FFF
            EventTime = DateTime.Now.ToString("yyyyMMddHHmmss.fff");
            ProcessCode = "EIF";
            EquipmentCode = "EIF";
            // Global Barcode 사용은 PSN, 개별 제품 Barcode는 FID
            IdType = isGlobalBarcode ? "PSN" : "FID";
            // 읽은 바코드로 치환하여 송신
            Id = id;

            return Build(
                ActionId,
                MessageId,
                OnOffMode,
                EventTime,
                ProcessCode,
                EquipmentSegment,
                EquipmentCode,
                Port,
                IdType,
                Id,
                ModelId,
                Quantity,
                Unit,
                SubProcessMeasurementOrder,
                ApplyProcessComplete,
                Attribute01,
                Attribute02,
                Attribute03,
                Attribute04,
                Attribute05,
                Attribute06,
                Attribute07,
                Attribute08,
                Attribute09,
                Attribute10);
        }
        public string ToStringMer051(string id)
        {
            ActionId = "SNRE";
            MessageId = "MER051";
            // YYYYMMDDHHMISS.FFF
            EventTime = DateTime.Now.ToString("yyyyMMddHHmmss.fff");
            // Global Barcode 사용은 PSN, 개별 제품 Barcode는 FID
            IdType = "PSN";
            // 읽은 바코드로 치환하여 송신
            Id = id;
            // 위치정보요청
            Attribute01 = "Y";

            // 이런식으로 사용됨
            return Build(
                ActionId,
                MessageId,
                OnOffMode,
                EventTime,
                ProcessCode,
                EquipmentSegment,
                EquipmentCode,
                Port,
                IdType,
                Id,
                ModelId,
                Attribute01,
                Attribute02,
                Attribute03,
                Attribute04,
                Attribute05,
                Attribute06,
                Attribute07,
                Attribute08,
                Attribute09,
                Attribute10);
        }

        private string Build(params string[] fields)
        {
            return $"[{string.Join("|", fields)}]";
        }
    }

    public enum LineInfo
    {
        UseLineInfo = 0,
        UseGroupLotID = 1
    }
    public enum RmsLevelInfo
    {
        Lv2 = 0,
        Lv3 = 1,
        Lv4 = 2,
        Lv5 = 3
    }
    public enum ModelIdTypeInfo
    {
        PRODID = 0,
        REP_PRODID = 1
    }

}