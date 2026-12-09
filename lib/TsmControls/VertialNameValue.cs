using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;

namespace TsmControls
{
    public partial class VertialNameValue : UserControl
    {
        [Browsable( true )]
        public string _Title { get => uiLblName.Text; set => uiLblName.Text = value; }

        [Browsable( true )]
        public bool _TitleEnabled
        {
            get => _titleEnabled;
            set
            {
                _titleEnabled = value;
                if( _titleEnabled )
                {
                    uiLblName.Visible = true;
                    tableLayoutPanel1.RowStyles[0].Height = 50f;
                }
                else
                {
                    uiLblName.Visible = false;
                    tableLayoutPanel1.RowStyles[0].Height = 0f;
                }
            }
        }


        private bool _titleEnabled = true;

        [Browsable( true )]
        public string _Value
        {
            get => uiTxtValue.Text;
            set
            {
                if( _IsDecimal )
                {
                    if( value.All( x => char.IsDigit( x ) || x == '.' ) )
                    {
                        double.TryParse( value, out double num );
                        if( num > _MaxValue )
                        {
                            num = _MaxValue;
                        }
                        if( num < _MinValue )
                        {
                            num = _MinValue;
                        }
                        uiTxtValue.Text = Math.Round( num, _RoundingDigits ).ToString();
                    }
                    else
                    {
                        uiTxtValue.Text = "0";
                    }
                }
                else
                {
                    uiTxtValue.Text = value;
                }
                OnValidated( null );
            }
        }

        [Browsable( true )]
        public bool _IsDecimal { get; set; } = false;

        [Browsable( true )]
        public int _RoundingDigits
        {
            get => roundingDigits;
            set
            {
                if( 0 <= value && value <= 15 )
                {
                    roundingDigits = value;
                }
                else
                {
                    roundingDigits = 0;
                }
            }
        }

        private int roundingDigits = 0;

        [Browsable( true )]
        public double _MaxValue { get; set; } = double.MaxValue;

        [Browsable( true )]
        public double _MinValue { get; set; } = double.MinValue;

        public float _FloatValue
        {
            get => _Value.ToFloat();
            set
            {
                _Value = value.ToString();
                OnValidated( null );
            }
        }

        public int _IntValue
        {
            get => _Value.ToInt();
            set
            {
                _Value = value.ToString();
                OnValidated( null );
            }
        }

        public VertialNameValue()
        {
            InitializeComponent();
        }

        private void uiTxtValue_KeyPress( object sender, KeyPressEventArgs e )
        {
            if( _IsDecimal )
            {
                // Filtering to decimal.
                var isNumber = char.IsDigit(e.KeyChar) || e.KeyChar == Convert.ToChar(Keys.Back) || e.KeyChar == Convert.ToChar(Keys.Delete) || e.KeyChar == '.';

                if( !isNumber )
                {
                    e.Handled = true;
                }
            }
        }

        private void uiTxtValue_Validated( object sender, EventArgs e )
        {
            if( _IsDecimal )
            {
                var value = uiTxtValue.Text;
                if( value.All( x => char.IsDigit( x ) || x == '.' ) )
                {
                    double.TryParse( value, out double num );
                    if( num > _MaxValue )
                    {
                        num = _MaxValue;
                    }
                    if( num < _MinValue )
                    {
                        num = _MinValue;
                    }
                    uiTxtValue.Text = Math.Round( num, _RoundingDigits ).ToString();
                }
                else
                {
                    uiTxtValue.Text = "0";
                }
            }
        }
    }
}
