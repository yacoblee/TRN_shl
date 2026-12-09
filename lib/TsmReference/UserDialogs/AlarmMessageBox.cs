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
    public partial class AlarmMessageBox : Form
    {
        public Font MessageFont { get => txtNotification.Font; set => txtNotification.Font = value; }
        public Color MessageColor { get => txtNotification.ForeColor; set => txtNotification.ForeColor = value; }

        public AlarmMessageBox(string message = null)
        {
            InitializeComponent();

            StartPosition = FormStartPosition.Manual;
            Location = new Point(500, 100);

            txtNotification.Text = message;
        }
        public void SetText(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => SetText(text)));
            }
            else
            {
                txtNotification.Text = text;
            }
        }
        public void AppendLine(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AppendLine(text)));
                return;
            }
            txtNotification.AppendText($"{text}\r\n");
        }
        public void Append(string text)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => Append(text)));
                return;
            }
            txtNotification.AppendText(text);
        }

        private void uiOkButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
