using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Windows.Forms;

using TsmReference;

namespace MOBASE
{
    public partial class SettingDialog : Form
    {
        public event Action Applied;
        protected virtual void OnApplied()
        {
            Applied?.BeginInvoke(new AsyncCallback((ar) =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as Action;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }), null);
        }

        public SettingDialog()
        {
            InitializeComponent();


        }

        private void BtnApply_Click(object sender, EventArgs e)
        {
            OnApplied();
        }
    }
}
