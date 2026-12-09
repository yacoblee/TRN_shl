using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;
using TSM_Reflow.Login;
using TSM_Reflow.Controls;

namespace TSM_Reflow.Environment
{
    public partial class AccountForm : Form
    {
        private Main _Main;
        private PREF _Properties;

        //private Dictionary<string, Dictionary<string, string>> _Users;
        private Dictionary<string, string> _Managers;
        private Dictionary<string, string> _OperatorsEx;
        private Dictionary<string, string> _Operators;

        private int _AccountType;

        public AccountForm( Main main, int usertype )
        {
            InitializeComponent();

            _Main = main;
            _AccountType = usertype;
            _Properties = PREF.Get();

            InitializeAccountData();
            InitializeCbx();

            //setOperatorComboType();
            //initAddUsers();
        }

        protected override bool ProcessCmdKey( ref Message msg, Keys keyData )
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if( !ret )
            {
                if( keyData == ( Keys.Escape ) )
                {
                    this.Close();
                    this.Dispose();
                    return true;
                }
                else if( keyData == ( Keys.F1 ) )
                {
                    Main.ShowDialog_Help( 6 );
                }
            }
            return ret;
        }

        private void InitializeAccountData()
        {
            //_Users = PREF.Get().Users;

            if( PREF.Get().Users == null )
            {
                PREF.Get().Users = new Dictionary<string, Dictionary<string, string>>();
            }

            if( PREF.Get().Users.ContainsKey( "Manager" ) )
            {
                _Managers = PREF.Get().Users["Manager"];
            }
            else
            {
                _Managers = new Dictionary<string, string>();
            }

            if( PREF.Get().Users.ContainsKey( "Operator Ex" ) )
            {
                _OperatorsEx = PREF.Get().Users["Operator Ex"];
            }
            else
            {
                _OperatorsEx = new Dictionary<string, string>();
            }

            if( PREF.Get().Users.ContainsKey( "Operator" ) )
            {
                _Operators = PREF.Get().Users["Operator"];
            }
            else
            {
                _Operators = new Dictionary<string, string>();
            }
        }

        private void InitializeCbx()
        {
            uiCbx_NewAccount.Items.Clear();
            cbxEditAccountLV.Items.Clear();
            uiCbx_DelAccount.Items.Clear();

            switch( _AccountType )
            {
                case LoginForm.USERTYPE_MANAGER:
                    {
                        InitializeCbx_Manager();
                    }
                    break;
                case LoginForm.USERTYPE_OPERATOR_EX:
                    {
                        InitializeCbx_OperatorEx();
                    }
                    break;
                case LoginForm.USERTYPE_OPERATOR:
                    {
                        InitializeCbx_Operator();
                    }
                    break;
            }

            uiCbx_NewAccount.SelectedIndex = 0;
            cbxEditAccountLV.SelectedIndex = 0;
        }

        private string GetSelectedAccountData( bool isEdit )
        {
            string s = isEdit ? cbxEditAccountLV.SelectedItem.ToString() : uiCbx_NewAccount.SelectedItem.ToString();

            if( _Properties.LanguageName.Equals( "Korean" ) )
            {
                if( s.Equals( Langs.MANAGER ) ) s = "Manager";
                else if( s.Equals( Langs.OPERATOR_EX ) ) s = "Operator Ex";
                else s = "Operator";
            }

            return s;
        }

        private void InitializeCbx_Operator()
        {
            uiCbx_NewAccount.Items.Add( Langs.OPERATOR );

            cbxEditAccountLV.Items.Add( Langs.OPERATOR );

            foreach( string s in _Operators.Keys )
                uiCbx_DelAccount.Items.Add( s );
        }

        private void InitializeCbx_OperatorEx()
        {
            uiCbx_NewAccount.Items.Add( Langs.OPERATOR_EX );
            uiCbx_NewAccount.Items.Add( Langs.OPERATOR );

            cbxEditAccountLV.Items.Add( Langs.OPERATOR_EX );
            cbxEditAccountLV.Items.Add( Langs.OPERATOR );

            foreach( string s in _OperatorsEx.Keys )
                uiCbx_DelAccount.Items.Add( s );
            foreach( string s in _Operators.Keys )
                uiCbx_DelAccount.Items.Add( s );
        }

        private void InitializeCbx_Manager()
        {
            uiCbx_NewAccount.Items.Add( Langs.MANAGER );
            uiCbx_NewAccount.Items.Add( Langs.OPERATOR_EX );
            uiCbx_NewAccount.Items.Add( Langs.OPERATOR );

            cbxEditAccountLV.Items.Add( Langs.MANAGER );
            cbxEditAccountLV.Items.Add( Langs.OPERATOR_EX );
            cbxEditAccountLV.Items.Add( Langs.OPERATOR );

            foreach( string s in _Managers.Keys )
                uiCbx_DelAccount.Items.Add( s );
            foreach( string s in _OperatorsEx.Keys )
                uiCbx_DelAccount.Items.Add( s );
            foreach( string s in _Operators.Keys )
                uiCbx_DelAccount.Items.Add( s );
        }

        public void RegisterAccount( string key, string value, bool isModify )
        {
            if( PREF.Get().Users.ContainsKey( GetSelectedAccountData( isModify ) ) )
            {
                var h = PREF.Get().Users[GetSelectedAccountData(isModify)];

                if( h.ContainsKey( key ) )
                {
                    h[key] = value;
                }
                else
                {
                    h.Add( key, value );
                }

                if( isModify )
                {
                    string message = Langs.MESSAGE_MODIFIED_COMPLETE;
                    MessageBox.Show( message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Information );
                }
            }
            else
            {
                if( GetSelectedAccountData( isModify ).Equals( "Manager" ) )
                {
                    _Managers.Add( key, value );
                    PREF.Get().Users.Add( "Manager", _Managers );
                }
                else if( GetSelectedAccountData( isModify ).Equals( "Operator Ex" ) )
                {
                    _OperatorsEx.Add( key, value );
                    PREF.Get().Users.Add( "Operator Ex", _OperatorsEx );
                }
                else if( GetSelectedAccountData( isModify ).Equals( "Operator" ) )
                {
                    _Operators.Add( key, value );
                    PREF.Get().Users.Add( "Operator", _Operators );
                }
            }

            //PREF.Get().Users = _Users;
            PREF.Set();
        }

        private void ChangeLanguage()
        {
            this.Text = Langs.MENU_PRODUCTION_CONTROL_USER_SETTINGS;

            TabControl_ProductionControl_UserAccount_New.Text = Langs.USER_ACCOUNT_NEW;
            TabControl_ProductionControl_UserAccount_Modify.Text = Langs.USER_ACCUUNT_MODIFY;
            TabControl_ProductionControl_UserAccount_Delete.Text = Langs.USER_ACCOUNT_DELETE;

            lblCreate_LV.Text = Langs.USER_ACCOUNT_LEVEL;
            lblCreate_ID.Text = Langs.USER_ACCOUNT_USER_NAME;
            lblCreate_PW.Text = Langs.USER_ACCOUNT_PASSWORD;
            lblCreate_ConfirmPW.Text = Langs.USER_ACCOUNT_PASSWORD_CONFIRM;

            lblEdit_CurLV.Text = Langs.USER_ACCOUNT_LEVEL;
            lblEdit_CurID.Text = Langs.USER_ACCOUNT_USER_NAME;
            lblEdit_CurPW.Text = Langs.USER_ACCOUNT_CURRENT_PASSWORD;
            lblEdit_NewPW.Text = Langs.USER_ACCOUNT_NEW_PASSWORD;

            lblDelete_SelectID.Text = Langs.USER_ACCOUNT_SELECTE_ACCOUNT;

            uiBtn_Register.Text = Langs.USER_ACCOUNT_BUTTON_REG;
            uiBtn_Edit.Text = Langs.USER_ACCOUNT_BUTTON_MODIFY;
            uiBtn_Delete.Text = Langs.USER_ACCOUNT_BUTTON_DELETE;

            uiBtn_Cancel.Text = Langs.BUTTON_CLOSE;
        }

        #region Private Event Handler

        private void uiBtn_Cancel_Click( object sender, EventArgs e )
        {
            this.Close();
            this.Dispose();
        }

        private void uiBtn_Register_Click( object sender, EventArgs e )
        {
            var lv = GetSelectedAccountData(false);

            if( txtRegi_ID.Text.Length > 0 && txtRegi_PW.Text.Length > 0 )
            {
                if( lv.Equals( "Manager" ) )
                {
                    if( _Managers != null )
                    {
                        if( !_Managers.ContainsKey( txtRegi_ID.Text ) && !_Operators.ContainsKey( txtRegi_ID.Text ) && !_Properties.AdminID.Equals( txtRegi_ID.Text ) )
                        {
                            if( txtRegi_PW.Text.Equals( txtRegi_ConfirmPW.Text ) )
                            {
                                RegisterAccount( txtRegi_ID.Text, txtRegi_PW.Text, false );

                                txtRegi_ID.Clear();
                                txtRegi_PW.Clear();
                                txtRegi_ConfirmPW.Clear();

                                ShowMsg_RegisterCompleted();
                            }
                            else
                            {
                                ShowMsg_InvalidPW();
                            }
                        }
                        else
                        {
                            ShowMsg_AlreadyExists();
                        }
                    }
                }
                else if( lv.Equals( "Operator Ex" ) )
                {
                    if( !_OperatorsEx.ContainsKey( txtRegi_ID.Text ) && !_Managers.ContainsKey( txtRegi_ID.Text ) && !_Properties.AdminID.Equals( txtRegi_ID.Text ) )
                    {
                        if( txtRegi_PW.Text.Equals( txtRegi_ConfirmPW.Text ) )
                        {
                            RegisterAccount( txtRegi_ID.Text, txtRegi_PW.Text, false );

                            txtRegi_ID.Clear();
                            txtRegi_PW.Clear();
                            txtRegi_ConfirmPW.Clear();

                            ShowMsg_RegisterCompleted();
                        }
                        else
                        {
                            ShowMsg_InvalidPW();
                        }
                    }
                    else
                    {
                        ShowMsg_AlreadyExists();
                    }
                }
                else if( lv.Equals( "Operator" ) )
                {
                    if( !_Operators.ContainsKey( txtRegi_ID.Text )
                        && !_Managers.ContainsKey( txtRegi_ID.Text )
                        && !_Properties.AdminID.Equals( txtRegi_ID.Text ) )
                    {
                        if( txtRegi_PW.Text.Equals( txtRegi_ConfirmPW.Text ) )
                        {
                            RegisterAccount( txtRegi_ID.Text, txtRegi_PW.Text, false );

                            txtRegi_ID.Clear();
                            txtRegi_PW.Clear();
                            txtRegi_ConfirmPW.Clear();

                            ShowMsg_RegisterCompleted();
                        }
                        else
                        {
                            ShowMsg_InvalidPW();
                        }
                    }
                    else
                    {
                        ShowMsg_AlreadyExists();
                    }
                }
            }
            else
            {
                ShowMsg_InvalidInfo();
            }

            InitializeCbx();
        }

        private static void ShowMsg_AlreadyExists()
        {
            var message = Langs.MESSAGE_THE_SAME_USER_NAME_ALREADY_EXISTS;
            MessageBox.Show( message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Information );
        }

        private static void ShowMsg_RegisterCompleted()
        {
            var message = Langs.MESSAGE_ADD_OPERATOR_TO_COMPLEATE;
            MessageBox.Show( message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Information );
        }

        private void uiBtn_Edit_Click( object sender, EventArgs e )
        {
            if( string.IsNullOrEmpty( txtEdit_ID.Text ) )
            {
                ShowMsg_EnterID();
                return;
            }
            if( string.IsNullOrEmpty( txtEdit_CurPW.Text ) || string.IsNullOrEmpty( txtEdit_NewPW.Text ) )
            {
                ShowMsg_InvalidInfo();
                return;
            }

            var id = txtEdit_ID.Text;

            if( _Managers != null || _OperatorsEx != null || _Operators != null )
            {
                if( cbxEditAccountLV.Text == Langs.MANAGER )
                {
                    if( !_Managers.ContainsKey( id ) )
                    {
                        UpdateUI_ClearIDPW();
                        return;
                    }
                    if( _Managers[id] != txtEdit_CurPW.Text )
                    {
                        ShowMsg_InvalidPW();
                        return;
                    }
                    var result = ShowMsg_ConfirmToEdit();
                    if( result == DialogResult.Yes )
                    {
                        _Managers.Remove( id );
                        RegisterAccount( txtEdit_ID.Text, txtEdit_NewPW.Text, true );

                        txtEdit_ID.Clear();
                        txtEdit_CurPW.Clear();
                        txtEdit_NewPW.Clear();
                    }
                }
                else if( cbxEditAccountLV.Text == Langs.OPERATOR_EX )
                {
                    if( !_OperatorsEx.ContainsKey( id ) )
                    {
                        UpdateUI_ClearIDPW();
                        return;
                    }
                    if( _OperatorsEx[id] != txtEdit_CurPW.Text )
                    {
                        ShowMsg_InvalidPW();
                        return;
                    }
                    var result = ShowMsg_ConfirmToEdit();
                    if( result == DialogResult.Yes )
                    {
                        _OperatorsEx.Remove( id );
                        RegisterAccount( txtEdit_ID.Text, txtEdit_NewPW.Text, true );

                        txtEdit_ID.Clear();
                        txtEdit_CurPW.Clear();
                        txtEdit_NewPW.Clear();
                    }
                }
                else
                {
                    if( !_Operators.ContainsKey( id ) )
                    {
                        UpdateUI_ClearIDPW();
                        return;
                    }
                    if( _Operators[id] != txtEdit_CurPW.Text )
                    {
                        ShowMsg_InvalidPW();
                        return;
                    }
                    var result = ShowMsg_ConfirmToEdit();
                    if( result == DialogResult.Yes )
                    {
                        _Operators.Remove( id );
                        RegisterAccount( txtEdit_ID.Text, txtEdit_NewPW.Text, true );

                        txtEdit_ID.Clear();
                        txtEdit_CurPW.Clear();
                        txtEdit_NewPW.Clear();
                    }
                }
            }

            InitializeCbx();
        }

        private void UpdateUI_ClearIDPW()
        {
            ShowMsg_NoRegistered();

            txtEdit_ID.SelectAll();
            txtEdit_CurPW.Clear();
            txtEdit_NewPW.Clear();
        }

        private static DialogResult ShowMsg_ConfirmToEdit()
        {
            var message = Langs.MESSAGE_REALLY_WANT_TO_EDIT_IT;
            var result = MessageBox.Show( message, "TSM_Reflow", System.Windows.Forms.MessageBoxButtons.YesNo, MessageBoxIcon.Question );
            return result;
        }

        private void ShowMsg_EnterID()
        {
            var message = Langs.MESSAGE_PLEASE_ENTER_THE_ID;
            MessageBox.Show( message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Information );
        }

        private void ShowMsg_NoRegistered()
        {
            var message = Langs.MESSAGE_ITS_NAME_IS_NOT_REGISTERED;
            MessageBox.Show( message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Information );
        }

        private void ShowMsg_InvalidPW()
        {
            var message = Langs.MESSAGE_PASSWORD_YOU_ENTERED_DO_NOT_MATCH_PLEASE_CHECK;
            MessageBox.Show( message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Error );
        }

        private void ShowMsg_InvalidInfo()
        {
            var message = Langs.MESSAGE_USERNAME_OR_PASSWORD_IS_NOT_CORRECT;
            MessageBox.Show( message, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Information );
        }

        private void uiBtn_Delete_Click( object sender, EventArgs e )
        {
            string message = "";
            if( uiCbx_DelAccount.SelectedItem != null && uiCbx_DelAccount.SelectedItem.ToString().Length > 0 )
            {
                string id = uiCbx_DelAccount.SelectedItem.ToString();

                if( !id.Equals( "" ) && id.Length > 0 && !_Properties.SetUserID.Equals( id ) )
                {
                    message = Langs.MESSAGE_REALLY_WANT_TO_DELETE_IT;
                    if( MessageBox.Show( message, "TSM_Reflow", System.Windows.Forms.MessageBoxButtons.YesNo, MessageBoxIcon.Question ) == DialogResult.Yes )
                    {
                        if(_Managers.ContainsKey( id ) )
                        {
                            _Managers.Remove( id );
                        }

                        if(_OperatorsEx.ContainsKey( id ) )
                        {
                            _OperatorsEx.Remove( id );
                        }

                        if(_Operators.ContainsKey( id ) )
                        {
                            _Operators.Remove( id );
                        }
                        message = Langs.MESSAGE_DELETE_TO_COMPLETE;
                        MessageBox.Show( message, "TSM_Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Information );
                    }

                }
            }

            uiCbx_DelAccount.Text = "";
            InitializeCbx();

            PREF.Set();
        }

        private void UserAccountDialog_Shown( object sender, EventArgs e )
        {
            ChangeLanguage();
        }

        #endregion
    }
}