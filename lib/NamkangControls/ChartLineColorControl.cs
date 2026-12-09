using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace NamkangControls {
  public partial class ChartLineColorControl : UserControl {
    private Color lineColor = Color.Red;
    private float lineWidth = 2f;

    public ChartLineColorControl() {
      InitializeComponent();
      this.UpdateStyles();
      SetControl();
      
    }

    private void SetControl() {
      this.BackColor = Color.Transparent;
      this.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      this.Size = new Size(40, 18);
    }

    private void panel1_Paint(object sender, PaintEventArgs e) {
      DrawLine(e.Graphics);
    }

    private void DrawLine(Graphics g) {
      g.DrawLine(new Pen(lineColor, lineWidth), new Point(2, panel1.Height / 2), new Point(panel1.Width-2, panel1.Height / 2));
    }

    public Color SetLineColor {
      get {
        return lineColor;
      }
      set {
        lineColor = value;
        this.Invalidate();
      }
    }

    public float SetLineWidth {
      get {
        return lineWidth;
      }
      set {
        lineWidth = value;
        this.Invalidate();
      }
    }

    private void panel1_Click(object sender, EventArgs e) {
      ShowColorDialog();
    }

    private void ShowColorDialog() {
      colorDialog1.FullOpen = true;
      colorDialog1.Color = SetLineColor;
      if (DialogResult.OK == colorDialog1.ShowDialog()) {
        Color c = colorDialog1.Color;
        SetLineColor = c;
        panel1.Invalidate();
      }
    }
  }
}
