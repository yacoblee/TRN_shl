using Microsoft.WindowsAPICodePack.Dialogs.Controls;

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

namespace RTPM._02_Pages._03_RtpmSensorDataView
{
    public partial class TcSensorEditor : Form
    {
        private Label[] uiLblNames = new Label[16];
        private NumericUpDown2[] uiNudValues = new NumericUpDown2[16];
        private decimal[] _tcValues = new decimal[16];


        private Label[] uiLblZoneNames = new Label[16];
        private Label[] uiLblZoneValues = new Label[16];
        private Label[] uiLblZoneTargetValues = new Label[16];

        public TcSensorEditor()
        {
            InitializeComponent();

            InitializeUiTblTcSensorEdit();

            for (int i = 0; i < 16; i++) {
                uiLblZoneNames[i] = new Label() {
                    Dock = DockStyle.Fill,
                    Text = $"Zone{i + 1}",
                    AutoSize = false,
                    Margin = new Padding(1),
                    BackColor = Color.LightSteelBlue,
                    ForeColor = Color.White,
                    Font = new Font("맑은 고딕", 9, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                uiTlpZones.Controls.Add(uiLblZoneNames[i], i + 1, 0);

                uiLblZoneValues[i] = new Label() {
                    Dock = DockStyle.Fill,
                    Text = $"0",
                    AutoSize = false,
                    Margin = new Padding(1),
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    Font = new Font("맑은 고딕", 9, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                uiTlpZones.Controls.Add(uiLblZoneValues[i], i + 1, 1);

                uiLblZoneTargetValues[i] = new Label() {
                    Dock = DockStyle.Fill,
                    Text = $"0",
                    AutoSize = false,
                    Margin = new Padding(1),
                    BackColor = Color.White,
                    ForeColor = Color.Black,
                    Font = new Font("맑은 고딕", 9, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                };
                uiTlpZones.Controls.Add(uiLblZoneTargetValues[i], i + 1, 2);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            e.Cancel = true;
            Hide();
        }

        private void InitializeUiTblTcSensorEdit()
        {
            for (int i = 0; i < 16; i++) {
                uiLblNames[i] = new Label() {
                    Dock = DockStyle.Fill,
                    Text = $"CH{i + 1}",
                    AutoSize = false,
                    Margin = new Padding(1),
                    BackColor = Color.LightSteelBlue,
                    ForeColor = Color.White,
                    Font = new Font("맑은 고딕", 9, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                };

                uiNudValues[i] = new NumericUpDown2() {
                    ID = i,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(1),
                    Font = new Font("맑은 고딕", 9),
                    TextAlign = HorizontalAlignment.Center,
                    Maximum = 400,
                    Minimum = 0,
                    Increment = 1,
                    DecimalPlaces = 1,

                };
                uiNudValues[i].ValueChanged += TcSensorEditor_ValueChanged;

                uiTblTcSensorEdit.Controls.Add(uiLblNames[i], i + 1, 0);
                uiTblTcSensorEdit.Controls.Add(uiNudValues[i], i + 1, 1);
            }

        }

        private void TcSensorEditor_ValueChanged(object sender, EventArgs e)
        {
            var ui = sender as NumericUpDown2;
            var id = ui.ID;

            var diff = Math.Round(ui.Value - _tcValues[id]);
            if (diff < 0) {
                diff--;
            }
            else if (diff > 0) {
                diff++;
            }

            SetZoneTarget(id, uiLblZoneValues[id].Text.ToDecimal() + diff);
        }

        public void SetValue(int index, decimal value)
        {
            _tcValues[index] = value;
            if (uiNudValues[index].Minimum <= value && 
                value <= uiNudValues[index].Maximum) {
                uiNudValues[index].Value = value; 
            }
        }

        public decimal GetValue(int index)
        {
            return uiNudValues[index].Value;
        }

        private void SetZoneTarget(int index, decimal value)
        {
            uiLblZoneTargetValues[index].Text = value.ToString();
            if (uiLblZoneTargetValues[index].Text != uiLblZoneValues[index].Text) {
                uiLblZoneTargetValues[index].BackColor = Color.Pink;
            }
            else {
                uiLblZoneTargetValues[index].BackColor = Color.White;
            }
        }

        public void SetZoneSvs(int zoneCount, List<double> zoneSvs)
        {
            for (int i = 0; i < zoneSvs.Count; i++) {
                uiLblZoneValues[i].Text = zoneSvs[i].ToString();
            }

            for (int i = 0; i < uiLblZoneTargetValues.Length; i++) {
                uiLblZoneTargetValues[i].Text = "0";
                if (i < zoneSvs.Count) {
                    uiLblZoneTargetValues[i].Text = zoneSvs[i].ToString();
                }
            }

            for (int i = 0; i < 16; i++) {
                if (i < zoneCount) {
                    uiLblNames[i].Visible = true;
                    uiNudValues[i].Visible = true;

                    uiLblZoneNames[i].Visible = true;
                    uiLblZoneValues[i].Visible = true;
                    uiLblZoneTargetValues[i].Visible = true;
                }
                else {
                    uiLblNames[i].Visible = false;
                    uiNudValues[i].Visible = false;

                    uiLblZoneNames[i].Visible = false;
                    uiLblZoneValues[i].Visible = false;
                    uiLblZoneTargetValues[i].Visible = false;
                }
            }
        }
    }

    public class NumericUpDown2 : NumericUpDown
    {
        public int ID { get; set; }
    }
}
