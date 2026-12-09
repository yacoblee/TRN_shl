using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference
{
    public class TTextBox : TextBox
    {
        #region Fields
        
        [Category("ToolTip"), Description("Description to show users")] 
        public string ToolTipDescription { get; set; } = "";

        [Browsable(true), Category("Value")] public bool IsNumber { get; set; } = false;

        [Browsable(true), Category("Value")] public decimal LCL { get; set; } = 0;

        [Browsable(true), Category("Value")] public decimal UCL { get; set; } = 10000;

        [Browsable(true), Category("Value")] public int DecimalPlace { get; set; } = 0;

        [Browsable(true), Category("Value")] public string Unit { get; set; }

        [Browsable(true), Category("Value")]
        public decimal Decimal
        {
            get
            {
                return Text.ToDecimal();
            }
            set
            {
                if (IsNumber)
                {
                    Text = value.ToString($"F{DecimalPlace}");
                }
            }
        }
        
        public float Float
        {
            get
            {
                return Text.ToFloat();
            }
            set
            {
                if (IsNumber)
                {
                    Text = value.ToString($"F{DecimalPlace}");
                }
            }
        }
        
        public int Int
        {
            get
            {
                return Text.ToInt();
            }
            set
            {
                if (IsNumber)
                {
                    Text = value.ToString();
                }
            }
        }
        
        public double Double
        {
            get
            {
                return Text.ToDouble();
            }
            set
            {
                if (IsNumber)
                {
                    Text = value.ToString($"F{DecimalPlace}");
                }
            }
        }

        public bool IsRangeOut => BackColor == Color.Pink; 
        
        public int ID { get; set; }

        private ToolTip toolTip1;
        #endregion

        public TTextBox() : base()
        {
            toolTip1 = new ToolTip();
        }

        public TTextBox(int id, bool isNumber, int decimalPlace, string unit)
        {
            toolTip1 = new ToolTip();

            ID = id;
            IsNumber = isNumber;
            DecimalPlace = decimalPlace;
            Unit = unit;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            if (IsNumber)
            {
                var unit = Unit.IsNullOrEmpty() ? "" : $"[{Unit}]";
                var min = LCL.ToString($"F{DecimalPlace}");
                var max = UCL.ToString($"F{DecimalPlace}");
                ToolTipDescription = $"{min} ~ {max} {unit}";

                MaxLength = UCL.ToString($"F{DecimalPlace}").Length;
            }

            base.OnHandleCreated(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            toolTip1.SetToolTip(this, ToolTipDescription);

            base.OnMouseHover(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            SelectAll();

            base.OnGotFocus(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            //SelectAll();

            base.OnMouseClick(e);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (IsNumber)
            {
                // 260304 jdh
                // 컨베이어 폭이 10.0에서 1을입력하여 110.0을 입력하려고 하였으나
                // 비교값은 10.01로 비교되어 return으로 빠짐. -> 10.0에서 중간에 1또는 2를 설정하여 110.0, 120.0등의 값을 설정할 수 없음
                // 해당 부분은 주석처리하였음.
                // 주석으로 인해 추후 버그가 발생하는지 모니터링이 필요
                // 입력 범위를 벗어나면 입력 차단한다.
                //if (char.IsDigit(e.KeyChar))
                //{
                //    if (this.SelectionLength != this.TextLength)
                //    {
                //        var txt = this.Text + e.KeyChar;
                //        var length = txt.Length;
                //        var number = txt.ToDecimal();
                //        if (length == this.MaxLength)
                //        {
                //            if (number < LCL || UCL < number)
                //            {
                //                e.Handled = true;
                //                return;
                //            }
                //        }
                //    }
                //}

                // 최소 범위가 음수가 아니면 '-'를 차단한다.
                if (e.KeyChar == '-' && LCL >= 0)
                {
                    e.Handled = true;
                    return;
                }
                if (DecimalPlace > 0)
                {
                    // 숫자, 점, 백스페이스, 마이너스만 입력을 허용한다.
                    if (char.IsDigit(e.KeyChar) || e.KeyChar == '.' || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '-')
                    {
                        e.Handled = false;
                    }
                    else
                    {
                        e.Handled = true;
                        return;
                    }
                    // 점이 또 입력되는 것을 막는다.
                    if (Text.Contains('.') && e.KeyChar == '.')
                    {
                        e.Handled = true;
                        return;
                    }
                    // 소수점 범위를 넘은 입력을 차단한다.
                    var dotIndex = Text.IndexOf(".");
                    var decimalPlace = Text.GetDecimalPlace();
                    if (char.IsDigit(e.KeyChar) && dotIndex < SelectionStart)
                    {
                        if (DecimalPlace <= decimalPlace)
                        {
                            e.Handled = true;
                            return;
                        }
                    }
                    // 맨 앞에 점인 것을 막는다.
                    if (e.KeyChar == '.' && !(Text + e.KeyChar).IsDigit())
                    {
                        e.Handled = true;
                        return;
                    }
                    // 마이너스가 맨 앞이 아니면 막는다.
                    if (e.KeyChar == '-' && Text != "")
                    {
                        e.Handled = true;
                        return;
                    }
                }
                else
                {
                    // 정수 모드일 경우 숫자, 백스페이스, 마이너스만 받는다.
                    if (char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == '-')
                    {
                        e.Handled = false;
                    }
                    else
                    {
                        e.Handled = true;
                        return;
                    }
                    // 정수 모드일 경우 .을 막는다.
                    if (e.KeyChar == '.')
                    {
                        e.Handled = true;
                        return;
                    }
                }
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            if (IsNumber)
            {
                if (LCL <= Decimal && Decimal <= UCL)
                {
                    BackColor = SystemColors.Window;
                }
                else
                {
                    BackColor = Color.Pink;
                } 
            }

            base.OnTextChanged(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            var number = this.Text.ToDecimal();
            if (number < LCL)
            {
                Decimal = LCL;
            }
            if (UCL < number)
            {
                Decimal = UCL;
            }

            base.OnLostFocus(e);
        }

    }
}
