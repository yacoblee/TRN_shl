using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow
{
    public partial class N70F82SWFdcSettingDialog : Form
    {
        public N70F82SWFdcSettingDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            txtFdcFilePath.Text = SvN70B82SW.Get.FdcDirPath;
            txtTargetFdcFilePath.Text = SvN70B82SW.Get.TargetFdcDirPath;
            txtAmessFilePath.Text = SvN70B82SW.Get.AmessFilePath;
        }

        private void btnFdcFilePath_Click(object sender, EventArgs e)
        {
            var dlg = new FolderBrowserDialog();
            if(dlg.ShowDialog() == DialogResult.OK)
            {
                txtFdcFilePath.Text = dlg.SelectedPath;
            }

        }

        private void btnTargetFdcFilePath_Click(object sender, EventArgs e)
        {
            var dlg = new FolderBrowserDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtTargetFdcFilePath.Text = dlg.SelectedPath;
            }
        }

        private void btnAmessFilePath_Click(object sender, EventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.InitialDirectory = @"C:\TSM";
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                txtAmessFilePath.Text = dlg.FileName;
            }
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            SvN70B82SW.Get.FdcDirPath = txtFdcFilePath.Text;
            SvN70B82SW.Get.TargetFdcDirPath = txtTargetFdcFilePath.Text;
            SvN70B82SW.Get.AmessFilePath = txtAmessFilePath.Text;
            SvN70B82SW.Set();

            Close();
        }

        private void btnCancel1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
