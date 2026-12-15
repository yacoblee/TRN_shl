using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace TSM_Reflow.SubPanel
{
  public partial class AirLimitMonitor : UserControl {

    private Main main;

    public AirLimitMonitor(Main main) {
      InitializeComponent();
      this.main = main;
    }
    
    public void SetUpperValue(string v) {
      labelUpValue.Text = v;
    }

    public void SetLowValue(string v) {
      labelLowValue.Text = v;
    }

    public int GetValueCount() {
      return 2;
    }

    private void OxyN2Panel_Resize(int w1) {
      int w = this.Width - 5;

      labelUpValue.Width = w - labelUp.Width;
      labelLowValue.Width = w - labelLow.Width;

      labelUpValue.Location = new Point(labelUp.Location.X + labelUp.Width + 1, labelUpValue.Location.Y);
      labelLowValue.Location = new Point(labelLow.Location.X + labelLow.Width + 1, labelLowValue.Location.Y);
    }
  }
}
