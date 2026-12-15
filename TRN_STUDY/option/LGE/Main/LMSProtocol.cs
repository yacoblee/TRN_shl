using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using TsmReference;
using TsmTCP.Standard;
using System.Runtime.Remoting.Messaging;

namespace LGE
{
    public class LMSProtocol
    {
        enum REPLY_TYPE
        {
            LMS,
            MC
        }

        enum REFLOW_STATUS
        {
            ERROR,
            INTERLOCK,
            RUN,
            IDLE,
        }

        //private readonly NLogger<LMSProtocol> LgeLmsLogger = NLogger<LMSProtocol>.GetLogger( "LGE\\LMS" );

        public ToolStripLabel uiMesState;
        public ToolStripLabel uiInterlocking;
        public ToolStripLabel uiAutoChanging;

        public event TEvent<string> ChangeRecipe;
        public event TEvent<bool> SwitchInterlock;
        public event TEvent<string> PopupMessage;
        public event TEvent<string> Notice;

        protected virtual void OnNotice( string notice )
        {
            if( string.IsNullOrEmpty( notice ) )
                return;

            Notice?.BeginInvoke( this, notice, new AsyncCallback(NoticeCallback), null);
        }
        private void NoticeCallback(IAsyncResult ar)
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
        protected virtual void OnChangeRecipe( string recipe )
        {
            uiAutoChanging.Visible = IsJobChangeAutomatically = true;
            ChangeRecipe?.BeginInvoke( this, recipe, new AsyncCallback(ChangeRecipeCallback), null);
        }
        private void ChangeRecipeCallback(IAsyncResult ar)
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

        IRF mmi;

        ActiveSocket_1vs1 socket;

        System.Timers.Timer TimeoutTimer;
        System.Timers.Timer AliveTimer;

        bool IsConnected;
        bool IsSocketCommError;
        bool IsPlcCommError;
        bool IsReflowAlarm;
        bool IsPcbExist;
        bool IsReflowReady;
        bool IsInterlocking;
        bool IsJobChangeAutomatically;
        REFLOW_MODE ReflowMode = REFLOW_MODE.NONE;
        REFLOW_STATUS ReflowStatus = REFLOW_STATUS.IDLE;

        string JobDirPath { get; set; }
        string RecipeOld { get; set; }
        string _recipeNew;
        string RecipeNew
        {
            get => _recipeNew;
            set
            {
                if( RecipeOld != _recipeNew )
                {
                    RecipeOld = _recipeNew;
                    _recipeNew = value;
                }
            }
        }



        public LMSProtocol( IRF evts, string jobDirPath )
        {
            InitUI();

            mmi = evts;
            JobDirPath = jobDirPath;
        }

        public void Init()
        {
            SubscribeEvents();
            Start();
        }

        public void Dispose()
        {
            Stop();
            UnsubscribeEvents();
            DisposeUI();
        }

        public void Start()
        {
            InitTimers();
            InitSocket();
        }

        public void Stop()
        {
            DisposeTimers();
            DisposeSocket();
        }

        public void Restart()
        {
            Stop();
            Start();
        }

        public void SetJobDirPath( string jobDirPath )
        {
            JobDirPath = jobDirPath;
        }

        public void SetPlcCommError( bool error )
        {
            IsPlcCommError = error;
        }

        #region UI

        private void InitUI()
        {
            if( uiMesState == null )
            {
                uiMesState = new ToolStripLabel( "LMS" )
                {
                    ForeColor = Color.White,
                    BackColor = Color.Pink,
                    Alignment = ToolStripItemAlignment.Right,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font( "Malgun Gothic", 12f, FontStyle.Bold ),
                    Margin = new Padding( 0, 1, 0, 1 ),
                    Padding = new Padding( 0 ),
                };
                uiMesState.Click += uiMesState_Click;
            }
            if( uiInterlocking == null )
            {
                uiInterlocking = new ToolStripLabel( "INTERLOCKING" )
                {
                    ForeColor = Color.White,
                    BackColor = Color.DarkRed,
                    Alignment = ToolStripItemAlignment.Left,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font( "malgun gothic", 12f, FontStyle.Bold ),
                    Margin = new Padding( 0, 1, 0, 1 ),
                    Visible = false,
                };
            }
            if( uiAutoChanging == null )
            {
                uiAutoChanging = new ToolStripLabel( "AUTO CHANGING" )
                {
                    ForeColor = Color.White,
                    BackColor = Color.DarkRed,
                    Alignment = ToolStripItemAlignment.Left,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font( "malgun gothic", 12f, FontStyle.Bold ),
                    Margin = new Padding( 0, 1, 0, 1 ),
                    Visible = false,
                };
            }
        }
        private void DisposeUI()
        {
            if( uiMesState != null )
            {
                uiMesState.Click -= uiMesState_Click;
                uiMesState.Dispose();
                uiMesState = null;
            }
            if( uiInterlocking != null )
            {
                uiInterlocking.Dispose();
                uiInterlocking = null;
            }
            if( uiAutoChanging != null )
            {
                uiAutoChanging.Dispose();
                uiAutoChanging = null;
            }
        }
        private void uiMesState_Click( object sender, EventArgs e )
        {
            var result = new SettingDialog().ShowDialog();
            if( result == DialogResult.OK )
            {
                Restart();
            }
        }

        #endregion

        #region MMI Events

        private void UnsubscribeEvents()
        {
            mmi.PcbExists -= Mmi_EQ_PCBExists;
            mmi.RunModeChanged -= Mmi_EQ_ModeChanged;
            mmi.StandbyChanged -= Mmi_EQ_StandbyChanged;
            mmi.AlarmedChanged -= Mmi_EQ_AlarmedChanged;

            mmi.JobFileSelected -= Mmi_RCP_Selected;
            mmi.JobFileCreated -= Mmi_RCP_Created;
        }
        private void SubscribeEvents()
        {
            mmi.PcbExists += Mmi_EQ_PCBExists;
            mmi.RunModeChanged += Mmi_EQ_ModeChanged;
            mmi.StandbyChanged += Mmi_EQ_StandbyChanged;
            mmi.AlarmedChanged += Mmi_EQ_AlarmedChanged;

            mmi.JobFileSelected += Mmi_RCP_Selected;
            mmi.JobFileCreated += Mmi_RCP_Created;
        }

        private void Mmi_EQ_AlarmedChanged( object s, bool alarmed )
        {
            IsReflowAlarm = alarmed;
            UpdateReflowStatus();
        }
        private void Mmi_EQ_StandbyChanged( object s, bool reflowReady )
        {
            IsReflowReady = reflowReady;
            UpdateReflowStatus();
        }
        private void Mmi_EQ_ModeChanged( object s, REFLOW_MODE runningMode )
        {
            ReflowMode = runningMode;
            UpdateReflowStatus();
        }
        private void Mmi_EQ_PCBExists( object s, bool exist )
        {
            IsPcbExist = exist;
            UpdateReflowStatus();
        }
        private void Mmi_RCP_Created( object s, string filePath )
        {
            RecipeNew = System.IO.Path.GetFileNameWithoutExtension(filePath);
        }
        private void Mmi_RCP_Selected( object s, string filePath)
        {
            var job = System.IO.Path.GetFileNameWithoutExtension(filePath);
            RecipeNew = job;

            ReplyChangedRecipe( true, IsJobChangeAutomatically );

            uiAutoChanging.Visible = IsJobChangeAutomatically = false;
        }

        #endregion

        #region Timers

        private void InitTimers()
        {
            if( AliveTimer == null )
            {
                AliveTimer = new System.Timers.Timer( SVAL.Get().AliveInterval );
                AliveTimer.AutoReset = true;
                AliveTimer.Elapsed += AliveTimer_Elapsed;
            }
            if( TimeoutTimer == null )
            {
                TimeoutTimer = new System.Timers.Timer( SVAL.Get().TimeoutInterval );
                TimeoutTimer.AutoReset = false;
                TimeoutTimer.Elapsed += TimeoutTimer_Elapsed;
            }
        }
        private void DisposeTimers()
        {
            if( TimeoutTimer != null )
            {
                TimeoutTimer.Stop();
                TimeoutTimer.Elapsed -= TimeoutTimer_Elapsed;
                TimeoutTimer.Dispose();
                TimeoutTimer = null;
            }
            if( AliveTimer != null )
            {
                AliveTimer.Stop();
                AliveTimer.Elapsed -= AliveTimer_Elapsed;
                AliveTimer.Dispose();
                AliveTimer = null;
            }
        }
        private void AliveTimer_Elapsed( object sender, System.Timers.ElapsedEventArgs e )
        {
            SendHeartbeat();
            TimeoutTimer?.Start();
        }
        private void TimeoutTimer_Elapsed( object sender, System.Timers.ElapsedEventArgs e )
        {
            IsSocketCommError = true;
        }

        #endregion

        #region Socket

        private void InitSocket()
        {
            if( socket == null )
            {
                socket = new ActiveSocket_1vs1( Encoding.GetEncoding( "iso-8859-1" ), SVAL.Get().IP, SVAL.Get().PORT );
                socket.STX = ((char)0x02).ToString();
                socket.ETX = ((char)0x03).ToString();
                socket.Connected += Socket_Connected;
                socket.MessageReceived += Socket_MessageReceived;
                socket.Begin();
            }
        }
        private void DisposeSocket()
        {
            if( socket != null )
            {
                socket.Dispose();
                socket = null;
            }
        }
        private void Socket_Connected( object s, bool connected )
        {
            //LgeLmsLogger.Info( "[IsConnected] " + connected );
            IsConnected = connected;
            uiMesState.BackColor = connected ? Color.Lime : Color.Pink;
        }
        private void Socket_MessageReceived( object s, string msg )
        {
            IsSocketCommError = false;
            TimeoutTimer?.Stop();

            //LgeLmsLogger.Info( "[Received] " + msg );
            ParseMessage( msg );
        }

        #endregion

        #region Messages

        private void ParseMessage( string msg )
        {
            try
            {
                var split = msg.Split( ',' );
                if( split == null || split.Length < 1 || string.IsNullOrEmpty( split[0] ) )
                    return;

                var line = split.ToList().Where( x => x.Trim().ToUpper().StartsWith( "LINE" ) ).ToList()[0].Replace( "LINE=", "" );
                var lane = split.Where( x => x.Trim().ToUpper().StartsWith( "LANE" ) ).ToList()[0].Replace( "LANE=", "" );
                var workface = split.Where( x => x.Trim().ToUpper().StartsWith( "WORKFACE" ) ).ToList()[0].Replace( "WORKFACE=", "" );

                if( line != SVAL.Get().Line )
                {
                    //LgeLmsLogger.Info( "[MSG ERROR] line is wrong." );
                    return;
                }
                if( lane != SVAL.Get().Lane )
                {
                    //LgeLmsLogger.Info( "[MSG ERROR] lane is wrong." );
                    return;
                }
                if( workface != SVAL.Get().Workface )
                {
                    //LgeLmsLogger.Info( "[MSG ERROR] workface is wrong." );
                    return;
                }

                var send = split[0].Replace( "SEND=", "" ).Replace( "REPLY=", "" ).ToUpper();
                var requestno = split[1].Replace( "REQUESTNO=", "" );

                switch( send )
                {
                    case "EQPSTATUS":
                        ReplyEqpstatus( requestno, ReflowStatus, REPLY_TYPE.LMS );
                        break;

                    case "RECIPEALL":
                        ExeRecipeAll( requestno );
                        break;

                    case "RECIPE":
                        ExecuteRecipeCheck( requestno, split[2].Replace( "RECIPE=", "" ) );
                        break;

                    case "SWITCHRECIPE":
                        ExecuteSwitchRecipe( requestno, split[2].Replace( "RECIPE=", "" ) );
                        break;

                    case "INTERLOCK":
                        ExecuteInterlock( requestno, split[2].Replace( "TYPE=", "" ), split[3].Replace( "DESC=", "" ) );
                        break;

                    case "RELEASE":
                        ExecuteRelease( requestno );
                        break;

                    case "HEATBEAT":
                        if( split[0].StartsWith( "SEND" ) )
                        {
                            ReplyHeartbeat();
                        }
                        break;

                    default:
                        //LgeLmsLogger.Info( "[MSG ERROR]" );
                        break;
                }
            }
            catch( Exception ex )
            {
                //LgeLmsLogger.Error( ex );
            }
        }
        private void ReplyEqpstatus( string requestno, REFLOW_STATUS status, REPLY_TYPE type )
        {
            var msg = new Messages.ReplyEqpStatus( requestno, status.ToString(), type.ToString() ).Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }
        private void ReplyRecipeAll( string requestno, bool result, string recipe )
        {
            var msg = new Messages.ReplyRecipeAll( requestno, result, recipe ).Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }
        private void ReplyRecipe( string requestno, bool result, string recipe )
        {
            var msg = new Messages.ReplyRecipe( requestno, result, recipe ).Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }
        private void ReplySwitchRecipe( string requestno, bool result, string recipe )
        {
            var msg = new Messages.ReplySwitchRecipe( requestno, result, recipe ).Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }
        private void ReplyChangedRecipe( bool result, bool auto )
        {
            var msg = new Messages.ReplyChangedRecipe( GetRequestNo(), result, RecipeOld, RecipeNew, auto ).Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }
        private void ReplyInterlock( string requestno, string type, bool result, string ngdesc = "" )
        {
            var msg = new Messages.ReplyInterlock( requestno, type, result, ngdesc ).Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }
        private void ReplyRelease( string requestno, bool result, string ngdesc = "" )
        {
            var msg = new Messages.ReplyRelease( requestno, result, ngdesc ).Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }
        private void ReplyHeartbeat()
        {
            var msg = new Messages.ReplyHeartbeat().Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }

        private void SendEqpStatus()
        {
            ReplyEqpstatus( DateTime.Now.ToString( "yyyyMMddHHmmss" ), ReflowStatus, REPLY_TYPE.MC );
        }
        private void SendHeartbeat()
        {
            var msg = new Messages.SendHeartbeat().Get();
            socket?.Send( msg );
            //LgeLmsLogger.Info( $"[Sent] {msg}" );
        }

        private void ExeRecipeAll( string requestno )
        {
            var filepath = CreateRecipeListFile( requestno );
            var result = File.Exists( filepath );
            var recipe = filepath;
            if( !result )
            {
                recipe = "Machine has not the recipe files.";
            }

            ReplyRecipeAll( requestno, result, recipe );
        }
        private void ExecuteRecipeCheck( string requestno, string recipe )
        {
            var filepath = Path.Combine( JobDirPath, recipe );
            var result = File.Exists( filepath );
            if( !result )
            {
                recipe = "The recipe file is not exist.";
            }

            ReplyRecipe( requestno, result, recipe );
        }
        private void ExecuteSwitchRecipe( string requestno, string recipe )
        {
            var filepath = Path.Combine( JobDirPath, recipe );
            var result = false;
            if( IsPcbExist )
            {
                result = false;
                recipe = "PCB is still in the machine.";
            }
            else if( IsPlcCommError )
            {
                result = false;
                recipe = "The communication error of PLC in the reflow has occurred.";
            }
            else if( !File.Exists( filepath ) )
            {
                result = false;
                recipe = "The recipe file is not exist.";
            }
            else
            {
                result = true;
                OnChangeRecipe( recipe );
            }

            ReplySwitchRecipe( requestno, result, recipe );
        }
        private void ExecuteInterlock( string requestno, string type, string desc )
        {
            SwitchInterlock?.Invoke( this, true );
            PopupMessage?.Invoke( this, desc );

            uiInterlocking.Visible = true;

            if( IsPlcCommError )
            {
                ReplyInterlock( requestno, type, false, "The communication error of PLC in the reflow has occurred." );
            }
            else
            {
                ReplyInterlock( requestno, type, true );
            }
        }
        private void ExecuteRelease( string requestno )
        {
            SwitchInterlock?.Invoke( this, false );

            uiInterlocking.Visible = false;

            if( IsPlcCommError )
            {
                ReplyRelease( requestno, false, "The communication error of PLC in the reflow has occurred." );
            }
            else
            {
                ReplyRelease( requestno, true );
            }
        }

        #endregion

        private string CreateRecipeListFile( string requestno )
        {
            // REQUESTNO(16자리) + RECIPE(6자리) = (총 22자리)
            var line = new StringBuilder();
            line.AppendLine( "No,Recipe,Line,Lane,Workface,Created_date,Lastupdate_date" );

            if( !Directory.Exists( JobDirPath ) )
                Directory.CreateDirectory( JobDirPath );

            var filePaths = Directory.GetFiles( JobDirPath );
            for( int i = 0; i < filePaths?.Length; i++ )
            {
                var fileName = Path.GetFileNameWithoutExtension( filePaths[i] );
                line.AppendLine( $"{i + 1},{fileName},{SVAL.Get().Line},{SVAL.Get().Lane},{SVAL.Get().Workface},{GetCreatedDate( filePaths[i] )},{GetLastUpdateDate( filePaths[i] )}" );
            }

            var file = Path.Combine( SVAL.Get().RecipeDirPath, requestno + "RECIPE" );

            TFile.Overwrite( Encoding.UTF8, file, line.ToString() );

            return file;
        }
        private string GetCreatedDate( string path )
        {
            var time = File.GetCreationTime( path );

            return time.ToString( "yyyy-MM-dd tt hh:mm:ss" );
        }
        private string GetLastUpdateDate( string path )
        {
            var time = File.GetLastWriteTime( path );

            return time.ToString( "yyyy-MM-dd tt hh:mm:ss" );
        }
        private string GetRequestNo()
        {
            return DateTime.Now.ToString( "yyyyMMddHHmmss" );
        }

        private void UpdateReflowStatus()
        {
            REFLOW_STATUS reflowStatus = REFLOW_STATUS.IDLE;
            if( IsReflowAlarm )
            {
                ReflowStatus = REFLOW_STATUS.ERROR;
            }
            else if( IsInterlocking )
            {
                ReflowStatus = REFLOW_STATUS.INTERLOCK;
            }
            else if( IsReflowReady && IsPcbExist )
            {
                ReflowStatus = REFLOW_STATUS.RUN;
            }
            else
            {
                ReflowStatus = REFLOW_STATUS.IDLE;
            }

            if( ReflowStatus != reflowStatus )
            {
                ReflowStatus = reflowStatus;
                ReplyEqpstatus( GetRequestNo(), ReflowStatus, REPLY_TYPE.MC );
            }
        }

    }
}
