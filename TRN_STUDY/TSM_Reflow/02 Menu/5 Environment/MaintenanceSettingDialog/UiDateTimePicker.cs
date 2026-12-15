using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class UiDateTimePicker : UserControl
    {
        private DateTime _value;

        public DateTime Value
        {
            get {
                _value = new DateTime( dateTimePicker1.Value.Year, dateTimePicker1.Value.Month, dateTimePicker1.Value.Day, dateTimePicker2.Value.Hour, 0, 0 );
                return _value;
            }
            set {
                _value = value;
                if( _value > dateTimePicker1.MinDate && _value < dateTimePicker1.MaxDate )
                {
                    dateTimePicker1.Value = _value;
                    dateTimePicker2.Value = _value;
                }
            }
        }

        public UiDateTimePicker()
        {
            InitializeComponent();

            Size = new Size( dateTimePicker2.Right, dateTimePicker2.Height );
        }
    }
}
