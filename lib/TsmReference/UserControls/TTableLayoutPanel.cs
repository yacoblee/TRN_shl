using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference.UI
{
    public class TTableLayoutPanel : TableLayoutPanel
    {
        public TTableLayoutPanel()
        {
            Dock = DockStyle.Fill;
            Margin = new Padding( 0 );
            Padding = new Padding( 0 );
        }
    }
}
