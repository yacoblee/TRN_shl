using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms.DataVisualization.Charting;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using TsmReference;
using System.Drawing;

namespace TsmControls
{
    public class TChartController
    {
        public enum Mode { Entire, Tmp, Air };
        
        private Mode _mode;
        private Chart _chart = null;

        public string Title
        {
            set
            {
                _chart.Titles[0].Text = value;
            }
        }

        public TChartController(Chart chart, Mode mode)
        {
            _chart = chart;
            _mode = mode;

            if (_chart.Titles.Count == 0) { _chart.Titles.Add( "Title1" ); }
            _chart.Titles[0].Font = new System.Drawing.Font( "Monaco", 10, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic );
            _chart.AntiAliasing = AntiAliasingStyles.All;

            // Adding Chart area.
            ChartArea area = new ChartArea();
            area.AxisX.IsMarginVisible = true;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = false;
            //area.AxisX.Interval = 1.0;

            Series series1 = new Series();
            series1.ChartType = SeriesChartType.Line;

            Series series2 = new Series();

            _chart.ChartAreas.Add( area );
            _chart.Series.Add( series1 );
            _chart.Series.Add( series2 );

            InitializeChart(_mode);
        }

        private void InitializeChart(Mode _mode)
        {
            switch (_mode)
            {
            case Mode.Entire:
                _chart.Legends.Clear();
                //chart.ChartAreas[0].AxisX.Title = "온도 (섭씨)";
                //chart.ChartAreas[0].AxisX.ScaleView.Size = double.NaN;
                //chart.ChartAreas[0].AxisY.ScaleView.Size = double.NaN;


                _chart.ChartAreas[0].AxisX.Minimum = -10;
                _chart.ChartAreas[0].AxisX.Maximum =  10;
                _chart.ChartAreas[0].AxisX.Interval = 0.5;

                _chart.ChartAreas[0].AxisX.Title = "Sigma";


                //CreatingCustomLabels_6Sigma();
                //CreatingStripLine_USL();
                //CreatingStripLine_LSL();

                break;

            case Mode.Tmp:
                _chart.ChartAreas[0].AxisX.Minimum = -10;
                _chart.ChartAreas[0].AxisX.Maximum =  10;
                _chart.ChartAreas[0].AxisX.Interval = 0.5;
                //chart.ChartAreas[0].AxisX.Title = "시간 (시분초)";
                //chart.ChartAreas[0].AxisY.Title = "Cm/Cmk";
                //chart.ChartAreas[0].AxisX.ScaleView.Size = double.NaN;
                //chart.ChartAreas[0].AxisY.ScaleView.Size = double.NaN;

                //chart.Series[0].ChartType = SeriesChartType.Line;
                //chart.Series[0].Color = Color.Red;
                //chart.Series[0].Name = "Cm";

                //chart.Series[1].ChartType = SeriesChartType.Line;
                //chart.Series[1].Name = "Cmk";
                //chart.Series[1].Color = Color.Black;
                break;
            case Mode.Air:
                _chart.ChartAreas[0].AxisX.Minimum = -10;
                _chart.ChartAreas[0].AxisX.Maximum =  10;
                _chart.ChartAreas[0].AxisX.Interval = 0.5;

                //chart.ChartAreas[0].AxisX.Title = "Sigma";
                break;
            }
        }

        public void UpdateData(double mean, double stDev, double usl, double lsl)
        {
            switch(_mode)
            {
            case Mode.Entire:
                {
                    DrawGaussianGraph(mean, stDev, -6, 6);
                }
                break;
            case Mode.Tmp:
                {
                    DrawGaussianGraph(mean, stDev, -6, 6);
                }
                break;
            case Mode.Air:
                {

                }
                break;
            }
            

            //SettingStripLine_USL( usl );
            //SettingStripLine_LSL( lsl );

            //SettingCustomLabels_6Sigma( 6.0 * stDev );

            //CreatingAnnotation_SigmaLevel( Math.Round( Calculator.ComputeSigmaLevel( usl, lsl, mean, stDev ), 2 ) );
        }

        private void DrawGaussianGraph(double mean, double stDev, double loopSt, double loopEd)
        {
            DataPointCollection points = _chart.Series[0].Points;

            points.Clear();

            if (stDev == 0) return;

            _chart.ChartAreas[0].AxisX.Minimum = loopSt;
            _chart.ChartAreas[0].AxisX.Maximum = loopEd;
            _chart.ChartAreas[0].AxisY.Minimum = 0;

            for (double x = loopSt; x < loopEd; x += 0.1)
            {
                double yPoint = Calculator.ComputeNormalDistribution(x, mean / stDev, stDev);
                points.AddXY(x, yPoint);
            }

            double cm = 12 / (6 * stDev);
            double k = (Math.Abs(0 - mean) / stDev) / 3;
            double cmk = (1 - k) * cm;

            Console.WriteLine("Cm: {0}", cm);
            Console.WriteLine("k: {0}", k);
            Console.WriteLine("Cmk: {0}", cmk);
        }

        //public DataPointCollection Points
        //{
        //    get
        //    {
        //        return _chart.Series[0].Points;
        //    }
        //    set
        //    {
        //        _chart.Series[0].Points.Clear();
        //        for (int i = 0; i < value.Count; i++){
        //            _chart.Series[0].Points.Add(value[i]);
        //        }
        //    }
        //}
        
        //public void AddPoint(DateTime time, double yValue)
        //{
        //    if (mode != Mode.CpCpk)
        //        return;

        //    chart.Series[0].Points.AddXY( string.Format( "{0:HH:mm:ss}", time ), yValue );
        //    if (chart.Series[0].Points.Count > 10)
        //    {
        //        chart.Series[0].Points.RemoveAt( 0 );
        //    }
        //}
        //public void UpdateData_Cm(List<DataPoint> points)
        //{
        //    if (mode != Mode.CpCpk) { return; }
        //    if (points.IsNull()) 
        //        return;
        //    if (points.Count < 1)
        //        return;

        //    chart.Series[0].Points.Clear();
        //    for (int i = 0; i < points.Count; i++) {
        //        chart.Series[0].Points.Add( points[i] );
        //    }
        //}
        //public void UpdateData_Cmk(List<DataPoint> points)
        //{
        //    if (points.IsNull())
        //        return;
        //    if (points.Count < 1)
        //        return;

        //    chart.Series[1].Points.Clear();
        //    for (int i = 0; i < points.Count; i++) {
        //        chart.Series[0].Points.Add( points[i] );
        //    }
        //}
        //public void UpdateData_Sigma(List<DataPoint> points)
        //{
        //    if (points.IsNull())
        //        return;
        //    if (points.Count < 1)
        //        return;

        //    chart.Series[0].Points.Clear();
        //    for (int i = 0; i < points.Count; i++) {
        //        chart.Series[0].Points.Add( points[i] );
        //    }
        //}

        //public void ShowTest()
        //{
        //    switch (mode)
        //    {
        //    case Mode.Entire:
        //        double usl = 10;
        //        double lsl = -10;
        //        double stDev = 1;

        //        for (double x = lsl; x < usl; x += 0.01)
        //        {
        //            chart.Series[0].Points.AddXY( x, Calculator.ComputeNormalDistribution( x, 0, stDev, 0 ) );
        //        }

        //        SettingStripLine_USL( 10 );
        //        SettingStripLine_LSL( 10 );
        //        SettingCustomLabels_6Sigma( 6.0 * stDev );

        //        CreatingAnnotation_SigmaLevel( 1.5 );
        //        break;

        //    //case Mode.CpCpk:
        //    //    Random rnd = new Random();

        //    //    for (int i = 0; i < 20; i++)
        //    //    {
        //    //        AddPoint( DateTime.Now, rnd.Next( 0, 10 ) );
        //    //    }
        //    //    break;
        //    }
        //}
        
        //private void CreatingAnnotation_SigmaLevel(double sigmaLevel)
        //{
        //    RectangleAnnotation ann = new RectangleAnnotation();

        //    ann.Text = string.Format( "Sigma Level : {0}", sigmaLevel );
        //    ann.BackColor = Color.BurlyWood;
        //    ann.Font = new Font( "Monaco", 10, FontStyle.Bold );
        //    ann.LineWidth = 0;
        //    ann.ToolTip = string.Format( "Sigma Level : {0}", sigmaLevel );

        //    ann.AnchorAlignment = ContentAlignment.TopLeft;
        //    ann.AnchorX = 1;
        //    ann.AnchorY = 1;

        //    chart.Annotations.Clear();
        //    chart.Annotations.Add( ann );
        //}

        //private void CreatingCustomLabels_6Sigma()
        //{
        //    chart.ChartAreas[0].AxisX.CustomLabels.Add( 0, 1, "6σ", 1, LabelMarkStyle.LineSideMark );
        //}
        
        //private void SettingCustomLabels_6Sigma(double width)
        //{
        //    chart.ChartAreas[0].AxisX.CustomLabels[0].FromPosition = 0;
        //    chart.ChartAreas[0].AxisX.CustomLabels[0].ToPosition = width;
        //}

        //private void CreatingStripLine_USL()
        //{
        //    StripLine stripLine1 = new StripLine();

        //    stripLine1.Text = "USL";
        //    stripLine1.TextAlignment = StringAlignment.Far;
        //    stripLine1.TextLineAlignment = StringAlignment.Near;
        //    stripLine1.TextOrientation = TextOrientation.Horizontal;
        //    stripLine1.ForeColor = SystemColors.ControlDarkDark;
        //    stripLine1.Font = new Font( "Times New Roman", 12, FontStyle.Bold | FontStyle.Italic );
        //    stripLine1.BackColor = Color.Khaki;
        //    stripLine1.ToolTip = "Upper Specification Limit";

        //    chart.ChartAreas[0].AxisX.StripLines.Add( stripLine1 );
        //}

        //private void SettingStripLine_USL(double width)
        //{
        //    chart.ChartAreas[0].AxisX.StripLines[0].IntervalOffset = 0; 
        //    chart.ChartAreas[0].AxisX.StripLines[0].StripWidth = width;

        //    chart.ChartAreas[0].AxisX.Maximum = width + 1;
        //}
        
        //private void CreatingStripLine_LSL()
        //{
        //    StripLine stripLine2 = new StripLine();

        //    stripLine2.Text = "LSL";
        //    stripLine2.TextAlignment = StringAlignment.Near;
        //    stripLine2.TextLineAlignment = StringAlignment.Near;
        //    stripLine2.TextOrientation = TextOrientation.Horizontal;
        //    stripLine2.ForeColor = SystemColors.ControlDarkDark;
        //    stripLine2.Font = new Font( "Times New Roman", 12, FontStyle.Bold | FontStyle.Italic );
        //    stripLine2.BackColor = Color.Khaki;
        //    stripLine2.ToolTip = "Lower Specification Limit";

        //    chart.ChartAreas[0].AxisX.StripLines.Add( stripLine2 );
        //}
        
        //private void SettingStripLine_LSL(double width)
        //{
        //    if (width <= 0) { return; }

        //    chart.ChartAreas[0].AxisX.StripLines[1].IntervalOffset = -width;
        //    chart.ChartAreas[0].AxisX.StripLines[1].StripWidth = width;

        //    chart.ChartAreas[0].AxisX.Minimum = -width - 1;
        //}
    }
}
