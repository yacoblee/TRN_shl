using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CustomControls
{
    public class UiFlowLayoutPanel : FlowLayoutPanel 
    {
        public UiFlowLayoutPanel()
        {
            Initialize();
        }

        void Initialize()
        {
            this.DoubleBuffered = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Font = new System.Drawing.Font("맑은 고딕", 9);
            this.Margin = new Padding(3);
        }
    }
}
