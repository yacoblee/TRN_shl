using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference
{
    public class DefaultNumericBox : NumericUpDown
    {
        public DefaultNumericBox() : base()
        {
            Dock = DockStyle.Fill;
            Font = new Font( "Malgun Gothic", 9, FontStyle.Bold );
            TextAlign = HorizontalAlignment.Right;
            this.Margin = new Padding( 3 );
            this.AutoSize = false;
        }
    }
}
