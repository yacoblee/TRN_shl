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
    public partial class TLabelText : UserControl
    {
        [Browsable(true)]
        public string Title
        {
            get => lblTitle.Text;
            set => lblTitle.Text = value;
        }

        public string Value
        {
            get => txtValue.Text;
            set => txtValue.Text = value;
        }

        public TLabelText()
        {
            InitializeComponent();

            //Dock = DockStyle.Fill;

            txtValue.Resize += TxtValue_Resize;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            Height = txtValue.Height;
        }

        private void TxtValue_Resize(object sender, EventArgs e)
        {
            Height = txtValue.Height;
        }
    }
}
