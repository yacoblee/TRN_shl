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
    public partial class FMSTempreatureSettingDialog : Form
    {
        private Label[] LblUppers;
        private Label[] LblLowers;
        private NumericUpDown[] TxtUppers;
        private NumericUpDown[] TxtLowers;

        public FMSTempreatureSettingDialog()
        {
            InitializeComponent();

            TxtUppers = new NumericUpDown[4];
            TxtLowers = new NumericUpDown[4];

            LblUppers = new Label[4];
            LblLowers = new Label[4];

            for (int i = 0; i < 4; i++)
            {
                LblUppers[i] = new Label()
                {
                    Dock = DockStyle.Fill,
                    Text = $"FMS{i + 1}",
                    Font = new Font("맑은 고딕", 9, FontStyle.Bold),
                };

                TxtUppers[i] = new NumericUpDown()
                {
                    Dock = DockStyle.Fill,
                    Maximum = 400,
                    Increment = 1,
                    Value = FmsTmpSettings.Get.Uppers[i],
                    Visible = i < FmsTmpSettings.Get.Count,
                };

                PnlUppers.Controls.Add(LblUppers[i], i, 0);
                PnlUppers.Controls.Add(TxtUppers[i], i, 1);

                LblLowers[i] = new Label()
                {
                    Dock = DockStyle.Fill,
                    Text = $"FMS{i + 1}",
                    Font = new Font("맑은 고딕", 9, FontStyle.Bold),
                };

                TxtLowers[i] = new NumericUpDown()
                {
                    Dock = DockStyle.Fill,
                    Maximum = 400,
                    Increment = 1,
                    Value = FmsTmpSettings.Get.Lowers[i],
                    Visible = i < FmsTmpSettings.Get.Count,
                };

                PnlLowers.Controls.Add(LblLowers[i], i, 0);
                PnlLowers.Controls.Add(TxtLowers[i], i, 1);
            }

            TxtSensorCount.Value = FmsTmpSettings.Get.Count;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Text = Langs.FMSTemperatureMonitorSettingDialog;
            LblSensorCount.Text = Langs.LblSensorCount;
            LblFmsTemperatureUpLoAlarmSetting.Text = Langs.LblFmsTemperatureUpLoAlarmSetting;
            GrpUpperLimit.Text = Langs.GrpUpperLimit;
            GrpLowerLimit.Text = Langs.GrpLowerLimit;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            var dialogResult = MessageBox.Show(Langs.FmsTmpMntSettingOkConfirm, Langs.FMSTemperatureMonitorSettingDialog, MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Cancel)
                return;

            FmsTmpSettings.Get.Count = (int)TxtSensorCount.Value;

            for (int i = 0; i < 4; i++)
            {
                if (i < FmsTmpSettings.Get.Count)
                {
                    FmsTmpSettings.Get.Uppers[i] = (int)TxtUppers[i].Value;
                    FmsTmpSettings.Get.Lowers[i] = (int)TxtLowers[i].Value;
                }
                else
                {
                    FmsTmpSettings.Get.Uppers[i] = 400;
                    FmsTmpSettings.Get.Lowers[i] = 0;
                }
            }

            FmsTmpSettings.Set();

            DialogResult = DialogResult.OK;
        }

        private void TxtSensorCount_ValueChanged(object sender, EventArgs e)
        {
            if (TxtUppers == null || TxtLowers == null || LblUppers == null || LblLowers == null)
                return;

            for (int i = 0; i < 4; i++)
            {
                if (i < TxtSensorCount.Value)
                {
                    LblUppers[i].Visible = true;
                    TxtUppers[i].Visible = true;

                    LblLowers[i].Visible = true;
                    TxtLowers[i].Visible = true;
                }
                else
                {
                    LblUppers[i].Visible = false;
                    TxtUppers[i].Visible = false;

                    LblLowers[i].Visible = false;
                    TxtLowers[i].Visible = false;
                }
            }
        }
    }
}
