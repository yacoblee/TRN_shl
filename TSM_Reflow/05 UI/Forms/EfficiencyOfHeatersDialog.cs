using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow
{
    public partial class UiForm_EfficiencyOfHeaters : Form
    {
        private Label[] uiNames;
        private Label[] uiValues;
        private Label[] uiUnits;

        public UiForm_EfficiencyOfHeaters()
        {
            InitializeComponent();
            InitializeNameLabels(PREF.Get().NumEntireZone);
            InitializeValueLabels(PREF.Get().NumEntireZone);
            InitializeUnitLabels(PREF.Get().NumEntireZone);
            InitializeTableLayout(PREF.Get().NumEntireZone);
        }

        public void UpdateValue(int index, float value)
        {
            if (InvokeRequired)
            {
               this?.Invoke(new Action<int, float>(UpdateValue), index, value);
            }
            else
            {
                if (index < uiValues.Length)
                {
                    uiValues[index].Text = $"{value:0.0}";
                }
            }
        }

        private void InitializeTableLayout(int numberOfHeaters)
        {
            if (uiTableLayout.RowCount != numberOfHeaters)
            {
                uiTableLayout.RowStyles.Clear();
            }
            else
            {
                return;
            }

            for (int i = 0; i < numberOfHeaters; i++)
            {
                uiTableLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
                uiTableLayout.Controls.Add(uiNames[i], 0, i);
                uiTableLayout.Controls.Add(uiValues[i], 1, i);
                uiTableLayout.Controls.Add(uiUnits[i], 2, i);
            }
        }

        private void InitializeNameLabels(int numberOfHeaters)
        {
            if (uiNames == null)
            {
                uiNames = new Label[numberOfHeaters];
            }

            for (int i = 0; i < uiNames?.Length; i++)
            {
                if (i < PREF.Get().NumEntireZone)
                {
                    if (i < PREF.Get().NumHeatZone)
                    {
                        if (i % 2 == 0) // TOP
                        {
                            uiNames[i] = GetDefaultNameLabel($"{i / 2 + 1:D2} Top Heater Efficiency");
                        }
                        else // BOT
                        {
                            uiNames[i] = GetDefaultNameLabel($"{i / 2 + 1:D2} Bot Heater Efficiency");
                        }
                    }
                    else if (i == PREF.Get().IdxEntryZone)
                    {
                        uiNames[i] = GetDefaultNameLabel("Entry Heater Efficiency");
                    }
                    else if (i >= PREF.Get().IdxCoolZone)
                    {
                        if (PREF.Get().IsMOBIS)
                        {
                            if (i == PREF.Get().IdxCoolZone)
                                uiNames[i] = GetDefaultNameLabel($"{i - PREF.Get().IdxCoolZone + 1} Cool Heater Efficiency");
                            else
                                uiNames[i] = GetDefaultNameLabel($"N/A");
                        }
                        else
                        {
                            uiNames[i] = GetDefaultNameLabel($"{i - PREF.Get().IdxCoolZone} Cool Heater Efficiency");
                        }
                    }
                }
                else
                {
                    uiNames[i] = GetDefaultNameLabel($"N/A");
                }
            }
        }

        private void InitializeValueLabels(int numberOfHeaters)
        {
            if (uiValues == null)
            {
                uiValues = new Label[numberOfHeaters];
            }

            for (int i = 0; i < uiValues?.Length; i++)
            {
                uiValues[i] = GetDefaulValueLabel("0");
            }
        }

        private void InitializeUnitLabels(int numberOfHeaters)
        {
            if (uiUnits == null)
            {
                uiUnits = new Label[numberOfHeaters];
            }

            for (int i = 0; i < uiUnits?.Length; i++)
            {
                uiUnits[i] = GetDefaulUnitLabel("%");
            }
        }

        private Label GetDefaultNameLabel(string text)
        {
            return new Label()
            {
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Malgun Gothic", 12, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                BackColor = Color.DarkGray,
                TextAlign = ContentAlignment.MiddleLeft,
                Text = text,
            };
        }

        private Label GetDefaulValueLabel(string value)
        {
            return new Label()
            {
                BorderStyle = BorderStyle.Fixed3D,
                Font = new Font("Malgun Gothic", 12, FontStyle.Regular),
                AutoSize = false,
                Dock = DockStyle.Fill,
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleRight,
                Text = value,
            };
        }

        private Label GetDefaulUnitLabel(string unit)
        {
            return new Label()
            {
                BorderStyle = BorderStyle.None,
                Font = new Font("Malgun Gothic", 12, FontStyle.Regular),
                AutoSize = false,
                Dock = DockStyle.Fill,
                ForeColor = Color.Black,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Text = unit,
            };
        }
    }
}
