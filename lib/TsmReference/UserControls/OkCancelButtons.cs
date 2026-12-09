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
    public partial class OkCancelButtons : UserControl
    {
        [Browsable(true)]
        public event EventHandler OkClicked;

        protected virtual void OnOkClicked(object s, EventArgs e)
        {
            OkClicked?.Invoke(s, e);
        }

        [Browsable(true)]
        public event EventHandler CancelClicked;

        protected virtual void OnCancelClicked(object s, EventArgs e)
        {
            CancelClicked?.Invoke(s, e);
        }

        public OkCancelButtons()
        {
            InitializeComponent();
        }

        private void btnAccept1_Click(object sender, EventArgs e)
        {
            OnOkClicked(sender, e);
        }

        private void btnCancel1_Click(object sender, EventArgs e)
        {
            OnCancelClicked(sender, e);
        }
    }
}
