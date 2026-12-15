using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace CustomControls
{
    public class TCheckbox : CheckBox
    {
        public TCheckbox() : base()
        {
            Dock = DockStyle.Fill;
            AutoSize = false;
            Text = "";
            Font = new Font( Font.Name, 9, FontStyle.Bold | FontStyle.Italic );
        }
    }
}
