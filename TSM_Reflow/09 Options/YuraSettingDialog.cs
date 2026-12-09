using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using System.Collections;
using TsmReference;

namespace TSM_Reflow.YURA
{
    public partial class YuraSettingDialog : Form
    {
        private Main main;

        private Timer closeTimer;
        private int closeCount;

        Main.YURA_INSERT_TIME _yuraInsertTime =  Main.YURA_INSERT_TIME.EXIT;

        public YuraSettingDialog( Main main )
        {
            InitializeComponent();

            this.main = main;
            UpdateUI();

            closeTimer = new Timer();
            closeTimer.Interval = 500;
            closeTimer.Enabled = false;
            closeTimer.Tick += delegate
            {
                if( closeCount == 3 || main._plcPort.IsEmptyWriteCommands() )
                {
                    closeTimer.Enabled = false;
                    closeTimer.Dispose();
                    closeTimer = null;

                    main?.AutoSaveSettings();
                    main?.YURA_ProcessInserting();

                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    closeCount++;
                }
            };
        }

        private void UpdateUI()
        {
            //textYuraIPAddress.Text = Preference.Get().YRAServerIP;
            uiTxt_IP.Text = main.YURA_ServerIP;
            uiTxt_Port.SetValue( main.YURA_ServerPort/*Preference.Get().YURAServerPort*/ );

            uiChk_UseNet.Checked = main.YURA_IsNetworkUse;// Preference.Get().UseYuraNetwork;
            uiChk_UsePlc.Checked = main.YURA_IsPLCCheckUse;// Preference.Get().UseCheckPLC;
            uiChk_UsePlc.Enabled = !uiChk_UseNet.Checked;

            uiTxt_ProcCode.Text = main.YURA_CompanyNo;// Preference.Get().YURAMakerNumber;

            if( main.YURA_InsertCode == 0 || main.YURA_SelectCode == 0 )
            {
                uiTxt_SelectCode.SetValue( PREF.Get().YURASelectCrtd );
                uiTxt_InsertCode.SetValue( PREF.Get().YURAInserCrtd );
            }
            else
            {
                uiTxt_SelectCode.SetValue( main.YURA_SelectCode );
                uiTxt_InsertCode.SetValue( main.YURA_InsertCode );
            }

            uiTxt_ArrayCount.SetValue( main.YURA_ArrayCount/*Preference.Get().YURAArrayCount*/ );

            _yuraInsertTime = main.YURA_InsertTime;
            switch( _yuraInsertTime )
            {
                case Main.YURA_INSERT_TIME.ENTRY:
                    uiRbx_InsertTimeWhenEntry.Checked = true;
                    break;
                case Main.YURA_INSERT_TIME.EXIT:
                    uiRbx_InsertTimeWhenExit.Checked = true;
                    break;
                default:
                    uiRbx_InsertTimeWhenEntry.Checked = true;
                    break;
            }
            // Unrelated to the job.
            uiTbx_BcdNo.Text = PREF.Get().YURA_BarcodeDigit.ToString();

            if( PREF.Get().YURA_Phase == 0 )
                PREF.Get().YURA_Phase = 1;
            uiCmb_Phase.Text = PREF.Get().YURA_Phase.ToString();

            uiChk_UseCompress.Checked = PREF.Get().YURA_UseCompress;
            uiTxt_ProcSelectCode.Text = PREF.Get().YURA_ProcSelectCode;
            uiTxt_ProcInsertCode.Text = PREF.Get().YURA_ProcInsertCode;
            uiTxt_EQID.Text = PREF.Get().YURA_EqId;
            uiGrp_SerbiaOption.Visible = uiChk_CMCLine.Checked = PREF.Get().YURA_IsCMCLine_Serbia;
            uiChk_BDLine.Checked = PREF.Get().YURA_IsBDLine;

            UpdateUI_ProcSelect();
        }

        public void UpdateUI_ProcSelect()
        {
            uiTxt_ProcValidNum.Text = PREF.Get().YURA_ProcValidNum;
            uiChk_UseProcCheck.Checked = PREF.Get().YURA_UseProcCheck;
        }

        private bool UpdateData()
        {
            main.YURA_ServerIP = PREF.Get().YRAServerIP = uiTxt_IP.Text;
            PREF.Get().YURAServerPort = main.YURA_ServerPort = uiTxt_Port.GetIntValue();
            PREF.Get().UseYuraNetwork = main.YURA_IsNetworkUse = uiChk_UseNet.Checked;
            PREF.Get().YURAMakerNumber = main.YURA_CompanyNo = uiTxt_ProcCode.Text;
            PREF.Get().YURASelectCrtd = main.YURA_SelectCode = uiTxt_SelectCode.GetIntValue();
            PREF.Get().YURAInserCrtd = main.YURA_InsertCode = uiTxt_InsertCode.GetIntValue();
            if( !uiTxt_ArrayCount.HasError )
            {
                PREF.Get().YURAArrayCount = main.YURA_ArrayCount = uiTxt_ArrayCount.GetIntValue();
            }
            PREF.Get().UseCheckPLC = main.YURA_IsPLCCheckUse = uiChk_UsePlc.Checked;
            PREF.Get().SendTime_qualityInfo = main.YURA_InsertTime = _yuraInsertTime;
            PREF.Get().YURA_BarcodeDigit = uiTbx_BcdNo.Text.ToInt();
            PREF.Get().YURA_Phase = uiCmb_Phase.Text.ToInt();
            PREF.Get().YURA_UseCompress = uiChk_UseCompress.Checked;
            PREF.Get().YURA_ProcSelectCode = uiTxt_ProcSelectCode.Text.Trim();
            PREF.Get().YURA_ProcInsertCode = uiTxt_ProcInsertCode.Text.Trim();
            PREF.Get().YURA_ProcValidNum = uiTxt_ProcValidNum.Text.Trim();
            PREF.Get().YURA_UseProcCheck = uiChk_UseProcCheck.Checked;
            PREF.Get().YURA_EqId = uiTxt_EQID.Text.Trim();
            PREF.Get().YURA_IsCMCLine_Serbia = uiChk_CMCLine.Checked;
            PREF.Get().YURA_IsBDLine = uiChk_BDLine.Checked;
            PREF.Set();

            return true;
        }

        private void uiBtn_Cancel_Click( object sender, EventArgs e )
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void uiBtn_Apply_Click( object sender, EventArgs e )
        {
            if( UpdateData() )
            {
                string value = "0000";
                if( PREF.Get().SetUseScanner )
                { // PLC 2, USE 1, No Use 0
                    if( PREF.Get().UseYuraNetwork )
                    {
                        value = "0001";
                    }
                    else if( PREF.Get().UseCheckPLC )
                    {
                        value = "0002";
                    }
                }
                main._plcPort.Write( (int)DM.D5549_SV_BRCD_USE, value );
                //Console.WriteLine( "[PLC] D5549 (Use Scanner) <-- {0}", value );

                this.Cursor = System.Windows.Forms.Cursors.WaitCursor;

                uiBtn_Apply.Text = Langs.TRANSFERRING_DATA;
                uiBtn_Apply.ForeColor = Color.Red;
                uiBtn_Apply.Click -= uiBtn_Apply_Click;

                closeCount = 0;
                closeTimer.Enabled = true;
            }
        }

        private void YURASettingDialog_Shown( object sender, EventArgs e )
        {
            uiLbl_IP.Text = Langs.YURA_SERVER_IP;
            uiLbl_Port.Text = Langs.YURA_SERVER_PORT;
            uiLbl_UseNet.Text = Langs.YURA_SERVER_NETWORK_USE;
            uiLbl_ProcCode.Text = Langs.YURA_SERVER_MARK_NUMBER;
            uiLbl_SelectCode.Text = Langs.YURA_SERVER_SELECT_CODE;
            uiLbl_InsertCode.Text = Langs.YURA_SERVER_INSERT_CODE;
            uiLbl_Phase.Text = Langs.YURA_PHASE;
            uiLbl_UseCompress.Text = Langs.YURA_USE_COMPRESS;
            uiLbl_ProcSelectCode.Text = Langs.YURA_PROC_SELECT_CODE;
            uiLbl_ProcInsertCode.Text = Langs.YURA_PROC_INSERT_CODE;
            uiLbl_ProcValidNum.Text = Langs.YURA_PROC_VALID_NUM;
            uiLbl_UseProcCheck.Text = Langs.YURA_PROC_CHECK;
            uiLbl_EQID.Text = Langs.YURA_EQID;

            uiRbx_InsertTimeWhenEntry.Text = Langs.YURA_INSERT_WHEN_ENTR;
            uiRbx_InsertTimeWhenExit.Text = Langs.YURA_INSERT_WHEN_EXIT;

            uiBtn_Apply.Text = Langs.BUTTON_OK;
            uiBtn_Cancel.Text = Langs.BUTTON_CANCEL;
        }

        private void uiChk_UseNet_CheckedChanged( object sender, EventArgs e )
        {
            uiChk_UsePlc.Enabled = !uiChk_UseNet.Checked;
        }

        private void uiRbx_InsertTimeWhenEntry_Click( object sender, EventArgs e )
        {
            _yuraInsertTime = Main.YURA_INSERT_TIME.ENTRY;
        }

        private void uiRbx_InsertTimeWhenExit_Click( object sender, EventArgs e )
        {
            _yuraInsertTime = Main.YURA_INSERT_TIME.EXIT;
        }

        private void uiChk_CMCLine_CheckedChanged( object sender, EventArgs e )
        {
            uiGrp_SerbiaOption.Visible = uiChk_CMCLine.Checked;
        }
    }
}
