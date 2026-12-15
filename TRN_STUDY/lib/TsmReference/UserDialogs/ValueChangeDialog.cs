using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace TsmReference
{
    using System.Windows.Forms.VisualStyles;

    public partial class ValueChangeDialog : Form
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public string Value { get; set; }
        public string Unit { get; set; }
        public bool IsDecimal { get; set; }
        public uint DecimalPlace { get; set; }
        public decimal Min { get; set; }
        public decimal Max { get; set; }

        public ValueChangeDialog(int id, bool isDecimal = false, uint decimalPlace = 0, decimal min = 0, decimal max = 10000)
        {
            InitializeComponent();

            ID = id;
            IsDecimal = isDecimal;
            DecimalPlace = decimalPlace;
            Min = min;
            Max = max;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            lblName.Text = Title;
            txtValue.Text = Value;

            var unit = Unit.IsNullOrEmpty() ? "" : $"[{Unit}]";
            var min = Min.ToString($"F{DecimalPlace}");
            var max = Max.ToString($"F{DecimalPlace}");
            if (IsDecimal)
            {
                lblMinMax.Text = $"{min} ~ {max} {unit}";
            }
            else
            {
                lblMinMax.Text = "";
            }

            txtValue.Focus();
            txtValue.SelectAll();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            var result = MsgBox2.ShowDialog(this, Title, TsmLangs.ApplyThisSettings, TsmLangs.Yes, TsmLangs.No);
            if (result == TsmLangs.No)
            {
                return;
            }

            var title = lblName.Text;
            var value = txtValue.Text;

            Title = title;
            Value = value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (IsDecimal)
            {
                // 입력 범위를 벗어나면 입력 차단한다.
                if (char.IsDigit(e.KeyChar))
                {
                    if (txtValue.SelectionLength != txtValue.TextLength)
                    {
                        var number = (txtValue.Text + e.KeyChar).ToDecimal();
                        if (number < Min || Max < number)
                        {
                            e.Handled = true;
                            return;
                        }
                    }
                }
                // 최소 범위가 음수가 아니면 '-'를 차단한다.
                if (e.KeyChar == '-' && Min >= 0)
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
                    if (txtValue.Text.Contains('.') && e.KeyChar == '.')
                    {
                        e.Handled = true;
                        return;
                    }
                    // 소수점 범위를 넘은 입력을 차단한다.
                    var dotIndex = txtValue.Text.IndexOf(".");
                    var decimalPlace = txtValue.Text.GetDecimalPlace();
                    if (char.IsDigit(e.KeyChar) && dotIndex < txtValue.SelectionStart)
                    {
                        if (DecimalPlace <= decimalPlace)
                        {
                            e.Handled = true;
                            return;
                        }
                    }
                    // 맨 앞에 점인 것을 막는다.
                    if (e.KeyChar == '.' && !(txtValue.Text + e.KeyChar).IsDigit())
                    {
                        e.Handled = true;
                        return;
                    }
                    // 마이너스가 맨 앞이 아니면 막는다.
                    if (e.KeyChar == '-' && txtValue.Text != "")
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

    }
}
