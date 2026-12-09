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

namespace FamecsAutoCvwChange
{
    public partial class FamecsSettingDialog : Form
    {
        public FamecsSettingDialog()
        {
            InitializeComponent();
        }

        public void LoadData()
        {
            numID.Value = CFG.Get.ID;
            txtIP1.IPAddress = CFG.Get.IP.Key;
            numPort1.Value = CFG.Get.IP.Value;
            cmbReflowSide.SelectedIndex = CFG.Get.ReflowSide.ToInt();
        }

        private void SaveData()
        {
            CFG.Get.ID = (int)numID.Value;
            CFG.Get.IP = new KeyValuePair<string, int>(txtIP1.IPAddress, (int)numPort1.Value);
            CFG.Get.ReflowSide = (ReflowSide)cmbReflowSide.SelectedIndex;

            CFG.Set();
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            var dlg = new MsgBox2("TSM", "Would you like to apply this settings?", "YES", "NO");
            var res = dlg.ShowDialog2(this);

            if(res == "NO")
            {
                return;
            }

            SaveData();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel1_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
