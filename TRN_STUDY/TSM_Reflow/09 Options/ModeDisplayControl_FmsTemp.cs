using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using TSM_Reflow;

namespace TSM_Reflow.SubPanel
{
    public partial class ModeDisplayControl

    {        
        public event Action FmsTmpMntAlarmed;

        private void OnFmsTmpMntAlarmed()
        {
            if (!PnlFmsTmpMnt.Visible)
                return;

            FmsTmpMntAlarmed?.Invoke();
        }

        private Label[] LblFmsTmpNames;
        private Label[] LblFmsTmpMnts;

        public void HideFmsTmp(bool hide)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action<bool>(HideFmsTmp), hide);
            }
            else
            {
                PnlFmsTmpMnt.Visible = !hide;
            }
        }

        private void LblFmsTmpMnts_Initial()
        {
            if (LblFmsTmpNames == null)
            {
                LblFmsTmpNames = new Label[4];
                for (int i = 0; i < LblFmsTmpNames?.Length; i++)
                {
                    LblFmsTmpNames[i] = new Label()
                    {
                        ForeColor = Color.White,
                        BackColor = Color.LimeGreen,
                        Text = $"FMS {i + 1}",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Margin = new Padding(1),
                        Visible = i < FmsTmpSettings.Get.Count,
                    };
                    PnlFmsTmpMnt.Controls.Add(LblFmsTmpNames[i], i + 1, 0);
                }
            }
            if (LblFmsTmpMnts == null)
            {
                LblFmsTmpMnts = new Label[4];
                for (int i = 0; i < LblFmsTmpMnts?.Length; i++)
                {
                    LblFmsTmpMnts[i] = new Label()
                    {
                        ForeColor = Color.White,
                        BackColor = Color.LimeGreen,
                        Text = "0℃",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Margin = new Padding(1),
                        Visible = i < FmsTmpSettings.Get.Count,
                    };
                    PnlFmsTmpMnt.Controls.Add(LblFmsTmpMnts[i], i + 1, 1);
                }
            }
            PnlFmsTmpMnt.Visible = PREF2.Get.UseFmsTempMonitoring;
        }

        public void SetForwardDirection(bool forward)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action<bool>(SetForwardDirection), forward);
            }
            else
            {
                if (forward)
                {
                    PnlFmsTmpMnt.ColumnStyles[0].Width = 0;
                    PnlFmsTmpMnt.ColumnStyles[5].Width = 65;
                }
                else
                {
                    PnlFmsTmpMnt.ColumnStyles[0].Width = 65;
                    PnlFmsTmpMnt.ColumnStyles[5].Width = 0;
                }
            }
        }

        public void UpdateUI_FmsTmpVisible()
        {
            for (int i = 0; i < 4; i++)
            {
                LblFmsTmpNames[i].Visible = i < FmsTmpSettings.Get.Count;
                LblFmsTmpMnts[i].Visible = i < FmsTmpSettings.Get.Count;
            }
        }

        public void SetFmsTmp(int index, int value)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action<int, int>(SetFmsTmp), index, value);
            }
            else
            {
                if (!PREF2.Get.UseFmsTempMonitoring)
                    return;

                var ucl = FmsTmpSettings.Get.Uppers[index];
                var lcl = FmsTmpSettings.Get.Lowers[index];

                if (ucl >= value && value >= lcl)
                {
                    LblFmsTmpMnts[index].BackColor = Color.LimeGreen;
                }
                else
                {
                    LblFmsTmpMnts[index].BackColor = Color.DarkRed;
                    if (index < FmsTmpSettings.Get.Count)
                    {
                        OnFmsTmpMntAlarmed();
                    }
                }

                LblFmsTmpMnts[index].Text = $"{value}℃";
            }
        }

        public string GetFmsTmp(int index)
        {
            return LblFmsTmpMnts[index].Text;
        }


    }
}
