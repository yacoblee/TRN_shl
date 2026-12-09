using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NamkangControls;
using TsmReference;

namespace RTPM.RunProfile
{
    public partial class VerificationForm : Form
    {

        private MainForm main;

        private TextBox[,] uiRcpNames = new TextBox[Pv.SECTION_COUNT, 2];
        private NNumberUpDown[,] uiRcpSval1 = new NNumberUpDown[Pv.SECTION_COUNT, 2];
        private NNumberUpDown[,] uiRcpSval2 = new NNumberUpDown[Pv.SECTION_COUNT, 2];
        private Panel[] panels = new Panel[Pv.SECTION_COUNT];
        private RadioButton[] radios = new RadioButton[Pv.SECTION_COUNT];

        private double[,] oldtemps;
        private double[,] oldtimes;

        //--------------------------------------------------------------------------------

        public VerificationForm( MainForm main )
        {
            InitializeComponent();

            this.main = main;
            MappingControlWithMembers();
        }

        private void VerificationDialog_FormClosed( object sender, FormClosedEventArgs e )
        {
            SetRecipeValues( oldtemps, oldtimes );
            main.UiProfileDataView.SetHeaderValueAndRecipeViewCheck();
            main.UiProfileDataView.UpdateProfileChartSeries2( true );
            main.UiProfileDataView.EndActionVerification();
        }

        private void VerificationDialog_Shown( object sender, EventArgs e )
        {
            this.Location = new Point( main.Location.X + main.Width - this.Width, main.Location.Y );
            string[,] titles = main.UiRecipePage.GetRecipeSectionTitles();
            for( int i = 0; i < uiRcpNames.GetLength( 0 ); i++ )
            {
                for( int j = 0; j < uiRcpNames.GetLength( 1 ); j++ )
                {
                    if( uiRcpNames[i, j] != null )
                    {
                        uiRcpNames[i, j].Text = titles[i, j];
                    }
                }
            }

            bool[] currentChecks = main.UiRecipePage.IsRecipeCheckBools();
            bool firstcheck = false;
            for( int i = 0; i < currentChecks.Length; i++ )
            {
                panels[i].Enabled = currentChecks[i];
                radios[i].Enabled = currentChecks[i];
                if( !firstcheck && currentChecks[i] )
                {
                    radios[i].Checked = true;
                    firstcheck = true;
                }
            }

            var temps = main.UiRecipePage.GetRecipeTemps();
            var times = main.UiRecipePage.GetRecipeTimes();
            bool useRamp1Time = main.UiRecipePage.IsRamp1TimeCriterionEnabled();
            label6.Text = useRamp1Time ? "sec" : "℃/s";
            label18.Visible = label12.Visible = uiSect1Lcl3.Visible = uiSect1Ucl3.Visible = !useRamp1Time;
            oldtemps = (double[,])temps.Clone();
            oldtimes = (double[,])times.Clone();
            SetRecipeValues( oldtemps, oldtimes );
        }

        private void uiSect1_ValueChanged( object sender, EventArgs e )
        {
            if (main != null && main.UiRecipePage.IsRamp1TimeCriterionEnabled())
            {
                ValueChanged(sender as NNumberUpDown);
                return;
            }
            var max = uiSect1Lcl2.Value == 0 ? double.PositiveInfinity : Convert.ToDouble( (uiSect1Ucl1.Value - uiSect1Lcl1.Value) / uiSect1Lcl2.Value );
            var min = uiSect1Ucl2.Value == 0 ? double.PositiveInfinity : Convert.ToDouble( (uiSect1Ucl1.Value - uiSect1Lcl1.Value) / uiSect1Ucl2.Value );

            uiSect1Lcl3.Text = double.IsInfinity( min ) ? "Infinity" : Math.Abs( (int)min ).ToString();
            uiSect1Ucl3.Text = double.IsInfinity( max ) ? "Infinity" : Math.Abs( (int)max ).ToString();

            var ud = sender as NNumberUpDown;
            ValueChanged( ud );
        }

        private void uiSect3_ValueChanged( object sender, EventArgs e )
        {
            var max = uiSect3Lcl2.Value == 0 ? double.PositiveInfinity : Convert.ToDouble( (uiSect3Ucl1.Value - uiSect3Lcl1.Value) / uiSect3Lcl2.Value );
            var min = uiSect3Ucl2.Value == 0 ? double.PositiveInfinity : Convert.ToDouble( (uiSect3Ucl1.Value - uiSect3Lcl1.Value) / uiSect3Ucl2.Value );

            uiSect3Lcl3Lbl.Text = double.IsInfinity( min ) ? "Infinity" : Math.Abs( (int)min ).ToString();
            uiSect3Ucl3Lbl.Text = double.IsInfinity( max ) ? "Infinity" : Math.Abs( (int)max ).ToString();

            var ud = sender as NNumberUpDown;
            ValueChanged( ud );
        }

        private void uiSect6_ValueChanged( object sender, EventArgs e )
        {
            var max = uiSect6Lcl2.Value == 0 ? double.PositiveInfinity : Convert.ToDouble( (uiSect6Ucl1.Value - uiSect6Lcl1.Value) / uiSect6Lcl2.Value );
            var min = uiSect6Ucl2.Value == 0 ? double.PositiveInfinity : Convert.ToDouble( (uiSect6Ucl1.Value - uiSect6Lcl1.Value) / uiSect6Ucl2.Value );

            uiSect6Lcl3Lbl.Text = double.IsInfinity( min ) ? "Infinity" : Math.Abs( (int)min ).ToString();
            uiSect6Ucl3Lbl.Text = double.IsInfinity( max ) ? "Infinity" : Math.Abs( (int)max ).ToString();

            var ud = sender as NNumberUpDown;
            ValueChanged( ud );
        }

        private void uiSect2_ValueChanged( object sender, EventArgs e )
        {
            var ud = sender as NNumberUpDown;
            ValueChanged( ud );
        }

        private void uiSect4_ValueChanged( object sender, EventArgs e )
        {
            var ud = sender as NNumberUpDown;
            ValueChanged( ud );
        }

        private void uiSect5_ValueChanged( object sender, EventArgs e )
        {
            var ud = sender as NNumberUpDown;
            ValueChanged( ud );
        }

        private void uiSectRdos_CheckedChanged( object sender, EventArgs e )
        {
            var radio = sender as RadioButton;
            for( int i = 0; i < radios.Length; i++ )
            {
                bool b = radios[i].Checked;
                for( int j = 0; j < uiRcpNames.GetLength( 1 ); j++ )
                {
                    if( uiRcpNames[i, j] != null )
                    {
                        uiRcpNames[i, j].BackColor = b ? Color.AliceBlue : SystemColors.Control;
                    }
                }
            }
        }

        private void uiViewBtn_Click( object sender, EventArgs e )
        {
            main.UiProfileDataView.SetHeaderValueAndRecipeViewCheck();
            main.UiProfileDataView.UpdateProfileChartSeries2( true );
        }

        private void uiApplyBtn_Click( object sender, EventArgs e )
        {
            var temps = main.UiRecipePage.GetRecipeTemps();
            var times = main.UiRecipePage.GetRecipeTimes();
            oldtemps = (double[,])temps.Clone();
            oldtimes = (double[,])times.Clone();
        }

        //--------------------------------------------------------------------------------

        private void MappingControlWithMembers()
        {
            uiRcpSval1[0, 0] = uiSect1Lcl1;
            uiRcpSval1[0, 1] = uiSect1Ucl1;
            uiRcpSval1[1, 0] = uiSect2Lcl1;
            uiRcpSval1[1, 1] = uiSect2Ucl1;
            uiRcpSval1[2, 0] = uiSect3Lcl1;
            uiRcpSval1[2, 1] = uiSect3Ucl1;
            uiRcpSval1[3, 0] = uiSect4Lcl1;
            uiRcpSval1[3, 1] = uiSect4Lcl1;
            uiRcpSval1[4, 0] = uiSect5Lcl1;
            uiRcpSval1[4, 1] = uiSect5Ucl1;
            uiRcpSval1[5, 0] = uiSect6Lcl1;
            uiRcpSval1[5, 1] = uiSect6Ucl1;

            uiRcpSval2[0, 0] = uiSect1Lcl2;
            uiRcpSval2[0, 1] = uiSect1Ucl2;
            uiRcpSval2[1, 0] = uiSect2Lcl2;
            uiRcpSval2[1, 1] = uiSect2Ucl2;
            uiRcpSval2[2, 0] = uiSect3Lcl2;
            uiRcpSval2[2, 1] = uiSect3Ucl2;
            uiRcpSval2[3, 0] = uiSect4Lcl2;
            uiRcpSval2[3, 1] = uiSect4Ucl2;
            uiRcpSval2[4, 0] = null;
            uiRcpSval2[4, 1] = null;
            uiRcpSval2[5, 0] = uiSect6Lcl2;
            uiRcpSval2[5, 1] = uiSect6Ucl2;

            uiRcpNames[0, 0] = textBox1;
            uiRcpNames[0, 1] = textBox2;
            uiRcpNames[1, 0] = textBox3;
            uiRcpNames[1, 1] = textBox4;
            uiRcpNames[2, 0] = textBox5;
            uiRcpNames[2, 1] = textBox6;
            uiRcpNames[3, 0] = textBox7;
            uiRcpNames[3, 1] = textBox8;
            uiRcpNames[4, 0] = textBox9;
            uiRcpNames[4, 1] = null;
            uiRcpNames[5, 0] = textBox10;
            uiRcpNames[5, 1] = textBox11;

            panels[0] = panel2;
            panels[1] = panel3;
            panels[2] = panel4;
            panels[3] = panel5;
            panels[4] = panel6;
            panels[5] = panel7;

            radios[0] = uiSect1Rdo;
            radios[1] = uiSect2Rdo;
            radios[2] = uiSect3Rdo;
            radios[3] = uiSect4Rdo;
            radios[4] = uiSect5Rdo;
            radios[5] = uiSect6Rdo;
        }

        private void SetRecipeValues( double[,] temps, double[,] times )
        {
            for( int i = 0; i < uiRcpSval1.GetLength( 0 ); i++ )
            {
                for( int j = 0; j < uiRcpSval1.GetLength( 1 ); j++ )
                {
                    if( uiRcpSval1[i, j] != null )
                    {
                        uiRcpSval1[i, j].Value = temps[i, j].ToDecimal();
                    }
                    if( uiRcpSval2[i, j] != null )
                    {
                        uiRcpSval2[i, j].Value = times[i, j].ToDecimal();
                    }
                }
            }
        }

        private void ValueChanged( NNumberUpDown up )
        {
            for( int i = 0; i < uiRcpSval1.GetLength( 0 ); i++ )
            {
                for( int j = 0; j < uiRcpSval1.GetLength( 1 ); j++ )
                {
                    if( uiRcpSval1[i, j] != null && up.Equals( uiRcpSval1[i, j] ) )
                    {
                        main.UiRecipePage.SetTemps( i, j, GetDoubleValue( uiRcpSval1[i, j] ) );
                    }
                    if( uiRcpSval2[i, j] != null && up.Equals( uiRcpSval2[i, j] ) )
                    {
                        main.UiRecipePage.SetTimes( i, j, GetDoubleValue( uiRcpSval2[i, j] ) );
                    }
                }
            }
        }

        private double GetDoubleValue( NNumberUpDown ud )
        {
            try
            {
                if( ud != null )
                {
                    return ud.Value.ToDouble();
                }
            }
            catch( Exception )
            {
            }
            return 0;
        }

        public void SetTemps( int v, int v1 )
        {
            for( int i = 0; i < radios.Length; i++ )
            {
                bool b = radios[i].Checked;
                if( b )
                {
                    uiRcpSval1[i, 0].Value = v;
                    uiRcpSval1[i, 1].Value = v1;
                    break;
                }
            }
        }
    }
}
