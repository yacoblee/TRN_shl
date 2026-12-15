using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NAMUGA.UI
{
    /// <summary>
    /// NAMUGA Vina MES Login 화면.
    ///
    /// 주요 역할
    /// 1. 작업자 ID 입력
    /// 2. Password 입력
    /// 3. Login 요청값 전달
    /// 4. Cancel / ESC 처리
    ///
    /// 실제 MES Login 통신은 NamugaProcess에서 처리한다.
    /// </summary>
    internal partial class UiForm_Login : Form
    {
        #region Property

        /// <summary>
        /// 사용자가 입력한 작업자 ID.
        /// </summary>
        public string UserID
        {
            get { return txtUserID.Text.Trim(); }
        }

        /// <summary>
        /// 사용자가 입력한 Password.
        /// </summary>
        public string Password
        {
            get { return txtPassword.Text; }
        }

        #endregion


        #region Constructor

        /// <summary>
        /// NAMUGA MES Login Form 생성자.
        /// </summary>
        public UiForm_Login()
        {
            InitializeComponent();
        }

        #endregion


        #region Form Event

        /// <summary>
        /// Form이 표시될 때 User ID 입력창에 Focus를 이동한다.
        /// </summary>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            txtUserID.Focus();
        }

        /// <summary>
        /// ESC 키 입력 시 현재 Form을 닫는다.
        /// </summary>
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        #endregion


        #region Button Event

        /// <summary>
        /// Login 버튼 클릭 시 입력값을 확인하고
        /// DialogResult.OK를 반환한다.
        ///
        /// 실제 MES Login 통신은
        /// 본 Form 외부의 NamugaProcess에서 처리한다.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserID.Text))
            {
                MessageBox.Show(
                    "Please enter User ID.",
                    "NAMUGA MES",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUserID.Focus();
                return;
            }

            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show(
                    "Please enter Password.",
                    "NAMUGA MES",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtPassword.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>
        /// Login을 취소하고 Form을 닫는다.
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        #endregion
    }
}
