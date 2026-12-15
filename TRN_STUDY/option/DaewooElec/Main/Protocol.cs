using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using TsmReference;
using TsmTCP.Standard;
using System.Runtime.Remoting.Messaging;

namespace DaewooElec
{
    public class Protocol
    {
        //public readonly NLogger<Protocol> DaewooElecLogger = NLogger<Protocol>.GetLogger("DAEWOO");

        public event TEvent<bool> Connected;
        /// <summary>
        /// IsReady
        /// </summary>
        public event TEvent M1Received;
        /// <summary>
        /// Changeover
        /// </summary>
        public event TEvent<string> M2Received;
        /// <summary>
        /// Start
        /// </summary>
        public event TEvent M3Received;
        /// <summary>
        /// Previous Process Check
        /// </summary>
        public event TEvent<bool> M4Received;

        public bool IsConnected { get; set; } = false;

        private SettingDialog SettingDialog;
        private ActiveSocket_1vs1 ActiveSocket;

        // ====================================================================================================

        public void Init()
        {
            if( ActiveSocket == null )
            {
                ActiveSocket = new ActiveSocket_1vs1( SV.Get().ServerIP, SV.Get().ServerPort );
                ActiveSocket.Connected += ActiveSocket_Connected;
                ActiveSocket.MessageReceived += ActiveSocket_MessageReceived;
                ActiveSocket.STX = ( (char)0x02 ).ToString();
                ActiveSocket.ETX = ( (char)0x03 ).ToString();
                ActiveSocket.Begin();
            }
        }

        public void Dispose()
        {
            if( ActiveSocket != null )
            {
                ActiveSocket.Connected -= ActiveSocket_Connected;
                ActiveSocket.MessageReceived -= ActiveSocket_MessageReceived;
                ActiveSocket.Dispose();
                ActiveSocket = null;
            }
        }

        // ====================================================================================================

        public void SendR1( bool standby, bool pcbExits )
        {
            var ready = standby && !pcbExits;
            var msg = ready ? "?OK" : "?NG";
            if (!ready)
            {
                if (pcbExits)
                {
                    msg += ",Product exists in reflow.";
                }
                else if (!standby)
                {
                    msg += ",Reflow is stabilizing.";
                }
            }
            ActiveSocket?.Send( msg );
            //DaewooElecLogger.Info($"[S] {msg}");
        }

        public void SendR2( bool ok, string errorCode = "" )
        {

            var msg = $"!{(ok ? "OK" : "NG")}";
            if (!ok)
            {
                msg += $",{errorCode}";
            }
            ActiveSocket?.Send( msg );
            //DaewooElecLogger.Info($"[S] {msg}");
        }

        public void SendR3( string barcode )
        {
            ActiveSocket?.Send( $"#{barcode}" );
            //DaewooElecLogger.Info($"[S] #{barcode}");
        }

        // ====================================================================================================

        // "준비 유무 확인 전송" 수신
        private void OnM1Received()
        {
            M1Received?.BeginInvoke( this, null, new AsyncCallback(M1ReceivedCallback), null);
        }
        private void M1ReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        // "설비P/G명 전송" 수신
        private void OnM2Received( string msg )
        {
            if( msg.StartsWith( "!" ) && !string.IsNullOrEmpty( msg.Substring( 1 ) ) )
            {
                M2Received?.BeginInvoke( this, msg.Substring( 1 ), new AsyncCallback(M2ReceivedCallback), null);
            }
        }
        private void M2ReceivedCallback(IAsyncResult ar)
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

        // "작업 시작 신호" 수신
        private void OnM3Received()
        {
            M3Received?.BeginInvoke( this, null, new AsyncCallback(M3ReceivedCallback), null);
        }
        private void M3ReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        // "이전 공정 체크" 수신
        private void OnM4Received( string msg )
        {
            M4Received?.BeginInvoke( this, CheckPreviousProcess( msg ), new AsyncCallback(M4ReceivedCallback), null);
        }
        private void M4ReceivedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<bool>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        // ====================================================================================================

        private void ActiveSocket_Connected( object s, bool connected )
        {
            IsConnected = connected;
            Connected?.BeginInvoke( this, connected, new AsyncCallback(ConnectedCallback), null);
        }
        private void ConnectedCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<bool>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void ActiveSocket_MessageReceived( object s, string msg )
        {
            if( string.IsNullOrEmpty( msg ) )
                return;

            //DaewooElecLogger.Info($"[R] {msg}");

            if ( msg.StartsWith( "?" ) )
            {
                switch( msg.ToUpper() )
                {
                    case "?":
                        OnM1Received();
                        break;
                }
            }
            else if (msg.StartsWith("!"))
            {
                switch (msg.ToUpper())
                {
                    case "!START":
                        OnM3Received();
                        break;

                    default:
                        OnM2Received(msg);
                        break;
                }
            }
            else if( msg.StartsWith( "#" ) )
            {
                OnM4Received( msg );
            }
        }

        private bool CheckPreviousProcess( string arrayResults )
        {
            if( string.IsNullOrEmpty( arrayResults ) )
                return false;

            return arrayResults.ToUpper().Any( x => x == 'Y' );
        }

        // ====================================================================================================

        public void SaveLog( string barcode, DateTime staTime, DateTime endTime, string jobFileName, string value )
        {
            try
            {
                if( !Directory.Exists( SV.Get().DirPath ) )
                {
                    Directory.CreateDirectory( SV.Get().DirPath );
                }
                var fileName = $"{barcode}_{DateTime.Now:ddHHmmssfff}.csv";
                var filePath = Path.Combine(SV.Get().DirPath, fileName);
                var header =
                    $"{barcode}," +                     // 바코드 번호
                    $"1," +                             // 스캔포트 - 고정
                    $"{staTime:yyyyMMddHHmmss}," +      // 작업시작일시
                    $"{endTime:yyyyMMddHHmmss}," +      // 작업종료일시
                    $"{jobFileName}," +                 // 설정파일명
                    $"{SV.Get().EQID}," +               // 설비코드
                    $"Y";                               // 결과값(전체) - 고정
                var subHead = $"#01," +         // Array 번호 - 고정
                            $"," +              // 검사구분
                            $"Y,";              // 결과값 - 고정

                var maxNo = 30;
                var split = value.Split(',').ToList();
                var loopNo = split.Count / maxNo;
                var remain = split.Count % maxNo;
                var result = new List<string>();

                if( split.Count > maxNo )
                {
                    for( int i = 0; i < loopNo; i++ )
                    {
                        result.Add( split.Take( maxNo ).Aggregate( ( a, b ) => $"{a},{b}" ) );
                        split.RemoveRange( 0, maxNo );
                    }
                }
                result.Add( split.Aggregate( ( a, b ) => $"{a},{b}" ) );

                using( var fs = new FileStream( fileName, FileMode.Create, FileAccess.Write, FileShare.ReadWrite ) )
                {
                    using( var sw = new StreamWriter( fs, Encoding.UTF8 ) )
                    {
                        sw.WriteLine( header );
                        for( int i = 0; i < result?.Count; i++ )
                        {
                            sw.WriteLine( subHead + $"{result[i]}" );
                        }
                    }
                }

                File.Move( fileName, filePath );
            }
            catch( Exception ex )
            {
                //DaewooElecLogger.Error(ex);
            }
        }

        public void ShowSettingDialog()
        {
            SettingDialog = new SettingDialog();
            SettingDialog.ShowDialog();

            Dispose();
            Init();
        }
    }
}
