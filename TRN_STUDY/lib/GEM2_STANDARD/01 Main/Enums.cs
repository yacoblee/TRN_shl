using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;
using EZGemPlusCS;
using System.Threading.Tasks;

namespace GEM2_STANDARD
{
    public enum ControlState
    {
        Offline,
        Local,
        Remote
    }
    public enum FORMAT
    {
        NONE = -1,
        L = 0,
        B = 10,
        BOOL = 11,
        A = 20,
        J8 = 21,
        I1 = 31,
        I2 = 32,
        I4 = 34,
        I8 = 30,
        U1 = 51,
        U2 = 52,
        U4 = 54,
        U8 = 50,
        F4 = 44,
        F8 = 40,
    }
    public enum EventID
    {
        /// <summary>
        /// 통신이 연결됨.
        /// </summary>
        Connect = 1,
        /// <summary>
        /// 통신 연결이 끊어짐.
        /// </summary>
        Disconnect = 2,
        /// <summary>
        /// 개발 모드로 시작함. (락키X)
        /// </summary>
        EvaluationModeStart = 10,
        /// <summary>
        /// 정식 모드로 시작함. (락키)
        /// </summary>
        RuntimeModeStart = 11,

        /// <summary>
        /// 링크 테스트 요청 수신.
        /// </summary>
        LinktestRequestIn = 101,
        /// <summary>
        /// 링크 테스트 요청 송신.
        /// </summary>
        LinktestRequestOut = 102,
        /// <summary>
        /// 링크 테스트 응답 수신.
        /// </summary>
        LinktestResponseIn = 103,
        /// <summary>
        /// 링크 테스트 응답 송신.
        /// </summary>
        LinktestResponseOut = 104,

        /// <summary>
        /// S9F9 발생
        /// </summary>
        TransactionTimeout = 202,
        /// <summary>
        /// S9F1 발생
        /// </summary>
        UnrecognizedDiviceID = 203,
        /// <summary>
        /// S9F3 발생
        /// </summary>
        UnrecognizedStream = 204,
        /// <summary>
        /// S9F5 
        /// </summary>
        UnrecognizedFunction = 205,
        /// <summary>
        /// S9F7
        /// </summary>
        InvalidData = 206,
        /// <summary>
        /// 처리되지 않은 메시지가 폐기 처리됨.
        /// </summary>
        DiscardMsg = 207,
        /// <summary>
        /// 수신한 메시지가 Abort 처리됨.
        /// </summary>
        AbortMsgIn = 208,

        TimeoutT1 = 301,
        TimeoutT2 = 302,
        TimeoutT3 = 303,
        TimeoutT4 = 304,
        TimeoutT5 = 305,
        TimeoutT6 = 306,
        TimeoutT7 = 307,
        TimeoutT8 = 308,
        RetryLimit = 309,

        /// <summary>
        /// For log
        /// </summary>
        MsgIn = 401,
        /// <summary>
        /// For log
        /// </summary>
        MsgOut = 402,

        /// <summary>
        /// Control 상태가 변경됨.
        /// </summary>
        Offline = 1001,
        /// <summary>
        /// Control 상태가 변경됨.
        /// </summary>
        Local = 1002,
        /// <summary>
        /// Control 상태가 변경됨.
        /// </summary>
        Remote = 1003,

        /// <summary>
        /// Communication 상태가 됨. Established.
        /// </summary>
        Communicating = 1010,
        /// <summary>
        /// Host ECID(S2F15) 수신.
        /// </summary>
        S2F15HostECID = 1015,
        /// <summary>
        /// 호스트가 Trace를 설정함.
        /// </summary>
        TraceTimeSet = 1020,
        /// <summary>
        /// RemoteCommand(S2F41) 수신.
        /// </summary>
        S2F41RemoteCommand = 1030,
        /// <summary>
        /// Spool 업데이트 됨.
        /// </summary>
        SpoolUpdated = 1040,
        /// <summary>
        /// Spool이 가득참.
        /// </summary>
        SpoolFull = 1041,
        /// <summary>
        /// 터미널 메시지(S10F3/S10F5)가 수신됨.
        /// </summary>
        S10F3F5TerminalMessage = 1050,
    }
}
