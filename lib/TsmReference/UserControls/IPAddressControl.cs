using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference.UI
{
    public partial class IPAddressControl : UserControl
    {
        private string _ipAddress = "255.255.255.255";
        public string IPAddress
        {
            get
            {
                return _ipAddress;
            }
            set
            {
                if (_ipAddress != value)
                {
                    _ipAddress = value;
                    OnIpAddressChanged();
                }
            }
        }

        private TNumBox[] _numbers = new TNumBox[4];

        public IPAddressControl()
        {
            InitializeComponent();

            //Height = GetTextFitSize().Height + 4;

            for (int i = 0; i < _numbers?.Length; i++)
            {
                _numbers[i] = tableLayoutPanel1.Controls[$"tNumBox{i + 1}"] as TNumBox;
                //_numbers[i].Font = Font;
            }
            //Height = _numbers[0].Height;
        }

        //protected override void OnFontChanged(EventArgs e)
        //{
        //    base.OnFontChanged(e);

        //    for (int i = 0; i < _numbers?.Length; i++)
        //    {
        //        if (_numbers[i] != null)
        //        {
        //            _numbers[i].Font = Font;
        //        }
        //    }
        //}

        //protected override void OnResize(EventArgs e)
        //{
        //    base.OnResize(e);

        //    Height = GetTextFitSize().Height + 4;
        //}

        //private Size GetTextFitSize()
        //{
        //    return TextRenderer.MeasureText("255", Font);
        //}

        private void tNumBox1_Validated(object sender, EventArgs e)
        {
            _ipAddress = string.Join(".", _numbers.Select(x => x.Text));
        }

        private void tNumBox2_Validated(object sender, EventArgs e)
        {
            _ipAddress = string.Join(".", _numbers.Select(x => x.Text));
        }

        private void tNumBox3_Validated(object sender, EventArgs e)
        {
            _ipAddress = string.Join(".", _numbers.Select(x => x.Text));
        }

        private void tNumBox4_Validated(object sender, EventArgs e)
        {
            _ipAddress = string.Join(".", _numbers.Select(x => x.Text));
        }

        private void OnIpAddressChanged()
        {
            var splited = _ipAddress.Split('.');
            for (int i = 0; i < _numbers?.Length; i++)
            {
                _numbers[i].Value = splited[i].ToDecimal();
            }
        }

        private void tNumBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.HasFlag(Keys.OemPeriod))
            {
                e.SuppressKeyPress = true;
                tNumBox2.Focus();
            }
        }

        private void tNumBox2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.HasFlag(Keys.OemPeriod))
            {
                e.SuppressKeyPress = true;
                tNumBox3.Focus();
            }
        }

        private void tNumBox3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.HasFlag(Keys.OemPeriod))
            {
                e.SuppressKeyPress = true;
                tNumBox4.Focus();
            }
        }

    }
}
