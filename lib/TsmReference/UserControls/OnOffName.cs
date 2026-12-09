using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference.UserControls
{
    public partial class OnOffName : UserControl
    {
        [Browsable(true)]
        public string Title
        {
            get => lblTitle.Text;
            set
            {
                lblTitle.Text = value;
            }
        }

        public bool OnOff
        {
            get => panel1.BackgroundImage == Properties.Resources.ON2;
            set
            {
                panel1.BackgroundImage = value ? Properties.Resources.ON2 : Properties.Resources.OFF2;
            }
        }

        public OnOffName()
        {
            InitializeComponent();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            table1.ColumnStyles[0].Width = this.Height;
        }
    }
}
