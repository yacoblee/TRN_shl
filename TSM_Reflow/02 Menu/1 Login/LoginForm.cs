using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using TSM_Reflow.Controls;

using TsmReference;

namespace TSM_Reflow.Login
{
    public partial class LoginForm : Form
    {
        public static bool Login { get; set; }
        public int UserType { get { return usertype; } set { usertype = value; } }

        public const int USERTYPE_NA = 0;
        public const int USERTYPE_MANAGER = 1;
        public const int USERTYPE_OPERATOR = 2;
        public const int USERTYPE_OPERATOR_EX = 3;

        private Dictionary<string, string> _managers;
        private Dictionary<string, string> _operators;
        private Dictionary<string, string> _OperatorsEx;
        private Main _main;
        private PREF _properties; // private static string _filepath = "Settings\\Reflow.dat";
        private int usertype = 0;

        private IRF _iRf;

        public LoginForm(Main main, PREF p)
        {
            InitializeComponent();

            _iRf = _main = main;
            _properties = p;
        }

        #region Private Event Handler

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    Apply();
                    return true;
                }
                if (keyData == (Keys.Escape))
                {
                    ClearInputData();
                    this.DialogResult = DialogResult.Cancel;
                    return true;
                }
                else if (keyData == (Keys.F1))
                {
                    Main.ShowDialog_Help(0);
                }
            }
            return ret;
        }
        
        private void BtnOK_Click(object sender, EventArgs e)
        {
            Apply();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ClearInputData();
            this.DialogResult = DialogResult.Cancel;
        }

        private void LoginDialog_Shown(object sender, EventArgs e)
        {
            SetUsers();

            if (Login)
            {
                uiTbx_ID.Text = _properties.SetUserID;
                uiTbx_ID.SelectAll();
            }
            uiTbx_ID.Focus();
            this.Text = Login ? Langs.MENU_LOGOUT : Langs.MENU_LOGIN;

            InitValues();

            label_Login_LoginInfo.Text = Langs.LOGIN_DIALOG_INFORMAITON;
            label_Login_UserName.Text = Langs.LOGIN_DIALOG_USER_NAME;
            label_Login_Password.Text = Langs.LOGIN_DIALOG_PASSWORD;
            groupbox_Login_AfterWork.Text = Langs.LOGIN_DIALOG_GROUPBOX_AFTER_WORKING;
            //      radioButton_Login_OptionFileOpen.Text = Langs.LOGIN_DIALOG_GROUPBOX_AFTER_WORKING_AUTO_OPEN;
            radioButton_Login_ViewList.Text = Langs.LOGIN_DIALLOG_GROUPBOX_AFTER_WORKING_LIST_VIEW;
            radioButton_Login_NoneWork.Text = Langs.LOGIN_DIALLOG_GROUPBOX_AFTER_WORKING_NO_WORKING;
            groupBox1.Text = Langs.LOGIN_DIALLOG_GROUPBOX_MODE_SELECT;
            radioAuto.Text = Langs.LOGIN_DIALLOG_GROUPBOX_MODE_SELECT_AUTO_MODE;
            radioManual.Text = Langs.LOGIN_DIALLOG_GROUPBOX_MODE_SELECT_MANUAL_MODE;

            buttonOK.Text = Langs.BUTTON_OK;
            buttonCancel.Text = Langs.BUTTON_CANCEL;
        }
        
        #endregion

        public Dictionary<string, Dictionary<string, string>> GetAccounts()
        {
            return PREF.Get().Users;
        }
        
        public bool IsAutoMode()
        {
            return usertype == USERTYPE_OPERATOR || radioAuto.Checked;
        }

        private void DisposeAll()
        {
            if (_managers != null)
            {
                _managers.Clear();
                _managers = null;
            }
            if (_OperatorsEx != null)
            {
                _OperatorsEx.Clear();
                _OperatorsEx = null;
            }
            if (_operators != null)
            {
                _operators.Clear();
                _operators = null;
            }
        }

        private void SetUsers()
        {
            if (PREF.Get().Users == null)
            {
                PREF.Get().Users = new Dictionary<string, Dictionary<string, string>>();
            }

            if (PREF.Get().Users != null)
            {
                if (PREF.Get().Users.ContainsKey("Manager"))
                {
                    _managers = PREF.Get().Users["Manager"];
                }
                else
                {
                    _managers = new Dictionary<string, string>();
                }

                if (PREF.Get().Users.ContainsKey("Operator Ex"))
                {
                    _OperatorsEx = PREF.Get().Users["Operator Ex"];
                }
                else
                {
                    _OperatorsEx = new Dictionary<string, string>();
                }


                if (PREF.Get().Users.ContainsKey("Operator"))
                {
                    _operators = PREF.Get().Users["Operator"];
                }
                else
                {
                    _operators = new Dictionary<string, string>();
                }
            }
        }

        private void Apply()
        {
            string inputId = uiTbx_ID.Text;
            string inputPw = uiTbx_PW.Text;

            bool loginPass = false;
            bool useDeokilMesLogin = _main != null && _main.DeokilDIA_UseMesLogin();

            if (inputId != null && inputId.Length > 0)
            {
                if (inputId.ToUpper().Equals(_properties.AdminID.ToUpper()) && inputPw.Equals(_properties.AdminPW)) // 프로퍼티로 읽은 계정과 일치하면 loginPass 값을 true로 설정 이걸 향후 Login 변수값에 대입
                {
                    usertype = USERTYPE_MANAGER;
                    loginPass = true;
                }
                else if (_managers.ContainsKey(inputId))
                {
                    string pw = (string) _managers[inputId];
                    if (pw != null)
                    {
                        if (inputPw.Equals(pw))
                        {
                            usertype = USERTYPE_MANAGER;
                            loginPass = true;
                        }
                        else if (!useDeokilMesLogin)  // TSM 과 덕일 계정이 다를 수 있기 때문에 TSM 이 틀리더라도 덕일산업이 로그인 되어있으면 진입 안하기 위함
                        {
                            MessageBox.Show(Langs.MESSAGE_USERNAME_OR_PASSWORD_IS_NOT_CORRECT, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            uiTbx_PW.Focus();
                            uiTbx_PW.SelectAll();
                        }
                    }
                }
                else if (_OperatorsEx.ContainsKey(inputId))
                {
                    string pw = (string) _OperatorsEx[inputId];
                    if (pw != null)
                    {
                        if (inputPw.Equals(pw))
                        {
                            usertype = USERTYPE_OPERATOR_EX;
                            loginPass = true;
                        }
                        else if (!useDeokilMesLogin)
                        {
                            MessageBox.Show(Langs.MESSAGE_PASSWORD_IS_INCORRECT, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            uiTbx_PW.Focus();
                            uiTbx_PW.SelectAll();
                        }
                    }
                }
                else if (_operators.ContainsKey(inputId))
                {
                    string pw = (string) _operators[inputId];
                    if (pw != null)
                    {
                        if (inputPw.Equals(pw))
                        {
                            usertype = USERTYPE_OPERATOR;
                            loginPass = true;
                        }
                        else if (!useDeokilMesLogin)
                        {
                            MessageBox.Show(Langs.MESSAGE_PASSWORD_IS_INCORRECT, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            uiTbx_PW.Focus();
                            uiTbx_PW.SelectAll();
                        }
                    }
                }
                else if (!inputId.Equals(_properties.AdminPW))
                {
                    if (!useDeokilMesLogin)
                    {
                        MessageBox.Show(Langs.MESSAGE_USERNAME_OR_PASSWORD_IS_NOT_CORRECT, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        uiTbx_PW.Focus();
                        uiTbx_PW.SelectAll();
                    }
                }
                else
                {
                    if (!useDeokilMesLogin)
                    {
                        MessageBox.Show(Langs.MESSAGE_USER_NAME_DOES_NOT_EXIST, "TSM Reflow", System.Windows.Forms.MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        uiTbx_ID.Focus();
                        uiTbx_ID.SelectAll();
                    }
                }
            }

            if (!loginPass && useDeokilMesLogin && !string.IsNullOrWhiteSpace(inputId))
            {
                // 26.06.29 ssy 덕일 산업 MES 작업자 로그인
                // DIMES 계정은 기존 MMI 사용자 목록에 없을 수 있으므로 로컬 관리자/작업자 조건으로 차단하지 않고 Main에서 MES 회신으로 최종 판정한다.
                usertype = USERTYPE_OPERATOR;
                loginPass = true;
            }

            var oldLogin = Login;
            if (Login = loginPass)
            {
                ClearInputData();
                int v = PREF.LOGIN_NA;

                //if (radioButton_Login_OptionFileOpen.Checked) {
                //  v = ReflowOptionProperties.LOGIN_OPEN;
                //}
                //else if (radioButton_Login_ViewList.Checked) {
                //  v = ReflowOptionProperties.LOGIN_VIEW_LIST;
                //}

                _properties.SetLoginAfterAutoRunMode = radioAuto.Checked;
                _properties.SetLoginAfterAction = v;
                _properties.SetUserID = inputId;
                _properties.SetUserPassword = inputPw;
                _properties.SetUserType = usertype;

                PV.Get.LoginId = inputId;
                PV.Get.LoginLv = (TsmReference.LOGIN_LV) usertype;
                PV.Get.Login = true;

                this.DialogResult = DialogResult.OK;
            }
        }

        private void InitValues()
        {
            radioButton_Login_OptionFileOpen.Checked = _properties.SetLoginAfterAction == PREF.LOGIN_OPEN;
            radioButton_Login_ViewList.Checked = _properties.SetLoginAfterAction == PREF.LOGIN_VIEW_LIST;
            radioButton_Login_NoneWork.Checked = _properties.SetLoginAfterAction == PREF.LOGIN_NA;
            if (_main.IsPlcComError)
            {
                radioAuto.Enabled = false;
                radioManual.Checked = true;
            }
            else
            {
                radioAuto.Checked = _properties.SetLoginAfterAutoRunMode;
                radioManual.Checked = !radioAuto.Checked;
            }

            if (_properties.SetCurrentJobFileName != null &&
                _properties.SetCurrentJobFileName.Length > 0)
            {
                radioButton_Login_OptionFileOpen.Text = Langs.LOGIN_DIALOG_GROUPBOX_AFTER_WORKING_AUTO_OPEN + " - " + System.IO.Path.GetFileName(_properties.SetCurrentJobFileName);
            }
        }

        private void ClearInputData()
        {
            uiTbx_ID.Clear();
            uiTbx_PW.Clear();
        }

    }
}
