using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NamkangControls
{
    public partial class NTextBox : TextBox
    {
        private bool IsFloat;
        private bool IsMinus;
        private int decimalPlace = 1;
        private double Min;
        private double Max;
        private string unit;
        private string name;
        private bool IsError;

        ToolTip toolTip;

        private Color backColor;

        // 260210 jdh
        private readonly HashSet<double> _ignoreValueList = new HashSet<double>();

        private void DisposeAll()
        {
            if (toolTip != null)
            {
                toolTip.Dispose();
                toolTip = null;
            }
        }

        public int ID { get; set; }

        public decimal Value
        {
            get
            {
                decimal.TryParse(Text, out decimal result);
                return result;
            }
            set
            {
                if (IsFloat)
                {
                    value = Math.Round(value, decimalPlace);
                }
                Text = value.ToString();
                SetLimit();
            }
        }

        public bool HasError
        {
            get
            {
                return IsError;
            }
            set
            {
                IsError = value;
            }
        }

        public bool SetFloat
        {
            get
            {
                return IsFloat;
            }
            set
            {
                if (IsFloat != value)
                {
                    IsFloat = value;
                    validated();
                }
            }
        }

        public int SetDecimalPlace
        {
            get { return decimalPlace; }
            set
            {
                decimalPlace = value;
            }
        }

        public double SetMin
        {
            get { return Min; }
            set
            {
                Min = value;
                SetLimit();
            }
        }

        public bool SetMinus
        {
            get { return IsMinus; }
            set { IsMinus = value; }
        }

        public double SetMax
        {
            get { return Max; }
            set
            {
                Max = value > Min ? value : Min;
                SetLimit();
            }
        }

        public NTextBox()
        {
            InitializeComponent();
        }

        public NTextBox(double currentvalue, double min, double max, string unit, string name)
        {
            InitializeComponent();
            this.Min = min;
            this.Max = max;
            this.unit = unit;
            this.name = name;
            backColor = this.BackColor;
            SetValue(currentvalue);
        }

        public NTextBox(int id, double currentvalue, double min, double max, string unit, string name, bool isFloat, int decimals)
        {
            InitializeComponent();

            ID = id;
            this.unit = unit;
            this.name = name;
            backColor = this.BackColor;
            this.IsFloat = isFloat;
            this.decimalPlace = decimals;
            SetMin = GetValue(min);
            SetMax = GetValue(max);
            SetValue(currentvalue);
        }

        public int GetIntValue()
        {
            try
            {
                return Convert.ToInt32(this.Text);
            }
            catch
            {
            }
            return 0;
        }

        public float GetFloat()
        {
            try
            {
                double value = Convert.ToDouble(this.Text);
                return (float) Math.Round(value, decimalPlace);
            }
            catch
            {
            }
            return 0;
        }

        public decimal Decimal
        {
            get
            {
                try
                {
                    var value = Convert.ToDecimal(this.Text);
                    return Math.Round(value, decimalPlace);
                }
                catch
                {
                }
                return 0;
            }
        }

        public void SetValue(double v)
        {
            try
            {
                decimal value = Convert.ToDecimal(v);
                if (IsFloat)
                {
                    value = Math.Round(value, decimalPlace);
                }
                this.Text = value.ToString();
            }
            catch
            {
                this.Text = "0";
            }
            SetLimit();
        }

        public void SetDecimal(decimal v)
        {
            try {
                decimal value = v;
                if (IsFloat) {
                    value = Math.Round(value, decimalPlace);
                }
                this.Text = value.ToString();
            }
            catch {
                this.Text = "0";
            }
            SetLimit();
        }

        private double GetValue(double v)
        {
            try
            {
                double value = v;
                if (IsFloat)
                {
                    value = Math.Round(v, decimalPlace);
                }
                return value;
            }
            catch
            {
            }
            return v;
        }
        
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            this.SuspendLayout();
            this.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Validated += new System.EventHandler(this.NumberTextBox_Validated);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NumberTextBox_KeyPress);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.NumberTextBox_KeyUp);
            this.MouseHover += new System.EventHandler(this.NumberTextBox_MouseHover);
            this.ReadOnlyChanged += new System.EventHandler(this.NumberTextBox_ReadOnlyChanged);
            this.ResumeLayout(false);

        }

        private void NumberTextBox_ReadOnlyChanged(object sender, EventArgs e)
        {
            if (ReadOnly)
            {
                backColor = SystemColors.Control;
            }
        }

        private void NumberTextBox_MouseHover(object sender, EventArgs e)
        {
            if (toolTip != null)
            {
                //toolTip.ShowAlways = false;
                toolTip.Dispose();
                toolTip = null;
            }

            toolTip = new ToolTip();
            toolTip.ToolTipTitle = name + " Limits min ~ max";
            toolTip.IsBalloon = true;
            toolTip.ShowAlways = true;
            toolTip.SetToolTip(this, Min + " ~ " + Max + (unit != null && unit.Length > 0 ? "(" + unit + ")" : ""));

        }

        private void NumberTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar) && e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;
                return;
            }
            if (!IsFloat && e.KeyChar == '.')
            {
                e.Handled = true;
            }
            if (e.KeyChar == '-')
            {
                if (!IsMinus)
                {
                    e.Handled = true;
                }
            }
            if (!Char.IsControl(e.KeyChar))
            {
                try
                {
                    if (!IsMinus || e.KeyChar != '-')
                        Convert.ToDecimal(this.Text + e.KeyChar);
                }
                catch
                {
                    e.Handled = true;
                }
            }
            /*
            if (!IsFloat) {
            }
            if (!char.IsNumber(e.KeyChar) & (Keys)e.KeyChar != Keys.Back &
                (!IsFloat || (IsFloat && e.KeyChar != '.')) &
              (!IsMinus || (IsMinus && e.KeyChar != '-')) {
              e.Handled = true;
            }
            if ((Keys)e.KeyChar != Keys.Back) {
              try {
                Convert.ToDecimal(this.Text + e.KeyChar);
              } catch {
                e.Handled = true;
              }
            }
             * */
        }

        private void NumberTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            SetLimit();
        }

        private void SetLimit()
        {
            double val = 0;
            //if( this.Text.Length > 0 )
            {
                try
                {
                    val = Convert.ToDouble(this.Text);
                }
                catch
                {
                }
            }

            bool b = val > Max || val < Min;
            // 260210 jdh
            if (ContainIgnoreValue(val))
            {
                b = false;
            }
            if (b != IsError)
            {
                IsError = b;
                this.BackColor = IsError ? Color.Pink : backColor;
            }
        }

        // 260210 jdh
        public void AddIgnoreValue(double val)
        {
            _ignoreValueList.Add(val);
        }
        // 260210 jdh
        public void RemoveIgnoreValue(double val)
        {
            if (ContainIgnoreValue(val))
            {
                _ignoreValueList.Remove(val);
            }
        }
        // 260210 jdh
        public double[] GetIgnoreValue()
        {
            return _ignoreValueList.ToArray();
        }
        // 260210 jdh
        public bool ContainIgnoreValue(double val)
        {
            if (_ignoreValueList.Count == 0) { return false; }

            if (_ignoreValueList.Contains(Math.Round(val, decimalPlace)))
            {
                return true;
            }

            return false;
        }

        private void NumberTextBox_Validated(object sender, EventArgs e)
        {
            validated();
        }

        private void validated()
        {
            try
            {
                decimal value = Convert.ToDecimal(this.Text);
                if (IsFloat)
                {
                    value = Math.Round(value, decimalPlace);
                }
                else
                {
                    value = (int) value;
                }
                this.Text = value.ToString();
            }
            catch
            {
                this.Text = "0";
            }
        }
    }
}
