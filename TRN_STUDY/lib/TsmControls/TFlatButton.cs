using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TsmControls
{
	public partial class TFlatButton : UserControl
	{
		public override string Text
		{
			get
			{
				return button1.Text;
			}
			set
			{
				button1.Text = value;
			}
		}

		public TFlatButton ()
		{
			InitializeComponent();

			button1.BackColor = Color.DodgerBlue;
			button1.ForeColor = Color.WhiteSmoke;

			button1.Font = new Font( button1.Font.Name, 12, FontStyle.Bold );

			button1.Location = new Point( 0, 0 );
            button1.Size = this.Size;
		}

		private void TButton_Resize (object sender, EventArgs e)
		{
			button1.Size = this.Size;
		}

		private void TButton_MouseMove (object sender, MouseEventArgs e)
		{
			button1.BackColor = Color.DeepSkyBlue;
		}

		private void TButton_MouseLeave (object sender, EventArgs e)
		{
			button1.BackColor = Color.DodgerBlue;
		}
	}
}
