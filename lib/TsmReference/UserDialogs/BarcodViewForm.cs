using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace TsmReference
{
    /// <summary>
    /// if (uiPop == null || uiPop.IsDisposed)
    ///     uiPop = new UiPopupDialog(true);
    /// uiPop.SetBarcode(barcode);
    /// uiPop.Show();
    /// </summary>
    public partial class BarcodViewForm : Form
    {
        private bool _isAutoHideUsed = false;
        private int _hideTime = 3000;
        private System.Timers.Timer _hideTimer;

        public BarcodViewForm(bool isAutoHideUsed = false, int hideTime = 3000)
        {
            InitializeComponent();

            _isAutoHideUsed = isAutoHideUsed;
            _hideTime = hideTime;

            if (_isAutoHideUsed)
            {
                if (_hideTimer == null)
                {
                    _hideTimer = new System.Timers.Timer();
                    _hideTimer.Interval = _hideTime;
                    _hideTimer.AutoReset = false;
                    _hideTimer.Elapsed += _hideTimer_Elapsed;
                }
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible && _isAutoHideUsed)
            {
                _hideTimer?.Start();
            }
        }
        protected override void OnClosing(CancelEventArgs e)
        {
            _hideTimer?.Stop();
            base.OnClosing(e);
        }

        private void _hideTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action(Hide));
            }
            else
            {
                Hide();
            }
        }

        public void ChangeBarcode(string barcode)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ChangeBarcode(barcode)));
                return;
            }

            uiLbl_Barcode.Text = barcode;
        }

        public void AppendBarcode(string barcode)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<string>(AppendBarcode), barcode);
                return;
            }
         
            if (Visible)
            {
                uiLbl_Barcode.Text += $"\r\n{barcode}";
            }
            else
            {
                uiLbl_Barcode.Text = barcode;
            }
        }
    }
}
