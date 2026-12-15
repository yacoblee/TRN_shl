using System;
using System.Drawing;
using System.Windows.Forms;
using NamkangControls;
using TsmReference;

namespace TSM_Reflow.Environment
{
    public partial class IoMonitorForm : Form
    {
        private const int CONTROL_COUNT = 64; // correspoing with 4 channels.
        private const int INPUT = 1;
        private const int OUTPUT = 2;

        private Main main;

        private VistaButton[] input1 = new VistaButton[CONTROL_COUNT];
        private VistaButton[] output1 = new VistaButton[CONTROL_COUNT];
        private VistaButton[] input2 = new VistaButton[CONTROL_COUNT];
        private VistaButton[] output2 = new VistaButton[CONTROL_COUNT];

        private TextBox[] input1Text = new TextBox[CONTROL_COUNT];
        private TextBox[] output1Text = new TextBox[CONTROL_COUNT];
        private TextBox[] input2Text = new TextBox[CONTROL_COUNT];
        private TextBox[] output2Text = new TextBox[CONTROL_COUNT];

        private float addr;

        public IoMonitorForm( Main main )
        {
            InitializeComponent();
            this.main = main;

            Init();
            NotifyToView();
        }

        private void Init()
        {
            initVistaButton();
        }

        private void initVistaButton()
        {
            int x = 10;
            int y = 10;
            int index = 0;
            for( int i = 0; i < CONTROL_COUNT; i++ ) {
                x = i / 16 == 1 ? 350 : i / 16 == 2 ? 690 : i / 16 == 3 ? 1040 : 10;
                if( i % 16 == 0 ) {
                    y = 10;
                    if( addr != 0f ) {
                        addr = addr + 0.84f;
                    }
                }
                input1[i] = GetVistaButton( x, y, "i", addr );
                tabPage3.Controls.Add( input1[i] );
                y += 27;
                addr += 0.01f;
            }

            for( int i = 0; i < CONTROL_COUNT; i++ ) {
                x = i / 16 == 1 ? 350 : i / 16 == 2 ? 690 : i / 16 == 3 ? 1040 : 10;
                if( i % 16 == 0 ) {
                    y = 10;
                    if( addr != 4f ) {
                        addr = addr + 0.84f;
                    }
                }
                output1[i] = GetVistaButton( x, y, "Q", addr );
                y += 27;
                tabPage5.Controls.Add( output1[i] );
                addr += 0.01f;
            }

            for( int i = 0; i < CONTROL_COUNT; i++ ) {
                x = i / 16 == 1 ? 350 : i / 16 == 2 ? 690 : i / 16 == 3 ? 1040 : 10;
                if( i % 16 == 0 ) {
                    y = 10;
                    if( addr != 8f ) {
                        addr = addr + 0.84f;
                    }
                }
                input2[i] = GetVistaButton( x, y, "i", addr );
                tabPage4.Controls.Add( input2[i] );
                y += 27;
                addr += 0.01f;
            }

            for( int i = 0; i < CONTROL_COUNT; i++ ) {
                x = i / 16 == 1 ? 350 : i / 16 == 2 ? 690 : i / 16 == 3 ? 1040 : 10;
                if( i % 16 == 0 ) {
                    y = 10;
                    if( addr != 12f ) {
                        addr = addr + 0.84f;
                    }
                }
                output2[i] = GetVistaButton( x, y, "Q", addr );
                y += 27;
                tabPage6.Controls.Add( output2[i] );
                addr += 0.01f;
            }

            for( int i = 0; i < CONTROL_COUNT; i++ ) {
                x = input1[i].Location.X + input1[i].Width + 3;
                y = input1[i].Location.Y;
                input1Text[i] = GetTextBox( x, y );
                y += 27;
                tabPage3.Controls.Add( input1Text[i] );
                index = i;
            }

            for( int i = 0; i < CONTROL_COUNT; i++ ) {
                x = input2[i].Location.X + input1[i].Width + 3;
                y = input2[i].Location.Y;
                input2Text[i] = GetTextBox( x, y );
                y += 27;
                tabPage4.Controls.Add( input2Text[i] );
                index = i;
            }

            for( int i = 0; i < CONTROL_COUNT; i++ ) {
                x = output1[i].Location.X + input1[i].Width + 3;
                y = output1[i].Location.Y;
                output1Text[i] = GetTextBox( x, y );
                y += 27;
                tabPage5.Controls.Add( output1Text[i] );
                index = i;
            }

            for( int i = 0; i < CONTROL_COUNT; i++ ) {
                x = output2[i].Location.X + input1[i].Width + 3;
                y = output2[i].Location.Y;
                output2Text[i] = GetTextBox( x, y );
                y += 27;
                tabPage6.Controls.Add( output2Text[i] );
                index = i;
            }

        }

        private TextBox GetTextBox( int x, int y )
        {
            TextBox ret = new TextBox();
            ret.AutoSize = false;
            ret.BorderStyle = BorderStyle.FixedSingle;
            ret.Size = new Size( 250, 25 );
            ret.Location = new Point( x, y );
            ret.ReadOnly = true;
            ret.BackColor = Color.White;

            return ret;
        }

        private VistaButton GetVistaButton( int x, int y, string head, float addr )
        {
            VistaButton ret = new VistaButton();
            ret.ButtonText = head + ":" + String.Format( "{0:F2}", addr );
            ret.Enabled = false;
            ret.Size = new Size( 70, 25 );
            ret.Font = new Font( "Arial", 9f, FontStyle.Regular );
            ret.Location = new Point( x, y );

            return ret;
        }

        public void SetData( int idx, int v )
        {
            if( idx.InRange( 0, 3 ) ) {
                UpdateUI( idx * 16, v, input1 );
            }
            else if( idx.InRange( 4, 7 ) ) {
                UpdateUI( (idx - 4) * 16, v, output1 );
            }
            else if( idx.InRange( 8, 11 ) ) {
                UpdateUI( (idx - 8) * 16, v, input2 );
            }
            else if( idx.InRange( 12, 15 ) ) {
                UpdateUI( (idx - 12) * 16, v, output2 );
            }
        }

        private void UpdateUI( int addr, int v, VistaButton[] controls )
        {
            int vv = 0;
            int index = 0;
            for( int i = addr; i < addr + 16; i++ ) {
                vv = (int)Math.Pow( 2, index++ );
                controls[i].BaseColor = REF.IsOn( v, vv ) ? Color.Lime : Color.Black;
            }
        }

        private void NotifyToView()
        {
            var inputnames1 = PREF.Get().SetInputNames1;
            var inputnames2 = PREF.Get().SetInputNames2;
            var outputnames1 = PREF.Get().SetOutputNames1;
            var outputnames2 = PREF.Get().SetOutputNames2;

            for( int i = 0; i < inputnames1.Length; i++ ) {
                input1Text[i].Text = inputnames1[i];
                input2Text[i].Text = inputnames2[i];
                output1Text[i].Text = outputnames1[i];
                output2Text[i].Text = outputnames2[i];
            }
        }

        public void apply()
        {
        }

        private void cancel()
        {
            this.DialogResult = DialogResult.Cancel;
        }

        protected override bool ProcessCmdKey( ref Message msg, Keys keyData )
        {
            bool ret = base.ProcessCmdKey( ref msg, keyData );
            if( !ret ) {
                if( keyData == (Keys.Enter) ) {
                    apply();
                    return true;
                }
                if( keyData == (Keys.Escape) ) {
                    cancel();
                    return true;
                }
                else if( keyData == (Keys.F1) ) {
                    Main.ShowDialog_Help( 5 );
                }
            }
            return ret;
        }

        private void buttonCancel_Click( object sender, EventArgs e )
        {
            this.Close();
            this.Dispose();
        }

        private void IODisplayDialog_Shown( object sender, EventArgs e )
        {
            label1.Text = Langs.IO_MONITOR_SYSTEM;
            tabPage1.Text = Langs.SYSTEM_SETTING_IO_MONITOR_INPUT;
            tabPage2.Text = Langs.SYSTEM_SETTING_IO_MONITOR_OUTPUT;
            tabPage3.Text = Langs.IO_MONITOR_MODULE + " 1";
            tabPage4.Text = Langs.IO_MONITOR_MODULE + " 2";
            tabPage5.Text = Langs.IO_MONITOR_MODULE + " 1";
            tabPage6.Text = Langs.IO_MONITOR_MODULE + " 2";

            this.Text = Langs.MENU_PRODUCTION_CONTROL_IO_MONITOR;
            buttonCancel.Text = Langs.BUTTON_CANCEL;
        }
    }
}
