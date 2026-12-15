using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference.UserControls
{
    public partial class LabelNumberPair : UserControl
    {
        [Browsable(true)]
        public string Title
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        public decimal Value
        {
            get => uiNumValue.Decimal;
            set => uiNumValue.Decimal = value;
        }

        public decimal ValueMax
        {
            get => uiNumValue.Max;
            set => uiNumValue.Max = value;
        }

        public decimal ValueMin
        {
            get => uiNumValue.Min;
            set => uiNumValue.Min = value;
        }
        
        public bool IsInt
        {
            get => uiNumValue.IsInt;
            set => uiNumValue.IsInt = value;
        }

        public LabelNumberPair()
        {
            InitializeComponent();

        }
    }
}
