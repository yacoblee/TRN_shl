using System;
using System.Linq;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow.Controls;
using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class AdvancedForm
    {
        private List<ComboBox> RPMS_cbxSets = new List<ComboBox>();
        private List<TextBox> RPMS_txtUcls = new List<TextBox>();
        private List<TextBox> RPMS_txtLcls = new List<TextBox>();

        private void RPMS_HideTab(bool hide)
        {
            try
            {
                if (hide)
                {
                    if (tabControl.Controls.Contains(tabRPMS))
                    {
                        SuspendLayout();
                        tabControl.Controls.Remove(tabRPMS);
                        ResumeLayout();
                    }
                }
                else
                {
                    if (!tabControl.Controls.Contains(tabRPMS))
                    {
                        SuspendLayout();
                        tabControl.Controls.Add(tabRPMS);
                        ResumeLayout();
                    }
                }
            }
            catch (Exception ex)
            {
                //Logger?.Error(ex);
            }
        }

        private void RPMS_InitUI()
        {
            try
            {
                var colCnt = PREF.Get().SetZoneNo + PREF.Get().SetCoolNo;
                if (RPMS_pnlSets.ColumnCount != colCnt)
                {
                    RPMS_pnlSets.ColumnStyles.Clear();
                    RPMS_pnlSets.ColumnCount = colCnt;

                    RPMS_pnlUcls.ColumnStyles.Clear();
                    RPMS_pnlUcls.ColumnCount = colCnt;

                    RPMS_pnlLcls.ColumnStyles.Clear();
                    RPMS_pnlLcls.ColumnCount = colCnt;
                }
                for (int i = 0; i < colCnt; i++)
                {
                    RPMS_pnlSets.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                    RPMS_pnlUcls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                    RPMS_pnlLcls.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
                }
                for (int i = 0; i < PREF.Get().NumHeatZone; i++)
                {
                    RPMS_cbxSets.Add(RPMS_GetComboBox());
                    RPMS_txtUcls.Add(RPMS_GetTextBox());
                    RPMS_txtLcls.Add(RPMS_GetTextBox());

                    var col = (int)(i * 0.5);
                    var row = i % 2 == 0 ? 0 : 1;
                    var isBot = i % 2 != 0;

                    RPMS_cbxSets[i].Visible = isBot ? PREF2.Get.RPMS_UseBot : true;
                    RPMS_txtUcls[i].Visible = isBot ? PREF2.Get.RPMS_UseBot : true;
                    RPMS_txtLcls[i].Visible = isBot ? PREF2.Get.RPMS_UseBot : true;

                    RPMS_pnlSets.Controls.Add(RPMS_cbxSets[i], col, row);
                    RPMS_pnlUcls.Controls.Add(RPMS_txtUcls[i], col, row);
                    RPMS_pnlLcls.Controls.Add(RPMS_txtLcls[i], col, row);
                }
                for (int i = 0; i < PREF.Get().SetCoolNo; i++)
                {
                    RPMS_cbxSets.Add(RPMS_GetComboBox());
                    RPMS_txtUcls.Add(RPMS_GetTextBox());
                    RPMS_txtLcls.Add(RPMS_GetTextBox());

                    var idx = PREF.Get().NumHeatZone + i;
                    var col = PREF.Get().SetZoneNo + i;

                    RPMS_cbxSets[idx].Visible = PREF2.Get.RPMS_EnableCoolMotors;
                    RPMS_txtUcls[idx].Visible = PREF2.Get.RPMS_EnableCoolMotors;
                    RPMS_txtLcls[idx].Visible = PREF2.Get.RPMS_EnableCoolMotors;

                    RPMS_pnlSets.Controls.Add(RPMS_cbxSets[idx], col, 0);
                    RPMS_pnlUcls.Controls.Add(RPMS_txtUcls[idx], col, 0);
                    RPMS_pnlLcls.Controls.Add(RPMS_txtLcls[idx], col, 0);
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        private ComboBox RPMS_GetComboBox()
        {
            try
            {
                var cbx = new ComboBox()
                {
                    Margin = new Padding(1),
                    Dock = DockStyle.Fill,
                };
                cbx.Items.AddRange(PREF.Get().SetBlowerName.Split(',').Select(x => x.Trim()).ToArray());
                cbx.SelectedIndex = 0;
                return cbx;
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
                return null;
            }
        }

        private TextBox RPMS_GetTextBox()
        {
            return new TextBox()
            {
                Margin = new Padding(1),
                Dock = DockStyle.Fill,
                TextAlign = HorizontalAlignment.Center,
                Text = "60",
            };
        }

        private void RPMS_SetLanguage()
        {
            try
            {
                tabRPMS.Text = Langs.RPMS_Tab;
                RPMS_chkEnableCoolMotors.Text = Langs.RPMS_enableCoolMotors;
                RPMS_chkHideValues.Text = Langs.RPMS_HideValues;
                RPMS_chkHideUI.Text = Langs.RPMS_chkHideUI;
                RPMS_lblSets.Text = Langs.RPMS_Sets;
                RPMS_lblUcls.Text = Langs.RPMS_Ucls;
                RPMS_lblLcls.Text = Langs.RPMS_Lcls;
                RPMS_btnAllApplyUcl.Text = Langs.USER_SETTING_RANGE_ALL_APPLY;
                RPMS_btnAllApplyLcl.Text = Langs.USER_SETTING_RANGE_ALL_APPLY;

                RPMS_ChkUseBot.Text = Langs.RPMS_ChkUseBot;
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }

        }

        private void RPMS_UpdateUI()
        {
            try
            {
                RPMS_chkEnableCoolMotors.Checked = PREF2.Get.RPMS_EnableCoolMotors;
                RPMS_chkHideValues.Checked = PREF2.Get.RPMS_HideValues;
                RPMS_chkHideUI.Checked = !PREF2.Get.RPMS_IsVisible;

                RPMS_ChkUseBot.Checked = PREF2.Get.RPMS_UseBot;

                for (int i = 0; i < RPMS_cbxSets?.Count && i < RPMS.SVAL.Get().SVIdxs?.Count; i++)
                {
                    RPMS_cbxSets[i].SelectedIndex = RPMS.SVAL.Get().SVIdxs[i];
                }
                for (int i = 0; i < RPMS_txtUcls?.Count && i < RPMS.SVAL.Get().UCLs?.Count; i++)
                {
                    RPMS_txtUcls[i].Text = RPMS.SVAL.Get().UCLs[i].ToString();
                }
                for (int i = 0; i < RPMS_txtLcls?.Count && i < RPMS.SVAL.Get().LCLs?.Count; i++)
                {
                    RPMS_txtLcls[i].Text = RPMS.SVAL.Get().LCLs[i].ToString();
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        private void RPMS_ApplySettings()
        {
            try
            {
                PREF2.Get.RPMS_EnableCoolMotors = RPMS_chkEnableCoolMotors.Checked;
                PREF2.Get.RPMS_HideValues = RPMS_chkHideValues.Checked;
                PREF2.Get.RPMS_IsVisible = !RPMS_chkHideUI.Checked;

                PREF2.Get.RPMS_UseBot = RPMS_ChkUseBot.Checked;

                PREF2.Set();

                RPMS.SVAL.Get().SVIdxs = new List<int>(RPMS_cbxSets.Select(x => x.SelectedIndex));
                RPMS.SVAL.Get().UCLs = new List<int>(RPMS_txtUcls.Select(x => x.Text.ToInt()));
                RPMS.SVAL.Get().LCLs = new List<int>(RPMS_txtLcls.Select(x => x.Text.ToInt()));
                RPMS.SVAL.Set();
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        private void RPMS_BtnAllApplyBmmUcl_Click(object sender, EventArgs e)
        {
            try
            {
                var value = txtAllApplyBmmUcl.Text;

                foreach (var txt in RPMS_txtUcls)
                {
                    txt.Text = value;
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        private void RPMS_BtnAllApplyBmmLcl_Click(object sender, EventArgs e)
        {
            try
            {
                var value = txtAllApplyBmmLcl.Text;
                foreach (var txt in RPMS_txtLcls)
                {
                    txt.Text = value;
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        private void RPMS_ChkEnableCoolMotors_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0, j = PREF.Get().NumHeatZone; i < PREF.Get().SetCoolNo; i++, j++)
                {
                    RPMS_cbxSets[j].Visible = RPMS_chkEnableCoolMotors.Checked;
                    RPMS_txtUcls[j].Visible = RPMS_chkEnableCoolMotors.Checked;
                    RPMS_txtLcls[j].Visible = RPMS_chkEnableCoolMotors.Checked;
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }

        private void RPMS_ChkUseBot_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                var isBot = false;
                for (int i = 0; i < PREF.Get().NumHeatZone; i++)
                {
                    isBot = i % 2 != 0;
                    if (isBot)
                    {
                        RPMS_cbxSets[i].Visible = RPMS_ChkUseBot.Checked;
                        RPMS_txtUcls[i].Visible = RPMS_ChkUseBot.Checked;
                        RPMS_txtLcls[i].Visible = RPMS_ChkUseBot.Checked;
                    }
                }
            }
            catch (Exception ex)
            {
                //TError.Error(ex);
            }
        }
    }
}
