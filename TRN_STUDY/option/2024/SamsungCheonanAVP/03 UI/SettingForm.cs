using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace SamsungCheonanAVP
{
    public partial class SettingForm : Form
    {
        public SettingForm()
        {
            InitializeComponent();

            txtHostPort.Value = Settings.Get.HostPort;
        }

        protected override void OnShown(EventArgs e)
        {
            Text = Langs.settings;
            BtnAccept.Text = Langs.accept;
            BtnCancel.Text = Langs.cancel;

            CenterToParent();

            base.OnShown(e);
        }

        private async void BtnAccept_Click(object sender, EventArgs e)
        {
            var res = await MsgBox2.ShowDialogAsync(this, "TSM", Langs.WouldYouLikeToAcceptThisSettings, Langs.yes, Langs.no);
            if (res == Langs.yes)
            {
                Settings.Get.HostPort = (int)txtHostPort.Value;
                Settings.Set();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
