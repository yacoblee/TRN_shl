using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;

namespace SEMThailand
{
    public partial class PV
    {
        //private static string filepath = @"SEM\PreventValues.dat";
        private static object locker = new object();
        private static PV pv;

        public static PV Get()
        {
            if( pv == null )
            {
                lock( locker )
                {
                    //JSON.FrJsonFile( out pv, filepath );
                    //if( pv == null )
                    //{
                    pv = new PV();
                    //Set();
                    //}
                }
            }
            return pv;
        }

        public static void Set()
        {
            //if( pv != null )
            //{
            //    lock( locker )
            //    {
            //        JSON.ToJsonFile( pv, filepath );
            //    }
            //}
        }
    }

    public partial class PV
    {
        public enum EQST { NONE = 0, IDLE, RUN, STOP, SUDDENSTOP }
        public enum ONLINE_STATE { OFFLINE, ONLINE }

        public string RECIPEID { get; set; } = "temp";

        public string PRERECIPEID { get; set; } = "";

        public string USERID { get; set; } = "";

        public ONLINE_STATE ONLINESTATE { get; set; } = ONLINE_STATE.OFFLINE;

        public EQST PREEQUIPMENTSTATE { get; set; } = EQST.NONE;

        public EQST EQUIPMENTSTATE { get; set; } = EQST.STOP;

        public string EQUIPMENTSTATEDISPLAY { get; set; } = "";

        //public Queue<PCBINFO> PCBINFOS { get; set; } = new Queue<PCBINFO>();

        public Queue<string> PRODUCTIDs { get; set; } = new Queue<string>();

        public Queue<string> LOTNAMEs { get; set; } = new Queue<string>();

        public string PRODUCTID
        {
            get
            {
                //var productidList = PCBINFOS.Select(x => x.PRODUCTID).ToList();
                //var sb = new StringBuilder();
                //for( int i = 0; i < productidList?.Count; i++ )
                //{
                //    sb.Append( $"{productidList[i]}," );
                //}

                //return sb.ToString().RemoveLast();

                try
                {
                    var result = "";
                    var list1 = PRODUCTIDs.ToList();
                    var list2 = new List<string>();

                    for( int i = 0; i < list1?.Count; i++ )
                    {
                        if( !list2.Contains( list1[i].Trim() ) )
                        {
                            list2.Add( list1[i].Trim() );
                            result += $"{list1[i]},";
                        }
                    }

                    if( string.IsNullOrEmpty( result ) )
                    {
                        return "";
                    }
                    else
                    {
                        return result.EndsWith( "," ) ? result.RemoveLast() : result;
                    }
                }
                catch( Exception ex )
                {
                    //MES.//SemtMesLogger.Error( ex );
                    return "";
                }
            }
        }

        public string LOTNAME
        {
            get
            {
                try
                {
                    var result = "";
                    var list1 = LOTNAMEs.ToList();
                    var list2 = new List<string>();

                    for( int i = 0; i < list1?.Count; i++ )
                    {
                        if( !list2.Contains( list1[i].Trim() ) )
                        {
                            list2.Add( list1[i] );
                            result += $"{list1[i]},";
                        }
                    }

                    if( string.IsNullOrEmpty( result ) )
                    {
                        return "";
                    }
                    else
                    {
                        return result.EndsWith( "," ) ? result.RemoveLast() : result;
                    }

                    //var lotnames = PCBINFOS.Select(x => x.LOTNAME).ToList();
                    //var sb = new StringBuilder();
                    //for( int i = 0; i < lotnames?.Count; i++ )
                    //{
                    //    sb.Append( $"{lotnames[i]}," );
                    //}

                    //return sb.ToString().RemoveLast();
                }
                catch( Exception ex )
                {
                    //MES.//SemtMesLogger.Error( ex );
                    return "";
                }
            }
        }


        public bool IsAlarmed { get; set; } = false;

        public bool IsPcbExists { get; set; } = false;

        public bool IsStopMode { get => ReflowMode == REFLOW_MODE.STOP; }

        public bool IsAutoStopMode { get => ReflowMode == REFLOW_MODE.AUTOSTOP; }

        public REFLOW_MODE ReflowMode { get; set; } = REFLOW_MODE.NONE;

        public EQST GetEQST()
        {
            try
            {
                if( IsStopMode || IsAutoStopMode )
                {
                    return EQST.STOP;
                }
                else if( IsAlarmed )
                {
                    return EQST.SUDDENSTOP;
                }
                else if( IsPcbExists )
                {
                    return EQST.RUN;
                }
                else
                {
                    return EQST.IDLE;
                }
            }
            catch( Exception ex )
            {
                //MES.//SemtMesLogger.Error( ex );
                return EQST.IDLE;
            }
        }

        public string CURLOTNAME { get; set; } = "";

        public string CURPRODUCTID { get; set; } = "";
    }

    //public class PCBINFO
    //{
    //    public string PRODUCTID { get; set; }
    //    public string LOTNAME { get; set; }

    //    public PCBINFO() { }
    //    public PCBINFO( string productid, string lotname )
    //    {
    //        PRODUCTID = productid;
    //        LOTNAME = lotname;
    //    }
    //}
}
