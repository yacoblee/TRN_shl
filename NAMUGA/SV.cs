using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using TsmReference;

namespace NAMUGA
{
    /// <summary>
    /// NAMUGA Vina 옵션의 설정값을 관리하는 클래스.
    ///
    /// 주요 역할
    /// 1. MES 사용 여부 관리
    /// 2. Equipment ID 관리
    /// 3. MES Server URL 관리
    /// 4. Barcode Scanner IP / Port 관리
    /// 5. MES Message Type 관리
    /// 6. 설정 파일 Load / Save
    ///
    /// 설정 파일:
    /// Settings\NAMUGA.CFG
    /// </summary>
    internal class SV
    {
        #region Field

        /// <summary>
        /// 설정 객체 초기화 시 동시 접근 방지를 위한 Lock 객체.
        /// </summary>
        private static readonly object _locker = new object();

        /// <summary>
        /// NAMUGA 설정 파일 경로.
        /// </summary>
        private static readonly string _filePath = @"Settings\NAMUGA.CFG";

        /// <summary>
        /// 현재 사용 중인 설정 객체.
        /// </summary>
        private static SV _cfg;

        #endregion


        #region Instance

        /// <summary>
        /// 현재 NAMUGA 설정값을 반환한다.
        ///
        /// 최초 접근 시 NAMUGA.CFG 파일을 읽어 설정값을 생성하며,
        /// 이후에는 메모리에 저장된 설정 객체를 사용한다.
        /// </summary>
        public static SV Get
        {
            get
            {
                if (_cfg == null)
                {
                    lock (_locker)
                    {
                        if (_cfg == null)
                        {
                            JSON.FrJsonFile(out _cfg, _filePath);

                            // 설정 파일이 없거나 정상적으로 읽히지 않은 경우
                            // 기본 설정값으로 새 객체를 생성한다.
                            if (_cfg == null)
                            {
                                _cfg = new SV();
                            }
                        }
                    }
                }

                return _cfg;
            }
        }

        #endregion


        #region Setting

        /// <summary>
        /// 현재 설정값을 NAMUGA.CFG 파일에 저장한다.
        /// </summary>
        public static void Set()
        {
            if (_cfg != null)
            {
                JSON.ToJsonFile(_cfg, _filePath);
            }
        }

        #endregion


        #region MES Setting

        /// <summary>
        /// NAMUGA MES 기능 사용 여부.
        /// </summary>
        public bool MESEnabled { get; set; } = false;

        /// <summary>
        /// NAMUGA MES WebService URL.
        /// </summary>
        public string ServerURL { get; set; } = "";

        /// <summary>
        /// Lane1 NAMUGA MES Equipment ID.
        /// </summary>
        public string EquipmentID_Lane1 { get; set; } = "";

        /// <summary>
        /// Lane2 NAMUGA MES Equipment ID.
        /// 
        /// 싱글레인 장비에서는 사용하지 않는다.
        /// </summary>
        public string EquipmentID_Lane2 { get; set; } = "";

        public string LogDirectory { get; set; } = "";

        #endregion

        #region MES Login Setting

        /// <summary>
        /// Login 후 일정 시간이 지나면
        /// 자동 Logout할지 여부.
        /// </summary>
        public bool UseLoginTimeout { get; set; } = true;

        /// <summary>
        /// Login 유효시간.
        /// 단위: Hour
        /// 기본값: 12시간
        /// </summary>
        public int LoginTimeoutHours { get; set; } = 12;

        /// <summary>
        /// 지정된 교대시간에
        /// 자동 Logout할지 여부.
        /// </summary>
        public bool UseScheduledLogout { get; set; } = true;

        /// <summary>
        /// 첫 번째 자동 Logout 시간.
        /// Format: HH:mm
        /// </summary>
        public string AutoLogoutTime1 { get; set; } = "07:30";

        /// <summary>
        /// 두 번째 자동 Logout 시간.
        /// Format: HH:mm
        /// </summary>
        public string AutoLogoutTime2 { get; set; } = "19:30";

        #endregion

        #region MES Message Type

        /// <summary>
        /// 작업자 로그인 요청에 사용하는 Message Type.
        /// </summary>
        public string MessageTypeLogin { get; set; } = "LOGIN";

        /// <summary>
        /// 장비 상태 전송에 사용하는 Message Type.
        /// </summary>
        public string MessageTypeEquipmentState { get; set; } = "EQUIPMENT_STATE";

        /// <summary>
        /// Reflow 제품 투입 전 MES 확인 요청에 사용하는 Message Type.
        /// </summary>
        public string MessageTypeReflowIn { get; set; } = "REFLOW_IN";

        /// <summary>
        /// Reflow 제품 생산 완료 후
        /// MES 결과 전송에 사용하는 Message Type.
        /// </summary>
        public string MessageTypeReflowOut { get; set; } = "REFLOW_OUT";

        #endregion


        #region Barcode Scanner Setting

        /// <summary>
        /// Lane1 Barcode Scanner IP.
        /// </summary>
        public string ScannerIP_Lane1 { get; set; } = "192.168.100.100";

        /// <summary>
        /// Lane1 Barcode Scanner Port.
        /// </summary>
        public int ScannerPort_Lane1 { get; set; } = 9004;

        /// <summary>
        /// Lane2 Barcode Scanner IP.
        /// 
        /// 싱글레인 장비에서는 사용하지 않는다.
        /// </summary>
        public string ScannerIP_Lane2 { get; set; } = "192.168.100.101";

        /// <summary>
        /// Lane2 Barcode Scanner Port.
        /// 
        /// 싱글레인 장비에서는 사용하지 않는다.
        /// </summary>
        public int ScannerPort_Lane2 { get; set; } = 9004;

        #endregion
    }
}
