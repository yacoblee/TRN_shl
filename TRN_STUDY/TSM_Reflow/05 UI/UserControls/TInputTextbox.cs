using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.Controls
{
    public partial class TInputTextbox : UserControl
    {
        public TInputTextbox() {
            InitializeComponent();

            this.Size = new Size( this.Size.Width, 29 );
			this.Margin = new Padding( 0 );

            uiPnl.Dock = DockStyle.Fill;
            uiPnl.Margin = new System.Windows.Forms.Padding( 0 );
            uiPnl.Padding = new System.Windows.Forms.Padding( 0 );

            uiNameLbl.Dock = DockStyle.Fill;
			uiNameLbl.BackColor = SystemColors.ControlDarkDark;
            uiNameLbl.ForeColor = SystemColors.Info;
            uiNameLbl.Font = new Font( this.Font, FontStyle.Bold );
            uiNameLbl.Font = new Font( this.Font.FontFamily, 9 );
            uiNameLbl.TextAlign = ContentAlignment.MiddleLeft;
            uiNameLbl.AutoSize = false;
            uiNameLbl.Margin = new Padding( 3 );
            uiNameLbl.Padding = new System.Windows.Forms.Padding( 0 );
            uiNameLbl.Location = new Point( 0, 0 );

            uiValueTbx.Dock = DockStyle.Fill;
			uiValueTbx.Margin = new Padding( 3 );
            uiValueTbx.KeyPress += uiValueTbx_KeyPress;

		}

        void uiValueTbx_KeyPress(object sender, KeyPressEventArgs e) {
            switch (Mode) {
            case MODE.OnlyNumber:
                if (e.KeyChar < '0' || e.KeyChar > '9')
                    e.Handled = true;
                break;

            case MODE.IP:
                if ((e.KeyChar < '0' || e.KeyChar > '9') && e.KeyChar != '.')
                    e.Handled = true;
                break;

            default:
                break;
            }
        }

        public enum MODE { All, OnlyNumber, IP }
        public MODE Mode = MODE.All;

        protected override void OnSizeChanged(EventArgs e) {
            base.OnSizeChanged( e );
            this.Size = new Size( this.Size.Width, 29 );
        }

        [Browsable( true )]
        [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
        [EditorBrowsable( EditorBrowsableState.Always )]
        [Bindable( true )]
		public override string Text
		{
			get
			{
                return uiNameLbl.Text;
			}
			set
			{
                uiNameLbl.Text = value;
			}
		}

		[Browsable(false)]
		public string Value
		{
            get { return uiValueTbx.Text; }
            set { uiValueTbx.Text = value; }
		}

        //[Browsable(true)]
        //public Size LabelSize
        //{
        //    get { return uiNameLbl.Size; }
        //    set {
        //        uiNameLbl.Size = value;
        //        uiValueTbx.Size = value;
        //        uiValueTbx.Location = new Point( uiNameLbl.Right + 3, 0 );
        //        this.Size = new Size( value.Width * 2 + 3, uiValueTbx.Height );
        //    }
        //}
    }
}
