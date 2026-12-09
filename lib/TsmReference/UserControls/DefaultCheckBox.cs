using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference
{
    public class DefaultCheckBox : CheckBox
    {
        public DefaultCheckBox()
        {
            this.Font = new Font( "Malgun Gothic", 9, FontStyle.Bold );
            this.TextAlign = ContentAlignment.MiddleLeft;
            this.Dock = DockStyle.Fill;
            this.Margin = new Padding( 3 );
            this.AutoSize = false;
        }
    }
}
