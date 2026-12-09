using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TsmReference;

namespace INFAC
{
    public partial class UiDlg_InfacSetup : Form
    {
        public event TEvent<string> Applied;

        public UiDlg_InfacSetup(string eqid)
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;

            uiTbx_EQID.Text = eqid;
        }

        private void uiBtn_Apply_Click( object sender, EventArgs e )
        {
            Applied?.Invoke( this, uiTbx_EQID.Text );
            Close();
        }
    }
}
