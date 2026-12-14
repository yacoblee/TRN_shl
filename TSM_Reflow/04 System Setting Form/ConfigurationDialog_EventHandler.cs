using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using System.IO;
using System.Collections;
using System.Runtime.InteropServices;
using NamkangControls;
using TSM_Reflow.Controls;
using System.Net;
using System.Net.Sockets;
using System.Globalization;
using System.Threading;
using TsmReference;
using System.Linq;

namespace TSM_Reflow
{
    public partial class ConfigurationDialog
    {
        private bool _updatingTsmStandardOptionControls;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            UpdateGUI();

            ExitZone_Initialize();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            TabMain.Visible = false;
            BtnSave.Visible = false;
            BtnCancel.Visible = false;
            PnlPassword.Visible = true;

            TxtPassword.Clear();
            TxtPassword.Focus();

            InitializeGlobalLanguage();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            bool ret = base.ProcessCmdKey(ref msg, keyData);
            if (!ret)
            {
                if (keyData == (Keys.Enter))
                {
                    if (PnlPassword != null && PnlPassword.Visible)
                    {
                        PassButtonClick();
                    }
                    else
                    {
                        SaveConfiguration();
                    }
                    return true;
                }
                if (keyData == (Keys.Escape))
                {
                    this.DialogResult = DialogResult.Cancel;
                    return true;
                }
            }
            return ret;
        }

        private void BtnPassword_Click(object sender, EventArgs e)
        {
            PassButtonClick();
        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
             SaveConfiguration();
        }

        private void uiBtn_Cancel_Click(object sender, EventArgs e)
        {
            ChangeLanguage(PREF.Get().Language);

            PREF.Get().SetPSASwingTimeMin = uiLmt_Tbx_PSASwingTimeMin.HasError ? (int)uiLmt_Tbx_PSASwingTimeMin.SetMax : uiLmt_Tbx_PSASwingTimeMin.GetIntValue();
            PREF.Get().SetPSASwingTimeMax = uiLmt_Tbx_PSASwingTimeMax.GetIntValue();
            this.DialogResult = DialogResult.Cancel;
        }

        private void uiMain_Tbx_BmSpeedName_Validated(object sender, EventArgs e)
        {
            Names_Validated(uiMain_Tbx_BmSpeedName, uiLmt_Lbl_BMS, uiLmt_Tbx_BmsUpper, uiLmt_Tbx_BmsLower);
        }

        private void uiMain_Tbx_CvSpeedName_Validated(object sender, EventArgs e)
        {
            Names_Validated(uiMain_Tbx_CvSpeedName, uiLmt_Lbl_CVS, uiLmt_Tbx_CvsUpper, uiLmt_Tbx_CvsLower);
        }

        private void uiMain_Tbx_CvWidthName_Validated(object sender, EventArgs e)
        {
            Names_Validated(uiMain_Tbx_CvWidthName, uiLmt_Lbl_CVW, uiLmt_Tbx_CvwUpper, uiLmt_Tbx_CvwLower);
        }

        private void uiMain_Tbx_TmpChannel_Validated(object sender, EventArgs e)
        {
            NTextBox b = sender as NTextBox;
            int[] vv = new int[uiMain_Txt_TCChannels.Length];
            ArrayList vvv = new ArrayList();

            for (int i = 0; i < uiMain_Txt_DisableTCChannels.Length; i++)
            {
                uiMain_Txt_DisableTCChannels[i].Visible = true;
            }

            for (int i = 0; i < uiMain_Txt_TCChannels.Length; i++)
            {

                if (uiMain_Txt_TCChannels[i].Visible)
                {
                    int v1 = uiMain_Txt_TCChannels[i].GetIntValue();

                    if (uiMain_Txt_DisableTCChannels.Length > v1 - 1 && v1 > 0)
                    {
                        uiMain_Txt_DisableTCChannels[v1 - 1].Visible = false;
                    }

                    if (vvv.Contains(v1))
                    {
                        int ii = vvv.LastIndexOf(v1);
                        uiMain_Txt_TCChannels[ii].ForeColor = Color.Red;
                        uiMain_Txt_TCChannels[i].ForeColor = Color.Red;
                    }
                    else
                    {
                        uiMain_Txt_TCChannels[i].ForeColor = Color.Black;
                    }

                    vvv.Add(v1);
                }
                else
                {
                    vvv.Add(-1);
                }
            }
        }

        private void uiMain_Tbx_NumZoneH_TextChanged(object sender, EventArgs e)
        {
            var heatZoneNo = uiMain_Tbx_NumZoneH.GetIntValue();
            if (0 < heatZoneNo && heatZoneNo < 17)
            {
                InitializeTCChannels();
                HeatStep_Validated();
                UpdateGUI_LimitPage_ZoneH();
            }

            UpdateVisibleTblTempOffset();
        }

        private void uiMain_Tbx_NumZoneC_TextChanged(object sender, EventArgs e)
        {
            var coolZoneNo = uiMain_Txt_NumberOfZoneC.GetIntValue();
            if (0 < coolZoneNo && coolZoneNo < 6)
            {
                InitializeTCChannels();
                HeatStep_Validated();
                UpdateGUI_LimitPage_ZoneC();
            }

            UpdateVisibleTblTempOffset();
        }

        private void uiMain_Tbx_NumZoneC_KeyUp(object sender, KeyEventArgs e)
        {
            if (!uiMain_Chk_UseZoneC.Checked)
                return;

            var tbx = sender as NTextBox;
            for (int i = 0; i < 10; i++)
            {
                uiTbx_CoolingSettingLimits[i].Visible = i < tbx.GetIntValue() * 2 ? true : false;
            }
        }

        private void uiMain_Rdo_AirN2_CheckedChanged(object sender, EventArgs e)
        {
            uiMain_Chk_N2Quick.Enabled = uiMain_Rdo_N2.Checked;
            if (!uiMain_Rdo_N2.Checked)
            {
                uiMain_Chk_N2Quick.Checked = false;
            }

            ChkUsePSA.Enabled = uiMain_Rdo_N2.Checked;
            if (!uiMain_Rdo_N2.Checked)
            {
                ChkUsePSA.Checked = false;
            }
            UpdateMovingPsaOptionEnabledByAirMode();

            var usePsa = ChkUsePSA.Enabled && ChkUsePSA.Checked;

            ChkUsePSATuning.Enabled = usePsa;
            ChkUsePSALog.Enabled = usePsa;
            if (!usePsa)
            {
                ChkUsePSATuning.Checked = false;
                ChkUsePSALog.Checked = false;
            }
        }

        private void uiMain_Chk_LogInterval_CheckedChanged(object sender, EventArgs e)
        {
            uiMain_Tbx_LogInterval.Enabled = uiMain_Chk_LogInterval.Checked;
        }

        private void uiMain_Chk_PSA_CheckedChanged(object sender, EventArgs e)
        {
            //var usePsa = ChkUsePSA.Enabled && ChkUsePSA.Checked;

            //ChkUsePSATuning.Enabled = usePsa;
            //ChkUsePSALog.Enabled = usePsa;

            //if (!usePsa)
            //{
            //    ChkUsePSATuning.Checked = usePsa;
            //    ChkUsePSALog.Checked = usePsa;
            //}
        }

        private void uiMain_Chk_UPS_CheckedChanged(object sender, EventArgs e)
        {
            uiMain_Cbx_UPSPort.Enabled = uiMain_Chk_UPS.Checked;
        }

        private void uiMain_Chk_OnlyTopTmp_CheckedChanged(object sender, EventArgs e)
        {
            InitializeTCChannels();
            HeatStep_Validated();
        }

        private void uiMain_Chk_ZoneC_CheckedChanged(object sender, EventArgs e)
        {
            InitializeTCChannels();
            HeatStep_Validated();

            var cbx = sender as CheckBox;
            for (int i = 0; i < uiTbx_CoolingSettingLimits.Count; i++)
            {
                var isRangeIn = i < uiMain_Txt_NumberOfZoneC.GetIntValue() * 2;
                uiTbx_CoolingSettingLimits[i].Visible = isRangeIn ? cbx.Checked : false;
            }
        }

        private void uiMain_Chk_ZoneE_CheckedChanged(object sender, EventArgs e)
        {
            InitializeTCChannels();
            HeatStep_Validated();

            var cbx = sender as CheckBox;
            uiTbx_EntLower.Visible = cbx.Checked;
            uiTbx_EntUpper.Visible = cbx.Checked;

            UpdateVisibleTblTempOffset();
        }

        private void uiMain_Chk_N2Only_CheckedChanged(object sender, EventArgs e)
        {
            if (uiMain_Chk_N2Only.Checked)
            {
                uiMain_Rdo_N2.Checked = true;
            }
            uiMain_Rdo_Air.Enabled = !uiMain_Chk_N2Only.Checked;
        }

        private void uiMain_Cbx_GEMType_CheckedChanged(object sender, EventArgs e)
        {
            uiMain_Cbx_GEMType.Enabled = uiMain_Chk_GEM.Checked;
            SyncTsmStandardOptionShortcut();
        }

        private void uiMain_Cbx_GEMType_SelectedIndexChanged(object sender, EventArgs e)
        {
            SyncTsmStandardOptionShortcut();
        }

        private void chkUseTsmStandardSecsGem_CheckedChanged(object sender, EventArgs e)
        {
            if (_updatingTsmStandardOptionControls)
            {
                return;
            }

            _updatingTsmStandardOptionControls = true;
            try
            {
                if (chkUseTsmStandardSecsGem.Checked)
                {
                    uiMain_Chk_GEM.Checked = true;
                    uiMain_Cbx_GEMType.SelectedIndex = PREF.TsmStandardSecsGemType;
                }
                else if (uiMain_Chk_GEM.Checked &&
                         uiMain_Cbx_GEMType.SelectedIndex == PREF.TsmStandardSecsGemType)
                {
                    uiMain_Chk_GEM.Checked = false;
                }

                uiMain_Cbx_GEMType.Enabled = uiMain_Chk_GEM.Checked;
            }
            finally
            {
                _updatingTsmStandardOptionControls = false;
            }
        }

        private void SyncTsmStandardOptionShortcut()
        {
            if (_updatingTsmStandardOptionControls || chkUseTsmStandardSecsGem == null)
            {
                return;
            }

            _updatingTsmStandardOptionControls = true;
            try
            {
                chkUseTsmStandardSecsGem.Checked =
                    uiMain_Chk_GEM.Checked &&
                    uiMain_Cbx_GEMType.SelectedIndex == PREF.TsmStandardSecsGemType;
            }
            finally
            {
                _updatingTsmStandardOptionControls = false;
            }
        }

        private void uiMain_Btn_ColorZoneH_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = uiMain_Btn_ColorZoneH.BackColor;
            colorDialog1.ShowDialog(this);
            uiMain_Btn_ColorZoneH.BackColor = colorDialog1.Color;
            ChangeThermometer();

        }

        private void uiMain_Btn_ColorZoneE_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = uiMain_Btn_ColorZoneE.BackColor;
            colorDialog1.ShowDialog(this);
            uiMain_Btn_ColorZoneE.BackColor = colorDialog1.Color;
        }

        private void uiMain_Btn_ColorZoneC_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = uiMain_Btn_ColorZoneC.BackColor;
            colorDialog1.ShowDialog(this);
            uiMain_Btn_ColorZoneC.BackColor = colorDialog1.Color;
        }

        private void uiMain_Btn_PVLog_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog browser = new FolderBrowserDialog();
            if (browser.ShowDialog() == DialogResult.OK)
            {
                uiMain_Tbx_PVLog.Text = browser.SelectedPath;
            }
        }

        private void uiMain_Btn_FDCLog_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog browser = new FolderBrowserDialog();
            if (browser.ShowDialog() == DialogResult.OK)
            {
                uiMain_Tbx_FDCLog.Text = browser.SelectedPath;
            }
        }

        private void uiMain_Btn_StatusLog_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog browser = new FolderBrowserDialog();
            if (browser.ShowDialog() == DialogResult.OK)
            {
                uiMain_Tbx_StatusLog.Text = browser.SelectedPath;
            }
        }

        private void uiMain_Btn_PrdCntLog_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog browser = new FolderBrowserDialog();
            if (browser.ShowDialog() == DialogResult.OK)
            {
                uiMain_Tbx_PrdCntLog.Text = browser.SelectedPath;
            }
        }

        private void uiMain_Btn_Language_Click(object sender, EventArgs e)
        {
            //main.ExportLanguageINI(Langs.KOREA);
            //main.ExportLanguageINI(LocalLanguage.ENGLISH);
        }

        private void uiMain_Cbx_ThermoType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ChangeThermometer();
        }

        private void uiMain_Cbx_LanguageType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            ChangeLanguage(uiMain_Cbx_LanguageType.SelectedIndex);
        }

        private void ChangeLanguage(int languageIndex)
        {
            Langs.Culture = PREF.GetCulture(languageIndex);

            InitializeGlobalLanguage();

            TxtAlarmMessages_Init();

            TxtMaintenanceMessages_Init();
        }

        private void uiLmt_Tbx_BmsLower_KeyUp(object sender, KeyEventArgs e)
        {
            NTextBox b = sender as NTextBox;
            int v = b.GetIntValue();
            for (int i = 0; i < uiLmt_Tbx_BmsLower.Length; i++)
            {
                if (checkFanAllApply.Checked)
                {
                    uiLmt_Tbx_BmsLower[i].SetValue(v);
                    bool over = uiLmt_Tbx_BmsLower[i].GetIntValue() > uiLmt_Tbx_BmsUpper[i].GetIntValue();
                    uiLmt_Tbx_BmsLower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_BmsUpper[i].ForeColor = over ? Color.Red : Color.Black;
                }
                else
                {
                    if (b.Equals(uiLmt_Tbx_BmsLower[i]))
                    {
                        bool over = uiLmt_Tbx_BmsLower[i].GetIntValue() > uiLmt_Tbx_BmsUpper[i].GetIntValue();
                        uiLmt_Tbx_BmsLower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_BmsUpper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                }
            }
        }

        private void uiLmt_Tbx_BmsUpper_KeyUp(object sender, KeyEventArgs e)
        {

            NTextBox b = sender as NTextBox;
            int v = b.GetIntValue();
            for (int i = 0; i < uiLmt_Tbx_BmsUpper.Length; i++)
            {
                if (checkFanAllApply.Checked)
                {
                    uiLmt_Tbx_BmsUpper[i].SetValue(v);

                    bool over = uiLmt_Tbx_BmsLower[i].GetIntValue() > uiLmt_Tbx_BmsUpper[i].GetIntValue();
                    uiLmt_Tbx_BmsLower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_BmsUpper[i].ForeColor = over ? Color.Red : Color.Black;
                }
                else
                {
                    if (b.Equals(uiLmt_Tbx_BmsUpper[i]))
                    {
                        bool over = uiLmt_Tbx_BmsLower[i].GetIntValue() > uiLmt_Tbx_BmsUpper[i].GetIntValue();
                        uiLmt_Tbx_BmsLower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_BmsUpper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                }
            }
        }

        private void uiLmt_Tbx_TmpUpper_KeyUp(object sender, KeyEventArgs e)
        {
            NTextBox b = sender as NTextBox;
            int v = b.GetIntValue();
            for (int i = 0; i < 16; i++)
            {

                if (checkTempAllApply.Checked)
                {
                    uiLmt_Tbx_TmpTop_Upper[i].SetValue(v);
                    uiLmt_Tbx_TmpBot_Upper[i].SetValue(v);

                    bool over = uiLmt_Tbx_TmpTop_Lower[i].GetIntValue() > uiLmt_Tbx_TmpTop_Upper[i].GetIntValue();
                    uiLmt_Tbx_TmpTop_Lower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_TmpTop_Upper[i].ForeColor = over ? Color.Red : Color.Black;

                    over = uiLmt_Tbx_TmpBot_Lower[i].GetIntValue() > uiLmt_Tbx_TmpBot_Upper[i].GetIntValue();
                    uiLmt_Tbx_TmpBot_Lower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_TmpBot_Upper[i].ForeColor = over ? Color.Red : Color.Black;
                }
                else
                {
                    if (b.Equals(uiLmt_Tbx_TmpTop_Upper[i]))
                    {
                        bool over = uiLmt_Tbx_TmpTop_Lower[i].GetIntValue() > uiLmt_Tbx_TmpTop_Upper[i].GetIntValue();
                        uiLmt_Tbx_TmpTop_Lower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_TmpTop_Upper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                    else if (b.Equals(uiLmt_Tbx_TmpBot_Upper[i]))
                    {
                        bool over = uiLmt_Tbx_TmpBot_Lower[i].GetIntValue() > uiLmt_Tbx_TmpBot_Upper[i].GetIntValue();
                        uiLmt_Tbx_TmpBot_Lower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_TmpBot_Upper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                }
            }

        }

        private void uiLmt_Tbx_TmpLower_KeyUp(object sender, KeyEventArgs e)
        {

            NTextBox b = sender as NTextBox;
            int v = b.GetIntValue();
            for (int i = 0; i < 16; i++)
            {

                if (checkTempAllApply.Checked)
                {
                    uiLmt_Tbx_TmpTop_Lower[i].SetValue(v);
                    uiLmt_Tbx_TmpBot_Lower[i].SetValue(v);

                    bool over = uiLmt_Tbx_TmpTop_Lower[i].GetIntValue() > uiLmt_Tbx_TmpTop_Upper[i].GetIntValue();
                    uiLmt_Tbx_TmpTop_Lower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_TmpTop_Upper[i].ForeColor = over ? Color.Red : Color.Black;

                    over = uiLmt_Tbx_TmpBot_Lower[i].GetIntValue() > uiLmt_Tbx_TmpBot_Upper[i].GetIntValue();
                    uiLmt_Tbx_TmpBot_Lower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_TmpBot_Upper[i].ForeColor = over ? Color.Red : Color.Black;
                }
                else
                {
                    if (b.Equals(uiLmt_Tbx_TmpTop_Lower[i]))
                    {
                        bool over = uiLmt_Tbx_TmpTop_Lower[i].GetIntValue() > uiLmt_Tbx_TmpTop_Upper[i].GetIntValue();
                        uiLmt_Tbx_TmpTop_Lower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_TmpTop_Upper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                    else if (b.Equals(uiLmt_Tbx_TmpBot_Lower[i]))
                    {
                        bool over = uiLmt_Tbx_TmpBot_Lower[i].GetIntValue() > uiLmt_Tbx_TmpBot_Upper[i].GetIntValue();
                        uiLmt_Tbx_TmpBot_Lower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_TmpBot_Upper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                }
            }
        }

        private void uiLmt_Tbx_CvsUpper_KeyUp(object sender, KeyEventArgs e)
        {

            NTextBox b = sender as NTextBox;
            float v = b.GetFloat();
            for (int i = 0; i < 2; i++)
            {
                if (checkCvsAllApply.Checked)
                {
                    uiLmt_Tbx_CvsUpper[i].SetValue(v);

                    bool over = uiLmt_Tbx_CvsLower[i].GetFloat() > uiLmt_Tbx_CvsUpper[i].GetFloat();
                    uiLmt_Tbx_CvsLower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_CvsUpper[i].ForeColor = over ? Color.Red : Color.Black;
                }
                else
                {
                    if (b.Equals(uiLmt_Tbx_CvsUpper[i]))
                    {
                        bool over = uiLmt_Tbx_CvsLower[i].GetFloat() > uiLmt_Tbx_CvsUpper[i].GetFloat();
                        uiLmt_Tbx_CvsLower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_CvsUpper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                }
            }
        }

        private void uiLmt_Tbx_CvsLower_KeyUp(object sender, KeyEventArgs e)
        {
            NTextBox b = sender as NTextBox;
            float v = b.GetFloat();
            for (int i = 0; i < 2; i++)
            {
                if (checkCvsAllApply.Checked)
                {
                    uiLmt_Tbx_CvsLower[i].SetValue(v);

                    bool over = uiLmt_Tbx_CvsLower[i].GetFloat() > uiLmt_Tbx_CvsUpper[i].GetFloat();
                    uiLmt_Tbx_CvsLower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_CvsUpper[i].ForeColor = over ? Color.Red : Color.Black;
                }
                else
                {
                    if (b.Equals(uiLmt_Tbx_CvsLower[i]))
                    {
                        bool over = uiLmt_Tbx_CvsLower[i].GetFloat() > uiLmt_Tbx_CvsUpper[i].GetFloat();
                        uiLmt_Tbx_CvsLower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_CvsUpper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                }
            }

        }

        private void uiLmt_Tbx_CvwUpper_KeyUp(object sender, KeyEventArgs e)
        {
            NTextBox b = sender as NTextBox;
            float v = b.GetFloat();
            for (int i = 0; i < 2; i++)
            {
                if (checkCvwAllApply.Checked)
                {
                    //uiLmt_Tbx_CvwUpper[i].SetValue(v);

                    bool over = uiLmt_Tbx_CvwLower[i].GetFloat() > uiLmt_Tbx_CvwUpper[i].GetFloat();
                    uiLmt_Tbx_CvwLower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_CvwUpper[i].ForeColor = over ? Color.Red : Color.Black;
                }
                else
                {
                    if (b.Equals(uiLmt_Tbx_CvwUpper[i]))
                    {
                        bool over = uiLmt_Tbx_CvwLower[i].GetFloat() > uiLmt_Tbx_CvwUpper[i].GetFloat();
                        uiLmt_Tbx_CvwLower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_CvwUpper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                }
            }
        }

        private void uiLmt_Tbx_CvwLower_KeyUp(object sender, KeyEventArgs e)
        {
            NTextBox b = sender as NTextBox;
            float v = b.GetFloat();
            for (int i = 0; i < 2; i++)
            {
                if (checkCvwAllApply.Checked)
                {
                    //uiLmt_Tbx_CvwLower[i].SetValue(v);

                    bool over = uiLmt_Tbx_CvwLower[i].GetFloat() > uiLmt_Tbx_CvwUpper[i].GetFloat();
                    uiLmt_Tbx_CvwLower[i].ForeColor = over ? Color.Red : Color.Black;
                    uiLmt_Tbx_CvwUpper[i].ForeColor = over ? Color.Red : Color.Black;
                }
                else
                {
                    if (b.Equals(uiLmt_Tbx_CvwLower[i]))
                    {
                        bool over = uiLmt_Tbx_CvwLower[i].GetFloat() > uiLmt_Tbx_CvwUpper[i].GetFloat();
                        uiLmt_Tbx_CvwLower[i].ForeColor = over ? Color.Red : Color.Black;
                        uiLmt_Tbx_CvwUpper[i].ForeColor = over ? Color.Red : Color.Black;
                    }
                }
            }
        }

        private void uiLmt_Tbx_PcbStop_KeyUp(object sender, KeyEventArgs e)
        {
            bool b = uiLmt_Tbx_PcbStopLower.GetIntValue() > uiLmt_Tbx_PcbStopUpper.GetIntValue();
            uiLmt_Tbx_PcbStopLower.ForeColor = b ? Color.Red : Color.Black;
            uiLmt_Tbx_PcbStopUpper.ForeColor = b ? Color.Red : Color.Black;
        }

        private void uiLmt_Tbx_PSASwingTime_KeyUp(object sender, KeyEventArgs e)
        {
            bool b = uiLmt_Tbx_PSASwingTimeMin.GetIntValue() > uiLmt_Tbx_PSASwingTimeMax.GetIntValue();
            uiLmt_Tbx_PSASwingTimeMin.ForeColor = b ? Color.Red : Color.Black;
            uiLmt_Tbx_PSASwingTimeMax.ForeColor = b ? Color.Red : Color.Black;
        }

        private void uiLmt_Tbx_N2PPM_KeyUp(object sender, KeyEventArgs e)
        {
            bool b = uiLmt_Tbx_N2PPMLower.GetIntValue() > uiLmt_Tbx_N2PPMUpper.GetIntValue();
            uiLmt_Tbx_N2PPMLower.ForeColor = b ? Color.Red : Color.Black;
            uiLmt_Tbx_N2PPMUpper.ForeColor = b ? Color.Red : Color.Black;
        }

        private void uiLmt_Tbx_N2Percent_KeyUp(object sender, KeyEventArgs e)
        {
            bool b = uiLmt_Tbx_PcbStopLower.GetIntValue() > uiLmt_Tbx_N2PercentUpper.GetIntValue();
            uiLmt_Tbx_PcbStopLower.ForeColor = b ? Color.Red : Color.Black;
            uiLmt_Tbx_N2PercentUpper.ForeColor = b ? Color.Red : Color.Black;
        }

        private void uiLmt_Tbx_Lubrication_KeyUp(object sender, KeyEventArgs e)
        {
            bool b = uiLmt_Tbx_LubricationMin.GetIntValue() > uiLmt_Tbx_LubricationMax.GetIntValue() ||
              uiLmt_Tbx_LubricationDefault.GetIntValue() > uiLmt_Tbx_LubricationMax.GetIntValue() ||
              uiLmt_Tbx_LubricationDefault.GetIntValue() < uiLmt_Tbx_LubricationMin.GetIntValue();
            uiLmt_Tbx_LubricationMin.ForeColor = b ? Color.Red : Color.Black;
            uiLmt_Tbx_LubricationMax.ForeColor = b ? Color.Red : Color.Black;
            uiLmt_Tbx_LubricationDefault.ForeColor = b ? Color.Red : Color.Black;
        }

        private void uiSen_Chk_N2Flowrate_CheckedChanged(object sender, EventArgs e)
        {
            uiSen_Cbx_UnitFlowrate.Enabled = uiSen_Chk_N2Flowrate.Checked;
        }

        private void checkStep_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            bool b = check.Checked;
            if (check.Equals(checkStep11T))
            {
                HeaterStepCheckAll(HeaterStepTopChecks[0][0], b);
            }
            else if (check.Equals(checkStep12T))
            {
                HeaterStepCheckAll(HeaterStepTopChecks[0][1], b);
            }
            else if (check.Equals(checkStep13T))
            {
                HeaterStepCheckAll(HeaterStepTopChecks[0][2], b);
            }
            else if (check.Equals(checkStep21T))
            {
                HeaterStepCheckAll(HeaterStepTopChecks[1][0], b);
            }
            else if (check.Equals(checkStep22T))
            {
                HeaterStepCheckAll(HeaterStepTopChecks[1][1], b);
            }
            else if (check.Equals(checkStep23T))
            {
                HeaterStepCheckAll(HeaterStepTopChecks[1][2], b);
            }

            else if (check.Equals(checkStep11B))
            {
                HeaterStepCheckAll(HeaterStepBottomChecks[0][0], b);
            }
            else if (check.Equals(checkStep12B))
            {
                HeaterStepCheckAll(HeaterStepBottomChecks[0][1], b);
            }
            else if (check.Equals(checkStep13B))
            {
                HeaterStepCheckAll(HeaterStepBottomChecks[0][2], b);
            }
            else if (check.Equals(checkStep21B))
            {
                HeaterStepCheckAll(HeaterStepBottomChecks[1][0], b);
            }
            else if (check.Equals(checkStep22B))
            {
                HeaterStepCheckAll(HeaterStepBottomChecks[1][1], b);
            }
            else if (check.Equals(checkStep23B))
            {
                HeaterStepCheckAll(HeaterStepBottomChecks[1][2], b);
            }
            else if (check.Equals(checkStep11C))
            {
                HeaterStepCheckAll(HeaterStepCoolChecks[0][0], b);
            }
            else if (check.Equals(checkStep12C))
            {
                HeaterStepCheckAll(HeaterStepCoolChecks[0][1], b);
            }
            else if (check.Equals(checkStep13C))
            {
                HeaterStepCheckAll(HeaterStepCoolChecks[0][2], b);
            }
            else if (check.Equals(checkStep21C))
            {
                HeaterStepCheckAll(HeaterStepCoolChecks[1][0], b);
            }
            else if (check.Equals(checkStep22C))
            {
                HeaterStepCheckAll(HeaterStepCoolChecks[1][1], b);
            }
            else if (check.Equals(checkStep23C))
            {
                HeaterStepCheckAll(HeaterStepCoolChecks[1][2], b);
            }
        }

        private void checkStep1Top_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(0, check, HeaterStepTopChecks);
        }

        private void checkStep2Top_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(1, check, HeaterStepTopChecks);
        }

        private void checkStep1Bottom_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(0, check, HeaterStepBottomChecks);
        }

        private void checkStep2Bottom_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(1, check, HeaterStepBottomChecks);
        }

        private void checkStep1Front_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(0, check, _heatingStepEntryExitCheckBoxes);
        }

        private void checkStep2Front_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(1, check, _heatingStepEntryExitCheckBoxes);
        }

        private void ChkHeatingStep2Exit_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(1, check, _heatingStepEntryExitCheckBoxes);
        }

        private void ChkHeatingStep1Exit_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(0, check, _heatingStepEntryExitCheckBoxes);
        }

        private void checkStep1Cool_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(0, check, HeaterStepCoolChecks);
        }

        private void checkStep2Cool_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            checkStep_CheckedChanged(1, check, HeaterStepCoolChecks);
        }

        private void checkStep_CheckedChanged(int index, CheckBox check, CheckBox[][][] checks)
        {
            for (int j = 0; j < checks[index].Length; j++)
            {
                for (int k = 0; k < checks[index][j].Length; k++)
                {
                    if (check.Equals(checks[index][j][k]))
                    {
                        bool b = checks[index][j][k].Checked;
                        for (int i = 0; i < checks[index].Length; i++)
                        {
                            if (!check.Equals(checks[index][i][k]))
                            {
                                checks[index][i][k].Enabled = !b;
                            }
                        }
                        SetStepLabelColor(index, k);
                        return;
                    }
                }
            }
        }

        private void checkStep_CheckedChanged(int index, CheckBox check, CheckBox[][] checks)
        {
            for (int j = 0; j < checks[index].Length; j++)
            {
                if (check.Equals(checks[index][j]))
                {
                    bool b = checks[index][j].Checked;
                    for (int i = 0; i < checks[index].Length; i++)
                    {
                        if (!check.Equals(checks[index][i]))
                        {
                            checks[index][i].Enabled = !b;
                        }
                    }
                    SetStepLabelColor(index, 0);
                    return;
                }
            }
        }

        private void check_EnabledChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            check.BackColor = check.Enabled ? System.Drawing.Color.Turquoise : System.Drawing.Color.DarkSlateGray;
        }

        private void checkMotorSensor_CheckedChanged(object sender, EventArgs e)
        {
            EnableChkSensor(uiSen_Chk_MotorSensor.Checked);
            EnableFmsCirculatingMotors();
            EnableFmsCoolingMotors();
            EnableAutoCleaningMotors();
        }

        private void ChkSensorCheckedChanged(object sender, EventArgs e)
        {
            CheckBox check = sender as CheckBox;
            check.BackColor = check.Checked ? System.Drawing.Color.Turquoise : System.Drawing.Color.DarkSlateGray;
        }

        private void checkSensorTop_CheckedChanged(object sender, EventArgs e)
        {
            bool b = ChkTopSensorAll.Checked;
            ChkTopSensorAll.BackColor = ChkTopSensorAll.Checked ? System.Drawing.Color.Turquoise : System.Drawing.Color.DarkSlateGray;
            for (int i = 0; i < ChkTopSensors.Length; i++)
            {
                ChkTopSensors[i].Checked = b;
            }
        }

        private void checkSensorBottom_CheckedChanged(object sender, EventArgs e)
        {
            bool b = ChkBotSensorAll.Checked;
            ChkBotSensorAll.BackColor = ChkBotSensorAll.Checked ? System.Drawing.Color.Turquoise : System.Drawing.Color.DarkSlateGray;
            for (int i = 0; i < ChkBotSensors.Length; i++)
            {
                ChkBotSensors[i].Checked = b;
            }
        }

        private void checkSensorCool_CheckedChanged(object sender, EventArgs e)
        {
            bool b = ChkCoolSensorAll.Checked;
            ChkCoolSensorAll.BackColor = ChkCoolSensorAll.Checked ? System.Drawing.Color.Turquoise : System.Drawing.Color.DarkSlateGray;
            for (int i = 0; i < ChkCoolSensors.Length; i++)
            {
                ChkCoolSensors[i].Checked = b;
            }
        }

        private void chkFMSOverheatEnablesAll_CheckedChanged(object sender, EventArgs e)
        {
            chkFmsCirculatingMotorsAll.BackColor = chkFmsCirculatingMotorsAll.Checked ? Color.Turquoise : Color.DarkSlateGray;
            for (int i = 0; i < chkFmsCirculatingMotors?.Length; i++)
            {
                chkFmsCirculatingMotors[i].Checked = chkFmsCirculatingMotorsAll.Checked;
            }
        }

        private void chkFMSMotionEnablesAll_CheckedChanged(object sender, EventArgs e)
        {
            chkFmsCoolingMotorsAll.BackColor = chkFmsCoolingMotorsAll.Checked ? Color.Turquoise : Color.DarkSlateGray;
            for (int i = 0; i < chkFmsCoolingMotors?.Length; i++)
            {
                chkFmsCoolingMotors[i].Checked = chkFmsCoolingMotorsAll.Checked;
            }
        }

        private void chkAutoCleaningMotorsAll_CheckedChanged(object sender, EventArgs e)
        {
            chkAutoCleaningMotorsAll.BackColor = chkAutoCleaningMotorsAll.Checked ? Color.Turquoise : Color.DarkSlateGray;
            for (int i = 0; i < chkAutoCleaningMotors?.Length; i++)
            {
                chkAutoCleaningMotors[i].Checked = chkAutoCleaningMotorsAll.Checked;
            }
        }

        private void uiMsgs_Btn_DefaultAlarmMsg_Click(object sender, EventArgs e)
        {
            TxtAlarmMessages_Init();
        }

        private void uiBtn_IOExport_Click(object sender, EventArgs e)
        {
            ExportIOMonitorINI();
        }

        private void uiCmb_IOMonitor_SelectionChangeCommitted(object sender, EventArgs e)
        {
            SetIOMonitorNames(CmbIoMonitor.SelectedItem.ToString());
        }

        private void uiSSMC_Tbx_IP_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar.Equals(Convert.ToChar(Keys.Back)) || char.Equals(e.KeyChar, '.')))
            {
                e.Handled = true;
            }
        }

        private void uiSSMC_Tbx_Port_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!(char.IsDigit(e.KeyChar) || e.KeyChar.Equals(Convert.ToChar(Keys.Back))))
            {
                e.Handled = true;
            }
        }

        private void uiMain_Cbx_EquipType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (uiMain_Cbx_EquipType.SelectedIndex == (int)PREF.EQ_TYPE.SINGLE)
            {
                uiMain_Tbx_CvWidthName.Text = "C/V Width";
                uiMain_Tbx_CVWOrg.SetValue(415);
                txtPcbMonitorCount.SetValue(1);
                uiTxt_AutoAcwName.Text = "Anti-C/V Width";
                for (var i = 0; i < uiLmt_Tbx_CvwUpper?.Length; i++) uiLmt_Tbx_CvwUpper[i].SetValue(410);
            }
            else if (uiMain_Cbx_EquipType.SelectedIndex == (int)PREF.EQ_TYPE.DUAL)
            {
                uiMain_Tbx_CvWidthName.Text = "Front CVW, Rear CVW";
                uiMain_Tbx_CVWOrg.SetValue(50);
                txtPcbMonitorCount.SetValue(2);
                uiTxt_AutoAcwName.Text = "Front ACW, Rear ACW";
                for (var i = 0; i < uiLmt_Tbx_CvwUpper?.Length; i++) uiLmt_Tbx_CvwUpper[i].SetValue(250);
            }
        }

        private void uiMaintenanceMessageDefaultButton_Click(object sender, EventArgs e)
        {
            TxtMaintenanceMessages_Init();
        }

        private void uiChk_OnlyUse1stCoolZone_CheckedChanged(object sender, EventArgs e)
        {
            var coolZoneNo = uiMain_Txt_NumberOfZoneC.GetIntValue();
            if (0 < coolZoneNo && coolZoneNo < 6)
            {
                InitializeTCChannels();
                HeatStep_Validated();
                UpdateGUI_LimitPage_ZoneC();
            }
        }

        private void uiChk_AutoAcwUsed_CheckedChanged(object sender, EventArgs e)
        {
            uiPnl_AutoAcwName.Enabled = uiChk_AutoAcwUsed.Checked;
            uiPnl_AutoAcwOrg.Enabled = uiChk_AutoAcwUsed.Checked;
            uiGrp_AutoAcvwLimit.Enabled = uiChk_AutoAcwUsed.Checked;
        }

        private void chkShowBigPcbIcon_CheckedChanged(object sender, EventArgs e)
        {
            var chk = sender as TCheckBox;
            if (chk?.Checked == true)
            {
                txtPcbMonitorCount.SetValue(1);
            }
        }

        private void txtMaxDisplayTemp_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var max = txtMaxDisplayTemp.Text.ToDouble() - 30;

            textTempUpperTopZ1.SetMax = max;
            textTempUpperTopZ2.SetMax = max;
            textTempUpperTopZ3.SetMax = max;
            textTempUpperTopZ4.SetMax = max;
            textTempUpperTopZ5.SetMax = max;
            textTempUpperTopZ6.SetMax = max;
            textTempUpperTopZ7.SetMax = max;
            textTempUpperTopZ8.SetMax = max;
            textTempUpperTopZ9.SetMax = max;
            textTempUpperTopZ10.SetMax = max;
            textTempUpperTopZ11.SetMax = max;
            textTempUpperTopZ12.SetMax = max;
            textTempUpperTopZ13.SetMax = max;
            textTempUpperTopZ14.SetMax = max;
            textTempUpperTopZ15.SetMax = max;
            textTempUpperTopZ16.SetMax = max;

            textTempUpperBotZ1.SetMax = max;
            textTempUpperBotZ2.SetMax = max;
            textTempUpperBotZ3.SetMax = max;
            textTempUpperBotZ4.SetMax = max;
            textTempUpperBotZ5.SetMax = max;
            textTempUpperBotZ6.SetMax = max;
            textTempUpperBotZ7.SetMax = max;
            textTempUpperBotZ8.SetMax = max;
            textTempUpperBotZ9.SetMax = max;
            textTempUpperBotZ10.SetMax = max;
            textTempUpperBotZ11.SetMax = max;
            textTempUpperBotZ12.SetMax = max;
            textTempUpperBotZ13.SetMax = max;
            textTempUpperBotZ14.SetMax = max;
            textTempUpperBotZ15.SetMax = max;
            textTempUpperBotZ16.SetMax = max;


            textTempLowerTopZ1.SetMax = max;
            textTempLowerTopZ2.SetMax = max;
            textTempLowerTopZ3.SetMax = max;
            textTempLowerTopZ4.SetMax = max;
            textTempLowerTopZ5.SetMax = max;
            textTempLowerTopZ6.SetMax = max;
            textTempLowerTopZ7.SetMax = max;
            textTempLowerTopZ8.SetMax = max;
            textTempLowerTopZ9.SetMax = max;
            textTempLowerTopZ10.SetMax = max;
            textTempLowerTopZ11.SetMax = max;
            textTempLowerTopZ12.SetMax = max;
            textTempLowerTopZ13.SetMax = max;
            textTempLowerTopZ14.SetMax = max;
            textTempLowerTopZ15.SetMax = max;
            textTempLowerTopZ16.SetMax = max;


            textTempLowerBotZ1.SetMax = max;
            textTempLowerBotZ2.SetMax = max;
            textTempLowerBotZ3.SetMax = max;
            textTempLowerBotZ4.SetMax = max;
            textTempLowerBotZ5.SetMax = max;
            textTempLowerBotZ6.SetMax = max;
            textTempLowerBotZ7.SetMax = max;
            textTempLowerBotZ8.SetMax = max;
            textTempLowerBotZ9.SetMax = max;
            textTempLowerBotZ10.SetMax = max;
            textTempLowerBotZ11.SetMax = max;
            textTempLowerBotZ12.SetMax = max;
            textTempLowerBotZ13.SetMax = max;
            textTempLowerBotZ14.SetMax = max;
            textTempLowerBotZ15.SetMax = max;
            textTempLowerBotZ16.SetMax = max;


            uiTbx_EntLower.SetMax = max;
            uiTbx_EntUpper.SetMax = max;

            uiTbx_CoolLower0.SetMax = max;
            uiTbx_CoolLower1.SetMax = max;
            uiTbx_CoolLower2.SetMax = max;
            uiTbx_CoolLower3.SetMax = max;
            uiTbx_CoolLower4.SetMax = max;

            uiTbx_CoolUpper0.SetMax = max;
            uiTbx_CoolUpper1.SetMax = max;
            uiTbx_CoolUpper2.SetMax = max;
            uiTbx_CoolUpper3.SetMax = max;
            uiTbx_CoolUpper4.SetMax = max;

            TxtExitZoneSetMin.ValueMaximum = max.ToDecimal();
            TxtExitZoneSetMax.ValueMaximum = max.ToDecimal();
        }

        private void btnAllApply_TempOffset_Click(object sender, EventArgs e)
        {
            AllApply_TblTempOffset();
        }

        private void chkPlc2Enabled_CheckedChanged(object sender, EventArgs e)
        {
            CmbPortNamePlc2.Enabled = ChkEnabledPlc2.Checked;
            pnlN2FluxMonitor.Enabled = ChkEnabledPlc2.Checked;
            pnlRegulatorMonitor.Enabled = ChkEnabledPlc2.Checked;
            pnlDuctMonitor.Enabled = ChkEnabledPlc2.Checked;
        }

    }
}
