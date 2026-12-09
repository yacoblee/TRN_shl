using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CustomControls
{
    public class UiLabel : Label
    {
        public UiLabel()
        {
            Initialize();
        }

        public UiLabel(string text)
        {
            Initialize();
            this.Text = text;
        }

        private void Initialize()
        {
            this.DoubleBuffered = true;
            this.Dock = DockStyle.Fill;
            this.AutoSize = false;
            this.Font = new System.Drawing.Font("맑은 고딕", 9);
            this.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.Margin = new Padding(3);
            BackColor = System.Drawing.Color.LightSkyBlue;
        }
    }
}
