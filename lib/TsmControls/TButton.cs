using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace TsmControls
{
    public class TButton : Button
    {
        public TButton() : base() {
            this.Size = new Size(130, 30);
            this.Font = new Font("맑은 고딕", 10, FontStyle.Bold | FontStyle.Italic);
            this.Margin = new Padding(3);
            this.BackColor = Color.LightSkyBlue;
            this.FlatStyle = FlatStyle.Flat;
        }

        protected override void OnMouseMove(MouseEventArgs mevent) {
            this.BackColor = Color.LightSteelBlue;
            base.OnMouseMove(mevent);
        }

        protected override void OnMouseLeave(EventArgs e) {
            this.BackColor = Color.LightSkyBlue;
            base.OnMouseLeave(e);
        }
    }
}
