using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace LgitClient
{
    public partial class TerminalMessageInputForm : Form
    {
        public string Message { get; private set; }

        public TerminalMessageInputForm()
        {
            InitializeComponent();

            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Message = textBox1.Text;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
