using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace TsmControls
{
    public class TLabel3 : Label
    {
        public TLabel3()
        {
            this.Font = new Font("맑은고딕", 9);
            this.TextAlign = ContentAlignment.MiddleLeft;
            this.Dock = DockStyle.Fill;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Margin = new Padding(3);
        }
    }
}
