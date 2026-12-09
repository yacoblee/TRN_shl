using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.OPTIONS.HaengSung
{
    public partial class HaengSungSettingDialog : Form
    {
        public HaengSungSettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            chkLogEnabled.Checked = PREF2.Get.HaengsungEnabled;
            txtLogDirPath.Text = PREF2.Get.HaengSungLogDirPath;
            txtLogInterval.Value = PREF2.Get.HaengsungLogInterval;
        }

        private void BtnFindDirPath_Click( object sender, EventArgs e )
        {
            var dlg = new FolderBrowserDialog();
            dlg.SelectedPath = txtLogDirPath.Text;
            var res = dlg.ShowDialog();
            if( res == DialogResult.OK )
            {
                txtLogDirPath.Text = dlg.SelectedPath;
            }
        }

        private void BtnAccept_Click( object sender, EventArgs e )
        {
            PREF2.Get.HaengsungEnabled = chkLogEnabled.Checked;
            PREF2.Get.HaengSungLogDirPath = txtLogDirPath.Text;
            PREF2.Get.HaengsungLogInterval = (int)txtLogInterval.Value;
            PREF2.Set();

            DialogResult = DialogResult.OK;
        }
    }
}
