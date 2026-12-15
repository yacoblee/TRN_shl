namespace RPPM
{
    partial class LogViewPage
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose( bool disposing )
        {
            if( disposing && (components != null) )
            {
                components.Dispose();
            }
            base.Dispose( disposing );
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.CustomLabel customLabel1 = new System.Windows.Forms.DataVisualization.Charting.CustomLabel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.uiFitViewButton = new System.Windows.Forms.Button();
            this.uiRangeX = new NamkangControls.NTextBox();
            this.uiRangeY = new NamkangControls.NTextBox();
            this.uiLogChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel2 = new System.Windows.Forms.Panel();
            this.uiFileListView = new System.Windows.Forms.ListBox();
            this.uiFileOpenButton = new System.Windows.Forms.Button();
            this.uiLogListView = new System.Windows.Forms.ListView();
            this.label2 = new System.Windows.Forms.Label();
            this.uiSeriesColorSelected = new NamkangControls.ChartLineColorControl();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.uiLogChart)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.splitContainer1.Location = new System.Drawing.Point(0, 51);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.splitContainer2);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.uiLogListView);
            this.splitContainer1.Size = new System.Drawing.Size(997, 516);
            this.splitContainer1.SplitterDistance = 453;
            this.splitContainer1.TabIndex = 0;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.uiFitViewButton);
            this.splitContainer2.Panel1.Controls.Add(this.uiRangeX);
            this.splitContainer2.Panel1.Controls.Add(this.uiRangeY);
            this.splitContainer2.Panel1.Controls.Add(this.uiLogChart);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.panel2);
            this.splitContainer2.Size = new System.Drawing.Size(997, 453);
            this.splitContainer2.SplitterDistance = 780;
            this.splitContainer2.TabIndex = 0;
            // 
            // uiFitViewButton
            // 
            this.uiFitViewButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.uiFitViewButton.Image = global::RPPM.Properties.Resources.fit;
            this.uiFitViewButton.Location = new System.Drawing.Point(4, 416);
            this.uiFitViewButton.Margin = new System.Windows.Forms.Padding(0);
            this.uiFitViewButton.Name = "uiFitViewButton";
            this.uiFitViewButton.Size = new System.Drawing.Size(43, 32);
            this.uiFitViewButton.TabIndex = 9;
            this.uiFitViewButton.UseVisualStyleBackColor = true;
            this.uiFitViewButton.Click += new System.EventHandler(this.uiFitViewButton_Click);
            // 
            // uiRangeX
            // 
            this.uiRangeX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.uiRangeX.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiRangeX.HasError = false;
            this.uiRangeX.Location = new System.Drawing.Point(737, 430);
            this.uiRangeX.Name = "uiRangeX";
            this.uiRangeX.SetDecimalPlace = 1;
            this.uiRangeX.SetFloat = true;
            this.uiRangeX.SetMax = 10000D;
            this.uiRangeX.SetMin = 0D;
            this.uiRangeX.SetMinus = false;
            this.uiRangeX.Size = new System.Drawing.Size(40, 20);
            this.uiRangeX.TabIndex = 8;
            this.uiRangeX.Text = "0";
            this.uiRangeX.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.uiRangeX_KeyPress);
            this.uiRangeX.Validated += new System.EventHandler(this.uiRangeX_Validated);
            // 
            // uiRangeY
            // 
            this.uiRangeY.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.uiRangeY.HasError = false;
            this.uiRangeY.Location = new System.Drawing.Point(3, 3);
            this.uiRangeY.Name = "uiRangeY";
            this.uiRangeY.SetDecimalPlace = 1;
            this.uiRangeY.SetFloat = true;
            this.uiRangeY.SetMax = 15000D;
            this.uiRangeY.SetMin = 0D;
            this.uiRangeY.SetMinus = false;
            this.uiRangeY.Size = new System.Drawing.Size(40, 20);
            this.uiRangeY.TabIndex = 7;
            this.uiRangeY.Text = "0";
            this.uiRangeY.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.uiRangeY_KeyPress);
            this.uiRangeY.Validated += new System.EventHandler(this.uiRangeY_Validated);
            // 
            // uiLogChart
            // 
            this.uiLogChart.BackColor = System.Drawing.Color.Transparent;
            this.uiLogChart.BorderlineColor = System.Drawing.Color.Black;
            this.uiLogChart.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            this.uiLogChart.BorderSkin.BackColor = System.Drawing.SystemColors.ControlText;
            this.uiLogChart.BorderSkin.BorderWidth = 23;
            chartArea1.AxisX.Interval = 1D;
            chartArea1.AxisX.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX.IsMarginVisible = false;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX.MajorGrid.Interval = 1D;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.DimGray;
            chartArea1.AxisX.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            chartArea1.AxisX.Title = "Distance(mm)";
            customLabel1.ForeColor = System.Drawing.Color.Red;
            customLabel1.FromPosition = 200D;
            customLabel1.GridTicks = ((System.Windows.Forms.DataVisualization.Charting.GridTickTypes)((System.Windows.Forms.DataVisualization.Charting.GridTickTypes.TickMark | System.Windows.Forms.DataVisualization.Charting.GridTickTypes.Gridline)));
            customLabel1.ImageTransparentColor = System.Drawing.Color.Blue;
            customLabel1.LabelMark = System.Windows.Forms.DataVisualization.Charting.LabelMarkStyle.Box;
            customLabel1.MarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            customLabel1.Text = "3333";
            customLabel1.ToPosition = 400D;
            chartArea1.AxisX2.CustomLabels.Add(customLabel1);
            chartArea1.AxisX2.InterlacedColor = System.Drawing.Color.Red;
            chartArea1.AxisX2.Interval = 1D;
            chartArea1.AxisX2.IntervalAutoMode = System.Windows.Forms.DataVisualization.Charting.IntervalAutoMode.VariableCount;
            chartArea1.AxisX2.IsMarginVisible = false;
            chartArea1.AxisX2.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX2.MajorGrid.Interval = 1D;
            chartArea1.AxisX2.MajorGrid.LineColor = System.Drawing.Color.MediumBlue;
            chartArea1.AxisX2.MajorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.DashDot;
            chartArea1.AxisX2.MinorGrid.Enabled = true;
            chartArea1.AxisX2.MinorGrid.LineColor = System.Drawing.Color.Maroon;
            chartArea1.AxisX2.MinorTickMark.LineColor = System.Drawing.Color.Goldenrod;
            chartArea1.AxisY.IsLabelAutoFit = false;
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.Maximum = 400D;
            chartArea1.AxisY.Minimum = 0D;
            chartArea1.AxisY.MinorGrid.LineColor = System.Drawing.Color.Gainsboro;
            chartArea1.AxisY.MinorGrid.LineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Dot;
            chartArea1.AxisY.Title = "PPM";
            chartArea1.BackColor = System.Drawing.Color.White;
            chartArea1.BackGradientStyle = System.Windows.Forms.DataVisualization.Charting.GradientStyle.TopBottom;
            chartArea1.BackSecondaryColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(235)))), ((int)(((byte)(243)))));
            chartArea1.BorderDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea1.CursorX.IsUserEnabled = true;
            chartArea1.CursorX.IsUserSelectionEnabled = true;
            chartArea1.CursorX.LineColor = System.Drawing.Color.Teal;
            chartArea1.CursorX.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            chartArea1.CursorY.IsUserEnabled = true;
            chartArea1.CursorY.IsUserSelectionEnabled = true;
            chartArea1.CursorY.LineColor = System.Drawing.Color.Teal;
            chartArea1.CursorY.SelectionColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            chartArea1.InnerPlotPosition.Auto = false;
            chartArea1.InnerPlotPosition.Height = 80F;
            chartArea1.InnerPlotPosition.Width = 90F;
            chartArea1.InnerPlotPosition.X = 6F;
            chartArea1.InnerPlotPosition.Y = 10F;
            chartArea1.Name = "ChartArea1";
            chartArea1.Position.Auto = false;
            chartArea1.Position.Height = 94F;
            chartArea1.Position.Width = 94F;
            chartArea1.Position.X = 4F;
            chartArea1.ShadowColor = System.Drawing.Color.DimGray;
            chartArea1.ShadowOffset = 2;
            this.uiLogChart.ChartAreas.Add(chartArea1);
            this.uiLogChart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLogChart.IsSoftShadows = false;
            this.uiLogChart.Location = new System.Drawing.Point(0, 0);
            this.uiLogChart.Margin = new System.Windows.Forms.Padding(0);
            this.uiLogChart.Name = "uiLogChart";
            this.uiLogChart.Size = new System.Drawing.Size(780, 453);
            this.uiLogChart.TabIndex = 5;
            this.uiLogChart.Text = "chart1";
            // 
            // panel2
            // 
            this.panel2.AutoScroll = true;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.uiFileListView);
            this.panel2.Controls.Add(this.uiFileOpenButton);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(213, 453);
            this.panel2.TabIndex = 10;
            // 
            // uiFileListView
            // 
            this.uiFileListView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.uiFileListView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.uiFileListView.FormattingEnabled = true;
            this.uiFileListView.ItemHeight = 12;
            this.uiFileListView.Location = new System.Drawing.Point(3, 66);
            this.uiFileListView.Name = "uiFileListView";
            this.uiFileListView.Size = new System.Drawing.Size(202, 362);
            this.uiFileListView.TabIndex = 0;
            this.uiFileListView.SelectedIndexChanged += new System.EventHandler(this.uiFileListView_SelectedIndexChanged);
            // 
            // uiFileOpenButton
            // 
            this.uiFileOpenButton.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiFileOpenButton.Location = new System.Drawing.Point(22, 28);
            this.uiFileOpenButton.Name = "uiFileOpenButton";
            this.uiFileOpenButton.Size = new System.Drawing.Size(170, 32);
            this.uiFileOpenButton.TabIndex = 1;
            this.uiFileOpenButton.Text = "OPEN Data File";
            this.uiFileOpenButton.UseVisualStyleBackColor = true;
            this.uiFileOpenButton.Click += new System.EventHandler(this.uiFileOpenButton_Click);
            // 
            // uiLogGrid
            // 
            this.uiLogListView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uiLogListView.Font = new System.Drawing.Font("Gulim", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.uiLogListView.FullRowSelect = true;
            this.uiLogListView.GridLines = true;
            this.uiLogListView.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.uiLogListView.LabelWrap = false;
            this.uiLogListView.Location = new System.Drawing.Point(0, 0);
            this.uiLogListView.MultiSelect = false;
            this.uiLogListView.Name = "uiLogGrid";
            this.uiLogListView.ShowGroups = false;
            this.uiLogListView.Size = new System.Drawing.Size(997, 59);
            this.uiLogListView.TabIndex = 0;
            this.uiLogListView.UseCompatibleStateImageBehavior = false;
            this.uiLogListView.View = System.Windows.Forms.View.Details;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Gulim", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label2.Location = new System.Drawing.Point(51, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 11);
            this.label2.TabIndex = 25;
            this.label2.Text = "PPM Data";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // uiSeriesColorSelected
            // 
            this.uiSeriesColorSelected.BackColor = System.Drawing.Color.Transparent;
            this.uiSeriesColorSelected.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.uiSeriesColorSelected.Cursor = System.Windows.Forms.Cursors.Hand;
            this.uiSeriesColorSelected.Location = new System.Drawing.Point(4, 14);
            this.uiSeriesColorSelected.Name = "uiSeriesColorSelected";
            this.uiSeriesColorSelected.SetLineColor = System.Drawing.Color.Red;
            this.uiSeriesColorSelected.SetLineWidth = 2F;
            this.uiSeriesColorSelected.Size = new System.Drawing.Size(41, 18);
            this.uiSeriesColorSelected.TabIndex = 18;
            // 
            // LogViewPage
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.label2);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.uiSeriesColorSelected);
            this.Name = "LogViewPage";
            this.Size = new System.Drawing.Size(1000, 567);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel1.PerformLayout();
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.uiLogChart)).EndInit();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.ListBox uiFileListView;
        private System.Windows.Forms.ListView uiLogListView;
        private System.Windows.Forms.Button uiFileOpenButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart uiLogChart;
        private NamkangControls.NTextBox uiRangeX;
        private NamkangControls.NTextBox uiRangeY;
        private NamkangControls.ChartLineColorControl uiSeriesColorSelected;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button uiFitViewButton;

    }
}
