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
        #region Tmp Offset
        private void InitUI_TmpOffset()
        {
            for (int i = 0, j = 1; i < 19; i++, j++)
            {
                var isVisible = i < uiMain_Tbx_NumZoneH.GetIntValue();

                uiMain_Lbl_TmpOffset[i] = uiMain_Gbx_TmpOffset.Controls["labelOffsetZ" + j] as Label;
                uiMain_Lbl_TmpOffset[i].Visible = isVisible;

                uiMain_Tbx_TmpOffset_Top[i] = uiMain_Gbx_TmpOffset.Controls["textTOT" + j] as NTextBox;
                uiMain_Tbx_TmpOffset_Top[i].Enabled = uiMain_Chk_TmpOffsetSW.Checked;
                uiMain_Tbx_TmpOffset_Top[i].Visible = isVisible;
                uiMain_Tbx_TmpOffset_Top[i].SetMax = 100;
                uiMain_Tbx_TmpOffset_Top[i].SetMin = -100;
                uiMain_Tbx_TmpOffset_Top[i].SetMinus = true;
                uiMain_Tbx_TmpOffset_Top[i].KeyUp += uiMain_Tbx_TmpOffset_KeyUp;

                uiMain_Tbx_TmpOffset_Bot[i] = uiMain_Gbx_TmpOffset.Controls["textTOB" + j] as NTextBox;
                uiMain_Tbx_TmpOffset_Bot[i].Enabled = uiMain_Chk_TmpOffsetSW.Checked;
                uiMain_Tbx_TmpOffset_Bot[i].Visible = isVisible;
                uiMain_Tbx_TmpOffset_Bot[i].SetMax = 100;
                uiMain_Tbx_TmpOffset_Bot[i].SetMin = -100;
                uiMain_Tbx_TmpOffset_Bot[i].SetMinus = true;
                uiMain_Tbx_TmpOffset_Bot[i].KeyUp += uiMain_Tbx_TmpOffset_KeyUp;
            }
        }

        private void UpdateUI_TmpOffset()
        {
            uiMain_Chk_TmpOffsetSW.Checked = PREF.Get().SetTempOffsetSW;

            int[] offsetTop = PREF.Get().SetTempOffsetTop;
            int[] offsetBot = PREF.Get().SetTempOffsetBot;

            for (int i = 0; i < offsetTop.Length; i++)
            {
                uiMain_Tbx_TmpOffset_Top[i].SetValue(offsetTop[i]);
            }

            for (int i = 0; i < offsetBot.Length; i++)
            {
                uiMain_Tbx_TmpOffset_Bot[i].SetValue(offsetBot[i]);
            }
        }

        private void UpdateData_TmpOffset()
        {
            if (!_reStart)
            {
                _reStart = PREF.Get().SetTempOffsetSW != uiMain_Chk_TmpOffsetSW.Checked;
            }
            PREF.Get().SetTempOffsetSW = uiMain_Chk_TmpOffsetSW.Checked;

            var offsetTop = new int[PREF.Get().NumTopZone];
            var offsetBot = new int[PREF.Get().NumBotZone];

            try
            {
                for (int i = 0; i < offsetTop.Length; i++)
                {
                    offsetTop[i] = uiMain_Tbx_TmpOffset_Top[i].GetIntValue();
                    if (!_reStart)
                    {
                        if (PREF.Get().SetTempOffsetTop.Length == offsetTop.Length)
                        {
                            _reStart = PREF.Get().SetTempOffsetTop[i] != offsetTop[i];
                        }
                        else
                        {
                            _reStart = true;
                        }
                    }
                }
                for (int i = 0; i < offsetBot.Length; i++)
                {
                    offsetBot[i] = uiMain_Tbx_TmpOffset_Bot[i].GetIntValue();
                    if (!_reStart)
                    {
                        if (PREF.Get().SetTempOffsetBot.Length == offsetBot.Length)
                        {
                            _reStart = PREF.Get().SetTempOffsetBot[i] != offsetBot[i];
                        }
                        else
                        {
                            _reStart = true;
                        }
                    }
                }

                PREF.Get().SetTempOffsetTop = offsetTop;
                PREF.Get().SetTempOffsetBot = offsetBot;
            }
            catch (Exception ex)
            {
                Debugs.Get.MMI.Error(ex);
            }
        }

        private void uiMain_Tbx_TmpOffset_KeyUp(object sender, EventArgs ea)
        {
            if (uiMain_Chk_TmpOffsetAllApply.Checked)
            {
                NTextBox b = sender as NTextBox;
                int v = b.GetIntValue();

                // top
                var end = uiMain_Tbx_NumZoneH.GetIntValue() + (chkUseEntryZone.Checked ? 1 : 0) + (uiMain_Chk_UseZoneC.Checked ? uiMain_Txt_NumberOfZoneC.GetIntValue() : 0);
                for (int i = 0; i < end; i++)
                {
                    uiMain_Tbx_TmpOffset_Top[i].SetValue(v);
                }

                for (int i = end; i < 16; i++)
                {
                    uiMain_Tbx_TmpOffset_Top[i].SetValue(0);
                }

                // bot
                for (int i = 0; i < uiMain_Tbx_NumZoneH.GetIntValue(); i++)
                {
                    uiMain_Tbx_TmpOffset_Bot[i].SetValue(v);
                }

                for (int i = uiMain_Tbx_NumZoneH.GetIntValue(); i < 16; i++)
                {
                    uiMain_Tbx_TmpOffset_Bot[i].SetValue(0);
                }
            }
        }

        private void uiMain_Chk_TmpOffset_CheckedChanged(object sender, EventArgs e)
        {
            uiMain_Chk_TmpOffsetAllApply.Enabled = uiMain_Chk_TmpOffsetSW.Checked;

            // top
            var end = uiMain_Tbx_NumZoneH.GetIntValue() + (chkUseEntryZone.Checked ? 1 : 0) + (uiMain_Chk_UseZoneC.Checked ? uiMain_Txt_NumberOfZoneC.GetIntValue() : 0);
            for (int i = 0; i < end; i++)
            {

                uiMain_Lbl_TmpOffset[i].Visible = uiMain_Chk_TmpOffsetSW.Checked;

                uiMain_Tbx_TmpOffset_Top[i].Enabled = uiMain_Chk_TmpOffsetSW.Checked;
                uiMain_Tbx_TmpOffset_Top[i].Visible = uiMain_Chk_TmpOffsetSW.Checked;

                if (uiMain_Chk_TmpOffsetSW.Checked == false)
                {
                    uiMain_Tbx_TmpOffset_Top[i].SetValue(0);
                }
            }

            // bot
            for (var i = 0; i < uiMain_Tbx_NumZoneH.GetIntValue(); i++)
            {
                uiMain_Tbx_TmpOffset_Bot[i].Enabled = uiMain_Chk_TmpOffsetSW.Checked;
                uiMain_Tbx_TmpOffset_Bot[i].Visible = uiMain_Chk_TmpOffsetSW.Checked;

                if (uiMain_Chk_TmpOffsetSW.Checked == false)
                {
                    uiMain_Tbx_TmpOffset_Bot[i].SetValue(0);
                }
            }
        }
        #endregion

        #region Temp Offset
        private TNumBox[] nbxTempOffsetHeatTops;
        private TNumBox[] nbxTempOffsetHeatBots;
        private TNumBox[] nbxTempOffsetCools;
        private TNumBox nbxTempOffsetEntry;
        private TNumBox nbxTempOffsetExit;

        private void InitializeTblTempOffset()
        {
            if (tblTempOffset == null) return;

            nbxTempOffsetHeatTops = new TNumBox[16];
            nbxTempOffsetHeatBots = new TNumBox[16];
            for (int i = 0; i < 16; i++)
            {
                nbxTempOffsetHeatTops[i] = new TNumBox(0, 10, 0, "%", "") { Dock = DockStyle.Fill, Margin = new Padding(0) };
                nbxTempOffsetHeatBots[i] = new TNumBox(0, 10, 0, "%", "") { Dock = DockStyle.Fill, Margin = new Padding(0) };

                tblTempOffset.Controls.Add(nbxTempOffsetHeatTops[i], i + 1, 1);
                tblTempOffset.Controls.Add(nbxTempOffsetHeatBots[i], i + 1, 2);
            }

            nbxTempOffsetCools = new TNumBox[5];
            for (int i = 0; i < 5; i++)
            {
                nbxTempOffsetCools[i] = new TNumBox(0, 10, 0, "%", "") { Dock = DockStyle.Fill, Margin = new Padding(0) };

                tblTempOffset.Controls.Add(nbxTempOffsetCools[i], i + 1, 4);
            }

            nbxTempOffsetEntry = new TNumBox(0, 10, 0, "%", "") { Dock = DockStyle.Fill, Margin = new Padding(0) };
            tblTempOffset.Controls.Add(nbxTempOffsetEntry, 1, 3);

            nbxTempOffsetExit = new TNumBox(0, 10, 0, "%", "") { Dock = DockStyle.Fill, Margin = new Padding(0) };
            tblTempOffset.Controls.Add(nbxTempOffsetExit, 1, 5);

            UpdateVisibleTblTempOffset();
            LoadTblTempOffset();
        }

        private void UpdateVisibleTblTempOffset()
        {
            var count = uiMain_Tbx_NumZoneH.GetIntValue();
            for (int i = 0; i < 16; i++)
            {
                nbxTempOffsetHeatTops[i].Visible = i < count;
                nbxTempOffsetHeatBots[i].Visible = i < count;
            }
            for (int i = 0; i < 5; i++)
            {
                nbxTempOffsetCools[i].Visible = i < uiMain_Txt_NumberOfZoneC.GetIntValue();
            }

            nbxTempOffsetEntry.Visible = chkUseEntryZone.Checked;
            nbxTempOffsetExit.Visible = chkUseExitZone.Checked;
        }

        private void LoadTblTempOffset()
        {
            for (int i = 0; i < 16; i++)
            {
                nbxTempOffsetHeatTops[i].Value = TempOffset.Get.RatioHeatTops[i] * 100 - 100;
                nbxTempOffsetHeatBots[i].Value = TempOffset.Get.RatioHeatBots[i] * 100 - 100;
            }
            for (int i = 0; i < 5; i++)
            {
                nbxTempOffsetCools[i].Value = TempOffset.Get.RatioCools[i] * 100 - 100;
            }
            nbxTempOffsetEntry.Value = TempOffset.Get.RatioEntry * 100 - 100;
            nbxTempOffsetExit.Value = TempOffset.Get.RatioExit * 100 - 100;
        }

        private void SaveTblTempOffset()
        {
            for (int i = 0; i < nbxTempOffsetHeatTops.Length; i++)
            {
                TempOffset.Get.RatioHeatTops[i] = nbxTempOffsetHeatTops[i].Value / 100 + 1;
                TempOffset.Get.RatioHeatBots[i] = nbxTempOffsetHeatBots[i].Value / 100 + 1;
            }
            for (int i = 0; i < nbxTempOffsetCools.Length; i++)
            {
                TempOffset.Get.RatioCools[i] = nbxTempOffsetCools[i].Value / 100 + 1;
            }
            TempOffset.Get.RatioEntry = nbxTempOffsetEntry.Value / 100 + 1;
            TempOffset.Get.RatioExit = nbxTempOffsetExit.Value / 100 + 1;

            TempOffset.Set();
        }

        private void AllApply_TblTempOffset()
        {
            for (int i = 0; i < 16; i++)
            {
                nbxTempOffsetHeatTops[i].Value = numAllApply_TempOffset.Value;
                nbxTempOffsetHeatBots[i].Value = numAllApply_TempOffset.Value;
            }
            for (int i = 0; i < 5; i++)
            {
                nbxTempOffsetCools[i].Value = numAllApply_TempOffset.Value;
            }
            nbxTempOffsetEntry.Value = numAllApply_TempOffset.Value;
            nbxTempOffsetExit.Value = numAllApply_TempOffset.Value;
        }
        #endregion
    }
}
