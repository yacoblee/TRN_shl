using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RPPM
{
    public partial class UiMultiTaskView : Form
    {
        Main main;
        Chart c;

        public UiMultiTaskView ( Main main )
        {
            InitializeComponent();

            this.Size = new Size( main.SubWindowWidth, main.SubWindowHeight );
            this.main = main;
        }

        private void mouseClick ( object sender, EventArgs e )
        {
            this.Close();
        }

        private void Navigator_FormClosed ( object sender, FormClosedEventArgs e )
        {
            c.MouseClick -= new MouseEventHandler( mouseClick );
            if ( main.Location.X != 0 || main.Location.Y != 0 )
            {
                main.Location = new Point( 0, 0 );
            }
            main.Visible = true;
            ChartSelectionEnabled( true );
            main.ProfilePage.AddProfileChart( c );
            main.ProfilePage.SetRectangleAnnotation( false );
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void Navigator_Shown ( object sender, EventArgs e )
        {
            c = main.ProfilePage.RemoveProfileChart();
            main.ProfilePage.SetRectangleAnnotation( true );

            c.MouseClick += new MouseEventHandler( mouseClick );
            this.Controls.Add( c );
            this.Location = new Point( main.MainWindowWidth, main.SubWindowHeight );
            main.Visible = false;
            ChartSelectionEnabled( false );
        }

        private void ChartSelectionEnabled ( bool enabled )
        {
            if ( c != null )
            {
                if ( c.ChartAreas.Count > 0 )
                {
                    ChartArea chartArea = c.ChartAreas[0];
                    chartArea.CursorX.IsUserSelectionEnabled = enabled;
                    chartArea.CursorY.IsUserSelectionEnabled = enabled;
                    chartArea.CursorX.IsUserEnabled = enabled;
                    chartArea.CursorY.IsUserEnabled = enabled;
                    chartArea.CursorX.LineColor = enabled ? Color.Red : Color.Transparent;
                    chartArea.CursorY.LineColor = enabled ? Color.Red : Color.Transparent;

                    foreach ( Axis axis in chartArea.Axes )
                    {
                        if ( axis != null )
                        {
                            axis.ScaleView.Zoomable = enabled;
                        }
                    }
                }
            }
        }
    }
}
