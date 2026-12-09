using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace TsmReference
{
    public class DefaultNumberBox : TextBox
    {
        public int Int { get => Text.ToInt(); set => Text = value.ToString(); }
        public float Float { get => Text.ToFloat(); set => Text = value.ToString(); }
        public double Double { get => Text.ToDouble(); set => Text = value.ToString(); }
        public decimal Decimal { get => Text.ToDecimal(); set => Text = value.ToString(); }

        public bool IsError { get; set; }
        public bool IsDigit { get; set; }
        public decimal Max { get; set; } = 65535;
        public decimal Min { get; set; } = -65535;

        private ToolTip Tip;

        public DefaultNumberBox() : base()
        {
            Tip = new ToolTip();
            Tip.AutomaticDelay = 5000;
            Tip.InitialDelay = 1000;
            Tip.ReshowDelay = 500;
            Tip.OwnerDraw = true;
            Tip.Active = false;
            Tip.BackColor = Color.Pink;
            Tip.Draw += Tip_Draw;
        }

        private void Tip_Draw( object sender, DrawToolTipEventArgs e )
        {
            e.DrawBackground();
            e.DrawBorder();
            e.DrawText();
        }

        protected override void OnMouseHover( EventArgs e )
        {
            base.OnMouseHover( e );

            if( IsDigit )
            {
                if( !Tip.Active )
                {
                    Tip.Active = true;
                    Tip.Show( $"Min.{Min} ~ Max.{Max}", this, Width + 3, 0 );
                }
            }
        }

        protected override void OnMouseLeave( EventArgs e )
        {
            base.OnMouseLeave( e );

            if( IsDigit )
            {
                Tip.Active = false;
            }
        }

        protected override void OnKeyUp( KeyEventArgs e )
        {
            base.OnKeyUp( e );

            if( IsDigit )
            {
                SetErrorColor( !(Text.IsDigit() && Min <= Decimal && Decimal <= Max) );
            }
            else
            {
                SetErrorColor( false );
            }
        }

        private void SetErrorColor( bool error )
        {
            IsError = error;
            BackColor = error ? Color.LightCoral : SystemColors.Window;
        }
    }
}
