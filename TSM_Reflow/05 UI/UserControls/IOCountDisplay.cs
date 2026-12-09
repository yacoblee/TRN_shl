using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.SubPanel
{
    public partial class PcbCountMonitor : UserControl
    {
        public event Action ValueChanged;
        protected void OnValueChanged()
        {
            if( ValueChanged == null )
                return;

            ValueChanged();
        }

        private Main main;
        private int inputNumber;
        private TextBox[] input;
        private Label labelName;

        public PcbCountMonitor( Main main, int inputNumber )
        {
            InitializeComponent();

            this.main = main;
            this.inputNumber = inputNumber;

            this.Size = new Size( 65, 120 );

            panel1.Size = new Size( this.Width - 10, this.Height );
            panel1.Location = new Point( this.Location.X + 8, this.Location.Y + 10 );

            initComponent();
        }

        protected override void OnLocationChanged( EventArgs e )
        {
            BringToFront();

            base.OnLocationChanged( e );
        }

        public void ChangeName( string name )
        {
            if( labelName != null )
            {
                labelName.Text = name;
            }
        }

        private void initComponent()
        {
            if( inputNumber > 0 )
            {
                input = new TextBox[inputNumber];
                int panelHeight = panel1.Height + 10;
                int yoffset = 15;
                int pieceHeight = (panelHeight / inputNumber) - yoffset;

                for( int i = inputNumber - 1; i >= 0; i-- )
                {
                    input[i] = new TextBox();
                    input[i].Size = new Size( panel1.Width - 10, pieceHeight );
                    input[i].Location = new Point( 0, yoffset );
                    input[i].ReadOnly = true;
                    panel1.Controls.Add( input[i] );

                    yoffset += pieceHeight + 5;
                }
            }
            labelName = new Label();
            labelName.AutoSize = true;
            labelName.TextAlign = ContentAlignment.MiddleCenter;
            labelName.Location = new Point( 0, 5 );
            this.Controls.Add( labelName );
            this.Controls.Add( panel1 );

            if( input != null && input.Length > 0 )
            {
                this.Size = new Size( panel1.Width + 10, input[0].Location.Y + input[0].Height + 20 );
            }
        }

        public int InputNumber
        {
            get
            {
                return inputNumber;
            }
        }

        public bool SetValue( int index, int v )
        {
            if( input != null && input.Length > index )
            {
                int oldVal;
                int.TryParse( input[index].Text, out oldVal );

                input[index].Text = v.ToString();

                if( oldVal != v )
                {
                    OnValueChanged();
                }

                return true;
            }
            return false;
        }

        public int GetValue( int index )
        {
            if( input != null && input.Length > index )
            {
                try
                {
                    // 260317 jdh System.FormatException 수정
                    int.TryParse(input[index].Text, out int val);
                    return val;
                }
                catch
                {
                    return 0;
                }
            }
            return 0;
        }

        public int GetAllValue()
        {
            int ret = 0;
            if( input != null )
            {
                for( int i = 0; i < input.Length; i++ )
                {
                    try
                    {
                        // 260317 jdh System.FormatException 수정
                        int.TryParse(input[i].Text, out int val);
                        ret += val;
                    }
                    catch
                    {
                    }
                }
            }
            return ret;
        }
    }
}
