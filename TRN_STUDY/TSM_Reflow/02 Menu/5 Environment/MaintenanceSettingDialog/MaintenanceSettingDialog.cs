using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using NamkangControls;
using System.Text;
using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class MaintenanceSettingDialog : Form
    {
        public event TEvent Applied;
        private const int LENGTH = 10;

        private Main _main;
        private Timer _closeTimer;
        private int _closeCount;

        private TextBox[] uiTbx_Messages = new TextBox[LENGTH];
        private UiDateTimePicker[] uiDateTimePickers = new UiDateTimePicker[LENGTH];
        private CheckBox[] uiEnables = new CheckBox[LENGTH];

        public MaintenanceSettingDialog( Main main )
        {
            InitializeComponent();

            this._main = main;

            InitializeCloseTimer();
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            UpdateUI();
        }

        protected override void OnShown( EventArgs e )
        {
            base.OnShown( e );

            Text = Langs.MAINTENANCE_MESSAGE_SET_TIME;

            uiLbl_Main.Text = Langs.MAINTENANCE_MESSAGE;
            uiLbl_Message.Text = Langs.MAINTENANCE_MESSAGE;
            uiLbl_SetTime.Text = Langs.MAINTENANCE_MESSAGE_SET_TIME;

            uiBtn_OK.Text = Langs.BUTTON_OK;
            uiBtn_NG.Text = Langs.BUTTON_CANCEL;

        }

        protected override bool ProcessCmdKey( ref Message msg, Keys keyData )
        {
            bool ret = base.ProcessCmdKey( ref msg, keyData );
            if( !ret )
            {
                if( keyData == (Keys.Enter) )
                {
                    UpdateData();
                    StartCloseTimer();
                    return true;
                }
                if( keyData == (Keys.Escape) )
                {
                    Close();
                    Dispose();
                    return true;
                }
                else if( keyData == (Keys.F1) )
                {
                    Main.ShowDialog_Help( 5 );
                }
            }
            return ret;
        }

        private void uiBtn_Apply_Click( object sender, EventArgs e )
        {
            UpdateData();
            Applied?.Invoke( this );
            StartCloseTimer();
        }

        private void uiBtn_Cancel_Click( object sender, EventArgs e )
        {
            Close();
            Dispose();
        }

        private void InitializeCloseTimer()
        {
            _closeTimer = new Timer();
            _closeTimer.Interval = 100;
            _closeTimer.Enabled = false;
            _closeTimer.Tick += delegate
            {
                if( _closeCount == 4 || _main._plcPort.IsEmptyWriteCommands() )
                {
                    _closeTimer.Enabled = false;
                    this.Close();
                    this.Dispose();
                }
                else
                {
                    _closeCount++;
                }
            };
        }

        private void StartCloseTimer()
        {
            _closeCount = 0;
            _closeTimer.Enabled = true;
        }

        private void UpdateData()
        {
            for( int i = 0; i < LENGTH; i++ )
            {
                PREF.Get().MaintenanceMsgs[i] = uiTbx_Messages[i].Text;
                PREF.Get().MaintenanceDate[i] = uiDateTimePickers[i].Value;
                PREF.Get().MaintenanceEnables[i] = uiEnables[i].Checked;
            }
            PREF.Set();

            //_main?.SerialPortPlc?.Update( REF.PLC.SV_MAINTENANCE_SETTING_TIME, GetSettingTimes() );
        }

        private void UpdateUI()
        {
            for( var i = 0; i < LENGTH; i++ )
            {
                uiDateTimePickers[i] = customPanel6.Controls[$"uiDateTimePicker{i + 1}"] as UiDateTimePicker;
                uiDateTimePickers[i].Value = PREF.Get().MaintenanceDate[i];

                uiTbx_Messages[i] = customPanel6.Controls[$"textMessage{i + 1}"] as TextBox;
                uiTbx_Messages[i].Text = PREF.Get().MaintenanceMsgs[i];

                uiEnables[i] = customPanel6.Controls[$"checkBox{i + 1}"] as CheckBox;
                uiEnables[i].TabIndex = i;
                uiEnables[i].CheckedChanged += ( s, e ) =>
                {
                    var obj = s as CheckBox;
                    var idx = obj.TabIndex;
                    var chk = obj.Checked;

                    uiDateTimePickers[idx].Enabled = chk;
                    uiTbx_Messages[idx].Enabled = chk;
                };
                uiEnables[i].Checked = PREF.Get().MaintenanceEnables[i];
            }
        }

        //private string GetSettingTimes()
        //{
        //    var now = DateTime.Now;
        //    var times = new StringBuilder();

        //    for( var i = 0; i < LENGTH; i++ )
        //    {
        //        var diff = uiDateTimePickers[i].Value.Subtract(now);
        //        if( diff.TotalHours < 0 )
        //            times.Append( (diff.TotalHours + 0.5).ToHex() );
        //    }

        //    return times.ToString();
        //}
    }
}
