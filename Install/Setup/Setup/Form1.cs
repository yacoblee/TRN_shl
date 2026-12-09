using System;
using System.Windows.Forms;

namespace Setup
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\dotnetfx35.exe" );
            }
            catch
            {

            }
        }

        private void button2_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\dotNetFx40_Full_x86_x64.exe" );
            }
            catch
            {

            }
        }

        private void button3_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\MSChart.exe" );
            }
            catch
            {

            }
        }

        private void button4_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\VisualBasicPowerPacks3Setup.exe" );
            }
            catch
            {

            }
        }

        private void button5_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\EZNetSetup.exe" );
            }
            catch
            {
                
            }
        }

        private void button16_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\BANDICAMERA.exe" );
            }
            catch
            {

            }
        }

        private void button15_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\BANDIZIP.exe" );
            }
            catch
            {

            }
        }

        private void button14_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\HONEYVIEW.exe" );
            }
            catch
            {

            }
        }

        private void button13_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\Hanyoung.exe" );
            }
            catch
            {

            }
        }

        private void button12_Click( object sender, EventArgs e )
        {
            try
            {
                System.Diagnostics.Process.Start( @"SetupFiles\Keyence.exe" );
            }
            catch
            {

            }
        }
    }
}
