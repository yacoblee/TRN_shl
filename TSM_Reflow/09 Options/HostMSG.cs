using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;

using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.GEM
{
    public partial class HostMSG : Form
    {
        private GEM m_fGem;

        public HostMSG(GEM m_fGem)
        {
            InitializeComponent();
            this.m_fGem = m_fGem;
        }

        private void m_btOK_Click(object sender, EventArgs e)
        {
            //m_fGem.m_gem.SendEventReport(m_fGem.CEID_HOSTMSG_ACK);
            Close();
        }
    }
}
