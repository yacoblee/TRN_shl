using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using TsmReference;
using EZGemPlusCS;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Remoting.Messaging;
using System.Runtime.InteropServices.ComTypes;
using System.Dynamic;

namespace GEM2
{
    /// <summary>
    /// 자동처리 목록
    /// <para> S1F1 : check online state.</para>
    /// <para> S1F3 : svid value request.</para>
    /// <para> S1F11 : svid name list request.</para>
    /// <para> S1F13 : communication establish.</para>
    /// <para> ??? S1F15 : offline request.</para>
    /// <para> ??? S1F17 : online request.</para>
    /// <para> </para>
    /// <para> S2F13 : ecid value request.</para>
    /// <para> ??? S2F15 : ecid host set.</para>
    /// <para> S2F17 : date and tiem request.</para>
    /// <para> S2F23 : trace initialize.</para>
    /// <para> S2F25 : loopback.</para>
    /// <para> S2F29 : ecid name list request.</para>
    /// <para> ??? S2F31 : date and time set request.</para>
    /// <para> S2F33 : define report.</para>
    /// <para> S2F35 : link event report.</para>
    /// <para> S2F37 : enable/disable event report</para>
    /// <para> S2F43 : reset spooling stream and function</para>
    /// <para> </para>
    /// <para> S5F3 : enable/disable alarm send.</para>
    /// <para> S5F5 : list alarms request.</para>
    /// <para> S5F7 : list enabled alarm request.</para>
    /// <para> </para>
    /// <para> S6F15 : event report request.</para>
    /// <para> S6F17 : annotated event report request.</para>
    /// <para> S6F19 : individual report request.</para>
    /// <para> S5F21 : annotated individual report request.</para>
    /// <para> S6F23 : request spooled data.</para>
    /// </summary>
    public partial class Gem2
    {
        #region Events
        public event TEvent<bool> ConnectedChanged;
        public event TEvent<ControlState> ControlStateChanged;
        public event TEvent<bool> CommunicatedChanged;
        public event TEvent<int[]> MessageReceived;
        public event TEvent<int[]> SxF0Sent;
        public event TEvent<string> TerminalMessageReceived;
        public event TEvent<EventID, int> EventOccurred;



        protected virtual void OnConnectedChanged(bool connected)
        {
            if (Connected != connected)
            {
                Connected = connected;
                ConnectedChanged?.Invoke(this, connected);
            }
        }

        protected virtual void OnControlStateChanged(ControlState controlState)
        {
            if (ControlState != controlState)
            {
                ControlState = controlState;
                ControlStateChanged?.Invoke(this, controlState); // UI 업데이트에 사용된다.
            }
        }

        protected virtual void OnCommunicatedChanged(bool communicated)
        {
            if (Communicated != communicated)
            {
                Communicated = communicated;
                CommunicatedChanged?.Invoke(this, communicated);
            }
        }

        protected virtual void OnMessageReceived(params int[] contents)
        {
            MessageReceived?.Invoke(this, contents);
        }

        protected virtual void OnSxF0Sent(params int[] contents)
        {
            SxF0Sent?.Invoke(this, contents);
        }

        protected virtual void OnTerminalMessageReceived(int id)
        {
            // S10F3, S10F5를 받은 경우. 장비화면이나 팝업화면에 표시 
            int nTID = 0;
            int nCount = 0;
            string strMessage = "";

            var sb = new StringBuilder();
            nCount = 0;
            while (nCount > -1)
            {
                nCount = Gem.GetTerminalMsg(id, ref nTID, ref strMessage);
                sb.AppendLine(strMessage);

                // nCount는 Message를 처리하고 난 후 남은 갯 수를 리턴함. 0인 경우 더이상 받아 올 수 없음.
                if (nCount <= 0)
                {
                    break;
                }
            }

            TerminalMessageReceived?.BeginInvoke(this, sb.ToString(), new AsyncCallback(TerminalMessageReceivedCallback), null);
        }
        private void TerminalMessageReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<string>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected virtual void OnEventOccurred(EventID eventId, int msgId)
        {
            EventOccurred?.BeginInvoke(this, eventId, msgId, new AsyncCallback(EventOccurredCallback), null);
        }
        private void EventOccurredCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<EventID, int>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        #endregion

        #region Variables
        public bool Connected { get; set; } = false;

        public ControlState ControlState { get; set; } = ControlState.Offline;

        public bool Communicated { get; set; } = false;

        public CEZGemPlusLib Gem { get; protected set; }

        protected List<SVID> Svids { get; set; } = new List<SVID>();

        protected Dictionary<int, ECID> Ecids { get; set; } = new Dictionary<int, ECID>();

        protected List<CEID> Ceids { get; set; } = new List<CEID>();

        protected Dictionary<int, ALID> Alids { get; set; } = new Dictionary<int, ALID>();

        protected List<string> Rcmds { get; set; } = new List<string>();
        #endregion

        public Gem2()
        {
            Gem = new CEZGemPlusLib();
            Gem.OnEZGemEvent += Gem_OnEZGemEvent;
            Gem.OnEZGemMsg += Gem_OnEZGemMsg;
        }

        public virtual void Dispose()
        {
            Stop();

            if (Gem != null)
            {
                Gem.OnEZGemEvent -= Gem_OnEZGemEvent;
                Gem.OnEZGemMsg -= Gem_OnEZGemMsg;
                Gem = null;
            }

            // Clear events.
            TEVENT.Unsubscribe(ref MessageReceived);
            TEVENT.Unsubscribe(ref SxF0Sent);
            TEVENT.Unsubscribe(ref ConnectedChanged);
            TEVENT.Unsubscribe(ref ControlStateChanged);
            TEVENT.Unsubscribe(ref CommunicatedChanged);
            TEVENT.Unsubscribe(ref TerminalMessageReceived);
        }

        /// <summary>
        /// 컨트롤 상태 변경과 UI업데이트만 한다. 서버에 변경 이벤트는 보내지 않는다.
        /// </summary>
        /// <param name="controlState"></para>
        public virtual void ChangeControlState(ControlState controlState)
        {
            if (ControlState != controlState)
            {
                if (controlState == ControlState.Offline)
                {
                    OnControlStateChanged(ControlState.Offline);
                    Gem?.GoOffline();
                }
                else if (controlState == ControlState.Local)
                {
                    Gem?.GoOnlineLocal();
                    OnControlStateChanged(ControlState.Local);
                }
                else
                {
                    Gem?.GoOnlineRemote();
                    OnControlStateChanged(ControlState.Remote);
                }
            }
        }
        
        public virtual void Start()
        {
            if (Gem.Start() == 0)
            {
                ChangeControlState(ControlState.Remote);
            }
        }

        public virtual void Stop()
        {
            if (Gem?.Stop() == 0)
            {
                OnConnectedChanged(false);
                OnCommunicatedChanged(false);
                OnControlStateChanged(ControlState.Offline);
            }
        }

        public void SendEventReport(int ceid)
        {
            Gem?.SendEventReport(ceid);
        }

        public void SendS5F1_AlarmReport(int alid, bool alcd)
        {
            Alids[alid].Alcd = alcd;
            Gem?.SendAlarmReport(alid, (short) (alcd ? 1 : 0));
        }


        #region Get Message

        public string GetItem(int mid)
        {
            string item = null;
            Gem.GetItem(mid, ref item);
            return item;
        }

        public int GetListCount(int msgid)
        {
            return Gem.GetListItem(msgid);
        }

        public int GetLOpen(int id)
        {
            return Gem.GetListItemOpen(id);
        }

        public void GetLClose(int id)
        {
            Gem.GetListItemClose(id);
        }

        public void GetFile(int id, string filePath)
        {
            Gem.GetFileBinaryItem(id, filePath);
        }

        public string GetA(int msgid)
        {
            string ret = "";
            Gem?.GetAsciiItem(msgid, ref ret);
            return ret;
        }

        public short GetB(int msgid)
        {
            byte value = 0;
            Gem.GetBinaryItem(msgid, ref value);
            return value;
        }

        public double GetU4(int msgid)
        {
            uint value = 0;
            Gem.GetU4Item(msgid, ref value);
            return value;
        }

        public ushort GetU2(int msgid)
        {
            ushort value = 0;
            Gem.GetU2Item(msgid, ref value);
            return value;
        }

        public byte GetU1(int msgid)
        {
            byte value = 0;
            Gem.GetU1Item(msgid, ref value);
            return value;
        }

        public FORMAT GetSubItemFormat(int msgid)
        {
            return (FORMAT) Gem.GetSubItemFormat(msgid);
        }

        public FORMAT GetNextItemFormat(int msgId)
        {
            return (FORMAT) Gem.GetNextItemFormat(msgId);
        }
        #endregion

        #region Add Message
        public void AddObject(int svid)
        {
            Gem?.CloseMsg(svid);
        }

        public void AddFile(int id, string filePath)
        {
            Gem.AddFileBinaryItem(id, filePath);
        }

        public void AddA(int id, string value, int cnt = 0)
        {
            if (value == null)
            {
                value = "";
            }
            if (cnt == 0)
            {
                // 260713 jdh 한글 문자깨짐 버그 수정 -> 길이 문제. 한글: 2, 영문 또는 숫자: 1
                //Gem.AddAsciiItem(id, value, value.Length);
                Gem.AddAsciiItem(id, value, GetGemAsciiLength(value));
            }
            else
            {
                Gem.AddAsciiItem(id, value, cnt);
            }
        }
        
        // 260715 jdh 한글 문자깨짐 버그 수정
        public static int GetGemAsciiLength(string value)
        {
            if (string.IsNullOrEmpty(value))
                return 0;

            int length = 0;

            foreach (char ch in value)
            {
                if (IsKorean(ch))
                    length += 2;
                else
                    length += 1;
            }

            return length;
        }
        // 260715 jdh 한글 문자깨짐 버그 수정
        public static bool IsKorean(char ch)
        {
            return
                (ch >= '\uAC00' && ch <= '\uD7A3') || // 완성형 한글: 가-힣
                (ch >= '\u3131' && ch <= '\u318E') || // 호환 자모: ㄱ-ㅎ, ㅏ-ㅣ
                (ch >= '\u1100' && ch <= '\u11FF');   // 한글 자모
        }


        public void AddB(int id, byte value)
        {
            Gem.AddBinaryItem(id, value);
        }

        public void AddB(int id, byte[] value)
        {
            Gem.AddBinaryItem(id, value);
        }

        public void AddBool(int id, bool value)
        {
            Gem.AddBoolItem(id, value);
        }

        public void AddF4(int id, float value)
        {
            Gem.AddF4Item(id, value);
        }

        public void AddU4(int id, uint val)
        {
            Gem.AddU4Item(id, val);
        }

        public void AddU1(int id, byte val)
        {
            Gem.AddU1Item(id, val);
        }

        public void AddU2(int id, int val)
        {
            Gem.AddU2Item(id, (ushort) val);
        }

        public void AddI4(int id, int val)
        {
            Gem.AddI4Item(id, val);
        }

        public void AddLOpen(int id)
        {
            Gem.OpenListItem(id);
        }

        public void AddLClose(int id)
        {
            Gem.CloseListItem(id);
        }
        #endregion

        public void DisableAutoReply(short stream, short function)
        {
            Gem?.DisableAutoReply(stream, function);
        }

        public void ResetAutoReply(int msgId)
        {
            Gem?.ResetMsgReceived(msgId);
        }

        public int CreateMsg(int s, int f, int w = 1)
        {
            return Gem.CreateMsg((short) s, (short) f, (short) w);
        }

        public int ReplyMsg(int id)
        {
            return Gem.CreateReplyMsg(id);
        }

        public virtual void SendMsg(int id)
        {
            Gem?.SendMsg(id);
        }

        public virtual void CloseMsg(int id)
        {
            Gem?.CloseMsg(id);
        }

        private void Gem_OnEZGemEvent(IntPtr lpParam, short eventId, int lParam)
        {
            OnEventOccurred((EventID) eventId, lParam);

            switch (eventId)
            {
                case 1:
                    // tcp connect
                    OnConnectedChanged(true);
                    break;

                case 2:
                    // tcp disconnect
                    OnConnectedChanged(false);
                    OnCommunicatedChanged(false);
                    ChangeControlState(ControlState.Offline);
                    break;

                case 10:
                    // Evaluation mode start; 개발 모드로 시작함 (Lock key 없음)
                    break;

                case 11:
                    // Runtime mode start; 정식 모드로 시작함 (Lock key 있음)
                    break;

                case 101:
                    // Linktest request in; 링크 테스트 요청 수신
                    break;

                case 102: // Linktest request out; 링크 테스트 요청 송신
                    break;

                case 103: // Linktest response in; 링크 테스트 응답 수신
                    break;

                case 104: // Linktest response out; 링크 테스트 응답 송신.
                    break;

                case 202: // Transaction timeout; S9F9 발생.
                    break;

                case 203: // Unrecognized Device ID; S9F1.
                    break;

                case 204: // Unrecognized Stream; S9F3
                    break;

                case 205: // Unrecognized Function; S9F5
                    break;

                case 206: // Invalid Data; S9F7
                    break;

                case 207: // Discard Msg; 처리되지 않은 메시지가 폐기 처리됨.
                    break;

                case 208: // Abort msg in; 수신한 메시지가 abort 처리됨.
                    break;

                case 301: // Timeout T1
                    break;

                case 302: // Timeout T2
                    break;

                case 303: // Timeout T3
                    break;

                case 304: // Timeout T4
                    break;

                case 305: // Timeout T5
                    break;

                case 306: // Timeout T6
                    break;

                case 307: // Timeout T7
                    break;

                case 308: // Timeout T8
                    break;

                case 309: // Retry Limit; 리트라이 리밋 발생
                    break;

                case 401: // Msg In시 호출되는 함수. stream과 function만 알 수 있다.
                    OnMsgIn(lParam);
                    break;

                case 402: // Msg Out시 호출되는 함수. stream과 function만 알 수 있다.
                    OnMsgOut(lParam);
                    break;

                case 1001:
                    // Offline으로 변경됨
                    OnControlStateChanged(ControlState.Offline);
                    break;

                case 1002:
                    // Online Local로 변경됨
                    OnControlStateChanged(ControlState.Local);
                    break;

                case 1003:
                    // Online Remote로 변경됨
                    OnControlStateChanged(ControlState.Remote);
                    break;

                case 1010:
                    // Communication 상태가 됨
                    OnCommunicatedChanged(true);
                    break;

                case 1015:
                    // New Host ECID(S2F15)가 들어옴.
                    //OnS2F15NewHostEcidReceived(lParam);
                    break;

                case 1020: // Trace time set; 호스트가 trace를 설정함
                    break;

                case 1030: // Remote command; Remote command(S2F41)이 들어옴
                    //OnS2F41RemoteCommandReceived(lParam);
                    break;

                case 1040: // spool updated; spool 업데이트 됨
                    break;

                case 1041: // spool full; spool이 가득 참
                    break;

                case 1050:
                    // 터미널 메시지(S10F3, S10F5)가 들어옴
                    OnTerminalMessageReceived(lParam);
                    break;

                default:
                    break;

            }
        }

        private void OnMsgIn(int param)
        {
            var s = param / 1000;
            var f = param % 1000;

            OnMsgIn(s, f);
        }

        protected virtual void OnMsgIn(int stream, int function) { }

        private void OnMsgOut(int param)
        {
            var s = param / 1000;
            var f = param % 1000;

            OnMsgOut(s, f);
        }

        protected virtual void OnMsgOut(int stream, int function) { }

        /// <summary>
        /// DisableAutoReply(s, f)를 하면 이 이벤트가 호출된다.
        /// </summary>
        private void Gem_OnEZGemMsg(IntPtr lpParam, int lMsgId)
        {
            
            short nStream = 0, nFunction = 0, nWbit = 0;
            int nLength = 0;

            Gem.GetMsgInfo(lMsgId, ref nStream, ref nFunction, ref nWbit, ref nLength);

            var name = $"S{nStream}F{nFunction}";
            if (ControlState == ControlState.Offline &&
                name != "S1F1" && name != "S1F2" &&
                name != "S1F13" && name != "S1F14" &&
                name != "S1F17" && name != "S1F18" &&
                name != "S2F25" && name != "S2F26")
            {
                SxF0(lMsgId, nStream, nFunction, nWbit, nLength);
            }
            else
            {
                OnMessageReceived(lMsgId, nStream, nFunction, nWbit, nLength);

                var sf = $"S{nStream}F{nFunction}";
                switch (sf)
                {
                    #region S1
                    case "S1F3": OnS1F3Received(lMsgId, nWbit, nLength); break;
                    case "S1F4": OnS1F4Received(lMsgId, nWbit, nLength); break;
                    case "S1F13": OnS1F13Received(lMsgId, nWbit, nLength); break;
                    case "S1F14": OnS1F14Received(lMsgId, nWbit, nLength); break;
                    case "S1F15": OnS1F15Received(lMsgId, nWbit, nLength); break;
                    case "S1F16": OnS1F16Received(lMsgId, nWbit, nLength); break;
                    case "S1F17": OnS1F17Received(lMsgId, nWbit, nLength); break;
                    case "S1F18": OnS1F18Received(lMsgId, nWbit, nLength); break;
                    #endregion

                    #region S2
                    case "S2F13":
                        OnS2F13Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F14":
                        OnS2F14Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F15":
                        OnS2F15Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F16":
                        OnS2F16Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F17":
                        OnS2F17Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F18":
                        OnS2F18Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F23":
                        OnS2F23Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F24":
                        OnS2F24Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F25":
                        OnS2F25Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F26":
                        OnS2F26Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F29":
                        OnS2F29Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F30":
                        OnS2F30Received(lMsgId, nWbit, nLength);
                        break;

                    case "S2F31":
                        OnS2F31Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F32":
                        OnS2F32Received(lMsgId, nWbit, nLength);
                        break;

                    case "S2F33":
                        OnS2F33DefineReportReceived(lMsgId, nWbit, nLength);
                        break;
                    case "S2F34":
                        OnS2F34Received(lMsgId, nWbit, nLength);
                        break;

                    case "S2F35":
                        OnS2F35LinkEventReceived(lMsgId, nWbit, nLength);
                        break;
                    case "S2F36":
                        OnS2F36Received(lMsgId, nWbit, nLength);
                        break;

                    case "S2F37":
                        OnS2F37Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F38":
                        OnS2F38Received(lMsgId, nWbit, nLength);
                        break;

                    case "S2F41":
                        OnS2F41Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F42":
                        OnS2F42Received(lMsgId, nWbit, nLength);
                        break;

                    case "S2F49":
                        OnS2F49Received(lMsgId, nWbit, nLength);
                        break;
                    case "S2F50":
                        OnS2F50Received(lMsgId, nWbit, nLength);
                        break;
                    #endregion

                    #region S5
                    case "S5F1":
                        OnS5F1Received(lMsgId, nWbit, nLength);
                        break;
                    case "S5F2":
                        OnS5F2Received(lMsgId, nWbit, nLength);
                        break;

                    case "S5F3":
                        OnS5F3Received(lMsgId, nWbit, nLength);
                        break;
                    case "S5F4":
                        OnS5F4Received(lMsgId, nWbit, nLength);
                        break;

                    case "S5F5":
                        OnS5F5Received(lMsgId, nWbit, nLength);
                        break;
                    case "S5F6":
                        OnS5F6Received(lMsgId, nWbit, nLength);
                        break;

                    case "S5F7":
                        OnS5F7Received(lMsgId, nWbit, nLength);
                        break;
                    case "S5F8":
                        OnS5F8Received(lMsgId, nWbit, nLength);
                        break;
                    #endregion

                    #region S6
                    case "S6F1":
                        OnS6F1Received(lMsgId, nWbit, nLength);
                        break;
                    case "S6F2":
                        OnS6F2Received(lMsgId, nWbit, nLength);
                        break;

                    case "S6F11":
                        OnS6F11Received(lMsgId, nWbit, nLength);
                        break;
                    case "S6F12":
                        OnS6F12Received(lMsgId, nWbit, nLength);
                        break;

                    case "S6F15":
                        OnS6F15Received(lMsgId, nWbit, nLength);
                        break;
                    case "S6F16":
                        OnS6F16Received(lMsgId, nWbit, nLength);
                        break;

                    case "S6F19":
                        OnS6F19Received(lMsgId, nWbit, nLength);
                        break;
                    case "S6F20":
                        OnS6F20Received(lMsgId, nWbit, nLength);
                        break;
                    #endregion

                    #region S7
                    case "S7F1":
                        OnS7F1Received(lMsgId, nWbit, nLength);
                        break;
                    case "S7F2":
                        OnS7F2Received(lMsgId, nWbit, nLength);
                        break;

                    case "S7F3":
                        OnS7F3Received(lMsgId, nWbit, nLength);
                        break;
                    case "S7F4":
                        OnS7F4Received(lMsgId, nWbit, nLength);
                        break;

                    case "S7F17":
                        OnReceiveS7F17_DeleteRecipe(lMsgId, nWbit, nLength);
                        break;
                    case "S7F18":
                        OnS7F18Received(lMsgId, nWbit, nLength);
                        break;

                    case "S7F19":
                        OnReceiveS7F19_RequestRecipeList(lMsgId, nWbit, nLength);
                        break;
                    case "S7F20":
                        OnS7F20Received(lMsgId, nWbit, nLength);
                        break;

                    case "S7F21":
                        OnS7F21Received(lMsgId, nWbit, nLength);
                        break;
                    case "S7F22":
                        OnS7F22Received(lMsgId, nWbit, nLength);
                        break;

                    case "S7F23":
                        OnReceiveS7F23_FormattedPPSend(lMsgId, nWbit, nLength);
                        break;
                    case "S7F24":
                        OnReceiveS7F24_FormattedPPAcknowledge(lMsgId, nWbit, nLength);
                        break;

                    case "S7F25":
                        OnReceiveS7F25_UploadRecipe(lMsgId, nWbit, nLength);
                        break;
                    case "S7F26":
                        OnReceiveS7F26_DownloadRecipe(lMsgId, nWbit, nLength);
                        break;
                    #endregion

                    #region S10
                    case "S10F1":
                        OnS10F1Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F2":
                        OnS10F2Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F3":
                        OnS10F3Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F4":
                        OnS10F4Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F5":
                        OnS10F5Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F6":
                        OnS10F6Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F7":
                        OnS10F7Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F8":
                        OnS10F8Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F9":
                        OnS10F9Received(lMsgId, nWbit, nLength);
                        break;
                    case "S10F10":
                        OnS10F10Received(lMsgId, nWbit, nLength);
                        break;
                        #endregion
                }
            }
        }

        #region SVID

        public void SetSVIDValue(int svid, string value)
        {
            Gem?.SetSVIDValue(svid, value);
        }

        public string GetSVIDValue(int svid)
        {
            string value = "";

            Gem?.GetSVIDValue(svid, ref value);

            return value;
        }

        protected void AddSVID(int id, string name, string unit, string format)
        {
            if (Svids == null)
                Svids = new List<SVID>();

            Svids.Add(new SVID(id, name, unit, format));
        }

        protected void ResetSVID()
        {
            Svids?.Clear();
        }

        protected void RegisterSVID()
        {
            for (int i = 0; i < Svids?.Count; i++)
            {
                if (Svids[i].IsNotNull())
                    Gem?.AddSVID(Svids[i].ID, Svids[i].Name, Svids[i].Format, Svids[i].Unit);
            }
        }

        #endregion

        #region CEID

        protected void AddCEID(int id, string name, string comment)
        {
            if (Ceids == null)
                Ceids = new List<CEID>();

            Ceids?.Add(new CEID(id, name, comment));
        }

        protected void ResetCEID()
        {
            Ceids?.Clear();
        }

        protected void RegisterCEID()
        {
            for (int i = 0; i < Ceids?.Count; i++)
            {
                if (Ceids[i].IsNotNull())
                    Gem?.AddCEID(Ceids[i].ID, Ceids[i].Name, Ceids[i].Comment);
            }
        }

        #endregion

        #region ALID

        protected void AddALID(int id, string altx)
        {
            if (Alids == null)
                Alids = new Dictionary<int, ALID>();

            Alids?.TrySet(id, new ALID(id, altx));
            Gem?.AddALID(id, altx, "");
        }

        protected void ResetALID()
        {
            Alids?.Clear();
        }

        #endregion

        #region RCMD

        protected void AddRCMD(string rcmd)
        {
            if (Rcmds == null)
                Rcmds = new List<string>();

            Rcmds?.Add(rcmd);
        }

        protected void ResetRCMD()
        {
            Rcmds?.Clear();
        }

        protected void RegisterRCMD()
        {
            for (int i = 0; i < Rcmds?.Count; i++)
            {
                if (Rcmds[i].TryGet() != null)
                    Gem?.AddRemoteCommand(Rcmds[i]);
            }
        }

        #endregion

        #region ECID

        protected void AddECID(int id, string name, string unit, string format, object value)
        {
            if (Ecids == null)
                Ecids = new Dictionary<int, ECID>();

            Ecids.TrySet(id, new ECID(id, name, unit, format, value));
            Gem?.AddECID(id, name, unit, format);
            Gem?.SetECValue(id, value.ToString());
        }

        protected void ResetECID()
        {
            Ecids?.Clear();
        }

        protected string GetEcValue(int ecid)
        {
            string ecv = "";
            Gem.GetECValue(ecid, ref ecv);
            return ecv;
        }

        protected void SetEcValue(int ecid, string value)
        {
            Gem.SetECValue(ecid, value);
        }

        #endregion

        #region S1
        protected virtual void OnS1F3Received(int id, short wbit, int length) { }
        protected virtual void OnS1F4Received(int id, short wbit, int length) { }

        protected virtual void OnS1F13Received(int id, short wbit, int length) { }
        protected virtual void OnS1F14Received(int id, short wbit, int length) { }

        protected virtual void OnS1F15Received(int id, short wbit, int length) { }
        protected virtual void OnS1F16Received(int id, short wbit, int length) { }

        protected virtual void OnS1F17Received(int id, short wbit, int length) { }
        protected virtual void OnS1F18Received(int id, short wbit, int length) { }
        #endregion

        #region S2
        protected virtual void OnS2F13Received(int id, short wbit, int length) { }
        protected virtual void OnS2F14Received(int id, short wbit, int length) { }

        protected virtual void OnS2F15Received(int id, short wbit, int length) { }
        protected virtual void OnS2F16Received(int id, short wbit, int length) { }

        protected virtual void OnS2F17Received(int id, short wbit, int length) { }
        protected virtual void OnS2F18Received(int id, short wbit, int length) { }

        protected virtual void OnS2F23Received(int id, short wbit, int length) { }
        protected virtual void OnS2F24Received(int id, short wbit, int length) { }

        protected virtual void OnS2F25Received(int id, short wbit, int length) { }
        protected virtual void OnS2F26Received(int id, short wbit, int length) { }

        protected virtual void OnS2F29Received(int id, short wbit, int length) { }
        protected virtual void OnS2F30Received(int id, short wbit, int length) { }

        protected virtual void OnS2F31Received(int id, short wbit, int length) { }
        protected virtual void OnS2F32Received(int id, short wbit, int length) { }

        protected virtual void OnS2F33DefineReportReceived(int id, short wbit, int length) { }
        protected virtual void OnS2F34Received(int id, short wbit, int length) { }

        protected virtual void OnS2F35LinkEventReceived(int id, short wbit, int length) { }
        protected virtual void OnS2F36Received(int id, short wbit, int length) { }

        protected virtual void OnS2F37Received(int id, short wbit, int length) { }
        protected virtual void OnS2F38Received(int id, short wbit, int length) { }

        protected virtual void OnS2F41Received(int id, short wbit, int length) { }
        protected virtual void OnS2F42Received(int id, short wbit, int length) { }

        protected virtual void OnS2F49Received(int id, short wbit, int length) { }
        protected virtual void OnS2F50Received(int id, short wbit, int length) { }
        #endregion

        #region S3

        #endregion

        #region S4

        #endregion

        #region S5
        protected virtual void OnS5F1Received(int id, short wbit, int length) { }
        protected virtual void OnS5F2Received(int id, short wbit, int length) { }

        protected virtual void OnS5F3Received(int id, short wbit, int length) { }
        protected virtual void OnS5F4Received(int id, short wbit, int length) { }

        protected virtual void OnS5F5Received(int id, short wbit, int length) { }
        protected virtual void OnS5F6Received(int id, short wbit, int length) { }

        protected virtual void OnS5F7Received(int id, short wbit, int length) { }
        protected virtual void OnS5F8Received(int id, short wbit, int length) { }
        #endregion

        #region S6
        protected virtual void OnS6F1Received(int id, short wbit, int length) { }
        protected virtual void OnS6F2Received(int id, short wbit, int length) { }

        protected virtual void OnS6F11Received(int id, short wbit, int length) { }
        protected virtual void OnS6F12Received(int id, short wbit, int length) { }

        protected virtual void OnS6F15Received(int id, short wbit, int length) { }
        protected virtual void OnS6F16Received(int id, short wbit, int length) { }

        protected virtual void OnS6F19Received(int id, short wbit, int length) { }
        protected virtual void OnS6F20Received(int id, short wbit, int length) { }
        #endregion

        #region S7
        protected virtual void OnS7F1Received(int id, short wbit, int length) { }
        protected virtual void OnS7F2Received(int id, short wbit, int length) { }
        protected virtual void OnS7F3Received(int id, short wbit, int length) { }
        protected virtual void OnS7F4Received(int id, short wbit, int length) { }
        protected virtual void OnReceiveS7F17_DeleteRecipe(int id, short wbit, int length) { }
        protected virtual void OnS7F18Received(int id, short wbit, int length) { }
        protected virtual void OnReceiveS7F19_RequestRecipeList(int id, short wbit, int length) { }
        protected virtual void OnS7F20Received(int id, short wbit, int length) { }
        protected virtual void OnS7F21Received(int id, short wbit, int length) { }
        protected virtual void OnS7F22Received(int id, short wbit, int length) { }
        protected virtual void OnReceiveS7F23_FormattedPPSend(int id, short wbit, int length) { }
        protected virtual void OnReceiveS7F24_FormattedPPAcknowledge(int id, short wbit, int length) { }
        protected virtual void OnReceiveS7F25_UploadRecipe(int id, short wbit, int length) { }
        protected virtual void OnReceiveS7F26_DownloadRecipe(int id, short wbit, int length) { }
        #endregion

        #region S10
        protected virtual void OnS10F1Received(int id, short wbit, int length) { }
        protected virtual void OnS10F2Received(int id, short wbit, int length) { }
        protected virtual void OnS10F3Received(int id, short wbit, int length) { }
        protected virtual void OnS10F4Received(int id, short wbit, int length) { }
        protected virtual void OnS10F5Received(int id, short wbit, int length) { }
        protected virtual void OnS10F6Received(int id, short wbit, int length) { }
        protected virtual void OnS10F7Received(int id, short wbit, int length) { }
        protected virtual void OnS10F8Received(int id, short wbit, int length) { }
        protected virtual void OnS10F9Received(int id, short wbit, int length) { }
        protected virtual void OnS10F10Received(int id, short wbit, int length) { }
        #endregion

        public void SendSxF0(int id)
        {
            short nStream = 0, nFunction = 0, nWbit = 0;
            int nLength = 0;

            Gem.GetMsgInfo(id, ref nStream, ref nFunction, ref nWbit, ref nLength);

            var name = $"S{nStream}F{nFunction}";
            if (ControlState == ControlState.Offline &&
                name != "S1F1" && name != "S1F2" &&
                name != "S1F13" && name != "S1F14" &&
                name != "S1F17" && name != "S1F18" &&
                name != "S2F25" && name != "S2F26")
            {
                SxF0(id, nStream, nFunction, nWbit, nLength);
            }
        }

        private void SxF0(int id, int stream, int function, int wbit, int length)
        {
            if (Gem != null)
            {
                int rid = Gem.AbortMsg(id);
                Gem.SendMsg(rid);

                OnSxF0Sent(rid, stream, function, wbit, length);
            }
        }

    }
}
