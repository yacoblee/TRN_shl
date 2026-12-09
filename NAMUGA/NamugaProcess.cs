using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using NAMUGA.MES;
using NAMUGA.UI;

using TsmReference;

namespace NAMUGA
{
    /// <summary>
    /// NAMUGA Vina 옵션의 메인 Process 클래스.
    ///
    /// 주요 역할
    /// 1. NAMUGA 설정 관리
    /// 2. MES Client 관리
    /// 3. MES Login 처리
    /// 4. Barcode Scanner 연결 및 Barcode 수신
    /// 5. REFLOW_IN 처리
    /// 6. REFLOW_OUT 처리
    /// 7. Equipment State 처리
    ///
    /// TSM_Reflow 프로젝트에서는 본 클래스를 통해
    /// NAMUGA 기능을 사용한다.
    ///
    /// </summary>
    public class NamugaProcess : IDisposable
    {
        #region Event

        /// <summary>
        /// NAMUGA 동작 및 MES 통신 Log 전달 Event.
        /// </summary>
        public event Action<string> LogOccurred;

        /// <summary>
        /// Barcode Scanner 연결 상태 변경 Event.
        ///
        /// Lane : Scanner가 설치된 Lane
        /// bool : true=연결 / false=연결 해제
        /// </summary>
        public event Action<Lane, bool> ScannerLinked;

        /// <summary>
        /// Barcode Reader에서 Barcode를 정상 수신했을 때 발생하는 Event.
        /// </summary>
        public event Action<Lane, string> BarcodeReceived;

        /// <summary>
        /// REFLOW_IN 요청이 MES에서 정상 승인되었을 때 발생하는 Event.
        /// </summary>
        public event Action<Lane, string, string> EnterPCB;

        /// <summary>
        /// MES 또는 Barcode 처리 중 발생한 오류를
        /// TSM_Reflow에 전달하는 Event.
        /// </summary>
        public event Action<string> NotifyAlarm;

        /// <summary>
        /// Barcode Scanner 오류를
        /// Lane 정보와 함께 TSM_Reflow에 전달한다.
        /// </summary>
        public event Action<Lane, string> NotifyScannerAlarm;


        private void OnLogOccurred(string message)
        {
            LogOccurred?.Invoke(message);
        }

        private void OnScannerLinked(Lane lane, bool linked)
        {
            ScannerLinked?.Invoke(lane, linked);
        }

        private void OnBarcodeReceived(Lane lane, string barcode)
        {
            BarcodeReceived?.Invoke(lane, barcode);
        }

        private void OnEnterPCB(Lane lane, string barcode, string operatorId)
        {
            EnterPCB?.Invoke(lane, barcode, operatorId);
        }

        private void OnNotifyAlarm(string message)
        {
            NotifyAlarm?.Invoke(message);
        }

        private void OnNotifyScannerAlarm(Lane lane, string message)
        {
            NotifyScannerAlarm?.Invoke(lane, message);
        }

        #endregion


        #region Field

        /// <summary>
        /// NAMUGA MES 통신 Client.
        /// </summary>
        private MesClient _mesClient;

        /// <summary>
        /// KEYENCE Ethernet Barcode Scanner.
        ///
        /// 실제 통신은 기존 KeyenceCommandEthernetpublic void Begin
        /// 참조 프로젝트를 사용한다.
        /// </summary>
        private readonly KeyenceCommandEthernet.KeyenceCommandEthernet[] _scanners = new KeyenceCommandEthernet.KeyenceCommandEthernet[2];

        /// <summary>
        /// 현재 MES에 로그인되어 있는 작업자 ID.
        ///
        /// Password는 보관하지 않는다.
        /// </summary>public void Begin()
        private string _operatorId = "";

        /// <summary>
        /// 마지막 MES Login 성공 시간.
        /// </summary>
        private DateTime? _loginTime;

        /// <summary>
        /// 현재 Login 세션의 만료 예정 시간.
        /// 
        /// UseLoginTimeout이 true인 경우
        /// Login 성공 시점 + LoginTimeoutHours로 계산한다.
        /// 
        /// null인 경우 Login Timeout 기능을 사용하지 않거나
        /// 현재 Login 세션이 존재하지 않는 상태이다.
        /// </summary>
        private DateTime? _loginExpireTime;


        /// <summary>
        /// 현재 Login 세션의 다음 Scheduled Logout 예정 시간.
        /// 
        /// UseScheduledLogout이 true인 경우
        /// 현재 시각 기준으로 AutoLogoutTime1 / AutoLogoutTime2 중
        /// 가장 가까운 다음 시간을 계산하여 저장한다.
        /// 
        /// null인 경우 Scheduled Logout 기능을 사용하지 않거나
        /// 현재 Login 세션이 존재하지 않는 상태이다.
        /// </summary>
        private DateTime? _nextScheduledLogoutTime;

        /// <summary>
        /// Lane2 기능 비활성 여부.
        ///
        /// true  : Lane1만 사용
        /// false : Lane1 / Lane2 사용
        /// </summary>
        private bool _disableLane2 = false;

        /// <summary>
        /// Lane별 Barcode / REFLOW_IN 처리 상태.
        /// </summary>
        private class TrackInState
        {
            /// <summary>
            /// 가장 최근 수신 Barcode.
            /// </summary>
            public string LatestBarcode { get; set; } = "";

            /// <summary>
            /// REFLOW_IN 처리 중 여부.
            /// </summary>
            public bool IsTrackInProcessing { get; set; } = false;

            /// <summary>
            /// Scanner Scan Command 응답 대기 여부.
            /// </summary>
            public bool IsScanRequested { get; set; } = false;

            /// <summary>
            /// REFLOW_IN 재시도 대상 Barcode.
            /// </summary>
            public string PendingBarcode { get; set; } = "";

            /// <summary>
            /// 현재 제품 REFLOW_IN 승인 완료 여부.
            /// </summary>
            public bool IsTrackInApproved { get; set; } = false;

            /// <summary>
            /// 현재 Lane의 Track-In 상태를 초기화한다.
            /// </summary>
            public void Reset()
            {
                LatestBarcode = "";
                IsTrackInProcessing = false;
                IsScanRequested = false;
                PendingBarcode = "";
                IsTrackInApproved = false;
            }
        }

        /// <summary>
        /// Lane1 / Lane2 Track-In 상태.
        /// Index 0 = Lane1
        /// Index 1 = Lane2
        /// </summary>
        private readonly TrackInState[] _trackInStates = {new TrackInState(), new TrackInState()};

        /// <summary>
        /// 현재 Reflow에서 사용 중인 Recipe ID / Recipe Name.
        ///
        /// NAMUGA 프로젝트에서는 TSM_Reflow를 직접 참조하지 않고,
        /// TSM_Reflow에서 SetCurrentRecipe()를 통해 값을 전달한다.
        /// </summary>
        private string _currentRecipeId = "";

        #endregion


        #region Property

        /// <summary>
        /// NAMUGA MES 기능 사용 여부.
        /// </summary>
        public bool MESEnabled
        {
            get { return SV.Get.MESEnabled; }
        }

        /// <summary>
        /// 현재 로그인된 작업자 ID.
        /// </summary>
        public string OperatorID
        {
            get { return _operatorId; }
        }

        /// <summary>
        /// 지정된 Lane의 최근 Barcode를 반환한다.
        /// </summary>
        public string GetLatestBarcode(Lane lane)
        {
            int index = GetLaneIndex(lane);

            if (index < 0)
                return "";

            return _trackInStates[index].LatestBarcode;
        }

        /// <summary>
        /// 현재 Reflow Recipe ID / Recipe Name.
        /// </summary>
        public string CurrentRecipeId
        {
            get { return _currentRecipeId; }
        }

        /// <summary>
        /// 현재 MES Login이 유효한지 반환한다.
        /// Login Timeout 및 Scheduled Logout 설정을 기준으로 판정한다.
        /// </summary>
        public bool IsLoggedIn
        {
            get
            {
                if (string.IsNullOrEmpty(_operatorId))
                    return false;

                if (!_loginTime.HasValue)
                    return false;

                DateTime now = DateTime.Now;

                if (_loginExpireTime.HasValue && now >= _loginExpireTime.Value)
                {
                    return false;
                }

                if (_nextScheduledLogoutTime.HasValue && now >= _nextScheduledLogoutTime.Value)
                {
                    return false;
                }

                return true;
            }
        }

        private int GetLaneIndex(Lane lane)
        {
            if (lane == Lane.Lane1)
                return 0;

            if (lane == Lane.Lane2)
                return 1;

            return -1;
        }

        private string GetEquipmentID(Lane lane)
        {
            if (lane == Lane.Lane1)
                return SV.Get.EquipmentID_Lane1;

            if (lane == Lane.Lane2)
                return SV.Get.EquipmentID_Lane2;

            return "";
        }

        #endregion


        #region Constructor

        /// <summary>
        /// NamugaProcess 생성자.
        ///
        /// 객체 생성 시에는 Resource를 연결하지 않고,
        /// 실제 초기화는 Begin()에서 수행한다.
        /// </summary>
        public NamugaProcess()
        {
        }

        #endregion


        #region Begin / End

        /// <summary>
        /// NAMUGA 기능을 시작한다.
        ///
        /// - MES Client 초기화
        /// - Barcode Scanner 초기화
        /// </summary>
        public void Begin(bool disableLane2)
        {
            End();

            _disableLane2 = disableLane2;

            InitializeMesClient();
            InitializeScanner();

            OnLogOccurred(
                $"NAMUGA Process Begin. " +
                $"Lane2 Disabled = {_disableLane2}");
        }

        /// <summary>
        /// NAMUGA 기능을 종료한다.
        ///
        /// Begin()에서 생성한 Resource를 모두 해제한다.
        /// </summary>
        public void End()
        {
            DisposeScanner();
            DisposeMesClient();

            ClearLogin();

            foreach (var state in _trackInStates)
            {
                state.Reset();
            }

            _currentRecipeId = "";

            OnLogOccurred("NAMUGA Process End.");
        }

        #endregion


        #region Reflow Information

        /// <summary>
        /// 현재 Reflow에서 사용 중인 Recipe 정보를 설정한다.
        ///
        /// TSM_Reflow에서 Recipe가 변경되거나
        /// NAMUGA Process가 시작될 때 현재 Recipe 값을 전달한다.
        ///
        /// 해당 값은 REFLOW_IN의 RECEIPT_ID로 사용한다.
        /// </summary>
        /// <param name="recipeId">
        /// 현재 Reflow Recipe ID / Recipe Name
        /// </param>
        public void SetCurrentRecipe(string recipeId)
        {
            _currentRecipeId = recipeId ?? "";

            OnLogOccurred( $"Current Recipe Changed. Recipe = {_currentRecipeId}");
        }

        #endregion

        #region Scanner

        private void InitializeScanner()
        {
            DisposeScanner();

            //
            // Lane1 Scanner
            //
            _scanners[0] =
                new KeyenceCommandEthernet.KeyenceCommandEthernet(
                    0,
                    SV.Get.ScannerIP_Lane1,
                    SV.Get.ScannerPort_Lane1.ToString());

            _scanners[0].Connected += Scanner_Connected;
            _scanners[0].MessageReceived += Scanner_MessageReceived;
            _scanners[0].MessageSent += Scanner_MessageSent;

            _scanners[0].BeginSocket();

            OnLogOccurred(
                $"Scanner Initialized. " +
                $"Lane = 1, " +
                $"IP = {SV.Get.ScannerIP_Lane1}, " +
                $"Port = {SV.Get.ScannerPort_Lane1}");


            //
            // Lane2 Scanner
            //
            if (!_disableLane2 && !string.IsNullOrWhiteSpace(SV.Get.ScannerIP_Lane2))
            {
                _scanners[1] =
                    new KeyenceCommandEthernet.KeyenceCommandEthernet(
                        1,
                        SV.Get.ScannerIP_Lane2,
                        SV.Get.ScannerPort_Lane2.ToString());

                _scanners[1].Connected += Scanner_Connected;
                _scanners[1].MessageReceived += Scanner_MessageReceived;
                _scanners[1].MessageSent += Scanner_MessageSent;

                _scanners[1].BeginSocket();

                OnLogOccurred(
                    $"Scanner Initialized. " +
                    $"Lane = 2, " +
                    $"IP = {SV.Get.ScannerIP_Lane2}, " +
                    $"Port = {SV.Get.ScannerPort_Lane2}");
            }
        }

        private void DisposeScanner()
        {
            for (int i = 0; i < _scanners.Length; i++)
            {
                var scanner = _scanners[i];

                if (scanner == null)
                    continue;

                scanner.Connected -= Scanner_Connected;
                scanner.MessageReceived -= Scanner_MessageReceived;
                scanner.MessageSent -= Scanner_MessageSent;

                scanner.EndSocket();
                scanner.Dispose();

                _scanners[i] = null;

                Lane lane =
                    i == 0
                        ? Lane.Lane1
                        : Lane.Lane2;

                OnScannerLinked(
                    lane,
                    false);
            }
        }

        private void Scanner_Connected(object sender, bool linked)
        {
            Lane lane = GetScannerLane(sender);

            int index = GetLaneIndex(lane);

            if (index < 0)
                return;

            if (!linked)
            {
                _trackInStates[index].IsScanRequested = false;
            }

            OnScannerLinked(lane, linked);

            OnLogOccurred(
                $"Scanner Connected. " +
                $"Lane = {index + 1}, " +
                $"Linked = {linked}");
        }

        private Lane GetScannerLane(object sender)
        {
            if (ReferenceEquals(sender, _scanners[0]))
                return Lane.Lane1;

            if (ReferenceEquals(sender, _scanners[1]))
                return Lane.Lane2;

            return 0;
        }

        private void Scanner_MessageSent(object sender, string message)
        {
            Lane lane = GetScannerLane(sender);

            int index = GetLaneIndex(lane);

            if (index < 0)
                return;

            OnLogOccurred($"Scanner SEND. " + $"Lane = {index + 1} => {message}");
        }

        private void Scanner_MessageReceived(object sender, string message)
        {
            Lane lane = GetScannerLane(sender);

            int index = GetLaneIndex(lane);

            if (index < 0)
                return;

            TrackInState state = _trackInStates[index];

            //
            // Scanner Response 수신 완료
            //
            state.IsScanRequested = false;

            if (string.IsNullOrWhiteSpace(message))
                return;

            string received = message.Trim();

            if (received == "ERROR")
            {
                string alarmMessage = $"Lane {index + 1} Barcode reading failed.";

                OnLogOccurred(
                    $"Scanner RECV ERROR. " +
                    $"Lane = {index + 1}");

                OnNotifyScannerAlarm(lane, alarmMessage);

                return;
            }

            //
            // MES OFF
            //
            if (!MESEnabled)
            {
                OnLogOccurred(
                    $"Scanner RECV ignored. " +
                    $"MES is disabled. " +
                    $"Lane = {index + 1}, " +
                    $"Barcode = {received}");

                return;
            }

            //
            // Scanner 요청 후 응답을 기다리는 사이
            // Login Session이 종료된 경우 Barcode를 처리하지 않는다.
            //
            if (!IsLoggedIn)
            {
                OnLogOccurred(
                    $"Scanner RECV ignored. " +
                    $"MES Login is required. " +
                    $"Lane = {index + 1}, " +
                    $"Barcode = {received}");

                return;
            }

            string barcode = received;

            OnLogOccurred(
                $"Scanner RECV. " +
                $"Lane = {index + 1}, " +
                $"Barcode = {barcode}");

            //
            // 이미 REFLOW_IN 승인된 제품
            //
            if (state.IsTrackInApproved)
            {
                OnLogOccurred(
                    $"Barcode ignored. " +
                    $"REFLOW_IN already approved. " +
                    $"Lane = {index + 1}, " +
                    $"Barcode = {barcode}");

                return;
            }

            //
            // REFLOW_IN 처리 중
            //
            if (state.IsTrackInProcessing)
            {
                OnLogOccurred(
                    $"REFLOW_IN already processing. " +
                    $"Lane = {index + 1}, " +
                    $"Barcode = {barcode}");

                return;
            }

            state.LatestBarcode = barcode;

            state.PendingBarcode = barcode;

            OnBarcodeReceived(lane, barcode);

            //
            // MES REFLOW_IN
            //
            ReflowIn(lane, barcode);
        }

        public void ScanBarcode(Lane lane)
        {
            int index = GetLaneIndex(lane);

            if (index < 0)
                return;

            var scanner = _scanners[index];

            var state = _trackInStates[index];

            if (scanner == null)
            {
                string alarmMessage = $"Lane {index + 1} Barcode scanner is not initialized.";

                OnLogOccurred(
                    $"Barcode Scan failed. " +
                    $"Lane = {index + 1}, " +
                    $"Scanner is not initialized.");

                OnNotifyScannerAlarm(lane, alarmMessage);

                return;
            }

            //
            // 이전 요청 응답 대기 중
            //
            if (state.IsScanRequested)
                return;

            state.IsScanRequested = true;

            OnLogOccurred(
                $"Barcode Scan requested. " +
                $"Lane = {index + 1}");

            scanner.DoScan();
        }

        #endregion


        #region REFLOW IN

        /// <summary>
        /// Barcode Reader에서 읽은 PANEL_ID를 이용하여
        /// NAMUGA MES에 REFLOW_IN 요청을 전송한다.
        ///
        /// MES에서 Success=true를 반환한 경우에만
        /// EnterPCB Event를 발생시켜 제품 투입을 허가한다.
        /// </summary>
        private void ReflowIn(Lane lane, string barcode)
        {
            int index = GetLaneIndex(lane);

            if (index < 0)
                return;

            TrackInState state = _trackInStates[index];

            if (!MESEnabled)
            {
                OnLogOccurred(
                    $"REFLOW_IN skipped. MES is disabled. " +
                    $"Lane = {index + 1}, Barcode = {barcode}");

                return;
            }

            if (_mesClient == null)
            {
                OnNotifyAlarm("MES Client is not initialized.");

                return;
            }

            if (!IsLoggedIn)
            {
                OnLogOccurred(
                    $"REFLOW_IN failed. " +
                    $"Lane = {index + 1}, MES Login is required.");


                return;
            }
            string operatorId = _operatorId;

            if (string.IsNullOrEmpty(barcode))
            {
                OnNotifyAlarm($"Lane {index + 1} Barcode is empty.");

                return;
            }

            if (string.IsNullOrEmpty(_currentRecipeId))
            {
                OnLogOccurred($"REFLOW_IN failed. " + $"Lane = {index + 1}, Current Recipe is empty.");


                return;
            }

            string equipmentId =GetEquipmentID(lane);

            if (string.IsNullOrWhiteSpace(equipmentId))
            {
                OnLogOccurred(
                    $"REFLOW_IN failed. " +
                    $"Lane = {index + 1}, Equipment ID is empty.");


                return;
            }

            state.IsTrackInProcessing = true;

            try
            {
                var request =
                    new MesModels.ReflowInRequest()
                    {
                        EQUIPMENT_ID = equipmentId,

                        MESSAGE_TYPE = SV.Get.MessageTypeReflowIn,

                        OPERATOR_ID = operatorId,

                        EVENT_TIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                        COMPONENT_ID =barcode,

                        DATA_ITEM =
                            new MesModels.ReflowInData()
                            {
                                RECEIPT_ID = _currentRecipeId
                            }
                    };

                OnLogOccurred(
                    $"REFLOW_IN Start. " +
                    $"Lane = {index + 1}, " +
                    $"Equipment ID = {equipmentId}, " +
                    $"Barcode = {barcode}");

                var response = _mesClient.Send(request);

                if (response == null)
                {
                    OnNotifyAlarm( "REFLOW_IN Response is null.");

                    return;
                }

                if (!response.Success)
                {
                    OnLogOccurred(
                        $"REFLOW_IN Failed. " +
                        $"Lane = {index + 1}, " +
                        $"Barcode = {barcode}, " +
                        $"Error = {response.ErrMessage}");

                    OnNotifyAlarm(response.ErrMessage);

                    return;
                }

                OnLogOccurred(
                    $"REFLOW_IN Success. " +
                    $"Lane = {index + 1}, " +
                    $"Barcode = {barcode}");

                state.PendingBarcode = "";
                state.IsTrackInApproved = true;

                OnEnterPCB(lane, barcode, operatorId);
            }
            finally
            {
                state.IsTrackInProcessing = false;
            }
        }

        /// <summary>
        /// 이전 REFLOW_IN 실패 Barcode를 사용하여
        /// MES REFLOW_IN을 다시 요청한다.
        /// </summary>
        public void RetryReflowIn(Lane lane)
        {
            int index = GetLaneIndex(lane);

            if (index < 0)
                return;

            TrackInState state = _trackInStates[index];

            if (!MESEnabled)
            {
                OnLogOccurred(
                    $"REFLOW_IN Retry skipped. " +
                    $"MES is disabled. Lane = {index + 1}");

                return;
            }

            if (state.IsTrackInProcessing)
                return;

            if (string.IsNullOrEmpty(state.PendingBarcode))
            {
                OnLogOccurred(
                    $"REFLOW_IN Retry skipped. " +
                    $"Lane = {index + 1}, " +
                    $"Pending Barcode is empty.");

                return;
            }

            OnLogOccurred(
                $"REFLOW_IN Retry. " +
                $"Lane = {index + 1}, " +
                $"Barcode = {state.PendingBarcode}");

            ReflowIn(lane, state.PendingBarcode);
        }

        /// <summary>
        /// Scanner 위치의 현재 제품 처리 상태를 초기화한다.
        ///
        /// 제품이 Scanner 위치를 벗어난 후 호출하며,
        /// 다음 제품의 Barcode Scan / REFLOW_IN 처리를 준비한다.
        /// </summary>
        public void ResetTrackInState(Lane lane)
        {
            int index = GetLaneIndex(lane);

            if (index < 0)
                return;

            _trackInStates[index].Reset();

            OnLogOccurred(
                $"Track-In state reset. " +
                $"Lane = {index + 1}");
        }

        /// <summary>
        /// 생산 완료된 PCB의 REFLOW_OUT 정보를 MES로 전송한다.
        /// </summary>
        /// <summary>
        /// 생산 완료된 PCB의 REFLOW_OUT 정보를 MES로 전송한다.
        /// </summary>
        /// <param name="lane">
        /// 제품이 생산된 Lane.
        /// Lane별 Equipment ID 선택에 사용한다.
        /// </param>
        /// <param name="barcode">
        /// PANEL_ID / Barcode.
        /// </param>
        /// <param name="isNg">
        /// 생산 결과.
        /// true  : NG
        /// false : OK
        /// </param>
        /// <param name="reason">
        /// NG 발생 사유.
        /// 정상 제품은 사용하지 않는다.
        /// </param>
        /// <param name="fileLocation">
        /// 해당 PANEL 생산 Log 파일 경로.
        /// </param>
        /// <returns>
        /// true  : REFLOW_OUT 정상 처리
        /// false : REFLOW_OUT 실패
        /// </returns>
        public bool ReflowOut(Lane lane, string barcode, string operatorId, bool isNg, string reason, string fileLocation)
        {
            //
            // MES OFF 상태에서는
            // 기존 Reflow 동작에 영향을 주지 않는다.
            //
            if (!MESEnabled)
                return true;

            //
            // Lane 확인
            //
            int index = GetLaneIndex(lane);

            if (index < 0)
            {
                OnLogOccurred($"REFLOW_OUT failed. Invalid Lane = {lane}");

                return false;
            }

            //
            // MES Client 확인
            //
            if (_mesClient == null)
            {
                OnLogOccurred(
                    $"REFLOW_OUT failed. " +
                    $"Lane = {index + 1}, " +
                    $"MES Client is not initialized.");

                OnNotifyAlarm("MES Client is not initialized.");

                return false;
            }

            //
            // REFLOW_IN 당시 작업자 ID 확인
            //
            if (string.IsNullOrWhiteSpace(operatorId))
            {
                OnLogOccurred(
                    $"REFLOW_OUT failed. " +
                    $"Lane = {index + 1}, " +
                    $"Operator ID is empty.");

                return false;
            }

            //
            // Barcode 확인
            //
            if (string.IsNullOrEmpty(barcode))
            {
                OnLogOccurred(
                    $"REFLOW_OUT failed. " +
                    $"Lane = {index + 1}, " +
                    $"Barcode is empty.");

                return false;
            }

            //
            // Lane별 Equipment ID 확인
            //
            string equipmentId = GetEquipmentID(lane);

            if (string.IsNullOrWhiteSpace(equipmentId))
            {
                OnLogOccurred(
                    $"REFLOW_OUT failed. " +
                    $"Lane = {index + 1}, " +
                    $"Equipment ID is empty.");

                OnNotifyAlarm($"Lane {index + 1} Equipment ID is empty.");

                return false;
            }

            //
            // REFLOW_OUT Request 생성
            //
            var request =
                new MesModels.ReflowOutRequest()
                {
                    EQUIPMENT_ID = equipmentId,

                    MESSAGE_TYPE = SV.Get.MessageTypeReflowOut,

                    OPERATOR_ID = operatorId,

                    EVENT_TIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),

                    COMPONENT_ID = barcode,

                    DATA_ITEM =
                        new MesModels.ReflowOutData()
                        {
                            RESULT = isNg? "NG" : "OK",

                            REASON =isNg? (reason ?? "") : "",

                            FILE_LOCATION = fileLocation ?? ""
                        }
                };

            //
            // MES 전송 시작 Log
            //
            OnLogOccurred(
                $"REFLOW_OUT Start. " +
                $"Lane = {index + 1}, " +
                $"Equipment ID = {equipmentId}, " +
                $"Barcode = {barcode}, " +
                $"Result = {(isNg ? "NG" : "OK")}");

            //
            // MES 전송
            //
            var response = _mesClient.Send(request);

            //
            // Response null
            //
            if (response == null)
            {
                OnLogOccurred(
                    $"REFLOW_OUT failed. " +
                    $"Lane = {index + 1}, " +
                    $"Barcode = {barcode}, " +
                    $"Response is null.");

                OnNotifyAlarm("REFLOW_OUT Response is null.");

                return false;
            }

            //
            // MES 처리 실패
            //
            if (!response.Success)
            {
                OnLogOccurred(
                    $"REFLOW_OUT Failed. " +
                    $"Lane = {index + 1}, " +
                    $"Equipment ID = {equipmentId}, " +
                    $"Barcode = {barcode}, " +
                    $"Error = {response.ErrMessage}");

                OnNotifyAlarm(response.ErrMessage);

                return false;
            }

            //
            // MES 처리 성공
            //
            OnLogOccurred(
                $"REFLOW_OUT Success. " +
                $"Lane = {index + 1}, " +
                $"Equipment ID = {equipmentId}, " +
                $"Barcode = {barcode}, " +
                $"Result = {(isNg ? "NG" : "OK")}");

            return true;
        }


        #endregion

        #region MES Client

        /// <summary>
        /// 현재 설정된 Server URL로 MES Client를 초기화한다.
        /// </summary>
        private void InitializeMesClient()
        {
            DisposeMesClient();

            _mesClient = new MesClient(SV.Get.ServerURL, 10000);

            _mesClient.LogOccurred += MesClient_LogOccurred;

            OnLogOccurred($"MES Client Initialized. URL = {SV.Get.ServerURL}");
        }

        /// <summary>
        /// MES Client를 해제한다.
        /// </summary>
        private void DisposeMesClient()
        {
            if (_mesClient != null)
            {
                _mesClient.LogOccurred -= MesClient_LogOccurred;
                _mesClient = null;
            }
        }

        /// <summary>
        /// MES Client Log를 상위로 전달한다.
        /// </summary>
        private void MesClient_LogOccurred(string message)
        {
            OnLogOccurred(message);
        }

        #endregion


        #region Setting
        public string LogDirectory
        {
            get
            {
                return SV.Get.LogDirectory;
            }
        }
        public bool ShowSettings(IWin32Window owner, bool disableLane2)
        {
            using (var dlg = new UiForm_Settings(disableLane2))
            {
                var result = dlg.ShowDialog(owner);

                if (result != DialogResult.OK)
                    return false;
            }

            //
            // 현재 장비 Lane 구성 갱신
            //
            _disableLane2 = disableLane2;

            //
            // 변경된 설정값 기준으로
            // MES / Scanner 재초기화
            //
            InitializeMesClient();
            InitializeScanner();

            //
            // Login 상태이면 변경된 Timeout / Scheduled Logout 설정을
            // 현재 Login Session에 다시 적용한다.
            //
            if (!string.IsNullOrEmpty(_operatorId) && _loginTime.HasValue)
            {
                InitializeLoginExpiration();
            }

            //
            // 설정 변경 시 기존 Scanner 위치 처리 상태 초기화
            //
            foreach (var state in _trackInStates)
            {
                state.Reset();
            }

            OnLogOccurred("NAMUGA Settings Changed.");

            return true;
        }

        #endregion


        #region Login

        /// <summary>
        /// MES Login Form을 표시하고 Login을 수행한다.
        /// </summary>
        public bool ShowLogin(IWin32Window owner)
        {
            if (!MESEnabled)
            {
                OnLogOccurred("MES Login canceled. MES is disabled.");

                return false;
            }

            string userId;
            string password;

            using (var dlg = new UiForm_Login())
            {
                var result = dlg.ShowDialog(owner);

                if (result != DialogResult.OK)
                    return false;

                userId = dlg.UserID;
                password = dlg.Password;
            }

            return Login(userId, password);
        }

        /// <summary>
        /// NAMUGA MES Login Request를 전송한다.
        /// </summary>
        private bool Login(string userId, string password)
        {
            if (_mesClient == null)
            {
                OnLogOccurred("MES Login failed. MES Client is not initialized.");

                return false;
            }

            var request =
                new MesModels.LoginRequest()
                {
                    EQUIPMENT_ID = SV.Get.EquipmentID_Lane1,
                    MESSAGE_TYPE = SV.Get.MessageTypeLogin,
                    OPERATOR_ID = userId,
                    EVENT_TIME = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    COMPONENT_ID = "",
                    DATA_ITEM =
                        new MesModels.LoginData()
                        {
                            USER_ID = userId,
                            PASSWORD = password
                        }
                };

            var response = _mesClient.Send(request);

            if (response == null)
            {
                ClearLogin();

                OnLogOccurred("MES Login failed. Response is null.");

                return false;
            }

            if (!response.Success)
            {
                ClearLogin();

                OnLogOccurred($"MES Login failed. {response.ErrMessage}");

                OnNotifyAlarm(response.ErrMessage);

                return false;
            }

            // Login 성공
            _operatorId = userId;
            _loginTime = DateTime.Now;

            InitializeLoginExpiration();

            OnLogOccurred($"MES Login Success. Operator ID = {_operatorId}");

            return true;
        }

        /// <summary>
        /// 현재 MES Login 정보를 초기화한다.
        /// </summary>
        private void ClearLogin()
        {
            _operatorId = "";
            _loginTime = null;
            _loginExpireTime = null;
            _nextScheduledLogoutTime = null;
        }

        private DateTime GetNextScheduledLogoutTime(DateTime now)
        {
            TimeSpan time1;
            TimeSpan time2;

            if (!TimeSpan.TryParse(SV.Get.AutoLogoutTime1, out time1))
            {
                time1 = new TimeSpan(7, 30, 0);
            }

            if (!TimeSpan.TryParse(SV.Get.AutoLogoutTime2, out time2))
            {
                time2 = new TimeSpan(19, 30, 0);
            }

            //
            // 설정 순서가 반대로 입력되어도 처리
            //
            if (time1 > time2)
            {
                TimeSpan temp = time1;
                time1 = time2;
                time2 = temp;
            }

            DateTime logout1 = now.Date.Add(time1);

            DateTime logout2 = now.Date.Add(time2);

            if (now < logout1)
                return logout1;

            if (now < logout2)
                return logout2;

            return now.Date.AddDays(1).Add(time1);
        }

        private void InitializeLoginExpiration()
        {
            DateTime now = _loginTime ?? DateTime.Now;

            //
            // Login Timeout
            //
            if (SV.Get.UseLoginTimeout)
            {
                int timeoutHours = SV.Get.LoginTimeoutHours;

                if (timeoutHours <= 0)
                {
                    timeoutHours = 12;
                }

                _loginExpireTime = now.AddHours(timeoutHours);
            }
            else
            {
                _loginExpireTime = null;
            }

            //
            // Scheduled Logout
            //
            if (SV.Get.UseScheduledLogout)
            {
                _nextScheduledLogoutTime = GetNextScheduledLogoutTime(now);
            }
            else
            {
                _nextScheduledLogoutTime = null;
            }
        }

        public bool CheckLoginExpiration()
        {
            //
            // 이미 Login 정보가 없는 상태
            //
            if (string.IsNullOrEmpty(_operatorId) || !_loginTime.HasValue)
            {
                return false;
            }

            DateTime now = DateTime.Now;

            bool timeoutExpired = _loginExpireTime.HasValue && now >= _loginExpireTime.Value;

            bool scheduledExpired = _nextScheduledLogoutTime.HasValue && now >= _nextScheduledLogoutTime.Value;

            if (!timeoutExpired && !scheduledExpired)
            {
                return false;
            }

            string operatorId = _operatorId;

            string reason;

            if (scheduledExpired)
            {
                reason = "Scheduled Logout";
            }
            else
            {
                reason = "Login Timeout";
            }

            LogoutInternal();

            OnLogOccurred(
                $"MES Auto Logout. " +
                $"Operator ID = {operatorId}, " +
                $"Reason = {reason}");

            //OnNotifyAlarm("MES login session ended. Please login again.");

            return true;
        }

        private void LogoutInternal()
        {
            ClearLogin();
        }

        public void Logout()
        {
            if (string.IsNullOrEmpty(_operatorId))
                return;

            string operatorId = _operatorId;

            LogoutInternal();

            OnLogOccurred(
                $"MES Logout. " +
                $"Operator ID = {operatorId}");
        }

        #endregion


        #region IDisposable

        /// <summary>
        /// NamugaProcess에서 사용 중인 Resource를 해제한다.
        /// </summary>
        public void Dispose()
        {
            End();
        }

        #endregion

        #region EQUIPMENT STATE

        /// <summary>
        /// 현재 Reflow 상태를 NAMUGA MES로 전송한다.
        /// </summary>
        public bool SendEquipmentState()
        {
            if (!MESEnabled)
                return true;

            if (_mesClient == null)
            {
                OnLogOccurred("EQUIPMENT_STATE failed. MES Client is not initialized.");

                return false;
            }

            if (!IsLoggedIn)
            {
                OnLogOccurred("EQUIPMENT_STATE failed. MES Login is required.");

                return false;
            }

            var request =
                new MesModels.EquipmentStateRequest()
                {
                    EQUIPMENT_ID = SV.Get.EquipmentID_Lane1,
                    MESSAGE_TYPE = SV.Get.MessageTypeEquipmentState,
                    OPERATOR_ID = _operatorId,
                    EVENT_TIME =
                        DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    COMPONENT_ID = ""
                };

            OnLogOccurred("EQUIPMENT_STATE Start.");

            var response = _mesClient.Send(request);

            if (response == null)
            {
                OnLogOccurred("EQUIPMENT_STATE failed. Response is null.");

                return false;
            }

            if (!response.Success)
            {
                OnLogOccurred($"EQUIPMENT_STATE Failed. Error = {response.ErrMessage}");

                return false;
            }

            OnLogOccurred("EQUIPMENT_STATE Success.");

            return true;
        }

        #endregion
    }
}

