namespace TSM_Reflow
{
    partial class NavigatorViewer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
      System.Windows.Forms.DataVisualization.Charting.RectangleAnnotation rectangleAnnotation1 = new System.Windows.Forms.DataVisualization.Charting.RectangleAnnotation();
      System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
      System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
      System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
      System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
      System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
      System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
      System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
      System.Windows.Forms.DataVisualization.Charting.Title title2 = new System.Windows.Forms.DataVisualization.Charting.Title();
      System.Windows.Forms.DataVisualization.Charting.Title title3 = new System.Windows.Forms.DataVisualization.Charting.Title();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NavigatorViewer));
      this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
      ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
      this.SuspendLayout();
      // 
      // chart
      // 
      this.chart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      rectangleAnnotation1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
      rectangleAnnotation1.ForeColor = System.Drawing.Color.Red;
      rectangleAnnotation1.LineWidth = 2;
      rectangleAnnotation1.Name = "RectangleAnnotation1";
      rectangleAnnotation1.Text = "RectangleAnnotation1";
      rectangleAnnotation1.Width = 50D;
      rectangleAnnotation1.X = 0D;
      rectangleAnnotation1.Y = 0D;
      this.chart.Annotations.Add(rectangleAnnotation1);
      this.chart.BackColor = System.Drawing.Color.Gainsboro;
      this.chart.BorderlineColor = System.Drawing.Color.Black;
      this.chart.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
      this.chart.BorderSkin.BackColor = System.Drawing.SystemColors.ControlText;
      this.chart.BorderSkin.BorderWidth = 23;
      chartArea1.AxisX.Interval = 1D;
      chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
      chartArea1.AxisX.IsLabelAutoFit = false;
      chartArea1.AxisX.IsMarginVisible = false;
      chartArea1.AxisX.LabelStyle.Angle = 90;
      chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      chartArea1.AxisX.MajorGrid.Enabled = false;
      chartArea1.AxisX.MajorGrid.Interval = 1D;
      chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.DimGray;
      chartArea1.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
      chartArea1.AxisX.MinorGrid.Interval = double.NaN;
      chartArea1.AxisX.MinorTickMark.Interval = double.NaN;
      chartArea1.AxisX.ScaleView.Zoomable = false;
      chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      chartArea1.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
      chartArea1.AxisY.Maximum = 400D;
      chartArea1.AxisY.Minimum = 0D;
      chartArea1.AxisY.MinorGrid.Interval = double.NaN;
      chartArea1.AxisY.MinorGrid.LineColor = System.Drawing.Color.Gainsboro;
      chartArea1.AxisY.MinorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
      chartArea1.AxisY.MinorTickMark.Interval = double.NaN;
      chartArea1.AxisY.ScaleView.Zoomable = false;
      chartArea1.BackColor = System.Drawing.Color.White;
      chartArea1.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.TopBottom;
      chartArea1.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
      chartArea1.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
      chartArea1.CursorX.AutoScroll = false;
      chartArea1.CursorX.LineColor = System.Drawing.Color.Teal;
      chartArea1.CursorX.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
      chartArea1.CursorY.AutoScroll = false;
      chartArea1.CursorY.LineColor = System.Drawing.Color.Teal;
      chartArea1.CursorY.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
      chartArea1.InnerPlotPosition.Auto = false;
      chartArea1.InnerPlotPosition.Height = 90F;
      chartArea1.InnerPlotPosition.Width = 90F;
      chartArea1.InnerPlotPosition.X = 10F;
      chartArea1.Name = "TopChartArea";
      chartArea1.ShadowColor = System.Drawing.Color.DimGray;
      chartArea1.ShadowOffset = 2;
      chartArea2.AxisX.Interval = 1D;
      chartArea2.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
      chartArea2.AxisX.IsLabelAutoFit = false;
      chartArea2.AxisX.IsMarginVisible = false;
      chartArea2.AxisX.LabelStyle.Angle = 90;
      chartArea2.AxisX.LabelStyle.Font = new System.Drawing.Font("Arial", 8F);
      chartArea2.AxisX.MajorGrid.Enabled = false;
      chartArea2.AxisX.MajorGrid.Interval = 1D;
      chartArea2.AxisX.MajorGrid.LineColor = System.Drawing.Color.DimGray;
      chartArea2.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
      chartArea2.AxisX.MinorGrid.Interval = double.NaN;
      chartArea2.AxisX.MinorTickMark.Interval = double.NaN;
      chartArea2.AxisX.ScaleView.Zoomable = false;
      chartArea2.AxisY.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      chartArea2.AxisY.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
      chartArea2.AxisY.Maximum = 400D;
      chartArea2.AxisY.Minimum = 0D;
      chartArea2.AxisY.MinorGrid.Interval = double.NaN;
      chartArea2.AxisY.MinorGrid.LineColor = System.Drawing.Color.Gainsboro;
      chartArea2.AxisY.MinorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
      chartArea2.AxisY.MinorTickMark.Interval = double.NaN;
      chartArea2.AxisY.ScaleView.Zoomable = false;
      chartArea2.BackColor = System.Drawing.Color.White;
      chartArea2.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.TopBottom;
      chartArea2.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
      chartArea2.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
      chartArea2.CursorX.AutoScroll = false;
      chartArea2.CursorX.LineColor = System.Drawing.Color.Teal;
      chartArea2.CursorX.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
      chartArea2.CursorY.AutoScroll = false;
      chartArea2.CursorY.LineColor = System.Drawing.Color.Teal;
      chartArea2.CursorY.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
      chartArea2.InnerPlotPosition.Auto = false;
      chartArea2.InnerPlotPosition.Height = 85F;
      chartArea2.InnerPlotPosition.Width = 90F;
      chartArea2.InnerPlotPosition.X = 10F;
      chartArea2.Name = "BottomChartArea";
      chartArea2.ShadowColor = System.Drawing.Color.DimGray;
      chartArea2.ShadowOffset = 2;
      this.chart.ChartAreas.Add(chartArea1);
      this.chart.ChartAreas.Add(chartArea2);
      this.chart.IsSoftShadows = false;
      this.chart.Location = new System.Drawing.Point(0, 0);
      this.chart.Margin = new System.Windows.Forms.Padding(0);
      this.chart.Name = "chart";
      series1.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.VerticalCenter;
      series1.BorderColor = System.Drawing.Color.Red;
      series1.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
      series1.ChartArea = "TopChartArea";
      series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StackedColumn;
      series1.Color = System.Drawing.Color.HotPink;
      series1.Name = "Series1";
      series2.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.VerticalCenter;
      series2.BorderColor = System.Drawing.Color.Blue;
      series2.ChartArea = "TopChartArea";
      series2.Color = System.Drawing.Color.Blue;
      series2.CustomProperties = "EmptyPointValue=Zero, LabelStyle=Top";
      series2.EmptyPointStyle.IsValueShownAsLabel = true;
      series2.EmptyPointStyle.IsVisibleInLegend = false;
      series2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      series2.IsValueShownAsLabel = true;
      series2.MarkerColor = System.Drawing.Color.Red;
      series2.Name = "Series2";
      series3.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.VerticalCenter;
      series3.BorderColor = System.Drawing.Color.Red;
      series3.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dash;
      series3.ChartArea = "BottomChartArea";
      series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.StackedColumn;
      series3.Name = "Series3";
      series4.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.VerticalCenter;
      series4.BorderColor = System.Drawing.Color.Blue;
      series4.ChartArea = "BottomChartArea";
      series4.Color = System.Drawing.Color.Blue;
      series4.CustomProperties = "EmptyPointValue=Zero, LabelStyle=Bottom";
      series4.EmptyPointStyle.IsValueShownAsLabel = true;
      series4.EmptyPointStyle.IsVisibleInLegend = false;
      series4.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F);
      series4.IsValueShownAsLabel = true;
      series4.LabelAngle = 90;
      series4.MarkerBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
      series4.MarkerColor = System.Drawing.Color.Red;
      series4.Name = "Series4";
      this.chart.Series.Add(series1);
      this.chart.Series.Add(series2);
      this.chart.Series.Add(series3);
      this.chart.Series.Add(series4);
      this.chart.Size = new System.Drawing.Size(504, 329);
      this.chart.TabIndex = 1;
      this.chart.Text = "chart1";
      title1.BackColor = System.Drawing.Color.Transparent;
      title1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
      title1.DockedToChartArea = "BottomChartArea";
      title1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
      title1.ForeColor = System.Drawing.Color.Red;
      title1.Name = "Title2";
      title1.Position.Auto = false;
      title1.Position.Height = 4.900279F;
      title1.Position.Width = 20F;
      title1.Position.X = 45F;
      title1.Position.Y = 52F;
      title1.Text = "자동";
      title2.BackColor = System.Drawing.SystemColors.Info;
      title2.BorderColor = System.Drawing.Color.Blue;
      title2.DockedToChartArea = "TopChartArea";
      title2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
      title2.ForeColor = System.Drawing.Color.Blue;
      title2.Name = "TitleTop";
      title2.Position.Auto = false;
      title2.Position.Height = 6F;
      title2.Position.Width = 20F;
      title2.Position.X = 75F;
      title2.Position.Y = 4F;
      title2.Text = "Top";
      title3.BackColor = System.Drawing.SystemColors.Info;
      title3.BorderColor = System.Drawing.Color.Blue;
      title3.DockedToChartArea = "BottomChartArea";
      title3.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom;
      title3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
      title3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
      title3.Name = "Title1";
      title3.Position.Auto = false;
      title3.Position.Height = 6F;
      title3.Position.Width = 20F;
      title3.Position.X = 75F;
      title3.Position.Y = 52F;
      title3.Text = "Bottom";
      this.chart.Titles.Add(title1);
      this.chart.Titles.Add(title2);
      this.chart.Titles.Add(title3);
      // 
      // Navigator
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(506, 329);
      this.Controls.Add(this.chart);
      this.Font = new System.Drawing.Font("굴림", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
      this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "Navigator";
      this.Text = "MMI Navigator";
      this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Navigator_FormClosed);
      this.Shown += new System.EventHandler(this.Navigator_Shown);
      this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Navigator_MouseDown);
      ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
      this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chart;
    }
}