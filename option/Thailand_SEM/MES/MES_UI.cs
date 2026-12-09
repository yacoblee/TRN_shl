using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TsmReference;
using TsmTCP.Standard;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SEMThailand
{
    public partial class MES
    {
        private bool isConnected;
        private ToolStripMenuItem uiMenu_Setting;
        private ToolStripLabel uiPCBID;
        private ToolStripLabel uiCONNECTED;
        private UiLbl_CommState uiNETSTATE;
        private ToolStripControlHost uiLOTNAME;
        private ToolStripControlHost uiPRODUCTID;
        private ToolStripControlHost uiEESMODE;
        private ToolStripControlHost uiEQUIPMENTSTATE;
        private ToolStripControlHost uiPRODUCTIONTYPE;
        private Label uiStatusBar;
        private UiForm_Setting uiSettingDialog;

        private void DisposeUI()
        {
            if( uiMenu_Setting != null )
            {
                uiMenu_Setting.Dispose();
                uiMenu_Setting = null;
            }
            if( uiPCBID != null )
            {
                uiPCBID.Dispose();
                uiPCBID = null;
            }
            if( uiCONNECTED != null )
            {
                uiCONNECTED.Dispose();
                uiCONNECTED = null;
            }
            if( uiNETSTATE != null )
            {
                uiNETSTATE.Dispose();
                uiNETSTATE = null;
            }
            if( uiLOTNAME != null )
            {
                uiLOTNAME.Dispose();
                uiLOTNAME = null;
            }
            if( uiPRODUCTID != null )
            {
                uiPRODUCTID.Dispose();
                uiPRODUCTID = null;
            }
            if( uiEESMODE != null )
            {
                uiEESMODE.Dispose();
                uiEESMODE = null;
            }
            if( uiEQUIPMENTSTATE != null )
            {
                uiEQUIPMENTSTATE.Dispose();
                uiEQUIPMENTSTATE = null;
            }
            if( uiPRODUCTIONTYPE != null )
            {
                uiPRODUCTIONTYPE.Dispose();
                uiPRODUCTIONTYPE = null;
            }
            if( uiStatusBar != null )
            {
                uiStatusBar.Dispose();
                uiStatusBar = null;
            }
            if( uiSettingDialog != null )
            {
                uiSettingDialog.Dispose();
                uiSettingDialog = null;
            }
        }

        private void InitializeUI()
        {
            if( uiPCBID == null )
            {
                uiPCBID = new ToolStripLabel()
                {
                    Alignment = ToolStripItemAlignment.Left,
                    Text = "PCBID",
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                    Font = new System.Drawing.Font( "굴림", 12, System.Drawing.FontStyle.Bold ),
                    BackColor = System.Drawing.Color.Coral,
                    ForeColor = System.Drawing.Color.White,
                    AutoSize = false,
                    Margin = new Padding( 3 ),
                    Size = new System.Drawing.Size( 300, height ),
                };
            }
            if( uiCONNECTED == null )
            {
                uiCONNECTED = new ToolStripLabel()
                {
                    Alignment = ToolStripItemAlignment.Left,
                    Text = "DISCONNECTED",
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                    Font = new System.Drawing.Font( "Arial", 12, System.Drawing.FontStyle.Bold ),
                    BackColor = System.Drawing.Color.Red,
                    ForeColor = System.Drawing.Color.Black,
                    AutoSize = false,
                    Margin = new Padding( 3 ),
                    Size = new System.Drawing.Size( 150, height ),
                };
            }
            if( uiNETSTATE == null )
            {
                uiNETSTATE = new UiLbl_CommState();
            }
            if( uiLOTNAME == null )
            {
                var lotname = new UiLabelLabel();
                lotname.Margin = new Padding( 3 );
                lotname.NameFont = new System.Drawing.Font( "Malgun Gothic", 12, System.Drawing.FontStyle.Bold );
                lotname.ValueFont = new System.Drawing.Font( "Malgun Gothic", 12, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic );
                lotname.Width = 260;
                lotname.NameWidth = 60;
                lotname.NameText = "LOTID";
                lotname.ValueText = "";
                lotname.Dock = DockStyle.Fill;
                //lotname.Size = new System.Drawing.Size( 300, 100 );

                uiLOTNAME = new ToolStripControlHost( lotname )
                {
                    AutoSize = false,
                    Alignment = ToolStripItemAlignment.Right,
                    Margin = new Padding( 3 ),
                    Height = height,
                };
            }
            if( uiPRODUCTID == null )
            {
                var productid = new UiLabelLabel();
                productid.Margin = new Padding( 3 );
                productid.NameFont = new System.Drawing.Font( "Malgun Gothic", 12, System.Drawing.FontStyle.Bold );
                productid.ValueFont = new System.Drawing.Font( "Malgun Gothic", 12, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic );
                productid.Width = 310;
                productid.NameWidth = 110;
                productid.NameText = "PRODUCTID";
                productid.ValueText = "";
                //productid.Size = new System.Drawing.Size( 300, 100 );
                productid.Dock = DockStyle.Fill;

                uiPRODUCTID = new ToolStripControlHost( productid )
                {
                    AutoSize = false,
                    Alignment = ToolStripItemAlignment.Right,
                    Margin = new Padding( 3 ),
                    Height = height,
                };
            }
            if( uiEQUIPMENTSTATE == null )
            {
                var equipmentstate = new UiCtrl_EquipmentState();
                equipmentstate.Margin = new Padding( 3 );
                equipmentstate.Dock = DockStyle.Fill;

                uiEQUIPMENTSTATE = new ToolStripControlHost( equipmentstate )
                {
                    AutoSize = false,
                    Alignment = ToolStripItemAlignment.Left,
                    Margin = new Padding( 3 ),
                    Height = height,
                };
            }
            if( uiEESMODE == null )
            {
                var eesmode = new UiCtrl_EESMode();
                eesmode.Margin = new Padding( 3 );
                eesmode.Dock = DockStyle.Fill;
                eesmode.OfflineChecked += async ( s, e ) => await Task.Factory.StartNew( () => SetEESMode( SV.EES.OFFLINE ) );
                eesmode.TrackinChecked += async ( s, e ) => await Task.Factory.StartNew( () => SetEESMode( SV.EES.TRACKIN ) );
                eesmode.RMSChecked += async ( s, e ) => await Task.Factory.StartNew( () => SetEESMode( SV.EES.RMS ) );

                uiEESMODE = new ToolStripControlHost( eesmode )
                {
                    AutoSize = false,
                    Alignment = ToolStripItemAlignment.Right,
                    Margin = new Padding( 3 ),
                    Height = height,
                };
            }
            if( uiPRODUCTIONTYPE == null )
            {
                var productiontype = new UiCtrl_ProductionType();
                productiontype.Margin = new Padding( 3 );
                productiontype.Dock = DockStyle.Fill;
                productiontype.MassProductionChecked += ( s, e ) => SetProductionType( SV.PRODTYPE.MASS );
                productiontype.TestProductionChecked += ( s, e ) => SetProductionType( SV.PRODTYPE.TEST );

                uiPRODUCTIONTYPE = new ToolStripControlHost( productiontype )
                {
                    AutoSize = false,
                    Alignment = ToolStripItemAlignment.Right,
                    Margin = new Padding( 3 ),
                    Height = height,
                };
            }
            if( uiMenu_Setting == null )
            {
                uiMenu_Setting = new ToolStripMenuItem( "SEMT" );
                uiMenu_Setting.Click += async ( s, e ) => await Task.Factory.StartNew( () => UiMenu_Setting_Click() );
            }
            if( uiStatusBar == null )
            {
                uiStatusBar = new Label()
                {
                    BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle,
                    Dock = System.Windows.Forms.DockStyle.Fill,
                    Font = new System.Drawing.Font( "굴림", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ( (byte)( 129 ) ) ),
                    ForeColor = System.Drawing.Color.Black,
                    BackColor = System.Drawing.Color.LightCoral,
                    Location = new System.Drawing.Point( 291, 0 ),
                    Margin = new System.Windows.Forms.Padding( 0 ),
                    Size = new System.Drawing.Size( 117, 25 ),
                    Text = GetCommStatusString(),
                    TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                };
            }
        }

        public ToolStripLabel GetUI_PCBID()
        {
            return uiPCBID;
        }

        public ToolStripLabel GetUI_CONNECTED()
        {
            return uiCONNECTED;
        }

        public UiLbl_CommState GetUI_NETSTATE()
        {
            return uiNETSTATE;
        }

        public ToolStripControlHost GetUI_LOTNAME()
        {
            return uiLOTNAME;
        }

        public ToolStripControlHost GetUI_PRODUCTID()
        {
            return uiPRODUCTID;
        }

        public ToolStripControlHost GetUI_EQUIPMENTSTATE()
        {
            return uiEQUIPMENTSTATE;
        }

        public ToolStripControlHost GetUI_EESMODE()
        {
            return uiEESMODE;
        }

        public ToolStripControlHost GetUI_PRODUCTIONTYPE()
        {
            return uiPRODUCTIONTYPE;
        }

        public ToolStripMenuItem GetUI_SettingMenu()
        {
            return uiMenu_Setting;
        }

        public Label GetUI_StatusBar()
        {
            return uiStatusBar;
        }

        private void UpdateUI_Connected()
        {
            sync.BeginInvoke( new Action( () =>
            {
                uiCONNECTED.Text = isConnected ? "CONNECTED" : "DISCONNECTED";
                uiCONNECTED.BackColor = isConnected ? System.Drawing.Color.DeepSkyBlue : System.Drawing.Color.Red;
            } ) );
        }

        private void UpdateUI_StatusBar()
        {
            uiStatusBar.BeginInvoke( new Action( () =>
            {
                uiStatusBar.BackColor = isConnected ? System.Drawing.Color.ForestGreen : System.Drawing.Color.LightCoral;
                uiStatusBar.Text = GetCommStatusString();
            } ) );
        }

        public string GetCommStatusString()
        {
            return $"[LOTID = {PV.Get().CURLOTNAME}] | [PRODUCTID = {PV.Get().CURPRODUCTID}]";
        }

        private void UiMenu_Setting_Click()
        {
            sync.BeginInvoke( new Action( () =>
            {
                //SemtMesLogger.Info( "[UI] Setting Button Clicked" );
                if( uiSettingDialog == null )
                {
                    uiSettingDialog = new UiForm_Setting();
                    uiSettingDialog.TopMost = true;
                    uiSettingDialog.StartPosition = FormStartPosition.CenterParent;
                    uiSettingDialog.NetworkAdapterName = SV.Get().NET_NAME;
                    uiSettingDialog.UseMES = SV.Get().UseMES;
                    uiSettingDialog.IP = SV.Get().IPADDRESS;
                    uiSettingDialog.PORT = SV.Get().PORT;
                    uiSettingDialog.Applied += ( s, e1 ) =>
                    {
                        if( !( s is UiForm_Setting s1 ) )
                            return;

                        var mesUseChanged = false;
                        var portChanged = false;

                        SV.Get().NET_NAME = s1.NetworkAdapterName;
                        if( SV.Get().UseMES != s1.UseMES )
                        {
                            mesUseChanged = true;
                        }
                        SV.Get().UseMES = s1.UseMES;
                        if( SV.Get().PORT != s1.PORT )
                        {
                            portChanged = true;
                        }
                        SV.Get().PORT = s1.PORT;
                        SV.Get().IPADDRESS = SocketReference.GetLocalIPAddress( SV.Get().NET_NAME );
                        SV.Set();

                        if( SV.Get().UseMES )
                        {
                            if( portChanged || mesUseChanged )
                            {
                                OnNotice( "[MES] Socket : [Restart]" );
                                DisposeSocket();
                                InitializeSocket();
                            }
                            if( mesUseChanged )
                            {
                                OnMESModeChanged( true );
                            }
                        }
                        else
                        {
                            OnNotice( "[MES] Socket : [End]" );
                            DisposeSocket();

                            OnMESModeChanged( false );
                        }


                        //SemtMesLogger.Info1( "SV Changed", $"USE_MES = {SV.Get().UseMES}, PORT = {SV.Get().PORT}" );
                    };
                }
                uiSettingDialog.UseMES = SV.Get().UseMES;
                uiSettingDialog.IP = SV.Get().IPADDRESS;
                uiSettingDialog.PORT = SV.Get().PORT;
                uiSettingDialog.Focus();
                uiSettingDialog.Select();
                if( !uiSettingDialog.Visible )
                {
                    uiSettingDialog.ShowDialog();
                }
            } ) );
        }

        private void UpdateUI_PCBID( string barcode )
        {
            sync.BeginInvoke( new Action( () =>
            {
                uiPCBID.Text = barcode;
                //SemtMesLogger.Info1( "UPDATE UI", $"PCBID = {barcode}" );
            } ) );
        }

        private void UpdateUI_NETSTATE( bool connected )
        {
            isConnected = connected;
            UpdateUI_Connected();
            UpdateUI_StatusBar();
            //SemtMesLogger.Info1( "UPDATE UI", $"LINK = {connected}" );
        }

        private void UpdateUI_LOTNAME( string lotname )
        {
            PV.Get().CURLOTNAME = lotname;
            UpdateUI_StatusBar();
            //SemtMesLogger.Info1( "UPDATE UI", $"LOTNAME = {lotname}" );
        }

        private void UpdateUI_PRODUCTID( string productid )
        {
            PV.Get().CURPRODUCTID = productid;
            UpdateUI_StatusBar();
            //SemtMesLogger.Info1( "UPDATE UI", $"PRODUCTID = {productid}" );
        }

        private void UpdateUI_EQUIPMENTSTATE()
        {
            var mode = UiCtrl_EquipmentState.STA.IDLE;
            switch( PV.Get().EQUIPMENTSTATE )
            {
                case PV.EQST.IDLE:
                    mode = UiCtrl_EquipmentState.STA.IDLE;
                    break;
                case PV.EQST.RUN:
                    mode = UiCtrl_EquipmentState.STA.RUN;
                    break;
                case PV.EQST.STOP:
                    mode = UiCtrl_EquipmentState.STA.STOP;
                    break;
                case PV.EQST.SUDDENSTOP:
                    mode = UiCtrl_EquipmentState.STA.SSTOP;
                    break;
                default:
                    mode = UiCtrl_EquipmentState.STA.IDLE;
                    break;
            }
            if( !( uiEQUIPMENTSTATE.Control is UiCtrl_EquipmentState control ) )
                return;
            control.SetMode( mode );

            //SemtMesLogger.Info1( $"UPDATE UI", $"EQUIPMENTSTATE = {mode}" );
        }

        private void UpdateUI_EESMODE( SV.EES mode )
        {
            if( !( uiEESMODE.Control is UiCtrl_EESMode eesmode ) )
                return;
            eesmode.SetMode( mode );

            //SemtMesLogger.Info1( $"UPDATE UI", $"EESMODE = {mode}" );
        }

        private void UpdateUI_PRODUCTIONTYPE( SV.PRODTYPE type )
        {
            if( !( uiPRODUCTIONTYPE.Control is UiCtrl_ProductionType productiontype ) )
                return;
            productiontype.SetType( type );

            //SemtMesLogger.Info1( $"[UPDATE UI] ", $"PRODUCTION_TYPE = {type}" );
        }
    }
}
