using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference
{
    /// <summary>
    /// 정수와 소수점만 써지고 Min, Max를 벗어나면 가까운 Min, Max로 변경된다.
    /// </summary>
    public class NumberBox : TextBox
    {
        public int Int
        {
            get => Text.ToInt(/*Min.ToInt(), Max.ToInt()*/);
            set => Text = value.ToString();
        }

        public float Float
        {
            get => Text.ToFloat(/*Min.ToFloat(), Max.ToFloat()*/);
            set => Text = value.ToString();
        }

        public double Double
        {
            get => Text.ToDouble(/*Min.ToDouble(), Max.ToDouble()*/);
            set => Text = value.ToString();
        }

        public decimal Decimal
        {
            get => Text.ToDecimal(/*Min, Max*/);
            set => Text = value.ToString();
        }

        [Browsable(true)] public bool IsInt { get; set; } = true;

        [Browsable(true)] public bool IsPositive { get; set; } = true;

        [Browsable(true)] public decimal Max { get; set; } = 65535;

        [Browsable(true)] public decimal Min { get; set; } = -65535;

        private ToolTip Tip;

        public NumberBox() : base()
        {
            Tip = new ToolTip();
            Tip.AutomaticDelay = 5000;
            Tip.InitialDelay = 1000;
            Tip.ReshowDelay = 500;
            Tip.OwnerDraw = true;
            Tip.Active = false;
            Tip.BackColor = Color.Pink;
            Tip.Draw += Tip_Draw;
        }

        private void Tip_Draw(object sender, DrawToolTipEventArgs e)
        {
            e.DrawBackground();
            e.DrawBorder();
            e.DrawText();
        }
        
        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);

            if (!Tip.Active)
            {
                Tip.Active = true;
                Tip.Show($"{Min} ~ {Max}", this, Width + 3, 0);
            }
        }
        
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            Tip.Active = false;
        }
        
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            var isNum = (e.KeyChar >= '0' && e.KeyChar <= '9') || e.KeyChar == '.' || e.KeyChar == '-';
            if (isNum || e.KeyChar == (char) Keys.Back || e.KeyChar == (char) Keys.Tab)
            {
                if (IsInt && e.KeyChar == '.')
                {
                    e.Handled = true;
                }

                if (IsPositive && e.KeyChar == '-')
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }

            base.OnKeyPress(e);
        }
        
        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            CheckOutRange();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);

            if (Text.ToDecimal() < Min) Decimal = Min;
            if (Text.ToDecimal() > Max) Decimal = Max;

            CheckOutRange();
        }

        private void CheckOutRange()
        {
            if (Text.IsNullOrEmpty())
            {
                BackColor = Color.LightPink;
            }
            else if (Text.ToDecimal() < Min)
            {
                BackColor = Color.LightPink;
            }
            else if (Text.ToDecimal() > Max)
            {
                BackColor = Color.LightPink;
            }
            else
            {
                BackColor = Color.White;
            }
        }
    }
}
