using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using TsmReference;

namespace HanwhaTechwin
{
    public class Protocol : IDisposable
    {
        //private readonly NLogger<Protocol> HanwhaTechwinLogger = NLogger<Protocol>.GetLogger(@"MMI\T-PnP");

        bool _disposed = false;

        System.Threading.Timer _IDLEFileReadTimer;

        IDLE _IDLE;
        STATE _STATE;
        EVENT _EVENT;

        IRF _MMI;
        IPV PV;

        public event TEvent StopIdleMode;
        public event TEvent StartIdleMode;
        public event TEvent<int> IdleTimeChanged;

        public Protocol(IRF mmi, IPV pv)
        {
            //HanwhaTechwinLogger.Info( "PROGRAM START." );

            _MMI = mmi;
            PV = pv;
            
            _STATE = new STATE();

            _STATE.TmpSV = new float[_MMI.CountTmp].ToList();
            for(int i = 0; i < _STATE.TmpSV?.Count && i < PV.TmpSv?.Length; i++)
            {
                _STATE.TmpSV[i] = PV.TmpSv[i];
            }
            _STATE.TmpPV = new float[_MMI.CountTmp].ToList();
            for (int i = 0; i < _STATE.TmpPV?.Count && i < PV.TmpPv?.Length; i++)
            {
                _STATE.TmpPV[i] = PV.TmpPv[i];
            }

            _STATE.BmsSV = new float[_MMI.CountBms].ToList();
            for (int i = 0; i < _STATE.BmsSV?.Count && i < PV.BmsSv?.Length; i++)
            {
                _STATE.BmsSV[i] = PV.BmsSv[i];
            }
            _STATE.BmsPV = new float[_MMI.CountBms].ToList();
            for (int i = 0; i < _STATE.BmsPV?.Count && i < PV.BmsPv?.Length; i++)
            {
                _STATE.BmsPV[i] = PV.BmsPv[i];
            }

            _STATE.CvwSV = new float[_MMI.CountCvw].ToList();
            for (int i = 0; i < _STATE.CvwSV?.Count && i < PV.CvwSvs?.Length; i++)
            {
                _STATE.CvwSV[i] = (float)PV.CvwSvs[i];
            }
            _STATE.CvwPV = new float[_MMI.CountCvw].ToList();
            for (int i = 0; i < _STATE.CvwPV?.Count && i < PV.CvwPvs?.Length; i++)
            {
                _STATE.CvwPV[i] = (float)PV.CvwPvs[i];
            }

            _STATE.CvsSV = new float[_MMI.CountCvs].ToList();
            for (int i = 0; i < _STATE.CvsSV?.Count && i < PV.CvsSvConverted?.Length; i++)
            {
                _STATE.CvsSV[i] = PV.CvsSvConverted[i];
            }
            _STATE.CvsPV = new float[_MMI.CountCvs].ToList();
            for (int i = 0; i < _STATE.CvsPV?.Count && i < PV.CvsPvConverted?.Length; i++)
            {
                _STATE.CvsPV[i] = PV.CvsPvConverted[i];
            }

            _STATE.AirType = PV.AirMode;
            _STATE.BmsName = PV.BmsNames;
            _STATE.BmsUnit = PV.BmsUnit;
            _STATE.CvsName = PV.CvsNames;
            _STATE.CvsUnit = PV.CvsUnit;
            _STATE.CvwName = PV.CvwNames;
            _STATE.UserID = PV.LoginId;
            _STATE.UserLv = PV.LoginLv == LOGIN_LV.MANAGER ? "Manager" : PV.LoginLv == LOGIN_LV.OPERATOR ? "Operator" : "Operator_Ex";
            _STATE.JobName = PV.JobNameNoExt;
            _STATE.Barcode = PV.NewBarcode;
            _STATE.EqMode = 
                (int)PV.ReflowMode == 1 ? "Auto" :
                (int)PV.ReflowMode == 2 ? "Manual" :
                (int)PV.ReflowMode == 3 ? "Auto Stop" :
                (int)PV.ReflowMode == 4 ? "Stop" :
                (int)PV.ReflowMode == 5 ? "Bypass" :
                "Clean";
            _STATE.CurPower = PV.CurPower;
            _STATE.AccPower = PV.AccPower;
            _STATE.CurFlow = PV.CurFlow;
            _STATE.AccFlow = PV.AccFlow;
            _STATE.AirUnit = PV.AirUnit;
            _STATE.Pcb_ICNT = PV.PCbInCount;
            _STATE.Pcb_OCNT = PV.PcbOutCount;
            _STATE.EqState = PV.IsReflowStandby;
            _STATE.Lamp = (int)PV.Lamp;
            _STATE.EntrNo = PV.EntrZoneCount;
            _STATE.HeatNo = PV.HeatZoneCount;
            _STATE.CoolNo = PV.CoolZoneCount;

            _EVENT = new EVENT();

            SubscribeEvents();
        }

        ~Protocol()
        {
            Dispose( false );
        }

        public void Dispose()
        {
            //HanwhaTechwinLogger.Info( "PROGRAM CLOSE." );

            Dispose( true );
            GC.SuppressFinalize( this );
        }

        protected virtual void Dispose( bool Disposing )
        {
            if( _disposed )
                return;

            if( Disposing ) {
                _IDLEFileReadTimer_Stop();

                UnsubscribeEvents();

                TEVENT.Unsubscribe( ref StartIdleMode );
                TEVENT.Unsubscribe( ref StopIdleMode );
                TEVENT.Unsubscribe( ref IdleTimeChanged );
            }

            _disposed = true;
        }

        public void Start()
        {
            //HanwhaTechwinLogger.Info( "PROTOCOL START." );
            _IDLEFileReadTimer_Start();
        }

        public void Stop()
        {
            //HanwhaTechwinLogger.Info( "PROTOCOL STOP." );
            _IDLEFileReadTimer_Stop();
        }

        void _IDLEFileReadTimer_Start()
        {
            //HanwhaTechwinLogger.Info( "IDLE FILE READ TIMER START. 1 SEC." );
            _IDLEFileReadTimer_Stop();

            _IDLEFileReadTimer = new System.Threading.Timer( _IDLEFileReadTimer_Callback );
            _IDLEFileReadTimer.Change( 1000, 1000 );
        }

        void _IDLEFileReadTimer_Stop()
        {
            if( _IDLEFileReadTimer == null )
                return;
            //HanwhaTechwinLogger.Info( "IDLE FILE READ TIMER STOP." );
            _IDLEFileReadTimer.Dispose();
            _IDLEFileReadTimer = null;
        }

        void _IDLEFileReadTimer_Callback( object state )
        {
            //HanwhaTechwinLogger.Info( "IDLE FILE READ TIMER CALLBACK." );
            if( SV.Get().IdleDirPath.IsNullOrEmpty() ) {
                //HanwhaTechwinLogger.Info( "IDLE FILE DIR PATH IS EMPTY." );
                return;
            }
            if( !Directory.Exists( SV.Get().IdleDirPath ) ) {
                //HanwhaTechwinLogger.Info( "IDLE DIR PATH IS NOT EXISTED." );
                return;
            }

            if( CheckFileValidation() ) {
                ReadFile_IDLE( GetRecentIdleFile() );
                if( _IDLE == null ) {
                    //HanwhaTechwinLogger.Info( "READ IDLE FILE IS EMPTY." );
                    return;
                }
                if( !_STATE.SavingMode && _IDLE.IDLE_TIME > 120 ) {
                    // Activate IDLE MODE.
                    //HanwhaTechwinLogger.Info( "IDLE mode activate. The idle time is more than 120 minutes." );
                    _STATE.SavingMode = true;
                    StartIdleMode?.Invoke( null );
                }
                else if( _STATE.SavingMode && _IDLE.IDLE_TIME <= SV.Get().IdleTime ) {
                    // Activate AUTO MODE.
                    //HanwhaTechwinLogger.Info( "IDLE mode deactivate. The idle time is less than the idle setting time." );
                    _STATE.SavingMode = false;
                    StopIdleMode?.Invoke( null );
                }
            }
            else {
                //HanwhaTechwinLogger.Info( "The idle file was invalid." );
            }
        }

        string GetRecentIdleFile()
        {
            var info = Directory.GetFiles( SV.Get().IdleDirPath, "*.idle" );
            if( info.Length < 1 )
                return "";

            var times = new List<DateTime>();
            for( int i = 0; i < info.Length; i++ ) {
                var name = Path.GetFileNameWithoutExtension( info[i] );
                times.Add( DateTime.ParseExact( name, "yyyyMMdd_HHmmss", null ) );
            }

            return times.Max().ToString( "yyyyMMdd_HHmmss" ) + ".idle";
        }

        private bool CheckFileValidation()
        {
            var info = Directory.GetFiles( SV.Get().IdleDirPath, "*.idle" );

            if( info.Length < 1 )
                return false;

            var name = Path.GetFileNameWithoutExtension( info[0] );
            var time = DateTime.ParseExact( name, "yyyyMMdd_HHmmss", null );

            var diff = DateTime.Now.Subtract( time );

            if( diff.TotalSeconds > 300 )
                return false;

            return true;
        }

        public void ShowSettingDialog()
        {
            //HanwhaTechwinLogger.Info( "SHOW SETTING DIALOG." );

            var dlg = new UiDlg_IdleSetting();
            dlg.Applied += ( s, e ) => {
                //HanwhaTechwinLogger.Info( "CLICK THE 'APPLY SETTING' BUTTON." );
                SetLaneId( (int)e[0] );
            };
            dlg.ShowDialog();
        }

        public void ReadFile_IDLE( string fileName )
        {
            try {
                //HanwhaTechwinLogger.Info( "IDLE FILE READ." );

                var filePath = SV.Get().IdleDirPath + @"\" + fileName;

                JSON.FrJsonFile( out _IDLE, filePath );

                if( _IDLE != null && File.Exists( filePath ) ) {
                    File.Delete( filePath );
                }

                IdleTimeChanged?.Invoke( this, _IDLE.IDLE_TIME );
            }
            catch( Exception ex ) {
                //HanwhaTechwinLogger.Error( ex );
            }
        }

        public void WriteFile_STATE()
        {
            try {
                //HanwhaTechwinLogger.Info( "WRITE STATE FILE." );
                JSON.ToJsonFile( _STATE, SV.Get().StateDirPath + "\\" + GetFileName() + ".state" );
            }
            catch( Exception ex ) {
                //HanwhaTechwinLogger.Error( ex );
            }
        }

        public void WriteFile_EVENT()
        {
            try {
                //HanwhaTechwinLogger.Info( "WRITE EVENT FILE." );
                JSON.ToJsonFile( _EVENT, SV.Get().EventDirPath + "\\" + GetFileName() + ".event" );
            }
            catch( Exception ex ) {
                //HanwhaTechwinLogger.Error( ex );
            }
        }

        private string GetFileName()
        {
            return DateTime.Now.ToString( "yyyyMMdd_HHmmss" );
        }

        void SubscribeEvents()
        {
            //HanwhaTechwinLogger.Info( "SUBSCRIBE EVENTS." );
            _MMI.RunModeChanged += _MMI_EQ_ModeChanged;
            _MMI.HanwhaTechwin_EqStateStateChanged += _MMI_EQ_StateChanged;
            _MMI.LoginStateChanged += _MMI_EQ_LoginChanged;
            _MMI.JobFileSelected += _MMI_EQ_RecipeChanged;
            _MMI.LampStateChanged += _MMI_EQ_LampChanged;

            _MMI.PcbLoaded += _MMI_EQ_PCB_Input;
            _MMI.PcbUnloaded += _MMI_EQ_PCB_Output;
            _MMI.PcbIncountChanged += _MMI_EQ_PCB_IncountChanged;
            _MMI.PcbOutcountChanged += _MMI_EQ_PCB_OutcountChanged;

            _MMI.SV_EntrZoneCountChanged += _MMI_SV_EntrZoneNo_Changed;
            _MMI.SV_HeatZoneCountChanged += _MMI_SV_HeatZoneNo_Changed;
            _MMI.SV_CoolZoneCountChanged += _MMI_SV_CoolZoneNo_Changed;

            _MMI.AirModeChanged += _MMI_SV_AIR_ModeChanged;

            _MMI.BmsNameChanged += _MMI_SV_BMS_NameChanged;
            _MMI.CvsNameChanged += _MMI_SV_CVS_NameChanged;
            _MMI.CvwNameChanged += _MMI_SV_CVW_NameChanged;

            _MMI.BmsUnitChanged += _MMI_SV_BMS_UnitChanged;
            _MMI.CvsUnitChanged += _MMI_SV_CVS_UnitChanged;
            _MMI.AirUnitChanged += _MMI_SV_AIR_UnitChanged;

            _MMI.TmpSvChanged += _MMI_SV_TMP_ValueChanged;
            _MMI.BmsSvChanged += _MMI_SV_BMS_ValueChanged;
            _MMI.CvsSvChanged += _MMI_SV_CVS_ValueChanged;
            _MMI.CvwSvChanged += _MMI_SV_CVW_ValueChanged;
            _MMI.AirSvChanged += _MMI_SV_AIR_ValueChanged;

            _MMI.TmpPvChanged += _MMI_PV_TMP_ValueChanged;
            _MMI.BmsPvChanged += _MMI_PV_BMS_ValueChanged;
            _MMI.CvsPvChanged += _MMI_PV_CVS_ValueChanged;
            _MMI.CvwPvChanged += _MMI_PV_CVW_ValueChanged;
            _MMI.AirPvChanged += _MMI_PV_AIR_ValueChanged;

            _MMI.CurPowerChanged += _MMI_PV_CurPowerChanged;
            _MMI.AccPowerChanged += _MMI_PV_AccPowerChanged;

            _MMI.CurN2FluxChanged += _MMI_PV_CurN2FluxChanged;
            _MMI.AccN2FluxChanged += _MMI_PV_AccN2FluxChanged;
        }

        void UnsubscribeEvents()
        {
            //HanwhaTechwinLogger.Info( "UNSUBSCRIBE EVENTS." );
            _MMI.TmpSvChanged -= _MMI_SV_TMP_ValueChanged;
            _MMI.BmsSvChanged -= _MMI_SV_BMS_ValueChanged;
            _MMI.CvsSvChanged -= _MMI_SV_CVS_ValueChanged;
            _MMI.CvwSvChanged -= _MMI_SV_CVW_ValueChanged;
            _MMI.AirSvChanged -= _MMI_SV_AIR_ValueChanged;

            _MMI.BmsUnitChanged -= _MMI_SV_BMS_UnitChanged;
            _MMI.CvsUnitChanged -= _MMI_SV_CVS_UnitChanged;
            _MMI.AirUnitChanged -= _MMI_SV_AIR_UnitChanged;

            _MMI.AirModeChanged -= _MMI_SV_AIR_ModeChanged;

            _MMI.TmpPvChanged -= _MMI_PV_TMP_ValueChanged;
            _MMI.BmsPvChanged -= _MMI_PV_BMS_ValueChanged;
            _MMI.CvsPvChanged -= _MMI_PV_CVS_ValueChanged;
            _MMI.CvwPvChanged -= _MMI_PV_CVW_ValueChanged;
            _MMI.AirPvChanged -= _MMI_PV_AIR_ValueChanged;

            _MMI.LoginStateChanged -= _MMI_EQ_LoginChanged;
            _MMI.RunModeChanged -= _MMI_EQ_ModeChanged;
            _MMI.HanwhaTechwin_EqStateStateChanged -= _MMI_EQ_StateChanged;

            _MMI.CurPowerChanged -= _MMI_PV_CurPowerChanged;
            _MMI.AccPowerChanged -= _MMI_PV_AccPowerChanged;

            _MMI.CurN2FluxChanged -= _MMI_PV_CurN2FluxChanged;
            _MMI.AccN2FluxChanged -= _MMI_PV_AccN2FluxChanged;

            _MMI.JobFileSelected -= _MMI_EQ_RecipeChanged;


            _MMI.PcbLoaded -= _MMI_EQ_PCB_Input;
            _MMI.PcbUnloaded -= _MMI_EQ_PCB_Output;
            _MMI.PcbIncountChanged -= _MMI_EQ_PCB_IncountChanged;
            _MMI.PcbOutcountChanged -= _MMI_EQ_PCB_OutcountChanged;

            _MMI.BmsNameChanged -= _MMI_SV_BMS_NameChanged;
            _MMI.CvsNameChanged -= _MMI_SV_CVS_NameChanged;
            _MMI.CvwNameChanged -= _MMI_SV_CVW_NameChanged;

            _MMI.SV_EntrZoneCountChanged -= _MMI_SV_EntrZoneNo_Changed;
            _MMI.SV_HeatZoneCountChanged -= _MMI_SV_HeatZoneNo_Changed;
            _MMI.SV_CoolZoneCountChanged -= _MMI_SV_CoolZoneNo_Changed;

            _MMI.LampStateChanged -= _MMI_EQ_LampChanged;

        }


        private void _MMI_EQ_PCB_OutcountChanged( object s, int ocnt )
        {
            //HanwhaTechwinLogger.Info( $"[SET:PCB OCNT] {ocnt}" );
            _EVENT.PCB_OCNT = ocnt;
            _STATE.Pcb_OCNT = ocnt;
        }

        private void _MMI_EQ_PCB_IncountChanged( object s, int icnt )
        {
            //HanwhaTechwinLogger.Info( $"[SET:PCB ICNT] {icnt}" );
            _EVENT.PCB_ICNT = icnt;
            _STATE.Pcb_ICNT = icnt;
        }

        private void _MMI_EQ_PCB_Output( object s, PCBInfo pcb)
        {
            //HanwhaTechwinLogger.Info( $"[SET:PCB OUT] {brcd}" );
            _EVENT.EV_TYPE = "O";
            _EVENT.BARCODE = pcb.Barcode;

            WriteFile_EVENT();
        }

        private void _MMI_EQ_PCB_Input( object s, PCBInfo pcb)
        {
            //HanwhaTechwinLogger.Info( $"[SET:PCB IN] {brcd}" );
            _EVENT.EV_TYPE = "I";
            _EVENT.BARCODE = pcb.Barcode;

            WriteFile_EVENT();
        }

        private void _MMI_EQ_LampChanged( object s, TOWER_LAMP lampState )
        {
            //HanwhaTechwinLogger.Info( $"[SET:LAMP] {lampState}" );
            _STATE.Lamp = (int)lampState;
        }

        private void _MMI_SV_CoolZoneNo_Changed( object s, int num )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CZ NO] {num}" );
            _STATE.CoolNo = num;
        }

        private void _MMI_SV_HeatZoneNo_Changed( object s, int num )
        {
            //HanwhaTechwinLogger.Info( $"[SET:HZ NO] {num}" );
            _STATE.HeatNo = num;
        }

        private void _MMI_SV_EntrZoneNo_Changed( object s, int num )
        {
            //HanwhaTechwinLogger.Info( $"[SET:EZ NO] {num}" );
            _STATE.EntrNo = num;
        }

        private void _MMI_SV_CVW_NameChanged( object s, int id, string name )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CVW NAME] ID: {id}, NAME: {name}" );
            _STATE.CvwName[id] = name;
        }

        private void _MMI_SV_CVS_NameChanged( object s, int id, string name )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CVS NAME] ID: {id}, NAME: {name}" );
            _STATE.CvsName[id] = name;
        }

        private void _MMI_SV_BMS_NameChanged( object s, int id, string name )
        {
            //HanwhaTechwinLogger.Info( $"[SET:BMS NAME] ID: {id}, NAME: {name}" );
            _STATE.BmsName[id] = name;
        }

        private void _MMI_EQ_StateChanged( object s, int state )
        {
            //HanwhaTechwinLogger.Info( $"[SET:EQ STATE] {state}" );
            _STATE.EqState = state == 3 ? true : false;
        }



        private void _MMI_PV_AccN2FluxChanged( object s, float pre, float flow )
        {
            //HanwhaTechwinLogger.Info( $"[SET:ACC N2 FLUX] {flow}" );
            _STATE.AccFlow = flow;
        }

        private void _MMI_EQ_RecipeChanged( object s, string filePath )
        {
            //HanwhaTechwinLogger.Info( $"[SET:RCP] {rcpName}" );
            _STATE.JobName = System.IO.Path.GetFileNameWithoutExtension(filePath);
        }

        private void _MMI_PV_CurN2FluxChanged( object s, float pre, float flow )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CUR N2 FLUX] {flow}" );
            _STATE.CurFlow = flow;
        }

        private void _MMI_PV_AccPowerChanged( object s, float pre, float power )
        {
            //HanwhaTechwinLogger.Info( $"[SET:ACC POWER] {power}" );
            _STATE.AccPower = power;
        }

        private void _MMI_PV_CurPowerChanged( object s, float pre, float power )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CUR POWER] {power}" );
            _STATE.CurPower = power;
        }


        private void _MMI_EQ_ModeChanged( object s, REFLOW_MODE mode )
        {
            //HanwhaTechwinLogger.Info( $"[SET:EQ MODE] {mode}" );
            _STATE.EqMode =
                (int)mode == 1 ? "Auto" :
                (int)mode == 2 ? "Manual" :
                (int)mode == 3 ? "Auto Stop" :
                (int)mode == 4 ? "Stop" :
                (int)mode == 5 ? "Bypass" :
                "Clean";
        }

        private void _MMI_EQ_LoginChanged( object s, bool isLogin, string userId, LOGIN_LV userLv )
        {
            //HanwhaTechwinLogger.Info( $"[SET:USER LV] {userLv}" );
            //HanwhaTechwinLogger.Info( $"[SET:USER ID] {userId}" );
            
            _STATE.UserLv = (int)userLv == 1 ? "Manager" : (int)userLv == 2 ? "Operator" : "Operator_Ex";
            _STATE.UserID = userId;
        }







        private void _MMI_SV_AIR_ModeChanged( object s, string mode )
        {
            //HanwhaTechwinLogger.Info( $"[SET:AIR MODE] {mode}" );
            _STATE.AirType = mode;
        }
        private void _MMI_SV_BMS_UnitChanged( object s, string unit )
        {
            //HanwhaTechwinLogger.Info( $"[SET:BMS UNIT] {unit}" );
            _STATE.BmsUnit = unit;
        }
        private void _MMI_SV_CVS_UnitChanged( object s, string unit )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CVS UNIT] {unit}" );
            _STATE.CvsUnit = unit;
        }
        private void _MMI_SV_AIR_UnitChanged( object s, string unit )
        {
            //HanwhaTechwinLogger.Info( $"[SET:AIR UNIT] {unit}" );
            _STATE.AirUnit = unit;
        }



        private void _MMI_SV_AIR_ValueChanged( object s, float pre, float air )
        {
            //HanwhaTechwinLogger.Info( $"[SET:AIR] SV: {air}" );
            _STATE.AirSV = (int)air;
        }
        private void _MMI_PV_AIR_ValueChanged( object s, float pre, float air )
        {
            //HanwhaTechwinLogger.Info( $"[SET:AIR] PV: {air}" );
            _STATE.AirPV = (int)air;
        }



        private void _MMI_SV_CVW_ValueChanged( object s, int id, decimal pre, decimal cvw )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CVW] ID: {id}, SV: {cvw}" );
            if( _STATE.CvwSV.Count > id )
                _STATE.CvwSV[id] = (float)cvw;
        }
        private void _MMI_PV_CVW_ValueChanged( object s, int id, decimal pre, decimal cvw )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CVW] ID: {id}, PV: {cvw}" );
            if( _STATE.CvwPV.Count > id )
                _STATE.CvwPV[id] = (float)cvw;
        }


        private void _MMI_SV_CVS_ValueChanged( object s, int id, float pre, float cvs )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CVS] ID: {id}, SV: {cvs}" );
            if( _STATE.CvsSV.Count > id )
                _STATE.CvsSV[id] = cvs;
        }
        private void _MMI_PV_CVS_ValueChanged( object s, int id, float pre, float cvs )
        {
            //HanwhaTechwinLogger.Info( $"[SET:CVS] ID: {id}, PV: {cvs}" );
            if( _STATE.CvsPV.Count > id )
                _STATE.CvsPV[id] = cvs;
        }


        private void _MMI_SV_BMS_ValueChanged( object s, int id, float pre, float bms )
        {
            //HanwhaTechwinLogger.Info( $"[SET:BMS] ID: {id}, SV: {bms}" );
            if( _STATE.BmsSV.Count > id )
                _STATE.BmsSV[id] = bms;
        }
        private void _MMI_PV_BMS_ValueChanged( object s, int id, float pre, float bms )
        {
            //HanwhaTechwinLogger.Info( $"[SET:BMS] ID: {id}, PV: {bms}" );
            if( _STATE.BmsPV.Count > id )
                _STATE.BmsPV[id] = bms;
        }


        // temperature
        private void _MMI_SV_TMP_ValueChanged( object s, int id, float pre, float tmp )
        {
            if( _STATE.TmpSV.Count > id )
                _STATE.TmpSV[id] = tmp;
        }
        private void _MMI_PV_TMP_ValueChanged( object s, int id, float pre, float tmp )
        {
            //HanwhaTechwinLogger.Info( $"[SET:TMP] ID: {id}, PV: {tmp}" );
            if( id < _STATE.TmpPV.Count )
                _STATE.TmpPV[id] = tmp;
        }

        void SetLaneId( int laneId )
        {
            //HanwhaTechwinLogger.Info( $"[SET:LANE ID] {laneId}" );
            _STATE.LANEID = laneId;
            _EVENT.LaneID = laneId;
        }

        public void SetJobName( string jobName )
        {
            //HanwhaTechwinLogger.Info( $"[SET:JOB] {jobName}" );
            _STATE.JobName = jobName;
        }
    }
}
