using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference
{
    public class TButton : Button
    {
        public TButton() : base()
        {
            Margin = new Padding(3);
            Padding = new Padding(0);
            TextAlign = ContentAlignment.MiddleCenter;
            Font = new Font(Font.Name, Font.Size, FontStyle.Bold);

            _toolTip1 = new ToolTip();
        }

        [Browsable(true)]
        [Category("ToolTip"), Description("Title to show users")]
        public string ToolTipTitle { get; set; } = "Title";

        [Category("ToolTip"), Description("Description to show users")]
        public string ToolTipDescription { get; set; } = "Description";

        private ToolTip _toolTip1;

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);

            _toolTip1.ToolTipTitle = ToolTipTitle;
            _toolTip1.SetToolTip(this, ToolTipDescription);
        }
    }
}
