using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Collections;
using System.IO;
using RPPM.Language;
using NamkangControls;
using System.Diagnostics;

namespace RPPM
{
    public partial class ProfilePage
    {
        private void InitializeChart()
        {
            uiProfileChart.ChartAreas[0].AxisY.TitleFont = new Font( "맑은 고딕", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0 );
            uiProfileChart.ChartAreas[0].AxisY.Maximum = 10200;
            uiProfileChart.AxisScrollBarClicked += new EventHandler<ScrollBarEventArgs>( uiProfileChart_AxisScrollBarClicked );
            uiProfileChart.SendToBack();
        }

        public void InitializePcbPositionDisplay()
        {
            uiPcbPositionDisplay = new NPcbMoveControl( !PREF.Get().RightToLeft, global::RPPM.Properties.Resources.pcb, true );
            splitContainer1.Panel1.Controls.Add( uiPcbPositionDisplay );

            uiPcbPositionDisplay.Location = new Point( uiFitViewButton.Location.X + 45, uiFitViewButton.Location.Y + uiFitViewButton.Height - uiPcbPositionDisplay.Height );
            uiPcbPositionDisplay.SetWidth( uiRangeX.Location.X - uiFitViewButton.Location.X - 50 );
            uiPcbPositionDisplay.Anchor = AnchorStyles.Left | AnchorStyles.Bottom | AnchorStyles.Right;
            uiPcbPositionDisplay.BringToFront();
        }

        private void InitializeProfileGrid()
        {
            int n2SensorNo = _main.SettingPage.SensorNo;

            for( int i = 0; i < uiProfileGrid.Columns.Count; i++ )
            {
                var header = uiProfileGrid.Columns[i];
                header.HeaderText = _main.SettingPage.GetSensorName( i );// "Zone" + (i + 1);
                header.Visible = i < n2SensorNo;
                header.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                header.Width = uiProfileGrid.Width / n2SensorNo;
                header.ReadOnly = true;
            }

            if( uiProfileGrid.Rows.Count < RECENT_DATA_ROW )
            {
                for( int r = 0; r < RECENT_DATA_ROW + 1; r++ )
                {
                    uiProfileGrid.Rows.Add();
                    for( int c = 0; c < uiProfileGrid.ColumnCount; c++ )
                    {
                        uiProfileGrid.Rows[r].Cells[c].Value = 0;
                        if( r == 0 || r == RECENT_DATA_ROW )
                        {
                            uiProfileGrid.Rows[r].Cells[c].Style.BackColor = r == 0 ? BACK_TABLE_FIRST_COLOR : BACK_TABLE_SENSOR_COLOR;
                        }
                    }
                }
            }
        }

        private void ScrollbarButtonAction()
        {
            uiAxisX1.ScaleView.ZoomReset();
            uiAxisX2.ScaleView.ZoomReset();
            uiProfileChart.ChartAreas[0].AxisY.ScaleView.ZoomReset();
            uiAxisY2.ScaleView.ZoomReset();
        }

        private void InitializeLengend()
        {
            if( legend == null )
            {
                legend = new Legend();
            }
            legend.Alignment = StringAlignment.Center;
            legend.IsTextAutoFit = false;
            legend.BackColor = Color.Transparent;
            legend.IsDockedInsideChartArea = true;
            legend.Font = new Font( "Trebuchet MS", 8.25F, FontStyle.Bold, GraphicsUnit.Point, (byte)0 );
            legend.LegendStyle = LegendStyle.Row;
            legend.Name = "Default";
            legend.LegendStyle = LegendStyle.Row;
            legend.Position.Auto = true;
            legend.Position.Height = 10f;
            legend.Position.Width = 100f;
            legend.Position.X = 20;
            legend.Position.Y = 0;

            uiProfileChart.Legends.Add( legend );
        }

        private void InitializeProfileGraph()
        {
            InitializeAxises();

            InitializeChart();

            InitializeLengend();

            InitializeSensorSeries();

            InitializeZoneSeries();

            InitializeZoneAreaSeries();

            InitializeUclLineSeries();

            InitializeLclLineSeries();

            uiRangeY.SetValue( 10000 );
        }

        private void InitializeAxises()
        {
            uiAxisX1 = uiProfileChart.ChartAreas[0].AxisX;
            uiAxisX1.TitleFont = new Font( "맑은 고딕", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0 );

            uiAxisX2 = uiProfileChart.ChartAreas[0].AxisX2;

            UpdateChartReversed( PREF.Get().RightToLeft );

            uiAxisY2 = uiProfileChart.ChartAreas[0].AxisY2;
            uiAxisY2.TitleFont = new Font( "맑은 고딕", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0 );
        }

        private void InitializeSensorSeries()
        {
            uiSensorSeries = NewSeries( false );
            uiSensorSeries.BorderWidth = 2;
            uiSensorSeries.YAxisType = AxisType.Primary;
            uiSensorSeries.Legend = "Default";
            uiSensorSeries.LegendText = "PPM";
            uiSensorSeries.IsVisibleInLegend = true;
            uiSensorSeries.Color = pref.GetSensorColors( 0 );
            uiSensorSeries.LabelForeColor = pref.GetSensorColors( 1 );
            uiSensorSeries.Font = pref.SetSensorFont;

            uiProfileChart.Series.Add( uiSensorSeries );

            uiSensorSeriesShown.Checked = true;

            uiSensorColorSelected.SetLineColor = pref.GetSensorColors( 0 );

            uiFontTypeSelected.Font = pref.SetSensorFont;
            uiFontTypeSelected.Text = "F" + uiFontTypeSelected.Font.Size;

            uiFontcolorSelected.SetLineColor = pref.GetSensorColors( 1 );
        }

        private void InitializeLclLineSeries()
        {
            uiLclLineSeries = NewSeries( false, true, MIN_PPM_SERIES );
            uiLclLineSeries.ChartType = SeriesChartType.Line;
            uiLclLineSeries.LegendText = "LCL";
            uiLclLineSeries.IsVisibleInLegend = true;
            uiLclLineSeries.IsValueShownAsLabel = false;

            uiProfileChart.Series.Add( uiLclLineSeries );

            uiLclLineSeries.Color = pref.GetUclLclColors( 1 );

            uiLclColorSelected.SetLineColor = pref.GetUclLclColors( 1 );
        }

        private void InitializeUclLineSeries()
        {
            uiUclLineSeries = NewSeries( false, true, MAX_PPM_SERIES );
            uiUclLineSeries.ChartType = SeriesChartType.Line;
            uiUclLineSeries.LegendText = "UCL";
            uiUclLineSeries.IsVisibleInLegend = true;
            uiUclLineSeries.IsValueShownAsLabel = false;

            uiProfileChart.Series.Add( uiUclLineSeries );

            uiUclLineSeries.Color = pref.GetUclLclColors( 0 );

            uiUclColorSelected.SetLineColor = pref.GetUclLclColors( 0 );
        }

        private void InitializeZoneAreaSeries()
        {
            uiZoneNameDisplaySerise = NewSeries( true );
            uiZoneNameDisplaySerise.ChartType = SeriesChartType.Area;
            uiZoneNameDisplaySerise.YAxisType = AxisType.Secondary;
            uiZoneNameDisplaySerise.IsValueShownAsLabel = false;

            uiProfileChart.Series.Add( uiZoneNameDisplaySerise );
        }

        private void InitializeZoneSeries()
        {
            uiZoneValueSerise = NewSeries( false, true );
            uiZoneValueSerise.YAxisType = AxisType.Secondary;

            uiProfileChart.Series.Add( uiZoneValueSerise );
        }

        public void InitializeProfileData()
        {
            InitializeProfileGrid();

            _sensorDistances.Clear();

            _sensorValues.Clear();
        }

        private void InitializeAxisX()
        {
            uiAxisX1.CustomLabels.Clear();

            var totallength = XMaximum;
            var inv = 100d;

            for( int i = 10; i < 30; i++ )
            {
                int v = (int)(((int)totallength / i) / 10f) * 10;

                if( v % 100 == 0 )
                {
                    inv = v;
                    break;
                }
            }

            var value = 0d;

            for( int i = 0; i <= totallength - inv; i += (int)inv )
            {
                CustomLabel cl = NewCustomLabel( value, GridTickTypes.TickMark, inv );
                uiAxisX1.CustomLabels.Add( cl );
                value += inv;
            }
            uiAxisX1.CustomLabels.Add( NewCustomLabel( totallength, GridTickTypes.TickMark, inv ) );

            uiRangeX.SetMin = 1000;
            uiRangeX.SetValue( XMaximum );
        }

        public void UpdateChartReversed( bool isReversed )
        {
            if( isReversed )
            {
                if( uiAxisX1 != null ) uiAxisX1.IsReversed = true;
                if( uiAxisX2 != null ) uiAxisX2.IsReversed = true;
                if( uiPcbPositionDisplay != null ) uiPcbPositionDisplay.IsReversed = true;
            }
            else
            {
                if( uiAxisX1 != null ) uiAxisX1.IsReversed = false;
                if( uiAxisX2 != null ) uiAxisX2.IsReversed = false;
                if( uiPcbPositionDisplay != null ) uiPcbPositionDisplay.IsReversed = false;
            }
        }
    }
}
