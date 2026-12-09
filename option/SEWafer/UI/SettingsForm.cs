using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace SEWafer.UI
{
    using Languages;

    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();

            txtHostPort.Value = Settings.Get.HostPort;
            txtFdcDir1.Text = Settings.Get.FdcFileSaveDir;
        }

        protected override void OnShown(EventArgs e)
        {
            this.Text = Langs.settings;
            btnAccept.Text = Langs.accept;
            btnCancel.Text = Langs.cancel;

            CenterToParent();

            base.OnShown(e);
        }

        private async void btnAccept_Click(object sender, EventArgs e)
        {
            var res = await MsgBox2.ShowDialogAsync(this, "TSM", Langs.WouldYouLikeToAcceptThisSettings, Langs.yes, Langs.no);
            if (res == Langs.yes)
            {
                Settings.Get.HostPort = (int)txtHostPort.Value;
                Settings.Set();
            }

            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSaveDir1_Click(object sender, EventArgs e)
        {
            var dialog = new FolderBrowserDialog();
            dialog.SelectedPath = Settings.Get.FdcFileSaveDir;

            if(DialogResult.OK == dialog.ShowDialog())
            {
                txtFdcDir1.Text = dialog.SelectedPath;
            }
        }

    }
}
