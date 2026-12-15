using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference
{
    public class TLabel : Label
    {
        public TLabel()
        {
            this.Font = new Font("Malgun Gothic", 9, FontStyle.Bold);
            this.TextAlign = ContentAlignment.MiddleLeft;
            //this.Dock = DockStyle.Fill;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Margin = new Padding(3);
            this.BackColor = Color.LightSteelBlue;
            this.ForeColor = Color.Black;
            this.AutoSize = false;
        }
    }
}
