using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference.UI
{
    public partial class TLabelCheck : UserControl
    {
        [Browsable(true)]
        public string Title
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        public bool Value
        {
            get => chkValue.Checked;
            set => chkValue.Checked = value;
        }

        public TLabelCheck()
        {
            InitializeComponent();

            //Dock = DockStyle.Fill;
        }
    }
}
