using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace YuraVacuumDemo.LogIn
{
    public class TTextBox : TextBox
    {
        private string _toolTip = "Tool Tip";
        private Color _toolTipColor = Color.Silver;
        private Color baseColor = Color.Black;

        [Browsable( true )]
        [Category("ToolTip"), Description("박스 안에 팁을 보여준다")]
        public string ToolTip { 
            get { return _toolTip ; }
            set { _toolTip = value; } 
        }

        [Browsable( true )]
        [Category("ToolTipColor"), Description("팁의 색을 설정한다.")]
        public Color ToolTipColor { 
            get { return _toolTipColor; }
            set { _toolTipColor = value; } 
        }

        public TTextBox() : base()
        {
            this.ForeColor = baseColor;
        }

        public override string Text {
            get {
                return base.Text;
            }
            set {
                if (string.IsNullOrEmpty(value)) {
                    base.Text = ToolTip;
                    this.ForeColor = ToolTipColor;
                } else {
                    base.Text = value;
                    this.ForeColor = baseColor;
                }
            }
        }

        protected override void OnLostFocus(EventArgs e) {
            if (string.IsNullOrEmpty(this.Text)) {
                base.Text = ToolTip;
                this.ForeColor = ToolTipColor;
            } else {
                this.ForeColor = baseColor;
            }
            base.OnLostFocus(e);
        }

        protected override void OnGotFocus(EventArgs e) {
            if (this.Text.Equals(ToolTip)) {
                base.Text = string.Empty;
                this.ForeColor = Color.Black;
            }
            base.OnGotFocus(e);
        }
    }
}
