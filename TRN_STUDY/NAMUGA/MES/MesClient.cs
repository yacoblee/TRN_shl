using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

using Newtonsoft.Json;

namespace NAMUGA.MES
{
    /// <summary>
    /// NAMUGA MES WebService 통신 클래스.
    ///
    /// 주요 역할
    /// 1. MES Request 객체를 JSON 문자열로 변환
    /// 2. WebService로 HTTP POST 전송
    /// 3. MES Response JSON 수신
    /// 4. Response 객체로 변환
    /// 5. Timeout 및 통신 예외 처리
    ///
    /// LOGIN / EQUIPMENT_STATE / REFLOW_IN / REFLOW_OUT의
    /// 실제 동작 판단은 NamugaProcess에서 처리한다.
    /// </summary>
    internal class MesClient
    {
        #region Event

        /// <summary>
        /// MES 통신 Log 전달 Event.
        ///
        /// NamugaProcess에서 해당 Event를 받아
        /// 실제 Log 파일 또는 MMI 화면에 표시할 수 있다.
        /// </summary>
        public event Action<string> LogOccurred;

        /// <summary>
        /// Log Event를 발생시킨다.
        /// </summary>
        /// <param name="message">Log 내용</param>
        private void OnLogOccurred(string message)
        {
            LogOccurred?.Invoke(message);
        }

        #endregion


        #region Field

        /// <summary>
        /// NAMUGA MES WebService URL.
        /// </summary>
        private string _serverUrl;

        /// <summary>
        /// MES 응답 대기 Timeout.
        ///
        /// 단위: millisecond
        /// 기본값: 10초
        /// </summary>
        private int _timeout = 10000;

        #endregion


        #region Property

        /// <summary>
        /// 현재 MES Server URL.
        /// </summary>
        public string ServerUrl
        {
            get { return _serverUrl; }
            set { _serverUrl = value; }
        }

        /// <summary>
        /// MES 응답 Timeout.
        ///
        /// 단위: millisecond
        /// </summary>
        public int Timeout
        {
            get { return _timeout; }
            set { _timeout = value; }
        }

        #endregion


        #region Constructor

        /// <summary>
        /// MesClient 생성자.
        /// </summary>
        /// <param name="serverUrl">
        /// NAMUGA MES WebService URL
        /// </param>
        /// <param name="timeout">
        /// MES 응답 Timeout.
        /// 기본값 10000ms(10초)
        /// </param>
        public MesClient(string serverUrl, int timeout = 10000)
        {
            _serverUrl = serverUrl;
            _timeout = timeout;
        }

        #endregion


        #region Public Method

        /// <summary>
        /// NAMUGA MES로 Request를 전송하고 Response를 반환한다.
        ///
        /// Request 종류는 MESSAGE_TYPE으로 구분한다.
        ///
        /// 예)
        /// LOGIN
        /// EQUIPMENT_STATE
        /// REFLOW_IN
        /// REFLOW_OUT
        /// </summary>
        /// <param name="request">
        /// MES에 전송할 Request 객체
        /// </param>
        /// <returns>
        /// MES Response
        /// </returns>
        public MesModels.Response Send(MesModels.RequestBase request)
        {
            if (request == null)
            {
                return CreateErrorResponse("MES Request is null.");
            }

            if (string.IsNullOrEmpty(_serverUrl))
            {
                return CreateErrorResponse("MES Server URL is empty.");
            }

            try
            {
                // Request 객체를 JSON 문자열로 변환한다.
                string requestJson = JsonConvert.SerializeObject(request);

                //
                // MES Request Log
                //
                // LOGIN은 Password가 포함되어 있으므로
                // 실제 전송 데이터는 변경하지 않고 Log에만 Password를 숨긴다.
                //
                if (request is MesModels.LoginRequest)
                {
                    var loginRequest = request as MesModels.LoginRequest;

                    var logRequest = new MesModels.LoginRequest()
                    {
                        EQUIPMENT_ID = loginRequest.EQUIPMENT_ID,
                        MESSAGE_TYPE = loginRequest.MESSAGE_TYPE,
                        OPERATOR_ID = loginRequest.OPERATOR_ID,
                        EVENT_TIME = loginRequest.EVENT_TIME,
                        COMPONENT_ID = loginRequest.COMPONENT_ID,

                        DATA_ITEM = new MesModels.LoginData()
                        {
                            USER_ID = loginRequest.DATA_ITEM != null? loginRequest.DATA_ITEM.USER_ID: "",
                            PASSWORD = "******"
                        }
                    };

                    string logJson = JsonConvert.SerializeObject(logRequest);

                    MesMessageLogger.Write("REQ", logJson);
                }
                else
                {
                    MesMessageLogger.Write("REQ", requestJson);
                }


                // MES WebService에 JSON을 전송한다.
                string responseJson = PostJson(_serverUrl, requestJson);

                // MES Response Log
                //
                MesMessageLogger.Write("RESPONSE", responseJson);

                if (string.IsNullOrEmpty(responseJson))
                {
                    return CreateErrorResponse("MES Response is empty.");
                }

                // 수신된 JSON을 Response 객체로 변환한다.
                var response = JsonConvert.DeserializeObject<MesModels.Response>(responseJson);

                if (response == null)
                {
                    return CreateErrorResponse("MES Response parsing failed.");
                }

                return response;
            }
            catch (WebException ex)
            {
                string message = GetWebExceptionMessage(ex);

                OnLogOccurred($"MES ERROR [{request.MESSAGE_TYPE}] => {message}");

                return CreateErrorResponse(message);
            }
            catch (Exception ex)
            {
                OnLogOccurred($"MES ERROR [{request.MESSAGE_TYPE}] => {ex.Message}");

                return CreateErrorResponse(ex.Message);
            }
        }

        #endregion


        #region HTTP

        /// <summary>
        /// 지정된 URL로 JSON 데이터를 HTTP POST 방식으로 전송한다.
        /// </summary>
        /// <param name="url">
        /// MES WebService URL
        /// </param>
        /// <param name="json">
        /// 전송할 JSON 문자열
        /// </param>
        /// <returns>
        /// MES에서 수신한 Response JSON
        /// </returns>
        private string PostJson(string url, string json)
        {
            byte[] sendData = Encoding.UTF8.GetBytes(json);

            var request = (HttpWebRequest)WebRequest.Create(url);

            request.Method = "POST";
            request.ContentType = "application/json";
            request.Accept = "application/json";

            request.Timeout = _timeout;
            request.ReadWriteTimeout = _timeout;

            request.ContentLength = sendData.Length;

            // Request Body 전송
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(sendData, 0, sendData.Length);
            }

            // Response 수신
            using (var response = (HttpWebResponse)request.GetResponse())
            {
                using (var stream = response.GetResponseStream())
                {
                    if (stream == null)
                    {
                        return "";
                    }

                    using (var reader = new StreamReader( stream, Encoding.UTF8))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
        }

        #endregion


        #region Error

        /// <summary>
        /// WebService 통신 중 발생한 WebException의
        /// 상세 내용을 반환한다.
        ///
        /// MES Server에서 HTTP Error Response를 전달한 경우
        /// Response Body도 함께 확인한다.
        /// </summary>
        private string GetWebExceptionMessage(WebException ex)
        {
            if (ex == null)
            {
                return "Unknown WebException.";
            }

            // Timeout
            if (ex.Status == WebExceptionStatus.Timeout)
            {
                return "MES Response Timeout.";
            }

            try
            {
                var response = ex.Response as HttpWebResponse;

                if (response == null)
                {
                    return ex.Message;
                }

                using (var stream = response.GetResponseStream())
                {
                    if (stream == null)
                    {
                        return ex.Message;
                    }

                    using (var reader = new StreamReader(stream, Encoding.UTF8))
                    {
                        string responseText = reader.ReadToEnd();

                        if (!string.IsNullOrEmpty(responseText))
                        {
                            return responseText;
                        }
                    }
                }
            }
            catch
            {
                // Error Response를 읽는 과정에서
                // 추가 예외가 발생하면 원래 Exception Message를 사용한다.
            }

            return ex.Message;
        }

        /// <summary>
        /// 통신 또는 프로그램 내부 오류 발생 시
        /// 공통 실패 Response를 생성한다.
        /// </summary>
        private MesModels.Response CreateErrorResponse(string errorMessage)
        {
            return new MesModels.Response()
            {
                Success = false,
                ErrMessage = errorMessage,
                ReturnValue = null
            };
        }

        #endregion
    }
}
