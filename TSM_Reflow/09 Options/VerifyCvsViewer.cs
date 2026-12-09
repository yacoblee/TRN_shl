using Ajinextek;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace TSM_Reflow._09_Options._30_VerifyCvs
{
    public partial class VerifyCvsViewer : Form
    {
        private DateTime _inTime;
        private DateTime _outTime;

        public VerifyCvsViewer()
        {
            InitializeComponent();

            Location = SvVerifyCvs.Get.ViewLocation;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            SvVerifyCvs.Get.ViewLocation = Location;
            SvVerifyCvs.Set();
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);

            Location = this.GetLocationInMainMonitor();
        }

        public void SetInTime(DateTime inTime)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetInTime(inTime)));
                return;
            }

            _inTime = inTime;
            lblInTime.Text = $"{inTime:HH:mm:ss}";
        }

        public void SetOutTime(DateTime outTime)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetOutTime(outTime)));
                return;
            }

            _outTime = outTime;
            lblOutTime.Text = $"{outTime:HH:mm:ss}";

            var diffTime = _outTime - _inTime;
            lblElapsedTime.Text = $"{diffTime.TotalSeconds:0.00}";

            lblCvl.Text = $"{PREF2.Get.ConveyorLength}";

            lblCvsName.Text = $"CV Speed [{PV.Get.CvsUnit}]";
            var cvsMmPerMin = PREF2.Get.ConveyorLength / diffTime.TotalMinutes;
            var converted = ConvertCvsFromMilimeter(cvsMmPerMin);
            lblCvs.Text = $"{converted:0.00}";

            lblErrorBound.Text = $"{Math.Abs((PV.Get.CvsPvConverted[0] - converted) / PV.Get.CvsPvConverted[0] * 100d):0.00}";
        }

        private double ConvertCvsFromMilimeter(double mmPerMin)
        {
            double convCvs = 0;
            switch (PREF.Get().SetCvsUnit)
            {
                case (int)PREF.CVS_M: // mm/min -> m/min
                    convCvs = Math.Round(mmPerMin * 0.01f * 0.1f, 3);
                    break;

                case (int)PREF.CVS_INCH: // mm/min -> inch/min
                    convCvs = Math.Round(mmPerMin * 0.393701f * 0.1f, 1);
                    break;

                case (int)PREF.CVS_CM: // mm/min -> cm/min
                    convCvs = Math.Round(mmPerMin * 0.1f, 1);
                    break;

                case (int)PREF.CVS_mm:
                    convCvs = mmPerMin;
                    break;
            }
            return convCvs;
        }
    }
}
