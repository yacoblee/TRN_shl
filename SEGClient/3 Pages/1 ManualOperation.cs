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

namespace TSMClientForSEG
{
    public partial class ManualOperation : UserControl
    {
        public event TEvent<int> UnblockSmema;

        public ManualOperation()
        {
            InitializeComponent();

            Dock = DockStyle.Fill;
        }

        private void btnSmemaUnblock1_Click(object sender, EventArgs e)
        {
            UnblockSmema?.BeginInvoke(this, 1, new AsyncCallback(UnblockSmemaCallback), null);
        }
        private void UnblockSmemaCallback(IAsyncResult ar)
        {
            try
            {
                var result = ar as AsyncResult;
                var caller = result.AsyncDelegate as TEvent<int>;
                caller.EndInvoke(ar);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        private void btnSmemaUnblock2_Click(object sender, EventArgs e)
        {
            UnblockSmema?.BeginInvoke(this, 2, new AsyncCallback(UnblockSmemaCallback), null);
        }

        
    }
}
