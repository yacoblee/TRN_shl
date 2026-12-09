using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using TsmReference;
using System.Linq;

namespace TSM_Reflow.SubPanel
{
    public partial class InverterMonitor : UserControl
    {
        public event TEvent<int, float> ChangedPV;
        protected virtual void OnChangedPV(int id, float val)
        {
            if (ChangedPV != null) ChangedPV(this, id, val);
        }
        
        public event TEvent<int, float> ChangedSV;
        protected virtual void OnChangedSV(int id, float val)
        {
            if (ChangedSV != null) ChangedSV(this, id, val);
        }

        public event Action ValueChanged;
        protected void OnValueChanged() {
            if (ValueChanged == null)
                return;

            ValueChanged();
        }

        public event TEvent<string> UnitChanged;

        private const int OFFSET = 0;

        private Label[] uiNameLabel;
        private Label[] uiPvLabel;
        private Label[] uiSvLabel;

        private Main main;

        private bool[] isRun = new bool[5];

        public InverterMonitor(Main main)
        {
            InitializeComponent();
            this.main = main;
            SetUnit();
            setBlowerFanInput();
        }

        private void SetUnit()
        {
            string unitSz = "";

            if (PREF.Get().SetBlowerUnit == PREF.BLOWER_HZ) {
                panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.blowerHZ;
                unitSz = "Hz";
            }
            else if (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM) {
                panel1.BackgroundImage = global::TSM_Reflow.Properties.Resources.blowerRPM;
                unitSz = "rpm";
            }
            //label1.Text = Preference.Get().GetBlowerUnitString();

            UnitChanged?.Invoke(this, unitSz);
            PV.Get.BmsUnit = unitSz;
        }

        public void SetRun(int index, bool b)
        {
            if (uiNameLabel.Length > index) {
                isRun[index] = b;
                uiNameLabel[index].BackColor = b ? ConveyorMonitor.RUN_BCOLOR : ConveyorMonitor.STOP_BCOLOR;
                uiNameLabel[index].ForeColor = b ? ConveyorMonitor.RUN_FCOLOR : ConveyorMonitor.STOP_FCOLOR;
            }
        }

        public bool SetPV(int index, string v)
        {
            if (uiPvLabel.Length > index) {
                string oldVal = uiPvLabel[index].Text;

                uiPvLabel[index].Text = v + " " + (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM ? "RPM" : "Hz");

                if (oldVal != uiPvLabel[index].Text) {
                    OnValueChanged();
                    OnChangedPV(index, v.ToFloat());
                }

                return true;
            }
            return false;
        }

        public void SetSV(int index, string v)
        {
            if (uiSvLabel.Length > index) {
                string oldVal = uiSvLabel[index].Text;

                uiSvLabel[index].Text = v + " " + (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM ? "RPM" : "Hz");

                if (oldVal != uiSvLabel[index].Text) {
                    OnValueChanged();
                    OnChangedSV(index, v.ToFloat());
                }
            }
        }

        public string GetValueStringForFDC_SEFlipChip()
        {
            string ret = "";
            if (uiPvLabel != null) {
                for (int i = 0; i < uiPvLabel.Length; i++) {
                    string v = uiPvLabel[i].Text;
                    v = v.Replace("RPM", "");
                    v = v.Replace("Hz", "");
                    ret += (i != 0 ? "\r\n" : "") + "Fan_Speed" + (i + 1) + "=" + v.Trim();
                }
            }
            return ret;
        }

        public string[] GetBmsNames()
        {
            return uiNameLabel?.Select(x => x.Text).ToArray();
        }

        public string[] GetBmsPvs()
        {
            return uiPvLabel?.Select(x => x.Text.Remove("RPM").Remove("Hz")).ToArray();
        }

        public string GetValueStringForFDC_SEFlipChipSuction()
        {
            string ret = "";
            if( uiPvLabel != null )
            {
                for( int i = 0; i < uiPvLabel.Length; i++ )
                {
                    string v = uiPvLabel[i].Text;
                    v = v.Replace( "RPM", "" );
                    v = v.Replace( "Hz", "" );
                    //ret += (i != 0 ? "\r\n" : "") + uiNameLabel[i].Text + "=" + v.Trim();
                    if (uiPvLabel.Length == 2 && i == 1 )
                    {
                        //ret += $"\r\n{PREF.Get().FDC1_2ndIvtName.Trim()}={PREF.Get().FDC1_2ndIvtPv.Trim()}";
                        ret += $"\r\n{PREF.Get().FDC1_2ndIvtName.Trim()}={SCT.Get().PVs[0]}";
                        ret += $"\r\n{uiNameLabel[i].Text}={v.Trim()}";
                    }
                    else
                    {
                        ret += ( i != 0 ? "\r\n" : "" ) + uiNameLabel[i].Text + "=" + v.Trim();
                    }
                }
            }
            return ret;
        }

        public string GetPvString(string separator)
        {
            string ret = "";
            if (uiPvLabel != null) {
                for (int i = 0; i < uiPvLabel.Length; i++) {
                    ret += uiPvLabel[i].Text;
                    if (i != uiPvLabel.Length - 1) {
                        ret += separator;
                    }
                }
            }
            return ret;
        }

        public int GetDefaultWidth()
        {
            return labelBlowerPanelSec.Width + panel1.Width;
        }

        public int GetValueCount()
        {
            return uiNameLabel.Length;
        }

        public void SetLabelText(string div, string pv, string sv)
        {
            labelBlowerPanelSec.Text = div;
            labelBlowerPanelPv.Text = pv;
            labelBlowerPanelSv.Text = sv;
        }

        private void setBlowerFanInput()
        {
            if (Main.BMS_NAMES != null && Main.BMS_NAMES.Length != 0) {
                int length = Main.BMS_NAMES.Length;
                uiNameLabel = new Label[length];
                uiPvLabel = new Label[length];
                uiSvLabel = new Label[length];

                panel2.Location = new Point(labelBlowerPanelSec.Location.X + labelBlowerPanelSec.Width, labelBlowerPanelSec.Location.Y);
                panel3.Location = new Point(labelBlowerPanelPv.Location.X + labelBlowerPanelPv.Width, labelBlowerPanelPv.Location.Y);
                panel4.Location = new Point(labelBlowerPanelSv.Location.X + labelBlowerPanelSv.Width, labelBlowerPanelSv.Location.Y);
                int panelWidth = panel2.Width;
                int xoffset = OFFSET;
                int pieceWidth = (panelWidth / Main.BMS_NAMES.Length) - xoffset;

                for (int i = 0; i < Main.BMS_NAMES.Length; i++) {
                    uiNameLabel[i] = ConveyorMonitor.GetLabel(Main.BMS_NAMES[i].Trim(), xoffset, pieceWidth, panel2.Height);
                    uiPvLabel[i] = ConveyorMonitor.GetVLabel(xoffset, pieceWidth, panel2.Height);
                    uiSvLabel[i] = ConveyorMonitor.GetVLabel(xoffset, pieceWidth, panel2.Height);

                    panel2.Controls.Add(uiNameLabel[i]);
                    panel3.Controls.Add(uiPvLabel[i]);
                    panel4.Controls.Add(uiSvLabel[i]);

                    xoffset += pieceWidth + OFFSET;
                }
            }
        }

        public int Resize_Panel(int ww)
        {
            this.Width = ww;

            int w = this.Width - labelBlowerPanelSec.Width - panel1.Width - 5 * uiNameLabel.Length;
            panel2.Width = w;
            panel3.Width = w;
            panel4.Width = w;

            panel2.Location = new Point(labelBlowerPanelSec.Location.X + labelBlowerPanelSec.Width, labelBlowerPanelSec.Location.Y);
            panel3.Location = new Point(labelBlowerPanelPv.Location.X + labelBlowerPanelPv.Width, labelBlowerPanelPv.Location.Y);
            panel4.Location = new Point(labelBlowerPanelSv.Location.X + labelBlowerPanelSv.Width, labelBlowerPanelSv.Location.Y);
            ww = panel4.Location.X + panel4.Width;

            int panelWidth = panel2.Width;
            int xoffset = OFFSET;
            int pieceWidth = (panelWidth / uiNameLabel.Length) - xoffset;

            for (int i = 0; i < uiNameLabel.Length; i++) {
                uiNameLabel[i].Size = new Size(pieceWidth, panel2.Height);
                uiNameLabel[i].Location = new Point(xoffset, 0);

                uiPvLabel[i].Size = new Size(pieceWidth, panel2.Height);
                uiPvLabel[i].Location = new Point(xoffset, 0);

                uiSvLabel[i].Size = new Size(pieceWidth, panel2.Height);
                uiSvLabel[i].Location = new Point(xoffset, 0);

                xoffset += pieceWidth + OFFSET;
            }

            this.Width = ww + 10;

            return this.Width;
        }

        public string PVs
        {
            get
            {
                StringBuilder ret = new StringBuilder();

                for (int i = 0; i < uiPvLabel.Length; i++) {
                    ret.Append(uiPvLabel[i].Text);
                    ret.Append(",");
                }
                ret.Remove(ret.Length - 1, 1);

                return ret.ToString();
            }
        }

        public void SetOutOfRange(int index, bool outOfRange )
        {
            if( uiNameLabel == null || uiNameLabel.Length <= index )
                return;
            if( isRun == null || isRun.Length <= index || !isRun[index] )
                return;

            if( outOfRange )
            {
                uiNameLabel[index].BackColor = ConveyorMonitor.ERR_BackColor;
                uiNameLabel[index].ForeColor = ConveyorMonitor.ERR_ForeColor;
            }
            else
            {
                uiNameLabel[index].BackColor = ConveyorMonitor.RUN_BCOLOR;
                uiNameLabel[index].ForeColor = ConveyorMonitor.RUN_FCOLOR;
            }
        }

        #region For ITRMS

        /// <summary>
        /// Get the value of the blower. Use in ITRMS.
        /// </summary>
        public string PresentValues {
            get {
                StringBuilder ret = new StringBuilder();

                for (int i = 0; i < uiPvLabel.Length; i++) {
                    ret.Append( uiPvLabel[i].Text.Replace( Unit, string.Empty ) );
                    ret.Append( "," );
                }
                ret.Remove( ret.Length - 1, 1 );

                return ret.ToString();
            }
        }

        /// <summary>
        /// Get the setting values.
        /// </summary>
        public string SettingValues {
            get {
                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < uiSvLabel.Length; i++) {
                    sb.Append( uiSvLabel[i].Text.Replace( Unit, string.Empty ) );
                    sb.Append( "," );
                }
                sb.Remove( sb.Length - 1, 1 );

                return sb.ToString();
            }
        }

        public string Unit {
            get {
                return (PREF.Get().SetBlowerUnit == PREF.BLOWER_RPM ? "RPM" : "Hz");
            }
        }
        #endregion
    }
}
