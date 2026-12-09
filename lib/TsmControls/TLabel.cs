using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace TsmControls
{
    public class TLabel : Label
    {
        public TLabel()
            : base() {
            this.AutoSize = false;
            this.BackColor = Color.DimGray;
            this.ForeColor = Color.WhiteSmoke;
            this.Font = new Font("맑은 고딕", 10, FontStyle.Bold | FontStyle.Italic);
            this.Margin = new Padding(3);
            this.TextAlign = ContentAlignment.MiddleLeft;
        }

        public override bool AutoSize {
            get {
                return base.AutoSize;
            }
            set {
                base.AutoSize = value;
            }
        }

        public override string Text {
            get {
                return base.Text;
            }
            set {
                base.Text = value;
            }
        }
    }
}
