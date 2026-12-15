using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CustomControls
{
    public class UiTablelayoutPanel : TableLayoutPanel
    {
        public UiTablelayoutPanel()
        {
            DoubleBuffered = true;
            Dock = System.Windows.Forms.DockStyle.Fill;
            AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            Margin = new System.Windows.Forms.Padding(0);
            //Font = new System.Drawing.Font( "Malgun Gothic", 9F);
        }
    }
}
