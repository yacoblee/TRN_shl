using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.ProductionControl
{
	public partial class PvLogSettingDialog : Form
	{
		private Main main;

		public PvLogSettingDialog(Main main)
		{
			InitializeComponent();

			this.main = main;
            numericUpDown1.Value = PREF.Get().SetPVLogSaveTime;
            checkbox_ProductionControl_PVCycle_PVCycleUse.Checked = PREF.Get().SetPVLogUse;

            numericUpDown1.Enabled = checkbox_ProductionControl_PVCycle_PVCycleUse.Checked;
		}

		private void button8_Click(object sender, EventArgs e)
		{
			this.Close();
			this.Dispose();
		}

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDown1.Enabled = checkbox_ProductionControl_PVCycle_PVCycleUse.Checked;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            apply();
        }

        private void apply()
        {
            main.SetPVLogTime(Convert.ToInt32(numericUpDown1.Value), checkbox_ProductionControl_PVCycle_PVCycleUse.Checked);
            this.Close();
            this.Dispose();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
          bool ret = base.ProcessCmdKey(ref msg, keyData);
          if (!ret) {
            if (keyData == (Keys.Enter)) {
              apply();
              return true;
            }
            if (keyData == (Keys.Escape)) {
              this.Close();
              this.Dispose();
              return true;
            }
            else if (keyData == (Keys.F1)) {
              Main.ShowDialog_Help(6);
            }
          }
          return ret;
        }

        private void PVCycleSettingDialog_Shown(object sender, EventArgs e) {
          this.Text = Langs.PVCYCLE;

          label_ProductionControl_PVCycle.Text = Langs.PVCYCLE;
          checkbox_ProductionControl_PVCycle_PVCycleUse.Text = Langs.PVCYCLE_USE;

          buttonOK.Text = Langs.BUTTON_OK;
          buttonCancel.Text = Langs.BUTTON_CANCEL;
        }
	}
}
