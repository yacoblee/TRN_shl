using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using TsmReference;

namespace TSM_Reflow.UI_Controls
{
    public partial class IOControl : UserControl
    {
        private Label[] Labels = new Label[16];

        public string Title
        {
            set
            {
                if( InvokeRequired )
                {
                   this?.Invoke( new Action( () => uiTxt_Title.Text = value ) );
                }
                else
                {
                    uiTxt_Title.Text = value;
                }
            }
        }

        public ushort Data
        {
            set
            {
                for( int i = 0; i < 16; i++ )
                {
                    TurnOn( i, value.IsBitOn( i ) );
                }
            }
        }

        public IOControl()
        {
            InitializeComponent();

            for( int i = 0; i < Labels.Length; i++ )
            {
                Labels[i] = new Label()
                {
                    AutoSize = false,
                    ForeColor = Color.WhiteSmoke,
                    BackColor = Color.Maroon,
                    Margin = new Padding( 1 ),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = $"{i:D2}",
                };
                tableLayoutPanel1.Controls.Add( Labels[i], i + 1, 0 );
            }
        }

        private void TurnOn( int bit, bool on )
        {
            if( InvokeRequired )
            {
               this?.Invoke( new Action( () => Labels[bit].BackColor = on ? Color.ForestGreen : Color.Maroon ) );
            }
            else
            {
                Labels[bit].BackColor = on ? Color.ForestGreen : Color.Maroon;
            }
        }
    }
}
