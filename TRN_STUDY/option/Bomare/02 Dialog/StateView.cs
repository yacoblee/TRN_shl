using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using TsmReference;

namespace Bomare
{
    public partial class StateView : Form
    {
        #region Event
        
        public event Action Barcode1Reset;

        protected virtual void OnBarcode1Reset()
        {
            Barcode1Reset?.BeginInvoke(new AsyncCallback(ar =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as Action;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    Logs.Get.Bomare.Error(ex);
                }
            }), null);
        }

        public event Action Barcode2Reset;

        protected virtual void OnBarcode2Reset()
        {
            Barcode2Reset?.BeginInvoke(new AsyncCallback(ar =>
            {
                try
                {
                    var result = ar as AsyncResult;
                    var caller = result.AsyncDelegate as Action;
                    caller.EndInvoke(ar);
                }
                catch (Exception ex)
                {
                    Logs.Get.Bomare.Error(ex);
                }
            }), null);
        } 

        #endregion

        public StateView()
        {
            Console.WriteLine("StateView");
            InitializeComponent();
        }
        public void isOneLane(bool isOneLane)
        {
            groupBox2.Visible = !isOneLane;
        }
        public void UpdateScannerOn(Lane lane, bool on)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateScannerOn(lane, on)));
                return;
            }
            if (lane == Lane.Lane1)
            {
                if (on)
                {
                    lblScanner1.Text = "[SCANNER] ON";
                    lblScanner1.BackColor = Color.DarkGreen;
                }
                else
                {
                    lblScanner1.Text = "[SCANNER] OFF";
                    lblScanner1.BackColor = Color.DarkRed;
                }
            }
            else
            {
                if (on)
                {
                    lblScanner2.Text = "[SCANNER] ON";
                    lblScanner2.BackColor = Color.DarkGreen;
                }
                else
                {
                    lblScanner2.Text = "[SCANNER] OFF";
                    lblScanner2.BackColor = Color.DarkRed;
                }
            }
        }

        public void UpdateMatchingBarcode(Lane lane, string matchingBarcode)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateMatchingBarcode(lane, matchingBarcode)));
                return;
            }
            switch (lane)
            {
                case Lane.Lane1:
                    lblMatchingBarcode1.Text = $"[MATCH BCD] {matchingBarcode}";
                    break;
                case Lane.Lane2:
                    lblMatchingBarcode2.Text = $"[MATCH BCD] {matchingBarcode}";
                    break;
                case Lane.Lane3:
                    break;
                case Lane.Lane4:
                    break;
                default:
                    break;
            }
        }

        public void UpdateBarcode(Lane lane, string barcode)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateBarcode(lane, barcode)));
                return;
            }
            switch (lane)
            {
                case Lane.Lane1:
                    lblBarcode1.Text = $"[BCD] {barcode}";
                    break;
                case Lane.Lane2:
                    lblBarcode2.Text = $"[BCD] {barcode}";
                    break;
                case Lane.Lane3:
                    break;
                case Lane.Lane4:
                    break;
                default:
                    break;
            }
        }

        public void UpdateJobName(Lane lane, string job)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateJobName(lane, job)));
                return;
            }
            switch (lane)
            {
                case Lane.Lane1:
                    lblJobName1.Text = $"[JOB] {job}";
                    break;
                case Lane.Lane2:
                    lblJobName2.Text = $"[JOB] {job}";
                    break;
                case Lane.Lane3:
                    break;
                case Lane.Lane4:
                    break;
                default:
                    break;
            }
        }

        public void UpdatePcbPass(Lane lane, bool pass)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdatePcbPass(lane, pass)));
                return;
            }
            switch (lane)
            {
                case Lane.Lane1:
                    lblPass1.Text = pass ? "[PASS] OK" : "[PASS] NG";
                    lblPass1.BackColor = pass ? Color.Lime : Color.DarkRed;
                    break;
                case Lane.Lane2:
                    lblPass2.Text = pass ? "[PASS] OK" : "[PASS] NG";
                    lblPass2.BackColor = pass ? Color.Lime : Color.DarkRed;
                    break;
            }
        }

        private void btnResetBarcode1_Click(object sender, EventArgs e)
        {
            OnBarcode1Reset();
        }

        private void btnResetBarcode2_Click(object sender, EventArgs e)
        {
            OnBarcode2Reset();
        }
    }
}
