using System;
using System.Drawing;
using System.Windows.Forms;

namespace TSM_Reflow
{
    public partial class NFluxVoltageControl : UserControl
    {
        public NFluxVoltageControl()
        {
            InitializeComponent();
        }

        public string Number
        {
            get
            {
                return textBox1.Text;
            }
            set
            {
                textBox1.Text = value;
            }
        }

        public int PSASwingTime
        {
            get
            {
                return textSwingTime.GetIntValue();
            }
            set
            {
                textSwingTime.SetValue(value);
            }
        }

        public float Flux
        {
            get
            {
                return textFlux.GetFloat();
            }
            set
            {
                textFlux.SetValue(value);
            }
        }

        public string Flux1
        {
            get
            {
                return textFlux1.Text;
            }
            set
            {
                textFlux1.Text = value;
            }
        }

        public string Flux2
        {
            get
            {
                return textFlux2.Text;
            }
            set
            {
                textFlux2.Text = value;
            }
        }

        public float O2Level
        {
            get
            {
                return textO2.GetFloat();
            }
            set
            {
                textO2.SetValue(value);
            }
        }

        public bool Use
        {
            get
            {
                return checkBox1.Checked;
            }
            set
            {
                checkBox1.Checked = value;
            }
        }

        public decimal CycleTime
        {
            get
            {
                return nNumberUpDown2.Value;
            }
            set
            {
                nNumberUpDown2.Value = value;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            BackColor = checkBox1.Checked ? Color.Olive : SystemColors.ControlDark;
        }

        private void textFlux_TextChanged(object sender, EventArgs e)
        {
            FluxChanged();
        }

        private void FluxChanged()
        {
            float v = textFlux.GetFloat();
            Flux1 = (v * 0.06f).ToString();
            Flux2 = (v * 2.11888f).ToString();
        }
    }
}
