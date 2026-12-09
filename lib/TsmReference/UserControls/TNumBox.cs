using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference
{
    public class TNumBox : TextBox
    {
        [Browsable(true)]
        public decimal Value
        {
            set
            {
                if (_value != value)
                {
                    _value = Math.Round(value, _valueDecimalPlaces);
                    if (_value < _valueMinimum)
                    {
                        _value = _valueMinimum;
                    }
                    else if (_valueMaximum < _value)
                    {
                        _value = _valueMaximum;
                    }
                    Text = _value.ToString();
                }
            }
            get
            {
                return _value;
            }
        }

        [Category("ToolTip"), Description("Maximum Setting Value")]
        public decimal ValueMaximum
        {
            get => _valueMaximum;
            set
            {
                if (_valueMaximum != value)
                {
                    _valueMaximum = Math.Round(value, _valueDecimalPlaces);
                    Value = _value;
                }
            }
        }

        [Category("ToolTip"), Description("Minimum Setting Value")]
        public decimal ValueMinimum
        {
            get => _valueMinimum;
            set
            {
                if (_valueMinimum != value)
                {
                    _valueMinimum = Math.Round(value, _valueDecimalPlaces);
                    Value = _value;
                }
            }
        }

        [Category("ToolTip"), Description("Tooltip Description")]
        public string ToolTipDescription
        {
            get => _tooltipDescription;
            set => _tooltipDescription = value;
        }

        public int ValueDecimalPlaces
        {
            get => _valueDecimalPlaces;
            set
            {
                if (_valueDecimalPlaces != value)
                {
                    _valueDecimalPlaces = value;
                    _valueMaximum = Math.Round(_valueMaximum, _valueDecimalPlaces);
                    _valueMinimum = Math.Round(_valueMinimum, _valueDecimalPlaces);
                    Value = _value;
                }
            }
        }

        public string Unit { get; set; } = "";

        private string _tooltipDescription = "";
        private int _valueDecimalPlaces = 0;
        private decimal _value = 0;
        private decimal _valueMinimum = 0;
        private decimal _valueMaximum = 10000;

        private ToolTip toolTip1;

        public TNumBox() : base()
        {
            toolTip1 = new ToolTip();

            Text = "0";
        }

        public TNumBox(decimal valueMinimum, decimal valueMaximum, int valueDecimalPlaces, string unit, string tooltip) : base()
        {
            _valueMinimum = valueMinimum;
            _valueMaximum = valueMaximum;
            _valueDecimalPlaces = valueDecimalPlaces;
            _tooltipDescription = tooltip;
            Unit = unit;

            toolTip1 = new ToolTip();

            Text = "0";

        }

        protected override void OnValidated(EventArgs e)
        {
            base.OnValidated(e);

            Value = Text.ToDecimal();
        }

        //protected override void OnGotFocus(EventArgs e)
        //{
        //    base.OnGotFocus(e);

        //    SelectAll();
        //}

        //protected override void OnMouseClick(MouseEventArgs e)
        //{
        //    base.OnMouseClick(e);

        //    SelectAll();
        //}

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            if (char.IsDigit(e.KeyChar) ||
                (_valueDecimalPlaces > 0 && e.KeyChar == '.') ||
                e.KeyChar == Convert.ToChar(Keys.Back) ||
                e.KeyChar == Convert.ToChar(Keys.Delete) ||
                e.KeyChar == Convert.ToChar(Keys.Left) ||
                e.KeyChar == Convert.ToChar(Keys.Right))
            {
                e.Handled = false;
            }
            else
            {
                e.Handled = true;
            }
        }

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);

            toolTip1?.SetToolTip(this, $"{_tooltipDescription}\r\n{_valueMinimum} ~ {_valueMaximum} {Unit}");
        }
    }
}
