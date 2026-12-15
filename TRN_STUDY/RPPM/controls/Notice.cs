using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RPPM.Controls
{
    public partial class UiNotice : UserControl
    {
        public UiNotice()
        {
            InitializeComponent();
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            this.BackColor = Color.Transparent;
            uiGbx_Notice.Dock = DockStyle.Fill;
            uiLbl_No1.Dock = DockStyle.Top;
            uiLbl_No2.Dock = DockStyle.Top;
        }

        public void SetLanguage(string langType)
        {
            if( langType == "Korean" ) {
                uiGbx_Notice.Text = "알림";
                uiLbl_No1.Text = "1) RPPM 전원 버튼 확인.";
                uiLbl_No2.Text = "2) Reflow 질소 모드에서만 RPPM 전원이 공급됩니다.";
            } else {
                uiGbx_Notice.Text = "Notice";
                uiLbl_No1.Text = "1) Check the power button of RPPM.";
                uiLbl_No2.Text = "2) RPPM power were supplied only reflow N2 mode.";
            }
        }
    }
}

