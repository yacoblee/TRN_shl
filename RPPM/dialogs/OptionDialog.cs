using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace RPPM.dialogs
{
    public partial class OptionDialog : Form
    {
        public OptionDialog()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            uiCmbCompany.Items.Clear();
            uiCmbCompany.Items.AddRange(typeof(ECompany).GetAllCustomAttributes<StringValueAttribute>().Select(x => x.StringValue).ToArray());
            uiCmbCompany.SelectedIndex = OPT.Get.Company.ToInt();

            uiNumAlarmDelayCycleSEOY5L.Enabled = OPT.Get.Company == ECompany.SEOY5L;
            uiNumAlarmDelayCycleSEOY5L.Int = OPT.Get.AlarmDelayCycle;
        }

        private void okCancelButtons1_OkClicked(object sender, EventArgs e)
        {
            var rst = MsgBox2.ShowDialog(this, "RPPM", TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (rst == TsmLangs.No)
            {
                return;
            }

            OPT.Get.Company = uiCmbCompany.SelectedIndex.ToEnum<ECompany>();
            OPT.Get.AlarmDelayCycle = uiNumAlarmDelayCycleSEOY5L.Int;

            OPT.Set();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void okCancelButtons1_CancelClicked(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void uiCmbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            uiNumAlarmDelayCycleSEOY5L.Enabled = uiCmbCompany.SelectedIndex.ToEnum<ECompany>() == ECompany.SEOY5L;
        }
    }
}
