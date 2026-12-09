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
    /// var dialog = new PopupForm2();
    /// dialog.Title = "Title";
    /// dialog.Message = "Message";
    /// dialog.Show(this);
    /// </summary>
    public partial class PopupForm2 : Form
    {
        public bool IsShown { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        private Timer _timer;

        public PopupForm2()
        {
            InitializeComponent();

            StartPosition = FormStartPosition.Manual;

            _timer = new Timer();
            _timer.Interval = 1000;
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            Activate();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            IsShown = true;

            lblTitle.Text = Title;
            lblMessage.Text = Message;

            CenterToParent();

            _timer?.Start();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);

            _timer?.Stop();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            IsShown = false;
        }
    }
}
