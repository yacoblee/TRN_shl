using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SEMThailand
{
    public partial class UiLabelLabel : UserControl
    {
        [Browsable( true )]
        public Font NameFont { get => uiName.Font; set => uiName.Font = value; }
        [Browsable( true )]
        public Font ValueFont { get => uiValue.Font; set => uiValue.Font = value; }
        [Browsable( true )]
        public string NameText { get => uiName.Text; set => uiName.Text = value; }
        [Browsable( true )]
        public string ValueText { get => uiValue.Text; set => uiValue.Text = value; }
        [Browsable( true )]
        public int NameWidth { set => tableLayoutPanel1.ColumnStyles[0].Width = value; }

        public UiLabelLabel()
        {
            InitializeComponent();
        }
    }
}
