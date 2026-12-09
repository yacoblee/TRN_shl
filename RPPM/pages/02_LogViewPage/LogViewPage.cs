using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Collections;
using System.Windows.Forms.DataVisualization.Charting;
using RPPM.Language;
using NamkangControls;

namespace RPPM
{
    public partial class LogViewPage : UserControl
    {
        #region FIELDS

        private readonly Font DEFAULT_FONT = new Font( "맑은 고딕", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0 );

        private Main _main;
        private RPPMsOptionProperties pref;

        private Hashtable lines = new Hashtable();

        private Axis uiAxisX;
        private double XMaximum = 0d;

        private ArrayList SensorDistances = new ArrayList();
        private ArrayList SensorTemps = new ArrayList();

        private Series uiN2DensitySeries;

        #endregion

        public LogViewPage( Main main )
        {
            InitializeComponent();

            _main = main;
            pref = main.Pref;
            Dock = DockStyle.Fill;
        }

        public void ChangeGlobalLanguage()
        {
            uiFileOpenButton.Text = Langs.VIEW_PROFILE_OPEN_DATA_FILE;
        }

        protected override void OnLoad( EventArgs e )
        {
            base.OnLoad( e );

            if( uiN2DensitySeries == null )
            {
                uiN2DensitySeries = GetNewSeries();
                uiLogChart.Series.Add( uiN2DensitySeries );
            }

            uiSeriesColorSelected.Paint += uiSEriesColorSelected_Click;

            InitializeLogChart();

            InitializeAxisX();
        }

        private void InitializeLogChart()
        {
            uiLogChart.ChartAreas[0].AxisX.TitleFont = DEFAULT_FONT;
            uiLogChart.ChartAreas[0].AxisY.TitleFont = DEFAULT_FONT;
            uiLogChart.ChartAreas[0].AxisY.Maximum = 10200;
            uiLogChart.AxisScrollBarClicked += uiLogChart_AxisScrollBarClicked;
        }

        private void uiRangeX_Validated( object sender, EventArgs e )
        {
            if( !uiRangeX.HasError )
            {
                XMaximum = uiAxisX.Maximum = uiRangeX.GetFloat();
            }
        }

        private void uiLogChart_AxisScrollBarClicked( object sender, ScrollBarEventArgs e )
        {
            if( e.ButtonType == ScrollBarButtonType.ZoomReset )
            {
                e.IsHandled = true;
                ResetChartZoom();
            }
        }

        private void uiFitViewButton_Click( object sender, EventArgs e )
        {
            ResetChartZoom();
        }

        private void uiRangeX_KeyPress( object sender, KeyPressEventArgs e )
        {
            if( e.KeyChar == (char)Keys.Enter )
            {
                if( !uiRangeX.HasError )
                {
                    XMaximum = uiAxisX.Maximum = uiRangeX.GetFloat();
                }
            }
        }

        private void uiRangeY_KeyPress( object sender, KeyPressEventArgs e )
        {
            if( e.KeyChar == (char)Keys.Enter )
            {
                if( !uiRangeY.HasError )
                {
                    uiLogChart.ChartAreas[0].AxisY.Maximum = uiRangeY.GetFloat();
                }
            }
        }

        private void uiRangeY_Validated( object sender, EventArgs e )
        {
            if( !uiRangeY.HasError )
            {
                uiLogChart.ChartAreas[0].AxisY.Maximum = uiRangeY.GetFloat();
            }
        }

        private void uiFileListView_SelectedIndexChanged( object sender, EventArgs e )
        {
            var key = uiFileListView.SelectedItem.ToString();

            if( lines.ContainsKey( key ) )
            {
                setValueToListView( lines[key] as ArrayList );
            }
        }

        private void uiFileOpenButton_Click( object sender, EventArgs e )
        {
            var open = new OpenFileDialog();
            var dir = Path.GetDirectoryName( Application.ExecutablePath ) + "\\PPM data";

            dir = Directory.Exists( dir ) ? dir : Path.GetDirectoryName( Application.ExecutablePath );

            open.InitialDirectory = dir;
            open.Filter = "Data Files (*.txt)|*.txt|All Files (*.*)|*.*";
            open.CheckFileExists = false;

            if( open.ShowDialog() == DialogResult.OK )
            {
                LoadLogFile( open.FileName );
            }
        }

        private void uiSEriesColorSelected_Click( object sender, EventArgs e )
        {
            ChartLineColorControl control = sender as ChartLineColorControl;
            if( uiSeriesColorSelected.Equals( control ) )
            {
                uiN2DensitySeries.Color = uiSeriesColorSelected.SetLineColor;
                return;
            }
        }

        private void LoadLogFile( string filePath )
        {
            uiFileListView.Items.Clear();
            lines.Clear();
            string line = string.Empty;
            if( filePath.Length > 0 )
            {
                if( File.Exists( filePath ) )
                {
                    try
                    {
                        using (FileStream st = File.OpenRead(filePath))
                        {
                            using (StreamReader rd = new StreamReader(st, Encoding.Default))
                            {
                                string header = string.Empty;
                                ArrayList arry = null;

                                while ((line = rd.ReadLine()) != null)
                                {
                                    string[] token = line.Split('\t');
                                    if (token != null && token.Length > 3)
                                    {
                                        bool hasbarcode = false;
                                        try
                                        {
                                            Convert.ToInt16(token[1]);
                                        }
                                        catch
                                        {
                                            hasbarcode = true;
                                        }

                                        int length = token.Length - 2 + (hasbarcode ? -1 : 0);
                                        string[] values = new string[length];
                                        Array.Copy(token, hasbarcode ? 2 : 1, values, 0, length);
                                        string header1 = hasbarcode ? (token[0] + "  [" + token[1] + "]") : token[0];
                                        if (!header.Equals(header1))
                                        {
                                            if (arry != null)
                                            {
                                                uiFileListView.Items.Add(header);
                                                lines.Add(header, arry);
                                                arry = null;
                                            }
                                            header = header1;
                                            arry = new ArrayList();
                                            arry.Add(values);
                                        }
                                        else
                                        {
                                            if (arry != null)
                                            {
                                                arry.Add(values);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    catch( Exception e )
                    {
                        Console.WriteLine( e.Message );
                    }
                }
            }
        }

        private void setValueToListView( ArrayList lines )
        {
            uiLogListView.Columns.Clear();
            uiLogListView.Items.Clear();
            uiN2DensitySeries.Points.Clear();

            ViewUnitChanged();

            var dist = _main.SettingPage.SensorInterval;
            var index = 0;

            uiN2DensitySeries.Points.AddXY( dist * index++, 10000 );
            uiN2DensitySeries.Points.AddXY( dist * index++, 10000 );

            var values = lines[0] as string[];

            if( values != null && values.Length > 0 )
            {
                for( int j = 0; j < values.Length; j++ )
                {
                    uiLogListView.Columns.Add( _main.SettingPage.GetSensorName( j ) );
                    uiLogListView.Columns[j].Width = uiLogListView.Width / values.Length;

                    uiN2DensitySeries.Points.AddXY( dist * index++, values[j] );

                    if( int.Parse( values[j] ) > 0 )
                    {
                        var dp = uiN2DensitySeries.Points[j + 2];

                        dp.IsValueShownAsLabel = true;
                        dp.MarkerStyle = MarkerStyle.Diamond;
                        dp.LabelForeColor = uiN2DensitySeries.Color;
                    }
                }

                uiLogListView.Items.Add( new ListViewItem( values ) );

            }

            uiN2DensitySeries.Points.AddXY( dist * index++, 10000 );
            uiN2DensitySeries.Points.AddXY( uiRangeX.SetMax, 10000 );
        }

        private Series GetNewSeries()
        {
            Series series = new Series();

            series.ChartType = SeriesChartType.Line;
            series.CustomProperties = "EmptyPointValue=Zero";
            series.EmptyPointStyle.IsValueShownAsLabel = false;
            series.IsVisibleInLegend = false;
            series.Color = Color.Transparent;

            return series;
        }

        private CustomLabel GetNewCustomLabel( double value, GridTickTypes type, double interval )
        {
            var cl = new CustomLabel();

            cl.GridTicks = type;
            cl.Text = Math.Round( value, 1 ).ToString();
            cl.ToPosition = value + interval / 2d;
            cl.FromPosition = value - interval / 2d;

            return cl;
        }

        private void InitializeAxisX()
        {

            uiRangeY.SetValue( 10000 );

            XMaximum = _main.Pref.DistanceXManimum;

            uiRangeX.SetValue( XMaximum );

            uiAxisX = uiLogChart.ChartAreas[0].AxisX;
            uiAxisX.Maximum = XMaximum;
            uiAxisX.MajorGrid.Interval = _main.SettingPage.SensorInterval;
        }

        private void ViewUnitChanged()
        {
            uiAxisX.CustomLabels.Clear();

            var cvwidth = _main.SettingPage.ConveyorLength - _main.SettingPage.SensorOrigin;
            var totallength = XMaximum;

            var inv = 100f;
            var value = 0f;

            for( int i = 10; i < 30; i++ )
            {
                int v = (int) ( ( (int) totallength / i ) / 10f ) * 10;

                if( v % 100 == 0 )
                {
                    inv = v;
                    break;
                }
            }

            for( int i = 0; i <= totallength - inv; i += (int)inv )
            {
                var cl = GetNewCustomLabel( value, GridTickTypes.TickMark, inv );

                uiAxisX.CustomLabels.Add( cl );

                value += inv;
            }

            uiAxisX.CustomLabels.Add( GetNewCustomLabel( totallength, GridTickTypes.TickMark, inv ) );

            uiRangeX.SetMin = 1000;
            cvwidth += 10;
            uiRangeX.SetValue( XMaximum );
        }

        private void ResetChartZoom()
        {
            uiAxisX.ScaleView.ZoomReset();
            uiLogChart.ChartAreas[0].AxisY.ScaleView.ZoomReset();
        }

    }
}
