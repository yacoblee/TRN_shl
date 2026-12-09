using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmTCP.Standard;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Windows.Forms;
using System.Runtime.Remoting.Messaging;

namespace SEMThailand
{
    public partial class MES
    {
        //public static readonly NLogger<MES> SemtMesLogger = NLogger<MES>.GetLogger("SEMT\\MES");

        public event TEvent<string> RecipeLoad;
        public event TEvent<bool> BarcodePass;
        public event TEvent<string> TerminalMessageShow;
        public event TEvent<string> Notice;
        public event TEvent<bool> MESModeChanged;

        public string RecipeSaveDirPath { get; set; } = @".\Job";

        private PassiveSocket_1vs1 socket;
        private Dictionary<string, TimerREPORT_PV_PARAMETER> timerListReportPvParameter = new Dictionary<string, TimerREPORT_PV_PARAMETER>();
        private const char STX = (char)0x02;
        private const char ETX = (char)0x03;

        private Control sync;
        private IRF reflow;
        private int height;

        public MES( Control sync, IRF reflow, int height )
        {
            this.sync = sync;
            this.reflow = reflow;
            this.height = height;

            SV.Get().IPADDRESS = SocketReference.GetLocalIPAddress( SV.Get().NET_NAME );

            SVIDS.Get();
            ECIDS.Get();
            ALIDS.Get();

            SubscribeSvEvents();
            SubscribeReflowEvents();
            InitializeUI();
        }

        public void Dispose()
        {
            DisposeUI();
            OnNotice( "[MES] Socket : [End]" );
            DisposeSocket();
            UnsubscribeReflowEvents();
            UnsubscribeSvEvents();

            ALIDS.Set();
            ECIDS.Set();
            SVIDS.Set();

            OnNotice( "[MES] END" );
        }

        public void Initialize( string userid, string recipeid, bool alarmed, bool pcbExists, REFLOW_MODE reflowmode )
        {
            OnNotice( "[MES] BEGIN" );

            PV.Get().RECIPEID = recipeid;
            PV.Get().USERID = userid;

            SetONLINESTATE( PV.ONLINE_STATE.ONLINE );
            SetEESMode( SV.EES.OFFLINE );

            PV.Get().IsAlarmed = alarmed;
            PV.Get().IsPcbExists = pcbExists;
            PV.Get().ReflowMode = reflowmode;
            SetEQUIPMENTSTATE( PV.EQST.IDLE );

            if( SV.Get().UseMES )
            {
                OnNotice( "[MES] Socket : [Begin]" );
                InitializeSocket();
                OnMESModeChanged( true );
            }
            else
            {
                OnNotice( "[MES] Socket : [End]" );
                DisposeSocket();
                OnMESModeChanged( false );
            }
        }

        private void UnsubscribeSvEvents()
        {

        }

        private void SubscribeSvEvents()
        {

        }

        #region Socket

        private void DisposeSocket()
        {
            if( socket != null )
            {
                socket.Dispose();
                socket.Connected -= Socket_Connected;
                socket.MessageReceived -= Socket_MessageReceived;
                socket = null;
            }
        }

        private void InitializeSocket()
        {
            if( socket == null )
            {
                socket = new PassiveSocket_1vs1( SV.Get().PORT );
                socket.STX = STX.ToString();
                socket.ETX = ETX.ToString();
                socket.Connected += Socket_Connected;
                socket.MessageReceived += Socket_MessageReceived;
                socket.Begin();
            }
        }

        private void Socket_Connected( object s, bool connected )
        {
            try
            {
                OnNotice( $"[MES] COM {( connected ? "Connected" : "Disconnected" )}" );
                SetEESMode( connected ? SV.EES.RMS : SV.EES.OFFLINE );
                UpdateUI_NETSTATE( connected );
                SetONLINESTATE( PV.ONLINE_STATE.ONLINE );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error(ex);
            }
        }

        private void Socket_MessageReceived( object s, string msg )
        {
            if( string.IsNullOrEmpty( msg ) )
                return;
            Socket_DataReceived( msg );
        }

        private async void Socket_DataReceived( string msg )
        {
            await Task.Factory.StartNew( () =>
            {
                try
                {
                    var msgWithoutStxEtx = msg;

                    var messagename = msgWithoutStxEtx.Substring("<messagename>", "</messagename>");
                    switch( messagename )
                    {
                        case "REQUEST_LINK_TEST":
                            ReceiveREQUEST_LINK_TEST( msgWithoutStxEtx );
                            break;
                        case "REQUEST_ALARM_LIST":
                            ReceiveREQUEST_ALARM_LIST( msgWithoutStxEtx );
                            break;
                        case "REQUEST_PARAMETER_NAME_LIST":
                            ReceiveREQUEST_PARAMETER_NAME_LIST( msgWithoutStxEtx );
                            break;
                        case "REQUEST_PV_PARAMETER":
                            ReceiveREQUEST_PV_PARAMETER( msgWithoutStxEtx );
                            break;
                        case "SET_PV_PARAMETER":
                            ReceiveSET_PV_PARAMETER( msgWithoutStxEtx );
                            break;
                        case "REQUEST_EC_NAME_LIST":
                            ReceiveREQUEST_EC_NAME_LIST( msgWithoutStxEtx );
                            break;
                        case "REQUEST_EC_PARAMETER":
                            ReceiveREQUEST_EC_PARAMETER( msgWithoutStxEtx );
                            break;
                        case "REQUEST_RECIPE_LIST":
                            ReceiveREQUEST_RECIPE_LIST( msgWithoutStxEtx );
                            break;
                        case "REQUEST_RECIPE_BODY":
                            ReceiveREQUEST_RECIPE_BODY( msgWithoutStxEtx );
                            break;
                        case "REQUEST_LOAD_RECIPE":
                            ReceiveREQUEST_LOAD_RECIPE( msgWithoutStxEtx );
                            break;
                        case "REQUEST_UPLOAD_RECIPE":
                            ReceiveREQUEST_UPLOAD_RECIPE( msgWithoutStxEtx );
                            break;
                        case "REQUEST_DOWNLOAD_RECIPE":
                            ReceiveREQUEST_DOWNLOAD_RECIPE( msgWithoutStxEtx );
                            break;
                        case "TERMINAL_MESSAGE_SEND":
                            ReceiveTERMINAL_MESSAGE_SEND( msgWithoutStxEtx );
                            break;
                        case "SEND_START_PCB":
                            ReceiveSEND_START_PCB( msgWithoutStxEtx );
                            break;
                        case "SEND_END_PCB":
                            ReceiveSEND_END_PCB( msgWithoutStxEtx );
                            break;
                        case "REQUEST_SET_TIME":
                            ReceiveREQUEST_SET_TIME( msgWithoutStxEtx );
                            break;
                        case "SEND_EQUIPMENT_STATE_DISPLAY":
                            ReceiveSEND_EQUIPMENT_STATE_DISPLAY( msgWithoutStxEtx );
                            break;
                    }
                }
                catch( Exception ex )
                {
                    //SemtMesLogger.Error( ex );
                    MessageBox.Show( $"{ex.Message}\r\n{ex.StackTrace}", "TSM Reflow", MessageBoxButtons.OK, MessageBoxIcon.Error );
                }
            } );
        }

        #endregion

        #region Action

        private void SetPCBID( string barcode )
        {
            UpdateUI_PCBID( barcode );
        }

        private void SetUSERID( string userid )
        {
            PV.Get().USERID = userid;
            PV.Set();

            //SemtMesLogger.Info1("SET", $"USERID = {userid}");

            SendREPORT_USER_CHANGE();
        }

        private void SetONLINESTATE( PV.ONLINE_STATE olst )
        {
            PV.Get().ONLINESTATE = olst;
            PV.Set();
            //SemtMesLogger.Info1( "SET", $"ONLINESTATE = {olst}" );

            SendREPORT_ONLINE_STATE();
        }

        private void SetEQUIPMENTSTATE( PV.EQST eqst )
        {
            if( PV.Get().EQUIPMENTSTATE != eqst )
            {
                PV.Get().PREEQUIPMENTSTATE = PV.Get().EQUIPMENTSTATE;
                PV.Get().EQUIPMENTSTATE = eqst;
                PV.Set();
                //SemtMesLogger.Info1( "SET", $"Pre-equipment State = {PV.Get().PREEQUIPMENTSTATE}, Equipment State = {eqst}" );

                SendREPORT_EQUIPMENT_STATE();
            }
            UpdateUI_EQUIPMENTSTATE();
        }

        public void SetProductionType( SV.PRODTYPE type )
        {
            SV.Get().PRODUCTIONTYPE = type;
            SV.Set();
            //SemtMesLogger.Info1( "SET", $"Production Type = {type}" );

            UpdateUI_PRODUCTIONTYPE( type );
        }

        public void SetEESMode( SV.EES eesMode )
        {
            SV.Get().EESMODE = eesMode;
            SV.Set();
            //SemtMesLogger.Info1( "SET", $"EES Mode = {eesMode}" );

            SendREPORT_RMS_MODE();
            UpdateUI_EESMODE( eesMode );
        }

        //private void SetPCBINFO( string productid, string lotname )
        //{
        //    PV.Get().PCBINFOS.Enqueue( new PCBINFO( productid, lotname ) );
        //    PV.Set();

        //    UpdateUI_PRODUCTID( productid );
        //    UpdateUI_LOTNAME( lotname );
        //}

        private void SetPRODUCTID()
        {
            //SemtMesLogger.Info1( "SET", $"PRODUCTID = {PV.Get().PRODUCTID}" );
            UpdateUI_PRODUCTID( PV.Get().PRODUCTID );
        }

        private void SetLOTNAME()
        {
            //SemtMesLogger.Info1( "SET", $"LOTNAME = {PV.Get().LOTNAME}" );
            UpdateUI_LOTNAME( PV.Get().LOTNAME );
        }

        #endregion

        private List<SVID> GetSvValueList( List<string> svNameList )
        {
            if( SVIDS.Get()?.SVIDs == null || svNameList == null )
                return null;

            var svidList = new List<SVID>();
            foreach( var name in svNameList )
            {
                if( SVIDS.Get().SVIDs.ContainsKey( name ) )
                {
                    svidList.Add( SVIDS.Get().SVIDs[name] );
                }
            }

            return svidList;
        }

        private List<ECID> GetEcValueList( List<string> ecNameList )
        {
            if( ecNameList == null || ECIDS.Get()?.ECIDs == null )
                return null;

            var ecValueList = new List<ECID>();
            foreach( var name in ecNameList )
            {
                if( ECIDS.Get().ECIDs.ContainsKey( name ) )
                {
                    ecValueList.Add( ECIDS.Get().ECIDs[name] );
                }
            }

            return ecValueList;
        }

        private List<MESSAGE.A> GetAlarmList()
        {
            var list = new List<MESSAGE.A>();

            return list;
        }

        private List<string> GetRecipeNameList()
        {
            var filePaths = System.IO.Directory.GetFiles( RecipeSaveDirPath );
            var recipeNameList = new List<string>();

            for( int i = 0; i < filePaths.Length; i++ )
            {
                recipeNameList.Add( System.IO.Path.GetFileNameWithoutExtension( filePaths[i] ) );
            }

            return recipeNameList;
        }

        private MESSAGE.RecipeBodyList GetRecipeBodyList( string recipeid )
        {
            RECIPE.Load( GetFilePath( recipeid ) );
            return RECIPE.Get().GetRecipeBodyList();
        }

        private void OnRecipeLoad( string recipeid )
        {
            OnNotice( $"[MES] Recipe Load : [{recipeid}]" );
            try
            {
                RecipeLoad?.BeginInvoke( this, recipeid, new AsyncCallback(RecipeLoadCallback), null);
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
            }
        }
        private void RecipeLoadCallback(IAsyncResult ar)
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

        private void OnRecipeUpload( string recipeid )
        {
            OnNotice( $"[MES] Recipe Upload : [{recipeid}]" );
            try
            {
                var filepath = GetFilePath( recipeid );
                if( System.IO.File.Exists( filepath ) )
                {
                    RECIPE.Load( GetFilePath( recipeid ) );
                }
                else
                {
                    RECIPE.Load( GetFilePath( PV.Get().RECIPEID ) );
                }
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
            }
        }

        private void OnRecipeDownload( string recipeid, string recipeparametername, string recipeparametervalue )
        {
            OnNotice( $"[MES] Recipe Download : [{recipeid}]" );
            try
            {
                RECIPE.Get().SetRecipeValues( recipeparametername, recipeparametervalue );
                RECIPE.Save( GetFilePath( recipeid ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
            }
        }

        private void OnHostMessageShow( string hostmessage )
        {
            OnNotice( $"[MES] Host Message Show : [{hostmessage}]" );
            try
            {
                TerminalMessageShow?.Invoke( this, hostmessage );
                //terminalMessageLog?.Info( hostmessage );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
            }
        }

        private bool OnSystemTimeSet( string settime )
        {
            OnNotice( $"[MES] System Time Set : [{settime}]" );
            try
            {
                var time = DateTime.ParseExact( settime, "yyyyMMddHHmmssfff", CultureInfo.InvariantCulture );
                return WINDOW_SYSTEM_TIME.SetSystemDateTime( time );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                return false;
            }
        }

        private string GetFilePath( string recipeid )
        {
            return System.IO.Path.Combine( RecipeSaveDirPath, $"{recipeid}.tsm" );
        }

        private void TimerReportPvParameter_Elapsed( object sender, System.Timers.ElapsedEventArgs e )
        {
            var timer = sender as TimerREPORT_PV_PARAMETER;
            SendREPORT_PV_PARAMETER( timer.PvNameList, 0, "" );
        }

        private void OnNotice( string message )
        {
            try
            {
                //SemtMesLogger.Info( $"[NOTICE] {message}" );
                Notice?.Invoke( this, message );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
            }
        }

        private void OnBarcodePass( bool pass )
        {
            try
            {
                OnNotice( $"[MES] Barcode Pass : [{( pass ? "OK" : "NG" )}]" );
                BarcodePass?.Invoke( this, pass );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
            }
        }

        private void OnMESModeChanged( bool use )
        {
            try
            {
                OnNotice( $"[MES] MES MODE : [{( use ? "Enable" : "Disable" )}]" );
                MESModeChanged?.Invoke( this, use );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
            }
        }
    }
}
