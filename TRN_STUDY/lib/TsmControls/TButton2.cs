using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace TsmControls
{
    public class TButton2 : Button
    {
        protected override void OnCreateControl() {
            this.Font = new Font("Arial", 10, FontStyle.Bold);
            this.TextAlign = ContentAlignment.MiddleCenter;
            this.ForeColor = Color.Black;
            base.OnCreateControl();
        }
    }
}
