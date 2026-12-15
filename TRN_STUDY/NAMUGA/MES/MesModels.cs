using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NAMUGA.MES
{
    /// <summary>
    /// NAMUGA MES 통신에 사용하는 Request / Response Model 정의.
    ///
    /// MESSAGE_TYPE
    /// - LOGIN
    /// - EQUIPMENT_STATE
    /// - REFLOW_IN
    /// - REFLOW_OUT
    ///
    /// 실제 WebService 통신은 MesClient에서 처리하며,
    /// 본 클래스에서는 JSON 송수신 데이터 구조만 정의한다.
    /// </summary>
    internal class MesModels
    {
        #region Common Request

        /// <summary>
        /// NAMUGA MES Request 공통 항목.
        ///
        /// 모든 MES 메시지는 아래 공통 항목을 사용한다.
        /// </summary>
        public class RequestBase
        {
            /// <summary>
            /// 설비 ID.
            ///
            /// </summary>
            public string EQUIPMENT_ID { get; set; } = "";

            /// <summary>
            /// MES 요청 Message Type.
            ///
            /// 요청 종류에 따라 아래 값 중 하나를 사용한다.
            /// - LOGIN
            /// - EQUIPMENT_STATE
            /// - REFLOW_IN
            /// - REFLOW_OUT
            ///
            /// 사용자가 직접 입력하는 설정값이 아니며,
            /// 각 MES 요청 생성 시 프로그램에서 지정한다.
            /// </summary>
            public string MESSAGE_TYPE { get; set; } = "";

            /// <summary>
            /// 현재 MES에 로그인한 작업자 ID.
            ///
            /// LOGIN 메시지의 경우 USER_ID와 동일한 값을 사용한다.
            /// </summary>
            public string OPERATOR_ID { get; set; } = "";

            /// <summary>
            /// 메시지 발생 시간.
            ///
            /// Format:
            /// yyyy-MM-dd HH:mm:ss
            /// </summary>
            public string EVENT_TIME { get; set; } = "";

            /// <summary>
            /// 제품 식별 ID.
            ///
            /// REFLOW_IN / REFLOW_OUT:
            /// PCB 중앙 QR의 PANEL_ID를 사용한다.
            ///
            /// LOGIN / EQUIPMENT_STATE:
            /// 빈 문자열을 사용한다.
            /// </summary>
            public string COMPONENT_ID { get; set; } = "";
        }

        #endregion


        #region Common Response

        /// <summary>
        /// NAMUGA MES 공통 Response.
        ///
        /// Success = true
        ///     정상 처리
        ///
        /// Success = false
        ///     ErrMessage에 실패 사유가 전달된다.
        ///
        /// ReturnValue는 메시지별 공통 반환값이며,
        /// 현재 Reflow에서는 별도 제어에 사용하지 않는다.
        /// </summary>
        public class Response
        {
            /// <summary>
            /// MES 처리 결과.
            /// </summary>
            public bool Success { get; set; }

            /// <summary>
            /// MES 처리 실패 사유.
            ///
            /// Success=true인 경우 null 또는 빈 문자열일 수 있다.
            /// </summary>
            public string ErrMessage { get; set; }

            /// <summary>
            /// MES 반환 데이터.
            ///
            /// REFLOW_IN에서는 PANEL/UNIT 정보가 반환될 수 있으나
            /// 현재 Reflow 제어에는 사용하지 않는다.
            /// </summary>
            public object ReturnValue { get; set; }
        }

        #endregion


        #region LOGIN

        /// <summary>
        /// LOGIN Request.
        ///
        /// 작업자 교대 시 MES 로그인을 수행하며,
        /// Login Timeout 또는 Scheduled Logout 조건에 따라
        /// 재로그인이 필요할 수 있다.
        /// </summary>
        public class LoginRequest : RequestBase
        {
            /// <summary>
            /// LOGIN 상세 데이터.
            /// </summary>
            public LoginData DATA_ITEM { get; set; } = new LoginData();
        }

        /// <summary>
        /// LOGIN DATA_ITEM.
        /// </summary>
        public class LoginData
        {
            /// <summary>
            /// 작업자 ID.
            /// </summary>
            public string USER_ID { get; set; } = "";

            /// <summary>
            /// 작업자 Password.
            /// </summary>
            public string PASSWORD { get; set; } = "";
        }

        #endregion


        #region EQUIPMENT_STATE

        /// <summary>
        /// EQUIPMENT_STATE Request.
        ///
        /// 장비가 작업 중이 아닐 때 일정 주기로
        /// MES에 장비 운영 상태를 전달한다.
        /// </summary>
        public class EquipmentStateRequest : RequestBase
        {
        }

        #endregion


        #region REFLOW_IN

        /// <summary>
        /// REFLOW_IN Request.
        ///
        /// Barcode Reader에서 PANEL_ID를 읽은 후
        /// 제품 투입 전에 MES로 전송한다.
        ///
        /// MES에서 Success=true를 반환한 경우에만
        /// 제품 투입을 허가한다.
        /// </summary>
        public class ReflowInRequest : RequestBase
        {
            /// <summary>
            /// REFLOW_IN 상세 데이터.
            /// </summary>
            public ReflowInData DATA_ITEM { get; set; } = new ReflowInData();
        }

        /// <summary>
        /// REFLOW_IN DATA_ITEM.
        /// </summary>
        public class ReflowInData
        {
            /// <summary>
            /// 현재 Reflow에서 사용 중인 Recipe ID / Recipe Name.
            /// </summary>
            public string RECEIPT_ID { get; set; } = "";
        }

        #endregion


        #region REFLOW_OUT

        /// <summary>
        /// REFLOW_OUT Request.
        ///
        /// 제품이 Reflow 출구에서 배출 완료된 시점에
        /// PANEL 단위로 MES에 전송한다.
        /// </summary>
        public class ReflowOutRequest : RequestBase
        {
            /// <summary>
            /// REFLOW_OUT 상세 데이터.
            /// </summary>
            public ReflowOutData DATA_ITEM { get; set; } = new ReflowOutData();
        }

        /// <summary>
        /// REFLOW_OUT DATA_ITEM.
        /// </summary>
        public class ReflowOutData
        {
            /// <summary>
            /// 제품 처리 결과.
            ///
            /// OK : 정상
            /// NG : 생산 중 중대경고/중대알람 발생 제품
            /// </summary>
            public string RESULT { get; set; } = "";

            /// <summary>
            /// NG 발생 사유.
            ///
            /// 정상 제품은 빈 문자열,
            /// NG 제품은 발생한 Alarm Name을 사용한다.
            /// </summary>
            public string REASON { get; set; } = "";

            /// <summary>
            /// 해당 PANEL의 생산 결과 Log 전체 경로.
            ///
            /// NAMUGA Agent 프로그램에서
            /// 해당 경로의 파일을 MES로 전송한다.
            /// </summary>
            public string FILE_LOCATION { get; set; } = "";
        }

        #endregion
    }
}
