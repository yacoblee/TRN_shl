using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow
{
    public partial class LotoKeyWarningForm : Form
    {
        public LotoKeyWarningForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var size = Screen.FromControl(this).Bounds;

            Size = new Size((int)(size.Width * 0.6m), (int)(size.Height * 0.6m));

            Location = new Point((int)((size.Width - Size.Width) * 0.5m), (int)((size.Height - Size.Height) * 0.5m));
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            Text = LblTitle1.Text = Langs.WarningForm_Title1;
            LblTitle2.Text = Langs.WarningForm_Title2;
            LblTitle3.Text = Langs.WarningForm_Title3;

            LblTitle1.Font = GetFont(LblTitle1);
            LblTitle2.Font = GetFont(LblTitle2);
            LblTitle3.Font = GetFont(LblTitle3);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }

        private Font GetFont(Control control)
        {
            Graphics g = control.CreateGraphics();

            SizeF textSize = g.MeasureString(control.Text, control.Font);

            float scale = Math.Min(control.Width / textSize.Width, control.Height / textSize.Height);

            var fontSize = control.Font.Size * scale;

            return new Font(control.Font.FontFamily, fontSize, control.Font.Style);
        }
    }
}
