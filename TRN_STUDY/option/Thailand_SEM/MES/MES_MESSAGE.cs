using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmTCP.Standard;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace SEMThailand
{
    public partial class MES
    {
        //private readonly MessageLog msgLogger = new MessageLog();
        //private readonly TerminalMessageLog terminalMessageLog = new TerminalMessageLog();

        #region 1. Common Message

        // p.9
        private void SendREPORT_USER_CHANGE()
        {
            try
            {
                var msg = new MESSAGE.REPORT_USER_CHANGE();

                msg.body.EQUIOPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"[REPORT_USER_CHANGE]\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        #endregion

        #region 2. Connection Message

        // p.11
        private void ReceiveREQUEST_LINK_TEST( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.MSG_REQUEST_LINK_TEST>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;

                SV.Get().EQUIPMENTID = equipmentid;

                SendREPLY_LINK_TEST( 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"[REQUEST_LINK_TEST]\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.12
        private void SendREPLY_LINK_TEST( int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_LINK_TEST();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_LINK_TEST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        #endregion

        #region 3. Equipment Message

        // p.14
        private void SendREPORT_ONLINE_STATE()
        {
            try
            {
                var msg = new MESSAGE.REPORT_ONLINE_STATE();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.ONLINESTATE = PV.Get().ONLINESTATE.ToString();
                msg.body.EQUIPMENTSTATE = PV.Get().EQUIPMENTSTATE.ToString();
                msg.body.PRODUCTIONTYPE = SV.Get().PRODUCTIONTYPE.ToIntStr();
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );

                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_ONLINE_STATE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.15
        private void SendREPORT_EQUIPMENT_STATE()
        {
            try
            {
                var msg = new MESSAGE.REPORT_EQUIPMENT_STATE();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.EQUIPMENTSTATE = PV.Get().EQUIPMENTSTATE.ToString();
                msg.body.PRODUCTIONTYPE = SV.Get().PRODUCTIONTYPE.ToIntStr();
                msg.body.PRODUCTID = PV.Get().PRODUCTID;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_EQUIPMENT_STATE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.17
        private void SendREPORT_RMS_MODE()
        {
            try
            {
                var msg = new MESSAGE.REPORT_RMS_MODE();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine(msg);
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_RMS_MODE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.18
        private void SendREPORT_SELECTED_RECIPE()
        {
            try
            {
                var msg = new MESSAGE.REPORT_SELECTED_RECIPE();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_SELECTED_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.19
        private void SendREPORT_CREATED_RECIPE( string recipeid )
        {
            try
            {
                var msg = new MESSAGE.REPORT_CREATED_RECIPE();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.RECIPEID = recipeid;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_CREATED_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.20
        private void SendREPORT_DELETED_RECIPE( string recipeid )
        {
            try
            {
                var msg = new MESSAGE.REPORT_DELETED_RECIPE();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.RECIPEID = recipeid;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_DELETED_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.21 NA
        private void SendREPORT_RENAMED_RECIPE()
        {
            try
            {
                var msg = new MESSAGE.REPORT_RENAMED_RECIPE();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.PRERECIPEID = PV.Get().PRERECIPEID;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_RENAMED_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.22
        private void SendREPORT_MODIFIED_RECIPE( string recipeid )
        {
            try
            {
                var msg = new MESSAGE.REPORT_MODIFIED_RECIPE();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();
                msg.body.RECIPEBODYLIST = GetRecipeBodyList( PV.Get().RECIPEID );

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_MODIFIED_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.23 NA
        private void SendREPORT_CHANGED_STEP()
        {
            try
            {
                var msg = new MESSAGE.REPORT_CHANGED_STEP();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();
                msg.body.STEP = SV.Get().STEP;
                msg.body.RECIPEBODYLIST = GetRecipeBodyList( PV.Get().RECIPEID );

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_CHANGED_STEP\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        #endregion

        #region 5. PCB Message

        // p.34
        private void SendREAD_PCB( string pcbid )
        {
            try
            {
                var msg = new MESSAGE.READ_PCB();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();
                msg.body.LOTNAME = pcbid;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );

                if( PV.Get().LOTNAMEs == null ) PV.Get().LOTNAMEs = new Queue<string>();
                PV.Get().LOTNAMEs.Enqueue( pcbid );
                SetLOTNAME();
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"READ_PCB\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.39
        private void SendEnd_PCB( string pcbid )
        {
            try
            {
                var msg = new MESSAGE.END_PCB();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();
                msg.body.LOTNAME = pcbid;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );

                if( PV.Get().LOTNAMEs.Count > 0 )
                {
                    PV.Get().LOTNAMEs.Dequeue();
                    SetLOTNAME();
                }
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"End_PCB\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        #endregion

        #region 8. Alarm Report Message

        // p.48
        private void ReceiveREQUEST_ALARM_LIST( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_ALARM_LIST>( xmlText );
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;

                SendREPLY_ALARM_LIST( 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_ALARM_LIST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.49
        public void SendREPLY_ALARM_LIST( int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_ALARM_LIST();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.USERID = PV.Get().USERID;
                msg.SetAlarmList( ALIDS.Get() );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_ALARM_LIST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.50
        public void SendREPORT_ALARM_DATA( string alarmid, string alarmcode, string alarmmessage )
        {
            try
            {
                var msg = new MESSAGE.REPORT_ALARM_DATA();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;

                msg.body.ALARMCODE = alarmcode;
                msg.body.ALARMID = alarmid;
                msg.body.ALARMMESSAGE = alarmmessage;

                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.PRODUCTID = PV.Get().PRODUCTID;
                msg.body.USERID = PV.Get().USERID;
                msg.body.EESMODE = SV.Get().EESMODE.ToString();

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_ALARM_DATA\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        #endregion

        #region 9. Parameter Data Message

        // p.52
        private void ReceiveREQUEST_PARAMETER_NAME_LIST( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_PARAMETER_NAME_LIST>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;

                SendREPLY_PARAMETER_NAME_LIST( 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_PARAMETER_NAME_LIST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.53
        private void SendREPLY_PARAMETER_NAME_LIST( int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_PARAMETER_NAME_LIST();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.USERID = PV.Get().USERID;
                msg.SetNameList( SVIDS.Get() );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_PARAMETER_NAME_LIST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.54
        private void ReceiveREQUEST_PV_PARAMETER( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_PV_PARAMETER>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;
                var pvnamelist = data.body.PVNAMELIST;

                SendREPLY_PV_PARAMETER( pvnamelist, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_PV_PARAMETER\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.55
        private void SendREPLY_PV_PARAMETER( List<string> pvnamelist, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_PV_PARAMETER();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.STEP = SV.Get().STEP;
                msg.body.USERID = PV.Get().USERID;
                msg.SetParameterList( GetSvValueList( pvnamelist ) );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_PV_PARAMETER\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.56
        private void ReceiveSET_PV_PARAMETER( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.SET_PV_PARAMETER>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;
                var trid = data.body.TRID;
                var interval = data.body.INTERVAL;
                var pvnamelist = data.body.PVNAMELIST;

                if( timerListReportPvParameter.ContainsKey( trid ) )
                {
                    if( timerListReportPvParameter[trid] != null )
                    {
                        timerListReportPvParameter[trid].Stop();
                        timerListReportPvParameter[trid].Dispose();
                        timerListReportPvParameter[trid] = null;
                    }
                }

                timerListReportPvParameter.TryRemove( trid );

                if( interval.ToInt() > 0 )
                {
                    timerListReportPvParameter.Add( trid, new TimerREPORT_PV_PARAMETER( interval.ToInt() * 1000, pvnamelist ) );
                    timerListReportPvParameter[trid].Elapsed += TimerReportPvParameter_Elapsed;
                    timerListReportPvParameter[trid].Start();
                }
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"SET_PV_PARAMETER\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.57
        private void SendREPORT_PV_PARAMETER( List<string> pvnamelist, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPORT_PV_PARAMETER();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.PRODUCTID = PV.Get().PRODUCTID;
                msg.body.STEP = SV.Get().STEP;
                msg.body.USERID = PV.Get().USERID;
                msg.SetParameterList( GetSvValueList( pvnamelist ) );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPORT_PV_PARAMETER\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.58
        private void ReceiveREQUEST_EC_NAME_LIST( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_EC_NAME_LIST>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;

                SendREPLY_EC_NAME_LIST( 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_EC_NAME_LIST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.59
        private void SendREPLY_EC_NAME_LIST( int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_EC_NAME_LIST();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.USERID = PV.Get().USERID;
                msg.SetEcNameList( ECIDS.Get() );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_EC_NAME_LIST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.60
        private void ReceiveREQUEST_EC_PARAMETER( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_EC_PARAMETER>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;
                var ecnamelist = data.body.ECNAMELIST;

                SendREPLY_EC_PARAMETER( ecnamelist, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_EC_PARAMETER\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.61
        private void SendREPLY_EC_PARAMETER( List<string> ecnamelist, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_EC_PARAMETER();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.RECIPEID = PV.Get().RECIPEID;
                msg.body.USERID = PV.Get().USERID;
                msg.SetEcValueList( GetEcValueList( ecnamelist ) );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_EC_PARAMETER\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.62
        private void ReceiveREQUEST_RECIPE_LIST( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_RECIPE_LIST>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;

                SendREPLY_RECIPE_LIST( 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_RECIPE_LIST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.63
        private void SendREPLY_RECIPE_LIST( int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_RECIPE_LIST();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.USERID = PV.Get().USERID;
                msg.SetRecipeList( GetRecipeNameList() );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_RECIPE_LIST\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.64
        private void ReceiveREQUEST_RECIPE_BODY( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_RECIPE_BODY>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;
                var recipeid = data.body.RECIPEID;

                SendREPLY_RECIPE_BODY( recipeid, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_RECIPE_BODY\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.65
        private void SendREPLY_RECIPE_BODY( string recipeId, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_RECIPE_BODY();
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.RECIPEID = recipeId;
                msg.body.USERID = PV.Get().USERID;
                msg.SetRecipeBodyList( GetRecipeBodyList( recipeId ) );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_RECIPE_BODY\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.66
        private void ReceiveREQUEST_LOAD_RECIPE( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_LOAD_RECIPE>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var lotname = data.body.LOTNAME;
                var productid = data.body.PRODUCTID;
                var recipeid = data.body.RECIPEID;

                OnRecipeLoad( recipeid );

                SendREPLY_LOAD_RECIPE( 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_LOAD_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.67
        private void SendREPLY_LOAD_RECIPE( int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_LOAD_RECIPE();
                msg.body.LOTNAME = PV.Get().LOTNAME;
                msg.body.PRODUCTID = PV.Get().PRODUCTID;
                msg.body.RECIPEID = PV.Get().RECIPEID;

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_LOAD_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.68
        private void ReceiveREQUEST_UPLOAD_RECIPE( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_UPLOAD_RECIPE>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var recipeid = data.body.RECIPEID;

                OnRecipeUpload( recipeid );

                SendREPLY_UPLOAD_RECIPE( recipeid, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_UPLOAD_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.69
        private void SendREPLY_UPLOAD_RECIPE( string recipeid, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_UPLOAD_RECIPE();
                msg.body.RECIPEID = recipeid;
                msg.body.RECIPEPARAMETERNAME = RECIPE.Get().GetRecipeNames();// GetRecipeParameterName( recipeid );
                msg.body.RECIPEPARAMETERVALUE = RECIPE.Get().GetRecipeValues();// GetRecipeParameterValue( recipeid );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_UPLOAD_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.70
        private void ReceiveREQUEST_DOWNLOAD_RECIPE( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_DOWNLOAD_RECIPE>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var recipeid = data.body.RECIPEID;
                var recipeparametername = data.body.RECIPEPARAMETERNAME;
                var recipeparametervalue = data.body.RECIPEPARAMETERVALUE;

                OnRecipeDownload( recipeid, recipeparametername, recipeparametervalue );

                SendREPLY_DOWNLOAD_RECIPE( recipeid, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_DOWNLOAD_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.71
        private void SendREPLY_DOWNLOAD_RECIPE( string recipeid, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_DOWNLOAD_RECIPE();

                msg.body.RECIPEID = recipeid;
                msg.body.RECIPEPARAMETERNAME = RECIPE.Get().GetRecipeNames();// GetRecipeParameterName( recipeId );
                msg.body.RECIPEPARAMETERVALUE = RECIPE.Get().GetRecipeValues();// GetRecipeParameterValue( recipeId );

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_DOWNLOAD_RECIPE\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        #endregion

        #region 11. Terminal Message

        // p.76
        private void ReceiveTERMINAL_MESSAGE_SEND( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.TERMINAL_MESSAGE_SEND>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;
                var hostmessage = data.body.HOSTMESSAGE;

                OnHostMessageShow( hostmessage );

                SendTERMINAL_MESSAGE_CONFIRM( hostmessage, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"TERMINAL_MESSAGE_SEND\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.77
        private void SendTERMINAL_MESSAGE_CONFIRM( string hostmessage, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.TERMINAL_MESSAGE_CONFIRM();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.HOSTMESSAGE = hostmessage;

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"TERMINAL_MESSAGE_CONFIRM\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        #endregion

        #region 12. System Command

        // p.87
        private void ReceiveSEND_START_PCB( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.SEND_START_PCB>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;
                var userid = data.body.USERID;
                var productid = data.body.PRODUCTID;
                var segmentid = data.body.SEGMENTID;
                var currentqty = data.body.CURRENTQTY;
                var markingcode = data.body.MARKINGCODE;
                var lotname = data.body.LOTNAME;
                var result = data.body.RESULT;

                if( PV.Get().PRODUCTIDs == null ) PV.Get().PRODUCTIDs = new Queue<string>();
                PV.Get().PRODUCTIDs.Enqueue( productid );
                SetPRODUCTID();

                //BarcodePass?.Invoke( this, result.StartsWith( "0" ) );
                OnBarcodePass( result.ToUpper().StartsWith( "OK" ) );

                SendREPLY_START_PCB( lotname, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"SEND_START_PCB\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.88
        private void SendREPLY_START_PCB( string lotname, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_START_PCB();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.USERID = PV.Get().USERID;
                msg.body.LOTNAME = lotname;

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_START_PCB\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.89
        private void ReceiveSEND_END_PCB( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.SEND_END_PCB>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var equipmentid = data.body.EQUIPMENTID;
                var ipaddress = data.body.IPADDRESS;
                var userid = data.body.USERID;
                var lotname = data.body.LOTNAME;
                var result = data.body.RESULT;

                if( PV.Get().PRODUCTIDs?.Count > 0 )
                {
                    var deque = PV.Get().PRODUCTIDs.Dequeue();
                    SetPRODUCTID();
                }

                SendREPLY_END_PCB( lotname, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"[SEND_END_PCB]\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.90
        private void SendREPLY_END_PCB( string lotname, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_END_PCB();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.IPADDRESS = SV.Get().IPADDRESS;
                msg.body.USERID = PV.Get().USERID;
                msg.body.LOTNAME = lotname;

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_END_PCB\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.93
        private void ReceiveREQUEST_SET_TIME( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.REQUEST_SET_TIME>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var applicationid = data.body.APPLICATIONID;
                var equipmentid = data.body.EQUIPMENTID;
                var settime = data.body.SETTIME;

                OnSystemTimeSet( settime );

                SendREPLY_SET_TIME( 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REQUEST_SET_TIME\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.94
        private void SendREPLY_SET_TIME( int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_SET_TIME();

                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_SET_TIME\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        // p.94
        private void ReceiveSEND_EQUIPMENT_STATE_DISPLAY( string xmlText )
        {
            try
            {
                var data = XML.ToClassWithoutNewLine<MESSAGE.SEND_EQUIPMENT_STATE_DISPLAY>(xmlText);
                //SemtMesLogger.Info1( "[RD]", XML.ToString( data ) );

                var transactionid = data.header.transactionid;
                var applicationid = data.body.APPLICATIONID;
                var equipmentid = data.body.EQUIPMENTID;
                var equipmentstatedisplay = data.body.EQUIPMENTSTATEDISPLAY;

                PV.Get().EQUIPMENTSTATEDISPLAY = equipmentstatedisplay;

                SendREPLY_EQUIPMENT_STATE_DISPLAY( transactionid, applicationid, 0, "" );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"SEND_EQUIPMENT_STATE_DISPLAY\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        private void SendREPLY_EQUIPMENT_STATE_DISPLAY( string transactionid, string applicationid, int returncode, string returnmessage )
        {
            try
            {
                var msg = new MESSAGE.REPLY_EQUIPMENT_STATE_DISPLAY();

                msg.header.transactionid = transactionid;

                msg.body.APPLICATIONID = applicationid;
                msg.body.EQUIPMENTID = SV.Get().EQUIPMENTID;
                msg.body.EQUIPMENTSTATEDISPLAY = PV.Get().EQUIPMENTSTATEDISPLAY;
                msg.body.USERID = PV.Get().USERID;

                msg.@return.returncode = returncode.ToString();
                msg.@return.returnmessage = returnmessage;

                var xmlText = XML.ToStringWithoutNewLine( msg );
                socket?.Send( xmlText );
                //msgLogger.Info2( "[SD]", XML.ToString( msg ) );
            }
            catch( Exception ex )
            {
                //SemtMesLogger.Error( ex );
                sync.BeginInvoke( new Action( () =>
                {
                    ( new UiForm_ErrorMessage( $"REPLY_EQUIPMENT_STATE_DISPLAY\r\n\r\n{ex.Message}\r\n{ex.StackTrace}" ) ).Show();
                } ) );
            }
        }

        #endregion
    }
}
