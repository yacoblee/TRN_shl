using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace TsmReference
{
    public partial class AutoClosingPopupForm1 : Form
    {
        private System.Timers.Timer _timer;

        public AutoClosingPopupForm1(string message, int closeInterval, Control parent = null)
        {
            InitializeComponent();

            TopMost = true;
            StartPosition = FormStartPosition.Manual;

            if (parent != null)
                LocateForm(parent.Width, parent.Height);

            uiLabel_Message.Text = message;

            if (closeInterval > 0)
            {
                _timer = new System.Timers.Timer(closeInterval);
                _timer.AutoReset = false;
                _timer.Elapsed += _timer_Elapsed;
            }

            if (parent != null)
            {
                Show(parent);
            }
            else
            {
                Show();
            }
        }

        private void LocateForm(int width, int height)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => LocateForm(width, height)));
                return;
            }

            Location = new Point((width - Size.Width) / 2, (height - Size.Height) / 4);
        }

        private void _timer_Elapsed(object s, System.Timers.ElapsedEventArgs e)
        {
            if (InvokeRequired)
            {
                this?.Invoke(new Action<object, System.Timers.ElapsedEventArgs>(_timer_Elapsed), s, e);
            }
            else
            {
                DialogResult = DialogResult.OK;
                Close();
                Dispose();
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            _timer?.Start();
        }
    }
}
