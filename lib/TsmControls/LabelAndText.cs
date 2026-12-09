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
	public partial class LabelAndText : UserControl
	{
		public LabelAndText ()
		{
			InitializeComponent();

			uiLbl_Name.BackColor = SystemColors.ControlDarkDark;
			uiLbl_Name.ForeColor = SystemColors.Info;
			uiLbl_Name.Font = new Font( this.Font, FontStyle.Bold );
			uiLbl_Name.Font = new Font( this.Font.FontFamily, 10 );
			uiLbl_Name.TextAlign = ContentAlignment.MiddleLeft;
			uiLbl_Name.AutoSize = false;
			uiLbl_Name.Size = new Size( 150, 21 );
			uiLbl_Name.Margin = new Padding( 3 );
			uiLbl_Name.Location = new Point( 0, 0 );
            uiLbl_Name.Dock = DockStyle.Fill;

			uiTbx_Input.Size = new Size( 150, 21 );
			uiTbx_Input.Margin = new Padding( 3 );
			uiTbx_Input.Location = new Point( uiLbl_Name.Right + uiLbl_Name.Margin.Right, 0 );
            uiTbx_Input.Dock = DockStyle.Fill;

			this.Size = new Size(uiTbx_Input.Right, 22);
			this.Margin = new Padding( 3 );
            this.Dock = DockStyle.Fill;
		}

		[Browsable(true)]
		public override string Text
		{
			get
			{
				return uiLbl_Name.Text;
			}
			set
			{
				uiLbl_Name.Text = value;
			}
		}

		[Browsable(false)]
		public string Value
		{
			get { return uiTbx_Input.Text; }
			set { uiTbx_Input.Text = value; }
		}

		[Browsable(true)]
		public Size LabelSize
		{
			get { return uiLbl_Name.Size; }
			set { 
				uiLbl_Name.Size = value;
				uiTbx_Input.Size = value;
				uiTbx_Input.Location = new Point( uiLbl_Name.Right + 3, 0 );
				this.Size = new Size( value.Width * 2 + 3, uiTbx_Input.Height );
			}
		}
	}
}
