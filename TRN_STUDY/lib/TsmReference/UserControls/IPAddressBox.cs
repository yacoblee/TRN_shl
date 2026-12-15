using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmReference
{
    /// <summary>
    /// Old. 이거 대신에 IPAddressControl을 사용하세요.
    /// </summary>
    public partial class IPAddressBox : UserControl
    {
        [Browsable(true)]
        override public string Text
        {
            get
            {
                return $"{txt1.Text}.{txt2.Text}.{txt3.Text}.{txt4.Text}";
            }
            set
            {
                string[] ip = value.Split( '.' );
                if( ip.Length != 4 )
                {
                    txt1.Text = "0";
                    txt2.Text = "0";
                    txt3.Text = "0";
                    txt4.Text = "0";
                    return;
                }
                txt1.Text = ip[0];
                txt2.Text = ip[1];
                txt3.Text = ip[2];
                txt4.Text = ip[3];
            }
        }

        public IPAddressBox()
        {
            InitializeComponent();

            this.AutoSize = false;
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            //FontAutoSize( ref txt1 );
            FontAutoSize();

            //using( var gp = txt1.CreateGraphics() )
            //{
            //    var sz = gp.MeasureString( txt1.Text, txt1.Font );
            //    Size = new Size( this.Width, (int)sz.Height );
            //}
        }

        protected override void OnResize( EventArgs e )
        {
            base.OnResize( e );

            //FontAutoSize( ref txt1 );
            FontAutoSize();

            //using( var gp = txt1.CreateGraphics() )
            //{
            //    var sz = gp.MeasureString( txt1.Text, txt1.Font );
            //    Size = new Size( this.Width, (int)sz.Height );
            //}
        }

        public bool ReadOnly
        {
            set
            {
                txt1.ReadOnly = value;
                txt2.ReadOnly = value;
                txt3.ReadOnly = value;
                txt4.ReadOnly = value;

                if( value )
                {
                    txt1.BackColor = SystemColors.Control;
                    txt2.BackColor = SystemColors.Control;
                    txt3.BackColor = SystemColors.Control;
                    txt4.BackColor = SystemColors.Control;

                    lbl1.BackColor = SystemColors.Control;
                    lbl2.BackColor = SystemColors.Control;
                    lbl3.BackColor = SystemColors.Control;

                    this.BackColor = SystemColors.Control;
                }
                else
                {
                    txt1.BackColor = SystemColors.Window;
                    txt2.BackColor = SystemColors.Window;
                    txt3.BackColor = SystemColors.Window;
                    txt4.BackColor = SystemColors.Window;

                    lbl1.BackColor = SystemColors.Window;
                    lbl2.BackColor = SystemColors.Window;
                    lbl3.BackColor = SystemColors.Window;

                    this.BackColor = SystemColors.Window;
                }
            }
        }


        private void FontAutoSize()
        {
            Font ft;
            Single Faktor, FaktorY;
            using( var gp = CreateGraphics() )
            {
                var sz = gp.MeasureString( txt1.Text, txt1.Font );
                FaktorY = ( Height - 6 ) / sz.Height;
            }

            Faktor = FaktorY;
            ft = txt1.Font;

            if( Faktor > 0 )
            {
                txt1.Font = new Font( ft.Name, ft.SizeInPoints * ( Faktor ) );
                txt2.Font = new Font( ft.Name, ft.SizeInPoints * ( Faktor ) );
                txt3.Font = new Font( ft.Name, ft.SizeInPoints * ( Faktor ) );
                txt4.Font = new Font( ft.Name, ft.SizeInPoints * ( Faktor ) );
                lbl1.Font = new Font( ft.Name, ft.SizeInPoints * ( Faktor ) );
                lbl2.Font = new Font( ft.Name, ft.SizeInPoints * ( Faktor ) );
                lbl3.Font = new Font( ft.Name, ft.SizeInPoints * ( Faktor ) );
            }
            else
            {
                txt1.Font = new Font( ft.Name, ft.SizeInPoints * ( 0.1f ) );
            }
        }

        private void FontAutoSize<T>( ref T label ) where T : Control
        {
            Font ft;
            Graphics gp;
            SizeF sz;
            Single Faktor, FaktorX, FaktorY;
            gp = label.CreateGraphics();
            sz = gp.MeasureString( label.Text, label.Font );
            gp.Dispose();

            FaktorX = ( label.Width ) / sz.Width;
            FaktorY = ( label.Height ) / sz.Height;
            if( FaktorX > FaktorY )
            {
                Faktor = FaktorY;
            }
            else
            {
                Faktor = FaktorX;
            }
            ft = label.Font;

            if( Faktor > 0 )
            {
                label.Font = new Font( ft.Name, ft.SizeInPoints * ( Faktor ) );
            }
            else
            {
                label.Font = new Font( ft.Name, ft.SizeInPoints * ( 0.1f ) );
            }
        }

        private void txt1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == '.')
            {
                txt2.Focus();
                e.Handled = true;
            }
        }

        private void txt2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                txt3.Focus();
                e.Handled = true;
            }
        }

        private void txt3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.')
            {
                txt4.Focus();
                e.Handled = true;
            }
        }
    }
}
