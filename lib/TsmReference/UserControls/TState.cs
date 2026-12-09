using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference
{
    public class TState : Label
    {
        public TState() : base()
        {
            this.Font = new Font("Malgun Gothic", 12, FontStyle.Bold);
            this.TextAlign = ContentAlignment.MiddleCenter;
            //this.Dock = DockStyle.Fill;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Margin = new Padding(3);
            this.BackColor = Color.SlateGray;
            this.ForeColor = Color.White;
            this.AutoSize = false;

            _toolTip1 = new ToolTip();
        }

        public void ChangeState(bool on)
        {
            if (on)
            {
                BackColor = Color.ForestGreen;
            }
            else
            {
                BackColor = Color.SlateGray;
            }
        }

        public void ChangeState(bool on, string text)
        {
            Text = text;

            if (on)
            {
                BackColor = Color.ForestGreen;
            }
            else
            {
                BackColor = Color.SlateGray;
            }
        }
        public void ChangeState(int state, string text)
        {
            Text = text;

            switch (state)
            {
                case 0:
                    ForeColor = Color.White;
                    BackColor = Color.SlateGray;
                    break;

                case 1:
                    ForeColor = Color.White;
                    BackColor = Color.Maroon;
                    break;

                case 2:
                    ForeColor = Color.White;
                    BackColor = Color.Goldenrod;
                    break;

                case 3:
                    ForeColor = Color.White;
                    BackColor = Color.ForestGreen;
                    break;

                default:
                    ForeColor = Color.White;
                    BackColor = Color.SlateGray;
                    break;
            }
        }

        [Browsable(true)]
        [Category("ToolTip"), Description("Title to show users")]
        public string ToolTipTitle { get; set; } = "Title";

        [Category("ToolTip"), Description("Description to show users")]
        public string ToolTipDescription { get; set; } = "Description";

        private ToolTip _toolTip1;

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);

            _toolTip1.ToolTipTitle = ToolTipTitle;
            _toolTip1.SetToolTip(this, ToolTipDescription);
        }
    }
}
