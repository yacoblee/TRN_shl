using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.Linq;
using System.Data.Linq.Mapping;

using System.Data.Entity;
using System.ComponentModel.DataAnnotations;

namespace TsmReference
{
    [AttributeUsage( AttributeTargets.Property )]
    public class DatabaseFieldAttribute : Attribute
    {
        public string Name { get; set; }

        public override string ToString()
        {
            return this.Name;
        }

        public string ToJsonString()
        {
            return this.ToJsonString();
        }
    }

    [Serializable]
    public class TMsg_ClientConnStatus : THeader
    {
        public string IPAddress;
        public bool Connected;

        public TMsg_ClientConnStatus( string ip, bool conn )
            : base( Mode.ClientConnStatus )
        {
            IPAddress = ip;
            Connected = conn;
        }
    }

    [Serializable]
    public class TReflowData : THeader
    {
        public TReflowData()
            : base()
        {
            this.Head = Mode.ReflowData;
        }

        [DatabaseField( Name = "date" )]
        public DateTime Date { get; set; }

        [DatabaseField( Name = "workTime" )]
        public string WorkTime { get; set; }

        [DatabaseField( Name = "lv" )]
        public string UserLV { get; set; }

        [DatabaseField( Name = "id" )]
        public string UserID { get; set; }

        [DatabaseField( Name = "job" )]
        public string JobName { get; set; }

        [DatabaseField( Name = "barcode" )]
        public string Barcode { get; set; }

        [DatabaseField( Name = "run" )]
        public string RunState { get; set; }

        [DatabaseField( Name = "curPw" )]
        public double CurPower { get; set; }

        [DatabaseField( Name = "accPw" )]
        public double AccPower { get; set; }

        [DatabaseField( Name = "curFlow" )]
        public double CurFlow { get; set; }

        [DatabaseField( Name = "accFlow" )]
        public double AccFlow { get; set; }

        [DatabaseField( Name = "airType" )]
        public string AirType { get; set; }

        [DatabaseField( Name = "airUnit" )]
        public string AirUnit { get; set; }

        [DatabaseField( Name = "air_pv" )]
        public double AirPv { get; set; }
        [DatabaseField( Name = "air_sv" )]
        public double AirSv { get; set; }

        [DatabaseField( Name = "inCnt" )]
        public int PcbInCount { get; set; }

        [DatabaseField( Name = "outCnt" )]
        public int PcbOutCount { get; set; }

        [DatabaseField( Name = "stopTime" )]
        public int PcbStopTime { get; set; }

        [DatabaseField( Name = "blow_pv" )]
        public string BlowPv { get; set; }
        [DatabaseField( Name = "blow_sv" )]
        public string BlowSv { get; set; }
        [DatabaseField( Name = "blow_unit" )]
        public string BlowUnit { get; set; }
        [DatabaseField( Name = "blow_names" )]
        public string BlowNames { get; set; }

        [DatabaseField( Name = "cvs_pv" )]
        public string CvsPv { get; set; }
        [DatabaseField( Name = "cvs_sv" )]
        public string CvsSv { get; set; }
        [DatabaseField( Name = "cvs_unit" )]
        public string CvsUnit { get; set; }

        [DatabaseField( Name = "cvw_no" )]
        public string CvwNo { get; set; }
        [DatabaseField( Name = "cvw_pv" )]
        public string CvwPv { get; set; }
        [DatabaseField( Name = "cvw_sv" )]
        public string CvwSv { get; set; }
        [DatabaseField( Name = "cvw_unit" )]
        public string CvwUnit { get; set; }

        [DatabaseField( Name = "HeatNo" )]
        public int HeatNo { get; set; }

        [DatabaseField( Name = "CoolNo" )]
        public int CoolNo { get; set; }

        [DatabaseField( Name = "sv" )]
        public string Sv { get; set; }

        [DatabaseField( Name = "pv" )]
        public string Pv { get; set; }

        [DatabaseField( Name = "isAllGreen" )]
        public bool Stabilizing { get; set; }

        [DatabaseField( Name = "Lamp" )]
        public int Lamp { get; set; } // 0x000F => G, 0x00F0 => Y, 0x0F00 => R

        public List<double> GetBlowListPV()
        {
            if( string.IsNullOrEmpty( BlowPv ) ) return null;
            string[] str = BlowPv.Split(',');
            List<double> blowList = new List<double>();
            for( int i = 0; i < str.Length; i++ )
            {
                double res = double.TryParse(str[i], out res) ? res : 0;
                blowList.Add( res );
            }
            return blowList;
        }
        public List<double> GetBlowListSV()
        {
            if( string.IsNullOrEmpty( BlowSv ) ) return null;
            string[] str = BlowSv.Split(',');
            List<double> blowList = new List<double>();
            for( int i = 0; i < str.Length; i++ )
            {
                double res = double.TryParse(str[i], out res) ? res : 0;
                blowList.Add( res );
            }
            return blowList;
        }
        public List<double> GetCvsListPV()
        {
            if( string.IsNullOrEmpty( CvsPv ) ) return null;
            string[] str = CvsPv.Split(',');
            List<double> cvsList = new List<double>();
            for( int i = 0; i < str.Length; i++ )
            {
                double res = double.TryParse(str[i], out res) ? res : 0;
                cvsList.Add( res );
            }
            return cvsList;
        }
        public List<double> GetCvsListSV()
        {
            if( string.IsNullOrEmpty( CvsSv ) ) return null;
            string[] str = CvsSv.Split(',');
            List<double> cvsList = new List<double>();
            for( int i = 0; i < str.Length; i++ )
            {
                double res = double.TryParse(str[i], out res) ? res : 0;
                cvsList.Add( res );
            }
            return cvsList;
        }
        public List<double> GetCvwListPV()
        {
            if( string.IsNullOrEmpty( CvwPv ) ) return null;
            string[] str = CvwPv.Split(',');
            List<double> cvwList = new List<double>();
            for( int i = 0; i < str.Length; i++ )
            {
                double res = double.TryParse(str[i], out res) ? res : 0;
                cvwList.Add( res );
            }
            return cvwList;
        }
        public List<double> GetCvwListSV()
        {
            if( string.IsNullOrEmpty( CvwSv ) ) return null;
            string[] str = CvwSv.Split(',');
            List<double> cvwList = new List<double>();
            for( int i = 0; i < str.Length; i++ )
            {
                double res = double.TryParse(str[i], out res) ? res : 0;
                cvwList.Add( res );
            }
            return cvwList;
        }
        public List<double> GetSvList()
        {
            if( string.IsNullOrEmpty( Sv ) ) return null;
            string[] str = Sv.Split(',');
            List<double> svList = new List<double>();
            for( int i = 0; i < str.Length; i++ )
            {
                double res = double.TryParse(str[i], out res) ? res : 0;
                svList.Add( res );
            }
            return svList;
        }
        public List<double> GetPvList()
        {
            if( string.IsNullOrEmpty( Pv ) ) return null;
            string[] str = Pv.Split(',');
            List<double> pvList = new List<double>();
            for( int i = 0; i < str.Length; i++ )
            {
                double res = double.TryParse(str[i], out res) ? res : 0;
                pvList.Add( res );
            }
            return pvList;
        }

        public int GetCvwNo()
        {
            int no = 0;
            int.TryParse( CvwNo, out no );
            return no;
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TRppmData : THeader
    {
        public TRppmData()
            : base( Mode.RppmData )
        {
        }

        [DatabaseField( Name = "date" )]
        public DateTime Date { get; set; }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TRtpmData : THeader
    {
        public TRtpmData()
            : base( Mode.RtpmData )
        {
        }

        [DatabaseField( Name = "date" )]
        public DateTime Date { get; set; }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TAlarm : THeader
    {
        public TAlarm()
            : base()
        {
            this.Head = Mode.Alarm;
        }

        [DatabaseField( Name = "date" )]
        public DateTime Date { get; set; }

        [DatabaseField( Name = "Lamp" )]
        public int Lamp { get; set; }

        [DatabaseField( Name = "msg" )]
        public string Msg { get; set; }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TModelList : THeader
    {
        public TModelList()
            : base()
        {
            this.Head = Mode.ModelList;
        }

        [DatabaseField( Name = "ModelList" )]
        public string ModelList { get; set; }

        public void SetModelList( string[] src )
        {
            if( src.IsNull() ) return;

            StringBuilder sb = new StringBuilder();
            for( int i = 0; i < src.Length; ++i )
            {
                sb.Append( src[i] );
                sb.Append( "," );
            }
            sb.Remove( sb.Length - 1, 1 );

            this.ModelList = sb.ToString();
        }

        public string[] GetModelList()
        {
            if( ModelList.IsNull() )
                return null;
            return this.ModelList.Split( ',' );
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_RealTime : THeader
    {
        public TMsg_RealTime()
            : base()
        {
            this.Head = Mode.RealTime;
        }

        [DatabaseField( Name = "workTime" )]
        public string WorkTime { get; set; }

        [DatabaseField( Name = "run" )]
        public string RunState { get; set; }

        [DatabaseField( Name = "Lamp" )]
        public int Lamp { get; set; } // 0x000F => G, 0x00F0 => Y, 0x0F00 => R
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TCommand : THeader
    {
        public TCommand()
            : base()
        {
            this.Head = Mode.Command;
        }

        public enum SenderType { Mobile, Server };

        public enum CmdMode
        {
            AutoStart,
            AutoStop,
            ModelChange,
            RequestModels,
            Manual,
            Stop,
            Bypass,
            DeleteRecipe,
            RequestRecipeFileData,
            RequestRecipeCreatingInfo,
        };

        [DatabaseField( Name = "date" )]
        public DateTime Date { get; set; }

        [DatabaseField( Name = "sender" )]
        public SenderType Sender { get; set; }

        [DatabaseField( Name = "cmd" )]
        public CmdMode Command { get; set; }

        [DatabaseField( Name = "modelName" )]
        public string ModelName { get; set; }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    // ---------------------------------------------------------------------------------

    [Serializable]
    public class TMsgRecipeCreatingInfo : THeader
    {
        public int NumHeatZones { get; set; }
        public int NumCoolZones { get; set; }

        public bool EntryZoneEnabled { get; set; }
        public bool CoolZonesEnabled { get; set; }

        public BMS_UNIT IvtUnit { get; set; }
        public CVS_UNIT CvsUnit { get; set; }

        public TMsgRecipeCreatingInfo() : base( Mode.RequestedRecipeCreatingInfo ) { }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsgRecipeCreate : THeader
    {
        public string FileName { get; set; }

        public string JobData { get; set; }

        public TMsgRecipeCreate() : base( Mode.CreatingRecipeFile ) { }

        public TMsgRecipeCreate( JOB jobData ) : base( Mode.CreatingRecipeFile )
        {
            SetJobData( jobData );
        }

        public void SetJobData( JOB jobData )
        {
            if( jobData == null )
                return;

            var jsonString = JSON.ToJson( jobData, false );
            JobData = jsonString.RemoveFirst().RemoveLast();
        }

        public JOB GetJobData()
        {
            if( string.IsNullOrEmpty( JobData ) )
                return null;

            var jsonString = JobData.AddFirst( "{" ).AddLast( "}" );

            return JSON.FrJson<JOB>( jsonString );
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsgRecipeCreateReply : THeader
    {
        public bool ACK { get; set; } = false;

        public TMsgRecipeCreateReply() : base( Mode.CreatingRecipeFileRpy ) { }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    // ---------------------------------------------------------------------------------

    [Serializable]
    public class TMsgRecipeData : THeader
    {
        public string FileName { get; set; }

        public int NumHeatZones { get; set; }
        public int NumCoolZones { get; set; }

        public bool EntryZoneEnabled { get; set; }
        public bool CoolZonesEnabled { get; set; }

        public BMS_UNIT IvtUnit { get; set; }
        public CVS_UNIT CvsUnit { get; set; }

        public string JobData { get; set; }

        public TMsgRecipeData() : base( Mode.RequestedRecipeFile ) { }

        public TMsgRecipeData( JOB jobData ) : base( Mode.RequestedRecipeFile )
        {
            SetJobData( jobData );
        }

        public void SetJobData( JOB jobData )
        {
            if( jobData == null )
                return;

            var jsonString = JSON.ToJson( jobData, false );
            JobData = jsonString.RemoveFirst().RemoveLast();
        }

        public JOB GetJobData()
        {
            if( string.IsNullOrEmpty( JobData ) )
                return null;

            var jsonString = JobData.AddFirst( "{" ).AddLast( "}" );

            return JSON.FrJson<JOB>( jsonString );
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    // ---------------------------------------------------------------------------------

    [Serializable]
    public class TMsgRecipeModify : THeader
    {
        public string FileName { get; set; }

        public string JobData { get; set; }

        public TMsgRecipeModify() : base( Mode.ModifyingRecipeFile ) { }

        public TMsgRecipeModify( JOB jobData ) : base( Mode.ModifyingRecipeFile )
        {
            SetJobData( jobData );
        }

        public void SetJobData( JOB jobData )
        {
            if( jobData == null )
                return;

            var jsonString = JSON.ToJson( jobData, false );
            JobData = jsonString.RemoveFirst().RemoveLast();
        }

        public JOB GetJobData()
        {
            if( string.IsNullOrEmpty( JobData ) )
                return null;

            var jsonString = JobData.AddFirst( "{" ).AddLast( "}" );

            return JSON.FrJson<JOB>( jsonString );
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMSgRecipeModifyReply : THeader
    {
        public bool ACK { get; set; } = false;

        public TMSgRecipeModifyReply() : base( Mode.ModifyingRecipeFileRpy ) { }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    /*****************************************************************************/

    [Serializable]
    public class TMsgReflowSetting : THeader
    {
        public string FileName { get; set; }

        public string JobData { get; set; }

        public TMsgReflowSetting() : base( Mode.ReflowSetting ) { }

        public TMsgReflowSetting( JOB jobData ) : base( Mode.ReflowSetting )
        {
            SetJobData( jobData );
        }

        public void SetJobData( JOB jobData )
        {
            if( jobData == null )
                return;

            var jsonString = JSON.ToJson( jobData, false );
            JobData = jsonString.RemoveFirst().RemoveLast();
        }

        public JOB GetJobData()
        {
            if( string.IsNullOrEmpty( JobData ) )
                return null;

            var jsonString = JobData.AddFirst( "{" ).AddLast( "}" );

            return JSON.FrJson<JOB>( jsonString );
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMSgReflowSettingReply : THeader
    {
        public bool ACK { get; set; } = false;

        public TMSgReflowSettingReply() : base( Mode.ReflowSettingRpy ) { }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    /*****************************************************************************/

    /// <summary>
    /// [E -> H] For sending a notice message.
    /// </summary>
    [Serializable]
    public class TMsgNotice : THeader
    {
        public string Message { get; set; } = "No Message. /|ㅇ|ㅁ";

        public TMsgNotice() : base( Mode.Notice ) { }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    // ---------------------------------------------------------------------------------

    [Serializable]
    public class TMsg_User : THeader
    {
        public string UserID;
        public string UserLv;

        public TMsg_User()
            : base( Mode.User )
        {
        }

        public TMsg_User( string remoteIP )
            : base( remoteIP, Mode.User )
        {
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_JobName : THeader
    {
        public string JobName;

        public TMsg_JobName()
            : base( Mode.JobName )
        {

        }

        public TMsg_JobName( string remoteIP )
            : base( remoteIP, Mode.JobName )
        {
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_Barcode : THeader
    {
        public string Barcode;

        public TMsg_Barcode()
            : base( Mode.Barcode )
        {

        }

        public TMsg_Barcode( string remoteIP )
            : base( remoteIP, Mode.Barcode )
        {
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_Power : THeader
    {
        public double CurPower;
        public double AccPower;

        public TMsg_Power()
            : base( Mode.Power )
        {

        }

        public TMsg_Power( string remoteIP )
            : base( remoteIP, Mode.Power )
        {
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_Flow : THeader
    {
        public double CurFlow;
        public double AccFlow;

        public TMsg_Flow()
            : base( Mode.Flow )
        {

        }

        public TMsg_Flow( string remoteIP )
            : base( remoteIP, Mode.Flow )
        {
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_Air : THeader
    {
        public string AirType;
        public string AirUnit;
        public double AirPv;
        public double AirSv;

        public TMsg_Air()
            : base( Mode.Air )
        {

        }

        public TMsg_Air( string remoteIP )
            : base( remoteIP, Mode.Air )
        {
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_PCB : THeader
    {
        public int PcbInCount;
        public int PcbOutCount;
        public int PcbStopTime;

        public TMsg_PCB()
            : base( Mode.PCB )
        {

        }

        public TMsg_PCB( string remoteIP )
            : base( remoteIP, Mode.PCB )
        {
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_BMS : THeader
    {
        public string BlowSv;
        public string BlowPv;
        public string BlowUnit;
        public string BlowNames;

        public TMsg_BMS()
            : base( Mode.BMS )
        {

        }

        public TMsg_BMS( string remoteIP )
            : base( remoteIP, Mode.BMS )
        {
        }

        public string[] GetBlowName()
        {
            return BlowNames.Split( ',' );
        }

        public float[] GetBlowSv()
        {
            return BlowSv.Split( ',' ).Select( x =>
            {
                float retVal;
                float.TryParse( x, out retVal );
                return retVal;
            } ).ToArray();
        }

        public float[] GetBlowPv()
        {
            return BlowPv.Split( ',' ).Select( x =>
            {
                float retVal;
                float.TryParse( x, out retVal );
                return retVal;
            } ).ToArray();
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_CVS : THeader
    {
        public string CvsSv;
        public string CvsPv;
        public string CvsUnit;

        public TMsg_CVS()
            : base( Mode.CVS )
        {

        }

        public TMsg_CVS( string remoteIP )
            : base( remoteIP, Mode.CVS )
        {
        }

        public float[] GetCvsSv()
        {
            return CvsSv.Split( ',' ).Select( x =>
            {
                float retVal;
                float.TryParse( x, out retVal );
                return retVal;
            } ).ToArray();
        }

        public float[] GetCvsPv()
        {
            return CvsPv.Split( ',' ).Select( x =>
            {
                float retVal;
                float.TryParse( x, out retVal );
                return retVal;
            } ).ToArray();
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_CVW : THeader
    {
        public string CvwNo;
        public string CvwSv;
        public string CvwPv;
        public string CvwUnit;

        public TMsg_CVW()
            : base( Mode.CVW )
        {

        }

        public TMsg_CVW( string remoteIP )
            : base( remoteIP, Mode.CVW )
        {
        }

        public int GetCvwNo
        {
            get
            {
                int no = 0;
                int.TryParse( CvwNo, out no );
                return no;
            }
        }

        public float[] GetCvwSv()
        {
            return CvwSv.Split( ',' ).Select( x =>
            {
                float retVal;
                float.TryParse( x, out retVal );
                return retVal;
            } ).ToArray();
        }

        public float[] GetCvwPv()
        {
            return CvwPv.Split( ',' ).Select( x =>
            {
                float retVal;
                float.TryParse( x, out retVal );
                return retVal;
            } ).ToArray();
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_HEAT : THeader
    {
        public string Sv;
        public string Pv;
        public int HeatNo;
        public int CoolNo;

        public TMsg_HEAT()
            : base( Mode.HEAT )
        {

        }

        public TMsg_HEAT( string remoteIP )
            : base( remoteIP, Mode.HEAT )
        {
        }

        public float[] GetSv()
        {
            return Sv.Split( ',' ).Select( x =>
            {
                float retVal;
                float.TryParse( x, out retVal );
                return retVal;
            } ).ToArray();
        }

        public float[] GetPv()
        {
            return Pv.Split( ',' ).Select( x =>
            {
                float retVal;
                float.TryParse( x, out retVal );
                return retVal;
            } ).ToArray();
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsgAddAddrInfo : THeader
    {
        public string IP;
        public int Port;
        public string Name;

        public TMsgAddAddrInfo()
            : base( Mode.AddAddrInfo )
        {
            this.EndIP = SocketReference.GetLocalIPAddress( "SMS" );
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsgDelAddrInfo : THeader
    {
        public string IP;

        public TMsgDelAddrInfo()
            : base( Mode.DelAddrInfo )
        {
            this.EndIP = SocketReference.GetLocalIPAddress( "SMS" );
        }
        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_ReqPgmConn : THeader
    {
        public TMsg_ReqPgmConn( string remoteIP ) : base( Mode.ReqPgmConn )
        {
            EndIP = remoteIP;
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }

    [Serializable]
    public class TMsg_CloseProgram : THeader
    {
        public bool Connected { get; set; }

        public TMsg_CloseProgram( bool connected, string remoteIP ) : base( Mode.CloseProgram )
        {
            Connected = connected;
            EndIP = remoteIP;
        }

        public object DeepCopy()
        {
            object dst = this.MemberwiseClone();
            return dst;
        }
    }
}
