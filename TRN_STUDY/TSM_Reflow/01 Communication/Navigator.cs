using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace TSM_Reflow
{
    public partial class NavigatorViewer : Form
    {
        private Main main;
        private int locationy = 0;

        public NavigatorViewer ( Main main )
        {
            InitializeComponent();

            this.Size = new Size( main.SubWindowSizeWidth, main.SubWindowSizeHeight );
            this.main = main;

            chart.Series[0].Color = Color.FromArgb( 70, Color.Red );
            chart.Series[2].Color = Color.FromArgb( 70, Color.Red );
            chart.MouseClick += new MouseEventHandler( Chart_MouseClick );
        }

        public void AddTopZoneDataPoints ( int index, String name, Color c, int temp, int wtemp )
        {
            if ( index == 0 )
            {
                chart.Series[0].Points.Clear();
                chart.Series[1].Points.Clear();
                chart.Series[0].Points.AddXY( 0, wtemp );
                chart.Series[0].Points[index].AxisLabel = name;
                //chart.Series[0].Points[index].LabelAngle = 90;

                chart.Series[1].Points.AddXY( 0, temp );
                chart.Series[1].Points[index].Color = c;
                if ( temp == 0 )
                {
                    chart.Series[1].Points[index].Label = " ";
                }
            }
            else
            {
                chart.Series[0].Points.AddXY( 0, wtemp );
                chart.Series[0].Points[index].AxisLabel = name;

                chart.Series[1].Points.AddXY( 0, temp );
                chart.Series[1].Points[index].Color = c;
                if ( temp == 0 )
                {
                    //chart.Series[1].Points[index].IsEmpty = true;
                    chart.Series[1].Points[index].Label = " ";
                }
            }
        }
        public void AddBottomZoneDataPoints ( int index, String name, Color c, int temp, int wtemp )
        {
            if ( index == 0 )
            {
                chart.Series[2].Points.Clear();
                chart.Series[3].Points.Clear();
                chart.Series[2].Points.AddXY( 0, wtemp );
                chart.Series[2].Points[index].AxisLabel = name;

                chart.Series[3].Points.AddXY( 0, temp );
                chart.Series[3].Points[index].Color = c;
                if ( temp == 0 )
                {
                    chart.Series[3].Points[index].Label = " ";
                    //chart.Series[3].Points[index].Label = " ";
                }
            }
            else
            {
                chart.Series[2].Points.AddXY( 0, wtemp );
                chart.Series[2].Points[index].AxisLabel = name;

                chart.Series[3].Points.AddXY( 0, temp );

                chart.Series[3].Points[index].Color = c;
                if ( temp == 0 )
                {
                    chart.Series[3].Points[index].Label = " ";
                }
            }
        }
        public void SetZoneSeriseColor ()
        {
            if ( chart.Series[0].Points.FindMaxByValue() != null )
            {
                chart.ChartAreas[0].AxisY.Maximum = chart.Series[0].Points.FindMaxByValue().YValues[0] + 30;
            }
            if ( chart.Series[2].Points.FindMaxByValue() != null )
            {
                chart.ChartAreas[1].AxisY.Maximum = chart.Series[2].Points.FindMaxByValue().YValues[0] + 30;
            }
        }
        public void SetPosition ( bool top )
        {
            locationy = top ? 0 : main.SubWindowSizeHeight;
            this.Location = new Point( main.MainWindowSizeWidth, locationy );
        }
        public void setAnnotation ( string error )
        {
            ( (RectangleAnnotation) chart.Annotations[0] ).Text = error;
        }
        public void setRunMode ( string mode )
        {
            chart.Titles[0].Text = mode;
        }

        private void Chart_MouseClick ( object sender, EventArgs e )
        {
            this.Close();
        }
        private void Navigator_FormClosed ( object sender, FormClosedEventArgs e )
        {
            if ( main.Location.X != 0 || main.Location.Y != 0 )
            {
                main.Location = new Point( 0, 0 );
            }
            main.Visible = true;
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }
        private void Navigator_Shown ( object sender, EventArgs e )
        {
            main.Visible = false;
            this.Location = new Point( main.MainWindowSizeWidth, locationy );
        }
        private void Navigator_MouseDown ( object sender, MouseEventArgs e )
        {
            this.Close();
        }
        private int getRedValue ( int temp )
        {
            //255 : 350 = XmlReadMode  : temp;
            int ret = (int) ( temp * 255 / 350 );
            if ( ret > 255 )
            {
                ret = 255;
            }
            return ret;
        }
    }
}
