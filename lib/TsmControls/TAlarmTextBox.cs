using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace TsmControls
{
    public class TAlarmTextBox : RichTextBox
    {
        public TAlarmTextBox() {
            this.ReadOnly = true;
            this.ForeColor = Color.IndianRed;
            this.Font = new Font("맑은 고딕", 18, FontStyle.Bold | FontStyle.Italic);
        }
    }
}
